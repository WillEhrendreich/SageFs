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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a run_app save continues one serialized delta chain" data-config="%5B%7B%22title%22%3A%22Serialized%20delta%20route%22%2C%22detail%22%3A%22DeltaRouteSim%20folds%20decisions%20through%20reordered%20operations%2C%20and%20DeltaRouteInvariants%20names%20what%20a%20trace%20preserves.%22%7D%2C%7B%22title%22%3A%22Fault%20answers%20restart%22%2C%22detail%22%3A%22Grug%20serializes%20a%20run_app%20save%20because%20each%20metadata%20delta%20continues%20the%20chain%20before%20it.%22%7D%2C%7B%22title%22%3A%22Delta%20route%20twins%22%2C%22detail%22%3A%22DeltaRouteSim%20folds%20decisions%20through%20reordered%20operations%2C%20and%20DeltaRouteInvariants%20names%20what%20a%20trace%20preserves.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/diagram-daemon-worker.svg" alt="One daemon owns every session, with one worker per session and an isolated FSI host for the user code.">
<figcaption>The serialized run_app delta route runs inside the isolated host behind one session worker.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Grug serializes a `run_app` save because each metadata delta continues the chain before it.

<details class="why-more">
<summary>more explanation and source anchors</summary>

`RunAppDelta.Session` holds a semaphore around build, prepare and apply (SageFs.Host/RunAppDelta.fs:88#SemaphoreSlim). It re-asks the decision at apply time against current standing (SageFs.Host/RunAppDelta.fs:136#DeltaApply.check). Two saves in flight would prepare from the same generation.

Every save owes an answer. `answerFaults` turns an escaping exception into a restart that names it (SageFs.Host/RunAppDelta.fs:51#names). Once the runtime receives the delta, a later exception retires the route (SageFs.Host/RunAppDelta.fs:199#retires). Grug refuses to serve from a chain with unknown process state.

`DeltaRouteSim` folds decisions through reordered operations, and `DeltaRouteInvariants` names what a trace preserves (SageFs.Simulation/DeltaRouteSim.fs:31#Twins, SageFs.Simulation/DeltaRouteInvariants.fs:33#anything). The twins restore the bad rules so a vacuous invariant can fail.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Serialized%20delta%20route%22%2C%22detail%22%3A%22Concurrent%20saves%20prepare%20against%20one%20generation%20and%20apply%20against%20another%2C%20running%20a%20mixed%20build.%22%7D%2C%7B%22title%22%3A%22Fault%20answers%20restart%22%2C%22detail%22%3A%22A%20watcher%20recording%20an%20internal%20fault%20while%20the%20old%20body%20keeps%20serving%20gives%20a%20false%20state.%22%7D%2C%7B%22title%22%3A%22Delta%20route%20twins%22%2C%22detail%22%3A%22A%20sampled%20trace%20can%20repeat%20one%20lucky%20order%20forever%3B%20a%20twin%20breaking%20no%20named%20rule%20shows%20the%20checker%20has%20no%20teeth.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Concurrent saves prepare against one generation and apply against another, running a mixed build.

<details class="breaks-more">
<summary>more failure modes</summary>

A watcher recording an internal fault while the old body keeps serving gives a false state. A restart answer names the failure and starts recovery.

A sampled trace can repeat one lucky order forever; a twin breaking no named rule shows the checker has no teeth.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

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

</details>
