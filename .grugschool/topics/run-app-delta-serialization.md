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

Grug serializes a `run_app` save because each metadata delta continues the chain before it. `RunAppDelta.Session` holds a semaphore around build, prepare and apply (SageFs.Host/RunAppDelta.fs:88#SemaphoreSlim). It asks the decision again at apply time against the current standing (SageFs.Host/RunAppDelta.fs:136#DeltaApply.check). Two saves in flight would otherwise prepare from the same generation.

Every save owes an answer. `answerFaults` turns an escaping exception into a restart that names it (SageFs.Host/RunAppDelta.fs:51#names). Once the runtime has received the delta, a later exception retires the route (SageFs.Host/RunAppDelta.fs:199#retires). Grug refuses to keep serving from a chain whose process state is unknown.

`DeltaRouteSim` folds the real decisions through reordered operations, and `DeltaRouteInvariants` names what a trace must preserve (SageFs.Simulation/DeltaRouteSim.fs:31#Twins, SageFs.Simulation/DeltaRouteInvariants.fs:33#anything). The twins put back the bad rules so a vacuous invariant has somewhere to fail.

<figure class="thesis-diagram">
  <img src="art/cadence-a-binary-files.svg" alt="A paper-cutout diagram: one file holds a header, a payload and a CRC with its own bytes zeroed; a save writes a unique temp file, keeps one backup and renames the temp over the primary; a reader checks the format version and then the whole-file CRC, and a permanently corrupt file goes to quarantine.">
  <figcaption>A careful save is an ordered sequence with one writer at a time. Two saves in flight would prepare from the same generation.</figcaption>
</figure>

## what breaks

Concurrent saves can prepare against one generation and apply against another. The process then runs a mix of builds.

A watcher that records an internal fault while the old body keeps serving gives the person a false state. A restart answer names the failure and starts recovery.

A sampled trace can repeat one lucky order forever. A twin that breaks no named rule shows the checker has no teeth.

## where it fits

Read `core-adoption-version-gate` first because the worker must receive the right Core before this route starts. Then read SageFs.Host/RunAppDelta.fs and the two delta simulation files. `host-bound-reset` explains what a worker reset clears beside this app route.

## try it

Start a running app and send two saves close together. The semaphore makes the second save wait. Each delta prepares from the chain generation that the previous save committed. Throw after the runtime receives a delta, and the save returns a restart while the route retires.

The decisive line is SageFs.Host/RunAppDelta.fs:51#names.

```proof
grep -n "let answerFaults" SageFs.Host/RunAppDelta.fs
---
52:let answerFaults (onFault: exn -> unit) (save: unit -> Async<SaveResult>) : Async<SaveResult> =
```

The build widens the function to its catch. Read the catch beside `handedToRuntime`. An exception before the runtime call leaves the process alone. An exception after it retires the route.
