namespace SageFs

open System.Threading.Tasks
open SageFs
open SageFs.McpTools
open SageFs.McpSessionRouting
open SageFs.McpEcho

/// Workflow switching, split out of Mcp.fs for the file-size budget; the function is unchanged.
module McpWorkflowSwitch =

  let switchWorkflow
    (ctx: McpContext)
    (agent: string)
    (sessionId: string option)
    (workingDirectory: string option)
    (targetStr: string)
    (dryRun: bool)
    : Task<EchoResult> =
    task {
      // 1. Parse target workflow — one alias table (WorkflowTypes.tryOfString),
      // shared with ofString, so create and switch never disagree on spellings.
      let targetOpt = WorkflowTypes.SessionWorkflow.tryOfString targetStr
      match targetOpt with
      | None -> return EchoResult.Failed (McpToolRefusals.unknownWorkflow targetStr)
      | Some target ->
      // 2. Resolve session: an explicit session_id wins over working_directory, so two
      // sessions in one directory can each be switched (issue #200).
      let! resolution = resolveSessionId ctx agent sessionId workingDirectory
      match routed resolution with
      | Error refusal -> return EchoResult.Failed refusal
      | Ok sid ->
      // 3. Get session info for current workflow
      let validId = toSessionId sid
      let! info = ctx.SessionOps.GetSessionInfo validId
      match info with
      | None -> return EchoResult.Failed (SageFsError.SessionNotFound sid)
      | Some sessionInfo ->
      let current = sessionInfo.Workflow
      let cost = WorkflowTypes.TransitionCost.compute 0 0
      let prevLabel = WorkflowTypes.SessionWorkflow.label current
      let targetLabel = WorkflowTypes.SessionWorkflow.label target
      let serializeOutcome outcome =
        match outcome with
        | WorkflowTypes.WorkflowSwitchOutcome.AlreadyActive (c, msg) ->
          Json.serialize (Json.indented Json.standard)
            {| Outcome = "alreadyActive"
               PreviousWorkflow = prevLabel
               TargetWorkflow = targetLabel
               Cost = c; Switched = false
               NewSessionId = (None: string option)
               Message = msg |}
        | WorkflowTypes.WorkflowSwitchOutcome.DryRunPreview (c, msg) ->
          Json.serialize (Json.indented Json.standard)
            {| Outcome = "dryRunPreview"
               PreviousWorkflow = prevLabel
               TargetWorkflow = targetLabel
               Cost = c; Switched = false
               NewSessionId = (None: string option)
               Message = msg |}
        | WorkflowTypes.WorkflowSwitchOutcome.Executed (_, _, c, sid, msg) ->
          Json.serialize (Json.indented Json.standard)
            {| Outcome = "executed"
               PreviousWorkflow = prevLabel
               TargetWorkflow = targetLabel
               Cost = c; Switched = true
               NewSessionId = Some sid
               Message = msg |}
      // 4. If same workflow kind, no-op
      match WorkflowTypes.SessionWorkflow.label current = WorkflowTypes.SessionWorkflow.label target with
      | true ->
        let outcome = WorkflowTypes.WorkflowSwitchOutcome.alreadyInWorkflow current cost
        return EchoResult.Answered (serializeOutcome outcome)
      | false ->
      // 5. If dry run, return preview only
      match dryRun with
      | true ->
        let outcome = WorkflowTypes.WorkflowSwitchOutcome.preview current target cost
        return EchoResult.Answered (serializeOutcome outcome)
      | false ->
      // 6. Execute through the daemon's own switch: it restarts THIS session id spawn-first into
      // the target workflow. Creating a second session here hit the duplicate-session guard.
      let! switchResult = ctx.SessionOps.SwitchWorkflow sid target
      ctx.Dispatch |> Option.iter (fun d -> d (SageFsMsg.Editor EditorAction.ListSessions))
      match switchResult with
      | Result.Error err -> return EchoResult.Failed err
      | Result.Ok _ -> return EchoResult.Answered (serializeOutcome (WorkflowTypes.WorkflowSwitchOutcome.switched current target cost sid))
    }
