---
tier: 4
class: architectural-interpretation
concepts: pure-plan-confirm, name-the-session
covers: SageFs.Core/ConfirmationPolicy.fs, SageFs.Core/SessionAccess.fs, SageFs.Core/Affordances.fs
already: You know an MCP tool call reaches a daemon that serves several clients and several sessions.
learns: This page reads the two decisions at the MCP boundary, so you can say which one asks a person and which one refuses a call on another member's session.
tools: proof, grill, quiz-why, claim
breadth: subsystem
depth: mechanism
competency: own the confirmation and session-access boundary by saying which decision asks a person, which refuses a call, and what each decision reads
tests: SageFs.Tests/McpToolGateTests.fs, SageFs.Tests/SessionAccessTests.fs
---

# one prompt asks a person, one refusal protects a session

## why

A tool call crosses two different decisions before a body runs. The confirmation decision asks about the tool alone. It reads the loss map, and the session, its creator and its activity do not change the answer (SageFs.Core/ConfirmationPolicy.fs:9#creator). The one tool in that map is `manage_local_data`, which clears local stores that belong to no session (SageFs.Core/ConfirmationPolicy.fs:6#manage_local_data).

The session access decision answers a different question. A bound member that did not make the session is refused unless it is the conductor of the cohort or the operator (SageFs.Core/SessionAccess.fs:16#unless). The label on `tools/list` is a third thing. It tells a client that a tool is destructive and decides nothing here (SageFs.Core/Affordances.fs:1245#decides).

The prompt text names what a person would lose. The confirmation type carries that loss from the map to the question (SageFs.Core/ConfirmationPolicy.fs:21#take).

```proof
grep -n 'asks is `manage_local_data`' SageFs.Core/ConfirmationPolicy.fs
---
6:/// asks is `manage_local_data`, which clears the local stores
```

The refusal side does not ask the person. It looks up the caller.

```proof
grep -n 'The one refusal' SageFs.Core/SessionAccess.fs
---
15://   `SessionAccess` (this file)       The one refusal.
```

<figure class="thesis-diagram">
  <img src="art/cadence-b-mcp-gate.svg" alt="A tool call crosses stamps for connection identity, route, call-time gate and state, while refusals sort into typed bins below the path.">
  <figcaption>One call crosses several gates that read different facts.</figcaption>
</figure>

## what breaks

Putting the prompt on every tool that looks destructive would ask a person for the stop, reset and switch calls that happen all day. The source names those as normal steps of MCP use (SageFs.Core/ConfirmationPolicy.fs:5#never). Asking a person to approve a call on another member's session would let an agent answer its way past a member boundary. The refusal uses the caller's identity instead of a question.

A prompt that says only "allow this?" gives the person nothing to check. The map stores the loss beside the tool, so the question can name the local stores it would clear.

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="A facts slip feeds a pure standing press with three doors; a plan ticket holds a confirmation clip bound to its id, and a guard arch refuses a symlink that escapes the managed root.">
  <figcaption>The plan carries one named confirmation clip, and the guard refuses a path outside its root.</figcaption>
</figure>

## where it fits

Read `hygiene-decisions` for the plan a prompt confirms. Read `sagefs-route-refusal` for the dashboard rule that names a session before a mutation. `sagefs-mcp` shows the tool gate that publishes the destructive label.

## try it

Follow one tool call through both decisions. First read the pure decision, which takes only a tool name and returns a confirmation or nothing (SageFs.Core/ConfirmationPolicy.fs:25#decide).

```proof
grep -n 'let decide (tool: ToolName)' SageFs.Core/ConfirmationPolicy.fs
---
25:let decide (tool: ToolName) : Confirmation =
```

Then call `manage_local_data` and read the named loss in the prompt. Call `stop_session` as a bound member who did not make the session and read the refusal. Find both calls on `tools/list` with their destructive label.

The source records the reason for the one prompt with a date and a name. It holds no count of prompts that a person declined. This page claims the owner of each decision and leaves the prompt's effect on people to the tree's own record.
