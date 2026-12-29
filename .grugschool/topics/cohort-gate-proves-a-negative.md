---
tier: 4
requires: oracle-verdict
concepts: prebuilt-fixture, green-baseline, queue-then-verify, negative-assertion, held-claim
covers: scripts/demos/cohort-orchestrator/Program.fs, SageFs.Demos/Scenarios.Cohort.fs
already: You know a run's verdict comes from an oracle that reads the stream, the diff and the filesystem.
learns: This page walks the cohort demo's gate, so you can say how a refused landing proves a negative with a green baseline, a queued request and a held claim.
tools: proof, grill, quiz-why, demon-watch, fit-map
---

# the cohort gate proves what never landed

## why

The cohort demo drives a real fixture and a real landing pipeline.

<figure class="thesis-diagram">
  <p><em>Figure omitted: A model report stops at a wall; an oracle reads the stream, the diff and the filesystem, then returns one verdict slip with a seal.</em></p>
  <figcaption>The verdict reads the stream, the diff and the filesystem, so the held claim names its reason.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

Setup writes a pinned SDK, builds the Expecto project and then commits the prebuilt tree (`scripts/demos/cohort-orchestrator/Program.fs:152#10.0.100`, `scripts/demos/cohort-orchestrator/Program.fs:171#prebuilt`). A fresh worktree does not inherit untracked build output, so the prebuilt commit keeps session warmup from racing a first build (`scripts/demos/cohort-orchestrator/Program.fs:6#PREBUILT`). Alice and bob use two MCP connections because cohort identity belongs to the transport session (`SageFs.Demos/Scenarios.Cohort.fs:13#TRANSPORT`).

The gate earns its baseline before either landing. It waits for discovery, checks that at least one test exists and settles with no failures before it asserts that the baseline is green (`scripts/demos/cohort-orchestrator/Program.fs:447#either`). The good change then lands and the integration branch reaches its commit (`scripts/demos/cohort-orchestrator/Program.fs:490#LANDED`).

The breaking edit changes addition to subtraction. The demo waits for a real discovered failure before it requests the landing (`scripts/demos/cohort-orchestrator/Program.fs:530#tested`). The request still returns `queued`, because queueing accepts work and verification decides whether it may land (`scripts/demos/cohort-orchestrator/Program.fs:535#queueing`). The proof polls for the breaking commit on the integration branch and asserts that it never arrives (`scripts/demos/cohort-orchestrator/Program.fs:542#polled`). It then checks the exact good commit, the Held claim and the `FailingTests` reason (`scripts/demos/cohort-orchestrator/Program.fs:545#where`).

</details>

## what breaks

A scripted blocked branch proves that the script can print a refusal.

<figure class="thesis-diagram">
  <p><em>Figure omitted: A terminal with only an exit code ends at a fire cross; three slips join at a bench where a grug stamps one SuitePassed seal.</em></p>
  <figcaption>The gate reads a real failing test and an unchanged good commit before it trusts the refusal.</figcaption>
</figure>

<details class="breaks-more">
<summary>more failure modes</summary>

A single MCP connection collapses two agent names into one member and removes the real conflict. Checking only the queued response mistakes acceptance for verification. The negative assertion needs the poll window, the unchanged good commit and the blocked claim reason together. One check alone leaves a hole in the demonstration.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `setupFixture` in `scripts/demos/cohort-orchestrator/Program.fs` first, then follow `runBeats` through the green baseline and the breaking landing. Read `SageFs.Demos/Scenarios.Cohort.fs` for the transport-session identity rule. `seed-before-the-baseline` teaches the same starting-state discipline in the lemming harness. `suite-proof-needs-a-summary` teaches why a real test result matters to a gate.

## try it

The first proof opens the baseline settlement. The assertion names the green state that the gate must establish before it tests a landing.

the decisive line is `scripts/demos/cohort-orchestrator/Program.fs:447#either`.

```proof
grep -n 'let! baseline = getLiveSnapshot' scripts/demos/cohort-orchestrator/Program.fs
---
437:    let! baseline = getLiveSnapshot http
```

The second proof opens the negative assertion and the follow-up checks. The branch must stay at the good commit while the breaking claim remains Held with a failing-test reason.

the decisive line is `scripts/demos/cohort-orchestrator/Program.fs:542#polled`.

```proof
grep -n 'let! failedSnapshot =' scripts/demos/cohort-orchestrator/Program.fs
---
527:    let! failedSnapshot =
```

</details>
