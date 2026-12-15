module SageFs.Server.WorkerSignals

open System
open System.Runtime.InteropServices
open System.Threading
open SageFs

/// SIGINT (CancelKeyPress): cancel for the graceful path, nothing more.
let installCancelKeyPress (cts: CancellationTokenSource) : unit =
  Console.CancelKeyPress.Add(fun e ->
    e.Cancel <- true
    try cts.Cancel() with :? ObjectDisposedException -> ())

/// SIGTERM means stop now: cancel for the graceful path, then exit on the
/// graceful-shutdown watchdog fuse so a worker wedged in a blocking eval
/// cannot hold the process alive (issue #199).
let installSigterm (cts: CancellationTokenSource) : IDisposable =
  PosixSignalRegistration.Create(
    PosixSignal.SIGTERM,
    fun context ->
      context.Cancel <- false
      try cts.Cancel() with :? ObjectDisposedException -> ()
      System.Threading.Tasks.Task.Delay(Timeouts.gracefulShutdownWatchdog)
      |> fun task -> task.ContinueWith(fun _ -> Environment.Exit(0)) |> ignore)
