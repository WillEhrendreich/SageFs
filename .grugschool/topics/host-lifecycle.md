---
tier: 4
concepts: request-id-routing, one-host-ending, silent-host-recovery, scoped-cancel, bounded-admission
covers: SageFs.Core/FsiHostClient.fs, SageFs.Core/FsiHostCrash.fs
already: You know the FSI host runs as a separate process the worker supervises.
learns: This page reads the host client's dispatch and read loop, so you can say how a call is routed by id, how a host ends or recovers silently, and what admission bounds.
tools: proof, grill, quiz-why
task: host-id-routing-drill
---

# a request owns its id, its cancel, and its ending

<figure class="toy-figure" data-concepts="request-id-routing, one-host-ending, silent-host-recovery, scoped-cancel, bounded-admission">
<div class="toy" data-toy="trace-model" data-model="host-lifecycle" data-title="How does one call own its id, cancel and ending?"></div>
<figcaption>Change dispatch, host end, silence, cancel and admission. The first HostEnd settles every pending waiter with the same value.</figcaption>
</figure>

## why

a dead host must settle every call.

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
caption: One id owns the waiter, the cancel and the ending.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

markEnded accepts the first HostEnd and completes every pending waiter with that same value (SageFs.Core/FsiHostClient.fs:162#lost.TrySetResult). settleEnd separates a requested disposal from a crash, waits briefly for the exit code, and chooses the runtime's stack overflow report when one exists (SageFs.Core/FsiHostClient.fs:170#Volatile.Read). crash output stays bounded, and an overflow keeps the first report lines instead of the repeated tail (SageFs.Core/FsiHostCrash.fs:34#Characters, SageFs.Core/FsiHostCrash.fs:50#function).

one host serves many calls at once. dispatch gives each call a fresh id, puts its waiter in pending, and sends a request built with that id (SageFs.Core/FsiHostClient.fs:150#ConcurrentDictionary, SageFs.Core/FsiHostClient.fs:262#Interlocked.Increment). the read loop removes the matching waiter. it lists every Response case with no wildcard, so a new case fails compilation until somebody routes it (SageFs.Core/FsiHostClient.fs:216#compile).
---
the decisive line is SageFs.Core/FsiHostClient.fs:262#Interlocked.Increment.

```proof
sed -n '257,273p' SageFs.Core/FsiHostClient.fs
---
  /// A request that went out and is waiting in `pending` for its answer, or the reason it did not go out.
  let dispatch (make: int64 -> Request) : Result<int64 * TaskCompletionSource<Reply>, Reply> =
    match lost.Task.IsCompleted with
    | true -> Result.Error(Gone lost.Task.Result)
    | false ->
      let id = Interlocked.Increment(&nextId)
      let waiting = TaskCompletionSource<Reply>(TaskCreationOptions.RunContinuationsAsynchronously)
      pending[id] <- waiting
      match send (make id) with
      | false ->
        pending.TryRemove id |> ignore
        markEnded (settleEnd ())
        Result.Error(Gone lost.Task.Result)
      | true ->
        // The connection may have dropped between the check and the registration.
        if lost.Task.IsCompleted then waiting.TrySetResult(Gone lost.Task.Result) |> ignore
        Result.Ok(id, waiting)
```

the decisive line is SageFs.Core/FsiHostClient.fs:162#lost.TrySetResult.

```proof
sed -n '160,164p' SageFs.Core/FsiHostClient.fs
---
  /// The first end wins and completes every call still waiting; later ones change nothing.
  let markEnded (hostEnd: HostEnd) =
    if lost.TrySetResult hostEnd then
      for entry in pending.ToArray() do
        entry.Value.TrySetResult(Gone hostEnd) |> ignore
```

a silent host can still be alive. roundTripWithin races a reply against a ceiling and reports silence when the ceiling wins (SageFs.Core/FsiHostClient.fs:316#SilentHost.WaitEvent.CeilingSpent). the request stays in pending, so a debugger that lets go can still produce the real answer. every line the host sends clears the silent pulse (SageFs.Core/FsiHostClient.fs:210#SilentHost.PulseEvent.HostSpoke). the silent-host test reuses the same ticket after the host thaws (SageFs.Tests/FsiHostSilentTests.fs:134#thaws).

cancel belongs to one request. the client sends Interrupt with that request's id, and an eval gets a grace before an unresponsive host is killed (SageFs.Core/FsiHostClient.fs:284#cancellationToken.Register, SageFs.Core/FsiHostClient.fs:192#EvalInterrupts.graceExpired). the host distinguishes the running eval, a queued eval and an id that already answered (SageFs.FsiHost/FsiProtocol.fs:810#planInterrupt). graceExpired kills only while the request still waits (SageFs.FsiHost/FsiProtocol.fs:822#graceExpired).

admission is a separate bound. the host allows 256 waiting requests, admit refuses at capacity, and refusalResponse answers the caller with its id (SageFs.FsiHost/FsiProtocol.fs:684#EvalQueueCapacity, SageFs.FsiHost/FsiProtocol.fs:701#admitted, SageFs.FsiHost/FsiProtocol.fs:721#refusalResponse). a full queue produces a named answer instead of unbounded growth.

these windows prove routing, settlement and bounded waits. they do not claim that a silent host is healthy, or that cancellation can stop native code.

</details>

## what breaks

matching replies by arrival order crosses two callers as soon as their answers arrive out of order.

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
caption: The interrupt stops at the seam; the token reaches the host. The id that owns the waiter decides which side answers first.
```

<details class="breaks-more">
<summary>more failure modes</summary>

a wildcard response route compiles, drops the new answer and leaves its caller in pending. the exhaustive match makes that omission a compiler error (SageFs.Core/FsiHostClient.fs:215#wildcard).

treating a spent ceiling as a process death destroys a debugger session that can still answer. the pending ticket and the HostSpoke pulse update exist so silence can recover (SageFs.Core/FsiHostClient.fs:316#SilentHost.WaitEvent.CeilingSpent).

interrupting the worker thread that waits on a remote host abandons the eval. the host keeps running, and the next eval queues behind work nobody owns (SageFs.Core/FsiSession.fs:140#abandons). the eval token sends the host an Interrupt instead.

removing a pending call after its grace races a real reply. graceRanOut uses pending.TryRemove as the decision: the side that removes the id first settles the outcome (SageFs.Core/FsiHostClient.fs:192#EvalInterrupts.graceExpired).

a queue that blocks the reader stops output and cancellation from reaching the host. a queue that grows without bound consumes memory while the session thread is stuck. admission refuses and answers at the boundary (SageFs.FsiHost/FsiProtocol.fs:700#producer).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits


read `wire-contract` first for Request, Response and decode. then follow FsiHostClient.fs from dispatch through readLoop, roundTripWith and roundTripWithin. `session-seam` explains why a remote wait needs a host-aware cancel. `fsharp-core-rewrite` covers a different host failure, where the process lives but a project call resolves against the wrong core. `work-admission-alternatives` weighs the lease that governs expensive work.

## try it

1. hold a host under a debugger past the ceiling and predict HostSilent with a live pending request.
2. release the debugger and watch the same request complete.
3. cancel an eval that is still queued and follow planInterrupt to DropQueued. the host answers EvalNeverRan and skips the work.

the decisive line is SageFs.Core/FsiHostClient.fs:316#SilentHost.WaitEvent.CeilingSpent.

```proof
sed -n '305,322p' SageFs.Core/FsiHostClient.fs
---
  let roundTripWithin (ceiling: TimeSpan) (make: int64 -> Request) : Async<SilentHost.WaitEnd<Response>> =
    async {
      match dispatch make with
      | Result.Error(Gone hostEnd) -> return SilentHost.WaitEnd.HostGone(describeEnd hostEnd)
      | Result.Error(Got response) -> return SilentHost.WaitEnd.Replied response
      | Result.Ok(_, waiting) ->
        use spent = new CancellationTokenSource()
        let! first = Task.WhenAny(waiting.Task, Task.Delay(ceiling, spent.Token)) |> Async.AwaitTask
        spent.Cancel()
        let event =
          match obj.ReferenceEquals(first, waiting.Task) with
          | false -> SilentHost.WaitEvent.CeilingSpent
          | true ->
            match waiting.Task.Result with
            | Got response -> SilentHost.WaitEvent.Answer response
            | Gone hostEnd -> SilentHost.WaitEvent.HostEnded(describeEnd hostEnd)
        return SilentHost.Wait.endOf event
    }
```

the decisive line is SageFs.FsiHost/FsiProtocol.fs:810#planInterrupt.

```proof
sed -n '806,821p' SageFs.FsiHost/FsiProtocol.fs
---
    | NothingToInterrupt

  /// `running` is the id of the eval on the session thread, `queued` the ids waiting behind it, `target` the request the
  /// interrupt names.
  let planInterrupt (running: int64 voption) (queued: int64 list) (target: int64) : Plan =
    match running, List.contains target queued with
    | ValueSome current, _ when current = target -> Plan.InterruptRunning
    | _, true -> Plan.DropQueued
    | _, false -> Plan.NothingToInterrupt

  /// What to do when an interrupted request's grace has run out.
  type GraceVerdict =
    | KeepHost
    | KillHost

  /// `stillWaiting`: the request has not been answered.
```

</details>
