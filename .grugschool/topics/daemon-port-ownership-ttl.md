---
tier: 4
concepts: port-precedence, custom-port-lease, owner-start-fence, idle-ttl-liveness
covers: SageFs.Core/DaemonPort.fs, SageFs.Core/DaemonOwnership.fs
---

# a daemon needs one address and a bounded life

## why

Grug gives the port one home because the daemon, watchdog and stdio bridge must reach the same process. `DaemonPort.resolveWith` applies the command line over the configured port, and the configured port already holds the environment and saved setting (SageFs.Core/DaemonPort.fs:37#invocation). A second resolver gives one client a different answer from the process it supervises.

The ownership line comes from the resolved port. `hasOwnPortWith` compares that port with the configured port, so a flag that repeats the configured value still means the shared daemon (SageFs.Core/DaemonPort.fs:49#Stated). A different port refuses startup without an owner or a TTL (SageFs/Program.fs:366#construction). The temporary daemon must name who will miss it or when it may leave.

An owner pid can be recycled. `OwnerFence.StartedAtTicks` pins the owner to one process start, and a bad ownership flag returns an error instead of starting an unowned daemon (SageFs.Core/DaemonOwnership.fs:90#recycled, SageFs.Core/DaemonOwnership.fs:219#wrong). Grug wants the refusal at the command line, before the leak exists.

Idle TTL asks whether anything usable remains. `shouldSelfTerminate` requires no live sessions and no clients for the full TTL (SageFs.Core/DaemonOwnership.fs:295#shouldSelfTerminate). Client freshness uses a small fixed window rather than the TTL itself (SageFs.Core/DaemonOwnership.fs:316#ttlClientActivityWindow). A faulted tombstone does not count as a usable session (SageFs.Core/DaemonOwnership.fs:329#isUsableSessionStatus). A daemon inside another checkout gets the nested-checkout default when no owner or TTL was supplied (SageFs.Core/DaemonOwnership.fs:278#Timeouts.nestedCheckoutDaemonTtl).

## what breaks

A copied port order sends the bridge to one daemon while the watchdog watches another. The person sees a live client and a dead supervisor.

A pid without its start fence can keep the daemon alive after the operating system gives that number to a new process. The owner is gone, but the number still exists.

A registry row is not proof of life. Counting a faulted session keeps an idle daemon running forever. Using the TTL as the client freshness window lets one old tool call hold the daemon open for another full TTL.

A typo in `--ttl` or `--owner-pid` must stop startup. Silent fallback creates the exact unowned process the flag was meant to prevent.

## where it fits

Read SageFs.Core/DaemonPort.fs first, then SageFs.Core/DaemonOwnership.fs, then the ownership decision in SageFs/Program.fs. Grug reads `worktree-session-roots` next because a nested checkout changes both routing and the default lifetime. `mcp-bridge-and-test-contracts` shows how the bridge uses the same port and heals a dead session id.

## try it

Follow `hasOwnPortWith` from the resolved port to the ownership decision. The saved output names the function that draws the line.

The decisive line is SageFs.Core/DaemonPort.fs:49#Stated.

```proof
grep -n "let hasOwnPortWith" SageFs.Core/DaemonPort.fs
---
51:  let hasOwnPortWith (configuredPort: int) (args: string list) : bool =
```

The build widens that line to the function body. Compare the result with the configured port, then pass an alternate port with no ownership flags to `decideCustomPortOwnership`. The alternate port is refused. The same port is allowed.
