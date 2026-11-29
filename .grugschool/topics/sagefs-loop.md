---
tier: 4
concepts: one-message, effect-edge, bounded-summary, source-bound, cycle-by-session, primary-owner
covers: SageFs/SageFsApp.fs, SageFs/SageFsEffectHandler.fs, SageFs.Tests/SessionIsolationTests.fs, SageFs.Tests/PendingRunSummaryTests.fs
already: You know SageFs runs one daemon with a worker per session and a separate FSI host.
learns: This page reads SageFsApp's update and effect handler, so you can say what enters as one message, where effects cross their edge, and which bounds keep a live run small.
tools: proof, grill, quiz-why
---

# one message changes state, and effects cross one edge

## why

SageFs runs editors, file watchers, test cycles and workers in one daemon. Every daemon-model state change enters as a `SageFsMsg`, and `SageFsUpdate` routes that value through the model. Browser signals such as `viewingSessionId`, output pinning and the coverage drill change without that message, because the web dashboard is not the Elm view. User actions and system events share the same path, so a test can replay an ordering without a worker or a socket (`SageFs/SageFsApp.fs:155#unified`, `SageFs/SageFsApp.fs:512#routes`).

Effects stay as data until the impure edge interprets them. `EffectDeps` carries the worker, session and watcher calls that `update` must not perform. The handler runs an effect against those injected dependencies and turns each worker answer back into a message (`SageFs/SageFsEffectHandler.fs:95#seam`). That seam lets a test replace a worker with a plain function.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="One SageFsMsg envelope enters a pure SageFsUpdate press that emits new state and an Effect parcel. The parcel reaches an EffectDeps plate with worker, session and watcher slots, and the answer loops back as a message. Below, a cycle rack keys state to the session that owns discovery, a sack bounds counts and reasons, and a tag hashes the exact buffer bytes.">
  <figcaption>One message in, effects out at one edge, and state kept per session inside bounds.</figcaption>
</figure>

Live-testing state belongs to a session. A write to a named background session creates its own cycle when the map has no entry yet. A read falls back to an empty cycle and never borrows Primary (`SageFs/SageFsApp.fs:345#WRITE-path`). The active pointer can move while Primary still carries another session's discovery, so ownership reads the discovery map itself (`SageFs/SageFsApp.fs:374#cycleOwnedBySession`). Primary also refuses a second owner while it still carries discovery, run phases or a rebuild (`SageFs/SageFsApp.fs:317#SessionDiscovery.IsEmpty`).

Streamed results need two bounds. `PendingRunSummary` keeps counts and a capped reason list because its only consumer is the final summary line. The old retained result array grew without bound when completion never arrived (`SageFs/SageFsApp.fs:68#GB`, `SageFs/SageFsApp.fs:87#retained`). The queue holds at most 400 raw results before the drain, and it never merges batches across sessions or a run start (`SageFs/SageFsApp.fs:404#400`).

A source-bound note records the text a session actually took. The blob id hashes those bytes, so an unsaved editor buffer and the file on disk can tell different truths (`SageFs/SageFsEffectHandler.fs:54#computed`, `SageFs/SageFsEffectHandler.fs:62#chars`). Every source-binding path announces that same fact through `SourceBound`.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="A message enters a pure update press that emits state and an effect parcel; below, a cycle rack is keyed to the session that owns discovery rather than the active pointer.">
  <figcaption>Cycle ownership follows the session that carries discovery while the active pointer may move.</figcaption>
</figure>

## what breaks

A view that writes model fields splits event ordering across two places. Two messages can land in a different order on another run, and replay stops producing the same state.

A worker callback that mutates the model runs beside the update loop. Its write can interleave with a user action. Effects and reply messages keep that work outside the pure step.

A read through the active pointer can attribute tests to the wrong session after a stop moves the pointer. `cycleOwnedBySession` follows discovery ownership, so a landing verdict survives the pointer change.

Retaining every result ties memory to run length. A missing completion event leaves no drain. Keep counts, cap distinct reasons and bound the raw queue.

Hashing the file records text the session may never have evaluated. Hash the exact buffer text that crossed the worker boundary.

## where it fits

Read `sagefs-boot` first for the process and settings that exist before the first message. Then read `SageFs/SageFsApp.fs` from `SageFsMsg` through `SageFsUpdate`, followed by `SageFs/SageFsEffectHandler.fs` from `EffectDeps` through `execute`. `sagefs-dashboard-shell` reads the resulting model through per-session queries, and the browser runs Datastar rather than this loop. `sagefs-mcp` dispatches tool work into the same message path.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="Below the update seam a bounded sack keeps counts and a capped reason list beside a 400-result queue, and a source-bound tag hashes the exact buffer bytes.">
  <figcaption>Counts, capped reasons and a source tag keep a live run small and exact.</figcaption>
</figure>

## try it

The first proof resolves a cycle by the session that owns discovery. It does not ask which session the pointer names.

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
