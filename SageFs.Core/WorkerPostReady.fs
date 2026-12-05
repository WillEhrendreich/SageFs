namespace SageFs

open System
open System.Diagnostics
open System.Threading
open SageFs.Utils
open SageFs.WorkerProtocol
open SageFs.ProjectLoading

/// What the SessionManager starts the moment a worker's transport is
/// installed: the once-a-second ready-poll watchdog, the initial test
/// discovery fetch and the instrumentation-maps fetch. Split out of the
/// WorkerReady arm. Each takes its dependencies as parameters, so none of it
/// needs the mailbox or the SessionCommand type, which is defined after this
/// file: results come back through the callbacks the caller passes.
module WorkerPostReady =

  /// How often the watchdog asks the worker for its status.
  let private readyPollIntervalMs = int Timeouts.workerReadyPoll.TotalMilliseconds

  let private stackOf (ex: exn) = ex.StackTrace |> Option.ofObj |> Option.defaultValue ""

  /// What the ready-poll reports back. The caller posts these to its mailbox.
  type WatchdogOutcomes =
    { OnReady: ClassifiedProject list -> unit
      OnFaulted: string -> unit
      OnTimedOut: string -> unit }

  /// One GetStatus round-trip, classified for `WarmupSupervision.decidePoll`.
  /// `lastStatusMessage` holds the previous tick's message so a CHANGED one
  /// counts as forward motion; it is captured unconditionally so the NEXT tick
  /// compares against what THIS tick saw.
  let private observe
    (label: string)
    (proxy: SessionProxy)
    (lastStatusMessage: string option ref)
    : Async<WarmupSupervision.PollObservation<ClassifiedProject list>> =
    async {
      try
        let rid = Guid.NewGuid().ToString("N").[..7]
        let! resp = proxy (WorkerMessage.GetStatus rid)
        match resp with
        | WorkerResponse.StatusResult(_, snapshot) ->
          match snapshot.Status with
          | SessionStatus.Ready -> return WarmupSupervision.PollObservation.Ready snapshot.Projects
          | SessionStatus.Faulted | SessionStatus.Stopped ->
            return WarmupSupervision.PollObservation.Faulted snapshot.StatusMessage
          | SessionStatus.HostCrashed crash ->
            return WarmupSupervision.PollObservation.Faulted(Some(HostCrash.describe crash))
          | SessionStatus.Starting
          | SessionStatus.Evaluating
          | SessionStatus.Building _
          | SessionStatus.Restarting ->
            let changed = snapshot.StatusMessage <> lastStatusMessage.Value
            lastStatusMessage.Value <- snapshot.StatusMessage
            match changed with
            | true -> return WarmupSupervision.PollObservation.Progressed
            | false -> return WarmupSupervision.PollObservation.StillWarming
        // default policy: this poll only cares about a StatusResult reply to its
        // own GetStatus request; WorkerResponse is an 18-case wire DU shared by
        // every request/response pair in the protocol, and any other reply here
        // is simply not what was asked for, whatever future cases it grows.
        | _ -> return WarmupSupervision.PollObservation.StillWarming
      with ex ->
        Log.warn "[SessionManager] Worker ready poll transport error for %s: %s (%s)\n%s" label ex.Message (ex.GetType().Name) (stackOf ex)
        return WarmupSupervision.PollObservation.ProbeFailed ex.Message
    }

  /// Poll the worker until it reports Ready, faults, or a bound trips, then
  /// report exactly once. Stops on cancellation. The bound decision is
  /// `WarmupSupervision.decidePoll`, the pure core the DST scenarios exercise;
  /// this loop only supplies the IO. A changed `StatusMessage` resets the
  /// inactivity clock: silence, not slowness, trips it.
  let watchUntilReady
    (label: string)
    (proxy: SessionProxy)
    (ct: CancellationToken)
    (outcomes: WatchdogOutcomes)
    : Async<unit> =
    async {
      let mutable finished = false
      let started = DateTime.UtcNow
      let mutable lastActivityAt = started
      let lastStatusMessage = ref None
      let bounds : WarmupSupervision.Bounds =
        { Absolute = Timeouts.warmupAbsoluteMax
          Inactivity = Timeouts.warmupInactivityLimit }
      // Nothing awaits this loop (`launch` starts it and walks away), so an exception that escaped it would end it with
      // no outcome at all and leave the session waiting for an answer that cannot come. Whatever goes wrong inside
      // becomes the timed-out outcome, with the exception's text. A cancelled loop reports nothing, as before.
      try
        while not finished && not ct.IsCancellationRequested do
          do! Async.Sleep readyPollIntervalMs
          let now = DateTime.UtcNow
          let! observation = observe label proxy lastStatusMessage
          match observation with
          | WarmupSupervision.PollObservation.Progressed -> lastActivityAt <- now
          | _ -> ()
          match WarmupSupervision.decidePoll bounds (now - started) (now - lastActivityAt) observation with
          | WarmupSupervision.PollDecision.MarkReady projects ->
            finished <- true
            outcomes.OnReady projects
          | WarmupSupervision.PollDecision.MarkFaulted reason ->
            finished <- true
            outcomes.OnFaulted reason
          | WarmupSupervision.PollDecision.TimedOut reason ->
            Log.warn "[SessionManager] %s (session %s)" reason label
            finished <- true
            outcomes.OnTimedOut reason
          | WarmupSupervision.PollDecision.KeepPolling -> ()
      with ex when not ct.IsCancellationRequested ->
        Log.warn "[SessionManager] Ready watchdog for %s failed: %s (%s)\n%s" label ex.Message (ex.GetType().Name) (stackOf ex)
        try
          outcomes.OnTimedOut (sprintf "The ready watchdog failed unexpectedly: %s (%s)" ex.Message (ex.GetType().Name))
        with ex2 ->
          Log.warn "[SessionManager] Ready watchdog for %s could not report its own failure: %s" label ex2.Message
    }

  /// Ask the worker for its tests. The response is handed over as-is; a thrown
  /// failure is reported as text. A cancelled fetch reports nothing.
  let fetchInitialDiscovery
    (label: string)
    (proxy: SessionProxy)
    (onResponse: WorkerResponse -> unit)
    (onFailed: string -> unit)
    : Async<unit> =
    async {
      try
        let rid = Guid.NewGuid().ToString("N")
        let! resp = proxy (WorkerMessage.GetTestDiscovery rid)
        onResponse resp
      with
      | :? OperationCanceledException -> ()
      | ex ->
        Instrumentation.elmloopErrors.Add(1L, System.Collections.Generic.KeyValuePair("phase", "test_discovery" :> obj))
        Log.error "[SessionManager] Test discovery failed for %s: %s\n%s" label ex.Message (stackOf ex)
        onFailed ex.Message
    }

  /// Whether a fetch reached the worker and got an answer it could use.
  [<RequireQualifiedAccess>]
  type RefetchOutcome =
    | Refetched
    | RefetchFailed of reason: string

  /// Fetch the instrumentation maps and publish them when there are any. The answer says whether the worker was reached.
  let fetchInstrumentationMapsChecked
    (label: string)
    (proxy: SessionProxy)
    (publish: Features.LiveTesting.InstrumentationMap array -> unit)
    : Async<RefetchOutcome> =
    async {
      try
        let rid = Guid.NewGuid().ToString("N")
        let! resp = proxy (WorkerMessage.GetInstrumentationMaps rid)
        match resp with
        | WorkerResponse.InstrumentationMapsResult(_, maps) when not (Array.isEmpty maps) -> publish maps
        // default policy: an empty maps array, or any WorkerResponse other than
        // InstrumentationMapsResult, has nothing to publish: WorkerResponse is
        // the same 18-case wire DU as above.
        | _ -> ()
        return RefetchOutcome.Refetched
      with ex ->
        Instrumentation.elmloopErrors.Add(1L, System.Collections.Generic.KeyValuePair("phase", "instrumentation_maps" :> obj))
        Log.error "[SessionManager] Instrumentation maps fetch failed for %s: %s\n%s" label ex.Message (stackOf ex)
        return RefetchOutcome.RefetchFailed (sprintf "fetching the instrumentation maps failed (%s)" ex.Message)
    }

  /// The same, for a caller that does not need to know.
  let fetchInstrumentationMaps
    (label: string)
    (proxy: SessionProxy)
    (publish: Features.LiveTesting.InstrumentationMap array -> unit)
    : Async<unit> =
    fetchInstrumentationMapsChecked label proxy publish |> Async.Ignore

  /// Real health probe: one `GetStatus` round-trip over the worker's own
  /// proxy, hard-timed out via `Async.StartChild`'s timeout overload. Any
  /// answer at all, whatever the worker's self-reported status, means it is
  /// alive and responsive; only a timeout or a transport exception counts as
  /// `Missed` (fail-closed, per `WorkerHealthProbe`'s doctrine). Production's
  /// implementation of the `probe` parameter of `WorkerHealthProbe.run`, which
  /// is the seam tests use, so `SessionManagerRuntime`'s shape is unchanged.
  let probeWorkerHealthOnce (timeoutMs: int) (proxy: SessionProxy) : Async<WorkerHealthProbe.ProbeOutcome> =
    async {
      try
        let rid = Guid.NewGuid().ToString("N")
        let! child = Async.StartChild(proxy (WorkerMessage.GetStatus rid), timeoutMs)
        match! child with
        | WorkerResponse.StatusResult(_, snapshot) -> return WorkerHealthProbe.ProbeOutcome.Reported snapshot.Status
        // Any answer at all means the worker is alive; only a status carries anything more.
        | _ -> return WorkerHealthProbe.ProbeOutcome.Healthy
      with
      | :? TimeoutException ->
        return WorkerHealthProbe.ProbeOutcome.Missed (sprintf "status probe timed out after %d ms" timeoutMs)
      | :? System.IO.IOException as ex ->
        return WorkerHealthProbe.ProbeOutcome.Missed (sprintf "%s: %s" (ex.GetType().Name) ex.Message)
      | :? ObjectDisposedException as ex ->
        return WorkerHealthProbe.ProbeOutcome.Missed (sprintf "%s: %s" (ex.GetType().Name) ex.Message)
      | :? System.Net.Http.HttpRequestException as ex ->
        return WorkerHealthProbe.ProbeOutcome.Missed (sprintf "%s: %s" (ex.GetType().Name) ex.Message)
      | :? AggregateException as ex ->
        return WorkerHealthProbe.ProbeOutcome.Missed (sprintf "%s: %s" (ex.GetType().Name) ex.Message)
      | _ ->
        return WorkerHealthProbe.ProbeOutcome.Missed "status probe failed with an unclassified exception"
    }

  /// What a kill for missed probes has to say: which worker, and the reason the
  /// last probe missed. A record so the two strings cannot be swapped by a caller.
  type UnresponsiveWorker =
    { Label: string
      Reason: string }

  /// Called from the SessionManager mailbox with the process and status read
  /// from its current state. The actor holds ownership through this check and kill.
  let terminateUnresponsiveWorker
    (missed: UnresponsiveWorker)
    (expectedProcess: Process)
    (worker: WorkerHandle)
    (currentProcess: Process option)
    (currentStatus: SessionLifecycleStatus option)
    : unit =
    let label = missed.Label
    let reason = missed.Reason
    let incarnation = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode expectedProcess
    let logKillFailure (ex: exn) =
      Log.warn "[SessionManager] Failed to terminate unresponsive worker for session %s (incarnation %d, pid %d, port %A): %s"
        label incarnation worker.Pid worker.Port ex.Message
    if WorkerHealthProbe.isCurrentIncarnation expectedProcess worker currentProcess currentStatus then
      Log.warn "[SessionManager] Worker for session %s (incarnation %d, pid %d, port %A) missed %d consecutive status probes (%s); terminating tracked process"
        label incarnation worker.Pid worker.Port WorkerHealthProbe.defaultThreshold reason
      try
        if not expectedProcess.HasExited then expectedProcess.Kill(entireProcessTree = true)
      with
      | :? InvalidOperationException as ex -> logKillFailure ex
      | :? UnauthorizedAccessException as ex -> logKillFailure ex
      | :? System.ComponentModel.Win32Exception as ex -> logKillFailure ex
      | :? NotSupportedException as ex -> logKillFailure ex
    else
      Log.info "[SessionManager] Ignoring health report for stale worker session %s (incarnation %d, pid %d, port %A)"
        label incarnation worker.Pid worker.Port

  /// Roast-6 #3: start the per-worker health-probe loop once a worker is confirmed Ready (its proxy is
  /// installed and answering). `currentStatus` reads the wait-free published snapshot, the same CQRS
  /// discipline every other read in the SessionManager uses, never the mailbox, so the loop notices for
  /// itself once this pid stops being the session's current worker (a normal restart, hard reset, or
  /// stop) and simply exits: it never reports a worker it no longer owns.
  let startHealthProbe
    (label: string)
    (workerProcess: Process)
    (worker: WorkerHandle)
    (proxy: SessionProxy)
    (currentStatus: unit -> SessionLifecycleStatus option)
    (postStatus: SessionLifecycleStatus -> unit)
    (postUnresponsive: Process -> WorkerHandle -> string -> unit)
    (ct: CancellationToken)
    : unit =
    let shouldContinue () =
      WorkerHealthProbe.isCurrentWorker worker (currentStatus ())
    let onHealthRestart reason =
      match shouldContinue () with
      | false -> ()
      | true -> postUnresponsive workerProcess worker reason
    Async.Start(
      WorkerHealthProbe.run
        (fun () -> probeWorkerHealthOnce WorkerHealthProbe.defaultProbeTimeoutMs proxy)
        WorkerHealthProbe.defaultThreshold
        WorkerHealthProbe.defaultProbeIntervalMs
        shouldContinue
        (WorkerHealthProbe.syncRegistry currentStatus postStatus)
        onHealthRestart,
      ct)

  /// The two fetches that say what a worker's code looks like to the daemon: its tests and its
  /// instrumentation maps. A worker answers them for the copy it instrumented, so a new copy
  /// means new probe numbering and the daemon has to ask again.
  type Fetches =
    { Label: string
      Proxy: SessionProxy
      Cancel: CancellationToken
      OnDiscoveryResponse: WorkerResponse -> unit
      OnDiscoveryFailed: string -> unit
      PublishInstrumentationMaps: Features.LiveTesting.InstrumentationMap array -> unit }

  /// Everything a just-ready worker needs started.
  type Launch =
    { Outcomes: WatchdogOutcomes
      Fetches: Fetches }

  /// One half of a refetch, as the worker answered it. A failed discovery is the thrown failure's text.
  [<RequireQualifiedAccess>]
  type RefetchedState =
    | Discovery of WorkerResponse
    | DiscoveryFailed of reason: string
    | InstrumentationMaps of Features.LiveTesting.InstrumentationMap array

  module Fetches =
    /// The two fetches with every answer handed to `answered` as it arrives, for a caller that has to
    /// check the answer is still wanted before it uses it.
    let answeringWith (label: string) (proxy: SessionProxy) (ct: CancellationToken) (answered: RefetchedState -> unit) : Fetches =
      { Label = label
        Proxy = proxy
        Cancel = ct
        OnDiscoveryResponse = fun resp -> answered (RefetchedState.Discovery resp)
        OnDiscoveryFailed = fun reason -> answered (RefetchedState.DiscoveryFailed reason)
        PublishInstrumentationMaps = fun maps -> answered (RefetchedState.InstrumentationMaps maps) }

  /// Start the discovery and the maps fetch, without the ready watchdog. Neither is awaited.
  let launchFetches (f: Fetches) : unit =
    Async.Start(fetchInitialDiscovery f.Label f.Proxy f.OnDiscoveryResponse f.OnDiscoveryFailed, f.Cancel)
    Async.Start(fetchInstrumentationMaps f.Label f.Proxy f.PublishInstrumentationMaps, f.Cancel)

  /// The same two fetches, awaited: the answer says whether both were made, so a caller that must not say "level" before
  /// the daemon holds the new host's tests and maps can wait for it. Each answer is handed to `answered` as it arrives. A
  /// fetch that threw is the failure, with the exception's text; an empty maps answer is an answer.
  let refetchAwaiting (label: string) (proxy: SessionProxy) (answered: RefetchedState -> unit) : Async<RefetchOutcome> =
    async {
      let discoveryOutcome = ref RefetchOutcome.Refetched
      let onDiscoveryFailed (reason: string) =
        discoveryOutcome.Value <- RefetchOutcome.RefetchFailed (sprintf "fetching the tests failed (%s)" reason)
        answered (RefetchedState.DiscoveryFailed reason)
      let discovery =
        async {
          do! fetchInitialDiscovery label proxy (fun response -> answered (RefetchedState.Discovery response)) onDiscoveryFailed
          return discoveryOutcome.Value
        }
      let maps = fetchInstrumentationMapsChecked label proxy (fun found -> answered (RefetchedState.InstrumentationMaps found))
      let! both = Async.Parallel [ discovery; maps ]
      return
        both
        |> Array.tryPick (function
          | RefetchOutcome.RefetchFailed reason -> Some (RefetchOutcome.RefetchFailed reason)
          | RefetchOutcome.Refetched -> None)
        |> Option.defaultValue RefetchOutcome.Refetched
    }

  /// Start the watchdog and both fetches. None of them is awaited.
  let launch (l: Launch) : unit =
    Async.Start(watchUntilReady l.Fetches.Label l.Fetches.Proxy l.Fetches.Cancel l.Outcomes, l.Fetches.Cancel)
    launchFetches l.Fetches

  /// Why the daemon will not fetch a session's live-testing state again right now. A refusal names
  /// its reason, so a caller that asked is told rather than left to wonder whether anything ran.
  [<RequireQualifiedAccess>]
  type RefetchRefusal =
    | NoSuchSession
    /// A replacement worker is warming while the old one still serves: whichever answers, the other's
    /// maps would be the ones the daemon keeps.
    | SwapInProgress
    | WorkerNotReady of status: SessionLifecycleStatus

  module RefetchRefusal =
    let describe (refusal: RefetchRefusal) : string =
      match refusal with
      | RefetchRefusal.NoSuchSession -> "no such session"
      | RefetchRefusal.SwapInProgress -> "a replacement worker is starting and the session is not settled"
      | RefetchRefusal.WorkerNotReady status -> sprintf "the session's worker is not Ready (%A)" status

  /// Whether a refetch's answer still belongs to the worker now serving the session.
  [<RequireQualifiedAccess>]
  type ReplyFate =
    | Current
    | Stale

  /// Why the daemon asked a worker for its tests and maps again. It decides what the answer must still be true of.
  [<RequireQualifiedAccess>]
  type RefetchOrigin =
    /// A refetch of a worker the daemon holds as Ready (after a reset that left it Ready): kept only while the registry still
    /// reads that worker Ready.
    | OfReadyWorker
    /// The fetch a level makes after the worker replaced its host, or after the host rebuilt itself. The tests and maps describe
    /// that worker's own new host, so which worker gave them decides: the registry may read `Starting` for a while (a status read
    /// writes the worker's own report into it while the host is replaced) without making the answer wrong.
    | AfterLevel

  /// The one decision about refetching: only a settled session whose worker is Ready is asked, and an
  /// answer is kept only while that same worker is still the one serving. Pure, so the mailbox only applies it.
  module RefetchGate =
    let decide (status: SessionLifecycleStatus) (swap: WorkerReadyCommit.ParkedSwap<'S>) : Result<WorkerHandle, RefetchRefusal> =
      match swap, status with
      | WorkerReadyCommit.ParkedSwap.Parked _, _ -> Error RefetchRefusal.SwapInProgress
      | WorkerReadyCommit.ParkedSwap.NoSwap, SessionLifecycleStatus.Ready handle -> Ok handle
      | WorkerReadyCommit.ParkedSwap.NoSwap, other -> Error(RefetchRefusal.WorkerNotReady other)

    /// What the manager knows about a session before it asks its worker to level: the landing gate's sessions are never asked,
    /// and a worker that is not Ready, or has a swap parked, is not asked either. The replacement is built from the current
    /// build, REPL included, so nothing is lost by not asking.
    let levelStanding (driver: SessionDriver) (status: SessionLifecycleStatus) (swap: WorkerReadyCommit.ParkedSwap<'S>) : LevelStanding =
      match driver with
      | SessionDriver.LandingGate -> LevelStanding.Unservable LevelBlocker.GateDriven
      | SessionDriver.Everyone ->
        match decide status swap with
        | Ok handle -> LevelStanding.Servable handle.Pid
        | Error RefetchRefusal.SwapInProgress -> LevelStanding.Unservable LevelBlocker.SwapInProgress
        | Error (RefetchRefusal.WorkerNotReady _)
        | Error RefetchRefusal.NoSuchSession -> LevelStanding.Unservable LevelBlocker.NotServing

    /// An answer to a level ask belongs to the session for as long as the worker it was asked of is the worker the session names.
    /// Unlike `judgeReply` it does not need the worker to be Ready: the answer is about that worker's own host, and a swap
    /// parked behind it does not make the answer wrong.
    let judgeLevelAnswer (askedWorkerPid: int) (status: SessionLifecycleStatus option) : ReplyFate =
      match status |> Option.bind SessionLifecycleStatus.workerPid with
      | Some pid when pid = askedWorkerPid -> ReplyFate.Current
      | Some _
      | None -> ReplyFate.Stale

    /// `None` is a session that is gone: nothing it was asked can still matter.
    let judgeReply (askedWorkerPid: int) (session: (SessionLifecycleStatus * WorkerReadyCommit.ParkedSwap<'S>) option) : ReplyFate =
      match session with
      | Some(status, swap) ->
        match decide status swap with
        | Ok handle when handle.Pid = askedWorkerPid -> ReplyFate.Current
        | Ok _
        | Error _ -> ReplyFate.Stale
      | None -> ReplyFate.Stale

    /// The fate of a refetched answer, by why it was asked. A level's fetch is judged exactly as the level's own answer is
    /// (`judgeLevelAnswer`): both describe the same worker's host, so they cannot disagree about whether that worker still serves.
    let judgeRefetch (origin: RefetchOrigin) (askedWorkerPid: int) (session: (SessionLifecycleStatus * WorkerReadyCommit.ParkedSwap<'S>) option) : ReplyFate =
      match origin with
      | RefetchOrigin.OfReadyWorker -> judgeReply askedWorkerPid session
      | RefetchOrigin.AfterLevel -> judgeLevelAnswer askedWorkerPid (session |> Option.map fst)
