---
tier: 5
requires: one-message, effect-edge
concepts: worker-per-session, typed-refusal, call-time-tool-gate, connection-identity, fanout-ledger
covers: SageFs/Mcp.fs, SageFs/McpAmbientCaller.fs, SageFs/McpTools.fs, SageFs/McpServer.fs, SageFs.Core/McpFanout.fs, SageFs.Core/MemberTable.fs
already: You know daemon state changes enter as one message and effects cross one injected edge.
learns: This page reads the MCP layer, so you can say why tool work routes into a worker, how the call-time gate composes, and what the fan-out ledger judges.
tools: proof, grill, quiz-why, demon-watch, fit-map
---

# tool calls route to workers with typed refusals

## why

Every MCP tool routes through the session manager. SageFs keeps no local embedded FSI session in the MCP layer, so the project load, compiler and user code stay in a worker process that can fail without taking the daemon with it (`SageFs/Mcp.fs:22#implementations`, `SageFs/Mcp.fs:23#embedded`).

Failures keep their type. `blockerKindOf` maps each `SageFsError` case to a friction `BlockerKind` with an exhaustive match. The old classifier scanned rendered text and let a broad substring beat a narrower rule. The typed map makes a wording edit harmless and a new error case a compile error (`SageFs/McpTools.fs:29#compiler-checked`, `SageFs/McpTools.fs:110#re-parses`).

ADR-6 separates the full tool catalog from the call-time state gate. A caller without a member token sees every tool in `tools/list`, even while a session is warming. `requireToolFor` probes the target worker and checks availability against live state (`SageFs/Mcp.fs:642#requireToolFor`). A warming or timed-out probe parks on `AwaitReady`; a successful wait checks the tool against Ready. A crashed host checks the tools that remain valid in Faulted, so reset can pass while other tools receive the crash. `enforceToolCallGate` composes identity, route, authority and state checks by intersection (`SageFs/Mcp.fs:841#enforceToolCallGate`).

<figure class="thesis-diagram">
  <img src="art/cadence-b-mcp-gate.svg" alt="A caller's tool slip crosses four stamps for identity, route, authority and state on its way to a worker. A chute below sorts typed refusals into bins, and a fan-out ledger drops a connection past its byte ceiling while leaving a slow healthy write alone.">
  <figcaption>The catalog lists tools; four call-time gates admit the call into one worker.</figcaption>
</figure>

Caller identity comes from the bound connection. A member token names the member, a stdio client key survives reconnects, and the transport session id names an ordinary MCP connection. The self-declared agent name is the fallback for an unbound direct call (`SageFs/McpAmbientCaller.fs:28#BOUND`, `SageFs.Core/MemberTable.fs:160#ConnectionIdentity`). `SessionMap` uses that resolved key, so two connections can claim the same label without sharing a session.

Notification fan-out judges each connection by its own writes. A failed send releases the connection. A backlog past 262,144 unfinished bytes releases it too. A slow send under the ceiling stays alive because a starved pool or a busy reader can take time (`SageFs.Core/McpFanout.fs:159#262_144L`, `SageFs.Core/McpFanout.fs:238#slow`). The ledger tracks unfinished bytes and late faults so the next broadcast can drop a connection that failed after the previous wait ended (`SageFs/McpServer.fs:48#FanoutLedger`).

<figure class="thesis-diagram">
  <img src="art/cadence-b-mcp-gate.svg" alt="A tool call crosses stamps for identity, a route through a session manager to a worker with no embedded FSI, a call-time probe and a state check, with typed refusals beneath.">
  <figcaption>Tool work crosses one route into a worker, and refusals keep their type beside the error.</figcaption>
</figure>

## what breaks

A local FSI session inside the MCP layer gives the daemon two sources of truth. The dashboard and the tool answer can disagree, and a worker crash becomes hard to tell from a tool bug.

Classifying rendered text makes telemetry depend on wording. A message edit can silently move an event into another blocker. The exhaustive map keeps the decision beside the error algebra.

Treating `tools/list` as permission runs code against a session that cannot serve it. The catalog tells an agent what exists. The call-time gate proves what the target session can do now, including whether a warming worker became Ready or a crashed host needs reset.

Keying `SessionMap` by the declared name lets two clients share one entry. One client's session id becomes the other's, and a later call lands in the wrong REPL.

A blocking send to every subscriber lets one stalled reader stop the rest. A fixed short cancel also drops clients that are reading when the pool is busy. The backlog policy drops connections that stopped reading and leaves slow healthy writes alone.

## where it fits

Read `sagefs-loop` first for the message and effect path that a tool call joins. Then read `SageFs/Mcp.fs` for routing, `SageFs/McpAmbientCaller.fs` and `SageFs.Core/MemberTable.fs` for identity, and `SageFs/McpTools.fs` for typed refusals. `SageFs/McpServer.fs` and `SageFs.Core/McpFanout.fs` own notification delivery. `sagefs-session-target` shows the dashboard's own per-connection naming of the same sessions. `confirmation-boundary-owner` names the two decisions a tool call crosses before its body runs. `work-admission-alternatives` weighs the lease a tool call may ask for before expensive work.

<figure class="thesis-diagram">
  <img src="art/cadence-b-mcp-gate.svg" alt="A fan-out ledger drops a connection past its buffered-byte ceiling while leaving a slow healthy write alone.">
  <figcaption>The fan-out ledger drops a stalled connection and leaves a slow healthy write alone.</figcaption>
</figure>

## try it

The first arms show the shape of the mapping. `AmbiguousSessions` has its own blocker, and the match has no wildcard arm.

the decisive line is SageFs/McpTools.fs:43#AmbiguousSessions.

```proof
sed -n '39,46p' SageFs/McpTools.fs
---
let blockerKindOf : SageFs.SageFsError -> SageFs.Features.FrictionTelemetryTypes.BlockerKind = function
  | SageFs.SageFsError.ToolNotAvailable _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.AffordanceMismatch
  | SageFs.SageFsError.SessionNotFound _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionMissing
  | SageFs.SageFsError.NoActiveSessions -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionMissing
  | SageFs.SageFsError.AmbiguousSessions _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionAmbiguous
  | SageFs.SageFsError.SessionCreationFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.NeedsRebuild _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.DuplicateSession _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
```

The gate probes the worker before it admits a state-gated tool. Warming and timed-out probes wait for Ready. A crashed host keeps only the tools available in Faulted, and a failed wait reports the timeout that actually happened.

the decisive line is SageFs/Mcp.fs:642#requireToolFor.

```proof
grep -n -E 'let private requireToolFor|GateProbe.Answered state when|GateProbe.Answered state ->|GateProbe.HostCrashed crash|GateProbe.TimedOut waited|AwaitReady \(toSessionId sessionId\)|Affordances.checkToolAvailability|SageFsError.FsiHostCrashed crash|SageFsError.WorkerTimeout' SageFs/Mcp.fs
---
624:            GateProbe.HostCrashed crash
642:  let private requireToolFor (ctx: McpContext) (sessionId: string) (toolName: string) (bound: TimeSpan) : Task<Result<unit, string>> =
646:      | GateProbe.Answered state when state = SessionState.WarmingUp ->
647:        match! ctx.SessionOps.AwaitReady (toSessionId sessionId) Timeouts.rebuildReadyWait with
650:            Affordances.checkToolAvailability SessionState.Ready toolName
657:            Affordances.checkToolAvailability state toolName
659:      | GateProbe.Answered state ->
661:          Affordances.checkToolAvailability state toolName
665:      | GateProbe.HostCrashed crash ->
667:          Affordances.checkToolAvailability SessionState.Faulted toolName
668:          |> Result.mapError (fun _ -> SageFsError.describeForAgent (SageFsError.FsiHostCrashed crash))
669:      | GateProbe.TimedOut waited ->
672:        match! ctx.SessionOps.AwaitReady (toSessionId sessionId) Timeouts.rebuildReadyWait with
675:            Affordances.checkToolAvailability SessionState.Ready toolName
680:          return Error (SageFsError.describeForAgent (SageFsError.WorkerTimeout (sessionId, "status check", waited.TotalSeconds)))
```
