---
tier: 3
requires: daemon-worker-model
concepts: initial-state-snapshot, snapshot-cadence, derived-client-parity, named-client-gaps
covers: docs/architecture-decisions.md, SageFs/Dashboard.fs, SageFs.Tests/SseParityTests.fs
already: You know the daemon serves clients over HTTP and SSE.
learns: This page reads the snapshot contract and the parity tests, so you can say how a late joiner catches up and why a named gap stays visible until someone closes it.
tools: proof, grill, quiz-why, demon-watch, fit-map
---

# a late SSE client needs a snapshot and a named gap list

<figure class="toy-figure" data-concepts="initial-state-snapshot, snapshot-cadence, derived-client-parity, named-client-gaps">
<div class="toy" data-toy="trace-model" data-model="sse-snapshot-contract" data-title="How does a late client catch up?"></div>
<figcaption>Change the joiner, snapshot cadence, parity source and gap handling. A late client starts from a snapshot, and every named gap stays visible.</figcaption>
</figure>

## why

ADR-1 sends client reads through SSE and gives late joiners a way to catch up.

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
caption: State changes cross one edge, and a late client starts from the snapshot, not an empty guess.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

The `state` event carries a full snapshot periodically, and a client requests `/api/state` on its first connection (docs/architecture-decisions.md:32#periodically, docs/architecture-decisions.md:33#request). A client that missed an earlier event starts from current state instead of an empty guess.

The current dashboard stream writes its first snapshot before it waits, then posts another snapshot after state changes (SageFs/Dashboard.fs:3413#DashboardInfra.StateChanged, SageFs/Dashboard.fs:3417#Coalesces). The push agent coalesces a burst so one logical change does not produce a flood of identical snapshots.

Parity comes from the real client source. `SseParityTests` derives the VS Code handled set by parsing `processEvent`, then walks the daemon's own event list (SageFs.Tests/SseParityTests.fs:70#SageFs.Server.SseEvent.sseEventTypeState, SageFs.Tests/SseParityTests.fs:106#ACTUALLY). A hand-copied list cannot catch its own drift.

A gap stays visible until someone closes it. VS Code names four deferred cohort events, and Neovim names three events it does not route to a handler (SageFs.Tests/SseParityTests.fs:115#This, SageFs.Tests/SseParityTests.fs:228#decoration). The per-event tests accept a daemon event only when the derived handler set contains it or the named gap set contains it.

</details>

## what breaks

A late client without an initial snapshot misses every event that happened before it connected.

<details class="breaks-more">
<summary>more failure modes</summary>

Its first render shows a partial world.

A hand-kept parity list can claim handlers that no client source contains. It can also keep retired event names that no daemon emitter produces.

Adding every missing event to the gap list turns a deliberate exception into permanent drift. The pin tests fail when the gap set grows without a decision.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `daemon-worker-process-model` first for the daemon and worker boundary. Then read ADR-1, the `/api/state` stream in SageFs/Dashboard.fs and the derived sets in SageFs.Tests/SseParityTests.fs. `mcp-bridge-and-test-contracts` explains the separate stdio-to-MCP connection.

## try it

Connect a client after several session events have already fired. The initial `/api/state` snapshot gives it the current session list and state. Later state changes arrive through the stream. Add a new daemon event without a client handler, and the derived parity test fails unless the client handles it or a named gap records the reason.

The decisive line is SageFs.Tests/SseParityTests.fs:106#ACTUALLY.

```proof
grep -n "let vscodeHandledEventsDerived" SageFs.Tests/SseParityTests.fs
---
107:let vscodeHandledEventsDerived : Set<string> =
```

The build widens the derived set to the source read and extractor call. Read it beside `vscodeKnownGaps`. One set reports real handlers, and the other reports accepted exceptions.

</details>
