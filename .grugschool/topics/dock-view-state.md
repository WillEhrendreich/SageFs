---
tier: 4
concepts: signal-owned-pin, id-bound-preserved-classes, mutation-driven-flash, binding-source-filter
covers: SageFs/LiveBindingsDock.fs
already: You know the web dashboard's client-side state lives in Datastar signals.
learns: This page reads the live-bindings dock, so you can say which dock facts the server renders both answers for and which the browser's signal picks.
tools: proof, grill, quiz-why
---

# the dock keeps user state in signals and stable ids

```diagram
kind: flow
tag: dock
title: both answers leave the server; one signal picks
sub: a binding keeps its own id so a morph matches by id, never by slot
node: cream | server render | +PaneState.decide on two facts; +Unpinned → collapsed; +Pinned → open pane; both in first paint
node: amber | browser signal | +LivePanePinned keeps open pane; +filter; +pane; +pin
node: moss | own id, own state | +lb_<hex of name>; +morph matches by id; +never by slot position
footer: server facts, browser signals and one id per element preserve the dock.
caption: The server draws both pin answers; the browser signal picks one.
```

<figure class="toy-figure" data-concepts="signal-owned-pin, id-bound-preserved-classes, mutation-driven-flash, binding-source-filter">
<div class="toy" data-toy="trace-model" data-model="dock-view-state" data-title="Which dock state lives in the browser?"></div>
<figcaption>Change the pin owner, class identity, flash trigger and source filter. The browser signal selects what the server rendered in both forms.</figcaption>
</figure>

## why

a preserved class belongs to the element that owns it.

```diagram
kind: flow
tag: dashboard
title: one region morphs; the shell keeps browser state
sub: shell state sits outside #main; native open state stays inside
node: cream | shell: browser state | +connection monitor · banners; +OutputPinned; +elapsed clock; +dock filter and pins; +declared once, outside #main
node: moss | #main region | +server-rendered snapshot; +one render per push; +SSE push morphs this region only; +browser keeps one diff job
node: amber | native <details> | +open → summary; +data-preserve-attr: open; +bound signal reverts the click
footer: a morph never resets shell signals; open state remains the element own.
caption: One region morphs while the shell keeps the browser-owned pin state.
```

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

```diagram
kind: flow
tag: loop
title: one message changes state; effects cross one edge
sub: one SageFsMsg enters a pure update press; one Effect parcel reaches the edge
node: cream | SageFsMsg | +one envelope; +no direct field writes
node: amber | SageFsUpdate | +pure press; +reads message and model
node: moss | output | +new model state; +Effect (data)
node: stone | EffectDeps | +worker; +session ops; +watcher; +reply → msg
note: cycle owned by discovery · bounded while a run streams · source hashes exact buffer text to a blob id
footer: state changes in the pure core; effects leave through one injected edge.
caption: Datastar signals sit outside the message and belong to the browser. The observer reads the preview the server sent before it was replaced.
```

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
