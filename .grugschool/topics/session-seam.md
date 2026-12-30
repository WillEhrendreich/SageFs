---
tier: 4
requires: shared-wire-boundary
concepts: fcs-free-session-port, separate-host-lifetime, post-eval-snapshot, isolated-member-eval
covers: SageFs.Core/FsiSession.fs, SageFs.Core/RemoteFsiSession.fs
already: You know the wire contract the daemon and its host share, and that nothing above it touches a compiler-service type.
learns: This page reads the worker-facing IFsiSession port, so you can trace an evaluation from the worker's session port to the isolated host that runs it and say who may interrupt it.
tools: proof, grill, quiz-why, demon-watch, claim, fit-map
breadth: component
depth: mechanism
competency: trace an evaluation from the worker's session port to the isolated host that runs it, and say who may interrupt it
adr: docs/architecture-decisions.md
tests: SageFs.Tests/FsiSessionContractTests.fs
claims: session-port-fcs-free
---

# the worker asks a session port, not a compiler service

```diagram
kind: flow
tag: seam
title: the seam: one port, one connection
sub: the worker thread waits; the token reaches the host, and the host says when the eval stops
node: cream | worker | +IFsiSession port; +no compiler type above; +thread.Interrupt barred here
node: amber | one connection | +Eval(code, token); +cancel token travels to host
node: stone | isolated host | +SeparateHost(host.Ended); +snapshot after reply; +generation advances here
node: moss | result | +host owns eval; +worker waits; +host says when it ends
footer: one rope: eval out, cancel token out, snapshot and ending back.
caption: One seam carries the eval; the token reaches the host.
```

<figure class="toy-figure" data-concepts="fcs-free-session-port, separate-host-lifetime, post-eval-snapshot, isolated-member-eval">
<div class="toy" data-toy="trace-model" data-model="session-seam" data-title="What crosses the worker and host seam?"></div>
<figcaption>Change the port, host lifetime, snapshot timing and member click. The token reaches the isolated host; a worker thread interrupt does not.</figcaption>
</figure>

## why

ADR-7 prefers function signatures and module composition.

```diagram
kind: flow
tag: protocol
title: one source sheet, cut into two processes
sub: a check at host start stops an unsupported shape before a reply
node: cream | FsiProtocol.fs | +Request / Response; +BCL + FSharp.Core only; +one source ships in both processes
node: amber | worker | +SageFs.Core; +one plan per type; +later values ride through it
node: stone | isolated host | +checkSupported at host start; +NotRepresentable stops before a reply
node: rust | door stays shut | +unsupported shape never reaches a reply
footer: the shape is proved before the host takes a request.
caption: The protocol sheet crosses into both processes with one gate at the host door. The worker-facing session port stays narrow across that same boundary.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

its current exception list names ILogger and IFsiSession because they sit on process or SDK boundaries (docs/architecture-decisions.md:11#IFsiSession, docs/architecture-decisions.md:174#boundaries). IFsiSession therefore stays narrow: worker-facing eval, reads and agent calls, with no compiler-service type and no host implementation detail. widening the port would pull that boundary into every caller.

the worker needs eval, diagnostics, completions, values and agent calls. it does not need to know which process owns FSI. IFsiSession names that worker-facing contract in FCS-free terms, so InProcessFsiSession and RemoteFsiSession can both answer it (SageFs.Core/FsiSession.fs:51#inherit). nothing above the seam touches a compiler-service type (SageFs.Core/FsiSession.fs:5#Nothing).
---
the decisive line is SageFs.Core/FsiSession.fs:51#inherit.

```proof
sed -n '49,63p' SageFs.Core/FsiSession.fs
---
[<AllowNullLiteral>]
type IFsiSession =
  inherit IDisposable
  /// Where the session's FSI lives, and the way to watch it die.
  abstract HostLifetime: HostLifetime
  /// Evaluate a submission without throwing. Cancelling the token interrupts the eval.
  abstract Eval: code: string * cancellationToken: CancellationToken -> FsiEval
  /// Read a boolean feature gate.
  abstract ReadFlag: name: string -> FlagValue
  /// The session's bound values as a serialized LiveValueSnapshot (increments the generation).
  abstract LiveValuesJson: generation: int64 ref -> string
  /// Run ONE getter the live-values walk listed as "not evaluated", under containment, and answer with the JSON of a
  /// FsiProtocol.MemberOutcome: the binding walked again, or why the click was not run. Only an isolated host can contain a
  /// getter, so an in-process session answers MemberUnavailable.
  abstract EvaluateMember: binding: string * path: string list -> string
```

HostLifetime says whether FSI shares the worker or lives in a separate process (SageFs.Core/FsiSession.fs:37#dies). that answer controls cancellation. an in-process eval runs on the worker thread, so an interrupt can free it. a remote eval runs in the host, so interrupting the waiting thread abandons the work (SageFs.Core/FsiSession.fs:143#interruptWorkerThread). RemoteFsiSession exposes the host's Ended task through SeparateHost (SageFs.Core/RemoteFsiSession.fs:92#host.Ended).

the decisive line is SageFs.Core/FsiSession.fs:143#interruptWorkerThread.

```proof
sed -n '138,146p' SageFs.Core/FsiSession.fs
---
/// Free a worker thread that is blocked running an eval, as a cancel does. For FSI inside this process that thread IS the
/// eval, and an interrupt frees it from a wait. For FSI in a host process the thread only waits for the host's answer, and
/// interrupting that wait abandons it: the eval goes on running in the host, the session reads Ready, and the next eval
/// queues behind a run nobody waits for. The cancel reaches the host through the eval's token instead, and the call ends
/// when the host says its eval stopped (or is killed when it does not).
let interruptWorkerThread (session: IFsiSession) (thread: System.Threading.Thread) : unit =
  match session.HostLifetime with
  | SharesTheWorkerProcess -> thread.Interrupt()
  | SeparateHost _ -> ()
```

the live-value walk is a separate read. captureLiveValueSnapshotJson increments a generation and reflects bound values when the caller asks (SageFs.Core/FsiSession.fs:157#AFTER). the walk used to sit between eval completion and the caller's result, so it moved after the reply (SageFs.Core/FsiSession.fs:157#Pulled). the remote implementation sends ReadLiveValues with that generation and serializes the returned snapshot (SageFs.Core/RemoteFsiSession.fs:131#_.LiveValuesJson).

the decisive line is SageFs.Core/FsiSession.fs:157#AFTER.

```proof
sed -n '159,177p' SageFs.Core/FsiSession.fs
---
let private captureLiveValueSnapshotJson (session: FsiEvaluationSession) (mode: LiveValueTree.WalkMode) (generationRef: int64 ref) : string =
  try
    let boundValues =
      session.GetBoundValues()
      |> List.map (fun bv ->
        let value =
          try bv.Value.ReflectionValue
          with _ -> null
        let typeSig =
          try
            match bv.Value.ReflectionType with
            | null -> ""
            | t -> t.Name
          with _ -> ""
        (bv.Name, typeSig, value))
    let generation = Interlocked.Increment(&generationRef.contents)
    let snap = LiveValueTree.buildSnapshotWith (Array.map (fun (name, value) -> LiveValueTree.buildValueNodeIn mode name value)) "" generation boundValues
    // Use WorkerProtocol.Serialization (FSharp.SystemTextJson) so the NodeKind DU and other F# types serialize correctly.
    WorkerProtocol.Serialization.serialize snap
```

a clicked getter needs containment. only the isolated host can run one under its syscall filter and deadline, so the in-process implementation returns NoIsolatedHost (SageFs.Core/FsiSession.fs:220#SageFs.FsiHost.FsiProtocol.NoIsolatedHost). the remote implementation sends EvaluateMember and turns a lost host into HostNotRunning (SageFs.Core/RemoteFsiSession.fs:138#_.EvaluateMember).

these windows prove the worker boundary and the two implementations' answers. they do not turn an in-process FSI into an isolated host.

</details>

## what breaks

leaking FsiEvaluationSession through the worker contract ties every caller to one SDK's compiler service.

```diagram
kind: flow
tag: routing
title: an id, a waiter, one ending
sub: cancel rides the same id; grace decides who settles the ticket
node: cream | dispatch desk | +fresh int64 id; +stamp waiter on pending board
node: stone | pending board | +id 41 → waiter; +id 42 → waiter; +id 43 → silent, still here
node: moss | read loop routes by id | +every Response case listed; +no wildcard; +new case fails the build
node: amber | admission and ending | +256 calls wait; +full → named refusal; +first HostEnd sweeps all
footer: silence ceiling reports HostSilent and keeps the ticket.
caption: The cancel travels with the id through the grace check. The host owns the remote eval and sends the answer back through that id.
```

<details class="breaks-more">
<summary>more failure modes</summary>

the remote host cannot satisfy that type, and a compiler upgrade becomes a worker-wide change. IFsiSession keeps the compiler type behind the implementation (SageFs.Core/FsiSession.fs:5#Nothing).

attaching the value walk to EvalResult makes every eval pay for reflection over bindings. a slow getter or a large object graph then delays the eval reply. the snapshot call has its own generation and its own time (SageFs.Core/FsiSession.fs:175#LiveValueTree.buildSnapshotWith).

cancelling a remote wait with thread.Interrupt leaves the eval running in the host. the session can read Ready and accept another eval that queues behind the orphan. HostLifetime sends that cancel through the eval token instead (SageFs.Core/FsiSession.fs:144#session.HostLifetime).

returning an empty agent report when the host is gone says nothing was found. RemoteFsiSession returns AgentUnavailable with the host reason so a lost process cannot look like a clean test run (SageFs.Core/RemoteFsiSession.fs:177#standing).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read `wire-contract` first for the wire values. then read IFsiSession in FsiSession.fs and compare InProcessFsiSession with RemoteFsiSession. `host-lifecycle` owns the pending-call mechanics underneath the remote implementation. `dock-view-state` consumes the snapshot that this seam pulls after eval.

## try it

1. ask an in-process session for LiveValuesJson and find the generation increment in captureLiveValueSnapshotJson.
2. ask the same port on RemoteFsiSession and follow ReadLiveValues over the host.
3. click a getter on each implementation. the in-process answer names NoIsolatedHost, while the remote answer carries the host's MemberOutcome.

the decisive line is SageFs.Core/FsiSession.fs:220#SageFs.FsiHost.FsiProtocol.NoIsolatedHost.

```proof
sed -n '217,224p' SageFs.Core/FsiSession.fs
---
    member _.LiveValuesJson(generation) = captureLiveValueSnapshotJson session (Volatile.Read(&walkMode.contents)) generation

    member _.EvaluateMember(_, _) =
      WorkerProtocol.Serialization.serialize (SageFs.FsiHost.FsiProtocol.MemberUnavailable SageFs.FsiHost.FsiProtocol.NoIsolatedHost)

    member _.SetWalkMode(mode) =
      Volatile.Write(&walkMode.contents, mode)
      WalkModeNow mode
```

the decisive line is SageFs.Core/RemoteFsiSession.fs:138#_.EvaluateMember.

```proof
sed -n '131,143p' SageFs.Core/RemoteFsiSession.fs
---
    member _.LiveValuesJson(generation) =
      let next = Interlocked.Increment(&generation.contents)
      match wait (host.ReadLiveValues next) with
      | Answered snapshot -> WorkerProtocol.Serialization.serialize snapshot
      // A lost host has no values: an empty snapshot, exactly what a session with no bindings reports.
      | HostGone _ -> WorkerProtocol.Serialization.serialize (LiveValueTree.buildSnapshot "" next [])

    member _.EvaluateMember(binding, path) =
      let outcome =
        match wait (host.EvaluateMember(binding, path)) with
        | Answered outcome -> outcome
        | HostGone reason -> MemberUnavailable(HostNotRunning reason)
      WorkerProtocol.Serialization.serialize outcome
```

</details>
