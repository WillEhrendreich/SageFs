---
tier: 4
requires: one-morph, browser-state-shell, connection-retarget
concepts: heartbeat-proof, snapshot-cache-guard
covers: SageFs/DashboardConnection.fs, SageFs/Dashboard.fs, SageFs.Tests/SnapshotRenderGuardTests.fs
already: You know the dashboard renders one morphed main region and a tab targets its own session.
learns: This page reads the dashboard stream, so you can say how a late heartbeat is probed before it is believed and why an identical snapshot skips the render.
tools: proof, grill, quiz-why, fit-map
---

# the stream proves life, and the snapshot cache keeps its guard

<figure class="toy-figure" data-concepts="heartbeat-proof, snapshot-cache-guard">
<div class="toy" data-toy="trace-model" data-model="sagefs-dashboard-stream" data-title="When is a heartbeat late or a snapshot unchanged?"></div>
<figcaption>Change the late heartbeat and identical snapshot responses. A probe decides silence and identical bytes skip the render.</figcaption>
</figure>

## why

A late heartbeat is a suspicion, never a verdict (`SageFs/DashboardConnection.fs:3#SUSPICION`).

```diagram
kind: flow
tag: dashboard
title: one region morphs; the shell keeps browser state
sub: shell state sits outside #main; native open state stays inside
node: cream | shell: browser state | +connection monitor · banners; +OutputPinned; +elapsed clock; +dock filter and pins; +declared once, outside #main
node: moss | #main region | +server-rendered snapshot; +one render per push; +SSE push morphs this region only; +browser keeps one diff job
node: amber | native <details> | +open → summary; +data-preserve-attr: open; +bound signal reverts the click
footer: a morph never resets shell signals; open state remains the element own.
caption: The shell shows its connection state; a late heartbeat is a suspicion, not a verdict.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

A late one starts a probe: the browser timestamps arrival with its own clock (`SageFs/DashboardConnection.fs:4#OWN`), then asks `/api/daemon-info` when the stream is late (`SageFs/DashboardConnection.fs:106#daemon-info`). Any answer proves life, because the dashboard is served by the daemon (`SageFs/DashboardConnection.fs:105#whatever`). A refusal means nothing is listening. A timeout needs two consecutive failures before the hard banner appears (`SageFs/DashboardConnection.fs:108#busy-looking`). A paused page gets a fresh window because its own timer may have been throttled.

Worker answers have a two-second cache (`SageFs/Dashboard.fs:1659#dashboardWorkerDataTtl`). That cache stays safe because each connection compares the whole snapshot before it renders, then compares the serialized `#main` again before it sends (`SageFs/Dashboard.fs:823#monotonic`). The first tick always renders. An identical snapshot skips the renderer, and a real change still reaches the wire (`SageFs.Tests/SnapshotRenderGuardTests.fs:34#identical`).

</details>

## what breaks

A late heartbeat can mean a busy daemon, a dropped stream or a throttled page.

<details class="breaks-more">
<summary>more failure modes</summary>

Calling the daemon down at once turns a suspicion into a false verdict. Comparing the server token with the browser clock also breaks under clock skew.

A TTL cache without the snapshot guard can resend stale HTML. The byte compare alone comes after the expensive render. The snapshot guard skips that work, and the byte compare catches a second unchanged result before send.

A cache keyed per session is safe across retargets; a cache shared across sessions shows one session's answer under another's header.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-session-target` for the connection that owns this stream and its cache, and `sagefs-dashboard-shell` for the region the stream morphs. `sagefs-cohort-seats` is one of the panels the stream keeps fresh. `coverage-drill-state` rides the same morph without losing its drill level.

## try it

The probe names its route and its patience. A refusal needs no repeat; a timeout needs two.

the decisive line is SageFs/DashboardConnection.fs:108#busy-looking.

```proof
sed -n '102,110p' SageFs/DashboardConnection.fs
---
    ReloadedForKey DaemonVersionSignal

/// The route the page asks "are you there?". The dashboard is served by the daemon, so any HTTP answer is
/// proof of life, whatever its status.
let probeRoute = "/api/daemon-info"

/// Timeouts in a row before a busy-looking daemon is called down. A refused connection needs no repeat.
let probeFailuresBeforeDown = 2

```

The first tick has nothing to compare against, so it renders; an identical snapshot is skipped.

the decisive line is SageFs.Tests/SnapshotRenderGuardTests.fs:34#identical.

```proof
sed -n '28,41p' SageFs.Tests/SnapshotRenderGuardTests.fs
---
  test "WHY — the first tick has nothing to compare against, so it always renders" {
    SnapshotRenderGuard.decide SnapshotRenderGuard.RenderMemory.initial "content-a"
    |> Expect.equal "first tick renders"
      (SnapshotRenderGuard.Decision.Render { LastRendered = Some "content-a"; Version = oneBump })
  }

  test "WHY — an identical snapshot on the next tick is Skip, so renderMainContent/renderNode never run for it" {
    let firstDecision = SnapshotRenderGuard.decide SnapshotRenderGuard.RenderMemory.initial "content-a"
    match firstDecision with
    | SnapshotRenderGuard.Decision.Render memoryAfterFirst ->
      SnapshotRenderGuard.decide memoryAfterFirst "content-a"
      |> Expect.equal "unchanged content is Skip" SnapshotRenderGuard.Decision.Skip
    | SnapshotRenderGuard.Decision.Skip ->
      failtest "the first tick must always render"
```

</details>
