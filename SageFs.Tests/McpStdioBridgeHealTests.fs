/// The stdio bridge used to be unable to recover from a daemon restart.
///
/// The MCP session lives in the DAEMON'S MEMORY. `install-local --force`
/// restarts the daemon on purpose so a new build is served, which destroys
/// that session and turns the `Mcp-Session-Id` the bridge was still holding
/// into a 404 "Session not found" (measured: 200 before the restart, 404
/// after). `forward` turned that 404 into `ForwardError.Rejected` and NEVER
/// cleared the held id, so every later request failed identically for the
/// life of the client process — the fix this suite pins.
///
/// The subject is the REAL `McpStdioBridge.forward` over a REAL HTTP socket.
/// The stub daemon below is not a fiction: it speaks the same
/// streamable-HTTP shape the SDK's `StreamableHttpHandler` produces, verified
/// against the running daemon — 2xx carries an `Mcp-Session-Id` header and an
/// `text/event-stream` body, while the unknown-session answer is a bare 404
/// with `{"error":{"code":-32001,"message":"Session not found"}}` and NO
/// session header. That is the exact byte shape the classifier keys on, so a
/// stub that answered anything else could not make the test pass.
module SageFs.Tests.McpStdioBridgeHealTests

open System
open System.Collections.Concurrent
open System.IO
open System.Net
open System.Net.Http
open System.Net.Sockets
open System.Text
open System.Threading
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open SageFs.McpBridge

/// The header the SDK mints the session id under, and the id this stub hands out.
let sessionIdHeaderName = "Mcp-Session-Id"
let mintedSessionId = "sid-stub-1"

/// A stub daemon on a real loopback socket. `answer` decides every response
/// from the session id the request carries, so the "restart" is modelled by
/// the stub genuinely forgetting an id — not by a canned counter.
type StubDaemon(answer: int -> string option -> int * string) =
  let requests = ConcurrentQueue<string * string option>()
  let listener = new HttpListener()
  let port = StubDaemon.reservePort ()

  do
    // The bridge posts to `http://localhost:<port>/`, so the stub MUST bind the name it
    // will be reached by. Binding `127.0.0.1` while the client dials `localhost` fails
    // whenever `localhost` resolves to `::1` first — and the symptom is a bare
    // `<h1>Not Found</h1>` from some OTHER listener, which reads like the daemon answering
    // and quietly invalidates every case in this file.
    listener.Prefixes.Add(sprintf "http://localhost:%d/" port)
    listener.Start()
    Task.Run(fun () -> StubDaemon.serve listener requests answer) |> ignore

  member _.Port = port
  member _.Requests = requests
  member _.Stop() = try listener.Stop() with _ -> ()

  static member reservePort () =
    let probe = new TcpListener(IPAddress.Loopback, 0)
    probe.Start()
    let port = (probe.LocalEndpoint :?> IPEndPoint).Port
    probe.Stop()
    port

  static member private serve
    (listener: HttpListener)
    (requests: ConcurrentQueue<string * string option>)
    (answer: int -> string option -> int * string)
    : unit =
    while listener.IsListening do
      try
        let ctx = listener.GetContext()
        use reader = new StreamReader(ctx.Request.InputStream)
        let body = reader.ReadToEnd()
        let sid = ctx.Request.Headers.[sessionIdHeaderName] |> Option.ofObj
        requests.Enqueue(body, sid)
        let (status, text) = answer requests.Count sid
        let bytes = Encoding.UTF8.GetBytes text
        ctx.Response.StatusCode <- status
        if status < 300 then ctx.Response.Headers.[sessionIdHeaderName] <- mintedSessionId
        ctx.Response.ContentLength64 <- int64 bytes.Length
        ctx.Response.OutputStream.Write(bytes, 0, bytes.Length)
        ctx.Response.Close()
      with _ -> ()

/// The literal bytes the real daemon answers with for an id it has never
/// minted — captured from a live `curl` against 37749, not invented.
let private sessionNotFoundBody =
  """{"error":{"code":-32001,"message":"Session not found"},"id":"","jsonrpc":"2.0"}"""

let private okBody id =
  sprintf "event: message\ndata: {\"result\":{\"id\":%d,\"session\":\"%s\"}}\n\n" id mintedSessionId

/// Reserve a port, run `body`, and make sure the listener is torn down even
/// when the assertion inside `body` throws.
///
/// Returns a `Task`, because every caller is inside a `testTask` computation
/// expression and `let!` binds this one. Returning `unit` from an async-shaped
/// call site is the mismatch the compiler was reporting.
let withStubDaemon (answer: int -> string option -> int * string) (body: StubDaemon -> Task<unit>) : Task<unit> =
  task {
    let daemon = StubDaemon(answer)
    try
      do! body daemon
    finally
      daemon.Stop ()
  }

/// A peer on a real loopback socket that accepts a connection and never answers it. `body` gets its port and the
/// task that completes when a connection arrives.
let withSilentPeer (body: int -> Task<TcpClient> -> Task<unit>) : Task<unit> =
  task {
    let silent = new TcpListener(IPAddress.Loopback, 0)
    silent.Start()
    try
      do! body (silent.LocalEndpoint :?> IPEndPoint).Port (silent.AcceptTcpClientAsync())
    finally
      silent.Stop()
  }

/// Records the moment of every write reaching the underlying stream, so a test
/// can put client-visible writes and session-id captures on ONE timeline. It
/// sits under a real `StdoutWriter`, so what is recorded is the production
/// framing rather than a reimplementation of it.
type private RecordingStream(timeline: ResizeArray<string>) =
  inherit MemoryStream()

  override _.Write(buffer: byte[], offset: int, count: int) =
    timeline.Add "write"
    base.Write(buffer, offset, count)

/// A production `StdoutWriter` over a `RecordingStream`.
let recordingWriter (timeline: ResizeArray<string>) =
  let stream = new RecordingStream(timeline)
  new SageFs.Server.McpStdioBridge.StdoutWriter(stream)

[<Tests>]
let tests =
  testList "The stdio bridge heals across a daemon restart" [

    testTask "a re-handshake for a bridge that never captured a session mints one without a session header" {
      do!
        withStubDaemon
          (fun _ sid ->
            match sid with
            | None -> 200, okBody 1
            | Some _ -> 400, "a bridge with no session must not invent one")
          (fun daemon ->
            task {
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let captured = ConcurrentQueue<string>()
              let! result =
                SageFs.Server.McpStdioBridge.rehandshake
                  (SageFs.Server.McpStdioBridge.HealGate())
                  client
                  daemon.Port
                  HeldSession.Never
                  captured.Enqueue
                  None
              result |> Expect.equal "the mint succeeded" (Ok())
              captured |> Seq.toList |> Expect.equal "the bridge captured the minted id" [ mintedSessionId ]
              daemon.Requests |> Seq.length |> Expect.equal "one handshake was sent" 1
            })
    }

    testTask "WHY — a stale session id costs the client ONE re-send, not the rest of the process: the bridge clears it, re-mints it, and re-sends the same request under the new one" {
      // The stub forgets every id it is asked about UNTIL the client re-sends
      // under a freshly minted one — the shape of a daemon that restarted and
      // has no memory of the old session. Without the fix, the second POST
      // never happens and the client is left holding a dead id.
      let mutable sawFreshResend = false
      do!
        withStubDaemon
          (fun count sid ->
            match sid with
            | None -> 200, okBody 1 // the re-handshake: mints a fresh id
            | Some s when s = mintedSessionId && count >= 3 ->
                sawFreshResend <- true
                200, okBody 2
            | Some _ -> 404, sessionNotFoundBody)
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let msg =
                RpcMessage.Request(
                  RpcId.N 2L,
                  "tools/call",
                  """{"jsonrpc":"2.0","id":2,"method":"tools/call","params":{"name":"get_daemon_status"}}"""
                )
              // Forward under a session id the daemon has never heard of.
              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add (Some "sid-from-the-old-daemon") None msg
              result |> Expect.equal "the bridge healed the restart in place — the client's one request got its answer" (Ok())
              let written = Encoding.UTF8.GetString(stdoutStream.ToArray())
              written
              |> Expect.stringContains "the real answer reached stdout" "\"result\""
              sawFreshResend |> Expect.isTrue "the SAME request was re-sent under the freshly minted session id"
              captured
              |> Seq.toList
              |> Expect.equal "exactly one session id was captured: the one the re-handshake minted" [ mintedSessionId ]
              daemon.Requests
              |> Seq.toList
              |> List.map fst
              |> List.exists (fun b -> b.Contains "rehandshake")
              |> Expect.isTrue "the bridge ran the handshake itself, because the client (correctly) never will"
              // The client's stream must never see the re-handshake result.
              written.Contains "rehandshake"
              |> Expect.isFalse "the bridge's own handshake is not something the client asked for"
            })
    }

    testTask "a 400 is the daemon's real answer about THIS request, so it reaches the client untouched" {
      let mutable postCount = 0

      do!
        withStubDaemon
          (fun _ _ ->
            postCount <- postCount + 1
            400, """{"error":{"code":-32000,"message":"Bad Request: Mcp-Session-Id header is required"}}""")
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let msg = RpcMessage.Request(RpcId.N 2L, "tools/call", """{"jsonrpc":"2.0","id":2,"method":"tools/call"}""")

              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add (Some "sid-1") None msg

              match result with
              | Error(SageFs.Server.McpStdioBridge.ForwardError.Rejected reason) ->
                reason
                |> Expect.stringContains "the daemon's own words reach the caller" "Mcp-Session-Id header is required"
                reason
                |> Expect.stringContains
                     "the next step for a request that came before the handshake is the handshake itself"
                     "send your own `initialize` first"
              | other -> failtestf "a 400 must be a Rejected, not a heal: %A" other

              postCount
              |> Expect.equal "no retry — a rejected request is the daemon's answer, not a bridge failure" 1

              captured |> Expect.isEmpty "the held session id is untouched: the daemon is not the problem here"

              Encoding.UTF8.GetString(stdoutStream.ToArray())
              |> Expect.equal "nothing was written to the client's stream" ""
            })
    }

    testTask "a 400 that is about THIS request points at the daemon, not the client's handshake ordering" {
      do!
        withStubDaemon
          (fun _ _ -> 400, """{"error":{"code":-32000,"message":"Bad Request: unknown tool 'nope'"}}""")
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let msg = RpcMessage.Request(RpcId.N 2L, "tools/call", """{"jsonrpc":"2.0","id":2,"method":"tools/call"}""")
              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add (Some "sid-1") None msg
              match result with
              | Error(SageFs.Server.McpStdioBridge.ForwardError.Rejected reason) ->
                reason |> Expect.stringContains "the daemon's own words reach the caller" "unknown tool 'nope'"
                reason |> Expect.stringContains "the next step for a real rejection is the daemon check" "sagefs check"
                reason.Contains "initialize` first"
                |> Expect.isFalse "a rejection about the request is not the client's handshake ordering"
              | other -> failtestf "a 400 must be a Rejected: %A" other
            })
    }

    testTask "a request whose arguments carry a literal newline is ANSWERED, because the client is waiting for that id" {
      // JSON forbids a literal newline inside a string, and a client that writes one anyway (a tool
      // call whose argument string ends in a newline) sends a message the bridge cannot parse. The
      // bridge reads stdio line by line, so what it sees is the FIRST line of that message — which
      // still carries the id and the method, just not as valid JSON. Before this the bridge could
      // only log it to stderr, the client waited for an answer that never came, and the caller read
      // the silence as "no answer" (issue #164).
      let sent = "{\"jsonrpc\":\"2.0\",\"id\":7,\"method\":\"tools/call\",\"params\":{\"name\":\"send_fsharp_code\",\"arguments\":{\"code\":\"let x = 1\n\"}}}"
      let whatTheBridgeReads = sent.Split('\n').[0]

      // 1. The message keeps its identity: the id is dug out of the text that will not parse.
      let parsed = SageFs.McpBridge.parseRpcMessage whatTheBridgeReads
      match parsed with
      | RpcMessage.Request(RpcId.N 7L, "tools/call", _) -> ()
      | other -> failtestf "a message that does not parse must keep its id and method, or the client is never answered: %A" other

      // 2. The daemon is asked about it, and its refusal is what the client hears.
      do!
        withStubDaemon
          (fun _ _ -> 400, """{"error":{"code":-32000,"message":"Bad Request: the request body could not be read"}}""")
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)

              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add (Some "sid-1") None parsed

              match result with
              | Error(SageFs.Server.McpStdioBridge.ForwardError.Rejected reason) ->
                reason
                |> Expect.stringContains "the daemon's own words reach the caller" "could not be read"
              | other -> failtestf "a 400 must be a Rejected, not a heal: %A" other

              // 3. And the client gets an answer, against the request's own id.
              SageFs.Server.McpStdioBridge.writeRejection stdout parsed "the daemon refused it"
              let written = Encoding.UTF8.GetString(stdoutStream.ToArray())
              written
              |> Expect.stringContains "the client is told which id is answered" "\"id\":7"
              written
              |> Expect.stringContains "and the answer is a JSON-RPC error, not a result" "\"error\""
            })
    }

    testTask "only the exact unknown-session 404 is healed: a 404 with any other body still reaches the client" {
      do!
        withStubDaemon
          (fun _ _ ->
            404, """{"error":{"code":-32000,"message":"No discovered tests matched the explicit run filters"}}""")
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let msg = RpcMessage.Request(RpcId.N 2L, "tools/call", """{"jsonrpc":"2.0","id":2,"method":"tools/call"}""")

              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add (Some "sid-1") None msg

              match result with
              | Error(SageFs.Server.McpStdioBridge.ForwardError.Rejected _) -> ()
              | other -> failtestf "an unrelated 404 must not be mistaken for a stale session: %A" other

              captured |> Expect.isEmpty "no id was minted, so nothing was cleared"
            })
    }

    testTask "a request forwarded with NO session id is never healed, because there was no stale id to clear" {
      // The retry is only ever earned by holding a stale id. Without one the
      // 404 is the daemon's answer and there is nothing for the bridge to fix.
      let mutable postCount = 0

      do!
        withStubDaemon
          (fun _ _ ->
            postCount <- postCount + 1
            404, sessionNotFoundBody)
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let msg = RpcMessage.Request(RpcId.N 2L, "tools/call", """{"jsonrpc":"2.0","id":2,"method":"tools/call"}""")

              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add None (None: string option) msg

              match result with
              | Error(SageFs.Server.McpStdioBridge.ForwardError.Rejected _) -> ()
              | other -> failtestf "expected the daemon's own rejection to be reported: %A" other

              postCount |> Expect.equal "one POST — there was no session id to heal" 1
            })
    }

    testTask "the new session id is captured BEFORE anything is written to stdout, so issue #138's ordering cannot come back through the healing path" {
      // #138 is exactly this ordering, and the healing path is a second place
      // it could be got wrong. Record capture and write into ONE list: if a
      // capture ever lands after a write, the client can beat it and the next
      // request goes out with no session id.
      let timeline = ResizeArray<string>()
      let mutable postCount = 0

      do!
        withStubDaemon
          (fun _ sid ->
            postCount <- postCount + 1
            match sid with
            | None -> 200, okBody 1
            | Some _ when postCount >= 3 -> 200, okBody 2
            | Some _ -> 404, sessionNotFoundBody)
          (fun daemon ->
            task {
              let stdout = recordingWriter timeline
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let msg = RpcMessage.Request(RpcId.N 2L, "tools/call", """{"jsonrpc":"2.0","id":2,"method":"tools/call"}""")

              let! result =
                SageFs.Server.McpStdioBridge.forward
                  client
                  daemon.Port
                  stdout.WriteLine
                  (fun sid -> timeline.Add(sprintf "capture:%s" sid))
                  (Some "stale")
                  None
                  msg

              result |> Expect.equal "the heal succeeded" (Ok())

              timeline
              |> Seq.toList
              |> Expect.equal "every capture precedes every client-visible write" [ "capture:sid-stub-1"; "write" ]
            })
    }

    testTask "WHY — a daemon that does not answer within the client's own deadline is a TimedOut, not an outage: nothing says it is gone or that the session is stale" {
      // A peer that accepts the connection and never answers: the deadline is the only thing that ends the request.
      do!
        withSilentPeer (fun port accepted ->
          task {
            use stdoutStream = new MemoryStream()
            let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
            use client = new HttpClient(Timeout = TestTimeouts.clientDeadlineShort)
            let msg = RpcMessage.Request(RpcId.N 2L, "tools/call", """{"jsonrpc":"2.0","id":2,"method":"tools/call"}""")

            let! result = SageFs.Server.McpStdioBridge.forward client port stdout.WriteLine ignore (Some "sid-1") None msg

            match result with
            | Error(SageFs.Server.McpStdioBridge.ForwardError.TimedOut reason) ->
              reason |> Expect.stringContains "the reason says the daemon did not answer" "answer"
            | other -> failtestf "a slow answer must be TimedOut, not Unreachable or a rejection: %A" other
            accepted.IsCompleted |> Expect.isTrue "the request did reach the peer, so the deadline ended it"
          })
    }

    testTask "WHY — two requests refused under the same stale id mint ONE session between them, because a second heal takes what the first minted" {
      do!
        withStubDaemon
          (fun _ sid ->
            match sid with
            | Some held when held = mintedSessionId -> 200, okBody 1
            | Some _ -> 404, sessionNotFoundBody
            | None -> 200, okBody 0)
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ConcurrentQueue<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let gate = SageFs.Server.McpStdioBridge.HealGate()
              let send (id: int) =
                let msg = RpcMessage.Request(RpcId.N(int64 id), "tools/call", sprintf """{"jsonrpc":"2.0","id":%d,"method":"tools/call"}""" id)
                SageFs.Server.McpStdioBridge.forwardWith gate client daemon.Port stdout.WriteLine captured.Enqueue (Some "stale") None msg

              let! results = Task.WhenAll [| send 1; send 2 |]

              results |> Array.forall ((=) (Ok())) |> Expect.isTrue "both requests were answered"
              daemon.Requests
              |> Seq.filter (fun (body, _) -> body.Contains "\"method\":\"initialize\"")
              |> Seq.length
              |> Expect.equal "the daemon was asked for one session, not one per request" 1
            })
    }

    testTask "a re-handshake after a daemon restart ignores an id the gate learned from the dead daemon" {
      do!
        withStubDaemon
          (fun _ sid ->
            match sid with
            | None -> 200, okBody 1
            | Some _ -> 400, "the new daemon knows no session from the old process")
          (fun daemon ->
            task {
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let captured = ConcurrentQueue<string>()
              let gate = SageFs.Server.McpStdioBridge.HealGate()
              let oldDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
              let newDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(202, 2000L)
              gate.Observe oldDaemon
              gate.NoteFrom(oldDaemon, "s1-from-the-dead-daemon")
              gate.Observe newDaemon
              let! result =
                SageFs.Server.McpStdioBridge.rehandshake
                  gate
                  client
                  daemon.Port
                  (HeldSession.Id "s0-held-by-the-bridge")
                  captured.Enqueue
                  None
              result |> Expect.equal "the re-handshake minted on the new daemon" (Ok())
              captured |> Seq.toList |> Expect.equal "the captured id came from the new daemon" [ mintedSessionId ]
              daemon.Requests
              |> Seq.filter (fun (body, _) -> body.Contains "\"method\":\"initialize\"")
              |> Seq.length
              |> Expect.equal "the stale gate entry was not reused, so the new daemon was asked" 1
            })
    }

    testTask "a re-handshake for a bridge that never held a session id mints, even if the gate remembers an older id" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      gate.NoteFrom(SageFs.Server.McpStdioBridge.DaemonIncarnation.Unobserved, "a-session-the-old-daemon-knew")
      let mutable mints = 0
      let! minted =
        gate.Heal(None, fun () ->
          mints <- mints + 1
          Task.FromResult(Some "fresh"))
      minted |> Expect.equal "the new session is used" (Some "fresh")
      mints |> Expect.equal "there was no stale id to compare against, so nothing was reused" 1
    }

    testTask "WHY — a capture that arrives after a probe saw a new daemon is dropped, so the dead daemon's id can never be reused on the new one" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let oldDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      let newDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(202, 2000L)
      gate.Observe oldDaemon
      gate.NoteFrom(oldDaemon, "s1-from-the-old-daemon")
      gate.Observe newDaemon
      // An answer to a request that started under the OLD daemon arrives now.
      gate.NoteFrom(oldDaemon, "s2-also-from-the-old-daemon")
      let mutable mints = 0
      let! healed =
        gate.Heal(Some "s1-from-the-old-daemon", fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s3-minted-on-the-new-daemon"))
      healed |> Expect.equal "the id minted on the new daemon is what is retried" (Some "s3-minted-on-the-new-daemon")
      mints |> Expect.equal "neither old id was reused, because neither belongs to the new daemon" 1
    }

    testTask "WHY — a capture from the current incarnation IS reused, so two refused requests still share one mint" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let daemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      gate.Observe daemon
      gate.NoteFrom(daemon, "s1-from-this-daemon")
      let mutable mints = 0
      let! healed =
        gate.Heal(Some "s0-refused", fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s9-never-needed"))
      healed |> Expect.equal "the id already held for this daemon is taken" (Some "s1-from-this-daemon")
      mints |> Expect.equal "no second session was minted" 0
    }

    testCase "the classifier only fires on the daemon's exact unknown-session answer" <| fun _ ->
      // The production predicate, over the shapes that must and must not heal.
      [ 404, sessionNotFoundBody, true
        404, """{"error":{"code":-32001,"message":"Session not found"}}""", true
        400, sessionNotFoundBody, false // wrong status: a bad request, not a stale id
        404, """{"error":{"code":-32001,"message":"Forbidden"}}""", false // wrong message
        404, """{"error":{"code":-32000,"message":"Session not found"}}""", false // wrong code
        404, "Not Found", false // an HTML 404 from something that is not the MCP endpoint
        500, sessionNotFoundBody, false // a server fault is not a stale session
        200, sessionNotFoundBody, false // a 2xx carrying that text is not a 404 at all
      ]
      |> List.iter (fun (status, body, expected) ->
        SageFs.Server.McpStdioBridge.isSessionInvalid status body
        |> Expect.equal (sprintf "status %d with %s" status body) expected)

    testCase "the missing-header classifier only fires on the daemon's own requirement" <| fun _ ->
      [ 400, """{"error":{"code":-32000,"message":"Bad Request: Mcp-Session-Id header is required"}}""", true
        400, """{"error":{"code":-32000,"message":"Bad Request: unknown tool 'nope'"}}""", false // a 400 about the request, not the handshake ordering
        404, """{"error":{"code":-32000,"message":"Bad Request: Mcp-Session-Id header is required"}}""", false // wrong status
        200, "Mcp-Session-Id header is required", false // a 2xx is no complaint at all
      ]
      |> List.iter (fun (status, body, expected) ->
        SageFs.Server.McpStdioBridge.isMissingSessionHeader status body
        |> Expect.equal (sprintf "status %d with %s" status body) expected)

    testCase "WHY — an incarnation is observed, never invented: a daemon that reports no start time maps to Unobserved, so the reader's clock can never make one daemon look like two" <| fun _ ->
      let info startedAt : SageFs.DaemonInfo =
        { Pid = 42
          Port = 37749
          DashboardPort = 37750
          StartedAt = startedAt
          WorkingDirectory = "/tmp"
          Version = "0.6.900"
          ApiVersion = None
          SessionCount = None
          ComponentFailures = [] }
      SageFs.Server.McpStdioBridge.DaemonIncarnation.ofInfo
        (info (SageFs.DaemonStart.NotReported SageFs.UnreportedStart.NoField))
      |> Expect.equal "no reported start means no identity; nothing fills the gap"
           SageFs.Server.McpStdioBridge.DaemonIncarnation.Unobserved
      let at = DateTime(2026, 12, 8, 3, 0, 0, DateTimeKind.Utc)
      SageFs.Server.McpStdioBridge.DaemonIncarnation.ofInfo (info (SageFs.DaemonStart.Reported at))
      |> Expect.equal "the pid and the start the daemon reported are the identity"
           (SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(42, at.Ticks))

    testTask "WHY — a probe that observes a new daemon while the mint is on the wire drops the stamp, so the old incarnation's mint can never be reused on the new one" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let oldDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      let newDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(202, 2000L)
      gate.Observe oldDaemon
      gate.NoteFrom(oldDaemon, "s0-refused")
      let mutable mints = 0
      let! first =
        gate.Heal(Some "s0-refused", fun () ->
          task {
            // The daemon restarts while the mint request is in flight.
            gate.Observe newDaemon
            mints <- mints + 1
            return Some "s9-minted-under-the-old-incarnation"
          })
      first |> Expect.equal "the caller still gets what the mint returned" (Some "s9-minted-under-the-old-incarnation")
      let! second =
        gate.Heal(Some "s0-refused", fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s10-minted-on-the-new-daemon"))
      second |> Expect.equal "the new incarnation's heal mints instead of reusing" (Some "s10-minted-on-the-new-daemon")
      mints |> Expect.equal "the first mint never became reusable on the new daemon" 2
    }

    testTask "WHY — a reconnect to the daemon that minted the held id reopens that id: a transient failure must not orphan a live session behind a new one" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let daemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      gate.Observe daemon
      gate.NoteFrom(daemon, "s0-held-by-the-bridge")
      let mutable mints = 0
      let! reused =
        gate.Reconnect(fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s9-never-needed"))
      reused |> Expect.equal "the id this daemon minted comes back" (Some "s0-held-by-the-bridge")
      mints |> Expect.equal "nothing was minted: the session is still live on the daemon answering" 0
    }

    testTask "WHY — a reconnect against a restarted daemon mints, because the id it holds belongs to a process that is gone" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let oldDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      let restarted = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(202, 2000L)
      gate.Observe oldDaemon
      gate.NoteFrom(oldDaemon, "s0-from-the-dead-process")
      gate.Observe restarted
      let mutable mints = 0
      let! minted =
        gate.Reconnect(fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s1-on-the-new-process"))
      minted |> Expect.equal "the new process's session is used" (Some "s1-on-the-new-process")
      mints |> Expect.equal "the dead process's id is never reopened" 1
    }

    testTask "WHY — a reconnect adopts the newer id a concurrent heal minted on the SAME daemon, instead of minting a second session beside it" {
      // The bridge held an older id when the re-handshake was queued, and a heal minted s1 on this daemon
      // before it ran. Minting a third session would leave one orphaned behind the two live ones.
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let daemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      gate.Observe daemon
      gate.NoteFrom(daemon, "s1-the-bridge-moved-on-to")
      let mutable mints = 0
      let! adopted =
        gate.Reconnect(fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s2-minted"))
      adopted |> Expect.equal "the daemon's newest session is taken" (Some "s1-the-bridge-moved-on-to")
      mints |> Expect.equal "no second session was minted on one daemon" 0
    }

    testTask "WHY — a reconnect a daemon never named mints: an unobserved identity is the absence of a name, not proof that the same process is answering" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      // No `Observe` at all: the probe never brought back a pid and start time, so the bridge cannot tell two
      // daemons apart — and two different daemons that report nothing look identical under Unobserved.
      gate.NoteFrom(SageFs.Server.McpStdioBridge.DaemonIncarnation.Unobserved, "s0-from-whichever-daemon")
      let mutable mints = 0
      let! minted =
        gate.Reconnect(fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s1-minted-instead-of-reused"))
      minted |> Expect.equal "without a positive identification the reconnect mints" (Some "s1-minted-instead-of-reused")
      mints |> Expect.equal "an unobserved identity never proves the same daemon" 1
    }

    testTask "WHY — a reconnect to the same daemon never asks it for a second session: the held id is reopened, not replaced" {
      do!
        withStubDaemon
          (fun _ _ -> 200, okBody 1)
          (fun daemon ->
            task {
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let captured = ConcurrentQueue<string>()
              let gate = SageFs.Server.McpStdioBridge.HealGate()
              let live = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
              gate.Observe live
              gate.NoteFrom(live, "s0-held-by-the-bridge")
              let! result =
                SageFs.Server.McpStdioBridge.rehandshake
                  gate
                  client
                  daemon.Port
                  (HeldSession.Id "s0-held-by-the-bridge")
                  captured.Enqueue
                  None
              result |> Expect.equal "reopening the held session succeeds" (Ok())
              captured |> Seq.toList |> Expect.equal "the id that comes back is the one held" [ "s0-held-by-the-bridge" ]
              daemon.Requests |> Seq.isEmpty |> Expect.isTrue "the daemon was never asked for a second session"
            })
    }

    testTask "WHY — a reused id the daemon has since forgotten costs the client one re-send: the reconnect reopens it, the 404 heals in place, and the same request goes out under a fresh id" {
      // The reconnect reopens the held id because the incarnation that minted it is still answering — the
      // reuse path. If that id is in fact gone (the daemon forgot it without a restart), the documented
      // recovery is the next request's 404: Heal mints once and re-sends. This drives both halves against
      // one daemon in one client, so the seam between them is covered and not each side alone.
      let mutable sawFreshResend = false
      do!
        withStubDaemon
          (fun _ sid ->
            match sid with
            | None -> 200, okBody 1 // the heal's own handshake mints the replacement
            | Some "s0-held-by-the-bridge" -> 404, sessionNotFoundBody // the daemon no longer knows the reused id
            | Some _ ->
              sawFreshResend <- true
              200, okBody 2)
          (fun daemon ->
            task {
              use stdoutStream = new MemoryStream()
              let stdout = SageFs.Server.McpStdioBridge.StdoutWriter(stdoutStream)
              let captured = ResizeArray<string>()
              use client = new HttpClient(Timeout = TestTimeouts.daemonRequest)
              let gate = SageFs.Server.McpStdioBridge.HealGate()
              let live = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
              gate.Observe live
              gate.NoteFrom(live, "s0-held-by-the-bridge")
              // The reconnect reopens the held id without asking the daemon for another session.
              let! reopened =
                SageFs.Server.McpStdioBridge.rehandshake
                  gate
                  client
                  daemon.Port
                  (HeldSession.Id "s0-held-by-the-bridge")
                  captured.Add
                  None
              reopened |> Expect.equal "the held id comes back" (Ok())
              daemon.Requests |> Seq.isEmpty |> Expect.equal "the reuse minted nothing" true
              // The daemon has forgotten it anyway: the next request's 404 must heal in place.
              let msg =
                RpcMessage.Request(
                  RpcId.N 2L,
                  "tools/call",
                  """{"jsonrpc":"2.0","id":2,"method":"tools/call","params":{"name":"get_daemon_status"}}"""
                )
              let! result =
                SageFs.Server.McpStdioBridge.forward client daemon.Port stdout.WriteLine captured.Add (Some "s0-held-by-the-bridge") None msg
              result |> Expect.equal "the one request got its answer after the heal" (Ok())
              sawFreshResend |> Expect.isTrue "the SAME request was re-sent under the freshly minted id"
              captured
              |> Seq.toList
              |> Expect.equal "the reused id was captured by the reopen, the fresh one by the heal" [ "s0-held-by-the-bridge"; mintedSessionId ]
              daemon.Requests |> Seq.length |> Expect.equal "refused, healed, re-sent: three calls and no more" 3
              daemon.Requests
              |> Seq.filter (fun (body, _) -> body.Contains "\"method\":\"initialize\"")
              |> Seq.length
              |> Expect.equal "exactly one handshake: the heal's" 1
            })
    }

    testTask "WHY — a probe that observes a new daemon while the RECONNECT's mint is on the wire drops the stamp, so the old incarnation's mint can never be reopened on the new one" {
      let gate = SageFs.Server.McpStdioBridge.HealGate()
      let oldDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(101, 1000L)
      let newDaemon = SageFs.Server.McpStdioBridge.DaemonIncarnation.Observed(202, 2000L)
      gate.Observe oldDaemon
      let mutable mints = 0
      // Nothing is known as reusable under the old daemon yet, so this reconnect mints — while the daemon restarts.
      let! first =
        gate.Reconnect(fun () ->
          task {
            gate.Observe newDaemon
            mints <- mints + 1
            return Some "s9-minted-under-the-old-incarnation"
          })
      first |> Expect.equal "the caller still gets what the mint returned" (Some "s9-minted-under-the-old-incarnation")
      // The bridge now holds s9 and would reopen it on the next reconnect. If the stamp had been stored under
      // the incarnation current at store time, s9 would look reusable on the new daemon and be handed out.
      let! second =
        gate.Reconnect(fun () ->
          mints <- mints + 1
          Task.FromResult(Some "s10-minted-on-the-new-daemon"))
      second
      |> Expect.equal "the new incarnation's reconnect mints instead of reopening the old incarnation's mint"
           (Some "s10-minted-on-the-new-daemon")
      mints |> Expect.equal "the first mint never became reusable on the new daemon" 2
    }
  ]
