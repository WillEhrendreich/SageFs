module SageFs.Tests.AppRunnerTests

open System
open System.Collections.Concurrent
open System.Diagnostics
open System.IO
open System.Net
open System.Net.Http
open System.Net.Sockets
open System.Reflection
open System.Threading
open System.Threading.Tasks
open Microsoft.AspNetCore.Builder
open Expecto
open Expecto.Flip
open SageFs
open SageFs.AppRun

module Integration = SageFs.Tests.TestInfrastructure.Integration

let private freePort () =
  use l = new TcpListener(IPAddress.Loopback, 0)
  l.Start()
  (l.LocalEndpoint :?> IPEndPoint).Port

let private tempProject () =
  let dir = Path.Combine(Path.GetTempPath(), "sagefs-apprunner", Guid.NewGuid().ToString("N"))
  Directory.CreateDirectory dir |> ignore
  Path.Combine(dir, "App.fsproj")

/// For tests that start a web app: exactly what production uses (`Timeouts.appHostAppearGrace` and
/// `Timeouts.appHostStart`). A shorter grace made a web app read as a console app (`Endpoint = NoServer`)
/// when a cold ASP.NET host build on a loaded runner outlasted it.
let private timeouts : AppRunner.StartTimeouts = AppRunner.defaultTimeouts

/// For tests whose app is a console app: the grace has to EXPIRE for the runner to call it one, so it is short.
let private consoleTimeouts : AppRunner.StartTimeouts =
  { AppRunner.defaultTimeouts with HostAppearGrace = TestTimeouts.consoleAppGrace }

let private noEnv : AppRunner.SetEnv = fun _ -> ()

let private plan (project: string) = planLaunch project LaunchConfig.NoProfile PreviousAddress.NoPreviousAddress

let private serving (body: string) : AppRunner.EntryPoint =
  { Name = "Web.Program.main"
    Invoke = fun args ->
      let app = WebApplication.CreateBuilder(args).Build()
      app.MapGet("/", Func<string>(fun () -> body)) |> ignore
      app.Run()
      0 }

let private primaryUrl (state: AppRunState) =
  match state with
  | AppRunState.Running { Endpoint = AppEndpoint.Http (url, _) } -> url
  | other -> failtestf "expected a running web app, got %A" other

let private getBody (url: string) = task {
  use client = new HttpClient(Timeout = TestTimeouts.requestPatience)
  return! client.GetStringAsync(url)
}

[<Tests>]
let entryPointTests =
  testList "AppRunner entryPointOf" [
    testCase "WHY — AppRunner.entryPointOf — reads the compiler's entry point because scanning source guessed wrong" <| fun _ ->
      match AppRunner.entryPointOf (Assembly.GetExecutingAssembly()) with
      | Ok entry -> entry.Name |> Expect.equal "declaring type + method (this project's entry module is Program)" "Program.main"
      | Error e -> failtestf "expected the test assembly's entry point, got %s" e

    testCase "WHY — AppRunner.entryPointOf — a library has no entry point and says so because Run App needs an Exe" <| fun _ ->
      match AppRunner.entryPointOf typeof<RunRequest>.Assembly with
      | Error e -> e |> Expect.stringContains "names the assembly" "SageFs.Core"
      | Ok entry -> failtestf "a library must not have an entry point, got %s" entry.Name
  ]

[<Tests>]
let appRunnerTests =
  testList "AppRunner" [
    testTask "WHY — AppRunner.start — reports the address the app really listens on because the dashboard links to it" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project (serving "hello from the app") (plan project)
      let! kind = AppRunner.hostlessApp runner |> Async.StartAsTask
      kind |> Expect.equal "a cooperative web host does not block leveling" HostlessApp.NotRunning
      let url = primaryUrl state
      url |> Expect.stringStarts "a free loopback port, not the 5000 default" "http://127.0.0.1:"
      let! body = getBody url
      body |> Expect.equal "the app's own response" "hello from the app"
    }

    testTask "WHY — AppRunner.start — respects a URL pinned in the app's code because the app's own choice wins" {
      use runner = AppRunner.create timeouts noEnv
      let port = freePort ()
      let pinned : AppRunner.EntryPoint =
        { Name = "Web.Program.main"
          Invoke = fun args ->
            let app = WebApplication.CreateBuilder(args).Build()
            app.MapGet("/", Func<string>(fun () -> "pinned")) |> ignore
            app.Run(sprintf "http://127.0.0.1:%d" port)
            0 }
      let project = tempProject ()
      let! state = AppRunner.start runner project pinned (plan project)
      primaryUrl state |> Expect.equal "the pinned url" (sprintf "http://127.0.0.1:%d" port)
    }

    testTask "WHY — AppRunner.start — applies the launch environment before the entry point runs because the app reads it at startup" {
      let log = ConcurrentQueue<string>()
      let recordEnv : AppRunner.SetEnv = fun vars -> for (k, v) in vars do log.Enqueue(sprintf "env %s=%s" k v)
      use runner = AppRunner.create timeouts recordEnv
      let project = tempProject ()
      let entry : AppRunner.EntryPoint = { Name = "Tool.main"; Invoke = fun _ -> log.Enqueue "invoked"; 0 }
      let! _ = AppRunner.start runner project entry (plan project)
      let entries = log.ToArray() |> Array.toList
      let invokedAt = entries |> List.findIndex (fun e -> e = "invoked")
      let contentRootAt = entries |> List.findIndex (fun e -> e.StartsWith("env ASPNETCORE_CONTENTROOT=", StringComparison.Ordinal))
      (contentRootAt < invokedAt) |> Expect.isTrue "the content root is set before invoking the entry point"
    }

    testTask "WHY — AppRunner.start — a startup exception is Crashed with the app's own message because the user must see why their app failed" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let failing : AppRunner.EntryPoint =
        { Name = "Web.Program.main"; Invoke = fun _ -> raise (InvalidOperationException "Missing connection string 'Db'") }
      let! state = AppRunner.start runner project failing (plan project)
      match state with
      | AppRunState.Crashed (_, reason, _) -> reason |> Expect.stringContains "the app's own message" "Missing connection string 'Db'"
      | other -> failtestf "expected Crashed, got %A" other
    }

    testTask "WHY — AppRunner.start — an entry point that returns without a server is Exited with its code because tools and scripts finish" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project { Name = "Tool.main"; Invoke = fun _ -> 3 } (plan project)
      match state with
      | AppRunState.Exited (_, code, _) -> code |> Expect.equal "the entry point's exit code" 3
      | other -> failtestf "expected Exited, got %A" other
    }

    testTask "WHY — AppRunner.start — a console app that keeps running has no server because not every executable is a web app" {
      let release = TaskCompletionSource()
      use runner = AppRunner.create consoleTimeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project { Name = "Worker.main"; Invoke = fun _ -> release.Task.Wait(); 0 } (plan project)
      let! kind = AppRunner.hostlessApp runner |> Async.StartAsTask
      release.SetResult()
      kind |> Expect.equal "a thread-only app is reported as hostless" HostlessApp.Running
      match state with
      | AppRunState.Running app -> app.Endpoint |> Expect.equal "no server" AppEndpoint.NoServer
      | other -> failtestf "expected Running without a server, got %A" other
    }

    testTask "WHY — AppRunner.start — starting while running returns the running app because a second host would fight for the port" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! first = AppRunner.start runner project (serving "one") (plan project)
      let! second = AppRunner.start runner project (serving "two") (plan project)
      match first, second with
      | AppRunState.Running a, AppRunState.Running b -> b.RunId |> Expect.equal "the same run" a.RunId
      | other -> failtestf "expected the same running app twice, got %A" other
    }

    testTask "WHY — AppRunner.stop — stops the web host and frees its port because Stop App must not kill the session" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project (serving "bye") (plan project)
      let url = primaryUrl state
      let! stopped = AppRunner.stop runner StopScope.CurrentApp
      stopped |> Expect.equal "back to not running" (Ok AppRunState.NotRunning)
      let! reachable = task {
        try
          let! _ = getBody url
          return true
        with _ -> return false }
      reachable |> Expect.isFalse "the port no longer serves"
    }

    testTask "WHY — AppRunner.stop — a stop for a run that is already over leaves the live app running because it must not end a run someone started since" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project (serving "still here") (plan project)
      let url = primaryUrl state
      let! stopped = AppRunner.stop runner (StopScope.OnlyRun "an-earlier-run")
      stopped |> Expect.equal "the live app is untouched" (Ok state)
      let! body = getBody url
      body |> Expect.equal "it still serves" "still here"
    }

    testTask "WHY — AppRunner.stop — with nothing running is a no-op because stop must be idempotent" {
      use runner = AppRunner.create timeouts noEnv
      let! stopped = AppRunner.stop runner StopScope.CurrentApp
      stopped |> Expect.equal "still not running" (Ok AppRunState.NotRunning)
    }

    testTask "WHY — AppRunner.stop — a console app is refused with a hint because it cannot be stopped in place" {
      let release = TaskCompletionSource()
      use runner = AppRunner.create consoleTimeouts noEnv
      let project = tempProject ()
      let! _ = AppRunner.start runner project { Name = "Worker.main"; Invoke = fun _ -> release.Task.Wait(); 0 } (plan project)
      let! stopped = AppRunner.stop runner StopScope.CurrentApp
      release.SetResult()
      match stopped with
      | Error msg -> msg |> Expect.stringContains "tells the user what to do" "→"
      | Ok s -> failtestf "expected a refusal, got %A" s
    }

    testTask "WHY — AppRunner.awaitChange — completes when the app exits on its own because a dead app must not show as running" {
      use runner = AppRunner.create timeouts noEnv
      let appRef = TaskCompletionSource<WebApplication>()
      let entry : AppRunner.EntryPoint =
        { Name = "Web.Program.main"
          Invoke = fun args ->
            let app = WebApplication.CreateBuilder(args).Build()
            appRef.SetResult app
            app.Run()
            7 }
      let project = tempProject ()
      let! state = AppRunner.start runner project entry (plan project)
      let runId =
        match state with
        | AppRunState.Running app -> app.RunId
        | other -> failtestf "expected Running, got %A" other
      let! (app: WebApplication) = appRef.Task
      app.Lifetime.StopApplication()
      let! changed = AppRunner.awaitChange runner runId CancellationToken.None
      match changed with
      | AppRunState.Exited (_, code, _) -> code |> Expect.equal "the entry point's exit code" 7
      | other -> failtestf "expected Exited, got %A" other
    }

    testTask "WHY — AppRunner.start — concurrent runners each capture their own host because the hosting listener is process-global" {
      use r1 = AppRunner.create timeouts noEnv
      use r2 = AppRunner.create timeouts noEnv
      let p1 = tempProject ()
      let p2 = tempProject ()
      let! (states: AppRunState array) = Task.WhenAll<AppRunState> [| AppRunner.start r1 p1 (serving "one") (plan p1); AppRunner.start r2 p2 (serving "two") (plan p2) |]
      let! body1 = getBody (primaryUrl states.[0])
      let! body2 = getBody (primaryUrl states.[1])
      body1 |> Expect.equal "runner one serves its own app" "one"
      body2 |> Expect.equal "runner two serves its own app" "two"
    }
  ]

[<Tests>]
let requireRestartTests =
  let typeChange = SageFs.Features.ReloadPlanning.ReloadChange.TypeChanged "TodoItem"
  testList "AppRunner requireRestart" [
    testTask "WHY — AppRunner.requireRestart — ends a running web app as RestartRequired naming what changed and frees its port because the rebuilt app needs it" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project (serving "old code") (plan project)
      let url = primaryUrl state
      let! ended = AppRunner.requireRestart runner typeChange [] SageFs.GranularRestart.RestartSubject.Worker (SageFs.LiveCount.Unconsulted "no liveness source in this test") (SageFs.MigrationWorth.NoValueToMigrate "no boundary declared a migration in this test")
      match ended with
      | AppRunState.RestartRequired (p, first, rest, subject, _, _, _) ->
        subject
        |> Expect.equal "the subject the caller decided" SageFs.GranularRestart.RestartSubject.Worker
        p |> Expect.equal "the project" project
        first :: rest |> Expect.equal "what changed" [ typeChange ]
      | other -> failtestf "expected RestartRequired, got %A" other
      let! reachable = task {
        try
          let! _ = getBody url
          return true
        with _ -> return false }
      reachable |> Expect.isFalse "the port no longer serves"
    }

    testTask "WHY — AppRunner.requireRestart — settles a waiting long-poll because the daemon learns about the restart through it" {
      use runner = AppRunner.create timeouts noEnv
      let project = tempProject ()
      let! state = AppRunner.start runner project (serving "old code") (plan project)
      let runId =
        match state with
        | AppRunState.Running app -> app.RunId
        | other -> failtestf "expected Running, got %A" other
      let waiting = AppRunner.awaitChange runner runId CancellationToken.None
      let! _ = AppRunner.requireRestart runner typeChange [] SageFs.GranularRestart.RestartSubject.Worker (SageFs.LiveCount.Unconsulted "no liveness source in this test") (SageFs.MigrationWorth.NoValueToMigrate "no boundary declared a migration in this test")
      let! first = Task.WhenAny(waiting :> Task, Task.Delay(TestTimeouts.patienceInProcess))
      (first = (waiting :> Task)) |> Expect.isTrue "the long-poll settles instead of waiting forever"
      match waiting.Result with
      | AppRunState.RestartRequired _ -> ()
      | other -> failtestf "expected the long-poll to see RestartRequired, got %A" other
    }

    testTask "WHY — AppRunner.requireRestart — with nothing running changes nothing because only a running app restarts" {
      use runner = AppRunner.create timeouts noEnv
      let! state = AppRunner.requireRestart runner typeChange [] SageFs.GranularRestart.RestartSubject.Worker (SageFs.LiveCount.Unconsulted "no liveness source in this test") (SageFs.MigrationWorth.NoValueToMigrate "no boundary declared a migration in this test")
      state |> Expect.equal "still not running" AppRunState.NotRunning
    }
  ]

// ─── ManagedDependencyResolution (run_app + shadow copy + NuGet deps) ──────
//
// Bug, reproduced live: `POST /api/sessions/{sid}/run-app` on the documented
// Falco demo threw `FileNotFoundException: Could not load file or assembly
// 'Falco, Version=5.2.0.0'`. Root cause, confirmed empirically (a clean
// `dotnet fsi` process with the ASP.NET Core shared framework preloaded —
// exactly `SageFs.Host.exe`'s own <FrameworkReference> shape — reproduced
// the identical exception against the real built WebappDatastar sample, and
// installing this fix's resolver made it disappear): `ShadowCopy` shadow-
// copies ONLY a project's own top-level assembly into a directory that
// contains nothing else (by design — see `ShadowCopy.shadowCopyFile`'s doc
// comment); `resolveProjectAssembly`'s `Assembly.LoadFrom` on that shadow
// copy then has no way to find the project's NuGet/project-reference
// dependencies, because .NET only probes the directory an assembly was
// loaded from.

[<Tests>]
let managedDependencyResolutionTests =
  testList "AppRunner.ManagedDependencyResolution" [

    testCase "WHY — candidatePath is <root>/<name>.dll, absolute" <| fun _ ->
      AppRunner.ManagedDependencyResolution.candidatePath "/proj/bin/Debug/net10.0" "Falco"
      |> Expect.equal "matches the real on-disk layout dotnet build produces" (Path.GetFullPath "/proj/bin/Debug/net10.0/Falco.dll")

    testCase "candidatePath normalizes a relative root to an absolute path" <| fun _ ->
      AppRunner.ManagedDependencyResolution.candidatePath "relative/dir" "Falco"
      |> Path.IsPathRooted
      |> Expect.isTrue "every candidate must be rooted, like NativeResolution's candidates"
  ]

/// Repo root, located at RUNTIME from this assembly's own location — never a
/// build-time constant and never a hardcoded path (AGENTS.md: no hardcoded
/// Windows/absolute paths).
let private repoRoot = RepoPaths.repoPathFull [||]

/// The exact sample the reported bug used, and the one the website's own
/// demo documents. Its build output holds the real Falco/Falco.Markup/
/// Falco.Datastar NuGet dependencies this fix must make resolvable.
let private sampleProjectDir = Path.Combine(repoRoot, "samples", "demos", "SageFs.Samples.WebappDatastar")

let private sampleFsproj = Path.Combine(sampleProjectDir, "SageFs.Samples.WebappDatastar.fsproj")

let private sampleEntryAssembly = "SageFs.Samples.WebappDatastar.dll"

/// The framework this test process runs on. The sample takes the repo's default framework and the harness below is
/// built for the same one, so a case never loads an assembly built for a newer runtime than the one it runs on (the
/// lookup used to name net10.0 only, which the sample has not been built for since the repo moved to net11.0).
let private runtimeMoniker = sprintf "net%d.0" Environment.Version.Major

let private killTree (p: Process) =
  try p.Kill true with _ -> ()

/// `dotnet` in the repo root (its global.json SDK pin), with both streams drained while it runs. A command that does not
/// finish in `patience` is killed and reported as an Error, never left to hang the case.
let private runDotnet (args: string list) (patience: TimeSpan) : Task<Result<int * string * string, string>> = task {
  let psi = ProcessStartInfo(
    FileName = "dotnet",
    WorkingDirectory = repoRoot,
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    UseShellExecute = false,
    CreateNoWindow = true)
  for a in args do psi.ArgumentList.Add a
  // Like every place SageFs starts a build: without MSBuild's own resolution variables, which a child inherits from
  // THIS process. Other cases of the shard run beside this one, and a variable one of them leaves set for a moment
  // (MSBuildSDKsPath, once) made this build die in restore with "Build FAILED, 0 Error(s)" (#185).
  SageFs.Tests.TestInfrastructure.SpawnEnvironment.apply psi
  use p = Process.Start psi
  let stdout = p.StandardOutput.ReadToEndAsync()
  let stderr = p.StandardError.ReadToEndAsync()
  use cts = new CancellationTokenSource(patience)
  try
    do! p.WaitForExitAsync cts.Token
    let! out = stdout
    let! err = stderr
    return Ok (p.ExitCode, out, err)
  with :? OperationCanceledException ->
    killTree p
    return Error (sprintf "'dotnet %s' did not finish within %O" (String.concat " " args) patience)
}

/// Where the sample's build output is for this runtime, built first when nothing is there yet: a case states what it
/// needs and gets it, instead of skipping when a neighbouring stage has not produced it. Shared by the cases below, so
/// the build runs at most once per process. A build that fails fails every case that needs it, with the build's output.
/// What the machine looks like right now, for a failure whose own output is empty. A build that
/// dies with no diagnostics is usually contending with another build, and the message has to say
/// so itself rather than leave the next reader guessing at "Build FAILED, 0 Error(s)".
let private contentionNote () =
  try
    if File.Exists "/proc/loadavg" then sprintf " (load average %s)" (File.ReadAllText "/proc/loadavg" |> fun s -> s.Split([| '\n' |]).[0])
    else ""
  with _ -> ""

/// What a build that failed with no message of its own leaves to read (#185: "Determining projects to restore...
/// Build FAILED, 0 Error(s)" within a second, red in eight gate runs and green on all three reruns alone, so the
/// output of the failing run is the only evidence there is). The tail of MSBuild's own diagnostic-level log, the
/// limits this process runs under, and every dotnet or MSBuild process alive at that moment, which is what a
/// neighbour that starved it or raced it would look like.
let silentFailureEvidence (msbuildLog: string) : string =
  let tail =
    try File.ReadAllLines msbuildLog |> Array.rev |> Array.truncate 80 |> Array.rev |> String.concat "\n"
    with ex -> sprintf "(no msbuild log: %s)" ex.Message
  let limits =
    try
      File.ReadAllLines "/proc/self/limits"
      |> Array.filter (fun line -> line.StartsWith "Max processes" || line.StartsWith "Max open files")
      |> String.concat "\n"
    with _ -> "(limits unreadable)"
  let inotify =
    try (File.ReadAllText "/proc/sys/fs/inotify/max_user_instances").Trim() with _ -> "?"
  let neighbours =
    try
      Directory.GetDirectories "/proc"
      |> Array.choose (fun dir ->
        let pid = Path.GetFileName dir
        match pid |> Seq.forall Char.IsDigit with
        | false -> None
        | true ->
          try
            let command = (File.ReadAllText(Path.Combine(dir, "cmdline"))).Replace('\000', ' ').Trim()
            match command.Contains "dotnet" || command.Contains "MSBuild" with
            | true -> Some (sprintf "%s %s" pid (command.Substring(0, min 170 command.Length)))
            | false -> None
          with _ -> None)
      |> String.concat "\n"
    with _ -> "(processes unreadable)"
  sprintf "\n--- msbuild diagnostic log, last 80 lines:\n%s\n--- limits of this process:\n%s\ninotify max_user_instances=%s\n--- dotnet and MSBuild processes right now:\n%s" tail limits inotify neighbours

/// One process at a time builds these projects, and the lock has to survive two facts about this
/// suite. The gate runs five shards, each its own process, and on a clean tree each one decides the
/// sample is unbuilt and builds it: concurrent `dotnet build`s of one project race on its obj, the
/// loser fails before compiling, and its whole output is "Determining projects to restore...
/// Build FAILED, 0 Error(s)". It passed every rerun alone, which is exactly what a race between
/// siblings looks like. And a named Mutex is NOT the primitive for this: a Mutex is owned by the
/// thread that took it, while a task CE may resume on another thread and release it from there
/// ("Cannot release a lock that is not owned by the current thread" — measured, three runs in a
/// row). A FileStream opened with FileShare.None is: its handle IS the lock, so any thread may
/// close it, and a process that dies closes its handle and frees the next waiter, so no stale
/// lock outlives its owner.
///
/// WHERE the lock file lives decides whether it locks anything. It used to live in `Path.GetTempPath()`,
/// and the gate gives every tier a TMPDIR of its own (`integration-host-4of5.tmp`), so five shards each
/// took "the" lock in a private directory, none ever waited for another, and they all built at once.
/// Run against separate temp dirs, five copies of this suite lost builds to `MSB3371` on the sample's
/// obj; run against one shared temp dir, five of five passed. The lock now sits beside the test
/// assembly, which every shard of one checkout shares and no other checkout does, because the thing
/// being protected is that checkout's obj directories.
let rec acquireBuildLock (lockName: string) (deadline: DateTime) : Task<FileStream option> =
  task {
    let path = Path.Combine(AppContext.BaseDirectory, lockName + ".lock")
    try
      return Some (new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
    with :? System.IO.IOException ->
      if DateTime.UtcNow >= deadline then return None
      else
        do! Task.Delay TestTimeouts.buildLockRetry
        return! acquireBuildLock lockName deadline
  }

let private releaseBuildLock (gate: FileStream option) =
  match gate with
  | Some stream -> stream.Dispose()
  | None -> ()

let private sampleBuildLockName = "sagefs-tests-webappdatastar-sample-build"

let private webappDatastarSampleBinDir : Lazy<Task<string>> =
  lazy (
    task {
      let built () =
        [ "Release"; "Debug" ]
        |> List.map (fun cfg -> Path.Combine(sampleProjectDir, "bin", cfg, runtimeMoniker))
        |> List.tryFind (fun dir -> File.Exists(Path.Combine(dir, sampleEntryAssembly)))
      match built () with
      | Some dir -> return dir
      | None ->
        let! gate = acquireBuildLock sampleBuildLockName (DateTime.UtcNow + TestTimeouts.buildLockQueue)
        if gate.IsNone then
          return failwithf "the sample build lock was not taken within %O" TestTimeouts.buildLockQueue
        else
          try
            match built () with
            | Some dir -> return dir
            | None ->
              match! runDotnet [ "build"; sampleFsproj; "-c"; "Release"; "-f"; runtimeMoniker; "--nologo" ] TestTimeouts.workerSessionReady with
              | Error msg -> return failwith msg
              | Ok (exitCode, out, err) when exitCode <> 0 ->
                return failwithf "the WebappDatastar sample did not build for %s (exit=%d)%s:\n%s\n%s" runtimeMoniker exitCode (contentionNote ()) out err
              | Ok _ ->
                match built () with
                | Some dir -> return dir
                | None -> return failwithf "the sample built, but no %s landed under %s" sampleEntryAssembly (Path.Combine(sampleProjectDir, "bin"))
          finally
            releaseBuildLock gate })

[<Tests>]
let managedDependencyResolutionIntegrationTests =
  Integration.hostList "AppRunner.ManagedDependencyResolution (real sample)" [

    testTask "WHY — the shadow dir alone lacks Falco.dll (the bug's precondition)" {
      let! sampleBinDir = webappDatastarSampleBinDir.Value
      let shadowDir = SageFs.ShadowCopy.createShadowDir ()
      try
        let originalDll = Path.Combine(sampleBinDir, sampleEntryAssembly)
        let shadowDll = SageFs.ShadowCopy.shadowCopyFile shadowDir originalDll
        Path.GetDirectoryName shadowDll
        |> fun shadowedDir -> File.Exists(Path.Combine(shadowedDir, "Falco.dll"))
        |> Expect.isFalse "the shadow dir must contain ONLY the entry assembly — this is exactly why Assembly.LoadFrom alone fails"
      finally
        SageFs.ShadowCopy.cleanupShadowDir shadowDir
    }

    testTask "the original build output DOES have Falco.dll beside the entry assembly" {
      let! sampleBinDir = webappDatastarSampleBinDir.Value
      File.Exists(Path.Combine(sampleBinDir, "Falco.dll"))
      |> Expect.isTrue "the fix's whole premise: dotnet build already copied every dependency here"
    }

    // The real end-to-end proof, in a CLEAN child process: SageFs.Tests
    // itself references Falco (FalcoTests.fs, DashboardBrowserTests.fs), so
    // ANY in-process attempt to resolve "Falco" here would succeed via the
    // test process's own dependency graph regardless of whether this fix
    // works — a false positive. `Assembly.LoadFrom` alone never resolves a
    // loaded assembly's dependencies (that only happens lazily, when
    // something actually USES a member from them), so this proves the fix
    // directly by resolving "Falco" by name through the exact
    // `AssemblyLoadContext.Default` `Resolving` handler
    // `resolveProjectAssembly` installs, rather than by invoking the
    // sample's entry point (which would block forever on its own
    // `app.Run()`).
    //
    // Runs as a tiny compiled harness built via `<ProjectReference>` to the
    // REAL SageFs.Core.fsproj/SageFs.Host.fsproj — never `dotnet fsi`: this
    // repo pins FSharp.Core to a specific preview build
    // (Directory.Packages.props) independent of its TargetFramework,
    // and plain `dotnet fsi`'s own bundled FSharp.Core (whichever SDK it
    // resolves) never matches that exact identity, so `#r`-ing SageFs.Core.dll
    // into fsi throws its own unrelated FileLoadException before the test
    // logic even runs (confirmed empirically). A ProjectReference build
    // resolves the correct version transitively via central package
    // management, exactly like the real `SageFs.Host.exe` does.
    testTask "WHY — resolveProjectAssembly makes Falco resolvable in a clean process that never referenced it, via the REAL shipped code" {
      let! sampleBinDir = webappDatastarSampleBinDir.Value
      let coreFsproj = Path.Combine(repoRoot, "SageFs.Core", "SageFs.Core.fsproj")
      let hostFsproj = Path.Combine(repoRoot, "SageFs.Host", "SageFs.Host.fsproj")
      // The harness lives OUTSIDE the repo's directory tree, so it does not
      // inherit Directory.Packages.props' central FSharp.Core pin — its own
      // implicit F#-SDK FSharp.Core reference then "wins" as the primary
      // reference over the transitive want from SageFs.Core -> FCS (NU1605
      // package downgrade, confirmed empirically), and the harness runs
      // with the WRONG FSharp.Core physically present. Pin it explicitly to
      // the exact version this repo builds SageFs.Core/SageFs.Host against.
      let pinnedFSharpCore =
        let m =
          Text.RegularExpressions.Regex.Match(
            File.ReadAllText(Path.Combine(repoRoot, "Directory.Packages.props")),
            "\"FSharp\\.Core\"\\s+Version=\"([^\"]+)\"")
        match m.Success with
        | true -> Result.Ok m.Groups.[1].Value
        | false -> Result.Error "Directory.Packages.props has no FSharp.Core version for the harness to pin"
      match pinnedFSharpCore with
      | Result.Error why -> failtest why
      | Result.Ok fsharpCoreVersion ->
          let harnessDir = Path.Combine(Path.GetTempPath(), sprintf "sagefs-apprunner-harness-%s" (Guid.NewGuid().ToString("N").[..7]))
          // Beside the harness and not inside it: the harness project globs its own directory.
          let msbuildLog = harnessDir + ".msbuild.log"
          Directory.CreateDirectory harnessDir |> ignore
          try
            let harnessFsproj = Path.Combine(harnessDir, "Harness.fsproj")
            let harnessFsprojContent =
              // DisableImplicitFSharpCoreReference: the F# SDK otherwise
              // injects its OWN default FSharp.Core reference, which wins
              // MSBuild's assembly-conflict resolution as "primary" over
              // both an explicit PackageReference here AND the transitive
              // want from SageFs.Core -> FSharp.Compiler.Service — the
              // harness would then run against the wrong FSharp.Core
              // (confirmed empirically: 10.1.0.0, not the 11.0.0.0 every
              // SageFs.Core/.Host build actually needs) despite specifying
              // the version explicitly. Disabling it leaves exactly one
              // real candidate.
              sprintf
                "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <OutputType>Exe</OutputType>\n    <TargetFramework>%s</TargetFramework>\n    <DisableImplicitFSharpCoreReference>true</DisableImplicitFSharpCoreReference>\n  </PropertyGroup>\n  <ItemGroup>\n    <Compile Include=\"Program.fs\" />\n  </ItemGroup>\n  <ItemGroup>\n    <PackageReference Include=\"FSharp.Core\" Version=\"%s\" />\n  </ItemGroup>\n  <ItemGroup>\n    <ProjectReference Include=\"%s\" />\n    <ProjectReference Include=\"%s\" />\n  </ItemGroup>\n</Project>\n"
                runtimeMoniker fsharpCoreVersion coreFsproj hostFsproj
            let harnessProgramContent =
              String.concat "\n" [
                "open System.IO"
                "open System.Reflection"
                "open System.Runtime.Loader"
                ""
                "[<EntryPoint>]"
                "let main argv ="
                "  match argv with"
                "  | [| sampleBinDir |] ->"
                "    let shadowDir = SageFs.ShadowCopy.createShadowDir ()"
                "    let originalDll = Path.Combine(sampleBinDir, \"SageFs.Samples.WebappDatastar.dll\")"
                "    let shadowDll = SageFs.ShadowCopy.shadowCopyFile shadowDir originalDll"
                "    match SageFs.AppRunner.resolveProjectAssembly [ (\"proj\", shadowDll) ] [] \"proj\" with"
                "    | Error e -> printfn \"RESOLVE_ERROR: %s\" e; 1"
                "    | Ok _ ->"
                "      try"
                "        let falco = AssemblyLoadContext.Default.LoadFromAssemblyName(AssemblyName(\"Falco\"))"
                "        printfn \"RESOLVED_FALCO: %s\" falco.FullName"
                "        0"
                "      with ex ->"
                "        printfn \"FALCO_FAILED: %s: %s\" (ex.GetType().FullName) ex.Message"
                "        2"
                "  | _ ->"
                "    printfn \"USAGE: harness <sampleBinDir>\""
                "    3"
              ]
            File.WriteAllText(harnessFsproj, harnessFsprojContent)
            File.WriteAllText(Path.Combine(harnessDir, "Program.fs"), harnessProgramContent)
            // The harness is a fresh directory, but it references SageFs.Core and SageFs.Host, so building it
            // rebuilds those two projects in THIS checkout's shared obj directories, the same state every
            // other shard of the checkout touches. One build at a time, under the lock that sits beside the
            // test assembly (see `acquireBuildLock`). There is no retry: a build that fails under the lock
            // has failed for a reason, and the failure prints that reason.
            let! (gate: FileStream option) = acquireBuildLock sampleBuildLockName (DateTime.UtcNow + TestTimeouts.buildLockQueue)
            if gate.IsNone then
              failtestf "the harness build lock was not taken within %O" TestTimeouts.buildLockQueue
            let! built =
              task {
                try
                  return!
                    runDotnet
                      [ "build"; harnessFsproj; "-c"; "Debug"; "--nologo"; sprintf "-flp:LogFile=%s;Verbosity=diagnostic" msbuildLog ]
                      TestTimeouts.workerSessionReady
                finally
                  releaseBuildLock gate
              }
            match built with
            | Error msg -> failtest msg
            | Ok (buildExit, buildOut, buildErr) when buildExit <> 0 ->
              failtestf "harness build failed (exit=%d)%s:\n%s\n%s%s" buildExit (contentionNote ()) buildOut buildErr (silentFailureEvidence msbuildLog)
            | Ok _ ->
              let harnessDll = Path.Combine(harnessDir, "bin", "Debug", runtimeMoniker, "Harness.dll")
              let! ran = runDotnet [ "exec"; harnessDll; sampleBinDir ] TestTimeouts.patienceInProcess
              match ran with
              | Error msg -> failtest msg
              | Ok (_, out, err) ->
                out
                |> Expect.stringContains (sprintf "expected the fix to resolve Falco in a clean process (stderr=%s)" err) "RESOLVED_FALCO:"
          finally
            try Directory.Delete(harnessDir, true) with _ -> ()
            try File.Delete msbuildLog with _ -> ()
    }
  ]

[<Tests>]
let projectNotLoadedRefusalTests =
  // "X is not loaded in this session" told the reader nothing about what the
  // session DID hold, which is the one fact you need to tell a wrong path from
  // a session that is missing its project. The release gate hit this refusal
  // once and left no way to tell which of the two it was.
  testList "AppRunner.resolveProjectAssembly refusal" [
    testCase "a refusal names the project that was asked for and every project the session does hold" <| fun _ ->
      let held = [ ("/repo/a/A.fsproj", "/shadow/A.dll"); ("/repo/b/B.fsproj", "/shadow/B.dll") ]
      match AppRunner.resolveProjectAssembly held [] "/repo/c/C.fsproj" with
      | Ok _ -> failtest "C is not in the session, so this must be a refusal"
      | Error reason ->
        reason |> Expect.stringContains "the asked-for project is named" "/repo/c/C.fsproj"
        reason |> Expect.stringContains "the first held project is named" "/repo/a/A.fsproj"
        reason |> Expect.stringContains "the second held project is named" "/repo/b/B.fsproj"

    testCase "a session that holds nothing says so, instead of listing nothing" <| fun _ ->
      match AppRunner.resolveProjectAssembly [] [] "/repo/c/C.fsproj" with
      | Ok _ -> failtest "an empty session cannot resolve anything"
      | Error reason ->
        reason |> Expect.stringContains "the empty case is stated in words" "no projects"
  ]

[<Tests>]
let silentFailureEvidenceTests =
  testList "AppRunner harness build evidence" [
    testCase "WHY - a build that fails with no message of its own still leaves its log tail, its limits and a process listing, so the next red names its cause" <| fun _ ->
      let log = Path.GetTempFileName()
      try
        File.WriteAllLines(log, [ for i in 1 .. 100 -> sprintf "line %d" i ])
        let evidence = silentFailureEvidence log
        evidence |> Expect.stringContains "the last line of the log is there" "line 100"
        evidence |> Expect.stringContains "and the first line kept" "line 21\n"
        evidence.Contains "line 20\n" |> Expect.isFalse "and nothing before the last 80"
        evidence |> Expect.stringContains "the limits the test process runs under" "Max open files"
        evidence |> Expect.stringContains "the process listing is there" "dotnet and MSBuild processes right now"
      finally
        File.Delete log

    testCase "a log that was never written is said so, instead of throwing while a failure is being explained" <| fun _ ->
      silentFailureEvidence (Path.Combine(Path.GetTempPath(), "no-such-msbuild-log-" + Guid.NewGuid().ToString "N"))
      |> Expect.stringContains "the missing log is named as missing" "no msbuild log"
  ]
