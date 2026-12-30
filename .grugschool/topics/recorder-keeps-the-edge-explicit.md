---
tier: 3
concepts: standalone-tool, injected-effects, skipped-beats, exception-boundary, browser-evidence-contract
covers: SageFs.Demos/Program.fs, SageFs.Demos/Domain.fs, SageFs.Demos/Actors/Dashboard.fs, SageFs.Demos/SageFs.Demos.fsproj
already: You know the demo recorder drives a real browser and a running daemon over HTTP.
learns: This page reads the recorder's boundaries, so you can say what its effects inject, when a beat is skipped rather than failed, and what browser evidence a claim needs.
tools: proof, grill, quiz-why
---

# the recorder keeps its domain pure and its edges explicit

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
caption: A message enters a pure update press, and its effect parcel reaches a plate of worker, session and watcher calls.
```

<figure class="toy-figure" data-concepts="standalone-tool, injected-effects, skipped-beats, exception-boundary, browser-evidence-contract">
<div class="toy" data-toy="trace-model" data-model="recorder-edge" data-title="What stays pure and what reaches the browser edge?"></div>
<figcaption>Move the dependency, effect source, beat outcome and browser wait. A skipped beat stays visible; a thrown exception becomes a failed step.</figcaption>
</figure>

## why

The demo recorder talks to a running daemon through HTTP and drives browsers through Playwright.

```diagram
kind: flow
tag: hygiene
title: decide from facts before touching a disk
sub: a decision from facts, a confirmation for one plan, and a path that stays put
node: cream | facts at the edge | +git status; +process table; +size · owner liveness; decides nothing
node: stone | standingOf | +total · no disk; +same facts, same answer
node: amber | what a standing allows | +Reclaimable: one confirm; +NeedsReview: rescue cmd; +Untouchable: left alone; +unknown: stays shut
node: moss | plan and afterLook | +safeOnly confirms shown id; +identity still same?; +fresh standing reclaimable?
node: rust | Guard inside root | +symlink escapes refused; +operations run last
footer: changed after the plan? skip; never operate.
caption: Facts are gathered at the edge; the planner decides nothing about the machine.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

It stays a standalone tool so its dependency surface remains small (`SageFs.Demos/Program.fs:5#Standalone`). The project file carries `FSharp.Core` and `Microsoft.Playwright` and has no SageFs project reference (`SageFs.Demos/SageFs.Demos.fsproj:13#FSharp.Core`, `SageFs.Demos/SageFs.Demos.fsproj:14#Microsoft.Playwright`).

The domain model takes data and returns data. `DemoRuntime` gathers process spawning, sandbox control, input delivery, Playwright, editor RPC, ffmpeg, the clock and filesystem access into one injected record (`SageFs.Demos/Domain.fs:1090#Spawn`). Planners can be checked without a display, a daemon or a process.

The browser boundary uses live evidence. The dashboard actor waits for `LoadState.Load` and never waits for `NetworkIdle` because its SSE `EventSource` stays open (`SageFs.Demos/Actors/Dashboard.fs:36#NEVER`). It resolves a target through Playwright's live `BoundingBoxAsync()` read (`SageFs.Demos/Actors/Dashboard.fs:75#Resolves`). `PageShows` checks selector presence. A claim about rendered text uses `PageTextContains` (`SageFs.Demos/Domain.fs:711#PageTextContains`).

The record command fails only on a step whose outcome is `Failed`. A beat with no expectation stays `Skipped`, remains visible in the step log and does not fail the record (`SageFs.Demos/Program.fs:92#Skipped`, `SageFs.Demos/Program.fs:95#forall`). The cell agent catches an unhandled exception, writes a Failed step log and returns a nonzero exit (`SageFs.Demos/Program.fs:118#serializeStepLog`).

</details>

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

```diagram
kind: grid
cols: 2
tag: recorder
title: the planner is pure; every side effect sits on one edge
sub: one injected edge, live evidence, and a verdict that names what failed
node: cream | standalone recorder | +FSharp.Core + Playwright; +no SageFs reference; +planner: data in, data out; +a check needs no display, daemon or process
node: stone | DemoRuntime | +Spawn; +Playwright; +input · sandbox; +editor RPC; +ffmpeg · clock; +filesystem
node: moss | live browser evidence | +LoadState.Load: SSE stays open; +BoundingBoxAsync: measure live element; +PageShows: presence only; +PageTextContains: text claim
node: rust | record verdict | +Failed → 1; +Skipped → visible; +no expectation → no fail; +exception writes a Failed step log
footer: evidence not gathered is not claimed.
caption: A browser card reads a live bounding box and separates PageShows presence from PageTextContains text.
```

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
