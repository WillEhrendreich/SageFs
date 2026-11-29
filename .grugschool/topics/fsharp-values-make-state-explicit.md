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

<figure class="thesis-diagram">
<img src="art/diagram-values-states.svg" alt="A named record slip, a wall of four named state doors with no fifth slot, and a two-compartment Result parcel; a match bench below turns every merge-evidence slip into a named answer, and a wildcard slip lies torn beside it">
<figcaption>A record names its fields. A closed union names its doors. Result carries both halves.</figcaption>
</figure>

## why

a record gives related facts one name and one field per fact. FsiDiagnostic holds severity, error number, message and source range together (SageFs.FsiHost/FsiProtocol.fs:37#ErrorNumber). a field rename then reaches every construction and read instead of hiding in a string key.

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

<figure class="thesis-diagram">
  <img src="art/diagram-values-states.svg" alt="At a match bench a grug receives merge-evidence slips named UnmergedCommits, MergeNotDecidable and MergedInto and hands back answers named CleanButUnmerged, Unknown and Merged; a torn wildcard slip lies beside the bench.">
  <figcaption>The bench gives every merge-evidence slip an answer. A new case needs one before the code compiles.</figcaption>
</figure>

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

Result carries failure beside success. checkSupported walks every protocol type and binds the next check only after the previous one succeeds (SageFs.FsiHost/FsiProtocol.fs:281#Proves). the caller can match the error without catching an exception.

<figure class="thesis-diagram">
  <img src="art/diagram-values-states.svg" alt="A timber wall holds four doors named EvalSucceeded, EvalFailed, EvalInterrupted and EvalNeverRan, with a dashed empty slot where no fifth state fits.">
  <figcaption>The four doors name every outcome, including the eval cancelled while it waited in the queue. A loose string lets failure pass as success.</figcaption>
</figure>

## what breaks

a loose string for an eval outcome lets one caller treat failure as success. a closed union forces each caller to name every outcome, including interruption and the queued cancel where nothing executed (SageFs.FsiHost/FsiProtocol.fs:49#EvalInterrupted).

a wildcard match hides a new merge state until a worktree gets the wrong standing. the explicit branches turn that omission into a compiler error (SageFs.Core/WorkspaceHygiene.fs:631#MergeEvidence.MergeNotDecidable).

throwing for an unsupported protocol type makes malformed input escape the decoder. Result keeps NotRepresentable in the same typed channel as NotJson and MissingField (SageFs.FsiHost/FsiProtocol.fs:221#encoded).

## where it fits

`daemon-worker-process-model` drew the process boundary; this page shows what crosses it. A session's messages are values, its states are closed unions, and its failures travel as `Result` rather than as an exception nobody can see across a process. Read this before the oracle lesson and before any protocol or cleanup page. `wire-contract` uses these values on the process boundary. `hygiene-decisions` uses the same closed states to decide what may be removed. later pages assume that a new case has nowhere quiet to hide.

## try it

1. add a hypothetical EvalOutcome case and list every match that would need an answer.
2. add a hypothetical MergeEvidence case and find the compiler's stop in byGit.
3. run the Result window below. follow the bind from Request to Response, then predict the first error that stops the walk.

the decisive line is SageFs.FsiHost/FsiProtocol.fs:284#List.fold.

```proof
sed -n '281,284p' SageFs.FsiHost/FsiProtocol.fs
---
/// Proves every type the protocol mentions is representable by the codec. Run at host start and in tests.
let checkSupported () : Result<unit, ProtocolError> =
  [ typeof<Request>; typeof<Response> ]
  |> List.fold (fun acc t -> acc |> Result.bind (fun () -> isSupported Set.empty t)) (Result.Ok())
```
