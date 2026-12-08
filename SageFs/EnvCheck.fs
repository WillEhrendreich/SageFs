/// `sagefs check` — environment pre-flight checks.
/// All pure helper functions are testable without I/O side-effects.
module EnvCheck

open System
open System.IO
open System.Net.Http
open System.Net
open System.Net.Sockets
open System.Text.Json
open System.Xml.Linq
open SageFs
open SageFs.Server

/// What one check found. `Info` is a note that needs nothing from the person (no daemon started yet, no agent to give a
/// skill to); `Warn` names something to do; `Fail` stops SageFs from working.
[<RequireQualifiedAccess>]
type Status = | Pass | Info | Warn | Fail

type SessionAuthoritySession = {
  Id: string
  WorkingDirectory: string
  Status: string
}

type SessionAuthority =
  | NoMatchingSession
  | ExactMatch of SessionAuthoritySession
  | Ambiguous of SessionAuthoritySession list

type CheckResult = {
  Icon:   string
  Label:  string
  Status: Status
  Detail: string
  Hint:   string option
}

let private pass label detail   = { Icon = "✓"; Label = label; Status = Status.Pass; Detail = detail; Hint = None }
let private info label detail h = { Icon = "·"; Label = label; Status = Status.Info; Detail = detail; Hint = Some h }
let private warn label detail h = { Icon = "⚠"; Label = label; Status = Status.Warn; Detail = detail; Hint = Some h }
let private fail label detail h = { Icon = "✗"; Label = label; Status = Status.Fail; Detail = detail; Hint = Some h }

let private normalizeWorkingDirectory (dir: string) =
  let fullPath =
    try Path.GetFullPath dir
    with _ -> dir
  let trimmed = fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
  match OperatingSystem.IsWindows() with
  | true -> trimmed.Replace('/', '\\').ToLowerInvariant()
  | false -> trimmed.Replace('\\', '/')

/// True when the given TCP port is not in use on loopback.
let isPortFree (port: int) =
  try
    use l = new TcpListener(IPAddress.Loopback, port)
    l.Start()
    l.Stop()
    true
  with _ -> false

/// Non-recursive .fsproj discovery in a directory.
let findFsproj (dir: string) =
  try Directory.GetFiles(dir, "*.fsproj", SearchOption.TopDirectoryOnly) |> Array.toList
  with _ -> []

/// The .NET SDK selection required by a global.json `sdk` section.
type SdkRequirement = {
  Version: string
  RollForward: string
  AllowPrerelease: bool
}

/// Outcome of probing `dotnet fsi` availability.
type FsiProbeOutcome =
  | FsiStartedAndExited
  | FsiTimedOutAndKilled
  | FsiFailedToStart of error: string

/// Parse one `dotnet --list-sdks` line ("<version> [<install path>]") into its version.
let tryParseSdkListLine (line: string) =
  let bracket = line.IndexOf('[')
  let raw = if bracket > 0 then line.Substring(0, bracket) else line
  let trimmed = raw.Trim()
  if String.IsNullOrEmpty trimmed then None else Some trimmed

/// Parse a global.json document into the sdk requirement it pins. Returns
/// Ok None when the document has no sdk.version (no pin). Follows the CLI
/// resolver defaults: rollForward "patch", allowPrerelease true.
let parseGlobalJsonSdkRequirement (json: string) =
  try
    use doc = JsonDocument.Parse(json)
    let root = doc.RootElement
    match root.TryGetProperty("sdk") with
    | true, sdk when sdk.ValueKind = JsonValueKind.Object ->
      let version =
        match sdk.TryGetProperty("version") with
        | true, v when v.ValueKind = JsonValueKind.String -> Some (v.GetString())
        | _ -> None
      let rollForward =
        match sdk.TryGetProperty("rollForward") with
        | true, rf when rf.ValueKind = JsonValueKind.String -> rf.GetString()
        | _ -> "patch"
      let allowPrerelease =
        match sdk.TryGetProperty("allowPrerelease") with
        | true, ap when ap.ValueKind = JsonValueKind.False -> false
        | _ -> true
      match version with
      | Some version -> Ok (Some { Version = version; RollForward = rollForward; AllowPrerelease = allowPrerelease })
      | None -> Ok None
    | _ -> Ok None
  with ex -> Error ex.Message

let private tryParseSdkVersion (v: string) =
  let dash = v.IndexOf('-')
  let releasePart = if dash >= 0 then v.Substring(0, dash) else v
  let prerelease = if dash >= 0 then Some (v.Substring(dash + 1)) else None
  let releaseNums =
    releasePart.Split('.')
    |> Array.toList
    |> List.map (fun s -> match Int32.TryParse(s.Trim()) with true, n -> n | _ -> -1)
  match releaseNums |> List.forall (fun n -> n >= 0) with
  | false -> None
  | true -> Some (releaseNums, prerelease)

let private padTo (n: int) (xs: int list) = xs @ List.replicate (max 0 (n - xs.Length)) 0

let rec private compareNumList (xs: int list) (ys: int list) =
  match xs, ys with
  | [], [] -> 0
  | x :: xr, y :: yr ->
    let c = compare x y
    if c <> 0 then c else compareNumList xr yr
  | [], _ -> -1
  | _, [] -> 1

/// Compare prerelease suffixes ("preview.7" vs "preview.7.26381.103"):
/// numeric tokens compare numerically, other tokens ordinally; a shorter
/// suffix that is an exact prefix of a longer one sorts below it.
let private comparePreParts (a: string) (b: string) =
  let rec loop (xs: string list) (ys: string list) =
    match xs, ys with
    | [], [] -> 0
    | [], _ -> -1
    | _, [] -> 1
    | x :: xr, y :: yr ->
      let c =
        match Int32.TryParse x, Int32.TryParse y with
        | (true, nx), (true, ny) -> compare nx ny
        | _ -> String.CompareOrdinal(x, y)
      if c <> 0 then c else loop xr yr
  loop (a.Split('.') |> Array.toList) (b.Split('.') |> Array.toList)

/// True when candidate >= pin under SDK ordering (stable > prerelease at the
/// same release tuple; a prerelease extends the pin's prerelease prefix).
let sdkVersionAtLeast (pin: string) (cand: string) =
  match tryParseSdkVersion pin, tryParseSdkVersion cand with
  | Some (pinRel, pinPre), Some (candRel, candPre) ->
    let relCmp = compareNumList (padTo 4 pinRel) (padTo 4 candRel)
    match relCmp with
    | c when c > 0 -> false
    | c when c < 0 -> true
    | _ ->
      match pinPre, candPre with
      | None, None -> true
      | Some _, None -> true
      | None, Some _ -> false
      | Some p, Some c -> comparePreParts p c <= 0
  | _ -> false

let private sdkVersionEquals (a: string) (b: string) =
  match tryParseSdkVersion a, tryParseSdkVersion b with
  | Some (aRel, aPre), Some (bRel, bPre) ->
    compareNumList (padTo 4 aRel) (padTo 4 bRel) = 0
    && match aPre, bPre with
       | None, None -> true
       | Some p, Some q -> comparePreParts p q = 0
       | _ -> false
  | _ -> false

/// True when the first n release components of a and b are identical
/// (e.g. n=3: same feature band 11.0.1xx; n=1: same major).
let private sameReleasePrefix (n: int) (a: string) (b: string) =
  match tryParseSdkVersion a, tryParseSdkVersion b with
  | Some (aRel, _), Some (bRel, _) ->
    compareNumList (padTo n (List.truncate n aRel)) (padTo n (List.truncate n bRel)) = 0
  | _ -> false

/// global.json sdk.version must be a full version such as 11.0.100 (with an
/// optional prerelease suffix); "11" or "11.0" are not valid pins.
let private isValidSdkPin (pin: string) =
  Text.RegularExpressions.Regex.IsMatch(pin, @"^\d+(\.\d+){2,}(-[0-9A-Za-z.]+)?$")

/// The closed set of `global.json` `sdk.rollForward` policies the .NET SDK
/// resolver documents, plus a catch-all for a string outside that set (an
/// invalid global.json is `dotnet`'s problem to reject, not this diagnostic's
/// — being unable to name the policy should not stop `sagefs check` from
/// still trying to find a usable SDK). `satisfiesWindow` is the ONE place
/// that turns a policy into a release-number window; nothing else in this
/// module compares rollForward as a bare string.
[<RequireQualifiedAccess>]
type RollForwardPolicy =
  | Patch
  | LatestPatch
  | Feature
  | LatestFeature
  | Minor
  | LatestMinor
  | Major
  | LatestMajor
  | Disable
  | Unrecognized of string

module RollForwardPolicy =
  let parse (s: string) : RollForwardPolicy =
    match s with
    | "patch" -> RollForwardPolicy.Patch
    | "latestPatch" -> RollForwardPolicy.LatestPatch
    | "feature" -> RollForwardPolicy.Feature
    | "latestFeature" -> RollForwardPolicy.LatestFeature
    | "minor" -> RollForwardPolicy.Minor
    | "latestMinor" -> RollForwardPolicy.LatestMinor
    | "major" -> RollForwardPolicy.Major
    | "latestMajor" -> RollForwardPolicy.LatestMajor
    | "disable" -> RollForwardPolicy.Disable
    | other -> RollForwardPolicy.Unrecognized other

  /// True when `installed` falls inside the release-number window this
  /// policy allows around `pin` — the caller is expected to have already
  /// confirmed `installed >= pin` and the prerelease rule separately, this
  /// only decides how far the release tuple may drift (patch: none of the
  /// first 3 components; feature: the feature band may change but not
  /// major.minor; minor: only the major must match; major/latestMajor: any).
  /// An unrecognized policy gets the most permissive window — this is a
  /// diagnostic, not the SDK resolver, and a typo'd rollForward should not
  /// make `sagefs check` invent a failure the real resolver might not agree with.
  let satisfiesWindow (policy: RollForwardPolicy) (pin: string) (installed: string) =
    match policy with
    | RollForwardPolicy.Disable -> sdkVersionEquals pin installed
    | RollForwardPolicy.Patch | RollForwardPolicy.LatestPatch -> sameReleasePrefix 3 pin installed
    | RollForwardPolicy.Feature | RollForwardPolicy.LatestFeature -> sameReleasePrefix 2 pin installed
    | RollForwardPolicy.Minor | RollForwardPolicy.LatestMinor -> sameReleasePrefix 1 pin installed
    | RollForwardPolicy.Major | RollForwardPolicy.LatestMajor -> true
    | RollForwardPolicy.Unrecognized _ -> true

/// Whether the installed SDK version satisfies the global.json pin under the
/// configured rollForward policy (mirrors `dotnet` SDK resolution semantics).
/// Pure over its two inputs, so the whole rollForward/version matrix is
/// property-testable instead of a handful of hand-picked examples.
let satisfiesRequirement (req: SdkRequirement) (installedVersion: string) =
  match isValidSdkPin req.Version with
  | false -> false
  | true ->
    match tryParseSdkVersion installedVersion with
    | None -> false
    | Some (_, candPre) ->
      let prereleaseOk = req.AllowPrerelease || Option.isNone candPre
      prereleaseOk
      && sdkVersionAtLeast req.Version installedVersion
      && RollForwardPolicy.satisfiesWindow (RollForwardPolicy.parse req.RollForward) req.Version installedVersion

/// Total order over SDK version strings — release tuple first (numeric,
/// padded to 4 components), then prerelease tag (a stable release always
/// outranks any prerelease at the same release tuple). This is the ONE
/// "pick the newest" comparator for this module; a second hand-rolled sort
/// predicate here is exactly how #139 shipped (an inverted `List.sortWith`
/// comparator silently picked the OLDEST eligible SDK instead of the newest).
let private compareSdkVersion (a: string) (b: string) =
  match tryParseSdkVersion a, tryParseSdkVersion b with
  | None, None -> 0
  | None, Some _ -> -1
  | Some _, None -> 1
  | Some (aRel, aPre), Some (bRel, bPre) ->
    let relCmp = compareNumList (padTo 4 aRel) (padTo 4 bRel)
    if relCmp <> 0 then relCmp
    else
      match aPre, bPre with
      | None, None -> 0
      | Some _, None -> -1
      | None, Some _ -> 1
      | Some p, Some q -> comparePreParts p q

/// The newest version in a list of SDK version strings, or None when the
/// list is empty. Malformed entries sort lowest rather than being dropped,
/// so a genuinely-newest well-formed version is still found.
let newestSdkVersion (versions: string list) : string option =
  match versions with
  | [] -> None
  | v :: vs -> Some (vs |> List.fold (fun best cand -> if compareSdkVersion cand best > 0 then cand else best) v)

/// The newest installed SDK that satisfies the global.json pin under its
/// rollForward policy — the decision `sagefs check` (and, in spirit, the real
/// `dotnet` resolver) makes. Pure over (requirement, installed versions), so
/// it is property-testable across the whole policy/version matrix. None when
/// nothing installed satisfies the pin.
let selectSatisfyingSdk (req: SdkRequirement) (installed: string list) : string option =
  installed
  |> List.filter (satisfiesRequirement req)
  |> newestSdkVersion

let private sdkDownloadUrlMajorMinor (pin: string) =
  match tryParseSdkVersion pin with
  | Some (major :: minor :: _, _) -> sprintf "%d.%d" major minor
  | Some (major :: _, _) -> sprintf "%d" major
  | _ -> "latest"

let private sdkInstallGuidance (req: SdkRequirement) =
  let url = sprintf "https://dotnet.microsoft.com/download/dotnet/%s" (sdkDownloadUrlMajorMinor req.Version)
  sprintf
    "Install the .NET SDK %s from %s (or any newer SDK the global.json rollForward '%s' accepts, e.g. `dotnet --list-sdks` after installing)."
    req.Version url req.RollForward

/// Core SDK check over injected inputs (no I/O):
///   requirement        - the global.json pin (None: no pin anywhere up-tree)
///   targetFrameworkMajor - major of the project target framework to build (None: unknown)
///   installedLines     - raw `dotnet --list-sdks` output lines
let sdkCheckFromInputs
  (requirement: SdkRequirement option)
  (targetFrameworkMajor: int option)
  (installedLines: string list)
  =
  let installed = installedLines |> List.choose tryParseSdkListLine |> List.distinct
  match requirement with
  | None ->
    match installed |> newestSdkVersion with
    | None ->
      fail ".NET SDK" "No .NET SDKs are installed"
            "Install the .NET SDK from https://dotnet.microsoft.com/download/dotnet"
    | Some newest ->
      pass ".NET SDK" (sprintf ".NET SDK %s installed" newest)
  | Some req ->
    match isValidSdkPin req.Version with
    | false ->
      fail ".NET SDK"
           (sprintf "global.json sdk.version '%s' is not a valid SDK version (expected e.g. 11.0.100)" req.Version)
           (sprintf "Fix the sdk.version in global.json to a full version such as 11.0.100, or remove it to use the latest installed SDK (%s)."
                    (match installed |> newestSdkVersion with Some v -> v | None -> "none installed"))
    | true ->
      // Prerelease policy narrows which installed SDKs are even in play
      // before rollForward is considered — kept separate from
      // `satisfiesRequirement` here only so the "nothing at all is eligible"
      // failure can name that distinctly from "something is eligible but
      // none of it satisfies the pin's rollForward window".
      let prereleaseEligible =
        installed
        |> List.filter (fun v ->
          match tryParseSdkVersion v with
          | Some (_, pre) -> req.AllowPrerelease || Option.isNone pre
          | None -> false)
      match prereleaseEligible with
      | [] ->
        fail ".NET SDK"
             (sprintf "No installed .NET SDK satisfies global.json (pin %s, rollForward %s)" req.Version req.RollForward)
             (sdkInstallGuidance req)
      | candidates ->
        // The newest candidate that ACTUALLY satisfies the pin under its
        // rollForward window — never "the newest candidate overall, tested
        // once" (that pattern is what #139 shipped: an overall-newest pick
        // outside the rollForward window fails the check even when a lower,
        // in-window SDK would have satisfied it and is what `dotnet` itself
        // resolves).
        match selectSatisfyingSdk req candidates with
        | None ->
          let closest = candidates |> newestSdkVersion |> Option.defaultValue "none"
          fail ".NET SDK"
               (sprintf "Required .NET SDK %s (global.json, rollForward %s) is not installed; newest eligible is %s" req.Version req.RollForward closest)
               (sdkInstallGuidance req)
        | Some selected ->
          match targetFrameworkMajor with
          | Some tfmMajor ->
            let selectedMajor =
              match tryParseSdkVersion selected with
              | Some (major :: _, _) -> major
              | _ -> 0
            match tfmMajor > selectedMajor with
            | true ->
              fail ".NET SDK"
                   (sprintf "Selected .NET SDK %s cannot build target framework net%d.0" selected tfmMajor)
                   (sprintf "Install a .NET %d SDK (https://dotnet.microsoft.com/download/dotnet/%d) or align the project's TargetFramework with the SDK your global.json selects." tfmMajor tfmMajor)
            | false ->
              pass ".NET SDK"
                   (sprintf ".NET SDK %s installed - global.json pin %s satisfied" selected req.Version)
          | None ->
            pass ".NET SDK"
                 (sprintf ".NET SDK %s installed - global.json pin %s satisfied" selected req.Version)

/// Extract every TargetFramework(s) major version (net<major>.<minor>) from an
/// MSBuild project/props document's actual `<TargetFramework>` /
/// `<TargetFrameworks>` ELEMENTS — never from the file's raw text. A text scan
/// also matches framework monikers mentioned inside an XML COMMENT (e.g. the
/// repo's own Directory.Build.props carries a comment explaining exactly why
/// NOT to bump to net11.0 yet) and would misreport the comment's warning as
/// the project's real target. XDocument.Parse never surfaces comment text as
/// element content, so this reads only what MSBuild itself would read.
let targetFrameworkMajorsFromXml (xmlText: string) : int list =
  let tfmRx = Text.RegularExpressions.Regex(@"^net(\d+)\.\d+")
  let majorsOf (tfmList: string) =
    tfmList.Split(';')
    |> Array.toList
    |> List.choose (fun tfm ->
      match tfmRx.Match(tfm.Trim()) with
      | m when m.Success ->
        match Int32.TryParse m.Groups.[1].Value with
        | true, major -> Some major
        | _ -> None
      | _ -> None)
  try
    let doc = XDocument.Parse(xmlText)
    doc.Descendants()
    |> Seq.filter (fun e ->
      e.Name.LocalName = "TargetFramework" || e.Name.LocalName = "TargetFrameworks")
    |> Seq.collect (fun e -> majorsOf e.Value)
    |> Seq.toList
  with _ -> []

/// Locate the highest TargetFramework major referenced by the projects/build
/// props reachable upward from the working directory.
let private targetFrameworkMajorAt (dir: string) =
  let rec collect (dir: string) (acc: int list) =
    let read file =
      let path = Path.Combine(dir, file)
      if File.Exists path then
        try targetFrameworkMajorsFromXml (File.ReadAllText path)
        with _ -> []
      else []
    let here =
      read "Directory.Build.props"
      @ (findFsproj dir |> List.collect read)
    match here with
    | _ :: _ -> acc @ here
    | [] ->
      let parent = Directory.GetParent(dir)
      if isNull parent then acc else collect parent.FullName acc
  match (try collect dir [] with _ -> []) with
  | [] -> None
  | majors -> Some (List.max majors)

let checkDotnetSdk () =
  try
    // Like the .NET SDK resolver: search from the current directory upward.
    let requirement =
      let rec findUp (dir: string) =
        let candidate = Path.Combine(dir, "global.json")
        if File.Exists candidate then Some candidate
        else
          let parent = Directory.GetParent(dir)
          if isNull parent then None else findUp parent.FullName
      findUp Environment.CurrentDirectory
      |> Option.bind (fun path ->
        try
          match File.ReadAllText path |> parseGlobalJsonSdkRequirement with
          | Ok req -> req
          | Error _ -> None
        with _ -> None)
    let installedLines =
      let psi = Diagnostics.ProcessStartInfo("dotnet", "--list-sdks")
      psi.RedirectStandardOutput <- true
      psi.RedirectStandardError <- true
      psi.UseShellExecute <- false
      psi.CreateNoWindow <- true
      use proc = Diagnostics.Process.Start(psi)
      proc.StandardOutput.ReadToEnd()
      |> _.Split([| '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries)
      |> Array.toList
    let tfmMajor = targetFrameworkMajorAt Environment.CurrentDirectory
    sdkCheckFromInputs requirement tfmMajor installedLines
  with ex ->
    fail ".NET SDK" "Could not determine installed .NET SDKs" (sprintf "Run `dotnet --list-sdks` to inspect your installation: %s" ex.Message)

/// Classify a `dotnet fsi` availability probe outcome into a check result.
/// A probe process that had to be killed on timeout is a FAILURE — an fsi that
/// hangs on startup is not usable, and silently passing would hide a broken
/// SDK install.
let checkFsiFromProbe (outcome: FsiProbeOutcome) =
  match outcome with
  | FsiStartedAndExited -> pass "F# Interactive" "dotnet fsi available"
  | FsiTimedOutAndKilled ->
    fail "F# Interactive" (sprintf "dotnet fsi did not start within %gs (probe process killed)" Timeouts.fsiAvailabilityProbe.TotalSeconds)
          "dotnet fsi hung on startup — repair or reinstall the .NET SDK, and make sure `dotnet` resolves to a healthy installation."
  | FsiFailedToStart error ->
    fail "F# Interactive" "dotnet fsi not found" (sprintf "Ensure the .NET SDK is installed and `dotnet` is on your PATH: %s" error)

let checkFsiAvailable () =
  try
    let psi = Diagnostics.ProcessStartInfo("dotnet", "fsi --nologo --exec")
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    psi.UseShellExecute <- false
    psi.CreateNoWindow <- true
    use proc = Diagnostics.Process.Start(psi)
    let exited = proc.WaitForExit(int Timeouts.fsiAvailabilityProbe.TotalMilliseconds)
    match exited with
    | true -> checkFsiFromProbe FsiStartedAndExited
    | false ->
      try proc.Kill()
      with _ -> ()
      checkFsiFromProbe FsiTimedOutAndKilled
  with ex ->
    checkFsiFromProbe (FsiFailedToStart ex.Message)

// This check is intentionally NOT recursive (TopDirectoryOnly) — it only
// looks directly in `dir`. Other surfaces (Mcp.getAvailableProjects,
// DashboardTypes' project resolver) search all subdirectories; this check
// says so explicitly rather than implying it looked everywhere.
let checkFsproj (dir: string) =
  match findFsproj dir with
  | [] ->
    warn ".fsproj files" (sprintf "None found directly in %s (this check does not search subdirectories)" dir)
          "Start `sagefs`, then create a session for the project you want to load from your client or the dashboard. If your .fsproj lives in a subdirectory, point the session at that subdirectory."
  | files ->
    let names = files |> List.map Path.GetFileName |> String.concat ", "
    pass ".fsproj files" (sprintf "%d found directly in %s (not recursive): %s" files.Length dir names)

/// `.SageFs/config.fsx` existence only — NOT evaluation. Evaluating it means
/// running arbitrary user F# in an isolated FSI host (SageFs.ConfigHost),
/// which is neither cheap nor safe to do from a preflight check. Presence is
/// informational either way: the file is optional, so both outcomes Pass.
let checkDirectoryConfig (dir: string) =
  let label = ".SageFs/config.fsx"
  let path = DirectoryConfig.configPath dir
  match File.Exists path with
  | true -> pass label (sprintf "Found %s (existence only — this check does not evaluate it)" path)
  | false -> pass label (sprintf "Not found at %s (optional — only used for solution/project auto-detection or a startup profile)" path)

let checkPort (label: string) (port: int) =
  match isPortFree port with
  | true  -> pass label (sprintf "Port %d available" port)
  | false ->
    fail label (sprintf "Port %d is already in use" port) (SageFsConfig.portInUseAdvice port)

/// How a bound port relates to a locally-probed SageFs daemon. A port held by
/// OUR OWN daemon (the one this check just probed on `mcpPort`) is the
/// expected state right after `sagefs` starts — not the same finding as a
/// genuine conflict with an unrelated process holding the port.
[<RequireQualifiedAccess>]
type PortOwner =
  | Free
  | OurDaemon of pid: int
  | Other

/// Pure decision, no I/O: classify a port's occupancy against an (optional)
/// daemon probe. `daemonInfo` carries both the MCP port and the dashboard
/// port the probed daemon reports, so either port this check runs against can
/// match it.
let classifyPortOwner (port: int) (isFree: bool) (daemonInfo: DaemonInfo option) : PortOwner =
  match isFree with
  | true -> PortOwner.Free
  | false ->
    match daemonInfo with
    | Some info when info.Port = port || info.DashboardPort = port -> PortOwner.OurDaemon info.Pid
    | _ -> PortOwner.Other

/// Daemon-aware port check used by `runAll`: a port occupied by our own
/// already-running daemon passes (with an explanatory detail) instead of
/// failing as though something else were squatting on it.
let checkPortAgainstDaemon (label: string) (port: int) (daemonInfo: DaemonInfo option) : CheckResult =
  match classifyPortOwner port (isPortFree port) daemonInfo with
  | PortOwner.Free ->
    pass label (sprintf "Port %d available" port)
  | PortOwner.OurDaemon pid ->
    pass label (sprintf "Port %d is held by the running SageFs daemon (PID %d) — expected, not a conflict" port pid)
  | PortOwner.Other ->
    fail label (sprintf "Port %d is already in use" port) (SageFsConfig.portInUseAdvice port)

/// Pure rendering of the "SageFs daemon" row from an already-probed result —
/// shares the probe `runAll` already made for the port checks instead of
/// probing a second time.
let checkDaemonFromInfo (daemonInfo: DaemonInfo option) =
  match daemonInfo with
  | Some running ->
    info "SageFs daemon"
         (sprintf
            "Already running (PID %d, port %d, started %s)"
            running.Pid
            running.Port
            (match running.StartedAt with
             | DaemonStart.Reported at -> at.ToString("HH:mm:ss")
             | DaemonStart.NotReported _ -> DaemonStart.describe running.StartedAt))
         "The port checks above count this daemon as expected. Run `sagefs stop` first if you want a fresh start."
  | None ->
    pass "SageFs daemon" "No daemon running — ready to start"

let checkDaemon (mcpPort: int) =
  checkDaemonFromInfo (DaemonState.readOnPort mcpPort)

let classifySessionAuthority (targetDir: string) (sessions: SessionAuthoritySession list) =
  let target = normalizeWorkingDirectory targetDir
  let matches =
    sessions
    |> List.filter (fun session -> normalizeWorkingDirectory session.WorkingDirectory = target)

  match matches with
  | [] -> NoMatchingSession
  | [ session ] -> ExactMatch session
  | many -> Ambiguous many

let checkSessionAuthority (targetDir: string) (sessions: SessionAuthoritySession list option) =
  let label = "Target session authority"
  match sessions with
  | None ->
    info label
      (sprintf "Not checked for %s: no daemon is running yet" targetDir)
      "Start `sagefs`, then rerun `sagefs check` to see which session serves this folder."
  | Some daemonSessions ->
    match classifySessionAuthority targetDir daemonSessions with
    | NoMatchingSession ->
      warn label
        (sprintf "No matching session for %s on the running daemon" targetDir)
        "Create or switch to a session rooted at this target if you expect daemon-backed tooling here."
    | ExactMatch session when String.Equals(session.Status, "Ready", StringComparison.OrdinalIgnoreCase) ->
      pass label
        (sprintf "1 matching session for %s (%s, %s)" targetDir session.Id session.Status)
    | ExactMatch session ->
      warn label
        (sprintf "1 matching session for %s (%s, %s)" targetDir session.Id session.Status)
        "Session authority is unambiguous, but the matching session is not Ready yet."
    | Ambiguous matches ->
      let details =
        matches
        |> List.map (fun session -> sprintf "%s (%s)" session.Id session.Status)
        |> String.concat ", "
      warn label
        (sprintf "%d matching sessions for %s: %s" matches.Length targetDir details)
        "Session authority is ambiguous for this target. Specify the session explicitly or prune duplicates."

let private tryGetDaemonSessions (mcpPort: int) =
  try
    use client = new HttpClient(Timeout = Timeouts.daemonSessionsProbe)
    let response = client.GetAsync(sprintf "http://localhost:%d/api/sessions" mcpPort).Result
    match response.IsSuccessStatusCode with
    | true ->
      let json = response.Content.ReadAsStringAsync().Result
      use doc = JsonDocument.Parse(json)
      let sessions =
        doc.RootElement.GetProperty("sessions").EnumerateArray()
        |> Seq.map (fun session ->
          { Id = session.GetProperty("id").GetString() |> Option.ofObj |> Option.defaultValue ""
            WorkingDirectory = session.GetProperty("workingDirectory").GetString() |> Option.ofObj |> Option.defaultValue ""
            Status = session.GetProperty("status").GetString() |> Option.ofObj |> Option.defaultValue "" })
        |> Seq.toList
      Ok sessions
    | false ->
      Error (sprintf "Daemon returned HTTP %d from /api/sessions" (int response.StatusCode))
  with ex ->
    Error ex.Message

let checkDaemonSessionAuthority (targetDir: string) (mcpPort: int) =
  match DaemonState.readOnPort mcpPort with
  | None ->
    checkSessionAuthority targetDir None
  | Some _ ->
    match tryGetDaemonSessions mcpPort with
    | Ok sessions ->
      checkSessionAuthority targetDir (Some sessions)
    | Error detail ->
      warn "Target session authority"
        (sprintf "Not checked for %s — could not inspect daemon sessions" targetDir)
        (sprintf "The daemon is running, but /api/sessions could not be read: %s" detail)

/// SAGEFS_BIND_HOST must be a loopback form — the daemon refuses to start
/// otherwise (SageFsConfig.LoopbackHost.parse carries the why and the fix).
let checkBindHost () =
  match SageFs.SageFsConfig.BindHost with
  | Ok host ->
    pass "Bind host" (sprintf "Bind host: %s (loopback only)" (SageFs.SageFsConfig.LoopbackHost.urlHost host))
  | Error message ->
    fail "Bind host" "Bind host: SAGEFS_BIND_HOST is not a loopback address — the daemon will not start" message

/// The machine tier the waits are scaled for, and how it was reached. Informational: a slow machine works, it
/// just waits longer, and this is where a person can see that and why.
let checkMachineTier () : CheckResult =
  let factor = MachineTier.factor Timeouts.machineTier
  match MachineStartup.current () with
  | MachineStartup.Established.Done resolution ->
    pass "Machine tier" (sprintf "%s Waits for the machine are scaled %gx." (TierResolutionDescription.describe resolution) factor)
  | MachineStartup.Established.NotYet ->
    pass "Machine tier" (sprintf "Machine tier %s. Waits for the machine are scaled %gx." (MachineTier.toString Timeouts.machineTier) factor)

/// Whether the `sagefs` agent skill in the user's skills folder is the one this build ships (#161). A missing or older skill
/// sends agents to the wrong instructions, so it is a warning that names the one command that fixes it, not a failure.
/// Whether this machine has an agent that loads skills from the user's skills folder. Claude Code keeps `~/.claude`.
[<RequireQualifiedAccess>]
type AgentPresence =
  | ClaudeCodeFound
  | NoAgentFound

/// The skill row, pure over what was found. A missing skill matters to a person whose agent loads skills; for anyone
/// else (a Neovim or VS Code user with no agent) it is a note. A skill from another build is stale for anyone who has it.
let agentSkillResult (status: SkillInstall.SkillStatus) (line: string) (agent: AgentPresence) : CheckResult =
  let why = "The skill is what tells an agent to use the REPL as its inner loop. Other agents can read skills/sagefs/SKILL.md by path."
  match status with
  | SkillInstall.SkillStatus.UpToDate _ -> pass "Agent skill" line
  | SkillInstall.SkillStatus.NotInstalled ->
    (match agent with
     | AgentPresence.NoAgentFound ->
       info "Agent skill" "No agent skill installed, and no Claude Code (~/.claude) on this machine to use one."
         "If you use an AI agent with SageFs, `sagefs install-skill` installs it."
     | AgentPresence.ClaudeCodeFound -> warn "Agent skill" line why)
  | SkillInstall.SkillStatus.NotThisSkill _
  | SkillInstall.SkillStatus.Differs _ -> warn "Agent skill" line why

let checkAgentSkill () : CheckResult =
  let shipped = SkillFiles.shipped ()
  let shippedVersion = SkillInstall.version shipped
  let root = SkillFiles.defaultRoot ()
  let installed = SkillFiles.readInstalled (SkillFiles.skillDirectory root)
  let status = SkillInstall.classify shipped installed
  let agent =
    match Directory.Exists(Path.GetDirectoryName root) with
    | true -> AgentPresence.ClaudeCodeFound
    | false -> AgentPresence.NoAgentFound
  agentSkillResult status (SkillInstall.describe shippedVersion status) agent

/// The two strings the client-path row reads, named so a caller cannot pass them in the wrong order.
type ClientPath = { Exe: string; Path: string }

/// Whether a client that starts `sagefs mcp` from a desktop icon would find this tool. `sagefs setup` registers the bare
/// command, not a path, and a GUI-launched editor does not read a shell's rc files: on 2026-12-06 the registered entry
/// was "command": "sagefs" and a process with PATH=/usr/bin:/bin answered "sagefs: command not found". The check passes
/// when the tool's own directory is on PATH, and otherwise prints the absolute path a user can paste into the client's
/// config.
let clientPathResult (client: ClientPath) : CheckResult =
  let exe = client.Exe
  let path = client.Path
  // The row is about the `sagefs` tool. Run as `dotnet SageFs.dll check`, the process path is the dotnet host, and
  // naming its directory would tell a user to register "/usr/share/dotnet/dotnet mcp", which starts nothing.
  let name = if String.IsNullOrWhiteSpace exe then "" else Path.GetFileNameWithoutExtension exe
  if String.IsNullOrWhiteSpace exe then
    info "Client path" "Client path: the running executable's own path is unknown." "Run `sagefs check` from the installed tool to have it checked."
  elif not (String.Equals(name, "sagefs", StringComparison.OrdinalIgnoreCase)) then
    info "Client path"
      (sprintf "Client path: skipped, because this process is %s and the row is about the installed `sagefs` tool." (Path.GetFileName exe))
      "Run `sagefs check` through the installed tool to have its directory checked."
  else
    let comparer: StringComparer =
      if OperatingSystem.IsWindows() then StringComparer.OrdinalIgnoreCase else StringComparer.Ordinal
    let trim (s: string) = s.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
    let directory = Path.GetDirectoryName exe |> trim
    let onPath =
      path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries ||| StringSplitOptions.TrimEntries)
      |> Array.exists (fun entry -> comparer.Equals(trim entry, directory))
    if onPath then
      pass "Client path" (sprintf "Client path: %s is on PATH, so a client that starts `sagefs mcp` finds it." directory)
    else
      warn "Client path"
        (sprintf "Client path: %s is not on PATH, so a client started from a desktop icon will not find `sagefs`." directory)
        (sprintf "Register the absolute path in the client instead: %s mcp. An editor started from a terminal works because the shell adds that directory to PATH." exe)

let checkClientPath () : CheckResult =
  clientPathResult {
    Exe = Environment.ProcessPath
    Path = Environment.GetEnvironmentVariable "PATH" |> Option.ofObj |> Option.defaultValue "" }

let runAll (dir: string) (mcpPort: int) (dashPort: int) =
  // One probe, shared by both port checks and the daemon row — a port held
  // by THIS daemon is reported as expected on both, not as a conflict.
  let daemonInfo = DaemonState.readOnPort mcpPort
  [ checkDotnetSdk ()
    checkFsiAvailable ()
    checkMachineTier ()
    checkClientPath ()
    checkAgentSkill ()
    checkFsproj dir
    checkDirectoryConfig dir
    checkBindHost ()
    checkPortAgainstDaemon "MCP port"       mcpPort daemonInfo
    checkPortAgainstDaemon "Dashboard port" dashPort daemonInfo
    checkDaemonFromInfo daemonInfo
    checkDaemonSessionAuthority dir mcpPort ]

/// The summary lines, built from the worst result that fired and naming the checks that gave it.
let summary (results: CheckResult list) : string list =
  let labelsOf status =
    results |> List.filter (fun r -> r.Status = status) |> List.map (fun r -> r.Label)
  let named (labels: string list) = String.concat ", " labels
  match labelsOf Status.Fail, labelsOf Status.Warn, labelsOf Status.Info with
  | (_ :: _) as failed, _, _ ->
    [ sprintf "✗  %d check(s) failed: %s. Fix those (each says how above) before running SageFs." failed.Length (named failed) ]
  | [], ((_ :: _) as warned), _ ->
    [ sprintf "⚠  %d warning(s): %s. Nothing failed, so SageFs can run; each warning says what to do above." warned.Length (named warned) ]
  | [], [], [] -> [ "✓  All requested checks passed for the checked target." ]
  | [], [], noted ->
    [ "✓  All requested checks passed for the checked target."
      sprintf "   Notes (nothing to fix): %s." (named noted) ]

/// Print the check results to stdout. Returns the count of failures (for exit code).
let print (results: CheckResult list) =
  let w = 60
  printfn ""
  printfn "  SageFs Environment Check"
  printfn "  %s" (String.replicate w "═")
  for r in results do
    printfn "  %s  %s" r.Icon r.Detail
    match r.Hint with
    | Some h -> printfn "     └─ %s" h
    | None   -> ()
  printfn "  %s" (String.replicate w "─")
  summary results |> List.iter (printfn "  %s")
  printfn ""
  results |> List.filter (fun r -> r.Status = Status.Fail) |> List.length
