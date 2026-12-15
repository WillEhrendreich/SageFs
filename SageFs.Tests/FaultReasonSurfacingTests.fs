/// When a session faulted, every MCP tool (get_fsi_status included) said
/// "Session is faulted. Run reset..." and nothing else. The real reason, e.g.
/// "Not all DLLs are found ...", only showed up in /api/sessions, so an agent
/// had no idea what went wrong. These pin that the reason the daemon recorded
/// travels with the faulted resolution into the text agents read.
module SageFs.Tests.FaultReasonSurfacingTests

open System
open Expecto
open Expecto.Flip
open FsCheck
open FsCheck.FSharp
open SageFs
open SageFs.McpTools
open SageFs.McpSessionRouting
open SageFs.WorkerProtocol

let private at = DateTime(2026, 9, 22, 12, 0, 0, DateTimeKind.Utc)

let private sessionWith (status: SessionLifecycleStatus) : SessionInfo =
  { Id = SessionId.validate "abcd1234" |> Result.defaultWith (fun e -> failwithf "bad test session id: %s" e)
    Name = None
    Projects = []
    WorkingDirectory = "/src"
    SolutionRoot = None
    CreatedAt = at
    LastActivity = at
    Status = status
    Workflow = WorkflowTypes.SessionWorkflow.Interactive
    ActiveProject = None
    ProjectRoles = []
    App = AppRun.AppRunState.NotRunning; Rebuild = LastRebuild.NeverRebuilt; Reload = SessionReload.NoReloadYet; Freshness = SageFs.ReplFreshness.InSync }

let private reasonOf (resolution: SessionResolution) =
  match resolution with
  | SessionResolution.FaultedSession (_, cause) -> cause
  | other -> failtestf "expected a faulted resolution, got %A" other

[<Tests>]
let tests =
  testList "MCP fault reason surfacing" [

    testCase "WHY: a faulted session's recorded reason reaches the text every tool returns" <| fun _ ->
      let reason = "Initial warm-up failed: Not all DLLs are found (3 missing)."
      let resolution = classifySessionAvailability (Some (sessionWith (SessionLifecycleStatus.Faulted(FaultReason.Reported reason, None)))) false
      reasonOf resolution |> Expect.equal "the cause carries the recorded reason" (FaultCause.Recorded reason)
      formatSessionResolution resolution
      |> Expect.stringContains "get_fsi_status and friends say why, not just 'faulted'" reason

    testCase "a fault with no recorded reason says so instead of pretending" <| fun _ ->
      let resolution = classifySessionAvailability (Some (sessionWith (SessionLifecycleStatus.Faulted(FaultReason.Unexplained FaultOrigin.NotRecorded, None)))) false
      reasonOf resolution |> Expect.equal "no reason to carry" FaultCause.NoReasonRecorded
      formatSessionResolution resolution
      |> Expect.stringContains "points at the daemon log" "daemon log"

    testCase "a stopped session is a faulted resolution whose cause is Stopped" <| fun _ ->
      classifySessionAvailability (Some (sessionWith SessionLifecycleStatus.Stopped)) false
      |> reasonOf
      |> Expect.equal "stopped is its own cause" FaultCause.Stopped

    testCase "a blank recorded reason counts as no reason" <| fun _ ->
      FaultCause.ofStatus (SessionLifecycleStatus.Faulted(FaultReason.Reported "  ", None))
      |> Expect.equal "whitespace isn't a reason" FaultCause.NoReasonRecorded

    testCase "WHY — a crashed host is told to hard reset, not that it may be mid-restart" <| fun _ ->
      let crash = { Exit = HostExit.ExitedWith 134; Output = "unhandled exception" }
      let handle = { Pid = 1234; Port = Some 37749 }
      let resolution = classifySessionAvailability (Some (sessionWith (SessionLifecycleStatus.HostCrashed (handle, crash)))) false
      let text = formatSessionResolution resolution
      text |> Expect.stringContains "names the recovery the crash record already carries" "hard_reset_fsi_session"
      text.Contains "may be mid-restart" |> Expect.isFalse "a dead host is not a worker that is still starting"

    testCase "WHY: a warming session's text promises no fixed duration, and points at progress and the wait" <| fun _ ->
      let text = formatSessionResolution (SessionResolution.WarmingUp ("a0a0a0a0", SessionLifecycleStatus.Stopped))
      text.Contains "15-30" |> Expect.isFalse "a big repo warms for minutes, so a fixed estimate misleads"
      text |> Expect.stringContains "progress is where the evidence lives" "progress"
      text |> Expect.stringContains "the wait is the way to ask" "wait_seconds=60"

    testProperty "PROPERTY: any non-blank recorded reason appears verbatim in the faulted message" <|
      fun (NonWhiteSpaceString reason) ->
        let resolution = classifySessionAvailability (Some (sessionWith (SessionLifecycleStatus.Faulted(FaultReason.Reported reason, None)))) false
        (formatSessionResolution resolution).Contains reason
  ]
