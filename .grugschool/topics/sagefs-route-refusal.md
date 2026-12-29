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

## why

<figure class="toy-figure" data-concepts="name-the-session">
<div class="toy" data-toy="session-route" data-title="Where will the edit go?"></div>
<figcaption>A and B stand for valid session IDs. Omit the ID and the route can pick a target only when one session exists.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

One live session and no id still works. Several sessions and no id returns `AmbiguousSessions` with the candidates, because the ambient pointer can move (`SageFs/DashboardTypes.fs:101#unambiguous`). No sessions at all is its own refusal, and an unknown id says so by name.

The Evaluate click makes the same choice before it runs code, and each refusal keeps the code in the box (`SageFs/DashboardRequests.fs:45#String.IsNullOrWhiteSpace`). A blank code, a missing session and an invalid id are three separate reasons, so the reader can fix the one that fired.

</details>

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
