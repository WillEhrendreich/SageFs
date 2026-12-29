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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a late SSE client needs a snapshot and a named gap list" data-config="%5B%7B%22title%22%3A%22Initial%20state%20snapshot%22%2C%22detail%22%3A%22The%20current%20dashboard%20stream%20writes%20its%20first%20snapshot%20before%20it%20waits%2C%20then%20posts%20another%20snapshot%20after%20state%20changes.%22%7D%2C%7B%22title%22%3A%22Snapshot%20cadence%22%2C%22detail%22%3A%22The%20current%20dashboard%20stream%20writes%20its%20first%20snapshot%20before%20it%20waits%2C%20then%20posts%20another%20snapshot%20after%20state%20changes.%22%7D%2C%7B%22title%22%3A%22Derived%20client%20parity%22%2C%22detail%22%3A%22Parity%20comes%20from%20the%20real%20client%20source.%22%7D%2C%7B%22title%22%3A%22Named%20client%20gaps%22%2C%22detail%22%3A%22ADR-1%20sends%20client%20reads%20through%20SSE%20and%20gives%20late%20joiners%20a%20way%20to%20catch%20up.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

ADR-1 sends client reads through SSE and gives late joiners a way to catch up.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="One message changes state inside a pure update; effects cross one edge back as data.">
  <figcaption>State changes cross one edge, and a late client starts from the snapshot, not an empty guess.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

The `state` event carries a full snapshot periodically, and a client requests `/api/state` on its first connection (docs/architecture-decisions.md:32#periodically, docs/architecture-decisions.md:33#request). A client that missed an earlier event starts from current state instead of an empty guess.

The current dashboard stream writes its first snapshot before it waits, then posts another snapshot after state changes (SageFs/Dashboard.fs:3413#DashboardInfra.StateChanged, SageFs/Dashboard.fs:3417#Coalesces). The push agent coalesces a burst so one logical change does not produce a flood of identical snapshots.

Parity comes from the real client source. `SseParityTests` derives the VS Code handled set by parsing `processEvent`, then walks the daemon's own event list (SageFs.Tests/SseParityTests.fs:70#SageFs.Server.SseEvent.sseEventTypeState, SageFs.Tests/SseParityTests.fs:106#ACTUALLY). A hand-copied list cannot catch its own drift.

A gap stays visible until someone closes it. VS Code names four deferred cohort events, and Neovim names three events it does not route to a handler (SageFs.Tests/SseParityTests.fs:115#This, SageFs.Tests/SseParityTests.fs:228#decoration). The per-event tests accept a daemon event only when the derived handler set contains it or the named gap set contains it.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Initial%20state%20snapshot%22%2C%22detail%22%3A%22A%20late%20client%20without%20an%20initial%20snapshot%20misses%20every%20event%20that%20happened%20before%20it%20connected.%22%7D%2C%7B%22title%22%3A%22Derived%20client%20parity%22%2C%22detail%22%3A%22A%20hand-kept%20parity%20list%20can%20claim%20handlers%20that%20no%20client%20source%20contains.%22%7D%2C%7B%22title%22%3A%22Snapshot%20cadence%22%2C%22detail%22%3A%22Adding%20every%20missing%20event%20to%20the%20gap%20list%20turns%20a%20deliberate%20exception%20into%20permanent%20drift.%22%7D%2C%7B%22title%22%3A%22Named%20client%20gaps%22%2C%22detail%22%3A%22ADR-1%20sends%20client%20reads%20through%20SSE%20and%20gives%20late%20joiners%20a%20way%20to%20catch%20up.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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
