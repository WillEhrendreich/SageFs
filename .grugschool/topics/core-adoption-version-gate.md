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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="core adoption happens before the worker exists" data-config="%5B%7B%22title%22%3A%22Native%20binder%20boundary%22%2C%22detail%22%3A%22Grug%20moves%20adoption%20before%20process%20spawn%20because%20the%20native%20host%20binder%20wins%20before%20managed%20load%20hooks%20can.%22%7D%2C%7B%22title%22%3A%22Three%20fact%20adoption%22%2C%22detail%22%3A%22The%20decision%20reads%20three%20facts.%22%7D%2C%7B%22title%22%3A%22Stale%20copy%20repair%22%2C%22detail%22%3A%22The%20dangerous%20case%20has%20the%20same%20version.%22%7D%2C%7B%22title%22%3A%22Private%20host%20root%22%2C%22detail%22%3A%22materialize%20copies%20the%20shared%20host%20and%20substitutes%20the%20candidate%20Core%20in%20a%20fresh%20per-session%20root.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

## why

Grug moves adoption before process spawn because the native host binder wins before managed load hooks can.

<figure class="thesis-diagram">
  <img src="art/cadence-a-core-rewrite.svg" alt="Host core and project core both carry version 13.1; the shorter file is the stale copy.">
  <figcaption>Same version, different bytes: the write time decides which copy is stale.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`SageFs.Host` carries `SageFs.Core` as a trusted platform assembly, so preloading the project's copy inside the spawned process still resolves the host's own copy (SageFs.Core/HostCoreAdoption.fs:32#launched). The fix gives the new process a private host directory whose Core file is already the candidate.

The decision reads three facts. Version checks the API contract, SHA-256 checks the bytes, and write time orders two different builds (SageFs.Core/HostCoreAdoption.fs:118#SHA256.HashData, SageFs.Core/HostCoreAdoption.fs:145#CLOCK). Equal bytes are adopted whatever the clock says. Different newer bytes are adopted as the rebuild the person just made. Different older bytes are refused because the worker would die on a method the daemon calls. A different version is refused with remediation.

The dangerous case has the same version. `isStaleCopy` names equal version, different bytes and an older write time (SageFs.Core/HostCoreAdoption.fs:189#STALE). The daemon removes that copy before session creation so the project rebuild writes back the daemon's Core (SageFs.Core/HostCoreAdoption.fs:257#removeStaleCopiesFor). The refusal remains for a copy the rebuild cannot replace.

`materialize` copies the shared host and substitutes the candidate Core in a fresh per-session root (SageFs.Core/HostCoreAdoption.fs:271#substitutes). Grug leaves the shared directory alone because other workers spawn from it and keep files open.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Native%20binder%20boundary%22%2C%22detail%22%3A%22A%20version-only%20gate%20waves%20an%20older%20same-version%20Core%20into%20the%20worker.%22%7D%2C%7B%22title%22%3A%22Three%20fact%20adoption%22%2C%22detail%22%3A%22A%20bytes-only%20gate%20refuses%20a%20newer%20same-version%20rebuild%20whose%20bytes%20differ%20from%20the%20daemon's.%22%7D%2C%7B%22title%22%3A%22Stale%20copy%20repair%22%2C%22detail%22%3A%22Deleting%20every%20older%20copy%20removes%20useful%20build%20output%20beside%20a%20good%20newest%20candidate.%22%7D%2C%7B%22title%22%3A%22Private%20host%20root%22%2C%22detail%22%3A%22Mutating%20the%20shared%20host%20directory%20races%20another%20spawn%20and%20can%20change%20the%20files%20under%20a%20running%20worker.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A version-only gate waves an older same-version Core into the worker.

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three clients feed one daemon; the daemon fans out to a row of workers, and one isolated FSI host sits beyond a jagged process boundary.">
  <figcaption>Three worker terminals plug into one daemon, and an isolated FSI host sits beyond a jagged process boundary.</figcaption>
</figure>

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
