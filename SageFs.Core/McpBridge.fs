namespace SageFs

open System.Text.Json
open System.Text.RegularExpressions

/// Pure decision core for the `sagefs mcp` stdio<->HTTP bridge — see
/// SageFs/McpStdioBridge.fs for the IO edges (probing the daemon, spawning
/// it, POSTing/GETting the streamable-HTTP endpoint, reading/writing
/// stdio) that drive this. Everything here is deterministic and side-effect
/// free: given a state and an event, it says what to do next. It never
/// touches the network, a process, or a clock — that is the whole point.
/// SageFs.Simulation folds THIS module (not a reimplementation of it)
/// through a seeded schedule of daemon-liveness events to prove the startup
/// race — the daemon absent, appearing late, slow, dying mid-session, two
/// clients racing to start it — can't hang the bridge or lose a message.
module McpBridge =

  /// The assembly the runtime entered, when the process can name it (`Assembly.GetEntryAssembly().Location`).
  [<RequireQualifiedAccess>]
  type EntryAssembly =
    | At of path: string
    | Unknown

  /// What the running process knows about how it was started: the executable (`Environment.ProcessPath`) and the
  /// assembly the runtime entered.
  type SpawnFacts = { ProcessPath: string; EntryAssembly: EntryAssembly }

  /// How to start SageFs again from this process.
  [<RequireQualifiedAccess>]
  type DaemonSpawn =
    /// The program and the arguments that go before the daemon's own.
    | Run of program: string * leadingArgs: string list
    /// The process is the `dotnet` muxer and the SageFs.dll it runs cannot be named, so there is nothing to start.
    | MuxerWithoutEntry of muxer: string

  module DaemonSpawn =
    let describe (spawn: DaemonSpawn) : string =
      match spawn with
      | DaemonSpawn.Run (program, leadingArgs) -> String.concat " " (program :: leadingArgs)
      | DaemonSpawn.MuxerWithoutEntry muxer ->
        sprintf
          "this process runs under the dotnet muxer (%s) and the SageFs.dll it runs could not be found, so there is nothing to start. Start the daemon yourself with `sagefs` (or `dotnet <path to SageFs.dll>`), then reconnect."
          muxer

  /// The program and the leading arguments that start SageFs again from this process, for the stdio bridge and the
  /// watchdog. Installed as a global tool the executable is the tool's shim. Run as a local tool (`dotnet sagefs`),
  /// through `dnx`, or as `dotnet SageFs.dll`, the executable is the `dotnet` muxer, which has to be given the
  /// entry assembly, or it would start `dotnet --mcp-port 37749` and no daemon at all.
  let daemonSpawnCommand (facts: SpawnFacts) : DaemonSpawn =
    // Either separator, so the rule reads a Windows path the same on every OS (Path.GetFileName on Linux does not).
    let fileName = facts.ProcessPath.Substring(facts.ProcessPath.LastIndexOfAny([| '/'; '\\' |]) + 1)
    let isMuxer =
      System.String.Equals(fileName, "dotnet", System.StringComparison.OrdinalIgnoreCase)
      || System.String.Equals(fileName, "dotnet.exe", System.StringComparison.OrdinalIgnoreCase)
    match isMuxer, facts.EntryAssembly with
    | false, _ -> DaemonSpawn.Run(facts.ProcessPath, [])
    | true, EntryAssembly.At entry when entry.EndsWith(".dll", System.StringComparison.OrdinalIgnoreCase) ->
      DaemonSpawn.Run(facts.ProcessPath, [ entry ])
    | true, EntryAssembly.At _
    | true, EntryAssembly.Unknown -> DaemonSpawn.MuxerWithoutEntry facts.ProcessPath

  /// The edge: this process's facts.
  let currentSpawnFacts () : SpawnFacts =
    { ProcessPath = System.Environment.ProcessPath
      EntryAssembly =
        match System.Reflection.Assembly.GetEntryAssembly() with
        | null -> EntryAssembly.Unknown
        | assembly when System.String.IsNullOrEmpty assembly.Location -> EntryAssembly.Unknown
        | assembly -> EntryAssembly.At assembly.Location }

  /// JSON-RPC 2.0 message id. The spec allows a string or a number; a
  /// notification carries neither (see `RpcMessage.Notification`).
  [<RequireQualifiedAccess>]
  type RpcId =
    | S of string
    | N of int64

  /// What one line of stdio JSON-RPC is. Carries the raw text so the bridge
  /// forwards it byte-for-byte instead of re-serializing it — re-encoding a
  /// payload risks reformatting something a strict client or the daemon
  /// cares about (numeric precision, key order some SDKs still sniff).
  [<RequireQualifiedAccess>]
  type RpcMessage =
    | Request of id: RpcId * method: string * raw: string
    | Notification of method: string * raw: string
    | Response of id: RpcId * raw: string
    /// Not valid JSON, or valid JSON missing the fields JSON-RPC 2.0
    /// requires. Never thrown as an exception — the bridge has to keep
    /// running and tell the caller, not crash on one bad line.
    | Unparseable of raw: string * reason: string

  let rawOf (m: RpcMessage) : string =
    match m with
    | RpcMessage.Request(_, _, raw)
    | RpcMessage.Notification(_, raw)
    | RpcMessage.Response(_, raw)
    | RpcMessage.Unparseable(raw, _) -> raw

  /// The id and the method of a line that does not parse, recovered leniently.
  ///
  /// JSON forbids a literal newline inside a string, and a client that writes one anyway (a
  /// tool call whose argument string ends in a newline, say) sends a message the bridge cannot
  /// parse. The client is still waiting for THAT request's id, and without it the bridge can only
  /// log to stderr, and the call hangs for good (issue #164). So the id is dug out of the raw text
  /// and the request keeps its identity: the daemon is asked about it, the daemon's own refusal is
  /// the answer the client needs, and it names what it choked on.
  let private recoverId (raw: string) : RpcId option =
    let number = Regex("\"id\"\\s*:\\s*(-?\\d+)").Match(raw)
    let text = Regex("\"id\"\\s*:\\s*\"([^\"]*)\"").Match(raw)
    if number.Success then Some(RpcId.N(int64 number.Groups.[1].Value))
    elif text.Success then Some(RpcId.S text.Groups.[1].Value)
    else None

  /// The method of a line that does not parse, recovered leniently (see `recoverId`).
  let private recoverMethod (raw: string) : string option =
    let m = Regex("\"method\"\\s*:\\s*\"([^\"]*)\"").Match(raw)
    if m.Success then Some m.Groups.[1].Value else None

  /// Parse one line of stdio JSON-RPC. Pure and total: a parse failure
  /// becomes `Unparseable`, never an exception the caller has to guard.
  let parseRpcMessage (raw: string) : RpcMessage =
    try
      use doc = JsonDocument.Parse(raw)
      let root = doc.RootElement
      let idOpt =
        match root.TryGetProperty("id") with
        | true, idEl ->
          match idEl.ValueKind with
          | JsonValueKind.String -> Some(RpcId.S(idEl.GetString()))
          | JsonValueKind.Number -> Some(RpcId.N(idEl.GetInt64()))
          | _ -> None
        | false, _ -> None
      let methodOpt =
        match root.TryGetProperty("method") with
        | true, mEl when mEl.ValueKind = JsonValueKind.String -> Some(mEl.GetString())
        | _ -> None
      match idOpt, methodOpt with
      | Some id, Some m -> RpcMessage.Request(id, m, raw)
      | None, Some m -> RpcMessage.Notification(m, raw)
      | Some id, None -> RpcMessage.Response(id, raw)
      | None, None ->
        RpcMessage.Unparseable(
          raw,
          "no 'id' and no 'method' — not a JSON-RPC request, notification, or response"
        )
    with ex ->
      // The line did not parse. It may still be a request the client is waiting for: a message
      // whose arguments carry a LITERAL newline is exactly this. The id is recovered so the
      // bridge can answer THAT request, and the message is forwarded so the daemon's own refusal
      // (which names what it choked on) is what the client hears.
      match recoverId raw, recoverMethod raw with
      | Some id, Some m -> RpcMessage.Request(id, m, raw)
      | _ -> RpcMessage.Unparseable(raw, ex.Message)

  /// The most text a run of unfinished lines may hold before the bridge gives up on them as one message. Large
  /// enough for any tool call a client sends (a whole source file as a `code` argument), small enough that a
  /// stream of lines that never finish cannot grow without limit.
  let maxHeldChars = 4 * 1024 * 1024

  /// Where the stdin reader is between lines. A line that is not JSON may be the first part of a message whose
  /// string carried a literal newline, so it is held and the next line decides what it was.
  [<RequireQualifiedAccess>]
  type LineState =
    | Idle
    /// Lines that did not parse, joined with the newlines they were split at.
    | Holding of text: string

  let private isValidJson (text: string) : bool =
    try
      use _doc = JsonDocument.Parse text
      true
    with :? JsonException -> false

  /// Take one stdin line (blank ones included) and say what messages it completed.
  ///
  /// A client that writes a literal newline inside a JSON string splits ONE message over several stdin lines.
  /// `parseRpcMessage` can recover the id from a single line only when the id and the method sit on the same
  /// line, and a client that serializes `id` after `params` puts them on different ones, so every fragment came
  /// out `Unparseable`, nothing carried an id, and the call hung for good (issue #164). So a fragment that is
  /// not JSON is held, and each following line that is not a complete message of its own is appended to it.
  /// Recovery is tried again on the joined text, and the first time it finds an id and a method the message is
  /// handed on as a `Request`, which the daemon refuses with the reason and the bridge answers by id.
  ///
  /// A line that IS valid JSON ends the hold at once and is handled as itself, so a good message is never
  /// swallowed by an unfinished line in front of it. The held fragment comes out `Unparseable` (logged, since it
  /// has no id to answer against).
  let acceptLine (state: LineState) (line: string) : LineState * RpcMessage list =
    let first (line: string) : LineState * RpcMessage list =
      match line with
      | "" -> LineState.Idle, []
      | _ ->
        match parseRpcMessage line with
        | RpcMessage.Unparseable(raw, _) when not (isValidJson raw) -> LineState.Holding raw, []
        | message -> LineState.Idle, [ message ]
    match state with
    | LineState.Idle -> first line
    | LineState.Holding head ->
      match line <> "" && isValidJson line with
      | true ->
        let next, messages = first line
        next, RpcMessage.Unparseable(head, "an unfinished line, followed by a message of its own") :: messages
      | false ->
        let joined = head + "\n" + line
        match parseRpcMessage joined with
        | RpcMessage.Unparseable _ when joined.Length > maxHeldChars ->
          LineState.Idle, [ RpcMessage.Unparseable(joined, "lines that never became a message") ]
        | RpcMessage.Unparseable _ -> LineState.Holding joined, []
        | message -> LineState.Idle, [ message ]

  /// What stdin closing leaves behind: a fragment still being held, which has no id to answer against.
  let closeInput (state: LineState) : RpcMessage list =
    match state with
    | LineState.Idle -> []
    | LineState.Holding head -> [ RpcMessage.Unparseable(head, "stdin closed inside an unfinished line") ]

  /// The `params` object an `initialize` declared, verbatim.
  ///
  /// The daemon reads a client's capabilities out of `initialize`, and they
  /// decide what that session may ever be asked: MCP elicitation, and
  /// anything else the server only does for a client that said it can take
  /// it. When the bridge has to mint a fresh session because the id it holds
  /// has gone stale, it must re-declare WHAT THE CLIENT declared, or the new
  /// session quietly starts with fewer rights than the client actually has
  /// and nobody is told anything changed.
  ///
  /// Nothing else in the protocol is a handshake, so nothing else yields
  /// params: a later heal can never pick up a payload that was never one.
  /// Unreadable input yields nothing rather than throwing, because the caller
  /// falls back to claiming nothing, which is the safe direction to be wrong
  /// in — a heal must never fail to mint a session over a capability we could
  /// not read.
  let initializeParamsOf (msg: RpcMessage) : string option =
    match msg with
    | RpcMessage.Request(_, "initialize", raw) ->
      try
        use doc = JsonDocument.Parse(raw)
        match doc.RootElement.TryGetProperty("params") with
        | true, p when p.ValueKind = JsonValueKind.Object -> Some(p.GetRawText())
        | _ -> None
      with _ -> None
    | _ -> None

  /// True for the one request that may legitimately reach a daemon with no `Mcp-Session-Id`: the client's own
  /// handshake. Forwarding it is how a bridge that never captured a session gets one, because the daemon mints
  /// the session for that request.
  let isClientInitialize (msg: RpcMessage) : bool =
    match msg with
    | RpcMessage.Request(_, "initialize", _) -> true
    | RpcMessage.Request(_, _, _)
    | RpcMessage.Notification(_, _)
    | RpcMessage.Response(_, _)
    | RpcMessage.Unparseable(_, _) -> false

  /// What is held AFTER seeing `msg`: an `initialize` replaces whatever was
  /// held, and everything else leaves it alone.
  ///
  /// The second half is the half that matters. A bridge forwards hundreds of
  /// messages between handshakes, and if any of them could clear the held
  /// declaration then the first `tools/list` after a client connected would
  /// quietly strip the capabilities the re-handshake needs — the very bug
  /// this whole path exists to avoid, arriving by a route nobody wrote.
  let heldAfter (held: string option) (msg: RpcMessage) : string option =
    match initializeParamsOf msg with
    | Some declared -> Some declared
    | None -> held

  /// The body the bridge posts to re-mint a session after the daemon no
  /// longer knows the id we hold.
  ///
  /// Same shape it has always had, except `params` is the client's own when
  /// we have seen one. With none held it falls back to the empty
  /// capabilities it has always sent: a working handshake that claims
  /// nothing, which is what a bridge that never saw a client should say.
  let reHandshakeBodyFor (heldParams: string option) : string =
    let paramsJson =
      match heldParams with
      | Some p -> p
      | None ->
        """{"protocolVersion":"2024-11-05","capabilities":{},"clientInfo":{"name":"sagefs-mcp-bridge","version":"1"}}"""
    sprintf """{"jsonrpc":"2.0","id":"sagefs-mcp-bridge-rehandshake","method":"initialize","params":%s}""" paramsJson

  /// What a bridge that lost its daemon still holds of the MCP session it had: an id (stale now, the new daemon never
  /// minted it) or nothing, because the client had not finished its handshake.
  [<RequireQualifiedAccess>]
  type HeldSession =
    | Never
    | Id of sessionId: string

  /// Where the bridge is in getting the daemon up and answering. One DU,
  /// not a bool "already started" flag next to an attempt counter that
  /// could drift out of sync with it — that drift is exactly how "started
  /// twice" bugs happen.
  [<RequireQualifiedAccess>]
  type DaemonReadiness =
    /// Probed `attempts` times; every result so far has been unreachable,
    /// and we have not yet asked anyone to start the daemon.
    | Probing of attempts: int
    /// We ourselves issued the daemon start; still probing for it to
    /// answer. `StartDaemon` is emitted on the transition out of `Probing`
    /// (the cold start) and when `Reconnecting` exhausts its probe window,
    /// once per daemon-recovery episode. `held` is the session the bridge
    /// carried into the start: a cold start has `Never`, while a bridge
    /// that started the daemon after losing its own keeps the id the dead
    /// daemon knew (or `Never` when it never captured one). Losing it here
    /// is what used to release a queued request against the new daemon
    /// with no `Mcp-Session-Id` at all.
    | Starting of attempts: int * held: HeldSession
    /// The daemon this bridge was talking to went away (an upgrade stops it, installs the new build and starts
    /// it again). The bridge stays up and keeps probing, holding the MCP session id it had so the first request
    /// after the daemon is back re-runs the handshake. It asks for a daemon itself only once
    /// `Policy.MaxReconnectProbes` probes have found none, which moves it to `Starting`.
    | Reconnecting of attempts: int * held: HeldSession

  /// The bridge's overall transport state.
  [<RequireQualifiedAccess>]
  type TransportState =
    | AwaitingDaemon of DaemonReadiness
    /// The daemon is back after an outage and the bridge is minting a session on it. `held` is the id of the
    /// session the old daemon knew, which the new one never minted, or `Never` when the bridge lost the daemon
    /// before it ever captured one (the client's `initialize` was in flight, or answered by a daemon that died
    /// before the id came back). Nothing is forwarded in this state: a line that arrives is queued, and goes out
    /// under the new id when the capture arrives (or are answered with the reason if the re-handshake fails).
    | Rehandshaking of held: HeldSession
    /// The daemon answered healthy. `sessionId` is `None` until the
    /// `initialize` response's `Mcp-Session-Id` header is captured.
    | Ready of sessionId: string option
    | Closed
    | Fatal of reason: string

  /// The messages held while the daemon cannot take them, oldest first, with the count kept next to them. An
  /// enqueue is one cons and the count is read, never recomputed, so holding a message costs the same however
  /// many are held. Newest first inside, so the same messages in the same order are always the same value.
  type Backlog = { Newest: RpcMessage list; Count: int }

  [<RequireQualifiedAccess>]
  module Backlog =
    let empty: Backlog = { Newest = []; Count = 0 }

    let count (backlog: Backlog) : int = backlog.Count

    let enqueue (message: RpcMessage) (backlog: Backlog) : Backlog =
      { Newest = message :: backlog.Newest; Count = backlog.Count + 1 }

    /// Oldest first, which is the order they go out in.
    let toList (backlog: Backlog) : RpcMessage list = List.rev backlog.Newest

    let ofList (messages: RpcMessage list) : Backlog =
      { Newest = List.rev messages; Count = List.length messages }

  /// One bridge-state snapshot: the transport state, plus every stdin
  /// message that arrived before the daemon was reachable, held in arrival
  /// order. Reaching `Ready` for the first time drains this queue — each
  /// message forwarded exactly once, in order — so a message that shows up
  /// during the startup race is never lost and never sent twice.
  type State =
    { Transport: TransportState
      Pending: Backlog }

  /// The queue starts with the client's own handshake, so draining it mints the session as a side effect and
  /// every message after it in the same batch goes out under the captured id. Anything else needs the bridge to
  /// mint first.
  let pendingStartsWithInitialize (state: State) : bool =
    match Backlog.toList state.Pending with
    | first :: _ -> isClientInitialize first
    | [] -> false

  let initial: State =
    { Transport = TransportState.AwaitingDaemon(DaemonReadiness.Probing 0)
      Pending = Backlog.empty }

  [<RequireQualifiedAccess>]
  type Event =
    /// The scheduler's clock tick: "probe the daemon now".
    | Probe
    | ProbeResult of healthy: bool
    | DaemonStartFailed of reason: string
    | StdinLine of RpcMessage
    | SessionIdCaptured of string
    /// The daemon answered a specific request with a protocol-level error
    /// (HTTP 4xx) — it is alive and reachable, only this ONE message was
    /// rejected. Distinct from `HttpFailed`: this must never move the
    /// bridge to `Fatal`, only answer the offending request.
    | RequestRejected of msg: RpcMessage * reason: string
    /// A POST or the SSE GET failed once the bridge was `Ready` — no usable
    /// response came back at all (connection refused, timed out, stream
    /// torn down). This IS "the daemon is gone."
    | HttpFailed of reason: string
    /// The server-push stream opened for `sessionId` ended. Only the stream of the session the bridge holds now
    /// means the daemon is gone: a stream of an older session ending after the bridge moved on says nothing.
    | ServerStreamClosed of sessionId: string * reason: string
    /// The re-handshake after the daemon came back did not mint a session (the daemon answered without an id,
    /// or the request failed). Ends `Rehandshaking`: the queued messages are answered with the reason, and the
    /// bridge goes back to waiting for a daemon that can give it a session.
    | RehandshakeFailed of reason: string
    | StdinClosed

  /// What a new push stream follows: the bridge's first session, or the session it takes the place of.
  [<RequireQualifiedAccess>]
  type StreamSuccession =
    | First
    /// The stale session's stream, if still open, is cancelled, so one bridge never holds two push streams and the
    /// client never reads a notification twice. The client is told its lists may have changed, because the daemon
    /// behind it is a new MCP session - EXCEPT when the id being reopened is the stale id itself (a same-id
    /// reopen after a transient failure): nothing about the daemon changed then, so the IO edge suppresses the
    /// notices and the client is not told to re-read lists that did not change.
    | Replaces of staleSessionId: string

  /// What the bridge should DO. A DU, never a tuple of independent flags —
  /// "probe and also start the daemon" can't be represented, so `decide`
  /// choosing one IS choosing only one.
  [<RequireQualifiedAccess>]
  type Action =
    | Probe
    | StartDaemon
    | ForwardToDaemon of RpcMessage
    /// A message arrived while the bridge was closed or fatally stopped —
    /// never silently dropped, always reported so the IO edge can log it or
    /// answer the client with an explicit JSON-RPC error.
    | RejectMessage of RpcMessage * reason: string
    | ReportFatal of reason: string
    | TerminateSession of sessionId: string
    /// The daemon is back: mint a fresh session with the client's own `initialize` parameters, open the push
    /// stream on it, and tell the client its lists may have changed when it replaces a session the client knew.
    /// Runs before the messages queued while the daemon was away, so they go out under the new id. `Never` means
    /// the bridge lost the daemon before it captured a session; `Id` carries the stale id the new daemon never
    /// minted.
    | Rehandshake of held: HeldSession
    /// A session id was captured: open the server-push stream on it, and end the stream of the session it replaces.
    | OpenPushStream of sessionId: string * succession: StreamSuccession
    | Shutdown

  type Policy =
    { MaxProbeAttempts: int
      /// Probes a bridge makes after it lost its daemon before it starts one itself.
      MaxReconnectProbes: int
      /// The most messages held while the daemon cannot take them; the next one is answered with an error.
      QueueCap: int }

  /// As many probes as fit in `Timeouts.daemonStartWait` at `Timeouts.stdioBridgeProbeInterval` apart: 30 on a
  /// fast machine (15 s), more on a slow one. Matches `Program.fs`'s `waitForDaemonReady`, which this bridge
  /// replaces the client-side half of. A lost daemon gets `Timeouts.stdioBridgeReconnectWait` of probes.
  let defaultPolicy =
    { MaxProbeAttempts = int (System.Math.Ceiling(Timeouts.daemonStartWait / Timeouts.stdioBridgeProbeInterval))
      MaxReconnectProbes = int (System.Math.Ceiling(Timeouts.stdioBridgeReconnectWait / Timeouts.stdioBridgeProbeInterval))
      QueueCap = Timeouts.stdioBridgeQueueCap }

  let private giveUpReason (policy: Policy) =
    sprintf
      "the daemon did not answer healthy after %d probes — run 'sagefs check' to see what's wrong, or 'sagefs stop' if a stale one is holding the port"
      policy.MaxProbeAttempts

  let private drain (state: State) : State * Action list =
    let drained = state.Pending |> Backlog.toList |> List.map Action.ForwardToDaemon
    { Transport = TransportState.Ready None; Pending = Backlog.empty }, drained

  /// A daemon is answering again. What may be released to it depends on
  /// where the session id is going to come from, and that proof is made
  /// here, once, for both ways of reaching a healthy daemon:
  ///
  /// - `Id` is stale: the new daemon never minted it, so nothing is
  ///   forwarded until the re-handshake captures its replacement.
  /// - `Never` with the client's own `initialize` at the head of the queue:
  ///   draining IS the handshake, and the IO edge captures the id from that
  ///   first response before it sends the rest of the batch.
  /// - `Never` otherwise: the bridge mints first. Releasing a queued
  ///   non-initialize request with no session id would earn a 400 the
  ///   bridge cannot heal (there is no stale id to clear).
  ///
  /// `resumeColdStart` sends an EMPTY queue to `Ready None` instead of here, so
  /// `Never` with nothing queued mints only when a re-handshake failed and is
  /// being retried (`Reconnecting`): a cold start has nothing to protect and
  /// waits for the client's initialize, while a failed handshake has to be
  /// tried again or the bridge would sit with no session forever.
  let private resumeWithSession (state: State) (held: HeldSession) : State * Action list =
    match held with
    | HeldSession.Id sid ->
      { state with Transport = TransportState.Rehandshaking(HeldSession.Id sid) },
      [ Action.Rehandshake(HeldSession.Id sid) ]
    | HeldSession.Never when pendingStartsWithInitialize state -> drain state
    | HeldSession.Never ->
      { state with Transport = TransportState.Rehandshaking HeldSession.Never },
      [ Action.Rehandshake HeldSession.Never ]

  /// A cold start's first healthy answer, for a daemon that was already running or one we started ourselves
  /// with nothing held. With no client handshake queued there is no request to protect, so the bridge can
  /// wait in `Ready None` for the client's `initialize` instead of minting a session nobody has asked for.
  /// A queue that starts with anything else still gets the session minted first, by the same rule as any
  /// other resume.
  let private resumeColdStart (state: State) : State * Action list =
    match Backlog.toList state.Pending with
    | [] -> { state with Transport = TransportState.Ready None }, []
    | _ -> resumeWithSession state HeldSession.Never

  /// Move to `Fatal` and, in the SAME transition, reject every message that
  /// queued up during the race — a message still sitting in `Pending` when
  /// the bridge gives up would otherwise never be actioned again (no future
  /// event ever looks at it once we're Fatal): rot, not loss by a different
  /// name, but still a violation of "never lost." `ReportFatal` always comes
  /// first so the IO edge's top-level "why did this fail" line isn't buried
  /// under per-message rejection lines, and `Shutdown` always comes last:
  /// `run`'s doc comment promises "1 if the bridge ended Fatal" as something
  /// the caller actually GETS BACK, not something it has to wait for stdin
  /// to close to observe. Emitting it here — not only from `StdinClosed` —
  /// is what makes that true; without it a Fatal bridge just sat there doing
  /// nothing until an external kill (found live while verifying issue #138's
  /// second defect).
  let private giveUp (state: State) (reason: string) : State * Action list =
    let rejections = state.Pending |> Backlog.toList |> List.map (fun m -> Action.RejectMessage(m, reason))
    { Transport = TransportState.Fatal reason; Pending = Backlog.empty }, (Action.ReportFatal reason :: rejections) @ [ Action.Shutdown ]

  /// What the client is told when the queue is full and its message is not queued.
  let queueFullReason (policy: Policy) : string =
    sprintf
      "the bridge is waiting for the daemon and its queue is full (%d messages are already held); this message was not queued, ask again once the daemon answers"
      policy.QueueCap

  /// Hold `msg` until the daemon can take it, or answer it with an error when the queue is at its cap. Either way
  /// the message is accounted for exactly once.
  let enqueueOrRefuse (policy: Policy) (state: State) (msg: RpcMessage) : State * Action list =
    match Backlog.count state.Pending >= policy.QueueCap with
    | true -> state, [ Action.RejectMessage(msg, queueFullReason policy) ]
    | false -> { state with Pending = Backlog.enqueue msg state.Pending }, []

  /// The re-handshake gave no session. The messages that waited for it are answered with the reason (a queue that
  /// outlives its cause is a tool that never answers), and the bridge goes back to waiting for a daemon that can
  /// give it one, still holding what it held before.
  ///
  /// No `Probe` is emitted here on purpose: the IO edge schedules the retry one probe interval out, the same
  /// pacing an unhealthy probe gets. A daemon that answers but refuses to mint would otherwise be re-handshaked
  /// as fast as the round trips allow.
  let rehandshakeFailed (state: State) (held: HeldSession) (reason: string) : State * Action list =
    let answer =
      sprintf "the daemon came back but did not give the bridge a session (%s); ask again in a few seconds, or run 'sagefs check' if it keeps happening" reason
    let rejections = state.Pending |> Backlog.toList |> List.map (fun m -> Action.RejectMessage(m, answer))
    { Transport = TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(0, held)); Pending = Backlog.empty }, rejections

  /// The new session exists: the push stream opens on it, then everything held goes out under it, in arrival
  /// order. A session that replaces one the client knew cancels that stream and tells the client its lists may
  /// have changed. A bridge that had never captured a session before opens its first stream.
  let rehandshaken (state: State) (held: HeldSession) (fresh: string) : State * Action list =
    let drained = state.Pending |> Backlog.toList |> List.map Action.ForwardToDaemon
    let succession =
      match held with
      | HeldSession.Id stale -> StreamSuccession.Replaces stale
      | HeldSession.Never -> StreamSuccession.First
    { Transport = TransportState.Ready(Some fresh); Pending = Backlog.empty }, Action.OpenPushStream(fresh, succession) :: drained

  /// The one pure transition. `Action list` (not a single `Action`) because
  /// reaching `Ready` for the first time atomically drains everything
  /// queued during the race — draining is part of the SAME transition that
  /// reaches `Ready`, not a second event the IO edge could reorder against
  /// a fresh `StdinLine`.
  let decide (policy: Policy) (state: State) (event: Event) : State * Action list =
    match state.Transport, event with

    // ---- Probing / starting the daemon ----
    | TransportState.AwaitingDaemon(DaemonReadiness.Probing n), Event.Probe ->
      match n >= policy.MaxProbeAttempts with
      | true -> giveUp state (giveUpReason policy)
      | false ->
        { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Probing(n + 1)) }, [ Action.Probe ]

    | TransportState.AwaitingDaemon(DaemonReadiness.Starting(n, held)), Event.Probe ->
      match n >= policy.MaxProbeAttempts with
      | true -> giveUp state (giveUpReason policy)
      | false ->
        { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Starting(n + 1, held)) }, [ Action.Probe ]

    // ---- The daemon went away under a connected bridge: keep serving, wait for it ----
    | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(n, held)), Event.Probe ->
      { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(n + 1, held)) }, [ Action.Probe ]

    | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(n, held)), Event.ProbeResult false ->
      match n >= policy.MaxReconnectProbes with
      | true ->
        { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Starting(0, held)) },
        [ Action.StartDaemon ]
      | false -> state, []

    | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting _), Event.DaemonStartFailed _ -> state, []

    // ---- A healthy daemon, from any of the three ways of waiting for one ----
    // A cold start: the first probe found a daemon already there, or this bridge asked for one itself and is
    // holding nothing. With nothing queued there is no request to protect, so the bridge waits in `Ready None`
    // for the client's own `initialize` instead of minting a session nobody asked for. A queue led by
    // `initialize` drains as the handshake itself; anything else is released only after the bridge mints.
    | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, HeldSession.Never)), Event.ProbeResult true
    | TransportState.AwaitingDaemon(DaemonReadiness.Probing _), Event.ProbeResult true ->
      resumeColdStart state

    // A daemon answering again to a bridge that carries something: an id the process answering never minted
    // (it was restarted, or this bridge started a fresh one after losing its own), or `Never` on a reconnect —
    // whose handshake has already run and failed, with its queued lines answered with the reason, so there is
    // no client `initialize` left in the queue to drain. Either way nothing is sent until the capture: the
    // queue and any line that arrives meanwhile wait in `Rehandshaking`. A queued non-initialize request
    // released with no session id earns a 400 the bridge cannot heal, because the heal only fires for a
    // request that carried an id.
    | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(_, held)), Event.ProbeResult true
    | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, held)), Event.ProbeResult true ->
      resumeWithSession state held

    | TransportState.AwaitingDaemon(DaemonReadiness.Probing _), Event.ProbeResult false ->
      // First unhealthy answer we've ever gotten: start the daemon
      // ourselves. This is the ONLY place `Action.StartDaemon` is emitted
      // for a cold start, and `Probing` is never re-entered once left, so
      // one bridge instance can never emit it twice.
      { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Starting(0, HeldSession.Never)) },
      [ Action.StartDaemon ]

    | TransportState.AwaitingDaemon(DaemonReadiness.Starting _), Event.ProbeResult false ->
      // Already asked for a start; never ask again. Keep waiting for the
      // next scheduled probe.
      state, []

    | TransportState.AwaitingDaemon(DaemonReadiness.Starting _), Event.DaemonStartFailed reason ->
      giveUp state (sprintf "could not start the daemon: %s — run 'sagefs check' to see why it cannot start" reason)

    | TransportState.AwaitingDaemon(DaemonReadiness.Probing _), Event.DaemonStartFailed _
    | TransportState.Ready _, Event.DaemonStartFailed _
    | TransportState.Closed, Event.DaemonStartFailed _
    | TransportState.Fatal _, Event.DaemonStartFailed _ ->
      // We never asked for a start in these states — a stray/late report,
      // no-op.
      state, []

    // ---- Message flow ----
    | TransportState.AwaitingDaemon _, Event.StdinLine msg ->
      // Never lost: queued for the drain the moment the daemon is Ready, or answered when the queue is full.
      enqueueOrRefuse policy state msg

    | TransportState.Rehandshaking _, Event.StdinLine msg -> enqueueOrRefuse policy state msg

    | TransportState.Ready _, Event.StdinLine msg -> state, [ Action.ForwardToDaemon msg ]

    | TransportState.Closed, Event.StdinLine msg -> state, [ Action.RejectMessage(msg, "stdin already closed") ]

    | TransportState.Fatal reason, Event.StdinLine msg ->
      state, [ Action.RejectMessage(msg, sprintf "bridge is fatally stopped: %s" reason) ]

    // ---- Session id capture (idempotent: captured exactly once) ----
    | TransportState.Rehandshaking held, Event.SessionIdCaptured fresh -> rehandshaken state held fresh

    | TransportState.Ready None, Event.SessionIdCaptured sid ->
      // Nothing can be queued in `Ready None` (a line arriving there is forwarded), so a capture simply fills in
      // the id.
      { state with Transport = TransportState.Ready(Some sid) }, [ Action.OpenPushStream(sid, StreamSuccession.First) ]

    | TransportState.Ready(Some held), Event.SessionIdCaptured sid ->
      // The same id again (the IO edge reads the header off more than one response) changes nothing. A DIFFERENT
      // id is the daemon's answer to a re-handshake: the held session is gone, and every later request must
      // carry the new one.
      match sid = held with
      | true -> state, []
      | false -> { state with Transport = TransportState.Ready(Some sid) }, [ Action.OpenPushStream(sid, StreamSuccession.Replaces held) ]

    | TransportState.AwaitingDaemon _, Event.SessionIdCaptured _
    | TransportState.Closed, Event.SessionIdCaptured _
    | TransportState.Fatal _, Event.SessionIdCaptured _ -> state, []

    // ---- A protocol-level rejection of ONE request (never fatal) ----
    // Reuses `Action.RejectMessage` — the same shape already used for a
    // message the bridge can't forward for a state reason (queued-at-give-up,
    // Closed, Fatal) — rather than inventing a second "here's what's wrong
    // with your request" shape. The bridge stays exactly where it was.
    | TransportState.Ready _, Event.RequestRejected(msg, reason) -> state, [ Action.RejectMessage(msg, reason) ]

    | TransportState.AwaitingDaemon _, Event.RequestRejected(msg, reason)
    | TransportState.Rehandshaking _, Event.RequestRejected(msg, reason) ->
      // A request that was in flight when the daemon went away: its failure can arrive after the push stream's
      // end already moved the bridge here (or on to starting a daemon of its own, or minting a new session), and the
      // client is still owed an answer.
      state, [ Action.RejectMessage(msg, reason) ]

    | TransportState.Closed, Event.RequestRejected _
    | TransportState.Fatal _, Event.RequestRejected _ ->
      // Can't happen — nothing is ever forwarded before Ready — but a stray
      // report here is a no-op, same posture as a stray HttpFailed.
      state, []

    // ---- Daemon dies mid-session ----
    | TransportState.Ready sessionId, Event.HttpFailed _ ->
      // The daemon is gone, and an upgrade makes it gone on purpose: it stops the daemon, installs the new build
      // and starts the daemon again. The client's process is still here and owns this bridge, so the bridge waits
      // for the daemon (`Reconnecting`) and gives up only by the rules of a cold start. Ending here made every
      // upgrade end every client's SageFs connection (measured: exit code 1, "server stream closed").
      let held =
        match sessionId with
        | Some sid -> HeldSession.Id sid
        | None -> HeldSession.Never
      { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(0, held)) }, [ Action.Probe ]

    | TransportState.Ready(Some held), Event.ServerStreamClosed(sid, _) when sid = held ->
      { state with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(0, HeldSession.Id held)) }, [ Action.Probe ]

    | TransportState.Ready _, Event.ServerStreamClosed _
    | TransportState.AwaitingDaemon _, Event.ServerStreamClosed _
    | TransportState.Closed, Event.ServerStreamClosed _
    | TransportState.Fatal _, Event.ServerStreamClosed _ -> state, []

    | TransportState.Rehandshaking _, Event.HttpFailed _
    | TransportState.Rehandshaking _, Event.ServerStreamClosed _
    | TransportState.AwaitingDaemon _, Event.HttpFailed _ ->
      // A probe's own failure arrives as `ProbeResult false`, not
      // `HttpFailed` — a stray report here is a no-op.
      state, []

    | TransportState.Closed, Event.HttpFailed _
    | TransportState.Fatal _, Event.HttpFailed _ -> state, []

    // ---- Shutdown ----
    | TransportState.Ready(Some sid), Event.StdinClosed ->
      { state with Transport = TransportState.Closed }, [ Action.TerminateSession sid; Action.Shutdown ]

    | TransportState.Ready None, Event.StdinClosed -> { state with Transport = TransportState.Closed }, [ Action.Shutdown ]

    | TransportState.AwaitingDaemon _, Event.StdinClosed ->
      // The client is gone before the daemon ever answered — nothing will
      // ever read a response again, but anything still queued must still be
      // ACCOUNTED for (rejected), not left to rot the same way an
      // un-drained `Pending` would on give-up.
      let rejections = state.Pending |> Backlog.toList |> List.map (fun m -> Action.RejectMessage(m, "stdin closed before the daemon became reachable"))
      { Transport = TransportState.Closed; Pending = Backlog.empty }, Action.Shutdown :: rejections

    | TransportState.Rehandshaking _, Event.StdinClosed ->
      // The client is gone while the new session is being minted: what it had queued is accounted for, not left.
      let rejections =
        state.Pending |> Backlog.toList |> List.map (fun m -> Action.RejectMessage(m, "stdin closed before the new session was ready"))
      { Transport = TransportState.Closed; Pending = Backlog.empty }, Action.Shutdown :: rejections

    | TransportState.Closed, Event.StdinClosed
    | TransportState.Fatal _, Event.StdinClosed -> state, []

    // ---- Stale scheduler ticks / probe results once past the race ----
    | TransportState.Ready _, Event.Probe
    | TransportState.Closed, Event.Probe
    | TransportState.Fatal _, Event.Probe -> state, []

    | TransportState.Ready _, Event.ProbeResult _
    | TransportState.Closed, Event.ProbeResult _
    | TransportState.Fatal _, Event.ProbeResult _ -> state, []

    // ---- The re-handshake's own outcome ----
    | TransportState.Rehandshaking held, Event.RehandshakeFailed reason -> rehandshakeFailed state held reason

    // Not minting a session now: a stale report of one that ended, or the bridge moved on.
    | TransportState.AwaitingDaemon _, Event.RehandshakeFailed _
    | TransportState.Ready _, Event.RehandshakeFailed _
    | TransportState.Closed, Event.RehandshakeFailed _
    | TransportState.Fatal _, Event.RehandshakeFailed _ -> state, []

    // ---- Minting a session: nothing else moves the bridge until the capture or the failure ----
    | TransportState.Rehandshaking _, Event.Probe
    | TransportState.Rehandshaking _, Event.ProbeResult _
    | TransportState.Rehandshaking _, Event.DaemonStartFailed _ -> state, []

  /// True once the bridge will never move again on its own — the caller
  /// (real or simulated) has either connected or been told why not.
  let isTerminal (s: State) : bool =
    match s.Transport with
    | TransportState.Closed
    | TransportState.Fatal _ -> true
    | TransportState.AwaitingDaemon _
    | TransportState.Rehandshaking _
    | TransportState.Ready _ -> false

  /// True once messages can flow — used by both the real IO edge (to know
  /// when to start forwarding stdin directly) and the invariants (to know
  /// when "connected" holds).
  let isConnected (s: State) : bool =
    match s.Transport with
    | TransportState.Ready _ -> true
    | TransportState.AwaitingDaemon _
    | TransportState.Rehandshaking _
    | TransportState.Closed
    | TransportState.Fatal _ -> false
