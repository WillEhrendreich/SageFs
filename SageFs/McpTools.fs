module SageFs.Server.McpTools

open System.ComponentModel
open System.Runtime.InteropServices
open System.Threading.Tasks
open ModelContextProtocol.Server
open Microsoft.Extensions.Logging
open SageFs.AppState
open SageFs.McpTools
open SageFs.Utils
open SageFs.McpSessionRouting
open SageFs.McpEcho
open System.Text.Json
open System.Text.Json.Nodes

/// The eval write-back decision and its verdict type, abbreviated where this file speaks it.
module EvalWriteBack = SageFs.Features.Tweak.EvalWriteBack

/// Emoji per tool category — printed once as a header, not per-line
/// Echo MCP tool results to the SageFs console for visibility

/// Global audit tracker for MCP tool usage analysis (synthesis 3.3).
let auditTracker = SageFs.McpToolAudit.AuditTracker()

let ok = function
  | Ok value -> value
  | Error err -> failwith err

/// Exhaustive, compiler-checked mapping from the `SageFsError` algebra to a
/// friction `BlockerKind`. This REPLACES `classifyFrictionOutcome`'s substring
/// matching (which scanned rendered "Blocked:"/"Error:" text for keywords like
/// "warm", "Multiple sessions match", "stale" — with a real precedence bug:
/// `Contains("affordance") || (Contains("not available") && Contains("tool"))`
/// let "not available" alone win the `&&` before the `tool` check narrowed it).
/// A tool's own typed result (a `SageFsError` case, or `None` for success) is
/// classified directly here — no text is parsed, and the compiler refuses this
/// module to build if a new `SageFsError` case is added without a matching arm.
let blockerKindOf : SageFs.SageFsError -> SageFs.Features.FrictionTelemetryTypes.BlockerKind = function
  | SageFs.SageFsError.ToolNotAvailable _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.AffordanceMismatch
  | SageFs.SageFsError.SessionNotFound _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionMissing
  | SageFs.SageFsError.NoActiveSessions -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionMissing
  | SageFs.SageFsError.AmbiguousSessions _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionAmbiguous
  | SageFs.SageFsError.SessionCreationFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.NeedsRebuild _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.DuplicateSession _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  | SageFs.SageFsError.UnsafeSessionPath _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  | SageFs.SageFsError.ProjectFrameworkNotHostable _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  | SageFs.SageFsError.SessionStopFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.SessionSwitchFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  // SessionNotRoutable is the generic "not ready right now" case used while
  // a session is starting/restarting/mid-transition — SessionWarming is its
  // most common and most actionable meaning (see sessionRoutingError, which
  // constructs it specifically for the WarmingUp/Unroutable resolutions).
  | SageFs.SageFsError.SessionNotRoutable _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionWarming
  | SageFs.SageFsError.WorkerCommunicationFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  | SageFs.SageFsError.FsiHostCrashed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.WorkerSpawnFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.WorkerTimeout _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  | SageFs.SageFsError.WorkerHttpError _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  | SageFs.SageFsError.PipeClosed -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  | SageFs.SageFsError.EvalFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.ResetFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.HardResetFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.HardResetRefused _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionWarming // already in flight: the same wait as warmup
  | SageFs.SageFsError.BuildFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.ScriptLoadFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.CheckFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.CompletionFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.CancelFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.EvalSupersededByReset -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.WarmupOpenFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionWarming
  | SageFs.SageFsError.WarmupContextFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionWarming
  | SageFs.SageFsError.HotReloadFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  // A confirmed-stale loaded definition (targeted_verify) is reported as
  // HotReloadStateError — see targetedVerifyResult in Mcp.fs.
  | SageFs.SageFsError.HotReloadStateError _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.LoadedStateStale
  | SageFs.SageFsError.AppRunFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.AppStopFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.RestartLimitExceeded _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.DaemonStartFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.DaemonNotRunning -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.PortInUse _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.SseConnectionError _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  | SageFs.SageFsError.SupervisorBusy _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  // Same admission-refused shape as SupervisorBusy — the daemon said no
  // because it's overloaded (machine memory, not mailbox depth), not
  // because the request itself was wrong.
  | SageFs.SageFsError.MemoryPressureRefused _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.TransportFailure
  | SageFs.SageFsError.JsonParseError _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  // A cohort command the caller wasn't permitted to run given the current
  // cohort state/authority (not the claim holder, not the conductor, scope
  // already claimed, stale fence): the request was invalid for the state, not
  // an internal failure.
  | SageFs.SageFsError.CohortActionFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  | SageFs.SageFsError.CohortRefused _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  // The server the call reached cannot run cohort commands at all: an operation that failed, not a bad request.
  | SageFs.SageFsError.CohortOwnerNotWired -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  // A restart in progress is the session coming back, the same wait as warmup.
  | SageFs.SageFsError.SessionRestarting _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.SessionWarming
  // A failure a tool body only described in text: it failed, and the text names no finer family.
  | SageFs.SageFsError.ToolFailed _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed
  | SageFs.SageFsError.UnknownTool _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.InvalidRequest
  // An exception the algebra had no specific case for. OperationFailed (not
  // the old fallback's InvalidRequest — the caller's request was not
  // necessarily invalid) is the honest "something broke" bucket.
  | SageFs.SageFsError.Unexpected _ -> SageFs.Features.FrictionTelemetryTypes.BlockerKind.OperationFailed

/// Build the friction outcome directly from a tool's own typed result —
/// `Ok` is a clean completion, `Error err` is classified via `blockerKindOf`.
/// Never re-parses display text.
let frictionOutcomeOf (outcome: Result<string, SageFs.SageFsError>) : SageFs.Features.FrictionTelemetryTypes.FrictionOutcome =
  match outcome with
  | Ok _ -> SageFs.Features.FrictionTelemetryTypes.FrictionOutcome.CompletedCleanly
  | Error err -> SageFs.Features.FrictionTelemetryTypes.FrictionOutcome.EncounteredBlocker (blockerKindOf err)

/// Brief B9 (observed-friction-plan.md §B9) — the FSI session id "mcp"'s
/// connection currently has active, if any. `"mcp"` here is only a dummy
/// agentName argument: `activeSessionId`/`resolvedKey` resolve the REAL
/// routing key from the connection-bound `currentTransportSessionId`
/// (Mcp.fs:88-103) whenever a transport is bound, ignoring the agentName
/// entirely in that case — so this correctly finds the calling connection's
/// own active session without `recordToolResult` needing an agentName
/// parameter threaded through every `withEcho*` call site. Falls back to the
/// "mcp" sentinel (the pre-B9 behavior) only when no transport is bound
/// (direct/unit-test calls) or the connection has no active session yet.
let private resolvedSessionRefValue (ctx: McpContext) =
  match activeSessionId ctx "mcp" with
  | "" -> "mcp"
  | sid -> sid

/// Brief B9 — the resolved, connection-bound routing identity for the
/// CURRENT call, or "" when no transport is bound (matches the additive
/// field's back-compat default). See `resolvedSessionRefValue` above for why
/// "mcp" is a safe dummy agentName here.
let private resolvedAgentKeyValue () =
  match currentTransportSessionId.Value with
  | Some tsid when not (System.String.IsNullOrWhiteSpace tsid) -> resolvedKey "mcp"
  | _ -> ""

/// Brief B9 — a short, sanitized (never raw code/secrets/paths/emails/
/// session-ids) summary of the failure, derived from the tool's own typed
/// `SageFsError` via `FrictionSanitize.sanitizeText`. "" for a clean
/// completion.
let private errorSignatureOf (outcome: Result<string, SageFs.SageFsError>) =
  match outcome with
  | Ok _ -> ""
  | Error err ->
    SageFs.Features.FrictionSanitize.sanitizeText
      (SageFs.SageFsError.describe err)
      SageFs.Features.FrictionSanitize.MaxTextLen

let recordToolResult (ctx: McpContext) (toolName: string) (outcome: Result<string, SageFs.SageFsError>) (elapsedMs: int) =
  let event : SageFs.Features.FrictionTelemetryTypes.FrictionEvent =
    { SageFs.Features.FrictionTelemetryTypes.FrictionEvent.OccurredAtUtc = System.DateTimeOffset.UtcNow
      Session = SageFs.Features.FrictionTelemetryTypes.SessionRef.create (resolvedSessionRefValue ctx) |> ok
      Tool = SageFs.Features.FrictionTelemetryTypes.ToolName.create toolName |> ok
      Intent = SageFs.Features.FrictionTelemetryTypes.IntentKind.ExploreCode
      Outcome = frictionOutcomeOf outcome
      Duration = SageFs.Features.FrictionTelemetryTypes.DurationMs.create elapsedMs |> ok
      FollowUp = SageFs.Features.FrictionTelemetryTypes.FollowUp.NoFollowUpYet
      ContextCost = SageFs.Features.FrictionTelemetryTypes.ContextCost.Focused
      SageFsVersion = SageFs.Features.FrictionTelemetryTypes.SageFsVersion.current ()
      AgentKey = resolvedAgentKeyValue ()
      ErrorSignature = errorSignatureOf outcome }
  match ctx.FrictionStore with
  | Some store ->
    task {
      let! _ = SageFs.Features.McpFrictionRecorder.Recorder.appendEventDirect store event
      return ()
    }
  | None ->
    task { return () }  // FrictionStore is required — no fallback

let feedbackKindText = function
  | SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ToolOutputWasTooLarge -> "ToolOutputWasTooLarge"
  | SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ToolIntentWasUnclear -> "ToolIntentWasUnclear"
  | SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ToolNameWasMisleading -> "ToolNameWasMisleading"
  | SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.NeededAnotherToolToFinish -> "NeededAnotherToolToFinish"
  | SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ResultDidNotEstablishTrust -> "ResultDidNotEstablishTrust"

/// One JSON object per observed (passively-detected) signal: its stable id
/// (`FrictionSignal.id`), confidence, scope, and the case's own fields.
/// Exhaustive over `FrictionSignal` — the compiler refuses this module to
/// build if a new case is added without a matching arm here (repo
/// convention: no magic strings, and the algebra's cases drive their own
/// serialization instead of being flattened to prose).
let private observedSignalJson (signal: SageFs.Features.ObservedFrictionTypes.DetectedSignal) =
  let node = JsonObject()
  node["Id"] <- JsonValue.Create(SageFs.Features.ObservedFrictionTypes.FrictionSignal.id signal.Signal)
  node["Confidence"] <- JsonValue.Create(string signal.Confidence)
  node["Scope"] <-
    JsonValue.Create(
      match signal.Scope with
      | SageFs.Features.ObservedFrictionTypes.SignalScope.DaemonWide -> "DaemonWide"
      | SageFs.Features.ObservedFrictionTypes.SignalScope.Session session ->
        sprintf "Session:%s" (SageFs.Features.FrictionTelemetryTypes.SessionRef.value session)
      | SageFs.Features.ObservedFrictionTypes.SignalScope.Agent agent -> sprintf "Agent:%s" agent)
  match signal.Signal with
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.ExcessivePolling(tool, calls, successes, window) ->
    node["Tool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value tool)
    node["Calls"] <- JsonValue.Create(calls)
    node["Successes"] <- JsonValue.Create(successes)
    node["EventCount"] <- JsonValue.Create(window.EventCount)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.ResetThrash(resets, window) ->
    node["Resets"] <- JsonValue.Create(resets)
    node["EventCount"] <- JsonValue.Create(window.EventCount)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.HardResetAfterCreate gap ->
    node["GapMs"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.DurationMs.value gap)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.UnattributedFailure(rawTool, count) ->
    node["RawTool"] <- JsonValue.Create(rawTool)
    node["Count"] <- JsonValue.Create(count)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.InvalidStateCall(tool, blocked) ->
    node["Tool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value tool)
    node["Blocked"] <- JsonValue.Create(blocked)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.RepeatedSameError(blocker, run) ->
    node["Blocker"] <- JsonValue.Create(string blocker)
    node["Run"] <- JsonValue.Create(run)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.RetryLoop(tool, attempts) ->
    node["Tool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value tool)
    node["Attempts"] <- JsonValue.Create(attempts)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.Abandonment(tool, lastBlocker) ->
    node["Tool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value tool)
    node["LastBlocker"] <- JsonValue.Create(string lastBlocker)
  | SageFs.Features.ObservedFrictionTypes.FrictionSignal.SlowTimeToFirstSuccess(elapsed, failedBefore) ->
    node["ElapsedMs"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.DurationMs.value elapsed)
    node["FailedBefore"] <- JsonValue.Create(failedBefore)
  node

let frictionReportJson
  (report: SageFs.Features.FrictionTelemetry.FrictionReport)
  (observedSignals: SageFs.Features.ObservedFrictionTypes.DetectedSignal list) =
  let blockerText = function | Some blocker -> Some (string blocker) | None -> None
  let toolText = function | Some tool -> Some (SageFs.Features.FrictionTelemetryTypes.ToolName.value tool) | None -> None

  let recentFeedbackByTool =
    report.RecentFeedback
    |> List.map (fun item -> SageFs.Features.FrictionTelemetryTypes.ToolName.value item.Tool, item)
    |> Map.ofList

  let topTools = JsonArray()
  report.HighestPriorityTools
  |> List.filter (fun item -> SageFs.Features.FrictionTelemetry.Summaries.isActionableTool item.Tool)
  |> List.iter (fun item ->
    let toolName = SageFs.Features.FrictionTelemetryTypes.ToolName.value item.Tool
    let fallbackAlternative =
      recentFeedbackByTool
      |> Map.tryFind toolName
      |> Option.bind (fun item -> item.LatestAlternative)
    let mostCommonAlternative =
      match toolText item.MostCommonAlternative, fallbackAlternative with
      | Some tool, _ -> Some tool
      | None, alt -> alt
    let suggestedFixTarget =
      match mostCommonAlternative, item.SuggestedFixTarget.StartsWith("Clarify", System.StringComparison.OrdinalIgnoreCase) with
      | Some tool, true -> sprintf "Agents keep resolving this via %s; merge or cross-link that path directly." tool
      | _ -> item.SuggestedFixTarget
    let node = JsonObject()
    node["Tool"] <- JsonValue.Create(toolName)
    node["TotalInvocations"] <- JsonValue.Create(item.TotalInvocations)
    node["BlockedCount"] <- JsonValue.Create(item.BlockedCount)
    node["AbandonedCount"] <- JsonValue.Create(item.AbandonedCount)
    node["ExplicitFeedbackCount"] <- JsonValue.Create(item.ExplicitFeedbackCount)
    node["MostCommonBlocker"] <- JsonValue.Create(blockerText item.MostCommonBlocker)
    node["MostCommonFollowUp"] <- JsonValue.Create(toolText item.MostCommonFollowUp)
    node["MostCommonAlternative"] <- JsonValue.Create(mostCommonAlternative)
    node["SuggestedFixTarget"] <- JsonValue.Create(suggestedFixTarget)
    topTools.Add(node))

  let topBlockers = JsonArray()
  report.TopBlockers
  |> List.iter (fun item ->
    let tools = JsonArray()
    item.MostAffectedTools
    |> List.iter (fun tool -> tools.Add(JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value tool)))
    let node = JsonObject()
    node["Blocker"] <- JsonValue.Create(string item.Blocker)
    node["Count"] <- JsonValue.Create(item.Count)
    node["MostAffectedTools"] <- tools
    topBlockers.Add(node))

  let transitions = JsonArray()
  report.FrequentTransitions
  |> List.iter (fun item ->
    let node = JsonObject()
    node["FromTool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value item.FromTool)
    node["ToTool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value item.ToTool)
    node["Frequency"] <- JsonValue.Create(item.Frequency)
    transitions.Add(node))

  let recentFeedback = JsonArray()
  report.RecentFeedback
  |> List.iter (fun item ->
    let node = JsonObject()
    node["Tool"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.ToolName.value item.Tool)
    node["Kind"] <- JsonValue.Create(feedbackKindText item.Kind)
    node["Count"] <- JsonValue.Create(item.Count)
    node["LatestReason"] <- JsonValue.Create(item.LatestReason)
    node["LatestAlternative"] <- JsonValue.Create(item.LatestAlternative)
    recentFeedback.Add(node))

  let payload = JsonObject()
  let recommendedWorkItems = JsonArray()
  report.RecommendedWorkItems
  |> List.iter (fun item ->
    let node = JsonObject()
    node["Title"] <- JsonValue.Create(item.Title)
    node["TargetTool"] <- JsonValue.Create(item.TargetTool |> Option.map SageFs.Features.FrictionTelemetryTypes.ToolName.value)
    node["LikelyFixType"] <- JsonValue.Create(item.LikelyFixType)
    node["Reason"] <- JsonValue.Create(item.Reason)
    node["SuggestedAction"] <- JsonValue.Create(item.SuggestedAction)
    recommendedWorkItems.Add(node))

  let observedSignalsJson = JsonArray()
  observedSignals |> List.iter (fun signal -> observedSignalsJson.Add(observedSignalJson signal))

  payload["TotalEvents"] <- JsonValue.Create(report.TotalEvents)
  payload["TotalFeedbackItems"] <- JsonValue.Create(report.TotalFeedbackItems)
  payload["SageFsVersion"] <- JsonValue.Create(SageFs.Features.FrictionTelemetryTypes.SageFsVersion.current ())
  payload["HighestPriorityTools"] <- topTools
  payload["TopBlockers"] <- topBlockers
  payload["FrequentTransitions"] <- transitions
  payload["RecentFeedback"] <- recentFeedback
  payload["RecommendedWorkItems"] <- recommendedWorkItems
  payload["ObservedSignals"] <- observedSignalsJson
  payload.ToJsonString()

/// The counters, the audit line and the log lines for a call that finished. Best effort: they decorate the
/// call, so a failure here is counted by `EchoGuard` and never reaches the caller.
let echoSuccess (toolName: string) (sw: System.Diagnostics.Stopwatch) (result: string) : unit =
  SageFs.EchoGuard.attemptSync SageFs.EchoSink.ToolCounters (fun () ->
    SageFs.Instrumentation.mcpToolSuccesses.Add(1L, System.Collections.Generic.KeyValuePair("mcp.tool.name", box toolName))
    auditTracker.Record(toolName, sw.Elapsed.TotalMilliseconds, SageFs.McpToolAudit.Success)
    Log.info ">> %s" toolName
    Log.debug "%s" (result.Replace("\r\n", "\n").Replace("\n", "\r\n")))

/// The counters, the audit line and the closed span for a call that failed, with the same best-effort rule.
let echoFailure (toolName: string) (sw: System.Diagnostics.Stopwatch) (span: System.Diagnostics.Activity) (message: string) : unit =
  SageFs.EchoGuard.attemptSync SageFs.EchoSink.ToolCounters (fun () ->
    SageFs.Instrumentation.mcpToolFailures.Add(1L, System.Collections.Generic.KeyValuePair("mcp.tool.name", box toolName))
    auditTracker.Record(toolName, sw.Elapsed.TotalMilliseconds, SageFs.McpToolAudit.Failure))
  SageFs.EchoGuard.attemptSync SageFs.EchoSink.Span (fun () -> SageFs.Instrumentation.failSpan span message)

/// The friction record for a call, best effort: a store that throws (or a heap with no room to append
/// to it) is counted once and the call still answers.
let echoRecord (ctx: McpContext) (toolName: string) (outcome: Result<string, SageFs.SageFsError>) (sw: System.Diagnostics.Stopwatch) : Task =
  SageFs.EchoGuard.attempt SageFs.EchoSink.Friction (fun () ->
    recordToolResult ctx toolName outcome (int sw.Elapsed.TotalMilliseconds) :> Task)

/// The one place a tool call is instrumented and recorded from how it went. A body that threw keeps its own
/// exception (recorded as `Unexpected`); otherwise the call settles as its text or its typed error, and the caller
/// decides how the error reaches the client (`withEchoOutcome` raises it, the structured wrappers set isError on
/// the result they build). Either way the friction store records the real outcome.
let withEchoSettled (ctx: McpContext) (toolName: string) (t: Task<EchoResult>) : Task<Result<string, SageFs.SageFsError>> =
  task {
    SageFs.Instrumentation.mcpToolInvocations.Add(1L)
    let sw = System.Diagnostics.Stopwatch.StartNew()
    let span = SageFs.Instrumentation.startSpanWithKind SageFs.Instrumentation.mcpSource "mcp.tool.invoke" System.Diagnostics.ActivityKind.Server
                 ["mcp.tool.name", box toolName; "rpc.system", box "mcp"; "rpc.service", box "sagefs"; "rpc.method", box toolName]
    // Awaiting `t` itself throwing (a genuinely unexpected exception) is
    // handled separately from the tool reporting a classified failure, so a
    // caller's own `raise` of that failure is never re-recorded here as
    // SageFsError.Unexpected and double-counted.
    let! awaited =
      task {
        try
          let! result = t
          return Ok result
        with ex -> return Error ex
      }
    match awaited with
    | Error ex ->
      sw.Stop()
      echoFailure toolName sw span ex.Message
      do! echoRecord ctx toolName (Error (SageFs.SageFsError.Unexpected ex)) sw
      return raise ex
    | Ok echo ->
      sw.Stop()
      let outcome = match echo with EchoResult.Failed err -> Error err | EchoResult.Answered text -> Ok text
      do! echoRecord ctx toolName outcome sw
      match echo with
      | EchoResult.Answered text ->
        echoSuccess toolName sw text
        SageFs.EchoGuard.attemptSync SageFs.EchoSink.Span (fun () -> SageFs.Instrumentation.succeedSpan span)
        // Outbound size cap (roast-7 §13): the friction and audit records above kept the full text.
        return Ok (SageFs.McpAdapter.truncateForOutbound SageFs.McpAdapter.MaxOutboundResultBytes text)
      | EchoResult.Failed err ->
        echoFailure toolName sw span (SageFs.SageFsError.describe err)
        return Error err
  }

/// Like `withEcho`, but for a tool body that ALSO reports a structured
/// `SageFsError` when it did not complete cleanly. Friction is still
/// classified from the real typed error (never re-parsed from display
/// text). A `Some err` blocker is raised as a `SageFsErrorException` so the
/// server's CallToolFilter (McpServer.fs's `buildErrorResult`) turns it into
/// a structured `IsError=true` result carrying the algebra's
/// case/message/suggestedAction (sagefs-roast.md Finding #2). `None` means the
/// tool completed cleanly and its text is returned as-is.
let withEchoOutcome (ctx: McpContext) (toolName: string) (t: Task<string * SageFs.SageFsError option>) : Task<string> =
  task {
    let echo = task {
      let! text, blocker = t
      return match blocker with Some err -> EchoResult.Failed err | None -> EchoResult.Answered text
    }
    match! withEchoSettled ctx toolName echo with
    | Ok text -> return text
    | Error err -> return raise (SageFs.SageFsErrorException(err))
  }

/// `withEchoOutcome` for a tool whose result carries a secret shown once (`mint_member`). The tool hands back
/// the text to return, the text that is safe to log and record, and an optional blocker. Everything this
/// module does with a result (the daemon's log at debug level, the friction record, the outbound cap) sees
/// only the logged text; the caller alone gets the text with the secret in it.
let withEchoSecret (ctx: McpContext) (toolName: string) (t: Task<string * string * SageFs.SageFsError option>) : Task<string> =
  task {
    let revealed = ref ""
    let! _ =
      withEchoOutcome ctx toolName (task {
        let! shown, logged, blocker = t
        revealed.Value <- shown
        return logged, blocker
      })
    return revealed.Value
  }

/// The names hard_reset_fsi_session (rebuild=true) and the echo tests call. They once copied the wrapper with the
/// span closed before the friction record; every wrapper now settles through `withEchoSettled`.
let withEchoOutcomeNoAwaitRecord (ctx: McpContext) (toolName: string) (t: Task<string * SageFs.SageFsError option>) : Task<string> =
  withEchoOutcome ctx toolName t

/// `withEchoOutcome` for a body that says how it went with an `EchoResult`: a failure reaches the client with
/// isError and its own case, and the friction store records it as one.
let withEchoResult (ctx: McpContext) (toolName: string) (t: Task<EchoResult>) : Task<string> =
  task {
    match! withEchoSettled ctx toolName t with
    | Ok text -> return text
    | Error err -> return raise (SageFs.SageFsErrorException(err))
  }

/// The wrapper for a body that hands back display text only. The text is read once (`classifyEcho`), so a body
/// that wrote "Error: ..." is still reported with isError and recorded as a failure. A body that threw keeps its
/// own exception.
let withEcho (ctx: McpContext) (toolName: string) (t: Task<string>) : Task<string> =
  withEchoResult ctx toolName (task {
    let! text = t
    return classifyEcho text
  })

let withEchoNoAwaitRecord (ctx: McpContext) (toolName: string) (t: Task<string>) : Task<string> =
  withEcho ctx toolName t

/// What a hot reload tool call decided. A closed set, so an agent branches on
/// a token instead of reading the `health` prose.
[<RequireQualifiedAccess>]
type HotReloadOutcome =
  /// enable_hot_reload on a Hot Reload session: it is already on.
  | AlreadyActive
  /// enable_hot_reload on an Interactive or LiveTesting session.
  | RequiresLiveMode
  /// enable_hot_reload with SAGEFS_DEVRELOAD=0 set.
  | DisabledByEnvVar
  /// disable_hot_reload on a session that never had it.
  | NeverActive
  /// disable_hot_reload on a Hot Reload session: no per-session off-switch.
  | RuntimeDisableUnavailable
  /// reset_hot_reload_state with no binding: the kept list was returned.
  | Listed
  /// reset_hot_reload_state with no binding: nothing is kept.
  | NothingKept
  /// reset_hot_reload_state with a binding: its initializer ran.
  | StateReset
  /// reset_hot_reload_state with a binding: the worker refused it.
  | ResetRejected
  /// The session has no running worker to ask.
  | NoRunningWorker
  /// The session id did not validate.
  | UnknownSessionId
  /// The call did not resolve to a routable session.
  | SessionNotRoutable

module HotReloadOutcome =
  /// The one spelling of each outcome on the wire.
  let token (outcome: HotReloadOutcome) : string =
    match outcome with
    | HotReloadOutcome.AlreadyActive -> "AlreadyActive"
    | HotReloadOutcome.RequiresLiveMode -> "RequiresLiveMode"
    | HotReloadOutcome.DisabledByEnvVar -> "DisabledByEnvVar"
    | HotReloadOutcome.NeverActive -> "NeverActive"
    | HotReloadOutcome.RuntimeDisableUnavailable -> "RuntimeDisableUnavailable"
    | HotReloadOutcome.Listed -> "Listed"
    | HotReloadOutcome.NothingKept -> "NothingKept"
    | HotReloadOutcome.StateReset -> "StateReset"
    | HotReloadOutcome.ResetRejected -> "ResetRejected"
    | HotReloadOutcome.NoRunningWorker -> "NoRunningWorker"
    | HotReloadOutcome.UnknownSessionId -> "UnknownSessionId"
    | HotReloadOutcome.SessionNotRoutable -> "SessionNotRoutable"

/// A hot reload tool's reply. `Text` is the block people read (the same text
/// the tool returned before it had a structured result). `Fields` carries the
/// facts for StructuredContent next to the outcome token.
type HotReloadReply =
  { Text: string
    Outcome: HotReloadOutcome
    Fields: JsonObject }

module HotReloadReply =
  /// A reply whose text is the JSON of `fields`, as enable_hot_reload and
  /// disable_hot_reload have always returned it.
  let ofJson (outcome: HotReloadOutcome) (fields: JsonObject) : HotReloadReply =
    { Text = fields.ToJsonString(); Outcome = outcome; Fields = fields }

  /// A reply whose text is a plain message.
  let ofMessage (outcome: HotReloadOutcome) (text: string) : HotReloadReply =
    let fields = JsonObject()
    fields["message"] <- JsonValue.Create(text)
    { Text = text; Outcome = outcome; Fields = fields }

  /// The MCP result: the text block plus StructuredContent = fields + outcome.
  let toCallToolResult (reply: HotReloadReply) : ModelContextProtocol.Protocol.CallToolResult =
    let result = ModelContextProtocol.Protocol.CallToolResult()
    result.Content.Add(ModelContextProtocol.Protocol.TextContentBlock(Text = reply.Text))
    let structured = JsonObject()
    structured["outcome"] <- JsonValue.Create(HotReloadOutcome.token reply.Outcome)
    for KeyValue(name, value) in reply.Fields do
      structured[name] <- (match value with | null -> null | node -> node.DeepClone())
    use doc = JsonDocument.Parse(structured.ToJsonString())
    result.StructuredContent <- System.Nullable(doc.RootElement.Clone())
    result

/// `withEcho` for a tool that answers with a `HotReloadReply`: the same
/// instrumentation, friction record and outbound size cap on the text, then the
/// structured result around it.
let withEchoReply (ctx: McpContext) (toolName: string) (t: Task<HotReloadReply>) : Task<ModelContextProtocol.Protocol.CallToolResult> =
  task {
    let! settled = withEchoSettled ctx toolName (task { let! reply = t in return classifyEcho reply.Text })
    let! reply = t
    match settled with
    | Ok text -> return HotReloadReply.toCallToolResult { reply with Text = text }
    | Error _ ->
      // A refusal keeps its outcome token and text, and says it failed.
      let result = HotReloadReply.toCallToolResult reply
      result.IsError <- System.Nullable true
      return result
  }

/// A structured result with the REPL's freshness added as a field. The state is a field either way, so a client never has to read
/// its absence as "level".
let withReplFreshness (freshness: SageFs.ReplFreshness) (structuredJson: string) : string =
  match System.Text.Json.Nodes.JsonNode.Parse structuredJson with
  | :? System.Text.Json.Nodes.JsonObject as root ->
    root["replFreshness"] <- System.Text.Json.Nodes.JsonNode.Parse(SageFs.Json.serialize SageFs.Json.standard (SageFs.ReplFreshness.toWire freshness))
    root.ToJsonString()
  | _ -> structuredJson

/// A structured result with the eval write-back verdict added as a field — the exact line the text
/// block carries ("written back to <file>:<line>" / "not persisted: <reason>"), said as data so a
/// client branches on it instead of parsing prose, the same rule replFreshness is a field by.
let withWriteBack (writeBack: EvalWriteBack.WriteBack) (structuredJson: string) : string =
  match System.Text.Json.Nodes.JsonNode.Parse structuredJson with
  | :? System.Text.Json.Nodes.JsonObject as root ->
    root["writeBack"] <- System.Text.Json.Nodes.JsonValue.Create(EvalWriteBack.WriteBack.describe writeBack)
    root.ToJsonString()
  | _ -> structuredJson

/// The MCP result for `run_tests`: the receipt's plain-language text in the text block and
/// the receipt as data in StructuredContent, so an agent branches on a token, never on prose.
/// A refusal or an unattributable request is an error result; an in-flight or finished run is not.
let withEchoRunTests (ctx: McpContext) (freshness: SageFs.ReplFreshness) (t: Task<SageFs.McpRunTests.RunTestsOutcome>) : Task<ModelContextProtocol.Protocol.CallToolResult> =
  task {
    let! outcome = t
    let text, structured, isError =
      match outcome with
      | SageFs.McpRunTests.RunTestsOutcome.Receipt receipt ->
        let failed =
          match receipt with
          | SageFs.Features.RunReceipts.RunReceipt.Refused _
          | SageFs.Features.RunReceipts.RunReceipt.Unattributable _ -> true
          | _ -> false
        SageFs.Features.RunReceipts.TestRunReceipt.summarize receipt, Some (SageFs.Features.RunReceipts.TestRunReceipt.toJson receipt), failed
      | SageFs.McpRunTests.RunTestsOutcome.NotRoutable (message, _) -> sprintf "Error: %s" message, None, true
      | SageFs.McpRunTests.RunTestsOutcome.NoEngine ->
        "Error: run_tests needs the SageFs daemon. This process has no live-testing engine to ask.", None, true
    // The tests ran in the REPL's FSI host, which runs the build from before a delta the app took. Said after the receipt, and as a field.
    let annotated = SageFs.ReplFreshness.annotate freshness text
    let echo =
      match isError, classifyEcho annotated with
      | false, _ -> EchoResult.Answered annotated
      | true, (EchoResult.Failed _ as failed) -> failed
      | true, EchoResult.Answered _ -> EchoResult.Failed (SageFs.SageFsError.ToolFailed(annotated, EchoFailureText.noNextStep))
    let! settled = withEchoSettled ctx "run_tests" (Task.FromResult echo)
    let shown = match settled with Ok shown -> shown | Error _ -> annotated
    let result = ModelContextProtocol.Protocol.CallToolResult()
    result.Content.Add(ModelContextProtocol.Protocol.TextContentBlock(Text = shown))
    structured
    |> Option.iter (fun node ->
      use doc = System.Text.Json.JsonDocument.Parse(withReplFreshness freshness (node.ToJsonString()))
      result.StructuredContent <- System.Nullable(doc.RootElement.Clone()))
    match isError with
    | true -> result.IsError <- System.Nullable true
    | false -> ()
    return result
  }

/// The MCP result for a session-analysis tool: what it measured (or the one plain sentence that says what is missing
/// and what to do) in the text block, and the typed answer in StructuredContent. An agent branches on the `answer`
/// field, never on prose, so an empty answer cannot be read as a zero nobody counted.
let withEchoAnswer
  (ctx: McpContext)
  (toolName: string)
  (t: Task<SageFs.Features.ToolAnswers.ToolAnswer<SageFs.Features.ToolAnswers.Measurement>>)
  : Task<ModelContextProtocol.Protocol.CallToolResult> =
  task {
    let! settled = withEchoSettled ctx toolName (task { let! answer = t in return classifyEcho (SageFs.McpAnalysis.textOf answer) })
    let! answer = t
    let result = ModelContextProtocol.Protocol.CallToolResult()
    let text =
      match settled with
      | Ok text -> text
      | Error _ ->
        result.IsError <- System.Nullable true
        SageFs.McpAnalysis.textOf answer
    result.Content.Add(ModelContextProtocol.Protocol.TextContentBlock(Text = text))
    use doc = System.Text.Json.JsonDocument.Parse(SageFs.McpAnalysis.structuredOf answer)
    result.StructuredContent <- System.Nullable(doc.RootElement.Clone())
    return result
  }

/// What every session-analysis tool tells an agent about its answer.
[<Literal>]
let private AnswerShapeNote = """

ANSWER: structuredContent.answer is 'Measured' or 'NotAvailable'. Only 'Measured' carries data, and a Measured empty list is a real zero. 'NotAvailable' carries a closed `reason` token, a plain `message` and a `whatToDo`, and means the data was not there: it is never a zero. The text block is the measurement as before, or one sentence saying what is missing."""

[<Literal>]
let private WorkingDirectoryParam = SageFs.SharedParameters.WorkingDirectory.Route

[<Literal>]
let private SessionIdParam = SageFs.SharedParameters.SessionId.Route

[<Literal>]
let private RepositoryParam = SageFs.SharedParameters.WorkingDirectory.Repository

[<Literal>]
let private AgentNameMemberParam = SageFs.SharedParameters.AgentName.Member

[<Literal>]
let private AgentNameIdentifyParam = SageFs.SharedParameters.AgentName.Identify

/// What the lease tools tell an agent about who a lease belongs to. Claude sub-agents of one session
/// share ONE MCP connection, so the connection alone cannot tell them apart: a lease belongs to the
/// (connection, agent_name, working_directory) it was asked for under.
module private LeaseHolderNote =
  [<Literal>]
  let Identity = " A lease belongs to the connection, agent_name and working_directory it was asked for under, so sub-agents that share one connection must each pass their own agent_name (and their own working_directory) to get their own lease. Asking again under the same three returns the lease you already hold (grant already_held, same leaseId, expiry not renewed). If the pool is full the answer is decision wait: it names who holds it (agent, connection, directory, kind, granted, expires), your position in line and when to ask again, and asking again keeps your place. A lease that is never released lapses at its expiry."

  [<Literal>]
  let AgentName = SageFs.SharedParameters.AgentName.Lease

  [<Literal>]
  let WorkingDirectory = SageFs.SharedParameters.WorkingDirectory.Lease

  [<Literal>]
  let FullBuild = "Acquire a lease for a caller-owned full build. The lease kind is fixed by this tool; use it only when SageFs will not run the build itself." + Identity

  [<Literal>]
  let TestSuite = "Acquire a lease for a test-suite run you start yourself, such as `dotnet run --project <tests>` for an Expecto project (OutputType Exe) or `dotnet test`. SageFs has no tool that runs tests for you: it runs its own through the live-testing engine, and you read results with list_tests. Release the lease with release_work_lease when your run finishes." + Identity

  [<Literal>]
  let RunApp = "Acquire a lease for a caller-owned external run-app process. SageFs runs built-in applications through run_app instead." + Identity

/// `withSessionWd` for a tool that answers with a `HotReloadReply`: a call that
/// does not resolve to a routable session gets the same "Error: ..." text.
let withSessionReply (ctx: McpContext) (sessionId: string option) (workingDirectory: string option) (f: string -> Task<HotReloadReply>) : Task<HotReloadReply> =
  task {
    let! resolution = resolveSessionId ctx "mcp" sessionId workingDirectory
    match resolution with
    | Routable sid -> return! f sid
    | other -> return HotReloadReply.ofMessage HotReloadOutcome.SessionNotRoutable (sprintf "Error: %s" (formatSessionResolution other))
  }

/// One client for reset_hot_reload_state's calls to the worker (the list and
/// the reset). A reset runs one initializer, so it gets the same budget as a
/// hot-reload compile.
let private keptStateClient =
  new System.Net.Http.HttpClient(
    SageFs.WorkerAuth.newHandler (),
    Timeout = System.TimeSpan.FromMilliseconds(float SageFs.DevReload.DevReloadConfig.defaults.CompileBudgetMs))

/// Why a tool's manual was not given.
[<RequireQualifiedAccess>]
type ManualRefusal =
  /// No registered tool has this name. Carries the names there are, so a typo is answered with the real ones.
  | UnknownTool of requested: string * known: string list

/// The tool set the daemon registers, read the way `.WithTools<SageFsTools>()` reads it: every public
/// instance method carrying `[<McpServerTool>]`. This is the one source of truth for "which tools exist":
/// `discover_features` is built from it, and the guard tests compare every other list of tool names to it.
module RegisteredTools =
  let private flags =
    System.Reflection.BindingFlags.Public ||| System.Reflection.BindingFlags.Instance ||| System.Reflection.BindingFlags.DeclaredOnly

  let private isTool (m: System.Reflection.MethodInfo) =
    m.GetCustomAttributes(true) |> Array.exists (fun a -> a :? McpServerToolAttribute)

  let private descriptionOf (m: System.Reflection.MethodInfo) =
    match m.GetCustomAttributes(typeof<DescriptionAttribute>, false) |> Array.tryHead with
    | Some (:? DescriptionAttribute as d) -> d.Description
    | _ -> ""

  /// Each registered tool: its name, the first paragraph of its description, and the parameters a call must pass.
  let describe (toolsType: System.Type) : SageFs.Features.FeatureDiscovery.RegisteredTool list =
    toolsType.GetMethods flags
    |> Array.filter isTool
    |> Array.map (fun m ->
      let tool : SageFs.Features.FeatureDiscovery.RegisteredTool =
        { Name = m.Name
          Summary = SageFs.Features.FeatureDiscovery.FeatureDiscovery.summarize (descriptionOf m)
          RequiredParameters = m.GetParameters() |> Array.filter (fun p -> not p.IsOptional) |> Array.map (fun p -> p.Name) |> Array.toList }
      tool)
    |> Array.toList

  let private parameterDescriptionOf (p: System.Reflection.ParameterInfo) =
    match p.GetCustomAttributes(typeof<DescriptionAttribute>, false) |> Array.tryHead with
    | Some (:? DescriptionAttribute as d) -> d.Description
    | _ -> ""

  /// One tool's manual: its name, the full description its registration carries (the rules, the shape of the answer,
  /// what a wrong call costs) and every parameter with its description. `tools/list` carries one sentence per tool
  /// (`ToolSummaries`); this is where the rest is read, through `discover_features` with `tool`.
  let manual (toolsType: System.Type) (name: string) : Result<string, ManualRefusal> =
    let tools = toolsType.GetMethods flags |> Array.filter isTool
    match tools |> Array.tryFind (fun m -> m.Name = name) with
    | None -> Result.Error(ManualRefusal.UnknownTool(name, tools |> Array.map (fun m -> m.Name) |> Array.sort |> Array.toList))
    | Some m ->
      let parameterLine (p: System.Reflection.ParameterInfo) =
        let need = match p.IsOptional with | true -> "optional" | false -> "required"
        sprintf "- %s (%s): %s" p.Name need (parameterDescriptionOf p)
      let parameters = m.GetParameters() |> Array.map parameterLine |> Array.toList
      let body =
        match parameters with
        | [] -> [ "No parameters." ]
        | _ -> "Parameters:" :: parameters
      Result.Ok(System.String.Join("\n", [ m.Name; ""; descriptionOf m; "" ] @ body))

  /// The registered tools that declare a parameter with this wire name.
  let takingParameter (toolsType: System.Type) (parameterName: string) : Set<string> =
    toolsType.GetMethods flags
    |> Array.filter (fun m -> isTool m && (m.GetParameters() |> Array.exists (fun p -> p.Name = parameterName)))
    |> Array.map (fun m -> m.Name)
    |> Set.ofArray

/// `cancel_eval` for a session the caller named, which wins over working-directory routing.
let cancelEvalOnSession (ctx: McpContext) (sid: string) : Task<Result<string, SageFs.SageFsError>> =
  task {
    let! routeResult = routeToSession ctx sid (fun _ -> SageFs.WorkerProtocol.WorkerMessage.CancelEval)
    return
      match routeResult with
      | Ok (SageFs.WorkerProtocol.WorkerResponse.EvalCancelled true) ->
        notifyElm ctx (SageFs.TuiEvent.EvalCancelled sid)
        Ok "Evaluation cancelled."
      | Ok (SageFs.WorkerProtocol.WorkerResponse.EvalCancelled false) -> Ok "No evaluation in progress."
      | Ok other -> Ok (sprintf "Unexpected response: %A" other)
      | Error msg -> Error (SageFs.SageFsError.CancelFailed (SageFs.McpRouteError.routeErrorMessage msg))
  }

type SageFsTools(ctx: McpContext, logger: ILogger<SageFsTools>) =
    [<McpServerTool>]
    [<Description("""Send F# code to the FSI REPL session. Each ';;' marks a transaction boundary.

RULES:
- End every statement with ';;'
- Submit small, incremental blocks (one definition at a time)
- For '#r nuget:' directives, submit alone in their own call
- Errors are non-destructive: previous definitions survive a failed submission
- Use get_session_status to check session health if something seems wrong

TRANSACTION SEMANTICS:
- Each ';;' boundary is a separate transaction. Statements are evaluated sequentially.
- If a statement fails, that ENTIRE statement is discarded — nothing from it is kept in session state.
- Previously evaluated statements (from earlier calls or earlier ';;' boundaries that succeeded) remain valid.
- When a statement fails, subsequent statements in the SAME call are still attempted, but they may fail too if they depended on the failed one.
- NOTE: ';;' inside triple-quoted strings (\"\"\"...\"\"\") does NOT split — it is treated as string content.

ERROR HANDLING (CRITICAL):
- If you get an error, it is almost certainly YOUR code that has the bug. Read the diagnostics carefully and fix your code.
- 'Operation could not be completed due to earlier error' means a PREVIOUS statement had a compile error, so definitions from it were never created. Fix the original error and resubmit that code first.
- The session is NOT corrupted by errors. Do NOT call reset_fsi_session or hard_reset_fsi_session because of eval errors. Fix your code instead.
- Submit smaller pieces (one definition per call) to isolate which part has the error.
- NEVER use '#r' for assemblies loaded via '--proj'. Call get_session_status to see which assembly names are already loaded. Using '#r' on a loaded assembly creates a duplicate .NET load context causing TypeLoadException on ALL subsequent evals — this is not a session bug, it is your '#r' directive that must be removed.
- RUNTIME FileNotFoundException for Microsoft.AspNetCore.* or other shared-framework assemblies means FSI cannot execute them (installed ref packs are metadata-only; framework version mismatches surface as manifest errors). This is an environment limit, not a code bug — run that scenario externally instead (dotnet test / dotnet run) and bring results back into the REPL.

WRITING TO YOUR SOURCE FILE:
- An eval changes the session. It can also change a file. When you pass BOTH file_path and block_start_line and the eval succeeds, SageFs replaces one declaration in that file with the code you sent, so run_app and the next build see it.
- It writes only when all of these hold: the file is a source file of a project this session owns (a regular file, not a symlink); the code is exactly one declaration, a let value or a let function (mutable and entry point included); the declaration in the file that contains block_start_line has the same name as the one you sent; the code differs from what is already in the file; and the file did not change between the eval and the write.
- It does not write for a type, a nested module, an open, a bare expression, several declarations in one call, an eval that failed, or a call that left out file_path or block_start_line. An eval with no file_path is a plain eval and touches no file.
- The write replaces only that declaration. It goes through the same journal as nudge_value, so nudge_value with action=undo and the same file puts the old text back.
- A call that passed file_path ends its text with one line, either 'written back to <file>:<line>' or 'not persisted: <reason>', and the structured result carries the same line as writeBack. Read it, it says whether your file changed.

RETURN VALUE:
- On success: the printed output of the evaluated code (stdout, printfn output, or the auto-printed value).
- On failure: the F# compiler diagnostic message with file/line info pointing to the error.
- Use get_recent_fsi_events afterward to see the full event log if the return value is ambiguous.

WORKFLOW: Use this tool instead of dotnet build or dotnet run. SageFs IS your compiler and runtime.""")>]
    member this.send_fsharp_code(
        [<Description(AgentNameIdentifyParam)>]
        agentName: string,
        code: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description("Source file this code came from. With block_start_line it writes the redefined declaration back to it.")>]
        [<Optional; DefaultParameterValue("")>]
        file_path: string,
        [<Description("'file' or 'block'; detected from the code when omitted.")>]
        [<Optional; DefaultParameterValue("")>]
        eval_mode: string,
        [<Description("1-based start line of the block; picks the declaration a write replaces. 0 writes nothing.")>]
        [<Optional; DefaultParameterValue(0)>]
        block_start_line: int,
        [<Description("What this code is for, shown in the dashboard. Kept until you send a new one.")>]
        [<Optional; DefaultParameterValue("")>]
        intent: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string,
        [<Description("Seconds allowed (default 120, at most 600), then the eval is cancelled.")>]
        [<Optional; DefaultParameterValue(0)>]
        timeout_seconds: int
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        let limit = SageFs.EvalLimit.ofRequest SageFs.Timeouts.evalCall SageFs.Timeouts.evalCallCap timeout_seconds
        let fp = match System.String.IsNullOrWhiteSpace file_path with | true -> None | false -> Some file_path
        let em = match System.String.IsNullOrWhiteSpace eval_mode with | true -> None | false -> Some eval_mode
        let bsl = match block_start_line with | 0 -> None | n -> Some n
        let intentOpt = match System.String.IsNullOrWhiteSpace intent with | true -> None | false -> Some intent
        // The source itself never reaches the log: people paste connection strings and keys into a REPL.
        logger.LogDebug("MCP-TOOL: send_fsharp_code called by {AgentName}: {Code}", agentName, SageFs.Features.FrictionSanitize.codeSummary code)
        SageFs.Instrumentation.mcpToolInvocations.Add(1L)
        // Structured result (roast-7 §2/§16 item 2): the tool used to return
        // a flattened `sprintf "Result: %s"` / `"Error: %s"` string even
        // though `evalFSharpCodeWithOutcome` already computes typed
        // diagnostics (with spans) and a classified `SageFsError`. The text
        // block below is UNCHANGED from before this change — nothing that
        // reads plain text breaks — `structuredContent` is additive.
        task {
          // A file-opening line (`namespace X`, `module A.B`) is not an eval: FSI answers it with a
          // parser error that points at nothing, so say what works instead and don't send it.
          let declaration =
            match fp with
            | Some _ -> SageFs.TopLevelDeclaration.NoDeclaration
            | None -> SageFs.EvalPreflight.topLevelDeclaration code
          let! text, _outcome, diags, errOpt, freshness, writeBack =
            match declaration with
            | SageFs.TopLevelDeclaration.NoDeclaration ->
              evalFSharpCodeWithOutcome ctx agentName code OutputFormat.Text sid wd fp em bsl intentOpt limit
            | found ->
              let hint = SageFs.EvalPreflight.hint found
              let err = SageFs.SageFsError.EvalFailed hint
              // Nothing was evaluated, so nothing was written back — and the tool result still says
              // which of the two outcomes it is, per the write-back contract: written back, or not
              // persisted with the reason.
              let verdict = EvalWriteBack.WriteBack.NotPersisted "the code was not evaluated (a file-opening declaration was refused first), so nothing was written back"
              Task.FromResult (sprintf "Error: %s\n%s" hint (EvalWriteBack.WriteBack.describe verdict), InfraFailure err, [], Some err, SageFs.ReplFreshness.Unknown SageFs.FreshnessUnknown.NotRead, verdict)
          // Outbound size cap (roast-7 §13) applies to the text agents
          // actually read; the same bounded text feeds the JSON `result`
          // field so the two never disagree about what was returned.
          let boundedText = SageFs.McpAdapter.truncateForOutbound SageFs.McpAdapter.MaxOutboundResultBytes text
          let result = ModelContextProtocol.Protocol.CallToolResult()
          result.Content.Add(ModelContextProtocol.Protocol.TextContentBlock(Text = boundedText))
          let structuredJson =
            match errOpt with
            | Some err ->
              // Same shape every other tool already emits via
              // McpServer.structuredToolErrorResult: case/message/
              // suggestedAction, IsError=true — not a flattened string.
              result.IsError <- System.Nullable true
              SageFs.McpAdapter.formatEvalStructuredError err
            | None ->
              SageFs.McpAdapter.formatEvalStructuredSuccess boundedText diags
          // Said as a field too, so a client branches on it and does not parse the warning out of the text.
          let structuredJson = withReplFreshness freshness structuredJson |> withWriteBack writeBack
          try
            use doc = System.Text.Json.JsonDocument.Parse(structuredJson)
            result.StructuredContent <- System.Nullable(doc.RootElement.Clone())
          with ex ->
            // Never let a structured-content build problem take down a tool
            // call whose text block already carries the full story.
            logger.LogWarning(ex, "send_fsharp_code: could not attach structuredContent; text result still returned")
          return result
        }

    [<Description("""Evaluate one declaration in the live session and write it back to the source file it came from.

This is the way to change a declaration in source through SageFs. It runs your code in the loaded session first, and only a successful eval that matches the declaration at block_start_line is spliced back into the file. run_app and the next build see the change. The journal covers it, so nudge_value with action=undo and the same file puts the old text back.

Pass both file_path and block_start_line. They are required; a call without them is refused without evaluating anything. The code must be exactly one let value or let function with the same name as the declaration at that line. A type, a nested module, an open, a bare expression or several declarations is refused.

The result carries writeBack: either 'written back to <file>:<line>' or 'not persisted: <reason>'. Read it before assuming the file changed. If the eval succeeded but the write did not, the reason says which guard refused and what to change.""")>]
    [<McpServerTool>]
    member this.write_back(
        [<Description(AgentNameIdentifyParam)>]
        agentName: string,
        [<Description("The replacement declaration, as F# source. One let binding; no type, module, open or trailing expression.")>]
        code: string,
        [<Description("Source file this declaration was read from. Required; nothing is written without it.")>]
        file_path: string,
        [<Description("1-based line the declaration starts at in that file. Required; 0 is refused.")>]
        block_start_line: int,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string,
        [<Description("Seconds allowed (default 120, at most 600), then the eval is cancelled.")>]
        [<Optional; DefaultParameterValue(0)>]
        timeout_seconds: int
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
      let request =
        { SageFs.Features.Tweak.WriteBackRequest.Request.Code = code
          SageFs.Features.Tweak.WriteBackRequest.Request.FilePath = file_path
          SageFs.Features.Tweak.WriteBackRequest.Request.BlockStartLine = block_start_line }
      task {
        match SageFs.Features.Tweak.WriteBackRequest.plan request with
        | Error refusal ->
          // The pure core refused before IO. No eval, no session history, no
          // file touched: the edge only renders the typed reason.
          let result = ModelContextProtocol.Protocol.CallToolResult()
          result.Content.Add(ModelContextProtocol.Protocol.TextContentBlock(Text = SageFs.Features.Tweak.WriteBackRequest.Refusal.describe refusal))
          result.IsError <- System.Nullable true
          return result
        | Ok plan ->
          // One write-back implementation: the same eval, the same guards and
          // the same journal as send_fsharp_code with a file and a block. Only
          // the entry point is named for what the caller wants to do.
          return! this.send_fsharp_code(agentName, plan.Code, working_directory, plan.FilePath, "block", plan.BlockStartLine, "write_back", session_id, timeout_seconds)
      }

    [<Description("""Load and execute an F# script file (.fsx). The file is parsed into individual statements and each statement is sent to the FSI session separately, so partial progress is preserved if one statement fails.

RETIRED — this is not a registered MCP tool. There is no `load_fsharp_script`
in `tools/list`, and a call to it is refused. To run a script, read the file and
send its contents through send_fsharp_code, or send the file's statements
directly. This formatter is kept only as an internal compatibility path.

WHEN TO USE vs send_fsharp_code:
- send_fsharp_code handles both cases: a complete .fsx on disk, or small code snippets.
- Use send_fsharp_code when you are writing/iterating on small code snippets interactively.

BEHAVIOR:
- The file is split at ';;' boundaries and each block is evaluated in order.
- If block N fails, blocks N+1 and beyond are still attempted (unless they depend on failed definitions).
- '#r nuget:' directives in the file are handled as a special case and submitted alone before other blocks.
- '#load "other.fsx"' directives inside the script recursively load the referenced file through the same mechanism.
- Returns a summary of how many blocks succeeded and how many failed, with error details for failures.

PATH:
- filePath should be an absolute path. Relative paths are resolved against the session's working directory.
- The file must exist on disk at call time — it is read, not streamed.""")>]
    member _.load_fsharp_script(
        [<Description(AgentNameIdentifyParam)>]
        agentName: string,
        filePath: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: load_fsharp_script called: {FilePath}", filePath)
        task {
          let! result = loadFSharpScriptResult ctx agentName filePath sid wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "load_fsharp_script"
    
    [<McpServerTool>]
    [<Description("""Get recent FSI evaluation history for this session: the last N submitted code snippets with their outcomes. Returns the most recent N evals (default 10) with timestamps and durations.

WHEN TO USE:
- After an unexpected or ambiguous result to see what actually happened and in what order.
- To audit which code was recently evaluated in this session.
- As a lightweight alternative to get_session_status when you only want the recent activity log.

OUTPUT FORMAT: Each entry shows a timestamp, cell index, duration, whether it succeeded or errored, and a truncated preview of the code and result. Entries are ordered oldest-first (the newest is last). If nothing has been recorded yet, says so plainly instead of a made-up entry.""")>]
    member _.get_recent_fsi_events(
        [<Description("Number of recent events to return (default 10)")>]
        [<Optional; DefaultParameterValue(10)>]
        count: int,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> = 
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let eventCount = count
        logger.LogDebug("MCP-TOOL: get_recent_fsi_events called: count={Count}", eventCount)
        getRecentEvents ctx "mcp" eventCount wd |> withEcho ctx "get_recent_fsi_events"
    
    [<McpServerTool>]
    [<Description("Get daemon-wide status: versions, health, memory pressure, machine memory, daemon/worker RSS and CPU, session counts, health anomalies, and safe lease summaries. Use this before trusting a session or starting expensive work.")>]
    member _.get_daemon_status() : Task<string> =
        task {
          let! json = getDaemonStatus ctx
          let! withHygiene = SageFs.McpHygiene.withHygieneForDaemon ctx json
          // An installed `sagefs` skill that is stale or another skill sends an agent to the wrong instructions (#161).
          return SageFs.McpHygiene.withTextField "agentSkill" (SageFs.SkillFiles.attentionNow ()) withHygiene
        } |> withEcho ctx "get_daemon_status"

    [<McpServerTool>]
    [<Description("Get one session's status: explicit target, loaded projects, lifecycle, worker, workflow, evaluation state, health, and session-scoped facts. Use this to decide whether session-scoped work is safe; machine-wide facts are available from get_daemon_status.")>]
    member _.get_session_status(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string,
        [<Description("Seconds to wait (at most 60) for Ready; 0 answers at once.")>]
        [<Optional; DefaultParameterValue(0)>]
        wait_seconds: int
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        task {
          let! json = getSessionStatusAwaiting ctx "mcp" sid wd wait_seconds
          return! SageFs.McpHygiene.withHygieneForSession ctx session_id working_directory json
        } |> withEcho ctx "get_session_status"
    [<McpServerTool>]
    [<Description(LeaseHolderNote.FullBuild)>]
    member _.acquire_full_build_lease(
        [<Description(LeaseHolderNote.AgentName)>]
        [<Optional; DefaultParameterValue("")>]
        agent_name: string,
        [<Description(LeaseHolderNote.WorkingDirectory)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        Task.FromResult(acquireWorkLease agent_name working_directory SageFs.ExpensiveWorkLease.Kind.FullBuild) |> withEcho ctx "acquire_full_build_lease"

    [<McpServerTool>]
    [<Description(LeaseHolderNote.TestSuite)>]
    member _.acquire_test_suite_lease(
        [<Description(LeaseHolderNote.AgentName)>]
        [<Optional; DefaultParameterValue("")>]
        agent_name: string,
        [<Description(LeaseHolderNote.WorkingDirectory)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        Task.FromResult(acquireWorkLease agent_name working_directory SageFs.ExpensiveWorkLease.Kind.TestSuiteRun) |> withEcho ctx "acquire_test_suite_lease"

    [<McpServerTool>]
    [<Description(LeaseHolderNote.RunApp)>]
    member _.acquire_run_app_lease(
        [<Description(LeaseHolderNote.AgentName)>]
        [<Optional; DefaultParameterValue("")>]
        agent_name: string,
        [<Description(LeaseHolderNote.WorkingDirectory)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        Task.FromResult(acquireWorkLease agent_name working_directory SageFs.ExpensiveWorkLease.Kind.RunApp) |> withEcho ctx "acquire_run_app_lease"

    [<McpServerTool>]
    [<Description("Release a caller-owned lease returned by one of the acquisition tools. A lease held by another connection is never released. Sub-agents that share your connection can release it by its id, so keep the id to yourself.")>]
    member _.release_work_lease(
        [<Description("Opaque lease id returned by a granted acquisition tool")>] lease_id: string
    ) : Task<string> =
        task {
          let result = releaseWorkLease lease_id
          return
            match result with
            | Ok text -> text, None
            | Error err -> SageFs.SageFsError.describeForAgent err, Some err
        }
        |> withEchoOutcome ctx "release_work_lease"

    [<Description("""Get detailed startup information: loaded projects, enabled features, and command-line arguments. Use to understand what capabilities are available in the current session.

This compatibility formatter is no longer a registered MCP tool. Use get_daemon_status for daemon-wide facts and get_session_status for live session facts.""")>]
    member _.get_startup_info(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        logger.LogDebug("MCP-TOOL: get_startup_info compatibility formatter called")
        getStartupInfo ctx "mcp" wd |> withEcho ctx "get_startup_info"

    [<McpServerTool>]
    [<Description("""Discover F# projects (.fsproj) and solutions (.sln/.slnx) in the current working directory. Useful for determining what projects can be loaded into a new SageFs session.

WHEN TO USE:
- When you want to know which projects exist in this repo before creating a session for one of them.
- To find a test project to pass to create_project_session so you can run tests in an isolated session.
- To find a solution to pass to create_solution_session, or to choose create_bare_session when no project or solution belongs in the REPL.
- As a discovery step when the user opens a new workspace and you need to understand the project structure.

NOTE: This does NOT load anything — it only lists what is available on disk. Pass one explicit .fsproj to create_project_session, one .sln/.slnx to create_solution_session, or use create_bare_session explicitly.""")>]
    member _.get_available_projects(
        [<Description(SageFs.SharedParameters.WorkingDirectory.Scan)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        logger.LogDebug("MCP-TOOL: get_available_projects called")
        getAvailableProjects ctx "mcp" wd |> withEcho ctx "get_available_projects"

    [<McpServerTool>]
    [<Description("""Soft-reset the FSI session. All user-defined types, values, and bindings are cleared. The session is re-warmed by re-executing the project's startup #load scripts to restore base namespaces.

WHAT GETS CLEARED:
- Every `let`, `type`, `module`, `open`, and `do` binding you submitted via send_fsharp_code.
- Any NuGet packages loaded via '#r nuget:' in your interactive code.

WHAT SURVIVES:
- The loaded project assemblies (DLLs are still referenced — no DLL unlock/reload).
- The session's working directory and project association.

AFTER RESET:
- The session re-runs project warm-up scripts automatically (~1-3s for most projects).
- Re-check get_session_status until it reports State='Ready' before sending new code. A temporary warming-up message before that is normal.

WHEN TO USE (rare):
- The session warm-up itself failed and you see cascade errors on EVERY submission, even trivial ones like '1+1;;'.
- You intentionally want to clear all your interactive definitions and start fresh.

WHEN NOT TO USE (common mistake):
- You got an eval error — that means YOUR code has a bug. Fix your code and resubmit instead.
- 'Operation could not be completed due to earlier error' — this is NOT session corruption. A previous submission failed. Fix and resubmit that code.
- You're not sure what went wrong — read the error diagnostics first, they tell you exactly what's wrong.

This is a SOFT reset — DLL locks are retained. Use hard_reset_fsi_session only if modules failed to load during warm-up.""")>]
    member _.reset_fsi_session(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: reset_fsi_session called")
        task {
          let! result = resetSessionResult ctx "mcp" sid wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "reset_fsi_session"

    [<McpServerTool>]
    [<Description("""Hard reset: dispose the FSI session, release DLL locks via shadow-copy refresh,
optionally rebuild the project, and create a fresh session. ALL definitions are lost.

⚠️ THIS IS ALMOST NEVER WHAT YOU WANT. Before calling this, ask yourself:
- "Did I get an eval error?" → That's YOUR code's bug. Fix your code. Do NOT hard reset.
- "Did I get 'earlier error'?" → A previous submission failed. Fix and resubmit it. Do NOT hard reset.
- "I want to pick up code changes in .fs files" → Use rebuild=true ONLY if you need the project rebuilt (e.g., new file added to .fsproj, package reference changed).
- "The warm-up itself failed with module load errors on session start?" → Then yes, hard reset may help.

VALID REASONS (rare):
- New files added to .fsproj or package references changed (rebuild=true needed)
- Module opens failed during warm-up (errors on EVERY eval); soft reset didn't fix a genuine session-level problem
- The worker or FSI host died (HostCrashed, WorkerCommunicationFailed, PipeClosed, FsiHostCrashed): definitions are gone; fix crashing code, then reset. A rebuild in flight: wait for get_session_status.lastRestart; a second reset is refused.

INVALID REASONS (common mistakes):
- Your code had a syntax error or type error → fix your code
- You got 'Operation could not be completed due to earlier error' → fix the earlier code
- You're 'not sure' what's wrong → read the diagnostics, they tell you
- You want to 'start fresh' → soft reset is sufficient if truly needed

Set rebuild=true to run 'dotnet build' before reloading.

IMPORTANT:
- rebuild=true returns immediately after scheduling the rebuild/restart.
- During that restart window, get_session_status may temporarily report that the session is still warming up instead of returning a full status snapshot.

WORKFLOW: For test-only changes, use this with rebuild=true instead of the full pack/reinstall cycle.
The full pack/reinstall cycle is only needed when SageFs's own source code changes (SageFs\ or SageFs.Server\).

SELF-HOSTING SageFs.Core (developing SageFs.Core inside a SageFs.Core session):
This is the ONE blessed reload path — hard_reset_fsi_session with rebuild=true rebuilds
the project, respawns the worker process, and re-adopts your freshly-built SageFs.Core
into it, so the session runs the code you just edited instead of the copy loaded at
worker spawn. There is no separate "self-host reload" tool — this IS it. After calling
it, poll get_session_status until State='Ready'; once ready, the status text confirms which
SageFs.Core version is now loaded so you can see the rebuild actually took effect.
In-process hot reload cannot do this for SageFs.Core itself (the running worker's
SageFs.Core is a Trusted-Platform-Assembly resolved by the native binder before any
in-process trick gets a say) — rebuild+respawn is the real, honest mechanism.""")>]
    member _.hard_reset_fsi_session(
        [<Description("true runs 'dotnet build' first.")>]
        [<Optional; DefaultParameterValue(false)>]
        rebuild: bool,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        let doRebuild = rebuild
        logger.LogDebug("MCP-TOOL: hard_reset_fsi_session called, rebuild={Rebuild}", doRebuild)
        let execute =
          task {
            let! result = hardResetSessionResult ctx "mcp" doRebuild sid wd
            return
              match result with
              | Ok text -> text, None
              | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
          }
        match doRebuild with
        | true -> execute |> withEchoOutcomeNoAwaitRecord ctx "hard_reset_fsi_session"
        | false -> execute |> withEchoOutcome ctx "hard_reset_fsi_session"

    [<McpServerTool>]
    [<Description("""Check F# code for errors without executing it. Returns diagnostics (errors, warnings) from the F# compiler.

IMPORTANT SCOPE RULES — read before using:
- Code is checked as a SNIPPET in the current FSI session context, NOT as a full project file.
- Definitions you have previously sent via send_fsharp_code ARE in scope.
- Project namespaces are NOT automatically opened. If your code uses types from a loaded module (e.g. MyModule.MyType), include the required `open` statement at the top of the snippet, OR send `open MyModule;;` via send_fsharp_code first.
- Errors about "type X is not defined" usually mean you are missing an `open` statement — they do NOT indicate a real bug in the code.

WHEN TO USE:
- Validating pure F# logic, expressions, or helper functions that are self-contained or only depend on already-opened namespaces.
- Catching syntax errors or type mismatches before executing.

WHEN NOT TO USE:
- Checking a whole file that imports project-specific types without explicit `open` directives in the snippet — you will get false "not defined" errors.
- Full project type-checking: use hard_reset_fsi_session with rebuild=true for that.""")>]
    member _.check_fsharp_code(
        code: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: check_fsharp_code called")
        task {
          let! text = checkFSharpCode ctx "mcp" code sid wd
          // checkFSharpCode's own routing failure is plain "Error: <text>"
          // with no structured case behind it — resolve the session again
          // (read-only registry lookups; no side effect on the eval path)
          // to classify a genuine session-routing blocker (warming up,
          // multiple sessions, missing) from the SAME typed resolution
          // resolveSessionId already computes, instead of leaving it
          // unclassified or re-parsing the "Error: ..." text.
          let! resolution = resolveSessionId ctx "mcp" sid wd
          let! blocker = sessionRoutingError ctx sid wd resolution
          return text, blocker
        }
        |> withEchoOutcome ctx "check_fsharp_code"

    [<McpServerTool>]
    [<Description("""Cancel a running evaluation. Use when an eval is stuck or taking too long. Returns whether a cancellation was performed.

WHEN TO USE:
- A send_fsharp_code call has not returned for an unexpectedly long time (e.g., infinite loop, blocking I/O).
- You submitted code by mistake and want to stop it before it completes.
- The session status shows 'Evaluating' and you need it back in 'Ready' state.

BEHAVIOR:
- A wait (sleep, lock, event) stops within a second and the session returns to 'Ready'. The cancelled code's definitions are NOT added.
- A tight loop and most native calls do not stop. The FSI host is then killed 10 seconds after the cancel, and the session says its state and definitions are gone (call hard_reset_fsi_session).
- Returns 'true' if a running eval was found and cancelled, 'false' if nothing was running.""")>]
    member _.cancel_eval(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        logger.LogDebug("MCP-TOOL: cancel_eval called")
        task {
          let! result =
            match System.String.IsNullOrWhiteSpace session_id with
            | true -> cancelEvalResult ctx "mcp" wd
            | false -> cancelEvalOnSession ctx session_id
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "cancel_eval"

    [<McpServerTool>]
    [<Description("""Report whether this session has hot reload, and how to get it if not. Changes nothing.

Hot reload means a saved .fs file re-points the changed methods in the running
app and keeps its state; connected browsers refresh too. It belongs to the
Hot Reload workflow, which is fixed when the session's FSI process starts.
`switch_workflow` spells that workflow `hotreload`, and also `live`, `weblive`
and `web`. `livetesting` is a different workflow (tests re-run as you type).

WORKFLOW:
1. Call this tool. It returns a JSON with `patched`, `workerPort`, `health`,
   `disabledByEnvVar`, and `nextSteps`.
2. In a Hot Reload session the outcome is AlreadyActive. Start your app
   (run_app, or evaluate webapp.Run()) and save a watched .fs file.
3. In an Interactive or Live Testing session the outcome is RequiresLiveMode
   and nothing is patched. `nextSteps` says how to switch. The switch
   (`switch_workflow target=hotreload`) restarts the session's worker, so
   REPL definitions and cell state are lost.

Safe to call repeatedly: it only reads the session's workflow.

If the env var SAGEFS_DEVRELOAD=0 is set, the tool returns `disabledByEnvVar:
true`. The env var is the process-wide kill switch for hot reload.""")>]
    member _.enable_hot_reload(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        let resultJson (outcome: HotReloadOutcome) (patched: bool) (workerPort: int) (health: string) (disabledByEnvVar: bool) (nextSteps: string[]) =
            let result = JsonObject()
            result.["patched"] <- JsonValue.Create(patched)
            result.["workerPort"] <- JsonValue.Create(workerPort)
            result.["health"] <- JsonValue.Create(health)
            result.["disabledByEnvVar"] <- JsonValue.Create(disabledByEnvVar)
            result.["nextSteps"] <- JsonValue.Create(nextSteps)
            HotReloadReply.ofJson outcome result
        let disabledByEnvVar =
            match SageFs.DevReloadMode.fromEnvironment () with
            | SageFs.DevReloadMode.Disabled -> true
            | SageFs.DevReloadMode.Enabled -> false
        let healthToString (h: SageFs.DevReload.DevReloadHealth) =
            match h with
            | SageFs.DevReload.PatchPending -> "PatchPending"
            | SageFs.DevReload.PatchFailed r -> sprintf "PatchFailed: %s" r
            | SageFs.DevReload.Injected -> "Injected"
            | SageFs.DevReload.Active _ -> "Active"
            | SageFs.DevReload.Degraded r -> sprintf "Degraded: %s" r
            | SageFs.DevReload.Disabled -> "Disabled"
        // Hot reload cannot be retrofitted onto a running Interactive session.
        // The Hot Reload workflow installs the DevReload Harmony patches when the FSI host starts AND
        // starts FSI with `--multiemit-` (see SessionWorkflow.fsiArgs) — that
        // flag is what lets Harmony detour re-eval'd methods, and it can only be
        // set when the session (its FSI process) is created. So the honest answer
        // depends on the session's actual workflow: a Hot Reload session already has
        // hot reload; an Interactive session must switch to Hot Reload (which recreates
        // the FSI process) to get it. The old reflection-into-the-daemon approach
        // could never work — DevReloadInjector lives in the session's FSI host
        // process, not the daemon — and reported a misleading "architecture is broken" error.
        logger.LogDebug("MCP-TOOL: enable_hot_reload called")
        withSessionReply ctx sid wd (fun sidStr -> task {
            let sid = match SageFs.WorkerProtocol.SessionId.validate sidStr with
                       | Ok s -> s
                       | Error _ -> SageFs.WorkerProtocol.SessionId.newId ()
            let! infoOpt = ctx.SessionOps.GetSessionInfo sid
            let workerPort = infoOpt |> Option.bind (fun i -> SageFs.WorkerProtocol.SessionLifecycleStatus.workerPort i.Status) |> Option.defaultValue 0
            let workflow = infoOpt |> Option.map (fun i -> i.Workflow) |> Option.defaultValue SageFs.WorkflowTypes.SessionWorkflow.Interactive
            if disabledByEnvVar then
                SageFs.DevReload.DevReloadHealthTracker.transition SageFs.DevReload.Disabled
                return resultJson HotReloadOutcome.DisabledByEnvVar false workerPort "Disabled (SAGEFS_DEVRELOAD env var)" true
                    [| "unset SAGEFS_DEVRELOAD or set it to '1', then start the session in the Hot Reload workflow" |]
            else
                match workflow with
                | SageFs.WorkflowTypes.SessionWorkflow.HotReload _ ->
                    return resultJson HotReloadOutcome.AlreadyActive true workerPort "Active (the session runs the Hot Reload workflow)" false
                        [| "Hot reload is already on: this session was created in the Hot Reload workflow."
                           "Start your web app (run_app, or eval webapp.Run()); connected browsers auto-refresh on save."
                           "Edit any watched .fs file to see the reload fire." |]
                | SageFs.WorkflowTypes.SessionWorkflow.Interactive
                | SageFs.WorkflowTypes.SessionWorkflow.LiveTesting ->
                    let modeLabel = SageFs.WorkflowTypes.SessionWorkflow.label workflow
                    return resultJson HotReloadOutcome.RequiresLiveMode false workerPort (sprintf "Not available: this session is in %s mode" modeLabel) false
                        [| "Hot reload needs the Hot Reload workflow, which is set when the session's FSI process starts and cannot be turned on afterward."
                           "Switch this session to the Hot Reload workflow, which recreates the session, so REPL definitions and cell state are lost. Pick Hot Reload in the dashboard's workflow selector, run SageFs: Switch Workflow in VS Code or :SageFsWorkflow in Neovim, or call switch_workflow with target=hotreload."
                           "Or start a fresh Hot Reload session: create_project_session or create_solution_session with workflow=hotreload." |]
        })
        |> withEchoReply ctx "enable_hot_reload"

    [<McpServerTool>]
    [<Description("""Say how to turn hot reload off for this session. Changes nothing.

There is no per-session runtime off-switch. The tool answers from the session's
workflow, and returns a JSON with `disabled`, `health` and `nextSteps`.

WORKFLOW:
1. Call this tool.
2. In an Interactive or Live Testing session hot reload was never on, and the
   answer says so.
3. In a Hot Reload session `disabled` is false and `nextSteps` gives the two
   ways off: `switch_workflow target=interactive`, which restarts the session's
   worker and loses REPL definitions, or starting the daemon with
   SAGEFS_DEVRELOAD=0 to turn hot reload off for every session.""")>]
    member _.disable_hot_reload(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: disable_hot_reload called")
        // The per-session runtime toggle (DevReloadInjector.disableForSession)
        // lives in the session's FSI host process, which the daemon can't reach directly —
        // the old reflection-into-the-daemon call silently found nothing and
        // reported disabled=true anyway. Answer honestly by the session's real
        // workflow instead of claiming a no-op succeeded.
        let resultJson (outcome: HotReloadOutcome) (disabled: bool) (health: string) (nextSteps: string[]) =
            let result = JsonObject()
            result.["disabled"] <- JsonValue.Create(disabled)
            result.["health"] <- JsonValue.Create(health)
            result.["nextSteps"] <- JsonValue.Create(nextSteps)
            HotReloadReply.ofJson outcome result
        withSessionReply ctx sid wd (fun sidStr -> task {
            let sid = match SageFs.WorkerProtocol.SessionId.validate sidStr with
                       | Ok s -> s
                       | Error _ -> SageFs.WorkerProtocol.SessionId.newId ()
            let! infoOpt = ctx.SessionOps.GetSessionInfo sid
            let workflow = infoOpt |> Option.map (fun i -> i.Workflow) |> Option.defaultValue SageFs.WorkflowTypes.SessionWorkflow.Interactive
            match workflow with
            | SageFs.WorkflowTypes.SessionWorkflow.Interactive
            | SageFs.WorkflowTypes.SessionWorkflow.LiveTesting ->
                let modeLabel = SageFs.WorkflowTypes.SessionWorkflow.label workflow
                return resultJson HotReloadOutcome.NeverActive true (sprintf "Not active: this session is in %s mode, so hot reload was never on" modeLabel) [||]
            | SageFs.WorkflowTypes.SessionWorkflow.HotReload _ ->
                return resultJson HotReloadOutcome.RuntimeDisableUnavailable false "Active: this session runs the Hot Reload workflow, and there is no per-session runtime off-switch"
                    [| "To turn hot reload off, switch this session to Interactive mode, which recreates the session, so REPL state is lost. Pick REPL in the dashboard's workflow selector, run SageFs: Switch Workflow in VS Code or :SageFsWorkflow in Neovim, or call switch_workflow with target=interactive."
                       "To disable hot reload daemon-wide, start the daemon with SAGEFS_DEVRELOAD=0." |]
        })
        |> withEchoReply ctx "disable_hot_reload"

    [<McpServerTool>]
    [<Description("""List or reset live state that hot reload KEPT.

When you edit the initializer of a module-level `let mutable` while the app is
running (say `let mutable count = 0` to `= 10`), hot reload keeps the app's live
value instead of throwing it away, and the save says so: "kept 'App.count' = 37,
new initializer 10". The new initializer waits here until you reset it.

WORKFLOW:
1. Call with no `binding` to list what's kept: each entry has the binding, the
   value the app kept and the initializer that's waiting.
2. Call with `binding` (the qualified name from that list, e.g. App.State.count)
   to run ONLY that initializer and write its value into the running app. Nothing
   else in the file runs and nothing else is touched.

A changed TYPE is never kept (that's a restart), so everything listed here is safe
to reset. The dashboard's Hot Reload panel shows the same list with a Reset button.""")>]
    member _.reset_hot_reload_state(
        [<Description("Qualified binding to reset, e.g. App.State.count. Leave empty to list what's kept.")>]
        [<Optional; DefaultParameterValue("")>]
        binding: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: reset_hot_reload_state called: binding={Binding}", binding)
        withSessionReply ctx sid wd (fun sidStr -> task {
            match SageFs.WorkerProtocol.SessionId.validate sidStr with
            | Error _ -> return HotReloadReply.ofMessage HotReloadOutcome.UnknownSessionId (sprintf "Error: '%s' isn't a session id I know." sidStr)
            | Ok sid ->
            let! infoOpt = ctx.SessionOps.GetSessionInfo sid
            match infoOpt |> Option.bind (fun i -> SageFs.WorkerProtocol.SessionLifecycleStatus.workerPort i.Status) with
            | None -> return HotReloadReply.ofMessage HotReloadOutcome.NoRunningWorker "Error: the session has no running worker, so there's no live state to list or reset. Check get_session_status."
            | Some port ->
            let workerUrl = sprintf "http://127.0.0.1:%d" port
            match System.String.IsNullOrWhiteSpace binding with
            | true ->
                let! json = keptStateClient.GetStringAsync(workerUrl + "/hotreload")
                use doc = System.Text.Json.JsonDocument.Parse json
                let kept =
                    match doc.RootElement.TryGetProperty "kept" with
                    | true, arr when arr.ValueKind = System.Text.Json.JsonValueKind.Array ->
                        [ for k in arr.EnumerateArray() ->
                            sprintf "kept %s = %s, new initializer %s"
                              (k.GetProperty("binding").GetString())
                              (k.GetProperty("keptValue").GetString())
                              (k.GetProperty("newInitializer").GetString()) ]
                    | _ -> []
                match kept with
                | [] -> return HotReloadReply.ofMessage HotReloadOutcome.NothingKept "Nothing is kept. No save has held on to live state waiting for a reset."
                | lines ->
                    return
                        HotReloadReply.ofMessage HotReloadOutcome.Listed
                            ("Kept live state (each initializer runs when you reset it; pass its binding to this tool):\n"
                             + (lines |> List.map (sprintf "- %s") |> String.concat "\n"))
            | false ->
                use content = new System.Net.Http.StringContent(SageFs.Json.serialize SageFs.Json.standard {| binding = binding |}, System.Text.Encoding.UTF8, "application/json")
                let! resp = keptStateClient.PostAsync(workerUrl + "/hotreload/reset-state", content)
                let! body = resp.Content.ReadAsStringAsync()
                use doc = System.Text.Json.JsonDocument.Parse body
                let message = doc.RootElement.GetProperty("message").GetString()
                match resp.IsSuccessStatusCode with
                | true -> return HotReloadReply.ofMessage HotReloadOutcome.StateReset message
                | false -> return HotReloadReply.ofMessage HotReloadOutcome.ResetRejected ("Error: " + message)
        })
        |> withEchoReply ctx "reset_hot_reload_state"

    [<McpServerTool>]
    [<Description("""List or switch how hot reload watches module values read through REFLECTION.

A redefined `let` value is patched only when nothing in the running app kept a
copy of the old one (rule 2). A value read through reflection (`PropertyInfo.GetValue`,
`MethodBase.Invoke`, `FieldInfo.GetValue`, a delegate made from its getter) has
no read in anyone's IL, so SageFs watches the reflection entry points. How it
watches is the mode:

- probe-callers (default): exact about who read it, nearly free after each
  caller's first read (about 40 ns a read).
- mark-on-reflect: fastest, but any reflective read means an edit to that value
  restarts the app.
- exact-every-read: exact, but every read of every tracked value walks the
  stack (8 to 16 us a read, plain reads included).

When reflective reads of one value get hot (a loop), SageFs asks once which mode
you want. This tool shows those questions.

WORKFLOW:
1. Call with no `mode` to see the current mode, whether the watch is on, and
   every question the app has asked, with the choices.
2. Call with `mode` (exact-every-read, mark-on-reflect or probe-callers) to
   switch the running app. No restart. It answers any open question.

The mode new sessions start in is the `hotreload.reflectionReadMode` setting.""")>]
    member _.set_reflection_read_mode(
        [<Description("exact-every-read, mark-on-reflect or probe-callers. Leave empty to see the current mode and any questions.")>]
        [<Optional; DefaultParameterValue("")>]
        mode: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let target = RouteTarget.ofArgument working_directory
        logger.LogDebug("MCP-TOOL: set_reflection_read_mode called: mode={Mode}", mode)
        withSessionWd ctx "mcp" target (fun sidStr -> task {
            match SageFs.WorkerProtocol.SessionId.validate sidStr with
            | Error _ -> return sprintf "Error: '%s' isn't a session id I know." sidStr
            | Ok sid ->
            let! infoOpt = ctx.SessionOps.GetSessionInfo sid
            match infoOpt |> Option.bind (fun i -> SageFs.WorkerProtocol.SessionLifecycleStatus.workerPort i.Status) with
            | None -> return "Error: the session has no running worker, so there's no app to ask. Check get_session_status."
            | Some port ->
            let workerUrl = sprintf "http://127.0.0.1:%d" port
            let describe (report: SageFs.Middleware.ValueReads.ReflectionReadsReport) = SageFs.Features.KeptState.ReflectionReadsText.describe report
            match System.String.IsNullOrWhiteSpace mode with
            | true ->
                let! json = keptStateClient.GetStringAsync(workerUrl + "/hotreload")
                use doc = System.Text.Json.JsonDocument.Parse json
                match doc.RootElement.TryGetProperty "reflectionReads" with
                | true, el ->
                    match SageFs.Features.KeptState.ReflectionReadsJson.parse el with
                    | Ok report -> return describe report
                    | Error why ->
                        match el.TryGetProperty "unavailable" with
                        | true, reason -> return sprintf "Error: %s" (reason.GetString())
                        | false, _ -> return sprintf "Error: %s" (SageFs.Features.KeptState.ReflectionReadsError.describe why)
                | false, _ ->
                    return
                      sprintf "Error: this worker doesn't report reflection reads. It's older than the build that watches them.%sRun hard_reset_fsi_session with rebuild=true, so the worker runs the current build"
                        EchoFailureText.nextMarker
            | false ->
                use content = new System.Net.Http.StringContent(SageFs.Json.serialize SageFs.Json.standard {| mode = mode |}, System.Text.Encoding.UTF8, "application/json")
                let! resp = keptStateClient.PostAsync(workerUrl + "/hotreload/reflection-mode", content)
                let! body = resp.Content.ReadAsStringAsync()
                use doc = System.Text.Json.JsonDocument.Parse body
                match resp.IsSuccessStatusCode with
                | true ->
                    match SageFs.Features.KeptState.ReflectionReadsJson.parse doc.RootElement with
                    | Ok report -> return sprintf "Switched. %s" (describe report)
                    | Error why -> return sprintf "Switched, but %s" (SageFs.Features.KeptState.ReflectionReadsError.describe why)
                | false ->
                    // A worker's error body may carry no `message`; the status code still says what happened.
                    let message =
                      match doc.RootElement.ValueKind with
                      | System.Text.Json.JsonValueKind.Object ->
                        match doc.RootElement.TryGetProperty "message" with
                        | true, m -> Some (m.GetString())
                        | false, _ -> None
                      | _ -> None
                    match message with
                    | Some m -> return "Error: " + m
                    | None -> return sprintf "Error: the worker refused the mode change (HTTP %d) and said why in no message." (int resp.StatusCode)
        })
        |> withEcho ctx "set_reflection_read_mode"

    [<McpServerTool>]
    [<Description("""Nudge one value in a source file the session owns, and write it back to that file as just that expression. The running app picks the change up through hot reload.

WORKFLOW:
1. action=inspect with `file` lists the values you can nudge in it: each one's address, its current text, its hash, where it sits (line, column, endLine, endColumn: lines from 1, columns from 0) and, for a literal, its kind and its value typed by that kind. Add `address` to look at one.
2. action=set with `file`, `address`, `seen` (the hash inspect gave for that address) and exactly one of `literal` or `expression`.
   - `literal` is read as the kind the existing literal is: 13.2 for a float, true for a bool, Hard for a union case. Its style survives (1.0 stays 1.0, 0x1F stays hex, 12.5<m/s> keeps its unit).
   - `expression` is any F# expression, like `gravity * 2.0`. It is parsed, not type-checked: a type error shows in the reload verdict, and undo puts the old text back.
   Only that expression's range is rewritten. Every other byte of the file is untouched.
3. action=undo or action=redo with `file` steps back or forward through what this tool wrote to that file. Undo is refused, with all three texts, when the expression has changed since the write.

ADDRESS: `Module.Path.binding/step/step`. A step is {Field}, Tuple.N, List.N, Arg.N, If.Cond, If.Then, If.Else, BinOp.Left or BinOp.Right: Game.Tuning.tuning/{JumpVelocity}/BinOp.Right.

SAFETY:
- Only a source file of one of the session's projects is touched. Any other file, and a symbolic link, is refused as NotOwned. A project file that hot reload is not watching is still written, and the reply carries the FileNotWatched note: the running app has not seen the change until hot reload is on.
- A stale address is refused with the reason, never guessed. If the expression changed since you inspected it you get both texts. If it moved, you get its new address to confirm.
- The file is replaced by a rename, so a failed or interrupted write leaves it byte-identical. Every write is journaled before it happens and can be undone.
- A member token needs the Implementer role, as for any tool that changes things.""")>]
    member _.nudge_value(
        [<Description("inspect, set, undo or redo.")>]
        action: string,
        [<Description("The source file, absolute or relative to the session's working directory. It must be a source file of one of the session's projects.")>]
        [<Optional; DefaultParameterValue("")>]
        file: string,
        [<Description("Address of the value, as inspect reports it. Required for set. Optional for inspect (leave empty to list the whole file).")>]
        [<Optional; DefaultParameterValue("")>]
        address: string,
        [<Description("For set: the hash inspect gave for the address. The write is refused if the expression no longer hashes to it.")>]
        [<Optional; DefaultParameterValue("")>]
        seen: string,
        [<Description("For set: the new value of a literal, read as the literal's own kind (13.2, true, Hard). Give this or `expression`, not both.")>]
        [<Optional; DefaultParameterValue("")>]
        literal: string,
        [<Description("For set: a new F# expression for the whole value, like gravity * 2.0. Give this or `literal`, not both.")>]
        [<Optional; DefaultParameterValue("")>]
        expression: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: nudge_value called: action={Action}, file={File}", action, file)
        let raw : SageFs.Features.Tweak.Nudge.RawNudge =
          { Action = action; File = file; Address = address; Seen = seen; Literal = literal; Expression = expression }
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        SageFs.McpNudge.nudgeValue ctx sid working_directory raw |> withEcho ctx "nudge_value"

    // ── Session Management Tools ──────────────

    [<McpServerTool>]
    [<Description("Create a new isolated FSI session for one explicit .fsproj project. The project path is a primitive string; empty arrays and auto-discovery are not accepted. Use get_available_projects first, then get_session_status until the session is Ready or Faulted.")>]
    member _.create_project_session(
        [<Description("Path to one .fsproj.")>] project: string,
        [<Description(SageFs.SharedParameters.WorkingDirectory.Create)>] working_directory: string,
        [<Description("'interactive' (default), 'livetesting' or 'hotreload'.")>]
        [<Optional; DefaultParameterValue("")>]
        workflow: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: create_project_session called: project={Project}, dir={Dir}, workflow={Workflow}", project, working_directory, workflow)
        task {
          let! echo = createSession ctx "mcp" [ SageFs.SessionProjectTarget.Project project ] working_directory workflow
          let withLine = echo |> EchoResult.mapAnswered (SageFs.McpHygiene.withHygieneLine ctx (SageFs.DirPath working_directory))
          SageFs.McpHygiene.refreshSoon ctx working_directory
          return withLine
        } |> withEchoResult ctx "create_project_session"

    [<McpServerTool>]
    [<Description("Create a new isolated FSI session for one explicit .sln or .slnx solution. The solution path is a primitive string; empty arrays and auto-discovery are not accepted. Use get_available_projects first, then get_session_status until the session is Ready or Faulted.")>]
    member _.create_solution_session(
        [<Description("Absolute or working-directory-relative path to one .sln or .slnx solution")>] solution: string,
        [<Description(SageFs.SharedParameters.WorkingDirectory.Create)>] working_directory: string,
        [<Description("'interactive' (default), 'livetesting' or 'hotreload'.")>]
        [<Optional; DefaultParameterValue("")>]
        workflow: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: create_solution_session called: solution={Solution}, dir={Dir}, workflow={Workflow}", solution, working_directory, workflow)
        task {
          let! echo = createSession ctx "mcp" [ SageFs.SessionProjectTarget.Solution solution ] working_directory workflow
          let withLine = echo |> EchoResult.mapAnswered (SageFs.McpHygiene.withHygieneLine ctx (SageFs.DirPath working_directory))
          SageFs.McpHygiene.refreshSoon ctx working_directory
          return withLine
        } |> withEchoResult ctx "create_solution_session"

    [<McpServerTool>]
    [<Description("Create a new isolated FSI session with no project or solution loaded. Bare is explicit and never triggers project discovery. Use get_session_status until the session is Ready or Faulted.")>]
    member _.create_bare_session(
        [<Description(SageFs.SharedParameters.WorkingDirectory.Create)>] working_directory: string,
        [<Description("'interactive' (default), 'livetesting' or 'hotreload'.")>]
        [<Optional; DefaultParameterValue("")>]
        workflow: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: create_bare_session called: dir={Dir}, workflow={Workflow}", working_directory, workflow)
        task {
          let! echo = createSession ctx "mcp" [ SageFs.SessionProjectTarget.Bare ] working_directory workflow
          let withLine = echo |> EchoResult.mapAnswered (SageFs.McpHygiene.withHygieneLine ctx (SageFs.DirPath working_directory))
          SageFs.McpHygiene.refreshSoon ctx working_directory
          return withLine
        } |> withEchoResult ctx "create_bare_session"

    [<McpServerTool>]
    [<Description("""List all active FSI sessions with their metadata: session ID, project names, current status, working directory, and last activity timestamp.

WHEN TO USE:
- To find session IDs for use with switch_session, stop_session, or get_session_status.
- To check whether multiple sessions are running (each session is an isolated worker process).
- To see which session is currently active (tool calls without an explicit session route to the active one).
- After SageFs restarts or after an explicit session-creation tool to confirm the session is registered.""")>]
    member _.list_sessions() : Task<string> =
        logger.LogDebug("MCP-TOOL: list_sessions called")
        listSessions ctx |> withEcho ctx "list_sessions"

    [<McpServerTool>]
    [<Description("""Stop an active FSI session by its ID. The worker process is gracefully shut down and its resources are released. Works the same way — and returns just as promptly — whether the session is Ready, still Starting, or already Faulted; a stop is never left waiting on warmup to finish or fail first.

WHEN TO USE:
- After finishing work in a session created with create_project_session, create_solution_session, or create_bare_session to free the worker process.
- When a session is stuck and a hard_reset_fsi_session hasn't helped — stop it and create a fresh one.
- On a session that faulted during warmup — stopping it does not require it to reach Ready or Faulted first, and does not hang.
- To clean up sessions that are no longer needed in multi-session workflows.

NOTE: Stopping the last (or only) session will leave no active session. Create a new one with create_project_session, create_solution_session, or create_bare_session, or restart SageFs. Use list_sessions to see available session IDs before stopping.""")>]
    member _.stop_session(
        [<Description(SageFs.SharedParameters.SessionId.Target)>] session_id: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: stop_session called: id={Id}", session_id)
        task {
          let! reply = stopSessionOutcome ctx session_id
          SageFs.McpHygiene.refreshForSessions ctx
          return reply
        } |> withEchoOutcome ctx "stop_session"

    [<McpServerTool>]
    [<Description("""Switch the active FSI session. All subsequent tool calls that accept working_directory will route to this session.

WHEN TO USE:
- After an explicit session-creation tool to make the new session the active target for tool calls.
- In multi-project workflows when switching context between two loaded sessions.
- REQUIRED when multiple sessions share the same working directory — the daemon will not guess which one you want. Call switch_session first, then proceed with other tools.

ROUTING BEHAVIOR:
- working_directory auto-routes only when exactly ONE session matches that directory.
- When multiple sessions match the same directory, the daemon returns an error listing the matches. Call switch_session with the session_id you want, then retry.
- On the tools that take a session_id parameter (send_fsharp_code, check_fsharp_code, get_session_status, reset_fsi_session, hard_reset_fsi_session, run_tests and the session-analysis tools), session_id always wins over working_directory routing. The other tools route by working_directory or the active session.
- Use list_sessions to see available session IDs.""")>]
    member _.switch_session(
        [<Description(SageFs.SharedParameters.SessionId.Target)>] session_id: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: switch_session called: id={Id}", session_id)
        switchSession ctx "mcp" session_id |> withEchoResult ctx "switch_session"

    [<McpServerTool>]
    [<Description("""Switch the workflow mode for a session.
Three workflows:
- interactive (REPL): full type redefinition, interactive exploration
- livetesting: the full REPL, and the affected tests re-run as you type
- hotreload: a save re-points the changed methods in the running app and keeps
  its state, with no type redefinition. The aliases `live`, `weblive` and `web`
  also mean hotreload. `live` does NOT mean live testing; that is `livetesting`.

Set dryRun=true to preview the transition cost without executing.
Switching restarts the session's worker under the same session id. REPL
definitions and cell state are lost.""")>]
    member _.switch_workflow(
        [<Description("'interactive', 'livetesting' (tests re-run as you type) or 'hotreload'. 'live', 'weblive' and 'web' also mean hotreload, not livetesting.")>]
        target: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description("Preview only — returns transition cost without switching. Default: false")>]
        [<Optional; DefaultParameterValue(false)>]
        dryRun: bool,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        let dry = dryRun
        logger.LogDebug("MCP-TOOL: switch_workflow called: target={Target}, dir={Dir}, dryRun={DryRun}", target, working_directory, dry)
        switchWorkflow ctx "mcp" sid wd target dry |> withEchoResult ctx "switch_workflow"

    // ── Elm State Tools ──────────────────────────────────────────

    [<Description("""Get the current Elm model state rendered as regions. Shows editor content, recent output, diagnostics, and sessions. Useful for understanding what SageFs is currently displaying.

WHEN TO USE:
- To understand the current state of the SageFs TUI/GUI without taking a screenshot.
- To read the most recently displayed eval output or error message as shown in the UI.
- To check what the user is currently viewing in their SageFs terminal (active pane, cursor position, etc.).
- As a debugging tool to verify the UI model reflects the expected state after an operation.

OUTPUT: A text rendering of each named UI region (header, editor, output, test panel, status bar, etc.) showing what is currently displayed.""")>]
    member _.get_elm_state() : Task<string> =
        logger.LogDebug("MCP-TOOL: get_elm_state called")
        getElmState ctx |> withEcho ctx "get_elm_state"

    [<McpServerTool>]
    [<Description("""Plan a trustworthy targeted verification pass for one changed behavior.

USE CASE:
- When you changed one behavior and want SageFs to tell you the safest next verification step.
- This prefers local snippet-first proof and only escalates when a named exact guard is provided.

INPUTS:
- behavior: the symbol or behavior under change.
- exact_guard: optional exact full test name to run after local proof.

TRUST MODEL:
- Refuses to claim green when session trust is ambiguous or loaded code is stale.
- Uses warmup file status when available to detect stale definitions.
- Does not run tests; it returns the next trustworthy verification move. Run the guard with run_tests.""")>]
    member _.targeted_verify(
        [<Description("Behavior or symbol under change (for example 'UserPreferences.loadFromFile').")>]
        behavior: string,
        [<Description("Optional exact full test name to use as the regression guard after local proof.")>]
        [<Optional; DefaultParameterValue("")>]
        exact_guard: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let guard = match System.String.IsNullOrWhiteSpace exact_guard with | true -> None | false -> Some exact_guard
        logger.LogDebug("MCP-TOOL: targeted_verify called, behavior={Behavior}, exact_guard={ExactGuard}", behavior, exact_guard)
        targetedVerifyResult ctx "mcp" wd behavior guard |> withEchoOutcome ctx "targeted_verify"


    [<McpServerTool>]
    [<Description("""See what SageFs stores on disk under its data dir, and clear it.

USE CASE:
- Check how big friction.db and cohort.ledger.db have got, how old their oldest rows are, and how long they're kept.
- Clear them.

ACTIONS:
- status (default): row counts, bytes, oldest row per table, and the retention rules with the env vars that change them.
- clear: delete the stored rows. store=friction clears the friction tables, store=cohort clears the cohort ledger (refused while a cohort is running), store=all (default) does both. Clearing is the one call in SageFs that asks the person at the client to confirm first, when the client can be asked.

Retention runs on its own: friction keeps only the running version's rows, inside an age cap and a row cap; a finished cohort's ledger is cleared on daemon start once it's old enough.""")>]
    member _.manage_local_data(
        [<Description("status (default) or clear")>]
        [<Optional; DefaultParameterValue("status")>]
        action: string,
        [<Description("For clear: friction, cohort or all (default)")>]
        [<Optional; DefaultParameterValue("all")>]
        store: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: manage_local_data called, action={Action}, store={Store}", action, store)
        task {
          let cohort = SageFs.LocalData.liveCohortAcross (SageFs.CohortOwnerResolution.ownersOf ctx.CohortSupport)
          let dataDir = SageFs.DaemonState.SageFsDir
          match SageFs.LocalData.LocalDataAction.parse action with
          | Ok SageFs.LocalData.LocalDataAction.Status ->
            return SageFs.LocalData.report ctx.FrictionStore cohort dataDir |> SageFs.LocalData.render
          | Ok SageFs.LocalData.LocalDataAction.Clear ->
            match SageFs.LocalData.ClearTarget.parse store with
            | Ok target ->
              return SageFs.LocalData.clear target ctx.FrictionStore cohort dataDir |> SageFs.LocalData.renderClear
            | Error message -> return sprintf "Error: %s" message
          | Error message -> return sprintf "Error: %s" message
        } |> withEcho ctx "manage_local_data"

    [<McpServerTool>]
    [<Description("""See what agents and orchestrators have left behind on this machine, and the plan that would tidy it. A dry run: nothing is touched.

USE CASE:
- Before you spawn sub-agents: check the repo is not already buried in leftover worktrees.
- After an agent's work merges: see its worktree and branch listed as safe to remove.
- When a reply says "workspace: N leftover worktrees ... call get_workspace_hygiene".

WHAT IT LISTS (each with its size, age, who made it when known, and a standing that says WHY it is or is not safe):
- agent worktrees and agent branches (merged, merged by rebase or squash, unmerged commits, uncommitted work, or in use by a session or process)
- the local gate's checkouts and per-tier clones, built FSI hosts nobody has used for a month, worker logs, test runners' temp dirs, spawned-daemon registry entries, orphaned SageFs processes

OUTPUT: the plan, split into safe to reclaim (merged, build output only, orphaned or expired), needs a look (unmerged commits or uncommitted work, each with the exact command that saves it first), and left alone with the reason. It ends with a plan id.

To act on the safe part call tidy_workspace with confirm=true and that plan id. Nothing with unmerged commits or uncommitted work is ever removed by tidy.""")>]
    member _.get_workspace_hygiene(
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: get_workspace_hygiene called, dir={Dir}", working_directory)
        SageFs.McpHygiene.getWorkspaceHygiene ctx working_directory |> withEcho ctx "get_workspace_hygiene"

    [<McpServerTool>]
    [<Description("""Reclaim what get_workspace_hygiene listed as safe: merged worktrees and branches, worktrees whose only changes are build output, orphaned or expired caches and temp dirs, orphaned processes.

REQUIRES confirm=true AND the plan id get_workspace_hygiene gave you, passed as `plan`. A plan that changed since you looked is refused with nothing touched. Each step looks at its target again right before it acts, and skips (and reports) anything that became busy, gained uncommitted work or changed identity in between.

NEVER touches: anything a session or process is using, a worktree with uncommitted work, a branch with commits the base branch lacks, anything it could not judge, or any path outside the directories SageFs manages.""")>]
    member _.tidy_workspace(
        [<Description("The plan id get_workspace_hygiene ended with.")>]
        [<Optional; DefaultParameterValue("")>]
        plan: string,
        [<Description("Must be true. Without it nothing is done.")>]
        [<Optional; DefaultParameterValue(false)>]
        confirm: bool,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: tidy_workspace called, plan={Plan}, confirm={Confirm}", plan, confirm)
        SageFs.McpHygiene.tidyWorkspace ctx (SageFs.DirPath working_directory) plan confirm |> withEcho ctx "tidy_workspace"

    [<McpServerTool>]
    [<Description("""Get a compact local summary of MCP friction recorded by SageFs.

USE CASE:
- Find recurring blockers without copying complaints into chat.
- See whether tools are being abandoned or chained too often.

OUTPUT:
- number of blocker families currently present
- number of tracked tools in the friction log
- number of explicit feedback items

This reads only local friction intelligence. It does not phone home.""")>]
    member _.get_friction_summary() : Task<string> =
        logger.LogDebug("MCP-TOOL: get_friction_summary called")
        let version = SageFs.Features.FrictionTelemetryTypes.SageFsVersion.current ()
        match ctx.FrictionStore with
         | Some store ->
           task {
             let! result = SageFs.Features.McpFrictionRecorder.Recorder.summarizeDirect store (Some version)
             return
               match result with
               | Ok summary -> summary
               | Error err -> sprintf "Error: Friction store read failed: %s" err
           } |> withEcho ctx "get_friction_summary"
         | None ->
           task { return "No friction store configured" } |> withEcho ctx "get_friction_summary"

    [<McpServerTool>]
    [<Description("""Get a structured local MCP friction report that an agent can act on.

USE CASE:
- Point an agent at recurring MCP pain and ask it to reduce the top issue.
- Review which tools, blockers, follow-up chains, and explicit complaints are wasting time.

OUTPUT:
- JSON report with ranked problematic tools, top blockers, common tool chains, and recent explicit feedback
- each ranked tool includes a suggested remediation target

This is a local read model over recorded friction, not a self-healing system.""")>]
     member _.get_friction_report() : Task<string> =
         logger.LogDebug("MCP-TOOL: get_friction_report called")
         let version = SageFs.Features.FrictionTelemetryTypes.SageFsVersion.current ()
         match ctx.FrictionStore with
         | Some store ->
           task {
             let! result = SageFs.Features.McpFrictionRecorder.Recorder.reportDirect store (Some version)
             return
               match result with
               | Ok bundle -> frictionReportJson bundle.Report bundle.ObservedSignals
               | Error err -> sprintf "Error: Friction store read failed: %s" err
           } |> withEcho ctx "get_friction_report"
         | None ->
           task {
             return "{}"  // No friction store configured
           } |> withEcho ctx "get_friction_report"

    [<McpServerTool>]
    [<Description("""Report structured local MCP friction so SageFs can learn what is confusing.

USE CASE:
- Record that a tool was unclear, too large, or insufficient.
- Preserve which alternative tool resolved the issue.

INPUTS:
- tool_name: the tool that caused friction
- feedback_kind: one of output_too_large, intent_unclear, name_misleading, needed_another_tool, trust_not_established
- short_reason: compact explanation of the pain
- alternative_tool: optional tool that actually resolved the task

This stores local feedback only.""")>]
    member _.report_friction(
        [<Description("Tool name that caused friction.")>] tool_name: string,
        [<Description("Feedback kind: output_too_large, intent_unclear, name_misleading, needed_another_tool, trust_not_established")>] feedback_kind: string,
        [<Description("Short human-readable explanation of the friction.")>] short_reason: string,
        [<Description("Optional alternative tool that resolved the issue.")>]
        [<Optional; DefaultParameterValue("")>]
        alternative_tool: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: report_friction called, tool={Tool}, kind={Kind}", tool_name, feedback_kind)
        let kind =
          match feedback_kind with
          | "output_too_large" -> SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ToolOutputWasTooLarge
          | "intent_unclear" -> SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ToolIntentWasUnclear
          | "name_misleading" -> SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ToolNameWasMisleading
          | "needed_another_tool" -> SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.NeededAnotherToolToFinish
          | _ -> SageFs.Features.FrictionTelemetryTypes.ExplicitFeedbackKind.ResultDidNotEstablishTrust
        let alternative =
          match System.String.IsNullOrWhiteSpace alternative_tool with
          | true -> SageFs.Features.FrictionTelemetryTypes.AlternativePath.NoAlternativeRecorded
          | false ->
            SageFs.Features.FrictionTelemetryTypes.ToolName.create alternative_tool
            |> Result.map SageFs.Features.FrictionTelemetryTypes.AlternativePath.ResolvedWithTool
            |> Result.defaultValue SageFs.Features.FrictionTelemetryTypes.AlternativePath.ResolvedOutsideMcp
        let feedback : SageFs.Features.FrictionTelemetryTypes.ExplicitFeedback =
          { SageFs.Features.FrictionTelemetryTypes.ExplicitFeedback.OccurredAtUtc = System.DateTimeOffset.UtcNow
            Session = SageFs.Features.FrictionTelemetryTypes.SessionRef.create "mcp" |> ok
            Tool = SageFs.Features.FrictionTelemetryTypes.ToolName.create tool_name |> ok
            Kind = kind
            ShortReason = short_reason
            AlternativeUsed = alternative
            SageFsVersion = SageFs.Features.FrictionTelemetryTypes.SageFsVersion.current () }
        task {
          match ctx.FrictionStore with
          | Some store ->
            let! result = SageFs.Features.McpFrictionRecorder.Recorder.appendFeedbackDirect store feedback
            return
              match result with
              | Ok () -> "Recorded local friction feedback."
              | Error err -> sprintf "Error: Failed to persist friction feedback: %s" err
          | None ->
            return "No friction store configured — feedback not recorded."
        } |> withEcho ctx "report_friction"

    [<Description("""Explain why a test was selected to run. Shows the trigger reason, which changed symbols cover the test, duration from last run, and flaky status.
Matches by substring on FullName or DisplayName — returns explanations for all matching tests.

TRIGGER REASON TYPES:
- SymbolCoverage: One or more symbols that changed are covered by this test (the hot-path, most informative).
- NewTest: The test was newly discovered and has no prior run data.
- ExplicitRun: Test was run on request (an editor or dashboard run control), not automatically.
- DepGraphFallback: Dependency graph data was unavailable; the test ran as a precaution.

FLAKY STATUS:
- A test is flagged as 'flaky' when it has alternated between Passed and Failed in recent runs without any code changes to covered symbols. Use this to identify tests that need stabilization before relying on them as live guards.

USE CASE: When you see a test ran unexpectedly, call this to understand why. When live testing seems to be running too many tests, inspect a few with this tool to understand the dependency graph breadth.""")>]
    member _.explain_test_run(
        [<Description("Test name or substring to match against FullName or DisplayName")>]
        test_name: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: explain_test_run called, test={Test}", test_name)
        explainTestRun ctx test_name |> withEcho ctx "explain_test_run"

    [<McpServerTool>]
    [<Description("""Get enriched failure context for a test that recently transitioned Passed→Failed. Shows time since last pass, causal changes (which symbols or files changed), property violation details, and a human-readable summary narrative.

LOOKUP WINDOW:
- Looks back through the last 20 run records for each matching test to find the most recent Passed→Failed transition.
- If a test has only ever failed (never passed), it has no transition record and is excluded from results.

CAUSAL CHANGES:
- Lists the symbols and files that changed in the interval between the last passing run and the first failing run.
- This is a correlation, not a proof of causation — but it narrows down the likely culprit significantly.

PROPERTY VIOLATION DETAILS:
- For FsCheck property tests, includes the failing counterexample (the specific inputs that violated the property).
- For assertion tests (Expecto/xUnit), includes the exception message and stack trace excerpt.

RETURN VALUE:
- Returns narratives for ALL matching tests that have a recent Passed→Failed transition.
- Returns a 'no recent failures found' message if none of the matched tests have transitioned recently.

WORKFLOW: When live testing reports a failure, call explain_test_failure with the test name to see what changed and why it broke — without manually diffing recent commits.""")>]
    member _.explain_test_failure(
        [<Description("Test name or substring to match against FullName or DisplayName")>]
        test_name: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: explain_test_failure called, test={Test}", test_name)
        explainTestFailure ctx test_name |> withEcho ctx "explain_test_failure"

    // ── Feature Analysis Tools (P15–P19) ───────────────────────

    [<McpServerTool>]
    [<Description("""Decompose an F# pipeline expression into individual stages and classify each stage's purity.

INPUT: A pipeline expression using |> operators (e.g., 'xs |> List.filter isEven |> List.map string |> String.concat ","').
OUTPUT: Numbered stages with purity classification: ● = pure, ⚡ = effectful, ? = unknown.

This is a stateless tool — it analyzes the code string directly without needing an active session.
Use this to understand complex pipelines before modifying them, or to identify effectful stages that need special handling.""")>]
    member _.decompose_pipeline(
        [<Description("F# pipeline expression to decompose (e.g., 'xs |> List.map f |> List.filter g')")>]
        code: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: decompose_pipeline called, code length={Len}", code.Length)
        SageFs.McpJournalViews.decomposePipeline code |> withEchoResult ctx "decompose_pipeline"

    [<McpServerTool>]
    [<Description("""Run a diagnostic analysis of ONE session: what it evaluated and what its tests did.

It reads that session's own eval history (what send_fsharp_code recorded for it) and the live-testing state that owns that session's tests, which is where run_tests records its results. It never reads another session's data. Name the session with session_id or working_directory, or omit both to answer for the session this connection is working in.

OUTPUT: A diagnostic report with:
- Every failing test with causal change analysis (which symbols or files caused the failure)
- The cells affected by those failures and a topological ripple plan
- Ranked code suggestions from Ghostwriter based on the session's scope
- Eval timing with a sparkline and P50/P95
- Severity: Info (nothing wrong in what was measured), Warning (perf anomaly), Critical (test failures)
- A short human-readable summary, and `Unmeasured`: the sides it could not read ('Tests' when no test result is recorded for the session, 'Cells' when no eval is)

WHAT IT WILL NOT SAY: with no recorded eval and no recorded test result it answers NotAvailable (NothingObservedYet), not 'no issues'. With only evals it says the tests were not measured. Call run_tests first if you want the test side measured.

WORKFLOW: Call this after a test fails to get a complete picture of what happened, why, and what to do next.
This replaces calling explain_test_failure + plan_ripple + get_eval_timeline + suggest_next_cell separately.""" + AnswerShapeNote)>]
    member _.diagnose(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: diagnose called")
        SageFs.McpAnalysis.diagnose ctx sid wd |> withEchoAnswer ctx "diagnose"

    [<McpServerTool>]
    [<Description("""Analyze test coverage quality for ONE session: find blind spots, correlate failures, assess diagnostic power.

Composes the session's failure narratives + IL instrumentation bitmaps + test dependency graph into per-failure coverage intelligence. It reads only that session's own test results and coverage, never another session's.

OUTPUT: Per-failing-test analysis with:
- Coverage verdict: WellCovered (>80% branches hit), PartialBlindSpot (40-80%), DiagnosticBlindSpot (<40%), or NothingToMeasure (no instrumented branch on the failure's path, for example a test that never passed)
- Branch coverage percentage (null for NothingToMeasure) and uncovered branch locations
- Causal symbols that changed before the failure
- Correlated failures (other tests covering the same code paths)
- Blind spot details: files, lines, and branch IDs with zero coverage

WHAT IT NEEDS: coverage comes from live testing's instrumented runs, and from nothing else. When a test failed and no coverage was recorded the answer is NotAvailable with the reason: NeedsAWorkflow (the session is not in the LiveTesting workflow), NeedsLiveTesting (that workflow, but live testing is switched off) or NoCoverageRecorded (live testing is on, no instrumented run yet). With no test result recorded at all it is NotAvailable (NoTestRunYet). An empty list means tests ran and none failed.

WORKFLOW: Call after test failures to understand whether your tests actually cover the code that broke.
Complements 'diagnose' (which tells you what failed) by telling you how well your tests can detect the failure.""" + AnswerShapeNote)>]
    member _.coverage_intel(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: coverage_intel called")
        SageFs.McpAnalysis.coverageIntel ctx sid wd |> withEchoAnswer ctx "coverage_intel"

    [<McpServerTool>]
    [<Description("""Forecast the cost of re-evaluating REPL cells in ONE session: how many cells sit downstream of a cell, and how long the session's evals take.

WHAT IT MEASURES: a cell here is one send_fsharp_code eval recorded in this session. 'Downstream' is the count of later cells that use a name this cell bound, read from the eval dependency graph. P50 and P95 are over the session's last 20 evals and are the same on every row; DurationTrend is the cell's own last (up to 10) durations in ms.

WHAT IT DOES NOT MEASURE: the blast radius of a change to your source code, or which tests a change affects. Nothing in this tool reads source files, the test dependency graph or test results, so do not gate a change on it. For tests, use run_tests.

INPUT: cellId is optional. Omit it (or pass -1) to cover every cell in the session's graph; cell ids are the ones get_cell_dependencies lists. A cell id that is not in the session's history is NotAvailable (CellsNotInHistory), not a row of zeros.

OUTPUT: One row per cell with P50Ms, P95Ms, DurationTrend, DownstreamCellCount, a Recommendation (Acceptable; Investigate when P95 is over 500 ms or more than 5 cells are downstream; Refactor when P95 is over 2000 ms or more than 15 are) and RegressionCauses (LatencySpike, DependencyGrowth).

An empty session (no evals recorded) is NotAvailable (NoEvalsYet). A Measured row with 0 downstream cells is a real zero.""" + AnswerShapeNote)>]
    member _.impact_forecast(
        [<Description("Optional cell ID to analyze. Omit (or pass -1) to analyze all cells.")>]
        [<Optional; DefaultParameterValue(-1)>]
        cellId: int,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: impact_forecast called for cell {cellId}", cellId)
        let scope = match cellId with | n when n < 0 -> SageFs.McpAnalysis.CellScope.AllCells | n -> SageFs.McpAnalysis.CellScope.OneCell n
        SageFs.McpAnalysis.impactForecast ctx scope sid wd |> withEchoAnswer ctx "impact_forecast"

    [<McpServerTool>]
    [<Description("""Get a prioritized action queue — the intelligent "what should I do next?" recommendation — for ONE session.

Composes coverage intelligence + impact forecasts + stale cell detection into a ranked queue of actions,
sorted by priority (lowest number = most urgent). Also computes a session health grade.

It reads that session's own eval history (what send_fsharp_code recorded for it, or an editor evaluated through the daemon) and the live-testing state that owns that session's tests, which is where run_tests records its results. It never reads another session's data. Name the session with session_id or working_directory, or omit both to answer for the session this connection is working in.

WHAT IT WILL NOT SAY: with no recorded eval and no recorded test result it answers NotAvailable (NothingObservedYet), not an empty queue. With only evals it says the tests were not measured (`Unmeasured`), so an empty queue is never a claim about a side nobody read.

OUTPUT:
- Session health grade: Healthy, NeedsAttention (with reason), or Critical (with reason)
- Ranked action list (top 10) with:
  - Kind: InvestigateFailure, WriteTest, InvestigatePerformance, ReEvaluateCell, RunTests
  - Priority score (lower = more urgent): failures at 10, blind spots at 30, perf at 50, stale at 70, tests at 90
  - Human-readable reason explaining why this action matters
- Aggregate counts: total failures, blind spots, regressions

WORKFLOW: This is the top-level intelligence tool — call it when you want ONE answer about what to do next.
It internally calls coverage_intel and impact_forecast, so you don't need to call those separately.
Replaces manual triage of test results, coverage, and performance data.""" + AnswerShapeNote)>]
    member _.suggest_next_action(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: suggest_next_action called")
        SageFs.McpAnalysis.suggestNextAction ctx sid wd |> withEchoAnswer ctx "suggest_next_action"

    [<McpServerTool>]
    [<Description("""Plan a cascade re-evaluation (ripple) for changed REPL cells in ONE session.

Given a set of cell IDs that have changed, computes the topologically-ordered list of downstream cells
that need to be re-evaluated. Uses the dependency graph built from that session's own eval history (what send_fsharp_code recorded for it). It plans cells, not source files and not tests.

INPUT: Comma-separated cell IDs (integers) that have changed. Read the ids from get_cell_dependencies. An id that is not in the session's history is NotAvailable (CellsNotInHistory), and ids that are not integers are NotAvailable (NoUsableCellIds).
OUTPUT: Ordered list of cells to re-evaluate, with their code snippets and current status. A plan with 0 steps is a real zero: nothing downstream uses the changed cells.

An empty session (no evals recorded) is NotAvailable (NoEvalsYet).

WORKFLOW: After editing a binding, use this tool to see which cells would be affected before re-evaluating them.""" + AnswerShapeNote)>]
    member _.plan_ripple(
        [<Description("Comma-separated cell IDs that changed (e.g., '0,2,5')")>]
        changed_cells: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: plan_ripple called, cells={Cells}", changed_cells)
        SageFs.McpAnalysis.planRipple ctx changed_cells sid wd |> withEchoAnswer ctx "plan_ripple"

    [<McpServerTool>]
    [<Description("""Preview a "what if" scenario in ONE session: what would change if a binding had a different value?

Identifies the cell that produces the named binding, then plans a ripple of all downstream cells
that would need re-evaluation. Shows the override and affected cells without actually executing anything.

INPUT: binding_name, the name of the binding to override; new_code, the replacement expression.
OUTPUT: Override summary, count of affected cells, and the ripple plan.

A binding that is not bound in the session is NotAvailable (BindingNotInScope), and an empty session (no evals recorded) is NotAvailable (NoEvalsYet). It does not guess a type or a value for a name it cannot find.

WORKFLOW: Use this to explore hypothetical changes safely before committing to them.""" + AnswerShapeNote)>]
    member _.preview_what_if(
        [<Description("Name of the binding to override (e.g., 'threshold')")>]
        binding_name: string,
        [<Description("New F# expression for the binding (e.g., '0.75')")>]
        new_code: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: preview_what_if called, binding={Name}", binding_name)
        SageFs.McpAnalysis.previewWhatIf ctx binding_name new_code sid wd |> withEchoAnswer ctx "preview_what_if"

    [<McpServerTool>]
    [<Description("""Get type-directed suggestions for what to evaluate next in ONE session.

Analyzes the bindings that session's evals have bound and generates contextually-appropriate suggestions
based on their types. For example, a list binding gets List.length, List.head, List.sort suggestions;
an option binding gets Option.defaultValue, Option.map suggestions.

OUTPUT: Ranked suggestions with confidence scores, code snippets, and explanations. When the session has evals but none bound a name, the answer says so (a real zero). A session with no recorded evals is NotAvailable (NoEvalsYet).

WORKFLOW: When you're not sure what to try next in the REPL, call this for intelligent suggestions.""" + AnswerShapeNote)>]
    member _.suggest_next_cell(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: suggest_next_cell called")
        SageFs.McpAnalysis.suggestNextCell ctx sid wd |> withEchoAnswer ctx "suggest_next_cell"

    [<McpServerTool>]
    [<Description("""Get the session filmstrip — a visual history of all evaluations in the current session.

Shows each evaluation as a "frame" with its index, code snippet, binding count, duration, and test summary.
Use the optional filter parameter to search for specific frames by label substring.

OUTPUT: Overview statistics followed by individual frame cards.

WORKFLOW: Use to review what happened in a session, find when a binding was introduced, or understand the session timeline.""")>]
    member _.get_session_filmstrip(
        [<Description("Optional filter string to search frames by label (case-insensitive substring match)")>]
        [<Optional; DefaultParameterValue("")>]
        filter: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: get_session_filmstrip called, filter={Filter}", filter)
        let filterOpt = match System.String.IsNullOrWhiteSpace filter with | true -> None | false -> Some filter
        getSessionFilmstrip ctx filterOpt |> withEcho ctx "get_session_filmstrip"

    // ── Phase 1b: Orphaned module MCP tools ──

    [<McpServerTool>]
    [<Description("""Export the current session as a notebook-style .fsx file with cell metadata.

Each cell preserves its code, output, index, and dependencies as structured comments.
The exported format can be re-imported with importNotebook.

OUTPUT: A complete .fsx file string with cell boundaries and metadata.

WORKFLOW: Use this to save your interactive session as a portable, re-runnable notebook.""")>]
    member _.export_notebook(
        [<Description("Optional project name for the notebook header (defaults to 'SageFs Session')")>]
        [<Optional; DefaultParameterValue("")>]
        project_name: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: export_notebook called, project={Name}", project_name)
        let nameOpt = match System.String.IsNullOrWhiteSpace project_name with | true -> None | false -> Some project_name
        exportNotebook ctx nameOpt |> withEcho ctx "export_notebook"

    [<McpServerTool>]
    [<Description("""Export the current session as a clean, topologically-sorted .fsx transcript.

Uses the cell dependency graph to order cells so that dependencies come before dependents.
Deduplicates cells and strips metadata — the result is a minimal, runnable .fsx script.

OUTPUT: A clean .fsx file string ready to run with `dotnet fsi`.

WORKFLOW: Use this to extract a clean, reproducible script from an exploratory session.""")>]
    member _.export_session_transcript(
        [<Description("Optional project name for the transcript header (defaults to 'SageFs Session')")>]
        [<Optional; DefaultParameterValue("")>]
        project_name: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: export_session_transcript called, project={Name}", project_name)
        let nameOpt = match System.String.IsNullOrWhiteSpace project_name with | true -> None | false -> Some project_name
        exportSessionTranscript ctx nameOpt |> withEcho ctx "export_session_transcript"

    [<McpServerTool>]
    [<Description("""Get the message journal — a structured audit log of eval events.

Synthesizes journal entries from eval history, classifying successful evals as Info
and failed evals as Error. Supports filtering by minimum severity level and source.

OUTPUT: Journal summary statistics followed by timestamped, level-tagged entries.

WORKFLOW: Use this for observability — review what happened, filter to errors only, or trace eval activity.""")>]
    member _.get_message_journal(
        [<Description("Minimum severity level to include: 'debug', 'info', 'warn', or 'error' (defaults to all)")>]
        [<Optional; DefaultParameterValue("")>]
        min_level: string,
        [<Description("Optional source filter — only show entries from matching sources (case-insensitive)")>]
        [<Optional; DefaultParameterValue("")>]
        source: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: get_message_journal called, level={Level}, source={Source}", min_level, source)
        let levelOpt = match System.String.IsNullOrWhiteSpace min_level with | true -> None | false -> Some min_level
        let sourceOpt = match System.String.IsNullOrWhiteSpace source with | true -> None | false -> Some source
        SageFs.McpJournalViews.getMessageJournal ctx levelOpt sourceOpt |> withEchoResult ctx "get_message_journal"

    [<McpServerTool>]
    [<Description("""Get eval timeline with performance sparkline and percentile statistics.

Shows a visual sparkline of recent eval durations, plus P50/P95/P99 and mean latency.
Also lists the most recent evaluations with their cell IDs, status icons, and durations.

OUTPUT: Sparkline visualization, percentile statistics, and recent eval entries.

WORKFLOW: Use this to monitor eval performance trends and identify slow cells.""")>]
    member _.get_eval_timeline(
        [<Description("Width of the sparkline in characters (defaults to 20)")>]
        [<Optional; DefaultParameterValue(0)>]
        sparkline_width: int
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: get_eval_timeline called, width={Width}", sparkline_width)
        let widthOpt = match sparkline_width with | 0 -> None | w -> Some w
        getEvalTimeline ctx widthOpt |> withEcho ctx "get_eval_timeline"

    [<McpServerTool>]
    [<Description("""Manage the session scratch pad — view, export, or promote ephemeral code snippets.

Actions:
- 'list': Show all snippets with their IDs, code, and results
- 'export': Export all snippets as a .fsx script
- 'promote': Extract only the successfully evaluated snippets as clean code

The scratch pad is built from the current session's eval history.

OUTPUT: Depends on action — list of snippets, .fsx script, or promoted code.

WORKFLOW: Use 'list' to review snippets, 'export' for a full dump, 'promote' to keep only working code.""")>]
    member _.manage_scratch_pad(
        [<Description("Action to perform: 'list', 'export', or 'promote'")>]
        action: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: manage_scratch_pad called, action={Action}", action)
        SageFs.McpScratchPadViews.manageScratchPad ctx action None None |> withEcho ctx "manage_scratch_pad"

    [<McpServerTool>]
    [<Description("""Get a diff between recent eval outputs — before vs after comparison.

Compares the two most recent eval outputs (or outputs for a specific cell) and shows
a line-by-line diff with added/removed/modified/unchanged classifications.

OUTPUT: Diff summary with counts of changes and line-by-line breakdown.

WORKFLOW: Use after re-evaluating a cell to see exactly what changed in the output.""")>]
    member _.get_eval_diff(
        [<Description("Optional cell index to diff (defaults to comparing the two most recent evals)")>]
        [<Optional; DefaultParameterValue(0)>]
        cell_index: int
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: get_eval_diff called, cellIndex={Idx}", cell_index)
        let idxOpt = match cell_index with | 0 -> None | i -> Some i
        getEvalDiff ctx idxOpt |> withEcho ctx "get_eval_diff"

    [<McpServerTool>]
    [<Description("""Run the session's discovered tests and get a receipt for that run. This is the one way to run tests in a SageFs session: do not run 'dotnet test' from an agent, because that is a second engine whose answers can disagree with list_tests and the dashboard.

It asks the same live-testing engine the dashboard and the editors use, so the answer is the engine's own record of this run, not a separate runner's guess.

Parameters (all optional):
- pattern: substring filter on test name
- file_path: only tests from this source file
- category: unit, integration, browser, benchmark, architecture, property, or a custom name
- wait_seconds: how long to wait for the run to finish (default 30, at most 60)
- receipt_id: a receipt_id from an earlier run_tests call that was still running. Re-reads that run instead of starting a new one.
- session_id / working_directory: which session (see list_sessions)

OUTPUT: text plus structured JSON with status (Refused, Pending, Started, Ran, Unattributable). A finished run has a verdict (AllPassed, SomeFailed, Incomplete, PassedOnStaleSource, PassedWhileRebuilding, PassedOnUnknownSource), counts, and one line per requested test saying what happened to it IN THIS RUN.

Incomplete is not green. It means nothing failed but not every test passed in this run: a test was skipped, was cut off, never reported, or only has a result from an earlier run. A pass from an earlier run is never counted. PassedOnStaleSource, PassedWhileRebuilding and PassedOnUnknownSource mean every requested test passed but the run does not vouch for your current edits: the build the tests ran against is older than your files on disk, a rebuild was in progress, or SageFs could not tell whether the build is current; none of them is green, and the receipt's `source` field says which and why. A refusal says why (session still warming up, nothing discovered, no test matched your filter) and what to do.

If the run is still going when wait_seconds ends, the result carries a receipt_id. Call run_tests again with it (and wait_seconds) instead of polling anything else.""")>]
    member _.run_tests(
        [<Description("Substring of the test name.")>]
        [<Optional; DefaultParameterValue("")>]
        pattern: string,
        [<Description("Source file of the tests.")>]
        [<Optional; DefaultParameterValue("")>]
        file_path: string,
        [<Description("Test category, e.g. unit or integration.")>]
        [<Optional; DefaultParameterValue("")>]
        category: string,
        [<Description("Seconds to wait (default 30, at most 60), then you get a receipt_id.")>]
        [<Optional; DefaultParameterValue(30)>]
        wait_seconds: int,
        [<Description("receipt_id of a run still going; re-reads it.")>]
        [<Optional; DefaultParameterValue("")>]
        receipt_id: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let opt (text: string) = match System.String.IsNullOrWhiteSpace text with | true -> None | false -> Some text
        logger.LogDebug("MCP-TOOL: run_tests called, pattern={Pattern}, file={File}, category={Category}", pattern, file_path, category)
        let continuation =
            match opt receipt_id with
            | None -> Ok None
            | Some raw ->
                match System.Guid.TryParse raw with
                | true, guid -> Ok (Some (SageFs.Features.LiveTesting.RunRequestId guid))
                | false, _ -> Error (sprintf "receipt_id '%s' is not a receipt_id from an earlier run_tests call." raw)
        match continuation with
        | Error message ->
            withEchoRunTests ctx (SageFs.ReplFreshness.Unknown SageFs.FreshnessUnknown.NotRead) (Task.FromResult (SageFs.McpRunTests.RunTestsOutcome.NotRoutable (message, None)))
        | Ok continueWith ->
            let request : SageFs.McpRunTests.RunTestsRequest =
                { SessionId = opt session_id
                  WorkingDirectory = opt working_directory
                  Pattern = opt pattern
                  File = opt file_path
                  Category = SageFs.McpRunTests.parseCategory category
                  Continue = continueWith
                  Wait = SageFs.SessionStatusPayload.StatusWait.clampSeconds wait_seconds }
            task {
                let! resolution = resolveSessionId ctx "mcp" request.SessionId request.WorkingDirectory
                let! freshness =
                    match resolution with
                    | Routable sid -> SageFs.SessionStatusPayload.replFreshnessOf ctx.SessionOps sid
                    | _ -> Task.FromResult (SageFs.ReplFreshness.Unknown SageFs.FreshnessUnknown.NotRead)
                return! withEchoRunTests ctx freshness (SageFs.McpRunTests.runTests ctx "mcp" request)
            }

    [<McpServerTool>]
    [<Description("""List all discovered tests in the current session, optionally filtered by name pattern or file path.

Returned data includes total count, grouping by source file, and per-test line numbers for editor navigation.

Parameters:
- pattern: substring filter on test name (empty = all tests)
- file_path: filter by source file path (empty = all files)

OUTPUT: JSON with TotalCount, Returned, FilterApplied, Summary, and GroupedByFile with StartLine/EndLine for each test.

WORKFLOW: Use this to discover what tests exist, or to build a pattern for send_fsharp_code-based test runs.""")>]
    member _.list_tests(
        [<Description("Optional substring filter on test name (empty for all tests)")>]
        [<Optional; DefaultParameterValue("")>]
        pattern: string,
        [<Description("Optional file path filter (empty for all files)")>]
        [<Optional; DefaultParameterValue("")>]
        file_path: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: list_tests called, pattern={Pattern}, file={File}", pattern, file_path)
        let patOpt = match pattern with | "" | null -> None | s -> Some s
        let fileOpt = match file_path with | "" | null -> None | s -> Some s
        let sidOpt = match session_id with | "" | null -> None | s -> Some s
        let wdOpt = match working_directory with | "" | null -> None | s -> Some s
        listTests ctx sidOpt wdOpt patOpt fileOpt |> withEcho ctx "list_tests"

    [<McpServerTool>]
    [<Description("""Get the cell dependency graph of ONE session: what each of its evals produced and consumed, and the wiring between them.

A cell is one send_fsharp_code eval recorded in this session (what send_fsharp_code recorded for it, nothing from another session). The graph says which cells use a name another cell bound. It is about REPL cells, not source files or tests.

OUTPUT: JSON with TotalCells, TotalEdges, Summary, Staleness and per-node details (Id, Produces, Consumes, UpstreamIds, DownstreamIds). Staleness is always 'NotMeasured': this tool does not know which cells are out of date, so it reports no stale count at all instead of a zero. Ask plan_ripple what a change would invalidate. A session with no recorded evals is NotAvailable (NoEvalsYet).

WORKFLOW: After editing code, use this to understand the ripple impact before deciding which cells to re-evaluate. Pair with plan_ripple for the full re-eval plan.""" + AnswerShapeNote)>]
    member _.get_cell_dependencies(
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<ModelContextProtocol.Protocol.CallToolResult> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: get_cell_dependencies called")
        SageFs.McpAnalysis.cellDependencies ctx sid wd |> withEchoAnswer ctx "get_cell_dependencies"

    [<McpServerTool>]
    [<Description("""Discover and rank the tools this daemon registers by relevance to ONE session's state.

The list is read from the registered tool set itself, so every tool in it is one you can call and every tool you can call is in it. TotalKnownFeatures is that count. The name, summary and example call shape come from each tool's own registration.

It ranks by that session's own evals and tests (failing tests, eval count, discovered tests) and surfaces the most useful tools first. When it cannot resolve a session it says so in ContextSummary instead of ranking as if the session were fresh.

Parameters:
- topic: optional focus keyword (e.g. "testing", "performance", "export") to narrow suggestions
- tool: optional tool name. Returns that tool's full manual (its rules and every parameter) instead of ranking. `tools/list` carries one sentence per tool, so this is where the rest of a tool is read. Every registered tool can be called by name whether or not the list shows it.

OUTPUT: JSON with ContextSummary, TotalKnownFeatures, Returned count, and Suggestions ranked Essential > High > Medium > Contextual. Each suggestion includes ToolName, ShortDescription, ExampleUsage, WhyNow and Relevance. With `tool`, plain text: the tool's name, its description and its parameters.

WORKFLOW: Call this at the start of a session to see what to do next, or any time you feel lost.""")>]
    member _.discover_features(
        [<Description("A focus keyword such as 'testing' or 'export'.")>]
        [<Optional; DefaultParameterValue("")>]
        topic: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string,
        [<Description("A tool name: returns its manual.")>]
        [<Optional; DefaultParameterValue("")>]
        tool: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: discover_features called, topic={Topic}, tool={Tool}", topic, tool)
        let topicOpt = match topic with | "" | null -> None | s -> Some s
        match System.String.IsNullOrWhiteSpace tool with
        | false ->
          Task.FromResult(
            match RegisteredTools.manual typeof<SageFsTools> (tool.Trim()) with
            | Result.Ok manual -> EchoResult.Answered manual
            | Result.Error(ManualRefusal.UnknownTool(requested, known)) -> EchoResult.Failed(SageFs.SageFsError.UnknownTool(requested, known)))
          |> withEchoResult ctx "discover_features"
        | true ->
          SageFs.McpAnalysis.discoverFeatures ctx (RegisteredTools.describe typeof<SageFsTools>) topicOpt sid wd |> withEcho ctx "discover_features"

    [<McpServerTool>]
    [<Description("""The members of a qualified name (a namespace, module or type): one rung of the symbol ladder. Names only, never bodies, so a walk stays bounded. The reply gives the total (an exact count, or "at least" when the list was cut at the worker's bound) and a count per kind (modules, methods, types and so on, the kind the compiler gave each member) before the names, lists drillable kinds first, and ends with the offset for the next page. A name with no members says why: a leaf such as a method, a name that does not resolve, or a session that could not be asked. Ask a drillable child's qualified name next to descend.""")>]
    member _.list_members(
        [<Description("Fully qualified name whose members to list, e.g. 'SageFs.SessionManager'. No trailing dot.")>]
        qualified_name: string,
        [<Description("Skip this many members; 0 for the first page. The reply's footer names the offset to use.")>]
        [<Optional; DefaultParameterValue(0)>]
        offset: int,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let target = RouteTarget.ofArgument working_directory
        logger.LogDebug("MCP-TOOL: list_members called, name={Name}, offset={Offset}", qualified_name, offset)
        SageFs.McpMembersRoute.listMembers ctx "mcp" (SageFs.QualifiedName qualified_name) offset target |> withEcho ctx "list_members"

    [<McpServerTool>]
    [<Description("""Every definition and use of a qualified name across the session's projects, one rung below list_members on the symbol ladder. The first line of the reply is the scope: "project-wide" when the compiler checked every project of the session, "partial" naming the projects it did not reach, or "unavailable" with the reason. A count never appears without that line, so a count under "partial" covers only the projects it names. The compiler's own full name decides what matches, so a call through an alias, an open or a pipeline counts and a same-spelled name in another module does not; overloads of one method count together. One budget covers all projects together, and a failure states the budget used. Lists file, line, column and whether each is a definition or a use, a page at a time, ending with the offset for the next page.""")>]
    member _.list_references(
        [<Description("Fully qualified name to find references to, e.g. 'SageFs.Features.CallerCheck.callersAsync'. No trailing dot.")>]
        qualified_name: string,
        [<Description("Skip this many references; 0 for the first page. The reply's footer names the offset to use.")>]
        [<Optional; DefaultParameterValue(0)>]
        offset: int,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let target = RouteTarget.ofArgument working_directory
        logger.LogDebug("MCP-TOOL: list_references called, name={Name}, offset={Offset}", qualified_name, offset)
        SageFs.McpReferencesRoute.listReferences ctx "mcp" (SageFs.QualifiedName qualified_name) offset target |> withEcho ctx "list_references"

    [<McpServerTool>]
    [<Description("""The inferred signature at a 1-based (line, column) caret in a source file, from the session's live compiler. Reply: name and signature, then kind, or a named reason (bad path or address, caret not on an identifier, name not found, no session). No file is changed.""")>]
    member _.signature_at_caret(
        [<Description("Source file the caret is in.")>]
        file_path: string,
        [<Description("1-based caret line.")>]
        line: int,
        [<Description("1-based caret column; one past the last character is end-of-line.")>]
        column: int,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: signature_at_caret called, file={File}, line={Line}, column={Column}", file_path, line, column)
        SageFs.McpSignatureRoute.signatureAt ctx (SageFs.McpSignatureRoute.Agent "mcp") sid wd (SageFs.McpSignatureRoute.SourcePath file_path) (SageFs.McpSignatureRoute.CaretLine line) (SageFs.McpSignatureRoute.CaretColumn column) |> withEcho ctx "signature_at_caret"

    [<McpServerTool>]
    [<Description("""Run F# in the session like send_fsharp_code while the daemon records the session's FSI host from outside it with an installed dotnet-trace, then reply with the eval's own output followed by a ranked table. mode=cpu (the default): where managed CPU time went, methods by self time and your own code by total time, each with its share, and what was not counted (time in native code or waiting, which is where idle threads sit). mode=alloc: the bytes the runtime sampled allocating (about one sample for every 100 KB), by type and by type at the nearest frame of your code. Bindings persist, as with send_fsharp_code. Code you type into the session is yours (FSI-ASSEMBLY frames), and so are frames of the projects the session loaded. The eval needs to run about a second or more (cpu) or allocate a few hundred KB (alloc) to be sampled; percentages are of what was sampled, and sampled time runs under the wall clock. A refusal names what to do next and the code did not run: dotnet-trace missing (the reply gives the install command), the recorder could not attach, the session has no process of its own (an in-process session) or no running FSI. A host that ends while recorded gives HostGone, and the eval's own reply is kept. Linux and macOS only. The recording and its files are removed when the call returns.""")>]
    member _.profile(
        [<Description(AgentNameIdentifyParam)>]
        agentName: string,
        code: string,
        [<Description("'cpu' (the default) or 'alloc'.")>]
        [<Optional; DefaultParameterValue("")>]
        mode: string,
        [<Description(WorkingDirectoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SessionIdParam)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: profile called by {AgentName}, mode={Mode}", agentName, mode)
        match SageFs.Features.ProfileMode.parse mode with
        | Result.Error failure -> Task.FromResult(SageFs.Features.ProfileFailure.describe failure) |> withEcho ctx "profile"
        | Result.Ok parsed ->
          let call : SageFs.McpProfile.ProfileCall =
            { Agent = agentName
              Code = code
              Mode = parsed
              SessionId = session_id
              WorkingDirectory = working_directory }
          SageFs.McpProfile.profile ctx call |> withEcho ctx "profile"

    [<McpServerTool>]
    [<Description("""Given a failing test, compose explain_test_failure → extract causal symbol → preview ripple into a single repair plan.

V1 does NOT suggest a new value for the binding — it surfaces the causal symbol, its current code, and the ripple of cells that would re-evaluate on any change. The developer supplies the new value.

Steps performed automatically:
1. Find the failure narrative for the test (which symbols/files changed, when it last passed)
2. Extract the top causal symbol from CausalChanges
3. Look up the symbol's current binding value and type in the session
4. Build a what-if ripple plan for that symbol (how many downstream cells re-evaluate)
5. Return a structured suggestion: "Change X — call preview_what_if to test your fix"

INPUT: test_name — substring to match against test FullName or DisplayName.
OUTPUT: JSON with TestName, Summary, TimeSinceLastPass, CausalChanges, PrimarySymbol, RipplePlan (Symbol, CurrentCode, TypeSig, AffectedCellCount, RippleSteps), and Suggestion.

WORKFLOW: When list_tests shows a failure, call suggest_repair with the test name. Read PrimarySymbol and RipplePlan. Call preview_what_if with your candidate fix before applying it.""")>]
    member _.suggest_repair(
        [<Description("Test name or substring to match against FullName or DisplayName")>]
        test_name: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: suggest_repair called, test={Test}", test_name)
        suggestRepair ctx test_name |> withEcho ctx "suggest_repair"

    [<McpServerTool>]
    [<Description("""Run the session's executable project (OutputType=Exe) inside the session, the way `dotnet run` would, with hot reload.

Invokes the compiled entry point, applies the project's Properties/launchSettings.json (the first "Project" profile's environment variables and applicationUrl), and uses a free loopback port when the project configures no URL. An Interactive session is first restarted into HotReload so hot reload is installed — its REPL bindings are lost. Saving the project's source files then hot-patches the running app.

Parameters:
- project: project name, file name or path (optional — the active project, or the only executable)

OUTPUT: JSON with State (Running|Exited|Crashed), Message, Urls, EntryPoint and RunId — or an error that says what to do next.

WORKFLOW: list_runnable_projects to see what can run → run_app → edit and save to hot reload → stop_app. The dashboard's Run button does the same.""")>]
    member _.run_app(
        [<Description("Project name, file name or path (optional — the active project, or the only executable)")>]
        [<Optional; DefaultParameterValue("")>]
        project: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: run_app called, project={Project}", project)
        runApp ctx project |> withEcho ctx "run_app"

    [<McpServerTool>]
    [<Description("""Stop the app started by run_app. Its web host stops gracefully and frees its port; the session keeps running. A console app without a web host cannot be stopped in place — hard-reset the session instead.

OUTPUT: JSON with State (NotRunning) and Message — or an error that says what to do next.

WORKFLOW: Use after run_app. The dashboard's Stop App button does the same.""")>]
    member _.stop_app() : Task<string> =
        logger.LogDebug("MCP-TOOL: stop_app called")
        stopApp ctx |> withEcho ctx "stop_app"

    [<McpServerTool>]
    [<Description("""List the session's projects and which of them run_app can run (OutputType=Exe).

OUTPUT: JSON with TotalProjects, ExecutableCount, ActiveProject, App (the current app state) and Projects (Path, Role, PackageRefs).

WORKFLOW: Call before run_app to see what can run.""")>]
    member _.list_runnable_projects() : Task<string> =
        logger.LogDebug("MCP-TOOL: list_runnable_projects called")
        listRunnableProjects ctx |> withEchoResult ctx "list_runnable_projects"

    // ── Cohort tools v1 (cohort-integration-plan.md Slice 2, item 9) ──────
    //
    // One implicit cohort per daemon. Every tool resolves the caller's
    // identity from the BOUND MCP connection (memberIdFor agentName), never
    // from a self-declared argument — see Mcp.fs's memberIdFor doc. No
    // affordance gating yet (that is Slice 3): these tools are always listed.

    [<McpServerTool>]
    [<Description("""Join a repository's cohort — the shared multi-agent coordination session that tracks who else is working in THAT repository, file/project claims, and landing requests.

COHORTS ARE PER REPOSITORY. Pass working_directory (the repository you are working in) on this call and on every later cohort tool: acquire_claim, release_claim, request_landing, leave_cohort and get_cohort_status. A call that names no directory acts in the cohort of the repository the DAEMON was started in, which is usually not yours, and there you are a stranger. If a cohort tool answers "you have not joined it", you joined a different repository's cohort: call join_cohort again with the same working_directory you pass to that tool.

ROLES. 'Implementer' evaluates, builds, runs, claims files and requests landings (every tool except the conductor-only ones). 'Verifier' reads and runs tests, and cannot evaluate code or claim files. 'Observer' only reads. The first agent to join a repository's cohort becomes its conductor, the only member who can reassign a claim, set the integration ref or mint member tokens; delegate_conductor hands the seat on.

WHEN TO USE: Once per agent per repository, before acquiring claims or requesting a landing, when more than one agent or sub-agent may be touching that repository.

OUTPUT: Confirmation text, naming the cohort you joined, whether you became its conductor, and which session (if any) you were bound to for the per-session test matrix.""")>]
    member _.join_cohort(
        [<Description(AgentNameIdentifyParam)>]
        agentName: string,
        [<Description("Your role: 'Implementer', 'Verifier', or 'Observer'.")>]
        role: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        logger.LogDebug("MCP-TOOL: join_cohort called by {AgentName}, role={Role}, workingDir={Dir}", agentName, role, working_directory)
        task {
          let! result = SageFs.McpCohortTools.joinCohort ctx agentName role wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "join_cohort"

    [<McpServerTool>]
    [<Description("""Leave this repository's cohort. Your claims are orphaned and a seat you hold goes vacant.

WHEN TO USE: your work here is done. A sub-agent on its parent's connection IS the parent: leaving departs it.

OUTPUT: Confirmation text.""")>]
    member _.leave_cohort(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: leave_cohort called by {AgentName}", agentName)
        task {
          // WHY THE SAME RESOLUTION `join_cohort` USES, AND NOT A "SMARTER" ONE: `leave_cohort`
          // used to fall back to the ACTIVE SESSION's directory when none was named, and
          // `join_cohort` does not. A join and a leave that both omitted the directory could
          // therefore land in DIFFERENT cohorts — the member stayed Present forever, the
          // cohort panel never went away, and nothing said why.
          //
          // One sentence: a tool resolves the directory it was GIVEN, and `None` means the
          // daemon's own scope. Both ends of a member's lifecycle must read it the same way or
          // the pair is not a pair. `resolveJoinSession` still decides which SESSION a join is
          // attributed to, which is a different question from which COHORT it joins.
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.leaveCohort ctx agentName wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "leave_cohort"

    [<McpServerTool>]
    [<Description("""Acquire an exclusive claim over a file or project directory, so other cohort members know it is yours to edit right now.

Claims are exclusive within their scope: a File claim conflicts with any other Held claim over the same path or an overlapping Project claim; a Project claim conflicts with any Held claim on or under its directory.

WHEN TO USE: Before editing a file/project another cohort member might also touch. Present the returned fence when you later release or land it — presenting a stale fence is refused.

OUTPUT: Confirmation text with the new claim id and fence, or a conflict error naming the current holder.""")>]
    member _.acquire_claim(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The scope to claim: 'file:<repo-relative-path>' or 'project:<repo-relative-.fsproj-path>'.")>]
        scope: string,
        [<Description("One-line reason for the claim (max 200 chars, no newlines) — shown to other cohort members.")>]
        purpose: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: acquire_claim called by {AgentName}, scope={Scope}", agentName, scope)
        task {
          // The SAME resolution `join_cohort` uses, for the reason `leave_cohort` was changed:
          // a tool resolves the directory it was GIVEN, and `None` means the daemon's own
          // scope. Falling back to the ACTIVE SESSION made which cohort an operation touched
          // depend on ambient state that can change between two calls about the same member.
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.acquireClaim ctx agentName scope purpose wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "acquire_claim"

    [<McpServerTool>]
    [<Description("""Release a claim you hold, freeing its scope for others.

The presented fence must match the claim's current fence exactly (from acquire_claim's or get_cohort_status's output) — a stale fence is refused, and only the current holder may release.

THE CONDUCTOR CAN ALSO CLEAR a claim that is not its own, when its holder has gone: the holder's lease has gone unrenewed for two minutes (no open stream, no call), or the claim is orphaned (the holder left). get_cohort_status marks such a claim "clearable" on its line. Naming a claim whose holder is here is refused with how long it has been silent. Clearing is a release: the fence moves on, so the old holder's late release_claim is refused as stale, and a landing it had queued is blocked as stale when it comes to land (withdraw it and request it again). A call under a member token never clears, and a member that is not the conductor is refused.

OUTPUT: Confirmation text (for a clear, who held the claim and how long it had been silent), or an error naming why the release was refused.""")>]
    member _.release_claim(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The claim id, from get_cohort_status or acquire_claim.")>]
        claimId: string,
        [<Description("The claim's current fence, as get_cohort_status prints it; a stale one is refused.")>]
        fence: int64,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: release_claim called by {AgentName}, claim={ClaimId}", agentName, claimId)
        task {
          // The SAME resolution `join_cohort` uses, for the reason `leave_cohort` was changed:
          // a tool resolves the directory it was GIVEN, and `None` means the daemon's own
          // scope. Falling back to the ACTIVE SESSION made which cohort an operation touched
          // depend on ambient state that can change between two calls about the same member.
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.releaseClaim ctx agentName (SageFs.Cohort.ClaimId claimId) fence wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "release_claim"

    [<McpServerTool>]
    [<Description("""Reassign an ORPHANED claim (its holder departed without releasing it) to another present cohort member. CONDUCTOR-ONLY — refused with a "not the cohort conductor" error for anyone else.

WHEN TO USE: You are the conductor, a claim shows as Orphaned in get_cohort_status, and someone needs to take it over.

OUTPUT: Confirmation text, or an error (not conductor / claim not orphaned / target not present / scope conflict).""")>]
    member _.reassign_claim(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The orphaned claim's id (from get_cohort_status).")>]
        claimId: string,
        [<Description("The recipient's display name exactly as get_cohort_status prints it (e.g. 'mcp:...' or a plain agent name).")>]
        toMember: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: reassign_claim called by {AgentName}, claim={ClaimId}, to={ToMember}", agentName, claimId, toMember)
        task {
          // The SAME resolution `join_cohort` uses, for the reason `leave_cohort` was changed:
          // a tool resolves the directory it was GIVEN, and `None` means the daemon's own
          // scope. Falling back to the ACTIVE SESSION made which cohort an operation touched
          // depend on ambient state that can change between two calls about the same member.
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.reassignClaim ctx agentName claimId toMember wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "reassign_claim"

    [<McpServerTool>]
    [<Description("""Hand the conductor seat to another PRESENT cohort member. CONDUCTOR-ONLY, and only from a SITTING conductor — refused with a "not the cohort conductor" error for anyone else, and refused with "the conductor seat is VACANT" when nobody holds it (this tool cannot fill an empty seat).

You stop being the conductor the moment it succeeds; the new conductor alone can then run reassign_claim, delegate_conductor, resolve_veto, set_integration_ref, mint_member and revoke_member. A member acting under a member token cannot be the recipient (no token may call the conductor's tools, so the seat would be stranded).

WHEN TO USE: You are the conductor and are leaving, or another member should run the cohort from here.

OUTPUT: Confirmation naming the new conductor, or a refusal: not conductor, vacant seat, the target is not present (the reply lists the members who are), the target is yourself, or the target holds a member token.""")>]
    member _.delegate_conductor(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The new conductor's display name exactly as get_cohort_status prints it (e.g. 'mcp:...' or a plain agent name). Must be a present member.")>]
        toMember: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: delegate_conductor called by {AgentName}, to={ToMember}", agentName, toMember)
        task {
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.delegateConductor ctx agentName toMember wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "delegate_conductor"

    [<McpServerTool>]
    [<Description("""Ask for an EMPTY conductor seat to be filled, or a silent holder replaced. The daemon asks the PERSON at your client (MCP elicitation), naming the repository, the member and the seat; only an explicit yes changes it. A decline, silence or a client that cannot be asked is refused and nothing changes. Not callable under a member token.

WHEN TO USE: get_cohort_status says the seat is vacant or its holder is silent. toMember defaults to you; replaces names the holder.

OUTPUT: who is the conductor now, or the refusal and the other routes.""")>]
    member _.seat_conductor(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The member to seat, as get_cohort_status prints it; defaults to you.")>]
        [<Optional; DefaultParameterValue("")>]
        toMember: string,
        [<Description("The holder to replace, as get_cohort_status prints it. Blank fills an empty seat.")>]
        [<Optional; DefaultParameterValue("")>]
        replaces: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: seat_conductor called by {AgentName}, to={ToMember}, replaces={Replaces}", agentName, toMember, replaces)
        task {
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpSeating.run ctx agentName toMember replaces wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "seat_conductor"

    [<McpServerTool>]
    [<Description("""Withdraw a landing YOU requested, whatever state it is in short of Landed or already withdrawn (queued, rebasing, verifying, or blocked — including blocked by a veto). Only the landing's own requester may withdraw it; nobody else can, not even the conductor.

WHEN TO USE: Your landing should not go ahead (you found a mistake, a veto was raised and you would rather resubmit, or its blocker means you will redo it).

OUTPUT: Confirmation, or a refusal: not the requester, no such landing, or the landing is already over. The landing id comes from request_landing's output or get_cohort_status.""")>]
    member _.withdraw_landing(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The landing id (from request_landing's output or get_cohort_status).")>]
        landingId: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: withdraw_landing called by {AgentName}, landing={LandingId}", agentName, landingId)
        task {
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.withdrawLanding ctx agentName (SageFs.Cohort.LandingId landingId) wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "withdraw_landing"

    [<McpServerTool>]
    [<Description("""Object to someone's landing, with a reason. The landing is blocked (awaiting the conductor) and taken out of the queue, so it holds nobody behind it. Allowed for a seated Implementer, Verifier or the conductor; an Observer, someone who never joined, or a member who left is refused. Only a LIVE landing can be vetoed (queued, rebasing or verifying): a landing that already landed or was withdrawn, one that is blocked for another reason, and one that is already vetoed are all refused, and the first veto and its reason stand.

The conductor clears a veto with resolve_veto (the landing queues again, its claims re-checked at the front); the requester can instead withdraw_landing. get_cohort_status shows who vetoed and why.

WHEN TO USE: The landing is wrong or premature and you can say why in a sentence.

OUTPUT: Confirmation, or a refusal naming the rule: no seat, read-only role, blank or over-long reason, unknown landing, or the landing is not live.""")>]
    member _.veto_landing(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The landing id to veto (from request_landing's output or get_cohort_status).")>]
        landingId: string,
        [<Description("Why the landing should not go ahead (1-1000 chars). The requester and the conductor read it in get_cohort_status.")>]
        reason: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: veto_landing called by {AgentName}, landing={LandingId}", agentName, landingId)
        task {
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.vetoLanding ctx agentName landingId reason wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "veto_landing"

    [<McpServerTool>]
    [<Description("""Clear a veto on a landing, and queue it again as it was. CONDUCTOR-ONLY — refused with a "not the cohort conductor" error for anyone else, and with "the conductor seat is VACANT" when nobody holds the seat.

The landing goes to the back of the queue; its claims are checked again when it reaches the front, so a claim that went stale while it sat vetoed surfaces then. Only a landing that is currently vetoed can be cleared.

WHEN TO USE: get_cohort_status shows a landing blocked by a veto, and you have read the reason and decided it should proceed.

OUTPUT: Confirmation, or a refusal: not the conductor, no such landing, or the landing is not vetoed.""")>]
    member _.resolve_veto(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The vetoed landing's id (from get_cohort_status).")>]
        landingId: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: resolve_veto called by {AgentName}, landing={LandingId}", agentName, landingId)
        task {
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.resolveVeto ctx agentName (SageFs.Cohort.LandingId landingId) wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "resolve_veto"

    [<McpServerTool>]
    [<Description("""Queue a landing request: your commits are rebased onto the integration head, verified (affected tests, served from the content-addressed cache when inputs are unchanged), and fast-forwarded in. v1 landings are strictly serial (one FIFO queue): the daemon's landing performer processes them in order through real git rebase/fast-forward — so this queues the request AND the pipeline runs it; watch its progress via get_cohort_status / the cohort://status resource.

OUTPUT: Confirmation text with the new landing id, or a validation error (invalid statement, unknown/stale claim).""")>]
    member _.request_landing(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("Comma-separated 'claimId:fence' pairs backing this landing (from acquire_claim's output). Empty string if none.")>]
        claims: string,
        [<Description("Comma-separated commit SHAs this landing would bring in.")>]
        commits: string,
        [<Description("Why this landing should happen (max 1000 chars) — becomes the merge/squash message body.")>]
        statement: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: request_landing called by {AgentName}", agentName)
        task {
          // The SAME resolution `join_cohort` uses, for the reason `leave_cohort` was changed:
          // a tool resolves the directory it was GIVEN, and `None` means the daemon's own
          // scope. Falling back to the ACTIVE SESSION made which cohort an operation touched
          // depend on ambient state that can change between two calls about the same member.
          let wd =
            if System.String.IsNullOrWhiteSpace working_directory then None
            else Some working_directory
          let! result = SageFs.McpCohortTools.requestLanding ctx agentName claims commits statement wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "request_landing"

    [<McpServerTool>]
    [<Description("""Read this repository's cohort: members and roles/presence, claims and their holders/fences, and the ledger head/conductor. Wait-free — reads a published snapshot, never waits on other cohort activity.

WHEN TO USE: Before acquiring a claim (check for conflicts), to see who else is in the cohort, or to find a claim/landing id to act on.

OUTPUT: Plain-text summary of members, claims, the test matrix, AND the landing queue — each landing's id, requester, state (Queued/Rebasing/Verifying/Blocked/Landed/Withdrawn), queue position, and the current integration head. A vetoed landing reads `Blocked(vetoed by <member>: "<reason>")`, followed by the two ways out: the conductor's resolve_veto or the requester's withdraw_landing. The same landing state is on the cohort://status MCP resource, so you can subscribe instead of polling.

Once an integration is configured it ends with the trunk: one `trunk <landing id>: ...` line per landing that landed, saying what the trunk session's running app did with it (the file, the outcome such as PatchPending, Patched or Restarted, the mechanism such as metadata-delta or detour, and the cause of a restart), or that there is no running app to update.""")>]
    member _.get_cohort_status(
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        // `working_directory`, SNAKE CASE, like every other tool in this file. The MCP SDK
        // matches the parameter by name, so a camelCase `workingDirectory` here was never
        // bound: a caller passing `working_directory` got the default, and the tool answered
        // about the DAEMON's cohort — a correct-looking frame about the wrong repository,
        // which is the defect this parameter exists to remove. It compiled, and it was
        // green in every test that did not pass the directory.
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: get_cohort_status called")
        task {
          // `working_directory` selects WHICH cohort is reported. It is optional because a
          // caller naming none is asking about the daemon's own cohort, which is the answer
          // it gave before any repository could be asked about — but an agent working in a
          // second repository MUST pass it, or it reads back the first one's members.
          let dir =
            if System.String.IsNullOrWhiteSpace working_directory then None else Some working_directory
          let! result = SageFs.McpCohortIntegration.getCohortStatus ctx dir
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "get_cohort_status"

    [<McpServerTool>]
    [<Description("""Configure this cohort's integration branch/worktree — the git ref real landings rebase onto and fast-forward into (item 14c of the multi-agent landing pipeline). CONDUCTOR-ONLY — refused with a "not the cohort conductor" error for anyone else.

Resolves integration_ref (a branch, tag, or commit sha) to a commit in the repository named by working_directory (the daemon's own directory only when you name none: pass it, because a daemon started by an installer runs in the installer's folder), creates a dedicated integration git worktree on a fresh branch at that commit, binds Cohort's IntegrationHead to it, builds the test projects the session needs, and starts a daemon-owned FSI session on the worktree so landings can be test-verified. The integration serves the cohort of that repository; get_cohort_status for any other cohort says so. It also creates the trunk checkout, a second detached worktree that is moved to each landing's commit once the landing has landed. A session whose working directory is the trunk checkout and that runs an app (create_project_session with workflow hotreload, then run_app) has each landing carried into the running app.

WHEN TO USE: Once per cohort, before the first request_landing, by whoever is the conductor (the first member to join_cohort). Calling it again re-points the integration worktree at a new ref on a branch of its own (an earlier branch may hold landings and is never reset), stops the previous integration session first, and is the retry a faulted integration session asks for. It is REFUSED while the cohort has a landing in its queue (queued, rebasing or verifying): the refusal names the landings and withdraw_landing, and nothing is stopped or removed. Each repository gets a worktree path of its own, and moving the integration to another repository removes the old worktree from the repository that made it.

OUTPUT: Confirmation text naming the resolved head sha, worktree path, branch, trunk checkout path (trunk=), and session id — or an error naming what failed (an unresolvable ref, a worktree that could not be created, or — non-fatal — an integration session that failed to start).""")>]
    member _.set_integration_ref(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("A branch, tag, or commit sha in the repository named by working_directory to configure as the integration head.")>]
        integrationRef: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description("The projects the integration session loads, repository-relative, comma separated (for example SageFs.Tests/SageFs.Tests.fsproj). Empty loads every test project the repository's solution declares, or the repository's projects when it declares no test project. Name the one project your landings are verified by when the solution lists samples that are slow to build.")>]
        [<Optional; DefaultParameterValue("")>]
        projects: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: set_integration_ref called by {AgentName}, ref={Ref}", agentName, integrationRef)
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let named = match System.String.IsNullOrWhiteSpace projects with | true -> None | false -> Some projects
        task {
          let! result = SageFs.McpCohortIntegration.setIntegrationRef ctx agentName integrationRef wd named
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "set_integration_ref"

    [<McpServerTool>]
    [<Description("""Mint a per-run member token: a distinct, scoped, expiring, revocable cohort member for one agent run. CONDUCTOR-ONLY, refused with a "not the cohort conductor" error for anyone else.

The token is returned ONCE and never stored: SageFs keeps only its hash, so it cannot be shown again and is in no ledger row, log line or status text. Present it on every call of that run in the X-SageFs-Member-Token HTTP header (per connection), or in the request's _meta["sagefs/memberToken"] (per call, when one connection speaks for several members), or set SAGEFS_MEMBER_TOKEN for `sagefs mcp`. Never pass it as a tool argument: an agent's transcript keeps every argument. The platform that runs the agent sets the header or _meta; the model never sees the token.

A token IS a cohort member (cap:<id> in get_cohort_status) and outranks the connection it arrives on, so sub-agents sharing one connection are as many members as they have tokens, each with real claim exclusivity. It is bound to:
- a role, one of a closed set: Observer (read the cohort and status), Analysis (Observer plus read-only analysis of code and history; no eval, no tests), Verifier (Analysis plus run_tests and build/test leases; no eval), Implementer (everything a working member does: eval, sessions, apps, claims, landings). No role can mint, revoke, reassign claims, configure the integration, clear local data or tidy the workspace.
- a scope: ONE repo-relative directory prefix, never a list (a comma or a semicolon is refused). The token can claim only inside it; src/Foo/../Bar counts as src/Bar. A scope is policy, not a sandbox: it refuses claims, it does not stop a process from writing files.
- a route: the ONE place it may act, which you name with working_directory (an absolute path to the checkout the run works in: every session rooted in it, a git worktree nested under it excluded) or with session_id (one session). Name exactly one; naming neither or both is refused, and no token is ever unbound. A call from the token that names another session or directory is refused with what the token is bound to, and the sessions outside the route are not listed to it at all. A token bound to a session creates none; one bound to a checkout creates sessions inside it. Like the scope this is policy for the tool surface, not a sandbox: an Implementer token can run code.
- an expiry: ttl_minutes from now (0 = 120, at most 480), and it also lapses after 30 minutes without a call, the way a silent member's seat does.

A token can only be narrower than the one that mints it. A request that is wider is refused with the widenings named, never clamped. Tokens do not survive a daemon restart; mint new ones.

WHEN TO USE: An orchestrator starting an agent run that should be a distinct member with limited tools and a limited scope. Cut a run off with revoke_member.

OUTPUT: The member id (cap:<id>), the grant, the token (once), and how to present it. Set SAGEFS_IDENTITY_POLICY=TokenRequired on the daemon so a connection with no token can only read status.""")>]
    member _.mint_member(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The role: 'Observer', 'Analysis', 'Verifier' or 'Implementer'.")>]
        role: string,
        [<Description("ONE repo-relative directory prefix the token may claim inside, e.g. 'src/Foo/'; never a list. Empty or '.' = the whole repo.")>]
        [<Optional; DefaultParameterValue("")>]
        scope: string,
        [<Description("Minutes the token lives. 0 = the default (120). At most 480.")>]
        [<Optional; DefaultParameterValue(0)>]
        ttl_minutes: int,
        [<Description(SageFs.SharedParameters.WorkingDirectory.Checkout)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string,
        [<Description(SageFs.SharedParameters.SessionId.Mint)>]
        [<Optional; DefaultParameterValue("")>]
        session_id: string
    ) : Task<string> =
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        let sid = match System.String.IsNullOrWhiteSpace session_id with | true -> None | false -> Some session_id
        logger.LogDebug("MCP-TOOL: mint_member called by {AgentName}, role={Role}, scope={Scope}, ttl={Ttl}", agentName, role, scope, ttl_minutes)
        task {
          let! result = SageFs.McpCapability.mintMember ctx SageFs.McpTools.capabilityStore System.DateTime.UtcNow agentName (SageFs.McpCapability.callerMinter agentName) role scope ttl_minutes wd sid
          return
            match result with
            | Ok minted -> SageFs.McpCapability.describeMinted minted, SageFs.McpCapability.describeMintedForLog minted, None
            | Error err -> "", "", Some err
        }
        |> withEchoSecret ctx "mint_member"

    [<McpServerTool>]
    [<Description("""Revoke a member token. CONDUCTOR-ONLY, refused with a "not the cohort conductor" error for anyone else.

The token is refused from the next call, for ever (a revoked token stays revoked and its hash cannot be minted again), the member's seat departs, and every claim it held is orphaned so the conductor can reassign_claim it. Revoking does not stop a process that already holds a build or test lease; the lease runs out on its own.

WHEN TO USE: An agent run is finished, leaked its token, or must be cut off without touching the other members.

OUTPUT: Confirmation text, or an error saying why (not the conductor, no such member token, already revoked).""")>]
    member _.revoke_member(
        [<Description(AgentNameMemberParam)>]
        agentName: string,
        [<Description("The member id exactly as get_cohort_status or mint_member printed it: 'cap:<id>'.")>]
        member_id: string,
        [<Description(RepositoryParam)>]
        [<Optional; DefaultParameterValue("")>]
        working_directory: string
    ) : Task<string> =
        logger.LogDebug("MCP-TOOL: revoke_member called by {AgentName}, member={Member}", agentName, member_id)
        let wd = match System.String.IsNullOrWhiteSpace working_directory with | true -> None | false -> Some working_directory
        task {
          let! result = SageFs.McpCapability.revokeMemberIn ctx SageFs.McpTools.capabilityStore System.DateTime.UtcNow agentName member_id wd
          return
            match result with
            | Ok text -> text, None
            | Error err -> sprintf "Error: %s" (SageFs.SageFsError.describeForAgent err), Some err
        }
        |> withEchoOutcome ctx "revoke_member"

