---
tier: 4
requires: readable-rectangles, panel-presence
concepts: drill-signal, coverage-rectangles
covers: SageFs/DashboardFragments.fs, SageFs.Core/Features/Treemap.fs
already: You know how the dashboard draws readable test-status rectangles and how a panel decides shown, hidden or quiet.
learns: This page reads the coverage drill, so you can say why coverage gets its own rectangle renderer and how a click drills down without a round trip.
tools: proof, grill, quiz-why, fit-map
---

# coverage packs a hierarchy, and one per-session signal picks the drill level

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="coverage packs a hierarchy, and one per-session signal picks the drill level" data-config="%5B%7B%22title%22%3A%22Drill%20signal%22%2C%22detail%22%3A%22The%20signal%20scopes%20by%20session%20id%2C%20so%20open%20cards%20never%20fight%20over%20one%20drill%20position.%22%7D%2C%7B%22title%22%3A%22Coverage%20rectangles%22%2C%22detail%22%3A%22Coverage%20is%20not%20the%20test%20grid.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Coverage is not the test grid.

<details class="why-more">
<summary>more explanation and source anchors</summary>

The test grid draws one uniform chip per test in a fixed box with a scroll bound (`SageFs/DashboardFragments.fs:1561#320x180`, `SageFs/DashboardFragments.fs:1536#420.0`). Coverage draws the solution, project, file and symbol hierarchy as packed rectangles laid out by weight, with label floors keeping names readable (`SageFs.Core/Features/Treemap.fs:250#c.Weight`, `SageFs/DashboardFragments.fs:1696#26.0`). Two data shapes get two renderers; uniform cells on coverage would lose the hierarchy the rectangles show.

The drill is one mechanism. Every drill level renders into the DOM, gated by the per-session signal: the root shows by default, others show only on an exact id match, and a click sets the signal, so switching needs no round trip (`SageFs/DashboardFragments.fs:1644#zero-round-trip`, `SageFs/DashboardFragments.fs:1703#child.Id`). A server morph never resets the level, because the show expression re-evaluates from the client signal store per render (`SageFs/DashboardFragments.fs:1648#morph-survive`, `SageFs/DashboardFragments.fs:1649#re-evaluated`).

The signal scopes by session id, so open cards never fight over one drill position (`SageFs/DashboardFragments.fs:1717#scopes`, `SageFs/DashboardFragments.fs:1724#coverageDrill_`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Drill%20signal%22%2C%22detail%22%3A%22One%20shared%20drill%20signal%20makes%20two%20open%20cards%20steal%20each%20other's%20level.%22%7D%2C%7B%22title%22%3A%22Coverage%20rectangles%22%2C%22detail%22%3A%22Uniform%20cells%20on%20the%20hierarchy%20waste%20the%20treemap's%20weight%20area%3B%20packed%20rectangles%20on%2014%2C360%20tests%20collapse%20to%20specks%20that%20label%20nothing.%22%7D%2C%7B%22title%22%3A%22Drill%20signal%22%2C%22detail%22%3A%22A%20drill%20position%20stored%20server-side%20resets%20on%20every%20morph%20and%20needs%20a%20round%20trip%20per%20click%3B%20the%20signal%20keeps%20it%20client-side%2C%20and%20the%20morph%20leaves%20it%20alone.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

One shared drill signal makes two open cards steal each other's level.

<details class="breaks-more">
<summary>more failure modes</summary>

The signal name carries the session id, so each card drills alone.

Uniform cells on the hierarchy waste the treemap's weight area; packed rectangles on 14,360 tests collapse to specks that label nothing. The renderer follows the data shape.

A drill position stored server-side resets on every morph and needs a round trip per click; the signal keeps it client-side, and the morph leaves it alone.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-live-tweaks` for the uniform grid this renderer contrasts with, and `sagefs-dashboard-shell` for the region both render into. `sagefs-dashboard-stream` carries the morphs this signal survives.

## try it

Every drill level is built once, shown by the signal, and re-evaluated after a morph, no round trip.

the decisive line is SageFs/DashboardFragments.fs:1649#re-evaluated.

```proof
sed -n '1636,1650p' SageFs/DashboardFragments.fs
---
  Elem.span [ Attr.style "display:inline-flex;align-items:center;gap:2px;" ] [
    Elem.span [ Attr.style (sprintf "display:inline-block;width:8px;height:8px;background:%s;" color) ] []
    textEnc label
  ]

/// Render one drill level (root, a project, a file, or a symbol) plus every
/// descendant level, as sibling `<div>`s gated by the per-session drill
/// signal — clicking a packed region sets the signal to that region's `Id`,
/// so switching the visible level is a zero-round-trip client update (the
/// same "signal-driven, zero-JS filtering" pattern as `renderTestFilterBar`
/// above). The root level shows by default (`!$signal`) since no drill has
/// happened yet; every other level shows only on an exact id match — this
/// is what lets the signal morph-survive with no `Ds.attr'` rebind needed:
/// `Ds.show` is re-evaluated live from the client-side signal store on every
/// render, so a server morph can never reset "where am I" client state.
```

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A server stamps both pin answers, a browser signal picks one, and a binding carries its own id so the morph matches by id.">
  <figcaption>An id-scoped binding survives a morph by id, so two cards keep separate levels.</figcaption>
</figure>

The panel scopes the drill signal by session id and renders the levels at one size.

the decisive line is SageFs/DashboardFragments.fs:1724#coverageDrill_.

```proof
sed -n '1713,1732p' SageFs/DashboardFragments.fs
---
  levelDiv :: childLevels

/// Render the coverage drill-down treemap panel for one session: a locked
/// color legend plus every drill level (only one visible at a time, per
/// `renderCoverageLevels`). `sid` scopes the drill signal per session card
/// so multiple open panels never fight over one signal.
let renderCoverageTreemap (sid: string) (root: Features.Treemap.CoverageTreemapNode option) : XmlNode =
  match root with
  | None -> Elem.div [] []
  | Some root when root.ProbeCount = 0 -> Elem.div [] []
  | Some root ->
    let drillSignal = signalIdent (sprintf "coverageDrill_%s" sid)
    let legend =
      Elem.div
        [ Attr.style "display:flex;gap:6px;align-items:center;font-size:0.857rem;color:var(--fg-dim);margin-bottom:4px;flex-wrap:wrap;" ]
        [ Elem.span [] [ Text.raw "Legend:" ]
          coverageLegendSwatch "pass" (coverageStatusColor Features.Treemap.CoverageStatus.Covered)
          coverageLegendSwatch "fail" (coverageStatusColor Features.Treemap.CoverageStatus.Failed)
          coverageLegendSwatch "running" (coverageStatusColor Features.Treemap.CoverageStatus.Running)
          coverageLegendSwatch "none" (coverageStatusColor Features.Treemap.CoverageStatus.Uncovered) ]
```

</details>
