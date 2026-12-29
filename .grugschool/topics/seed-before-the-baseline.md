---
tier: 3
requires: oracle-verdict
concepts: seed-before-baseline, exact-seed, tagged-diff, build-noise
covers: scripts/lemmings/LemRun/Workspace.fs, scripts/lemmings/LemRun/Env.fs
already: You know the oracle decides a run's verdict outside the sandbox.
learns: This page reads the workspace setup, so you can say why the seed lands before the baseline commit and what the tagged diff counts as the lemming's work.
tools: proof, grill, quiz-why, fit-map
---

# seed the task before the baseline

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="seed the task before the baseline" data-config="%5B%7B%22title%22%3A%22Seed%20before%20baseline%22%2C%22detail%22%3A%22The%20repository%20then%20records%20that%20state%20as%20lem-baseline.%22%7D%2C%7B%22title%22%3A%22Exact%20seed%22%2C%22detail%22%3A%22A%20task%20needs%20a%20known%20starting%20state%20and%20a%20diff%20that%20belongs%20to%20the%20lemming.%22%7D%2C%7B%22title%22%3A%22Tagged%20diff%22%2C%22detail%22%3A%22A%20task%20needs%20a%20known%20starting%20state%20and%20a%20diff%20that%20belongs%20to%20the%20lemming.%22%7D%2C%7B%22title%22%3A%22Build%20noise%22%2C%22detail%22%3A%22Harness%20git%20commands%20also%20pin%20repository%20configuration%20on%20the%20command%20line.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

A task needs a known starting state and a diff that belongs to the lemming.

<figure class="thesis-diagram">
  <p><em>Figure omitted: An oracle chamber takes a diff slip with one changed file, a stream slip with a tool event and a filesystem slip with a read string, then returns one verdict slip.</em></p>
  <figcaption>The oracle reads a diff slip, so setup edits and build output stay out of it.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`setupFor` runs before the baseline commit, so the seeded bug becomes part of the starting state (`scripts/lemmings/LemRun/Workspace.fs:80#BEFORE`). The small-fix task changes one comparison in `RingBuffer.tryGet` on the disposable copy. `replaceExact` refuses a missing or ambiguous match (`scripts/lemmings/LemRun/Workspace.fs:90#replaceExact`).

The repository then records that state as `lem-baseline` (`scripts/lemmings/LemRun/Env.fs:84#baselineTag`). `cmdBaseline` excludes `bin/`, `obj/` and `.SageFs/` so build output does not become the lemming's work (`scripts/lemmings/LemRun/Workspace.fs:140#cmdBaseline`). `changedFiles` combines the tracked diff from the tag with untracked files that git does not ignore (`scripts/lemmings/LemRun/Workspace.fs:145#changedFiles`).

Harness git commands also pin repository configuration on the command line. A local config file can name programs to run, so the harness disables that route before it asks git for the diff (`scripts/lemmings/LemRun/Workspace.fs:101#beats`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Seed%20before%20baseline%22%2C%22detail%22%3A%22Seeding%20after%20the%20baseline%20puts%20the%20setup%20change%20in%20the%20lemming's%20diff.%22%7D%2C%7B%22title%22%3A%22Exact%20seed%22%2C%22detail%22%3A%22A%20task%20needs%20a%20known%20starting%20state%20and%20a%20diff%20that%20belongs%20to%20the%20lemming.%22%7D%2C%7B%22title%22%3A%22Tagged%20diff%22%2C%22detail%22%3A%22A%20task%20needs%20a%20known%20starting%20state%20and%20a%20diff%20that%20belongs%20to%20the%20lemming.%22%7D%2C%7B%22title%22%3A%22Build%20noise%22%2C%22detail%22%3A%22A%20task%20needs%20a%20known%20starting%20state%20and%20a%20diff%20that%20belongs%20to%20the%20lemming.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Seeding after the baseline puts the setup change in the lemming's diff.

<details class="breaks-more">
<summary>more failure modes</summary>

The exact-file oracle then refuses a correct fix. A broad replacement can silently alter several comparisons or miss the intended one. Build output in the diff creates stray changes and can hide the one source edit that matters. Unpinned git config lets the fixture influence how the harness reads its own repository.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `scripts/lemmings/LemRun/Workspace.fs` from `setupFor` through `changedFiles`. Then read `scripts/lemmings/LemRun/Env.fs` for the named baseline tag. `oracle-owns-the-verdict` consumes the resulting diff. `suite-proof-needs-a-summary` consumes the suite result. `cohort-gate-proves-a-negative` applies the same fixture discipline to a prebuilt integration worktree.

## try it

The first proof opens task setup. The one-character seed happens before the repository baseline exists.

the decisive line is `scripts/lemmings/LemRun/Workspace.fs:82#setupFor`.

```proof
grep -n 'let copyFixture' scripts/lemmings/LemRun/Workspace.fs
---
66:let copyFixture (fixture: Fixture) (workdir: string) : unit =
```

The second proof opens the baseline record. Its excludes and tag define what the later diff means.

the decisive line is `scripts/lemmings/LemRun/Workspace.fs:140#cmdBaseline`.

```proof
grep -n 'let initRepository' scripts/lemmings/LemRun/Workspace.fs
---
122:let initRepository (workdir: string) (b: Baseline) : unit =
```

</details>
