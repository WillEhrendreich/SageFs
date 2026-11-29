---
tier: 4
concepts: signal-owned-pin, id-bound-preserved-classes, mutation-driven-flash, binding-source-filter
covers: SageFs/LiveBindingsDock.fs
already: You know the web dashboard's client-side state lives in Datastar signals.
learns: This page reads the live-bindings dock, so you can say which dock facts the server renders both answers for and which the browser's signal picks.
tools: proof, grill, quiz-why
---

# the dock keeps user state in signals and stable ids

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A server sheet stamps an unpinned collapsed bar and a pinned open pane; a LivePanePinned signal points at the open pane. A binding keeps its own id, and a magnifier shows a changed preview value flashing under a mutation observer.">
  <figcaption>The server draws both pin answers; the browser signal picks one.</figcaption>
</figure>

## why

the server knows the session facts. the browser owns the filter, pins and folded state. the dock renders what PaneState.decide says, then lets Datastar signals choose the client-owned parts (SageFs/LiveBindingsDock.fs:3#DockPanes.PaneState.decide). a pin has two possible server answers, so the server renders both and the signal picks one (SageFs/LiveBindingsDock.fs:5#renders). the first GET paint and the later SSE stream then agree.

the decisive line is SageFs/LiveBindingsDock.fs:1139#Unpinned.

```proof
sed -n '1139,1153p' SageFs/LiveBindingsDock.fs
---
      Pin = Unpinned }

  let shell (children: XmlNode list) = Elem.div [ Attr.id DockIds.Dock; Attr.class' "live-dock" ] children

  let liveBindings =
    match PaneState.decide facts DockPane.LiveBindings
    | PaneOpen because -> [ renderPaneWithRemedy remedy look controls tweaks sessionId source because ShownAlways ]
    | PaneCollapsed why ->
      match CollapsedBecause.pin why with
      | PinNotOffered -> [ renderCollapsedBar why ShownAlways ]
      | PinOffered ->
        match PaneState.decide { facts with Pin = Pinned } DockPane.LiveBindings
        | PaneOpen pinnedBecause ->
          [ renderCollapsedBar why ShownUnlessPinned; renderPaneWithRemedy remedy look controls tweaks sessionId source pinnedBecause ShownOnlyWhilePinned ]
        | PaneCollapsed _ -> [ renderCollapsedBar why ShownAlways ]
```

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A binding carries an id made from lb and hex digits; a magnifier shows a changed preview value flashing under a mutation observer.">
  <figcaption>Each binding carries its own id, so a preserved class follows that id through the morph.</figcaption>
</figure>

a preserved class belongs to the element that owns it. DockIds.binding gives each top-level binding an id derived from its name, and signalClasses tells the morph to preserve class (SageFs/LiveBindingsDock.fs:78#lb_, SageFs/LiveBindingsDock.fs:323#pins). position matching can carry a preserved class from whatever occupied the slot before, so the id is part of the state contract (SageFs/LiveBindingsDock.fs:77#position).

the decisive line is SageFs/LiveBindingsDock.fs:78#lb_.

```proof
sed -n '76,79p' SageFs/LiveBindingsDock.fs
---
  /// Every element the morph keeps client-owned attributes on has an id of its own, so the morph matches it by id and never
  /// by position: matched by position, a preserved `class` would be carried from whatever stood in that slot before.
  let binding (name: string) : string = sprintf "lb_%s" (Convert.ToHexStringLower(Text.Encoding.UTF8.GetBytes name))
  let bindingPin (name: string) : string = sprintf "lbp_%s" (Convert.ToHexStringLower(Text.Encoding.UTF8.GetBytes name))
```

followPin applies the same rule to the pane. it writes the initial class on the server, binds the hidden class to LivePanePinned, and preserves class through each morph (SageFs/LiveBindingsDock.fs:416#step). the pin button also preserves class and aria-pressed, so its visible state and its accessible name follow the signal (SageFs/LiveBindingsDock.fs:398#undoes).

a changed value flashes from the browser's mutation record. flashScript watches replaced text under the dock and starts a Web Animations underline (SageFs/LiveBindingsDock.fs:1190#MutationObserver). a class-driven animation would collide with the morph's class ownership, and polling would spend work when nothing changed (SageFs/LiveBindingsDock.fs:1182#API).

the watch window counts user bindings. names beginning _SageFs belong to the tooling, so ofWalked removes them before presence is counted (SageFs/LiveBindingsDock.fs:101#name.StartsWith, SageFs/LiveBindingsDock.fs:105#binding.Name).

these windows prove the render branches, the identity rule and the change signal. they do not claim a full browser accessibility audit.

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="A live binding row takes its label, tone and sentence from one exhaustive match; panel presence has Shown, Hidden and Quiet cutouts, and Quiet keeps an empty node with a stable id.">
  <figcaption>The hidden and quiet cutouts keep a stable node. A rendered guess or a positional class breaks that contract.</figcaption>
</figure>

## what breaks

rendering one pin answer on the server makes the first paint guess the browser's state. a later SSE push can then undo the user's pin. both answers exist so the signal has the same two facts in either render path (SageFs/LiveBindingsDock.fs:6#GET).

preserving class without a stable id moves state by document position. a filter class can land on a different binding after rows change. the dock test checks an id on every element that preserves class (SageFs.Tests/LiveBindingsDockTests.fs:211#owns).

letting the morph own the flash class cuts the animation short. polling for changes adds a timer and can miss the exact replaced node. the mutation observer sees the text change the browser actually received (SageFs/LiveBindingsDock.fs:1180#mutation).

counting _SageFsHotReload and _SageFsCompExpr as user values makes an empty watch window look occupied. ofWalked filters the infrastructure prefix before BindingsSource.presence reads the list (SageFs/LiveBindingsDock.fs:101#name.StartsWith).

opening AppOutputView here makes renderCollapsedBar resolve to the other pane's function. the app-output call stays qualified (SageFs/LiveBindingsDock.fs:1156#make).

## where it fits

read `session-seam` first for the snapshot that feeds this dock. then read LiveBindingsDock.fs from DockSignals and DockIds through signalClasses, followPin, renderDockWithRemedy and flashScript. `hygiene-decisions` shows the same boundary in the backend: facts produce a decision, and the caller owns the effects.

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A mutation observer flashes a changed preview value with a short underline beside the signal that holds the pinned pane.">
  <figcaption>The observer catches the replaced preview value the browser received. A timer polls on its own schedule.</figcaption>
</figure>

## try it

1. set a filter and pin one binding, then push a new snapshot.
2. find the binding id and the preserved class on that row.
3. replace one preview value and follow the mutation record into preview.animate. a new row does not replay an old change.

the decisive line is SageFs/LiveBindingsDock.fs:1190#MutationObserver.

```proof
sed -n '1185,1201p' SageFs/LiveBindingsDock.fs
---
let flashScript () : XmlNode =
  Elem.script [] [ Text.raw (sprintf """
    (function() {
      var dock = '#%s';
      var cell = '.live-preview';
      new MutationObserver(function(records) {
        records.forEach(function(record) {
          var node = record.type === 'characterData' ? record.target.parentElement : record.target;
          var replaced = record.type === 'characterData' || (record.removedNodes.length > 0 && record.addedNodes.length > 0);
          if (!replaced || !node || !node.closest || !node.closest(dock)) return;
          var preview = node.closest(cell);
          if (!preview || !preview.animate) return;
          var accent = getComputedStyle(document.documentElement).getPropertyValue('--color-info') || '#7fb4ca';
          preview.getAnimations().forEach(function(running) { running.cancel(); });
          preview.animate([{ boxShadow: 'inset 0 -0.2em 0 0 ' + accent }, { boxShadow: 'inset 0 -0.2em 0 0 transparent' }], { duration: 1000, easing: 'ease-out' });
        });
      }).observe(document.body, { subtree: true, childList: true, characterData: true });
```

the decisive line is SageFs/LiveBindingsDock.fs:101#name.StartsWith.

```proof
sed -n '97,106p' SageFs/LiveBindingsDock.fs
---
  /// The prefix of the names the tooling binds in every session (`_SageFsHotReload`, `_SageFsCompExpr`). They are not the
  /// user's bindings, so they are not on the watch window and not in its count.
  let [<Literal>] InfrastructurePrefix = "_SageFs"

  let isInfrastructure (name: string) : bool = name.StartsWith(InfrastructurePrefix, StringComparison.Ordinal)

  /// The walked values of a session, without the tooling's own bindings.
  let ofWalked (view: LiveBindingsPane.PaneView) : BindingsSource =
    let own = view.Snapshot.Bindings |> List.filter (fun binding -> not (isInfrastructure binding.Name))
    WalkedBindings { view with Snapshot = { view.Snapshot with Bindings = own } }
```
