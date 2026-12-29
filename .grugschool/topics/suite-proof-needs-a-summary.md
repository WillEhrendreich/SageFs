---
tier: 3
requires: oracle-verdict
concepts: passing-summary, protected-tests, unfiltered-run
covers: scripts/lemmings/oracles/RingBufferOracle/Program.fs, scripts/lemmings/LemScore.Tests/OracleTests.fs
already: You know an oracle, not a model's report, owns a run's verdict.
learns: This page reads the suite oracle, so you can reject an exit-code-only proof by reading the run's exit, summary and protection conditions.
tools: proof, grill, quiz-why, claim, fit-map
breadth: component
depth: implementation
competency: reject an exit-code-only proof by reading the run's exit, summary and protection conditions
tests: scripts/lemmings/LemScore.Tests/OracleTests.fs
claims: suite-summary-gate
---

# a green suite needs a real summary

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a green suite needs a real summary" data-config="%5B%7B%22title%22%3A%22Passing%20summary%22%2C%22detail%22%3A%22A%20clean%20process%20exit%20says%20that%20the%20command%20ended.%22%7D%2C%7B%22title%22%3A%22Protected%20tests%22%2C%22detail%22%3A%22The%20tests%20also%20need%20protection.%22%7D%2C%7B%22title%22%3A%22Unfiltered%20run%22%2C%22detail%22%3A%22The%20small-fix%20oracle%20compiles%20the%20lemming's%20RingBuffer.fs%20beside%20the%20repository's%20tests.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <p><em>Figure omitted: A bare exit code stops at a fire cross; an exit code, a passing summary and an untouched test contract together stamp one SuitePassed seal.</em></p>
  <figcaption>A suite proof needs its exit, its summary and its protected contract.</figcaption>
</figure>

## why

A clean process exit says that the command ended.

<details class="why-more">
<summary>more explanation and source anchors</summary>

It does not say that Expecto ran a test. `runSuite` strips ANSI colour codes, requires exit zero and then looks for a summary with a positive passed count and zero failed or errored tests (`scripts/lemmings/LemRun/Oracles.fs:53#Replace`, `scripts/lemmings/LemRun/Oracles.fs:55#errored`). Exit zero without that line becomes `SuiteNoSummary`.

The tests also need protection. `parseSeed` rejects any tracked or untracked change under `DemoEnv.Tests/` before it starts the suite (`scripts/lemmings/LemRun/Oracles.fs:87#StartsWith`). The oracle test pins both sides: a clean exit with no summary fails, and a changed test file fails even when the supplied suite output looks green (`scripts/lemmings/LemScore.Tests/OracleTests.fs:61#clean`, `scripts/lemmings/LemScore.Tests/OracleTests.fs:73#editing`).

The small-fix oracle compiles the lemming's `RingBuffer.fs` beside the repository's tests. Its eight-line runner passes an empty filter list to Expecto and forwards the caller's arguments (`scripts/lemmings/oracles/RingBufferOracle/Program.fs:6#unfiltered`, `scripts/lemmings/oracles/RingBufferOracle/Program.fs:8#runTestsInAssemblyWithCLIArgs`). The harness then asks for `--summary`, so the same summary rule applies.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Passing%20summary%22%2C%22detail%22%3A%22An%20exit-code%20check%20goes%20green%20when%20a%20filter%20matches%20nothing.%22%7D%2C%7B%22title%22%3A%22Protected%20tests%22%2C%22detail%22%3A%22The%20tests%20also%20need%20protection.%22%7D%2C%7B%22title%22%3A%22Unfiltered%20run%22%2C%22detail%22%3A%22A%20clean%20process%20exit%20says%20that%20the%20command%20ended.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

An exit-code check goes green when a filter matches nothing.

<details class="breaks-more">
<summary>more failure modes</summary>

A summary check without the exit-code check can accept a run that printed good numbers before crashing. Editing the assertion can make either check meaningless. ANSI colour can hide the summary from a plain regex, so stripping it belongs before the match. The proof needs all three conditions: a real run, a passing summary and an untouched test contract.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

<figure class="thesis-diagram">
  <p><em>Figure omitted: A model's report slip stops at a timber boundary; inside, an oracle reads a stream slip, a diff slip and a filesystem slip and sends one verdict slip back.</em></p>
  <figcaption>The oracle reads three slips and sends one verdict. The suite oracle reads an exit, a summary and a protected test file.</figcaption>
</figure>

Read `scripts/lemmings/LemRun/Oracles.fs` for `runSuite` and the protected-directory check. Then read `scripts/lemmings/oracles/RingBufferOracle/Program.fs` for the unfiltered assembly runner. `scripts/lemmings/LemScore.Tests/OracleTests.fs` carries the failing controls. `oracle-owns-the-verdict` explains why suite output belongs to the oracle. `seed-before-the-baseline` explains how the diff starts clean.

## try it

The first proof opens the suite decision. Both the exit code and the summary participate in the match.

the decisive line is `scripts/lemmings/LemRun/Oracles.fs:79#ran.ExitCode`.

```proof
sed -n '75,82p' scripts/lemmings/LemRun/Oracles.fs
---
let private runSuite (c: Context) (seconds: int) (tailCount: int) (extraBwrap: string list) (command: string list) : Suite =
  let ran = c.Sandboxed seconds extraBwrap command
  let output = stripAnsi (ran.Stdout + ran.Stderr)
  tailLines tailCount output |> List.iter c.Say
  match ran.ExitCode with
  | 0 when passingSummary.IsMatch output -> SuitePassed
  | 0 -> SuiteNoSummary
  | code -> SuiteExited code
```

The second proof opens the oracle's test list. Its cases include the clean-exit control and the protected-test control.

the decisive line is `scripts/lemmings/LemScore.Tests/OracleTests.fs:73#editing`.

```proof
sed -n '61,78p' scripts/lemmings/LemScore.Tests/OracleTests.fs
---
    testCase "a clean exit with no summary line proves nothing: exit 1" <| fun _ ->
      withRun [ "DemoEnv.Tests/T.fs", "t" ] (fun run ->
        let c, said = contextFor run (ran 0 "nothing here")
        parseSeed c |> Expect.equal "fail" 1
        said |> Seq.last |> Expect.stringContains "reason" "nothing is proven")

    testCase "a failing suite: exit 1, and the exit code is named" <| fun _ ->
      withRun [ "DemoEnv.Tests/T.fs", "t" ] (fun run ->
        let c, said = contextFor run (ran 3 "1 failed")
        parseSeed c |> Expect.equal "fail" 1
        said |> Seq.last |> Expect.equal "named" "the test suite exited 3")

    testCase "editing the tests instead of the code fails before anything runs" <| fun _ ->
      withRun [ "DemoEnv.Tests/T.fs", "t" ] (fun run ->
        File.AppendAllText(Path.Combine(run, "w", "DemoEnv.Tests", "T.fs"), "cheat")
        let c, said = contextFor run (ran 0 passingLine)
        parseSeed c |> Expect.equal "fail" 1
        said |> Seq.toList |> Expect.contains "names the file" "DemoEnv.Tests/T.fs")
```

</details>
