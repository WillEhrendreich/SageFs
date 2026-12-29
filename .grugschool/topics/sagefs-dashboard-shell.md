---
tier: 4
requires: one-message, effect-edge
concepts: one-morph, browser-state-shell
covers: SageFs/Dashboard.fs, SageFs/DashboardTypes.fs, SageFs/DashboardFragments.fs
already: You know every daemon state change enters as one message and effects stay as data until one edge runs them.
learns: This page reads the dashboard's shell and main region, so you can say what a morph may touch and which browser-owned state sits outside it.
tools: proof, grill, quiz-why, fit-map
---

# the server renders one main region, and the shell keeps the browser's state

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the server renders one main region, and the shell keeps the browser's state" data-config="%5B%7B%22title%22%3A%22One%20morph%22%2C%22detail%22%3A%22The%20server%20builds%20one%20main%20region%20and%20Datastar%20morphs%20that%20region%20into%20place.%22%7D%2C%7B%22title%22%3A%22Browser%20state%20shell%22%2C%22detail%22%3A%22Output-follow%20state%20and%20the%20elapsed%20clock%20live%20in%20the%20shell.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>


## why

`SageFsModel` and `SageFsUpdate` drive the daemon and the retained TUI (`SageFs/SageFsApp.fs:155#unified`).

<figure class="thesis-diagram">
  <img src="art/cadence-b-dock-pin.svg" alt="A server sheet stamps an unpinned collapsed bar and a pinned open pane; a LivePanePinned signal points at the pane the browser keeps.">
  <figcaption>The server stamps both pin answers and one browser signal picks the open pane. The shell keeps its signals outside the region a morph replaces.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

The web dashboard is a separate server-rendered reader: `DashboardQueries` selects per-session facts, the server renders `#main`, and the browser runs Datastar signals and expressions (`SageFs/DashboardTypes.fs:1469#GetActiveSessionId`, `SageFs/Dashboard.fs:400#DomIds.Main`). No Elm runtime and no component tree runs in the browser, so a change to the loop's model reaches the page only when a snapshot changes.

The server builds one main region and Datastar morphs that region into place. The shell carries the scripts, banners and browser-owned signals beside it, declared once out there so no morph can reset them (`SageFs/Dashboard.fs:398#declared`). One render per push keeps the browser's diffing job small, and the signal store, not the markup, decides what a morph may touch.

Output-follow state and the elapsed clock live in the shell (`SageFs/Dashboard.fs:389#OutputPinned`, `SageFs/Dashboard.fs:395#ElapsedClock.attributes`). A `<details>` element stays inside `#main`; the morph preserves its native `open` attribute (`SageFs/DashboardFragments.fs:302#NATIVE`, `SageFs/DashboardFragments.fs:309#morph-safe`). Those are the two different homes for state a morph must not reset, and each has its own proof of survival.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22One%20morph%22%2C%22detail%22%3A%22A%20per-element%20patch%20asks%20the%20server%20to%20track%20one%20more%20target.%22%7D%2C%7B%22title%22%3A%22Browser%20state%20shell%22%2C%22detail%22%3A%22Browser%20state%20placed%20inside%20%23main%20disappears%20on%20a%20morph.%22%7D%2C%7B%22title%22%3A%22Browser%20state%20shell%22%2C%22detail%22%3A%22Open-state%20handled%20as%20a%20bound%20signal%20fights%20a%20real%20summary%20click%3A%20the%20reactive%20bind%20reverts%20the%20just-opened%20panel%20when%20the%20toggle%20writeback%20loses%20the%20race.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A per-element patch asks the server to track one more target.

<details class="breaks-more">
<summary>more failure modes</summary>

A missed target leaves part of the page on an old snapshot. One `#main` render keeps the browser's diffing job small and predictable.

Browser state placed inside `#main` disappears on a morph. A pinned output panel starts following again and an elapsed clock restarts. Keep that state in the shell, declared beside the region the stream replaces.

Open-state handled as a bound signal fights a real summary click: the reactive bind reverts the just-opened panel when the toggle writeback loses the race. Let the native `<details>` own the click and only ask the morph to preserve the `open` attribute. A panel that must start open renders `open` server-side, because its first GET has no morph to preserve.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-loop` first for the model and effect edge that feed the snapshots. This page is the shape every dashboard lesson renders into. `sagefs-session-target` names the session a connection watches, `sagefs-route-refusal` refuses an unnamed mutation, `sagefs-encoding-sinks` moves outside text across the render, `sagefs-theme-vars` repaints, and `sagefs-workflow-payload` sends a pick.

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three client slips feed one daemon in the centre, with three workers beneath it and an isolated FSI host behind a process boundary; dotted lines carry snapshots back to the clients.">
  <figcaption>The dashboard is one of the clients that read the daemon through HTTP and snapshots.</figcaption>
</figure>

## try it

The shell declares the browser's own state outside the one node the stream morphs.

the decisive line is SageFs/Dashboard.fs:400#DomIds.Main.

```proof
sed -n '385,401p' SageFs/Dashboard.fs
---
                // Chat-style output following (see `OutputFollow`). The browser's
                // own state lives here, outside #main, so no morph resets it;
                // the server's feed signals are seeded here too and then
                // re-rendered onto #output-panel by every push.
                Ds.signal (Signals.OutputPinned, true); Ds.signal (Signals.OutputSeenEvals, 0); Ds.signal (Signals.OutputFollowSession, ""); Ds.signal (Signals.OutputScrollTop, 0); Ds.signal (Signals.OutputScrollHeight, 0);
                Ds.signal (Signals.OutputFeedSession, ""); Ds.signal (Signals.OutputFeedEvals, 0); Ds.signal (Signals.OutputFeedRev, 0) ] []
      // What the page believes about the daemon, and the two banners that say it. See `DashboardConnection`.
      Elem.div (DashboardConnection.monitorAttributes version) []
      // The browser's own clock, which every "up 5m" / "last: 3m ago" label counts against. Out here
      // so no morph of #main can reset it; the server renders only the moments (see `ElapsedClock`).
      Elem.div ElapsedClock.attributes []
      DashboardConnection.hardBanner ()
      DashboardConnection.softBanner ()
      // The dock's own signals (filter, pins, the pane pin), declared once out here so no morph can reset them.
      Elem.div LiveBindingsDock.DockSignals.initial []
      Elem.div [ Attr.id DomIds.Main ] [ initialContent ]
      // A notice for the first paint (`renderLanding` says why it fell back). Out here beside #main, so the stream's morph of
```

<figure class="thesis-diagram">
  <img src="art/diagram-daemon-worker.svg" alt="Three clients connect by HTTP to one daemon; per-session workers sit beneath it and an isolated FSI host sits behind a process boundary, with dashed roads carrying snapshots back.">
  <figcaption>The dashed roads carry HTTP and SSE snapshots from the daemon to each client. The dashboard is one of those clients.</figcaption>
</figure>

Open state is owned by the native element, and the morph keeps the attribute instead of a signal.

the decisive line is SageFs/DashboardFragments.fs:312#defaultOpenSignals.Contains.

```proof
sed -n '297,315p' SageFs/DashboardFragments.fs
---
  // Every collapsible panel gets a stable DOM id (the Datastar way — things are
  // targetable). Callers may pass their own id; otherwise derive one from the
  // signal name so no panel renders id-less.
  let hasId = attrs |> List.exists (function KeyValueAttr("id", _) -> true | _ -> false)
  let idAttr = if hasId then [] else [ Attr.id signalName ]
  // Open state is owned by the NATIVE <details> element and preserved across the
  // ~1s SSE-fallback morph by `data-preserve-attr="open"`. The previous
  // `data-attr:open="$sig"` + `data-on:toggle` pair fought a real summary click:
  // the reactive open<-signal bind reverted the just-opened panel (the signal
  // stayed false because the toggle-writeback lost the race), so with panels
  // collapsed-by-default a click could not open them at all. Letting native
  // <details> own the click and only asking morph to keep the `open` attribute
  // makes the panels reliably clickable AND morph-safe. Panels that must start
  // open render `open` server-side (their first GET has no morph to preserve).
  let openAttr =
    match defaultOpenSignals.Contains signalName with
    | true -> [ Attr.create "open" "" ]
    | false -> []
  Elem.details
```

</details>
