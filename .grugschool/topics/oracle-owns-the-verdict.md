---
tier: 2
concepts: oracle-verdict, task-contract, completed-call-evidence
covers: scripts/lemmings/LemRun/Oracles.fs, scripts/lemmings/fixtures/demoenv/DemoEnv/DemoEnv.fs
already: You know that a clean exit code or a confident summary can hide what actually happened.
learns: This page reads the lemming harness's oracles, so you can say why a model's report cannot stand in for an independent verdict and find the oracle that owns a task's verdict.
tools: proof, grill, quiz-why, claim, oracle, mutation
breadth: component
depth: mechanism
competency: say why a model's report cannot stand in for an independent verdict, and find the oracle that owns a task's verdict
tests: scripts/lemmings/LemScore.Tests/OracleTests.fs
claims: oracle-owns-the-verdict
---

# measured evidence owns the verdict

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="measured evidence owns the verdict" data-config="%5B%7B%22title%22%3A%22Oracle%20verdict%22%2C%22detail%22%3A%22A%20lemming%20can%20finish%20with%20polished%20prose%20and%20still%20miss%20the%20task.%22%7D%2C%7B%22title%22%3A%22Task%20contract%22%2C%22detail%22%3A%22Each%20task%20names%20its%20own%20proof.%22%7D%2C%7B%22title%22%3A%22Completed%20call%20evidence%22%2C%22detail%22%3A%22The%20sample%20keeps%20the%20first%20lesson%20small.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
<p><em>Figure omitted: A paper-cutout diagram: a model's report slip stops at a timber boundary; inside, an oracle reads a stream slip, a diff slip and a filesystem slip; one verdict slip passes out through the gate, and a dashed empty slot marks the harness error when no oracle is named</em></p>
<figcaption>The report stops at the wall. Three kinds of evidence go in; one verdict comes out.</figcaption>
</figure>

## why

A lemming can finish with polished prose and still miss the task.

<figure class="thesis-diagram">
  <p><em>Figure omitted: A paper-cutout diagram: a terminal slip holding only an exit code ends at a crossed mark; three evidence slips, an exit code, a suite summary and a protected-directory check, feed one bench that stamps a single pass seal; a missing summary falls into a dashed empty slot.</em></p>
  <figcaption>A clean exit is one slip among several. The verdict needs the stream, the diff and the protected tests.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

A lemming is one scored model run against a task; the harness clears its sessions and scores the run outside the sandbox, the isolated scoring environment the run cannot touch. The oracle reads the stream, the diff and the filesystem, so the model's account stays a report rather than the verdict (`scripts/lemmings/LemRun/Oracles.fs:2#verdict`). A task without an oracle has no verdict and is scored as a harness error (`scripts/lemmings/LemRun/Oracles.fs:12#HarnessError`).

Each task names its own proof. `parseSeed` refuses changes under `DemoEnv.Tests/` before it runs the suite (`scripts/lemmings/LemRun/Oracles.fs:87#StartsWith`). `sagefsSmallFix` requires exactly one changed file and builds the candidate's file beside the repository tests (`scripts/lemmings/LemRun/Oracles.fs:116#CopyRoot`). `sagefsReplEval` checks four runtime values and refuses source edits. The smoke task needs a completed `get_daemon_status` event in the stream (`scripts/lemmings/LemRun/Oracles.fs:184#tool_completed`).

The sample keeps the first lesson small. `DemoEnv.parseSeed` takes the seed text as an option and returns an integer option, so a missing seed stays missing (`scripts/lemmings/fixtures/demoenv/DemoEnv/DemoEnv.fs:38#parseSeed`). The oracle judges the fix through the project's tests while protecting those tests from the lemming.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Completed%20call%20evidence%22%2C%22detail%22%3A%22Scoring%20the%20final%20answer%20lets%20a%20lemming%20talk%20its%20way%20past%20a%20failed%20diff%20or%20a%20missing%20tool%20call.%22%7D%2C%7B%22title%22%3A%22Task%20contract%22%2C%22detail%22%3A%22A%20lemming%20can%20finish%20with%20polished%20prose%20and%20still%20miss%20the%20task.%22%7D%2C%7B%22title%22%3A%22Completed%20call%20evidence%22%2C%22detail%22%3A%22A%20lemming%20can%20finish%20with%20polished%20prose%20and%20still%20miss%20the%20task.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Scoring the final answer lets a lemming talk its way past a failed diff or a missing tool call.

<details class="breaks-more">
<summary>more failure modes</summary>

A queued call also proves little because the smoke oracle waits for `tool_completed`. Changing the tests can make a weak fix look green, so `parseSeed` checks the protected directory first. Adding a task without adding its oracle mapping leaves the run without a verdict.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `scripts/lemmings/LemRun/Oracles.fs` first. It holds the task-to-evidence contract. Then read `scripts/lemmings/fixtures/demoenv/DemoEnv/DemoEnv.fs` for the pure parser that the first task exercises. `pure-outcome-scoring` teaches how the oracle verdict becomes a run outcome. `suite-proof-needs-a-summary` covers the suite evidence that several oracles require.

## try it

Follow the task mapping. It returns an optional oracle, and the dispatch at the end of the module selects that check. The model's final text has no branch here.

the decisive line is `scripts/lemmings/LemRun/Oracles.fs:33#option`.

```proof
grep -n 'let forTask' scripts/lemmings/LemRun/Oracles.fs
---
33:let forTask (task: string) : Oracle option =
```

</details>
