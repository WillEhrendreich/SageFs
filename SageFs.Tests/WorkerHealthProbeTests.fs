/// Roast-6 #3: production only detects a dead worker PROCESS
/// (`proc.Exited`) and stalled warmup — a worker that stays alive but stops
/// answering HTTP is never reaped. These tests prove the pure decision core
/// (`WorkerHealthProbe.decide`) and the generic probe loop (`.run`) close
/// that gap: consecutive misses restart at the threshold, a Healthy probe
/// resets the streak, and a probe that cannot complete (exception) is
/// fail-closed to a miss rather than silently counted as healthy.
module SageFs.Tests.WorkerHealthProbeTests

open System
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open FsCheck
open System.Diagnostics
open SageFs.WorkerHealthProbe

let private missed = ProbeOutcome.Missed "status transport failed"

let decideTests =
  testList "WorkerHealthProbe.decide" [

    testProperty "a Healthy outcome always resets the miss streak to 0" <|
      fun (PositiveInt threshold) (NonNegativeInt missCount) ->
        decide threshold missCount ProbeOutcome.Healthy
        |> Expect.equal "Healthy resets to Continue 0" (Decision.Continue 0)

    testProperty "a Missed outcome restarts exactly when the streak reaches the threshold" <|
      fun (PositiveInt threshold) (NonNegativeInt missCount) ->
        let expected =
          match missCount + 1 >= threshold with
          | true -> Decision.Restart
          | false -> Decision.Continue(missCount + 1)
        decide threshold missCount missed
        |> Expect.equal "Missed increments, restarting at/over threshold" expected

    testCase "threshold 1: a single Missed restarts immediately" <| fun () ->
      decide 1 0 missed
      |> Expect.equal "one miss is enough at threshold 1" Decision.Restart

    testCase "threshold 3: two misses continue, a third restarts" <| fun () ->
      decide 3 0 missed |> Expect.equal "miss 1 of 3" (Decision.Continue 1)
      decide 3 1 missed |> Expect.equal "miss 2 of 3" (Decision.Continue 2)
      decide 3 2 missed |> Expect.equal "miss 3 of 3 restarts" Decision.Restart

    testCase "the previous pid shown during restart no longer owns a health probe" <| fun () ->
      let oldPid = 1001
      let restarting =
        SageFs.WorkerProtocol.SessionLifecycleStatus.Restarting
          (SageFs.WorkerProtocol.PreviousWorker.ofPid (Some oldPid))
      let worker : SageFs.WorkerProtocol.WorkerHandle = { Pid = oldPid; Port = Some 4001 }
      isCurrentWorker worker (Some restarting)
      |> Expect.isFalse "a retained previous pid must not keep its old health monitor alive"

    testCase "a health probe acts only on its exact worker incarnation" <| fun () ->
      use expectedProcess = new Process()
      use replacementProcess = new Process()
      let expected : SageFs.WorkerProtocol.WorkerHandle = { Pid = 1001; Port = Some 4001 }
      let current =
        SageFs.WorkerProtocol.SessionLifecycleStatus.Ready expected
      isCurrentWorker expected (Some current)
      |> Expect.isTrue "the current Ready worker remains monitored"
      let replacedHandle = { expected with Pid = 1002 }
      isCurrentWorker replacedHandle (Some current)
      |> Expect.isFalse "a health monitor for another process cannot act on this one"
      isCurrentIncarnation expectedProcess expected (Some replacementProcess) (Some current)
      |> Expect.isFalse "a replacement process with the same pid and port is a different incarnation"
      isCurrentIncarnation expectedProcess expected (Some expectedProcess) (Some current)
      |> Expect.isTrue "the exact live process and worker handle remain eligible"
      isCurrentIncarnation expectedProcess expected (Some expectedProcess)
        (Some (SageFs.WorkerProtocol.SessionLifecycleStatus.Restarting (SageFs.WorkerProtocol.PreviousWorker.ofPid (Some expected.Pid))))
      |> Expect.isFalse "a retained pid during restart cannot own the old probe"
      let resettingHost = SageFs.WorkerProtocol.SessionLifecycleStatus.Starting expected
      isCurrentWorker expected (Some resettingHost)
      |> Expect.isTrue "an in-place host reset keeps the same worker alive and monitored"
      isCurrentIncarnation expectedProcess expected (Some expectedProcess) (Some resettingHost)
      |> Expect.isTrue "the same process remains the owner during an in-place host reset"

    testCase "a Healthy probe between misses resets the streak — it never accumulates across gaps" <| fun () ->
      let afterMiss1 =
        match decide 3 0 missed with
        | Decision.Continue n -> n
        | Decision.Restart -> failtest "should not restart after one miss at threshold 3"
      let afterHealthy =
        match decide 3 afterMiss1 ProbeOutcome.Healthy with
        | Decision.Continue n -> n
        | Decision.Restart -> failtest "Healthy must never restart"
      afterHealthy |> Expect.equal "streak reset to 0" 0
      decide 3 afterHealthy missed
      |> Expect.equal "a fresh miss after the reset is only miss 1 of 3 again" (Decision.Continue 1)
  ]

let runLoopTests =
  testList "WorkerHealthProbe.run" [

    testTask "fail-closed: a probe that always throws restarts after exactly `threshold` iterations" {
      let mutable restartCount = 0
      let mutable probeCalls = 0
      let mutable restartReason = ""
      let throwingProbe () : Async<ProbeOutcome> =
        async {
          probeCalls <- probeCalls + 1
          return raise (InvalidOperationException "simulated transport failure")
        }
      let threshold = 3
      let loop =
        run throwingProbe threshold 5 (fun () -> true) ignore (fun reason -> restartCount <- restartCount + 1; restartReason <- reason)
      do! loop |> Async.StartAsTask :> Task

      restartCount |> Expect.equal "onRestart fired exactly once" 1
      probeCalls |> Expect.equal "exactly `threshold` probes ran before restarting" threshold
      restartReason |> Expect.stringContains "the threshold reason retains the exception type" "InvalidOperationException"
      restartReason |> Expect.stringContains "the threshold reason retains the exception message" "simulated transport failure"
    }

    testTask "a consistently Healthy probe never restarts, even after many intervals" {
      let mutable restartCount = 0
      let mutable probeCalls = 0
      let healthyProbe () : Async<ProbeOutcome> =
        async {
          probeCalls <- probeCalls + 1
          return ProbeOutcome.Healthy
        }
      // Driven off the probe count, not a 120 ms wall-clock window: a window that starts when the case is
      // built has usually run out before a starved thread pool schedules the loop's first turn, and then no
      // probe runs at all. Twenty healthy probes are "many intervals", and the loop stops on its own after them.
      let manyIntervals = 20
      let shouldContinue () = probeCalls < manyIntervals
      do!
        run healthyProbe 3 10 shouldContinue ignore (fun _ -> restartCount <- restartCount + 1)
        |> Async.StartAsTask :> Task

      restartCount |> Expect.equal "never restarted" 0
      probeCalls |> Expect.equal "the probe ran every interval until the loop stopped" manyIntervals
    }

    testTask "shouldContinue turning false stops the loop before the threshold is reached" {
      let mutable restartCount = 0
      let mutable probeCalls = 0
      let missingProbe () : Async<ProbeOutcome> =
        async {
          probeCalls <- probeCalls + 1
          return ProbeOutcome.Missed "missed probe"
        }
      // The worker this loop watches gets replaced after two misses — e.g. a
      // manual hard reset raced the probe. Driven off the probe-call count
      // (not wall-clock timing) so the stop point is deterministic: exactly
      // 2 misses run, well short of a threshold of 5, then the loop must
      // stop on its own rather than restart a worker it no longer owns.
      let shouldContinue () = probeCalls < 2
      do!
        run missingProbe 5 1 shouldContinue ignore (fun _ -> restartCount <- restartCount + 1)
        |> Async.StartAsTask :> Task

      probeCalls |> Expect.equal "stopped after exactly 2 misses" 2
      restartCount |> Expect.equal "never restarted once shouldContinue turned false" 0
    }

    testTask "a status the worker reports reaches the caller, and a worker reporting a crashed host is not restarted" {
      let crash : SageFs.HostCrash = { Exit = SageFs.ExitedWith 134; Output = "boom" }
      let mutable probeCalls = 0
      let reported = ResizeArray<SageFs.WorkerProtocol.SessionStatus>()
      let mutable restartCount = 0
      let crashedProbe () : Async<ProbeOutcome> =
        async {
          probeCalls <- probeCalls + 1
          return ProbeOutcome.Reported(SageFs.WorkerProtocol.SessionStatus.HostCrashed crash)
        }
      // Deterministic stop point: the loop ends after the third probe.
      let shouldContinue () = probeCalls < 3
      do!
        run crashedProbe 2 1 shouldContinue reported.Add (fun _ -> restartCount <- restartCount + 1)
        |> Async.StartAsTask :> Task

      reported |> Seq.toList
      |> Expect.equal "each probe handed the worker's own status over" (List.replicate 3 (SageFs.WorkerProtocol.SessionStatus.HostCrashed crash))
      restartCount |> Expect.equal "the worker answered, so it is not a hung worker to restart" 0
    }
  ]

[<Tests>]
let workerHealthProbeTests =
  testList "WorkerHealthProbe" [ decideTests; runLoopTests ]
