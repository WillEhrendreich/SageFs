---
tier: 4
concepts: port-precedence, custom-port-lease, owner-start-fence, idle-ttl-liveness
covers: SageFs.Core/DaemonPort.fs, SageFs.Core/DaemonOwnership.fs
already: You know a port names one listening process, and the daemon, watchdog and stdio bridge must reach the same process.
learns: This page reads DaemonPort and DaemonOwnership, so you can say how the port is resolved, when a lease needs an owner and TTL, and when an idle daemon may leave.
tools: proof, grill, quiz-why
---

# a daemon needs one address and a bounded life

<figure class="toy-figure" data-concepts="port-precedence, custom-port-lease, owner-start-fence, idle-ttl-liveness">
<div class="toy" data-toy="trace-model" data-model="daemon-port-ownership-ttl" data-title="Who owns the port, and when may the daemon leave?"></div>
<figcaption>Follow port precedence, the owner start fence and the idle evidence. Quiet means no clients and no live sessions for the full TTL.</figcaption>
</figure>

## why

Grug gives the port one home because the daemon, watchdog and stdio bridge must reach the same process.

```diagram
kind: flow
tag: boot
title: settings and port ownership are seated before work starts
sub: saved settings, machine tier and one port answer are fixed before a wait begins
node: cream | saved settings | +data dir; +saved settings; +tier; +snapshot
node: stone | one port rule | +flag over configured; +environment over saved; +default last
node: amber | two pins seated | +settings; +port; +no reads past here
node: moss | work starts | +watchdog; +bridge; +Timeouts first read
node: rust | side path | +help / version; +skip the probe
footer: an early read before the pins is the bug the gate refuses.
caption: A port rule and saved settings feed one startup gate. `resolveWith` applies that precedence before ownership is weighed.
```

```diagram
kind: flow
tag: system
title: one daemon, many sessions
sub: clients share one daemon; each session gets a worker and an isolated FSI host
node: cream | clients | +editor; +dashboard; +MCP; shared over HTTP + SSE
node: amber | daemon | +one per machine; +session registry; +MCP endpoints
node: moss | worker | +one per session; +talks HTTP to daemon; +owns IFsiSession
node: rust | isolated FSI host | +separate process; +runs user code; +state stays here
footer: one daemon owns sessions; workers do the work; user code stays in its own host.
caption: Three client slips feed one daemon machine, with three worker terminals below it and an isolated host beyond a jagged boundary.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

`DaemonPort.resolveWith` applies the command line over the configured port, and the configured port already holds the environment and saved setting (SageFs.Core/DaemonPort.fs:60#invocation). A second resolver gives one client a different answer from the process it supervises.

The ownership line comes from the resolved port. `hasOwnPortWith` compares that port with the configured port, so a flag that repeats the configured value still means the shared daemon (SageFs.Core/DaemonPort.fs:72#Stated). A different port refuses startup without an owner or a TTL (SageFs/Program.fs:366#construction). The temporary daemon must name who will miss it or when it may leave.

An owner pid can be recycled. `OwnerFence.StartedAtTicks` pins the owner to one process start, and a bad ownership flag returns an error instead of starting an unowned daemon (SageFs.Core/DaemonOwnership.fs:90#recycled, SageFs.Core/DaemonOwnership.fs:219#wrong). Grug wants the refusal at the command line, before the leak exists.

Idle TTL asks whether anything usable remains. `shouldSelfTerminate` requires no live sessions and no clients for the full TTL (SageFs.Core/DaemonOwnership.fs:295#shouldSelfTerminate). Client freshness uses a small fixed window rather than the TTL itself (SageFs.Core/DaemonOwnership.fs:316#ttlClientActivityWindow). A faulted tombstone does not count as a usable session (SageFs.Core/DaemonOwnership.fs:329#isUsableSessionStatus). A daemon inside another checkout gets the nested-checkout default when no owner or TTL was supplied (SageFs.Core/DaemonOwnership.fs:278#Timeouts.nestedCheckoutDaemonTtl).

These are the numbers that govern the mechanism, and they are the ones a prediction needs:

| number | value | where |
| --- | --- | --- |
| port precedence | `--mcp-port` → `SAGEFS_MCP_PORT` → saved setting → default | SageFs.Core/DaemonPort.fs:3#SAGEFS_MCP_PORT |
| default ports | 37749 for MCP, 37750 for the dashboard | SageFs.Core/SageFsConfig.fs:53#DefaultMcpPort, SageFs.Core/SageFsConfig.fs:57#DefaultDashboardPort |
| nested-checkout TTL default | 30 minutes | SageFs.Core/Timeouts.fs:961#nestedCheckoutDaemonTtl |
| client freshness window | `min` of the TTL and 2 minutes | SageFs.Core/DaemonOwnership.fs:317#agentActivityFresh, SageFs.Core/Timeouts.fs:535#agentActivityFresh |
| idle-TTL check cadence | 4 checks per TTL, interval clamped to 1 to 30 seconds | SageFs.Core/Timeouts.fs:822#ttlChecksPerTtl |

The freshness row is the one to reason from. The window is capped at `Timeouts.agentActivityFresh`, the same 2 minutes the cohort reaper uses, and capped at the TTL itself so a short custom TTL never sits under a longer window (SageFs.Core/DaemonOwnership.fs:317#agentActivityFresh). The check cadence row is why a TTL-governed daemon exits close to its deadline: with 4 checks per TTL, the longest a healthy idle daemon overshoots is about a quarter of the TTL.

</details>

## what breaks

A copied port order sends the bridge to one daemon while the watchdog watches another.

<details class="breaks-more">
<summary>more failure modes</summary>

The person sees a live client and a dead supervisor.

A pid without its start fence can keep the daemon alive after the operating system gives that number to a new process. The owner is gone, but the number still exists.

A registry row is not proof of life. Counting a faulted session keeps an idle daemon running forever. Using the TTL as the client freshness window lets one old tool call hold the daemon open for another full TTL.

A typo in `--ttl` or `--owner-pid` must stop startup. Silent fallback creates the exact unowned process the flag was meant to prevent.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs.Core/DaemonPort.fs first, then SageFs.Core/DaemonOwnership.fs, then the ownership decision in SageFs/Program.fs. Grug reads `worktree-session-roots` next because a nested checkout changes both routing and the default lifetime. `mcp-bridge-and-test-contracts` shows how the bridge uses the same port and heals a dead session id.

## try it

Follow `hasOwnPortWith` from the resolved port to the ownership decision. The saved output names the function that draws the line.

The decisive line is SageFs.Core/DaemonPort.fs:72#Stated.

```proof
grep -n "let hasOwnPortWith" SageFs.Core/DaemonPort.fs
---
74:  let hasOwnPortWith (configuredPort: int) (args: string list) : bool =
```

The build widens that line to the function body. Compare the result with the configured port, then pass an alternate port with no ownership flags to `decideCustomPortOwnership`. The alternate port is refused. The same port is allowed.

</details>
