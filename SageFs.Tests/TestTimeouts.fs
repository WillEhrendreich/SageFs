namespace SageFs.Tests

open SageFs.ActorCreation
open SageFs.AppState
open SageFs.McpTools
open SageFs.WorkflowTypes
open System.Collections.Concurrent
open System.Threading

/// Timeouts a test chooses on purpose, named for what they are, so no test carries a bare number.
/// A test that needs the PRODUCTION value takes it from `SageFs.Timeouts`, never from a copy here.
module TestTimeouts =
  /// Integration waits are correctness ceilings: a passing run ends the wait the moment the fact appears, so the
  /// headroom costs nothing. Their ceiling is a share of the one pass deadline, never a fixed clock — a fixed one
  /// expires under load and fails a passing case (a cold session create threw TaskCanceledException at 10 s; a
  /// trunk app restart outlasted a 450 s retry budget at load 10.9). Latency assertions read the real time and
  /// are unaffected. A generous ceiling only bounds a genuinely hung daemon.
  let private eventBudget (fraction: float) : System.TimeSpan =
    LoadBudget.ensureDeadline ()
    LoadBudget.share fraction

  /// The grace a console-app test gives an entry point before the runner calls it a console app.
  /// Short on purpose: for that app the grace has to EXPIRE, so a long one only slows the test.
  /// Web-app tests must not use it, because a cold host build on a loaded runner outlasts it.
  let consoleAppGrace = System.TimeSpan.FromMilliseconds 500.

  // --- member capability tokens (CapabilityTests) ---
  /// A token's lifetime in the capability tests: one agent run.
  let tokenRun = System.TimeSpan.FromHours 1.
  /// Two runs: a lifetime that is wider than a minter holding one run's worth.
  let tokenTwoRuns = System.TimeSpan.FromHours 2.
  /// A short token: it expires inside the test's own clock, before its lease window does.
  let tokenShort = System.TimeSpan.FromMinutes 20.
  /// One minute past a limit (a token lifetime cap, a lease window, the absolute warmup bound), so a test crosses
  /// the limit and not merely touches it.
  let pastALimit = System.TimeSpan.FromMinutes 1.

  // --- tests A to K ---
  // The helpers below build each value from a number once, here. Every call site names the value
  // by what it is for. A passing test never waits out a ceiling: reaching one means the test failed.
  let private ms (n: float) = System.TimeSpan.FromMilliseconds n
  let private secs (n: float) = System.TimeSpan.FromSeconds n
  let private hours (n: float) = System.TimeSpan.FromHours n

  // Ceilings on a single wait.

  /// Ceiling on a wait that crosses a real process or a real server (a spawned host exiting, a
  /// request through a started web host, a daemon failing a bad bind). A cold start on a loaded
  /// runner takes seconds, so this is generous.
  let patience = eventBudget 0.02
  /// How long to wait between attempts at taking the cross-process build lock in AppRunnerTests.
  /// A retry interval, not a budget: the build lock is held by whichever shard is building, and
  /// 250ms is short enough that the wait costs a shard little and long enough not to spin.
  let buildLockRetry = ms 250.
  /// Ceiling on a child process that reads a 4 MB assembly twice, diffs and writes a delta for it five times, and
  /// has the runtime apply it (DeltaChild `bench`). The first pass has the JIT in it and a loaded runner is slower.
  let bigAssemblyDelta = eventBudget 0.05
  /// Ceiling on a child process that runs one scenario of this assembly to its end (SandboxChild). It is never a measure of how
  /// long the scenario takes: a cold start of the 30 MB assembly takes seconds, a machine at a load average of 70 takes a
  /// minute, and a child that reaches the ceiling has hung. The wait is the process ending, which costs a passing run nothing.
  let childScenarioCeiling = eventBudget 0.06
  /// How long a test's pretend sandbox call may hold the thread pool's limits before the guard lets them go on its own. The test
  /// waits for the guard to say it did (an event), so the value only has to be small; it is never a deadline on anything.
  let abandonedHoldCeiling = ms 50.
  /// The reply ceiling a test gives a state owner whose reply it withholds on purpose (ActorReplyContractTests). For that
  /// owner the ceiling has to EXPIRE, so it is short; the production value is `Timeouts.ownerReply`. A test that expects an
  /// answer from a healthy or throwing owner never waits this out: the answer is the event it waits on.
  let ownerReplyWithheld = ms 100.
  /// Ceiling on a wait that completes in the test's own process (a task settling, a file watcher
  /// reporting, a long poll answering) but goes through the thread pool and can be starved. 30 s because the gate
  /// runs beside other work on a shared machine (a load average of 40 to 70 was seen), where a starved pool made
  /// 10 s lose a wait that was only slow: ThreadSandbox, the app-runner and orchestration waits, the batch flusher.
  /// Every use is an event wait, so the long bound costs nothing when the event comes.
  let patienceInProcess = eventBudget 0.05
  /// Ceiling on in-process work with no real I/O (an Elm loop reaching a model, a host stopping).
  /// It is the same 20 s as `patience`: a ceiling on an event costs a passing run nothing, and a
  /// starved thread pool on a loaded machine (a load average past 40 happens here) stretches a
  /// "few milliseconds" turn well past the 5 s this used to be. Never use it as the length of a
  /// wait that is meant to elapse; that is what the settles below are for.
  let patienceBrief = eventBudget 0.02
  /// How long a case that repeats an action until an event follows (a save made again until the watcher
  /// reports it) waits for the event after each attempt before it acts again. Longer than the
  /// watcher's own debounce, so an attempt's event has time to arrive before the next attempt can reset it.
  let repeatActionEvery = secs 2.
  /// The bound a case puts on a git call or a scan to watch it give up. Long enough that a healthy fake
  /// finishes first and a slow start does not trip it, short enough that the case does not wait for the very
  /// thing it proves is cut off. The fake it is paired with outlives it by a few seconds.
  let stalledWorkBound = secs 2.
  /// The wait a confirmation test gives a client that never answers. It has to EXPIRE for the case to pass, so it
  /// is short; the production wait is `SageFs.Timeouts.confirmationAnswer`, a person reading a sentence.
  let confirmationBudget = ms 150.
  /// The deadline a test gives an HTTP client whose stub daemon answers only after it has passed. It has to
  /// EXPIRE for the case to pass, so it is short; the production deadline is `SageFs.Timeouts.workerHttpRequest`.
  let clientDeadlineShort = ms 300.

  // Settles: a short, fixed window where nothing can be awaited.

  /// A window for in-process work to drain, or for a negative assertion ("nothing more
  /// happened") where waiting is the only way to look for an absent event.
  let settle = ms 50.
  /// A window for another PROCESS to deliver something that must not arrive (a second copy of a notification, a
  /// request sent before it should have been), where waiting is the only way to look for an absent event.
  let processSettle = secs 1.
  /// A gap long enough for a stopwatch to read a positive elapsed time, and no longer.
  let measurableGap = ms 2.
  /// A wait that uses no CPU, for the perf budget clock's case: long enough that a clock which counted the wait would
  /// read most of it, short enough that the case costs the suite nothing.
  let cpuClockWait = ms 100.
  /// How often the pool sampler (`SAGEFS_POOL_SAMPLE`) queues its marker item. Short against the stalls it looks for
  /// (a second and more), long enough that sampling costs the run nothing.
  let poolSampleEvery = ms 50.
  /// How long the pool sampler's marker waits before it records a stall and has the process's stacks captured.
  let poolStallAfter = secs 1.
  /// The delay inside a timed piece of work, when the test then asserts the measured time is at
  /// least this much.
  let timedWork = ms 20.
  /// Let a just-started daemon finish warmup (module init, JIT of the request pipeline) before
  /// its memory baseline is taken, so the baseline is not a mid-startup reading.
  let warmupSettle = secs 2.
  /// Let a just-started in-process server or file watcher begin before the first request or edit.
  let startSettle = secs 1.
  /// Let an SSE connection establish before the event it should carry is triggered.
  let connectSettle = ms 200.

  // Poll intervals: how often a loop looks again. Each is how fast the thing being waited on
  // can change, not how long the loop may run (that is a ceiling above or a budget below).

  /// An in-process flag flips within a few milliseconds (an Elm loop draining).
  let pollTight = ms 10.
  /// A timer thread flushes a batch within a few tens of milliseconds.
  let pollFlush = ms 20.
  /// A landing drives real `git` subprocesses, so each look costs real work.
  let pollLanding = ms 25.
  /// A measurement of how long a save takes to be served: finer than the thing measured, so the poll is not the number.
  let pollMeasure = ms 10.
  /// A local server that answers fast once it is up: a daemon's health during startup, or a
  /// route settling on a value.
  let pollQuick = ms 100.
  /// A page's DOM, or a file that another process still holds open.
  let pollPage = ms 200.
  /// A service, app or SSE connection coming up over a few seconds.
  let pollService = ms 250.
  /// A file the init profile writes, or a session changing workflow, both over several seconds.
  let pollMedium = ms 500.
  /// A session or a hot reload that takes many seconds to land.
  let pollSlow = secs 1.
  /// A probe interval parked far enough out that it cannot fire inside the one test that sets it: that test posts
  /// the `ProbeResult` completing its own daemon start by hand, so its manually posted result is the only
  /// completion allowed to decide the outcome. An hour outlives any test, and no one waits it.
  let parkedProbeInterval = hours 1.

  // The Jupyter kernel over a real socket.

  /// How long the kernel test waits for the kernel's own ZMQ sockets to
  /// accept a connection. The kernel binds them when it starts, so this is
  /// how long that takes on a cold process.
  let jupyterKernelBind = eventBudget 0.03
  /// How long the kernel test waits for the answer to an execution. The
  /// daemon has no session for the working directory yet, so the kernel
  /// creates one, and a cold session takes seconds to warm up.
  let jupyterKernelExec = eventBudget 0.05
  /// How long the kernel test waits for the IOPub subscription to be
  /// registered before it sends the request — a PUB socket drops a
  /// broadcast a late subscriber never sees.
  let jupyterKernelSubscribe = ms 500.
  /// The warmup budget the bridge tests give the kernel when it waits for
  /// a session it just created. The bridge polls until the daemon says
  /// Ready, so this only has to be long enough for the poll to run a few
  /// times — the real cold-build wait is the product's, not a test's.
  let jupyterBridgeWarmup = secs 5.
  /// The budget the bridge test gives a session that NEVER becomes ready,
  /// so the test that proves the bridge gives up rather than waiting
  /// forever does not itself wait forever.
  let jupyterBridgeNeverReady = secs 1.

  // Request timeouts on one HTTP call.

  /// One probe request to a local server, in a loop that retries it. Short on purpose: this is a
  /// probe in a retry protocol, not a wait that ends a passing test.
  let httpProbe = secs 5.
  /// One request that may have to start work first (create a session, serve a page). A share of the
  /// one pass deadline, not a fixed clock: under load a cold session create legitimately takes longer
  /// than a quiet 10 s, and a fixed HttpClient.Timeout then throws TaskCanceledException mid-pass.
  /// reachBuilt is the real event; this only bounds a hung daemon.
  let httpRequest =
    LoadBudget.ensureDeadline ()
    LoadBudget.share 0.05
  /// One request to a daemon that may be mid-build. Same single deadline as httpRequest; the browser
  /// runner used to pin this at 30 s after the same TaskCanceledException under gate load.
  let httpDaemon =
    LoadBudget.ensureDeadline ()
    LoadBudget.share 0.05
  /// How long a test listens to an SSE stream for the event it triggered.
  let sseListen = eventBudget 0.02

  // Budgets for a whole wait that ends when something becomes ready.

  /// A daemon, session or discovery on the small sample becoming ready.
  let readyBudget = eventBudget 0.05
  /// Four sample sessions, each loaded and evaluated in turn, all reaching Ready.
  let loadedSessionsReady = eventBudget 0.07
  /// Ceiling on ONE measured edit reaching its verdict on the live-testing stream. A healthy edit takes
  /// about a second; reaching this means the daemon stopped answering, and it is generous because a cold
  /// runner pays for a type-check cache and a JIT that nobody warmed. A passing run never waits it out.
  /// It is a generous multiple because the gate shares this box with other CI: a 30s ceiling read the
  /// verdict frame late at load 8 and failed a case that passed 3/3 alone. These waits are correctness
  /// ceilings, not latency measurements (the p95 assertions live in LiveTestingLatencyTests and read the
  /// real time regardless of how long the ceiling allows), so headroom costs nothing on a quiet box.
  let liveTestingVerdictCeiling = eventBudget 0.08
  /// Ceiling on the HTTP request that holds a test for a debugger, and on the one that releases
  /// it. Holding waits for the host to reach the test, and releasing waits for the test to
  /// finish, so both outlast an ordinary request. The daemon gives up at its own window
  /// (`SageFs.Timeouts.debugHold`), so the request waits a little past it.
  let debugHoldRequest = SageFs.Timeouts.debugHold + eventBudget 0.02
  /// Ceiling on a DEBUGGER attaching to the process the daemon holds a test in. The attach has to
  /// land inside the daemon's own hold window, because that window is when the test can still be
  /// caught, and the window scales with the machine. A passing run never waits it out.
  let debugAttach = SageFs.Timeouts.debugHold - secs 30.
  /// Ceiling on the request that releases a test whose host a debugger has stopped. The daemon owes the answer by the end of
  /// the host's park plus the grace for the wire (`SilentHost.Wait.relayCeilingFor`), so the request waits a little past that:
  /// a release that has not been answered by then is a daemon that never answers, which is the defect, and not a slow machine.
  let debugSilentHostRequest =
    SageFs.SilentHost.Wait.relayCeilingFor SageFs.Timeouts.debugContinuePark SageFs.Timeouts.debugHostAnswerGrace + patienceBrief
  /// Ceiling on an evaluated verdict being confirmed by a real build: the quiet window, a rebuild that
  /// restarts the worker, and a run against what it built. A passing run never waits it out. It outlasts the
  /// product's own deadline for a confirmation (`Timeouts.liveTestConfirmationDeadline`) by the margin of one
  /// verdict, so a confirmation that never answers is reported by the daemon on the row (`BuildUnanswered`)
  /// and not by this wait giving up a moment before the daemon does.
  let buildConfirmation = SageFs.Timeouts.liveTestConfirmationDeadline + liveTestingVerdictCeiling
  /// How long a journey that has put Hello.fs back waits for the daemon to start judging the restored text
  /// before it concludes the restore changed nothing. A restore that does change something is judged within a
  /// second (a type-check and an eval), so this is several times that; only a restore that changes nothing
  /// ever waits it out.
  let liveTestingRestoreProbe = secs 5.
  // Wall-clock p95 gates are OBSERVATIONS, not verdicts. This machine is never quiet: two Actions runners share
  // it, and a saved-to-green p95 of 460ms at load 3 read 3389ms at load 15 with the same code. A finite bound
  // turns that machine noise into a red tier, which spends an hour of gate time proving nothing about the commit.
  // LatencyStats.gate treats Timeout.InfiniteTimeSpan as "no bound set yet": the LATENCY line still prints
  // p50/p95/max for a human to watch, and every correctness assertion in the series still runs (route taken,
  // per-save verdicts, applied deltas). To chase a specific regression, set one of these to a finite number on
  // a quiet machine; the measurement is the same either way.
  let latencyObservationOnly = System.Threading.Timeout.InfiniteTimeSpan
  let liveTestingKeystrokeP95Bound = latencyObservationOnly
  let liveTestingSaveToGreenP95Bound = latencyObservationOnly
  let hotReloadPatchServedP95Bound = latencyObservationOnly
  let hotReloadPatchConfirmedP95Bound = latencyObservationOnly
  let hotReloadRestartServedP95Bound = latencyObservationOnly
  let hotReloadDeltaServedP95Bound = latencyObservationOnly
  /// The daemon's own wall-clock save fires 60s after start and does not get faster on a faster
  /// runner, so both resume waits (the save becoming durable, the second daemon rebuilding the
  /// session) are a generous multiple of it.
  let daemonResumeCeiling = eventBudget 0.05
  /// A save verdict after 160,000 stack walks: the tiered reflection reads make this slower than
  /// a quiet app needs.
  let heavyVerdictBudget = eventBudget 0.10
  /// A real-git-backed landing reaching a terminal state. Generous relative to `pollLanding`.
  let landingBudget = eventBudget 0.02
  /// The default window an idle daemon's memory is watched over. `SAGEFS_IDLE_RSS_SOAK_MINUTES`
  /// widens it on purpose.
  let idleRssWindow = secs 60.
  /// How often the idle daemon's memory is sampled, so a failure shows the shape of the growth.
  let idleRssSampleInterval = secs 15.
  /// A hot-reload host printing the port its worker listens on.
  let workerPortReport = eventBudget 0.05
  /// A hot-reload host's session becoming Ready, including its first build. A fixed 180 s let one row's cold
  /// host time out under load 7.2 while every other row held; the wait ends the moment Ready appears, so
  /// draw it from the one pass deadline.
  let workerSessionReady = eventBudget 0.08
  /// How long a shard waits its turn for the build lock in AppRunnerTests. The holder is always alive and its own build is
  /// bounded by `workerSessionReady`, and a dead holder frees the lock at once, so the wait is the holders ahead of it: the
  /// gate's five shards plus one, each at most that long. The lock is waited for, not raced, so nothing here is a guess at
  /// how busy the machine is. A share of the same deadline, smaller than six full builds.
  let buildLockQueue = eventBudget 0.15
  /// The running app answering its first request.
  let appFirstAnswer = eventBudget 0.02
  /// The worker reporting that a file is watched after watch-all.
  let watchRegistered = eventBudget 0.02
  /// A hot-reload save reaching its first verdict. A generous multiple for the same reason as
  /// `liveTestingVerdictCeiling`: the gate shares the box with other CI, and a landing verdict read
  /// at 60s under load 8 failed a case that passed 3/3 alone. This is a correctness ceiling, not a
  /// measurement; the latency series assert their own bounds on the real time.
  let saveVerdict = eventBudget 0.12
  /// A patch ending in confirmed or never-entered. Outlasts `Timeouts.patchConfirmation` (10s), the bound the worker
  /// itself gives the patched code to run. The wide margin is for the gate sharing the box with other CI: a verdict
  /// read at 40s under load failed a parity case that passed three times alone. This is a correctness ceiling, not a
  /// measurement; a patch that never confirms still fails it.
  let patchOutcome = eventBudget 0.08

  // Bounds a test hands to the code under test.

  /// A bound the code under test never reaches because the test ends the wait first.
  let unreachedBound = hours 1.
  /// A probe bound short enough that a worker which never answers is refused inside the test.
  let hungProbeBound = ms 200.
  /// The ready bound a test hands to an orchestration whose fake host answers at once and
  /// ignores it, so only the code that passes the bound along is exercised.
  let handedReadyBound = secs 5.
  /// How long the host is asked to wait for entry probes in a test where the answer is
  /// already settled.
  let entryAwaitBound = ms 300.
  /// How long evaluated code sleeps when a test has to interrupt or kill it. Far longer than
  /// `patience`, so the test can only pass by ending the eval early.
  let runawayEval = secs 60.
  /// How soon after an eval starts a test cancels it, long before the eval would finish by itself.
  let cancelAfter = ms 700.

  // The restart policy the deterministic simulations run under. `RestartPolicy.defaultPolicy` is NOT
  // used: its startup-crash window is a wait for the machine, scaled by `SAGEFS_MACHINE_TIER` (10s on
  // `Fast`, 50s on `Constrained`), so a simulation built on it changes meaning with the machine it runs
  // on. A 20s gap is "spaced" against 10s and "rapid" against 50s. These values are what the product
  // ships on a `Fast` machine, written out here so no tier can move them.

  /// How many restarts the simulation policy allows before it gives up.
  let simMaxRestarts = 5
  /// How many restarts a loop of startup crashes gets before the simulation policy gives up.
  let simStartupCrashMaxRestarts = 3
  /// The delay before the first restart; each later one doubles it.
  let simBackoffBase = secs 1.
  /// The longest delay between restarts.
  let simBackoffMax = secs 30.
  /// Restarts older than this are forgotten, so a quiet stretch past it starts a new window.
  let simResetWindow = System.TimeSpan.FromMinutes 5.
  /// A crash within this long of the previous restart is a startup crash.
  let simStartupCrashWindow = secs 10.

  /// The restart policy every simulation test builds its scenarios from. A test that needs a different
  /// ceiling writes `{ TestTimeouts.simRestartPolicy with MaxRestarts = ... }`.
  let simRestartPolicy : SageFs.RestartPolicy.Policy =
    { MaxRestarts = simMaxRestarts
      BackoffBase = simBackoffBase
      BackoffMax = simBackoffMax
      ResetWindow = simResetWindow
      StartupCrashWindow = simStartupCrashWindow
      StartupCrashMaxRestarts = simStartupCrashMaxRestarts }

  /// `policy` with every duration replaced by the fixed simulation value, so a policy that came from
  /// somewhere tier-scaled (a generator that reads `RestartPolicy.defaultPolicy`) runs the same on every
  /// machine. The counts are the caller's own. Every field is named, so a duration added to the policy is
  /// a compile error here until someone decides what the simulation value for it is.
  let pinSimDurations (policy: SageFs.RestartPolicy.Policy) : SageFs.RestartPolicy.Policy =
    { MaxRestarts = policy.MaxRestarts
      BackoffBase = simBackoffBase
      BackoffMax = simBackoffMax
      ResetWindow = simResetWindow
      StartupCrashWindow = simStartupCrashWindow
      StartupCrashMaxRestarts = policy.StartupCrashMaxRestarts }

  /// `scenario` with its policy pinned (`pinSimDurations`). The generators in `SageFs.Simulation`
  /// build their scenarios from `RestartPolicy.defaultPolicy`, so every simulation test that takes a
  /// scenario from them passes it through here before it runs.
  let pinSimScenario (scenario: SageFs.Simulation.Scenario.Scenario) : SageFs.Simulation.Scenario.Scenario =
    { scenario with Policy = pinSimDurations scenario.Policy }

  // Crash scenarios for the deterministic simulation. These are inputs to the scenario, not
  // waits, and they are chosen against `simRestartPolicy` (a crash within its 10s startup window
  // is a startup crash; a gap over its 5 minute reset window starts a new window).

  /// Crashes spaced past the startup window and inside the reset window: none is a startup
  /// crash and all share one window.
  let crashGapSpaced = secs 20.
  /// A crash right after the last one, inside the startup window: the startup-crash circuit breaker.
  let crashGapRapid = secs 2.
  /// A quiet stretch longer than the reset window, so the restart count starts over.
  let quietPastResetWindow = secs 400.
  /// One tick of a clock that carries no event.
  let clockTick = secs 1.

  // --- tests S to Z ---

  // Ceilings. A test that reaches one has failed: a ceiling is never how a passing test
  // finishes, so a long one costs a green run nothing.

  // `patience` (20 s) is defined once, in the section above, and used here too.

  /// How long a page is watched for a claim that must NOT appear (a "daemon not running" banner on a page that
  /// was only suspended). A negative watch, so it is the length of the window and not a ceiling: a loaded
  /// machine only takes fewer looks inside it, which cannot make the watch fail.
  let pageQuietWatch = System.TimeSpan.FromSeconds 5.

  /// The ceiling on a wait for something a loaded machine still does within a few
  /// seconds: a host starting or stopping, a child process dying, a call parking.
  /// Twenty seconds for the same reason as `patience`: it is a ceiling, and a passing run never reaches it.
  let shortPatience = eventBudget 0.02

  /// The ceiling on an in-process event that normally lands in milliseconds (an outcome
  /// report, a timer firing, a callback, a file watcher callback, a status notification from a
  /// background task). Twenty seconds absorbs a starved thread pool at a load average of 40; a
  /// passing run never reaches it.
  let briefPatience = eventBudget 0.02

  /// The ceiling on a real child process reaching a state that needs it to start up.
  let processStartPatience = eventBudget 0.03

  /// The client timeout for one ordinary HTTP request to a local host that is already up.
  let requestPatience = eventBudget 0.02
  /// The ceiling on a switched dashboard panel's history re-rendering on a loaded machine. Named
  /// for what the wait actually is (SSE catch-up plus render) rather than borrowed from
  /// requestPatience, a single HTTP round trip. Note the re-attribution: the failure this was
  /// introduced alongside was later PROVEN to be stale build artifacts, not a slow render — nine
  /// consecutive green switch runs once the chain and the sample bins came from one build — so this
  /// ceiling stands as the right budget, not as a workaround that was needed.
  let panelSwitchRender = eventBudget 0.05

  /// The client timeout for a long-lived SSE read: the stream stays open for as long as
  /// the test reads it, so this bounds the first byte, not the whole stream.
  let streamReadPatience = eventBudget 0.03

  /// How long a file write is retried when a just-killed process may still hold the file.
  let fileLockRetryPatience = System.TimeSpan.FromSeconds 15.

  /// The ceiling on `npm ci` for the VS Code extension: a cold install downloads the tree.
  let npmInstallPatience = eventBudget 0.08

  /// The ceiling on an `npm run compile*` of the VS Code extension (Fable plus tsc, cold).
  let npmCompilePatience = eventBudget 0.10

  // Poll intervals: the pause between two looks at a condition that has no event to wait on.

  /// Polling a value held in this process.
  let inProcessPoll = System.TimeSpan.FromMilliseconds 10.

  /// Polling an async condition (an actor's state, a task-returning probe).
  let asyncConditionPoll = System.TimeSpan.FromMilliseconds 50.

  /// Polling something outside the condition's own thread that changes within a second:
  /// a child process exiting, a served value flipping, a UI probe.
  let poll = System.TimeSpan.FromMilliseconds 100.

  /// Polling a local HTTP endpoint or a file the worker writes.
  let localHttpPoll = System.TimeSpan.FromMilliseconds 200.

  /// Polling text in a VS Code window, or a daemon that is still binding its port.
  let uiPoll = System.TimeSpan.FromMilliseconds 250.

  /// Polling a host that is still warming: each probe is a real round trip, and a cold
  /// runner takes a minute or more.
  let warmupPoll = System.TimeSpan.FromMilliseconds 500.

  /// Polling something that changes on the scale of seconds: a daemon's session list, a
  /// status bar, a connection that is retried, the text a running app printed to the dashboard
  /// (a read costs a page render, and half a second would only add load).
  let slowPoll = System.TimeSpan.FromSeconds 1.

  // Settles: real time a test lets pass because the effect under test needs it.

  /// A real wall-clock gap so a timestamp taken after it is strictly later than one
  /// taken before it, not the same tick.
  let clockGap = System.TimeSpan.FromMilliseconds 30.

  /// How long a test watches for an answer that must NOT come yet (a caller parked on a session
  /// that is still rebuilding). The session manager answers a parked caller in the same step that
  /// makes the answer true, with no timer, so an answer that was going to arrive wrongly arrives
  /// within a few scheduling turns. This is long enough for that and short enough not to be felt.
  let absentAnswerWindow = System.TimeSpan.FromMilliseconds 300.

  /// A pause for a file watcher to re-arm after a failed eval's burst of events.
  let watcherRearmSettle = System.TimeSpan.FromSeconds 1.

  /// A margin so small that it only separates "at a boundary" from "just past it", and a
  /// rounding tolerance for a jittered span.
  let boundaryMargin = System.TimeSpan.FromMilliseconds 1.

  /// How far past a bound a scenario puts a value it needs to be unambiguously beyond: a clock past a lease or a
  /// queued ask's ttl, an elapsed past an inactivity window.
  let pastBoundBy = System.TimeSpan.FromSeconds 1.

  /// How far past the restart grace the exhausted-restart-budget scenario checks: after
  /// the fifth restart spaced eleven seconds apart, before any window resets.
  let exhaustedBudgetCheckOffset = System.TimeSpan.FromSeconds 55.

  // Windows and deadlines a test hands to the code under test.

  /// An inactivity window that a stream the test serves ends well inside. The test never waits it out, so it is
  /// as long as the ceiling on a real server: a starved turn on a loaded machine must not make it expire.
  let streamWindowCleanEnd = secs 20.

  /// An inactivity window a stalled worker has to outlast so the proxy reports TimedOut.
  let streamWindowStalled = System.TimeSpan.FromMilliseconds 150.

  /// An inactivity window longer than the gap between lines of a slow, steady stream,
  /// shorter than the whole stream: it must be re-armed by every line, not run once.
  /// Two seconds, so a gap of 100 ms has to be stretched twentyfold by a starved turn before it
  /// reaches the window (350 ms was a gap stretched 3.5 times, which a loaded machine does).
  let streamWindowSteady = secs 2.

  /// A read window that must NOT be what ends a cancelled run. It is longer than `patience`, the
  /// ceiling on the wait the test makes for the cancel to land, so a run that waited it out
  /// would be caught by that ceiling first.
  let streamWindowNeverWaitedOut = secs 60.

  /// An inactivity window that nothing in the test waits for.
  let inactivityWindowLong = System.TimeSpan.FromSeconds 30.

  /// An inactivity window nobody touches, so it expires inside the test.
  let inactivityWindowExpiring = System.TimeSpan.FromMilliseconds 50.

  /// How long a command may hold the session manager's loop before a test's fast supervisor
  /// watchdog calls it wedged. Real time but tiny: the wedge tests wait on the alarm, not a sleep.
  let watchdogWedgeAfter = System.TimeSpan.FromMilliseconds 150.

  /// How often a test's fast supervisor watchdog looks at the loop: a tenth of the wedge window.
  let watchdogCheckEvery = System.TimeSpan.FromMilliseconds 15.

  /// The deadline a test gives the live-values walk for one binding whose getter never returns.
  /// Real time but tiny: the case waits on the walk giving up, and a longer one only slows it down.
  let blockedGetterBudget = System.TimeSpan.FromMilliseconds 150.

  /// How long a test gives a getter that was told to stop (Thread.Interrupt) to leave its wait.
  /// Real time but small: the case waits on the getter's own signal, this only bounds a getter that ignores it.
  let interruptGrace = System.TimeSpan.FromMilliseconds 300.

  /// The timeout handed to a timer join. An idle timer has to be joined well inside it,
  /// not by sitting it out. Sixty seconds, so that "well inside" (three quarters of it) is 45 s
  /// of slack for a starved machine and a join that sits it out is still told apart: it takes
  /// the whole minute. A passing run joins at once and never waits any of it.
  let timerJoinTimeout = System.TimeSpan.FromSeconds 60.

  /// A deadline far shorter than the work it bounds, so the deadline fires.
  let deadlineTight = System.TimeSpan.FromMilliseconds 50.

  /// Work that takes far longer than `deadlineTight`, so only the deadline can end it.
  let slowWork = System.TimeSpan.FromSeconds 2.

  /// A deadline the work finishes well inside.
  let deadlineRoomy = System.TimeSpan.FromSeconds 5.

  /// The `wait_seconds` a get_session_status test asks for, below the cap.
  let statusWaitRequest = System.TimeSpan.FromSeconds 5.

  /// A valid per-test timeout a settings test applies and then restores.
  let validPerTestTimeout = System.TimeSpan.FromSeconds 7.

  /// A valid test-run stall window a settings test applies and then restores.
  let validStallWindow = System.TimeSpan.FromMinutes 3.

  /// An ordinary timeout inside the range ValidTimeout accepts, neither edge.
  let ordinaryValidTimeout = System.TimeSpan.FromSeconds 30.

  /// A timeout with an unremarkable value, to prove ValidTimeout hands back what it took.
  let roundTripTimeout = System.TimeSpan.FromSeconds 42.

  /// The freshness window handed to the agent presence check. The tests stamp the last tool
  /// call exactly this long before "now", and one tick later.
  let agentFreshnessWindow = System.TimeSpan.FromMinutes 10.

  /// How far beyond the update-check interval the last check was, in the test that proves a
  /// check past the interval is due.
  let updateCheckOverrun = System.TimeSpan.FromHours 1.

  /// A last check recent enough to be well inside the update-check interval.
  let updateCheckRecent = System.TimeSpan.FromMinutes 5.

  // Scenario durations: inputs to a value under test, never waited on.

  /// How long a test that passed took, where the value does not matter to the assertion.
  let testElapsed = System.TimeSpan.FromMilliseconds 10.

  /// A second elapsed, for a test that needs two results it can tell apart.
  let testElapsedOther = System.TimeSpan.FromMilliseconds 20.

  /// How long a tree-sitter pass took in a diagnostics timing record.
  let treeSitterElapsed = System.TimeSpan.FromMilliseconds 5.

  /// How long an FCS pass took in a diagnostics timing record.
  let fcsElapsed = System.TimeSpan.FromMilliseconds 10.

  /// How long a reloaded file took to reload.
  let fileReloadElapsed = System.TimeSpan.FromMilliseconds 50.

  /// How long a warmup took, in a warmup-completed event.
  let warmupElapsed = System.TimeSpan.FromSeconds 2.

  /// How long a stream was silent before it was called stalled.
  let streamStalledAfter = System.TimeSpan.FromSeconds 30.

  /// The limit a timed-out test reports it hit.
  let testTimeLimit = System.TimeSpan.FromSeconds 5.

  /// How long ago a test last passed, in a failure narrative.
  let timeSinceLastPass = System.TimeSpan.FromMinutes 5.

  /// How long a session has gone unseen when the dashboard calls it stale.
  let sessionStaleFor = System.TimeSpan.FromMinutes 15.

  /// A session age so far past the idle threshold that only a state that is never idle
  /// can explain a non-idle reading.
  let sessionAgeFarPastIdle = System.TimeSpan.FromDays 30.

  /// A session whose last activity was a day ago, long past the idle threshold.
  let sessionAgeOneDay = System.TimeSpan.FromDays 1.

  /// A restart estimate a scenario puts into a transition cost record by hand. It is not the
  /// product's own estimate.
  let sampleRestartEstimate = System.TimeSpan.FromSeconds 8.

  /// The UTC offset a log timestamp carries (UTC+2).
  let sampleUtcOffset = System.TimeSpan.FromHours 2.

  // Simulation scenarios: virtual time. These are inputs the scenario feeds the clock, not
  // waits the test makes.

  /// The gap between crashes that is wider than the startup-crash window, so none counts
  /// as a startup crash.
  let crashSpacingPastStartupWindow = System.TimeSpan.FromSeconds 20.

  /// The gap between crashes that falls inside the startup-crash window.
  let crashSpacingInsideStartupWindow = System.TimeSpan.FromSeconds 2.

  /// A silence long enough that the warmup inactivity bound has fired.
  let warmupSilenceLong = System.TimeSpan.FromMinutes 5.

  /// An elapsed well inside both warmup bounds.
  let warmupElapsedInsideBounds = System.TimeSpan.FromMinutes 1.

  /// An elapsed early in a warmup, inside the inactivity bound.
  let warmupElapsedEarly = System.TimeSpan.FromSeconds 5.

  /// The short inactivity bound the progress property runs under.
  let warmupInactivityShort = System.TimeSpan.FromSeconds 5.

  /// How far the clock advances between progress reports, under the short bound.
  let warmupProgressStep = System.TimeSpan.FromSeconds 4.

  /// A single small clock advance before a stop.
  let clockAdvanceSmall = System.TimeSpan.FromSeconds 1.

  // --- tests L to R ---
  // A ceiling is how long a wait may take before the test calls it failed. A test that reaches
  // one has failed; it is never how a passing test finishes. Where a wait ends the moment the
  // thing it waits on happens, a generous ceiling costs a passing test nothing.

  // `patience` (20 s) is defined once, in the A to K section, and used here too.

  /// How many of the owner monitor's own poll intervals a test waits for it to notice that
  /// the process it watches is gone. The monitor polls on `SageFs.OwnerMonitor.pollIntervalMs`
  /// (the worker's parent monitor uses the same value), so this follows the product's cadence.
  let monitorPollsAllowed = 5

  /// Ceiling on a process monitor noticing a dead or recycled pid and cancelling: the poll intervals it
  /// needs (`monitorPollsAllowed`) plus the long event bound, because on a loaded machine the monitor's
  /// own timer turns come late. A passing run ends the wait when the monitor cancels and never reaches it.
  let monitorNotice =
    patience + System.TimeSpan.FromMilliseconds (float (SageFs.OwnerMonitor.pollIntervalMs * monitorPollsAllowed))

  /// How long a test lets an in-process subscriber callback fire, or lets the same callback
  /// show it does not fire a second time. There is no signal to wait on for "nothing happened".
  let callbackSettle = System.TimeSpan.FromMilliseconds 200.

  /// A pause for something just started on another thread (a watcher arming, an actor
  /// beginning to receive) before the test acts on it. Paired with a barrier where one exists.
  let threadStartSettle = System.TimeSpan.FromMilliseconds 50.

  /// Pause between retries of an IO call that fails for a moment because another process holds
  /// the file. The retry loop is bounded by its own deadline.
  let retryInterval = System.TimeSpan.FromMilliseconds 200.

  /// How often a wait re-reads a page or an HTTP endpoint it is waiting on. Sub-second so a
  /// state that is already true is seen at once; the wait ends on the first read that passes.
  let pollInterval = System.TimeSpan.FromMilliseconds 500.

  /// The wait a `run_tests` call asks for when the fake engine answers at once, so the call
  /// returns when the engine does and never after the whole wait.
  let runTestsWait = eventBudget 0.02

  /// The wait a `run_tests` call asks for when the fake worker is silent for all of it. The
  /// call has to run out its wait to hand back a pending request id, so this is a delay the
  /// test pays in full: short on purpose.
  let runTestsSilentWait = System.TimeSpan.FromMilliseconds 50.

  /// One MCP tool call that does no build and no restart. The daemon answers in milliseconds
  /// once a session is Ready, so reaching this means the call is stuck.
  let toolCall = eventBudget 0.02

  /// How long a `get_session_status` or `run_tests` call asks the daemon to hold it open for a
  /// warming session or a running test run. It is the daemon's own cap on that wait, so asking for
  /// more would only be clamped, and the daemon does the waiting so the test never polls.
  let daemonHeldWait = System.TimeSpan.FromSeconds 60.

  /// Slack added to a product bound when a test waits on a call that product bound limits.
  /// It covers the thread-pool and scheduling noise between the product giving up and the
  /// test seeing the answer.
  let boundSlack = eventBudget 0.02

  /// One MCP tool call that may restart the session first (run_app moves an Interactive
  /// session into HotReload, hard_reset_fsi_session respawns the worker). Both are bounded by
  /// `SageFs.Timeouts.warmupReadyPollMax`, so the test waits that long plus slack.
  let toolCallThatRestarts = SageFs.Timeouts.warmupReadyPollMax + boundSlack

  /// One request from a test HTTP client to a daemon under load, where the daemon may be busy
  /// warming a session. Past this the request is stuck, not slow.
  let daemonRequest = eventBudget 0.03

  /// One probe of the dashboard inside a poll loop. Short because the loop retries; a probe
  /// that hangs for longer only delays the next one.
  let dashboardProbe = System.TimeSpan.FromSeconds 5.

  /// The first line a spawned daemon writes to stdout. It needs real warmup time (ASP.NET Core
  /// startup), so this is generous; the read ends as soon as the line arrives.
  let daemonFirstOutput = eventBudget 0.05

  /// A session on a small project reaching Ready after create, with build output already on disk.
  let sessionReady = System.TimeSpan.FromSeconds 60.

  /// A session coming back Ready after a worker respawn, or holding its project once Ready.
  /// Both are bounded by `SageFs.Timeouts.warmupReadyPollMax` on the product side, so a faulted
  /// session reports before this runs out.
  let sessionBackAfterRestart = eventBudget 0.05

  /// A session reaching Ready when the create also builds the project cold (restore and compile).
  /// 240 s was enough for one shard alone and not for five at once: in the 2026-10-18 local gate the Dogfood REPL
  /// session (a cold build of the whole SageFs.Tests project plus an isolated host start) hit it in two gate runs in
  /// a row, in the same shard, with the machine tier probe reading "2.1 times the reference". The daemon itself was
  /// up in about 2 s each time and the three cases passed alone in about 2 minutes, so the wait was a slow build,
  /// not a hang. The product bound on a session start is `SageFs.Timeouts.warmupReadyPollMax`; this only has to
  /// outlast a cold build on a busy box.
  let sessionReadyColdBuild = eventBudget 0.08

  /// A multi-target sample reaching Ready or Faulted after create, built cold for each target.
  let multiTargetSettle = eventBudget 0.05

  /// How many seconds one `get_session_status` call holds the request open for a warming session.
  /// The tool clamps anything above its own ceiling (60), so a longer wait is a loop of these.
  let sessionStatusLongWaitSeconds = 60

  /// A console app started by run_app printing its first line to the dashboard. No private clock:
  /// a share of the single pass deadline published by the runner.
  let appOutputAppears = LoadBudget.share 0.05

  /// A running app printing the edited text after a save. A rebuild, a restart and a write-back
  /// are allowed before the new text shows. Same single deadline, a larger share because the
  /// route is longer; the measured time is printed by the test and never asserted here.
  let appOutputAfterSave = LoadBudget.share 0.2


  /// How long the tool layer's read caches (list_tests, coverage_intel, and the narrative
  /// cache behind explain_test_failure and diagnose) may lag a state change the status endpoint
  /// already confirmed. Waits poll and end early.
  let toolCacheCatchUp = eventBudget 0.02

  // ---- half B ----
  // Files L to Z. The same rules as above: named for what the wait or the input is FOR, and a
  // ceiling is never how a passing test finishes.

  let private mins (n: float) = System.TimeSpan.FromMinutes n
  let private days (n: float) = System.TimeSpan.FromDays n

  // Waits on a spawned process.

  /// The ceiling on a `where code` lookup finishing once its first line has been read.
  let shimLookupExit = secs 3.

  // Pid reuse and the start-time fence (OwnerMonitor).

  /// How much later (or earlier) a process that reused a dead owner's pid started than the
  /// owner did: a day, which is unambiguously a different process and not read jitter.
  let pidReuseGap = days 1.
  /// The jitter the fence tolerance has to exceed, so two reads of one process's start never
  /// disagree. Real cross-process skew is microseconds; this is far above it.
  let readJitterCeiling = ms 10.
  /// The shortest gap a real pid reuse leaves between two processes that held the same pid
  /// (sequential pid allocation takes seconds to hours to wrap). The fence tolerance has to
  /// stay below it.
  let shortestRealPidReuseGap = mins 1.

  // Bounds and windows a test hands to the code under test.

  /// A save-confirmation bound that differs from the product's `Timeouts.patchConfirmation`, to
  /// show the announcer hands on the bound it is given and does not read its own.
  let patchBoundOther = secs 7.
  /// A restart policy's reset window made short, so the window cases need a minute or two of
  /// fake time. Everything else in the policy is the product's.
  let restartResetWindowShort = mins 1.
  /// The grace period every `Watchdog.decide` case runs with. The cases put the daemon's last
  /// start inside it or beyond it, so they are written as fractions and multiples of it.
  let watchdogGracePeriod = secs 10.
  /// How long a save waited for the compiler before it was dropped, as the compiler-busy event
  /// reports it.
  let compilerQueueWaited = secs 60.
  /// How long the compiler-busy journey holds the eval queue: past the second save's
  /// bounded queue wait (compilerQueueWaited), so that expiry fires while the hold
  /// still stands. The journey ends on the verdict it is waiting for, not on this
  /// elapsing, and the short margin keeps the next run's queue clean.
  let heldEvalHold = secs 70.
  /// The eval budget a save ran out of, as the timed-out event reports it.
  let reloadEvalBudget = mins 5.
  /// How much older than the build a source file is when it was written well before it.
  let sourceWrittenBeforeBuildBy = mins 5.
  /// How much newer than the build a source file is when it was edited right after it: any
  /// positive gap counts, so the smallest whole second.
  let sourceEditedAfterBuildBy = secs 1.
  /// A friction retention window made short enough that a handful of rows crosses it. Not the
  /// product's default.
  let smallRetentionWindow = days 5.

  // Fakes that finish after a tiny, real delay.

  /// A fake async step that yields once before it throws, so the exception arrives on a
  /// continuation and not on the calling stack.
  let yieldBeforeFault = ms 1.
  /// A fire-and-forget task started on the thread pool gets this long to run or to log
  /// before the test looks at what it did. There is no signal to wait on for "it was swallowed".
  let fireAndForgetSettle = ms 100.
  /// The fast side of a race between two asyncs, finishing well before `slowWork`.
  let fastRaceSide = ms 10.

  // A server a test runs that holds a connection or a reply.

  /// A worker that is still busy: it sends nothing more for far longer than any wait the
  /// test makes, so only the proxy's own window or a cancel can end the read.
  let workerSilentFor = secs 60.
  /// The gap between lines of a slow, steady stream. Each gap stays well inside `streamWindowSteady`,
  /// and the lines go on until the stream has outlasted it as a whole (`steadyStreamLasts`).
  let streamLineGap = ms 100.
  /// How long a slow, steady stream runs: a quarter past `streamWindowSteady`, so a window that was
  /// armed once and never re-armed would have expired inside it.
  let steadyStreamLasts = streamWindowSteady + streamWindowSteady / 4.
  /// A worker whose HTTP server is wedged: the proxy never answers within the test.
  let hungWorkerReply = secs 60.
  /// How long a stop of that hung worker may take before the case calls it a hang. Half the proxy's hang,
  /// derived from it and not guessed: a stop that waited on the hung proxy takes at least `hungWorkerReply`,
  /// so it can never fit under this, while a healthy stop (its own bound is a sum of waits, about 5.5 seconds
  /// on an idle machine) has a wide margin however loaded the machine is. A flat ten seconds was both: it did
  /// not follow the hang, and a healthy stop lost to it when the gate shared the machine with other builds.
  let hungWorkerStopBudget = System.TimeSpan.FromTicks(hungWorkerReply.Ticks / 2L)

  // A real VS Code window, driven over its debug port.

  /// The editor's debug port answering after launch.
  let editorPortReady = eventBudget 0.02
  /// The editor's debug port released after the old instance was killed, before the next launch
  /// reuses it.
  let editorPortReleased = secs 10.
  /// The quick-input palette appearing or closing after the keystroke that toggles it.
  let paletteToggle = eventBudget 0.02
  /// The palette closing when a close was already asked for and only the render is left.
  let paletteClosedAlready = secs 2.
  /// A panel's text (the output channel) showing up once the panel has rendered.
  let panelRenders = eventBudget 0.02
  /// Quick Open listing a project file. Indexing is asynchronous and a cold window is slow.
  let quickOpenIndexes = eventBudget 0.02
  /// The time the quick-input's fuzzy matcher needs to settle on the typed text. It cannot be
  /// polled: any page evaluation there steals focus from the quick-input, so the Enter that
  /// follows lands on the editor and the command silently never runs.
  let matcherSettle = ms 800.
  /// A daemon started for a VS Code journey on a real project reaching a Ready session on a cold
  /// CI runner (restore, build, warmup).
  let vscodeSessionReady = eventBudget 0.08

  // A floor a test holds the product to.

  /// The least time `SageFsConfig.WorkerStartupTimeoutMs` may allow a worker to start in. A cold
  /// worker on a loaded machine needs this long, so a default below it would fail good starts.
  let workerStartupFloor = secs 30.
  // ---- half A ----
  // Waits, budgets and clock steps for the tests in the first half of the alphabet (A to
  // LiveTesting). A passing test never waits out a ceiling: reaching one means the test failed.
  let private minutes (n: float) = System.TimeSpan.FromMinutes n

  /// How far either side of a boundary (a lease window, the point a cohort went silent) a clock tick
  /// lands, to be clearly inside it or clearly past it.
  let clockMargin = minutes 1.
  /// How long after the lease window opens a landing settles in the retention scene: still inside
  /// the window of the departure tick that follows.
  let landingSettleAfterLease = secs 30.

  /// Turn a wait into the whole milliseconds an API that takes an int wants.
  let asMs (t: System.TimeSpan) : int = int t.TotalMilliseconds

  // Process waits.

  /// A short-lived helper process the test ran to completion (git, a CLI call), or a process it
  /// just killed, finishing and being gone. A cold runner takes seconds and a machine at a load
  /// average of 40 takes more, so this is the long event bound: the wait ends when the process
  /// does, and a passing run never reaches it.
  let childExit = eventBudget 0.01
  /// A helper or a killed process tree that takes real work to finish or tear down: a daemon with
  /// its workers, a hot reload app host, a git checkout.
  let childExitSlow = eventBudget 0.02
  /// A hard-killed daemon's workers and FSI hosts being gone. Nothing tells them: each notices on its own, the
  /// worker by its owner monitor's next poll (`monitorNotice`), then tears down (`childExitSlow`), and the FSI
  /// host follows when the worker's pipe closes. The wait ends when the last one is gone, so a passing run never
  /// reaches the ceiling.
  let orphanReap = monitorNotice + childExitSlow
  /// A daemon exiting because the process that owns it (`--owner-pid`) is gone: the daemon's own owner monitor
  /// notices on its next poll, then the daemon stops its workers and exits.
  let ownerDeathDaemonExit = monitorNotice + childExitSlow
  /// The idle limit a test puts in an ownership value it only passes through a pure function. Nothing waits on it.
  let ownershipIdleLimit = System.TimeSpan.FromMinutes 10.
  /// How long a test waits for a process it has frozen to exit. It is meant to EXPIRE (a frozen process cannot exit), so
  /// a long one only slows the test; a healthy FSI host sees its worker's pipe close at once.
  let survivorWindow = secs 5.
  /// A supervised daemon killed hard coming back under its supervisor. The watchdog does not act inside its grace
  /// period after a start, then checks on its interval, waits out the restart backoff, and the new daemon has to
  /// start and answer. The wait ends when the new daemon answers.
  let supervisedRestart =
    SageFs.Timeouts.watchdogGracePeriod
    + SageFs.Timeouts.watchdogInterval + SageFs.Timeouts.watchdogInterval
    + SageFs.Timeouts.restartMaxBackoff
    + daemonFirstOutput
  /// The whole test assembly started as a child process only to list its tests (`--list-tests`): it loads
  /// every test module before it can say anything, which is real work, not a helper's. About 11 s by hand at a
  /// load average of 38, and above the 20 s `childExit` in the 2026-10-18 local gate, where two cases errored with
  /// a cancelled wait while the box also ran four other shards. The wait ends when the child does.
  let childTestDiscovery = secs 120.
  /// MSBuild started to run one target of the ReadyToRun targets file: it loads the SDK, evaluates the
  /// project and runs the cache cleanup. A few seconds by hand, and it is a build, so it gets the same
  /// room as a child that lists the tests.
  let readyToRunCacheProbe = secs 120.
  /// Let the async readers on a process's output drain after it exited, so the log is complete.
  let readerFlush = secs 1.

  // Waits and holds inside a test's own scenario.

  /// The ceiling on a daemon's memory settling back to within tolerance of its baseline after the
  /// sessions that grew it are stopped.
  let rssSettleBudget = eventBudget 0.02
  /// How long a test effect holds itself in flight, so every effect of a burst is running at once
  /// and only the concurrency cap can limit them.
  let effectInFlightHold = ms 50.
  /// The delay inside a delayed-message effect: long enough that the dispatch arrives from a
  /// later continuation, not from inside the effect call.
  let delayedMsgDelay = ms 10.
  /// How long a fake test runner takes to report results after it started, so the run is
  /// observably in flight in between.
  let fakeRunReportDelay = ms 20.

/// Durations a test makes up as data, not waits: how long a fabricated test result or pipeline
/// stage says it took. Nothing sleeps for them. A case that asserts on a duration (a formatter,
/// a sum) names its own inputs in its file; these are for the values a case builds only because
/// the type needs a duration, where the number is never read back.
module FixtureDurations =
  // --- tests L to R ---

  /// The length of a test hold's life in a pure case about when the daemon's note of a hold lapses. Made up: the case measures a
  /// note against a window of this length and nothing waits for it.
  let heldTestWindow = System.TimeSpan.FromMinutes 2.0

  /// How long a check_project run is said to have waited in the report's timed-out line. Made up, and only printed back: the
  /// case asserts the line names this many seconds.
  let projectCheckTimedOutAfter = System.TimeSpan.FromSeconds 30.0

  /// What a rebuild-free reset of the FSI host cost on the small run_app fixture, measured 2026-11-07 (2.6 to 3.4 s): under the
  /// level's budget.
  let smallProjectReset = System.TimeSpan.FromSeconds 2.8

  /// What it cost on SageFs.Tests, the largest project here, measured the same day (25.1 to 39.1 s under load, 14.9 to 19.7 s at
  /// half the load): over the level's budget.
  let largeProjectReset = System.TimeSpan.FromSeconds 26.

  /// A result so fast that only the fact it finished matters.
  let fastResult = System.TimeSpan.FromMilliseconds 1.

  /// A short result, between `fastResult` and `usualResult`.
  let quickResult = System.TimeSpan.FromMilliseconds 3.

  /// The duration a made-up passing or failing result reports when no case cares.
  let usualResult = System.TimeSpan.FromMilliseconds 5.

  /// A result slower than `usualResult`, for cases that need two results to differ in time.
  let slowResult = System.TimeSpan.FromMilliseconds 10.

  // ---- half B ----

  /// A timing field a fabricated record carries without anything having been measured: the
  /// eval stats of a session that has not evaluated, a phase that was not timed. Never read back.
  let unmeasuredMs = 0L

  /// An opened namespace or module in a fabricated warmup context, with no time worth reporting.
  let instantOpenMs = 0.0

  /// The average, minimum and maximum eval time of a fabricated status that has to tell its three
  /// fields apart: all different and all non-zero, so a swapped or dropped field fails a
  /// round trip. They are not read as durations.
  let evalAvgMs = 150L
  let evalMinMs = 5L
  let evalMaxMs = 1000L

  /// How long a made-up cell eval took in a binding record. Never read back.
  let cellEvalMs = 1.5

  /// A treemap entry's duration, a plain float. The case checks it comes back as given.
  let treemapEntryMs = 42.5

  /// How long a made-up session ran before it was stopped, in a manifest case about how old a
  /// stopped entry is. Only the age of the stop matters, not this.
  let sessionRanFor = System.TimeSpan.FromHours 1.

  /// The eval durations the stats cases record. Totals, minimums, maximums and averages are
  /// derived from these, so each case states what it expects in terms of the inputs. The slow
  /// one is twice the fast one, and the slowest three times: the average of the fast and the
  /// slowest is the slow.
  let evalFast = System.TimeSpan.FromMilliseconds 100.
  let evalSlow = System.TimeSpan.FromMilliseconds 200.
  let evalSlowest = System.TimeSpan.FromMilliseconds 300.

  /// One eval in a timeline that is far longer than the rest, so a case can check the sparkline
  /// scales to the window it shows and not to this outlier.
  let outlierEvalMs = 10_000L

  /// The durations of three stored test results, all different so a round trip that mixes the
  /// entries up fails. The last is a timed-out result, which reports about the time it ran.
  let storedPassMs = 12u
  let storedFailMs = 34u
  let storedTimeoutMs = 5000u

  /// How long the end-to-end dispatch case says its passing result took. Never read back.
  let dispatchedResult = usualResult

  /// How long a short pipeline stage (the tree-sitter parse) took in a made-up timing record.
  let shortStage = System.TimeSpan.FromMilliseconds 10.

  /// How long a stage clearly longer than `shortStage` took, for a case that needs the two apart.
  let longerStage = System.TimeSpan.FromMilliseconds 200.

  /// The duration of a result that a round-trip case checks comes back unchanged, or that a formatting case
  /// feeds in and then looks for in the output. It is neither zero nor one of the shared values above, so a
  /// value lost on the way reads back different.
  let roundTripDuration = System.TimeSpan.FromMilliseconds 42.

  /// An eval timeline entry a case feeds the timeline. Every entry starts at zero, so only the
  /// duration (and the order the entries are recorded in) differ between the entries of a case.
  let timelineEntry (cellId: int) (durationMs: int64) (status: SageFs.Features.EvalTimeline.EvalStatus)
    : SageFs.Features.EvalTimeline.TimelineEntry =
    { CellId = cellId; StartMs = unmeasuredMs; DurationMs = durationMs; Status = status; Cost = SageFs.EvalCost.unmeasured }

  /// An eval timeline entry that starts `startMs` after the first, for a case that reads the
  /// start offsets back.
  let timelineEntryStartingAt (startMs: int64) (cellId: int) (durationMs: int64) (status: SageFs.Features.EvalTimeline.EvalStatus)
    : SageFs.Features.EvalTimeline.TimelineEntry =
    { CellId = cellId; StartMs = startMs; DurationMs = durationMs; Status = status; Cost = SageFs.EvalCost.unmeasured }

  /// A warmup phase breakdown a case spells out phase by phase.
  let warmupPhaseTiming (scanSourceFilesMs: int64) (scanAssembliesMs: int64) (openNamespacesMs: int64) (totalMs: int64)
    : SageFs.WarmUp.WarmupPhaseTiming =
    { ScanSourceFilesMs = scanSourceFilesMs
      ScanAssembliesMs = scanAssembliesMs
      OpenNamespacesMs = openNamespacesMs
      TotalMs = totalMs }

  /// A warmup phase breakdown where only the total matters to the case: no single phase was timed.
  let warmupTotalOnly (totalMs: int64) : SageFs.WarmUp.WarmupPhaseTiming =
    warmupPhaseTiming unmeasuredMs unmeasuredMs unmeasuredMs totalMs

  /// The total a warmup-boundary case says warmup took, which the case then checks was not
  /// inflated by work that came after it.
  let warmupBoundaryMs = 120L

  /// A start time, in ticks, a case gives an owner process. The fence cases add skews to it, so
  /// the value only has to be far from zero and from overflow.
  let ownerStartTicks = 1_000_000_000L

  // ---- half A ----
  // Made-up durations for the tests in the first half of the alphabet (A to LiveTesting). The
  // helpers build each value from a number once, here.
  let private ms (n: float) = System.TimeSpan.FromMilliseconds n
  let private secs (n: float) = System.TimeSpan.FromSeconds n
  let private mins (n: float) = System.TimeSpan.FromMinutes n
  let private hours (n: float) = System.TimeSpan.FromHours n
  let private days (n: float) = System.TimeSpan.FromDays n

  // Elapsed times and timestamps that say "nothing ran" or "nobody set this".

  /// The elapsed time of work that did not run, as the float a view model carries.
  let notRunMs : float = SageFs.Timeouts.notRun.TotalMilliseconds
  /// The elapsed time of work that did not run, as the whole milliseconds a protocol record carries.
  let notRunMsInt64 : int64 = int64 SageFs.Timeouts.notRun.TotalMilliseconds
  /// Where an entry sits on an eval timeline: at its origin. No case reads the offset back.
  let timelineOrigin : int64 = notRunMsInt64
  /// A created-at that nobody wrote, the same value the persisted types start from.
  let unwrittenAtMs : int64 = System.DateTimeOffset.UnixEpoch.ToUnixTimeMilliseconds()
  /// A created-at the golden file case pins (2024-03-02 UTC), so the bytes it writes never change.
  let goldenCreatedAtMs : int64 = 1709337600000L

  // Durations a stored test result carries through a write and a read. Only that they come
  // back unchanged matters.

  /// A stored result's duration in a case that never reads it back.
  let savedMsTiny : uint32 = 1u
  /// A stored result's duration in a case that round-trips it.
  let savedResultMs : uint32 = 100u
  /// A second stored result's duration, different from `savedResultMs` so two entries tell apart.
  let savedResultMsOther : uint32 = 200u
  /// Four durations that differ, for a file holding four entries that must not be mixed up.
  let savedMsDistinct : uint32 array = [| 1u; 2u; 3u; 4u |]
  /// The span a stalled or timed-out result carries through a write and read. The format must keep
  /// any span; this one is only chosen to be non-zero and to survive being compared whole.
  let stalledSpan = secs 30.

  // Eval durations a case feeds to a statistic and then reads the answer of.

  /// One of two durations whose mean is `meanOfLowAndHigh`.
  let meanLow = ms 2.
  /// The other of the two, above `meanLow`.
  let meanHigh = ms 4.
  /// Exactly halfway between `meanLow` and `meanHigh`: what averaging the two must give.
  let meanOfLowAndHigh = ms 3.
  /// A binding's eval duration in a case that never reads it back.
  let bindingEvalMs : float = 1.0
  /// An eval duration with a fractional part, so a round trip shows it is kept whole.
  let fractionalElapsed = ms 12.5
  let fractionalElapsedMs : float = fractionalElapsed.TotalMilliseconds
  /// The total a traced eval reports in the event case list. Never read back.
  let tracedTotalMs : float = 5.0
  /// The duration of an eval history entry nobody reads.
  let evalEntryMs : int64 = 1L
  /// How long a failed open attempt says it took. Never read back.
  let failedOpenMs : float = 1.0
  /// How long the second pending rebuild's tree-sitter stage took. Not the first rebuild's value,
  /// so a mix-up between the two would show. Never read back.
  let secondRebuildTreeSitterStage = ms 7.
  /// How long the second pending rebuild's FCS stage took. Never read back.
  let secondRebuildFcsStage = ms 12.
  /// The durations of the five sample tests in the test filter bar cases. They differ so the
  /// size order of the entries shows.
  let treemapMs : float array = [| 100.0; 200.0; 50.0; 10.0; 5.0 |]

  // How long a signal stayed off baseline.

  /// A signal off baseline for a short while: not a long-held verdict.
  let sustainedBriefly = mins 1.
  /// A signal off baseline long enough to count as held.
  let sustainedLong = mins 2.

  // Uptimes and ages.

  /// A daemon uptime no assertion depends on: a daemon that is not brand new.
  let uptimeUnread = mins 10.
  /// How far a case moves the clock between two renders of an idle dashboard: past a minute, so a
  /// label that counts whole minutes would change if the page still rendered the clock.
  let idleClockStep = mins 2.
  /// An uptime the formatter prints in minutes only.
  let uptimeMinutesLabel = mins 45.
  /// An uptime the formatter prints as hours and minutes.
  let uptimeHoursLabel = hours 2.5
  /// An uptime the formatter prints as days and hours.
  let uptimeDaysLabel = days 1.5
  /// A time since the last pass short enough to read "just now".
  let sinceUnderAMinute = secs 30.
  /// A time since the last pass the narrative prints in hours.
  let sinceHours = hours 2.
  /// A time since the last pass the narrative panel renders as "7 minutes ago".
  let sinceMinutesRendered = mins 7.
  /// How long ago another checkout touched a file: recent enough to be worth an advisory.
  let otherCheckoutTouchedAgo = mins 2.
  /// A later tool call in the same session, so two calls have different times.
  let laterToolCall = secs 10.

  // Ttls the daemon ownership cases choose against.

  /// A ttl long enough that a second of idle time is nowhere near it. Also a ttl that only has to
  /// be present, whatever its length.
  let ttlLong = mins 30.
  /// A daemon that has been idle for a very long time.
  let idleVeryLong = days 1.
  /// A ttl the caller gave explicitly.
  let ttlExplicit = mins 5.
  /// A ttl of an hour: the exact value in the reported bug, far above the activity window cap.
  let ttlHuge = mins 60.
  /// A ttl under the activity window cap, which must never be inflated past itself.
  let ttlUnderCap = secs 30.
  /// A ttl a case puts the idle time exactly on.
  let ttlBoundary = secs 5.
  /// Ttls from a second to a day, to show the activity window never exceeds the ttl it serves.
  let ttlsAcrossTheRange = [ secs 1.; mins 1.; mins 2.; mins 5.; hours 1.; hours 24. ]
  /// What `--ttl 500ms` parses to.
  let parsedMillis = ms 500.
  /// What `--ttl 30m` parses to.
  let parsedMinutes = mins 30.
  /// What `--ttl 1h` parses to.
  let parsedHour = hours 1.
  /// What `2h` parses to.
  let parsedHours = hours 2.
  /// What a bare `90` parses to: seconds.
  let parsedBare = secs 90.

  // Scenario inputs.

  /// How far inside a boundary a lease case puts a caller who is still asking (inside the window a queued ask
  /// stays in line for): any positive margin does, this one is far above the clock's resolution.
  let insideTheBoundary = System.TimeSpan.FromSeconds 30.

  /// A pass of virtual time (in seconds) longer than any lease lives, so every abandoned lease is
  /// past its ttl. Chosen against `Timeouts.leaseTtlRunApp`, the longest.
  let passPastEveryLease : int = int (SageFs.Timeouts.leaseTtlRunApp.TotalSeconds * 1.5)
  /// A pass of virtual time (in seconds) long enough that a queued ask which was never repeated has missed its
  /// retry window by more than the grace the pool allows, and still shorter than `Timeouts.leaseAskStaleAfter`,
  /// so the ask has been given up on without having been dropped from the line.
  let passPastAGoneWaiter : int = int (SageFs.ExpensiveWorkLease.askGrace.TotalSeconds * 2.0)
  /// The timeout seconds a held config carries through a migration. Only `Retries` is read back.
  let heldConfigTimeoutSeconds : int = 30
  /// How far a browser's clock is set from the real time (ten minutes, either way) in the journeys
  /// that prove the disconnect banner does not trust the client clock.
  let clockSkewMs : int64 = 600_000L
  /// How far a browser page's clock jumps when the page was suspended or throttled (a laptop lid, a
  /// background tab): a minute, which is far past any staleness budget, so any check that reads the
  /// gap as an outage would claim one.
  let suspendedPageMs : int64 = 60_000L

/// Values a case pins because the number IS the expectation: the case is about a bound, a
/// default or a window, and says so in its name. A case that merely needs a duration to build a
/// value takes it from `FixtureDurations`, and a case that waits takes it from `TestTimeouts`.
module PinnedDurations =
  let private ms (n: float) = System.TimeSpan.FromMilliseconds n
  let private secs (n: float) = System.TimeSpan.FromSeconds n
  let private mins (n: float) = System.TimeSpan.FromMinutes n
  let private hours (n: float) = System.TimeSpan.FromHours n

  // The bounds `ValidTimeout.create` accepts and refuses, on both sides of each edge.

  /// Under the one-second floor: refused.
  let belowTimeoutFloor = ms 500.
  /// Exactly the one-second floor: accepted.
  let timeoutFloor = secs 1.
  /// Below zero: refused.
  let negativeTimeout = secs (-1.)
  /// Exactly the ten-minute ceiling: accepted.
  let timeoutCeiling = mins 10.
  /// Past the ten-minute ceiling: refused.
  let aboveTimeoutCeiling = mins 11.
  /// A per-test timeout under the floor, which `setPerTestTimeout` must refuse.
  let perTestTimeoutBelowFloor = ms 100.

  // Values `Timeouts` is documented to hold, pinned so that changing one is a decision.

  /// `Timeouts.healthCheck`.
  let healthCheck = secs 2.
  /// `Timeouts.processNormalExit`.
  let processNormalExit = secs 3.
  /// `Timeouts.sseKeepAlive`.
  let sseKeepAlive = hours 24.
  /// `Timeouts.workerHttpRequest`, and the cap `ValidTimeout` allows.
  let workerHttpRequest = mins 10.

  // Scenario clocks fed to the deterministic simulations, in virtual seconds.

  /// The save interval the two hand-picked periodic-save reproductions run under. Their t=5,
  /// t=10, t=12 narrative is written against it. The product's own cadence is
  /// `Timeouts.manifestSaveInterval`.
  let reproSaveIntervalSeconds = 5.0

  /// The base delay the backoff range cases are written against: their ranges (50 to 150, 100 to
  /// 300, 150 to 450) are fractions and multiples of it. It is the case's own, not the product's.
  let retryBaseMs = 100<SageFs.Measures.ms>
  /// A base delay so small that the jitter range rounds to nothing, so the delay is exactly it.
  let retryBaseNoJitterMs = 1<SageFs.Measures.ms>

  /// The open time of the namespace in the surface JSON snapshot. The snapshot text spells it
  /// as `"durationMs":1.5`, so the value is part of what the case pins.
  let surfaceWireOpenedMs = 1.5

/// The stage timings the live-testing cycle-timing cases feed in. Nothing waits for these. The
/// cases that format a timing state the text they must produce ("TS:0.8ms | FCS:142ms |
/// Run:87ms (12)"), so the value is part of what the case pins, and each name carries it:
/// `treeSitter0p8ms` is the tree-sitter stage at 0.8 ms, `fcs142ms` the FCS stage at 142 ms,
/// `run87ms` the execution stage at 87 ms. A stage name is shared by every case that uses that
/// stage at that value.
module StageTimings =
  let private ms (n: float) = System.TimeSpan.FromMilliseconds n

  let treeSitter0p5ms = ms 0.5
  let treeSitter0p8ms = ms 0.8
  let treeSitter1ms = ms 1.0
  let treeSitter1p2ms = ms 1.2
  let treeSitter1p5ms = ms 1.5

  let fcs50ms = ms 50.0
  let fcs85ms = ms 85.0
  let fcs100ms = ms 100.0
  let fcs142ms = ms 142.0

  let run30ms = ms 30.0
  let run42ms = ms 42.0
  let run50ms = ms 50.0
  let run87ms = ms 87.0

/// Where a case puts the clock when it drives the live-testing debounce by hand. Every offset is
/// from the case's own `t0`, and each is written against the product's two debounce windows, so
/// a case that says "just past the tree-sitter window" still means that if the window moves.
module DebounceClock =
  let private ms (n: float) = System.TimeSpan.FromMilliseconds n

  /// How long after a keystroke the tree-sitter parse is due.
  let treeSitterDelay = SageFs.Timeouts.liveTestTreeSitterDebounce
  /// How long after a keystroke the FCS type check is due.
  let fcsDelay = SageFs.Timeouts.liveTestFcsDebounce
  /// `treeSitterDelay` as the debounce channel's own unit.
  let treeSitterDelayMs = SageFs.Features.LiveTesting.TestCycleDebounce.treeSitterDelayMs
  /// `fcsDelay` as the debounce channel's own unit.
  let fcsDelayMs = int fcsDelay.TotalMilliseconds * 1<SageFs.Measures.ms>

  /// The smallest step past a window: due, with nothing to spare.
  let private pastBy = ms 1.
  /// The first moment the tree-sitter parse is due.
  let pastTreeSitter = treeSitterDelay + pastBy
  /// The first moment the FCS type check is due.
  let pastFcs = fcsDelay + pastBy

  /// Part way through the tree-sitter window, when nothing is due yet. Also where a second edit
  /// lands when a case switches files part way through the first edit's window.
  let partWayThroughTreeSitter = ms 30.

  /// The gap between keystrokes in a burst. It is shorter than the tree-sitter window, so every
  /// keystroke restarts it.
  let keyGap = ms 20.
  /// When keystroke number `n` of a burst lands (the first, number 0, lands at t0).
  let keyAt (n: int) = keyGap * float n

  /// Part way through the FCS window of the second edit in the restarted-window case: past the
  /// window the first edit started, short of the one the second edit restarted.
  let insideRestartedFcs = ms 352.
  /// Where the second edit lands in the restarted-window case, after the first window's
  /// tree-sitter parse has already fired.
  let restartingEditAt = ms 100.
  /// A tick long after both windows have fired and the cycle has gone idle.
  let wellAfterBothWindows = ms 500.

/// Numbers that are not durations at all but that the timeout ratchet reads as milliseconds: byte
/// sizes, counts, seed bounds and clock readings. Each is named for what it stands for.
module TestMagnitudes =
  /// One decimal gigabyte, the unit a fabricated machine's memory is written in.
  let gigabyte = 1_000_000_000L
  /// One decimal megabyte.
  let megabyte = 1_000_000L
  /// The upper bound of the seeds a simulation property draws.
  let seedBound = 1_000_000
  /// The least number of worker threads the test host's pool starts at the moment it needs them. The pool normally adds
  /// one about every half second once its threads are busy; the suite's CPU-bound simulation cases and its blocking
  /// cases hold every thread at times, and a queued item then waited more than a second (measured with the pool
  /// sampler, 1.36 s at most in one run). With this floor a thread is made at once, up to this many.
  let poolMinWorkerThreads = 256
  /// The loop length the perf budget clock's case spins for, long enough for a thread CPU clock to read a positive time.
  let clockSpinIterations = 2_000_000
  /// How many times the pool sampler captures the process's stacks when it sees a stall.
  let poolStackCaptures = 3
  /// The count of probes a coverage bitmap case packs.
  let packedProbeCount = 10_000
  /// The panel width the dashboard's test status grid is laid out inside.
  let treemapPanelWidthPx = 320.0
  /// The panel height the old duration treemap was fixed at.
  let treemapPanelHeightPx = 180.0
  /// The cell size the status grid never shrinks below, so no test renders as an
  /// unreadable sub-pixel speck however many tests the session has.
  let treemapMinCellPx = 3.0
  /// The cell size the status grid never grows beyond, so a small run is not one
  /// enormous block that swamps the panel.
  let treemapMaxCellPx = 12.0
  /// The minimum width the old treemap wanted before it would draw a test's name.
  let treemapMinLabelWidthPx = 28.0
  /// The minimum height the old treemap wanted before it would draw a test's name.
  let treemapMinLabelHeightPx = 14.0
  /// The real total duration a 14,360-test session reported across its timed tests.
  let treemapPanelTotalMs = 238.0
  /// How many of those tests carried that duration.
  let treemapPanelPassedCount = 76
  /// How many reads a tracker case has been asked to see before it calls a loop hot.
  let readCountNeverReached = 1_000_000
  /// A pending backlog so deep that no honest bound lets it through.
  let absurdBacklog = 1_000_000
  /// The most entries a directory walk may visit in a case that is about depth, not entries.
  let walkEntriesNotReached = 50_000
  /// How many times the tokenizer runs in the throughput case.
  let tokenizeRuns = 50_000
  /// A log entry far larger than the log's cap.
  let entryLargerThanCap = 10_000
  /// How many fixture hosts one test process runs at once (`HostSlots`): each is a real host, an FSI session and an app,
  /// about a core and a half while it starts, so this is bounded by what a machine runs beside the other tiers, not by
  /// what is quick. Three is what the parity rows always ran.
  let concurrentHosts = 3
  /// The longest run capture the test runner keeps, in characters.
  let runCaptureCap = 200_000
  /// A byte budget for the aggressive tweak-log retention policy.
  let tweakLogByteBudget = 100_000L
  /// The stride between the made-up tick values a generator draws. `Int32.MaxValue` strides
  /// stay below `DateTime.MaxValue`, so every drawn value is a legal date.
  let tickStride = 1_000_000_000L
  /// Milliseconds in one second, to write an expected gap in milliseconds from the seconds the
  /// case fed in.
  let msPerSecond = 1000
  /// The span, in whole seconds, the manifest property draws a made-up creation time from.
  let manifestSecondsLow = 1_000_000
  let manifestSecondsHigh = 2_000_000
  /// Milliseconds in one minute, to turn a drawn count of minutes into an age.
  let msPerMinute = 60_000L
  /// A creation time, in unix milliseconds, a roundtrip case gives a manifest. Any real-looking
  /// reading works; it only has to come back unchanged.
  let manifestCreatedAtMs = 1709500000000L
  /// A manifest creation time at the unix epoch, for a case that is not about the time.
  let epochMs = 0L
  /// The first moment after the epoch: a manifest whose creation time is set but plainly made up.
  let oneMsAfterEpoch = 1L
  /// A made-up manifest creation time a case only needs to see come back unchanged.
  let fixedCreatedAtMs = 1234567890L

/// Eval statistics and warmup timing records a case builds only because the type needs them.
module FixtureStats =
  /// A session that has run no evals.
  let noEvals : SageFs.Server.DashboardTypes.EvalStatsView =
    { Count = 0
      AvgMs = FixtureDurations.notRunMs
      MinMs = FixtureDurations.notRunMs
      MaxMs = FixtureDurations.notRunMs
      Sparkline = ""
      P50Ms = None
      P95Ms = None }
  /// Three evals that each took the same short time.
  let threeQuickEvals : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 3; AvgMs = 1.0; MinMs = 1.0; MaxMs = 1.0 }
  /// Seven evals with a mean between the quickest and the slowest.
  let sevenEvals : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 7; AvgMs = 42.0; MinMs = 1.0; MaxMs = 100.0 }
  /// The evals the stats snapshot renders.
  let snapshotEvals : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 42; AvgMs = 123.4; MinMs = 5.0; MaxMs = 1045.0 }
  /// Five evals with a wide spread between the fastest and the slowest.
  let wideSpread : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 5; AvgMs = 100.0; MinMs = 50.0; MaxMs = 200.0 }
  /// Three evals close together.
  let tightSpread : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 3; AvgMs = 100.0; MinMs = 80.0; MaxMs = 120.0 }
  /// Three evals close together with one slower tail.
  let tightSlowTail : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 3; AvgMs = 100.0; MinMs = 80.0; MaxMs = 150.0 }
  /// Many quick evals.
  let manyQuickEvals : SageFs.Server.DashboardTypes.EvalStatsView =
    { noEvals with Count = 42; AvgMs = 50.0; MinMs = 10.0; MaxMs = 100.0 }
  /// A warmup that ran no phase.
  let phaseTimingNotRun : SageFs.WarmUp.WarmupPhaseTiming =
    { ScanSourceFilesMs = FixtureDurations.notRunMsInt64
      ScanAssembliesMs = FixtureDurations.notRunMsInt64
      OpenNamespacesMs = FixtureDurations.notRunMsInt64
      TotalMs = FixtureDurations.notRunMsInt64 }
  /// A warmup whose phases report nothing but a short total.
  let phaseTimingBriefTotal : SageFs.WarmUp.WarmupPhaseTiming =
    { phaseTimingNotRun with TotalMs = 5L }

/// The session in view that a rendering case puts in a snapshot because the type needs one, when the case is not about
/// the session's state.
module FixtureViews =
  /// A session that is ready and running.
  let running : SageFs.Server.DashboardTypes.SessionInView =
    SageFs.Server.DashboardTypes.SessionInView.InPlay(SageFs.SessionState.Ready, SageFs.SessionDisplayStatus.Running, SageFs.Readiness.ReadyCurrent)
  /// No session in play.
  let none : SageFs.Server.DashboardTypes.SessionInView =
    SageFs.Server.DashboardTypes.SessionInView.NoSessionInPlay

/// Waits a browser journey gives the page, in the whole milliseconds Playwright and the journey
/// helpers take. Each wait ends the moment the page shows what it waits for, so a long one costs a
/// passing run nothing and only a failing one pays it.
module BrowserWaits =
  let private ms (t: System.TimeSpan) = TestTimeouts.asMs t

  /// A page state that is already true, or settles within a few frames: an element that must be
  /// absent, a scroll reaching the bottom, a connection flag that is already set.
  let pageProbe = ms TestTimeouts.patienceBrief
  /// Text or an element that the first server render, or the next SSE push, puts on the page.
  let pageRenders = ms TestTimeouts.patienceInProcess
  /// A panel or session card changing after the daemon handled a click, or the SSE stream
  /// attaching after a navigation.
  let panelUpdates = ms TestTimeouts.sseListen
  /// Something the daemon has to do work for: an eval's output reaching the output panel, a
  /// session reaching Ready, a panel appearing after a workflow switch.
  let daemonWork = ms TestTimeouts.requestPatience
  /// The first live testing results (a build and a run) reaching the panel once it is enabled.
  let liveTestsReport = ms TestTimeouts.readyBudget
  /// Live testing results after an edit: a rebuild and a rerun.
  let liveTestsRerun = ms TestTimeouts.loadedSessionsReady
  /// A hot reload session coming up, with its first build.
  let hotReloadBuild = ms TestTimeouts.workerSessionReady
  /// The running app answering a request, once its host is up.
  let appAnswers = ms TestTimeouts.sseListen
  /// The app host coming up and serving its first request after the workflow starts.
  let appStarts = ms TestTimeouts.readyBudget
  /// An edit reaching the running app after a hot reload.
  let hotReloadApplies = ms TestTimeouts.saveVerdict
  /// How long the journey waits for the app to serve before it saves the file again, in case the
  /// watcher missed the first save.
  let resaveAfter = ms TestTimeouts.sseListen
  /// A generous margin over the stale budget, so a loaded runner's scheduler jitter never
  /// false-fails the "became stale" assertion.
  let staleDetected = ms TestTimeouts.sseListen
  /// The banner clearing again after the daemon restarts.
  let reconnected = ms TestTimeouts.patience

// ---- rebuild wait ----

/// Durations the rebuild readiness wait tests choose on purpose.
module RebuildWaitTimeouts =
  /// A deadline the test means to hit. Short, so the one test that waits it out stays quick.
  let deadlineToHit = System.TimeSpan.FromMilliseconds 150.

  /// A deadline the test must not hit. A passing test never waits this out, and reaching it
  /// would mean the wait under test never finished.
  let deadlineNotHit = System.TimeSpan.FromSeconds 60.

  /// How long a test lets the wait sit parked before it checks that nothing polled. The
  /// removed poll ran every 50 ms for the first second, so this window would have held
  /// several polls. Nothing can be awaited here, so it is a fixed settle.
  let quietWindow = System.TimeSpan.FromMilliseconds 300.

  /// How long a test lets a cancelled or superseded rebuild have to wrongly report. It has
  /// no signal to wait for, because the right outcome is that nothing happens.
  let nothingReportedWindow = System.TimeSpan.FromMilliseconds 200.

// ---- workspace hygiene ----

/// Ages the workspace hygiene tests choose on purpose. Each is a position on the retention ladder (what a cache
/// keeps, and what a worktree is), not a wait: nothing sleeps for them, the tests say how old a thing is.
module HygieneAges =
  /// Last touched a week ago: old enough to look abandoned, newer than any cache retention the tests use.
  let aWeek = System.TimeSpan.FromDays 7.

  /// A retention longer than `aWeek`, so a thing last touched a week ago is still inside it.
  let longerThanAWeek = System.TimeSpan.FromDays 30.

  /// A retention shorter than `aWeek`, so a thing last touched a week ago is past it.
  let shorterThanAWeek = System.TimeSpan.FromDays 3.

  /// The gate's own retention (14 days), for a test of a gate checkout whose owner is gone.
  let gateRetention = System.TimeSpan.FromDays 14.

  /// A retention of one day, for a temp run.
  let oneDay = System.TimeSpan.FromDays 1.

  /// Used an hour ago: a finished agent that may still be resumed, inside any grace the tests use.
  let anHour = System.TimeSpan.FromHours 1.

  /// Used two days ago: past a one day grace.
  let twoDays = System.TimeSpan.FromDays 2.

  /// A number of days, for a test that names how long a worktree has been idle in its own words.
  let days (n: float) = System.TimeSpan.FromDays n

  /// A number of minutes, for a test that lays sweeps out on a timeline.
  let minutes (n: float) = System.TimeSpan.FromMinutes n

  /// Far past every retention in the product.
  let ancient = System.TimeSpan.FromDays 90.

  /// How far ahead of the real clock a scan believes it is, so a thing made just now counts as past its retention.
  let clockSkewPastRetention = System.TimeSpan.FromDays 30.

  /// Written to a quarter of an hour ago: a run that just crashed, inside every retention.
  let justNow = System.TimeSpan.FromMinutes 15.

// ---- machine tier and start escalation ----

/// Durations the machine tier and start escalation tests choose on purpose. They are the tests' own
/// numbers: the production ones depend on the tier the test process happens to run on.
module StartEscalationTimeouts =
  let private secs (n: float) = System.TimeSpan.FromSeconds n
  let private mins (n: float) = System.TimeSpan.FromMinutes n

  /// How long a first attempt may be silent in the cases below. It matches what a `Fast` machine is
  /// given, so the cases read like the field report.
  let silenceAllowance = secs 30.

  /// The longest a whole attempt may take in the cases below.
  let absoluteBound = mins 10.

  /// A healthy start that needs more than `silenceAllowance`: what the Phenom II X4 needed for a cold
  /// FSI host build (about 40 s, measured on 2026-10-01).
  let slowHealthyStart = secs 40.

  /// The shortest start the teeth property uses: 1.3 times the 30 s a first attempt is allowed, so it always needs a
  /// second attempt.
  let slowStartFloor = secs 39.

  /// A start that outlasts the first two attempts' allowances (30 s and 60 s) but not the third's.
  let verySlowStart = secs 100.

  /// A start on a quiet, fast machine.
  let quickStart = secs 5.

  /// How long a start has taken on this machine, as a history that has seen many.
  let learnedStart = secs 90.

  /// How much the learned starts vary.
  let learnedDeviation = secs 10.

  /// A made-up elapsed time for an estimate's first observation.
  let firstObservation = secs 12.

  /// A made-up later observation, longer than `firstObservation`.
  let laterObservation = secs 20.

  /// How long a real child process may stay silent in the tests that run the real `awaitWorkerPort`.
  /// Short on purpose: for those tests the allowance has to EXPIRE, so a long one only slows them.
  let shortSilence = System.TimeSpan.FromMilliseconds 400.

  /// The absolute bound given to those tests: far past the silence allowance, never reached.
  let shortAbsolute = System.TimeSpan.FromSeconds 30.

/// The nudge door's tests. The wait is made to EXPIRE in the test that uses it, so a long one only slows it.
module NudgeTimeouts =
  /// A file-lock wait short enough that the test of a refused wait (`FileBusy`) ends quickly.
  let nudgeShortLockWait = System.TimeSpan.FromMilliseconds 150.

/// The session reaper's tests. The bound is a made-up one, so a test never depends on a person's
/// `SAGEFS_ABANDONED_SESSION_HOURS`, and the anchor is a fixed instant so every time decision is a pure function of it.
module ReaperTimeouts =
  /// The bound the reaper tests give the reaper: both the owner's absence and the session's idleness have to reach it.
  let bound = System.TimeSpan.FromHours 12.

  /// The instant every reaper test calls "now". Fixed, so a failing seed replays.
  let now = System.DateTime(2026, 10, 17, 12, 0, 0, System.DateTimeKind.Utc)
