namespace SageFs

open System

/// Pure session working-directory routing/matching helpers, extracted from the
/// Mcp.fs accretion hub (roast-8 §2/§14 item 2). No `McpContext`, no IO — these
/// operate on a `SessionInfo list` plus path strings, so they are trivially
/// testable (see SessionIsolationTests) and shrink the MCP tool file. McpTools
/// re-exposes them by `open`ing this module, so its call sites are unchanged.
module McpSessionRouting =

  /// Normalize a path for comparison: trim trailing separators, lowercase on Windows.
  let normalizePath (p: string) =
    let trimmed = p.TrimEnd('/', '\\')
    match Environment.OSVersion.Platform = PlatformID.Win32NT with
    | true -> trimmed.Replace('/', '\\').ToLowerInvariant()
    | false -> trimmed

  /// Where a call that names no session id looks for its session: the caller's active one, or the one session that works in
  /// a directory. It replaces a `string option` whose `None` meant "the active session" only by habit, so a reader of a
  /// signature sees the two ways to route, and a blank directory argument cannot be taken for a directory.
  [<RequireQualifiedAccess>]
  type RouteTarget =
    | ActiveSession
    | InDirectory of workingDirectory: string

  module RouteTarget =
    /// A tool's `working_directory` argument: blank names no directory.
    let ofArgument (workingDirectory: string) : RouteTarget =
      match String.IsNullOrWhiteSpace workingDirectory with
      | true -> RouteTarget.ActiveSession
      | false -> RouteTarget.InDirectory workingDirectory

    /// For the callers that still carry the optional directory (`resolveSessionId` takes one).
    let ofOption (workingDirectory: string option) : RouteTarget =
      match workingDirectory with
      | Some directory -> RouteTarget.InDirectory directory
      | None -> RouteTarget.ActiveSession

    let toOption (target: RouteTarget) : string option =
      match target with
      | RouteTarget.InDirectory directory -> Some directory
      | RouteTarget.ActiveSession -> None

  /// Sessions whose registered WorkingDirectory matches `workingDir` exactly.
  /// Public because a McpTools caller outside the deep-match helpers uses it.
  let sessionsMatchingWorkingDir (sessions: WorkerProtocol.SessionInfo list) (workingDir: string) =
    let target = normalizePath workingDir
    sessions
    |> List.filter (fun s -> normalizePath s.WorkingDirectory = target)

  /// Parent segment of a path, tolerant of either separator style (tests and
  /// some callers use Windows-style paths regardless of host OS).
  let private parentSegment (path: string) : string option =
    match path.LastIndexOfAny([| '\\'; '/' |]) with
    | i when i > 0 -> Some(path.Substring(0, i))
    | _ -> None

  /// Pure: true when some directory between `root` (exclusive) and `target`
  /// (inclusive) carries its OWN checkout marker — `target` sits inside a
  /// NESTED checkout (a git worktree under `root`, e.g.
  /// `.claude/worktrees/agent-x`), so it is a routing boundary, not part of
  /// `root`'s session even though the path is textually nested under it.
  /// `hasCheckoutMarker` is injected so this stays pure/testable without disk
  /// I/O — mirrors SageFs.FileWatcher.isInNestedCheckout's semantics
  /// (root's own marker never counts) but is kept independent since Mcp.fs
  /// does not depend on FileWatcher.
  let crossesCheckoutBoundaryWith (hasCheckoutMarker: string -> bool) (DirPath root) (DirPath target) : bool =
    let rootNorm = normalizePath root
    let rec walk (dirOpt: string option) =
      match dirOpt with
      | None -> false
      | Some dir ->
        match String.Equals(normalizePath dir, rootNorm, StringComparison.OrdinalIgnoreCase) with
        | true -> false
        | false ->
          match hasCheckoutMarker dir with
          | true -> true
          | false -> walk (parentSegment dir)
    walk (Some target)

  /// WHY — agents call tools with the directory they are WORKING IN, which is
  /// often a subdirectory of the registered session root (e.g. repo\tests while
  /// the session is rooted at repo). Exact-only matching turned that into
  /// "No sessions match" while list_sessions showed the session plainly present;
  /// status and list disagreed and only an explicit switch_session recovered
  /// (friction report 2026-08). Because — matching falls back to sessions whose
  /// registered directory is a path-boundary ancestor of the requested one, so a
  /// request from inside a session's tree routes to that session instead of vanishing.
  /// EXCEPT across a checkout boundary (sagefs-multiagent-vision.md §3.2,
  /// Phase 0 item 3): a request from `.claude/worktrees/x` under a session
  /// rooted at the main checkout must NOT silently route to that session —
  /// the worktree is a DIFFERENT checkout even though the path is nested.
  let sessionsMatchingWorkingDirDeepWith
    (hasCheckoutMarker: string -> bool)
    (sessions: WorkerProtocol.SessionInfo list)
    (workingDir: string) =
    let target = normalizePath workingDir
    match sessionsMatchingWorkingDir sessions workingDir with
    | [] ->
      let isPathAncestorOf (ancestor: string) (candidate: string) =
        candidate.StartsWith(ancestor + "\\", StringComparison.Ordinal)
        || candidate.StartsWith(ancestor + "/", StringComparison.Ordinal)
      sessions
      |> List.filter (fun s ->
        let baseDir = normalizePath s.WorkingDirectory
        not (String.IsNullOrWhiteSpace baseDir)
        && isPathAncestorOf baseDir target
        && not (crossesCheckoutBoundaryWith hasCheckoutMarker (DirPath baseDir) (DirPath target)))
    | matched -> matched

  let sessionsMatchingWorkingDirDeep (sessions: WorkerProtocol.SessionInfo list) (workingDir: string) =
    sessionsMatchingWorkingDirDeepWith Checkout.hasCheckoutMarker sessions workingDir

  /// Honest failure: when working-directory routing finds nothing, say what DOES
  /// exist so the agent can reconcile the disagreement without a second tool call.
  let formatExistingSessionsHint (sessions: WorkerProtocol.SessionInfo list) =
    match sessions with
    | [] -> "(none running)"
    | _ ->
      sessions
      |> List.map (fun s ->
        sprintf "%s (%s, dir: %s)"
          (WorkerProtocol.SessionId.value s.Id)
          (WorkerProtocol.SessionLifecycleStatus.label s.Status)
          s.WorkingDirectory)
      |> String.concat "; "

  /// The OPENING words of the two reasons that mean "no session exists for
  /// this request" — as opposed to a session that exists but cannot take
  /// work yet (warming up, faulted, ambiguous).
  ///
  /// WHY the openers and not the whole sentence: the tail of these messages
  /// names the tools that can create a session, and that tail has already
  /// changed once (2026-10-06: "Use create_session" became "Use
  /// get_available_projects, then create_project_session, ..."). A client that
  /// matched the old tail silently stopped recognising "no session" — the
  /// Jupyter kernel could no longer create one, and every test that fed the
  /// OLD wording still passed. The opener states the situation; the tail only
  /// suggests a fix.
  ///
  /// The openers live here, next to the messages they belong to, so the
  /// daemon's wording and the clients that read it cannot drift apart.
  let noSessionAnywhereOpener = "No active session."

  let noSessionMatchesWorkingDirectoryOpener = "No sessions match workingDirectory"

  /// Does this reason mean "there is no session to route this to", so a
  /// client MAY create one? A reason about a session that EXISTS but is
  /// warming up, faulted or ambiguous says so with its own explicit "Do NOT
  /// create" guidance, and that exclusion wins: a warming-up session must
  /// never be mistaken for "create a new one".
  ///
  /// WHY the opener is MATCHED rather than required at the start: the same
  /// reason reaches a client in two shapes — the RAW one
  /// (`errorDetails.fields.reason`, which is the DU's own field) and the
  /// DESCRIBED one (the flat `error` field, which `SageFsError.describe`
  /// has already prefixed with "Session not reachable: "). A client that
  /// reads only the described shape would see the opener in the middle of
  /// the string, so the opener is looked for anywhere in it.
  let reasonMeansNoSessionExists (reason: string) =
    let saysNoSession =
      reason.Contains(noSessionAnywhereOpener, StringComparison.Ordinal)
      || reason.Contains(noSessionMatchesWorkingDirectoryOpener, StringComparison.Ordinal)
    saysNoSession && not (reason.Contains("Do NOT create"))

  /// Find a session whose WorkingDirectory matches the given path.
  /// Convenience helper only — authoritative callers must detect ambiguity
  /// before selecting a single session.
  let resolveSessionByWorkingDir (sessions: WorkerProtocol.SessionInfo list) (workingDir: string) : WorkerProtocol.SessionInfo option =
    sessionsMatchingWorkingDir sessions workingDir
    |> List.tryHead

  let private formatSessionRoutingChoice (session: WorkerProtocol.SessionInfo) =
    sprintf "  %s  %s  %s"
      (WorkerProtocol.SessionId.value session.Id)
      (WorkerProtocol.SessionLifecycleStatus.label session.Status)
      session.WorkingDirectory

  /// Public because McpTools' resolveSessionId formats this ambiguity error.
  let formatWorkingDirectoryAmbiguity (prefix: string) (DirPath workingDir) (sessions: WorkerProtocol.SessionInfo list) =
    let matches =
      sessions
      |> List.map formatSessionRoutingChoice
      |> String.concat "\n"
    sprintf "%s '%s'.\n\nUse switch_session to select one before calling other tools, or pass sessionId explicitly on every call.\n\nMatching sessions:\n%s"
      prefix workingDir matches

  /// Why a session can't take work. Carried on FaultedSession so every tool
  /// that refuses a faulted session can say WHY. Before this, get_fsi_status
  /// and every other tool said "Session is faulted. Run reset..." and the real
  /// reason ("Not all DLLs are found ...") only showed up in /api/sessions.
  [<RequireQualifiedAccess>]
  type FaultCause =
    /// What the daemon recorded when the session faulted.
    | Recorded of reason: string
    /// Faulted, but whatever faulted it didn't say why.
    | NoReasonRecorded
    | Stopped

  module FaultCause =
    let ofStatus (status: WorkerProtocol.SessionLifecycleStatus) : FaultCause =
      match status with
      | WorkerProtocol.SessionLifecycleStatus.Faulted(WorkerProtocol.FaultReason.Reported reason, _) when not (System.String.IsNullOrWhiteSpace reason) ->
        FaultCause.Recorded reason
      // A start that ran out of patience on every attempt: the whole explanation, not "no reason recorded".
      | WorkerProtocol.SessionLifecycleStatus.Faulted(WorkerProtocol.FaultReason.StartTimedOut failure, _) ->
        FaultCause.Recorded (StartEscalation.describe failure)
      | WorkerProtocol.SessionLifecycleStatus.Stopped -> FaultCause.Stopped
      // default policy: this is only called for a status that's already been
      // classified as faulted-or-stopped; anything else has no reason to give.
      | _ -> FaultCause.NoReasonRecorded

    /// The reason, in words an agent can act on.
    let describe = function
      | FaultCause.Recorded reason -> reason
      | FaultCause.NoReasonRecorded -> "No reason was recorded for this fault. The daemon log has the details."
      | FaultCause.Stopped -> "The session was stopped."

  /// Convert a resolved session ID string to SessionId for SessionOps calls.
  /// Pre-condition: sid came from resolveSessionId or session lookup (already valid format).
  /// Moved here from Mcp.fs to keep that file under its line budget.
  let toSessionId (sid: string) =
    match WorkerProtocol.SessionId.validate sid with
    | Ok id -> id
    | Error e -> failwithf "Invalid resolved session ID '%s': %s" sid e

  /// Typed outcome of resolving which session a tool call should target.
  /// Guidance text is a pure function of this union: a session that exists in
  /// the registry is never reported as gone. `Gone` is produced only when the
  /// session is genuinely absent (never created, or explicitly stopped).
  ///
  /// Moved here from Mcp.fs, with its two pure companions below, for the reason
  /// this file's own header gives: no `McpContext`, no IO, and Mcp.fs sits at
  /// its line budget where every line it does not carry is headroom for a fix.
  type SessionResolution =
    | Routable of sessionId: string
    | WarmingUp of sessionId: string * status: WorkerProtocol.SessionLifecycleStatus
    | Unroutable of sessionId: string * status: WorkerProtocol.SessionLifecycleStatus
    | FaultedSession of sessionId: string * cause: FaultCause
    /// The caller supplied an explicit `sessionId` that is not one. `given` is
    /// the argument as it arrived: the shape this refusal exists for is an
    /// error message copied back into the argument, and quoting it is the only
    /// way the caller can see what was actually sent. `reason` is
    /// `SessionId.validate`'s own words.
    | InvalidSessionId of given: string * reason: string
    | Gone of message: string

  /// The session id an explicit `sessionId` argument names, or the refusal to
  /// send back. `SessionId.validate` is the only judge of the format; this
  /// keeps its Error from being thrown away at the routing boundary, where an
  /// argument that was not an id used to reach `toSessionId` and become an
  /// exception the MCP layer could only render as "tool call threw".
  let classifyExplicitSessionId (given: string) : Result<WorkerProtocol.SessionId, SessionResolution> =
    match WorkerProtocol.SessionId.validate given with
    | Ok id -> Result.Ok id
    | Error reason -> Result.Error (InvalidSessionId (given, reason))

  /// Pure classification: decide the resolution from registry knowledge.
  /// INVARIANT: `Gone` is produced only when the session is absent from the
  /// registry; an existing session is always Routable, WarmingUp, Unroutable,
  /// or FaultedSession — never Gone.
  let classifySessionAvailability
    (info: WorkerProtocol.SessionInfo option)
    (proxyAvailable: bool)
    : SessionResolution =
    match info with
    | Some i when proxyAvailable -> Routable (WorkerProtocol.SessionId.value i.Id)
    | Some i ->
      match i.Status with
      | WorkerProtocol.SessionLifecycleStatus.Starting _
      | WorkerProtocol.SessionLifecycleStatus.Restarting _ ->
        WarmingUp (WorkerProtocol.SessionId.value i.Id, i.Status)
      | WorkerProtocol.SessionLifecycleStatus.Faulted _
      | WorkerProtocol.SessionLifecycleStatus.Stopped ->
        FaultedSession (WorkerProtocol.SessionId.value i.Id, FaultCause.ofStatus i.Status)
      | _ ->
        Unroutable (WorkerProtocol.SessionId.value i.Id, i.Status)
    | None ->
      Gone "Session is no longer running. Use get_available_projects, then create_project_session, create_solution_session, or create_bare_session to start a new one."

  /// Pure guidance: the agent-facing message for a resolution.
  /// INVARIANT: "create_session" and "no longer running" appear only in the
  /// Gone case — an existing session is never presented as missing.
  let formatSessionResolution = function
    | Routable _ -> ""
    | WarmingUp (sid, status) ->
      sprintf "Session '%s' is still warming up (%s). Warmup takes seconds on a small project and minutes on a large repo, and get_session_status reports its progress. Call get_session_status with wait_seconds=60 to wait for readiness; do not sleep or poll. Do NOT create a new session — it will compete for resources and make warmup slower." sid (WorkerProtocol.SessionLifecycleStatus.label status)
    | Unroutable (sid, WorkerProtocol.SessionLifecycleStatus.HostCrashed (_, crash)) ->
      // The worker is alive; its FSI host is gone. "May be mid-restart" would have the agent
      // wait on a session that will never come back, while health already carries the real
      // recovery. Use the crash record's own words so the two surfaces cannot disagree.
      sprintf "Session '%s' exists but its FSI host died. %s %s" sid (HostCrash.describe crash) HostCrash.recovery
    | Unroutable (sid, status) ->
      sprintf "Session '%s' exists (status: %s) but its worker is not routable yet — it may be mid-restart. Check get_session_status or list_sessions and re-check shortly. Do NOT create a duplicate session." sid (WorkerProtocol.SessionLifecycleStatus.label status)
    | FaultedSession (sid, cause) ->
      sprintf "Session '%s' is faulted. Why: %s\nRun reset_fsi_session or hard_reset_fsi_session to recover." sid (FaultCause.describe cause)
    | InvalidSessionId (_, reason) ->
      sprintf "The sessionId argument is not a session ID (%s). A session ID is 8 lowercase hex characters, for example '03b4e1a2'; call list_sessions to get one, or leave sessionId out to use the session bound to this connection." reason
    | Gone msg -> msg

  /// The session a tool call may use, or the typed refusal it answers with. The reason says what the session
  /// is doing; the next step comes from `SageFsError.suggestedAction`, so it is said once. A warming session is `SessionRestarting` (its next step is to wait), a faulted one is a
  /// worker the agent has to reset, and a session that is gone keeps the routing text, which already
  /// names the tools that create one.
  let routed (resolution: SessionResolution) : Result<string, SageFsError> =
    match resolution with
    | Routable sid -> Result.Ok sid
    | WarmingUp (sid, status) ->
      Result.Error (SageFsError.SessionRestarting(sid, sprintf "Session '%s' is still warming up (%s)." sid (WorkerProtocol.SessionLifecycleStatus.label status)))
    | Unroutable (sid, status) ->
      Result.Error (SageFsError.SessionNotRoutable (sprintf "session '%s' exists (status: %s) but its worker is not routable yet, which usually means it is mid-restart." sid (WorkerProtocol.SessionLifecycleStatus.label status)))
    | FaultedSession (sid, cause) ->
      Result.Error (SageFsError.WorkerCommunicationFailed(sid, sprintf "the session is faulted. Why: %s" (FaultCause.describe cause)))
    // A caller-side argument error, not a session state: the resolution's own
    // guidance is the whole answer ("not a session ID, here is the shape").
    | InvalidSessionId _ ->
      Result.Error (SageFsError.SessionNotRoutable (formatSessionResolution resolution))
    | Gone msg -> Result.Error (SageFsError.SessionNotRoutable msg)

  /// The typed refusal a routing outcome stands for, for callers that record friction
  /// rather than render guidance. `Gone` answers `None`: only the caller knows how many
  /// sessions match its working directory, and that lookup is the IO the missing-session
  /// split needs.
  let routingErrorOf (resolution: SessionResolution) : SageFsError option =
    match resolution with
    | Routable _ -> None
    | WarmingUp (sid, status) ->
      Some (SageFsError.SessionNotRoutable (sprintf "session '%s' is warming up (%s)" sid (WorkerProtocol.SessionLifecycleStatus.label status)))
    | Unroutable (sid, status) ->
      Some (SageFsError.SessionNotRoutable (sprintf "session '%s' is not yet routable (%s)" sid (WorkerProtocol.SessionLifecycleStatus.label status)))
    | FaultedSession (sid, cause) ->
      Some (SageFsError.WorkerCommunicationFailed (sid, sprintf "session is faulted: %s" (FaultCause.describe cause)))
    // The caller's argument is wrong, not the registry, and the resolution already
    // carries the whole answer: what was sent, and what an id looks like.
    | InvalidSessionId _ -> Some (SageFsError.SessionNotRoutable (formatSessionResolution resolution))
    | Gone _ -> None
