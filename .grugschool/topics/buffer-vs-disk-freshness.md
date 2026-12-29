---
tier: 4
requires: daemon-worker-model, watcher-single-owner
concepts: unsaved-buffer-evaluation, disk-staleness-reading, last-good-buffer-state
covers: SageFs.Core/WorkerProtocol.fs, SageFs.Host/WorkerMain.fs, SageFs/SourceStateProbe.fs, SageFs.Core/Features/SourceState.fs
already: You know each session has its own worker and that one mailbox owns the file watcher.
learns: This page reads the buffer and source-state paths, so you can say what an unsaved buffer evaluation uses, what the disk verdict reads, and what a failed eval leaves untouched.
tools: proof, grill, quiz-why, fit-map
---

# buffer text and disk freshness answer different questions

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="buffer text and disk freshness answer different questions" data-config="%5B%7B%22title%22%3A%22Unsaved%20buffer%20evaluation%22%2C%22detail%22%3A%22A%20failed%20buffer%20eval%20keeps%20the%20last%20good%20view.%22%7D%2C%7B%22title%22%3A%22Disk%20staleness%20reading%22%2C%22detail%22%3A%22Editor%20text%20and%20disk%20state%20answer%20separate%20questions.%22%7D%2C%7B%22title%22%3A%22Last%20good%20buffer%20state%22%2C%22detail%22%3A%22A%20failed%20buffer%20eval%20keeps%20the%20last%20good%20view.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Editor text and disk state answer separate questions.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="A message enters a pure update press; a side path carries browser signals, and a bounded summary sack keeps counts while a source-bound tag hashes the exact buffer bytes.">
  <figcaption>One path binds the exact buffer bytes; the disk probe reads write times.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`EvalLiveTestFile` carries the editor's content through the same file transform as an on-disk reload (SageFs.Core/WorkerProtocol.fs:391#EvalMode.File). It keeps the path for identity and leaves the disk untouched (SageFs.Core/WorkerProtocol.fs:396#identity). The worker can test code that the person has not saved yet.

`SourceStateProbe.probe` reads source and output write times to judge whether the disk is ahead of the loaded build (SageFs/SourceStateProbe.fs:93#runs). `SourceState.decide` turns that evidence into `InSync`, `Stale`, `Rebuilding` or `Unknown` (SageFs.Core/Features/SourceState.fs:149#decide). A run can use fresh buffer text while its source verdict says the build is stale.

A failed buffer eval keeps the last good view. The worker leaves both dynamic slots and the compilation cache untouched when parsing or evaluation fails (SageFs.Host/WorkerMain.fs:359#FAIL, SageFs.Host/WorkerMain.fs:410#slots). A broken intermediate keystroke cannot erase a useful test result.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Disk%20staleness%20reading%22%2C%22detail%22%3A%22Reading%20the%20disk%20inside%20EvalLiveTestFile%20throws%20away%20unsaved%20text.%22%7D%2C%7B%22title%22%3A%22Unsaved%20buffer%20evaluation%22%2C%22detail%22%3A%22Treating%20buffer%20success%20as%20disk%20freshness%20calls%20a%20stale%20build%20green.%22%7D%2C%7B%22title%22%3A%22Last%20good%20buffer%20state%22%2C%22detail%22%3A%22Committing%20discovery%20after%20a%20failed%20eval%20replaces%20a%20good%20test%20view%20with%20half%20a%20compile.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Reading the disk inside `EvalLiveTestFile` throws away unsaved text.

<details class="breaks-more">
<summary>more failure modes</summary>

The worker then tests the saved file instead of the buffer the editor sent.

Treating buffer success as disk freshness calls a stale build green. The test result and the source verdict can disagree because they measure different inputs.

Committing discovery after a failed eval replaces a good test view with half a compile. The next run can call a disposed dynamic slot or lose a test that still works.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs.Core/WorkerProtocol.fs first, then the worker handler in SageFs.Host/WorkerMain.fs and the disk probe in SageFs/SourceStateProbe.fs. Grug reads `watcher-mailbox` for the event path that supplies on-disk content. `mcp-bridge-and-test-contracts` shows how `run_tests` carries the separate source verdict in its receipt.

## try it

Open a test file and change one assertion without saving. Send the buffer to `EvalLiveTestFile`. The worker evaluates the supplied text and keeps the file on disk unchanged. Ask for the session source state next. The probe reads disk timestamps and can still report that the build is behind the saved files.

The decisive line is SageFs.Host/WorkerMain.fs:391#cacheState.FileCache.

```proof
grep -n "let evalLiveTestFile" SageFs.Host/WorkerMain.fs
---
385:  let evalLiveTestFile (filePath: string) (content: string)
```

The build widens the handler to the parse and preprocess calls. Both receive the supplied `content`. Then open `SourceStateProbe.probe` and follow its disk reads.

</details>
