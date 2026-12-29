---
tier: 4
requires: native-binder-boundary
concepts: debug-hold-liveness, silent-host-bound
covers: SageFs.Core/DebugTestRequest.fs, docs/LIVE_TESTING_GUIDE.md
already: You know how a session's host is adopted into a private root before it starts.
learns: This page reads the debug hold's lifetimes, so you can say why a confirming build uses a throwaway worker and what a silent host does to a ticket.
tools: proof, grill, quiz-why, fit-map
---

# a debug ticket belongs to one living host

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a debug ticket belongs to one living host" data-config="%5B%7B%22title%22%3A%22Debug%20hold%20liveness%22%2C%22detail%22%3A%22A%20debug%20hold%20has%20a%20physical%20lifetime.%22%7D%2C%7B%22title%22%3A%22Silent%20host%20bound%22%2C%22detail%22%3A%22A%20silent%20host%20is%20still%20alive%20and%20still%20holds%20the%20test.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

A debug hold has a physical lifetime.

<figure class="thesis-diagram">
  <img src="art/cadence-a-host-id.svg" alt="A dispatch desk stamps each call with an id on a pending board; a silence ceiling reports HostSilent while the ticket stays on the board, and any host line clears the pulse.">
  <figcaption>A silent host keeps its ticket pending while the ceiling decides.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

The host holds one test and returns a pid and ticket. A confirming build uses a throwaway worker when a hold exists, so the session keeps the host and ticket (docs/LIVE_TESTING_GUIDE.md:333#throwaway). Swapping the session worker would destroy the process the debugger attached to.

A silent host is still alive and still holds the test. `continue` ends with `host_not_answering` after a bounded park, and the ticket remains valid (SageFs.Core/DebugTestRequest.fs:89#host_not_answering, SageFs.Core/Timeouts.fs:749#debugContinuePark). The daemon bounds its own wait on the worker with one more grace (SageFs.Core/DebugTestRequest.fs:429#bounds, SageFs.Core/DebugTestRequest.fs:432#SilentHost.Wait.relayCeilingFor).

These are the numbers that govern the hold, and they are the ones a stuck test needs:

| number | value | where |
| --- | --- | --- |
| hold lifetime | 2 minutes, scaled by machine tier | SageFs.Core/Timeouts.fs:732#debugHold |
| continue park | 20 seconds per request | SageFs.Core/Timeouts.fs:749#debugContinuePark |
| relay grace | 5 seconds on a fast machine, scaled by machine tier | SageFs.Core/Timeouts.fs:755#debugHostAnswerGrace |
| silent-host answer | `host_not_answering` with HTTP 504, and the ticket stays valid | docs/LIVE_TESTING_GUIDE.md:342#valid |

Two different clocks live in this table. The hold row is how long the test stays parked for a debugger to arrive; the park and grace rows are how long one `continue` waits before it gives a verdict. A frozen host answers a `continue` after the 20-second park plus the fast-tier grace, about 25 seconds, and the same ticket answers again once the host thaws. The 2-minute hold is the clock that drops the test, and a stuck client runs it out; the 504 is the clock that keeps the person informed, and it costs the ticket nothing.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Debug%20hold%20liveness%22%2C%22detail%22%3A%22Swapping%20the%20worker%20during%20a%20debug%20hold%20destroys%20the%20process%20the%20debugger%20attached%20to.%22%7D%2C%7B%22title%22%3A%22Silent%20host%20bound%22%2C%22detail%22%3A%22An%20unbounded%20continue%20waits%20forever%20when%20a%20breakpoint%20or%20inspector%20freezes%20the%20runtime.%22%7D%2C%7B%22title%22%3A%22Debug%20hold%20liveness%22%2C%22detail%22%3A%22Treating%20silence%20as%20death%20discards%20a%20valid%20ticket.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Swapping the worker during a debug hold destroys the process the debugger attached to.

<details class="breaks-more">
<summary>more failure modes</summary>

The ticket then answers `no_such_hold`.

An unbounded `continue` waits forever when a breakpoint or inspector freezes the runtime. The bounded answer tells the person to release the host and ask again.

Treating silence as death discards a valid ticket. The host may still be holding the test and may answer as soon as the debugger continues.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `daemon-worker-process-model` first, then `host-bound-reset` for the state that a host replacement clears. This page sits beside `run-app-delta-serialization` because both mechanisms must preserve the process that owns live runtime state.

## try it

Hold one test for a debugger and confirm an edit. The session worker keeps its pid while a throwaway worker runs the confirmation. Release the ticket and the original host answers. Freeze that host at a breakpoint and call `continue` again. The daemon returns `host_not_answering` after the park and grace.

The decisive line is SageFs.Core/DebugTestRequest.fs:429#bounds.

```proof
grep -n "let continueDebug" SageFs.Core/DebugTestRequest.fs
---
431:let continueDebug (ops: SessionManagementOps) (sessionId: SessionId) (ticket: string) (park: TimeSpan) : Task<DebugAnswer> =
```

The build widens the request to its relay ceiling. The worker bounds the host wait first, and the daemon bounds the worker wait second.

</details>
