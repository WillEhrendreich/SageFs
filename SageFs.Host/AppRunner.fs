/// Runs a session project's compiled entry point inside the worker and owns
/// the resulting app: one app per worker, started, observed and stopped here.
module SageFs.AppRunner

open System
open System.Collections.Generic
open System.Diagnostics
open System.IO
open System.Reflection
open System.Runtime.Loader
open System.Threading
open System.Threading.Tasks
open Microsoft.AspNetCore.Hosting.Server
open Microsoft.AspNetCore.Hosting.Server.Features
open Microsoft.Extensions.Configuration
open Microsoft.Extensions.Hosting
open SageFs.AppRun
open SageFs.ProjectLoading

/// Resolves a hosted project's MANAGED dependencies when it is run in-process
/// via `Assembly.LoadFrom` + reflection-invoke (see `resolveProjectAssembly`).
///
/// Why this exists: `SageFs.ShadowCopy.shadowCopySolution` deliberately
/// shadow-copies ONLY each project's own top-level assembly — dependency and
/// reference DLLs (NuGet packages, other project references) are left in
/// their original build-output directory, because shadowing them would break
/// FSI's own `#load`/project-reference resolution (see `ShadowCopy.fs`).
/// That is correct for the FSI session. But `run_app` loads the shadow copy
/// with `Assembly.LoadFrom` and invokes its entry point IN-PROCESS, and
/// .NET's `Assembly.LoadFrom` resolves a loaded assembly's own dependencies
/// by probing only the directory it was loaded from (plus whatever the
/// worker's OWN process already has resolvable) — never a sibling
/// assembly's ORIGINAL build output. A project with any NuGet or
/// project-reference dependency (almost all of them — this is the exact
/// shape of the documented Falco demo) then fails with a
/// `FileNotFoundException` for its first non-framework dependency, even
/// though that dependency sits right beside the original, unshadowed build
/// output `ShadowCopy.tryReadOriginDir` can find.
///
/// Same idiom as `SageFs.NativeResolution` (the analogous fix for UNMANAGED
/// P/Invoke dependencies): a process-global, thread-safe, growable set of
/// directories to probe, installed once on
/// `AssemblyLoadContext.Default.Resolving`, fail-closed — any miss or error
/// returns `null`, deferring to the runtime's own (unchanged) default
/// failure, never a new failure of its own.
[<RequireQualifiedAccess>]
module ManagedDependencyResolution =

  /// The absolute candidate path for a requested assembly name under one
  /// probe root — pure, so the policy is testable without touching the
  /// loader or the filesystem.
  let candidatePath (root: string) (assemblyName: string) : string =
    Path.GetFullPath(Path.Combine(root, assemblyName + ".dll"))

  let private rootsLock = obj ()
  let mutable private searchRoots : string list = []
  let private registered = ref 0

  /// Add directories to probe for a hosted app's own dependencies (idempotent,
  /// de-duplicated) — the ORIGINAL, pre-shadow build output directories
  /// `ShadowCopy.tryReadOriginDir` recorded.
  let addRoots (dirs: string seq) : unit =
    lock rootsLock (fun () ->
      let existing = Set.ofList searchRoots
      let added =
        dirs
        |> Seq.choose (fun d ->
          match String.IsNullOrWhiteSpace d with
          | true -> None
          | false ->
            let full = try Path.GetFullPath d with _ -> d
            match existing.Contains full with
            | true -> None
            | false -> Some full)
        |> Seq.toList
      searchRoots <- searchRoots @ (added |> List.distinct))

  let private currentRoots () : string list =
    lock rootsLock (fun () -> searchRoots)

  /// Install the managed-assembly resolver on the default load context
  /// (once — idempotent). Safe to call on every `run_app`: only the first
  /// call actually registers the handler.
  let install (debug: string -> unit) (warn: string -> unit) : unit =
    match Interlocked.CompareExchange(registered, 1, 0) = 0 with
    | false -> ()
    | true ->
      let handler =
        Func<AssemblyLoadContext, AssemblyName, Assembly>(fun ctx name ->
          try
            match name.Name with
            | null | "" -> null
            | assemblyName ->
              currentRoots ()
              |> List.tryPick (fun root ->
                let candidate = candidatePath root assemblyName
                match File.Exists candidate with
                | true -> Some candidate
                | false -> None)
              |> function
                 | Some path ->
                   let loaded = ctx.LoadFromAssemblyPath path
                   debug (sprintf "[ManagedDependencyResolution] resolved '%s' -> %s" assemblyName path)
                   loaded
                 | None -> null
          with ex ->
            // Fail closed: never let the resolver itself become the crash.
            warn (sprintf "[ManagedDependencyResolution] resolver error for '%s': %s" name.Name ex.Message)
            null)
      AssemblyLoadContext.Default.add_Resolving handler

type EntryPoint = {
  Name: string
  Invoke: string array -> int
}

/// Applies environment variables for the app. Production writes the worker
/// process environment (one app per worker, like `dotnet run`'s child).
type SetEnv = (string * string) list -> unit

type StartTimeouts = {
  /// How long an entry point may run before building a host, after which it
  /// is treated as an app without a server.
  HostAppearGrace: TimeSpan
  /// How long a built host may take to start.
  HostStartTimeout: TimeSpan
}

let defaultTimeouts = {
  HostAppearGrace = Timeouts.appHostAppearGrace
  HostStartTimeout = Timeouts.appHostStart
}

let processEnv : SetEnv =
  fun vars -> for (key, value) in vars do Environment.SetEnvironmentVariable(key, value)

let rec private rootCause (ex: exn) =
  match ex with
  | :? TargetInvocationException as tie ->
    match tie.InnerException with
    | null -> ex
    | inner -> rootCause inner
  | :? AggregateException as agg when agg.InnerExceptions.Count = 1 -> rootCause agg.InnerExceptions.[0]
  | _ -> ex

let private describeCrash (ex: exn) =
  let root = rootCause ex
  sprintf "%s: %s" (root.GetType().Name) root.Message

/// The compiler's own answer: Assembly.EntryPoint.
let entryPointOf (asm: Assembly) : Result<EntryPoint, string> =
  match asm.EntryPoint with
  | null ->
    Error (sprintf "%s has no entry point, so it is not an executable. → Only projects with <OutputType>Exe</OutputType> can run." (string (asm.GetName().Name)))
  | method ->
    let name =
      match method.DeclaringType with
      | null -> method.Name
      | t -> sprintf "%s.%s" (string t.FullName) method.Name
    let takesArgs = method.GetParameters().Length > 0
    let invoke (args: string array) =
      let callArgs : obj array =
        match takesArgs with
        | true -> [| box args |]
        | false -> [||]
      match method.Invoke(null, callArgs) with
      | :? int as code -> code
      | _ -> 0
    Ok { Name = name; Invoke = invoke }

let private pathComparison =
  match OperatingSystem.IsWindows() with
  | true -> StringComparison.OrdinalIgnoreCase
  | false -> StringComparison.Ordinal

/// The assembly the session actually loaded for a project (its shadow copy),
/// so the app runs the same code the REPL and hot reload see.
let resolveProjectAssembly (projectTargets: (string * string) list) (projectRoles: ClassifiedProject list) (projectPath: string) : Result<Assembly, string> =
  let samePath (a: string) (b: string) = String.Equals(Path.GetFullPath a, Path.GetFullPath b, pathComparison)
  match projectTargets |> List.tryFind (fun (project, _) -> samePath project projectPath) with
  | None when
      projectRoles
      |> List.exists (fun role ->
        samePath role.Path projectPath
        && (match role.LoadMode with
            | LoadMode.ManualFallback _ -> true
            | LoadMode.Evaluated
            | LoadMode.EvaluatedWithConcerns _ -> false)) ->
    // The project IS in the session, so "create a session that includes it"
    // would send the reader in a circle. It has no build output to run because
    // MSBuild could not evaluate it; say why.
    let cause =
      projectRoles
      |> List.tryPick (fun role ->
        match role.LoadMode with
        | LoadMode.ManualFallback cause when samePath role.Path projectPath -> Some (FallbackCause.describe cause)
        | LoadMode.ManualFallback _
        | LoadMode.Evaluated
        | LoadMode.EvaluatedWithConcerns _ -> None)
      |> Option.defaultValue "MSBuild could not evaluate it."
    Error (sprintf "%s is in this session, but it was loaded without a build, so there is nothing to run. %s" projectPath cause)
  | None ->
    // Say what the session DOES hold. Without it the reader can't tell a wrong
    // path from a worker that came up with no projects at all, and those need
    // different fixes.
    let held =
      match projectTargets with
      | [] -> "this session holds no projects"
      | targets -> sprintf "this session holds: %s" (targets |> List.map fst |> String.concat ", ")
    Error (sprintf "%s is not loaded in this session (%s). → Create a session that includes it." projectPath held)
  | Some (_, target) ->
    let alreadyLoaded =
      AppDomain.CurrentDomain.GetAssemblies()
      |> Array.tryFind (fun a -> not a.IsDynamic && String.Equals(a.Location, target, pathComparison))
    match alreadyLoaded, File.Exists target with
    | Some asm, _ -> Ok asm
    | None, false -> Error (sprintf "The built assembly %s is missing. → Build the project (dotnet build), then hard-reset the session." target)
    | None, true ->
      // `target` is the shadow copy (see ShadowCopy.shadowCopySolution) —
      // its sibling dependencies live only in the ORIGINAL build output.
      // Make them resolvable before loading, so a project with any NuGet or
      // project-reference dependency can actually run (see
      // `ManagedDependencyResolution`'s doc comment for the full story).
      ManagedDependencyResolution.install (fun msg -> SageFs.Utils.Log.debug "%s" msg) (fun msg -> SageFs.Utils.Log.warn "%s" msg)
      match SageFs.ShadowCopy.tryReadOriginDir target with
      | Some originDir -> ManagedDependencyResolution.addRoots [ originDir ]
      | None -> ()
      try Ok (Assembly.LoadFrom target)
      with ex -> Error (sprintf "Could not load %s: %s" target ex.Message)

/// The project's Properties/launchSettings.json, like `dotnet run` reads it.
let readLaunchConfig (projectPath: string) : Result<LaunchConfig, string> =
  let projectDir =
    match Path.GetDirectoryName(Path.GetFullPath projectPath) with
    | null -> Path.GetFullPath "."
    | dir -> dir
  let file = Path.Combine(projectDir, "Properties", "launchSettings.json")
  match File.Exists file with
  | false -> Ok LaunchConfig.NoProfile
  | true ->
    parseLaunchSettings (File.ReadAllText file)
    |> Result.mapError (fun reason -> sprintf "%s → Fix %s or remove it." reason file)

/// Scopes hosting events to the run that raised them: the listener is
/// process-global, the AsyncLocal flows only through the run's own thread.
let private runScope = AsyncLocal<string>()

let private subscribeHosting (onEvent: string -> objnull -> unit) : IDisposable =
  let subscriptions = List<IDisposable>()
  let events =
    { new IObserver<KeyValuePair<string, objnull>> with
        member _.OnNext kv = onEvent kv.Key kv.Value
        member _.OnError _ = ()
        member _.OnCompleted() = () }
  let listeners =
    { new IObserver<DiagnosticListener> with
        member _.OnNext listener =
          match listener.Name with
          | "Microsoft.Extensions.Hosting" -> lock subscriptions (fun () -> subscriptions.Add(listener.Subscribe events))
          | _ -> ()
        member _.OnError _ = ()
        member _.OnCompleted() = () }
  let all = DiagnosticListener.AllListeners.Subscribe listeners
  { new IDisposable with
      member _.Dispose() =
        all.Dispose()
        lock subscriptions (fun () -> for s in subscriptions do s.Dispose()) }

let private defaultUrlIfUnset (config: IConfigurationBuilder) =
  match config with
  | :? IConfiguration as current when String.IsNullOrEmpty current["urls"] ->
    config.AddInMemoryCollection([ KeyValuePair<string, string | null>("urls", freeLoopbackUrl) ]) |> ignore
  | _ -> ()

let private addressesOf (host: IHost) : string list =
  match host.Services.GetService(typeof<IServer>) with
  | :? IServer as server ->
    match server.Features.Get<IServerAddressesFeature>() with
    | null -> []
    | feature -> feature.Addresses |> Seq.toList
  | _ -> []

let private stopHost (host: IHost) = async {
  try
    use cts = new CancellationTokenSource(Timeouts.appHostStop)
    do! host.StopAsync(cts.Token) |> Async.AwaitTask
  with ex ->
    SageFs.Utils.Log.warn "[AppRunner] Stopping the app host failed: %s" ex.Message
}

/// How the runner can end a live app.
type private AppHandle =
  | HostHandle of IHost
  | ThreadOnly

type private Owned =
  | Idle of last: AppRunState
  | Live of app: RunningApp * handle: AppHandle * restoreEnv: (string * string) list

let private stateOf = function
  | Idle last -> last
  | Live (app, _, _) -> AppRunState.Running app

type internal Msg =
  | Start of project: string * EntryPoint * LaunchPlan * AsyncReplyChannel<AppRunState>
  | Stop of StopScope * AsyncReplyChannel<Result<AppRunState, string>>
  | Finished of runId: string * AppRunState
  | Await of runId: string * TaskCompletionSource<AppRunState>
  | HostlessAppState of AsyncReplyChannel<HostlessApp>
  | RequireRestart of
      first: SageFs.Features.ReloadPlanning.ReloadChange
    * rest: SageFs.Features.ReloadPlanning.ReloadChange list
    * subject: SageFs.GranularRestart.RestartSubject
    * liveness: SageFs.LiveCount
    * migrationWorth: SageFs.MigrationWorth
    * AsyncReplyChannel<AppRunState>
  | Shutdown of AsyncReplyChannel<unit>

let private finishedState (project: string) (outcome: Result<int, exn>) =
  match outcome with
  | Ok code -> AppRunState.Exited (project, code, DateTime.UtcNow)
  | Error ex -> AppRunState.Crashed (project, describeCrash ex, DateTime.UtcNow)

let private launch
  (timeouts: StartTimeouts)
  (setEnv: SetEnv)
  (inbox: MailboxProcessor<Msg>)
  (project: string)
  (entry: EntryPoint)
  (plan: LaunchPlan)
  : Async<Owned> = async {
  let runId = Guid.NewGuid().ToString("N").Substring(0, 8)
  let startedAt = DateTime.UtcNow
  let restoreEnv =
    plan.EnvironmentVariables
    |> List.map (fun (key, _) ->
      key,
      match Environment.GetEnvironmentVariable key with
      | null -> ""
      | value -> value)
  setEnv plan.EnvironmentVariables
  let hostBuilding = TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)
  let hostBuilt = TaskCompletionSource<IHost>(TaskCreationOptions.RunContinuationsAsynchronously)
  let hostStarted = TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)
  let hostStopped = TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)
  let entryDone = TaskCompletionSource<Result<int, exn>>(TaskCreationOptions.RunContinuationsAsynchronously)
  let onEvent (name: string) (payload: objnull) =
    match String.Equals(runScope.Value, runId, StringComparison.Ordinal) with
    | false -> ()
    | true ->
      match name, payload with
      | "HostBuilding", (:? IHostBuilder as builder) ->
        match plan.UrlPolicy with
        | UrlPolicy.FreeLoopbackPortIfUnset ->
          builder.ConfigureAppConfiguration(fun (_: HostBuilderContext) (config: IConfigurationBuilder) -> defaultUrlIfUnset config) |> ignore
        | UrlPolicy.ProjectConfigured
        | UrlPolicy.ReusedAddress -> ()
        hostBuilding.TrySetResult() |> ignore
      | "HostBuilt", (:? IHost as host) ->
        match host.Services.GetService(typeof<IHostApplicationLifetime>) with
        | :? IHostApplicationLifetime as lifetime ->
          lifetime.ApplicationStarted.Register(fun () -> hostStarted.TrySetResult() |> ignore) |> ignore
          lifetime.ApplicationStopped.Register(fun () -> hostStopped.TrySetResult() |> ignore) |> ignore
        | _ -> ()
        hostBuilt.TrySetResult host |> ignore
      | _ -> ()
  use _subscription = subscribeHosting onEvent
  // #82: surface the running app's STDOUT AND STDERR. The app writes to Console.Out and
  // Console.Error on the thread below; install persistent line-tagging tees (APP_OUTPUT=<line>
  // to the real stdout FD, APP_ERROR=<line> to the real stderr FD) so the daemon's kept-alive
  // worker readers route both to the session output panel with the stream attached. stderr was
  // NOT captured before: the writer was installed on Console.Out alone, so an app that only ever
  // wrote to Console.Error produced nothing the daemon could read, and the pane's errors-only filter
  // had nothing to filter on. Idempotent + left installed: each survives the eval loop's
  // temporary Console.SetOut/restore (the eval captures it as originalOut).
  let () =
    // Each stream is checked on ITS OWN writer: testing `Console.Error` against `Console.Out` would say
    // "already tagged" as soon as stdout was tee'd, and stderr would never be installed at all.
    let tee (current: System.IO.TextWriter) (openStandard: unit -> System.IO.TextWriter) (set: System.IO.TextWriter -> unit) (stream: SageFs.AppOutput.Stream) =
      match current with
      | :? SageFs.AppOutput.AppOutputWriter -> ()
      | _ -> set (new SageFs.AppOutput.AppOutputWriter(openStandard (), stream))

    tee
      System.Console.Out
      (fun () -> new System.IO.StreamWriter(System.Console.OpenStandardOutput(), AutoFlush = true))
      System.Console.SetOut
      SageFs.AppOutput.Stream.Stdout

    tee
      System.Console.Error
      (fun () -> new System.IO.StreamWriter(System.Console.OpenStandardError(), AutoFlush = true))
      System.Console.SetError
      SageFs.AppOutput.Stream.Stderr
  let thread =
    Thread(
      (fun () ->
        runScope.Value <- runId
        try
          entryDone.TrySetResult(Ok (entry.Invoke [||])) |> ignore
        with ex ->
          entryDone.TrySetResult(Error ex) |> ignore),
      IsBackground = true,
      Name = sprintf "sagefs-app-%s" runId)
  thread.Start()

  let running endpoint = {
    RunId = runId
    Project = project
    EntryPoint = entry.Name
    Endpoint = endpoint
    StartedAt = startedAt }

  // A host's own lifetime is authoritative once it exists: `main` may return
  // early after a fire-and-forget RunAsync while the server keeps serving.
  let watchHost () =
    async {
      do! hostStopped.Task |> Async.AwaitTask
      let! _ = Task.WhenAny(entryDone.Task :> Task, Task.Delay(Timeouts.appEntryFinishGrace)) |> Async.AwaitTask
      let outcome =
        match entryDone.Task.IsCompleted with
        | true -> entryDone.Task.Result
        | false -> Ok 0
      inbox.Post(Finished(runId, finishedState project outcome))
    } |> Async.Start

  let watchThread () =
    async {
      let! outcome = entryDone.Task |> Async.AwaitTask
      inbox.Post(Finished(runId, finishedState project outcome))
    } |> Async.Start

  let idle state =
    setEnv restoreEnv
    Idle state

  let! _ =
    Task.WhenAny(hostBuilding.Task, entryDone.Task :> Task, Task.Delay(timeouts.HostAppearGrace))
    |> Async.AwaitTask
  match hostBuilding.Task.IsCompleted, entryDone.Task.IsCompleted with
  | false, true -> return idle (finishedState project entryDone.Task.Result)
  | false, false ->
    watchThread ()
    return Live (running AppEndpoint.NoServer, ThreadOnly, restoreEnv)
  | true, _ ->
    let! _ =
      Task.WhenAny(hostStarted.Task, Task.Delay(timeouts.HostStartTimeout), (task {
        let! outcome = entryDone.Task
        match outcome, hostBuilt.Task.IsCompleted with
        | Error _, _ | Ok _, false -> return ()
        | Ok _, true -> do! Task.Delay(Timeout.Infinite)
      } :> Task))
      |> Async.AwaitTask
    match hostStarted.Task.IsCompleted, entryDone.Task.IsCompleted with
    | true, _ ->
      let host = hostBuilt.Task.Result
      watchHost ()
      return Live (running (endpointFromAddresses (addressesOf host)), HostHandle host, restoreEnv)
    | false, true when not hostBuilt.Task.IsCompleted || Result.isError entryDone.Task.Result ->
      return idle (finishedState project entryDone.Task.Result)
    | false, _ ->
      match hostBuilt.Task.IsCompleted with
      | true -> do! stopHost hostBuilt.Task.Result
      | false -> ()
      return idle (AppRunState.Crashed (
        project,
        sprintf "The app built its host but did not start within %.0fs. → Check its startup code and logs." timeouts.HostStartTimeout.TotalSeconds,
        DateTime.UtcNow))
}

type Runner(timeouts: StartTimeouts, setEnv: SetEnv) =
  let snapshot = ref AppRunState.NotRunning
  let agent =
    MailboxProcessor<Msg>.Start(fun inbox ->
      let publish (owned: Owned) = snapshot.Value <- stateOf owned
      let settle (waiters: TaskCompletionSource<AppRunState> list) (state: AppRunState) =
        for w in waiters do w.TrySetResult state |> ignore
      let rec loop (owned: Owned) (waiters: TaskCompletionSource<AppRunState> list) = async {
        let! msg = inbox.Receive()
        match msg with
        | Start (project, entry, plan, reply) ->
          match owned with
          | Live (app, _, _) ->
            reply.Reply(AppRunState.Running app)
            return! loop owned waiters
          | Idle _ ->
            snapshot.Value <- AppRunState.Starting (project, StartPhase.LaunchingEntryPoint, DateTime.UtcNow)
            let! next = launch timeouts setEnv inbox project entry plan
            publish next
            reply.Reply(stateOf next)
            settle waiters (stateOf next)
            return! loop next []
        | Stop (scope, reply) ->
          match scope, owned with
          | StopScope.OnlyRun runId, Live (app, _, _) when app.RunId <> runId ->
            // That run is already over and another is live: leave it alone.
            reply.Reply(Ok (stateOf owned))
            return! loop owned waiters
          | StopScope.OnlyRun _, Idle last ->
            // That run already ended; how it ended stays on record.
            reply.Reply(Ok last)
            return! loop owned waiters
          | StopScope.CurrentApp, Idle _ ->
            let next = Idle AppRunState.NotRunning
            publish next
            reply.Reply(Ok AppRunState.NotRunning)
            settle waiters AppRunState.NotRunning
            return! loop next []
          | _, Live (app, ThreadOnly, _) ->
            reply.Reply(Error (sprintf "%s has no host to stop, so it cannot be stopped in place. → Hard-reset the session to stop it." app.EntryPoint))
            return! loop owned waiters
          | _, Live (_, HostHandle host, restoreEnv) ->
            let next = Idle AppRunState.NotRunning
            publish next
            do! stopHost host
            setEnv restoreEnv
            reply.Reply(Ok AppRunState.NotRunning)
            settle waiters AppRunState.NotRunning
            return! loop next []
        | Finished (runId, final) ->
          match owned with
          | Live (app, _, restoreEnv) when app.RunId = runId ->
            setEnv restoreEnv
            let next = Idle final
            publish next
            settle waiters final
            return! loop next []
          | _ -> return! loop owned waiters
        | Await (runId, waiter) ->
          match owned with
          | Live (app, _, _) when app.RunId = runId -> return! loop owned (waiter :: waiters)
          | _ ->
            waiter.TrySetResult(stateOf owned) |> ignore
            return! loop owned waiters
        | HostlessAppState reply ->
          reply.Reply(match owned with | Live (_, ThreadOnly, _) -> HostlessApp.Running | _ -> HostlessApp.NotRunning)
          return! loop owned waiters
        | RequireRestart (first, rest, subject, liveness, migrationWorth, reply) ->
          match owned with
          | Idle _ ->
            reply.Reply(stateOf owned)
            return! loop owned waiters
          | Live (app, handle, restoreEnv) ->
            // A console app has no host to stop; the rebuild's worker restart ends it.
            //
            // The migration verdict is produced HERE, in the worker, and that is
            // forced rather than chosen: the app's live cell and the `ref` a
            // migration must write are in THIS process, so the only place that
            // can answer "can this value cross?" is here. The daemon receives the
            // boundary id, not a value.
            //
            // It is a real call, not a constant. `Declared` is the whole public
            // surface a boundary has, and the hook travels ON the boundary, so
            // this reads one list and uses what is actually there rather than
            // assuming a richer API exists.
            //
            // With no boundary the list is empty, the answer is
            // `NoValueToMigrate`, and what that COSTS is decided downstream from
            // the liveness — the only thing that can say whether a value exists
            // at all. A boundary's silence is not permission to skip a build.
            // The migration verdict is SUPPLIED, not computed here: it is decided
            // in `WorkerMain`, which is the process the app runs in and therefore
            // the only one that can reach the app's registry and its live cells.
            // Computing it in this mailbox would be computing it somewhere that
            // cannot see the value it is about.
            let final = AppRunState.RestartRequired (app.Project, first, rest, subject, liveness, migrationWorth, DateTime.UtcNow)
            let next = Idle final
            publish next
            match handle with
            | HostHandle host -> do! stopHost host
            | ThreadOnly -> ()
            setEnv restoreEnv
            reply.Reply final
            settle waiters final
            return! loop next []
        | Shutdown reply ->
          match owned with
          | Live (_, HostHandle host, restoreEnv) ->
            do! stopHost host
            setEnv restoreEnv
          | Live (_, ThreadOnly, _) | Idle _ -> ()
          settle waiters AppRunState.NotRunning
          reply.Reply()
      }
      loop (Idle AppRunState.NotRunning) [])

  member internal _.Agent = agent
  member _.State = snapshot.Value

  interface IDisposable with
    member _.Dispose() =
      try agent.PostAndReply((fun reply -> Shutdown reply), int Timeouts.appRunnerShutdown.TotalMilliseconds)
      with :? TimeoutException -> SageFs.Utils.Log.warn "[AppRunner] Shutdown timed out"
      (agent :> IDisposable).Dispose()

  interface IAsyncDisposable with
    member _.DisposeAsync() =
      ValueTask(task {
        try
          do! agent.PostAndAsyncReply((fun reply -> Shutdown reply), int Timeouts.appRunnerShutdown.TotalMilliseconds) |> Async.StartAsTask
        with :? TimeoutException -> SageFs.Utils.Log.warn "[AppRunner] Shutdown timed out"
        (agent :> IDisposable).Dispose() })

let create (timeouts: StartTimeouts) (setEnv: SetEnv) = new Runner(timeouts, setEnv)

/// Returns the running app unchanged when one is already running.
let start (runner: Runner) (project: string) (entry: EntryPoint) (plan: LaunchPlan) : Task<AppRunState> =
  runner.Agent.PostAndAsyncReply(fun reply -> Start(project, entry, plan, reply)) |> Async.StartAsTask

let stop (runner: Runner) (scope: StopScope) : Task<Result<AppRunState, string>> =
  runner.Agent.PostAndAsyncReply(fun reply -> Stop (scope, reply)) |> Async.StartAsTask

let state (runner: Runner) = runner.State

let hostlessApp (runner: Runner) = runner.Agent.PostAndAsyncReply HostlessAppState

/// Ends a running app because a save changed something only a rebuild can apply.
/// `subject` says how much to restart. The caller DECIDES it (the reload
/// planner owns that policy) and this only carries it, so the decision is made
/// once and every layer below acts on the same answer.
let requireRestart
    (runner: Runner)
    (first: SageFs.Features.ReloadPlanning.ReloadChange)
    (rest: SageFs.Features.ReloadPlanning.ReloadChange list)
    (subject: SageFs.GranularRestart.RestartSubject)
    (liveness: SageFs.LiveCount)
    (migrationWorth: SageFs.MigrationWorth)
    : Task<AppRunState> =
  runner.Agent.PostAndAsyncReply(fun reply -> RequireRestart(first, rest, subject, liveness, migrationWorth, reply))
  |> Async.StartAsTask

/// Completes when the app is no longer Running with this run id (or when
/// the token cancels, with whatever the state is then).
let awaitChange (runner: Runner) (runId: string) (ct: CancellationToken) : Task<AppRunState> =
  let waiter = TaskCompletionSource<AppRunState>(TaskCreationOptions.RunContinuationsAsynchronously)
  ct.Register(fun () -> waiter.TrySetResult(runner.State) |> ignore) |> ignore
  runner.Agent.Post(Await(runId, waiter))
  waiter.Task
