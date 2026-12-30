---
tier: 4
concepts: one-message, effect-edge, bounded-summary, source-bound, cycle-by-session, primary-owner
covers: SageFs/SageFsApp.fs, SageFs/SageFsEffectHandler.fs, SageFs.Tests/SessionIsolationTests.fs, SageFs.Tests/PendingRunSummaryTests.fs
already: You know SageFs runs one daemon with a worker per session and a separate FSI host.
learns: This page reads SageFsApp's update and effect handler, so you can say what enters as one message, where effects cross their edge, and which bounds keep a live run small.
tools: proof, grill, quiz-why
---

# one message changes state, and effects cross one edge

<figure class="toy-figure" data-concepts="one-message, effect-edge, bounded-summary, source-bound, cycle-by-session, primary-owner">
<div class="toy" data-toy="trace-model" data-model="sagefs-loop" data-title="What enters the update, and where do effects leave?"></div>
<figcaption>Change the message, effect edge, summary bound, source hash and cycle lookup. State follows the owning session, not the active pointer.</figcaption>
</figure>

## why

SageFs runs editors, file watchers, test cycles and workers in one daemon.

```diagram
kind: flow
tag: loop
title: one message changes state; effects cross one edge
sub: one SageFsMsg enters a pure update press; one Effect parcel reaches the edge
node: cream | SageFsMsg | +one envelope; +no direct field writes
node: amber | SageFsUpdate | +pure press; +reads message and model
node: moss | output | +new model state; +Effect (data)
node: stone | EffectDeps | +worker; +session ops; +watcher; +reply → msg
note: cycle owned by discovery · bounded while a run streams · source hashes exact buffer text to a blob id
footer: state changes in the pure core; effects leave through one injected edge.
caption: One message in, effects out at one edge, and state kept per session inside bounds.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

Every daemon-model state change enters as a `SageFsMsg`, and `SageFsUpdate` routes that value through the model. Browser signals such as `viewingSessionId`, output pinning and the coverage drill change without that message, because the web dashboard is not the Elm view. User actions and system events share the same path, so a test can replay an ordering without a worker or a socket (`SageFs/SageFsApp.fs:155#unified`, `SageFs/SageFsApp.fs:512#routes`).

Effects stay as data until the impure edge interprets them. `EffectDeps` carries the worker, session and watcher calls that `update` must not perform. The handler runs an effect against those injected dependencies and turns each worker answer back into a message (`SageFs/SageFsEffectHandler.fs:95#seam`). That seam lets a test replace a worker with a plain function.

Live-testing state belongs to a session. A write to a named background session creates its own cycle when the map has no entry. A read falls back to an empty cycle, never borrowing Primary (`SageFs/SageFsApp.fs:345#WRITE-path`). The active pointer can move while Primary carries another session's discovery, so ownership reads the discovery map (`SageFs/SageFsApp.fs:374#cycleOwnedBySession`). Primary also refuses a second owner while it still carries discovery, run phases or a rebuild (`SageFs/SageFsApp.fs:317#SessionDiscovery.IsEmpty`).

Streamed results need two bounds. `PendingRunSummary` keeps counts and capped reasons because only the final summary line consumes them. The old retained array grew without bound when completion never arrived (`SageFs/SageFsApp.fs:68#GB`, `SageFs/SageFsApp.fs:87#retained`). The queue holds at most 400 raw results before draining and never merges batches across sessions or a run start (`SageFs/SageFsApp.fs:404#400`).

A source-bound note records the text a session actually took. The blob id hashes those bytes, so an unsaved editor buffer and the file on disk can tell different truths (`SageFs/SageFsEffectHandler.fs:54#computed`, `SageFs/SageFsEffectHandler.fs:62#chars`). Every source-binding path announces the same fact through `SourceBound`.

</details>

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

```diagram
kind: flow
tag: routing
title: an id, a waiter, one ending
sub: cancel rides the same id; grace decides who settles the ticket
node: cream | dispatch desk | +fresh int64 id; +stamp waiter on pending board
node: stone | pending board | +id 41 → waiter; +id 42 → waiter; +id 43 → silent, still here
node: moss | read loop routes by id | +every Response case listed; +no wildcard; +new case fails the build
node: amber | admission and ending | +256 calls wait; +full → named refusal; +first HostEnd sweeps all
footer: silence ceiling reports HostSilent and keeps the ticket.
caption: The admission gate caps waiting calls and the ceiling leaves a ticket pending. The live sack caps counts and reasons so one run stays small.
```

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
