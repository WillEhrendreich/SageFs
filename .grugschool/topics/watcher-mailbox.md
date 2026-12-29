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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="one mailbox owns every live-test file watch" data-config="%5B%7B%22title%22%3A%22Watcher%20single%20owner%22%2C%22detail%22%3A%22Grug%20keeps%20watcher%20state%20in%20one%20mailbox%20because%20file%20callbacks%20and%20timers%20arrive%20from%20other%20threads.%22%7D%2C%7B%22title%22%3A%22Directory%20claim%20attribution%22%2C%22detail%22%3A%22A%20watched%20directory%20can%20have%20several%20session%20claimants.%22%7D%2C%7B%22title%22%3A%22Watcher%20edge%20bounds%22%2C%22detail%22%3A%22The%20watcher%20boundary%20decides%20whether%20a%20save%20can%20be%20seen.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Grug keeps watcher state in one mailbox because file callbacks and timers arrive from other threads.

<details class="why-more">
<summary>more explanation and source anchors</summary>

`LiveTestWatcherCore.apply` makes the state decision without IO (SageFs.Core/LiveTestWatcherCore.fs:89#happens). The daemon's `MailboxProcessor` owns the watcher handles, pending paths and debounce timer, while callbacks only post messages (SageFs/DaemonMode.fs:1395#Impure). FIFO ordering puts a queued save behind the message that removed its directory claim.

A watched directory can have several session claimants. `sessionsForPath` resolves the deepest claimed directory, and the daemon attributes a reload to every session that claims it (SageFs.Core/LiveTestWatcherCore.fs:118#owning, SageFs/DaemonMode.fs:1492#LiveTestWatcherCore.sessionsForPath). The fallback directory claims no session. It can dispatch `FileContentChanged`, but it cannot invent a `FileReloaded` owner (SageFs.Core/LiveTestWatcherCore.fs:119#wins).

The watcher boundary decides whether a save can be seen. A burst settles after the 75 ms debounce (SageFs.Core/Timeouts.fs:364#liveTestWatcherDebounce). The watcher includes `FileName` events because editors such as `sed -i` save by renaming a temporary file over the source (SageFs/DaemonMode.fs:1434#safely). It passes an overflow callback and the configured buffer size, so a full buffer produces a warning that events may have been lost (SageFs/DaemonMode.fs:1444#DevReload.DevReloadConfig.defaults.FileWatcherBufferSizeBytes). A source at or above 1 MiB is dropped before the daemon reads it (SageFs/DaemonMode.fs:1488#SageFs.FileWatcher.WatchDrop.FileTooLarge).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Watcher%20single%20owner%22%2C%22detail%22%3A%22A%20callback%20that%20mutates%20watcher%20state%20races%20the%20debounce%20drain.%22%7D%2C%7B%22title%22%3A%22Directory%20claim%20attribution%22%2C%22detail%22%3A%22Attributing%20a%20path%20to%20one%20guessed%20session%20breaks%20isolation%20when%20two%20sessions%20share%20a%20directory.%22%7D%2C%7B%22title%22%3A%22Watcher%20edge%20bounds%22%2C%22detail%22%3A%22Watching%20writes%20alone%20misses%20rename%20saves.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A callback that mutates watcher state races the debounce drain.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="A SageFsMsg envelope enters a pure update press and an Effect parcel reaches a plate holding worker, session and watcher calls, with the worker's answer looping back as a message.">
  <figcaption>Watcher calls reach one owner through the message loop.</figcaption>
</figure>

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
