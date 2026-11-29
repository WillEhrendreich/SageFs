---
tier: 5
requires: one-morph, browser-state-shell
concepts: state-said-once, signal-not-morph, stale-refusal, panel-presence, readable-rectangles
covers: SageFs/LiveBindingsTweakView.fs, SageFs/DashboardPanelContext.fs, SageFs/DashboardTypes.fs, SageFs/DashboardFragments.fs, SageFs.Tests/DashboardTestStatusGridTests.fs
already: You know the dashboard's browser state lives in a shell the morph cannot reset.
learns: This page reads the live-tweaks rows and panels, so you can say what a row refuses when the file changed, and why the test grid keeps cells readable.
tools: proof, grill, quiz-why, fit-map
---

# panels say what they know, and live controls keep their state

## why

A live binding row shows what it knows and offers the control that fits that state. One exhaustive function gives every `PersistenceState` a label, a tone and a sentence. A new state stops the build until its words exist (`SageFs/LiveBindingsTweakView.fs:2#ONE`). A row with no safe control says why instead of drawing a dead button.

The value a person drags lives in a client signal. Each row derives its own signal names from a hex encoding of the row key, so two rows cannot collide (`SageFs/LiveBindingsTweakView.fs:80#twSteps`). The daemon still owns the file, and the morph after a write shows the file's current truth.

A write checks the address it was drawn from. The row carries the text it showed, and a changed file becomes `StaleAddress`. The sentence names both versions and says that nothing was written (`SageFs/LiveBindingsTweakView.fs:241#stale.Seen.Text`).

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="A live row keeps its drag value in a client signal and refuses a stale address after comparing saved text; a three-way panel decision draws a panel, a reason or a quiet node.">
  <figcaption>Each row says what it knows, and each panel draws one answer.</figcaption>
</figure>

Panel presence has three answers. `Shown` draws the panel. `Hidden` keeps a reason and a next step in its place. `Quiet` keeps an empty node with a stable id when something else may look it up (`SageFs/DashboardPanelContext.fs:148#Nothing`). The renderer applies that pure decision to seven panels in one snapshot (`SageFs/DashboardTypes.fs:1847#apply`). Facts are read fresh on every push, so a mode change or the last cohort member leaving changes the next morph.

Rectangles must stay readable at the data volume SageFs sees. A duration-scaled treemap packed 14,360 tests into about 2x2 px cells and left no labelable cell (`SageFs.Tests/DashboardTestStatusGridTests.fs:2#squarified`). The replacement uses uniform cells, a 320 px width, a 420 px scroll height and label thresholds (`SageFs/DashboardFragments.fs:1566#TestStatusGrid.layout`). Status also has a word in the filter and accessible label, so colour carries no lone verdict.

## what breaks

A fallback that prints a new state's case name hides the missing decision. The exhaustive match is the reminder that a person must write the label and the next action.

A drag value kept only on the server is overwritten by the next morph. The knob jumps back while the pointer is still down. Keep the in-flight count in the row's signal.

A remembered line number can point at different text after an edit. Writing there changes a line the person never saw. Compare the saved text first and refuse the stale address.

An omitted panel leaves the reader guessing whether the feature is absent, broken or irrelevant. A hidden panel keeps its name, reason and next step. A quiet panel keeps the id that a later morph may need.

<figure class="thesis-diagram">
  <img src="art/cadence-b-shell-morph.svg" alt="A native details element inside the dashed main window keeps its open attribute through the morph while a reactive bind slip sits crossed out.">
  <figcaption>The native element keeps its open attribute while the main window morphs. A hidden panel keeps its reason and a quiet panel keeps its id.</figcaption>
</figure>

Area-scaled cells shrink as the test count grows. Thousands of tiny specks encode duration and hide status. Uniform cells, size floors and scrolling keep each test visible and the failure ordered first.

## where it fits

Read `sagefs-dashboard-shell` first for the shell, `#main` morph and per-tab signals. This page covers the controls and panels inside that shell. Read `SageFs/LiveBindingsTweakView.fs` for row state and stale writes, then `SageFs/DashboardPanelContext.fs` for presence and `SageFs/DashboardFragments.fs` for the rectangle renderers. `sagefs-cohort-seats` applies the same presence rules to cohort history, and `coverage-drill-state` contrasts the packed coverage renderer with the uniform test grid.

## try it

The stale branch covers edited text, a moved expression and a missing expression. Every branch returns the same refusal shape.

the decisive line is SageFs/LiveBindingsTweakView.fs:241#stale.Seen.Text.

```proof
sed -n '233,241p' SageFs/LiveBindingsTweakView.fs
---
  | PersistenceState.StaleAddress stale ->
    let nowText =
      match stale.Now with
      | StaleNow.Edited(text, _) -> sprintf "the file now holds %s" text
      | StaleNow.MovedTo candidate -> sprintf "the same expression is now at %s" (NudgeAddress.format candidate)
      | StaleNow.Gone reason -> sprintf "that expression is gone: %s" reason
    { Label = tagLabel StateTag.FileChanged
      Tone = Tone.Bad
      Detail = sprintf "The file changed after this row was drawn. The row showed %s, and %s. Nothing was written." stale.Seen.Text nowText }
```

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A server stamps both pin answers for a live binding; a signal points at the one the browser keeps, and a binding carries its own id so a mutation observer can flash a changed preview.">
  <figcaption>A binding carries its own id, and the morph matches that id across a snapshot.</figcaption>
</figure>

The renderer asks the pure context for each decision. It does not invent a second visibility rule in markup.

the decisive line is SageFs/DashboardTypes.fs:1847#apply.

```proof
sed -n '1839,1855p' SageFs/DashboardTypes.fs
---
  /// What a panel draws for the decision made about it: itself, the line that says why it is not there, or nothing.
  let keep (facts: PanelFacts) (panel: ContextPanel) (node: Falco.Markup.XmlNode) : Falco.Markup.XmlNode =
    match PanelContext.decide facts panel with
    | PanelPresence.Shown -> node
    | PanelPresence.Hidden(because, next) -> reasonBar panel because next
    | PanelPresence.Quiet _ -> quietNode panel

  /// Swap each panel for what its decision says. Still one snapshot and one fat morph.
  let apply (facts: PanelFacts) (snap: DashboardSnapshot) : DashboardSnapshot =
    { snap with
        HotReloadPanel = keep facts ContextPanel.HotReload snap.HotReloadPanel
        LiveTestingPanel = keep facts ContextPanel.LiveTesting snap.LiveTestingPanel
        CohortPanel = keep facts ContextPanel.Cohort snap.CohortPanel
        FrictionPanel = keep facts ContextPanel.Friction snap.FrictionPanel
        DiagnosticsPanel = keep facts ContextPanel.Diagnostics snap.DiagnosticsPanel
        FailureNarrativesPanel = keep facts ContextPanel.FailureNarratives snap.FailureNarrativesPanel
        AlarmPanel = keep facts ContextPanel.Alarms snap.AlarmPanel }
```

<figure class="thesis-diagram">
  <img src="art/suite-proof-needs-a-summary.svg" alt="Three slips carry an exit code, a passing summary with zero failed and errored tests, and an untouched DemoEnv.Tests directory into one bench that stamps a SuitePassed seal.">
  <figcaption>The suite slip carries a passing summary with readable counts. The uniform grid keeps counts and reasons readable instead of shrinking cells.</figcaption>
</figure>

The test grid calls the uniform layout and then applies label, duration and height limits. The old area collapse is recorded beside the replacement.

the decisive line is SageFs/DashboardFragments.fs:1566#TestStatusGrid.layout.

```proof
sed -n '1557,1574p' SageFs/DashboardFragments.fs
---
/// This replaces a duration-proportional squarified treemap that packed one
/// rectangle per test into a fixed 320x180 box. Area-scaling collapses cell size
/// as 1/sqrt(n), so a 14,360-test session rendered ~2x2px specks — and since
/// untimed tests all carried duration 0, they all had identical area, so the
/// overwhelming majority of the picture encoded nothing. Every cell here is the
/// same size instead, floored so it can never collapse, and capped so a short
/// run is a tidy cluster of chips rather than one huge block. Cells are ordered
/// worst-first, so a failure is always the first cell and never buried.
let renderTestTreemap (entries: Features.LiveTesting.TestTreemapEntry array) : XmlNode =
  match Features.LiveTesting.TestStatusGrid.layout testStatusGridWidthPx entries with
  | None -> Elem.div [] []
  | Some grid ->
    let cell = grid.CellPx
    // A cell needs ~26x14px before its name is readable; below that only a
    // generous threshold shows a label, so names never render as clipped noise.
    let showLabel = cell >= 14.0
    let showDuration = cell >= 24.0
    let visibleHeight = min grid.Height testStatusGridMaxHeightPx
```
