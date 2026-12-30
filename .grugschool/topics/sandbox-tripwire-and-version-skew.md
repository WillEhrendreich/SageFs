---
tier: 4
requires: oracle-verdict, pure-classification
concepts: process-sandbox, daemon-code-limit, path-tripwire, strict-containment, version-skew
covers: scripts/lemmings/LemRun/Sandbox.fs, scripts/lemmings/LemRun/Bridge.fs, scripts/lemmings/LemScore/Provenance.fs, scripts/lemmings/LemScore.Tests/ProvenanceTests.fs, scripts/lemmings/LemScore/Summary.fs
already: You know a run's verdict is classified from measured facts with the oracle's own output first.
learns: This page reads the sandbox and the provenance scanner, so you can say what the bubblewrap wall covers, what a path tripwire claims, and how version skew is refused.
tools: proof, grill, quiz-why, fit-map
---

# the sandbox walls processes while the daemon keeps owner access

<figure class="toy-figure" data-concepts="process-sandbox, daemon-code-limit, path-tripwire, strict-containment, version-skew">
<div class="toy" data-toy="trace-model" data-model="sandbox-tripwire" data-title="What does the wall cover, and what does it only report?"></div>
<figcaption>Move the code, path and build pair. Bubblewrap stops lemming processes; the daemon evaluator stays outside the wall and a tripwire only reports.</figcaption>
</figure>

## why

The sandbox is a set of bubblewrap arguments that a test can read.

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
caption: Containment admits the exact root or a child and refuses a prefix lookalike.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

It clears the environment, creates private process and system namespaces, mounts the toolchain read-only and leaves the work directory, scratch area and run-owned NuGet cache writable (`scripts/lemmings/LemRun/Sandbox.fs:46#clearenv`). The model's network stays open so its bridge can reach the daemon. An oracle that runs the lemming's code asks for network isolation instead (`scripts/lemmings/LemRun/Sandbox.fs:91#execArgs`).

That wall covers the lemming's processes. Code sent through `send_fsharp_code`, `check_fsharp_code`, hot reload or session creation runs in the shared daemon's FSI host and build processes. Those processes sit outside the sandbox and hold the daemon owner's file access (`scripts/lemmings/LemScore/Provenance.fs:72#NOT`). The summary combines skew, assessment and path findings (`scripts/lemmings/LemScore/Summary.fs:177#outsideRunDir`).

The path scanner is a tripwire over five daemon-facing tools. It reads paths from the recorded input and reports a hit without stopping the call (`scripts/lemmings/LemScore/Provenance.fs:93#runtime`, `scripts/lemmings/LemScore/Provenance.fs:96#outsideRunDir`). A path built at runtime can evade the scan. A path inside a comment can trigger it. The finding says that a path was named, so it does not claim that a read or write happened.

Containment uses the exact directory or a slash after it. The test with a home directory that only shares a string prefix pins that boundary (`scripts/lemmings/LemScore.Tests/ProvenanceTests.fs:82#containment`).

Bridge and daemon versions also belong in preflight. `compareBuilds` treats matching commit prefixes as the same build, compares plain versions when neither side has a hash and returns `UnknownBuild` when only one side has a hash (`scripts/lemmings/LemScore/Provenance.fs:53#true`). The bridge prints `VERSION SKEW` before it copies a build, and `LEM_REQUIRE_SAME_VERSION` turns that warning into a refusal (`scripts/lemmings/LemRun/Bridge.fs:64#SKEW`, `scripts/lemmings/LemRun/Bridge.fs:67#refusing`).

</details>

## what breaks

Treating the sandbox as total containment hides the daemon's owner access.

<details class="breaks-more">
<summary>more failure modes</summary>

Treating the scanner as a wall creates a stronger claim than its evidence supports. A raw string-prefix check marks a sibling directory as contained. Calling an unknown version pair equal also hides a possible protocol difference. Version skew can explain a tool-surface failure before the model or product gets blamed.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `scripts/lemmings/LemRun/Sandbox.fs` for the process wall, `scripts/lemmings/LemScore/Provenance.fs` for its limits and detectors, then `scripts/lemmings/LemRun/Bridge.fs` for preflight. `scripts/lemmings/LemScore.Tests/ProvenanceTests.fs` pins containment and version cases. `scripts/lemmings/LemScore/Summary.fs` places skew, isolation findings and known limits in the report. `pure-outcome-scoring` shows why these facts stay separate from the oracle verdict.

## try it

The first proof opens the core argument builder. Its mounts and namespace flags describe the process boundary.

the decisive line is `scripts/lemmings/LemRun/Sandbox.fs:46#clearenv`.

```proof
grep -n 'type Network' scripts/lemmings/LemRun/Sandbox.fs
---
15:type Network =
```

The second proof opens the scanner. It filters daemon tools, extracts watched paths and applies the containment check.

the decisive line is `scripts/lemmings/LemScore/Provenance.fs:96#outsideRunDir`.

```proof
grep -n 'let private under' scripts/lemmings/LemScore/Provenance.fs
---
88:let private under (dir: string) (path: string) : bool =
```

The third proof opens the build comparison. Hash evidence takes precedence over the version string.

the decisive line is `scripts/lemmings/LemScore/Provenance.fs:53#true`.

```proof
grep -n 'type VersionMatch' scripts/lemmings/LemScore/Provenance.fs
---
15:type VersionMatch =
```

</details>
