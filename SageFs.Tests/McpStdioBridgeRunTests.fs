/// The stdio bridge's run loop, driven by a fake daemon edge: the REAL `McpStdioBridge.run` (mailbox, action
/// batches, push-stream handling) over an `Io` whose every effect the test controls.
///
/// The roast of 2026-11-08 (finding 3): when the daemon came back after an upgrade the bridge was `Ready` on
/// the id the new daemon never issued while its re-handshake was still on the wire, so a stdin line arriving in
/// that gap went out under the stale id, got a 404, and the heal minted a second session: two captures, two push
/// streams, the loser never cancelled. The pure core and its simulation settle the decisions; these cases pin
/// that the run loop carries them out (one stream at a time, the old one cancelled, nothing forwarded while the
/// session is being minted, a failure answered instead of held).
module SageFs.Tests.McpStdioBridgeRunTests

open System
open System.Collections.Concurrent
open System.Diagnostics
open System.IO
open System.Text
open System.Threading
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open SageFs
open SageFs.McpBridge
open SageFs.Server.McpStdioBridge

/// A stdout that says when something was written, so a test waits for the line it expects instead of sleeping.
type SignalingStream() =
  inherit MemoryStream()
  let written = new SemaphoreSlim(0)

  override _.Write(buffer: byte[], offset: int, count: int) =
    base.Write(buffer, offset, count)
    written.Release() |> ignore

  override _.Write(buffer: ReadOnlySpan<byte>) =
    base.Write(buffer)
    written.Release() |> ignore

  member _.Written = written

  member this.Lines: string[] =
    Encoding.UTF8.GetString(this.ToArray()).Split([| '\n' |], StringSplitOptions.RemoveEmptyEntries)

let awaitLine (stream: SignalingStream) (found: string -> bool) : Task<string option> =
  task {
    let deadline = DateTime.UtcNow + TestTimeouts.patience
    let mutable result = None
    let mutable looking = true
    while looking do
      match stream.Lines |> Array.tryFind found with
      | Some line ->
        result <- Some line
        looking <- false
      | None ->
        let remaining = deadline - DateTime.UtcNow
        match remaining > TimeSpan.Zero with
        | false -> looking <- false
        | true ->
          let! signalled = stream.Written.WaitAsync remaining
          looking <- signalled
    return result
  }

let idKey (msg: RpcMessage) : string =
  match msg with
  | RpcMessage.Request(RpcId.N n, _, _) -> string n
  | RpcMessage.Request(RpcId.S s, _, _) -> s
  | RpcMessage.Notification(name, _) -> name
  | RpcMessage.Response _
  | RpcMessage.Unparseable _ -> "?"

let request (id: int) (methodName: string) : RpcMessage =
  parseRpcMessage (sprintf """{"jsonrpc":"2.0","id":%d,"method":"%s","params":{}}""" id methodName)

/// Waits for a signal named by a key, however early or late the test asks.
type Signals() =
  let signals = ConcurrentDictionary<string, TaskCompletionSource<unit>>()
  let signalFor (key: string) =
    signals.GetOrAdd(key, fun _ -> TaskCompletionSource<unit>(TaskCreationOptions.RunContinuationsAsynchronously))
  member _.Raise(key: string) = (signalFor key).TrySetResult() |> ignore
  member _.Await(key: string) : Task<bool> =
    task {
      let! finished = Task.WhenAny([| (signalFor key).Task :> Task; Task.Delay TestTimeouts.patience |])
      return obj.ReferenceEquals(finished, (signalFor key).Task)
    }
  member _.IsRaised(key: string) = (signalFor key).Task.IsCompleted

/// The daemon edge: every effect is recorded, and the ones a test needs to hold or fail are in its hands.
type FakeDaemon() =
  let forwards = ConcurrentQueue<string option * RpcMessage>()
  let streams = ConcurrentQueue<string * CancellationToken>()
  let probes = ConcurrentQueue<unit>()
  let signals = Signals()
  let stdin = TaskCompletionSource<Event -> unit>(TaskCreationOptions.RunContinuationsAsynchronously)
  let rehandshakeRelease =
    TaskCompletionSource<Result<string, string>>(TaskCreationOptions.RunContinuationsAsynchronously)
  let rehandshakes = ConcurrentQueue<HeldSession>()
  let starts = ConcurrentQueue<unit>()

  member _.Forwards = forwards.ToArray()
  member _.Streams = streams.ToArray()
  member _.Rehandshakes = rehandshakes.ToArray()
  member _.ProbeCount = probes.Count
  member _.StartDaemonCount = starts.Count
  member _.Signals = signals
  member _.Stdin: Task<Event -> unit> = stdin.Task

  /// Whether a probe finds the daemon.
  member val Up = true with get, set

  /// Whether a daemon the bridge starts answers the next probe. Off by default: a test opts in when its
  /// scenario has the start succeed, so the default — a start request nobody has answered yet — is what a
  /// test gets unless it says otherwise.
  member val ComesUpOnStart = false with get, set

  /// What the daemon answers a forwarded message with (a session id is captured for an `initialize` regardless).
  member val OnForward: RpcMessage -> Result<unit, ForwardError> = (fun _ -> Ok()) with get, set

  /// Whether forwarding the client's `initialize` captures a session. False models the daemon dying before the
  /// id came back, which leaves the bridge `Ready None` with nothing to carry a later request.
  member val CaptureInitialize = true with get, set

  /// Let the held re-handshake finish: with the id it minted, or with a failure.
  member _.FinishRehandshake(outcome: Result<string, string>) = rehandshakeRelease.TrySetResult outcome |> ignore

  member this.Io: Io =
    { Probe =
        fun () ->
          task {
            probes.Enqueue()
            return this.Up
          }
      StartDaemon =
        fun () ->
          task {
            starts.Enqueue()
            // A daemon the bridge started comes up when the test opted in; the next probe observes it.
            if this.ComesUpOnStart then this.Up <- true
            signals.Raise("daemon started")
            return Ok()
          }
      Forward =
        fun capture sessionId msg ->
          task {
            forwards.Enqueue(sessionId, msg)
            match msg with
            | RpcMessage.Request(_, "initialize", _) when this.CaptureInitialize -> capture "s0"
            | _ -> ()
            let outcome = this.OnForward msg
            signals.Raise("forwarded " + idKey msg)
            return outcome
          }
      OpenServerStream =
        fun sessionId token ->
          task {
            streams.Enqueue(sessionId, token)
            signals.Raise("stream " + sessionId)
            try
              do! Task.Delay(Timeout.Infinite, token)
              return Ok()
            with :? OperationCanceledException ->
              return Error "the stream was cancelled"
          }
      Rehandshake =
        fun held capture ->
          task {
            rehandshakes.Enqueue held
            signals.Raise "rehandshake started"
            // Numbered too, so a test can await the Nth retry without polling.
            signals.Raise(sprintf "rehandshake %d" rehandshakes.Count)
            match! rehandshakeRelease.Task with
            | Ok sessionId ->
              capture sessionId
              return Ok()
            | Error reason -> return Error reason
          }
      TerminateSession = fun _ -> task { return () }
      PumpStdin =
        fun post ->
          task {
            stdin.TrySetResult post |> ignore
            do! Task.Delay Timeout.Infinite
          }
      ProbeInterval = Timeouts.stdioBridgeProbeInterval }

/// Start the real run loop over the fake with `policy`, shake hands as a client would, and wait until the first
/// push stream is open.
let connectedWith (policy: Policy) (fake: FakeDaemon) : Task<SignalingStream * Task<int> * (Event -> unit)> =
  task {
    let stdout = new SignalingStream()
    let exit = run policy fake.Io (StdoutWriter stdout)
    let! post = fake.Stdin
    post (Event.StdinLine(request 1 "initialize"))
    let! initialized = fake.Signals.Await "forwarded 1"
    initialized |> Expect.isTrue "the initialize reached the daemon"
    let! streamOpened = fake.Signals.Await "stream s0"
    streamOpened |> Expect.isTrue "the push stream opened on the first session"
    return stdout, exit, post
  }

let connected (fake: FakeDaemon) : Task<SignalingStream * Task<int> * (Event -> unit)> =
  connectedWith defaultPolicy fake

let finish (exit: Task<int>) (post: Event -> unit) : Task<unit> =
  task {
    post Event.StdinClosed
    let! finished = Task.WhenAny([| exit :> Task; Task.Delay TestTimeouts.patience |])
    obj.ReferenceEquals(finished, exit) |> Expect.isTrue "the bridge ended when stdin closed"
    exit.Result |> Expect.equal "a clean exit" 0
  }

let listChangedLines (stdout: SignalingStream) : string[] =
  stdout.Lines |> Array.filter (fun line -> line.Contains "notifications/tools/list_changed")

[<Tests>]
let tests =
  testList "McpStdioBridge run loop (P17)" [

    testTask "WHY — a line that arrives while the new session is being minted waits for it: it goes out under the NEW id, once, and exactly one push stream replaces the old one" {
      let fake = FakeDaemon()
      let! stdout, exit, post = connected fake
      // The upgrade: the first daemon's push stream ends and a new daemon already answers probes.
      post (Event.ServerStreamClosed("s0", "server stream closed"))
      let! started = fake.Signals.Await "rehandshake started"
      started |> Expect.isTrue "the bridge began the re-handshake"
      // The gap: the client sends while the re-handshake is still on the wire.
      post (Event.StdinLine(request 2 "tools/list"))
      fake.FinishRehandshake(Ok "s1")
      let! forwarded = fake.Signals.Await "forwarded 2"
      forwarded |> Expect.isTrue "the line was forwarded once the session existed"
      let! streamed = fake.Signals.Await "stream s1"
      streamed |> Expect.isTrue "the push stream opened on the new session"
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "2")
      |> Array.map fst
      |> Expect.equal "the line went out exactly once, under the new id and never the stale one" [| Some "s1" |]
      fake.Streams |> Array.map fst |> Expect.equal "one stream per session, no more" [| "s0"; "s1" |]
      let oldToken = fake.Streams |> Array.find (fun (sid, _) -> sid = "s0") |> snd
      oldToken.IsCancellationRequested |> Expect.isTrue "the old session's push stream was cancelled, so notifications arrive once"
      listChangedLines stdout |> Array.length |> Expect.equal "the client is told once that its lists may have changed" 1
      do! finish exit post
    }

    testTask "WHY — a bridge that lost the daemon before it captured a session mints one before forwarding the queued request" {
      let fake = FakeDaemon()
      // The daemon dies before initialize's answer brings the id back: no capture happens, so the bridge reaches
      // Ready holding no session at all — the loss is the handshake itself being unreachable.
      fake.CaptureInitialize <- false
      fake.OnForward <-
        fun msg ->
          match idKey msg with
          | "1" -> Error(ForwardError.Unreachable "the daemon went away")
          | _ -> Ok()
      let stdout = new SignalingStream()
      let exit = run defaultPolicy fake.Io (StdoutWriter stdout)
      let! post = fake.Stdin
      post (Event.StdinLine(request 1 "initialize"))
      let! initialized = fake.Signals.Await "forwarded 1"
      initialized |> Expect.isTrue "the initialize was dispatched before the daemon went away"
      // The client is owed an answer even to the handshake that failed, and the failure sends the bridge back to
      // waiting for a daemon — from where the healthy probe re-handshakes instead of releasing anything bare.
      let! lost = awaitLine stdout (fun line -> line.Contains "\"id\":1" && line.Contains "\"error\"")
      match lost with
      | None -> failtestf "the failed handshake was never answered; stdout: %A" stdout.Lines
      | Some line -> line |> Expect.stringContains "the answer says why" "the daemon became unreachable"
      let! started = fake.Signals.Await "rehandshake started"
      started |> Expect.isTrue "the bridge re-handshakes before forwarding"
      fake.Rehandshakes |> Expect.equal "the re-handshake was for a bridge that had never held a session" [| HeldSession.Never |]
      post (Event.StdinLine(request 2 "tools/list"))
      post (Event.StdinLine(request 3 "tools/call"))
      fake.Forwards
      |> Array.exists (fun (_, msg) -> idKey msg = "2" || idKey msg = "3")
      |> Expect.isFalse "the queued requests were not released with no session"
      fake.FinishRehandshake(Ok "s1")
      let! forwarded = fake.Signals.Await "forwarded 3"
      forwarded |> Expect.isTrue "the queued request was released by the capture"
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "2" || idKey msg = "3")
      |> Array.map fst
      |> Expect.equal "both queued requests went out under the new id, never None" [| Some "s1"; Some "s1" |]
      let! streamed = fake.Signals.Await "stream s1"
      streamed |> Expect.isTrue "the first push stream opened on the minted session"
      listChangedLines stdout |> Array.length |> Expect.equal "a first session replaces nothing, so no list-changed notice" 0
      do! finish exit post
    }

    testTask "WHY — a bridge that had to start the daemon itself holds the old session through Starting and re-handshakes before releasing the queue" {
      let fake = FakeDaemon()
      fake.ComesUpOnStart <- true
      let policy = { defaultPolicy with MaxReconnectProbes = 0 }
      let! stdout, exit, post = connectedWith policy fake
      fake.Up <- false
      post (Event.ServerStreamClosed("s0", "server stream closed"))
      // This line arrives while the bridge is probing the daemon it is about to start, so it waits in the queue.
      post (Event.StdinLine(request 2 "tools/list"))
      let! started = fake.Signals.Await "rehandshake started"
      started |> Expect.isTrue "the bridge reached the re-handshake after starting its daemon"
      fake.StartDaemonCount |> Expect.equal "the bridge started the daemon exactly once" 1
      fake.Forwards
      |> Array.exists (fun (_, msg) -> idKey msg = "2")
      |> Expect.isFalse "the queued request was not released with no session"
      fake.FinishRehandshake(Ok "s1")
      let! forwarded = fake.Signals.Await "forwarded 2"
      forwarded |> Expect.isTrue "the queued request went out after the capture"
      fake.Rehandshakes
      |> Expect.equal "the re-handshake carried the id the dead daemon knew" [| HeldSession.Id "s0" |]
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "2")
      |> Array.map fst
      |> Expect.equal "the request went out under the new id, never None" [| Some "s1" |]
      let! streamed = fake.Signals.Await "stream s1"
      streamed |> Expect.isTrue "the new session's push stream opened"
      do! finish exit post
    }

    testTask "WHY — a cold start's queued initialize captures before the next request in the same drained batch" {
      let fake = FakeDaemon()
      fake.ComesUpOnStart <- true
      fake.Up <- false
      let stdout = new SignalingStream()
      let exit = run defaultPolicy fake.Io (StdoutWriter stdout)
      let! post = fake.Stdin
      post (Event.StdinLine(request 1 "initialize"))
      post (Event.StdinLine(request 2 "tools/list"))
      let! initialized = fake.Signals.Await "forwarded 1"
      initialized |> Expect.isTrue "the client's own initialize led the drained batch"
      let! forwarded = fake.Signals.Await "forwarded 2"
      forwarded |> Expect.isTrue "the request behind initialize went out"
      fake.StartDaemonCount |> Expect.equal "the cold start asked for a daemon once" 1
      fake.Rehandshakes |> Expect.isEmpty "the client's initialize minted the session, so no second handshake was needed"
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "1")
      |> Array.map fst
      |> Expect.equal "initialize itself carries no session id; the daemon mints one for it" [| None |]
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "2")
      |> Array.map fst
      |> Expect.equal "the next action in the same batch carries the captured id" [| Some "s0" |]
      do! finish exit post
    }

    testTask "WHY — a cold start that launched the daemon waits for the client's initialize instead of minting a session nobody asked for" {
      let fake = FakeDaemon()
      fake.Up <- false
      let stdout = new SignalingStream()
      // The loop schedules its next probe only after an UNHEALTHY result, and this run's first probe is
      // unhealthy (Up is false), so one gets scheduled. `parkedProbeInterval` parks it an hour out where it
      // cannot fire, which makes the manual `ProbeResult true` below the ONLY completion that can move the
      // bridge out of Starting — no timer race to win, and nothing waits an hour.
      let io = { fake.Io with ProbeInterval = TestTimeouts.parkedProbeInterval }
      let exit = run defaultPolicy io (StdoutWriter stdout)
      let! post = fake.Stdin
      let! started = fake.Signals.Await "daemon started"
      started |> Expect.isTrue "the bridge started the daemon"
      // Complete the healthy probe with the queue still empty.
      fake.Up <- false
      post (Event.ProbeResult true)
      post (Event.StdinLine(request 1 "initialize"))
      let! initialized = fake.Signals.Await "forwarded 1"
      initialized |> Expect.isTrue "the client's own initialize reached the daemon"
      fake.Rehandshakes |> Expect.isEmpty "the empty cold start did not mint a synthetic session"
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "1")
      |> Array.map fst
      |> Expect.equal "initialize carries no session id; the daemon mints one for it" [| None |]
      let! streamed = fake.Signals.Await "stream s0"
      streamed |> Expect.isTrue "the client's own handshake opened the first push stream"
      fake.Streams |> Array.map fst |> Expect.equal "only the client's session has a stream" [| "s0" |]
      do! finish exit post
    }

    testTask "a session captured by a heal replaces the held one: the old push stream is cancelled and the client is told its lists may have changed" {
      let fake = FakeDaemon()
      let! stdout, exit, post = connected fake
      post (Event.SessionIdCaptured "s9")
      let! streamed = fake.Signals.Await "stream s9"
      streamed |> Expect.isTrue "the push stream opened on the healed session"
      let oldToken = fake.Streams |> Array.find (fun (sid, _) -> sid = "s0") |> snd
      oldToken.IsCancellationRequested |> Expect.isTrue "the replaced session's stream is cancelled"
      let! notice = awaitLine stdout (fun line -> line.Contains "notifications/tools/list_changed")
      notice |> Expect.isSome "the list-changed notice was written"
      do! finish exit post
    }

    testTask "WHY — a re-handshake that fails answers the line that was waiting with the reason, instead of holding it for good or sending it under an id the daemon does not know" {
      let fake = FakeDaemon()
      let! stdout, exit, post = connected fake
      post (Event.ServerStreamClosed("s0", "server stream closed"))
      let! started = fake.Signals.Await "rehandshake started"
      started |> Expect.isTrue "the bridge began the re-handshake"
      post (Event.StdinLine(request 2 "tools/list"))
      // The daemon went away again while the session was being minted; the bridge keeps waiting for it.
      fake.Up <- false
      fake.FinishRehandshake(Error "the daemon is down")
      let! answer = awaitLine stdout (fun line -> line.Contains "\"id\":2" && line.Contains "\"error\"")
      match answer with
      | None -> failtestf "the waiting request was never answered; stdout: %A" stdout.Lines
      | Some line -> line |> Expect.stringContains "the answer says what failed" "the daemon is down"
      fake.Forwards
      |> Array.exists (fun (_, msg) -> idKey msg = "2")
      |> Expect.isFalse "the line was never sent under the stale id"
      do! finish exit post
    }

    testTask "WHY — a failed re-handshake is retried one probe interval later, so a daemon that refuses to mint is not hammered" {
      let fake = FakeDaemon()
      let! _stdout, exit, post = connected fake
      post (Event.ServerStreamClosed("s0", "server stream closed"))
      let! started = fake.Signals.Await "rehandshake 1"
      started |> Expect.isTrue "the first re-handshake began"
      let sw = Stopwatch.StartNew()
      fake.FinishRehandshake(Error "the daemon is down")
      // Nothing posts a Probe from the core after the failure; the IO edge's interval timer does. Waiting for
      // the SECOND handshake therefore also measures the pacing: it cannot arrive before one interval.
      let! retried = fake.Signals.Await "rehandshake 2"
      retried |> Expect.isTrue "the bridge retried the handshake"
      (sw.Elapsed >= Timeouts.stdioBridgeProbeInterval)
      |> Expect.isTrue (sprintf "the retry waited for the probe interval (took %dms)" (int sw.ElapsedMilliseconds))
      do! finish exit post
    }

    testTask "a request that times out is answered with an error and nothing else: no probe, no re-handshake, the session stays" {
      let fake = FakeDaemon()
      let! stdout, exit, post = connected fake
      let probesBefore = fake.ProbeCount
      fake.OnForward <-
        fun msg ->
          match idKey msg with
          | "3" -> Error(ForwardError.TimedOut "no answer within the client deadline")
          | _ -> Ok()
      post (Event.StdinLine(request 3 "tools/call"))
      let! answer = awaitLine stdout (fun line -> line.Contains "\"id\":3" && line.Contains "\"error\"")
      answer |> Expect.isSome "the client got an error for the request that timed out"
      post (Event.StdinLine(request 4 "tools/list"))
      let! forwarded = fake.Signals.Await "forwarded 4"
      forwarded |> Expect.isTrue "the next request was forwarded"
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "4")
      |> Array.map fst
      |> Expect.equal "under the same session, which a slow answer did not end" [| Some "s0" |]
      fake.ProbeCount |> Expect.equal "the daemon was not probed: a slow answer is not an outage" probesBefore
      fake.Signals.IsRaised "rehandshake started" |> Expect.isFalse "no re-handshake was started for a live session"
      do! finish exit post
    }

    testTask "WHY — a reconnect that reopens the session it already holds restarts its push stream and says nothing: no list-changed notice for a session that never went away" {
      let fake = FakeDaemon()
      let! stdout, exit, post = connected fake
      let oldStream = fake.Streams |> Array.find (fun (sid, _) -> sid = "s0") |> snd
      post (Event.ServerStreamClosed("s0", "server stream closed"))
      let! started = fake.Signals.Await "rehandshake started"
      started |> Expect.isTrue "the bridge re-handshakes after its stream ended"
      fake.Rehandshakes |> Expect.equal "it re-opens the session it holds" [| HeldSession.Id "s0" |]
      fake.FinishRehandshake(Ok "s0")
      do!
        Eventually.awaitTrue Eventually.correctnessBudget
          (fun () -> sprintf "the session's push stream reopened; streams: %A" (fake.Streams |> Array.map fst))
          (fun () -> task { return fake.Streams.Length >= 2 })
      // The stream the reopen cancelled ends with an error of its own. If the loop read that as the daemon
      // dying, the bridge would re-handshake again here — so a beat with nothing happening is the assertion.
      do! Task.Delay TestTimeouts.settle
      fake.Rehandshakes
      |> Expect.equal "the reopened session is not a death: one re-handshake, not a loop" [| HeldSession.Id "s0" |]
      listChangedLines stdout
      |> Array.length
      |> Expect.equal "the session never went away, so nothing tells the client its lists changed" 0
      oldStream.IsCancellationRequested |> Expect.isTrue "the push stream the reopen replaced was cancelled"
      post (Event.StdinLine(request 2 "tools/list"))
      let! forwarded = fake.Signals.Await "forwarded 2"
      forwarded |> Expect.isTrue "the client keeps working on the reopened session"
      fake.Forwards
      |> Array.filter (fun (_, msg) -> idKey msg = "2")
      |> Array.map fst
      |> Expect.equal "still the same session id" [| Some "s0" |]
      do! finish exit post
    }
  ]

[<Tests>]
let pushStreamOwnership =
  testList "push stream ownership" [
    testCase "WHY — clearOwnPushStream removes the entry only while it still holds the stream that asks: a dying stream that finds a newer one under its id leaves the newer one alone" <| fun _ ->
      let streams = ConcurrentDictionary<string, CancellationTokenSource>()
      use mine = new CancellationTokenSource()
      use theirs = new CancellationTokenSource()
      streams.["s0"] <- theirs
      // A same-id reopen may install its stream between this stream's failure and its cleanup. Removing by the
      // id alone would delete that live entry — an orphan no later stopPushStream can find, so a third stream
      // would be added beside it and two would write to stdout at once.
      clearOwnPushStream streams "s0" mine
      |> Expect.equal "the stream that no longer owns the id removes nothing" false
      streams.ContainsKey "s0" |> Expect.equal "the newer stream's entry survives the older stream's death" true

      clearOwnPushStream streams "s0" theirs
      |> Expect.equal "the owner's own cleanup goes through" true
      streams.ContainsKey "s0" |> Expect.isFalse "the owned entry is gone"

      clearOwnPushStream streams "s1" theirs
      |> Expect.equal "an id nobody holds is not held by this stream either" false
  ]
