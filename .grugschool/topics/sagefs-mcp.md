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

<figure class="toy-figure" data-concepts="worker-per-session, typed-refusal, call-time-tool-gate, connection-identity, fanout-ledger">
<div class="toy" data-toy="trace-model" data-model="sagefs-mcp" data-title="Where does a tool call run, and who is allowed?"></div>
<figcaption>Move the execution site, failure shape, gate timing, caller identity and fan-out policy.</figcaption>
</figure>

## why

Every MCP tool routes through the session manager.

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
caption: An admission gate refuses when it is full and the read loop routes each reply by id. A tool call reaches one worker through four gates.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

SageFs keeps no local embedded FSI session in the MCP layer, so the project load, compiler and user code stay in a worker process that can fail without taking the daemon with it (`SageFs/Mcp.fs:22#implementations`, `SageFs/Mcp.fs:23#embedded`).

Failures keep their type. `blockerKindOf` maps each `SageFsError` case to a friction `BlockerKind` with an exhaustive match. The old classifier scanned rendered text and let a broad substring beat a narrower rule. The typed map makes a wording edit harmless and a new error case a compile error (`SageFs/McpTools.fs:29#compiler-checked`, `SageFs/McpTools.fs:110#re-parses`).

ADR-6 separates the full tool catalog from the call-time state gate. A caller without a member token sees every tool in `tools/list`, even while a session is warming. `requireToolFor` probes the target worker and checks availability against live state (`SageFs/Mcp.fs:639#requireToolFor`). A warming or timed-out probe parks on `AwaitReady`; a successful wait checks the tool against Ready. A crashed host checks the tools that remain valid in Faulted, so reset can pass while other tools receive the crash. `enforceToolCallGate` composes identity, route, authority and state checks by intersection (`SageFs/Mcp.fs:838#enforceToolCallGate`).

Caller identity comes from the bound connection. A member token names the member, a stdio client key survives reconnects, and the transport session id names an ordinary MCP connection. The self-declared agent name is the fallback for an unbound direct call (`SageFs/McpAmbientCaller.fs:28#BOUND`, `SageFs.Core/MemberTable.fs:160#ConnectionIdentity`). `SessionMap` uses that resolved key, so two connections can claim the same label without sharing a session.

Notification fan-out judges each connection by its own writes. A failed send releases the connection. A backlog past 262,144 unfinished bytes releases it too. A slow send under the ceiling stays alive because a starved pool or a busy reader can take time (`SageFs.Core/McpFanout.fs:159#262_144L`, `SageFs.Core/McpFanout.fs:238#slow`). The ledger tracks unfinished bytes and late faults so the next broadcast can drop a connection that failed after the previous wait ended (`SageFs/McpServer.fs:48#FanoutLedger`).

</details>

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

```diagram
kind: flow
tag: cached plan
title: one plan per type, built once
sub: one first error kept in document order
node: cream | reply sheets | +reply 1; +reply 2; +reply 3; about 276 KB each
node: amber | plan for Response | +PlanSlot; +planCache; +lock; +published after children fill
node: rust | decode stops on first error | +MissingField: document order; +NotJson: broken syntax
node: moss | later readers | +placeholders until published
footer: cost is paid once; the reason travels back typed.
caption: One plan carries later replies and bad shapes land in typed trays. The fan-out ledger keeps each connection's buffered writes bounded.
```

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
