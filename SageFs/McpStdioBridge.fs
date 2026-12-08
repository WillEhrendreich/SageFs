module SageFs.Server.McpStdioBridge

open System
open System.Diagnostics
open System.IO
open System.Net.Http
open System.Text
open System.Threading
open System.Threading.Tasks
open SageFs
open SageFs.McpBridge
open SageFs.Utils

/// `sagefs mcp` — bridges a client's stdio to the daemon's streamable-HTTP
/// MCP endpoint, so the client never has to win the race of starting after
/// the daemon does. Every DECISION here is `SageFs.McpBridge.decide`
/// (SageFs.Core/McpBridge.fs); everything in this file is the IO edge that
/// decision drives: probing, spawning the daemon, POSTing/GETting the wire
/// protocol, and reading/writing stdio.
///
/// stdout is the protocol. Nothing in this file calls `printfn`/
/// `Console.Out` — those go through `Program.fs`'s `NewlineNormalizingWriter`
/// (CRLF on Windows), which would corrupt LF-delimited JSON-RPC framing.
/// `StdoutWriter` below opens the RAW stdout stream instead, once, and is
/// the only thing in the process allowed to write to it. Diagnostics always
/// go to stderr via `eprintfn`/`SageFs.Utils.Log`.

/// Writes exactly what stdio MCP framing requires: one JSON-RPC message per
/// line, LF-terminated, nothing else. Takes its own lock because stdout is
/// written from several concurrent sources — a forwarded response, a pushed
/// server notification, a rejection — that must never interleave mid-line.
type StdoutWriter(stream: Stream) =
  let writer = new StreamWriter(stream, UTF8Encoding(false), NewLine = "\n", AutoFlush = false)
  let gate = obj ()
  member _.WriteLine(line: string) =
    lock gate (fun () ->
      writer.Write(line)
      writer.Write('\n')
      writer.Flush())

/// The raw stdout handle — bypasses `Console.Out` and any wrapper installed
/// on it.
let openStdout () : StdoutWriter = StdoutWriter(Console.OpenStandardOutput())

/// The two ways forwarding one message to the daemon can fail — kept apart
/// on purpose (issue #138): a `Rejected` message means the daemon is alive
/// and reachable and said "no" to THIS request; an `Unreachable` message
/// means no usable response came back at all. Conflating them used to turn
/// an ordinary protocol error (e.g. a missing session header) into "the
/// daemon is gone," which killed the bridge over a single bad request.
[<RequireQualifiedAccess>]
type ForwardError =
  /// The daemon answered with a client/protocol-level error (HTTP 4xx) for
  /// this one request. Stays connected; only this request gets an error.
  | Rejected of reason: string
  /// The daemon answered "I have never heard of that `Mcp-Session-Id`" —
  /// HTTP 404 carrying JSON-RPC error `-32001 "Session not found"`, which is
  /// what the streamable-HTTP transport answers after a daemon restart has
  /// destroyed the in-memory session (`install-local --force` restarts the
  /// daemon on purpose; measured 200 before, 404 after). The held session id
  /// is STALE, not the request: nothing about this request is wrong, so it is
  /// the ONE rejection that is recoverable by re-running the handshake and
  /// re-sending. Distinct from `Rejected`, which is the daemon's real answer
  /// about THIS request and must reach the client untouched.
  | SessionInvalid of reason: string
  /// No usable response — connection refused, the stream tore down mid-read.
  /// This is "the daemon is gone."
  | Unreachable of reason: string
  /// The client's own deadline (`Timeouts.workerHttpRequest`) passed while the daemon had not answered yet. A
  /// slow answer is not an outage: nothing says the daemon is gone or that the session id is stale, so the
  /// request alone is answered with an error and the bridge stays where it is.
  | TimedOut of reason: string

/// The exact daemon answer that means "the session id you are holding is one
/// I have never minted", and therefore the only rejection this bridge heals.
///
/// Both halves must hold, and neither alone would do. The status is 404 with
/// no `Mcp-Session-Id` on the response (nothing was minted), and the body is
/// the JSON-RPC error `-32001 "Session not found"` that
/// `StreamableHttpHandler.GetSessionAsync` writes on exactly that path
/// (mcp-sdk/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs).
/// Matching on the status alone would misread any other 404, and matching on
/// the phrase alone would misread a tool error that merely mentions it — so
/// this is deliberately narrow, and everything else stays a `Rejected` that
/// reaches the client.
let internal isSessionInvalid (statusCode: int) (body: string) : bool =
  statusCode = 404 && body.Contains("-32001") && body.Contains("Session not found")

/// The daemon's answer when a request arrived with no session id at all: HTTP 400 naming the header it
/// requires. That is the CLIENT's ordering — it asked before it declared itself — so the next step is its own
/// `initialize`; pointing at the daemon would send the reader to inspect something that is working.
let internal isMissingSessionHeader (statusCode: int) (body: string) : bool =
  statusCode = 400 && body.Contains "Mcp-Session-Id header is required"

/// Which daemon process a session id belongs to. A restart is a new incarnation even when the port and version
/// stay the same, and an id minted by the old process is not valid on the new one.
[<RequireQualifiedAccess>]
type DaemonIncarnation =
  | Unobserved
  | Observed of pid: int * startedAtUtcTicks: int64

module DaemonIncarnation =
  /// An identity only when the daemon actually reported one. `Unobserved` stays equal to itself, so ids noted
  /// under it remain reusable (the rule before incarnation scoping); a synthesized "now" would instead make
  /// every probe look like a new daemon and invalidate every id on every probe.
  let ofInfo (info: DaemonInfo) : DaemonIncarnation =
    match info.Pid, info.StartedAt with
    | pid, DaemonStart.Reported startedAt when pid > 0 ->
      DaemonIncarnation.Observed(pid, startedAt.ToUniversalTime().Ticks)
    | _ -> DaemonIncarnation.Unobserved

/// Lets one request at a time mint a replacement for a session id the daemon refused, and lets the others reuse
/// what it minted.
///
/// A daemon that restarted refuses EVERY request under the id the bridge holds. Two requests in flight at that
/// moment would each mint a session, and the bridge would end up with two: two captures, two push streams, and
/// an idle session on the daemon nobody ends. The gate remembers the id the bridge most recently got (from any
/// capture: the client's own handshake, a heal, a re-handshake). A request that was refused under an id older
/// than that one takes it instead of minting.
type HealGate() =
  let turn = new SemaphoreSlim(1, 1)
  let sync = obj ()
  let mutable incarnation = DaemonIncarnation.Unobserved
  let mutable newest: (DaemonIncarnation * string) option = None

  /// The daemon incarnation a probe just observed. Session ids are only reusable within the incarnation that
  /// minted them; a later observation makes every earlier id stale by construction.
  member _.Observe(observed: DaemonIncarnation) : unit =
    lock sync (fun () -> incarnation <- observed)

  member _.CurrentIncarnation : DaemonIncarnation = lock sync (fun () -> incarnation)

  /// Record an id only if it came from the incarnation that is still current. A response that was already in
  /// flight when a probe observed a new daemon must not make its old id look reusable on the new one. The
  /// bridge's only recording path: an id is stamped with the incarnation its own operation started under.
  member _.NoteFrom(observed: DaemonIncarnation, sessionId: string) : unit =
    lock sync (fun () ->
      match incarnation = observed with
      | true -> newest <- Some(observed, sessionId)
      | false -> ())

  /// The id to retry a request under that was refused under `stale`: a newer one the bridge already holds, or
  /// the one `mint` makes. `None` when `mint` made none. `stale = None` is a bridge that had no session id at
  /// all (it lost the daemon before the client's handshake produced one): there is nothing to compare the
  /// newest id against, so it mints one.
  member this.Heal(stale: string option, mint: unit -> Task<string option>) : Task<string option> =
    this.Rescue
      (fun () ->
        match stale, newest with
        | Some refused, Some(incarnation', sessionId) when incarnation' = incarnation && sessionId <> refused ->
          Some sessionId, incarnation
        | _ -> None, incarnation)
      mint

  /// The body `Heal` and `Reconnect` share, so the one-lock discipline exists in one place: one turn at a
  /// time, the reuse decision and the value it returns made under the SAME lock (a probe that observes a new
  /// daemon between them would otherwise hand back an id from the dead one), and a mint stamped with the
  /// incarnation the decision was made under. `decide` is the whole difference between the two callers: which
  /// id may come back, and under what positive identification.
  member private this.Rescue (decide: unit -> string option * DaemonIncarnation) (mint: unit -> Task<string option>) : Task<string option> =
    task {
      do! turn.WaitAsync()
      try
        let reusable, observed = lock sync decide
        match reusable with
        | Some held -> return Some held
        | None ->
          let! minted = mint ()
          match minted with
          | Some fresh ->
            lock sync (fun () ->
              // The probe may have observed a new daemon while the mint was on the wire. That answer belongs
              // to the incarnation it was requested under, so it must not become reusable on a newer one.
              // The cost of the conservative choice is one session possibly orphaned on the daemon that is
              // now gone (its replacement will mint again); recording it instead would hand a dead process's
              // id to the new one, which is the failure this scoping exists to prevent.
              match incarnation = observed with
              | true -> newest <- Some(observed, fresh)
              | false -> ())
          | None -> ()
          return minted
      finally
        turn.Release() |> ignore
    }

  /// The id to REOPEN when the daemon answered healthy again. Unlike `Heal`, the held id itself may come
  /// back: nothing has refused it, and when the incarnation that minted it is still the one answering, the
  /// daemon never restarted — a transient failure dropped the connection, not the process. Minting there
  /// would orphan a live session behind a second one and tell the client its lists changed when they did not.
  /// Reuse demands a POSITIVE identification: the gate's newest id is `Observed` and that incarnation is the
  /// current one. The NEWEST id is what comes back, even when it is not the one this caller held: a
  /// concurrent heal may already have minted a replacement on this same daemon, and minting a third session
  /// beside it would orphan two. An `Unobserved` identity is the absence of a name, not a match — two
  /// different daemons that report no start time look alike under it, so an unobserved reconnect mints
  /// exactly as before the incarnation existed. If a reused id is in fact gone, the next request's 404 is
  /// the `Heal` path, which mints and re-sends exactly once. `None` only when a mint was needed and gave no id.
  member this.Reconnect(mint: unit -> Task<string option>) : Task<string option> =
    this.Rescue
      (fun () ->
        match newest with
        | Some(DaemonIncarnation.Observed _ as current, sessionId) when current = incarnation ->
          Some sessionId, incarnation
        | _ -> None, incarnation)
      mint

/// The real-world effects the bridge performs, injected so the pure
/// orchestration loop (`run`, below) can be driven by fakes in tests without
/// a real process or a real daemon. Each field maps to exactly one
/// `McpBridge.Action`.
type Io =
  { /// A daemon health probe (SageFs.DaemonState.probeDaemonHttpAsync).
    Probe: unit -> Task<bool>
    /// Start the daemon the way `sagefs` normally does: detached, not tied
    /// to this process's lifetime, since other clients share it.
    StartDaemon: unit -> Task<Result<unit, string>>
    /// POST `msg` to the daemon (with the current session id header, if
    /// any), and write every JSON-RPC message the daemon answers with —
    /// single JSON or SSE, one message or several — to stdout. Forwarding
    /// IS the write: they are not two actions that could be reordered
    /// against each other.
    ///
    /// Takes an explicit capture callback instead of returning the new
    /// session id, and the implementation MUST call it the instant the
    /// `Mcp-Session-Id` response header is read — strictly BEFORE writing
    /// anything to stdout (issue #138). That ordering is the entire fix: the
    /// client physically cannot send its next request until it has read the
    /// stdout write, so a capture posted ahead of that write is guaranteed
    /// to reach the bridge's mailbox ahead of the `StdinLine` it provokes,
    /// no matter how fast the client turns around. Returning the id instead
    /// and posting it only after this Task completes (as a prior version of
    /// this bridge did) reopens exactly that race — see
    /// SageFs.Simulation/McpStdioBridgeSim.fs's capture-ordering-race
    /// section for the DST that proves it.
    ///
    /// A `SessionInvalid` answer is the ONE case this heals in place rather
    /// than reporting: the held session id is stale, not the request, so the
    /// implementation must re-run the handshake to mint a fresh id and then
    /// RE-SEND this same message under it, and report `SessionInvalid` only
    /// when that second attempt also fails. The client asked one question
    /// and is owed one answer; clearing the id without re-sending would leave
    /// that question unanswered until the client thought to ask again, which
    /// is exactly the "a human has to reload" failure this replaces.
    Forward: (string -> unit) -> string option -> RpcMessage -> Task<Result<unit, ForwardError>>
    /// Open the server-push SSE stream (GET) once a session id exists, and
    /// write every message it carries to stdout until it closes, errors, or the token is cancelled (the bridge
    /// cancels it when a new session takes this one's place, so only one stream ever writes to stdout).
    OpenServerStream: string -> CancellationToken -> Task<Result<unit, string>>
    /// Mint a session on the daemon that is back (`Action.Rehandshake`), calling the capture callback with its
    /// id; the bridge then opens the push stream on it and tells the client its lists may have changed. The first
    /// argument is `Id stale` for the id the daemon refused, or `Never` when the bridge lost the daemon before
    /// it captured one. The mint goes through the same heal gate as a refused request's heal, so a request that
    /// was already in flight when the daemon came back and the re-handshake share ONE session instead of minting
    /// one each.
    Rehandshake: HeldSession -> (string -> unit) -> Task<Result<unit, string>>
    TerminateSession: string -> Task<unit>
    /// Read stdin until EOF, calling `post` with each `Event.StdinLine` and
    /// finally `Event.StdinClosed`. Takes the poster as a parameter instead
    /// of `run` exposing its mailbox, so stdin is just one more event
    /// source feeding the same queue as probes and HTTP results — exactly
    /// how SageFs.Simulation models it.
    PumpStdin: (Event -> unit) -> Task<unit>
    ProbeInterval: TimeSpan }

/// Write one JSON-RPC error response for a rejected `Request` to stdout —
/// the client sent it and is owed an answer, even though the bridge can't
/// forward it. A `Notification`/`Response`/`Unparseable` has no id to
/// answer against, so it's only logged to stderr — never silently dropped.
let internal writeRejection (stdout: StdoutWriter) (msg: RpcMessage) (reason: string) =
  match msg with
  | RpcMessage.Request(id, _, _) ->
    let idJson =
      match id with
      | RpcId.S s -> Json.serialize Json.standard s
      | RpcId.N n -> string n
    let errMsg = Json.serialize Json.standard reason
    stdout.WriteLine(sprintf """{"jsonrpc":"2.0","id":%s,"error":{"code":-32000,"message":%s}}""" idJson errMsg)
    // Loud on both channels: the client gets a proper JSON-RPC error, and
    // stderr gets the same reason so a human watching the process (or its
    // log) never has to infer a rejection from a missing tool alone.
    Log.warn "[mcp-stdio] rejected a request (%s): %s" reason (rawOf msg)
  | RpcMessage.Notification _
  | RpcMessage.Response _
  | RpcMessage.Unparseable _ -> Log.warn "[mcp-stdio] dropped an unanswerable message (%s): %s" reason (rawOf msg)

/// What the bridge tells the client when the daemon behind it became a new MCP session. The daemon declares
/// `listChanged` for all three lists in its `initialize` result, and a new build can have different ones.
let internal listChangedNotices : string list =
  [ """{"jsonrpc":"2.0","method":"notifications/tools/list_changed"}"""
    """{"jsonrpc":"2.0","method":"notifications/prompts/list_changed"}"""
    """{"jsonrpc":"2.0","method":"notifications/resources/list_changed"}""" ]

[<RequireQualifiedAccess>]
type private Cmd =
  | Ev of Event
  | Stop

/// Remove `sessionId`'s entry only while it still holds `source`, and say whether it did. The check and the
/// removal have to be ONE operation: a reference-checked read followed by a key-blind remove leaves a window
/// where a same-id reopen installs its stream in between, and this dying stream's removal then deletes the
/// NEW stream's entry — an orphan no later `stopPushStream` can find or cancel, so a third stream would be
/// added beside it and two would write to stdout at once.
let internal clearOwnPushStream
  (streams: System.Collections.Concurrent.ConcurrentDictionary<string, CancellationTokenSource>)
  (sessionId: string)
  (source: CancellationTokenSource)
  : bool =
  streams.TryRemove(System.Collections.Generic.KeyValuePair(sessionId, source))

/// Drive `McpBridge.decide` from a mailbox that serializes every event onto
/// one thread — the pure fold never has to worry about concurrent callers,
/// and every async IO result comes back in through the SAME queue as a new
/// `Event`, never by mutating shared state from another thread. Returns the
/// process exit code: 0 once connected and cleanly shut down, 1 if the
/// bridge ended Fatal.
let run (policy: Policy) (io: Io) (stdout: StdoutWriter) : Task<int> =
  let exitCode = TaskCompletionSource<int>()

  let post (mailbox: MailboxProcessor<Cmd>) (ev: Event) = mailbox.Post(Cmd.Ev ev)

  // The server-push stream each session id has open, by id. A new session cancels the one it replaces, so the bridge
  // never holds two streams and the client never reads a notification twice.
  let pushStreams = System.Collections.Concurrent.ConcurrentDictionary<string, CancellationTokenSource>()

  let stopPushStream (sessionId: string) : unit =
    match pushStreams.TryRemove sessionId with
    | true, source ->
      source.Cancel()
      source.Dispose()
    | false, _ -> ()

  // `onSessionId` is a SEPARATE parameter from "post to the mailbox" (rather
  // than performAsync hardcoding that) so a batch of `ForwardToDaemon`
  // actions produced by ONE `decide` call — e.g. `drain`, when several
  // messages queued up before the daemon was even reachable and are
  // released together — can update a LOCAL running session id that the
  // REST of that same batch uses immediately, not just the mailbox's own
  // state (which a later event would see, but which this synchronous batch
  // can't wait around for). See the dispatch loop below for why this
  // matters: it's issue #138's race again, just one level up — several
  // requests queued together instead of one client reacting to a response.
  let performAsync (mailbox: MailboxProcessor<Cmd>) (sessionId: string option) (onSessionId: string -> unit) (action: Action) : Task<unit> =
    task {
      // Every one of these runs from a batch that's awaited SEQUENTIALLY
      // but never blocks the mailbox's own receive loop (the whole batch is
      // one fire-and-forget `Task.Run`, see below) — so an exception that
      // escaped here would vanish silently — exactly the kind of hang this
      // bridge exists to never produce. Catch and report instead: a
      // probe/forward that throws becomes an HttpFailed/DaemonStartFailed
      // event, same as an IO function that returns `Error` cleanly.
      try
        match action with
        | Action.Probe ->
          let! healthy = io.Probe()
          post mailbox (Event.ProbeResult healthy)
        | Action.StartDaemon ->
          match! io.StartDaemon() with
          | Ok() -> () // readiness is observed through later probes, not this call
          | Error reason -> post mailbox (Event.DaemonStartFailed reason)
        | Action.ForwardToDaemon msg ->
          // The capture callback runs BEFORE `io.Forward` writes anything to
          // stdout — see `Io.Forward`'s doc comment for why that ordering is
          // the whole fix.
          match! io.Forward onSessionId sessionId msg with
          | Ok() -> ()
          | Error(ForwardError.Rejected reason) -> post mailbox (Event.RequestRejected(msg, reason))
          | Error(ForwardError.SessionInvalid reason) -> post mailbox (Event.RequestRejected(msg, reason))
          | Error(ForwardError.Unreachable reason) ->
            // The daemon went away with this request in flight, and the client is owed an answer to it: the
            // bridge no longer ends, so nothing else tells the client. The rejection is posted BEFORE the
            // failure, because the failure moves the bridge to Reconnecting, where a rejection is a no-op.
            post mailbox (Event.RequestRejected(msg, sprintf "the daemon became unreachable while this request was in flight (%s); the bridge is waiting for it, ask again in a few seconds" reason))
            post mailbox (Event.HttpFailed reason)
          | Error(ForwardError.TimedOut reason) ->
            post mailbox (Event.RequestRejected(msg, sprintf "the daemon did not answer this request in time (%s); it may still be working on it — ask again in a few seconds" reason))
        | Action.OpenPushStream(sid, succession) ->
          // The push stream is scoped to a session, so it opens when the id is captured, never on bare "daemon
          // reachable". The stream the new session replaces is cancelled first, and when it replaced one the client
          // is told that the daemon behind it is a new session, whose tools, prompts and resources may differ from
          // the last build's.
          match succession with
          | StreamSuccession.Replaces stale -> stopPushStream stale
          | StreamSuccession.First -> ()
          let source = new CancellationTokenSource()
          pushStreams.[sid] <- source
          Task.Run<unit>(fun () ->
            task {
              match! io.OpenServerStream sid source.Token with
              | Ok() ->
                // The stream ended on its own: drop our entry while it is still ours, and release the source.
                clearOwnPushStream pushStreams sid source |> ignore
                source.Dispose()
              | Error reason ->
                // An error the REPLACEMENT caused — this stream was cancelled on purpose (and its source
                // disposed by the replacement) — reports nothing: a same-id reopen would otherwise read as the
                // daemon dying and start a reconnect loop.
                match source.IsCancellationRequested with
                | true -> ()
                | false ->
                  // Clear-and-report only while this stream still OWNS the id: a same-id reopen may have
                  // installed its stream in between, and reporting our death would tear down a live session's
                  // stream for a death it did not have (the removal is value-conditional for the same reason —
                  // see `clearOwnPushStream`). Disposing this source is right either way: the stream is over,
                  // and only the dictionary ENTRY must stay when a newer stream owns it.
                  let stillOurs = clearOwnPushStream pushStreams sid source
                  if stillOurs then
                    source.Cancel()
                    post mailbox (Event.ServerStreamClosed(sid, reason))
                  source.Dispose()
            })
          |> ignore
          match succession with
          // The same id coming back reopens its own stream: nothing about the daemon behind it changed, so the
          // client is not told its lists may have changed.
          | StreamSuccession.Replaces stale when stale <> sid -> for notice in listChangedNotices do stdout.WriteLine notice
          | StreamSuccession.Replaces _
          | StreamSuccession.First -> ()
        | Action.Rehandshake held ->
          // Success is the capture callback, which the mailbox turns into the new session id. A failure is its own
          // event: the requests that waited for the session are answered with the reason.
          match! io.Rehandshake held onSessionId with
          | Ok() -> ()
          | Error reason ->
            Log.warn "[mcp-stdio] re-handshake after the daemon came back failed: %s" reason
            post mailbox (Event.RehandshakeFailed reason)
        | Action.RejectMessage(msg, reason) -> writeRejection stdout msg reason
        | Action.ReportFatal reason -> eprintfn "sagefs mcp: %s" reason
        | Action.TerminateSession sid -> do! io.TerminateSession sid
        | Action.Shutdown -> mailbox.Post Cmd.Stop
      with ex ->
        match action with
        | Action.StartDaemon -> post mailbox (Event.DaemonStartFailed ex.Message)
        | Action.Probe
        | Action.ForwardToDaemon _ -> post mailbox (Event.HttpFailed ex.Message)
        | Action.Rehandshake _ -> post mailbox (Event.RehandshakeFailed ex.Message)
        | Action.OpenPushStream _
        | Action.RejectMessage _
        | Action.ReportFatal _
        | Action.TerminateSession _
        | Action.Shutdown -> eprintfn "sagefs mcp: internal error: %s" ex.Message
    }

  let mailbox =
    MailboxProcessor<Cmd>.Start(fun inbox ->
      let rec loop (state: State) = async {
        let! cmd = inbox.Receive()
        match cmd with
        | Cmd.Stop ->
          let code = match state.Transport with TransportState.Fatal _ -> 1 | _ -> 0
          exitCode.TrySetResult(code) |> ignore
        | Cmd.Ev ev ->
          let state', actions = decide policy state ev
          // `decide` deliberately answers a "still waiting, nothing to do
          // yet" probe result with an EMPTY action list — it's the IO
          // edge's job to keep the clock ticking. Schedule the next probe
          // ourselves, exactly once per unhealthy result, only while still
          // in the race.
          match ev, state'.Transport with
          | Event.ProbeResult false, TransportState.AwaitingDaemon _
          | Event.RehandshakeFailed _, TransportState.AwaitingDaemon _ ->
            // A failed handshake is retried like an unhealthy probe: one interval later, never in a tight loop.
            Task.Run<unit>(fun () ->
              task {
                do! Task.Delay(io.ProbeInterval)
                post inbox Event.Probe
              })
            |> ignore
          | _ -> ()
          let sessionId =
            match state'.Transport with
            | TransportState.Ready sid -> sid
            | TransportState.AwaitingDaemon _
            | TransportState.Rehandshaking _
            | TransportState.Closed
            | TransportState.Fatal _ -> None
          // One `Task.Run` for the WHOLE batch, actions awaited in order —
          // never blocks the mailbox's own `inbox.Receive()` loop (this
          // Task.Run isn't awaited here), but WITHIN the batch, action N+1
          // now starts only once action N has actually finished, threading
          // a live-updated `currentSessionId` through every
          // `ForwardToDaemon` in it. Without this, `drain` releasing several
          // queued messages at once (initialize + notifications/initialized
          // + tools/list, all queued before the daemon answered — exactly
          // what Will's own pipe-everything-in-at-once repro produces) fired
          // them via independent, unordered `Task.Run` calls that ALL
          // captured the SAME stale (None) sessionId snapshot from this one
          // `decide` call, so every request after `initialize` still went
          // out with no session header — the session-id race one level up
          // from the single-message case `Io.Forward`'s doc comment covers.
          match actions with
          | [] -> ()
          | _ ->
            Task.Run<unit>(fun () ->
              task {
                let mutable currentSessionId = sessionId
                for action in actions do
                  do! performAsync inbox currentSessionId (fun sid -> currentSessionId <- Some sid; post inbox (Event.SessionIdCaptured sid)) action
              })
            |> ignore
          return! loop state'
      }
      loop McpBridge.initial)

  Task.Run<unit>(fun () -> io.PumpStdin(post mailbox)) |> ignore
  post mailbox Event.Probe
  exitCode.Task

/// The arguments that make a bridge the owner of the daemon it starts. The
/// daemon's home port is shared: other agents connect to the same daemon, so
/// its life must not hang on whichever client happened to start it. A daemon on
/// any other port is refused unless it names an owner (or a ttl), so there the
/// bridge is the owner and the daemon goes when its client does. This is the
/// same split `decideCustomPortOwnership` makes on the daemon's side, and
/// `homePort` is that same baseline — the configured port, so a port the user
/// set in the Settings panel is home rather than somebody's temporary daemon.
let ownerArguments (homePort: int) (mcpPort: int) (bridgePid: int) : string list =
  match mcpPort = homePort with
  | true -> []
  | false -> [ "--owner-pid"; string bridgePid ]

/// The daemon-spawn IO edge: start it exactly the way plain `sagefs` does —
/// same executable (or `dotnet SageFs.dll` under the muxer), same args, detached. We never wait on it and never tie
/// its lifetime to ours unless we were asked for a port of our own (see
/// `ownerArguments`). Its own stdout/stderr are redirected and drained to OUR
/// stderr so nothing from it ever reaches our stdout, which is the protocol
/// stream.
let startDaemonProcess (mcpPort: int) : Task<Result<unit, string>> =
  task {
    try
      match McpBridge.daemonSpawnCommand (McpBridge.currentSpawnFacts ()) with
      | McpBridge.DaemonSpawn.MuxerWithoutEntry _ as refused -> return Error (McpBridge.DaemonSpawn.describe refused)
      | McpBridge.DaemonSpawn.Run (exePath, leadingArgs) ->
      let psi =
        ProcessStartInfo(
          exePath,
          WorkingDirectory = Environment.CurrentDirectory,
          UseShellExecute = false,
          RedirectStandardOutput = true,
          RedirectStandardError = true
        )
      // The daemon inherits this process's environment, which holds only what a person set: it works out its own
      // settings snapshot and tier, from the same files. The credentials this bridge sends are the exception: the
      // daemon needs neither, and everything it starts would inherit them, down to the FSI host an eval runs in.
      SageFs.ProcessEnvironment.removeCredentials psi
      // Under the dotnet muxer the first argument is SageFs.dll (`McpBridge.daemonSpawnCommand`).
      leadingArgs |> List.iter psi.ArgumentList.Add
      psi.ArgumentList.Add("--mcp-port")
      psi.ArgumentList.Add(string mcpPort)
      ownerArguments (DaemonPort.configured ()) mcpPort (Process.GetCurrentProcess().Id)
      |> List.iter psi.ArgumentList.Add
      let proc = Process.Start(psi)
      proc.OutputDataReceived.Add(fun e ->
        match e.Data with
        | null -> ()
        | line -> Log.info "[daemon] %s" line)
      proc.ErrorDataReceived.Add(fun e ->
        match e.Data with
        | null -> ()
        | line -> Log.warn "[daemon] %s" line)
      proc.BeginOutputReadLine()
      proc.BeginErrorReadLine()
      return Ok()
    with ex ->
      return Error ex.Message
  }

let private mcpAccept = "application/json, text/event-stream"
let private sessionIdHeader = "Mcp-Session-Id"

/// Split an SSE byte stream into the JSON payload of each event ("data:"
/// lines joined by "\n", per the SSE spec, flushed on the blank line that
/// terminates an event) and hand each one to `onMessage`.
let rec private drainSse (reader: StreamReader) (onMessage: string -> unit) : Task<unit> =
  task {
    let dataLines = ResizeArray<string>()
    let flush () =
      match dataLines.Count with
      | 0 -> ()
      | _ ->
        onMessage (String.Join("\n", dataLines))
        dataLines.Clear()
    let mutable finished = false
    while not finished do
      let! line = reader.ReadLineAsync()
      match line with
      | null ->
        flush ()
        finished <- true
      | "" -> flush ()
      | l when l.StartsWith("data:") -> dataLines.Add(l.Substring(5).TrimStart(' '))
      | _ -> () // event:/id:/retry:/comment lines carry nothing this bridge needs
  }

/// One POST's worth of work, without the healing policy: the raw text the
/// daemon answered with, whether it was a success, and (on a success) whether
/// it was already written to stdout. Kept separate from `forward` so the
/// re-handshake retry below re-enters the IDENTICAL wire path rather than a
/// hand-rolled second copy of it that could drift.
type private PostOutcome =
  /// The daemon answered 2xx; the response has already been written to stdout.
  | Written
  /// The daemon answered non-2xx with this status and body, nothing written.
  | Answered of statusCode: int * body: string

/// POST one JSON-RPC message to the daemon's streamable-HTTP endpoint and
/// write whatever it answers with to stdout — a single JSON object, or an
/// SSE stream carrying one message or several before the daemon closes it.
///
/// `captureSessionId` is called the instant a new `Mcp-Session-Id` response
/// header is read — BEFORE anything is written to stdout. That ordering is
/// load-bearing (issue #138): the caller posts it straight to the bridge's
/// mailbox, and the client cannot possibly produce its next stdin line
/// before it has read the write that follows, so capturing first guarantees
/// the mailbox sees the session id ahead of the request it provokes. Capture
/// after the write (a prior version of this function) makes that ordering a
/// coin flip instead of a guarantee.
let private postOnce
  (client: HttpClient)
  (port: int)
  (emit: string -> unit)
  (captureSessionId: string -> unit)
  (sessionId: string option)
  (msg: RpcMessage)
  : Task<PostOutcome> =
  task {
    use content = new StringContent(rawOf msg, Encoding.UTF8, "application/json")
    use req = new HttpRequestMessage(HttpMethod.Post, sprintf "http://localhost:%d/" port, Content = content)
    req.Headers.Accept.ParseAdd("application/json")
    req.Headers.Accept.ParseAdd("text/event-stream")
    match sessionId with
    | Some sid -> req.Headers.Add(sessionIdHeader, sid)
    | None -> ()
    use! resp = client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead)
    // Capture BEFORE any stdout write below — see this function's doc
    // comment and `Io.Forward`'s.
    match resp.Headers.TryGetValues(sessionIdHeader) with
    | true, values ->
      match Seq.tryHead values with
      | Some sid when Some sid <> sessionId -> captureSessionId sid
      | _ -> ()
    | false, _ -> ()
    match resp.IsSuccessStatusCode with
    | false ->
      let! body = resp.Content.ReadAsStringAsync()
      return Answered(int resp.StatusCode, body)
    | true ->
      let mediaType = resp.Content.Headers.ContentType |> Option.ofObj |> Option.map (fun ct -> ct.MediaType) |> Option.defaultValue ""
      match mediaType with
      | "text/event-stream" ->
        use! stream = resp.Content.ReadAsStreamAsync()
        use reader = new StreamReader(stream)
        do! drainSse reader emit
        return Written
      | _ ->
        let! body = resp.Content.ReadAsStringAsync()
        match String.IsNullOrWhiteSpace body with
        | true -> () // 202 Accepted for a notification/response the client sent — nothing to write
        | false -> emit (body.Trim())
        return Written
  }

/// Run the bridge's own handshake against the daemon: the client's `initialize` parameters (or the empty
/// declaration when none was seen), nothing written to stdout, and the id the daemon minted for it, if it
/// answered with one. Shared by the heal inside `forward` and by the re-handshake after a daemon upgrade, so
/// both mint a session the same way.
let private mintSession (client: HttpClient) (port: int) (heldInitializeParams: string option) : Task<string option> =
  task {
    use content = new StringContent(reHandshakeBodyFor heldInitializeParams, Encoding.UTF8, "application/json")
    use req = new HttpRequestMessage(HttpMethod.Post, sprintf "http://localhost:%d/" port, Content = content)
    req.Headers.Accept.ParseAdd("application/json")
    req.Headers.Accept.ParseAdd("text/event-stream")
    use! resp = client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead)
    return
      match resp.IsSuccessStatusCode, resp.Headers.TryGetValues(sessionIdHeader) with
      | true, (true, values) -> Seq.tryHead values
      | _ -> None
  }

/// The daemon behind this bridge is back: reopen the session it already holds when the SAME process is
/// answering (a transient failure dropped the connection, not the daemon), or mint one when the process is
/// new (an upgrade stopped it, installed, and started again). Either way the id goes to `captureSessionId`
/// with the client's own declaration behind it. An `Error` says what the daemon answered
/// instead, and `run` turns it into `Event.RehandshakeFailed`, which answers the messages that waited for the
/// session. A thrown exception reaches `run`'s own handler and ends the same way.
let rehandshake
  (gate: HealGate)
  (client: HttpClient)
  (port: int)
  (held: HeldSession)
  (captureSessionId: string -> unit)
  (heldInitializeParams: string option)
  : Task<Result<unit, string>> =
  task {
    let answer =
      // The gate, not this id, decides what may be reused: `Reconnect` hands back its newest id under a
      // positively identified incarnation (the bridge may already hold a newer one than this caller did),
      // and `Heal` mints when the bridge never held one. `held` only picks between the two rules.
      match held with
      | HeldSession.Id _ -> gate.Reconnect(fun () -> mintSession client port heldInitializeParams)
      | HeldSession.Never -> gate.Heal(None, fun () -> mintSession client port heldInitializeParams)
    match! answer with
    | Some fresh ->
      captureSessionId fresh
      return Ok()
    | None -> return Error "the daemon did not answer the re-handshake with a session id"
  }

/// POST one JSON-RPC message to the daemon's streamable-HTTP endpoint and
/// write whatever it answers with to stdout — a single JSON object, or an
/// SSE stream carrying one message or several before the daemon closes it.
///
/// `captureSessionId` is called the instant a new `Mcp-Session-Id` response
/// header is read — BEFORE anything is written to stdout. That ordering is
/// load-bearing (issue #138): the caller posts it straight to the bridge's
/// mailbox, and the client cannot possibly produce its next stdin line
/// before it has read the write that follows, so capturing first guarantees
/// the mailbox sees the session id ahead of the request it provokes. Capture
/// after the write (a prior version of this function) makes that ordering a
/// coin flip instead of a guarantee.
///
/// SELF-HEAL. The MCP session lives in the DAEMON'S MEMORY, so any daemon
/// restart (`install-local --force` does it on purpose) destroys it and turns
/// the id the client is still holding into a 404 "Session not found". Before
/// this, that 404 became a `Rejected` and the held id was NEVER cleared, so
/// every later request failed identically for the life of the client process
/// and only a human reloading the MCP server could fix it. Here, exactly that
/// one answer clears the id, re-mints it with a handshake the daemon accepts
/// (never surfaced to the client — it has already handshook), and RE-SENDS
/// this same message under the new id. The client asked one question and is
/// owed one answer, so the re-send is what makes this "one call pays the
/// cost" rather than "the next call, if the client is feeling lucky".
///
/// Nothing else retries. A 400 is the daemon's real answer about THIS request
/// and reaches the client verbatim; a transport failure is not this
/// function's business at all (it is `Unreachable`, which `decide` turns into
/// a probe/`StartDaemon` cycle — see `Io.StartDaemon`). Only the narrow
/// `isSessionInvalid` answer is healed, and only once.
///
/// `emit` is handed each JSON-RPC message the daemon answers with, one call per message. The stdio bridge passes
/// its stdout writer, so the client reads them as they come; `sagefs call` passes a collector and reads the
/// answer to the request it sent. Both get the capture-before-emit ordering and the heal, because both are this
/// function.
let forwardWith
  (gate: HealGate)
  (client: HttpClient)
  (port: int)
  (emit: string -> unit)
  (captureSessionId: string -> unit)
  (sessionId: string option)
  (heldInitializeParams: string option)
  (msg: RpcMessage)
  : Task<Result<unit, ForwardError>> =
  // Whichever path mints an id (the client's own handshake, a heal, a re-handshake), the gate hears of it, so a heal
  // that finds a newer id than the one it was refused under takes that instead of minting another. The
  // incarnation is captured when the request starts: a response that arrives after a probe has observed a new
  // daemon belongs to the old one and must not become reusable there.
  let operationIncarnation = gate.CurrentIncarnation
  let captureSessionId (sessionId: string) : unit =
    gate.NoteFrom(operationIncarnation, sessionId)
    captureSessionId sessionId
  task {
    try
      let! outcome = postOnce client port emit captureSessionId sessionId msg
      match outcome with
      | Written -> return Ok()
      | Answered(statusCode, body) ->
        match sessionId, isSessionInvalid statusCode body with
        | Some stale, true ->
          // The held id is stale. Clear it, mint a replacement, and re-send.
          // The handshake is the BRIDGE's own: it is never written to stdout,
          // because the client already completed one and must not be handed a
          // second `initialize` result it did not ask for. Its params are the
          // client's, though, or the new session starts with fewer rights than
          // the client declared and nothing says so.
          Log.warn "[mcp-stdio] daemon no longer knows session %A (it restarted); re-running the handshake and re-sending this request" sessionId
          let! freshSid = gate.Heal(Some stale, fun () -> mintSession client port heldInitializeParams)
          match freshSid with
          | Some fresh ->
            // Captured before the re-send below, and before anything that
            // could write to stdout — the same #138 ordering, unchanged.
            captureSessionId fresh
            let! retry = postOnce client port emit captureSessionId (Some fresh) msg
            match retry with
            | Written -> return Ok()
            | Answered(code, retryBody) ->
              return Error(ForwardError.Rejected(sprintf "the daemon still rejected this request (HTTP %d) after the session was replaced: %s — run 'sagefs check' and quote this answer if it keeps happening" code retryBody))
          | None ->
            return Error(ForwardError.SessionInvalid "the daemon did not answer the re-handshake with a fresh session id; run 'sagefs check' to see what the daemon is doing")
        | _ ->
          let nextStep =
            if isMissingSessionHeader statusCode body then
              "send your own `initialize` first — the daemon accepts no request before a session exists"
            else "run 'sagefs check' if the daemon itself looks unhealthy"
          return
            Error(
              ForwardError.Rejected(
                sprintf "the daemon rejected this request (HTTP %d): %s — it reached the daemon and came back refused; %s" statusCode body nextStep
              )
            )
    with
    | :? TaskCanceledException as ex when (ex.InnerException :? TimeoutException) ->
      // `HttpClient.Timeout` ran out: the daemon did not answer within this client's own deadline. Nothing says
      // it is gone.
      return Error(ForwardError.TimedOut(sprintf "no answer within %gs; the daemon may still be working on it — ask again, and run 'sagefs check' if it never answers" client.Timeout.TotalSeconds))
    | ex -> return Error(ForwardError.Unreachable ex.Message)
  }

/// `forwardWith` for a caller that has no other request in flight to share a heal with (`sagefs call`).
let forward
  (client: HttpClient)
  (port: int)
  (emit: string -> unit)
  (captureSessionId: string -> unit)
  (sessionId: string option)
  (heldInitializeParams: string option)
  (msg: RpcMessage)
  : Task<Result<unit, ForwardError>> =
  forwardWith (HealGate()) client port emit captureSessionId sessionId heldInitializeParams msg

/// The long-lived GET stream for server-initiated messages (notifications,
/// server-to-client requests) not tied to any one POST. Runs until it
/// errors or the process exits; an error here means the daemon died or
/// dropped the connection mid-session, so the caller feeds it back as
/// `Event.HttpFailed`.
let openServerStream
  (client: HttpClient)
  (port: int)
  (stdout: StdoutWriter)
  (sessionId: string)
  (cancel: CancellationToken)
  : Task<Result<unit, string>> =
  task {
    try
      use req = new HttpRequestMessage(HttpMethod.Get, sprintf "http://localhost:%d/" port)
      req.Headers.Accept.ParseAdd("text/event-stream")
      req.Headers.Add(sessionIdHeader, sessionId)
      use! resp = client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancel)
      // A read parked on a quiet stream does not see the token, so the response is closed when it is cancelled.
      use _closeOnCancel = cancel.Register(fun () -> resp.Dispose())
      match resp.IsSuccessStatusCode with
      | false ->
        let! body = resp.Content.ReadAsStringAsync()
        return Error(sprintf "server stream answered %d: %s" (int resp.StatusCode) body)
      | true ->
        use! stream = resp.Content.ReadAsStreamAsync()
        use reader = new StreamReader(stream)
        do! drainSse reader stdout.WriteLine
        // A normal close of a supposedly-forever stream, mid-session, is
        // exactly the "daemon died" scenario.
        return Error "server stream closed"
    with ex ->
      match cancel.IsCancellationRequested with
      | true -> return Error "the stream was replaced by a newer session's"
      | false -> return Error ex.Message
  }

let terminateSession (client: HttpClient) (port: int) (sessionId: string) : Task<unit> =
  task {
    try
      use req = new HttpRequestMessage(HttpMethod.Delete, sprintf "http://localhost:%d/" port)
      req.Headers.Add(sessionIdHeader, sessionId)
      use! _resp = client.SendAsync(req)
      ()
    with ex ->
      Log.warn "[mcp-stdio] session termination request failed: %s" ex.Message
  }

/// Read stdin line by line and post each message as an `Event.StdinLine`, then
/// `Event.StdinClosed` on EOF. A blank line is not a message (JSON-RPC over
/// stdio never sends one), so alone it is skipped; inside an unfinished line it is
/// kept, because a string that carries a literal newline may carry a blank one.
/// `McpBridge.acceptLine` decides what each line completed (issue #164).
let pumpStdin (post: Event -> unit) : Task<unit> =
  task {
    let mutable finished = false
    let mutable state = LineState.Idle
    while not finished do
      let! line = Console.In.ReadLineAsync()
      match line with
      | null ->
        for message in closeInput state do post (Event.StdinLine message)
        post Event.StdinClosed
        finished <- true
      | raw ->
        let next, messages = acceptLine state raw
        state <- next
        for message in messages do post (Event.StdinLine message)
  }

/// Entry point for `sagefs mcp`. Blocks until stdin closes (or the bridge
/// gives up), returns the process exit code.
let runMcpStdio (mcpPort: int) : Task<int> =
  task {
    let stdout = openStdout ()
    use client = new HttpClient(Timeout = Timeouts.workerHttpRequest)
    // A member token for this run (`mint_member`), when the process that started `sagefs mcp` set one. It
    // goes in the HTTP header of every request the bridge makes, so it never appears in a JSON-RPC
    // message, in the bridge's rejection log, or in anything the model reads. One bridge is one run, so
    // one connection-wide header is the right grain here.
    match Capability.CapabilityTransport.headerFromEnvironment Environment.GetEnvironmentVariable with
    | Some(name, value) -> client.DefaultRequestHeaders.Add(name, value)
    | None -> ()
    // This bridge's client key: 256 random bits made once, here, and sent on every request the bridge makes for as long as the
    // process lives, including the ones after it re-initializes against a daemon that came back. The daemon names the member
    // after the key, so a reconnect or a daemon upgrade leaves the same client the same member, and a second bridge (another
    // client) has a key of its own and is its own member. Like the token, it travels in a header and never in a message.
    client.DefaultRequestHeaders.Add(MemberTable.ClientKey.headerName, MemberTable.ClientKey.generate ())
    // The daemon's operator credential, when the process that started `sagefs mcp` set one (#181). It goes in the standard
    // Authorization header the same way, so a conductor that holds it is listed the full tool list under TokenRequired.
    match Capability.CapabilityTransport.operatorHeaderFromEnvironment Environment.GetEnvironmentVariable with
    | Some(name, value) -> client.DefaultRequestHeaders.Add(name, value)
    | None -> ()
    // What the CLIENT declared in its own `initialize`. The bridge forwards
    // that message once; every later heal re-declares it, because the daemon
    // reads capabilities out of `initialize`, and a fresh session that omitted
    // them would silently hold fewer rights than the client asked for while
    // nothing said anything had changed. Held per bridge rather than at module
    // scope: two bridges in one process, which is exactly what the tests run,
    // must not share a declaration.
    let heldInitializeParams = ref (None: string option)
    // One gate for the life of this bridge: every request that is refused under a stale id shares one heal.
    let healGate = HealGate()
    let io: Io =
      { Probe =
          fun () ->
            task {
              let! info = DaemonState.probeDaemonHttpAsync mcpPort
              match info with
              | Some daemon -> healGate.Observe(DaemonIncarnation.ofInfo daemon)
              | None -> ()
              return info.IsSome
            }
        StartDaemon = fun () -> startDaemonProcess mcpPort
        Forward =
          fun captureSessionId sessionId msg ->
            match initializeParamsOf msg with
            | Some declared -> heldInitializeParams.Value <- Some declared
            | None -> ()
            forwardWith healGate client mcpPort stdout.WriteLine captureSessionId sessionId heldInitializeParams.Value msg
        OpenServerStream = openServerStream client mcpPort stdout
        Rehandshake = fun stale captureSessionId -> rehandshake healGate client mcpPort stale captureSessionId heldInitializeParams.Value
        TerminateSession = terminateSession client mcpPort
        PumpStdin = pumpStdin
        ProbeInterval = Timeouts.stdioBridgeProbeInterval }
    return! run defaultPolicy io stdout
  }
