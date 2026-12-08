open Expecto
open System
open System.IO
open VerifyExpecto
open VerifyTests

[<EntryPoint>]
let main argv =
  // One pass deadline for every wait, before any test module asks for a timeout. CI publishes it;
  // a local run gets the same single ceiling instead of a per-wait clock.
  SageFs.Tests.LoadBudget.ensureDeadline ()

  // A guard test starts this assembly again to click a getter that would end its process (GuardChildTests). That is
  // not a test run, so it answers and leaves before anything of the runner is set up.
  match SageFs.Tests.GuardChild.tryRun argv with
  | SageFs.Tests.GuardChild.ChildRun.Ran exitCode -> exitCode
  | SageFs.Tests.GuardChild.ChildRun.NotAChild ->

  // A sandbox test runs a whole-process fact (a collection, a fresh pool) in a process of its own, so no other case's threads
  // are in it (SandboxChild). Same shape: it answers and leaves before the runner is set up.
  match SageFs.Tests.SandboxChild.tryRun argv with
  | SageFs.Tests.SandboxChild.ChildRun.Ran exitCode -> exitCode
  | SageFs.Tests.SandboxChild.ChildRun.NotAChild ->

  // A metadata-delta test applies a delta in a process of its own, because applying one cannot be undone
  // (DeltaChild). Same shape: it answers and leaves before the runner is set up.
  match SageFs.Tests.DeltaChild.tryRun argv with
  | SageFs.Tests.DeltaChild.ChildRun.Ran exitCode -> exitCode
  | SageFs.Tests.DeltaChild.ChildRun.NotAChild ->

  // Before any tier starts Expecto: its default logger swaps the console writers for an
  // ANSI writer whose two paths lock in opposite orders, which hung gate runs (see
  // RunnerLogging). One plain logger for every entry point below.
  SageFs.Tests.RunnerLogging.install argv (new SageFs.Tests.RunnerLogging.ConsoleOutWriter())
  // Off unless SAGEFS_POOL_SAMPLE names a file: records how long a trivial pool work item waits to start.
  SageFs.Tests.TestInfrastructure.PoolSampler.startIfRequested ()
  // The pool adds a thread about every half second once its threads are busy, and the suite's CPU-bound and blocking
  // cases hold them at times (a marker item waited 1.36 s in one measured run). A floor makes a thread at once.
  let _, ioThreads = System.Threading.ThreadPool.GetMinThreads()
  System.Threading.ThreadPool.SetMinThreads(SageFs.Tests.TestMagnitudes.poolMinWorkerThreads, ioThreads) |> ignore
  // Restamp the README test-count badge + property count from the live source.
  let isUpdateBadge = argv |> Array.exists (fun a -> a = "--update-badge")
  match isUpdateBadge with
  | true ->
    let r = SageFs.Tests.TestCountBadge.updateReadme ()
    printfn "README test-count badge: total=%d properties=%d changed=%b" r.Total r.Properties r.Changed
    0
  | false ->

  let isReleaseReadiness = argv |> Array.exists (fun arg -> arg = "--release-readiness")
  match isReleaseReadiness with
  | true ->
    let errors =
      System.IO.File.ReadAllText SageFs.Tests.DefinitionOfDoneTests.matrixPath
      |> SageFs.Tests.DefinitionOfDoneTests.validateMatrix true (DateOnly.FromDateTime DateTime.UtcNow)
    match errors with
    | [] -> 0
    | failures ->
      failures |> List.iter (eprintfn "QUALITY GATE: %s")
      1
  | false ->

  // Run mutation score report if --mutation-score flag is passed
  let isMutationScore = argv |> Array.exists (fun a -> a = "--mutation-score")
  match isMutationScore with
  | true ->
    // Remove the --mutation-score / --threshold args from the argv used for
    // per-mutant filters.
    let threshold =
      let rec parse = function
        | "--threshold" :: value :: _ ->
          match Double.TryParse(value) with
          | true, v -> Some v
          | _ -> None
        | _ :: rest -> parse rest
        | [] -> None
      // The bar is every mutant killed unless a run says otherwise. It used to default to 0.0, a bar that
      // no run can miss, and four stale cases (a planner that changed under them) sat listed as "survivors
      // under the bar" in every gate until a person read the log.
      let everyMutantKilled = 100.0
      parse (Array.toList argv)
      |> Option.defaultValue everyMutantKilled
    let mutationTests =
      testList "Mutation Score" [
        HotReloadStateMutationTests.hotReloadMutationTests
        SageFsErrorMutationTests.sageFsErrorMutationTests
        SessionLifecycleMutationTests.sessionLifecycleMutationTests
        CoverageViewMutationTests.coverageViewMutationTests
        CoverageViewProjectMutationTests.coverageViewProjectMutationTests
        RestartPolicyBoundaryMutationTests.restartPolicyBoundaryMutationTests
        WatchdogMutationTests.watchdogMutationTests
        SessionOperationsMutationTests.sessionOperationsMutationTests
        WorkflowTypesMutationTests.workflowTypesMutationTests
        AffordancesMutationTests.affordancesMutationTests
        BinaryPrimitivesMutationTests.binaryPrimitivesMutationTests
        TestCachePersistenceMutationTests.testCachePersistenceMutationTests
        EvalStoreMutationTests.evalStoreMutationTests
        SessionDisplayMutationTests.sessionDisplayMutationTests
        ReloadPlanningDecisionMutationTests.reloadPlanningDecisionMutationTests
        CohortGitMutationTests.cohortGitMutationTests
        SseWriterCohortMutationTests.sseWriterCohortMutationTests
        TypeDesignMutationTests.typeDesignMutationTests
        EventsStreamScopeMutationTests.eventsStreamScopeMutationTests
        McpBridgeMutationTests.mcpBridgeMutationTests
      ]
    // Honest mutation accounting: each mutant is one test case that PASSES only
    // when the mutant is killed (real <> mutant). Deriving the score from the
    // run's aggregate exit code makes it binary theater — one survivor zeroes
    // the score and the threshold is inert. Instead, run each mutant case
    // individually and tally killed/survived per mutant, so the reported score
    // and threshold are measured, never guessed.
    let rec flattenTests (t: Expecto.Test) : (string * Expecto.Test) list =
      match t with
      | Expecto.TestLabel (name, inner, _) ->
        match inner with
        | Expecto.TestCase _ -> [ name, t ]
        | _ -> flattenTests inner
      | Expecto.TestCase _ -> [ "", t ]
      | Expecto.TestList (tests, _) -> tests |> List.collect flattenTests
      | Expecto.Sequenced (_, inner) -> flattenTests inner
    let mutants = flattenTests mutationTests
    let totalMutations = mutants.Length
    let outcomes =
      mutants
      |> List.map (fun (caseName, caseTest) ->
          // `caseTest` IS the single mutant, so it runs as-is. It used to be
          // selected with --filter-test-case, whose comment claimed "no test
          // matched" exits 2 and counts as a survivor. Measured: a filter that
          // matches nothing exits 0 having run zero tests — so a mutant that
          // never executed would have been scored KILLED.
          let summary = ref None
          let handler =
            CLIArguments.Append_Summary_Handler(Tests.SummaryHandler(fun s -> summary.Value <- Some s))
          let exitCode = Tests.runTestsWithCLIArgs [ handler ] [||] caseTest
          // Killed only when exactly this one case executed and passed —
          // fail-closed: an unexecuted mutant cannot inflate the score.
          let ranAndPassed =
            match summary.Value with
            | Some s -> s.passed.Length = 1 && s.failed.IsEmpty && s.errored.IsEmpty
            | None -> false
          caseName, (exitCode = 0 && ranAndPassed))
    let killed = outcomes |> List.filter snd |> List.length
    let survivors =
      outcomes |> List.filter (fun (_, isKilled) -> not isKilled) |> List.map fst
    let score = (float killed / float totalMutations) * 100.0
    printfn ""
    printfn "═══════════════════════════════════════════════════════════════"
    printfn "  MUTATION SCORE REPORT"
    printfn "═══════════════════════════════════════════════════════════════"
    printfn "  Killed (passed):  %d" killed
    printfn "  Total mutations:  %d" totalMutations
    printfn "  ────────────────────────────────────────────"
    printfn "  Mutation score:    %.1f%%" score
    printfn "  Threshold:         %.1f%%" threshold
    printfn "═══════════════════════════════════════════════════════════════"
    if survivors.Length > 0 then
      printfn "✗ Surviving mutants:"
      survivors |> List.iter (printfn "    - %s")
    // WHY the gate is the measured score alone, and survivors are reported but
    // not independently fatal: the previous condition was
    // `survivors.Length = 0 && score >= threshold`, which made the threshold
    // inert — any survivor failed the run no matter what bar was configured.
    // That is the same binary theater the per-mutant tally above exists to
    // replace, reimposed one layer up, and it produced a self-contradicting
    // message in CI: "mutation score 99.3% below threshold 0.0%".
    //
    // Survivors are always listed (above) whether the gate passes or not, so
    // raising the bar is a deliberate act rather than something a green run
    // hides. Keeping the threshold honest matters more than failing on every
    // survivor, because a gate that cannot be satisfied gets bypassed.
    let mutationTally : SageFs.Tests.TestInfrastructure.TrustSignal.Tally =
      { Passed = killed; Failed = 0; Errored = 0; Ignored = 0 }
    let mutationVerdict =
      match score >= threshold, survivors.Length, outcomes.Length with
      | _, _, 0 -> SageFs.Tests.TestInfrastructure.TrustSignal.NothingRan
      | true, 0, _ -> SageFs.Tests.TestInfrastructure.TrustSignal.Trusted
      | true, n, _ -> SageFs.Tests.TestInfrastructure.TrustSignal.SurvivorsUnderBar n
      | false, n, _ -> SageFs.Tests.TestInfrastructure.TrustSignal.TestsFailed (n, 0)
    let mutationExit =
      SageFs.Tests.TestInfrastructure.TrustSignal.Verdict.exitCode
        (match score >= threshold with true -> 0 | false -> 1) mutationVerdict
    SageFs.Tests.TestInfrastructure.TrustSignal.record
      { SageFs.Tests.TestInfrastructure.TrustSignal.rowOf
          "--mutation-score" totalMutations mutationTally [] mutationVerdict mutationExit with
          Ran = outcomes.Length
          Failed = survivors.Length }
    match score >= threshold with
    | true ->
      match survivors.Length with
      | 0 -> printfn "✓ All %d mutants killed — mutation score %.1f%% meets threshold %.1f%%" totalMutations score threshold
      | n -> printfn "✓ Mutation score %.1f%% meets threshold %.1f%% (%d survivor(s) listed above, under the bar)" score threshold n
      Environment.Exit 0
      0
    | false ->
      printfn "✗ Mutation score %.1f%% is below threshold %.1f%% — %d of %d mutants survived" score threshold survivors.Length totalMutations
      Environment.Exit 1
      1
  | false ->

  // Build the FSI host into the shared host cache and exit. The pipeline runs
  // this ONCE before the test tiers start, then points every tier (every host
  // shard, every browser runner's daemon) at the same cache, so no shard pays
  // a cold host build. Concurrent readers are safe: FsiHostBuild.ensureBuilt
  // builds under a file lock and re-checks after waiting.
  // One host per SDK a case can ask for: the pinned one and every other installed SDK (`TierSchedule.hostPrebuildSdks`),
  // built in parallel (each is its own cache key and its own build lock), so a net10 case finds its host built instead of
  // paying a cold build inside the case. A cache hit costs well under a second.
  let ensureHostPrebuilt () : Result<(string * SageFs.FsiHostBuild.HostBuild) list, string> =
    let sharedHostCache = Path.Combine(Path.GetTempPath(), "sagefs-fsihost-test-cache")
    match Environment.GetEnvironmentVariable SageFs.IsolatedFsiSession.HostCacheEnvironmentVariable with
    | null | "" -> Environment.SetEnvironmentVariable(SageFs.IsolatedFsiSession.HostCacheEnvironmentVariable, sharedHostCache)
    | _ -> ()
    let cache = SageFs.IsolatedFsiSession.hostCacheRoot ()
    let dotnet = SageFs.IsolatedFsiSession.dotnetPath ()
    let repoRoot = RepoPaths.repoPathFull [||]
    // An old SDK left installed on the machine is not a target. Building a host for it fails to parse current F# syntax
    // and only wastes a prebuild slot; the tiers ask only for SDKs the tool ships for.
    let installed =
      SageFs.FsiHostBuild.installedSdkVersions dotnet
      |> Result.defaultValue []
      |> SageFs.FsiHostBuild.supportedSdkVersions
    SageFs.FsiHostBuild.resolveSdkVersion dotnet repoRoot
    |> Result.map (fun pinned -> SageFs.Build.TierSchedule.hostPrebuildSdks pinned installed)
    |> Result.mapError SageFs.FsiHostBuild.describeBuildError
    |> Result.bind (fun sdks ->
      let built =
        sdks
        |> Array.ofList
        |> Array.Parallel.map (fun sdk ->
          SageFs.FsiHostBuild.ensureBuilt dotnet sdk cache
          |> Result.map (fun build -> sdk, build)
          |> Result.mapError (fun e -> sprintf "SDK %s: %s" sdk (SageFs.FsiHostBuild.describeBuildError e)))
        |> List.ofArray
      match built |> List.choose (function Result.Error e -> Some e | Result.Ok _ -> None) with
      | [] -> Result.Ok (built |> List.choose (function Result.Ok b -> Some b | Result.Error _ -> None))
      | errors -> Result.Error (String.concat "; " errors))

  match argv |> Array.contains "--prebuild-host" with
  | true ->
    match ensureHostPrebuilt () with
    | Result.Ok builds ->
      for sdk, build in builds do
        match build with
        | SageFs.FsiHostBuild.Built dll -> printfn "FSI host for SDK %s: built, %s" sdk dll
        | SageFs.FsiHostBuild.Reused dll -> printfn "FSI host for SDK %s: cached, %s" sdk dll
      printfn "FSI host prebuilt for %d SDK(s) into %s" builds.Length (SageFs.IsolatedFsiSession.hostCacheRoot ())
      Environment.Exit 0
      0
    | Result.Error reason ->
      eprintfn "could not pre-build the FSI host: %s" reason
      Environment.Exit 1
      1
  | false ->

  // The ratchet lane: ONLY the registered ratchets (TestInfrastructure.Ratchet) —
  // the budget, literal-count, stale-generated-page and CI-wiring tests, which are
  // pure reads of the tree. CI runs this straight after the build and stops the
  // pipeline on red; scripts/ship.fsx runs it before it bumps anything. The lane is
  // selected by the identity of the registered test bodies, never by a name filter,
  // and it runs through TrustSignal.run, so zero ratchets registered or ran is
  // NothingRan (exit 3) and the run prints its own TRUST row.
  // `--ratchets --tighten` lowers each budget table to its current count instead
  // (never raising one) and prints what it changed.
  match argv |> Array.contains SageFs.Tests.TestInfrastructure.Ratchet.entryPoint with
  | true ->
    let repoRoot = RepoPaths.repoPathFull [||]
    match argv |> Array.contains "--tighten" with
    | true ->
      let outcome =
        SageFs.Tests.TestInfrastructure.Ratchet.Tighten.run
          (fun relative -> File.ReadAllText(Path.Combine(repoRoot, relative)))
          (fun relative text -> File.WriteAllText(Path.Combine(repoRoot, relative), text))
          (SageFs.Tests.TestInfrastructure.Ratchet.tables ())
      match outcome with
      | Result.Ok (changes, over) ->
        changes |> List.iter (fun c -> printfn "tightened %s: %s %d -> %d" c.Table c.Key c.From c.To)
        over |> List.iter (fun (table, key, count, budget) -> printfn "OVER BUDGET, left alone, %s: %s is %d, budget %d" table key count budget)
        printfn "tighten: %d budget(s) lowered, %d over budget. Rebuild SageFs.Tests before the next --ratchets run." changes.Length over.Length
        Environment.Exit 0
        0
      | Result.Error reason ->
        eprintfn "tighten: nothing is trusted after this: %s" reason
        Environment.Exit 1
        1
    | false ->
      let laneArgv = argv |> Array.filter (fun a -> a <> SageFs.Tests.TestInfrastructure.Ratchet.entryPoint)
      let result =
        SageFs.Tests.TestInfrastructure.TrustSignal.run
          SageFs.Tests.TestInfrastructure.Ratchet.entryPoint laneArgv (SageFs.Tests.TestInfrastructure.Ratchet.laneSuite ())
      Environment.Exit result
      result
  | false ->

  // Run EVERY self-contained [Integration] suite — real FSI sessions, real
  // SageFs.Host spawns, Harmony detours, real daemons on reserved ports with
  // isolated SAGEFS_DATA_DIRs, the HTTP API against the samples. The set is
  // structural: every suite registered as `Integration.Host`
  // (TestInfrastructure.Integration), so a new host suite runs here by
  // construction. Suites that need a browser or VS Code are registered against
  // their own entry points (--integration-browser/-hr/-lt below).
  //
  // `--shard k/n` runs only this process's share. The suites are sequenced
  // WITHIN a process because they share in-process state (below); that reason
  // ends at the process boundary, so n shard processes run concurrently. Every
  // shard computes the same balanced partition (TierPlan.assign) from the same
  // recorded per-suite durations (SAGEFS_SUITE_DURATIONS), so together they run
  // each suite exactly once with no coordination. Measured per-suite seconds go
  // to SAGEFS_SUITE_TIMINGS_OUT for the next run's balancing.
  let isIntegrationHost = argv |> Array.exists (fun a -> a = "--integration-host")
  match isIntegrationHost with
  | true ->
    let shard = SageFs.Build.TierPlan.shardOfArgs argv
    let shardlessArgv =
      match shard with
      | Some s -> argv |> Array.filter (fun a -> a <> "--integration-host" && a <> "--shard" && a <> sprintf "%d/%d" s.Index s.Count)
      | None -> argv |> Array.filter (fun a -> a <> "--integration-host")
    // The suites registered as concurrent (Integration.hostListConcurrent) run their cases in parallel, and Expecto starts
    // that many at a time: as many as there are host slots, so no case waits for a slot with its clock running (a case's
    // seconds are what the partition balances on). A run that names its own count keeps it.
    let hostArgv =
      match shardlessArgv |> Array.contains "--parallel-workers" with
      | true -> shardlessArgv
      | false -> Array.append shardlessArgv [| "--parallel-workers"; string SageFs.Tests.TestMagnitudes.concurrentHosts |]
    match ensureHostPrebuilt () with
    | Result.Ok _ -> ()
    | Result.Error reason -> eprintfn "warning: could not pre-build the FSI host: %s" reason
    let suiteName (i: int) (t: Expecto.Test) =
      match t with
      | Expecto.TestLabel (name, _, _) -> name
      | _ -> sprintf "host suite #%d" i
    let allSuites = SageFs.Tests.TestInfrastructure.Integration.hostSuites () |> List.mapi (fun i t -> suiteName i t, t)
    let readDurations (var: string) : Map<string, float> =
      match Environment.GetEnvironmentVariable var with
      | null | "" -> Map.empty
      | path ->
        try System.Text.Json.JsonSerializer.Deserialize<Map<string, float>>(File.ReadAllText path)
        with _ -> Map.empty
    let mine, tierName =
      match shard with
      | None -> allSuites, "--integration-host"
      | Some s ->
        let plan =
          SageFs.Build.TierPlan.assign s.Count (readDurations "SAGEFS_SUITE_DURATIONS") (allSuites |> List.map fst)
        allSuites |> List.filter (fun (name, _) -> plan[name] = s.Index),
        sprintf "--integration-host[%d/%d]" s.Index s.Count
    // Sequenced: these suites share process-global state — the one
    // TestInfrastructure.globalActorResult FSI actor (which the reset suites
    // reset), Harmony patches, environment variables. Run in parallel, a reset
    // in one suite lands mid-eval in another (observed: "State: WarmingUp",
    // "Expected Active phase, got Initializing" in suites that pass alone).
    let hostIntegrationTests =
      testSequenced (testList "Integration (host)" (mine |> List.map snd))
    let recordSuiteTimings (s: Expecto.Impl.TestRunSummary) =
      match Environment.GetEnvironmentVariable "SAGEFS_SUITE_TIMINGS_OUT" with
      | null | "" -> ()
      | path ->
        let timings =
          s.passed @ s.failed @ s.errored @ s.ignored
          |> List.choose (fun (flat, summary) ->
            match flat.name with
            | _ :: suite :: _ -> Some (suite, summary.duration.TotalSeconds)
            | _ -> None)
          |> List.groupBy fst
          // A concurrent suite's cases overlap, so what the partition balances on is their sum over the slots.
          |> List.map (fun (suite, xs) ->
            suite,
            SageFs.Tests.TestInfrastructure.Integration.suiteWallSeconds
              (SageFs.Tests.TestInfrastructure.Integration.concurrencyOf suite)
              (xs |> List.sumBy snd))
          |> Map.ofList
        try File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize timings) with _ -> ()
    let result =
      SageFs.Tests.TestInfrastructure.TrustSignal.runObserved
        SageFs.Tests.TestInfrastructure.TrustSignal.record recordSuiteTimings tierName hostArgv hostIntegrationTests
    Environment.Exit result
    result
  | false ->

  // Run the [Integration] Dashboard browser journeys (Playwright.NET) with the
  // daemon lifecycle owned in-process: boot an isolated daemon on reserved
  // ports, create a Ready session on the WebappDatastar sample, run the
  // journeys, tear down. CI invokes this with --integration-browser after a
  // Release build (plus `playwright install chromium` for the .NET driver).
  let isIntegrationBrowser = argv |> Array.exists (fun a -> a = "--integration-browser")
  match isIntegrationBrowser with
  | true ->
    SageFs.Tests.DashboardBrowserRunner.prebuildJourneySamples ()
    let result = SageFs.Tests.DashboardBrowserRunner.runBrowserJourneys argv
    Environment.Exit result
    result
  | false ->

  // Run the [Integration] hot-reload dashboard browser journeys (Playwright.NET)
  // against a HotReload session on the WebAppFixture: real file save -> the SAME
  // running app serves the new value, observed from the dashboard page. CI
  // invokes this with --integration-hr after a Release build (same shape as
  // --integration-host / --integration-browser).
  let isIntegrationHr = argv |> Array.exists (fun a -> a = "--integration-hr")
  match isIntegrationHr with
  | true ->
    let result = SageFs.Tests.DashboardBrowserRunner.runHotReloadBrowserJourneys argv
    Environment.Exit result
    result
  | false ->

  // The two run_app hot-reload latency series, one tier each. A series starts the daemon it measures (the route is
  // read when a daemon starts a worker), so it needs nothing from the --integration-hr runner above and runs without
  // that runner's daemon, fixtures and sessions. The restart series (20 saves, each a rebuild and a new worker) is the
  // longest case in the gate, so a tier of its own sets the hr wall at that one case instead of behind the journeys.
  let runSeriesTier (series: SageFs.Tests.HotReloadLatency.Series) : int =
    let result = SageFs.Tests.HotReloadLatencyTests.runSeriesTier series argv
    Environment.Exit result
    result
  match argv |> Array.contains SageFs.Tests.TestInfrastructure.Integration.hrRestartEntryPoint with
  | true -> runSeriesTier SageFs.Tests.HotReloadLatency.Series.RestartSaveToServed
  | false ->
  match argv |> Array.contains SageFs.Tests.TestInfrastructure.Integration.hrDeltaEntryPoint with
  | true -> runSeriesTier SageFs.Tests.HotReloadLatency.Series.DeltaSaveToServed
  | false ->

  // The patched-save growth series (PERF-1): 150 patched saves on one fresh session, read as three windows. It needs
  // the HR runner's daemon and net11 fixture but none of its journeys, so it boots them itself and runs alone.
  match argv |> Array.contains SageFs.Tests.TestInfrastructure.Integration.hrGrowthEntryPoint with
  | true ->
    let result = SageFs.Tests.DashboardBrowserRunner.runHotReloadGrowthSeries argv
    Environment.Exit result
    result
  | false ->

  // Run the [Integration] live-testing dashboard browser journeys
  // (Playwright.NET) against a session on the FromCSharp sample: enable live
  // testing through the panel -> 11 tests discovered/passing -> edit Hello.fs
  // on disk -> the panel shows the failing test -> revert -> all green again.
  // CI invokes this with --integration-lt after a Release build.
  let isIntegrationLt = argv |> Array.exists (fun a -> a = "--integration-lt")
  match isIntegrationLt with
  | true ->
    let result = SageFs.Tests.DashboardBrowserRunner.runLiveTestingBrowserJourneys argv
    Environment.Exit result
    result
  | false ->

  // The CDP-driven VS Code DoD journeys (HR-VSC-E2E, LT-VSC-E2E) that used
  // to run here via --integration-vsc were retired 2026-09-12 — see issue
  // #133 and VscodeCommandProofTests.fs's header. That file's tests are
  // registered under Integration.hostList and run via --integration-host
  // like every other real-daemon [Integration] suite; no separate CLI flag
  // or runner is needed.

  // Run the [Integration] dashboard disconnect-indicator browser journeys
  // (Playwright.NET): the daemon dying mid-stream must surface a visible
  // banner, including under client/server clock skew. This suite owns its
  // own isolated daemon end to end (never touches ports 37749/37750), so the
  // entry point is a direct call, unlike the HR/LT/browser runners above. CI
  // invokes this via `SageFs.Tests.dll --integration-disconnect` after a
  // Release build. Previously registered as Integration.Dedicated but never
  // dispatched here (outcome-gate-sweep.md §2.2/Fact 2 dark-gate class) —
  // DashboardDisconnectIndicatorBrowserTests.fs's own header used to say so.
  let isIntegrationDisconnect = argv |> Array.exists (fun a -> a = "--integration-disconnect")
  match isIntegrationDisconnect with
  | true ->
    let result = SageFs.Tests.DashboardDisconnectIndicatorBrowserTests.runDisconnectIndicatorJourney argv
    Environment.Exit result
    result
  | false ->

  // Fail closed the other direction from unregisteredTagged above: a suite
  // registered as Integration.Dedicated "--some-flag" but never given a
  // dispatch branch in this file would otherwise run NOWHERE — in CI or
  // locally — while its own file's header comment claims a CI entry point
  // invokes it. This is the dark-gate class outcome-gate-sweep.md §2.2/Fact 2
  // documents; a suite that only LOOKS wired is worth exactly as much as no
  // suite. Entry points that are deliberately reached only via --all (an
  // on-demand suite whose payload is a human-readable note, not a bare CLI
  // flag) are exempt — see Integration.isBareFlagEntryPoint.
  match
    SageFs.Tests.TestInfrastructure.Integration.unwiredDedicated
      SageFs.Tests.TestInfrastructure.Integration.dispatchedEntryPoints
  with
  | [] -> ()
  | unwired ->
    eprintfn "Integration.Dedicated suites registered with no Program.fs dispatch branch (fail-closed — outcome-gate-sweep.md §2.2):"
    unwired |> List.iter (eprintfn "  %s")
    Environment.Exit 1

  // Harness-root Verify configuration (snapshot directory, unique-prefix
  // setting, CRLF scrubber) — owned by TestInfrastructure.Snapshots, never by
  // individual snapshot test files.
  SageFs.Tests.TestInfrastructure.Snapshots.configure ()

  let includeAll =
    argv |> Array.exists (fun a -> a = "--all" || a = "--integration")

  let complianceOnly =
    argv |> Array.exists (fun a -> a = "--compliance")

  let filteredArgv =
    argv |> Array.filter (fun a -> a <> "--all" && a <> "--integration" && a <> "--compliance")

  // Capture this run's console output to a bounded, ANSI-stripped last-run log
  // so the summary and failures can be re-read (or re-grepped) WITHOUT re-running
  // the suite. The real console still gets everything, colors included; the file
  // is the plain copy. Overwritten each run (bounded to one run). Born from the
  // friction of losing a 55s run to a grep that missed on ANSI.
  //
  // Only for a person at a terminal. When output is piped (the release gate, CI, a
  // redirect) whoever holds the pipe already has the text, and this used to nest a
  // second console writer inside the first, which hung a gate run (see
  // `CaptureTeeStream`). It now copies on the byte stream, under ONE `Console.Out`.
  let inCi = match Environment.GetEnvironmentVariable "CI" with | null | "" -> false | _ -> true
  let capturing = not inCi && not Console.IsOutputRedirected
  let runCapture = System.Text.StringBuilder()
  let originalOut = Console.Out
  if capturing then
    let encoding = System.Text.UTF8Encoding(false)
    let tee = new SageFs.Tests.TestInfrastructure.CaptureTeeStream(Console.OpenStandardOutput(), runCapture, encoding)
    Console.SetOut(new System.IO.StreamWriter(tee, encoding, AutoFlush = true))

  let result =
    match complianceOnly with
    | true ->
      // Run only the compliance suite (behavioral contracts)
      Tests.runTestsWithCLIArgs [] filteredArgv SageFs.Tests.ComplianceSuite.complianceSuite
    | false ->
    match includeAll with
    | true ->
      Tests.runTestsInAssemblyWithCLIArgs [] filteredArgv
    | false ->
      // Default: exclude the registered [Integration] suites (structurally, by
      // the identity of their test bodies — see TestInfrastructure.Integration)
      // and the [Benchmark]-tagged wall-clock perf tests (roast-5 §12). Run with
      // --all or --integration to include them. TestInfrastructure.Integration.
      // defaultSuite is the SAME function TestCountBadge uses to derive the
      // README count, so "what ran" and "what the badge claims" can't drift.
      let tests = SageFs.Tests.TestInfrastructure.Integration.defaultSuite ()
      // Fail closed: an "[Integration]"-tagged test that bypassed the registry
      // would silently join the fast default run.
      match SageFs.Tests.TestInfrastructure.Integration.unregisteredTagged tests with
      | [] -> SageFs.Tests.TestInfrastructure.TrustSignal.run "default" filteredArgv tests
      | leaked ->
        eprintfn "Integration tests are not registered — build them with Integration.hostList/hostCase or Integration.register in TestInfrastructure:"
        leaked |> List.iter (eprintfn "  %s")
        1

  // Flush the captured output to the bounded, ANSI-stripped last-run log.
  if capturing then
    Console.Out.Flush()
    Console.SetOut originalOut
    try
      let stripped = System.Text.RegularExpressions.Regex.Replace(runCapture.ToString(), "\\[[0-9;?]*[a-zA-Z]", "")
      let bounded = if stripped.Length > SageFs.Tests.TestMagnitudes.runCaptureCap then stripped.Substring(stripped.Length - SageFs.Tests.TestMagnitudes.runCaptureCap) else stripped
      let logPath = RepoPaths.repoPath [| "SageFs.Tests"; "test-results"; "last-run.log" |]
      System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName logPath) |> ignore
      System.IO.File.WriteAllText(logPath, bounded)
    with _ -> ()

  // The README test-count badge is NOT restamped here. A test run — local or
  // CI — must be side-effect-free on the working tree: it exercises the
  // suite, nothing else. Restamping is an explicit, separate step:
  // `dotnet run --project SageFs.Tests -- --update-badge` (see the top of
  // this file), run by a developer (or a dedicated CI step) when the count
  // has actually moved, never as a byproduct of `--summary`.

  // Force exit: Kestrel ConsoleLifetime and other test infrastructure may leave
  // foreground threads alive after all tests complete, preventing clean shutdown.
  Environment.Exit result
  result
