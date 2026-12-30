---
tier: 4
requires: daemon-worker-model
concepts: watcher-single-owner, directory-claim-attribution, watcher-edge-bounds
covers: SageFs.Core/LiveTestWatcherCore.fs, SageFs/DaemonMode.fs, SageFs.Core/Timeouts.fs
already: You know each session has its own worker and the daemon receives file events from a watcher.
learns: This page reads the watcher mailbox, so you can say why one owner holds the watcher state, how a directory claim attributes a reload, and where the watcher's bounds sit.
tools: proof, grill, quiz-why, fit-map
---

# one mailbox owns every live-test file watch

<figure class="toy-figure" data-concepts="watcher-single-owner, directory-claim-attribution, watcher-edge-bounds">
<div class="toy" data-toy="trace-model" data-model="watcher-mailbox" data-title="Who owns a watched path?"></div>
<figcaption>Change the watcher owner, directory claim and bounds. One mailbox serializes state, the deepest claim attributes reloads and timers stay bounded.</figcaption>
</figure>

## why

Grug keeps watcher state in one mailbox because file callbacks and timers arrive from other threads.

<details class="why-more">
<summary>more explanation and source anchors</summary>

`LiveTestWatcherCore.apply` makes the state decision without IO (SageFs.Core/LiveTestWatcherCore.fs:89#happens). The daemon's `MailboxProcessor` owns the watcher handles, pending paths and debounce timer, while callbacks only post messages (SageFs/DaemonMode.fs:1395#Impure). FIFO ordering puts a queued save behind the message that removed its directory claim.

A watched directory can have several session claimants. `sessionsForPath` resolves the deepest claimed directory, and the daemon attributes a reload to every session that claims it (SageFs.Core/LiveTestWatcherCore.fs:118#owning, SageFs/DaemonMode.fs:1492#LiveTestWatcherCore.sessionsForPath). The fallback directory claims no session. It can dispatch `FileContentChanged`, but it cannot invent a `FileReloaded` owner (SageFs.Core/LiveTestWatcherCore.fs:119#wins).

The watcher boundary decides whether a save can be seen. A burst settles after the 75 ms debounce (SageFs.Core/Timeouts.fs:364#liveTestWatcherDebounce). The watcher includes `FileName` events because editors such as `sed -i` save by renaming a temporary file over the source (SageFs/DaemonMode.fs:1434#safely). It passes an overflow callback and the configured buffer size, so a full buffer produces a warning that events may have been lost (SageFs/DaemonMode.fs:1444#DevReload.DevReloadConfig.defaults.FileWatcherBufferSizeBytes). A source at or above 1 MiB is dropped before the daemon reads it (SageFs/DaemonMode.fs:1488#SageFs.FileWatcher.WatchDrop.FileTooLarge).

</details>

## what breaks

A callback that mutates watcher state races the debounce drain.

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
caption: Watcher calls reach one owner through the message loop.
```

<details class="breaks-more">
<summary>more failure modes</summary>

A save from a removed session can reach a new claimant or keep a dead watch alive.

Attributing a path to one guessed session breaks isolation when two sessions share a directory. Attributing a fallback save to a fabricated session gives an unrelated worker credit for the edit.

Watching writes alone misses rename saves. Ignoring overflow turns lost events into a silent stale result. Reading an oversized source without a guard makes one editor action allocate a large daemon buffer.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs.Core/LiveTestWatcherCore.fs first, then the actor shell in SageFs/DaemonMode.fs. Grug reads `worktree-session-roots` for the checkout rule that prunes foreign file events. `buffer-vs-disk-freshness` explains what the worker does with text after the watcher accepts a path.

## try it

Save a small source file with `sed -i`. The operating system reports a rename, so the watcher needs its `FileName` subscription. Fill the watcher buffer and the overflow callback warns that some saves may be lost. Save a 2 MiB source file and the drain drops it as `FileTooLarge` before `ReadAllText`.

The decisive line is SageFs/DaemonMode.fs:1434#safely.

```proof
grep -n "let startWatcher" SageFs/DaemonMode.fs
---
1430:      let startWatcher (dir: string) =
```

The build widens the watcher setup to the rename comment, overflow callback and buffer configuration.

The decisive line is SageFs/DaemonMode.fs:1483#LiveTestBuildInput.WatchedFile.Source.

```proof
grep -n "fi.Length >= 1_048_576L" SageFs/DaemonMode.fs
---
1488:            | true when fi.Length >= 1_048_576L -> dropped SageFs.FileWatcher.WatchDrop.FileTooLarge
```

The build widens the source branch to the size guard. The daemon reads content only after the file passes that guard.

</details>
