---
tier: 5
class: architectural-interpretation
concepts: bounded-admission, call-time-tool-gate
covers: SageFs.Core/ExpensiveWorkLease.fs, SageFs.Core/MemoryPressure.fs, SageFs/McpTools.fs
already: You know the daemon serves tools to agents and that a build or a test run costs more memory than an edit.
learns: This page weighs a lease against a pressure reading and against no coordination, so you can say which subsystem owns admission and what each alternative costs.
tools: proof, grill, quiz-why, fit-map
breadth: subsystem
depth: mechanism
competency: weigh the lease against a pressure signal and no coordination across daemon, worker and agent callers, naming what each alternative covers and what it costs
tests: SageFs.Tests/ExpensiveWorkLeaseTests.fs, SageFs.Tests/LeaseSimTests.fs
---

# a lease asks before memory is spent

## why

The source records one night with five agents doing expensive work against a single daemon. The daemon learned about it when resident memory reached 55GB, after the work had started (SageFs.Core/ExpensiveWorkLease.fs:11#happening). Three alternatives sit in that story: no coordination, a pressure reading, and a lease that a caller asks for first.

A pressure reading can be ignored by the caller. The header says a plain reading is exactly what a caller silently ignored (SageFs.Core/ExpensiveWorkLease.fs:15#BEATS). A lease covers work outside the daemon's own process. An agent shelling out to its own `dotnet build` for a final gate still asks first (SageFs.Core/ExpensiveWorkLease.fs:18#shelling). The daemon's accounting then includes memory it never spent a byte on (SageFs.Core/ExpensiveWorkLease.fs:20#byte).

```proof
grep -n 'WHY A LEASE BEATS A PRESSURE SIGNAL' SageFs.Core/ExpensiveWorkLease.fs
---
15:/// WHY A LEASE BEATS A PRESSURE SIGNAL: a plain "here is the current
```

Pressure still has a job. It sets the pool's admission ceiling, with more work at Normal, one at a time at Tight and none fresh at Critical (SageFs.Core/ExpensiveWorkLease.fs:24#admission). The lease owns the ask before the spend. `MemoryPressure` feeds the ceiling, and the caller carries the request.

<figure class="thesis-diagram">
  <img src="art/cadence-b-mcp-gate.svg" alt="A tool call crosses a connection identity, a route to a worker, a call-time gate probing live state and a Ready check, while refusals fall into typed bins.">
  <figcaption>A call must pass the gate before it reaches a worker.</figcaption>
</figure>

## what breaks

A pressure signal alone misses the agent that builds outside the daemon. It also gives a busy agent no way to see the wait behind its own ask. The lease queues by arrival and uses a monotonic sequence number so replay is exact (SageFs.Core/ExpensiveWorkLease.fs:40#FAIRNESS).

A lease keyed by MCP connection alone made sibling agents look like one holder. The source says three agents shared one connection id (SageFs.Core/ExpensiveWorkLease.fs:32#three). Caller identity is a larger design; this module keeps the refusal truthful by naming the holders that really hold the pool (SageFs.Core/ExpensiveWorkLease.fs:38#truthful).

```proof
grep -n 'caps how many leases' SageFs.Core/ExpensiveWorkLease.fs
---
47:/// never withheld. `maxPerHolder` caps how many leases any ONE holder may hold
```

The per-holder cap is the other side of the weighing. A quiet machine still refuses a single agent that tries to hold every slot.

## where it fits

Read `host-lifecycle` for bounded admission at process start. Read `sagefs-mcp` for the call-time tool gate that reaches this pool. `session-seam` shows the worker whose build and eval are being admitted.

## try it

Ask for a lease, then ask again without releasing it. Read the refusal: it names the holder, the work kind, the grant time and the lapse time. Then read the decision type with its three answers.

```proof
grep -n '| Granted of LeaseId' SageFs.Core/ExpensiveWorkLease.fs
---
241:    | Granted of LeaseId * expiresAt: DateTimeOffset
```

The tree records one night's RSS reading and the wait times from sibling agents. It holds no paired run of the same work under a pressure signal alone. The weighing here uses the recorded reasons and names the comparison the tree does not hold.
