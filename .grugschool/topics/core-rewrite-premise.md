---
tier: 6
class: architectural-interpretation
concepts: same-version-mismatch, selective-member-rewrite
covers: SageFs.Core/IsolatedFsiSession.fs, docs/how-isolation-works.md
already: You know the rewrite that keeps a project's FSharp.Core calls working in an isolated FSI host.
learns: This page asks whether that rewrite should exist at all, using the source's own alternatives and the costs it records.
tools: proof, grill, quiz-why
breadth: subject
depth: mechanism
competency: challenge the need for the FSharp.Core rewrite by weighing the source's alternatives and naming the evidence that would settle the question
tests: SageFs.Tests/IsolatedFsiSessionTests.fs, SageFs.Tests/DogfoodReplTests.fs
---

# should the core rewrite exist

## why

The rewrite exists because two FSharp.Core builds can share a version string and differ in members. The source calls the project copy a different BUILD and says version strings cannot detect the difference (SageFs.Core/IsolatedFsiSession.fs:161#BUILD). It uses file length as the cheap signal. A SHA-256 hash would be stronger, and the source prices that as a full read of a multi-megabyte file on every warmup (SageFs.Core/IsolatedFsiSession.fs:165#stronger).

```proof
grep -n 'SHA-256 would be stronger' SageFs.Core/IsolatedFsiSession.fs
---
165:/// is the cheap, reliable signal the issue's own diagnosis used (SHA-256 would be stronger but costs a full
```

The same source holds a second answer inside the message a reader sees. A Release build inlines the failing overload away and sidesteps this specific failure today (SageFs.Core/IsolatedFsiSession.fs:176#sidesteps). That is a reason to ask whether a metadata rewrite should carry its cost at all.

```proof
grep -n 'sidesteps this specific failure today' SageFs.Core/IsolatedFsiSession.fs
---
176:    "This session's code runs against the host's own FSharp.Core (%
```

The rewrite edits one narrow set of calls. `rewriteReferenceWith` retargets only calls whose declaring type scopes to FSharp.Core and whose signature names a member the host lacks.

<figure class="thesis-diagram">
  <img src="art/cadence-a-core-rewrite.svg" alt="Two cores share a version string but differ in thickness; a method-key ledger marks one call inside a nested closure for retargeting.">
  <figcaption>The mismatch lives in a narrow set of members even when both cores say the same version.</figcaption>
</figure>

## what breaks

Dropping the rewrite brings back the missing method for a debug-built `use` inside `task { }`. The repo's own account says the overload existed in one build and was absent in the host's copy (docs/how-isolation-works.md:107#adaptation). That failure is the reason the rewrite exists.

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Three reply sheets arrive at one plan for Response; reflection tools rest on a shelf after one build, and bad shapes land in typed trays.">
  <figcaption>Reflection tools rest after the first build because the plan is paid for once. The rewrite pays a length check and one method key on the same warmup path.</figcaption>
</figure>

Keeping the rewrite carries a chain: a length check, a narrow signature key, a hint strip, a renamed core on a shadow path, and an `--lib` entry. `fsharp-core-rewrite` names each step. A stronger hash is another answer, priced on every warmup (SageFs.Core/IsolatedFsiSession.fs:166#warmup). Loading one pinned core in both processes is a third answer. The tree carries no experiment that does this, so this page leaves it open.

## where it fits

Read `fsharp-core-rewrite` for the mechanism this page questions. Read `fsharp-core-variant` for the SDK core beside the project's copy. `session-seam` shows why the choice happens before the remote session starts.

## try it

Find the issue 141 comment above the mismatch type. Read the Release sidestep in the describe string. Name the evidence that would settle the question: a session that shares one core across host and project, with the same fixture passing.

```proof
grep -n 'let rewriteReferenceWith' SageFs.Core/IsolatedFsiSession.fs
---
352:  let rewriteReferenceWith
```

The tree records a known failure, a cheap detection signal and a Release sidestep. It records no paired measurement of a host that shares one pinned core with the project. This page asks the question and leaves the answer to evidence the tree does not hold.
