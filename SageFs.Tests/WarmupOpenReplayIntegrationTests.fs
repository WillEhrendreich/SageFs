/// Production-path gate for warmup open replay against scoped, visibility-
/// restricted modules — the Nehemiah `open Wire` incident as a regression
/// seed, exercised end to end: a REAL daemon, a REAL session on a REAL
/// compiled fixture project (`fixtures/WarmupOpenReplayFixture`), whose
/// source files contain exactly the shapes a valid F# project may contain
/// and warmup must survive without restructuring:
///
///   - `module internal SecretWire` inside `namespace FixtureNs`, opened by
///     its bare name inside a sibling module (the Wire shape);
///   - a public global `SharedGlobal` sharing its bare name with an internal
///     namespaced namesake (an accessible module must not be suppressed
///     because an inaccessible one shares its name);
///   - a public namespaced `PublicHelper` opened bare by a sibling;
///   - `[<AutoOpen>]`, `[<RequireQualifiedAccess>]`, `open type`, a nested
///     public module opened bare, and two public `AmbShared` modules in
///     different namespaces (ambiguous bare).
///
/// The expected accessibility of every shape is established by the F#
// compiler/FSI actually resolving (or refusing) it in the session below —
/// evals of the accessible values must succeed, an eval through the internal
/// module must fail with the compiler's own "not accessible from this code
/// location", and the warmup
/// snapshot (read back over the daemon's SSE replay, the same
/// `warmup_context_snapshot` frame the dashboard consumes) must report zero
/// failed opens in every phase: cold discovery, hard reset, recreation
/// against the cached warmup plan, and rediscovery after a source change.
module SageFs.Tests.WarmupOpenReplayIntegrationTests

open System
open System.IO
open System.Text.Json
open System.Threading
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open SageFs.Tests.Eventually
open ModelContextProtocol.Client
open ModelContextProtocol.Protocol

module Integration = SageFs.Tests.TestInfrastructure.Integration
module Http = SageFs.Tests.HttpApiIntegrationTests

let private fixtureDir =
  RepoPaths.repoPath [| "SageFs.Tests"; "fixtures"; "WarmupOpenReplayFixture" |]

let private fixtureProject = Path.Combine(fixtureDir, "WarmupOpenReplayFixture.fsproj")
let private globalSharedPath = Path.Combine(fixtureDir, "GlobalShared.fs")
let private cacheDir = Path.Combine(fixtureDir, ".SageFs")

/// The tool's own answer: the first text block (a second one carries the events since the caller's last call).
let private textOf (result: CallToolResult) : string =
  result.Content
  |> Seq.choose (function :? TextContentBlock as t -> Some t.Text | _ -> None)
  |> Seq.tryHead
  |> Option.defaultValue ""

let private connect (port: int) : Task<McpClient> =
  let opts = HttpClientTransportOptions(Endpoint = Uri(sprintf "http://localhost:%d/" port))
  let transport = HttpClientTransport(opts, (null: Microsoft.Extensions.Logging.ILoggerFactory))
  McpClient.CreateAsync(transport, null, null, CancellationToken.None)

let private callTool (client: McpClient) (name: string) (args: (string * obj) list) : Task<string> =
  task {
    use cts = new CancellationTokenSource(TestTimeouts.toolCall)
    let! result = client.CallToolAsync(name, readOnlyDict args, null, null, cts.Token)
    return textOf result
  }

let private evalIn (client: McpClient) (sessionId: string) (code: string) : Task<string> =
  callTool client "send_fsharp_code" [ "agentName", box "warmup-open-gate"; "code", box code; "working_directory", box fixtureDir; "session_id", box sessionId ]

let private readySessionIdOf (http: Net.Http.HttpClient) : Task<string> =
  task {
    let! _, body = Http.getJson http "/api/sessions"
    use doc = JsonDocument.Parse body
    let expectedDir = Http.normalizeDir fixtureDir
    let sessions = doc.RootElement.GetProperty("sessions")
    let ready =
      sessions.EnumerateArray()
      |> Seq.tryFind (fun s ->
        s.GetProperty("status").GetString() = "Ready"
        && Http.normalizeDir (s.GetProperty("workingDirectory").GetString()) = expectedDir)
    return
      match ready with
      | Some s -> s.GetProperty("id").GetString()
      | None -> failwithf "no Ready session for the fixture directory %s. Sessions: %s" fixtureDir body
  }

/// The LATEST warmup context for the session, read from the SSE replay frame
/// a fresh connection receives (`warmup_context_snapshot`, the frame carrying
/// `context.failedOpens` / `context.namespacesOpened`). Returns the frame
/// text; callers assert on its parsed fields.
let private warmupSnapshotFrame (http: Net.Http.HttpClient) (sessionId: string) : Task<string> =
  task {
    use cts = new CancellationTokenSource(TestTimeouts.buildConfirmation)
    use request =
      new Net.Http.HttpRequestMessage(
        Net.Http.HttpMethod.Get,
        "/events?sessionId=" + Uri.EscapeDataString sessionId)
    let! response =
      http.SendAsync(request, Net.Http.HttpCompletionOption.ResponseHeadersRead, cts.Token)
    response.EnsureSuccessStatusCode() |> ignore
    let! stream = response.Content.ReadAsStreamAsync(cts.Token)
    use reader = new StreamReader(stream)
    let mutable frame = ""
    while frame = "" do
      let! line = reader.ReadLineAsync(cts.Token)
      match line with
      | null -> frame <- "STREAM-CLOSED"
      | line when line.Contains "warmup_context_snapshot" -> frame <- line
      | _ -> ()
    return frame
  }

let private expectCleanWarmup (phase: string) (sessionId: string) (frame: string) =
  let json =
    match frame.IndexOf '{' with
    | -1 -> failwithf "no JSON in warmup snapshot frame (%s): %s" phase frame
    | i -> frame.Substring(i)
  use doc = JsonDocument.Parse json
  // Freshness: the frame must be THIS session's snapshot, not a replayed
  // context for some other session the daemon also holds.
  match doc.RootElement.TryGetProperty "sessionId" with
  | true, sid ->
    sid.GetString()
    |> Expect.equal (sprintf "%s: warmup snapshot belongs to the fixture session" phase) sessionId
  | false, _ ->
    failwithf "%s: warmup snapshot frame carries no sessionId; freshness cannot be proven. Frame: %s" phase frame
  let context = doc.RootElement.GetProperty "context"
  let failed =
    [ for f in context.GetProperty("failedOpens").EnumerateArray() -> f.GetProperty("name").GetString() ]
  failed
  |> Expect.isEmpty (sprintf "%s: warmup must report no failed opens. Frame: %s" phase frame)
  let opened =
    [ for o in context.GetProperty("namespacesOpened").EnumerateArray() -> o.GetProperty("name").GetString() ]
  opened

let private expectEval (phase: string) (answer: string) (expected: string) =
  match answer.Contains expected && not (answer.Contains "Evaluation failed") with
  | true -> ()
  | false -> failwithf "%s: expected the REPL answer to contain '%s' without failing. Answer: %s" phase expected answer

/// Poll an eval until the session answers with the expected value. Used after
/// a hard reset, where the first evals land while the worker re-warms.
let private awaitEvalContains (client: McpClient) (sessionId: string) (code: string) (expected: string) : Task<string> =
  let last = ref ""
  await TestTimeouts.buildConfirmation
    (fun () -> sprintf "the REPL answer to %s to contain %s. Last answer: %s" code expected last.Value)
    (fun () -> task {
      let! answer = evalIn client sessionId code
      last.Value <- answer
      let good = answer.Contains expected && not (answer.Contains "Evaluation failed")
      return if good then Ok(Some answer) else Ok None })

let private body (client: McpClient) (http: Net.Http.HttpClient) (editedGlobalShared: string) : Task<unit> =
  task {
    // Cold: no cached plan exists (gate() deleted fixture/.SageFs); discovery
    // runs against the freshly built fixture assembly.
    let! _ =
      callTool client "create_project_session" [ "project", box fixtureProject; "working_directory", box fixtureDir ]
    let! ready, sessionsBody = Http.waitForReadySession http fixtureDir LiveTestingBudgets.baselineRun
    ready |> Expect.isTrue (sprintf "cold fixture session reaches Ready. Sessions: %s" sessionsBody)
    let! sessionId = readySessionIdOf http

    let! coldFrame = warmupSnapshotFrame http sessionId
    let coldOpened = expectCleanWarmup "cold warmup" sessionId coldFrame
    coldOpened
    |> Expect.contains "cold warmup opened the accessible global module by bare name" "SharedGlobal"
    coldOpened
    |> Expect.contains "cold warmup opened the unique public namespaced module" "PublicHelper"

    // Accessible shapes resolve in the REPL with their members unqualified,
    // under the compiler's own resolution — the oracle for every "kept" above.
    let! shared = evalIn client sessionId "let probeShared41 = sharedValue;;"
    expectEval "global module sharing a bare name with an internal one" shared "41"
    let! helper = evalIn client sessionId "let probeHelper = helperValue;;"
    expectEval "public namespaced sibling opened bare" helper "helped"
    let! auto = evalIn client sessionId "let probeAuto = autoValue;;"
    expectEval "AutoOpen module members arrive via its namespace" auto "99"
    let! qualified = evalIn client sessionId "let probeQualified = QualifiedOnly.qualifiedValue;;"
    expectEval "RequireQualifiedAccess module is usable qualified (and was never opened)" qualified "1234"
    let! ambA = evalIn client sessionId "let probeAmbA = AmbOne.AmbShared.aValue;;"
    expectEval "ambiguous-bare module AmbOne reachable qualified" ambA "probeAmbA: int = 1"
    let! ambB = evalIn client sessionId "let probeAmbB = AmbTwo.AmbShared.bValue;;"
    expectEval "ambiguous-bare module AmbTwo reachable qualified" ambB "probeAmbB: int = 2"
    let! nested = evalIn client sessionId "let probeNested = NestedOuter.InnerPublic.innerValue;;"
    expectEval "nested public module reachable fully qualified" nested "probeNested: int = 30"
    let! deepQualified = evalIn client sessionId "let probeDeep = FixtureNs.Deep.DeepPublic.deepPublicValue;;"
    expectEval "depth-2 public module reachable qualified (its bare open dropped: enclosing namespace never opened)" deepQualified "deep-public"
    // The BARE depth-2 open dropped (EnclosingNamespaceNotOpened), but the
    // relative accessible open `open Deep.DeepPublic` in Users.fs replays and
    // resolves once the root namespace FixtureNs is opened — so the member
    // IS in scope through that kept relative form.
    let! deepBare = evalIn client sessionId "let probeDeepRel = deepPublicValue;;"
    expectEval "kept relative accessible open brings the depth-2 member into scope" deepBare "deep-public"
    let! clashQualified = evalIn client sessionId "let probeClashNs = FixtureNs.ClashMod.clashNsValue;;"
    expectEval "public namespaced clash module reachable qualified" clashQualified "ns-clash"
    let! clashGlobalBare = evalIn client sessionId "let probeClashGlobal = clashGlobalValue;;"
    clashGlobalBare
    |> Expect.stringContains "ambiguous bare ClashMod was not opened, so neither namesake's members are in scope bare" "is not defined"
    List.contains "ClashMod" coldOpened
    |> Expect.isFalse "ambiguous bare ClashMod must not appear among the opened names"
    let! pi = evalIn client sessionId "let probePi = PI;;"
    expectEval "open type System.Math replayed verbatim brings PI into scope" pi "3.1415"

    // The internal module is genuinely inaccessible: the compiler refuses it
    // and that refusal stays visible — and the session keeps working after it.
    let! secret = evalIn client sessionId "let probeSecret = FixtureNs.SecretWire.secretValue;;"
    secret
    |> Expect.stringContains "internal module access fails with the compiler's own refusal, not a suppressed error" "not accessible from this code location"
    let! afterSecret = evalIn client sessionId "let probeStillAlive = sharedValue + 1;;"
    expectEval "session usable after the refused internal access" afterSecret "42"

    // Hard reset: warmup replays again and the outcome is the same.
    let! _ =
      callTool client "hard_reset_fsi_session" [ "rebuild", box false; "session_id", box sessionId; "working_directory", box fixtureDir ]
    let! afterReset = awaitEvalContains client sessionId "let probeAfterReset = sharedValue;;" "41"
    afterReset |> Expect.stringContains "after hard reset the global module is opened again" "41"
    let! resetFrame = warmupSnapshotFrame http sessionId
    expectCleanWarmup "warmup after hard reset" sessionId resetFrame |> ignore

    // Cached: stop the session and recreate it; the on-disk warmup plan in
    // fixture/.SageFs (written by the cold pass) is served.
    let! _ = callTool client "stop_session" [ "session_id", box sessionId ]
    let! _ =
      callTool client "create_project_session" [ "project", box fixtureProject; "working_directory", box fixtureDir ]
    let! ready2, sessionsBody2 = Http.waitForReadySession http fixtureDir LiveTestingBudgets.baselineRun
    ready2 |> Expect.isTrue (sprintf "recreated fixture session reaches Ready. Sessions: %s" sessionsBody2)
    let! sessionId2 = readySessionIdOf http
    let! cachedFrame = warmupSnapshotFrame http sessionId2
    expectCleanWarmup "cached warmup" sessionId2 cachedFrame |> ignore
    let! cached = evalIn client sessionId2 "let probeCached = sharedValue;;"
    expectEval "cached warmup still opens the global module" cached "41"

    // Source change: the fingerprint moves, discovery reruns against the
    // rebuilt assembly, and the new value is what the REPL sees. The daemon's
    // watcher is live during this phase, so a watcher-triggered rebuild may
    // be the actor that surfaces 43 rather than the hard reset below; the
    // asserted invariant is the end state (43 visible, clean warmup), not
    // which mechanism got there.
    File.WriteAllText(globalSharedPath, editedGlobalShared, Http.utf8NoBom)
    Http.runProcessExpectSuccess "dotnet" fixtureDir [ "build"; fixtureProject; "--nologo"; "-v:q" ]
    let! _ =
      callTool client "hard_reset_fsi_session" [ "rebuild", box false; "session_id", box sessionId2; "working_directory", box fixtureDir ]
    let! afterSourceChange = awaitEvalContains client sessionId2 "let probeChanged = sharedValue;;" "43"
    afterSourceChange
    |> Expect.stringContains "after a source change and rebuild the session sees the new value" "43"
    let! changedFrame = warmupSnapshotFrame http sessionId2
    expectCleanWarmup "warmup after source change" sessionId2 changedFrame |> ignore
  }

let private gate () : Task<unit> =
  task {
    // Canonicalize to baseline first: a previous run killed mid-source-change
    // leaves the fixture at 43, and asserting the baseline would then fail
    // every later run permanently. Restoring is idempotent either way.
    let asRead = File.ReadAllText globalSharedPath
    let originalGlobalShared = asRead.Replace("let sharedValue = 43", "let sharedValue = 41")
    File.WriteAllText(globalSharedPath, originalGlobalShared, Http.utf8NoBom)
    (originalGlobalShared.Contains "let sharedValue = 41")
    |> Expect.isTrue "the fixture's global value is at its baseline after canonicalization"
    let editedGlobalShared = originalGlobalShared.Replace("let sharedValue = 41", "let sharedValue = 43")
    (editedGlobalShared <> originalGlobalShared)
    |> Expect.isTrue "the source-change edit changes the fixture"

    // Cold start: no cached warmup plan may exist for the first pass.
    match Directory.Exists cacheDir with
    | true -> Directory.Delete(cacheDir, true)
    | false -> ()

    Http.runProcessExpectSuccess "dotnet" fixtureDir [ "build"; fixtureProject; "--nologo"; "-v:q" ]
    let port = Http.reserveLoopbackPort ()
    let! proc, http = Http.startDaemonWithArgs port fixtureDir [ "--no-resume" ]
    let! client = connect port
    // Observe the outcome without a try/finally in the computation expression (see McpToolOutcomeTests for why).
    let! outcome =
      (body client http editedGlobalShared)
        .ContinueWith(fun (t: Task<unit>) ->
          match t.IsFaulted with
          | true -> Error (t.Exception :> exn)
          | false -> Ok ())
    try (client :> IAsyncDisposable).DisposeAsync() |> ignore with _ -> ()
    http.Dispose()
    // Kill the daemon BEFORE restoring the fixture source, so its watcher
    // cannot observe the restore and rebuild against a half-cleaned tree.
    Http.killDaemon proc
    File.WriteAllText(globalSharedPath, originalGlobalShared, Http.utf8NoBom)
    // The restore rebuild is part of the gate, not best-effort: a failed
    // rebuild here would leave the fixture dll built from the edited source.
    let rebuildOutcome =
      try
        Http.runProcessExpectSuccess "dotnet" fixtureDir [ "build"; fixtureProject; "--nologo"; "-v:q" ]
        Ok ()
      with ex -> Error ex
    match outcome, rebuildOutcome with
    | Error e, _ -> raise e
    | Ok (), Error e -> raise e
    | Ok (), Ok () -> ()
  }

[<Tests>]
let warmupOpenReplayIntegrationTests =
  // Waits on a live worker, so it joins the group those suites share and never overlaps another one.
  testSequencedGroup LiveTestingWorkerSuites.groupName <|
    Integration.hostList "Warmup open replay (scoped module visibility)" [
      testTask "WHY — valid F# projects initialize regardless of module visibility organization: internal/namespaced/nested/RQ/ambiguous bare opens never replay into FSI failures, accessible ones resolve, and the session stays usable" {
        do! gate ()
      }
    ]
