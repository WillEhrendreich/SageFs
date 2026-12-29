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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="scoring stays pure so failure and recovery stay separate" data-config="%5B%7B%22title%22%3A%22Pure%20classification%22%2C%22detail%22%3A%22The%20classifier%20turns%20measured%20facts%20into%20one%20closed%20outcome.%22%7D%2C%7B%22title%22%3A%22Recovery%20standing%22%2C%22detail%22%3A%22outcomeOf%20gives%20the%20oracle%20authority%20while%20keeping%20other%20failures%20visible.%22%7D%2C%7B%22title%22%3A%22Eval%20red%20step%22%2C%22detail%22%3A%22A%20failed%20eval%20of%20the%20lemming's%20code%20belongs%20to%20the%20red%20step%20of%20the%20learning%20loop.%22%7D%2C%7B%22title%22%3A%22Setup%20blocked%22%2C%22detail%22%3A%22The%20classifier%20turns%20measured%20facts%20into%20one%20closed%20outcome.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

The classifier turns measured facts into one closed outcome.

<figure class="thesis-diagram">
  <img src="art/diagram-values-states.svg" alt="A paper-cutout diagram: one diagnostic slip with four labelled compartments feeds a timber wall of four named eval doors with no fifth; a value-or-typed-error parcel sits beside them, and a bench turns merge evidence into one named answer.">
  <figcaption>Measured facts land in one closed outcome. The vocabulary names every case, so a new failure cannot slip through as prose.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

It reads no files and opens no network connection, so a test can supply the whole situation and check the decision (`scripts/lemmings/LemScore/Classify.fs:2#Pure`). `RunFacts` carries the parsed stream, process exit, oracle output, cleanup state and leftover sessions (`scripts/lemmings/LemScore/Classify.fs:16#kept`). The outcome vocabulary stays closed (`scripts/lemmings/LemScore/Types.fs:1#closed`).

`outcomeOf` gives the oracle authority while keeping other failures visible. A provider error becomes `ProviderQuota` only when the oracle has not passed (`scripts/lemmings/LemScore/Classify.fs:327#ProviderQuota`). `OraclePassed` becomes `PassWithRecovery` when the run needed recovery and `Pass` when it did not (`scripts/lemmings/LemScore/Classify.fs:338#PassWithRecovery`). `OracleNotRun` becomes `HarnessError`. A failed oracle after a clean finish becomes `Fail`.

A failed eval of the lemming's code belongs to the red step of the learning loop. `isEvalFailure` recognizes the `Error: Evaluation failed` prefix on eval tools (`scripts/lemmings/LemScore/Classify.fs:82#Evaluation`). `isSagefsError` excludes that case before it counts tool failures. When the oracle also fails, a setup error with no successful eval returns `Blocked` (`scripts/lemmings/LemScore/Classify.fs:348#succeeded`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Eval%20red%20step%22%2C%22detail%22%3A%22Counting%20every%20eval%20error%20as%20a%20product%20error%20turns%20ordinary%20red%20steps%20into%20recovery%20and%20hides%20the%20distinction%20the%20score%20exists%20to%20keep.%22%7D%2C%7B%22title%22%3A%22Recovery%20standing%22%2C%22detail%22%3A%22The%20classifier%20turns%20measured%20facts%20into%20one%20closed%20outcome.%22%7D%2C%7B%22title%22%3A%22Eval%20red%20step%22%2C%22detail%22%3A%22A%20failed%20eval%20of%20the%20lemming's%20code%20belongs%20to%20the%20red%20step%20of%20the%20learning%20loop.%22%7D%2C%7B%22title%22%3A%22Setup%20blocked%22%2C%22detail%22%3A%22The%20classifier%20turns%20measured%20facts%20into%20one%20closed%20outcome.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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

<figure class="thesis-diagram">
  <p><em>Figure omitted: A paper-cutout diagram: a model's report slip stops at a timber boundary; inside, an oracle reads a stream slip, a diff slip and a filesystem slip; one verdict slip passes out through the gate, and a dashed empty slot marks the harness error when no oracle is named.</em></p>
  <figcaption>The oracle's verdict is one input to the score. Provider error, stream, cleanup and recovery still decide the outcome.</figcaption>
</figure>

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

<figure class="thesis-diagram">
  <p><em>Figure omitted: One exit code, a passing suite summary and an untouched test folder feed a bench where a grug stamps one pass seal.</em></p>
  <figcaption>An exit code, a suite summary and a protected test folder feed one bench that stamps a single pass.</figcaption>
</figure>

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
