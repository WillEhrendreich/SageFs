/// The daemon keeps the last thing a worker said a save did. The wire shape is the
/// worker's (`DevReloadEvent.payloadJson`, built from a `ReloadOutcome` by
/// `ReloadBroadcast`), the reading side is `SessionReload.ofPayloadJson`, and they
/// are compiled in different places on purpose, so these tests are the contract
/// between them: every outcome a worker can produce reads back as what it was.
module SageFs.Tests.SessionReloadTests

open System
open Expecto
open Expecto.Flip
open FsCheck
open SageFs
open SageFs.Features
open SageFs.Features.ReloadOutcome

/// The worker's outcome type. The module and the type share a name, so this says which.
type private Outcome = SageFs.Features.ReloadOutcome.ReloadOutcome

let private kept : KeptValue = { Binding = "Counter.count"; KeptValue = "41"; NewInitializer = "0" }

/// One real outcome of every case, with the reasons a worker would give.
let private everyOutcome : (ReloadCase * Outcome) list =
  [ ReloadCase.Patched, Outcome.Patched (3, 5)
    ReloadCase.PatchPending, Outcome.PatchPending (3, 5, [])
    ReloadCase.NeverEntered, Outcome.NeverEntered ("Ticker.renderLine", [], 2, 5, [])
    ReloadCase.Restarted, Outcome.Restarted [ RestartReason.NewDeclaration "Ticker.extra" ]
    ReloadCase.NoEffect, Outcome.NoEffect (4, [ RestartReason.SignatureChanged "Ticker.renderLine" ])
    ReloadCase.RestartRequired, Outcome.RestartRequired [ RestartReason.StartupComputedValue "Program.routes" ]
    ReloadCase.CompileFailed, Outcome.CompileFailed "Ticker.fs(12,3): error FS0039"
    ReloadCase.EvalFailed, Outcome.EvalFailed (EvalFault.InternalFault ("ArgumentOutOfRangeException", "chunkLength"))
    ReloadCase.KeptLiveState, Outcome.KeptLiveState (1, 2, kept, [])
    ReloadCase.CompilerBusy, Outcome.CompilerBusy ("Ticker.fs", TestTimeouts.patchOutcome)
    ReloadCase.EvalTimedOut, Outcome.EvalTimedOut ("Ticker.fs", TestTimeouts.patchOutcome)
    ReloadCase.Unchanged, Outcome.Unchanged "Ticker.fs"
    ReloadCase.NotWatched, Outcome.NotWatched "Ticker.fs"
    ReloadCase.WatcherOverflow, Outcome.WatcherOverflow "/src/Ticker" ]

[<Tests>]
let tests =
  testList "SessionReload" [
    testCase "WHY — every outcome a worker can produce reads back as the same case with the same facts" <| fun _ ->
      for expectedCase, outcome in everyOutcome do
        let event = ReloadBroadcast.eventOf outcome
        let report = DevReload.DevReloadEvent.report event
        match SessionReload.ofPayloadJson (DevReload.DevReloadEvent.payloadJson event) with
        | Result.Ok (SessionReload.Finished facts) ->
          facts.Case |> Expect.equal (sprintf "%A: the case" expectedCase) expectedCase
          facts.Patched |> Expect.equal (sprintf "%A: patched" expectedCase) report.Patched
          facts.Considered |> Expect.equal (sprintf "%A: considered" expectedCase) report.Considered
          facts.Message |> Expect.equal (sprintf "%A: the worker's own wording" expectedCase) report.Message
          facts.SuggestedAction |> Expect.equal (sprintf "%A: the remedy" expectedCase) report.SuggestedAction
          // The round trip's real hole, and nothing here checked it. `toWire` never WROTE
          // `declarations` while `ofPayloadJson` read it back, so a client asking "what did you
          // patch" got an empty list for every reload — and the suite was green throughout, because
          // the identity being asserted stopped short of the field that was being dropped.
          // (`Kept` is NOT here: it lives on the OUTCOME, as `KeptLiveState`, not on `ReloadFacts`,
          // so there was no such field to lose and the report claiming one was wrong on that half.)
          facts.Declarations
          |> Expect.equal (sprintf "%A: which declarations the reload patched" expectedCase) report.Declarations
        | other -> failtestf "%A did not read back as a finished reload: %A" expectedCase other

    testCase "WHY — the token the parser reads is the token the worker writes, for every case" <| fun _ ->
      for expectedCase, outcome in everyOutcome do
        (DevReload.DevReloadEvent.report (ReloadBroadcast.eventOf outcome)).Outcome
        |> Expect.equal (sprintf "%A" expectedCase) (ReloadCase.token expectedCase)
      ReloadCase.all |> List.map ReloadCase.token |> List.distinct |> List.length
      |> Expect.equal "one token per case" ReloadCase.all.Length

    testCase "WHY — a save that is still compiling reads as compiling, with the file when there is one" <| fun _ ->
      SessionReload.ofPayloadJson (DevReload.DevReloadEvent.payloadJson (DevReload.Compiling (Some "/src/Ticker.fs")))
      |> Expect.equal "with the file" (Result.Ok (SessionReload.Compiling (Some "/src/Ticker.fs")))
      SessionReload.ofPayloadJson (DevReload.DevReloadEvent.payloadJson (DevReload.Compiling None))
      |> Expect.equal "without" (Result.Ok (SessionReload.Compiling None))

    testCase "WHY — before any save has resolved the worker says none, and that is its own case, not a success" <| fun _ ->
      SessionReload.ofPayloadJson """{"type":"none"}""" |> Expect.equal "none" (Result.Ok SessionReload.NoReloadYet)

    testCase "WHY — a payload that is not what a worker sends is an error that says why, never silently dropped" <| fun _ ->
      let isNotJson = function ReloadPayloadError.NotJson _ -> true | _ -> false
      for payload, expected in
        [ "not json at all", isNotJson
          """{"type":"mystery"}""", (fun e -> e = ReloadPayloadError.UnknownEventType "mystery")
          """{"type":"patched"}""", (fun e -> e = ReloadPayloadError.NoOutcome)
          """{"type":"patched","outcome":"Exploded"}""", (fun e -> e = ReloadPayloadError.UnknownOutcome "Exploded")
          "", isNotJson ] do
        match SessionReload.ofPayloadJson payload with
        | Result.Ok parsed -> failtestf "%s should not parse, got %A" payload parsed
        | Result.Error error ->
          expected error |> Expect.isTrue (sprintf "%s is refused for the right reason, not %A" payload error)
          ReloadPayloadError.describe error |> String.IsNullOrWhiteSpace |> Expect.isFalse (sprintf "%s: the description says why" payload)

    // Every terminal report a worker can send reads back as a finished reload carrying the worker's own
    // words, including the saves that never reached a patch outcome (compiler busy, eval timed out,
    // unchanged, watcher overflow). A client waiting on a terminal verdict always gets one.
    testCase "WHY — busy, timed-out, unchanged and overflow saves read back as their own finished cases with the worker's message" <| fun _ ->
      let readsBack (outcome: Outcome) =
        match SessionReload.ofPayloadJson (DevReload.DevReloadEvent.payloadJson (ReloadBroadcast.eventOf outcome)) with
        | Result.Ok (SessionReload.Finished facts) -> facts
        | other -> failtestf "did not read back as a finished reload: %A" other
      let busy = readsBack (Outcome.CompilerBusy ("Ticker.fs", TestTimeouts.patchOutcome))
      busy.Case |> Expect.equal "busy case" ReloadCase.CompilerBusy
      busy.Message |> Expect.stringContains "busy wording survives" "was not compiled"
      busy.SuggestedAction |> Expect.stringContains "busy remedy survives" "Save again"
      let timedOut = readsBack (Outcome.EvalTimedOut ("Ticker.fs", TestTimeouts.patchOutcome))
      timedOut.Case |> Expect.equal "timed out case" ReloadCase.EvalTimedOut
      timedOut.Message |> Expect.stringContains "timed out wording survives" "did not finish compiling"
      let unchangedFacts = readsBack (Outcome.Unchanged "Ticker.fs")
      unchangedFacts.Case |> Expect.equal "unchanged case" ReloadCase.Unchanged
      unchangedFacts.Message |> Expect.stringContains "unchanged wording survives" "no declaration changed"
      let overflow = readsBack (Outcome.WatcherOverflow "/src/Ticker")
      overflow.Case |> Expect.equal "overflow case" ReloadCase.WatcherOverflow
      overflow.Message |> Expect.stringContains "overflow wording survives" "overflowed"

    testCase "WHY — an unknown wire outcome becomes an explicit protocol failure, never a silent drop" <| fun _ ->
      match SessionReload.protocolFailureOf (ReloadPayloadError.UnknownOutcome "Exploded") with
      | SessionReload.Finished facts ->
        facts.Case |> Expect.equal "the case" ReloadCase.EvalFailed
        facts.Message |> Expect.stringContains "the failure names itself" "unknown reload outcome 'Exploded'"
        facts.SuggestedAction |> Expect.stringContains "the remedy names the restart" "Restart the session"
      | other -> failtestf "a protocol failure is a finished reload, got %A" other

    testCase "WHY — the relay posts and triggers a readable report as itself, and an unreadable one as its protocol failure" <| fun _ ->
      let posted = ResizeArray<SessionReload>()
      let triggered = ResizeArray<SessionReload>()
      let warned = ResizeArray<ReloadPayloadError>()
      let relay payload = SessionReload.relay payload posted.Add triggered.Add warned.Add
      relay """{"type":"patched","outcome":"Patched","patched":1,"considered":2}"""
      posted |> Seq.toList
      |> Expect.equal "a readable report posts as itself" [ SessionReload.Finished { Case = ReloadCase.Patched; Patched = 1; Considered = 2; Message = ""; SuggestedAction = ""; Mechanism = SageFs.Features.ReloadOutcome.PatchMechanism.NoPatch; Declarations = []; Callers = SageFs.Features.CallerState.CallersState.CallersNotReported } ]
      relay """{"type":"patched","outcome":"Exploded"}"""
      match posted |> Seq.toList with
      | [ _; SessionReload.Finished failure ] ->
        failure.Case |> Expect.equal "the failure case" ReloadCase.EvalFailed
        failure.Message |> Expect.stringContains "the failure names the break" "unknown reload outcome 'Exploded'"
      | other -> failtestf "the relay posted %A" other
      triggered |> Seq.toList |> Expect.equal "every post triggers" (posted |> Seq.toList)
      warned |> Seq.toList
      |> Expect.equal "the unreadable report warned once" [ ReloadPayloadError.UnknownOutcome "Exploded" ]

    testProperty "WHY — whatever the message says (quotes, newlines, unicode), it survives the wire exactly" <| fun (message: string) ->
      let text = match message with null -> "" | m -> m
      let report : DevReload.ReloadReport =
        { DevReload.ReloadReport.none with Outcome = "Patched"; Patched = 2; Considered = 3; Message = text; SuggestedAction = text }
      match SessionReload.ofPayloadJson (DevReload.DevReloadEvent.payloadJson (DevReload.Patched report)) with
      | Result.Ok (SessionReload.Finished facts) -> facts.Message = text && facts.SuggestedAction = text && facts.Patched = 2
      | _ -> false

    testCase "WHY — how a patch reached the process travels the wire as a closed set, and a spelling nobody knows is no mechanism" <| fun _ ->
      let mechanismOf (payload: string) =
        match SessionReload.ofPayloadJson payload with
        | Result.Ok (SessionReload.Finished facts) -> facts.Mechanism
        | other -> failtestf "should parse: %A" other
      mechanismOf """{"type":"pending","outcome":"PatchPending","mechanism":"metadata-delta"}"""
      |> Expect.equal "a delta" SageFs.Features.ReloadOutcome.PatchMechanism.MetadataDelta
      mechanismOf """{"type":"patched","outcome":"Patched","mechanism":"detour"}"""
      |> Expect.equal "a detour" SageFs.Features.ReloadOutcome.PatchMechanism.Detour
      mechanismOf """{"type":"restarted","outcome":"Restarted"}"""
      |> Expect.equal "a restart names none" SageFs.Features.ReloadOutcome.PatchMechanism.NoPatch
      mechanismOf """{"type":"patched","outcome":"Patched","mechanism":"telepathy"}"""
      |> Expect.equal "an unknown spelling is none, never a wrong one" SageFs.Features.ReloadOutcome.PatchMechanism.NoPatch
      let facts : ReloadFacts = { Case = ReloadCase.Patched; Patched = 1; Considered = 1; Message = "m"; SuggestedAction = ""; Mechanism = SageFs.Features.ReloadOutcome.PatchMechanism.MetadataDelta; Declarations = []; Callers = SageFs.Features.CallerState.CallersState.CallersCurrent }
      let wire = System.Text.Json.JsonSerializer.Serialize(SessionReload.toWire (SessionReload.Finished facts))
      wire |> Expect.stringContains "the daemon's own object says it" "\"mechanism\":\"metadata-delta\""

    testCase "WHY — describe says what a save did, and says so when nothing has been saved" <| fun _ ->
      SessionReload.describe SessionReload.NoReloadYet |> Expect.stringContains "nothing saved" "No hot reload yet"
      SessionReload.describe (SessionReload.Compiling (Some "/src/Ticker.fs")) |> Expect.stringContains "names the file" "Ticker.fs"
      let facts : ReloadFacts = { Case = ReloadCase.RestartRequired; Patched = 0; Considered = 1; Message = "restart the app to apply this"; SuggestedAction = "restart"; Mechanism = SageFs.Features.ReloadOutcome.PatchMechanism.NoPatch; Declarations = []; Callers = SageFs.Features.CallerState.CallersState.CallersCurrent }
      SessionReload.describe (SessionReload.Finished facts) |> Expect.equal "the worker's wording" "restart the app to apply this"
  ]
