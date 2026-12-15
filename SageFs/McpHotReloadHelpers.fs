module SageFs.Server.McpHotReloadHelpers

open System
open System.Text.Json
open System.Text.Json.Nodes
open System.Threading.Tasks
open ModelContextProtocol.Protocol
open SageFs
open SageFs.McpTools
open SageFs.McpSessionRouting

/// Hot-reload tool reply types and the session-reply helper, split out of
/// McpTools.fs for the file-size budget; the contents are unchanged.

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
let keptStateClient =
  new System.Net.Http.HttpClient(
    SageFs.WorkerAuth.newHandler (),
    Timeout = System.TimeSpan.FromMilliseconds(float SageFs.DevReload.DevReloadConfig.defaults.CompileBudgetMs))
