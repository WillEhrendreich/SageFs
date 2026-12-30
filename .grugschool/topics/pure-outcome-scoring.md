---
tier: 3
requires: oracle-verdict
concepts: pure-classification, recovery-standing, eval-red-step, setup-blocked
covers: scripts/lemmings/LemScore/Classify.fs, scripts/lemmings/LemScore/Types.fs, scripts/lemmings/LemScore.Tests/ClassifyTests.fs
already: You know the oracle owns a run's verdict and reads the stream, the diff and the filesystem.
learns: This page reads the classifier, so you can say how measured facts become one closed outcome and which failures the vocabulary keeps visible.
tools: proof, grill, quiz-why, fit-map
---

# scoring stays pure so failure and recovery stay separate

<figure class="toy-figure" data-concepts="pure-classification, recovery-standing, eval-red-step, setup-blocked">
<div class="toy" data-toy="run-outcome" data-title="Did a passing run need recovery?"></div>
<figcaption>Compare a failed code evaluation followed by a fix with a session left behind. Setup failure here prevents any successful evaluation.</figcaption>
</figure>

## why

The classifier turns measured facts into one closed outcome.

```diagram
kind: grid
cols: 3
tag: types
title: name the fields, name the states, carry the failure
sub: records name fields; closed unions name states; Result carries failure beside success
node: cream | FsiDiagnostic | +Severity; +ErrorNumber; +Message; +StartLine; one field per fact
node: amber | EvalOutcome doors | +EvalSucceeded; +EvalFailed; +EvalInterrupted; +EvalNeverRan; no fifth door fits
node: moss | Result | +Ok carries a value; +Error carries typed failure
node: stone | match bench byGit | +UnmergedCommits → CleanButUnmerged; +MergeNotDecidable → Unknown; +MergedInto → Merged
node: rust | wildcard slip | +hides a state; +until a worktree gets it wrong
node: cream | wildcard-free | +every evidence slip gets its own named answer
footer: records, closed unions and Result make illegal states hard to write.
caption: Measured facts land in one closed outcome. The vocabulary names every case, so a new failure cannot slip through as prose.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

It reads no files and opens no network connection, so a test can supply the whole situation and check the decision (`scripts/lemmings/LemScore/Classify.fs:2#Pure`). `RunFacts` carries the parsed stream, process exit, oracle output, cleanup state and leftover sessions (`scripts/lemmings/LemScore/Classify.fs:16#kept`). The outcome vocabulary stays closed (`scripts/lemmings/LemScore/Types.fs:1#closed`).

`outcomeOf` gives the oracle authority while keeping other failures visible. A provider error becomes `ProviderQuota` only when the oracle has not passed (`scripts/lemmings/LemScore/Classify.fs:327#ProviderQuota`). `OraclePassed` becomes `PassWithRecovery` when the run needed recovery and `Pass` when it did not (`scripts/lemmings/LemScore/Classify.fs:338#PassWithRecovery`). `OracleNotRun` becomes `HarnessError`. A failed oracle after a clean finish becomes `Fail`.

A failed eval of the lemming's code belongs to the red step of the learning loop. `isEvalFailure` recognizes the `Error: Evaluation failed` prefix on eval tools (`scripts/lemmings/LemScore/Classify.fs:82#Evaluation`). `isSagefsError` excludes that case before it counts tool failures. When the oracle also fails, a setup error with no successful eval returns `Blocked` (`scripts/lemmings/LemScore/Classify.fs:348#succeeded`).

</details>

## what breaks

Counting every eval error as a product error turns ordinary red steps into recovery and hides the distinction the score exists to keep.

<details class="breaks-more">
<summary>more failure modes</summary>

Treating a setup failure as a generic lemming failure loses the fact that SageFs blocked the run before evaluation. Provider quota also needs its own outcome because the provider stopped the run. Editor harnesses need one more adjustment: `forHarness` removes the MCP registration finding because an editor lemming may reach SageFs through its editor (`scripts/lemmings/LemScore/Classify.fs:374#forHarness`).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `scripts/lemmings/LemScore/Types.fs` for the closed vocabulary, then `scripts/lemmings/LemScore/Classify.fs` for the decision. `scripts/lemmings/LemScore.Tests/ClassifyTests.fs` pins clean passes, recovery, quota, setup blocks and eval errors. `oracle-owns-the-verdict` supplies the verdict that enters `RunFacts`. `sandbox-tripwire-and-version-skew` explains the limits recorded beside the score.


## try it

Run the same provider terminal error twice. In the first run the oracle has already passed. In the second run the oracle failed. Say both outcomes out loud before you open the window, then check yourself against the guard.

the decisive line is `scripts/lemmings/LemScore/Classify.fs:326#oraclePassed`.

```proof
sed -n '322,339p' scripts/lemmings/LemScore/Classify.fs
---
let outcomeOf (facts: RunFacts) : Outcome * string * ProviderKind option =
  let provider = providerKind facts
  let oraclePassed = (facts.Oracle = OraclePassed)
  match provider with
  | Some kind when not oraclePassed ->
    ProviderQuota, sprintf "provider terminal error (%s), exit %d; not a SageFs result" (ProviderKind.toString kind) facts.CmdcExit, Some kind
  | _ ->
    match facts.CmdcExit with
    | e when e = CmdcExit.authError ->
      HarnessError, "Command Code could not authenticate inside the sandbox (exit 3): the credentials bind is wrong", None
    | _ when streamIsEmpty facts.Stream && not (timedOut facts) ->
      HarnessError, sprintf "cmdc produced no event stream (exit %d)" facts.CmdcExit, None
    | _ ->
      match facts.Oracle with
      | OraclePassed ->
        match needsRecovery facts with
        | true -> PassWithRecovery, "the oracle passed after at least one recovery", None
        | false -> Pass, "the oracle passed with no SageFs error and nothing left behind", None
```

The guard at `| Some kind when not oraclePassed` holds the provider error back while the oracle stands. With `OraclePassed` the run falls through the `| _ ->` arm and scores `Pass` or `PassWithRecovery`. With `OracleFailed` it also falls through, and the oracle's own branch scores the run. The provider error becomes `ProviderQuota` only while the oracle has not passed.


The second proof opens the product-error predicate. Its first guard removes the lemming's eval failure before the refusal checks run.

the decisive line is `scripts/lemmings/LemScore/Classify.fs:95#ToolErrored`.

```proof
sed -n '92,101p' scripts/lemmings/LemScore/Classify.fs
---
let isSagefsError (call: ToolCall) : bool =
  match call.Outcome with
  | _ when isEvalFailure call -> false
  | ToolErrored | ToolDeniedByPolicy -> true
  | ToolNeverFinished -> false
  | ToolSucceeded ->
    let text = call.Text.TrimStart()
    errorPrefixes |> List.exists (fun p -> text.StartsWith(p, StringComparison.OrdinalIgnoreCase))
    || call.Text.Contains nextHint
    || jsonSaysFailed call.Text
```

</details>
