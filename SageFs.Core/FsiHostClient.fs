/// SageFs's side of the isolated FSI host: spawns the host (built by FsiHostBuild), does the port
/// handshake, and multiplexes requests over the FsiProtocol socket. The host's stdout/stderr are drained
/// continuously (an undrained pipe deadlocks a chatty child before it ever prints its ready line).
///
/// A call NEVER hangs on a dead host: when the connection closes, every pending call completes as lost
/// and so does every later call.
module SageFs.FsiHostClient

open System
open System.Collections.Concurrent
open System.Diagnostics
open System.IO
open System.Net
open System.Net.Sockets
open System.Text
open System.Threading
open System.Threading.Tasks
open SageFs.FsiHost.FsiProtocol
open SageFs.ProcessEnvironment

/// How one eval call ended from the caller's point of view.
type EvalCall =
  | Completed of outcome: EvalOutcome * diagnostics: FsiDiagnostic list * cost: EvalCost
  | HostLost of reason: string
  /// The host process went away on its own while in service. Its state, and the session's, are gone.
  | HostCrashed of crash: HostCrash

/// A non-eval request's answer, or the fact that the host was lost first.
type HostCall<'T> =
  | Answered of 'T
  | HostGone of reason: string

/// Why a host could not be started. Every case that has one carries the host's own last output.
type StartError =
  | CouldNotStartProcess of command: string * detail: string
  | NoPortReported of timeoutMs: int * hostOutput: string
  | ConnectFailed of detail: string * hostOutput: string
  | NotReady of timeoutMs: int * hostOutput: string
  | ClosedBeforeReady of hostOutput: string

let describeStartError (error: StartError) : string =
  let withOutput (message: string) (output: string) =
    if output.Length = 0 then message else message + "\nHost output:\n" + output
  match error with
  | CouldNotStartProcess(command, detail) -> sprintf "could not start the FSI host (%s): %s" command detail
  | NoPortReported(timeoutMs, output) -> withOutput (sprintf "the FSI host did not report a port within %d ms" timeoutMs) output
  | ConnectFailed(detail, output) -> withOutput (sprintf "could not connect to the FSI host: %s" detail) output
  | NotReady(timeoutMs, output) -> withOutput (sprintf "the FSI host did not become ready within %d ms" timeoutMs) output
  | ClosedBeforeReady output -> withOutput "the FSI host closed the connection before it was ready" output

type StartOptions =
  { HostDll: string
    Dotnet: string
    /// The complete FSI command line (starting with "fsi"), one argument per element.
    FsiArgs: string list
    WorkingDir: string
    /// Extra environment for the host process, e.g. RuntimeCompat.rollForwardEnv.
    Environment: (string * string) list
    /// The project's own copies of libraries the host also carries, loaded into the host at launch in
    /// place of the host's. `AsBuilt` for most sessions. See HostAdaptation.
    Libraries: HostAdaptation.HostLibraries
    /// Text the user's code (or FSI itself) wrote to the console.
    OnOutput: OutputStream -> string -> unit
    /// Host stdout/stderr lines that are not protocol (diagnostics for the daemon log).
    OnLog: string -> unit
    StartupTimeoutMs: int }

let private portPrefix = "FSIHOST_PORT="

/// What a pending request is completed with: the host's response, or the reason it was lost.
type private Reply =
  | Got of Response
  | Gone of HostEnd

let private describeEnd (hostEnd: HostEnd) : string =
  match hostEnd with
  | Retired -> "the FSI host session was disposed"
  | Crashed crash -> HostCrash.describe crash

/// What a cancelled request does when the host does not answer after being interrupted.
type private CancelGrace =
  /// Keep waiting: the request is a short read or check, and a host that is busy answers it when it can.
  | NoKill
  /// An eval: the host has this long to say it stopped, then it is killed so the session does not stay stuck.
  | KillAfter of TimeSpan

/// The host process, as far as a session needs it: its id, when it exits (with its code), and a way to kill it.
type HostProcess =
  { Id: int
    Exit: Task<int>
    Kill: unit -> unit }

module HostProcess =
  let ofProcess (proc: Process) : HostProcess =
    let exit = TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously)
    proc.EnableRaisingEvents <- true
    proc.Exited.Add(fun _ -> exit.TrySetResult(try proc.ExitCode with _ -> -1) |> ignore)
    if proc.HasExited then exit.TrySetResult proc.ExitCode |> ignore
    { Id = proc.Id
      Exit = exit.Task
      Kill = fun () -> (try proc.Kill true with _ -> ()) }

/// The last lines the host wrote to stdout and stderr (bounded), and when it has finished writing. A host that
/// crashes says why on its way out, so this is where the reason is.
[<Sealed>]
type HostOutputTail() =
  let lines =
    match TailBuffer<string>.TryCreate HostCrash.maxOutputLines with
    | Result.Ok tail -> tail
    | Result.Error error -> invalidOp (sprintf "HostCrash.maxOutputLines must be positive: %A" error)
  let finished = TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)
  // The runtime's stack overflow report is a line, then a few hundred identical frames, so the tail ends in noise and
  // has pushed the line itself out. The first lines are kept apart.
  let overflowLock = obj ()
  let mutable overflowReport : string list = []
  let mutable overflowStillReading = 0
  member _.Add(line: string) : unit =
    lines.Push line
    lock overflowLock (fun () ->
      match overflowStillReading > 0, overflowReport.IsEmpty && HostCrash.isStackOverflowLine line with
      | true, _ ->
        overflowReport <- line :: overflowReport
        overflowStillReading <- overflowStillReading - 1
      | false, true ->
        overflowReport <- [ line ]
        overflowStillReading <- HostCrash.stackOverflowReportLines - 1
      | false, false -> ())
  member _.Lines() : string array = lines.Snapshot()
  /// The runtime's report of a stack overflow (its first lines), or nothing if the host never reported one.
  member _.StackOverflowReport() : string array = lock overflowLock (fun () -> overflowReport |> List.rev |> List.toArray)
  /// Both of the host's output streams have reached the end.
  member _.Finish() : unit = finished.TrySetResult() |> ignore
  member _.Finished : Task = finished.Task

/// One running isolated FSI host and the connection to it.
[<Sealed; AllowNullLiteral>]
type FsiHostSession
  (
    proc: HostProcess,
    client: TcpClient,
    reader: StreamReader,
    runtime: string,
    fsharpCore: string,
    argsFile: string,
    onOutput: OutputStream -> string -> unit,
    onLog: string -> unit,
    output: HostOutputTail
  ) =
  let writer = new StreamWriter(client.GetStream(), UTF8Encoding false, AutoFlush = true)
  let pending = ConcurrentDictionary<int64, TaskCompletionSource<Reply>>()
  let sendLock = obj ()
  let lost = TaskCompletionSource<HostEnd>(TaskCreationOptions.RunContinuationsAsynchronously)
  let mutable nextId = 0L
  let mutable disposed = 0
  // Whether the host is known to be silent: set when a bounded wait ended with no answer, cleared by any line the host sends.
  let pulseLock = obj ()
  let mutable pulse = SilentHost.Pulse.Responsive
  let hear (event: SilentHost.PulseEvent) = lock pulseLock (fun () -> pulse <- SilentHost.Pulse.step pulse event)

  /// The first end wins and completes every call still waiting; later ones change nothing.
  let markEnded (hostEnd: HostEnd) =
    if lost.TrySetResult hostEnd then
      for entry in pending.ToArray() do
        entry.Value.TrySetResult(Gone hostEnd) |> ignore

  /// How the host ended, once its connection is gone. Our own dispose is a purposeful end; anything else is a
  /// crash, carrying the exit code (the process reports it a moment after the connection closes) and the end of
  /// what the host wrote, which is where an unhandled exception is printed.
  let settleEnd () : HostEnd =
    match Volatile.Read(&disposed) with
    | 1 -> Retired
    | _ ->
      let exit =
        match proc.Exit.Wait Timeouts.fsiHostExitReport with
        | true -> ExitedWith proc.Exit.Result
        | false -> ConnectionClosed
      output.Finished.Wait Timeouts.stderrDrainGrace |> ignore
      match output.StackOverflowReport() with
      | [||] -> Crashed(HostCrash.ofTail exit (output.Lines()))
      | report -> Crashed(HostCrash.ofStackOverflow report)

  /// An eval was cancelled and the host never said it stopped: end the host's life as stopped-after-cancel (the first end
  /// wins, so a host that crashed in the meantime keeps its own explanation), then kill the process.
  let stopUnresponsive (waited: TimeSpan) =
    markEnded (Crashed(HostCrash.ofTail (StoppedAfterCancel waited) (output.Lines())))
    proc.Kill()

  /// The grace of request `id` ran out. Taking the request off `pending` is what decides it, in one step: a reply that took it
  /// first has answered, so the host is left alone; if this takes it, no reply can complete it any more, and the host is stopped.
  let graceRanOut (id: int64) (waiting: TaskCompletionSource<Reply>) (waited: TimeSpan) =
    let stillWaiting, _ = pending.TryRemove id
    match EvalInterrupts.graceExpired stillWaiting with
    | EvalInterrupts.GraceVerdict.KeepHost -> ()
    | EvalInterrupts.GraceVerdict.KillHost ->
      stopUnresponsive waited
      waiting.TrySetResult(Gone lost.Task.Result) |> ignore

  let complete (id: int64) (response: Response) =
    match pending.TryRemove id with
    | true, waiting -> waiting.TrySetResult(Got response) |> ignore
    | false, _ -> ()

  let readLoop () =
    try
      let mutable go = true
      while go do
        match reader.ReadLine() with
        | null -> go <- false
        | line ->
          hear SilentHost.PulseEvent.HostSpoke
          match decodeResponse line with
          | Result.Error reason -> onLog (sprintf "[fsihost] unreadable response: %s" (describeError reason))
          | Result.Ok(Ready _) -> ()
          | Result.Ok(Output(stream, text)) -> (try onOutput stream text with _ -> ())
          // Every request/response pair is matched by id. Listing the cases (no wildcard) means a new
          // Response case is a compile error here until it is routed.
          | Result.Ok(EvalResult(id, _, _, _) as answer) -> complete id answer
          | Result.Ok(FlagResult(id, _) as answer) -> complete id answer
          | Result.Ok(ValueResult(id, _) as answer) -> complete id answer
          | Result.Ok(LiveValuesResult(id, _) as answer) -> complete id answer
          | Result.Ok(MemberResult(id, _) as answer) -> complete id answer
          | Result.Ok(WalkModeSet(id, _) as answer) -> complete id answer
          | Result.Ok(CheckResult(id, _) as answer) -> complete id answer
          | Result.Ok(SymbolsResult(id, _, _) as answer) -> complete id answer
          | Result.Ok(CompletionsResult(id, _) as answer) -> complete id answer
          | Result.Ok(CompletionsFailed(id, _) as answer) -> complete id answer
          | Result.Ok(DescriptionResult(id, _) as answer) -> complete id answer
          | Result.Ok(ConfigResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentStartResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentAfterEvalResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentDiscoveryResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentTestResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentDebugBeginResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentDebugContinueResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentLoadedAssembliesResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentCoverageResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentValueReadsResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentReflectionReadsResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentEntriesResult(id, _) as answer) -> complete id answer
          | Result.Ok(AgentRefused(id, _) as answer) -> complete id answer
    with ex ->
      onLog (sprintf "[fsihost] read loop ended: %s" ex.Message)
    // Give the process a moment to report its exit code, then fail everything still waiting.
    markEnded (settleEnd ())

  // The loop blocks in `reader.ReadLine()` for the life of the host, and `settleEnd` then waits on the process.
  // On the thread pool that pins one worker per live host; a dedicated thread costs the pool nothing.
  do WorkerSpawn.runOnDedicatedThread "fsihost-reply" readLoop |> ignore

  let send (request: Request) : bool =
    lock sendLock (fun () ->
      try
        writer.WriteLine(encodeRequest request)
        true
      with _ -> false)

  /// A request that went out and is waiting in `pending` for its answer, or the reason it did not go out.
  let dispatch (make: int64 -> Request) : Result<int64 * TaskCompletionSource<Reply>, Reply> =
    match lost.Task.IsCompleted with
    | true -> Result.Error(Gone lost.Task.Result)
    | false ->
      let id = Interlocked.Increment(&nextId)
      let waiting = TaskCompletionSource<Reply>(TaskCreationOptions.RunContinuationsAsynchronously)
      pending[id] <- waiting
      match send (make id) with
      | false ->
        pending.TryRemove id |> ignore
        markEnded (settleEnd ())
        Result.Error(Gone lost.Task.Result)
      | true ->
        // The connection may have dropped between the check and the registration.
        if lost.Task.IsCompleted then waiting.TrySetResult(Gone lost.Task.Result) |> ignore
        Result.Ok(id, waiting)

  /// Send a request carrying a fresh id and wait for its answer. Cancelling interrupts the host, and with `KillAfter` a
  /// host that has not answered that long after the interrupt is killed (see `stopUnresponsive`).
  let roundTripWith (grace: CancelGrace) (cancellationToken: CancellationToken) (make: int64 -> Request) : Async<Reply> =
    async {
      match dispatch make with
      | Result.Error reply -> return reply
      | Result.Ok(id, waiting) ->
        use answered = new CancellationTokenSource()
        use _ =
          cancellationToken.Register(fun () ->
            send (Interrupt id) |> ignore
            match grace with
            | NoKill -> ()
            | KillAfter wait ->
              Task.Delay(wait, answered.Token).ContinueWith(
                (fun (delay: Task) -> if not delay.IsCanceled then graceRanOut id waiting wait),
                TaskContinuationOptions.ExecuteSynchronously
              )
              |> ignore)
        let! reply = Async.AwaitTask waiting.Task
        answered.Cancel()
        return reply
    }

  /// A request whose caller never cancels, or that is not worth killing the host for if it does.
  let roundTrip = roundTripWith NoKill

  /// A request the host owes an answer to within `ceiling`. A host that has not answered by then is silent and not gone:
  /// the request stays in `pending`, so the answer the host gives when it can (a debugger let go of it) is read, and
  /// counts as the host speaking. The answer wins a tie with the ceiling.
  let roundTripWithin (ceiling: TimeSpan) (make: int64 -> Request) : Async<SilentHost.WaitEnd<Response>> =
    async {
      match dispatch make with
      | Result.Error(Gone hostEnd) -> return SilentHost.WaitEnd.HostGone(describeEnd hostEnd)
      | Result.Error(Got response) -> return SilentHost.WaitEnd.Replied response
      | Result.Ok(_, waiting) ->
        use spent = new CancellationTokenSource()
        let! first = Task.WhenAny(waiting.Task, Task.Delay(ceiling, spent.Token)) |> Async.AwaitTask
        spent.Cancel()
        let event =
          match obj.ReferenceEquals(first, waiting.Task) with
          | false -> SilentHost.WaitEvent.CeilingSpent
          | true ->
            match waiting.Task.Result with
            | Got response -> SilentHost.WaitEvent.Answer response
            | Gone hostEnd -> SilentHost.WaitEvent.HostEnded(describeEnd hostEnd)
        return SilentHost.Wait.endOf event
    }

  /// What this host is, as a silent one: its pid, how long was waited, and what can be found holding it.
  let silenceAfter (waited: TimeSpan) : SageFs.HostAgent.TestDebug.HostSilence =
    let silence : SageFs.HostAgent.TestDebug.HostSilence =
      { HostPid = proc.Id; Waited = waited; Holder = SilentHost.Probe.holderOf proc.Id }
    hear (SilentHost.PulseEvent.WentSilent silence)
    silence

  let unexpected (expected: string) (response: Response) =
    sprintf "the FSI host answered a %s request with %A" expected response

  /// The .NET runtime the host is running on, e.g. ".NET 11.0.0-rc.1.26425.128".
  member _.Runtime = runtime
  /// The FSharp.Core version the host loaded (the SDK's own).
  member _.FSharpCoreVersion = fsharpCore
  member _.ProcessId = proc.Id
  /// Completes with the host's exit code when the process ends.
  member _.Exited: Task<int> = proc.Exit
  /// Completes once, when the host's life is over: Retired if this session disposed it, Crashed if it went away on
  /// its own. Whoever reports the crash (a call that was waiting, or a watcher) reads this same value.
  member _.Ended: Task<HostEnd> = lost.Task

  /// Evaluate a submission. Cancelling the token interrupts the running eval.
  member _.Eval(code: string, cancellationToken: CancellationToken) : Async<EvalCall> =
    async {
      // Cancelled before it was sent (the caller's timeout fired while the worker was still on its way to the host, behind another
      // eval's reads): it never runs, and nothing is sent that would have to be taken back.
      match cancellationToken.IsCancellationRequested with
      | true -> return Completed(EvalNeverRan, [], EvalCost.unmeasured)
      | false ->
        match! roundTripWith (KillAfter Timeouts.evalCancelGrace) cancellationToken (fun id -> Eval(id, code)) with
        | Got(EvalResult(_, outcome, diagnostics, cost)) -> return Completed(outcome, diagnostics, cost)
        | Got other -> return HostLost(unexpected "eval" other)
        | Gone(Crashed crash) -> return HostCrashed crash
        | Gone Retired -> return HostLost(describeEnd Retired)
    }

  /// Read a boolean feature gate bound in the session.
  member _.ReadFlag(name: string) : Async<HostCall<FlagReading>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> ReadFlag(id, name)) with
      | Got(FlagResult(_, reading)) -> return Answered reading
      | Got other -> return HostGone(unexpected "flag" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Read a bound name as display text.
  member _.ReadValue(name: string) : Async<HostCall<ValueReading>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> ReadValue(id, name)) with
      | Got(ValueResult(_, reading)) -> return Answered reading
      | Got other -> return HostGone(unexpected "value" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// The session's bound values as the bounded watch-window tree; the caller supplies the generation.
  member _.ReadLiveValues(generation: int64) : Async<HostCall<SageFs.Features.LiveValueTree.LiveValueSnapshot>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> ReadLiveValues(id, generation)) with
      | Got(LiveValuesResult(_, snapshot)) -> return Answered snapshot
      | Got other -> return HostGone(unexpected "live values" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Run one "not evaluated" getter under containment and get the binding walked again. `path` is the labels below
  /// the binding, ending at the member.
  ///
  /// Bounded, unlike the other calls: a click the host never answers used to leave the pane on "evaluating" for good.
  /// A silent host is not gone — `roundTripWithin` keeps the request pending, so a late answer is still read — but the
  /// caller gets an outcome it can show instead of waiting forever.
  member _.EvaluateMember(binding: string, path: string list) : Async<HostCall<MemberOutcome>> =
    async {
      match! roundTripWithin Timeouts.memberHostCeiling (fun id -> EvaluateMember(id, binding, path)) with
      | SilentHost.WaitEnd.Replied(MemberResult(_, outcome)) -> return Answered outcome
      | SilentHost.WaitEnd.Replied other -> return HostGone(unexpected "evaluate member" other)
      | SilentHost.WaitEnd.NoAnswer ->
        return Answered(MemberUnavailable(HostDidNotAnswer(int Timeouts.memberHostCeiling.TotalMilliseconds)))
      | SilentHost.WaitEnd.HostGone reason -> return HostGone reason
    }

  /// Choose how much of a class the live-values walk may run, from now on. Answers with the mode the host now holds.
  member _.SetWalkMode(mode: SageFs.Features.LiveValueTree.WalkMode) : Async<HostCall<SageFs.Features.LiveValueTree.WalkMode>> =
    async {
      // A click calls Ensure before it evaluates the member, so an unbounded mode call here hangs the click before
      // the member's own deadline ever starts. Bound it with the same ceiling as the evaluation.
      match! roundTripWithin Timeouts.memberHostCeiling (fun id -> SetWalkMode(id, mode)) with
      | SilentHost.WaitEnd.Replied(WalkModeSet(_, held)) -> return Answered held
      | SilentHost.WaitEnd.Replied other -> return HostGone(unexpected "set walk mode" other)
      | SilentHost.WaitEnd.NoAnswer ->
        return HostGone(sprintf "the host did not answer the walk mode within %dms" (int Timeouts.memberHostCeiling.TotalMilliseconds))
      | SilentHost.WaitEnd.HostGone reason -> return HostGone reason
    }

  /// Diagnostics for a snippet checked against the session's current state.
  member _.Check(text: string) : Async<HostCall<FsiDiagnostic list>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> Check(id, text)) with
      | Got(CheckResult(_, diagnostics)) -> return Answered diagnostics
      | Got other -> return HostGone(unexpected "check" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Diagnostics plus the symbol references of error-free code.
  member _.CheckWithSymbols(filePath: string, text: string) : Async<HostCall<FsiDiagnostic list * WireSymbolRef list>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> CheckWithSymbols(id, filePath, text)) with
      | Got(SymbolsResult(_, diagnostics, symbols)) -> return Answered(diagnostics, symbols)
      | Got other -> return HostGone(unexpected "check with symbols" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Unsorted completion candidates at the caret, with the id to pass to `Describe`; or why the host could not list them.
  member _.Complete(text: string, caret: int) : Async<HostCall<Result<int64 * WireCompletion list, CompletionFailure>>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> Complete(id, text, caret)) with
      | Got(CompletionsResult(id, items)) -> return Answered(Result.Ok(id, items))
      | Got(CompletionsFailed(_, failure)) -> return Answered(Result.Error failure)
      | Got other -> return HostGone(unexpected "complete" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// The description of candidate `index` of the `Complete` that returned `completionsId` (empty if superseded).
  member _.Describe(completionsId: int64, index: int) : Async<HostCall<string>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> Describe(id, completionsId, index)) with
      | Got(DescriptionResult(_, text)) -> return Answered text
      | Got other -> return HostGone(unexpected "describe" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Evaluate a config.fsx expression in the host and get the DirectoryConfig it builds (or why it does not).
  member _.EvalConfig(content: string) : Async<HostCall<ConfigOutcome>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> EvalConfig(id, content)) with
      | Got(ConfigResult(_, outcome)) -> return Answered outcome
      | Got other -> return HostGone(unexpected "config" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Start the agent (hot reload and live testing) beside the user's code, and learn which projects it could not load.
  member _.AgentStart(init: SageFs.HostAgent.AgentInit) : Async<HostCall<SageFs.HostAgent.AgentStarted>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentStart(id, init)) with
      | Got(AgentStartResult(_, started)) -> return Answered started
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent start" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// The agent's work after an eval: methods redefined (detoured when asked) and the tests found.
  member _.AgentAfterEval(request: SageFs.HostAgent.AfterEval) : Async<HostCall<SageFs.HostAgent.AfterEvalReport>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentAfterEval(id, request)) with
      | Got(AgentAfterEvalResult(_, report)) -> return Answered report
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent after-eval" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Where each named module value's reads went, and which readers ran (hot reload rule 2).
  member _.AgentValueReads(values: string list) : Async<HostCall<SageFs.Middleware.ValueReads.ValueEvidence list>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentValueReads(id, values)) with
      | Got(AgentValueReadsResult(_, evidence)) -> return Answered evidence
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent value reads" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Where rule 2's reflection reads stand in the host.
  member _.AgentReflectionReads() : Async<HostCall<SageFs.Middleware.ValueReads.ReflectionReadsReport>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentReflectionReads id) with
      | Got(AgentReflectionReadsResult(_, report)) -> return Answered report
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent reflection reads" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Switch the reflection read mode of the app in the host.
  member _.AgentSetReflectionMode(mode: SageFs.Middleware.ValueReads.ReflectionReadMode) : Async<HostCall<SageFs.Middleware.ValueReads.ReflectionReadsReport>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentSetReflectionMode(id, mode)) with
      | Got(AgentReflectionReadsResult(_, report)) -> return Answered report
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent set reflection mode" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Wait in the host until every probe has been sighted or the bound passes. Runs beside the session thread.
  member _.AgentAwaitEntries(probes: int64 list, bound: TimeSpan) : Async<HostCall<SageFs.Middleware.EntryProbes.EntryReading>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentAwaitEntries(id, probes, bound)) with
      | Got(AgentEntriesResult(_, reading)) -> return Answered reading
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent await entries" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Scan what the host process has loaded for tests.
  member _.AgentDiscoverLoaded() : Async<HostCall<SageFs.HostAgent.Discovery>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentDiscoverLoaded id) with
      | Got(AgentDiscoveryResult(_, discovery)) -> return Answered discovery
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent discovery" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// The coverage the host process recorded since the last take.
  member _.AgentTakeCoverage() : Async<HostCall<SageFs.HostAgent.CoverageReading>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentTakeCoverage id) with
      | Got(AgentCoverageResult(_, coverage)) -> return Answered coverage
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent coverage" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// The simple names of the assemblies the host process has loaded.
  member _.AgentLoadedAssemblies() : Async<HostCall<string list>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentLoadedAssemblies id) with
      | Got(AgentLoadedAssembliesResult(_, names)) -> return Answered names
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent loaded-assemblies" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Run one test in the host, beside the session thread.
  member _.AgentRunTest(test: SageFs.Features.LiveTesting.TestCase) : Async<HostCall<SageFs.Features.LiveTesting.TestResult>> =
    async {
      match! roundTrip CancellationToken.None (fun id -> AgentRunTest(id, test)) with
      | Got(AgentTestResult(_, result)) -> return Answered result
      | Got(AgentRefused(_, reason)) -> return HostGone reason
      | Got other -> return HostGone(unexpected "agent run-test" other)
      | Gone hostEnd -> return HostGone(describeEnd hostEnd)
    }

  /// Hold one test in the host for a debugger.
  member _.AgentDebugBegin(test: SageFs.Features.LiveTesting.TestCase) : Async<HostCall<SageFs.HostAgent.TestDebug.DebugBegin>> =
    async {
      // A begin is answered at once, so the host owes it nothing beyond the grace.
      let ceiling = SilentHost.Wait.ceilingFor TimeSpan.Zero Timeouts.debugHostAnswerGrace
      match! roundTripWithin ceiling (fun id -> AgentDebugBegin(id, test)) with
      | SilentHost.WaitEnd.Replied(AgentDebugBeginResult(_, answer)) -> return Answered answer
      | SilentHost.WaitEnd.Replied(AgentRefused(_, reason)) -> return HostGone reason
      | SilentHost.WaitEnd.Replied other -> return HostGone(unexpected "agent debug-begin" other)
      | SilentHost.WaitEnd.NoAnswer ->
        let silence = silenceAfter ceiling
        return Answered(SageFs.HostAgent.TestDebug.DebugBegin.Unsupported(SageFs.HostAgent.TestDebug.UnsupportedReason.HostUnavailable(SilentHost.describe silence)))
      | SilentHost.WaitEnd.HostGone reason -> return HostGone reason
    }

  /// Release a held test and wait up to `park` for it to finish. The host owes an answer by the end of the park, so a
  /// host that has said nothing a grace after that is silent, and the answer says so. The hold is not touched: it stays
  /// the host's, and the ticket keeps working once the host speaks again.
  member _.AgentDebugContinue(ticket: SageFs.HostAgent.TestDebug.DebugTicket, park: TimeSpan) : Async<HostCall<SageFs.HostAgent.TestDebug.DebugProgress>> =
    async {
      let ceiling = SilentHost.Wait.ceilingFor park Timeouts.debugHostAnswerGrace
      match! roundTripWithin ceiling (fun id -> AgentDebugContinue(id, ticket, park)) with
      | SilentHost.WaitEnd.Replied(AgentDebugContinueResult(_, progress)) -> return Answered progress
      | SilentHost.WaitEnd.Replied(AgentRefused(_, reason)) -> return HostGone reason
      | SilentHost.WaitEnd.Replied other -> return HostGone(unexpected "agent debug-continue" other)
      | SilentHost.WaitEnd.NoAnswer -> return Answered(SageFs.HostAgent.TestDebug.DebugProgress.HostSilent(silenceAfter ceiling))
      | SilentHost.WaitEnd.HostGone reason -> return HostGone reason
    }

  /// Whether the host is known to be silent: set by a bounded wait that got no answer, cleared by any line the host sends.
  member _.Pulse : SilentHost.Pulse = lock pulseLock (fun () -> pulse)

  interface IDisposable with
    member _.Dispose() =
      if Interlocked.Exchange(&disposed, 1) = 0 then
        send Shutdown |> ignore
        (try
          if not (proc.Exit.Wait Timeouts.fsiHostShutdownGrace) then proc.Kill()
         with _ -> ())
        markEnded Retired
        (try client.Close() with _ -> ())
        (try File.Delete argsFile with _ -> ())

/// What the handshake read: the host is ready, or the connection ended first.
type private Handshake =
  | HostReady of runtime: string * fsharpCore: string
  | ConnectionEnded

/// Start a host process and complete the handshake. Errors say what happened and include the host's own output.
let start (options: StartOptions) : Async<Result<FsiHostSession, StartError>> =
  async {
    let argsFile = Path.Combine(Path.GetTempPath(), sprintf "sagefs-fsihost-%s.args" (Guid.NewGuid().ToString "N"))
    File.WriteAllLines(argsFile, options.FsiArgs)
    // The extra dependency manifest is read once, when the runtime starts, so it can go as soon as the host
    // has reported Ready (or failed to).
    let depsFile = Path.ChangeExtension(argsFile, ".deps.json")
    let overrides =
      match options.Libraries with
      | HostAdaptation.HostLibraries.AsBuilt -> []
      | HostAdaptation.HostLibraries.WithProjectCopies(hostMajor, overrides) ->
        File.WriteAllText(depsFile, HostAdaptation.additionalDepsJson hostMajor overrides)
        overrides
    let deleteDepsFile () = try File.Delete depsFile with _ -> ()
    let deleteArgsFile () =
      deleteDepsFile ()
      try File.Delete argsFile with _ -> ()
    let tail = HostOutputTail()
    let log (line: string) =
      tail.Add line
      options.OnLog line
    let hostOutput () = tail.Lines() |> String.concat "\n"
    let command = options.Dotnet + " " + options.HostDll
    let psi = ProcessStartInfo(options.Dotnet)
    // Muxer options (the project's libraries to probe) go before the host dll.
    for option in HostAdaptation.muxerOptions overrides do
      psi.ArgumentList.Add option
    psi.ArgumentList.Add options.HostDll
    // The settings this worker runs on go to the host as one more argument, so a wait the host scales and a switch
    // it reads (dev-reload, the editor) are the daemon's. An empty snapshot adds nothing.
    for argument in FsiHostCommandLine.render argsFile (SettingsInForce.current ()) do
      psi.ArgumentList.Add argument
    psi.WorkingDirectory <- options.WorkingDir
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    psi.UseShellExecute <- false
    psi.CreateNoWindow <- true
    // This host is where the user's OWN code runs, so its environment is what
    // any `dotnet` the user's code shells out to inherits. Strip whatever
    // MSBuild-resolution variables the worker itself picked up (from the
    // daemon that spawned it, or from loading the session's own projects) so
    // that child sees the project's own SDK, not SageFs's. See
    // SageFs.ProcessEnvironment.
    //
    // `applyToWithForwarding` also forwards any environment a tool has asked to
    // pass through to every spawn (SAGEFS_FORWARD_PREFIXES). This is the host
    // that runs the USER's own code, so it is the seam that matters most for an
    // external agent: a fault-injection or determinism shim reaches the code
    // under test here, not just the worker that supervises it.
    // The host's diagnostics socket lives in its TMPDIR and a Unix socket path holds 107 characters, so a long TMPDIR is spelled
    // through a short link to the same directory, or the profile tool cannot find the socket (`SageFs.Features.DiagnosticsSocket`).
    applyToWithForwarding psi (HostAdaptation.additionalDepsEnvironment depsFile overrides @ SageFs.Features.DiagnosticsSocket.hostEnvironment () @ options.Environment)
    let fail (proc: Process) (error: StartError) : Result<FsiHostSession, StartError> =
      (try proc.Kill true with _ -> ())
      deleteArgsFile ()
      Error error
    // Wait for `computation`, but no longer than the startup timeout: Choice2Of2 means it timed out.
    let withinTimeout (computation: Async<'a>) : Async<Choice<'a, exn>> =
      async {
        let! child = Async.StartChild(computation, options.StartupTimeoutMs)
        return! Async.Catch child
      }
    match (try Ok(Process.Start psi) with ex -> Error ex.Message) with
    | Error detail ->
      deleteArgsFile ()
      return Error(CouldNotStartProcess(command, detail))
    | Ok proc ->
      let port = TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously)
      // Both pumps block in ReadLine until the host closes its streams, so they live on dedicated threads:
      // on the thread pool they would pin two workers for as long as the host runs.
      let _stdoutPump =
        WorkerSpawn.runOnDedicatedThread "fsihost-stdout" (fun () ->
          let mutable line = proc.StandardOutput.ReadLine()
          while not (isNull line) do
            if line.StartsWith portPrefix then port.TrySetResult(int (line.Substring portPrefix.Length)) |> ignore
            else log line
            line <- proc.StandardOutput.ReadLine()
          port.TrySetResult -1 |> ignore)
      let stderrPump =
        WorkerSpawn.runOnDedicatedThread "fsihost-stderr" (fun () ->
          let mutable line = proc.StandardError.ReadLine()
          while not (isNull line) do
            log line
            line <- proc.StandardError.ReadLine())
      Task.WhenAll(_stdoutPump, stderrPump).ContinueWith(fun (_: Task) -> tail.Finish()) |> ignore
      match! withinTimeout (Async.AwaitTask port.Task) with
      | Choice2Of2 _ -> return fail proc (NoPortReported(options.StartupTimeoutMs, hostOutput ()))
      | Choice1Of2 portNumber when portNumber <= 0 -> return fail proc (ClosedBeforeReady(hostOutput ()))
      | Choice1Of2 portNumber ->
        let tcp = new TcpClient()
        match! Async.AwaitTask(tcp.ConnectAsync(IPAddress.Loopback, portNumber)) |> Async.Catch with
        | Choice2Of2 ex -> return fail proc (ConnectFailed(ex.Message, hostOutput ()))
        | Choice1Of2() ->
          let reader = new StreamReader(tcp.GetStream(), UTF8Encoding false)
          // FSI prints its own startup output before Ready: forward it and stop at Ready.
          let rec awaitReady () : Async<Handshake> =
            async {
              match! Async.AwaitTask(reader.ReadLineAsync()) with
              | null -> return ConnectionEnded
              | text ->
                match decodeResponse text with
                | Result.Ok(Ready(runtime, fsharpCore)) -> return HostReady(runtime, fsharpCore)
                | Result.Ok(Output(stream, output)) ->
                  options.OnOutput stream output
                  return! awaitReady ()
                | Result.Ok _ -> return! awaitReady ()
                | Result.Error reason ->
                  options.OnLog(sprintf "[fsihost] unreadable response: %s" (describeError reason))
                  return! awaitReady ()
            }
          match! withinTimeout (awaitReady ()) with
          | Choice2Of2 _ -> return fail proc (NotReady(options.StartupTimeoutMs, hostOutput ()))
          | Choice1Of2 ConnectionEnded -> return fail proc (ClosedBeforeReady(hostOutput ()))
          | Choice1Of2(HostReady(runtime, fsharpCore)) ->
            deleteDepsFile ()
            return
              Ok(new FsiHostSession(HostProcess.ofProcess proc, tcp, reader, runtime, fsharpCore, argsFile, options.OnOutput, options.OnLog, tail))
  }
