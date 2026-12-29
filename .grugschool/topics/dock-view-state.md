---
tier: 4
concepts: signal-owned-pin, id-bound-preserved-classes, mutation-driven-flash, binding-source-filter
covers: SageFs/LiveBindingsDock.fs
already: You know the web dashboard's client-side state lives in Datastar signals.
learns: This page reads the live-bindings dock, so you can say which dock facts the server renders both answers for and which the browser's signal picks.
tools: proof, grill, quiz-why
---

# the dock keeps user state in signals and stable ids

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the dock keeps user state in signals and stable ids" data-config="%5B%7B%22title%22%3A%22Signal%20owned%20pin%22%2C%22detail%22%3A%22followPin%20applies%20the%20same%20rule%20to%20the%20pane.%22%7D%2C%7B%22title%22%3A%22Id%20bound%20preserved%20classes%22%2C%22detail%22%3A%22a%20preserved%20class%20belongs%20to%20the%20element%20that%20owns%20it.%22%7D%2C%7B%22title%22%3A%22Mutation%20driven%20flash%22%2C%22detail%22%3A%22a%20changed%20value%20flashes%20from%20the%20browser's%20mutation%20record.%22%7D%2C%7B%22title%22%3A%22Binding%20source%20filter%22%2C%22detail%22%3A%22the%20watch%20window%20counts%20user%20bindings.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A server sheet stamps an unpinned collapsed bar and a pinned open pane; a LivePanePinned signal points at the open pane. A binding keeps its own id, and a magnifier shows a changed preview value flashing under a mutation observer.">
  <figcaption>The server draws both pin answers; the browser signal picks one.</figcaption>
</figure>

## why

a preserved class belongs to the element that owns it.

<figure class="thesis-diagram">
  <img src="art/cadence-b-shell-morph.svg" alt="One region morphs by SSE push while the dashboard shell keeps browser-owned signals and banners outside the replaced region.">
  <figcaption>One region morphs while the shell keeps the browser-owned pin state.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

DockIds.binding gives each top-level binding an id derived from its name, and signalClasses tells the morph to preserve class (SageFs/LiveBindingsDock.fs:79#lb_, SageFs/LiveBindingsDock.fs:324#pins). position matching can carry a preserved class from whatever occupied the slot before, so the id is part of the state contract (SageFs/LiveBindingsDock.fs:78#position).

the server knows the session facts. the browser owns the filter, pins and folded state. the dock renders what PaneState.decide says, then lets Datastar signals choose the client-owned parts (SageFs/LiveBindingsDock.fs:3#DockPanes.PaneState.decide). a pin has two possible server answers, so the server renders both and the signal picks one (SageFs/LiveBindingsDock.fs:5#renders). the first GET paint and the later SSE stream then agree.
---
the decisive line is SageFs/LiveBindingsDock.fs:1121#Unpinned.

```proof
sed -n '1114,1129p' SageFs/LiveBindingsDock.fs
---
    | Some pane -> AppOutputPresence.ofCount (SageFs.Server.AppOutputPane.AppOutputBuffer.count pane.Buffer)
    | None -> AppOutputPresence.NoAppOutput

  let facts : PaneFacts =
    { Session = session
      Bindings = BindingsSource.presence source
      AppOutput = appPresence
      Pin = Unpinned }

  let shell (children: XmlNode list) = Elem.div [ Attr.id DockIds.Dock; Attr.class' "live-dock" ] children

  // Splitter between the two panes. It writes the live-bindings pane's share of the dock, so each pane
  // gets its own size instead of one height for the pair. The panes stay stacked in both layouts — moving
  // app output beside the transcript moves the whole dock — so the drag is vertical always.
  let paneSplitter =
    Elem.div [
```

the decisive line is SageFs/LiveBindingsDock.fs:79#lb_.

```proof
sed -n '76,79p' SageFs/LiveBindingsDock.fs
---

  /// Every element the morph keeps client-owned attributes on has an id of its own, so the morph matches it by id and never
  /// by position: matched by position, a preserved `class` would be carried from whatever stood in that slot before.
  let binding (name: string) : string = sprintf "lb_%s" (Convert.ToHexStringLower(Text.Encoding.UTF8.GetBytes name))
```

followPin applies the same rule to the pane. it writes the initial class on the server, binds the hidden class to LivePanePinned, and preserves class through each morph (SageFs/LiveBindingsDock.fs:417#step). the pin button also preserves class and aria-pressed, so its visible state and its accessible name follow the signal (SageFs/LiveBindingsDock.fs:399#undoes).

a changed value flashes from the browser's mutation record. flashScript watches replaced text under the dock and starts a Web Animations underline (SageFs/LiveBindingsDock.fs:1193#MutationObserver). a class-driven animation would collide with the morph's class ownership, and polling would spend work when nothing changed (SageFs/LiveBindingsDock.fs:1185#API).

the watch window counts user bindings. names beginning _SageFs belong to the tooling, so ofWalked removes them before presence is counted (SageFs/LiveBindingsDock.fs:102#name.StartsWith, SageFs/LiveBindingsDock.fs:106#binding.Name).

these windows prove the render branches, the identity rule and the change signal. they do not claim a full browser accessibility audit.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Signal%20owned%20pin%22%2C%22detail%22%3A%22rendering%20one%20pin%20answer%20on%20the%20server%20makes%20the%20first%20paint%20guess%20the%20browser's%20state.%22%7D%2C%7B%22title%22%3A%22Id%20bound%20preserved%20classes%22%2C%22detail%22%3A%22preserving%20class%20without%20a%20stable%20id%20moves%20state%20by%20document%20position.%22%7D%2C%7B%22title%22%3A%22Mutation%20driven%20flash%22%2C%22detail%22%3A%22letting%20the%20morph%20own%20the%20flash%20class%20cuts%20the%20animation%20short.%22%7D%2C%7B%22title%22%3A%22Binding%20source%20filter%22%2C%22detail%22%3A%22counting%20_SageFsHotReload%20and%20_SageFsCompExpr%20as%20user%20values%20makes%20an%20empty%20watch%20window%20look%20occupied.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

rendering one pin answer on the server makes the first paint guess the browser's state.

<details class="breaks-more">
<summary>more failure modes</summary>

a later SSE push can then undo the user's pin. both answers exist so the signal has the same two facts in either render path (SageFs/LiveBindingsDock.fs:6#GET).

preserving class without a stable id moves state by document position. a filter class can land on a different binding after rows change. the dock test checks an id on every element that preserves class (SageFs.Tests/LiveBindingsDockTests.fs:211#owns).

letting the morph own the flash class cuts the animation short. polling for changes adds a timer and can miss the exact replaced node. the mutation observer sees the text change the browser actually received (SageFs/LiveBindingsDock.fs:1183#mutation).

counting _SageFsHotReload and _SageFsCompExpr as user values makes an empty watch window look occupied. ofWalked filters the infrastructure prefix before BindingsSource.presence reads the list (SageFs/LiveBindingsDock.fs:102#name.StartsWith).

opening AppOutputView here makes renderCollapsedBar resolve to the other pane's function. the app-output call stays qualified (SageFs/LiveBindingsDock.fs:1159#make).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="One message enters a pure update press and leaves as state and an effect parcel; Datastar signals for viewing, pin and drill sit on a dotted path outside the message.">
  <figcaption>Datastar signals sit outside the message and belong to the browser. The observer reads the preview the server sent before it was replaced.</figcaption>
</figure>

Read `session-seam` for the snapshot this dock consumes, then LiveBindingsDock.fs from DockSignals and DockIds through signalClasses, followPin and flashScript.

## try it

1. set a filter, pin a binding, push a snapshot.
2. find the binding id and the preserved class on that row.
3. replace one preview value and follow the mutation record into preview.animate.

the decisive line is SageFs/LiveBindingsDock.fs:1193#MutationObserver.

```proof
sed -n '1185,1201p' SageFs/LiveBindingsDock.fs
---
/// own colours (and the dim words beside it) on a light band, where they could not be read. It uses the Web Animations API, not a class, because the morph owns `class` and
/// would cut a class-driven animation short. A value that is merely added (a new row) does not flash, and a reload does not
/// replay old changes.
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
```

the decisive line is SageFs/LiveBindingsDock.fs:102#name.StartsWith.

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
```

</details>
