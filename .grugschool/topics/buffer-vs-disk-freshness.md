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

<figure class="toy-figure" data-concepts="unsaved-buffer-evaluation, disk-staleness-reading, last-good-buffer-state">
<div class="toy" data-toy="trace-model" data-model="buffer-vs-disk-freshness" data-title="Which text did the session evaluate?"></div>
<figcaption>Change the evaluation source, disk verdict and failed-eval path. The buffer hash and the disk probe answer different questions.</figcaption>
</figure>

## why

Editor text and disk state answer separate questions.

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
caption: One path binds the exact buffer bytes; the disk probe reads write times.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

`EvalLiveTestFile` carries the editor's content through the same file transform as an on-disk reload (SageFs.Core/WorkerProtocol.fs:391#EvalMode.File). It keeps the path for identity and leaves the disk untouched (SageFs.Core/WorkerProtocol.fs:396#identity). The worker can test code that the person has not saved yet.

`SourceStateProbe.probe` reads source and output write times to judge whether the disk is ahead of the loaded build (SageFs/SourceStateProbe.fs:93#runs). `SourceState.decide` turns that evidence into `InSync`, `Stale`, `Rebuilding` or `Unknown` (SageFs.Core/Features/SourceState.fs:149#decide). A run can use fresh buffer text while its source verdict says the build is stale.

A failed buffer eval keeps the last good view. The worker leaves both dynamic slots and the compilation cache untouched when parsing or evaluation fails (SageFs.Host/WorkerMain.fs:359#FAIL, SageFs.Host/WorkerMain.fs:410#slots). A broken intermediate keystroke cannot erase a useful test result.

</details>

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
