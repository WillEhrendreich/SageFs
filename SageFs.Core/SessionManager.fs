namespace SageFs

open System
open System.Diagnostics
open System.IO
open System.Threading
open SageFs.WorkerProtocol
open SageFs.Utils
open SageFs.ProjectLoading

/// ROLE: Erlang-style supervisor for FSI worker sub-processes via MailboxProcessor.
///   SessionCommand DU serializes all mutations through a single agent loop.
///   Immutable QuerySnapshot published after each command for lock-free CQRS reads.
/// Weight: Chesterton's fence — actor serialization prevents FSI worker threading bugs.
/// Assumes (2026-03): All write operations go through the MailboxProcessor loop.
///   CQRS snapshot bypass added 2026-01 so reads (dashboard, SSE) never block behind
///   slow writes (dotnet build ~30s). See SessionManagerCqrsTests for the problem demo.
/// Invalidates-when: Worker processes become thread-safe, making mailbox serialization
///   unnecessary. Or when read latency < 5ms without CQRS (measure, don't guess).
/// Danger: Adding reads inside the mailbox loop — causes p99 > 200ms during slow writes.
///   Spawning workers outside the agent — races on ManagerState.Sessions map.
module SessionManager =

  type SpawnedWorker = WorkerSpawn.SpawnedWorker

  type ManagedSession = {
    Info: SessionInfo
    Process: Process
    Proxy: SessionProxy
    /// Worker HTTP base URL for direct endpoint access.
    WorkerBaseUrl: string
    /// Original spawn target — needed for restart. `Bare` is explicit here;
    /// there is no empty target list meaning discovery.
    Targets: SessionProjectTarget list
    WorkingDir: string
    AutoOpenNamespaces: bool
    /// Session workflow — preserved across restarts and standby swaps.
    Workflow: WorkflowTypes.SessionWorkflow
    /// Per-session restart tracking.
    RestartState: RestartPolicy.State
    /// The generation of the Run or Stop that last claimed the session's app
    /// (its state is Info.App). This mailbox is the app's single owner.
    AppGeneration: AppRun.RunGeneration
    /// Classification of all projects loaded in this session.
    ProjectRoles: ClassifiedProject list
    /// Identity `(assemblyVersion, originalBuildWriteTimeUtc)` of the session
    /// project's own SageFs.Core build adopted into this worker at spawn, or
    /// `None` when the session does not self-host SageFs.Core. Compared against
    /// the newest build on disk to surface the self-host staleness signal.
    AdoptedCore: (string * DateTime) option
  }

  [<RequireQualifiedAccess>]
  type SessionCommand =
    | CreateSession of
        targets: SessionProjectTarget list *
        workingDir: string *
        autoOpenNamespaces: bool *
        workflow: WorkflowTypes.SessionWorkflow *
        AsyncReplyChannel<Result<SessionInfo, SageFsError>>
    /// Answered at once: the session leaves the registry and its workers leave on a side thread (WorkerReaper).
    | StopSession of
        SessionId *
        AsyncReplyChannel<Result<unit, SageFsError>>
    /// Internal: a stopped session's worker has been seen leaving, or outliving its kill.
    | WorkerReaped of SessionId * workerPid: int * WorkerReaper.Fate
    /// Answered when none of the session's stopped workers is still exiting (at once if none ever was).
    | AwaitWorkersGone of SessionId * AsyncReplyChannel<WorkerReaper.Settled>
    | RestartSession of
        SessionId *
        plan: RestartPlan *
        AsyncReplyChannel<Result<string, SageFsError>>
    /// Internal: a cold rebuild started off the mailbox loop has finished.
    /// The carrying reply channel is replied to here so the original caller
    /// still receives the FINAL restart result (Ok respawn / Error) without
    /// ever blocking the loop on `dotnet build`.
    | RebuildCompleted of
        SessionId *
        buildResult: Result<string, SageFsError> *
        AsyncReplyChannel<Result<string, SageFsError>>
    | GetSession of
        SessionId *
        AsyncReplyChannel<ManagedSession option>
    | ListSessions of
        AsyncReplyChannel<SessionInfo list>
    | TouchSession of SessionId
    /// A worker missed its health probes; the mailbox validates its Process incarnation before terminating it.
    | WorkerHealthProbeMissed of SessionId * Process * WorkerHandle * reason: string
    | WorkerExited of SessionId * workerPid: int * exitCode: int
    | WorkerReady of SessionId * workerPid: int * baseUrl: string * SessionProxy
    | WorkerTestDiscovery of SessionId * TestDiscoveryReport
    /// Ask the session's Ready worker for its tests and maps again, without the watchdog. Answered once the asks are sent.
    | RefetchLiveTestingState of SessionId * AsyncReplyChannel<Result<unit, WorkerPostReady.RefetchRefusal>>
    /// A refetch's answer, tagged with the worker asked; dropped unless that worker still serves.
    | LiveTestingStateRefetched of SessionId * askedWorkerPid: int * WorkerPostReady.RefetchOrigin * WorkerPostReady.RefetchedState
    /// What came of bringing a worker's host up to the build on disk: the worker's answer, and for `Leveled` only once the
    /// tests and maps were fetched again. Tagged with the worker asked; an answer from one that no longer serves is dropped.
    | LevelAnswered of SessionId * askedWorkerPid: int * LevelAnswer
    /// A hard reset of the worker's own FSI host resolved Ok, whoever asked for it (seen on the session's proxy).
    | HostRebuilt of SessionId * workerPid: int
    | WorkerSpawnFailed of SessionId * workerPid: int * string
    /// A worker went silent for longer than its attempt was given. Not a crash: the manager decides, by
    /// `StartEscalation`, whether to start it again with MORE patience or to give up and say what it waited for.
    /// The string is the tail of the worker's stderr, kept to explain a give-up.
    | WorkerStartTimedOut of SessionId * workerPid: int * StartTimeout * stderrTail: string
    | ScheduleRestart of SessionId
    | StopAll of AsyncReplyChannel<unit>
    | WorkerWarmupProgress of SessionId * progress: string
    /// One APP_OUTPUT= / APP_ERROR= line of a run_app'd app, routed to the session output
    /// stream so the pane shows a running console/game app (#82), with the stream it came from.
    | WorkerAppOutput of SessionId * stream: SageFs.AppOutput.Stream * line: string
    /// The worker said what a save did (its `/__sagefs__/reload` stream), so the
    /// session records it and every surface reads it from there.
    | ReloadObserved of SessionId * SessionReload
    | UpdateSessionStatus of SessionId * WorkerProtocol.SessionLifecycleStatus
    /// A worker's ready poll saw Ready; it carries the worker's pid and its classified projects.
    | WorkerReportedReady of SessionId * workerPid: int * ClassifiedProject list
    /// A worker's ready poll saw it fault during warmup, with the worker's own reason.
    | WorkerReportedFaulted of SessionId * workerPid: int * reason: string
    /// Run App: the owner decides whether the run may begin and how it starts.
    | ClaimRun of SessionId * project: string * AsyncReplyChannel<Result<AppRun.RunClaim, SageFsError>>
    /// Stop App: takes a new generation so no earlier run's step can land after it.
    | ClaimStop of SessionId * AsyncReplyChannel<Result<AppRun.StopClaim, SageFsError>>
    /// One step of a run, applied only while its generation owns the app.
    | AdvanceRun of SessionId * AppRun.RunGeneration * AppRun.AppRunState * AsyncReplyChannel<AppRun.StepOutcome>
    | EndAppRun of SessionId * AppRun.RunGeneration * runId: string * AppRun.AppRunState * AsyncReplyChannel<AppRun.RunEnd>
    /// Answered when the session is Ready (or has failed) — parked until then.
    | AwaitReady of SessionId * AsyncReplyChannel<Result<unit, SageFsError>>
    | SwitchWorkflow of SessionId * WorkflowTypes.SessionWorkflow * AsyncReplyChannel<Result<string, SageFsError>>

  type ManagerState = {
    Sessions: Map<SessionId, ManagedSession>
    RestartPolicy: RestartPolicy.Policy
    /// Per-session warmup progress from worker stdout (e.g., "2/4 Scanned 12 files").
    /// Cleared when WorkerReady is received or session is removed.
    WarmupProgress: Map<SessionId, string>
    /// Sessions with a cold `dotnet build` currently running OFF the mailbox
    /// loop (started by RestartSession rebuild=true). The owner records the
    /// original reply channel so the mailbox stays free while the build runs
    /// and the caller is answered when RebuildCompleted arrives. Rejects a
    /// second hard reset and suppresses crash-recovery respawns for the same
    /// session while present.
    RebuildsInFlight: Map<SessionId, AsyncReplyChannel<Result<string, SageFsError>>>
    /// Spawn-first restart in progress (rebuild=false): the NEW worker has been
    /// spawned and is warming up; the OLD worker is still serving and is parked
    /// here so it can be retired when the new worker reports Ready. The old
    /// worker's exit event must be inert against the registered session (its
    /// pid no longer matches once WorkerReady commits the swap).
    PendingSwap: Map<SessionId, ManagedSession>
    /// Callers waiting for a session to become Ready, settled after every step.
    ReadyWaiters: Map<SessionId, AsyncReplyChannel<Result<unit, SageFsError>> list>
    /// Stopped sessions whose workers are still leaving. Not in `Sessions` (a stopped session is not listed); a pid stays
    /// here until its process is seen gone.
    Reaping: WorkerReaper.Book<AsyncReplyChannel<WorkerReaper.Settled>>
    /// Replacements held back until their old worker is gone: a session whose startup profile runs at load (#179).
    Respawns: RespawnAfterReap.Book<ManagedSession>
    /// Sessions with a level, or the fetch after a rebuilt host, out to the worker of this pid. Keyed by the pid so that a
    /// replaced worker's entry never counts against its successor.
    Levels: Map<SessionId, int>
  }

  module ManagerState =
    let empty = {
      Sessions = Map.empty
      RestartPolicy = RestartPolicy.defaultPolicy
      WarmupProgress = Map.empty
      RebuildsInFlight = Map.empty
      PendingSwap = Map.empty
      ReadyWaiters = Map.empty
      Reaping = WorkerReaper.empty
      Respawns = RespawnAfterReap.empty
      Levels = Map.empty
    }

    let addSession id session state =
      { state with Sessions = Map.add id session state.Sessions }

    let removeSession id state =
      { state with
          Sessions = Map.remove id state.Sessions
          WarmupProgress = Map.remove id state.WarmupProgress
          RebuildsInFlight = Map.remove id state.RebuildsInFlight
          PendingSwap = Map.remove id state.PendingSwap
          Respawns = RespawnAfterReap.drop id state.Respawns }

    let tryGetSession id state =
      Map.tryFind id state.Sessions

    let allInfos state =
      state.Sessions
      |> Map.toList
      |> List.map (fun (_, s) -> s.Info)

    let tryGetRebuildChannel id state =
      Map.tryFind id state.RebuildsInFlight

    let setRebuildInFlight id reply state =
      { state with RebuildsInFlight = Map.add id reply state.RebuildsInFlight }

    let clearRebuildInFlight id state =
      { state with RebuildsInFlight = Map.remove id state.RebuildsInFlight }

    /// Record what a rebuild did on the session itself, so every reader sees it.
    let recordRebuild id (outcome: RebuildOutcome) state =
      match tryGetSession id state with
      | Some session -> addSession id { session with Info = { session.Info with Rebuild = LastRebuild.Latest outcome } } state
      | None -> state

    let setPendingSwap id oldSession state =
      { state with PendingSwap = Map.add id oldSession state.PendingSwap }

    let clearPendingSwap id state =
      { state with PendingSwap = Map.remove id state.PendingSwap }

    let tryGetPendingSwap id state =
      Map.tryFind id state.PendingSwap

    /// Find an existing session with the same working directory and project
    /// set. Uniqueness is enforced HERE at the single owner (the mailbox) —
    /// the CQRS advisory guard in Mcp.fs is check-then-act and cannot prevent
    /// two concurrent create_session calls from both passing it.
    let tryFindDuplicate (targets: SessionProjectTarget list) (workingDir: string) state =
      state.Sessions
      |> Map.toList
      |> List.tryFind (fun (_, s) ->
        let sameDir =
          String.Equals(s.Info.WorkingDirectory, workingDir, StringComparison.OrdinalIgnoreCase)
        sameDir && SessionProjectTarget.same s.Targets targets)
      |> Option.map fst

  /// Immutable snapshot of ManagerState for lock-free CQRS reads.
  /// Published after every command — reads go here, never to the mailbox.
  type QuerySnapshot = {
    Sessions: Map<SessionId, SessionInfo>
    /// Per-session warmup progress (e.g., "2/4 Scanned 12 files").
    WarmupProgress: Map<SessionId, string>
    /// Per-session worker HTTP base URLs (for hot-reload proxy, etc.).
    WorkerBaseUrls: Map<SessionId, string>
    /// Per-session identity `(assemblyVersion, originalBuildWriteTimeUtc)` of
    /// the SageFs.Core build adopted into the worker at spawn — present only
    /// for sessions that self-host SageFs.Core. Compared against the newest
    /// build on disk to surface the self-host staleness affordance.
    AdoptedCore: Map<SessionId, string * DateTime>
    /// The manager's own health (a wedged or restarting loop), for the
    /// daemon-level health surface. Healthy unless the supervisor said otherwise.
    SupervisorHealth: SupervisorHealth
  }

  module QuerySnapshot =
    let fromState (state: ManagerState) : QuerySnapshot =
      let sessions =
        state.Sessions
        |> Map.map (fun _id ms -> ms.Info)
      let workerUrls =
        state.Sessions
        |> Map.fold (fun acc id ms ->
          match ms.WorkerBaseUrl.Length > 0 with
          | true -> Map.add id ms.WorkerBaseUrl acc
          | false -> acc) Map.empty
      let adoptedCore =
        state.Sessions
        |> Map.fold (fun acc id ms ->
          match ms.AdoptedCore with
          | Some identity -> Map.add id identity acc
          | None -> acc) Map.empty
      { Sessions = sessions; WarmupProgress = state.WarmupProgress; WorkerBaseUrls = workerUrls; AdoptedCore = adoptedCore
        SupervisorHealth = SupervisorHealth.Healthy }

    let tryGetSession (id: SessionId) (snap: QuerySnapshot) : SessionInfo option =
      snap.Sessions |> Map.tryFind id

    let allSessions (snap: QuerySnapshot) : SessionInfo list =
      snap.Sessions |> Map.toList |> List.map snd

    let empty = { Sessions = Map.empty; WarmupProgress = Map.empty; WorkerBaseUrls = Map.empty; AdoptedCore = Map.empty; SupervisorHealth = SupervisorHealth.Healthy }

  type SessionManagerRuntime = {
    StartWorkerProcess: SessionId -> SessionProjectTarget list -> string -> bool -> WorkflowTypes.SessionWorkflow -> (int -> int -> unit) -> Result<SpawnedWorker, SageFsError>
    AwaitWorkerPort: SessionId -> Process -> MailboxProcessor<SessionCommand> -> CancellationToken -> StartBudget -> unit
    StopWorker: ManagedSession -> Async<unit>
    RunBuildAsync: string list -> string -> Async<Result<string, SageFsError>>
    /// What this machine has taught SageFs about how long a start takes: read for the first attempt's
    /// patience, written when a start finishes. `StartLedger.closed` knows nothing and writes nothing.
    Ledger: Ledger
  }

  /// A proxy that rejects calls while the worker is still starting up.
  let pendingProxy : SessionProxy =
    fun _msg -> async {
      return WorkerResponse.WorkerError (SageFsError.WorkerSpawnFailed "Session is still starting up")
    }

  let startWorkerProcess = WorkerSpawn.startWorkerProcess

  /// Watch a starting worker (WorkerStartup.await does the reading and the timing) and post what it
  /// reports back to the agent: progress, a port (WorkerReady), a spawn failure, or a START TIMEOUT, which
  /// the agent retries with more patience instead of the restart policy repeating it identically.
  /// Runs completely off the agent loop: it never blocks the MailboxProcessor.
  let awaitWorkerPort
    (ledger: Ledger)
    (sessionId: SessionId)
    (proc: Process)
    (inbox: MailboxProcessor<SessionCommand>)
    (ct: CancellationToken)
    (budget: StartBudget)
    =
    WorkerStartup.await ledger proc ct budget
      { OnProgress = fun payload -> inbox.Post(SessionCommand.WorkerWarmupProgress(sessionId, payload))
        OnReady = fun workerPid baseUrl -> inbox.Post(SessionCommand.WorkerReady(sessionId, workerPid, baseUrl, HttpWorkerClient.httpProxy baseUrl))
        OnSpawnFailed = fun workerPid reason -> inbox.Post(SessionCommand.WorkerSpawnFailed(sessionId, workerPid, reason))
        OnStartTimedOut = fun workerPid timeout tail -> inbox.Post(SessionCommand.WorkerStartTimedOut(sessionId, workerPid, timeout, tail))
        OnAppOutput = fun stream line -> inbox.Post(SessionCommand.WorkerAppOutput(sessionId, stream, line)) }

  /// Stop a worker: Shutdown with a bounded wait, then kill the process tree (see WorkerStop.stopProcess).
  let stopWorker (session: ManagedSession) = WorkerStop.stopProcess session.Process session.Proxy

  let killWorkerPids = WorkerSpawn.killWorkerPids

  let private appSlotOf (session: ManagedSession) : AppRun.AppSlot =
    { Generation = session.AppGeneration; State = session.Info.App }

  let private withAppSlot (slot: AppRun.AppSlot) (session: ManagedSession) : ManagedSession =
    { session with AppGeneration = slot.Generation; Info = { session.Info with App = slot.State } }

  let private faultedTombstoneWith (reason: FaultReason) (worker: WorkerHandle option) (session: ManagedSession) =
    { session with
        Proxy = pendingProxy
        WorkerBaseUrl = ""
        Info =
          { session.Info with
              Status = SessionLifecycleStatus.Faulted(reason, worker)
              LastActivity = DateTime.UtcNow } }

  /// A still-living worker keeps its handle in the tombstone, so daemon shutdown can
  /// find and kill it (issue #199: warmup-faulted workers outlived `sagefs stop`).
  /// A worker that already exited clears it: its pid may be recycled, and killing a
  /// recycled pid would kill an innocent process.
  let private liveWorkerOf (session: ManagedSession) : WorkerHandle option =
    match session.Process.HasExited with
    | true -> None
    | false -> SessionLifecycleStatus.workerHandle session.Info.Status

  let private faultedTombstone (message: string) (session: ManagedSession) =
    faultedTombstoneWith (FaultReason.report message) (liveWorkerOf session) session

  /// How WorkerReadyCommit.plan reads and updates a session. A committed swap
  /// retires the old worker, and any app it hosted with it.
  let private readyOps : WorkerReadyCommit.SessionOps<ManagedSession> =
    { WorkerPid = fun s -> SessionLifecycleStatus.workerPid s.Info.Status
      Install =
        fun transport s ->
          let app =
            match transport.Continuity with
            | WorkerReadyCommit.WorkerContinuity.ReplacesWorker -> AppRun.acrossWorkerRestart s.Info.App
            | WorkerReadyCommit.WorkerContinuity.SameWorker -> s.Info.App
          { s with
              Proxy = transport.Proxy
              WorkerBaseUrl = transport.BaseUrl
              Info =
                { s.Info with
                    Status = SessionLifecycleStatus.Starting { Pid = transport.WorkerPid; Port = transport.Port }
                    App = app } } }

  let internal defaultRuntime = {
    StartWorkerProcess = startWorkerProcess
    AwaitWorkerPort = awaitWorkerPort StartLedger.shared
    StopWorker = stopWorker
    RunBuildAsync = SessionBuild.runBuildAsync
    Ledger = StartLedger.shared
  }

  /// Create the supervisor MailboxProcessor, with an alarm for its own trouble.
  /// Returns (mailbox, readSnapshot) where readSnapshot is a lock-free CQRS query function.
  let internal createWithAlarm
    (runtime: SessionManagerRuntime)
    (ct: CancellationToken)
    (callbacks: SessionManagerCallbacks) =
    let onSessionProgressChanged = callbacks.OnSessionProgressChanged
    let onTestDiscovery = callbacks.OnTestDiscovery
    let onInstrumentationMaps = callbacks.OnInstrumentationMaps
    let onSessionReady = callbacks.OnSessionReady
    let onWarmupProgress = callbacks.OnWarmupProgress
    let onSessionFaulted = callbacks.OnSessionFaulted
    let onAppOutput = callbacks.OnAppOutput
    let snapshotRef = ref QuerySnapshot.empty
    // Republish with the new health by compare-and-swap, so the watchdog thread never overwrites a newer loop snapshot.
    let publishHealth (health: SupervisorHealth) =
      let rec swap () =
        let current = snapshotRef.Value
        match obj.ReferenceEquals(Interlocked.CompareExchange(snapshotRef, { current with SupervisorHealth = health }, current), current) with
        | true -> ()
        | false -> swap ()
      swap ()
    let beat = SupervisorWatchdog.Beat((fun () -> DateTime.UtcNow), callbacks.Watchdog, callbacks.OnSupervisorAlarm, (fun health -> callbacks.OnSupervisorHealth health; publishHealth health))
    // default policy: "true iff Restarting"; every other SessionLifecycleStatus
    // (present or future) is false by definition, so no new case is silently absorbed.
    let isRestarting = function SessionLifecycleStatus.Restarting _ -> true | _ -> false
    /// Spawn a cold replacement worker for a session whose old worker was
    /// already stopped. Used by the plain rebuild=false restart (inline) and by
    /// the RebuildCompleted handler (off-mailbox build). Returns the next state
    /// plus the spawn outcome; the caller replies to its own channel (Ok with
    /// the "Hard reset complete" message, or the raw spawn SageFsError).
    let spawnColdReplacement
      (id: SessionId)
      (session: ManagedSession)
      (inbox: MailboxProcessor<SessionCommand>)
      (span: System.Diagnostics.Activity)
      (state: ManagerState)
      (budget: StartBudget)
      : ManagerState * Result<unit, SageFsError> =
      let onExited workerPid exitCode = inbox.Post(SessionCommand.WorkerExited(id, workerPid, exitCode))
      let session = { session with Info = { session.Info with Rebuild = ManagerState.tryGetSession id state |> Option.map (fun registered -> registered.Info.Rebuild) |> Option.defaultValue session.Info.Rebuild } } // parked copy's rebuild is stale (#186); the new session and a tombstone both read it
      match runtime.StartWorkerProcess id session.Targets session.WorkingDir session.AutoOpenNamespaces session.Workflow onExited with
      | Ok spawned ->
        let proc = spawned.Process
        let info : SessionInfo = {
          Id = id
          Name = session.Info.Name
          Projects = SessionProjectTarget.paths session.Targets
          WorkingDirectory = session.WorkingDir
          SolutionRoot = session.Info.SolutionRoot
          CreatedAt = session.Info.CreatedAt
          LastActivity = DateTime.UtcNow
          Status = SessionLifecycleStatus.Starting { Pid = proc.Id; Port = None }
          Workflow = session.Workflow
          ActiveProject = session.Info.ActiveProject
          ProjectRoles = session.ProjectRoles
          App = AppRun.acrossWorkerRestart session.Info.App
          Rebuild = session.Info.Rebuild
          Reload = SessionReload.NoReloadYet; Freshness = ReplFreshness.InSync
        }
        let restarted = {
          Info = info
          Process = proc
          Proxy = pendingProxy
          WorkerBaseUrl = ""
          Targets = session.Targets
          WorkingDir = session.WorkingDir
          AutoOpenNamespaces = session.AutoOpenNamespaces
          Workflow = session.Workflow
          RestartState = session.RestartState
          AppGeneration = session.AppGeneration
          ProjectRoles = session.ProjectRoles
          AdoptedCore = spawned.AdoptedCore
        }
        let newState = ManagerState.addSession id restarted state
        Instrumentation.sessionsRestarted.Add(1L)
        Instrumentation.coldRestarts.Add(1L)
        Instrumentation.succeedSpan span
        runtime.AwaitWorkerPort id proc inbox ct budget
        (newState, Ok ())
      | Error err ->
        let reason = SageFsError.describe err
        let tombstone = faultedTombstone reason session
        let newState = ManagerState.addSession id tombstone state
        onSessionReady id
        onSessionFaulted id reason
        Instrumentation.failSpan span (sprintf "%A" err)
        (newState, Error err)
    let mailbox = MailboxProcessor<SessionCommand>.Start((fun inbox ->
      let publishSnapshot (state: ManagerState) =
        let next = { QuerySnapshot.fromState state with SupervisorHealth = beat.Health }
        SnapshotChange.announce callbacks.OnSessionsChanged (System.Threading.Interlocked.Exchange(snapshotRef, next)).Sessions next.Sessions
      // Hand `workers` to the reaper (a dedicated thread each) and note their pids in the book. Nothing here waits for a
      // worker: the loop returns as soon as the threads are started, and each worker's fate comes back as WorkerReaped.
      let reapAside (id: SessionId) (workers: ManagedSession list) (state: ManagerState) : ManagerState =
        let targets = workers |> List.map (fun w -> WorkerReaper.targetOf w.Process (runtime.StopWorker w))
        WorkerReaper.reapOnDedicatedThreads id (fun pid fate -> inbox.Post(SessionCommand.WorkerReaped(id, pid, fate))) targets
        { state with Reaping = WorkerReaper.start id (targets |> List.map (fun t -> t.Pid)) state.Reaping }
      let workerExited (id: SessionId) workerPid exitCode = inbox.Post(SessionCommand.WorkerExited(id, workerPid, exitCode))

      /// Single dispatch step of the mailbox loop, wrapped in the supervise step.
      /// Keeps the giant existing match; callers must end with `return state` for
      /// the untouched case and `return nextState` after a transition.
      // Spawn-first restart: start the replacement worker (with `workflow`)
      // BEFORE stopping the old one, so the old worker keeps serving while the
      // new one warms up, and a spawn failure leaves the session untouched —
      // still Ready, old worker serving, its true workflow still recorded. The
      // old worker is parked in PendingSwap and retired when the new worker
      // reports Ready (see the WorkerReady commit point).
      let spawnFirst
        (state: ManagerState)
        (id: SessionId)
        (session: ManagedSession)
        (workflow: WorkflowTypes.SessionWorkflow)
        (reply: AsyncReplyChannel<Result<string, SageFsError>>)
        (acceptedMessage: string)
        (span: Activity)
        : ManagerState * Result<unit, SageFsError> =
        // A startup profile may bind the app's port at load, so its old worker leaves first and the replacement is
        // parked until the reaper reports it gone (RespawnAfterReap, #179).
        match RespawnAfterReap.sequencingFor session.Targets session.WorkingDir session.ProjectRoles with
        | RespawnAfterReap.Sequencing.ReapThenSpawn script ->
          Log.info "[SessionManager] session %s runs %s at load: its old worker leaves before the replacement starts" (SessionId.value id) script
          let restarting =
            { session with
                Proxy = pendingProxy
                WorkerBaseUrl = ""
                Workflow = workflow
                Info = { session.Info with Status = SessionLifecycleStatus.Restarting PreviousWorker.ColdStart; Workflow = workflow; LastActivity = DateTime.UtcNow } }
          reply.Reply(Ok acceptedMessage)
          Instrumentation.succeedSpan span
          let leaving = session :: (ManagerState.tryGetPendingSwap id state |> Option.toList)
          let parked = reapAside id leaving (ManagerState.clearPendingSwap id state) |> ManagerState.addSession id restarting
          { parked with WarmupProgress = Map.remove id state.WarmupProgress; Respawns = RespawnAfterReap.park id restarting state.Respawns }, Ok ()
        | RespawnAfterReap.Sequencing.SpawnFirst ->
        Instrumentation.tagSpan span [ "restart.decision", box "spawn_first" ]
        match runtime.StartWorkerProcess id session.Targets session.WorkingDir session.AutoOpenNamespaces workflow (workerExited id) with
        | Error err ->
          Log.warn "[SessionManager] replacement worker for session %s could not start; the current worker keeps serving: %s" (SessionId.value id) (SageFsError.describe err)
          reply.Reply(Error err)
          Instrumentation.failSpan span (SageFsError.describe err)
          state, Result.Error err
        | Ok spawned ->
          let proc = spawned.Process
          // Registry continuity (P7): the session stays registered for the
          // whole restart, marked Restarting with a pending proxy. The old
          // worker's pid stays on Info.WorkerPid until the swap commits, so
          // its real exit during warmup is ignored by the stale-pid guard (P2).
          // The fresh spawn re-adopted the newest SageFs.Core on disk, so the
          // session's AdoptedCore is updated now; the WorkerReady commit
          // (`{ session with ... }`) then inherits this fresh value.
          //
          // Process MUST become the fresh spawn here: `session` (this
          // record's pre-update value) is what a LATER swap parks in
          // PendingSwap to retire. Leaving `.Process` stale here made a
          // second consecutive swap retire an already-dead process and leak
          // the real outgoing worker.
          let restarting =
            { session with
                Process = proc
                Proxy = pendingProxy
                WorkerBaseUrl = ""
                Workflow = workflow
                AdoptedCore = spawned.AdoptedCore
                Info =
                  { session.Info with
                      Status = SessionLifecycleStatus.Restarting (PreviousWorker.ofPid (SessionLifecycleStatus.workerPid session.Info.Status))
                      Workflow = workflow
                      Reload = SessionReload.afterWorkerSwap session.Info.Reload; Freshness = ReplFreshness.afterWorkerSwap session.Info.Freshness
                      LastActivity = DateTime.UtcNow } }
          let newState =
            ManagerState.setPendingSwap id session
              { ManagerState.addSession id restarting state with
                  WarmupProgress = Map.remove id state.WarmupProgress }
          runtime.AwaitWorkerPort id proc inbox ct (StartTimeoutDecision.firstStartBudget runtime.Ledger)
          reply.Reply(Ok acceptedMessage)
          Instrumentation.sessionsRestarted.Add(1L)
          Instrumentation.succeedSpan span
          newState, Ok ()

      // Start the ready-poll watchdog and the two post-ready fetches for a
      // worker whose transport was just installed (see WorkerPostReady).
      let postReady (id: SessionId) (workerPid: int) (proxy: SessionProxy) =
        WorkerPostReady.launch
          { Outcomes =
              { OnReady = fun projects -> inbox.Post(SessionCommand.WorkerReportedReady(id, workerPid, projects))
                OnFaulted = fun reason -> inbox.Post(SessionCommand.WorkerReportedFaulted(id, workerPid, reason))
                OnTimedOut =
                  fun reason ->
                    inbox.Post(SessionCommand.UpdateSessionStatus(id, SessionLifecycleStatus.Faulted(FaultReason.report reason, Some { Pid = workerPid; Port = None })))
                    onSessionFaulted id reason }
            Fetches =
              { Label = SessionId.value id
                Proxy = proxy
                Cancel = ct
                OnDiscoveryResponse = fun resp -> inbox.Post(SessionCommand.WorkerTestDiscovery(id, TestDiscoveryReport.ofResponse resp))
                OnDiscoveryFailed = fun msg -> inbox.Post(SessionCommand.WorkerTestDiscovery(id, TestDiscoveryReport.DiscoveryFailed msg))
                PublishInstrumentationMaps = onInstrumentationMaps id } }

      // The same two fetches, on demand and without the watchdog. Answers come back through the mailbox tagged with
      // the pid asked, so one that outlives its worker is dropped there.
      let refetch (id: SessionId) (workerPid: int) (proxy: SessionProxy) =
        WorkerPostReady.launchFetches
          (WorkerPostReady.Fetches.answeringWith (SessionId.value id) proxy ct (fun answer -> inbox.Post(SessionCommand.LiveTestingStateRefetched(id, workerPid, WorkerPostReady.RefetchOrigin.OfReadyWorker, answer))))

      // Off the loop: ask the worker to level (or take it that something else just did) and fetch again (`LevelingFlow.work`),
      // then answer through the mailbox with the pid asked.
      let startLevelWork (id: SessionId) (workerPid: int) (proxy: SessionProxy) (levelWork: LevelWork) =
        let onFetched answered = inbox.Post(SessionCommand.LiveTestingStateRefetched(id, workerPid, WorkerPostReady.RefetchOrigin.AfterLevel, answered))
        let work = LevelingFlow.work (SessionId.value id) proxy levelWork onFetched
        Async.Start(async { let! answer = work in inbox.Post(SessionCommand.LevelAnswered(id, workerPid, answer)) }, ct)

      // Move a session's freshness on, and send a level ask if the new state wants one. The one place that starts a level.
      let settleLeveling (id: SessionId) (session: ManagedSession) (freshness: ReplFreshness) (state: ManagerState) : ManagerState =
        let standing = WorkerPostReady.RefetchGate.levelStanding (callbacks.WhoDrives id) session.Info.Status (ManagerState.tryGetPendingSwap id state |> WorkerReadyCommit.ParkedSwap.ofOption)
        let nextFreshness, start = ReplFreshness.beginLeveling freshness standing (LevelingFlow.flightOf state.Levels id session.Info.Status)
        let moved = ManagerState.addSession id { session with Info = { session.Info with Freshness = nextFreshness } } state
        match start with
        | LevelStart.StartLevel pid ->
          startLevelWork id pid session.Proxy LevelWork.AskWorker
          { moved with Levels = Map.add id pid moved.Levels }
        | LevelStart.NoStart -> moved

      // Answer callers parked by AwaitReady once their session is Ready or can
      // no longer become Ready — whichever step caused it.
      // ReadyWait is the one decision: a session that is Ready while a rebuild runs is not ready for
      // a caller waiting on that rebuild.
      // Settled callers are answered through `readyAnswers`, not on the spot: they hear after the snapshot that says why is published.
      let readyAnswers = ResizeArray<AsyncReplyChannel<Result<unit, SageFsError>> * Result<unit, SageFsError>>()
      let holdAnswer waiter result = readyAnswers.Add((waiter, result))
      let settleReadyWaiters (state: ManagerState) : ManagerState =
        let find id = ManagerState.tryGetSession id state |> Option.map (fun s -> s.Info.Status, s.Info.Rebuild) |> ValueOption.ofOption
        { state with ReadyWaiters = ReadyWait.settle holdAnswer find state.ReadyWaiters }

      // The rebuild's outcome on the session. One that ends badly answers the callers parked through
      // it with the build's own error: the old worker keeps serving, so the status alone would read Ready.
      let endRebuild (id: SessionId) (outcome: RebuildOutcome) (state: ManagerState) : ManagerState =
        let recorded = ManagerState.recordRebuild id outcome state
        { recorded with ReadyWaiters = ReadyWait.settleAfterRebuild holdAnswer id outcome recorded.ReadyWaiters }

      // A swap that was PUT BACK: the old worker resumes serving, the pending entry goes, and the
      // rebuild ENDS as FailedStillServing. Both revert paths do exactly this, and the outcome is
      // the whole point of the helper: without it the session keeps reporting `Rebuilding` while
      // the old worker serves it the whole time, so no later run can ever be certified
      // (`run_tests` answers `PassedWhileRebuilding` for the rest of the session's life).
      let endRevertedSwap (id: SessionId) (error: SageFsError) (oldSession: ManagedSession) (state: ManagerState) : ManagerState =
        let reverted =
          endRebuild
            id
            (RebuildOutcome.FailedStillServing (error, DateTime.UtcNow))
            (ManagerState.clearPendingSwap id
              { ManagerState.addSession id oldSession state with
                  WarmupProgress = Map.remove id state.WarmupProgress })
        onSessionReady id
        reverted

      let lastGoodState = ref ManagerState.empty
      // publishSnapshot is a fire-and-forget notification; a throwing snapshot
      // projection must never take the whole supervisor down with it.
      let publishSnapshotSafe (state: ManagerState) =
        try publishSnapshot state
        with ex -> Log.warn "[SessionManager] publishSnapshot threw (continuing): %s" ex.Message
      // settleReadyWaiters is a state transform; if it throws, keep the
      // post-command state rather than letting the loop die.
      let settleReadyWaitersSafe (state: ManagerState) =
        try settleReadyWaiters state
        with ex ->
          Log.warn "[SessionManager] settleReadyWaiters threw (keeping state'): %s" ex.Message
          state
      let rec loop (state: ManagerState) = async {
        lastGoodState.Value <- state
        let! cmd = inbox.Receive()
        readyAnswers.Clear()
        beat.BeginCommand (cmd.GetType().Name)
        callbacks.OnCommandStart (cmd.GetType().Name)
        let! state' = superviseStep state cmd
        SessionRemoval.report callbacks.OnSessionRemoved state.Sessions state'.Sessions
        let settled = settleReadyWaitersSafe state'
        publishSnapshotSafe settled // BEFORE anyone is woken: a caller woken by a failed rebuild must find the failure on the record
        ReadyWait.deliver readyAnswers (fun waiter result -> waiter.Reply result) (fun ex -> Log.warn "[SessionManager] a parked caller could not be answered (continuing): %s" ex.Message)
        return! loop settled
      }
      and step (state: ManagerState) (cmd: SessionCommand) : Async<ManagerState> = async {
        match cmd with
        | SessionCommand.CreateSession(targets, workingDir, autoOpenNamespaces, workflow, reply) ->
          // Enforce one session per (target, workingDir) AT THE OWNER — the
          // mailbox is the only place that can make this atomic. Two
          // concurrent create_session calls both passing the CQRS advisory
          // guard would otherwise spawn duplicate workers, breaking the
          // "Multiple sessions match workingDirectory" routing invariant.
          match SessionProjectTarget.validate targets, ManagerState.tryFindDuplicate targets workingDir state with
          | Error reason, _ ->
            reply.Reply(Error (SageFsError.SessionCreationFailed reason))
            return state
          | Ok (), Some existingId ->
            reply.Reply(Error (SageFsError.DuplicateSession (SessionId.value existingId, workingDir)))
            return state
          | Ok (), None ->
            let projects = SessionProjectTarget.paths targets
            // Refuse a project SageFs's FSI host cannot load — e.g. .NET
            // Framework — HERE, at the single owner of session creation, so
            // every on-ramp (MCP, HTTP, dashboard) inherits the refusal for
            // free instead of spawning a worker doomed to a misleading
            // "not built" / "names no framework version" RuntimeCompat error.
            // Conservative by construction: ProjectCompatibility.findUnhostable
            // only returns Some for a CONFIDENTLY unhostable project; anything
            // unreadable or unrecognised is None and falls through unchanged.
            match ProjectCompatibility.findUnhostable (SessionProjectTarget.projects targets) with
            | Some(project, targetFrameworks, reason) ->
              reply.Reply(Error(SageFsError.ProjectFrameworkNotHostable(project, targetFrameworks, reason)))
              return state
            | None ->
              let sessionId = SessionId.newId()
              let span = Instrumentation.startSpan Instrumentation.sessionSource "session.create"
                           [("session.id", box sessionId); ("session.projects", box (String.concat "," projects)); ("session.working_dir", box workingDir)]
              match runtime.StartWorkerProcess sessionId targets workingDir autoOpenNamespaces workflow (workerExited sessionId) with
              | Ok spawned ->
                let proc = spawned.Process
                // Register session immediately with pending proxy — don't block
                let info : SessionInfo = {
                  Id = sessionId
                  Name = None
                  Projects = projects
                  WorkingDirectory = workingDir
                  SolutionRoot = SessionInfo.findSolutionRoot workingDir
                  CreatedAt = DateTime.UtcNow
                  LastActivity = DateTime.UtcNow
                  Status = SessionLifecycleStatus.Starting { Pid = proc.Id; Port = None }
                  Workflow = workflow
                  ActiveProject = None
                  ProjectRoles = []
                  App = AppRun.AppRunState.NotRunning
                  Rebuild = LastRebuild.NeverRebuilt
                  Reload = SessionReload.NoReloadYet; Freshness = ReplFreshness.InSync
                }
                let managed = {
                  Info = info
                  Process = proc
                  Proxy = pendingProxy
                  WorkerBaseUrl = ""
                  Targets = targets
                  WorkingDir = workingDir
                  AutoOpenNamespaces = autoOpenNamespaces
                  Workflow = workflow
                  RestartState = RestartPolicy.emptyState
                  AppGeneration = AppRun.AppSlot.initial.Generation
                  ProjectRoles = []
                  AdoptedCore = spawned.AdoptedCore
                }
                let newState = ManagerState.addSession sessionId managed state
                reply.Reply(Ok info)
                Instrumentation.sessionsCreated.Add(1L)
                Instrumentation.activeSessions.Add(1L)
                Instrumentation.succeedSpan span
                // Port discovery runs off the agent loop
                runtime.AwaitWorkerPort sessionId proc inbox ct (StartTimeoutDecision.firstStartBudget runtime.Ledger)
                // On a machine that starts slowly, say so now, so the wait is expected and has a size.
                match StartTimeoutDecision.noticeProgress 1 (StartEscalation.notice Timeouts.machineTier (runtime.Ledger.History StartStage.WorkerPort)) with
                | "" -> return newState
                | payload ->
                  onWarmupProgress sessionId payload
                  return { newState with WarmupProgress = Map.add sessionId payload newState.WarmupProgress }
              | Error err ->
                reply.Reply(Error err)
                Instrumentation.failSpan span (sprintf "%A" err)
                return state

        | SessionCommand.StopSession(id, reply) ->
          let span = Instrumentation.startSpan Instrumentation.sessionSource "session.stop" [("session.id", box id)]
          match ManagerState.tryGetSession id state with
          | Some session ->
            // "Stopped" is the registry no longer listing the session, and that is what the caller is told. "Worker gone"
            // is the book no longer holding its pid. The workers (the current one and a parked replacement) leave on side
            // threads, so a 5 s stop never holds this loop; a caller that needs them gone parks on AwaitWorkersGone.
            let workers = session :: (ManagerState.tryGetPendingSwap id state |> Option.toList)
            let newState = reapAside id workers (ManagerState.removeSession id state)
            reply.Reply(Ok(SessionOptionsRegistry.release id)) // the options the session started with go with it
            Instrumentation.sessionsStopped.Add(1L)
            Instrumentation.activeSessions.Add(-1L)
            Instrumentation.succeedSpan span
            return newState
          | None ->
            reply.Reply(Error (SageFsError.SessionNotFound (SessionId.value id)))
            Instrumentation.failSpan span (sprintf "Session %s not found" (SessionId.value id))
            return state

        | SessionCommand.WorkerReaped(id, workerPid, fate) ->
          let reaping, answers = WorkerReaper.finish id workerPid fate state.Reaping
          WorkerReaper.answerAll answers
          let reaped = { state with Reaping = reaping }
          // The last old worker of a session whose replacement is parked has left: the replacement starts now.
          let respawn (session: ManagedSession) (book: RespawnAfterReap.Book<ManagedSession>) =
            fst (spawnColdReplacement id session inbox (Instrumentation.startSpan Instrumentation.sessionSource "session.respawn_after_reap" [("session.id", box id)]) { reaped with Respawns = book } (StartTimeoutDecision.firstStartBudget runtime.Ledger))
          match RespawnAfterReap.verdict id (WorkerReaper.standing id reaping) reaped.Respawns with
          | RespawnAfterReap.Verdict.NothingParked, _
          | RespawnAfterReap.Verdict.StillWaiting _, _ -> return reaped
          | RespawnAfterReap.Verdict.SpawnNow session, book -> return respawn session book
          | RespawnAfterReap.Verdict.SpawnDespiteSurvivors (session, pids), book ->
            Log.warn "[SessionManager] session %s: old worker pid%s %A outlived its kill and may still hold the app's port; starting the replacement anyway" (SessionId.value id) (match pids with [ _ ] -> "" | _ -> "s") pids
            return respawn session book

        | SessionCommand.AwaitWorkersGone(id, reply) ->
          let reaping, standing = WorkerReaper.await id reply state.Reaping
          WorkerReaper.answerIfSettled reply standing
          return { state with Reaping = reaping }

        | SessionCommand.RestartSession(id, plan, reply) ->
          let span = Instrumentation.startSpan Instrumentation.sessionSource "session.restart"
                       [("session.id", box id); ("restart.plan", box plan)]
          match ManagerState.tryGetSession id state with
          | Some session when ManagerState.tryGetRebuildChannel id state |> Option.isSome || RespawnAfterReap.isParked id state.Respawns ->
            // Reject another hard reset while a cold rebuild of this session is
            // still in flight (started by a previous RestartSession). The
            // RebuildCompleted handler is the single respawn point, so an
            // accepted second reset would otherwise double-spawn the worker.
            reply.Reply(Error (SageFsError.HardResetRefused RestartRefusal.AlreadyInProgress))
            Instrumentation.failSpan span (SageFsError.describe (SageFsError.HardResetRefused RestartRefusal.AlreadyInProgress))
            return state
          | Some session ->
            // respawn-only means no build; rebuild is the other plan.
            let rebuild =
              match plan with
              | SageFs.RestartPlan.Rebuild _ -> true
              | SageFs.RestartPlan.RespawnOnly -> false

            match rebuild with
            | false ->
              return fst (spawnFirst state id session session.Workflow reply "Hard reset accepted — replacement worker spawning." span)
            | true ->
              // rebuild=true runs `dotnet build` OFF the mailbox loop so other
              // session operations (list/create/stop) stay responsive for the
              // whole build. The caller's reply channel is parked in state and
              // NOT answered yet — the FINAL Ok/Error is delivered when
              // RebuildCompleted is processed (the mailbox is the single respawn
              // point).
              let buildInBackground stateInFlight =
                Async.Start(async {
                  let! buildResult = SessionBuild.answeringAlways (fun () -> runtime.RunBuildAsync (SessionProjectTarget.paths session.Targets) session.WorkingDir)
                  inbox.Post(SessionCommand.RebuildCompleted(id, buildResult, reply))
                }, ct)
                stateInFlight
              match session.Info.Status with
              | SessionLifecycleStatus.Starting _
              | SessionLifecycleStatus.Ready _
              | SessionLifecycleStatus.Evaluating _
              | SessionLifecycleStatus.Building _ ->
                // Build first: the live worker keeps serving the last good build
                // for the whole build, so a build that fails (a typo mid-edit)
                // never costs the user a working session. Only a good build swaps
                // in the replacement, spawn-first. The worker loads shadow
                // copies, so the build never fights it for file locks. A faulted
                // session is not serving even though its (wedged) worker handle
                // survives in the tombstone for shutdown, so it cold-restarts below.
                Instrumentation.tagSpan span [ "restart.decision", box "build_first" ]
                Instrumentation.succeedSpan span
                return buildInBackground (ManagerState.recordRebuild id (RebuildOutcome.InProgress DateTime.UtcNow) (ManagerState.setRebuildInFlight id reply state))
              | _ ->
              // No live worker (faulted or stopped): nothing to keep serving.
              Instrumentation.tagSpan span [ "restart.decision", box "cold_restart" ]
              // The old worker leaves on a side thread while the build runs: nothing here waits for it.
              // INVARIANT (registry preservation): a session undergoing a hard reset
              // stays registered for the whole restart, marked `Restarting`, so no
              // reader can observe a missing session mid-restart — that previously
              // produced "Session is no longer running. Use create_session" guidance
              // and duplicate-session churn. WorkerPid is cleared so the old worker's
              // real exit event is ignored by the WorkerExited stale-pid guard.
              // Mirrors the crash-recovery path (ExitOutcome.RestartAfter → Restarting).
              let stateAfterStop =
                let restarting =
                  { session with
                      Info = { session.Info with Status = SessionLifecycleStatus.Restarting PreviousWorker.ColdStart }
                      Proxy = pendingProxy
                      WorkerBaseUrl = "" }
                let afterMark = ManagerState.addSession id restarting (reapAside id [ session ] state)
                { afterMark with
                    WarmupProgress = Map.remove id afterMark.WarmupProgress }
              Instrumentation.succeedSpan span
              return buildInBackground (ManagerState.recordRebuild id (RebuildOutcome.InProgress DateTime.UtcNow) (ManagerState.setRebuildInFlight id reply stateAfterStop))
          | None ->
            reply.Reply(Error (SageFsError.SessionNotFound (SessionId.value id)))
            Instrumentation.failSpan span (sprintf "Session %s not found" (SessionId.value id))
            return state

        | SessionCommand.RebuildCompleted(id, buildResult, reply) ->
          // Single respawn point for an off-mailbox cold rebuild. The session is
          // still registered as Restarting (registry-preservation invariant) with
          // the rebuild flag cleared and the original caller's channel parked.
          let rebuildSpan =
            Instrumentation.startSpan Instrumentation.sessionSource "session.rebuild_completed"
              [("session.id", box id)]
          match ManagerState.tryGetSession id state with
          | Some session ->
            let stateCleared = ManagerState.clearRebuildInFlight id state
            match buildResult, SessionLifecycleStatus.workerPid session.Info.Status with
            | Error err, Some _ ->
              // The live worker still serves the last good build: the failure is
              // the caller's to show, not a reason to kill a working session.
              let msg = SageFsError.describe err
              Log.warn "[SessionManager] rebuild for session %s failed; the previous build keeps serving: %s" (SessionId.value id) msg
              reply.Reply(Error err)
              Instrumentation.failSpan rebuildSpan msg
              return endRebuild id (RebuildOutcome.FailedStillServing (err, DateTime.UtcNow)) stateCleared
            | Ok _buildMsg, Some _ ->
              // The build is good; whether the replacement starts decides the outcome.
              let swapped, spawn = spawnFirst stateCleared id session session.Workflow reply "Hard reset complete — worker respawning with fresh assemblies." rebuildSpan
              match spawn with
              | Ok () -> return endRebuild id (RebuildOutcome.Succeeded DateTime.UtcNow) swapped
              | Error spawnErr -> return endRebuild id (RebuildOutcome.FailedStillServing (spawnErr, DateTime.UtcNow)) swapped
            | Error err, None ->
              // No worker to fall back to → faulted tombstone that says why.
              let msg = SageFsError.describe err
              Log.warn "[SessionManager] rebuild for session %s failed and no worker is serving it: %s" (SessionId.value id) msg
              let tombstone = faultedTombstone msg session
              let newState = endRebuild id (RebuildOutcome.FailedNotServing (err, DateTime.UtcNow)) (ManagerState.addSession id tombstone stateCleared)
              reply.Reply(Error err)
              onSessionReady id
              onSessionFaulted id msg
              Instrumentation.failSpan rebuildSpan msg
              return newState
            | Ok _buildMsg, None ->
              let newState, spawnResult = spawnColdReplacement id session inbox rebuildSpan stateCleared (StartTimeoutDecision.firstStartBudget runtime.Ledger)
              match spawnResult with
              | Ok () ->
                reply.Reply(Ok "Hard reset complete — worker respawning with fresh assemblies.")
                return endRebuild id (RebuildOutcome.Succeeded DateTime.UtcNow) newState
              | Error err ->
                reply.Reply(Error err)
                return endRebuild id (RebuildOutcome.FailedNotServing (err, DateTime.UtcNow)) newState
          | None ->
            // Session was stopped while the build ran (StopSession/StopAll
            // removed it and cleared the in-flight flag). Answer the carried
            // channel so the caller never hangs, then leave state untouched.
            reply.Reply(Error (SageFsError.SessionNotFound (SessionId.value id)))
            Instrumentation.failSpan rebuildSpan (sprintf "Session %s no longer registered" (SessionId.value id))
            return state

        | SessionCommand.GetSession(id, reply) ->
          reply.Reply(ManagerState.tryGetSession id state)
          return state

        | SessionCommand.ListSessions reply ->
          // Return CQRS snapshot directly — no live HTTP calls inside the mailbox.
          // Status is kept current by the poll-until-Ready loop on WorkerReady.
          // Danger: Adding reads inside the mailbox loop causes p99 > 200ms during slow writes.
          reply.Reply(ManagerState.allInfos state)
          return state

        | SessionCommand.TouchSession id ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            let updated =
              { session with
                  Info =
                    { session.Info with
                        LastActivity = DateTime.UtcNow } }
            let newState = ManagerState.addSession id updated state
            return newState
          | None ->
            return state

        | SessionCommand.WorkerReady(id, workerPid, baseUrl, proxy) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            // The decision (pid guard, then transport, then retirement, in that
            // order) is WorkerReadyCommit.plan; this arm only applies it.
            let withoutWarmup (s: ManagerState) = { s with WarmupProgress = Map.remove id s.WarmupProgress }
            match WorkerReadyCommit.plan readyOps session (ManagerState.tryGetPendingSwap id state |> WorkerReadyCommit.ParkedSwap.ofOption) baseUrl proxy workerPid with
            | WorkerReadyCommit.Plan.IgnoreStale ->
              Log.warn "[SessionManager] Ignoring stale WorkerReady for session %s (event pid %d != current pid)" (SessionId.value id) workerPid
              return state
            | WorkerReadyCommit.Plan.RejectTransport(msg, rejected) ->
              // `session` is the replacement, so this reaps the bad worker.
              do! runtime.StopWorker session
              match rejected with
              | WorkerReadyCommit.Rejected.RestoreOld oldSession ->
                // Same contract as RevertSwap: the old worker keeps serving. A
                // tombstone here would orphan it and swallow its crash.
                Log.warn "[SessionManager] Replacement worker for session %s reported an unusable transport; reverting to the still-serving old worker: %s" (SessionId.value id) msg
                let newState = ManagerState.clearPendingSwap id (withoutWarmup (ManagerState.addSession id oldSession state))
                onSessionReady id
                return newState
              | WorkerReadyCommit.Rejected.NoSwapParked ->
                let newState = withoutWarmup (ManagerState.addSession id (faultedTombstone msg session) state)
                onSessionReady id
                onSessionFaulted id msg
                return newState
            | WorkerReadyCommit.Plan.Commit committed ->
                // Commit point: the registry points at the NEW pid before the old
                // worker is retired, so the old worker's exit is stale/inert (P2).
                // Whoever resets this worker's FSI host in place, the manager hears of it: a rebuilt host is a level one.
                let installed = { committed.Updated with Proxy = SessionProxy.observingHostRebuilds (fun () -> inbox.Post(SessionCommand.HostRebuilt(id, workerPid))) proxy }
                let stateAfterInstall = withoutWarmup (ManagerState.addSession id installed state)
                let newState =
                  match committed.RetireOld with
                  | WorkerReadyCommit.RetireOld.Retire oldSession ->
                    WorkerReadyCommit.retireOnDedicatedThread runtime.StopWorker id oldSession
                    ManagerState.clearPendingSwap id stateAfterInstall
                  | WorkerReadyCommit.RetireOld.NothingParked -> stateAfterInstall
                onSessionReady id
                postReady id workerPid proxy
                return newState
          | None ->
            // Session was stopped before port discovery completed — ignore
            return state

        | SessionCommand.WorkerTestDiscovery(id, report) ->
          onTestDiscovery id report
          return state
        | SessionCommand.RefetchLiveTestingState(id, reply) ->
          match ManagerState.tryGetSession id state with
          | None -> reply.Reply(Error WorkerPostReady.RefetchRefusal.NoSuchSession)
          | Some session ->
            match WorkerPostReady.RefetchGate.decide session.Info.Status (ManagerState.tryGetPendingSwap id state |> WorkerReadyCommit.ParkedSwap.ofOption) with
            | Ok handle ->
              refetch id handle.Pid session.Proxy
              reply.Reply(Ok ())
            | Error refusal ->
              Log.warn "[SessionManager] Not refetching live-testing state for session %s: %s" (SessionId.value id) (WorkerPostReady.RefetchRefusal.describe refusal)
              reply.Reply(Error refusal)
          return state
        | SessionCommand.LiveTestingStateRefetched(id, askedWorkerPid, origin, fetched) ->
          let serving = ManagerState.tryGetSession id state |> Option.map (fun s -> s.Info.Status, ManagerState.tryGetPendingSwap id state |> WorkerReadyCommit.ParkedSwap.ofOption)
          match WorkerPostReady.RefetchGate.judgeRefetch origin askedWorkerPid serving, fetched with
          | WorkerPostReady.ReplyFate.Current, WorkerPostReady.RefetchedState.Discovery response -> onTestDiscovery id (TestDiscoveryReport.ofResponse response)
          | WorkerPostReady.ReplyFate.Current, WorkerPostReady.RefetchedState.DiscoveryFailed reason -> onTestDiscovery id (TestDiscoveryReport.DiscoveryFailed reason)
          | WorkerPostReady.ReplyFate.Current, WorkerPostReady.RefetchedState.InstrumentationMaps maps -> onInstrumentationMaps id maps
          | WorkerPostReady.ReplyFate.Stale, _ ->
            Log.warn "[SessionManager] Dropping a refetched answer (%A) from worker pid %d for session %s: it is no longer the session's serving worker" origin askedWorkerPid (SessionId.value id)
          return state

        | SessionCommand.WorkerSpawnFailed(id, workerPid, msg) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            // WorkerEventGuard owns the shared pid decision: replacement failures
            // revert the swap, stragglers are ignored, and current-worker failures
            // fault the session. A port-wait task can report after hard reset killed
            // its old worker, so that failure must not tombstone the replacement.
            let currentPid = SessionLifecycleStatus.workerPid session.Info.Status
            let pendingSwapPid =
              ManagerState.tryGetPendingSwap id state
              |> Option.bind (fun oldSession -> SessionLifecycleStatus.workerPid oldSession.Info.Status)
            match WorkerEventGuard.classifySpawnFailed currentPid pendingSwapPid workerPid with
            | WorkerEventGuard.SpawnFailedDecision.RevertSwap ->
              match ManagerState.tryGetPendingSwap id state with
              | Some oldSession ->
                Log.warn "[SessionManager] Replacement worker spawn failed for session %s; reverting to the still-serving old worker: %s" (SessionId.value id) msg
                return endRevertedSwap id (SageFsError.WorkerSpawnFailed msg) oldSession state
              | None ->
                // Unreachable: RevertSwap is only returned when a swap is pending.
                Log.warn "[SessionManager] Worker spawn failed for session %s: %s" (SessionId.value id) msg
                let updated = faultedTombstone msg session
                let newState = ManagerState.addSession id updated state
                onSessionReady id
                onSessionFaulted id msg
                return newState
            | WorkerEventGuard.SpawnFailedDecision.IgnoreStale ->
              Log.warn "[SessionManager] Ignoring stale WorkerSpawnFailed for session %s (event pid %d != current pid %A)" (SessionId.value id) workerPid currentPid
              return state
            | WorkerEventGuard.SpawnFailedDecision.Fault ->
              Log.warn "[SessionManager] Worker spawn failed for session %s: %s" (SessionId.value id) msg
              let updated = faultedTombstone msg session
              let newState = ManagerState.addSession id updated state
              onSessionReady id  // notify clients of Faulted state change
              onSessionFaulted id msg
              return newState
          | None ->
            return state

        | SessionCommand.WorkerStartTimedOut(id, workerPid, timeout, stderrTail) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            let currentPid = SessionLifecycleStatus.workerPid session.Info.Status
            let pendingSwapPid =
              ManagerState.tryGetPendingSwap id state
              |> Option.bind (fun oldSession -> SessionLifecycleStatus.workerPid oldSession.Info.Status)
            // The same pid guard as WorkerSpawnFailed: only the worker the session is waiting on may decide
            // anything about it. What to do is StartTimeoutDecision's; this only carries it out.
            let guard = WorkerEventGuard.classifySpawnFailed currentPid pendingSwapPid workerPid
            match StartTimeoutDecision.decide Timeouts.machineTier (runtime.Ledger.History timeout.Stage) guard timeout stderrTail with
            | StartTimeoutDecision.Decision.Ignore ->
              Log.warn "[SessionManager] Ignoring stale start timeout for session %s (event pid %d != current pid %A)" (SessionId.value id) workerPid currentPid
              return state
            | StartTimeoutDecision.Decision.RevertSwap ->
              match ManagerState.tryGetPendingSwap id state with
              | Some oldSession ->
                Log.warn "[SessionManager] Replacement worker for session %s was silent for %.0fs; reverting to the still-serving old worker" (SessionId.value id) timeout.Budget.Inactivity.TotalSeconds
                // The live case this helper exists for: under load a replacement stayed silent for
                // its whole allowance, the swap went back, and the session reported `Rebuilding`
                // for the rest of its life because nothing ended the rebuild.
                return
                  endRevertedSwap
                    id
                    (SageFsError.WorkerTimeout(
                      SessionId.value id,
                      StartStage.describe timeout.Stage,
                      timeout.Budget.Inactivity.TotalSeconds
                    ))
                    oldSession
                    state
              | None -> return state
            | StartTimeoutDecision.Decision.Retry (budget, progress) ->
              Log.warn "[SessionManager] Session %s: the worker was silent for %.0fs, %.0fs in all (attempt %d of %d); starting it again and allowing %.0fs of silence" (SessionId.value id) timeout.Budget.Inactivity.TotalSeconds timeout.Waited.TotalSeconds timeout.Budget.Attempt StartEscalation.MaxAttempts budget.Inactivity.TotalSeconds
              let retried, spawned = spawnColdReplacement id session inbox (Instrumentation.startSpan Instrumentation.sessionSource "session.start_retry" [("session.id", box id)]) state budget
              match spawned with
              | Ok () ->
                onWarmupProgress id progress
                return { retried with WarmupProgress = Map.add id progress retried.WarmupProgress }
              | Error _ -> return retried // spawnColdReplacement already recorded the failure and told the callbacks
            | StartTimeoutDecision.Decision.GiveUp (reason, message) ->
              Log.warn "[SessionManager] Session %s could not start: %s" (SessionId.value id) message
              onSessionReady id
              onSessionFaulted id message
              return ManagerState.addSession id (faultedTombstoneWith reason (liveWorkerOf session) session) state
          | None -> return state

        | SessionCommand.WorkerHealthProbeMissed(id, workerProcess, worker, reason) ->
          let current = ManagerState.tryGetSession id state
          WorkerPostReady.terminateUnresponsiveWorker
            { Label = SessionId.value id; Reason = reason } workerProcess worker
            (current |> Option.map (fun session -> session.Process))
            (current |> Option.map (fun session -> session.Info.Status))
          return state

        | SessionCommand.WorkerExited(id, workerPid, exitCode) ->
          let span = Instrumentation.startSpan Instrumentation.sessionSource "worker.exited"
                       [("session.id", box id); ("worker.pid", box workerPid); ("exit_code", box exitCode)]
          match ManagerState.tryGetSession id state with
          | Some session ->
            // During a spawn-first restart the old worker's exit is expected; a
            // stale exit from a replaced worker is inert too. WorkerEventGuard
            // owns the shared pid decision with WorkerReady/WorkerSpawnFailed.
            let currentPid = SessionLifecycleStatus.workerPid session.Info.Status
            let pendingSwapPid =
              ManagerState.tryGetPendingSwap id state
              |> Option.bind (fun oldSession -> SessionLifecycleStatus.workerPid oldSession.Info.Status)
            let markStaleSpan () =
              Instrumentation.tagSpan span [ "stale_event", box true ]
              Instrumentation.succeedSpan span
            match WorkerEventGuard.classifyExited currentPid pendingSwapPid workerPid with
            | WorkerEventGuard.ExitDecision.IgnoreRetired ->
              Log.warn "[SessionManager] Ignoring retired worker exit for session %s during spawn-first restart (pid %d)" (SessionId.value id) workerPid
              markStaleSpan ()
              return state
            | WorkerEventGuard.ExitDecision.IgnoreStale ->
              markStaleSpan ()
              return state
            | WorkerEventGuard.ExitDecision.Apply ->
            let outcome =
              SessionLifecycle.onWorkerExitedJittered
                (SessionLifecycle.jitterSeedFor (SessionId.value id) DateTime.UtcNow)
                state.RestartPolicy
                session.RestartState
                exitCode
                DateTime.UtcNow
            let newStatus = SessionLifecycle.statusAfterExit (Some workerPid) outcome
            match outcome with
            | SessionLifecycle.ExitOutcome.Graceful ->
              Instrumentation.tagSpan span [ "outcome", box "graceful" ]
              Instrumentation.activeSessions.Add(-1L)
              Instrumentation.succeedSpan span
              let newState = ManagerState.removeSession id state
              return newState
            | SessionLifecycle.ExitOutcome.Abandoned _ ->
              Instrumentation.tagSpan span [ "outcome", box "abandoned" ]
              Instrumentation.activeSessions.Add(-1L)
              Instrumentation.succeedSpan span
              let reason = sprintf "Worker process exited with code %d (abandoned after max retries)" exitCode
              let tombstone = faultedTombstoneWith (FaultReason.report reason) None session
              let newState = ManagerState.addSession id tombstone state
              onSessionReady id
              onSessionFaulted id reason
              return newState
            | SessionLifecycle.ExitOutcome.RestartAfter(delay, newRestartState) ->
              Instrumentation.tagSpan span [ "outcome", box "restart_scheduled"; "restart.delay_ms", box delay.TotalMilliseconds ]
              Instrumentation.succeedSpan span
              let updated =
                { session with
                    Proxy = pendingProxy
                    WorkerBaseUrl = ""
                    RestartState = newRestartState
                    // The app died with this worker; mark it gone now, not after the restart delay.
                    Info = { session.Info with App = AppRun.acrossWorkerRestart session.Info.App; Status = newStatus } }
              let newState = ManagerState.addSession id updated state
              Async.Start(async {
                do! Async.Sleep(int delay.TotalMilliseconds)
                inbox.Post(SessionCommand.ScheduleRestart id)
              }, ct)
              return newState
          | None ->
            Instrumentation.succeedSpan span
            return state

        | SessionCommand.ScheduleRestart id ->
          let recoverySpan =
            Instrumentation.startSpan Instrumentation.sessionSource "session.crash_recovery"
              [("session.id", box id)]
          match ManagerState.tryGetSession id state with
          // Crash-recovery must NOT respawn while a cold rebuild of the same
          // session is in flight — the RebuildCompleted handler is the single
          // respawn point, and a worker spawned here would be orphaned/raced by
          // the rebuild's own replacement.
          | Some session when isRestarting session.Info.Status
                              && (ManagerState.tryGetRebuildChannel id state |> Option.isSome || RespawnAfterReap.isParked id state.Respawns) ->
            // Rebuild in flight: do nothing. The off-mailbox build completion
            // owns the respawn. The timer that fired us will not re-fire (the
            // WorkerExited that scheduled it belonged to the pre-rebuild worker).
            Instrumentation.tagSpan recoverySpan [ "recovery.outcome", box "deferred_to_rebuild" ]
            Instrumentation.succeedSpan recoverySpan
            return state
          | Some session when isRestarting session.Info.Status ->
            match runtime.StartWorkerProcess id session.Targets session.WorkingDir session.AutoOpenNamespaces session.Workflow (workerExited id) with
            | Ok spawned ->
              let proc = spawned.Process
              let restarted =
                { session with
                    Process = proc
                    Proxy = pendingProxy
                    WorkerBaseUrl = ""
                    AdoptedCore = spawned.AdoptedCore
                    Info = { session.Info with App = AppRun.acrossWorkerRestart session.Info.App; Status = SessionLifecycleStatus.Starting { Pid = proc.Id; Port = None }; LastActivity = DateTime.UtcNow } }
              let newState = ManagerState.addSession id restarted state
              runtime.AwaitWorkerPort id proc inbox ct (StartTimeoutDecision.firstStartBudget runtime.Ledger)
              Instrumentation.tagSpan recoverySpan [ "recovery.outcome", box "restarted" ]
              Instrumentation.succeedSpan recoverySpan
              return newState
            | Error err ->
              // Spawn failed — treat as another crash
              let outcome =
                SessionLifecycle.onWorkerExitedJittered
                  (SessionLifecycle.jitterSeedFor (SessionId.value id) DateTime.UtcNow)
                  state.RestartPolicy
                  session.RestartState
                  1
                  DateTime.UtcNow
              match outcome with
              | SessionLifecycle.ExitOutcome.Abandoned _ ->
                Instrumentation.tagSpan recoverySpan [ "recovery.outcome", box "abandoned" ]
                Instrumentation.succeedSpan recoverySpan
                let reason = SageFsError.describe err
                let tombstone = faultedTombstone reason session
                let newState = ManagerState.addSession id tombstone state
                onSessionReady id
                onSessionFaulted id reason
                return newState
              | SessionLifecycle.ExitOutcome.Graceful ->
                Instrumentation.tagSpan recoverySpan [ "recovery.outcome", box "graceful" ]
                Instrumentation.succeedSpan recoverySpan
                let newState = ManagerState.removeSession id state
                return newState
              | SessionLifecycle.ExitOutcome.RestartAfter(delay, newRestartState) ->
                Instrumentation.tagSpan recoverySpan [ "recovery.outcome", box "retry_scheduled"; "recovery.retry_delay_ms", box delay.TotalMilliseconds ]
                Instrumentation.succeedSpan recoverySpan
                let updated =
                  { session with
                      Proxy = pendingProxy
                      WorkerBaseUrl = ""
                      RestartState = newRestartState }
                let newState = ManagerState.addSession id updated state
                Async.Start(async {
                  do! Async.Sleep(int delay.TotalMilliseconds)
                  inbox.Post(SessionCommand.ScheduleRestart id)
                }, ct)
                return newState
          | _ ->
            Instrumentation.succeedSpan recoverySpan
            return state

        | SessionCommand.StopAll reply ->
          // Graceful shutdown of all sessions — run in parallel to avoid N×5s
          // sequential timeout during shutdown.
          let sessionTasks =
            [ for KeyValue(_, session) in state.Sessions -> runtime.StopWorker session
              for KeyValue(_, session) in state.PendingSwap -> runtime.StopWorker session ]
          do! sessionTasks |> Async.Parallel |> Async.Ignore
          reply.Reply(())
          return ManagerState.empty

        | SessionCommand.WorkerWarmupProgress(id, progress) ->
          let newState =
            { state with WarmupProgress = Map.add id progress state.WarmupProgress }
          onSessionProgressChanged ()
          onWarmupProgress id progress
          return newState

        | SessionCommand.WorkerAppOutput(id, stream, line) ->
          onAppOutput id stream line  // route a running app's stdout/stderr to session output (#82)
          return state

        | SessionCommand.ReloadObserved(id, reload) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            // A save that puts the REPL behind its app also starts bringing it level, when that loses nothing.
            let observed = { session with Info = { session.Info with Reload = reload } }
            return settleLeveling id observed (ReplFreshness.observe session.Info.Freshness reload) state
          | None -> return state

        | SessionCommand.LevelAnswered(id, askedPid, answer) ->
          match ManagerState.tryGetSession id state with
          | None -> return state
          | Some session ->
            let withoutFlight = { state with Levels = LevelingFlow.landed state.Levels id askedPid }
            match LevelingFlow.onAnswer askedPid session.Info.Status session.Info.Freshness answer with
            | LevelingFlow.AnswerStep.Drop ->
              Log.warn "[SessionManager] Dropping a level answer from worker pid %d for session %s: it is no longer the session's worker" askedPid (SessionId.value id)
              return withoutFlight
            | LevelingFlow.AnswerStep.Settle answered ->
              Log.info "[SessionManager] Level answer for session %s: %A, the REPL is now %s" (SessionId.value id) answer (ReplFreshness.describe answered)
              // A save that landed while this ran reopened the gap, and asks again.
              let settled = settleLeveling id session answered withoutFlight
              onSessionProgressChanged ()
              return settled

        | SessionCommand.HostRebuilt(id, workerPid) ->
          match ManagerState.tryGetSession id state with
          | Some session when SessionLifecycleStatus.workerPid session.Info.Status = Some workerPid && ReplFreshness.afterHostRebuilt session.Info.Freshness <> session.Info.Freshness ->
            // The host is new and the daemon does not hold its tests and maps yet: fetch them, and say level when they are here.
            startLevelWork id workerPid session.Proxy LevelWork.WorkerRebuiltItself
            let moved = ManagerState.addSession id { session with Info = { session.Info with Freshness = ReplFreshness.afterHostRebuilt session.Info.Freshness } } state
            return { moved with Levels = Map.add id workerPid moved.Levels }
          | Some _
          | None -> return state

        | SessionCommand.UpdateSessionStatus(id, newStatus) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            // An Unexplained fault says nothing about why, so it must not replace a
            // reason the session already carries. With none to keep it stands as
            // given: the fault is real, the cause unknown, and nobody guesses one.
            let resolvedStatus =
              match newStatus, SessionLifecycleStatus.faultReason session.Info.Status with
              | SessionLifecycleStatus.Faulted(FaultReason.Unexplained _, worker), Some ((FaultReason.Reported _ | FaultReason.StartTimedOut _) as kept) ->
                SessionLifecycleStatus.Faulted(kept, worker)
              // default policy: every other SessionLifecycleStatus is used
              // verbatim — the only special case this command handles is a
              // fault that gives no reason while one is already on record; any
              // other status (present or future) is a plain pass-through by
              // definition, never a decision that needs re-review.
              | _ -> newStatus
            let updated =
              { session with Info = { session.Info with Status = resolvedStatus } }
            let newState = ManagerState.addSession id updated state
            onSessionProgressChanged ()
            return newState
          | None ->
            return state
        | SessionCommand.WorkerReportedFaulted(id, workerPid, reason) ->
          // Only the session's current worker may fault it (see WorkerReportedReady).
          match ManagerState.tryGetSession id state, ManagerState.tryGetPendingSwap id state with
          | Some session, None when SessionLifecycleStatus.workerPid session.Info.Status = Some workerPid ->
            Log.warn "[SessionManager] Worker for session %s faulted during warmup: %s" (SessionId.value id) reason
            let newState = ManagerState.addSession id (faultedTombstone reason session) state
            onSessionFaulted id reason
            onSessionProgressChanged ()
            return newState
          | _ ->
            Log.warn "[SessionManager] Ignoring a fault from worker pid %d for session %s: it is no longer the session's worker" workerPid (SessionId.value id)
            return state
        | SessionCommand.WorkerReportedReady(id, workerPid, roles) ->
          // Only the session's current worker may declare it Ready: a ready poll
          // that outlives a spawn-first swap is reporting for the retired worker,
          // and its Ready would release AwaitReady into a session with no worker.
          let current =
            match ManagerState.tryGetSession id state, ManagerState.tryGetPendingSwap id state with
            | Some session, None when SessionLifecycleStatus.workerPid session.Info.Status = Some workerPid -> Some session
            | _ -> None
          // Earned Ready: a named target must actually resolve; Bare is
          // intentionally empty. `SessionProjectTarget` makes the old
          // empty-list ambiguity unrepresentable at the create boundary.
          match current with
          | None ->
            Log.warn "[SessionManager] Ignoring Ready from worker pid %d for session %s: it is no longer the session's worker" workerPid (SessionId.value id)
            return state
          | Some session ->
          match ProjectResolution.classify session.Targets roles.Length with
          | ProjectResolution.RequestedButUnresolved requested ->
            let reason = ProjectResolution.unresolvedReason requested
            Log.warn "[SessionManager] Session %s reported Ready but resolved none of its requested projects: %s" (SessionId.value id) reason
            let newState = ManagerState.addSession id (faultedTombstone reason session) state
            onSessionFaulted id reason
            onSessionProgressChanged ()
            return newState
          | ProjectResolution.NoneRequested
          | ProjectResolution.Resolved ->
            let handle : WorkerHandle = { Pid = workerPid; Port = SessionLifecycleStatus.workerPort session.Info.Status }
            // What this machine takes from spawning a worker to a session that can evaluate. A process that
            // has already gone has no start time to read; then there is nothing to learn.
            StartLedger.recordReady runtime.Ledger session.Process
            let updated =
              { session with
                  ProjectRoles = roles
                  Info = { session.Info with Status = SessionLifecycleStatus.Ready handle; ProjectRoles = roles } }
            let newState = ManagerState.addSession id updated state
            onSessionProgressChanged ()
            WorkerPostReady.startHealthProbe
              (SessionId.value id)
              session.Process
              handle
              session.Proxy
              (fun () -> Map.tryFind id snapshotRef.Value.Sessions |> Option.map (fun info -> info.Status))
              (fun status -> inbox.Post(SessionCommand.UpdateSessionStatus(id, status)))
              (fun workerProcess worker reason -> inbox.Post(SessionCommand.WorkerHealthProbeMissed(id, workerProcess, worker, reason)))
              ct
            return newState
        // The app's single owner: every Run, Stop and run step is decided here,
        // against the state and generation this mailbox holds (AppRun.AppSlot).
        | SessionCommand.ClaimRun(id, project, reply) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            let phase = AppRunOrchestration.startPhaseFor session.Info.Status session.Workflow
            let claim, slot = AppRun.AppSlot.claimRun project phase DateTime.UtcNow (appSlotOf session)
            reply.Reply(Ok claim)
            onSessionProgressChanged ()
            return ManagerState.addSession id (withAppSlot slot session) state
          | None ->
            reply.Reply(Error (SageFsError.SessionNotFound (SessionId.value id)))
            return state
        | SessionCommand.ClaimStop(id, reply) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            let claim, slot = AppRun.AppSlot.claimStop (appSlotOf session)
            reply.Reply(Ok claim)
            onSessionProgressChanged ()
            return ManagerState.addSession id (withAppSlot slot session) state
          | None ->
            reply.Reply(Error (SageFsError.SessionNotFound (SessionId.value id)))
            return state
        | SessionCommand.AdvanceRun(id, generation, next, reply) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            let outcome, slot = AppRun.AppSlot.advance generation next (appSlotOf session)
            reply.Reply outcome
            match outcome with
            | AppRun.StepOutcome.Applied ->
              // The project that last ran is the one Run picks next time.
              // default policy: ActiveProject only moves when the app is
              // actually Running — AppRunState is a 9-case DU (NotRunning/
              // Starting/Exited/Crashed/CouldNotStart/RestartRequired/
              // BuildFailed/LostTrack besides Running) and every one of them
              // means "nothing new is running," so keeping the existing
              // ActiveProject is the correct default for any of them,
              // present or future.
              let activeProject =
                match next with
                | AppRun.AppRunState.Running app -> Some app.Project
                | _ -> session.Info.ActiveProject
              let updated = withAppSlot slot session
              onSessionProgressChanged ()
              return ManagerState.addSession id { updated with Info = { updated.Info with ActiveProject = activeProject } } state
            | AppRun.StepOutcome.Stale _ -> return state
          | None ->
            reply.Reply(AppRun.StepOutcome.Stale AppRun.AppRunState.NotRunning)
            return state
        | SessionCommand.EndAppRun(id, generation, runId, final, reply) ->
          match ManagerState.tryGetSession id state with
          | Some session ->
            let ended, slot = AppRun.AppSlot.endRun generation runId final (appSlotOf session)
            reply.Reply ended
            onSessionProgressChanged ()
            return ManagerState.addSession id (withAppSlot slot session) state
          | None ->
            reply.Reply AppRun.RunEnd.NotCurrent
            return state
        | SessionCommand.AwaitReady(id, reply) ->
          // Parked here and settled after every step (settleReadyWaiters), so
          // any path that makes the session Ready or fails it answers the caller.
          let waiting = state.ReadyWaiters |> Map.tryFind id |> Option.defaultValue []
          return { state with ReadyWaiters = Map.add id (reply :: waiting) state.ReadyWaiters }
        | SessionCommand.SwitchWorkflow(id, workflow, reply) ->
          match ManagerState.tryGetSession id state with
          | Some session when session.Workflow = workflow ->
            reply.Reply(Ok (sprintf "Session is already in %A mode" workflow))
            return state
          | Some _ when ManagerState.tryGetRebuildChannel id state |> Option.isSome ->
            reply.Reply(Error (SageFsError.HardResetFailed "A rebuild is in progress for this session. → Switch the workflow after it finishes."))
            return state
          | Some session ->
            // The workflow only takes effect in a fresh worker (hot reload
            // installs at worker start): restart spawn-first INTO it. The new
            // workflow is recorded only if that spawn succeeds, so a failed
            // switch never claims a workflow the serving worker does not have.
            let span =
              Instrumentation.startSpan Instrumentation.sessionSource "session.switch_workflow" [("session.id", box id)]
            let newState, _ = spawnFirst state id session workflow reply "Hard reset accepted — replacement worker spawning." span
            onSessionProgressChanged ()
            return newState
          | None ->
            reply.Reply(Error (SageFsError.SessionNotFound (WorkerProtocol.SessionId.value id)))
            return state
      }
      /// Supervision wrapper: an UNEXPECTED exception escaping a handler must
      /// not kill the mailbox (that would orphan every session — no snapshot
      /// updates, no stops, no restarts). Handlers that legitimately report
      /// failure do so through reply.Reply(Error ...) (the fail-closed path);
      /// this wrapper is only the backstop for bugs/transient faults. The loop
      /// continues with the last known good state so the CQRS snapshot stays
      /// consistent and nothing is silently orphaned.
      and superviseStep (state: ManagerState) (cmd: SessionCommand) : Async<ManagerState> = async {
        try
          let! next = step state cmd
          beat.CommandSucceeded()
          return next
        with
        | :? OperationCanceledException -> return! raise (OperationCanceledException())
        | ex ->
          Log.error "[SessionManager] Unhandled exception processing command %A, continuing with previous state: %s\n%s"
            (cmd.GetType().Name) ex.Message (if isNull ex.StackTrace then "" else ex.StackTrace)
          Instrumentation.actorErrors.Add(
            1L,
            System.Collections.Generic.KeyValuePair("actor.name", "session-manager" :> obj))
          beat.CommandFailed (cmd.GetType().Name)
          // Fail-closed: if the crashing handler owned a reply channel, answer
          // it with a SageFsError so the caller never hangs forever waiting on
          // a mailbox that has moved on. Each reply is guarded: a handler that
          // already replied before throwing must not let the guard reply throw
          // (that would kill the mailbox, defeating the supervision).
          let tryReply (ch: AsyncReplyChannel<_>) (value: _) =
            try ch.Reply(value) with _ -> ()
          match cmd with
          | SessionCommand.StopSession(id, reply) ->
            tryReply reply (Error (SageFsError.SessionStopFailed (SessionId.value id, ex.Message)))
          | SessionCommand.AwaitWorkersGone(_, reply) ->
            tryReply reply (WorkerReaper.Settled.Unknown ex.Message)
          | SessionCommand.RestartSession(id, _, reply) ->
            tryReply reply (Error (SageFsError.HardResetFailed (sprintf "Hard reset failed: %s" ex.Message)))
          | SessionCommand.CreateSession(_, _, _, _, reply) ->
            tryReply reply (Error (SageFsError.SessionCreationFailed ex.Message))
          | SessionCommand.RebuildCompleted(id, _, reply) ->
            // The parked channel and the carried channel are the same object in
            // the normal flow; answer whichever is still unresolved, exactly once.
            match ManagerState.tryGetRebuildChannel id state with
            | Some parked -> tryReply parked (Error (SageFsError.HardResetFailed (sprintf "Hard reset failed: %s" ex.Message)))
            | None -> tryReply reply (Error (SageFsError.HardResetFailed (sprintf "Hard reset failed: %s" ex.Message)))
          | SessionCommand.GetSession(id, reply) ->
            tryReply reply (ManagerState.tryGetSession id state)
          | SessionCommand.ListSessions reply ->
            tryReply reply (ManagerState.allInfos state)
          | SessionCommand.StopAll reply ->
            tryReply reply ()
          | SessionCommand.AwaitReady(_, reply) ->
            tryReply reply (Error (SageFsError.Unexpected ex))
          | SessionCommand.RefetchLiveTestingState(_, reply) ->
            tryReply reply (Error (WorkerPostReady.RefetchRefusal.WorkerNotReady (SessionLifecycleStatus.Faulted(FaultReason.report ex.Message, None))))
          | SessionCommand.ClaimRun(_, _, reply) ->
            tryReply reply (Error (SageFsError.Unexpected ex))
          | SessionCommand.ClaimStop(_, reply) ->
            tryReply reply (Error (SageFsError.Unexpected ex))
          | SessionCommand.AdvanceRun(id, _, _, reply) ->
            let current =
              ManagerState.tryGetSession id state
              |> Option.map (fun s -> s.Info.App)
              |> Option.defaultValue AppRun.AppRunState.NotRunning
            tryReply reply (AppRun.StepOutcome.Stale current)
          | SessionCommand.EndAppRun(_, _, _, _, reply) ->
            tryReply reply AppRun.RunEnd.NotCurrent
          // SwitchWorkflow carries a reply channel (AsyncReplyChannel<Result<
          // string, SageFsError>>) and MUST be answered on a crash — an
          // exception in its handler (it spawn-first restarts the worker into
          // the new workflow) otherwise left the caller hanging forever, unlike
          // every other reply-carrying command above. Fail closed with the same
          // HardResetFailed shape the handler's own error paths use, since a
          // workflow switch IS a restart (roast-7 §5 follow-up).
          | SessionCommand.SwitchWorkflow(_, _, reply) ->
            tryReply reply (Error (SageFsError.HardResetFailed (sprintf "Workflow switch failed: %s" ex.Message)))
          // Every command below carries no reply channel to guard.
          | SessionCommand.TouchSession _
          | SessionCommand.WorkerReaped _
          | SessionCommand.WorkerHealthProbeMissed _
          | SessionCommand.WorkerExited _
          | SessionCommand.WorkerReady _
          | SessionCommand.WorkerTestDiscovery _
          | SessionCommand.LiveTestingStateRefetched _
          | SessionCommand.WorkerSpawnFailed _
          | SessionCommand.WorkerStartTimedOut _
          | SessionCommand.ScheduleRestart _
          | SessionCommand.WorkerWarmupProgress _
          | SessionCommand.WorkerAppOutput _
          | SessionCommand.ReloadObserved _
          | SessionCommand.LevelAnswered _
          | SessionCommand.HostRebuilt _
          | SessionCommand.UpdateSessionStatus _
          | SessionCommand.WorkerReportedReady _
          | SessionCommand.WorkerReportedFaulted _ -> ()
          return state
      }
      // Supervise the supervisor: per-message superviseStep + the guarded
      // scaffolding above mean the loop should only ever exit on cancellation.
      // But if anything unforeseen still escapes, restart from the last-good
      // state (sessions preserved) rather than orphaning every session forever.
      let rec supervise () = async {
        try
          return! loop lastGoodState.Value
        with
        | :? OperationCanceledException -> ()  // cancellation stops the supervisor, as intended
        | ex ->
          Log.error "[SessionManager] Mailbox loop threw unexpectedly; restarting from last-good state (sessions preserved): %s\n%s" ex.Message (if isNull ex.StackTrace then "" else ex.StackTrace)
          Instrumentation.actorErrors.Add(1L, System.Collections.Generic.KeyValuePair("actor.name", "session-manager-loop" :> obj))
          beat.LoopRestarted()
          return! supervise ()
      }
      beat.Run ct
      supervise ()
    ), cancellationToken = ct)
    (mailbox, fun () -> snapshotRef.Value)

  let internal createWith
    (runtime: SessionManagerRuntime)
    (ct: CancellationToken)
    (onSessionProgressChanged: unit -> unit)
    (onTestDiscovery: SessionId -> TestDiscoveryReport -> unit)
    (onInstrumentationMaps: SessionId -> Features.LiveTesting.InstrumentationMap array -> unit)
    (onSessionReady: SessionId -> unit)
    (onWarmupProgress: SessionId -> string -> unit)
    (onSessionFaulted: SessionId -> string -> unit)
    (onAppOutput: SessionId -> SageFs.AppOutput.Stream -> string -> unit) =
    createWithAlarm runtime ct
      { SessionManagerCallbacks.silent with
          OnSessionProgressChanged = onSessionProgressChanged
          OnTestDiscovery = onTestDiscovery
          OnInstrumentationMaps = onInstrumentationMaps
          OnSessionReady = onSessionReady
          OnWarmupProgress = onWarmupProgress
          OnSessionFaulted = onSessionFaulted
          OnAppOutput = onAppOutput }

  let create
    (ct: CancellationToken)
    (onSessionProgressChanged: unit -> unit)
    (onTestDiscovery: SessionId -> TestDiscoveryReport -> unit)
    (onInstrumentationMaps: SessionId -> Features.LiveTesting.InstrumentationMap array -> unit)
    (onSessionReady: SessionId -> unit)
    (onWarmupProgress: SessionId -> string -> unit)
    (onSessionFaulted: SessionId -> string -> unit)
    (onAppOutput: SessionId -> SageFs.AppOutput.Stream -> string -> unit) =
    createWith
      defaultRuntime
      ct
      onSessionProgressChanged
      onTestDiscovery
      onInstrumentationMaps
      onSessionReady
      onWarmupProgress
      onSessionFaulted
      onAppOutput

  /// The daemon entry point that also wants the supervisor's alarms.
  let createMonitored (ct: CancellationToken) (callbacks: SessionManagerCallbacks) =
    createWithAlarm defaultRuntime ct callbacks
