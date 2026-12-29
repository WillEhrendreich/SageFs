---
tier: 4
requires: connection-retarget
concepts: name-the-session, eval-refusal
covers: SageFs/DashboardTypes.fs, SageFs/DashboardRequests.fs
already: You know each browser tab targets its own session through the viewing signal.
learns: This page reads the mutating routes and the Evaluate click, so you can say why an ambiguous session is refused by name and why the code stays in the box.
tools: proof, grill, quiz-why, fit-map
---

# a mutating route names its session, or it refuses with the candidates

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a mutating route names its session, or it refuses with the candidates" data-config="%5B%7B%22title%22%3A%22Name%20the%20session%22%2C%22detail%22%3A%22A%20mutating%20route%20takes%20an%20explicit%20session%20id.%22%7D%2C%7B%22title%22%3A%22Eval%20refusal%22%2C%22detail%22%3A%22The%20Evaluate%20click%20makes%20the%20same%20choice%20before%20it%20runs%20code%2C%20and%20each%20refusal%20keeps%20the%20code%20in%20the%20box.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

A mutating route takes an explicit session id.

<details class="why-more">
<summary>more explanation and source anchors</summary>

One live session and no id still works. Several sessions and no id returns `AmbiguousSessions` with the candidates, because the ambient pointer can move (`SageFs/DashboardTypes.fs:101#unambiguous`). No sessions at all is its own refusal, and an unknown id says so by name.

The Evaluate click makes the same choice before it runs code, and each refusal keeps the code in the box (`SageFs/DashboardRequests.fs:45#String.IsNullOrWhiteSpace`). A blank code, a missing session and an invalid id are three separate reasons, so the reader can fix the one that fired.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Name%20the%20session%22%2C%22detail%22%3A%22A%20mutating%20route%20that%20reads%20the%20active%20pointer%20can%20change%20another%20tab's%20session.%22%7D%2C%7B%22title%22%3A%22Eval%20refusal%22%2C%22detail%22%3A%22One%20shared%20refusal%20for%20%5C%22no%20session%5C%22%20leaves%20the%20caller%20guessing%20between%20an%20empty%20registry%2C%20an%20ambiguous%20choice%20and%20a%20typo.%22%7D%2C%7B%22title%22%3A%22Eval%20refusal%22%2C%22detail%22%3A%22An%20Evaluate%20that%20drops%20the%20typed%20code%20on%20a%20refusal%20makes%20the%20person%20retype%20it.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A mutating route that reads the active pointer can change another tab's session.

<details class="breaks-more">
<summary>more failure modes</summary>

The refusal names the candidates so the caller can send an id.

One shared refusal for "no session" leaves the caller guessing between an empty registry, an ambiguous choice and a typo. The three answers are distinct values, and the caller acts on each differently.

An Evaluate that drops the typed code on a refusal makes the person retype it. Every refusal path leaves the code where the person wrote it.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-session-target` for the per-connection signal that names a session when the caller does. `sagefs-encoding-sinks` renders refusal text safely. `sagefs-mcp` applies the same typed-refusal habit to tool calls.

## try it

The route resolves an id, a single session, an empty registry and an ambiguous crowd. The crowd case is the refusal that keeps the ambient pointer out of the decision.

the decisive line is SageFs/DashboardTypes.fs:101#unambiguous.

```proof
sed -n '94,105p' SageFs/DashboardTypes.fs
---
        | Ok id ->
          match sessions |> List.exists (fun s -> s.Id = id) with
          | true -> Ok raw
          | false -> Error (SageFsError.SessionNotFound raw)
        | Error _ -> Error (SageFsError.SessionNotFound raw)
    | None ->
      match sessions with
      // Single client, single session: unambiguous, so this must keep working.
      | [ single ] -> Ok(SageFs.WorkerProtocol.SessionId.value single.Id)
      // Several sessions: refuse rather than read the ambient pointer.
      | _ when List.isEmpty sessions -> Error SageFsError.NoActiveSessions
      | many -> Error (SageFsError.AmbiguousSessions (describe many))
```

The Evaluate decision returns one of four refusals before any code runs, and the refusal message names the retarget the reader should do.

the decisive line is SageFs/DashboardRequests.fs:45#String.IsNullOrWhiteSpace.

```proof
sed -n '41,51p' SageFs/DashboardRequests.fs
---
module EvalRequest =
  /// Decide what an Evaluate click asks for: the typed session id and the code with its `;;` terminator, or the one
  /// reason it cannot run.
  let decide (signals: EvalSignals) : Result<WorkerProtocol.SessionId * string, EvalRefusal> =
    match String.IsNullOrWhiteSpace signals.Code with
    | true -> Result.Error EvalRefusal.BlankCode
    | false ->
      match String.IsNullOrEmpty signals.ViewingSessionId with
      | true -> Result.Error EvalRefusal.NoSessionInView
      | false ->
        match WorkerProtocol.SessionId.validate signals.ViewingSessionId with
```

</details>
