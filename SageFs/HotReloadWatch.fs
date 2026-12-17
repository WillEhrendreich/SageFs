/// How many files hot reload watches in a session, for `enable_hot_reload`.
///
/// A Hot Reload session starts with no file watched, and a save of an unwatched file does nothing. A reply that says only
/// "hot reload is on" hides that, so the tool asks the worker and says the count.
module SageFs.HotReloadWatch

open System.Net.Http
open System.Text.Json
open System.Text.Json.Nodes
open System.Threading.Tasks

[<RequireQualifiedAccess>]
type WatchedFiles =
  | Watching of count: int
  /// The worker could not be asked, or its answer had no count. Never reported as zero.
  | NotKnown of reason: string

/// Reads `watchedCount` out of a worker's `GET /hotreload` answer.
let ofJson (json: string) : WatchedFiles =
  try
    use doc = JsonDocument.Parse json
    match doc.RootElement.ValueKind with
    | JsonValueKind.Object ->
      match doc.RootElement.TryGetProperty "watchedCount" with
      | true, count when count.ValueKind = JsonValueKind.Number ->
        match count.TryGetInt32() with
        | true, files -> WatchedFiles.Watching files
        | false, _ -> WatchedFiles.NotKnown "the worker's watchedCount is not a whole number of files"
      | _ -> WatchedFiles.NotKnown "the worker's answer has no watchedCount"
    | _ -> WatchedFiles.NotKnown "the worker's answer is not an object"
  with :? JsonException as ex -> WatchedFiles.NotKnown ex.Message

/// The count is advice, so it gets the tool-call gate's short budget for a worker's answer and not `workerHttpRead`.
let private client = new HttpClient(WorkerAuth.newHandler (), Timeout = Timeouts.gateStatusProbe)

/// Asks the worker on `port`. Zero is how the caller spells a session with no running worker.
let ask (port: int) : Task<WatchedFiles> =
  task {
    match port with
    | 0 -> return WatchedFiles.NotKnown "the session has no running worker"
    | _ ->
      try
        let! answer = client.GetStringAsync(sprintf "http://127.0.0.1:%d/hotreload" port)
        return ofJson answer
      with
      | :? HttpRequestException as ex -> return WatchedFiles.NotKnown ex.Message
      | :? TaskCanceledException -> return WatchedFiles.NotKnown "the worker did not answer in time"
  }

/// The count as `watchedCount` in a reply: a number, or null when it is not known.
let addTo (reply: JsonObject) (watched: WatchedFiles) : unit =
  reply["watchedCount"] <-
    match watched with
    | WatchedFiles.Watching count -> JsonValue.Create count
    | WatchedFiles.NotKnown _ -> null

/// What to do next in a session where hot reload is already on.
let nextSteps (watched: WatchedFiles) : string[] =
  let runApp = "Start your web app (run_app, or eval webapp.Run()); connected browsers auto-refresh on save."
  let files =
    match watched with
    | WatchedFiles.Watching 0 ->
      sprintf "No file is watched yet, so a save does nothing. %s" SageFs.Features.ReloadOutcome.ReloadOutcome.howToWatch
    | WatchedFiles.Watching count -> sprintf "%d file(s) are watched. Edit one of them to see the reload fire." count
    | WatchedFiles.NotKnown reason -> sprintf "Edit any watched .fs file to see the reload fire. How many are watched is not known: %s." reason
  [| "Hot reload is already on: this session was created in the Hot Reload workflow."; runApp; files |]
