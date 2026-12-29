---
tier: 4
concepts: one-message, effect-edge, bounded-summary, source-bound, cycle-by-session, primary-owner
covers: SageFs/SageFsApp.fs, SageFs/SageFsEffectHandler.fs, SageFs.Tests/SessionIsolationTests.fs, SageFs.Tests/PendingRunSummaryTests.fs
already: You know SageFs runs one daemon with a worker per session and a separate FSI host.
learns: This page reads SageFsApp's update and effect handler, so you can say what enters as one message, where effects cross their edge, and which bounds keep a live run small.
tools: proof, grill, quiz-why
---

# one message changes state, and effects cross one edge

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="one message changes state, and effects cross one edge" data-config="%5B%7B%22title%22%3A%22One%20message%22%2C%22detail%22%3A%22SageFs%20runs%20editors%2C%20file%20watchers%2C%20test%20cycles%20and%20workers%20in%20one%20daemon.%22%7D%2C%7B%22title%22%3A%22Effect%20edge%22%2C%22detail%22%3A%22Effects%20stay%20as%20data%20until%20the%20impure%20edge%20interprets%20them.%22%7D%2C%7B%22title%22%3A%22Bounded%20summary%22%2C%22detail%22%3A%22Live-testing%20state%20belongs%20to%20a%20session.%22%7D%2C%7B%22title%22%3A%22Source%20bound%22%2C%22detail%22%3A%22A%20source-bound%20note%20records%20the%20text%20a%20session%20actually%20took.%22%7D%2C%7B%22title%22%3A%22Cycle%20by%20session%22%2C%22detail%22%3A%22SageFs%20runs%20editors%2C%20file%20watchers%2C%20test%20cycles%20and%20workers%20in%20one%20daemon.%22%7D%2C%7B%22title%22%3A%22Primary%20owner%22%2C%22detail%22%3A%22Streamed%20results%20need%20two%20bounds.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

SageFs runs editors, file watchers, test cycles and workers in one daemon.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="One SageFsMsg envelope enters a pure SageFsUpdate press that emits new state and an Effect parcel. The parcel reaches an EffectDeps plate with worker, session and watcher slots, and the answer loops back as a message. Below, a cycle rack keys state to the session that owns discovery, a sack bounds counts and reasons, and a tag hashes the exact buffer bytes.">
  <figcaption>One message in, effects out at one edge, and state kept per session inside bounds.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

Every daemon-model state change enters as a `SageFsMsg`, and `SageFsUpdate` routes that value through the model. Browser signals such as `viewingSessionId`, output pinning and the coverage drill change without that message, because the web dashboard is not the Elm view. User actions and system events share the same path, so a test can replay an ordering without a worker or a socket (`SageFs/SageFsApp.fs:155#unified`, `SageFs/SageFsApp.fs:512#routes`).

Effects stay as data until the impure edge interprets them. `EffectDeps` carries the worker, session and watcher calls that `update` must not perform. The handler runs an effect against those injected dependencies and turns each worker answer back into a message (`SageFs/SageFsEffectHandler.fs:95#seam`). That seam lets a test replace a worker with a plain function.

Live-testing state belongs to a session. A write to a named background session creates its own cycle when the map has no entry. A read falls back to an empty cycle, never borrowing Primary (`SageFs/SageFsApp.fs:345#WRITE-path`). The active pointer can move while Primary carries another session's discovery, so ownership reads the discovery map (`SageFs/SageFsApp.fs:374#cycleOwnedBySession`). Primary also refuses a second owner while it still carries discovery, run phases or a rebuild (`SageFs/SageFsApp.fs:317#SessionDiscovery.IsEmpty`).

Streamed results need two bounds. `PendingRunSummary` keeps counts and capped reasons because only the final summary line consumes them. The old retained array grew without bound when completion never arrived (`SageFs/SageFsApp.fs:68#GB`, `SageFs/SageFsApp.fs:87#retained`). The queue holds at most 400 raw results before draining and never merges batches across sessions or a run start (`SageFs/SageFsApp.fs:404#400`).

A source-bound note records the text a session actually took. The blob id hashes those bytes, so an unsaved editor buffer and the file on disk can tell different truths (`SageFs/SageFsEffectHandler.fs:54#computed`, `SageFs/SageFsEffectHandler.fs:62#chars`). Every source-binding path announces the same fact through `SourceBound`.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22One%20message%22%2C%22detail%22%3A%22A%20view%20writing%20model%20fields%20splits%20ordering%20across%20two%20places.%22%7D%2C%7B%22title%22%3A%22Effect%20edge%22%2C%22detail%22%3A%22A%20worker%20callback%20mutating%20the%20model%20runs%20beside%20the%20update%20loop%2C%20and%20its%20write%20can%20interleave%20with%20a%20user%20action.%22%7D%2C%7B%22title%22%3A%22Cycle%20by%20session%22%2C%22detail%22%3A%22A%20read%20through%20the%20active%20pointer%20can%20attribute%20tests%20to%20the%20wrong%20session%20after%20a%20stop%20moves%20it.%22%7D%2C%7B%22title%22%3A%22Bounded%20summary%22%2C%22detail%22%3A%22Retaining%20every%20result%20ties%20memory%20to%20run%20length%3B%20a%20missing%20completion%20leaves%20no%20drain.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A view writing model fields splits ordering across two places.

<details class="breaks-more">
<summary>more failure modes</summary>

Two messages can land in a different order on another run, and replay diverges.

A worker callback mutating the model runs beside the update loop, and its write can interleave with a user action. Effects and reply messages keep that work outside the pure step.

A read through the active pointer can attribute tests to the wrong session after a stop moves it. `cycleOwnedBySession` follows discovery ownership, so a landing verdict survives the pointer change.

Retaining every result ties memory to run length; a missing completion leaves no drain. Keep counts, cap reasons, bound the raw queue.

Hashing the file records text the session never evaluated. Hash the exact buffer text that crossed the worker boundary.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

<figure class="thesis-diagram">
  <img src="art/cadence-a-host-id.svg" alt="An admission gate caps waiting calls at 256; a silence ceiling reports HostSilent while its ticket stays on the pending board.">
  <figcaption>The admission gate caps waiting calls and the ceiling leaves a ticket pending. The live sack caps counts and reasons so one run stays small.</figcaption>
</figure>

Read `sagefs-boot` first for the settings in place before the first message. Then read `SageFs/SageFsApp.fs` from `SageFsMsg` through `SageFsUpdate`, and `SageFs/SageFsEffectHandler.fs` from `EffectDeps` through `execute`. `sagefs-dashboard-shell` reads the model through per-session queries. `sagefs-mcp` joins the same message path.

## try it

The first proof resolves a cycle by the session that owns discovery.

the decisive line is SageFs/SageFsApp.fs:374#cycleOwnedBySession.

```proof
sed -n '370,380p' SageFs/SageFsApp.fs
---
  /// The cycle that OWNS `sessionId`'s data, resolved INDEPENDENTLY of the active
  /// pointer (so a cohort-landing verdict survives a pointer diverge): Primary
  /// when it CARRIES this session's discovery (containsKey, NOT the tryHead
  /// `ownerSessionId`), else the session's own background slot.
  let cycleOwnedBySession (sessionId: string) (model: SageFsModel) : Features.LiveTesting.LiveTestCycleState =
    match model.LiveTesting.TestState.SessionDiscovery |> Map.containsKey sessionId with
    | true -> model.LiveTesting
    | false ->
      model.PerSessionLiveTesting
      |> Map.tryFind sessionId
      |> Option.defaultValue Features.LiveTesting.LiveTestCycleState.empty
```

The second proof folds one result into counts. The length check stops new distinct reasons at the cap while `NeverReportedCount` keeps the true total.

the decisive line is SageFs/SageFsApp.fs:106#List.length.

```proof
sed -n '94,111p' SageFs/SageFsApp.fs
---
  let private addResult (agg: PendingRunSummary) (r: Features.LiveTesting.TestRunResult) : PendingRunSummary =
    let agg = { agg with Total = agg.Total + 1 }
    match r.Result with
    | Features.LiveTesting.TestResult.Passed d ->
      { agg with Passed = agg.Passed + 1; TotalDurationMs = agg.TotalDurationMs + d.TotalMilliseconds }
    | Features.LiveTesting.TestResult.Failed (_, d) ->
      { agg with Failed = agg.Failed + 1; TotalDurationMs = agg.TotalDurationMs + d.TotalMilliseconds }
    | Features.LiveTesting.TestResult.Skipped _ ->
      { agg with Skipped = agg.Skipped + 1 }
    | Features.LiveTesting.TestResult.NoResult reason ->
      let reasons =
        match List.contains reason agg.NeverReportedReasons
              || List.length agg.NeverReportedReasons >= maxReasons with
        | true -> agg.NeverReportedReasons
        | false -> agg.NeverReportedReasons @ [ reason ]
      { agg with
          NeverReportedCount = agg.NeverReportedCount + 1
          NeverReportedReasons = reasons }
```

</details>
