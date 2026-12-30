---
tier: 4
requires: daemon-worker-model
concepts: native-binder-boundary, three-fact-adoption, stale-copy-repair, private-host-root
covers: SageFs.Core/HostCoreAdoption.fs
already: You know each session's worker spawns from the daemon's shared host directory.
learns: This page reads HostCoreAdoption, so you can say which project FSharp.Core a host adopts, why a stale same-version copy is removed, and what a refusal names.
tools: proof, grill, quiz-why, demon-watch, fit-map
---

# core adoption happens before the worker exists

<figure class="toy-figure" data-concepts="native-binder-boundary, three-fact-adoption, stale-copy-repair, private-host-root">
<div class="toy" data-toy="trace-model" data-model="core-adoption" data-title="Which FSharp.Core reaches the new host?"></div>
<figcaption>Change the three facts or the spawn order. Only a fresh private host root receives the candidate Core.</figcaption>
</figure>

## why

Grug moves adoption before process spawn because the native host binder wins before managed load hooks can.

```diagram
kind: flow
tag: shadow core
title: same version, different length, one narrow cut
sub: the host core stays untouched; only the project shadow copy changes
node: cream | cores disagree | +host core: 13.1, shorter; +project core: 13.1, longer; +length shows a difference, not the missing call
node: stone | method-key ledger | +project keys minus host keys; +walk nested types; +generic params keyed by position
node: moss | shadow copy | +strip optimization hints; +retarget missing call only; +renamed core beside it; +--lib, not -r
footer: find one missing member on the shadow build, retarget it, leave the host core alone.
caption: Same version, different bytes: the write time decides which copy is stale.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

`SageFs.Host` carries `SageFs.Core` as a trusted platform assembly, so preloading the project's copy inside the spawned process still resolves the host's own copy (SageFs.Core/HostCoreAdoption.fs:32#launched). The fix gives the new process a private host directory whose Core file is already the candidate.

The decision reads three facts. Version checks the API contract, SHA-256 checks the bytes, and write time orders two different builds (SageFs.Core/HostCoreAdoption.fs:118#SHA256.HashData, SageFs.Core/HostCoreAdoption.fs:145#CLOCK). Equal bytes are adopted whatever the clock says. Different newer bytes are adopted as the rebuild the person just made. Different older bytes are refused because the worker would die on a method the daemon calls. A different version is refused with remediation.

The dangerous case has the same version. `isStaleCopy` names equal version, different bytes and an older write time (SageFs.Core/HostCoreAdoption.fs:189#STALE). The daemon removes that copy before session creation so the project rebuild writes back the daemon's Core (SageFs.Core/HostCoreAdoption.fs:257#removeStaleCopiesFor). The refusal remains for a copy the rebuild cannot replace.

`materialize` copies the shared host and substitutes the candidate Core in a fresh per-session root (SageFs.Core/HostCoreAdoption.fs:271#substitutes). Grug leaves the shared directory alone because other workers spawn from it and keep files open.

</details>

## what breaks

A version-only gate waves an older same-version Core into the worker.

```diagram
kind: flow
tag: system
title: one daemon, many sessions
sub: clients share one daemon; each session gets a worker and an isolated FSI host
node: cream | clients | +editor; +dashboard; +MCP; shared over HTTP + SSE
node: amber | daemon | +one per machine; +session registry; +MCP endpoints
node: moss | worker | +one per session; +talks HTTP to daemon; +owns IFsiSession
node: rust | isolated FSI host | +separate process; +runs user code; +state stays here
footer: one daemon owns sessions; workers do the work; user code stays in its own host.
caption: Three worker terminals plug into one daemon, and an isolated FSI host sits beyond a jagged process boundary.
```

<details class="breaks-more">
<summary>more failure modes</summary>

The failure then appears as a `MissingMethodException` inside the product, with the useful trace in a worker log.

A bytes-only gate refuses a newer same-version rebuild whose bytes differ from the daemon's. A clock-only gate refuses a plain project reference that copied the daemon's own Core when its timestamp differs.

Deleting every older copy removes useful build output beside a good newest candidate. The stale-copy selection acts on the newest candidate first.

Mutating the shared host directory races another spawn and can change the files under a running worker. The private root keeps adoption local to one session.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs.Core/HostCoreAdoption.fs from the binder comment through `decide`, `isStaleCopy` and `materialize`. Grug reads `daemon-worker-process-model` first for the process boundary. `run-app-delta-serialization`, `host-bound-reset` and `debug-hold-lifetime` explain what stays valid inside the worker after that spawn succeeds.

## try it

Give the host and candidate the same version. First use equal bytes with an older candidate timestamp. The candidate is adopted. Then change the bytes and keep the older timestamp. The candidate is stale. Make the different bytes newer, and the candidate is adopted.

The decisive line is SageFs.Core/HostCoreAdoption.fs:189#STALE.

```proof
grep -n "let isStaleCopy" SageFs.Core/HostCoreAdoption.fs
---
193:  let isStaleCopy (host: BuildFacts) (candidate: BuildFacts) : bool =
```

The build widens the definition to the three-part condition. Read it beside the three arms of `decide`. The stale predicate exists so the daemon can repair the copy before spawn instead of merely refusing it.

</details>
