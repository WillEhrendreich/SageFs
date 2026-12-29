---
tier: 4
requires: one-morph, browser-state-shell
concepts: state-said-once, signal-not-morph, stale-refusal, panel-presence, readable-rectangles
covers: SageFs/LiveBindingsTweakView.fs, SageFs/DashboardPanelContext.fs, SageFs/DashboardTypes.fs, SageFs/DashboardFragments.fs, SageFs.Tests/DashboardTestStatusGridTests.fs
already: You know the dashboard's browser state lives in a shell the morph cannot reset.
learns: This page reads the live-tweaks rows and panels, so you can say what a row refuses when the file changed, and why the test grid keeps cells readable.
tools: proof, grill, quiz-why, fit-map
---

# panels say what they know, and live controls keep their state

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="panels say what they know, and live controls keep their state" data-config="%5B%7B%22title%22%3A%22State%20said%20once%22%2C%22detail%22%3A%22A%20live%20binding%20row%20shows%20what%20it%20knows%20and%20offers%20the%20control%20that%20fits%20that%20state.%22%7D%2C%7B%22title%22%3A%22Signal%20not%20morph%22%2C%22detail%22%3A%22The%20value%20a%20person%20drags%20lives%20in%20a%20client%20signal.%22%7D%2C%7B%22title%22%3A%22Stale%20refusal%22%2C%22detail%22%3A%22A%20write%20checks%20the%20address%20it%20was%20drawn%20from.%22%7D%2C%7B%22title%22%3A%22Panel%20presence%22%2C%22detail%22%3A%22Panel%20presence%20has%20three%20answers.%22%7D%2C%7B%22title%22%3A%22Readable%20rectangles%22%2C%22detail%22%3A%22Rectangles%20must%20stay%20readable%20at%20the%20data%20volume%20SageFs%20sees.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

A live binding row shows what it knows and offers the control that fits that state.

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="One live row carries its state in one exhaustive label, tone and sentence; a drag value lives in a client signal.">
  <figcaption>Each row states what it knows; a panel with no safe control says why.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

One exhaustive function gives every `PersistenceState` a label, a tone and a sentence. A new state stops the build until its words exist (`SageFs/LiveBindingsTweakView.fs:2#ONE`). A row with no safe control says why instead of drawing a dead button.

The value a person drags lives in a client signal. Each row derives its own signal names from a hex encoding of the row key, so two rows cannot collide (`SageFs/LiveBindingsTweakView.fs:80#twSteps`). The daemon still owns the file, and the morph after a write shows the file's current truth.

A write checks the address it was drawn from. The row carries the text it showed, and a changed file becomes `StaleAddress`. The sentence names both versions and says that nothing was written (`SageFs/LiveBindingsTweakView.fs:241#stale.Seen.Text`).

Panel presence has three answers. `Shown` draws the panel. `Hidden` keeps a reason and a next step in its place. `Quiet` keeps an empty node with a stable id when something else may look it up (`SageFs/DashboardPanelContext.fs:151#Nothing`). The renderer applies that pure decision to seven panels in one snapshot (`SageFs/DashboardTypes.fs:1847#apply`). Facts are read fresh on every push, so a mode change or the last cohort member leaving changes the next morph.

Rectangles must stay readable at the data volume SageFs sees. A duration-scaled treemap packed 14,360 tests into about 2x2 px cells and left no labelable cell (`SageFs.Tests/DashboardTestStatusGridTests.fs:2#squarified`). The replacement uses uniform cells, a 320 px width, a 420 px scroll height and label thresholds (`SageFs/DashboardFragments.fs:1569#TestStatusGrid.layout`). Status also has a word in the filter and accessible label, so colour carries no lone verdict.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22State%20said%20once%22%2C%22detail%22%3A%22A%20fallback%20printing%20a%20new%20state's%20case%20name%20hides%20the%20missing%20decision%3B%20the%20exhaustive%20match%20reminds%20a%20person%20to%20write%20the%20label%20and%20next%20action.%22%7D%2C%7B%22title%22%3A%22Signal%20not%20morph%22%2C%22detail%22%3A%22A%20drag%20value%20kept%20only%20on%20the%20server%20is%20overwritten%20by%20the%20next%20morph%2C%20and%20the%20knob%20jumps%20back%20under%20the%20pointer.%22%7D%2C%7B%22title%22%3A%22Stale%20refusal%22%2C%22detail%22%3A%22A%20remembered%20line%20number%20can%20point%20at%20different%20text%20after%20an%20edit%2C%20and%20writing%20there%20changes%20a%20line%20the%20person%20never%20saw.%22%7D%2C%7B%22title%22%3A%22Panel%20presence%22%2C%22detail%22%3A%22An%20omitted%20panel%20leaves%20the%20reader%20guessing%20whether%20the%20feature%20is%20absent%2C%20broken%20or%20irrelevant%3B%20a%20hidden%20panel%20keeps%20its%20name%2C%20reason%20and%20next%20step%3B%20a%20quiet%20panel%E2%80%A6%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A fallback printing a new state's case name hides the missing decision; the exhaustive match reminds a person to write the label and next action.

<details class="breaks-more">
<summary>more failure modes</summary>

A drag value kept only on the server is overwritten by the next morph, and the knob jumps back under the pointer. Keep the in-flight count in the row's signal.

A remembered line number can point at different text after an edit, and writing there changes a line the person never saw. Compare saved text first and refuse the stale address.

An omitted panel leaves the reader guessing whether the feature is absent, broken or irrelevant; a hidden panel keeps its name, reason and next step; a quiet panel keeps the id a later morph may need.

Area-scaled cells shrink as tests grow: thousands of specks encode duration and hide status. Uniform cells, size floors and scrolling keep each test visible, failures first.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-dashboard-shell` for the shell, `#main` morph and per-tab signals; this page covers controls and panels inside it. Read `SageFs/LiveBindingsTweakView.fs` for row state and stale writes, `SageFs/DashboardPanelContext.fs` for presence, and `SageFs/DashboardFragments.fs` for the rectangle renderers. `sagefs-cohort-seats` applies the same presence rules to cohort history, and `coverage-drill-state` contrasts the packed coverage renderer with the uniform grid.

## try it

Every stale branch returns the same refusal shape, for edited text, a moved expression and a missing one.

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
  <p><em>Figure omitted: Three slips carry an exit code, a passing summary with zero failed and errored tests, and an untouched DemoEnv.Tests directory into one bench that stamps a SuitePassed seal.</em></p>
  <figcaption>The suite slip carries a passing summary with readable counts. The uniform grid keeps counts and reasons readable instead of shrinking cells.</figcaption>
</figure>

The test grid calls the uniform layout and then applies label, duration and height limits. The old area collapse is recorded beside the replacement.

the decisive line is SageFs/DashboardFragments.fs:1569#TestStatusGrid.layout.

```proof
sed -n '1557,1574p' SageFs/DashboardFragments.fs
---
/// Render one legible cell per test: a uniform grid of square chips coloured by
/// status.
///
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
```

</details>
