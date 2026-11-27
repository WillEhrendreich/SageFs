---
tier: 5
requires: native-binder-boundary
concepts: debug-hold-liveness, silent-host-bound
covers: SageFs.Core/DebugTestRequest.fs, docs/LIVE_TESTING_GUIDE.md
---

# a debug ticket belongs to one living host

## why

A debug hold has a physical lifetime. The host holds one test and returns a pid and ticket. A confirming build uses a throwaway worker when a hold exists, so the session keeps the host and ticket (docs/LIVE_TESTING_GUIDE.md:333#throwaway). Swapping the session worker would destroy the process the debugger attached to.

A silent host is still alive and still holds the test. `continue` ends with `host_not_answering` after a bounded park, and the ticket remains valid (SageFs.Core/DebugTestRequest.fs:89#host_not_answering, SageFs.Core/Timeouts.fs:745#debugContinuePark). The daemon bounds its own wait on the worker with one more grace (SageFs.Core/DebugTestRequest.fs:429#bounds, SageFs.Core/DebugTestRequest.fs:432#SilentHost.Wait.relayCeilingFor).

## what breaks

Swapping the worker during a debug hold destroys the process the debugger attached to. The ticket then answers `no_such_hold`.

An unbounded `continue` waits forever when a breakpoint or inspector freezes the runtime. The bounded answer tells the person to release the host and ask again.

Treating silence as death discards a valid ticket. The host may still be holding the test and may answer as soon as the debugger continues.

## where it fits

Read `daemon-worker-process-model` first, then `host-bound-reset` for the state that a host replacement clears. This page sits beside `run-app-delta-serialization` because both mechanisms must preserve the process that owns live runtime state.

## try it

Hold one test for a debugger and confirm an edit. The session worker keeps its pid while a throwaway worker runs the confirmation. Release the ticket and the original host answers. Freeze that host at a breakpoint and call `continue` again. The daemon returns `host_not_answering` after the park and grace.

The decisive line is SageFs.Core/DebugTestRequest.fs:429#bounds.

```proof
grep -n "let continueDebug" SageFs.Core/DebugTestRequest.fs
---
431:let continueDebug (ops: SessionManagementOps) (sessionId: SessionId) (ticket: string) (park: TimeSpan) : Task<DebugAnswer> =
```

The build widens the request to its relay ceiling. The worker bounds the host wait first, and the daemon bounds the worker wait second.
