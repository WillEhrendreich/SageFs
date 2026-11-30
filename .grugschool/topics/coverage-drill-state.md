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

## why

Coverage is not the test grid. The test grid draws one uniform chip per test inside a fixed box and a scroll bound (`SageFs/DashboardFragments.fs:1561#320x180`, `SageFs/DashboardFragments.fs:1536#420.0`). Coverage draws a solution, project, file and symbol hierarchy as packed rectangles at the current level, laid out by weight, with label floors that keep names readable (`SageFs.Core/Features/Treemap.fs:250#c.Weight`, `SageFs/DashboardFragments.fs:1696#26.0`). The two data shapes get two renderers, and generalizing "use uniform cells" to coverage loses the hierarchy the rectangles exist to show.

The drill is one mechanism. Every drill level is rendered into the DOM, gated by the per-session drill signal: the root shows by default, every other level shows only on an exact id match, and a click sets the signal, so switching levels is a client-side update with no round trip (`SageFs/DashboardFragments.fs:1644#zero-round-trip`, `SageFs/DashboardFragments.fs:1703#child.Id`). A server morph does not reset the level, because the show expression is re-evaluated from the client signal store on every render (`SageFs/DashboardFragments.fs:1648#morph-survive`, `SageFs/DashboardFragments.fs:1649#re-evaluated`).

The signal is scoped by session id, so several open session cards never fight over one drill position (`SageFs/DashboardFragments.fs:1717#scopes`, `SageFs/DashboardFragments.fs:1724#coverageDrill_`).

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="A live row has one exhaustive state, and the test grid beside it uses uniform cells with label thresholds in place of area-scaled specks.">
  <figcaption>The uniform grid is the other renderer; coverage packs rectangles by weight.</figcaption>
</figure>

## what breaks

One shared drill signal makes two open cards steal each other's level. The signal name carries the session id, so each card drills alone.

Uniform cells on the hierarchy throw away the area the treemap spends on weight. Packed rectangles on 14,360 tests collapse to specks that label nothing. The renderer follows the data shape.

A drill position stored in the server's snapshot resets on every morph and needs a round trip per click. The signal keeps the position client-side, and the morph leaves it alone.

<figure class="thesis-diagram">
  <img src="art/cadence-b-shell-morph.svg" alt="A server snapshot morphs into one dashed main window while browser-owned pins, a clock and an open details element stay outside the replaced region.">
  <figcaption>Browser-owned state sits outside the morphed region, so a morph leaves the drill alone.</figcaption>
</figure>

## where it fits

Read `sagefs-live-tweaks` for the uniform test grid this renderer is contrasted against, and `sagefs-dashboard-shell` for the region both render into. `sagefs-dashboard-stream` carries the morphs this signal survives.

## try it

Every drill level is built once, shown by the signal, and re-evaluated after a morph without a round trip.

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
