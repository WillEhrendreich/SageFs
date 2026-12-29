---
tier: 4
requires: native-binder-boundary
concepts: host-bound-forgetting, volatile-host-slots
covers: SageFs.Host/HostBoundState.fs
already: You know a session's host is adopted into a private root before it starts.
learns: This page reads HostBound's slots, so you can say what a reset must forget and why each slot is published with volatile reads and writes.
tools: proof, grill, quiz-why, fit-map
---

# a new FSI host needs empty host-bound state

## why

<figure class="toy-figure" data-concepts="host-bound-forgetting">
<div class="toy" data-toy="host-reset" data-title="What survives an FSI host reset?"></div>
<figcaption>Reset replaces the host. HostBound.Forget clears all four slots that belonged to it.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`HostBound.Forget` clears the run-test closure, discovered tests and both compilation states because those values describe the disposed host (SageFs.Host/HostBoundState.fs:36#nothing, SageFs.Host/HostBoundState.fs:37#_.Forget). A new host needs an empty starting point.

The slots also cross threads. The eval path writes them while HTTP handlers and test discovery read them, so `HostBound` publishes each slot through `Volatile.Read` and `Volatile.Write` (SageFs.Host/HostBoundState.fs:20#_.RunTest, SageFs.Host/HostBoundState.fs:22#Some). Grug wants a reader to observe a published value, not a stale copy from another core.

</details>

## what breaks

A reset that keeps the old run-test closure hands work to a disposed host.

<details class="breaks-more">
<summary>more failure modes</summary>

Keeping the old discovery list reports tests that the new host never loaded.

Keeping an old compilation cache can skip code the new host never evaluated. The next file transform then wraps or opens the wrong modules.

Plain mutable slots give no cross-thread publication guarantee. A worker can write a fresh discovery result while a reader still sees the previous one.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `daemon-worker-process-model` first for the separate FSI host. Then read SageFs.Host/HostBoundState.fs beside `run-app-delta-serialization`, which owns the app's delta chain. `debug-hold-lifetime` explains why a held host must survive long enough for its ticket to finish.

## try it

Evaluate a test from an editor buffer, then reset the FSI host. `Forget` empties the run-test function, discovery, buffer compilation state and watcher compilation state. Ask for discovery before another eval. The worker starts from the compiled baseline instead of the disposed host's dynamic tests.

The decisive line is SageFs.Host/HostBoundState.fs:37#_.Forget.

```proof
grep -n "member _.SetRunTest" SageFs.Host/HostBoundState.fs
---
21:  member _.SetRunTest (value: SageFs.Features.LiveTesting.TestCase -> Async<SageFs.Features.LiveTesting.TestResult>) : unit =
```

The build widens the reset method to all four `Volatile.Write` calls. Each slot returns to its empty value.

</details>
