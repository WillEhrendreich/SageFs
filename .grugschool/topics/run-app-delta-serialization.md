---
tier: 4
requires: native-binder-boundary
concepts: serialized-delta-route, fault-answers-restart, delta-route-twins
covers: SageFs.Host/RunAppDelta.fs, SageFs.Simulation/DeltaRouteSim.fs, SageFs.Simulation/DeltaRouteInvariants.fs
already: You know how a session's host gets its private root with the candidate Core.
learns: This page reads the run_app delta route, so you can say why saves are serialized, what a fault owes the caller, and what the simulations pin with twins.
tools: proof, grill, quiz-why, demon-watch, fit-map
---

# a run_app save continues one serialized delta chain

## why

Grug serializes a `run_app` save because each metadata delta continues the chain before it. `RunAppDelta.Session` holds a semaphore around build, prepare and apply (SageFs.Host/RunAppDelta.fs:88#SemaphoreSlim). It re-asks the decision at apply time against current standing (SageFs.Host/RunAppDelta.fs:136#DeltaApply.check). Two saves in flight would prepare from the same generation.

Every save owes an answer. `answerFaults` turns an escaping exception into a restart that names it (SageFs.Host/RunAppDelta.fs:51#names). Once the runtime receives the delta, a later exception retires the route (SageFs.Host/RunAppDelta.fs:199#retires). Grug refuses to serve from a chain with unknown process state.

`DeltaRouteSim` folds decisions through reordered operations, and `DeltaRouteInvariants` names what a trace preserves (SageFs.Simulation/DeltaRouteSim.fs:31#Twins, SageFs.Simulation/DeltaRouteInvariants.fs:33#anything). The twins restore the bad rules so a vacuous invariant can fail.


## what breaks

Concurrent saves prepare against one generation and apply against another, running a mixed build.

A watcher recording an internal fault while the old body keeps serving gives a false state. A restart answer names the failure and starts recovery.

A sampled trace can repeat one lucky order forever; a twin breaking no named rule shows the checker has no teeth.

## where it fits

Read `core-adoption-version-gate` first: the worker must receive the right Core before this route starts. Then read RunAppDelta.fs and the two delta simulation files. `host-bound-reset` explains what a worker reset clears beside this route.

## try it

Start a running app, send two saves close together: the semaphore makes the second wait, and each delta prepares from the generation the previous save committed. Throw after the runtime receives a delta and the save returns a restart as the route retires.

The decisive line is SageFs.Host/RunAppDelta.fs:51#names.

```proof
grep -n "let answerFaults" SageFs.Host/RunAppDelta.fs
---
52:let answerFaults (onFault: exn -> unit) (save: unit -> Async<SaveResult>) : Async<SaveResult> =
```

The build widens the function to its catch, read beside `handedToRuntime`: before the runtime call the process stays alone; after it, the route retires.
