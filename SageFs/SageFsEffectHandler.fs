namespace SageFs

open System
open System.IO
open System.Security.Cryptography
open System.Threading
open SageFs.WorkerProtocol
open SageFs.WarmUp
open SageFs.Features.Diagnostics
open SageFs.Features.LiveTesting

// The effect handler: the impure edge of the Elm loop. It interprets each `SageFsEffect` against the
// dependencies it is given (`EffectDeps`), and dispatches what comes back as messages.

/// "This session now HOLDS this text at this path" — the one announcement every
/// source-binding path makes, so the landing gate's record of what its reused
/// verification session holds is written by ALL of them.
///
/// The gate reconciles that session by what it holds, so a path that binds real
/// source text into it has to write to the record — not only the gate's own
/// `evalIntegrationFiles`. The as-you-type pipeline is such a path: it submits
/// real buffer text through the same `WorkerMessage.EvalLiveTestFile` primitive,
/// and it targets whichever session owns the live-testing cycle. That can be the
/// integration verification session: the daemon's file watcher fires
/// `FileContentChanged` for any path under a watched directory (the integration
/// worktree is one), and the MCP buffer endpoint names a session outright.
///
/// It lives here, in the file compiled BEFORE `DaemonMode`, because the record
/// itself cannot move out of `run` without becoming a global: a hook declared here
/// is installed from `run`, and not the other way round. Process-local, installed
/// once, and a host that never installs one announces nothing and pays nothing.
module SourceBound =

  /// Someone a source-bound note can be handed to: the session, the path, the blob.
  type Writer = string -> string -> string -> unit

  /// The one writer, installed by whoever owns the record it feeds.
  let private hook : Writer option ref = ref None

  /// Install the writer. The previous one is returned so a caller can restore it,
  /// and so a second install cannot silently displace a live one.
  let setHook (writer: Writer option) : Writer option =
    let previous = !hook
    hook.Value <- writer
    previous

  /// Announce that `sessionId` was bound the text of `fullPath`, whose git blob id
  /// is `blob`. Announces nothing until a writer is installed.
  let announce (sessionId: string) (fullPath: string) (blob: string) : unit =
    match !hook with
    | Some writer -> writer sessionId fullPath blob
    | None -> ()

  /// The git blob id of TEXT, computed the way `git hash-object` computes it: SHA-1
  /// over `"blob <byte-count>\0"` followed by the bytes themselves.
  ///
  /// `CohortGit.hashObject` reads a FILE, which is the wrong tool here — the text
  /// being BOUND into a session is an editor buffer, usually not yet saved, so
  /// hashing the disk would record a fact the session never took. Hashing the text
  /// is what makes the record say what the session holds.
  ///
  /// Bytes, not chars: git hashes bytes, and the two differ for anything non-ASCII.
  let gitBlobIdOfText (text: string) : string =
    let bytes = Text.Encoding.UTF8.GetBytes(text)
    use sha = SHA1.Create()
    // git hashes "blob <byte-length>" then a NUL, then the bytes. The separator MUST be
    // the NUL character 0uy — `\0` inside a printf format string is a literal backslash
    // and zero, which is a header no git has ever emitted and therefore yields a blob id
    // that matches nothing. Compared against `git hash-object` on this exact text:
    //   git:  1b099ca4263240dd6249e074dcecccae1517d19d
    let header = Text.Encoding.ASCII.GetBytes(sprintf "blob %d%c" bytes.Length (char 0))
    sha.ComputeHash(Array.append header bytes)
    |> Convert.ToHexString
    |> fun hex -> hex.ToLowerInvariant()

/// What a confirming build asks of the daemon besides the session's own rebuild.
type ConfirmationPorts =
  { /// Where this session's confirmation of this file runs: `Venue.decide` over the facts the daemon reads (what the
    /// worker holds, how the session starts, how much memory is left).
    ChooseVenue: SessionId -> string -> Async<Venue>
    /// A throwaway worker for this session's confirmation of this generation, built and Ready, or why not. Answers
    /// every ask, including one whose generation ends first.
    WantThrowaway: SessionId -> int64 -> Async<Result<ThrowawayWorker, string>>
    /// This generation's confirmation is over: its throwaway worker is retired. Idempotent.
    EndThrowaway: SessionId -> int64 -> unit }

module ConfirmationPorts =
  /// A daemon with no throwaway host: every confirmation swaps the session's worker, as before the host existed.
  let swapOnly : ConfirmationPorts =
    { ChooseVenue = fun _ _ -> async { return Venue.SwapInPlace SwapReason.NoThrowawayHost }
      WantThrowaway = fun _ _ -> async { return Error "this daemon has no throwaway worker host" }
      EndThrowaway = fun _ _ -> () }

/// Dependencies the effect handler needs — injected, not hard-coded.
/// This is the seam between pure Elm and impure infrastructure.
type EffectDeps = {
  /// Resolve which session to target
  ResolveSession: SessionId option -> Result<SessionOperations.SessionResolution, SageFsError>
  /// Get the proxy for a session
  GetProxy: SessionId -> SessionProxy option
  /// Get a streaming test execution proxy for a session.
  /// The proxy streams test results and IL coverage hits. A coverage reading names the test it
  /// was taken for: the worker takes it right after that test ran.
  GetStreamingTestProxy: SessionId -> (Features.LiveTesting.TestCase array -> int -> (Features.LiveTesting.TestRunResult -> unit) -> (Features.LiveTesting.TestId -> bool array -> unit) -> System.Threading.CancellationToken -> Async<HttpWorkerClient.StreamOutcome>) option
  /// Create a new session
  CreateSession: SessionProjectTarget list -> string -> WorkflowTypes.SessionWorkflow -> Async<Result<SessionInfo, SageFsError>>
  /// Ensure the working directory has warmup auto-open disabled.
  ConfigureWarmupAutoOpen: string -> Async<Result<OutputLine, string>>
  /// Stop a session
  StopSession: SessionId -> Async<Result<unit, SageFsError>>
  /// Restart a session: what to cover, and whether to rebuild. See
  /// `SageFs.RestartPlan` — this was a bare bool carrying both decisions.
  RestartSession: SessionId -> RestartPlan -> Async<Result<string, SageFsError>>
  /// List all sessions
  ListSessions: unit -> Async<SessionInfo list>
  /// Answers when the session is Ready, or with the reason it can no longer
  /// become Ready. Parked in the session manager, so it costs nothing while it waits.
  AwaitReady: SessionId -> Async<Result<unit, SageFsError>>
  /// How long a rebuild waits for AwaitReady before it fails the rebuild.
  ReadyDeadline: System.TimeSpan
  /// Fetch warmup context for a session (optional — None disables warmup dispatch)
  GetWarmupContext: (SessionId -> Async<SessionContext option>) option
  /// Test cycle cancellation for stale work
  TestCycleCancellation: Features.LiveTesting.TestCycleCancellation
  /// Register an OS file watcher for the given session's project directory
  RegisterFileWatcher: string -> string -> unit
  /// Dispose the OS file watcher for the given session's project directory
  DisposeFileWatcher: string -> string -> unit
  /// Ask the session's worker for its test discovery and its instrumentation maps AGAIN — the one
  /// post the editor/dashboard reset effects make once an in-worker reset resolves Ok, because the
  /// fresh FSI host was warmed from a fresh copy whose probe numbering differs from the maps and
  /// the discovery the daemon still holds. The daemon wires this to
  /// `SessionRefetch.postRefetchLiveTestingStateAfterReset`; the gate lives in the mailbox.
  RefetchLiveTestingState: SessionId -> Async<unit>
  /// What a confirming build asks of the daemon besides the session's own rebuild: where it runs, and the throwaway
  /// worker it runs in when the session holds something a swap would lose.
  Confirmation: ConfirmationPorts
}

/// Routes SageFsEffect to real infrastructure via injected deps.
/// Converts WorkerResponses back into SageFsMsg for the Elm loop.

/// Who reports a live-test run's completion once its stream has ended.
[<RequireQualifiedAccess>]
type RunHandoff =
  /// The run ended on its own — cleanly, with gaps, stalled, or failed — and
  /// reports its own completion.
  | ReportsCompletion
  /// The run was cancelled: the run that replaced it owns the session's run
  /// phase and reports completion, so this one must not end that phase early.
  | LeavesCompletionToSuccessor

module SageFsEffectHandler =

  let newReplyId () =
    Guid.NewGuid().ToString("N").[..7]

  /// Resolve a value that may not be ready yet, retrying with short backoff
  /// (50/100/200/400ms; ~750ms total over 4 retries). A worker's HTTP base-URL
  /// is registered a beat AFTER its session goes Ready, so a just-opened
  /// session's proxy can be None for the first few hundred ms. This is the same
  /// race `RunAffectedTests` already handles inline; `RequestInitialDiscovery`
  /// did not, so it silently dropped such sessions — no discovery, no baseline
  /// run, and the live-testing panel never reached "N✓" (the lt-* demos and the
  /// --integration-lt journey both hung on exactly this).
  let resolveWithBackoff (resolve: unit -> 'a option) : Async<'a option> =
    async {
      let mutable value = resolve ()
      let mutable retries = 0
      let mutable delay = 50
      while value.IsNone && retries < 4 do
        retries <- retries + 1
        do! Async.Sleep delay
        delay <- delay * 2
        value <- resolve ()
      return value
    }

  let evalResponseToMsg
    (sessionId: SessionId)
    (response: WorkerResponse) : SageFsMsg =
    match response with
    | WorkerResponse.EvalResult (_, Ok output, diags, _) ->
      let diagnostics =
        diags |> List.map (fun d -> {
          Message = d.Message
          Subcategory = "typecheck"
          Range = {
            StartLine = d.StartLine
            StartColumn = d.StartColumn
            EndLine = d.EndLine
            EndColumn = d.EndColumn
          }
          Severity = d.Severity
          ErrorNumber = d.ErrorNumber
        })
      SageFsMsg.Event (
        TuiEvent.EvalCompleted (SessionId.value sessionId, output, diagnostics))
    | WorkerResponse.EvalResult (_, Error err, _, _) ->
      SageFsMsg.Event (
        TuiEvent.EvalFailed (SessionId.value sessionId, SageFsError.describe err))
    | WorkerResponse.EvalCancelled _ ->
      SageFsMsg.Event (TuiEvent.EvalCancelled (SessionId.value sessionId))
    | other ->
      SageFsMsg.Event (
        TuiEvent.EvalFailed (
          SessionId.value sessionId, sprintf "Unexpected response: %A" other))

  let completionResponseToMsg
    (response: WorkerResponse) : SageFsMsg =
    match response with
    | WorkerResponse.CompletionResult (_, answer) ->
      let completionItems =
        answer
        |> Features.AutoCompletion.CompletionAnswer.itemsOrEmpty
        |> List.map (fun entry ->
          { Label = entry.DisplayText; Kind = Features.AutoCompletion.CompletionKind.label entry.Kind; Detail = None })
      SageFsMsg.Event (TuiEvent.CompletionReady completionItems)
    | _ ->
      SageFsMsg.Event (TuiEvent.CompletionReady [])

  let withSession
    (deps: EffectDeps)
    (dispatch: SageFsMsg -> unit)
    (sessionId: SessionId option)
    (action: SessionId -> SessionProxy -> Async<unit>) =
    async {
      match deps.ResolveSession sessionId with
      | Ok resolution ->
        let id = SessionOperations.sessionId resolution
        match deps.GetProxy id with
        | Some proxy -> do! action id proxy
        | None ->
          dispatch (SageFsMsg.Event (
            TuiEvent.EvalFailed (
              SessionId.value id, sprintf "No proxy for session %s" (SessionId.value id))))
      | Error err ->
        dispatch (SageFsMsg.Event (
          TuiEvent.EvalFailed ("", SageFsError.describe err)))
    }

  // ── Asking a worker that may be on its way ───────────────────────────────────────────────────────────
  // A type-check or an eval of an edited buffer goes through a `LiveCheckRelay`, which asks a worker only when the
  // session manager says one is Ready, waits for one (event driven, on AwaitReady) when none is, and believes an
  // answer only from the worker it asked. The relays belong to the `EffectDeps` they were made for.

  let private callRelays =
    System.Runtime.CompilerServices.ConditionalWeakTable<EffectDeps, LiveCheckRelay.Registry<LiveCheckRelay.CallKey, LiveCheckRelay.WorkerCall, WorkerResponse>>()

  /// The relay for one session's calls of one kind about one file.
  let private relayFor (deps: EffectDeps) (sid: SessionId) (kind: LiveCheckRelay.CallKind) (file: string) =
    let key : LiveCheckRelay.CallKey = { Session = SessionId.value sid; Kind = kind; File = file }
    let readView () =
      async {
        let! sessions = deps.ListSessions ()
        let session = sessions |> List.tryFind (fun s -> s.Id = sid)
        return LiveCheckRelay.viewOf session (Option.isSome (deps.GetProxy sid))
      }
    let ask (call: LiveCheckRelay.WorkerCall) (_workerPid: int) =
      async {
        match deps.GetProxy sid with
        | None -> return WorkerReply.Silent "the session has no worker transport"
        | Some proxy ->
          // The call runs inside the async so even a synchronous transport throw is caught here.
          let! outcome = async { return! proxy call.Message } |> Async.Catch
          match outcome with
          | Choice1Of2 response -> return WorkerReply.Replied response
          | Choice2Of2 ex -> return WorkerReply.Silent ex.Message
      }
    // The bound is the one a rebuild gives the same wait (`ReadyDeadline`): a replacement that is not Ready by then is
    // a failed rebuild, and a check that waited longer would be waiting for a worker the rebuild has given up on.
    let awaitReady =
      async {
        match! RebuildReadyWait.await (deps.AwaitReady sid) deps.ReadyDeadline CancellationToken.None with
        | RebuildReadyWait.Outcome.DeadlineReached -> return LiveCheckRelay.WaitEnded.DeadlineReached
        | RebuildReadyWait.Outcome.Ready
        | RebuildReadyWait.Outcome.Failed _
        | RebuildReadyWait.Outcome.Cancelled -> return LiveCheckRelay.WaitEnded.SessionAnswered
      }
    let say (text: string) =
      Utils.Log.info "[live] %s of %s in session %s: %s" (LiveCheckRelay.CallKind.describe kind) file (SessionId.value sid) text
    let ports : LiveCheckRelay.Ports<LiveCheckRelay.WorkerCall, WorkerResponse> =
      { ReadView = readView
        Ask = ask
        AwaitReady = awaitReady
        Deliver = (fun call outcome -> call.Deliver outcome)
        Superseded = (fun call -> call.Superseded ())
        Say = say }
    let registry = callRelays.GetValue(deps, fun _ -> LiveCheckRelay.Registry())
    registry.For(key, fun () -> LiveCheckRelay.Relay(LiveCheckRelay.CallKind.supersedes kind, ports))

  /// Resolve which session an effect is for, then act on its id. The call itself goes through a relay, which finds the
  /// proxy when there is a worker to ask.
  let private withResolvedSession
    (deps: EffectDeps)
    (dispatch: SageFsMsg -> unit)
    (sessionId: SessionId option)
    (action: SessionId -> Async<unit>) =
    async {
      match deps.ResolveSession sessionId with
      | Ok resolution -> do! action (SessionOperations.sessionId resolution)
      | Error err -> dispatch (SageFsMsg.Event (TuiEvent.EvalFailed ("", SageFsError.describe err)))
    }

  let sessionInfoToSnapshot (info: SessionInfo) : SessionSnapshot =
    { Id = info.Id
      Name = info.Name
      Projects = info.Projects
      Status =
        match info.Status with
        | SessionLifecycleStatus.Ready _ -> SessionDisplayStatus.Running
        | SessionLifecycleStatus.Starting _ -> SessionDisplayStatus.Starting
        | SessionLifecycleStatus.Evaluating _ -> SessionDisplayStatus.Running
        | SessionLifecycleStatus.Building _ -> SessionDisplayStatus.Running
        | SessionLifecycleStatus.Faulted(reason, _) -> SessionDisplayStatus.Faulted (FaultReason.describe reason)
        | SessionLifecycleStatus.HostCrashed(_, crash) -> SessionDisplayStatus.Faulted (HostCrash.describe crash)
        | SessionLifecycleStatus.Restarting _ -> SessionDisplayStatus.Restarting
        | SessionLifecycleStatus.Stopped -> SessionDisplayStatus.Stopped
      LastActivity = info.LastActivity
      EvalCount = 0
      UpSince = info.CreatedAt
      WorkingDirectory = info.WorkingDirectory }

  // ── Confirming an evaluated run against a real build ────────────────────────────────────────────────
  // The quiet window and the builds in flight are per session and private to this handler: nothing else
  // reads them. Both are cancelled by replacing or abandoning them, never left to run into a newer state.

  let private quietWindows = System.Collections.Concurrent.ConcurrentDictionary<string, CancellationTokenSource>()
  let private confirmationBuilds = System.Collections.Concurrent.ConcurrentDictionary<struct (string * int64), CancellationTokenSource>()
  /// Where each confirmation's throwaway worker answers, by session and generation, from the moment it is Ready until its
  /// confirmation ends. The run against the build reads it; the worker itself belongs to `ConfirmWorkerOwner`.
  let private confirmationThrowaways = System.Collections.Concurrent.ConcurrentDictionary<struct (string * int64), string>()

  let private confirmationEvent (dispatch: SageFsMsg -> unit) (sessionId: string) (event: Features.LiveTesting.ConfirmationEvent) =
    // The events that carry a verdict about the build are logged: a confirmation that never says anything
    // is the failure mode, and the log is where an operator looks for why.
    match event with
    | Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, outcome) ->
      Utils.Log.info "[confirm] session %s build %d answered: %A" sessionId generation outcome
    | Features.LiveTesting.ConfirmationEvent.DeadlineReached generation ->
      Utils.Log.warn "[confirm] session %s build %d reached its deadline" sessionId generation
    // The other two a build or a timer raises (the quiet window ending, the disk text not being the evaluated
    // text) decide whether a build starts at all, so a confirmation that never came leaves its reason here.
    | other -> Utils.Log.info "[confirm] session %s: %s" sessionId (Features.LiveTesting.ConfirmationEvent.describe other)
    dispatch (SageFsMsg.Event (TuiEvent.BuildConfirmation (sessionId, event)))

  /// (Re)start the session's quiet window: when it runs out without being restarted, the editing has gone quiet.
  let private startQuietWindow (dispatch: SageFsMsg -> unit) (sessionId: string) =
    let fresh = new CancellationTokenSource()
    quietWindows.AddOrUpdate(
      sessionId,
      fresh,
      fun _ older ->
        older.Cancel()
        older.Dispose()
        fresh)
    |> ignore
    Async.Start(
      async {
        do! Async.Sleep Timeouts.liveTestConfirmationQuiet
        confirmationEvent dispatch sessionId Features.LiveTesting.ConfirmationEvent.QuietElapsed
      },
      fresh.Token)

  /// Stop a build in flight, if it still is: its answer is no longer wanted. The confirmation's throwaway worker, if it
  /// has one, goes with it: every way a confirmation ends comes through here.
  let private abandonConfirmationBuild (deps: EffectDeps) (sessionId: string) (generation: int64) =
    confirmationThrowaways.TryRemove(struct (sessionId, generation)) |> ignore
    match SessionId.validate sessionId with
    | Ok sid -> deps.Confirmation.EndThrowaway sid generation
    | Error _ -> ()
    match confirmationBuilds.TryRemove(struct (sessionId, generation)) with
    | true, source ->
      Utils.Log.info "[confirm] session %s build %d is no longer watched (its answer, or a newer text, ended the wait)" sessionId generation
      source.Cancel()
      source.Dispose()
    | false, _ -> ()

  /// Build the project for real, through the same rebuild the session already has, and say how it went. The
  /// text must be on disk: a build cannot confirm what only the editor has, so when the file differs from the
  /// evaluated content the confirmation stops (the rows stay evaluated) and says nothing it cannot back.
  let private startConfirmationBuild
    (deps: EffectDeps)
    (dispatch: SageFsMsg -> unit)
    (sessionId: string)
    (generation: int64)
    (confirmation: Features.LiveTesting.Confirmation) =
    let source = new CancellationTokenSource()
    Utils.Log.info "[confirm] session %s build %d starting" sessionId generation
    confirmationBuilds.[struct (sessionId, generation)] <- source
    let token = source.Token
    let send = confirmationEvent dispatch sessionId
    // The whole confirmation (the build, then the run against it) has one deadline. An answer that came in
    // time makes this a no-op: the machine ignores a deadline for a generation that is no longer in flight.
    Async.Start(
      async {
        do! Async.Sleep Timeouts.liveTestConfirmationDeadline
        send (Features.LiveTesting.ConfirmationEvent.DeadlineReached generation)
        abandonConfirmationBuild deps sessionId generation
      },
      token)
    Async.Start(
      async {
        try
          let onDisk =
            match confirmation.File with
            | "" -> ValueNone
            | file ->
              try ValueSome (Features.LiveTesting.AnalysisIdentity.ofContent (System.IO.File.ReadAllText file))
              with _ -> ValueNone
          match onDisk with
          | ValueSome disk when disk <> confirmation.Content ->
            send (Features.LiveTesting.ConfirmationEvent.ContentEdited disk)
          | _ ->
            match SessionId.validate sessionId with
            | Error message -> send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild message))
            | Ok sid ->
              match! deps.Confirmation.ChooseVenue sid confirmation.File with
              | Venue.Refused refusal ->
                send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.NotAttempted (ConfirmRefusal.describe refusal)))
              | Venue.ThrowawayWorker keeps ->
                // The session's own worker is not touched: the build and the tests are in a worker of their own.
                Utils.Log.info "[confirm] session %s build %d runs in a throwaway worker; the session keeps %A" sessionId generation keeps
                match! deps.Confirmation.WantThrowaway sid generation with
                | Ok worker ->
                  confirmationThrowaways.[struct (sessionId, generation)] <- worker.BaseUrl
                  send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.BuiltInThrowaway))
                  // Abandoned while the worker came up: its worker was retired with the abandon, so there is nothing to keep.
                  match token.IsCancellationRequested with
                  | true -> confirmationThrowaways.TryRemove(struct (sessionId, generation)) |> ignore
                  | false -> ()
                | Error reason ->
                  send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild reason))
              | Venue.SwapInPlace _ ->
                // Nothing the session holds is lost by a swap, so the build replaces the worker and the tests run in it.
                match! deps.RestartSession sid (SageFs.RestartPlan.Rebuild SageFs.GranularRestart.RestartSubject.Worker) with
                | Error (SageFsError.HardResetRefused RestartRefusal.AlreadyInProgress) ->
                  // A refusal is not an outcome. Another rebuild is already building the same
                  // on-disk text; wait for it and confirm against what it made. Reporting
                  // DidNotBuild here writes a false failure onto an otherwise good verdict.
                  Utils.Log.info "[rebuild] confirmation swap for %s coalesced with the rebuild already in flight" sessionId
                  match! RebuildReadyWait.await (deps.AwaitReady sid) deps.ReadyDeadline token with
                  | RebuildReadyWait.Outcome.Ready ->
                    send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.Built))
                  | RebuildReadyWait.Outcome.Failed e ->
                    send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild (SageFsError.describe e)))
                  | RebuildReadyWait.Outcome.DeadlineReached ->
                    send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild "the rebuild already in flight did not reach Ready before the deadline"))
                  | RebuildReadyWait.Outcome.Cancelled ->
                    send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild "the confirmation was cancelled while waiting for the rebuild already in flight"))
                | Error err ->
                  send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild (SageFsError.describe err)))
                | Ok _ ->
                  match! RebuildReadyWait.await (deps.AwaitReady sid) deps.ReadyDeadline token with
                  | RebuildReadyWait.Outcome.Ready ->
                    match deps.GetStreamingTestProxy sid with
                    | Some _ -> send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.Built))
                    | None ->
                      send (
                        Features.LiveTesting.ConfirmationEvent.BuildFinished (
                          generation, Features.LiveTesting.BuildAnswer.DidNotBuild "the build finished but the session has no test proxy to run the tests against"))
                  | RebuildReadyWait.Outcome.Failed err ->
                    send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild (SageFsError.describe err)))
                  | RebuildReadyWait.Outcome.DeadlineReached ->
                    send (Features.LiveTesting.ConfirmationEvent.DeadlineReached generation)
                  | RebuildReadyWait.Outcome.Cancelled -> ()
        with
        | :? OperationCanceledException -> ()
        | ex -> send (Features.LiveTesting.ConfirmationEvent.BuildFinished (generation, Features.LiveTesting.BuildAnswer.DidNotBuild ex.Message))
      },
      token)

  /// The main effect handler — plug into ElmProgram.ExecuteEffect
  let rec execute
    (deps: EffectDeps)
    (dispatch: SageFsMsg -> unit)
    (effect: SageFsEffect) : Async<unit> =
    match effect with
    | SageFsEffect.Editor editorEffect ->
      match editorEffect with
      | EditorEffect.RequestEval code ->
        withSession deps dispatch None (fun sid proxy ->
          async {
            let replyId = newReplyId ()
            let! response =
              proxy (WorkerMessage.EvalCode (code, replyId))
            dispatch (evalResponseToMsg sid response)
          })

      | EditorEffect.RequestCompletion (text, cursor) ->
        withSession deps dispatch None (fun _ proxy ->
          async {
            let replyId = newReplyId ()
            let! response =
              proxy (
                WorkerMessage.GetCompletions (text, cursor, Features.AutoCompletion.CompletionLimit.UpTo Features.AutoCompletion.EditorCandidates, replyId))
            dispatch (completionResponseToMsg response)
          })

      | EditorEffect.RequestHistory _ ->
        async { () }

      | EditorEffect.RequestSessionList ->
        async {
          let! sessions = deps.ListSessions ()
          let snaps = sessions |> List.map sessionInfoToSnapshot
          dispatch (SageFsMsg.Event (TuiEvent.SessionsRefreshed snaps))
          // Fetch warmup context for the active Ready session
          match deps.GetWarmupContext with
          | Some getCtx ->
            let readySession =
              sessions |> List.tryFind (fun s -> match s.Status with SessionLifecycleStatus.Ready _ -> true | _ -> false)
            match readySession with
            | Some info ->
              let! ctx = getCtx info.Id
              match ctx with
              | Some sessionCtx ->
                dispatch (SageFsMsg.Event (TuiEvent.WarmupContextUpdated sessionCtx))
              | None -> ()
            | None -> ()
          | None -> ()
        }

      | EditorEffect.RequestSessionSwitch sessionId ->
        async {
          dispatch (SageFsMsg.Event (
            TuiEvent.SessionSwitched (None, sessionId)))
        }

      | EditorEffect.RequestSessionCreate projects ->
        async {
          let workingDir =
            match projects with
            | [dir] when System.IO.Directory.Exists(dir) -> dir
            | _ -> "."
          let targetResult =
            match projects with
            | [dir] when System.IO.Directory.Exists(dir) -> Ok [ SessionProjectTarget.Bare ]
            | other -> SessionProjectTarget.tryCreateMany other
          match targetResult with
          | Error reason ->
            dispatch (SageFsMsg.Event (
              TuiEvent.EvalFailed ("", sprintf "Create failed: %s" reason)))
          | Ok targets ->
            let! result = deps.CreateSession targets workingDir WorkflowTypes.SessionWorkflow.Interactive
            match result with
            | Ok info ->
              dispatch (SageFsMsg.Event (
                TuiEvent.SessionCreated (sessionInfoToSnapshot info)))
              dispatch (SageFsMsg.Event (
                TuiEvent.SessionSwitched (None, SessionId.value info.Id)))
            | Error err ->
              dispatch (SageFsMsg.Event (
                TuiEvent.EvalFailed (
                  "", sprintf "Create failed: %s" (SageFsError.describe err))))
        }

      | EditorEffect.RequestConfigureWarmupAutoOpen workingDir ->
        async {
          let! result = deps.ConfigureWarmupAutoOpen workingDir
          match result with
          | Ok line ->
            dispatch (SageFsMsg.Event (TuiEvent.OutputEmitted line))
          | Error err ->
            dispatch (SageFsMsg.Event (TuiEvent.EvalFailed ("", err)))
        }

      | EditorEffect.RequestSessionStop sessionIdStr ->
        async {
          match SessionId.validate sessionIdStr with
          | Error _ -> ()
          | Ok sessionId ->
            let! result = deps.StopSession sessionId
            match result with
            | Ok () ->
              dispatch (SageFsMsg.Event (
                TuiEvent.SessionStopped sessionIdStr))
            | Error err ->
              dispatch (SageFsMsg.Event (
                TuiEvent.EvalFailed (
                  sessionIdStr,
                  sprintf "Stop failed: %s" (SageFsError.describe err))))
        }

      | EditorEffect.RequestReset ->
        withSession deps dispatch None (fun sid proxy ->
          async {
            let replyId = newReplyId ()
            let! resp = proxy (WorkerMessage.ResetSession replyId)
            match resp with
            | WorkerResponse.ResetResult (_, Ok ()) ->
              // Resolved Ok, so the one post every in-worker reset owes: the fresh FSI host was
              // warmed from a fresh copy, and the daemon re-fetches this session's discovery and maps.
              do! deps.RefetchLiveTestingState sid
            | _ -> ()
            dispatch (SageFsMsg.Event (
              TuiEvent.SessionStatusChanged (SessionId.value sid, SessionDisplayStatus.Starting)))
          })

      | EditorEffect.RequestHardReset ->
        withSession deps dispatch None (fun sid proxy ->
          async {
            let replyId = newReplyId ()
            let! resp = proxy (WorkerMessage.HardResetSession (false, replyId))
            match resp with
            | WorkerResponse.HardResetResult (_, Ok _) ->
              // Resolved Ok, so the one post every in-worker reset owes: the fresh FSI host
              // re-instrumented a fresh copy, and the daemon re-fetches discovery and maps.
              do! deps.RefetchLiveTestingState sid
            | _ -> ()
            dispatch (SageFsMsg.Event (
              TuiEvent.SessionStatusChanged (SessionId.value sid, SessionDisplayStatus.Restarting)))
          })

      | EditorEffect.RequestSmartReset ->
        withSession deps dispatch None (fun sid proxy ->
          async {
            let soft () = task {
              let replyId = newReplyId ()
              let! resp = proxy (WorkerMessage.ResetSession replyId) |> Async.StartAsTask
              match resp with
              | WorkerResponse.ResetResult (_, Ok ()) -> return Ok ()
              | WorkerResponse.ResetResult (_, Error e) -> return Error (SageFsError.describe e)
              | _ -> return Error "unexpected response"
            }
            let hard () = task {
              let replyId = newReplyId ()
              let! resp = proxy (WorkerMessage.HardResetSession (false, replyId)) |> Async.StartAsTask
              match resp with
              | WorkerResponse.HardResetResult (_, Ok msg) -> return Ok msg
              | WorkerResponse.HardResetResult (_, Error e) -> return Error (SageFsError.describe e)
              | _ -> return Error "unexpected response"
            }
            let! outcome = SmartReset.execute soft hard |> Async.AwaitTask
            match outcome with
            | SmartReset.Outcome.SoftResetSucceeded
            | SmartReset.Outcome.EscalatedToHardReset _ ->
              // Whichever reset resolved Ok, the one post every in-worker reset owes: the fresh
              // FSI host runs a fresh copy, and the daemon re-fetches discovery and maps.
              do! deps.RefetchLiveTestingState sid
            | SmartReset.Outcome.AllResetsFailed _ -> ()
            let status =
              match outcome with
              | SmartReset.Outcome.SoftResetSucceeded ->
                SessionDisplayStatus.Starting
              | SmartReset.Outcome.EscalatedToHardReset _ ->
                SessionDisplayStatus.Restarting
              | SmartReset.Outcome.AllResetsFailed _ ->
                SessionDisplayStatus.Faulted "all resets failed"
            dispatch (SageFsMsg.Event (
              TuiEvent.SessionStatusChanged (SessionId.value sid, status)))
          })

    | SageFsEffect.TestCycle testCycleEffect ->
      async {
        match testCycleEffect with
        | Features.LiveTesting.TestCycleEffect.RequestInitialDiscovery ->
          let! sessions = deps.ListSessions ()
          // Resolve each session's proxy with backoff: a session opened moments
          // before live testing is enabled has no registered worker URL yet, and
          // a one-shot lookup here used to drop it — killing discovery and the
          // baseline run (see resolveWithBackoff). Retry so discovery still fires.
          let! discoveryTargets =
            sessions
            |> List.map (fun session ->
              async {
                match! resolveWithBackoff (fun () -> deps.GetProxy session.Id) with
                | Some proxy -> return Some (session.Id, proxy)
                | None ->
                  Utils.Log.warn "[SageFsApp] Initial test discovery: no worker proxy for %s after retries" (SessionId.value session.Id)
                  return None
              })
            |> Async.Sequential
          let discoveryTargets = discoveryTargets |> Array.choose id
          for sid, proxy in discoveryTargets do
            let replyId = newReplyId ()
            let! report =
              async {
                try
                  let! resp = proxy (WorkerMessage.GetTestDiscovery replyId)
                  return TestDiscoveryReport.ofResponse resp
                with ex ->
                  return TestDiscoveryReport.DiscoveryFailed ex.Message
              }
            match report with
            | TestDiscoveryReport.Discovered (tests, providers) ->
              match List.isEmpty providers with
              | true -> ()
              | false -> dispatch (SageFsMsg.Event (TuiEvent.ProvidersDetected providers))
              dispatch (SageFsMsg.Event (TuiEvent.TestsDiscovered (SessionId.value sid, tests)))
            | TestDiscoveryReport.DiscoveryFailed reason ->
              Utils.Log.warn "[SageFsApp] Initial test discovery failed for %s: %s" (SessionId.value sid) reason
              dispatch (SageFsMsg.Event (TuiEvent.TestDiscoveryFailed (SessionId.value sid, reason)))
        | Features.LiveTesting.TestCycleEffect.ParseTreeSitter (content, filePath) ->
          let span = Instrumentation.startSpan Instrumentation.testCycleSource "test_cycle.treesitter.parse" ["file", box filePath]
          let (locations, elapsed) =
            Features.LiveTesting.LiveTestingInstrumentation.traced
              "SageFs.LiveTesting.TreeSitterParse"
              ["file", box filePath]
              (fun () ->
                let sw = System.Diagnostics.Stopwatch.StartNew()
                let locs = Features.LiveTesting.TestTreeSitter.discover filePath content
                sw.Stop()
                (locs, sw.Elapsed))
          Instrumentation.treeSitterParseMs.Record(elapsed.TotalMilliseconds)
          Features.LiveTesting.LiveTestingInstrumentation.treeSitterHistogram.Record(elapsed.TotalMilliseconds)
          Instrumentation.succeedSpan span
          let cases = Features.LiveTesting.ExpectoCases.discover filePath content
          dispatch (SageFsMsg.Event (TuiEvent.TestLocationsDetected ("", locations, cases)))
          let timing : Features.LiveTesting.TestCycleTiming = {
            Depth = Features.LiveTesting.TestCycleDepth.TreeSitterOnly elapsed
            TotalTests = 0; AffectedTests = 0
            Trigger = Features.LiveTesting.RunTrigger.Keystroke
            Timestamp = System.DateTimeOffset.UtcNow
          }
          dispatch (SageFsMsg.Event (TuiEvent.TestCycleTimingRecorded timing))
        | Features.LiveTesting.TestCycleEffect.RequestFcsTypeCheck req ->
          let span = Instrumentation.startSpan Instrumentation.testCycleSource "test_cycle.fcs.typecheck" ["file", box req.FilePath]
          let fcsStopwatch = System.Diagnostics.Stopwatch.StartNew()
          let targetSid =
            req.SessionId
            |> Option.bind (fun s ->
              match SessionId.validate s with Ok sid -> Some sid | Error _ -> None)
          do! withResolvedSession deps dispatch targetSid (fun sid ->
            async {
              let code =
                match req.Content with
                | Some buffered -> buffered
                | None ->
                    try System.IO.File.ReadAllText(req.FilePath)
                    with ex ->
                      Utils.Log.warn "[SageFsApp] File read failed: %s" ex.Message
                      ""
              match code <> "" with
              | true ->
                let effectiveAnalysisIdentity =
                  req.AnalysisIdentity
                  |> Option.defaultWith (fun () ->
                    Features.LiveTesting.AnalysisIdentity.ofContent code)
                let replyId = newReplyId ()
                // The effect ends when the request does: answered, unanswered or replaced by a newer text.
                let ended = System.Threading.Tasks.TaskCompletionSource(System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously)
                // How the check ended. A check that no worker answered is a cancelled check, never a failed one: a
                // worker that was not there says nothing about the user's code, and only the worker that was asked
                // and is still Ready can vouch for an answer (see LiveCheckPump).
                let deliver (outcome: PumpOutcome<WorkerResponse>) =
                  fcsStopwatch.Stop()
                  let result =
                    match outcome with
                    | PumpOutcome.Unanswered why ->
                      Utils.Log.warn "[SageFsApp] Type-check of %s was not answered: %s" req.FilePath (UnansweredWhy.describe why)
                      Features.LiveTesting.FcsTypeCheckResult.Cancelled req.FilePath
                    | PumpOutcome.Answered (WorkerResponse.TypeCheckWithSymbolsResult(_rid, diags, symRefs)) ->
                      Instrumentation.fcsTypecheckMs.Record(fcsStopwatch.Elapsed.TotalMilliseconds)
                      Features.LiveTesting.LiveTestingInstrumentation.fcsHistogram.Record(fcsStopwatch.Elapsed.TotalMilliseconds)
                      let hasErrors =
                        diags |> List.exists (fun d -> d.Severity = DiagnosticSeverity.Blocking)
                      match hasErrors with
                      | true ->
                        let errors =
                          diags
                          |> List.filter (fun d -> d.Severity = Features.Diagnostics.DiagnosticSeverity.Blocking)
                          |> List.map (fun d -> d.Message)
                        Features.LiveTesting.FcsTypeCheckResult.Failed(req.FilePath, errors)
                      | false ->
                        let refs = symRefs |> List.map WorkerProtocol.WorkerSymbolRef.toDomain
                        Features.LiveTesting.FcsTypeCheckResult.Success(req.FilePath, refs)
                    | PumpOutcome.Answered _ ->
                      Features.LiveTesting.FcsTypeCheckResult.Cancelled req.FilePath
                  // A check that blocks runs, or that never answered, is the whole reason a save can go unjudged, so
                  // each says so here with the compiler's own first words.
                  match result with
                  | Features.LiveTesting.FcsTypeCheckResult.Failed (file, errors) ->
                    Utils.Log.info "[live] type-check of %s found %d blocking error(s): %s" file errors.Length (errors |> List.truncate 2 |> String.concat " | ")
                  | Features.LiveTesting.FcsTypeCheckResult.Cancelled file ->
                    Utils.Log.info "[live] type-check of %s did not answer, so nothing was decided for this edit" file
                  | Features.LiveTesting.FcsTypeCheckResult.Success _ -> ()
                  dispatch (SageFsMsg.FcsTypeCheckCompleted (req.SessionId, Some effectiveAnalysisIdentity, result))
                  let timing : Features.LiveTesting.TestCycleTiming = {
                    Depth = Features.LiveTesting.TestCycleDepth.ThroughFcs(req.TreeSitterElapsed, fcsStopwatch.Elapsed)
                    TotalTests = 0; AffectedTests = 0
                    Trigger = Features.LiveTesting.RunTrigger.Keystroke
                    Timestamp = System.DateTimeOffset.UtcNow
                  }
                  dispatch (SageFsMsg.Event (TuiEvent.TestCycleTimingRecorded timing))
                  Instrumentation.succeedSpan span
                let delivered (outcome: PumpOutcome<WorkerResponse>) =
                  try deliver outcome
                  finally ended.TrySetResult() |> ignore
                let relay = relayFor deps sid LiveCheckRelay.CallKind.Check req.FilePath
                // A check of text that was typed over is never reported, so its span ends here.
                let superseded () =
                  Utils.Log.info "[live] type-check of %s was replaced by a newer text before it was answered" req.FilePath
                  Instrumentation.succeedSpan span
                  ended.TrySetResult() |> ignore
                do! relay.Submit
                      { Message = WorkerMessage.TypeCheckWithSymbols(code, req.FilePath, replyId)
                        Deliver = delivered
                        Superseded = superseded }
                do! ended.Task |> Async.AwaitTask
              | false -> ()
            })
        | Features.LiveTesting.TestCycleEffect.EvalBufferThenRunAffected req ->
          // Brief 4 keystone: identity-preserving eval of the edited buffer,
          // then run exactly the tests already selected as affected — never
          // the compiled DLL, never the whole suite (see
          // live-testing-asyoutype-plan.md §2, Invariants 1/2/6).
          let targetSid =
            req.Run.SessionId
            |> Option.bind (fun s -> match SessionId.validate s with Ok sid -> Some sid | Error _ -> None)
          do! withResolvedSession deps dispatch targetSid (fun sid ->
            async {
              let replyId = newReplyId ()
              // The effect ends when the request does.
              let ended = System.Threading.Tasks.TaskCompletionSource(System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously)
              // How the eval ended. Every eval is owed its run, so a worker that was replaced under the call is asked
              // again (see LiveCheckPump) and only a worker that never came ends one unanswered.
              let deliver (outcome: PumpOutcome<WorkerResponse>) =
                match outcome with
                | PumpOutcome.Unanswered why ->
                  // No worker answered: surface it, but LiveTesting state
                  // (discovery + results) is untouched — fail-closed.
                  Utils.Log.warn "[SageFsApp] EvalLiveTestFile was not answered for %s: %s" req.FilePath (UnansweredWhy.describe why)
                  dispatch (SageFsMsg.Event (
                    TuiEvent.EvalFailed (
                      SessionId.value sid,
                      sprintf "Live-test eval could not reach the worker: %s" (UnansweredWhy.describe why))))
                | PumpOutcome.Answered (WorkerResponse.EvalLiveTestFileResult (_, Error err)) ->
                  // Buffer doesn't compile / eval failed. Fail-closed (Invariant
                  // 4): do NOT dispatch a discovery merge or a run — the prior
                  // dynamic discovery + last-good results stay exactly as they
                  // were. Only the error is surfaced. (Brief 5 owns a dedicated
                  // stale/rollback DU; this is the honest interim signal.)
                  Utils.Log.warn "[SageFsApp] EvalLiveTestFile failed for %s: %s" req.FilePath (SageFsError.describe err)
                  dispatch (SageFsMsg.Event (
                    TuiEvent.EvalFailed (SessionId.value sid, SageFsError.describe err)))
                | PumpOutcome.Answered (WorkerResponse.EvalLiveTestFileResult (_, Ok (tests, providers))) ->
                  // This file is now BOUND in this session, so the record of what the session
                  // holds has to name exactly that text. The blob is of `req.Content` — the text
                  // that was just submitted — not of the file on disk, which an unsaved buffer
                  // does not match. Announced on the SUCCESS arm only: a failed eval leaves the
                  // session holding what it held, and recording text it never took is how a
                  // record starts lying.
                  SourceBound.announce (SessionId.value sid) req.FilePath (SourceBound.gitBlobIdOfText req.Content)
                  match List.isEmpty providers with
                  | true -> ()
                  | false -> dispatch (SageFsMsg.Event (TuiEvent.ProvidersDetected providers))
                  // Merge the live (compiled ∪ dynamic) discovery WITHOUT
                  // auto-running every discovered test (see
                  // TuiEvent.LiveDiscoveryMerged), then run exactly the
                  // coverage/graph-selected tests `req.Run` already carries —
                  // re-resolved against the fresh merge so a re-run reflects
                  // the just-eval'd metadata rather than the pre-eval snapshot.
                  dispatch (SageFsMsg.Event (TuiEvent.LiveDiscoveryMerged (SessionId.value sid, tests)))
                  let runIds = req.Run.Tests |> Array.map (fun tc -> tc.Id) |> Set.ofArray
                  let freshTests = tests |> Array.filter (fun tc -> Set.contains tc.Id runIds)
                  let toRun = match Array.isEmpty freshTests with true -> req.Run.Tests | false -> freshTests
                  match Array.isEmpty toRun with
                  | true -> ()
                  | false ->
                    // The run that follows ran against EVALUATED code: its results are marked so, and a real
                    // build confirms them once the editing has gone quiet.
                    dispatch (SageFsMsg.Event (
                      TuiEvent.EvaluatedRunBegan (
                        SessionId.value sid,
                        Features.LiveTesting.AnalysisIdentity.ofContent req.Content,
                        toRun |> Array.map (fun tc -> tc.Id))))
                    dispatch (SageFsMsg.Event (
                      TuiEvent.RunTestsRequested (Some (SessionId.value sid), toRun, None)))
                | PumpOutcome.Answered _ -> ()
              Utils.Log.info "[live] evaluating %s for %d test(s), asked by %A" req.FilePath req.Run.Tests.Length req.Run.Trigger
              let relay = relayFor deps sid LiveCheckRelay.CallKind.Eval req.FilePath
              let delivered (outcome: PumpOutcome<WorkerResponse>) =
                try deliver outcome
                finally ended.TrySetResult() |> ignore
              do! relay.Submit
                    { Message = WorkerMessage.EvalLiveTestFile(req.FilePath, req.Content, replyId)
                      Deliver = delivered
                      Superseded = (fun () -> ended.TrySetResult() |> ignore) }
              do! ended.Task |> Async.AwaitTask
            })
        | Features.LiveTesting.TestCycleEffect.CancelRebuild (targetSession, generation) ->
          match deps.TestCycleCancellation.Rebuild.cancel(targetSession, generation) with
          | true ->
              Utils.Log.info "[rebuild] CancelRebuild cancelled generation %d for %A" generation targetSession
          | false ->
              Utils.Log.info "[rebuild] CancelRebuild ignored for stale generation %d for %A" generation targetSession
        | Features.LiveTesting.TestCycleEffect.RequestRebuild (generation, req) ->
          let targetSession = req.SessionId
          let ct = deps.TestCycleCancellation.Rebuild.start(targetSession, generation)
          Async.Start((async {
            let rebuildStopwatch = System.Diagnostics.Stopwatch.StartNew()
            try
              try
                ct.ThrowIfCancellationRequested()
                let targetSid =
                  targetSession
                  |> Option.bind (fun s ->
                    match SessionId.validate s with Ok sid -> Some sid | Error _ -> None)
                match deps.ResolveSession targetSid with
                | Error err ->
                  match ct.IsCancellationRequested with
                  | true ->
                    rebuildStopwatch.Stop()
                    Utils.Log.info "[rebuild] RequestRebuild cancelled before resolve completed for %A" targetSession
                  | false ->
                    rebuildStopwatch.Stop()
                    dispatch (SageFsMsg.RebuildCompleted (targetSession, generation, Error (SageFsError.describe err)))
                | Ok resolution ->
                  ct.ThrowIfCancellationRequested()
                  let sid = SessionOperations.sessionId resolution
                  let sidStr = SessionId.value sid
                  let restartStopwatch = System.Diagnostics.Stopwatch.StartNew()
                  match! deps.RestartSession sid (SageFs.RestartPlan.Rebuild SageFs.GranularRestart.RestartSubject.Worker) with
                  | Error (SageFsError.HardResetRefused RestartRefusal.AlreadyInProgress) ->
                    // A refusal is not an outcome: another rebuild is already building the
                    // same on-disk text and owns the RebuildCompleted for this generation.
                    // Dispatching an Error here overwrites a running rebuild's good result
                    // with a false failure. Coalesce and leave the outcome to that rebuild.
                    restartStopwatch.Stop()
                    rebuildStopwatch.Stop()
                    Utils.Log.info "[rebuild] RequestRebuild for %s coalesced with the rebuild already in flight" sidStr
                  | Error err ->
                    match ct.IsCancellationRequested with
                    | true ->
                      restartStopwatch.Stop()
                      rebuildStopwatch.Stop()
                      Utils.Log.info "[rebuild] RequestRebuild cancelled after restart attempt for %s" sidStr
                    | false ->
                      restartStopwatch.Stop()
                      rebuildStopwatch.Stop()
                      Instrumentation.liveTestingRebuildRestartMs.Record(restartStopwatch.Elapsed.TotalMilliseconds)
                      Instrumentation.liveTestingRebuildPipelineMs.Record(rebuildStopwatch.Elapsed.TotalMilliseconds)
                      let msg = SageFsError.describe err
                      Utils.Log.warn "[rebuild] RestartSession(rebuild=true) failed for %s: %s" sidStr msg
                      dispatch (SageFsMsg.RebuildCompleted (targetSession, generation, Error msg))
                  | Ok msg ->
                    ct.ThrowIfCancellationRequested()
                    restartStopwatch.Stop()
                    Instrumentation.liveTestingRebuildRestartMs.Record(restartStopwatch.Elapsed.TotalMilliseconds)
                    Utils.Log.info
                      "[rebuild] RestartSession(rebuild=true) started for %s in %.1fms: %s"
                      sidStr
                      restartStopwatch.Elapsed.TotalMilliseconds
                      msg
                    let waitTimeoutMs = int deps.ReadyDeadline.TotalMilliseconds
                    let waitStopwatch = System.Diagnostics.Stopwatch.StartNew()
                    // One await on the session manager, bounded by the deadline and
                    // abandoned on cancel. A session is Ready only after its worker URL
                    // is installed, so Ready is also when the proxy exists (RebuildReadyWait).
                    let! outcome = RebuildReadyWait.await (deps.AwaitReady sid) deps.ReadyDeadline ct
                    ct.ThrowIfCancellationRequested()
                    waitStopwatch.Stop()
                    rebuildStopwatch.Stop()
                    Instrumentation.liveTestingRebuildPipelineMs.Record(rebuildStopwatch.Elapsed.TotalMilliseconds)
                    let failRebuild (err: string) =
                      Utils.Log.warn "[rebuild] %s" err
                      dispatch (SageFsMsg.RebuildCompleted (targetSession, generation, Error err))
                    match outcome with
                    | RebuildReadyWait.Outcome.Ready ->
                      let readyMs = waitStopwatch.Elapsed.TotalMilliseconds
                      Instrumentation.liveTestingRebuildReadyWaitMs.Record(readyMs)
                      Utils.Log.info "[rebuild] Session %s reached Ready %.1fms after rebuild restart" sidStr readyMs
                      match deps.GetStreamingTestProxy sid with
                      | Some _ ->
                        Instrumentation.liveTestingRebuildProxyWaitMs.Record(readyMs)
                        Utils.Log.info "[rebuild] Session %s streaming proxy available %.1fms after rebuild restart" sidStr readyMs
                        Utils.Log.info
                          "[rebuild] Session %s ready with streaming proxy after rebuild (restart=%.1fms ready=%.1fms proxy=%.1fms total=%.1fms)"
                          sidStr
                          restartStopwatch.Elapsed.TotalMilliseconds
                          readyMs
                          readyMs
                          rebuildStopwatch.Elapsed.TotalMilliseconds
                        dispatch (SageFsMsg.RebuildCompleted (targetSession, generation, Ok ()))
                      | None ->
                        failRebuild
                          (sprintf
                            "Rebuild succeeded and session %s is Ready, but no streaming proxy is registered for it (restart=%.1fms, ready=%.1fms, proxy=missing, total=%.1fms)."
                            sidStr
                            restartStopwatch.Elapsed.TotalMilliseconds
                            readyMs
                            rebuildStopwatch.Elapsed.TotalMilliseconds)
                    | RebuildReadyWait.Outcome.Failed err ->
                      failRebuild
                        (sprintf
                          "Rebuild succeeded but session %s did not become ready for test execution: %s (restart=%.1fms, total=%.1fms)."
                          sidStr
                          (SageFsError.describe err)
                          restartStopwatch.Elapsed.TotalMilliseconds
                          rebuildStopwatch.Elapsed.TotalMilliseconds)
                    | RebuildReadyWait.Outcome.DeadlineReached ->
                      // One look, for the message only. It decides nothing.
                      let! sessions = deps.ListSessions()
                      ct.ThrowIfCancellationRequested()
                      let statusText =
                        sessions
                        |> List.tryFind (fun si -> si.Id = sid)
                        |> Option.map (fun si -> string si.Status)
                        |> Option.defaultValue "missing"
                      let proxyText =
                        match deps.GetStreamingTestProxy sid with
                        | Some _ -> "registered"
                        | None -> "not-observed"
                      failRebuild
                        (sprintf
                          "Rebuild succeeded but session %s never became ready for test execution within %dms (status=%s, restart=%.1fms, ready=not-observed, proxy=%s, total=%.1fms)."
                          sidStr
                          waitTimeoutMs
                          statusText
                          restartStopwatch.Elapsed.TotalMilliseconds
                          proxyText
                          rebuildStopwatch.Elapsed.TotalMilliseconds)
                    | RebuildReadyWait.Outcome.Cancelled ->
                      // Only a cancelled token produces this, and it threw above.
                      Utils.Log.info "[rebuild] RequestRebuild cancelled for %A" targetSession
              with
              | :? OperationCanceledException ->
                rebuildStopwatch.Stop()
                Utils.Log.info "[rebuild] RequestRebuild cancelled for %A" targetSession
              | ex ->
                rebuildStopwatch.Stop()
                Instrumentation.liveTestingRebuildPipelineMs.Record(rebuildStopwatch.Elapsed.TotalMilliseconds)
                Utils.Log.error "[rebuild] Exception: %s" ex.Message
                dispatch (SageFsMsg.RebuildCompleted (targetSession, generation, Error ex.Message))
            finally
              deps.TestCycleCancellation.Rebuild.complete(targetSession, generation)
            }), ct)
        | Features.LiveTesting.TestCycleEffect.RegisterFileWatcher (_sessionId, directory) ->
          deps.RegisterFileWatcher _sessionId directory
        | Features.LiveTesting.TestCycleEffect.DisposeFileWatcher (_sessionId, directory) ->
          deps.DisposeFileWatcher _sessionId directory
        | Features.LiveTesting.TestCycleEffect.RunAffectedTests req
        | Features.LiveTesting.TestCycleEffect.RunRequestedTests (req, _) ->
          let tests = req.Tests
          let trigger = req.Trigger
          let tsElapsed = req.TreeSitterElapsed
          let fcsElapsed = req.FcsElapsed
          let targetSession = req.SessionId
          let instrumentationMaps = req.InstrumentationMaps
          match Array.isEmpty tests with
          | true -> ()
          | false ->
            let testIds = tests |> Array.map (fun tc -> tc.Id)
            // A requested run starts WITH the generation allocated when it was
            // requested; anything else bumps a new one as it starts.
            let startMessage =
              match testCycleEffect, targetSession with
              | Features.LiveTesting.TestCycleEffect.RunRequestedTests (_, generation), Some sid ->
                TuiEvent.TestRunStartedAt (testIds, sid, generation)
              | _ -> TuiEvent.TestRunStarted (testIds, targetSession)
            dispatch (SageFsMsg.Event startMessage)
            let ct = deps.TestCycleCancellation.TestRun.next()
            let hasInstrMaps = not (Array.isEmpty instrumentationMaps)
            let testCycleSpan = Instrumentation.startSpan Instrumentation.testCycleSource "test_cycle.test.execution" ["test.count", box tests.Length; "trigger", box (sprintf "%A" trigger); "coverage.has_maps", box hasInstrMaps; "coverage.probe_count", box (instrumentationMaps |> Array.sumBy (fun m -> m.TotalProbes))]
            Async.Start(async {
              Instrumentation.testExecutionActiveCount.Add(1L)
              use activity =
                Features.LiveTesting.LiveTestingInstrumentation.activitySource.StartActivity(
                  "SageFs.LiveTesting.TestExecution")
              let sw = System.Diagnostics.Stopwatch.StartNew()
              let receivedIds = System.Collections.Generic.HashSet<Features.LiveTesting.TestId>()
              let mutable handoff = RunHandoff.ReportsCompletion
              try
                let targetSid = targetSession |> Option.bind (fun s -> match SessionId.validate s with Ok sid -> Some sid | Error _ -> None)
                match deps.ResolveSession targetSid with
                | Ok resolution ->
                  let sid = SessionOperations.sessionId resolution
                  // Bounded by a DEADLINE, not an attempt count: four fixed
                  // attempts (750ms) stranded every run under load. See
                  // WorkerProxyWait.fs.
                  let mutable proxy = deps.GetStreamingTestProxy sid
                  let mutable delays = WorkerProxyWait.delaysByDefault
                  while proxy.IsNone && not (List.isEmpty delays) do
                    let delay = List.head delays
                    delays <- List.tail delays
                    do! Async.Sleep delay
                    proxy <- deps.GetStreamingTestProxy sid
                  match proxy with
                  | Some streamProxy ->
                    use resultFlusher =
                      new BatchFlusher<Features.LiveTesting.TestRunResult>(25, 200, fun batch ->
                        Instrumentation.testResultBatchSize.Record(int64 batch.Length)
                        dispatch (SageFsMsg.Event (TuiEvent.TestResultsBatch (targetSession, batch)))
                      )
                    let onResult (result: Features.LiveTesting.TestRunResult) =
                      receivedIds.Add(result.TestId) |> ignore
                      resultFlusher.Add(result)
                    // Each reading belongs to the one test the worker took it for, and is recorded against that
                    // test alone. The line-coverage view gets the union of the run once, when the run ends: one
                    // reading per test would replace it with the last test's alone.
                    let mergedMap = Features.LiveTesting.InstrumentationMap.merge instrumentationMaps
                    let unionOfRun = Array.zeroCreate<bool> mergedMap.TotalProbes
                    let onCoverage (reportedFor: Features.LiveTesting.TestId) (hits: bool array) =
                      match mergedMap.TotalProbes > 0 && hits.Length = mergedMap.TotalProbes with
                      | true ->
                        for probe in 0 .. hits.Length - 1 do
                          match hits.[probe] with
                          | true -> unionOfRun.[probe] <- true
                          | false -> ()
                        let bitmap = Features.LiveTesting.CoverageBitmap.ofBoolArray hits
                        dispatch (SageFsMsg.Event (TuiEvent.CoverageBitmapCollected (targetSession, [| reportedFor |], bitmap)))
                      | false -> ()
                    let parallelism = max 4 (Environment.ProcessorCount / 2)
                    let! outcome = streamProxy tests parallelism onResult onCoverage ct // ct explicit, not ambient — see HttpWorkerClient.fs's safeAwait
                    // A run that recorded nothing (its tests ran against evaluated code, which the host's coverage
                    // read skips) leaves the last line-coverage view alone instead of blanking it.
                    match Array.contains true unionOfRun with
                    | true ->
                      dispatch (SageFsMsg.Event (TuiEvent.CoverageUpdated (Features.LiveTesting.InstrumentationMap.toCoverageState unionOfRun mergedMap)))
                      match activity <> null with
                      | true ->
                        activity.SetTag("coverage.total_probes", unionOfRun.Length) |> ignore
                        activity.SetTag("coverage.hit_probes", unionOfRun |> Array.filter id |> Array.length) |> ignore
                        activity.SetTag("coverage.tests_in_batch", testIds.Length) |> ignore
                      | false -> ()
                    | false -> ()
                    // Whichever way the stream ended — a clean end with gaps, a
                    // stall, a cancellation — every requested test that never
                    // reported gets a truthful NoResult saying why, so none is
                    // left spinning and none gets a fabricated failure. Tests that
                    // did report are excluded: their outcome is never replaced.
                    // BatchFlusher's Dispose (via 'use') flushes the reported ones.
                    let reason = HttpWorkerClient.noResultReason outcome
                    let missing =
                      Features.LiveTesting.TestRunResult.neverReported
                        reason System.DateTimeOffset.UtcNow tests (receivedIds |> Set.ofSeq)
                    match missing.Length with
                    | 0 -> ()
                    | _ ->
                      dispatch (SageFsMsg.Event (TuiEvent.TestResultsBatch (targetSession, missing)))
                      Utils.Log.warn
                        "[LiveTesting] %d of %d tests never reported: %s"
                        missing.Length tests.Length (Features.LiveTesting.NoResultReason.describe reason)
                    match outcome with
                    | HttpWorkerClient.StreamOutcome.Cancelled ->
                      handoff <- RunHandoff.LeavesCompletionToSuccessor
                    | HttpWorkerClient.StreamOutcome.Completed
                    | HttpWorkerClient.StreamOutcome.TimedOut _ -> ()
                  | None ->
                    let notRunResults =
                      tests |> Array.map (fun tc ->
                        { TestId = tc.Id
                          TestName = tc.FullName
                          Result = Features.LiveTesting.TestResult.NotRun
                          Timestamp = System.DateTimeOffset.UtcNow
                          Output = None }
                        : Features.LiveTesting.TestRunResult)
                    dispatch (SageFsMsg.Event (TuiEvent.TestResultsBatch (targetSession, notRunResults)))
                | Error _ ->
                  let notRunResults =
                    tests |> Array.map (fun tc ->
                      { TestId = tc.Id
                        TestName = tc.FullName
                        Result = Features.LiveTesting.TestResult.NotRun
                        Timestamp = System.DateTimeOffset.UtcNow
                        Output = None }
                      : Features.LiveTesting.TestRunResult)
                  dispatch (SageFsMsg.Event (TuiEvent.TestResultsBatch (targetSession, notRunResults)))
                match handoff with
                | RunHandoff.LeavesCompletionToSuccessor ->
                  // Superseded: the replacing run owns this session's run phase,
                  // so reporting completion here would end its phase early.
                  sw.Stop()
                  Instrumentation.succeedSpan testCycleSpan
                  Instrumentation.testExecutionActiveCount.Add(-1L)
                | RunHandoff.ReportsCompletion ->
                  sw.Stop()
                  Instrumentation.testExecutionMs.Record(sw.Elapsed.TotalMilliseconds)
                  let endToEndMs = tsElapsed.TotalMilliseconds + fcsElapsed.TotalMilliseconds + sw.Elapsed.TotalMilliseconds
                  Instrumentation.testCycleEndToEnd.Record(endToEndMs)
                  Features.LiveTesting.LiveTestingInstrumentation.executionHistogram.Record(sw.Elapsed.TotalMilliseconds)
                  match activity <> null with
                  | true ->
                    activity.SetTag("test_count", tests.Length) |> ignore
                    activity.SetTag("trigger", sprintf "%A" trigger) |> ignore
                    activity.SetTag("duration_ms", sw.Elapsed.TotalMilliseconds) |> ignore
                  | false -> ()
                  dispatch (SageFsMsg.Event (TuiEvent.TestRunCompleted targetSession))
                  let timing : Features.LiveTesting.TestCycleTiming = {
                    Depth = Features.LiveTesting.TestCycleDepth.ThroughExecution(
                              tsElapsed, fcsElapsed, sw.Elapsed)
                    TotalTests = tests.Length
                    AffectedTests = tests.Length
                    Trigger = trigger
                    Timestamp = System.DateTimeOffset.UtcNow
                  }
                  dispatch (SageFsMsg.Event (TuiEvent.TestCycleTimingRecorded timing))
                  Instrumentation.succeedSpan testCycleSpan
                  Instrumentation.testExecutionActiveCount.Add(-1L)
              with ex ->
                sw.Stop()
                Instrumentation.failSpan testCycleSpan ex.Message
                // Transport failure: mark ONLY the tests that never reported, and
                // as never-reported — the connection failed, not the tests.
                // Tests that already streamed a result keep it (no double report).
                let errResults =
                  Features.LiveTesting.TestRunResult.neverReported
                    (Features.LiveTesting.NoResultReason.TransportFailed ex.Message)
                    System.DateTimeOffset.UtcNow
                    tests
                    (receivedIds |> Set.ofSeq)
                match errResults.Length with
                | 0 ->
                  Utils.Log.warn
                    "[LiveTesting] Transport failure after all tests reported: %s" ex.Message
                | _ ->
                  dispatch (SageFsMsg.Event (TuiEvent.TestResultsBatch (targetSession, errResults)))
                  Utils.Log.warn
                    "[LiveTesting] Transport failure — %d of %d tests never reported: %s"
                    errResults.Length tests.Length ex.Message
                dispatch (SageFsMsg.Event (TuiEvent.TestRunCompleted targetSession))
                Instrumentation.testExecutionActiveCount.Add(-1L)
            }, ct)
      }

    | SageFsEffect.SwitchWorkflow _targetWorkflow ->
      // Phase 4 will implement the actual switch logic (create new session, migrate)
      // For now, this is a placeholder that satisfies exhaustive pattern matching
      async { () }

    | SageFsEffect.Confirm (sessionId, confirmation) ->
      async {
        match confirmation with
        | Features.LiveTesting.ConfirmationEffect.StartQuietWindow -> startQuietWindow dispatch sessionId
        | Features.LiveTesting.ConfirmationEffect.StartBuild (generation, evaluated) ->
          startConfirmationBuild deps dispatch sessionId generation evaluated
        | Features.LiveTesting.ConfirmationEffect.AbandonBuild generation -> abandonConfirmationBuild deps sessionId generation
        // The run against the build is an ordinary run effect the reducer emits beside this one (`RunInThrowaway` when the
        // build's worker is a throwaway).
        | Features.LiveTesting.ConfirmationEffect.RunAgainstBuild _
        | Features.LiveTesting.ConfirmationEffect.Mark _ -> ()
      }

    | SageFsEffect.RunInThrowaway (sessionId, generation, request) ->
      // The run is the ordinary one, asked of the throwaway worker built for this generation instead of the session's.
      // A generation that was abandoned has no worker any more: its tests then end as not run, and the machine has
      // already moved on, so nothing is said about them.
      let proxy =
        match confirmationThrowaways.TryGetValue(struct (sessionId, generation)) with
        | true, baseUrl -> Some (HttpWorkerClient.streamingTestProxyWithCoverage Timeouts.workerHttpRead baseUrl)
        | false, _ -> None
      execute { deps with GetStreamingTestProxy = fun _ -> proxy } dispatch (SageFsEffect.TestCycle (Features.LiveTesting.TestCycleEffect.RunAffectedTests request))
