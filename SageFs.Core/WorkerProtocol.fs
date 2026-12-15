namespace SageFs

open System
open System.IO
open SageFs.ProjectLoading

/// Cross-boundary protocol types shared between daemon and worker processes.
/// This module defines the wire contract — changes here affect all editor integrations.
module WorkerProtocol =

  /// Session identifier — opaque single-case DU enforcing validated 8-char hex format.
  /// Construct via SessionId.newId() or SessionId.validate; extract via SessionId.value.
  [<Struct; CustomComparison; CustomEquality>]
  type SessionId = private SessionId of string
    with
    override x.ToString() = let (SessionId s) = x in s
    override x.GetHashCode() = let (SessionId s) = x in s.GetHashCode()
    override x.Equals(obj) =
      match obj with
      | :? SessionId as other -> let (SessionId a) = x in let (SessionId b) = other in a = b
      | _ -> false
    interface IComparable with
      member x.CompareTo(obj) =
        match obj with
        | :? SessionId as other -> let (SessionId a) = x in let (SessionId b) = other in String.Compare(a, b, StringComparison.Ordinal)
        | _ -> invalidArg "obj" "not a SessionId"
    interface IComparable<SessionId> with
      member x.CompareTo(other) = let (SessionId a) = x in let (SessionId b) = other in String.Compare(a, b, StringComparison.Ordinal)
    interface IEquatable<SessionId> with
      member x.Equals(other) = let (SessionId a) = x in let (SessionId b) = other in a = b

  /// Operations on SessionId values.
  module SessionId =
    /// Compiled regex pattern matching valid session IDs: exactly 8 lowercase hex chars.
    let validPattern = System.Text.RegularExpressions.Regex(@"^[0-9a-f]{8}$", System.Text.RegularExpressions.RegexOptions.Compiled)

    /// Extract the raw string value from a SessionId.
    let value (SessionId s) = s

    /// Generate a new random SessionId (8-char lowercase hex).
    let newId () = SessionId (Guid.NewGuid().ToString("N").[..7])

    /// Validate a session ID from an untrusted source (HTTP, MCP).
    /// Session IDs are 8-char lowercase hex strings (truncated GUID).
    let validate (raw: string) : Result<SessionId, string> =
      match System.String.IsNullOrEmpty(raw) with
      | true -> Error "session ID is empty"
      | false ->
        match validPattern.IsMatch(raw) with
        | true -> Ok (SessionId raw)
        | false -> Error (sprintf "invalid session ID format: '%s'" raw)

  /// Lifecycle state of a managed session — no stringly-typed matching.
  [<RequireQualifiedAccess>]
  type SessionStatus =
    | Starting
    | Ready
    | Evaluating
    /// Worker is running a dotnet build or similar multi-second compilation step.
    /// Sets "Building…" status in the UI so the tool doesn't appear hung.
    | Building of buildReason: string
    | Faulted
    /// The worker is alive but the FSI host process it drives died on its own. The session's state was in
    /// that host and is gone; a reset starts a fresh one.
    | HostCrashed of crash: HostCrash
    | Restarting
    | Stopped

  /// Conversion and parsing utilities for SessionStatus.
  module SessionStatus =
    /// Convert a SessionStatus to its human-readable label string.
    let label = function
      | SessionStatus.Starting -> "Starting"
      | SessionStatus.Ready -> "Ready"
      | SessionStatus.Evaluating -> "Evaluating"
      | SessionStatus.Building reason -> sprintf "Building (%s)" reason
      | SessionStatus.Faulted -> "Faulted"
      | SessionStatus.HostCrashed _ -> "HostCrashed"
      | SessionStatus.Restarting -> "Restarting"
      | SessionStatus.Stopped -> "Stopped"

    /// Convert to SessionState for affordance checking.
    /// Building counts as Evaluating — the session is busy but accepting status queries.
    let toSessionState = function
      | SessionStatus.Starting -> SessionState.WarmingUp
      | SessionStatus.Ready -> SessionState.Ready
      | SessionStatus.Evaluating -> SessionState.Evaluating
      | SessionStatus.Building _ -> SessionState.Evaluating
      | SessionStatus.Faulted -> SessionState.Faulted
      | SessionStatus.HostCrashed _ -> SessionState.Faulted
      | SessionStatus.Restarting -> SessionState.WarmingUp
      | SessionStatus.Stopped -> SessionState.Faulted

    /// Parse a status label back into a SessionStatus. Handles "Building (reason)" format.
    let parse = function
      | "Starting" -> Result.Ok SessionStatus.Starting
      | "Ready" -> Result.Ok SessionStatus.Ready
      | "Evaluating" -> Result.Ok SessionStatus.Evaluating
      | "Faulted" -> Result.Ok SessionStatus.Faulted
      | "Restarting" -> Result.Ok SessionStatus.Restarting
      | "Stopped" -> Result.Ok SessionStatus.Stopped
      | "HostCrashed" -> Result.Error "HostCrashed carries the crash, which its label does not, so it cannot be parsed back"
      | s when s.StartsWith("Building (", StringComparison.Ordinal) ->
        let reason = s.[10 .. s.Length - 2]
        Result.Ok (SessionStatus.Building reason)
      | unknown -> Result.Error (sprintf "Unknown session status: '%s'" unknown)

    /// Can accept new work?
    let isOperational = function
      | SessionStatus.Ready -> true
      | _ -> false

    /// Alive (not stopped or faulted)?
    let isAlive = function
      | SessionStatus.Starting | SessionStatus.Ready
      | SessionStatus.Evaluating | SessionStatus.Building _
      | SessionStatus.Restarting -> true
      | SessionStatus.Faulted | SessionStatus.HostCrashed _ | SessionStatus.Stopped -> false

  /// A daemon-tracked worker process's id and, once it reports one, its HTTP port.
  type WorkerHandle = { Pid: int; Port: int option }

  /// What a restart is replacing. `ColdStart` is a real case with its own name:
  /// a Faulted or Stopped session has no worker to replace, so nothing can
  /// arrive late from one.
  [<RequireQualifiedAccess>]
  type PreviousWorker =
    /// The old worker's pid, kept ONLY so a late exit/ready event from that
    /// dying process can be recognized as stale and ignored (see the stale-pid
    /// guards in SessionManager). It is not a live worker.
    | Was of pid: int
    | ColdStart

  module PreviousWorker =
    let ofPid (pid: int option) : PreviousWorker =
      match pid with
      | Some p -> PreviousWorker.Was p
      | None -> PreviousWorker.ColdStart

    let pid (previous: PreviousWorker) : int option =
      match previous with
      | PreviousWorker.Was p -> Some p
      | PreviousWorker.ColdStart -> None

  /// Who faulted a session without saying why. Named, so a reader can tell
  /// "the worker told us it faulted" from "nothing was recorded" instead of
  /// each surface inventing its own sentence for a missing reason.
  [<RequireQualifiedAccess>]
  type FaultOrigin =
    /// The worker's own status report said Faulted and carried no text.
    | WorkerSelfReported
    /// The fault reached the registry with no reason and no earlier one to keep.
    | NotRecorded

  /// Why a session is faulted: what was reported, or who faulted it silently.
  /// Build a `Reported` with `FaultReason.report`, which turns blank text into
  /// an `Unexplained`, so a reader is never handed an empty reason.
  [<RequireQualifiedAccess>]
  type FaultReason =
    | Reported of message: string
    | Unexplained of origin: FaultOrigin
    /// A start that ran out of patience on every attempt it was given, with the whole story: what it
    /// waited for, how long, how many times, on what tier, and what the machine usually does.
    | StartTimedOut of failure: StartFailure

  module FaultReason =
    /// The reason for `message`; blank text is no reason at all.
    let report (message: string) : FaultReason =
      match String.IsNullOrWhiteSpace message with
      | true -> FaultReason.Unexplained FaultOrigin.NotRecorded
      | false -> FaultReason.Reported message

    /// The reason in words an agent or a person can act on. Never blank.
    let describe (reason: FaultReason) : string =
      match reason with
      | FaultReason.StartTimedOut failure -> StartEscalation.describe failure
      | FaultReason.Reported message when not (String.IsNullOrWhiteSpace message) -> message
      | FaultReason.Reported _
      | FaultReason.Unexplained FaultOrigin.NotRecorded ->
        "No reason was recorded for this fault. The daemon log has the details."
      | FaultReason.Unexplained FaultOrigin.WorkerSelfReported ->
        "The worker reported a fault without saying why. The daemon log has the details."

  /// The daemon's own live status for one managed session (SessionInfo.Status).
  /// Distinct from the worker's simpler self-reported SessionStatus (used in
  /// WorkerStatusSnapshot) — a worker process has no notion of "my own pid as
  /// tracked by my supervisor" or "the fault reason the daemon chose to record
  /// for me," so folding those into the wire type would force a worker to
  /// fabricate data it doesn't own. This type instead folds what used to be
  /// three independent optional fields on SessionInfo (FaultReason/WorkerPid/
  /// WorkerPort) into the status itself, so illegal combinations — Ready with
  /// no pid, a stale fault reason surviving into Ready, a stale port
  /// surviving into Faulted — become unrepresentable.
  [<RequireQualifiedAccess>]
  type SessionLifecycleStatus =
    | Starting of WorkerHandle
    | Ready of WorkerHandle
    | Evaluating of WorkerHandle
    /// Worker is running a dotnet build or similar multi-second compilation step.
    | Building of buildReason: string * worker: WorkerHandle
    /// The worker that faulted, when there is one: a warmup fault leaves the worker
    /// process alive (wedged in its FSI eval), and losing its handle here is what made
    /// it invisible to daemon shutdown and leaked it (issue #199). None only when no
    /// worker was ever started or it already exited.
    | Faulted of reason: FaultReason * worker: WorkerHandle option
    /// The worker process is alive and still has its handle, but its FSI host died on its own. Not dead: a
    /// reset through that worker is how the session comes back.
    | HostCrashed of worker: WorkerHandle * crash: HostCrash
    /// A restart in flight, and what it is replacing (see `PreviousWorker`).
    | Restarting of previous: PreviousWorker
    | Stopped

  /// Conversion and query utilities for SessionLifecycleStatus.
  module SessionLifecycleStatus =
    let workerPid = function
      | SessionLifecycleStatus.Starting w
      | SessionLifecycleStatus.Ready w
      | SessionLifecycleStatus.Evaluating w -> Some w.Pid
      | SessionLifecycleStatus.Building(_, w) -> Some w.Pid
      | SessionLifecycleStatus.HostCrashed(w, _) -> Some w.Pid
      | SessionLifecycleStatus.Restarting previous -> PreviousWorker.pid previous
      | SessionLifecycleStatus.Faulted(_, w) -> w |> Option.map (fun w -> w.Pid)
      | SessionLifecycleStatus.Stopped -> None

    let workerPort = function
      | SessionLifecycleStatus.Starting w
      | SessionLifecycleStatus.Ready w
      | SessionLifecycleStatus.Evaluating w -> w.Port
      | SessionLifecycleStatus.Building(_, w) -> w.Port
      | SessionLifecycleStatus.HostCrashed(w, _) -> w.Port
      | SessionLifecycleStatus.Faulted(_, w) -> w |> Option.bind (fun w -> w.Port)
      | SessionLifecycleStatus.Restarting _
      | SessionLifecycleStatus.Stopped -> None

    /// The handle of the worker this status is about, when it has one. Transitions into
    /// Faulted carry it forward (`Faulted` without it loses the pid daemon shutdown needs).
    let workerHandle = function
      | SessionLifecycleStatus.Starting w
      | SessionLifecycleStatus.Ready w
      | SessionLifecycleStatus.Evaluating w -> Some w
      | SessionLifecycleStatus.Building(_, w) -> Some w
      | SessionLifecycleStatus.HostCrashed(w, _) -> Some w
      | SessionLifecycleStatus.Faulted(_, w) -> w
      | SessionLifecycleStatus.Restarting _
      | SessionLifecycleStatus.Stopped -> None

    let faultReason = function
      | SessionLifecycleStatus.Faulted(reason, _) -> Some reason
      | _ -> None

    /// True for a status with no live worker and nothing coming back on its
    /// own — safe to release retained per-session state (recent output,
    /// adaptive live bindings) even though the session RECORD itself may
    /// still be kept around so the user can see why it died. `Restarting`
    /// is deliberately NOT dead: a replacement worker is already spawning,
    /// and the session is expected back shortly — reaping its state mid-swap
    /// would just make the dashboard flash empty for no reason. See
    /// `MemorySupervisor.SessionMemoryStatus.Dead`, which this maps onto.
    let isDead = function
      | SessionLifecycleStatus.Faulted _
      | SessionLifecycleStatus.Stopped -> true
      | SessionLifecycleStatus.Starting _
      | SessionLifecycleStatus.Ready _
      | SessionLifecycleStatus.Evaluating _
      | SessionLifecycleStatus.Building _
      | SessionLifecycleStatus.HostCrashed _
      | SessionLifecycleStatus.Restarting _ -> false

    /// Update the port on a status that carries a worker handle; a no-op on
    /// any status that doesn't (Faulted/Restarting/Stopped never do).
    let withWorkerPort (port: int option) = function
      | SessionLifecycleStatus.Starting w -> SessionLifecycleStatus.Starting { w with Port = port }
      | SessionLifecycleStatus.Ready w -> SessionLifecycleStatus.Ready { w with Port = port }
      | SessionLifecycleStatus.Evaluating w -> SessionLifecycleStatus.Evaluating { w with Port = port }
      | SessionLifecycleStatus.Building(reason, w) -> SessionLifecycleStatus.Building(reason, { w with Port = port })
      | SessionLifecycleStatus.HostCrashed(w, crash) -> SessionLifecycleStatus.HostCrashed({ w with Port = port }, crash)
      | other -> other

    let label = function
      | SessionLifecycleStatus.Starting _ -> "Starting"
      | SessionLifecycleStatus.Ready _ -> "Ready"
      | SessionLifecycleStatus.Evaluating _ -> "Evaluating"
      | SessionLifecycleStatus.Building(reason, _) -> sprintf "Building (%s)" reason
      | SessionLifecycleStatus.Faulted _ -> "Faulted"
      | SessionLifecycleStatus.HostCrashed _ -> "HostCrashed"
      | SessionLifecycleStatus.Restarting _ -> "Restarting"
      | SessionLifecycleStatus.Stopped -> "Stopped"

    /// Convert to SessionState for affordance checking.
    let toSessionState = function
      | SessionLifecycleStatus.Starting _ -> SessionState.WarmingUp
      | SessionLifecycleStatus.Ready _ -> SessionState.Ready
      | SessionLifecycleStatus.Evaluating _ -> SessionState.Evaluating
      | SessionLifecycleStatus.Building _ -> SessionState.Evaluating
      | SessionLifecycleStatus.Faulted _ -> SessionState.Faulted
      | SessionLifecycleStatus.HostCrashed _ -> SessionState.Faulted
      | SessionLifecycleStatus.Restarting _ -> SessionState.WarmingUp
      | SessionLifecycleStatus.Stopped -> SessionState.Faulted

    /// Can accept new work?
    let isOperational = function
      | SessionLifecycleStatus.Ready _ -> true
      | _ -> false

    /// Alive (not stopped or faulted)?
    let isAlive = function
      | SessionLifecycleStatus.Starting _ | SessionLifecycleStatus.Ready _
      | SessionLifecycleStatus.Evaluating _ | SessionLifecycleStatus.Building _
      | SessionLifecycleStatus.Restarting _ -> true
      | SessionLifecycleStatus.Faulted _ | SessionLifecycleStatus.HostCrashed _ | SessionLifecycleStatus.Stopped -> false

    /// Reconcile the daemon's own lifecycle status with what the worker
    /// itself just self-reported (WorkerStatusSnapshot.Status, the simpler
    /// wire-protocol SessionStatus). The worker's report carries no pid/port
    /// — it has no notion of how the daemon is tracking it — so those are
    /// carried over from whatever the daemon currently has recorded.
    ///
    /// Faulted and Stopped are TERMINAL: once the daemon has recorded one, a
    /// live worker report can never undo it, no matter what it says. A `Get
    /// Status` reply can legitimately arrive from a worker that has not
    /// caught up to its own death yet — a hung process the parent-death
    /// watchdog hasn't reaped, a reply that raced the fault the daemon
    /// already learned about through another channel (WorkerExited, a spawn
    /// failure) — and taking that reply at face value flips the registry
    /// right back to "Starting"/"Ready". That is exactly how `/health` and
    /// `get_fsi_status` could disagree with a session's own registry entry:
    /// the caller of this function (`get_fsi_status`, Mcp.fs) writes
    /// `reconciled` straight back into the registry whenever it differs, so
    /// the old, un-sticky version did not just MISREPORT a faulted session —
    /// polling it could resurrect it. A genuine restart never goes through
    /// this function: it replaces the registry entry outright with a fresh
    /// status, so making the terminal cases sticky here closes only the
    /// stale-poll hole, not restart.
    let ofWorkerReport (current: SessionLifecycleStatus) (reported: SessionStatus) : SessionLifecycleStatus =
      match current with
      | SessionLifecycleStatus.Faulted _
      | SessionLifecycleStatus.Stopped -> current
      | _ ->
      // A report that says a worker is alive needs a worker to attach it to. With
      // no known pid (a cold restart) it cannot say whose it is, and a pid of 0
      // would be a worker that never existed, so the status stands.
      let attributed (build: WorkerHandle -> SessionLifecycleStatus) : SessionLifecycleStatus =
        match workerPid current with
        | Some pid -> build { Pid = pid; Port = workerPort current }
        | None -> current
      match reported with
      | SessionStatus.Starting -> attributed SessionLifecycleStatus.Starting
      | SessionStatus.Ready -> attributed SessionLifecycleStatus.Ready
      | SessionStatus.Evaluating -> attributed SessionLifecycleStatus.Evaluating
      | SessionStatus.Building reason -> attributed (fun handle -> SessionLifecycleStatus.Building (reason, handle))
      | SessionStatus.Faulted -> SessionLifecycleStatus.Faulted (FaultReason.Unexplained FaultOrigin.WorkerSelfReported, workerHandle current)
      | SessionStatus.HostCrashed crash -> attributed (fun handle -> SessionLifecycleStatus.HostCrashed (handle, crash))
      | SessionStatus.Restarting -> SessionLifecycleStatus.Restarting (PreviousWorker.ofPid (workerPid current))
      | SessionStatus.Stopped -> SessionLifecycleStatus.Stopped

  /// All messages the daemon can send to a worker process.
  /// Where the session's code runs, as far as a profiler is concerned: the process to attach to.
  [<RequireQualifiedAccess>]
  type HostProcess =
    /// In a host process of its own, with this process id.
    | Isolated of pid: int
    /// Inside the worker process itself, so there is no process that holds only the user's code.
    | InWorker
    /// The session has no running FSI (it is starting, faulted or stopped).
    | NotRunning

  [<RequireQualifiedAccess>]
  type WorkerMessage =
    | EvalCode of code: string * replyId: string
    | CheckCode of code: string * replyId: string
    | TypeCheckWithSymbols of code: string * filePath: string * replyId: string
    | GetCompletions of code: string * cursorPos: int * limit: Features.AutoCompletion.CompletionLimit * replyId: string
    /// The FCS tooltip for the named candidate at a caret. CompletionEntry carries no description across the worker
    /// wire (a closure cannot be serialized), so the signature tool asks the one process holding FCS for just the one
    /// tooltip it needs — one extra completion query instead of a description for every candidate in the set.
    | DescribeCompletion of code: string * cursorPos: int * name: string * replyId: string
    /// Every definition and use of a qualified name in the session's projects, each checked by the compiler under one
    /// budget (`Timeouts.referencesCheck`). The answer says which projects it covers.
    | GetReferences of qualifiedName: string * replyId: string
    /// The process id of the host the session's FSI runs in, for the profile tool to record.
    | GetHostProcess of replyId: string
    | CancelEval
    /// Cancel the eval of ONE request, named by the `replyId` its `EvalCode` carried: a timeout's cancel, which must never touch another
    /// caller's eval. If that eval is running it is interrupted, if it is queued it never runs, if it has answered nothing happens.
    | CancelEvalRequest of replyId: string
    | LoadScript of filePath: string * replyId: string
    | ResetSession of replyId: string
    | HardResetSession of rebuild: bool * replyId: string
    /// Bring the FSI host up to the build on disk, by a reset without a rebuild, if that loses nothing the user has in it (no
    /// eval running, no definitions, no init script values, no buffer's tests, no test run: one in flight finishes first). The
    /// answer says which.
    | LevelRepl of replyId: string
    | GetStatus of replyId: string
    /// Pulled by the daemon on demand, AFTER an eval reply — never attached
    /// to one. Building the live-value snapshot (reflection walk + JSON) used
    /// to sit between the eval finishing and the caller getting its result;
    /// this request lets the daemon ask for it separately (roast-4 #2).
    | GetLiveValues of replyId: string
    /// A click on a "not evaluated" row of the live-bindings pane: run that one getter under containment and answer with the
    /// binding walked again. `path` is the labels from the binding down to the member.
    | EvaluateLiveMember of binding: string * path: string list * replyId: string
    /// Choose how much of a class the live-values walk may run, for this session from now on. Answered with a fresh reading.
    | SetValueWalk of mode: ValueWalk * replyId: string
    | RunTests of tests: Features.LiveTesting.TestCase array * maxParallelism: int * replyId: string
    | GetTestDiscovery of replyId: string
    /// Identity-preserving whole-file eval of a (possibly unsaved) editor
    /// buffer for as-you-type live testing (live-testing-asyoutype-plan.md
    /// Brief 3): `content` is evaluated through the same `EvalMode.File`
    /// CompilationContext transform the file-watcher's on-disk reload uses,
    /// with eval-time test discovery FORCED (Brief 2's `liveTestRediscover`
    /// flag) so a brand-new or edited `[<Tests>]` value is scanned even when
    /// it detours no existing method. `filePath` is used only for parsing/
    /// identity (module-path derivation, diagnostics); the file on disk is
    /// never read or written by this message.
    | EvalLiveTestFile of filePath: string * content: string * replyId: string
    | GetInstrumentationMaps of replyId: string
    | RunApp of project: string * previous: AppRun.PreviousAddress * replyId: string
    | StopApp of scope: AppRun.StopScope * replyId: string
    /// Long poll: answered when the app is no longer Running with this run id.
    | AwaitAppChange of runId: string * replyId: string
    /// Hold one test for a debugger. Answered at once with the process to attach to and the ticket that releases it.
    | DebugTestBegin of test: Features.LiveTesting.TestCase * replyId: string
    /// Release the held test (the editor's debugger is attached) and wait up to `park` for it to finish. Safe to repeat.
    | DebugTestContinue of ticket: string * park: TimeSpan * replyId: string
    /// Choose where this worker's save pipeline takes its saves from. A trunk session takes them from landings only.
    | SetSaveSource of source: Features.TrunkFollow.SaveSource * replyId: string
    /// A landing moved these files under the worker. Run the save pipeline over each, the same one a person's save takes, and
    /// answer with what it said about every file.
    | ApplySaves of files: Features.TrunkFollow.SavedFile list * replyId: string
    | Shutdown

  /// F# compiler diagnostic serialized for worker→daemon transport.
  type WorkerDiagnostic = {
    Severity: Features.Diagnostics.DiagnosticSeverity
    Message: string
    StartLine: int
    StartColumn: int
    EndLine: int
    EndColumn: int
    /// The FCS diagnostic's stable `ErrorNumber` (the "39" in "FS0039"), or 0
    /// when not derived from a compiler diagnostic. See roast-5 item #10.
    ErrorNumber: int
  }

  /// Conversion from wire-format WorkerDiagnostic to domain Diagnostic.
  module WorkerDiagnostic =
    /// Convert a WorkerDiagnostic to the rich Features.Diagnostics.Diagnostic type.
    let toDiagnostic (wd: WorkerDiagnostic) : Features.Diagnostics.Diagnostic =
      { Message = wd.Message
        Subcategory = ""
        Range = { StartLine = wd.StartLine; StartColumn = wd.StartColumn
                  EndLine = wd.EndLine; EndColumn = wd.EndColumn }
        Severity = wd.Severity
        ErrorNumber = wd.ErrorNumber }

  /// Point-in-time snapshot of worker session health and performance metrics.
  type WorkerStatusSnapshot = {
    Status: SessionStatus
    StatusMessage: string option
    EvalCount: int
    AvgDurationMs: int64
    MinDurationMs: int64
    MaxDurationMs: int64
    /// The loaded projects as the worker classified them (only it has the MSBuild properties).
    Projects: ClassifiedProject list
    /// The version of SageFs.Core the WORKER PROCESS actually has loaded —
    /// reflected inside the worker itself (SageFs.Host/WorkerMain.fs), not
    /// re-derived by the daemon. The daemon's own SageFs.Core.dll is a
    /// SEPARATE process's assembly and can be older than what a freshly
    /// rebuilt session's worker just loaded (the daemon isn't redeployed on
    /// every `hard_reset_fsi_session rebuild=true` — only the worker is) —
    /// get_fsi_status used to report the daemon's own version labeled as
    /// "the session's" (Mcp.fs's old loadedCoreVersion(), reflecting
    /// typeof<SageFsError>.Assembly from INSIDE the daemon process), which
    /// told an agent to trust a number that was never the worker's.
    CoreVersion: string
  }

  /// Wire-friendly symbol reference for TypeCheckWithSymbols response
  type WorkerSymbolRef = {
    SymbolFullName: string
    IsFromDefinition: bool
    FilePath: string
    Line: int
  }

  /// Conversion between wire-format WorkerSymbolRef and domain SymbolReference.
  module WorkerSymbolRef =
    /// Convert a domain SymbolReference to the wire-friendly WorkerSymbolRef format.
    let fromDomain (sr: Features.LiveTesting.SymbolReference) : WorkerSymbolRef =
      { SymbolFullName = sr.SymbolFullName
        IsFromDefinition = sr.UseKind = Features.LiveTesting.SymbolUseKind.Definition
        FilePath = sr.FilePath
        Line = sr.Line }

    /// Convert a wire-friendly WorkerSymbolRef back to the domain SymbolReference.
    /// Definition/Reference distinction is encoded as a bool on the wire.
    let toDomain (ws: WorkerSymbolRef) : Features.LiveTesting.SymbolReference =
      { SymbolFullName = ws.SymbolFullName
        UseKind =
          match ws.IsFromDefinition with
          | true -> Features.LiveTesting.SymbolUseKind.Definition
          | false -> Features.LiveTesting.SymbolUseKind.Reference
        UsedInTestId = None
        FilePath = ws.FilePath
        Line = ws.Line }

  /// All responses a worker process can send back to the daemon.
  [<RequireQualifiedAccess>]
  type WorkerResponse =
    | EvalResult of replyId: string * result: Result<string, SageFsError> * diagnostics: WorkerDiagnostic list * metadata: Map<string, string>
    | CheckResult of replyId: string * diagnostics: WorkerDiagnostic list
    | TypeCheckWithSymbolsResult of replyId: string * diagnostics: WorkerDiagnostic list * symbolRefs: WorkerSymbolRef list
    /// The candidates with the kind FCS gave each and the size of the set they came from, or why none could be listed.
    | CompletionResult of replyId: string * answer: Features.AutoCompletion.CompletionAnswer<Features.AutoCompletion.CompletionEntry>
    /// Reply to DescribeCompletion: the candidate's tooltip text, empty when the name is not in the set or FCS
    /// offered no description. An empty tooltip is an answer, not a failure to reach the worker.
    | DescriptionResult of replyId: string * description: string
    /// Reply to GetReferences: what each project of the session said. The scope a reader may claim is derived from it
    /// (`ReferenceReply.ofAnswer`), never carried beside it.
    | ReferencesResult of replyId: string * answer: Features.ReferencesAnswer
    /// Reply to GetHostProcess.
    | HostProcessResult of replyId: string * host: HostProcess
    | StatusResult of replyId: string * status: WorkerStatusSnapshot
    /// Reply to GetLiveValues: the same JSON a Features.LiveValueTree.LiveValueSnapshot
    /// serializes to today (the daemon already deserializes that type).
    /// The JSON is a LiveBindingsPane.LiveValuesReading: the snapshot, the mode it was walked in and who chose the mode.
    | LiveValuesResult of replyId: string * readingJson: string
    /// Reply to EvaluateLiveMember: the JSON of a FsiProtocol.MemberOutcome.
    | LiveMemberResult of replyId: string * outcomeJson: string
    | EvalCancelled of wasRunning: bool
    | ResetResult of replyId: string * result: Result<unit, SageFsError>
    | HardResetResult of replyId: string * result: Result<string, SageFsError>
    /// Reply to LevelRepl.
    | LevelResult of replyId: string * answer: LevelAnswer
    | ScriptLoaded of replyId: string * result: Result<string, SageFsError>
    | TestRunResults of replyId: string * results: Features.LiveTesting.TestRunResult array
    | InitialTestDiscovery of tests: Features.LiveTesting.TestCase array * providers: Features.LiveTesting.ProviderDescription list
    /// Reply to EvalLiveTestFile. Mirrors InitialTestDiscovery's `(tests,
    /// providers)` shape — same wire vocabulary, not a forked one — but
    /// wrapped in a Result so a parse/eval failure is a first-class DU case
    /// (fail-closed, Invariant 4 of live-testing-asyoutype-plan.md §2)
    /// instead of an exception: on Error, the worker's dynamic discovery and
    /// run-test slots are left untouched and the caller must retain its
    /// last-good state rather than wipe to a false-empty or false-green view.
    /// On Ok, `tests` is already the LIVE MERGE (TestDiscoveryMerge.merge) of
    /// the compiled baseline with the freshly eval'd dynamic discovery.
    | EvalLiveTestFileResult of
        replyId: string *
        result: Result<Features.LiveTesting.TestCase array * Features.LiveTesting.ProviderDescription list, SageFsError>
    | InstrumentationMapsResult of replyId: string * maps: Features.LiveTesting.InstrumentationMap array
    | AppRunResult of replyId: string * result: Result<AppRun.AppRunState, SageFsError>
    /// Reply to DebugTestBegin and DebugTestContinue: the host agent's `TestDebug.DebugBegin` or `TestDebug.DebugProgress`
    /// as wire JSON (those types live in the host's own sources, which this file precedes, so they cannot be named here;
    /// the daemon read what it asked for back with `Serialization.tryDeserialize`).
    | DebugTestAnswer of replyId: string * answerJson: string
    /// Reply to SetSaveSource: the source the worker now takes its saves from.
    | SaveSourceSet of replyId: string * source: Features.TrunkFollow.SaveSource
    /// Reply to ApplySaves: what the save pipeline said about every file (`Delivered`), or that this worker has no hot reload
    /// pipeline to ask (`NoPipeline`).
    | SavesApplied of replyId: string * outcome: Features.TrunkFollow.SessionOutcome
    | WorkerReady
    | WorkerShuttingDown
    | WorkerError of SageFsError

  /// Transport abstraction — a function, not an interface.
  /// Same signature works for named pipes, HTTP, or in-process.
  type SessionProxy = WorkerMessage -> Async<WorkerResponse>

  /// Which messages count as the session actually being USED, as opposed to
  /// merely being checked on. `SessionInfo.LastActivity` (and therefore the
  /// dashboard's idle detection, `SessionDisplay.displayStatus`) is only ever
  /// as honest as this classification — a `GetStatus` poll must never count,
  /// or a genuinely idle session could never show idle again.
  [<RequireQualifiedAccess>]
  module WorkerMessage =
    let isActivity = function
      | WorkerMessage.EvalCode _
      | WorkerMessage.CheckCode _
      | WorkerMessage.TypeCheckWithSymbols _
      | WorkerMessage.GetCompletions _
      | WorkerMessage.DescribeCompletion _
      | WorkerMessage.GetReferences _
      | WorkerMessage.LoadScript _
      | WorkerMessage.RunTests _
      | WorkerMessage.EvaluateLiveMember _
      | WorkerMessage.EvalLiveTestFile _
      | WorkerMessage.RunApp _
      | WorkerMessage.StopApp _
      | WorkerMessage.ApplySaves _
      | WorkerMessage.DebugTestBegin _ -> true
      | WorkerMessage.CancelEval
      | WorkerMessage.CancelEvalRequest _
      | WorkerMessage.GetHostProcess _
      | WorkerMessage.ResetSession _
      | WorkerMessage.HardResetSession _
      | WorkerMessage.LevelRepl _
      | WorkerMessage.GetStatus _
      | WorkerMessage.GetLiveValues _
      | WorkerMessage.SetValueWalk _
      | WorkerMessage.GetTestDiscovery _
      | WorkerMessage.GetInstrumentationMaps _
      | WorkerMessage.AwaitAppChange _
      | WorkerMessage.DebugTestContinue _
      | WorkerMessage.SetSaveSource _
      | WorkerMessage.Shutdown -> false

  /// What a message the daemon sends puts into (or takes out of) the worker's FSI session, as far as a confirming build
  /// needs to know: a swap of the worker drops all of it.
  [<RequireQualifiedAccess>]
  type WorkPut =
    /// Evaluated by hand: a REPL eval, or a script loaded.
    | HandEval
    /// The live loop evaluated this file's editor buffer.
    | Buffer of file: string
    /// A reset emptied the session.
    | Cleared
    /// A test is held in the worker's host for a debugger. A swap of the worker would take the host, and the hold with it.
    | DebugHold
    /// The held test ended or was never held. No message says so: the daemon's route reads the host's answer and notes it.
    | DebugReleased
    /// Nothing the session would miss.
    | Nothing

  [<RequireQualifiedAccess>]
  module WorkPut =
    /// What this message puts into the session. Only the messages that define things, or empty the session, say
    /// anything; the rest is `Nothing`.
    let ofMessage (message: WorkerMessage) : WorkPut =
      match message with
      | WorkerMessage.EvalCode _
      | WorkerMessage.LoadScript _ -> WorkPut.HandEval
      | WorkerMessage.EvalLiveTestFile (file, _, _) -> WorkPut.Buffer file
      | WorkerMessage.ResetSession _
      | WorkerMessage.HardResetSession _ -> WorkPut.Cleared
      // A release is still the hold: it renews the daemon's note of it, so a test stopped at a breakpoint stays counted for as
      // long as its editor keeps asking.
      | WorkerMessage.DebugTestBegin _
      | WorkerMessage.DebugTestContinue _ -> WorkPut.DebugHold
      // Every other message reads or runs what the session already holds. Each is listed, so a new message cannot slip
      // by unconsidered.
      | WorkerMessage.CheckCode _
      | WorkerMessage.TypeCheckWithSymbols _
      | WorkerMessage.GetCompletions _
      | WorkerMessage.DescribeCompletion _
      | WorkerMessage.GetReferences _
      | WorkerMessage.CancelEval
      | WorkerMessage.CancelEvalRequest _
      | WorkerMessage.LevelRepl _
      | WorkerMessage.GetStatus _
      | WorkerMessage.GetLiveValues _
      | WorkerMessage.EvaluateLiveMember _
      | WorkerMessage.SetValueWalk _
      | WorkerMessage.RunTests _
      | WorkerMessage.GetTestDiscovery _
      | WorkerMessage.GetInstrumentationMaps _
      | WorkerMessage.GetHostProcess _
      | WorkerMessage.RunApp _
      | WorkerMessage.StopApp _
      | WorkerMessage.AwaitAppChange _
      | WorkerMessage.SetSaveSource _
      | WorkerMessage.ApplySaves _
      | WorkerMessage.Shutdown -> WorkPut.Nothing

  /// What a reply says happened to the worker's FSI host.
  [<RequireQualifiedAccess>]
  type HostChange =
    /// Replaced by a host built from the build on disk, by a hard reset: the manager takes it as a rebuilt host.
    | HostRebuilt
    /// The same, by a level the manager asked for: the manager judges that answer itself (a save that landed meanwhile reopens the gap).
    | HostLeveled
    /// Replaced by a host warmed on the build the old one ran (a soft reset).
    | HostRewarmed
    | HostUntouched

  /// What a reply says about the worker's FSI host. Every case is listed, so a new reply cannot slip by unconsidered.
  [<RequireQualifiedAccess>]
  module WorkerResponse =
    /// What a reply says happened to the host: a hard reset that resolved Ok, or a level that answered Leveled, built it from the
    /// build on disk; a soft reset that resolved Ok warmed a new one on the build it had.
    let hostChange (response: WorkerResponse) : HostChange =
      match response with
      | WorkerResponse.HardResetResult(_, Result.Ok _) -> HostChange.HostRebuilt
      | WorkerResponse.LevelResult(_, LevelAnswer.Leveled) -> HostChange.HostLeveled
      | WorkerResponse.ResetResult(_, Result.Ok _) -> HostChange.HostRewarmed
      | WorkerResponse.HardResetResult(_, Result.Error _)
      | WorkerResponse.ResetResult(_, Result.Error _)
      | WorkerResponse.LevelResult(_, LevelAnswer.LevelDeferred _)
      | WorkerResponse.LevelResult(_, LevelAnswer.LevelFailed _)
      | WorkerResponse.EvalResult _
      | WorkerResponse.CheckResult _
      | WorkerResponse.TypeCheckWithSymbolsResult _
      | WorkerResponse.CompletionResult _
      | WorkerResponse.DescriptionResult _
      | WorkerResponse.ReferencesResult _
      | WorkerResponse.HostProcessResult _
      | WorkerResponse.StatusResult _
      | WorkerResponse.LiveValuesResult _
      | WorkerResponse.LiveMemberResult _
      | WorkerResponse.EvalCancelled _
      | WorkerResponse.ScriptLoaded _
      | WorkerResponse.TestRunResults _
      | WorkerResponse.InitialTestDiscovery _
      | WorkerResponse.EvalLiveTestFileResult _
      | WorkerResponse.InstrumentationMapsResult _
      | WorkerResponse.AppRunResult _
      | WorkerResponse.DebugTestAnswer _
      | WorkerResponse.SaveSourceSet _
      | WorkerResponse.SavesApplied _
      | WorkerResponse.WorkerReady
      | WorkerResponse.WorkerShuttingDown
      | WorkerResponse.WorkerError _ -> HostChange.HostUntouched

  /// Wrapping helpers for `SessionProxy` — kept next to the type so every
  /// place that resolves a proxy from worker URLs (`SessionManagementOps.GetProxy`,
  /// `EffectDeps.GetProxy`) can apply the SAME behavior instead of hand-rolling it.
  module SessionProxy =
    /// Wrap a proxy so every activity-bearing message (see `WorkerMessage.isActivity`)
    /// calls `touch` before being sent. This is the one place `TouchSession`
    /// gets posted — no route into a worker can forget it, because none of
    /// them call the worker any other way than through a `SessionProxy`.
    let touching (touch: unit -> unit) (proxy: SessionProxy) : SessionProxy =
      fun msg ->
        match WorkerMessage.isActivity msg with
        | true -> touch ()
        | false -> ()
        proxy msg

    /// Wrap a proxy so every message that defines something in the worker's session, or empties it, calls `put` before it
    /// is sent. A confirming build asks what a swap of the worker would lose, and this is where that is counted: every
    /// route into a worker goes through a proxy, so none can forget to say it.
    let notingWork (put: WorkPut -> unit) (proxy: SessionProxy) : SessionProxy =
      fun msg ->
        match WorkPut.ofMessage msg with
        | WorkPut.Nothing -> ()
        | work -> put work
        proxy msg

    /// Wrap a proxy so a hard reset of the worker's own FSI host that resolves Ok calls `rebuilt` before the caller hears the
    /// answer. The host is then built from the build on disk, so a session that was behind its app is being brought level,
    /// whoever asked for the reset (an editor, the dashboard, a level). Nothing else the worker says is touched.
    let observingHostRebuilds (rebuilt: unit -> unit) (proxy: SessionProxy) : SessionProxy =
      fun msg ->
        async {
          let! response = proxy msg
          // Only a hard reset is answered with a resolved `HardResetResult`, so the reply alone says it.
          match WorkerResponse.hostChange response with
          | HostChange.HostRebuilt -> rebuilt ()
          | HostChange.HostLeveled
          | HostChange.HostRewarmed
          | HostChange.HostUntouched -> ()
          return response
        }

  /// Metadata for a managed session — displayed in dashboard, stored in persistence.
  type SessionInfo = {
    Id: SessionId
    Name: string option
    Projects: string list
    WorkingDirectory: string
    SolutionRoot: string option
    CreatedAt: DateTime
    LastActivity: DateTime
    Status: SessionLifecycleStatus
    Workflow: WorkflowTypes.SessionWorkflow
    /// The project currently in focus for "Run App" operations.
    ActiveProject: string option
    /// Classification of all projects loaded in this session.
    ProjectRoles: ClassifiedProject list
    /// The app this session runs ("Run App"), as the user should see it.
    App: AppRun.AppRunState
    /// What the last rebuild of this session did, recorded by SessionManager
    /// for every caller (MCP, dashboard, live testing, app run).
    Rebuild: LastRebuild
    /// What the worker last said a save did to the running process, recorded
    /// by SessionManager from the worker's reload stream.
    Reload: SessionReload
    /// Whether the REPL and live tests run the same build as the app. Folded by SessionManager from the worker's reload stream,
    /// and cleared when the worker is replaced.
    Freshness: ReplFreshness
  }

  /// Utilities for deriving display-friendly paths from session metadata.
  module SessionInfo =
    /// Walk up from `startDir` looking for the checkout root — a directory
    /// carrying a checkout marker (`.git`, directory OR file — a worktree's
    /// `.git` is a file). Delegates to `Checkout.classify`/`Checkout.root`;
    /// kept as its own function (same name/signature as before) because
    /// every existing caller resolves a plain `string option` root and does
    /// not need the fuller `Checkout` classification (worktree branch, "not
    /// a git checkout" vs "no marker found") — see `SessionInfo.checkout`
    /// below for that. FIXED: this used to check `Directory.Exists ".git"`
    /// only, so from inside a git worktree it walked past the worktree's
    /// `.git` FILE straight to the main checkout's `.git` DIRECTORY further
    /// up and returned the WRONG (main checkout's) root — see
    /// sagefs-multiagent-vision.md §1.6 #2.
    let findGitRoot (startDir: string) : string option =
      Checkout.root (Checkout.classify startDir)

    /// The checkout a session's working directory sits in — a MAIN checkout,
    /// a git WORKTREE (with its own branch), or no git checkout at all.
    /// Computed on demand from `WorkingDirectory` rather than stored on
    /// `SessionInfo`: `SessionInfo` is constructed as a full record literal
    /// at ~50 call sites across the daemon and test suite, and `Checkout`
    /// classification is a few cheap filesystem stats, so storing it would
    /// only risk staleness for zero benefit over computing it where needed
    /// (routing, list_sessions, the sidebar).
    let checkout (info: SessionInfo) : Checkout.Checkout =
      Checkout.classify info.WorkingDirectory

    /// `info` as a faulted tombstone: faulted status, activity stamped. The worker
    /// handle rides along while the process lives (issue #199); callers pass None
    /// once it has exited, so a recycled pid is never killed by shutdown.
    let faultedInfo (reason: FaultReason) (worker: WorkerHandle option) (info: SessionInfo) : SessionInfo =
      { info with
          Status = SessionLifecycleStatus.Faulted(reason, worker)
          LastActivity = DateTime.UtcNow }

    /// Walk up from workingDir to find the nearest directory containing .sln or .slnx.
    /// Skips directories that do not exist (graceful for tests and missing paths).
    let findSolutionRoot (workingDir: string) =
      let rec walk (dir: string) =
        let parent = Path.GetDirectoryName dir
        match isNull parent || parent = dir with
        | true -> None
        | false ->
          let hasSln =
            Directory.Exists dir &&
            (Directory.GetFiles(dir, "*.sln")
             |> Array.append (Directory.GetFiles(dir, "*.slnx"))
             |> Array.isEmpty
             |> not)
          match hasSln with
          | true -> Some dir
          | false -> walk parent
      walk workingDir

    /// Extract a short display name: last path segment of solution root or working dir.
    let displayName (info: SessionInfo) =
      let getLastSegment (path: string) =
        let normalized = path.TrimEnd('/', '\\').Replace('\\', '/')
        Path.GetFileName normalized
      match info.SolutionRoot with
      | Some root -> getLastSegment root
      | None -> getLastSegment info.WorkingDirectory

  /// The daemon-to-worker wire: `Json.workerWire` (camelCase keys, F# unions as adjacent tags).
  /// This module is the wire's name inside the protocol; `SageFs.Json` owns how it is written.
  module Serialization =
    /// The wire's options object, for the rare caller that needs one.
    let jsonOptions = Json.optionsOf Json.workerWire

    /// Serialize a value to the wire's JSON text.
    let serialize<'T> (value: 'T) : string =
      Json.serialize Json.workerWire value

    /// Read wire JSON back into a value. A payload that does not parse, or does not have the
    /// shape of `'T`, is an `Error` carrying why.
    let tryDeserialize<'T> (json: string) : Result<'T, SageFsError> =
      Json.deserialize<'T> Json.workerWire json
      |> Result.mapError (fun error -> SageFsError.JsonParseError("the worker wire", JsonError.describe error))

    /// `tryDeserialize` that raises a `JsonException` carrying the reason. It stays for the callers
    /// in SageFs/ that still expect a value back; new code uses `tryDeserialize` and handles the
    /// Error.
    let deserialize<'T> (json: string) : 'T =
      match tryDeserialize<'T> json with
      | Result.Ok value -> value
      | Result.Error error -> raise (System.Text.Json.JsonException(SageFsError.describe error))
