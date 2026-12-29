---
tier: 1
concepts: records-name-fields, closed-unions-name-states, exhaustive-matches-force-changes, result-carries-failure
covers: SageFs.FsiHost/FsiProtocol.fs, SageFs.Core/WorkspaceHygiene.fs
already: You can read an F# record type and a discriminated union in a source file.
learns: This page reads the FsiProtocol records and closed unions, so you can name every state and failure a protocol value can carry, including the ones that never ran.
tools: proof, grill, quiz-why, demon-watch, claim, oracle
breadth: subsystem
depth: mechanism
competency: read a protocol value and name every state and failure it can carry, including the ones that never ran
tests: SageFs.Tests/FsiProtocolTests.fs, SageFs.Tests/WorkspaceHygieneTests.fs
claims: eval-outcome-closed-union
---

# name the fields, name the states, carry the failure

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="name the fields, name the states, carry the failure" data-config="%5B%7B%22title%22%3A%22Records%20name%20fields%22%2C%22detail%22%3A%22a%20record%20gives%20related%20facts%20one%20name%20and%20one%20field%20per%20fact.%22%7D%2C%7B%22title%22%3A%22Closed%20unions%20name%20states%22%2C%22detail%22%3A%22a%20closed%20discriminated%20union%20names%20every%20state%20a%20value%20can%20hold.%22%7D%2C%7B%22title%22%3A%22Exhaustive%20matches%20force%20changes%22%2C%22detail%22%3A%22an%20exhaustive%20match%20makes%20a%20new%20state%20visible%20to%20the%20compiler.%22%7D%2C%7B%22title%22%3A%22Result%20carries%20failure%22%2C%22detail%22%3A%22Result%20carries%20failure%20beside%20success.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/diagram-values-states.svg" alt="A named record slip, a wall of four named state doors with no fifth slot, and a two-compartment Result parcel; a match bench below turns every merge-evidence slip into a named answer, and a wildcard slip lies torn beside it">
<figcaption>A record names its fields. A closed union names its doors. Result carries both halves.</figcaption>
</figure>

## why

a record gives related facts one name and one field per fact.

<figure class="thesis-diagram">
  <img src="art/cadence-a-host-id.svg" alt="A read loop matches each reply to its id and lists every Response case with no wildcard; a silence ceiling leaves one ticket on the pending board.">
  <figcaption>The read loop names every case and leaves no wildcard. byGit answers every merge-evidence case the same way.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/wire-contract.svg" alt="One protocol sheet is cut into a worker and an isolated host, and a NotRepresentable seal holds the host door shut at the shape gate.">
  <figcaption>A typed NotRepresentable seal stops at the shape gate. Result carries that failure in the same channel as success.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

FsiDiagnostic holds severity, error number, message and source range together (SageFs.FsiHost/FsiProtocol.fs:37#ErrorNumber). a field rename then reaches every construction and read instead of hiding in a string key.

a closed discriminated union names every state a value can hold. EvalOutcome has success, failure, interruption and the separate state for work cancelled before it ran (SageFs.FsiHost/FsiProtocol.fs:47#EvalSucceeded). EvalNeverRan is not an interrupted eval, because no code ran.

the decisive line is SageFs.FsiHost/FsiProtocol.fs:47#EvalSucceeded.

```proof
sed -n '35,51p' SageFs.FsiHost/FsiProtocol.fs
---
type FsiDiagnostic =
  { Severity: DiagnosticSeverity
    ErrorNumber: int
    Subcategory: string
    Message: string
    StartLine: int
    StartColumn: int
    EndLine: int
    EndColumn: int }

/// How a submission ended. Compile errors arrive as `EvalFailed` plus diagnostics.
type EvalOutcome =
  | EvalSucceeded
  | EvalFailed of message: string
  | EvalInterrupted
  /// The eval was still queued behind another one when its caller cancelled it: it never ran, nothing was evaluated.
  | EvalNeverRan
```

an exhaustive match makes a new state visible to the compiler. byGit handles real dirty files first, then unmerged commits, undecidable merge evidence, generated-only changes and a clean merge (SageFs.Core/WorkspaceHygiene.fs:630#MergeEvidence.UnmergedCommits). a new MergeEvidence case needs a new answer here before the code compiles.

the decisive line is SageFs.Core/WorkspaceHygiene.fs:630#MergeEvidence.UnmergedCommits.

```proof
sed -n '623,635p' SageFs.Core/WorkspaceHygiene.fs
---
let private byGit (merge: MergeEvidence) (changes: ChangedFile list) : Standing =
  let real = changes |> List.filter (fun f -> f.Origin = ChangeOrigin.Real)
  let generated = changes |> List.filter (fun f -> f.Origin <> ChangeOrigin.Real)
  match NonEmpty.tryOfList real with
  | Some files -> Standing.DirtyReal files
  | None ->
    match merge with
    | MergeEvidence.UnmergedCommits commits -> Standing.CleanButUnmerged commits
    | MergeEvidence.MergeNotDecidable why -> Standing.Unknown why
    | MergeEvidence.MergedInto how ->
      match NonEmpty.tryOfList generated with
      | Some files -> Standing.DirtyGenerated(files, how)
      | None -> Standing.Merged how
```

Result carries failure beside success. checkSupported walks every protocol type and binds the next check only after the previous one succeeds (SageFs.FsiHost/FsiProtocol.fs:284#Proves). the caller can match the error without catching an exception.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Result%20carries%20failure%22%2C%22detail%22%3A%22a%20loose%20string%20for%20an%20eval%20outcome%20lets%20one%20caller%20treat%20failure%20as%20success.%22%7D%2C%7B%22title%22%3A%22Records%20name%20fields%22%2C%22detail%22%3A%22a%20wildcard%20match%20hides%20a%20new%20merge%20state%20until%20a%20worktree%20gets%20the%20wrong%20standing.%22%7D%2C%7B%22title%22%3A%22Closed%20unions%20name%20states%22%2C%22detail%22%3A%22throwing%20for%20an%20unsupported%20protocol%20type%20makes%20malformed%20input%20escape%20the%20decoder.%22%7D%2C%7B%22title%22%3A%22Result%20carries%20failure%22%2C%22detail%22%3A%22Result%20carries%20failure%20beside%20success.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

a loose string for an eval outcome lets one caller treat failure as success.

<details class="breaks-more">
<summary>more failure modes</summary>

a closed union forces each caller to name every outcome, including interruption and the queued cancel where nothing executed (SageFs.FsiHost/FsiProtocol.fs:49#EvalInterrupted).

a wildcard match hides a new merge state until a worktree gets the wrong standing. the explicit branches turn that omission into a compiler error (SageFs.Core/WorkspaceHygiene.fs:631#MergeEvidence.MergeNotDecidable).

throwing for an unsupported protocol type makes malformed input escape the decoder. Result keeps NotRepresentable in the same typed channel as NotJson and MissingField (SageFs.FsiHost/FsiProtocol.fs:224#encoded).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

`daemon-worker-process-model` drew the process boundary; this page shows what crosses it. session messages are values, states are closed unions, and failures travel as `Result`. `wire-contract` uses these values on the boundary. `hygiene-decisions` uses the same states to decide what may be removed. later pages assume that a new case has nowhere quiet to hide.

## try it

1. add a hypothetical EvalOutcome case and list every match that would need an answer.
2. add a hypothetical MergeEvidence case and find the compiler's stop in byGit.
3. run the Result window below. follow the bind from Request to Response, then predict the first error that stops the walk.

Worked answers: (1) every EvalOutcome match without a wildcard stops the build, one error per match. (2) `byGit` has no wildcard, so the compiler stops there and names the missing case. (3) the fold stops at the first type the codec cannot represent and returns that error.

the decisive line is SageFs.FsiHost/FsiProtocol.fs:287#List.fold.

```proof
sed -n '280,295p' SageFs.FsiHost/FsiProtocol.fs
---
      |> Seq.collect (fun case -> case.GetFields() |> Seq.map (fun f -> f.PropertyType))
      |> all
    else Result.Error(NotRepresentable(string t))

/// Proves every type the protocol mentions is representable by the codec. Run at host start and in tests.
let checkSupported () : Result<unit, ProtocolError> =
  [ typeof<Request>; typeof<Response> ]
  |> List.fold (fun acc t -> acc |> Result.bind (fun () -> isSupported Set.empty t)) (Result.Ok())

// ---- the plan for a type: worked out ONCE, then read and written through ---------------------
//
// Reflection answers (is this a record? which fields? which union case has this name? how do I build one?) are the
// same for every value of a type, and a live-testing reply carries hundreds of thousands of values. So each type is
// examined exactly once into a `Plan`, cached by type, and every later value is read or written through the plan:
// no `FSharpType.*` lookup, no `UnionCaseInfo.Name`, no `GetFields()`, no `MakeGenericType` per value.

```

</details>
