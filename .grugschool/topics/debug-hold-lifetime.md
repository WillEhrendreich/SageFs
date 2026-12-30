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

<figure class="toy-figure" data-concepts="debug-hold-liveness, silent-host-bound">
<div class="toy" data-toy="trace-model" data-model="debug-hold-lifetime" data-title="Which host owns a debug ticket?"></div>
<figcaption>Change the confirming worker and silent host response. The ticket stays pending while the ceiling reports silence.</figcaption>
</figure>

## why

A debug hold has a physical lifetime.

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
caption: A silent host keeps its ticket pending while the ceiling decides.
```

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
