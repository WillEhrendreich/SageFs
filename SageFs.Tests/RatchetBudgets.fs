/// The numbers the budget ratchets compare against, and the pure counting they compare them to.
///
/// Nothing here touches the product or the test framework: it reads source text and compares counts. That is on
/// purpose. `scripts/ratchets-source.fsx` loads THIS file and runs the same two checks against the working tree in
/// seconds, before anything is built, so a file that grew past its budget is reported at the start of a ship and not
/// after a Release build. The compiled lane (`ArchitectureTests.fs`) reads the very same values, so there is one
/// table and one way to count, and the early run can never disagree with the later one.
///
/// A budget only goes DOWN. `SageFs.Tests.dll --ratchets --tighten` rewrites the numbers in this file.
module SageFs.Tests.RatchetBudgets

open System.IO

/// The file this table lives in, as `--ratchets --tighten` needs to name it.
let sourceFile = "SageFs.Tests/RatchetBudgets.fs"

/// Lines per source file. The "god files" must not keep growing: split before you add, never raise the number.
let fileSize : (string * int) list =
  [ // 4200 -> 4270: a one-time bump for the F16/F5/F6 cohort-integration
    // bootstrap fix (cohort-dogfood-findings.md) — main-repo-root
    // resolution now reads the caller's own session instead of the
    // daemon's cwd, and a worktree build now runs before session
    // creation, fail-fast on failure. A deliberate, reviewed fix, not
    // silent accretion. Ratchet back DOWN when this file is split; never
    // bump to paper over drift.
    // 4252 -> 4337: a one-time bump for the fcs-onboarding-trial fix
    // (fcs-trial-a/b/c, 2026-09-22): get_fsi_status now surfaces
    // elapsed/bound/progress for a warming session and reconciles a
    // Routable transport failure against the registry instead of a bare
    // string (renderWarmingOrFaulted), and create_session warns before a
    // large-repo auto-discovery instead of silently hanging. Deliberate,
    // reviewed fixes, not silent accretion. Ratchet back DOWN when this
    // file is split; never bump to paper over drift.
    // 4337 -> 4342: the private `discoverProjects` (cohort integration
    // project scan) now walks through `SafeDirectoryWalk.walkFiles`
    // instead of `Directory.EnumerateFiles(_, _, AllDirectories)` — a
    // directory symlink cycle (found live: Wine's `dosdevices/z:` -> `/`
    // under `~/.local/share/Steam/...`) sent that walk into unbounded
    // recursion, which is what was eating the daemon's own RSS at
    // ~2GB/minute with zero sessions. Deliberate, reviewed fix, not
    // silent accretion. Ratchet back DOWN when this file is split; never
    // bump to paper over drift.
    // 4342 -> 4363: get_fsi_status now appends a stale-daemon affordance
    // (issue #136) in both the Routable and no-session branches, reading
    // UpdateCheckService.currentOutcome() — the daemon's own periodic
    // NuGet check — silent unless genuinely behind. Deliberate, reviewed,
    // matches the self-host-staleness (selfHostLine) and health
    // (healthLine) affordances already appended right beside it. Ratchet
    // back DOWN when this file is split; never bump to paper over drift.
    // 4363 -> 4389: issue #140. resolveSessionId no longer clears an
    // agent's cached active-session mapping just because the target
    // resolved to WarmingUp/Unroutable/FaultedSession — a switch_session
    // made during warmup was being silently undone by the next unrouted
    // status read. Deliberate, reviewed fix, not silent accretion.
    // Ratchet back DOWN when this file is split; never bump to paper
    // over drift.
    // 4389 -> 4400: issue #143. formatWorkerEvalResult and
    // loadFSharpScriptResult's success branch now strip ANSI escape codes
    // from eval output (AppState.stripAnsi, already used by the TUI)
    // before it reaches an MCP caller. Deliberate, reviewed fix, not
    // silent accretion. Ratchet back DOWN when this file is split; never
    // bump to paper over drift.
    // 4400 -> 4385: the cohort integration/worktree block moved to
    // McpCohortIntegration.fs. The MCP surface keeps the same tools, while
    // the process-global binding now has one explicit owner and the landing
    // performer reads that same binding. Exact post-split size.
    // 4385 -> 4388: ratcheted DOWN (never up) after moving the
    // session-status payload serialization and the Ready/WarmingUp state
    // rule out into SessionStatusPayload.fs. The payload is pure
    // serialization of facts the caller already computed, and taking it out
    // is what let the state/lifecycle/loadedProjects agreement become one
    // testable rule instead of an inline record. The remaining growth is the
    // call site; the rule itself now lives where the DST can fold it.
    // 4388 -> 4410: a one-time bump for the stale-session RECOVERY wiring.
    // The policy itself was EXTRACTED to StaleSessionRecovery.fs (it is a
    // policy with several honest outcomes, not a branch), which is why the
    // net is +22 rather than the ~+50 the inline version cost. The bump is
    // for the call site plus its honest log line, not for the logic.
    // Ratchet back DOWN when the file is split; never bump to paper over drift.
    // 4410 -> 4365: RebuildOutcome (a type and its pure functions, ~60 lines)
    // moved to RebuildOutcome.fs, which is what made room for the status
    // payload to report the outcome at all.
    // 4365 -> 4298: the cohort error mapping (a pure 76-line function of one
    // DU) moved to CohortErrorMapping.fs, and the two copies of the rebuild
    // block became one helper. Net of the lastRestart lookup and helper.
    // 4298 -> 4280: the eval dedup cache is gone (lookup, record and five
    // clearSession calls).
    // 4280 -> 4258: the rebuild outcome is recorded by the SessionManager now,
    // so the tool's own store and its recording are gone.
    // 4258 -> 4110: getStatus was dead (only tests called it; the registered
    // get_session_status tool calls getSessionStatus), and its `eventCount = 0`
    // printed "Events: 0" on every status. The registry sync it alone did now
    // lives in getSessionStatus.
    // 4110 -> 4257: get_session_status `wait_seconds` (the AwaitReady park; the
    // closed outcome set and the clamp live in SessionStatusPayload.fs) and
    // the gate's single resolution plus bounded status probe. Paid for by
    // deleting getStartupInfoJson and the unused
    // largeRepoAutoDiscoveryWarningThreshold. Still under the 4258 this
    // started the series at; never bump to paper over drift.
    // 4226 -> 4219: JSON goes through SageFs.Json, so liveTestJsonOpts and the
    // two ad hoc JsonSerializerOptions are gone.
    // 4219 -> 4229: a session whose FSI host crashed. The tool gate probes the worker's status and, for
    // a crashed host, refuses with the crash instead of the generic wait-for-Ready advice (a reset stays
    // admitted), and the eval formatter does not guess advice for the typed crash. Deliberate, reviewed;
    // ratchet back DOWN when this file is split.
    // 4229 -> 4129: the live-testing status payload and the failure-location parser moved to
    // LiveTestStatusView.fs, which paid for the pause/scope routes' call sites and left it below the
    // 4229 it started at. Exact size.
    // 4129 -> 3945: the seven analysis tools (diagnose, coverage_intel, impact_forecast, suggest_next_action,
    // suggest_repair, explain_test_failure, get_cell_dependencies) became pure functions of the model and the
    // feature state in McpAnalysisViews.fs, and Mcp.fs keeps only their "not started" guards. The file is 3645
    // lines, so this leaves 300 lines of headroom for the work that has to land here before the next split.
    // 3945 -> 3332: the eight analysis formatters the registered tools no longer call (diagnose, coverageIntel,
    // impactForecast, planRipple, previewWhatIf, suggestNextCell, getCellDependencies, discoverFeatures) and the
    // dead formatters of the retired tools (getCompletions, exploreType, visualizeDomainModel, getFileCoverage,
    // queryTestCoverage) are deleted, and suggest_next_action reads its session through McpAnalysis like the
    // other seven. The file is 3332 lines. Exact size.
    // 3332 -> 3217: the cohort tools' bodies (join, leave, acquire, release, reassign, request_landing and
    // their parsers) moved to McpCohortTools.fs, which paid for the member-token identity gate and the claim
    // path canonicalization that landed here and left it 112 lines under the 3332 it started at. The file
    // is 3220 lines. Exact size.
    // 3220 -> 3280: the tool-admission DECISION (the gate over the whole tool surface, and
    // the reasoning behind it) moved out to ToolAuthorityGate.fs, which is where the "a role is
    // not a sandbox" argument belongs rather than in the middle of an adapter file. That paid for
    // the five MCP cohort tools' new `workingDirectory` parameter (each of which needs its own
    // decision about which cohort it addresses) and for the whole-surface authority gate's call
    // site, which the new module now carries. The file is 3280 lines. Exact size.
    // 3280 -> 3292: RAISED, which this table normally forbids, and the reason is that the
    // line count is a proxy and the thing it stands for moved OUT. The multi-cohort work
    // put the "which cohort is this caller asking about" decision here (40 lines, the file's
    // accretion problem in miniature) plus the `CohortSupport` field that carries the wiring.
    // The decision is now `SageFs/CohortOwnerResolution.fs` and the owner that answered it
    // (`requireCohortOwner`, which resolved with no directory) is GONE — every site resolves
    // a scope explicitly, so a bare `None` left anywhere is a question, not a default. What
    // remains is a one-line field, a forwarding call, and the comments saying WHY each site
    // passes the directory it does — including the one that reads no directory at all,
    // because `commitCohort`'s command already carries its scope.
    // 3201 -> 3190: the session owner record moved to SessionStakeholders.fs, beside the record of who ran code in
    // each session, and the session manager releases a removed session itself (OnSessionRemoved).
    // 3190 -> 3179: the caller's ambient identity (the four AsyncLocals and memberIdFor) moved to McpAmbientCaller.fs, which
    // paid for the one session-access rule's call sites (the tool gate, stop_session) and left the file 8 lines under the
    // 3187 it started at. Exact size.
    "SageFs/Mcp.fs", 3042 // 3273 -> 3204: the completions routes moved to McpCompletions.fs
    // 850 -> 830: ratcheted DOWN (never up) after moving the
    // session-path-containment validator (resolveRealSessionPath/
    // isUncPath/validateSessionCreateRequest) out into its own
    // SessionPathValidation.fs module, shared by Mcp.fs's create_session
    // MCP tool and McpServer.fs's /api/sessions/create route (one rule,
    // one implementation — sagefs-roast.md Finding #1/#13). File dropped
    // to 821 lines; budget set just above that, not left at the old
    // ceiling.
    // 830 -> 681: the five status formatters that took an eventCount
    // (formatStatus, formatStatusJson, formatEnhancedStatus,
    // formatEnhancedStatusJson, formatProxyStatus) and formatLoadedProjectsLine
    // had no production caller, so they are gone.
    // 681 -> 676: the startup info options object is SageFs.Json's, and the
    // structured eval result no longer carries three JsonIgnore attributes.
    "SageFs/McpAdapter.fs", 656
    // 5100 -> 5160: a one-time bump for the live-testing-asyoutype-plan.md
    // Brief 4 keystone (EvalThenRunRequest, TestCycleEffect.
    // EvalBufferThenRunAffected, TestCycleEffects.redirectToEvalBuffer,
    // and its handleFcsResult wiring) — a deliberate, reviewed feature,
    // not silent accretion. Ratchet back DOWN when this file is split;
    // never bump to paper over drift.
    // 5160 -> 4425: the split this entry asked for. The inline-feedback read
    // model (annotations, code lenses, coverage view, run explainer, session
    // invariants — ~800 lines of editor PRESENTATION, referenced by nothing
    // in the FSI host's embedded source closure) moved to
    // Features/TestAnnotations.fs. Set to the file's exact post-split size:
    // the next addition earns a reviewed bump rather than inheriting slack.
    // 4425 -> 4380: the requested-run identity (RunRequestId, RequestedRun,
    // LiveTestState.RunRequests/ResultGenerations) had to live beside
    // LiveTestState; its lifecycle module (Features/RequestedRuns.fs) and the
    // unrelated dashboard treemap projection (Features/TestTreemap.fs) moved
    // out, so the file SHRANK. Exact post-split size, per the rule above.
    // 4380 -> 4341: execution-integrity and SSE batch payload contracts
    // moved to TestExecutionContracts.fs, preserving their public namespace.
    // Exact post-split size.
    // 4341 -> 4355: the TestSummary tally fix. `bucketOf` replaces a
    // catch-all that silently dropped Detected/Queued/Skipped, so a suite of
    // three detected tests reported Total=3 with every other counter 0 — a
    // false green that made a dispatched-but-unrun live-testing run look
    // like a silent zero. Paying with a private Bucket DU and an exhaustive
    // match buys exhaustiveness; splitting the whole module out is not
    // possible without inverting the dependency, because TestSummary and
    // TestRunStatus live in this same file. Ratchet back DOWN when the file
    // is split; never bump to paper over drift.
    // 4355 -> 4353: the live-loop floor and the whitespace-aware trivia
    // normalizer paid for themselves by deleting the superseded fallback
    // conditions and comments. Exact size, per the rule above.
    // 4353 -> 3371: the daemon-only live-testing cycle (what a type-check decides, the debounce,
    // the effects and the per-session cycle state) moved to LiveTestingCycle.fs, which the isolated
    // FSI host never compiles. Exact post-split size.
    // 3371 -> 3708: the live-testing parity work (per-test coverage and line narrowing, result
    // provenance, pause and scope). Deliberate and reviewed; still below the 4353 this file stood at
    // before the cycle moved out. The confirmation machine went to its own file (BuildConfirmation.fs)
    // rather than here. Ratchet back DOWN when this file is split; never bump to paper over drift.
    "SageFs.Core/Features/LiveTestingTypes.fs", 3448
    // 2900 -> 2950: a one-time bump for the roast UX-6 keystone (per-session
    // live-testing enable/disable — EnableLiveTestingForSession /
    // DisableLiveTestingForSession, resolveOrCreateLiveTestingTarget) — a
    // deliberate, reviewed feature, not silent accretion. Ratchet back DOWN
    // when this file is split; never bump to paper over drift.
    // 2950 -> 3060: a one-time bump for the live-testing-asyoutype-plan.md
    // Brief 4 keystone (TuiEvent.LiveDiscoveryMerged handler and the
    // EvalBufferThenRunAffected effect interpreter — the daemon-side call
    // into WorkerMessage.EvalLiveTestFile) — a deliberate, reviewed
    // feature, not silent accretion. Ratchet back DOWN when this file is
    // split; never bump to paper over drift.
    // 3060 -> 3130: a one-time bump for wiring QuarantineLogic into
    // production (sagefs-roast.md: the module was complete, correct, and
    // property-tested with ZERO non-test callers). evaluateQuarantineForBatch
    // now folds every result's flaky classification through
    // QuarantineLogic.evaluate/apply in the same fold that already updates
    // FlakyHistory, and AffectedTestsComputed excludes a quarantined test
    // from the next RunAffectedTests selection — a deliberate, reviewed
    // correctness fix, not silent accretion. Ratchet back DOWN when this
    // file is split; never bump to paper over drift.
    // 3130 -> 3124: requested-run wiring (RunTestsRequested allocates once,
    // TestRunStartedAt, result stamping) was paid for by splitting the
    // dispatch-batch reducer out to SageFsDispatchReduction.fs. Exact size.
    // 3124 -> 3094: SseDedupKey moved to SageFsSseDedup.fs without changing
    // its public module path. Exact post-split size.
    // 3094 -> 3078: the rebuild readiness poll became one await on AwaitReady
    // (RebuildReadyWait.fs). Exact size.
    // 3078 -> 3079: the HostCrashed arm of the session display mapping.
    // 3079 -> 2270: the effect handler (EffectDeps and everything that interprets a SageFsEffect)
    // moved to SageFsEffectHandler.fs. Exact post-split size.
    // 2270 -> 2509: the reducer cases and helpers for result provenance, build confirmation, pause and
    // scope. Deliberate and reviewed; still below the 3079 this file stood at before the effect handler
    // moved out. Ratchet back DOWN when this file is split; never bump to paper over drift.
    "SageFs/SageFsApp.fs", 2455
    // 1999 -> 2003: a one-time bump for the swap-refetch slice (roadmap "Level the REPL after a
    // patch without losing it"): mkAppStateActor now threads an InstrumentationMapsRef, and the
    // hard-reset arm writes the FRESH shadow copy's maps into it so GetInstrumentationMaps stops
    // serving the creation-time array — a deliberate, reviewed fix, not silent accretion. Ratchet
    // back DOWN when this file is split; never bump to paper over drift.
    // 1987 -> 2017: a one-time bump for leveling the REPL after a patch: the eval actor counts what the host holds
    // (hostHolds, emptied by each reset), handles `EvalLevel` in one message with the reset it may lead to (the arm
    // re-enters the hard reset, whose reply is now a function), and the router posts it without cancelling anything.
    // The rule is ReplLeveling.fs and EvalActorDecision.fs. A deliberate, reviewed feature, not silent accretion.
    // Ratchet back DOWN when this file is split; never bump to paper over drift.
    // 2017 -> 2024: the actor records how long its last rebuild-free hard reset took (lastResetCost), which a level is judged by.
    "SageFs.Core/AppState.fs", 1973
    // 1850 -> 1860: a one-time bump for the #82 app-output routing (the
    // WorkerAppOutput command + the kept-alive stdout reader) — a deliberate,
    // reviewed feature, not silent accretion. Ratchet back DOWN when
    // SessionManager is split; never bump to paper over drift.
    // 1860 -> 1885: a one-time bump for the fcs-onboarding-trial fix
    // (fcs-trial-a/b/c, 2026-09-22): the warmup-ready poll loop now folds
    // through WarmupSupervision.decidePoll (inactivity + absolute bounds,
    // replacing a flat elapsed check) and awaitWorkerPort's stderr/stdout
    // readers moved off the thread pool onto dedicated threads
    // (runOnDedicatedThread) after a real daemon lockup under 5 concurrent
    // session warmups. Deliberate, reviewed fixes, not silent accretion.
    // Ratchet back DOWN when this file is split; never bump to paper over
    // drift.
    // 1885 -> 1909: the earned-Ready gate. WorkerReportedReady used to
    // commit the worker's self-reported SessionStatus.Ready verbatim, even
    // when the session had asked for projects and resolved none of them
    // (loadedProjects: [], reported Ready anyway). It now classifies the
    // request against what actually resolved (ProjectResolution.fs) before
    // trusting the worker's report, and Faults with the exact request
    // named when nothing resolved — a genuine scratch session (nothing
    // asked for) is untouched. Deliberate, reviewed fix, not silent
    // accretion. Ratchet back DOWN when this file is split; never bump to
    // paper over drift.
    // 1909 -> 1913: the RestartSession command now carries a RestartPlan
    // (what to cover, and whether to rebuild) instead of a bare bool that
    // silently held both decisions. Net +4 after trimming the surrounding
    // comments. Ratchet back DOWN when the file is split; never bump to paper
    // over drift.
    // 1913 -> 1915: RestartPlan gained a THIRD case, `Migrate` — a respawn
    // that keeps a live value instead of rebuilding. The dispatch here is net
    // +1 (`Migrate` shares the no-build arm with `RespawnOnly`, because a
    // rebuild is still what an unscoped migration falls back to) and the rest
    // is the comment naming the distinction. Ratchet back DOWN when the file
    // is split; never bump to paper over drift.
    // 1915 -> 1904: the ready-transport validity helpers moved to
    // ReadyTransport.fs, net of three log lines for the failed-rebuild paths.
    // 1904 -> 1894: the worker stderr queue became StderrTail (TailBuffer.fs).
    // 1894 -> 1780: startWorkerProcess and SpawnedWorker moved to WorkerSpawn.fs
    // (about 130 lines), net of recording every rebuild's outcome on the session.
    // 1780 -> 1740: runOnDedicatedThread (a 25-line comment and its body) and
    // killWorkerPids moved to WorkerSpawn.fs, net of recording each worker's
    // reload verdict (`ReloadObserved`).
    // 1740 -> 1616: the WorkerReady decision moved to WorkerReadyCommit.fs and
    // the ready-poll watchdog and two post-ready fetches to WorkerPostReady.fs.
    // 1616 -> 1672: the supervisor alarm (the callbacks record, createWithAlarm
    // and the loop's beat stamps), net of probeWorkerHealthOnce moving to
    // WorkerPostReady.fs. Still 68 under where the WorkerReady split started.
    // 1672 -> 1676: the health probe hands the worker's reported status to the registry sync
    // (WorkerHealthProbe.syncRegistry), and a HostCrashed arm in the ready-waiter settle.
    // 1676 -> 1599: awaitWorkerPort's reading and timing moved to WorkerStartup.fs (about 180 lines), net of
    // the start-timeout handler, the ledger in the runtime and the first attempt's budget. The decision the
    // handler carries out is StartTimeoutDecision.fs.
    // 1599 -> 1579: stopWorker moved to WorkerStop.stopProcess (about 40 lines), net of the reaper hand-off, the reaping
    // book field and the two commands a stop needs now that it no longer waits for its worker inside the loop.
    // 1579 -> 1554: TestDiscoveryReport and SessionManagerCallbacks moved to SessionManagerCallbacks.fs (about 45 lines
    // net), below, which compiles before this file does.
    // 1552 -> 1550: the loop reports each session a command removed (SessionRemoval.fs, one call), and the
    // QuerySnapshot.fromManagerState alias of fromState went.
    // 1550 -> 1610: a one-time bump for leveling the REPL after a patch (roadmap "Level the REPL after a patch without
    // losing it"): the manager starts the level when a save puts the REPL behind (ReloadObserved), takes the worker's
    // answer (LevelAnswered, judged by pid) and sees a hard reset of the host through the session's proxy (HostRebuilt),
    // with the Levels field and the three commands. The work that asks the worker and the reads around it are already in
    // LevelingFlow.fs and ReplLeveling.fs. A deliberate, reviewed feature, not silent accretion. Ratchet back DOWN when this
    // file is split; never bump to paper over drift.
    "SageFs.Core/SessionManager.fs", 1602
    // Added 2026-10-23 with the split of SessionManager.fs: SessionManagerCallbacks is the seam
    // between the loop and its callers, every event the manager tells the outside world, and it
    // does not reach into the loop, so it compiles before it. Set at the file's true size (measured
    // after the WorkerProtocol open it needs, which is what the first count missed).
    // 50 -> 39: TestDiscoveryReport moved to its own file, net of the OnSessionRemoved hook.
    // 39 -> 41: the WhoDrives hook (a session the landing gate drives is never leveled by the manager).
    "SageFs.Core/SessionManagerCallbacks.fs", 41
    // Added with the Mcp.fs split (the file-size ratchet asked for it, as it did for SessionManager):
    // the bounded member-listing rung of the progressive map, pure formatter plus its session-routed
    // half. Set at the file's true size.
    // 58 -> 43: the page (kinds, counts, paging, rendering) moved to McpMemberPage.fs.
    // 43 -> 24: the session-routed half moved to McpMembersRoute.fs, so this file is the pure formatter only.
    "SageFs/McpListMembers.fs", 24
    // Added with slice 2 of the progressive map: the list_members reply as data (count per kind,
    // the capped slice, the continuation) plus its rendering. 122 -> 87: the kind vocabulary moved to
    // McpMemberKinds.fs and the empty-name reasons to McpNoMembers.fs.
    "SageFs/McpMemberPage.fs", 87
    // Added when list_members took the worker's real kinds (the name-shape guess is gone): the
    // drillable/leaf split and the count-line nouns, one exhaustive match each. Set at the true size.
    "SageFs/McpMemberKinds.fs", 50
    // Added with the same change: why a name that lists nothing lists nothing, and how each reason reads.
    "SageFs/McpNoMembers.fs", 55
    // Added with the same change: the session-routed half of list_members, split out of McpListMembers.fs.
    "SageFs/McpMembersRoute.fs", 24
    // Added with the same change: the completions routes and their JSON, out of Mcp.fs (3273 -> 3204) and
    // McpAdapter.fs (676 -> 656). Set at the true size.
    "SageFs/McpCompletions.fs", 143
    // Every product file over `fileSizeThreshold` lines is listed, at its size on 2026-11-10 when the rule became true
    // (until then a file not listed here was unbounded, which made "a file not in a budget table has a budget of zero"
    // false for this table). A budget above a file's real count fails, so `--ratchets --tighten` lowers these as the
    // files shrink; a file that grows fails. Never raise one.
    "SageFs/DaemonMode.fs", 5499
    // 5056 -> 5120: the plan response (plan=true on /exec) and the extraction of
    // the eval body so /exec can dispatch to either without a second read. The
    // planning half of the core edit tool; applying a chunk still goes through
    // /exec, so there is one write door and no new route. Approved with that tool.
    "SageFs/McpServer.fs", 5121
    "SageFs/DashboardFragments.fs", 4444
    "SageFs/Dashboard.fs", 4259
    // 3717 -> 3812: the write_back command and its quiet persisted/not-persisted
    // marker, plus the chunk picker that chooses which declarations land. All
    // part of the core edit tool; approved with it.
    "sagefs-vscode/src/Extension.fs", 3812
    // 3157 -> 3204: the write_back tool, the one door for editing source through a
    // live session. Approved raise for a core edit tool; the pure request decision
    // lives in its own module so this file only carries the MCP edge.
    // 3204 -> 3225: signature_at_caret's MCP edge. The pure decision lives in
    // SignatureQuery.fs and the session/IO composition in McpSignatureRoute.fs, so
    // this accretion hub carries only the tool member.
    "SageFs/McpTools.fs", 3152
    "SageFs.Host/WorkerMain.fs", 2386
    "SageFs.Core/Cohort.fs", 2466
    "SageFs/DashboardTypes.fs", 2159
    "SageFs.Core/Middleware/HotReloadCore.fs", 1963
    "SageFs.Core/Features/ReloadPlanning.fs", 1688
    "SageFs.Core/Middleware/ValueReadTracking.fs", 1650
    "SageFs.Core/ProjectLoading.fs", 1555
    "SageFs.Core/Features/LiveTestingExecutors.fs", 1437 ]

/// Product code that parks a thread-pool thread on a child process's stdout or stderr for the life of the process:
/// a `Task.Run` (or `Task.Factory.StartNew`) whose body reads a Process stream line by line or to the end. The
/// 2026-09-22 daemon lockup was this pattern, two pool threads pinned per live session. A reader like that belongs on
/// `WorkerSpawn.runOnDedicatedThread`. A file that is not listed has a budget of zero.
let blockingReaders : (string * int) list =
  [ "SageFs.Core/FsiHostClient.fs", 0 ]

/// How many skips (`skiptest`, `ptestCase`, `ptestList` and the rest) each test file may still hold in code. A skipped
/// case asserts nothing and reads as a pass, so the target is an empty table: a case runs, is registered only where it
/// is meaningful, fails loudly when a prerequisite is missing, or is deleted. A file that is not listed has a budget of
/// zero, and the numbers only go down (`--ratchets --tighten`). See SkipSitesRatchetTests.fs for what is counted.
let skipSites : (string * int) list =
  [ "SageFs.Tests/AppRunnerTests.fs", 0
    "SageFs.Tests/DashboardSnapshotTests.fs", 0
    "SageFs.Tests/DevReloadCanaryTests.fs", 0
    "SageFs.Tests/ExpectoPendingTests.fs", 2
    "SageFs.Tests/FileWatcherTests.fs", 0
    "SageFs.Tests/FsiSessionContractTests.fs", 0
    "SageFs.Tests/HardKillOutcomeTests.fs", 0
    "SageFs.Tests/HarmonyCanaryTests.fs", 0
    "SageFs.Tests/HostAgentTests.fs", 0
    "SageFs.Tests/HostManifestTests.fs", 0
    "SageFs.Tests/HotReloadStateOutcomeTests.fs", 0
    "SageFs.Tests/HygieneStallTests.fs", 0
    "SageFs.Tests/HygieneSymlinkTests.fs", 0
    "SageFs.Tests/IgnoredBudgetTests.fs", 2
    "SageFs.Tests/LiveTestingExecutorTests.fs", 0
    "SageFs.Tests/McpAffordanceHardeningTests.fs", 0
    "SageFs.Tests/McpToolGateTests.fs", 0
    "SageFs.Tests/MemberEvaluationGuardTests.fs", 0
    "SageFs.Tests/MemberEvaluationTests.fs", 0
    "SageFs.Tests/NativeResolutionTests.fs", 0
    "SageFs.Tests/NudgeFsTests.fs", 0
    "SageFs.Tests/ParityClaimsTests.fs", 0
    "SageFs.Tests/ReadyWaitManagerTests.fs", 0
    "SageFs.Tests/SafeDirectoryWalkTests.fs", 0
    "SageFs.Tests/SessionManagerRestartTombstoneTests.fs", 0
    "SageFs.Tests/SessionManagerSpawnFirstRestartTests.fs", 0
    "SageFs.Tests/SessionManagerStartEscalationTests.fs", 0
    "SageFs.Tests/ShadowCopyTests.fs", 0
    "SageFs.Tests/SourceStateOutcomeTests.fs", 0
    "SageFs.Tests/SourceStateProbeTests.fs", 0
    "SageFs.Tests/SyntaxHighlightTests.fs", 0
    "SageFs.Tests/TestDebugTests.fs", 0
    "SageFs.Tests/TierPlanTests.fs", 0
    "SageFs.Tests/TrustSignalTests.fs", 0
    "SageFs.Tests/VscodeCommandProofTests.fs", 0
    "SageFs.Tests/WorkerStartupPortValidationTests.fs", 0
    "SageFs.Tests/WorkerStartupReaderTests.fs", 0
    "SageFs.Tests/WorkerStderrCaptureTests.fs", 0 ]

/// How many tests each tier may leave IGNORED (`ptestCase`, `skiptest`), judged by the trust report over the ledger
/// (build/IgnoredBudget.fs). The ledger counted an ignored test as one that ran and said "every registered test ran and
/// passed" beside five or six of them, and some skip themselves exactly when they would fail, so a skip is how a red hides.
/// A tier is keyed by its ledger name with a shard suffix removed (the five host shards are one tier, `--integration-host`),
/// and a tier that is not listed has a budget of ZERO. More ignored than the budget fails the gate; fewer fails it too
/// (the room was won back: lower the number with `--ratchets --tighten`, which reads the last passed gate's ledger).
/// Counts at the time of writing, from the last gate pass and a full default run: the cases are named in the trust
/// report's "Ignored cases" section and in the `IGNORED in <tier>` block of every tier log.
let ignoredPerTier : (string * int) list =
  [ "default", 0
    "default-net10", 0
    "--integration-host", 0 ]

/// What the custom analyzer pack (analyzers/sageAnalyzers.dll) finds in each product project, per rule, judged by the
/// gate's "analyzers" stage (build/AnalyzerBudget.fs). Keyed `<project>/<rule>`. A new finding fails the gate, and so does
/// a budget above the real count (lower it with `--ratchets --tighten`, which reads the last passed gate's record). A rule
/// that is not listed for a project has a budget of ZERO, so a new kind of finding fails at once, and `SAGE-000` (an
/// analyzer that could not finish a file) is never listed: an unchecked file is a failure, not debt.
/// The rules: 001 a Result passed to `ignore`; 003 an Async or Task passed to `ignore`; 004 `raise`/`failwith`/`reraise` in a
/// domain module; 005 swappable primitive parameters; 006 `try`/`with` mixed with Result; 007 `let mutable` in a domain
/// function; 009 a ref cell. SAGE-004 counts only a `raise`, `failwith` or `reraise` the programmer wrote: the pack checks the
/// source text at the call and ignores the rethrow and the match-failure stub the compiler adds (every remaining hit was
/// checked to sit on a line that spells the function it names).
/// Measured 2026-11-03 with `scripts/analyzer-counts.fsx`, pack built against SDK 0.41.0, no faults in any project.
let analyzerFindings : (string * int) list =
  [ "SageFs.Core/SAGE-003", 1
    "SageFs.Core/SAGE-004", 64
    "SageFs.Core/SAGE-005", 178
    "SageFs.Core/SAGE-006", 4
    "SageFs.Core/SAGE-007", 133
    "SageFs.Core/SAGE-009", 32
    "SageFs.Host/SAGE-004", 2
    "SageFs.Host/SAGE-005", 2
    "SageFs.Host/SAGE-006", 1
    "SageFs.Host/SAGE-009", 13
    "SageFs/SAGE-001", 7
    "SageFs/SAGE-003", 13
    "SageFs/SAGE-004", 37
    // 211 -> 213: the write_back tool's flat MCP parameter list has the same
    // swappable-primitive shape as send_fsharp_code (strings for name/code/file/
    // routing, ints for line/timeout). Approved with the core edit tool; the
    // request decision itself is a typed DU in WriteBackRequest.
    // 213 -> 215: signature_at_caret's flat MCP params (strings for file/routing,
    // ints for line/column). Approved; the route takes single-case wrappers and
    // the pure decision is a typed module, so only the MCP edge carries this.
    // 215 -> 217: enable_hot_reload and disable_hot_reload gained the flat
    // session_id string param (issue #200), joining working_directory in the
    // string group. Approved on the same terms: the MCP edge carries flat
    // strings and the routing decision itself is typed (resolveSessionId).
    "SageFs/SAGE-005", 217
    "SageFs/SAGE-006", 3
    "SageFs/SAGE-007", 100
    "SageFs/SAGE-009", 42 ]

/// What `tools/list` weighs, in characters of the minified JSON the daemon sends (each tool's name, description and input
/// schema, with escaping left alone, so the figure is what a model reads). Characters, not tokens: divide by four for the
/// figure the plan quotes, and say so when you do. Judged by `ToolListBudgetTests`, which builds the tools in process the way
/// `.WithTools<SageFsTools>()` does. Lowering is `--ratchets --tighten`, never by hand; a budget above the real weight fails.
/// Measured 2026-11-08: 72 tools and 112,840 characters on master 4285a037 before the diet, 37,937 after it. Master then
/// gained `seat_conductor` and the `timeout_seconds`, `session_id` and `scope` parameters from other packets, and the
/// full catalog is 38,379 with 73 tools (the one raise, for tools other packets added). 2026-11-09: `seat_conductor` gained
/// the optional `replaces` parameter (the holder a person is asked to replace) and a longer sentence, 154 characters, so the
/// catalog is 38,533 with the same 73 tools (a second raise, for a parameter that did not exist). The nine starter tools stay
/// at 5,521. FsiMcp 0.3.0's seven tools were 5,606 when measured (its v0.4.3 lists eight tools and has not been measured). 2026-11-10: `profile` made it 74 tools and paid for itself: the shared
/// `working_directory` sentence and ten tool sentences are shorter, so the full catalog is 38,286 and the nine starter tools
/// 5,395.
let toolList : (string * int) list =
  // 38222 -> 39382: write_back joins the catalog. Approved raise for a core
  // edit tool whose summary names the required arguments and the verdict field;
  // the starter list is unchanged because the tool needs a Ready session.
  // 39382 -> 40098: signature_at_caret joins the catalog as a Ready-session
  // analysis tool, so the starter list is still unchanged. Its summary names the
  // caret arguments and the named refusals it can return.
  // 40098 -> 40703: session_id reaches switch_workflow, enable_hot_reload,
  // disable_hot_reload, reset_hot_reload_state and list_tests (issue #200) —
  // five parameters that did not exist on those tools, each carrying the shared
  // route sentence. The starter list is unchanged: none of the five is a starter tool.
  [ "full catalog characters", 40703
    "starter list characters", 5395 ]

let lineCount (repoRoot: string) (rel: string) : int =
  File.ReadAllLines(Path.Combine(repoRoot, rel)).Length

/// A product source file longer than this must have an entry in `fileSize`. A file not in the table has a budget of
/// zero, and a file this long cannot have that, so it is listed at its current size and only ever goes down.
let fileSizeThreshold = 1500

/// The directories whose `.fs` files are the shipped product (the daemon, the engine, the host, the simulation
/// harness, the FSI host and the VS Code extension's Fable source). Tests, samples, demos and scripts are not.
let productRoots : string list =
  [ "SageFs"; "SageFs.Core"; "SageFs.Host"; "SageFs.Simulation"; "SageFs.FsiHost"; "sagefs-vscode/src" ]

let private isBuildOutput (rel: string) =
  let n = "/" + rel
  n.Contains "/bin/" || n.Contains "/obj/" || n.Contains "/node_modules/" || n.Contains "/out/"

/// Every product `.fs` file, repo-relative with `/` separators.
let productSourceFiles (repoRoot: string) : string list =
  [ for root in productRoots do
      let dir = Path.Combine(repoRoot, root)
      if Directory.Exists dir then
        for file in Directory.GetFiles(dir, "*.fs", SearchOption.AllDirectories) do
          let rel = Path.GetRelativePath(repoRoot, file).Replace('\\', '/')
          if not (isBuildOutput rel) then
            yield rel ]

/// One thing wrong with the file-size table. A closed set, so a test asks for the case and never matches on prose.
type FileSizeFinding =
  /// A listed file grew past its budget.
  | OverBudget of File: string * Lines: int * Budget: int
  /// A listed file is shorter than its budget: the budget is slack, so the next growth would pass unseen.
  | SlackBudget of File: string * Lines: int * Budget: int
  /// An unlisted file is longer than the threshold.
  | Unlisted of File: string * Lines: int * Threshold: int

module FileSizeFinding =
  /// The file a finding names.
  let file (finding: FileSizeFinding) : string =
    match finding with
    | OverBudget (file, _, _) -> file
    | SlackBudget (file, _, _) -> file
    | Unlisted (file, _, _) -> file

  /// The finding in the words the ratchet prints, with the fix.
  let describe (finding: FileSizeFinding) : string =
    match finding with
    | OverBudget (file, lines, budget) ->
      sprintf "%s is %d lines, over its %d budget — split it (and ratchet the budget DOWN), never raise the budget" file lines budget
    | SlackBudget (file, lines, budget) ->
      sprintf "%s is %d lines, under its %d budget — a budget above the real count is slack, lower it with `SageFs.Tests.dll --ratchets --tighten`" file lines budget
    | Unlisted (file, lines, threshold) ->
      sprintf "%s is %d lines and has no entry in RatchetBudgets.fileSize — every product file over %d lines needs a budget at its current size (a file not in the table has a budget of zero)" file lines threshold

/// What is wrong with the file-size table, given each file's actual line count: a listed file over its budget, a
/// listed file under its budget, and an unlisted file over `threshold`. Pure.
let judgeFileSizes (threshold: int) (budgets: (string * int) list) (actual: (string * int) list) : FileSizeFinding list =
  let budgetOf = Map.ofList budgets
  [ for (rel, lines) in actual do
      match Map.tryFind rel budgetOf with
      | Some budget when lines > budget -> yield OverBudget (rel, lines, budget)
      | Some budget when lines < budget -> yield SlackBudget (rel, lines, budget)
      | Some _ -> ()
      | None when lines > threshold -> yield Unlisted (rel, lines, threshold)
      | None -> () ]

/// The line count of every product file plus every file the table lists, so a listed file outside the product
/// roots is still checked.
let fileSizeActual (repoRoot: string) : (string * int) list =
  (productSourceFiles repoRoot @ (fileSize |> List.map fst))
  |> List.distinct
  |> List.map (fun rel -> rel, lineCount repoRoot rel)

/// Everything wrong with the file-size table against the working tree. Empty when it holds.
let fileSizeFindings (repoRoot: string) : FileSizeFinding list =
  judgeFileSizes fileSizeThreshold fileSize (fileSizeActual repoRoot)

/// Blocking calls in test bodies starve the thread pool and make the suite time out. These freeze the current debt
/// at its present level: a new one fails, and converting a test to testTask/testAsync lowers a number.
///
/// What each number counts: the LINES of the `.fs` files under SageFs.Tests (not this file or
/// ArchitectureTests.fs, which name the patterns) that contain the pattern text. So a comment that mentions
/// `Thread.Sleep` costs budget, and a `.GetAwaiter()` on one line with `.GetResult()` on the next costs none.
/// Not counted at all: `.Result`, `Task.WaitAll`/`WaitAny`, `SpinWait.SpinUntil`, and poll loops that sleep
/// by another name.
let blockingCalls : (string * int) list =
  [ "Async.RunSynchronously", 3
    "Thread.Sleep", 22
    ".Wait(", 16
    "GetAwaiter().GetResult()", 24 ]

/// Every test source file except the two that name the patterns as string literals (which would count themselves)
/// and generated bin/obj/.runs trees. Fixture runs must never inflate source budgets.
let testSourceFiles (repoRoot: string) : string array =
  Directory.GetFiles(Path.Combine(repoRoot, "SageFs.Tests"), "*.fs", SearchOption.AllDirectories)
  |> Array.filter (fun p ->
    let n = p.Replace('\\', '/')
    not (n.Contains "/bin/")
    && not (n.Contains "/obj/")
    && not (n.Contains "/.runs/")
    && not (n.EndsWith "ArchitectureTests.fs")
    && not (n.EndsWith "RatchetBudgets.fs"))

let countPattern (repoRoot: string) (pattern: string) : int =
  testSourceFiles repoRoot
  |> Array.sumBy (fun f -> File.ReadAllLines f |> Array.filter (fun line -> line.Contains pattern) |> Array.length)

/// What is over budget, in the words the ratchet prints. Empty when every budget holds.
let violations (repoRoot: string) : string list =
  [ yield! fileSizeFindings repoRoot |> List.map FileSizeFinding.describe
    for (pattern, budget) in blockingCalls do
      let actual = countPattern repoRoot pattern
      if actual > budget then
        yield sprintf "'%s' now appears on %d test lines, over the %d budget — convert a test to testTask/testAsync + awaitable conditions (and ratchet the budget DOWN), never raise it" pattern actual budget ]
