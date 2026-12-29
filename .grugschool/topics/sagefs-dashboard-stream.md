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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the stream proves life, and the snapshot cache keeps its guard" data-config="%5B%7B%22title%22%3A%22Heartbeat%20proof%22%2C%22detail%22%3A%22A%20late%20heartbeat%20is%20a%20suspicion%2C%20never%20a%20verdict.%22%7D%2C%7B%22title%22%3A%22Snapshot%20cache%20guard%22%2C%22detail%22%3A%22Worker%20answers%20have%20a%20two-second%20cache.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

A late heartbeat is a suspicion, never a verdict (`SageFs/DashboardConnection.fs:3#SUSPICION`).

<figure class="thesis-diagram">
  <img src="art/cadence-b-shell-morph.svg" alt="A shell shelf holds a connection monitor and hard and soft banners outside the region a stream replaces.">
  <figcaption>The shell shows its connection state; a late heartbeat is a suspicion, not a verdict.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

A late one starts a probe: the browser timestamps arrival with its own clock (`SageFs/DashboardConnection.fs:4#OWN`), then asks `/api/daemon-info` when the stream is late (`SageFs/DashboardConnection.fs:106#daemon-info`). Any answer proves life, because the dashboard is served by the daemon (`SageFs/DashboardConnection.fs:105#whatever`). A refusal means nothing is listening. A timeout needs two consecutive failures before the hard banner appears (`SageFs/DashboardConnection.fs:108#busy-looking`). A paused page gets a fresh window because its own timer may have been throttled.

Worker answers have a two-second cache (`SageFs/Dashboard.fs:1659#dashboardWorkerDataTtl`). That cache stays safe because each connection compares the whole snapshot before it renders, then compares the serialized `#main` again before it sends (`SageFs/Dashboard.fs:823#monotonic`). The first tick always renders. An identical snapshot skips the renderer, and a real change still reaches the wire (`SageFs.Tests/SnapshotRenderGuardTests.fs:34#identical`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Heartbeat%20proof%22%2C%22detail%22%3A%22A%20late%20heartbeat%20can%20mean%20a%20busy%20daemon%2C%20a%20dropped%20stream%20or%20a%20throttled%20page.%22%7D%2C%7B%22title%22%3A%22Snapshot%20cache%20guard%22%2C%22detail%22%3A%22A%20TTL%20cache%20without%20the%20snapshot%20guard%20can%20resend%20stale%20HTML.%22%7D%2C%7B%22title%22%3A%22Snapshot%20cache%20guard%22%2C%22detail%22%3A%22A%20cache%20keyed%20per%20session%20is%20safe%20across%20retargets%3B%20a%20cache%20shared%20across%20sessions%20shows%20one%20session's%20answer%20under%20another's%20header.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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
