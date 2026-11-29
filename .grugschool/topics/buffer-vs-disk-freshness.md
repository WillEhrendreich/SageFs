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

## why

Editor text and disk state answer separate questions. `EvalLiveTestFile` carries the editor's content through the same file transform as an on-disk reload (SageFs.Core/WorkerProtocol.fs:391#EvalMode.File). It keeps the path for identity and leaves the disk untouched (SageFs.Core/WorkerProtocol.fs:396#identity). The worker can test code that the person has not saved yet.

`SourceStateProbe.probe` reads source and output write times to judge whether the disk is ahead of the loaded build (SageFs/SourceStateProbe.fs:63#runs). `SourceState.decide` turns that evidence into `InSync`, `Stale`, `Rebuilding` or `Unknown` (SageFs.Core/Features/SourceState.fs:149#decide). A run can use fresh buffer text while its source verdict says the build is stale.

A failed buffer eval keeps the last good view. The worker leaves both dynamic slots and the compilation cache untouched when parsing or evaluation fails (SageFs.Host/WorkerMain.fs:376#FAIL, SageFs.Host/WorkerMain.fs:427#slots). A broken intermediate keystroke cannot erase a useful test result.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="A message enters a pure update press; a side path carries browser signals, and a bounded summary sack keeps counts while a source-bound tag hashes the exact buffer bytes.">
  <figcaption>One path binds the exact buffer bytes; the disk probe reads write times.</figcaption>
</figure>

## what breaks

Reading the disk inside `EvalLiveTestFile` throws away unsaved text. The worker then tests the saved file instead of the buffer the editor sent.

Treating buffer success as disk freshness calls a stale build green. The test result and the source verdict can disagree because they measure different inputs.

Committing discovery after a failed eval replaces a good test view with half a compile. The next run can call a disposed dynamic slot or lose a test that still works.

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="A live binding row maps one state to Shown, Hidden or Quiet, and its write compares the saved text with the file now on disk before refusing a stale address.">
  <figcaption>A write that compares saved text with the file refuses a stale address.</figcaption>
</figure>

## where it fits

Read SageFs.Core/WorkerProtocol.fs first, then the worker handler in SageFs.Host/WorkerMain.fs and the disk probe in SageFs/SourceStateProbe.fs. Grug reads `watcher-mailbox` for the event path that supplies on-disk content. `mcp-bridge-and-test-contracts` shows how `run_tests` carries the separate source verdict in its receipt.

## try it

Open a test file and change one assertion without saving. Send the buffer to `EvalLiveTestFile`. The worker evaluates the supplied text and keeps the file on disk unchanged. Ask for the session source state next. The probe reads disk timestamps and can still report that the build is behind the saved files.

The decisive line is SageFs.Host/WorkerMain.fs:408#cacheState.FileCache.

```proof
grep -n "let evalLiveTestFile" SageFs.Host/WorkerMain.fs
---
402:  let evalLiveTestFile (filePath: string) (content: string)
```

The build widens the handler to the parse and preprocess calls. Both receive the supplied `content`. Then open `SourceStateProbe.probe` and follow its disk reads.
