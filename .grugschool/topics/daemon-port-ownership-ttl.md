---
tier: 4
concepts: port-precedence, custom-port-lease, owner-start-fence, idle-ttl-liveness
covers: SageFs.Core/DaemonPort.fs, SageFs.Core/DaemonOwnership.fs
already: You know a port names one listening process, and the daemon, watchdog and stdio bridge must reach the same process.
learns: This page reads DaemonPort and DaemonOwnership, so you can say how the port is resolved, when a lease needs an owner and TTL, and when an idle daemon may leave.
tools: proof, grill, quiz-why
---

# a daemon needs one address and a bounded life

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a daemon needs one address and a bounded life" data-config="%5B%7B%22title%22%3A%22Port%20precedence%22%2C%22detail%22%3A%22%7C%20number%20%7C%20value%20%7C%20where%20%7C%20%7C%20---%20%7C%20---%20%7C%20---%20%7C%20%7C%20port%20precedence%20%7C%20--mcp-port%20%E2%86%92%20SAGEFS_MCP_PORT%20%E2%86%92%20saved%20setting%20%E2%86%92%20default%20%7C%20%7C%20%7C%20default%20ports%20%7C%2037749%20for%20MCP%2C%2037750%E2%80%A6%22%7D%2C%7B%22title%22%3A%22Custom%20port%20lease%22%2C%22detail%22%3A%22Grug%20gives%20the%20port%20one%20home%20because%20the%20daemon%2C%20watchdog%20and%20stdio%20bridge%20must%20reach%20the%20same%20process.%22%7D%2C%7B%22title%22%3A%22Owner%20start%20fence%22%2C%22detail%22%3A%22The%20ownership%20line%20comes%20from%20the%20resolved%20port.%22%7D%2C%7B%22title%22%3A%22Idle%20ttl%20liveness%22%2C%22detail%22%3A%22Idle%20TTL%20asks%20whether%20anything%20usable%20remains.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

## why

Grug gives the port one home because the daemon, watchdog and stdio bridge must reach the same process.

<figure class="thesis-diagram">
  <img src="art/sagefs-boot.svg" alt="A stack of saved-settings sheets and one port rule plug into a stone gate in the top-level do, while help and version leave by a side path.">
  <figcaption>A port rule and saved settings feed one startup gate. `resolveWith` applies that precedence before ownership is weighed.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three client slips feed one daemon machine in the centre; dashed lines carry HTTP and SSE snapshots from the daemon to the clients, and a jagged boundary holds an isolated FSI host.">
  <figcaption>Three client slips feed one daemon machine, with three worker terminals below it and an isolated host beyond a jagged boundary.</figcaption>
</figure>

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

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Port%20precedence%22%2C%22detail%22%3A%22A%20copied%20port%20order%20sends%20the%20bridge%20to%20one%20daemon%20while%20the%20watchdog%20watches%20another.%22%7D%2C%7B%22title%22%3A%22Owner%20start%20fence%22%2C%22detail%22%3A%22A%20pid%20without%20its%20start%20fence%20can%20keep%20the%20daemon%20alive%20after%20the%20operating%20system%20gives%20that%20number%20to%20a%20new%20process.%22%7D%2C%7B%22title%22%3A%22Custom%20port%20lease%22%2C%22detail%22%3A%22A%20registry%20row%20is%20not%20proof%20of%20life.%22%7D%2C%7B%22title%22%3A%22Idle%20ttl%20liveness%22%2C%22detail%22%3A%22A%20typo%20in%20--ttl%20or%20--owner-pid%20must%20stop%20startup.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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
