---
tier: 4
concepts: worker-per-session, typed-refusal, connection-identity, fanout-ledger
covers: SageFs/Mcp.fs, SageFs/McpTools.fs, SageFs/McpServer.fs
---

# a tool call is a routed worker call, and its refusal is typed

## why

SageFs has no in-process FSI session for MCP callers. Every tool routes through the session manager (SageFs/Mcp.fs:22#implementations), and the file says there is no local embedded session (SageFs/Mcp.fs:23#embedded). A session is a worker process the daemon supervises. That choice puts the project load, the compiler and the user's code in a process that can die without taking the daemon with it.

Failures keep their type. `blockerKindOf` maps `SageFsError` to a friction `BlockerKind` with one arm per case (SageFs/McpTools.fs:29#mapping). It replaced a classifier that scanned rendered text for keywords (SageFs/McpTools.fs:30#classifyFrictionOutcome), and that classifier had a precedence bug where a broad match beat the narrow one (SageFs/McpTools.fs:35#narrowed). The mapping is exhaustive, so a new error case fails the build until it has an arm. Nothing parses display text (SageFs/McpTools.fs:110#parses).

Caller identity comes from the transport. The daemon binds the calling connection per call, and the capability policy is read once from the environment (SageFs/Mcp.fs:79#GetEnvironmentVariable). The session map is keyed by that bound identity, and an agent that has not called a tool inside the staleness window is treated as gone (SageFs/Mcp.fs:148#Staleness). The reaper reads the owner ledger and the same presence tracker (SageFs/Mcp.fs:201#housekeeping).

Notifications use one fan-out path. Releasing a target forgets the connection and disposes its server (SageFs/McpServer.fs:45#Releasing), which closes the transport and returns the write buffer (SageFs/McpServer.fs:57#DisposeAsync). A `FanoutLedger` remembers what was released (SageFs/McpServer.fs:48#FanoutLedger), and the standard policy uses the configured send timeout (SageFs/McpServer.fs:49#mcpNotificationSend). A failed send or a backlog past the policy drops that connection from the fan-out (SageFs/McpServer.fs:84#pruning). A slow reader is one target's problem (SageFs/McpServer.fs:113#logging).

## what breaks

A local session inside the MCP layer gives the daemon two sources of truth. The tool result and the dashboard disagree, and a worker crash cannot be distinguished from a tool bug.

Failure text parsing makes the classification depend on wording, so a message edit silently reclassifies the event. The typed mapping costs one arm per case and cannot drift.

Keying the session map by a self-declared name lets two clients that picked the same name share one entry. One client's session id becomes the other's, and the second call lands in the wrong REPL.

A blocking send to every subscriber lets one stalled tab stop the rest. The ledger and the policy exist so a dead connection leaves the set.

## where it fits

Read .grugschool/start.md first, then `SageFs/Mcp.fs` for routing and identity, `SageFs/McpTools.fs` for the error mapping, and `SageFs/McpServer.fs` for the notification fan-out. This topic sits above the loop: a tool call becomes a worker message, the worker answer becomes a `SageFsMsg`, and the dashboard and the agent see the same session state.

## try it

Open `SageFs/McpTools.fs` at `blockerKindOf`. Add a case to `SageFsError` and build. The compiler names the missing arm, which is the check the design buys. Run the proof to see the mapping's shape.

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
