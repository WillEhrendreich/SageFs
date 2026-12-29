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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the sandbox walls processes while the daemon keeps owner access" data-config="%5B%7B%22title%22%3A%22Process%20sandbox%22%2C%22detail%22%3A%22The%20sandbox%20is%20a%20set%20of%20bubblewrap%20arguments%20that%20a%20test%20can%20read.%22%7D%2C%7B%22title%22%3A%22Daemon%20code%20limit%22%2C%22detail%22%3A%22The%20path%20scanner%20is%20a%20tripwire%20over%20five%20daemon-facing%20tools.%22%7D%2C%7B%22title%22%3A%22Path%20tripwire%22%2C%22detail%22%3A%22The%20path%20scanner%20is%20a%20tripwire%20over%20five%20daemon-facing%20tools.%22%7D%2C%7B%22title%22%3A%22Strict%20containment%22%2C%22detail%22%3A%22Containment%20uses%20the%20exact%20directory%20or%20a%20slash%20after%20it.%22%7D%2C%7B%22title%22%3A%22Version%20skew%22%2C%22detail%22%3A%22Bridge%20and%20daemon%20versions%20also%20belong%20in%20preflight.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

The sandbox is a set of bubblewrap arguments that a test can read.

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="A facts slip feeds a pure standing press, a plan ticket holds one confirmation clip, and a Guard arch admits a path inside a managed root while refusing one that escapes.">
  <figcaption>Containment admits the exact root or a child and refuses a prefix lookalike.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

It clears the environment, creates private process and system namespaces, mounts the toolchain read-only and leaves the work directory, scratch area and run-owned NuGet cache writable (`scripts/lemmings/LemRun/Sandbox.fs:46#clearenv`). The model's network stays open so its bridge can reach the daemon. An oracle that runs the lemming's code asks for network isolation instead (`scripts/lemmings/LemRun/Sandbox.fs:91#execArgs`).

That wall covers the lemming's processes. Code sent through `send_fsharp_code`, `check_fsharp_code`, hot reload or session creation runs in the shared daemon's FSI host and build processes. Those processes sit outside the sandbox and hold the daemon owner's file access (`scripts/lemmings/LemScore/Provenance.fs:72#NOT`). The summary combines skew, assessment and path findings (`scripts/lemmings/LemScore/Summary.fs:177#outsideRunDir`).

The path scanner is a tripwire over five daemon-facing tools. It reads paths from the recorded input and reports a hit without stopping the call (`scripts/lemmings/LemScore/Provenance.fs:93#runtime`, `scripts/lemmings/LemScore/Provenance.fs:96#outsideRunDir`). A path built at runtime can evade the scan. A path inside a comment can trigger it. The finding says that a path was named, so it does not claim that a read or write happened.

Containment uses the exact directory or a slash after it. The test with a home directory that only shares a string prefix pins that boundary (`scripts/lemmings/LemScore.Tests/ProvenanceTests.fs:82#containment`).

Bridge and daemon versions also belong in preflight. `compareBuilds` treats matching commit prefixes as the same build, compares plain versions when neither side has a hash and returns `UnknownBuild` when only one side has a hash (`scripts/lemmings/LemScore/Provenance.fs:53#true`). The bridge prints `VERSION SKEW` before it copies a build, and `LEM_REQUIRE_SAME_VERSION` turns that warning into a refusal (`scripts/lemmings/LemRun/Bridge.fs:64#SKEW`, `scripts/lemmings/LemRun/Bridge.fs:67#refusing`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Process%20sandbox%22%2C%22detail%22%3A%22Treating%20the%20sandbox%20as%20total%20containment%20hides%20the%20daemon's%20owner%20access.%22%7D%2C%7B%22title%22%3A%22Daemon%20code%20limit%22%2C%22detail%22%3A%22The%20path%20scanner%20is%20a%20tripwire%20over%20five%20daemon-facing%20tools.%22%7D%2C%7B%22title%22%3A%22Path%20tripwire%22%2C%22detail%22%3A%22The%20path%20scanner%20is%20a%20tripwire%20over%20five%20daemon-facing%20tools.%22%7D%2C%7B%22title%22%3A%22Strict%20containment%22%2C%22detail%22%3A%22Containment%20uses%20the%20exact%20directory%20or%20a%20slash%20after%20it.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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
