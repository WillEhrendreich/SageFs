module SageFs.Tests.EnvCheckTests

open System
open System.Diagnostics
open System.IO
open System.Net
open System.Net.Sockets
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open FsCheck
open FsCheck.FSharp

// ── Helpers ───────────────────────────────────────────────────────────────────

let private allPass results =
  results
  |> List.forall (fun (r: EnvCheck.CheckResult) -> r.Status = EnvCheck.Status.Pass)

let private anyFail results =
  results
  |> List.exists (fun (r: EnvCheck.CheckResult) -> r.Status = EnvCheck.Status.Fail)

let private anyWarn results =
  results
  |> List.exists (fun (r: EnvCheck.CheckResult) -> r.Status = EnvCheck.Status.Warn)

let private authoritySession id workingDirectory status : EnvCheck.SessionAuthoritySession =
  { Id = id
    WorkingDirectory = workingDirectory
    Status = status }

let private sessionAuthorityTargetDir () =
  Path.Combine(Path.GetTempPath(), "sagefs-session-authority", "target")

let private normalizedSessionVariant (path: string) =
  let parent = Path.GetDirectoryName path
  let leaf = Path.GetFileName path
  Path.Combine(parent, ".", leaf).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
  + string Path.DirectorySeparatorChar

/// A loopback port the test tier has reserved for this test (TestPorts, not a port-0 bind the architecture rule forbids).
let private reservedPort () = fst (SageFs.Tests.TestInfrastructure.TestPorts.reservePair ())

/// Bind a TCP listener so isPortFree returns false for that port.
let private withBoundPort (action: int -> unit) =
  let port = reservedPort ()
  let l = new TcpListener(IPAddress.Loopback, port)
  l.Start()
  try
    action port
  finally
    l.Stop()

let private runProcess (psi: ProcessStartInfo) : Task<int * string * string> =
  Async.StartAsTask(async {
    SageFs.Tests.TestInfrastructure.SpawnEnvironment.apply psi
    use proc = Process.Start psi
    let! stdout = proc.StandardOutput.ReadToEndAsync() |> Async.AwaitTask
    let! stderr = proc.StandardError.ReadToEndAsync() |> Async.AwaitTask
    do! proc.WaitForExitAsync() |> Async.AwaitTask
    return proc.ExitCode, stdout, stderr
  })

// ── isPortFree ────────────────────────────────────────────────────────────────

[<Tests>]
let portFreeTests =
  testList "EnvCheck.isPortFree" [
    test "returns true for an unbound ephemeral port" {
      let port = reservedPort ()
      EnvCheck.isPortFree port
      |> Expect.isTrue "recently-released port should be free"
    }

    test "returns false when port is in use" {
      withBoundPort (fun port ->
        EnvCheck.isPortFree port
        |> Expect.isFalse "bound port should not be free")
    }
  ]

// ── findFsproj ────────────────────────────────────────────────────────────────

[<Tests>]
let findFsprojTests =
  testList "EnvCheck.findFsproj" [
    test "returns empty list for empty directory" {
      let dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
      Directory.CreateDirectory(dir) |> ignore
      try
        EnvCheck.findFsproj dir
        |> Expect.equal "empty dir should have no fsproj files" []
      finally
        Directory.Delete(dir, true)
    }

    test "finds .fsproj files in directory" {
      let dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
      Directory.CreateDirectory(dir) |> ignore
      try
        File.WriteAllText(Path.Combine(dir, "MyProject.fsproj"), "<Project/>")
        let found = EnvCheck.findFsproj dir
        found.Length |> Expect.equal "should find 1 fsproj" 1
        found.[0] |> Path.GetFileName |> Expect.equal "file name" "MyProject.fsproj"
      finally
        Directory.Delete(dir, true)
    }

    test "does not recurse into subdirectories" {
      let dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
      let sub = Path.Combine(dir, "sub")
      Directory.CreateDirectory(sub) |> ignore
      try
        File.WriteAllText(Path.Combine(sub, "Nested.fsproj"), "<Project/>")
        EnvCheck.findFsproj dir
        |> Expect.equal "should not recurse" []
      finally
        Directory.Delete(dir, true)
    }
  ]

// ── checkFsproj ───────────────────────────────────────────────────────────────

[<Tests>]
let checkFsprojTests =
  testList "EnvCheck.checkFsproj" [
    test "Pass when .fsproj is present" {
      let dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
      Directory.CreateDirectory(dir) |> ignore
      try
        File.WriteAllText(Path.Combine(dir, "App.fsproj"), "<Project/>")
        let r = EnvCheck.checkFsproj dir
        r.Status |> Expect.equal "should be Pass" EnvCheck.Status.Pass
        r.Detail |> Expect.stringContains "detail should mention found" "found"
      finally
        Directory.Delete(dir, true)
    }

    test "Warn when no .fsproj in dir" {
      let dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
      Directory.CreateDirectory(dir) |> ignore
      try
        let r = EnvCheck.checkFsproj dir
        r.Status |> Expect.equal "should be Warn" EnvCheck.Status.Warn
        r.Hint   |> Expect.isSome "should have a hint"
      finally
        Directory.Delete(dir, true)
    }
  ]

// ── checkPort ─────────────────────────────────────────────────────────────────

[<Tests>]
let checkPortTests =
  testList "EnvCheck.checkPort" [
    test "Pass when port is free" {
      let port = reservedPort ()
      let r = EnvCheck.checkPort "test port" port
      r.Status |> Expect.equal "should be Pass" EnvCheck.Status.Pass
    }

    test "Fail when port is occupied" {
      withBoundPort (fun port ->
        let r = EnvCheck.checkPort "test port" port
        r.Status |> Expect.equal "should be Fail" EnvCheck.Status.Fail
        r.Hint   |> Expect.isSome "should have a hint")
    }

    test "Label is included in result" {
      let port = reservedPort ()
      let r = EnvCheck.checkPort "MCP port" port
      r.Label |> Expect.equal "label preserved" "MCP port"
    }

    test "WHY — a port in use gets the one shared advice, which names only flags the binary accepts" {
      withBoundPort (fun port ->
        let r = EnvCheck.checkPort "test port" port
        r.Hint |> Expect.equal "the shared sentence" (Some (SageFs.SageFsConfig.portInUseAdvice port))
        let advice = SageFs.SageFsConfig.portInUseAdvice port
        (advice.Contains "--dash-port") |> Expect.isFalse "--dash-port does not exist"
        advice |> Expect.stringContains "names the environment variable for a daemon to keep" "SAGEFS_MCP_PORT="
        advice |> Expect.stringContains "a throwaway port carries the --ttl the ownership gate asks for" "--mcp-port <port> --ttl 8h")
    }

    test "WHY — the throwaway command the advice names passes the ownership gate a bare --mcp-port is refused by" {
      let throwaway = [ "--mcp-port"; "47700"; "--ttl"; "8h" ]
      match SageFs.DaemonOwnership.Ownership.parse throwaway with
      | Ok ownership ->
        Program.decideCustomPortOwnership 37749 47700 ownership
        |> Expect.equal "allowed" Program.CustomPortOwnershipDecision.Allowed
      | Error errors -> failtestf "the advised flags do not parse: %A" errors
    }

    test "WHY — every daemon example in the help starts: a custom port always carries an owner or a ttl" {
      for (words, _) in Program.helpExamples do
        let args = Array.ofList words
        match Program.CliCommand.parse args with
        | Program.CliCommand.Daemon _ ->
          match SageFs.DaemonOwnership.Ownership.parse words with
          | Ok ownership ->
            let port = SageFs.DaemonPort.resolveWith 37749 words
            match Program.decideCustomPortOwnership 37749 port ownership with
            | Program.CustomPortOwnershipDecision.Allowed -> ()
            | Program.CustomPortOwnershipDecision.Refused why -> failtestf "the help example %A is refused: %s" words why
          | Error errors -> failtestf "the help example %A has flags that do not parse: %A" words errors
        | Program.CliCommand.UnknownCommand word -> failtestf "the help example %A names an unknown word %s" words word
        | _ -> ()
    }
  ]

// ── checkDotnetSdk (fake `dotnet --list-sdks` output) ─────────────────────────

let private repoRequirement : EnvCheck.SdkRequirement =
  { Version = "11.0.100-preview.7"
    RollForward = "latestMinor"
    AllowPrerelease = true }

let private sdkLine version = sprintf "%s [C:\\Program Files\\dotnet\\sdk]" version

[<Tests>]
let dotnetSdkTests =
  testList "EnvCheck.checkDotnetSdk" [
    test "parses a `dotnet --list-sdks` line into its version" {
      EnvCheck.tryParseSdkListLine (sdkLine "11.0.100-preview.7.26381.103")
      |> Expect.equal "version extracted before the bracket path" (Some "11.0.100-preview.7.26381.103")
    }

    test "passes when the pinned SDK is installed" {
      let result =
        EnvCheck.sdkCheckFromInputs
          (Some repoRequirement)
          None
          [ sdkLine "11.0.100-preview.7.26381.103" ]
      result.Status |> Expect.equal "installed pin should pass" EnvCheck.Status.Pass
      result.Detail |> Expect.stringContains "detail should cite the installed SDK" "11.0.100-preview.7.26381.103"
      result.Detail |> Expect.stringContains "detail should cite global.json" "global.json"
    }

    test "passes when a newer SDK in the same major satisfies latestMinor" {
      let result =
        EnvCheck.sdkCheckFromInputs
          (Some repoRequirement)
          None
          [ sdkLine "11.0.200" ]
      result.Status |> Expect.equal "11.0.200 satisfies a latestMinor 11.0.100 pin" EnvCheck.Status.Pass
    }

    test "fails when only a lower-major SDK is installed" {
      let result =
        EnvCheck.sdkCheckFromInputs
          (Some repoRequirement)
          None
          [ sdkLine "10.0.204" ]
      result.Status |> Expect.equal "10.0.x must not satisfy an 11.0 latestMinor pin" EnvCheck.Status.Fail
      match result.Hint with
      | Some hint ->
        hint |> Expect.stringContains "hint must name the exact SDK to install" "11.0.100-preview.7"
        hint |> Expect.stringContains "hint should point at the .NET 11 downloads" "download/dotnet/11.0"
      | None -> failtest "missing SDK should carry install guidance"
    }

    test "latestMinor does not roll forward into a higher major" {
      let result =
        EnvCheck.sdkCheckFromInputs
          (Some repoRequirement)
          None
          [ sdkLine "12.0.100" ]
      result.Status |> Expect.equal "12.0.x is outside latestMinor" EnvCheck.Status.Fail
    }

    test "allowPrerelease=false excludes prerelease SDKs" {
      let req : EnvCheck.SdkRequirement =
        { Version = "11.0.200"; RollForward = "latestMinor"; AllowPrerelease = false }
      let withOnlyPrerelease =
        EnvCheck.sdkCheckFromInputs (Some req) None [ sdkLine "11.0.100-preview.7.26381.103" ]
      withOnlyPrerelease.Status |> Expect.equal "prerelease SDK must be excluded" EnvCheck.Status.Fail
      let withStable =
        EnvCheck.sdkCheckFromInputs (Some req) None [ sdkLine "11.0.200" ]
      withStable.Status |> Expect.equal "stable SDK satisfies the pin" EnvCheck.Status.Pass
    }

    test "fails when the selected SDK cannot build the project's target framework" {
      let result =
        EnvCheck.sdkCheckFromInputs (Some repoRequirement) (Some 12) [ sdkLine "11.0.100-preview.7.26381.103" ]
      result.Status |> Expect.equal "SDK 11 cannot build a net12.0 project" EnvCheck.Status.Fail
      match result.Hint with
      | Some hint -> hint |> Expect.stringContains "hint should say which SDK to install" "12"
      | None -> failtest "target framework mismatch should carry install guidance"
    }

    test "passes with any SDK when no global.json pin is found" {
      let result =
        EnvCheck.sdkCheckFromInputs None None [ sdkLine "9.0.317" ]
      result.Status |> Expect.equal "any SDK passes without a pin" EnvCheck.Status.Pass
    }

    test "fails when no SDK is installed at all" {
      let result = EnvCheck.sdkCheckFromInputs (Some repoRequirement) None []
      result.Status |> Expect.equal "no SDKs must fail" EnvCheck.Status.Fail
      match result.Hint with
      | Some hint -> hint |> Expect.stringContains "hint should say what to install" "Install the .NET SDK"
      | None -> failtest "empty SDK list should carry install guidance"
    }

    test "parses a global.json sdk section" {
      let json = """{ "sdk": { "version": "11.0.100-preview.7", "rollForward": "latestMinor", "allowPrerelease": true } }"""
      EnvCheck.parseGlobalJsonSdkRequirement json
      |> Expect.equal "requirement parsed" (Ok (Some repoRequirement))
    }

    test "global.json without an sdk section means no pin" {
      EnvCheck.parseGlobalJsonSdkRequirement """{ "msbuild-sdks": {} }"""
      |> Expect.equal "no sdk section" (Ok None)
    }

    test "global.json defaults rollForward to patch and allowPrerelease to true" {
      EnvCheck.parseGlobalJsonSdkRequirement """{ "sdk": { "version": "8.0.100" } }"""
      |> function
         | Ok (Some req) ->
           req.RollForward |> Expect.equal "default policy is patch" "patch"
           req.AllowPrerelease |> Expect.isTrue "prerelease is allowed by default"
         | other -> failtestf "expected a requirement, got %A" other
    }

    test "rejects an invalid sdk.version pin" {
      let result =
        EnvCheck.sdkCheckFromInputs
          (Some { Version = "11"; RollForward = "latestMinor"; AllowPrerelease = true })
          None
          [ sdkLine "11.0.100" ]
      result.Status |> Expect.equal "invalid pin must fail" EnvCheck.Status.Fail
      result.Detail |> Expect.stringContains "detail should name the bad pin" "11"
    }

    // ── #139: a rollForward-eligible SDK below the newest installed SDK must
    // still be found, and the "newest eligible" reported on failure must
    // actually be the newest, not the oldest picked by a broken sort. ────────

    test "#139 repro: latestMinor resolves the newest same-major SDK, not the oldest installed" {
      // Exact scenario from github.com/WillEhrendreich/SageFs/issues/139:
      // global.json pins 10.0.0 rollForward latestMinor allowPrerelease
      // false; dotnet itself resolves 10.0.401, but `sagefs check` reported
      // "not installed; newest eligible is 8.0.425".
      let req : EnvCheck.SdkRequirement =
        { Version = "10.0.0"; RollForward = "latestMinor"; AllowPrerelease = false }
      let installed =
        [ "8.0.425"; "9.0.318"; "10.0.112"; "10.0.204"; "10.0.401"; "11.0.100-rc.1.26425.128" ]
        |> List.map sdkLine
      let result = EnvCheck.sdkCheckFromInputs (Some req) None installed
      result.Status |> Expect.equal "10.0.401 satisfies the latestMinor pin and must pass" EnvCheck.Status.Pass
      result.Detail |> Expect.stringContains "the newest same-major SDK must be selected, not 8.0.425" "10.0.401"
    }

    test "newest-eligible-on-failure names the actual newest candidate, not the oldest" {
      // No installed SDK satisfies an 11.0 latestMinor pin here — but the
      // failure message's \"newest eligible\" must still be the newest of
      // the (wrong-major) candidates, so it's not misleading about what's
      // actually on the machine.
      let req : EnvCheck.SdkRequirement =
        { Version = "11.0.0"; RollForward = "latestMinor"; AllowPrerelease = true }
      let installed = [ "8.0.100"; "9.0.100"; "10.0.401" ] |> List.map sdkLine
      let result = EnvCheck.sdkCheckFromInputs (Some req) None installed
      result.Status |> Expect.equal "no 11.x installed" EnvCheck.Status.Fail
      result.Detail |> Expect.stringContains "newest eligible must be 10.0.401, not the oldest 8.0.100" "10.0.401"
    }

    test "passes with any SDK when no pin is found, picking the newest installed rather than the oldest" {
      let result =
        EnvCheck.sdkCheckFromInputs None None ([ "8.0.100"; "10.0.401"; "9.0.100" ] |> List.map sdkLine)
      result.Status |> Expect.equal "any SDK passes without a pin" EnvCheck.Status.Pass
      result.Detail |> Expect.stringContains "unpinned check must report the newest installed SDK" "10.0.401"
    }
  ]

// ── RollForwardPolicy: closed DU, exhaustive window interpretation ────────────

[<Tests>]
let rollForwardPolicyTests =
  testList "EnvCheck.RollForwardPolicy" [
    test "parses every documented global.json rollForward value" {
      EnvCheck.RollForwardPolicy.parse "patch" |> Expect.equal "patch" EnvCheck.RollForwardPolicy.Patch
      EnvCheck.RollForwardPolicy.parse "latestPatch" |> Expect.equal "latestPatch" EnvCheck.RollForwardPolicy.LatestPatch
      EnvCheck.RollForwardPolicy.parse "feature" |> Expect.equal "feature" EnvCheck.RollForwardPolicy.Feature
      EnvCheck.RollForwardPolicy.parse "latestFeature" |> Expect.equal "latestFeature" EnvCheck.RollForwardPolicy.LatestFeature
      EnvCheck.RollForwardPolicy.parse "minor" |> Expect.equal "minor" EnvCheck.RollForwardPolicy.Minor
      EnvCheck.RollForwardPolicy.parse "latestMinor" |> Expect.equal "latestMinor" EnvCheck.RollForwardPolicy.LatestMinor
      EnvCheck.RollForwardPolicy.parse "major" |> Expect.equal "major" EnvCheck.RollForwardPolicy.Major
      EnvCheck.RollForwardPolicy.parse "latestMajor" |> Expect.equal "latestMajor" EnvCheck.RollForwardPolicy.LatestMajor
      EnvCheck.RollForwardPolicy.parse "disable" |> Expect.equal "disable" EnvCheck.RollForwardPolicy.Disable
    }

    test "an unrecognized rollForward string is carried, not silently coerced" {
      EnvCheck.RollForwardPolicy.parse "sideways"
      |> Expect.equal "unknown policy strings are preserved for diagnosis" (EnvCheck.RollForwardPolicy.Unrecognized "sideways")
    }

    test "disable only accepts an exact version match" {
      EnvCheck.RollForwardPolicy.satisfiesWindow EnvCheck.RollForwardPolicy.Disable "10.0.100" "10.0.101"
      |> Expect.isFalse "disable must not roll forward to a different patch"
      EnvCheck.RollForwardPolicy.satisfiesWindow EnvCheck.RollForwardPolicy.Disable "10.0.100" "10.0.100"
      |> Expect.isTrue "disable accepts the exact pin"
    }
  ]

// ── selectSatisfyingSdk: pure version-satisfaction function, property-tested
// over (pin, rollForward policy, installed versions). ─────────────────────────

[<Tests>]
let selectSatisfyingSdkPropertyTests =
  let cfg = { FsCheckConfig.defaultConfig with maxTest = 300 }
  let genComponent = Gen.choose (0, 20)
  let genVersion =
    gen {
      let! major = genComponent
      let! minor = genComponent
      let! patch = genComponent
      return sprintf "%d.%d.%d" major minor patch
    }
  let genVersionList = Gen.listOfLength 6 genVersion
  let genRollForward =
    Gen.elements
      [ "patch"; "latestPatch"; "feature"; "latestFeature"; "minor"; "latestMinor"; "major"; "latestMajor"; "disable" ]
  let genCase =
    gen {
      let! pin = genVersion
      let! rollForward = genRollForward
      let! installed = genVersionList
      return pin, rollForward, installed
    }

  testList "EnvCheck.selectSatisfyingSdk properties" [
    testPropertyWithConfig cfg "a selected SDK always satisfies the requirement it was selected for" <|
      Prop.forAll (Arb.fromGen genCase) (fun (pin, rollForward, installed) ->
        let req : EnvCheck.SdkRequirement = { Version = pin; RollForward = rollForward; AllowPrerelease = true }
        match EnvCheck.selectSatisfyingSdk req installed with
        | None -> true
        | Some selected -> EnvCheck.satisfiesRequirement req selected)

    testPropertyWithConfig cfg "the selected SDK is at least as new as every other installed SDK that also satisfies the requirement" <|
      Prop.forAll (Arb.fromGen genCase) (fun (pin, rollForward, installed) ->
        let req : EnvCheck.SdkRequirement = { Version = pin; RollForward = rollForward; AllowPrerelease = true }
        match EnvCheck.selectSatisfyingSdk req installed with
        | None -> true
        | Some selected ->
          installed
          |> List.filter (EnvCheck.satisfiesRequirement req)
          |> List.forall (fun other -> EnvCheck.sdkVersionAtLeast other selected))

    testPropertyWithConfig cfg "the pin itself, installed, is always a satisfying candidate (reflexivity)" <|
      Prop.forAll (Arb.fromGen genCase) (fun (pin, rollForward, installed) ->
        let req : EnvCheck.SdkRequirement = { Version = pin; RollForward = rollForward; AllowPrerelease = true }
        EnvCheck.satisfiesRequirement req pin)

    testPropertyWithConfig cfg "adding SDKs that don't satisfy the requirement never changes the selection (#139 regression guard)" <|
      Prop.forAll (Arb.fromGen genCase) (fun (pin, rollForward, installed) ->
        let req : EnvCheck.SdkRequirement = { Version = pin; RollForward = rollForward; AllowPrerelease = true }
        let before = EnvCheck.selectSatisfyingSdk req installed
        let decoys = [ "0.0.0"; "0.0.1"; "0.1.0" ] |> List.filter (fun v -> not (EnvCheck.satisfiesRequirement req v))
        let after = EnvCheck.selectSatisfyingSdk req (decoys @ installed)
        before = after)
  ]

// ── checkFsiAvailable (probe outcome, no process spawned) ─────────────────────

[<Tests>]
let fsiProbeTests =
  testList "EnvCheck.checkFsiAvailable (probe outcome)" [
    test "Pass when dotnet fsi starts and exits" {
      let r = EnvCheck.checkFsiFromProbe EnvCheck.FsiStartedAndExited
      r.Status |> Expect.equal "clean fsi start should pass" EnvCheck.Status.Pass
      r.Detail |> Expect.stringContains "detail should confirm availability" "available"
    }

    test "Fail when the fsi probe is killed on timeout" {
      let r = EnvCheck.checkFsiFromProbe EnvCheck.FsiTimedOutAndKilled
      r.Status |> Expect.equal "a killed probe must not pass" EnvCheck.Status.Fail
      r.Hint |> Expect.isSome "timeout should carry a hint"
    }

    test "Fail when dotnet fsi cannot start" {
      let r = EnvCheck.checkFsiFromProbe (EnvCheck.FsiFailedToStart "boom")
      r.Status |> Expect.equal "start failure must fail" EnvCheck.Status.Fail
      r.Hint |> Expect.isSome "start failure should carry a hint"
    }
  ]

// ── print (pure output logic) ─────────────────────────────────────────────────

let private capturePrint (results: EnvCheck.CheckResult list) =
  let orig = Console.Out
  use writer = new StringWriter()
  Console.SetOut(writer)
  try
    let failures = EnvCheck.print results
    writer.ToString(), failures
  finally
    Console.SetOut(orig)

let private suppressPrint (results: EnvCheck.CheckResult list) =
  capturePrint results |> snd

[<Tests>]
let sessionAuthorityTests =
  testList "EnvCheck.session authority" [
    test "classifySessionAuthority matches target directory after normalization" {
      let targetDir = sessionAuthorityTargetDir ()
      let sessions = [
        authoritySession "abc12345" (normalizedSessionVariant targetDir) "Ready"
      ]

      match EnvCheck.classifySessionAuthority targetDir sessions with
      | EnvCheck.SessionAuthority.ExactMatch session ->
        session.Id |> Expect.equal "matching session selected" "abc12345"
      | other ->
        failtestf "expected ExactMatch, got %A" other
    }

    test "classifySessionAuthority reports ambiguity for multiple target matches" {
      let targetDir = sessionAuthorityTargetDir ()
      let sessions = [
        authoritySession "abc12345" targetDir "Ready"
        authoritySession "def67890" (normalizedSessionVariant targetDir) "Evaluating"
      ]

      match EnvCheck.classifySessionAuthority targetDir sessions with
      | EnvCheck.SessionAuthority.Ambiguous matches ->
        matches |> List.map _.Id |> Expect.equal "both matching sessions returned" [ "abc12345"; "def67890" ]
      | other ->
        failtestf "expected Ambiguous, got %A" other
    }

    test "WHY — checkSessionAuthority with no daemon yet is a note, since `sagefs check` is step 1 and comes before the daemon" {
      let targetDir = sessionAuthorityTargetDir ()
      let result = EnvCheck.checkSessionAuthority targetDir None
      result.Status |> Expect.equal "a first run is not a warning" EnvCheck.Status.Info
      result.Detail |> Expect.stringContains "detail should say not checked" "Not checked"
      result.Hint |> Expect.isSome "should explain how to verify authority"
    }

    test "checkSessionAuthority passes when exactly one ready session matches the target" {
      let targetDir = sessionAuthorityTargetDir ()
      let result =
        EnvCheck.checkSessionAuthority
          targetDir
          (Some [ authoritySession "abc12345" targetDir "Ready" ])

      result.Status |> Expect.equal "single ready match should pass" EnvCheck.Status.Pass
      result.Detail |> Expect.stringContains "detail should mention one match" "1 matching session"
      result.Detail |> Expect.stringContains "detail should mention ready status" "Ready"
    }

    test "checkSessionAuthority warns when daemon has no matching session for the target" {
      let targetDir = sessionAuthorityTargetDir ()
      let otherDir = Path.Combine(Path.GetTempPath(), "sagefs-session-authority", "other")
      let result =
        EnvCheck.checkSessionAuthority
          targetDir
          (Some [ authoritySession "other123" otherDir "Ready" ])

      result.Status |> Expect.equal "missing target session should warn" EnvCheck.Status.Warn
      result.Detail |> Expect.stringContains "detail should mention no match" "No matching session"
      result.Hint |> Expect.isSome "should explain how to fix the mismatch"
    }

    test "checkSessionAuthority warns when the only matching session is not ready" {
      let targetDir = sessionAuthorityTargetDir ()
      let result =
        EnvCheck.checkSessionAuthority
          targetDir
          (Some [ authoritySession "abc12345" targetDir "Evaluating" ])

      result.Status |> Expect.equal "non-ready match should warn" EnvCheck.Status.Warn
      result.Detail |> Expect.stringContains "detail should mention session status" "Evaluating"
      result.Hint |> Expect.isSome "should guide the user"
    }
  ]

[<Tests>]
let printTests =
  testSequenced <| testList "EnvCheck.print" [
    test "returns 0 failures when all pass" {
      let results : EnvCheck.CheckResult list = [
        { Icon = "✓"; Label = "a"; Status = EnvCheck.Status.Pass; Detail = "ok"; Hint = None }
        { Icon = "✓"; Label = "b"; Status = EnvCheck.Status.Pass; Detail = "ok"; Hint = None }
      ]
      suppressPrint results |> Expect.equal "no failures" 0
    }

    test "returns count of Fail results" {
      let results : EnvCheck.CheckResult list = [
        { Icon = "✗"; Label = "a"; Status = EnvCheck.Status.Fail; Detail = "bad"; Hint = Some "fix it" }
        { Icon = "✓"; Label = "b"; Status = EnvCheck.Status.Pass; Detail = "ok"; Hint = None }
        { Icon = "✗"; Label = "c"; Status = EnvCheck.Status.Fail; Detail = "bad"; Hint = Some "fix it" }
      ]
      suppressPrint results |> Expect.equal "2 failures" 2
    }

    test "warnings do not count as failures" {
      let results : EnvCheck.CheckResult list = [
        { Icon = "⚠"; Label = "w"; Status = EnvCheck.Status.Warn; Detail = "maybe"; Hint = Some "check it" }
      ]
      suppressPrint results |> Expect.equal "warnings are not failures" 0
    }

    test "all-pass summary no longer claims SageFs is ready to run" {
      let results : EnvCheck.CheckResult list = [
        { Icon = "✓"; Label = ".NET SDK"; Status = EnvCheck.Status.Pass; Detail = "ok"; Hint = None }
        { Icon = "✓"; Label = "Target session authority"; Status = EnvCheck.Status.Pass; Detail = "1 matching session for C:\\Code\\Repos\\SageFs\\SageFs (abc12345, Ready)"; Hint = None }
      ]

      let output, failures = capturePrint results
      failures |> Expect.equal "all pass should still have zero failures" 0
      output.Contains("ready to run") |> Expect.isFalse "summary should not overclaim readiness"
      output |> Expect.stringContains "summary should describe requested checks" "All requested checks passed"
    }
  ]

let private row label status : EnvCheck.CheckResult =
  { Icon = ""; Label = label; Status = status; Detail = label + " detail"; Hint = None }

[<Tests>]
let firstRunTests =
  testList "EnvCheck on a first run" [
    test "WHY — a daemon already running is a note: the check cannot warn both before and after `sagefs` starts" {
      let info : SageFs.DaemonInfo =
        { Pid = 4242; Port = 37749; DashboardPort = 37750; StartedAt = SageFs.DaemonStart.Reported DateTime.UtcNow; WorkingDirectory = "/tmp"
          Version = "test"; ApiVersion = None; SessionCount = None; ComponentFailures = [] }
      (EnvCheck.checkDaemonFromInfo (Some info)).Status |> Expect.equal "running is fine" EnvCheck.Status.Info
      (EnvCheck.checkDaemonFromInfo None).Status |> Expect.equal "not running is fine" EnvCheck.Status.Pass
    }
    test "WHY — a missing agent skill is a note for a user with no agent, and a warning for a Claude Code user" {
      let line = "The 'sagefs' agent skill is not installed."
      (EnvCheck.agentSkillResult SageFs.SkillInstall.SkillStatus.NotInstalled line EnvCheck.AgentPresence.NoAgentFound).Status
      |> Expect.equal "no agent, nothing to warn about" EnvCheck.Status.Info
      (EnvCheck.agentSkillResult SageFs.SkillInstall.SkillStatus.NotInstalled line EnvCheck.AgentPresence.ClaudeCodeFound).Status
      |> Expect.equal "Claude Code is there and has no skill" EnvCheck.Status.Warn
      (EnvCheck.agentSkillResult (SageFs.SkillInstall.SkillStatus.Differs("1", [ "SKILL.md" ], [], [])) line EnvCheck.AgentPresence.NoAgentFound).Status
      |> Expect.equal "an installed skill from another build is stale whoever runs it" EnvCheck.Status.Warn
    }
    test "WHY — the summary names the checks that warned, never a hard-coded guess at which" {
      let lines = EnvCheck.summary [ row ".NET SDK" EnvCheck.Status.Pass; row "Agent skill" EnvCheck.Status.Warn ]
      let text = String.concat "\n" lines
      text |> Expect.stringContains "names the one that fired" "Agent skill"
      (text.Contains "daemon/target authority") |> Expect.isFalse "the old fixed sentence named a check that did not fire"
    }
    test "the summary leads with the worst result: a failure outranks a warning" {
      let text = EnvCheck.summary [ row "MCP port" EnvCheck.Status.Fail; row "Agent skill" EnvCheck.Status.Warn ] |> String.concat "\n"
      text |> Expect.stringContains "the failure" "MCP port"
      text |> Expect.stringContains "says it failed" "failed"
    }
    test "notes alone are a pass" {
      let text = EnvCheck.summary [ row ".NET SDK" EnvCheck.Status.Pass; row "SageFs daemon" EnvCheck.Status.Info ] |> String.concat "\n"
      text |> Expect.stringContains "passes" "All requested checks passed"
    }
  ]

/// A client started from a desktop icon does not read a shell's rc files, and `sagefs setup` registers the bare command
/// "sagefs". On 2026-12-06 a process with PATH=/usr/bin:/bin answered "sagefs: command not found", so the registered
/// entry only works for a client that inherited an interactive shell's PATH. The check says which case this machine is
/// in, and names the absolute path when it is the bad one.
let clientPathTests =
  testList "EnvCheck client path" [
    testCase "WHY — a client launched from a desktop icon is told to register the absolute path" <| fun _ ->
      let exe = Path.Combine("/home/will/.dotnet/tools", "sagefs")
      let r = EnvCheck.clientPathResult { Exe = exe; Path = "/usr/local/bin:/usr/bin:/bin" }
      r.Status |> Expect.equal "the tool's directory missing from PATH is a warning, since a terminal-launched client works" EnvCheck.Status.Warn
      r.Hint |> Option.defaultValue "" |> Expect.stringContains "the fix is the absolute path" "/home/will/.dotnet/tools/sagefs mcp"
      r.Detail |> Expect.stringContains "and it names the directory" "/home/will/.dotnet/tools"

    testCase "the tool's own directory on PATH is a pass" <| fun _ ->
      let exe = Path.Combine("/home/will/.dotnet/tools", "sagefs")
      let r = EnvCheck.clientPathResult { Exe = exe; Path = "/usr/bin:/home/will/.dotnet/tools:/bin" }
      r.Status |> Expect.equal "found where a client would look" EnvCheck.Status.Pass
      r.Detail |> Expect.stringContains "it says the client will find it" "finds it"

    testCase "a trailing slash on either side is the same directory" <| fun _ ->
      let exe = Path.Combine("/home/will/.dotnet/tools/", "sagefs")
      (EnvCheck.clientPathResult { Exe = exe; Path = "/usr/bin:/home/will/.dotnet/tools/" }).Status
      |> Expect.equal "the shell's spelling of a directory decides nothing" EnvCheck.Status.Pass

    testCase "an empty PATH is the bad case, not a crash" <| fun _ ->
      EnvCheck.clientPathResult { Exe = "/home/will/.dotnet/tools/sagefs"; Path = "" } |> fun r ->
        r.Status |> Expect.equal "empty PATH means no client can find the bare command" EnvCheck.Status.Warn

    testCase "WHY — the check stands aside when the process is the dotnet host, because its directory is not the tool's" <| fun _ ->
      let r = EnvCheck.clientPathResult { Exe = "/usr/share/dotnet/dotnet"; Path = "/usr/bin:/bin" }
      r.Status |> Expect.equal "a host path is not a client path" EnvCheck.Status.Info
      r.Detail |> Expect.stringContains "it says why it stood aside" "this process is dotnet"
      r.Hint |> Option.defaultValue "" |> Expect.stringContains "and which run checks the tool" "installed tool"

    testProperty "PROPERTY: the verdict is exactly membership of the tool's directory in PATH" <| fun (before: string) (after: string) (includeTool: bool) ->
      let exe = "/opt/tools/sagefs"
      let clean (s: string) = s.Replace(":", "").Replace("/", "")
      let path =
        [ "/usr/bin"; "/bin"; if includeTool then "/opt/tools"; clean before; clean after ]
        |> List.filter (fun entry -> entry <> "")
        |> String.concat ":"
      let r = EnvCheck.clientPathResult { Exe = exe; Path = path }
      let expected = if includeTool then EnvCheck.Status.Pass else EnvCheck.Status.Warn
      r.Status |> Expect.equal (sprintf "includeTool=%b path=%s" includeTool path) expected
  ]

[<Tests>]
let allEnvCheckTests =
  testList "EnvCheck" [
    clientPathTests
    portFreeTests
    findFsprojTests
    checkFsprojTests
    checkPortTests
    dotnetSdkTests
    rollForwardPolicyTests
    selectSatisfyingSdkPropertyTests
    fsiProbeTests
    sessionAuthorityTests
    printTests
  ]

[<Tests>]
let realCliSdkCheckTests =
  SageFs.Tests.TestInfrastructure.Integration.hostList "EnvCheck real CLI (`sagefs check`)" [
    testTask "WHY — the built SageFs CLI accepts the newest installed stable SDK for a lower latestMinor pin, proving #139 through the shipped command path" {
      let workDir = Directory.CreateTempSubdirectory("sagefs-envcheck-cli-").FullName
      try
        let dotnet = ProcessStartInfo("dotnet")
        dotnet.UseShellExecute <- false
        dotnet.RedirectStandardOutput <- true
        dotnet.RedirectStandardError <- true
        dotnet.ArgumentList.Add "--list-sdks"
        dotnet.WorkingDirectory <- workDir
        let! sdkExit, sdkOutput, sdkError = runProcess dotnet
        sdkExit |> Expect.equal "dotnet --list-sdks succeeds" 0
        let stableVersions =
          SageFs.FsiHostBuild.parseSdkList sdkOutput
          |> List.filter (fun version -> not (version.Contains "-"))
          |> List.sortDescending
        let selected =
          match stableVersions with
          | [] -> failtest "this host has no stable .NET SDK for the real #139 check"
          | version :: _ -> version
        let major = selected.Split('.')[0]
        File.WriteAllText(
          Path.Combine(workDir, "global.json"),
          sprintf "{ \"sdk\": { \"version\": \"%s.0.0\", \"rollForward\": \"latestMinor\", \"allowPrerelease\": false } }" major)

        let version = ProcessStartInfo("dotnet")
        version.UseShellExecute <- false
        version.RedirectStandardOutput <- true
        version.RedirectStandardError <- true
        version.ArgumentList.Add "--version"
        version.WorkingDirectory <- workDir
        let! versionResult = runProcess version
        let (versionExit: int), (dotnetVersion: string), (versionError: string) = versionResult
        versionExit |> Expect.equal "dotnet --version succeeds" 0
        let expected = dotnetVersion.Trim()
        expected |> Expect.stringContains "dotnet resolves the same major selected from --list-sdks" (major + ".")

        let psi = ProcessStartInfo(SageFs.Tests.TestInfrastructure.SageFsBinary.path ())
        psi.UseShellExecute <- false
        psi.RedirectStandardOutput <- true
        psi.RedirectStandardError <- true
        psi.WorkingDirectory <- workDir
        psi.ArgumentList.Add "check"
        // The dev machine keeps a SageFs daemon on the default ports, and under load its probe can time out,
        // which makes `check` report both ports in use. This test is about the SDK, so it names its own.
        let mcpPort, dashPort = SageFs.Tests.TestInfrastructure.TestPorts.reservePair ()
        psi.ArgumentList.Add "--mcp-port"
        psi.ArgumentList.Add (string mcpPort)
        psi.ArgumentList.Add "--dash-port"
        psi.ArgumentList.Add (string dashPort)
        let! checkExit, stdout, stderr = runProcess psi
        let output = stdout + Environment.NewLine + stderr + Environment.NewLine + sdkError + versionError
        checkExit |> Expect.equal (sprintf "`sagefs check` accepts %s under latestMinor; output:\n%s" expected output) 0
        output |> Expect.stringContains "the real CLI names the SDK dotnet selected" expected
      finally
        try Directory.Delete(workDir, true) with _ -> ()
    }
  ]
