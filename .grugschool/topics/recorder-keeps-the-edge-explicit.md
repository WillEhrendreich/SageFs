---
tier: 3
concepts: standalone-tool, injected-effects, skipped-beats, exception-boundary, browser-evidence-contract
covers: SageFs.Demos/Program.fs, SageFs.Demos/Domain.fs, SageFs.Demos/Actors/Dashboard.fs, SageFs.Demos/SageFs.Demos.fsproj
already: You know the demo recorder drives a real browser and a running daemon over HTTP.
learns: This page reads the recorder's boundaries, so you can say what its effects inject, when a beat is skipped rather than failed, and what browser evidence a claim needs.
tools: proof, grill, quiz-why
---

# the recorder keeps its domain pure and its edges explicit

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the recorder keeps its domain pure and its edges explicit" data-config="%5B%7B%22title%22%3A%22Standalone%20tool%22%2C%22detail%22%3A%22The%20demo%20recorder%20talks%20to%20a%20running%20daemon%20through%20HTTP%20and%20drives%20browsers%20through%20Playwright.%22%7D%2C%7B%22title%22%3A%22Injected%20effects%22%2C%22detail%22%3A%22The%20domain%20model%20takes%20data%20and%20returns%20data.%22%7D%2C%7B%22title%22%3A%22Skipped%20beats%22%2C%22detail%22%3A%22The%20browser%20boundary%20uses%20live%20evidence.%22%7D%2C%7B%22title%22%3A%22Exception%20boundary%22%2C%22detail%22%3A%22The%20browser%20boundary%20uses%20live%20evidence.%22%7D%2C%7B%22title%22%3A%22Browser%20evidence%20contract%22%2C%22detail%22%3A%22The%20browser%20boundary%20uses%20live%20evidence.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="One SageFsMsg envelope enters a pure SageFsUpdate press, which emits state and an Effect parcel to a plate of worker, session and watcher calls.">
  <figcaption>A message enters a pure update press, and its effect parcel reaches a plate of worker, session and watcher calls.</figcaption>
</figure>

## why

The demo recorder talks to a running daemon through HTTP and drives browsers through Playwright.

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="Facts are gathered at the edge from git status, the process table and size and owner liveness; the gatherer decides nothing.">
  <figcaption>Facts are gathered at the edge; the planner decides nothing about the machine.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

It stays a standalone tool so its dependency surface remains small (`SageFs.Demos/Program.fs:5#Standalone`). The project file carries `FSharp.Core` and `Microsoft.Playwright` and has no SageFs project reference (`SageFs.Demos/SageFs.Demos.fsproj:13#FSharp.Core`, `SageFs.Demos/SageFs.Demos.fsproj:14#Microsoft.Playwright`).

The domain model takes data and returns data. `DemoRuntime` gathers process spawning, sandbox control, input delivery, Playwright, editor RPC, ffmpeg, the clock and filesystem access into one injected record (`SageFs.Demos/Domain.fs:1090#Spawn`). Planners can be checked without a display, a daemon or a process.

The browser boundary uses live evidence. The dashboard actor waits for `LoadState.Load` and never waits for `NetworkIdle` because its SSE `EventSource` stays open (`SageFs.Demos/Actors/Dashboard.fs:36#NEVER`). It resolves a target through Playwright's live `BoundingBoxAsync()` read (`SageFs.Demos/Actors/Dashboard.fs:75#Resolves`). `PageShows` checks selector presence. A claim about rendered text uses `PageTextContains` (`SageFs.Demos/Domain.fs:711#PageTextContains`).

The record command fails only on a step whose outcome is `Failed`. A beat with no expectation stays `Skipped`, remains visible in the step log and does not fail the record (`SageFs.Demos/Program.fs:92#Skipped`, `SageFs.Demos/Program.fs:95#forall`). The cell agent catches an unhandled exception, writes a Failed step log and returns a nonzero exit (`SageFs.Demos/Program.fs:118#serializeStepLog`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Standalone%20tool%22%2C%22detail%22%3A%22Adding%20a%20SageFs.Core%20reference%20couples%20the%20recorder%20to%20the%20host%20closure%20that%20this%20design%20avoids.%22%7D%2C%7B%22title%22%3A%22Injected%20effects%22%2C%22detail%22%3A%22The%20demo%20recorder%20talks%20to%20a%20running%20daemon%20through%20HTTP%20and%20drives%20browsers%20through%20Playwright.%22%7D%2C%7B%22title%22%3A%22Skipped%20beats%22%2C%22detail%22%3A%22The%20demo%20recorder%20talks%20to%20a%20running%20daemon%20through%20HTTP%20and%20drives%20browsers%20through%20Playwright.%22%7D%2C%7B%22title%22%3A%22Exception%20boundary%22%2C%22detail%22%3A%22The%20browser%20boundary%20uses%20live%20evidence.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Adding a SageFs.Core reference couples the recorder to the host closure that this design avoids.

<details class="breaks-more">
<summary>more failure modes</summary>

Calling a process or reading a file inside a planner makes a pure check depend on the machine. `NetworkIdle` times out while the dashboard's SSE stream remains open. Guessed coordinates can miss the live element. `PageShows` can pass before an eval result appears because it proves presence rather than text. Counting `Skipped` as a pass claims evidence that the beat never gathered. Counting it as a failure punishes a missing expectation. Letting an exception escape the cell agent loses the step log that explains where the record stopped.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `SageFs.Demos/SageFs.Demos.fsproj` for the dependency boundary, `SageFs.Demos/Domain.fs` for the injected effects and expectation vocabulary, then `SageFs.Demos/Actors/Dashboard.fs` for the live browser wait and geometry. Read `SageFs.Demos/Program.fs` for result and exception handling. `cohort-gate-proves-a-negative` shows a demo that uses real daemon responses as evidence. `sandbox-tripwire-and-version-skew` covers the separate lemming sandbox and its stated limits.


## try it

The first proof opens the record verdict. It rejects Failed steps while leaving Skipped steps visible.

the decisive line is `SageFs.Demos/Program.fs:92#Skipped`.

```proof
grep -n 'let private runRecord' SageFs.Demos/Program.fs
---
54:let private runRecord (scenarioIdArg: string option) : int =
```

The second proof opens the injected edge. Each field names a side effect that the pure domain receives rather than starts.

the decisive line is `SageFs.Demos/Domain.fs:1090#Spawn`.

```proof
grep -n 'type Freshness' SageFs.Demos/Domain.fs
---
1067:type Freshness =
```

The third proof opens the browser wait. The open SSE stream explains why `Load` is the usable readiness signal.

the decisive line is `SageFs.Demos/Actors/Dashboard.fs:36#NEVER`.

```proof
sed -n '35,39p' SageFs.Demos/Actors/Dashboard.fs
---
/// Launches Chromium `--app=<pageUrl>` placed at `rect`. §4.12: waits on
/// `LoadState.Load`, NEVER `LoadState.NetworkIdle` — the dashboard holds a
/// long-lived SSE `EventSource` open for the life of the page by design, so
/// the network is never idle and `NetworkIdle` would time out on every single
/// scenario that uses this actor (the Phase-0 spike's Stage-4 finding).
```

<figure class="thesis-diagram">
  <img src="art/cadence-b-recorder-edge.svg" alt="A browser card waits for Load, crosses out NetworkIdle, reads a live bounding box and separates PageShows presence from PageTextContains text.">
  <figcaption>A browser card reads a live bounding box and separates PageShows presence from PageTextContains text.</figcaption>
</figure>

The fourth proof opens the coordinate resolver. Playwright measures the element before the recorder turns it into a screen rectangle.

the decisive line is `SageFs.Demos/Actors/Dashboard.fs:75#Resolves`.

```proof
sed -n '75,85p' SageFs.Demos/Actors/Dashboard.fs
---
/// Resolves a `DashboardElement` target to the `ScreenRect` Playwright itself
/// measured. `--app` mode has no browser chrome, so page coordinates equal
/// screen coordinates at the window's placed origin (§4.4, §4.12).
let resolve (handle: Handle) (dashboardId: DashboardId) : Async<ScreenRect option> =
  async {
    let! box = handle.Page.Locator(testIdSelector dashboardId).BoundingBoxAsync() |> Async.AwaitTask

    return
      match box with
      | null -> None
      | b -> Some { X = int b.X; Y = int b.Y; W = int b.Width; H = int b.Height }
```

The fifth proof opens the expectation vocabulary. It separates selector presence from a text-content claim.

the decisive line is `SageFs.Demos/Domain.fs:711#PageTextContains`.

```proof
sed -n '697,711p' SageFs.Demos/Domain.fs
---
[<RequireQualifiedAccess>]
type Expectation =
  | PageShows of DashboardId * Text
  | AppState of AppRunStateCase
  | EditorSaved of SampleFile
  | TestOutcome of TestId * Outcome
  | NvimBufferContains of Text
  | AppOutputChanged of Region
  /// A raw selector's text content contains `text` — the general-purpose
  /// observation `PageShows` cannot express (it only checks a `DashboardId`
  /// selector's PRESENCE, never its text — §9's "session reached Ready", not
  /// just "the card exists", and "the eval result value appeared" both need
  /// a text-content check on an arbitrary selector, not just a data-testid
  /// existence check).
  | PageTextContains of selector: string * text: string
```

</details>
