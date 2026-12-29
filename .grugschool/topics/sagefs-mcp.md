---
tier: 5
requires: one-message, effect-edge
concepts: worker-per-session, typed-refusal, call-time-tool-gate, connection-identity, fanout-ledger
covers: SageFs/Mcp.fs, SageFs/McpAmbientCaller.fs, SageFs/McpTools.fs, SageFs/McpServer.fs, SageFs.Core/McpFanout.fs, SageFs.Core/MemberTable.fs
already: You know daemon state changes enter as one message and effects cross one injected edge.
learns: This page reads the MCP layer, so you can say why tool work routes into a worker, how the call-time gate composes, and what the fan-out ledger judges.
tools: proof, grill, quiz-why, demon-watch, fit-map
task: mcp-tool-gate-drill
---

# tool calls route to workers with typed refusals

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="tool calls route to workers with typed refusals" data-config="%5B%7B%22title%22%3A%22Worker%20per%20session%22%2C%22detail%22%3A%22Every%20MCP%20tool%20routes%20through%20the%20session%20manager.%22%7D%2C%7B%22title%22%3A%22Typed%20refusal%22%2C%22detail%22%3A%22Failures%20keep%20their%20type.%22%7D%2C%7B%22title%22%3A%22Call%20time%20tool%20gate%22%2C%22detail%22%3A%22ADR-6%20separates%20the%20full%20tool%20catalog%20from%20the%20call-time%20state%20gate.%22%7D%2C%7B%22title%22%3A%22Connection%20identity%22%2C%22detail%22%3A%22Caller%20identity%20comes%20from%20the%20bound%20connection.%22%7D%2C%7B%22title%22%3A%22Fanout%20ledger%22%2C%22detail%22%3A%22Notification%20fan-out%20judges%20each%20connection%20by%20its%20own%20writes.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Every MCP tool routes through the session manager.

<figure class="thesis-diagram">
  <img src="art/cadence-a-host-id.svg" alt="A dispatch desk stamps ids, an admission gate refuses a full queue, and a read loop matches each reply to its waiter.">
  <figcaption>An admission gate refuses when it is full and the read loop routes each reply by id. A tool call reaches one worker through four gates.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

SageFs keeps no local embedded FSI session in the MCP layer, so the project load, compiler and user code stay in a worker process that can fail without taking the daemon with it (`SageFs/Mcp.fs:22#implementations`, `SageFs/Mcp.fs:23#embedded`).

Failures keep their type. `blockerKindOf` maps each `SageFsError` case to a friction `BlockerKind` with an exhaustive match. The old classifier scanned rendered text and let a broad substring beat a narrower rule. The typed map makes a wording edit harmless and a new error case a compile error (`SageFs/McpTools.fs:29#compiler-checked`, `SageFs/McpTools.fs:110#re-parses`).

ADR-6 separates the full tool catalog from the call-time state gate. A caller without a member token sees every tool in `tools/list`, even while a session is warming. `requireToolFor` probes the target worker and checks availability against live state (`SageFs/Mcp.fs:639#requireToolFor`). A warming or timed-out probe parks on `AwaitReady`; a successful wait checks the tool against Ready. A crashed host checks the tools that remain valid in Faulted, so reset can pass while other tools receive the crash. `enforceToolCallGate` composes identity, route, authority and state checks by intersection (`SageFs/Mcp.fs:838#enforceToolCallGate`).

Caller identity comes from the bound connection. A member token names the member, a stdio client key survives reconnects, and the transport session id names an ordinary MCP connection. The self-declared agent name is the fallback for an unbound direct call (`SageFs/McpAmbientCaller.fs:28#BOUND`, `SageFs.Core/MemberTable.fs:160#ConnectionIdentity`). `SessionMap` uses that resolved key, so two connections can claim the same label without sharing a session.

Notification fan-out judges each connection by its own writes. A failed send releases the connection. A backlog past 262,144 unfinished bytes releases it too. A slow send under the ceiling stays alive because a starved pool or a busy reader can take time (`SageFs.Core/McpFanout.fs:159#262_144L`, `SageFs.Core/McpFanout.fs:238#slow`). The ledger tracks unfinished bytes and late faults so the next broadcast can drop a connection that failed after the previous wait ended (`SageFs/McpServer.fs:48#FanoutLedger`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Worker%20per%20session%22%2C%22detail%22%3A%22A%20local%20FSI%20session%20inside%20the%20MCP%20layer%20gives%20the%20daemon%20two%20sources%20of%20truth.%22%7D%2C%7B%22title%22%3A%22Typed%20refusal%22%2C%22detail%22%3A%22Classifying%20rendered%20text%20makes%20telemetry%20depend%20on%20wording.%22%7D%2C%7B%22title%22%3A%22Call%20time%20tool%20gate%22%2C%22detail%22%3A%22Treating%20tools%2Flist%20as%20permission%20runs%20code%20against%20a%20session%20that%20cannot%20serve%20it.%22%7D%2C%7B%22title%22%3A%22Connection%20identity%22%2C%22detail%22%3A%22Keying%20SessionMap%20by%20the%20declared%20name%20lets%20two%20clients%20share%20one%20entry.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A local FSI session inside the MCP layer gives the daemon two sources of truth.

<details class="breaks-more">
<summary>more failure modes</summary>

The dashboard and the tool answer can disagree, and a worker crash becomes hard to tell from a tool bug.

Classifying rendered text makes telemetry depend on wording. A message edit can silently move an event into another blocker. The exhaustive map keeps the decision beside the error algebra.

Treating `tools/list` as permission runs code against a session that cannot serve it. The catalog tells an agent what exists. The call-time gate proves what the target session can do now, including whether a warming worker became Ready or a crashed host needs reset.

Keying `SessionMap` by the declared name lets two clients share one entry. One client's session id becomes the other's, and a later call lands in the wrong REPL.

A blocking send to every subscriber lets one stalled reader stop the rest. A fixed short cancel also drops clients that are reading when the pool is busy. The backlog policy drops connections that stopped reading and leaves slow healthy writes alone.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Three large replies pass through one plan for Response; reflection tools sit aside after the first build, and malformed input lands in MissingField or NotJson trays.">
  <figcaption>One plan carries later replies and bad shapes land in typed trays. The fan-out ledger keeps each connection's buffered writes bounded.</figcaption>
</figure>

Read `sagefs-loop` first for the message path a tool call joins. Then read `SageFs/Mcp.fs` for routing, `SageFs/McpAmbientCaller.fs` and `SageFs.Core/MemberTable.fs` for identity, and `SageFs/McpTools.fs` for typed refusals. `SageFs/McpServer.fs` and `SageFs.Core/McpFanout.fs` own delivery. `confirmation-boundary-owner` names the two decisions before a tool body runs.

## try it

The first arms show the shape of the mapping. `AmbiguousSessions` has its own blocker, and the match has no wildcard arm.

the decisive line is SageFs/McpTools.fs:42#AmbiguousSessions.

```proof
sed -n '39,46p' SageFs/McpTools.fs
---
  | SageFs.SageFsError.ToolNotAvailable _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.AffordanceMismatch
  | SageFs.SageFsError.SessionNotFound _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionMissing
  | SageFs.SageFsError.NoActiveSessions -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionMissing
  | SageFs.SageFsError.AmbiguousSessions _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionAmbiguous
  | SageFs.SageFsError.SessionCreationFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.NeedsRebuild _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.DuplicateSession _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  | SageFs.SageFsError.UnsafeSessionPath _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
```

The gate probes the worker before it admits a state-gated tool. Warming and timed-out probes wait for Ready. A crashed host keeps only the tools available in Faulted, and a failed wait reports the timeout that actually happened.

the decisive line is SageFs/Mcp.fs:639#requireToolFor.

```proof
grep -n -E 'let private requireToolFor|GateProbe.Answered state when|GateProbe.Answered state ->|GateProbe.HostCrashed crash|GateProbe.TimedOut waited|AwaitReady \(toSessionId sessionId\)|Affordances.checkToolAvailability|SageFsError.FsiHostCrashed crash|SageFsError.WorkerTimeout' SageFs/Mcp.fs
---
621:            GateProbe.HostCrashed crash
639:  let private requireToolFor (ctx: McpContext) (sessionId: string) (toolName: string) (bound: TimeSpan) : Task<Result<unit, string>> =
643:      | GateProbe.Answered state when state = SessionState.WarmingUp ->
644:        match! ctx.SessionOps.AwaitReady (toSessionId sessionId) Timeouts.rebuildReadyWait with
647:            Affordances.checkToolAvailability SessionState.Ready toolName
654:            Affordances.checkToolAvailability state toolName
656:      | GateProbe.Answered state ->
658:          Affordances.checkToolAvailability state toolName
662:      | GateProbe.HostCrashed crash ->
664:          Affordances.checkToolAvailability SessionState.Faulted toolName
665:          |> Result.mapError (fun _ -> SageFsError.describeForAgent (SageFsError.FsiHostCrashed crash))
666:      | GateProbe.TimedOut waited ->
669:        match! ctx.SessionOps.AwaitReady (toSessionId sessionId) Timeouts.rebuildReadyWait with
672:            Affordances.checkToolAvailability SessionState.Ready toolName
677:          return Error (SageFsError.describeForAgent (SageFsError.WorkerTimeout (sessionId, "status check", waited.TotalSeconds)))
```

</details>
