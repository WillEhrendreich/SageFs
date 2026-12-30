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

<figure class="toy-figure" data-concepts="result-carries-failure">
<div class="toy" data-toy="result-bind" data-title="Which types does checkSupported inspect?" data-first="Request" data-second="Response" data-error="NotRepresentable"></div>
<figcaption>Simulate an unsupported protocol type. Result.bind runs the next check only after Ok.</figcaption>
</figure>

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
concepts: records-name-fields, closed-unions-name-states, exhaustive-matches-force-changes, result-carries-failure
caption: A record names its fields. A closed union names its doors. Result carries both halves.
```

## why

a record gives related facts one name and one field per fact.

```diagram
kind: flow
tag: routing
title: an id, a waiter, one ending
sub: cancel rides the same id; grace decides who settles the ticket
node: cream | dispatch desk | +fresh int64 id; +stamp waiter on pending board
node: stone | pending board | +id 41 → waiter; +id 42 → waiter; +id 43 → silent, still here
node: moss | read loop routes by id | +every Response case listed; +no wildcard; +new case fails the build
node: amber | admission and ending | +256 calls wait; +full → named refusal; +first HostEnd sweeps all
footer: silence ceiling reports HostSilent and keeps the ticket.
caption: The read loop names every case and leaves no wildcard. byGit answers every merge-evidence case the same way.
```

```diagram
kind: flow
tag: protocol
title: one source sheet, cut into two processes
sub: a check at host start stops an unsupported shape before a reply
node: cream | FsiProtocol.fs | +Request / Response; +BCL + FSharp.Core only; +one source ships in both processes
node: amber | worker | +SageFs.Core; +one plan per type; +later values ride through it
node: stone | isolated host | +checkSupported at host start; +NotRepresentable stops before a reply
node: rust | door stays shut | +unsupported shape never reaches a reply
footer: the shape is proved before the host takes a request.
caption: A typed NotRepresentable seal stops at the shape gate. Result carries that failure in the same channel as success.
```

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

## what breaks

If a caller cancels a queued evaluation, the host reports `EvalNeverRan`. An evaluation stopped after it started is `EvalInterrupted`. A single “cancelled” label loses that distinction.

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
