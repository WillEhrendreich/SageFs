/// Builds the isolated FSI host (SageFs.FsiHost/) with the PROJECT'S OWN SDK and caches the result.
///
/// The host is compiled by that SDK's fsc against that SDK's FSharp.Compiler.Service and FSharp.Core, so the
/// FSI session that runs a user's code is exactly the SDK's FSI and shares no assembly with SageFs. A host is
/// built once per (SDK version, exact host sources) and cached under `<cacheRoot>/<key>/`; building took
/// 7 to 11 seconds on one development machine. The sources are embedded in this assembly, so there is no path to find or package.
module SageFs.FsiHostBuild

open System
open System.Diagnostics
open System.IO
open System.Reflection
open System.Security.Cryptography
open System.Text
open System.Threading
open SageFs.ProcessEnvironment

/// The oldest SDK whose F# compiler can build the embedded host sources.
/// SageFs ships for net10 and net11; an older SDK left installed on a machine
/// is not a target, and its compiler cannot parse syntax the host uses (for
/// example `string | null`). Installing an old SDK must not turn a healthy
/// checkout into a failing build, so callers filter installed SDKs by this.
let minimumHostSdkMajor = 10

/// Installed SDK versions the tool supports. An SDK whose version cannot be
/// read is kept: the build itself will say why it cannot be used, and a guess
/// here would hide that reason.
let supportedSdkVersions (versions: string list) : string list =
  versions
  |> List.filter (fun version ->
    match SageFs.SdkChoice.SdkVersion.parse version with
    | Some parsed -> parsed.Major >= minimumHostSdkMajor
    | None -> true)

/// The files that make up the host project, in the order they are written.
let hostSourceNames =
  [ "FsiHost.fsproj"
    "Measures.fs"
    "Utils.fs"
    "FsiNaming.fs"
    "SettingsSnapshot.fs"
    "MachineTier.fs"
    "Timeouts.fs"
    "EvalCost.fs"
    "PrintLimits.fs"
    "FsiPrintConfig.fs"
    "DevReloadMode.fs"
    "EditorLink.fs"
    "NativeResolution.fs"
    "Instrumentation.fs"
    "FSharpSpelling.fs"
    "LiveValueTree.fs"
    "DirectoryConfigTypes.fs"
    "ConfigDsl.fs"
    "ThreadSandbox.fs"
    "GuardCoverage.fs"
    "GuardRuntime.fs"
    "GuardIl.fs"
    "DetourLedger.fs"
    "GuardReachability.fs"
    "GuardPatcher.fs"
    "ClickLifecycle.fs"
    "MemberEvaluation.fs"
    "TestProviderTypes.fs"
    "LiveTestingTypes.fs"
    "LiveTestingRequests.fs"
    "LiveTestingCategories.fs"
    "CoverageProbes.fs"
    "LiveTestingInstrumentation.fs"
    "ReflectionDiscovery.fs"
    "ReflectionTestExecutor.fs"
    "LiveTestingExecutors.fs"
    "DevReload.fs"
    "EntryProbes.fs"
    "ValueReads.fs"
    "GenericReload.fs"
    "ValueReadTracking.fs"
    "QualifiedNameMatch.fs"
    "HotReloadCore.fs"
    "DevReloadMiddleware.fs"
    "DevReloadInjector.fs"
    "devreload.js"
    "HostAgent.fs"
    "FsiProtocol.fs"
    "FcsQueries.fs"
    "Program.fs" ]

/// Whether a host had to be built now or was already in the cache. The path is the host's entry assembly.
type HostBuild =
  | Built of dll: string
  | Reused of dll: string

/// Why running an external process failed.
type ProcessFailure =
  | CouldNotStart of file: string * detail: string
  | TimedOut of command: string * timeoutMs: int
  | ExitedWith of command: string * exitCode: int * output: string

let describeProcessFailure (failure: ProcessFailure) : string =
  match failure with
  | CouldNotStart(file, detail) -> sprintf "could not run `%s`: %s" file detail
  | TimedOut(command, timeoutMs) -> sprintf "`%s` did not finish within %d ms" command timeoutMs
  | ExitedWith(command, exitCode, output) -> sprintf "`%s` exited with %d:\n%s" command exitCode output

/// Why a host could not be built or found.
type HostBuildError =
  | EmbeddedSourceMissing of name: string
  | SdkUnavailable of workingDir: string * failure: ProcessFailure
  | BuildLockUnavailable of path: string * detail: string
  | BuildFailed of sdkVersion: string * failure: ProcessFailure
  | BuildOutputMissing of dll: string
  | HarmonyUnavailable of path: string * detail: string
  | FSharpCoreVariantUnavailable of fsharpCore: string * detail: string

/// The one place a build error becomes text; every case says what to do about it where the user can act.
let describeBuildError (error: HostBuildError) : string =
  match error with
  | EmbeddedSourceMissing name -> sprintf "the FSI host source '%s' is not embedded in SageFs.Core (a broken SageFs build)" name
  | SdkUnavailable(workingDir, failure) ->
    sprintf
      "Could not determine the .NET SDK for %s: %s\nInstall the .NET SDK from https://dotnet.microsoft.com/download or fix the SDK version in global.json."
      workingDir
      (describeProcessFailure failure)
  | BuildLockUnavailable(path, detail) -> sprintf "could not take the FSI host build lock %s: %s" path detail
  | BuildFailed(sdkVersion, failure) ->
    sprintf "Building the FSI host with .NET SDK %s failed. Make sure that SDK is installed.\n%s" sdkVersion (describeProcessFailure failure)
  | BuildOutputMissing dll -> sprintf "the FSI host build succeeded but %s is missing" dll
  | HarmonyUnavailable(path, detail) ->
    sprintf "the FSI host's agent needs SageFs's Harmony (%s), which could not be prepared: %s (a broken SageFs install: reinstall the tool)" path detail
  | FSharpCoreVariantUnavailable(fsharpCore, detail) ->
    sprintf
      "this project pins a newer FSharp.Core (%s) than the host's, and the host could not be prepared to run on it: %s. Check that the SageFs host cache folder is writable and has room."
      fsharpCore
      detail

/// Pure: the cache directory name for an SDK version and the exact host sources. Any change to either changes it.
let cacheKey (sdkVersion: string) (sources: (string * string) list) : string =
  let material =
    sources
    |> List.sortBy fst
    |> List.map (fun (name, content) -> name + "\n" + content)
    |> String.concat "\u0000"
  let hash = SHA256.HashData(Encoding.UTF8.GetBytes(sdkVersion + "\u0001" + material))
  sprintf "sdk-%s-%s" sdkVersion (Convert.ToHexString(hash).Substring(0, 12).ToLowerInvariant())

/// Pure: the global.json that pins the build to exactly one SDK (no roll-forward, previews allowed).
let globalJson (sdkVersion: string) : string =
  sprintf """{"sdk":{"version":"%s","rollForward":"disable","allowPrerelease":true}}""" sdkVersion

/// Runtime tiering knobs for the build's own processes (MSBuild and fsc), on top of what they inherit. Tiered PGO instruments first-tier
/// code and recompiles from the profile; a build that lives ten seconds never earns that back. Measured on a cold host build: 15% less CPU and
/// 19% less wall time. These change how fast the compiler runs and never what it emits, so they are not part of the cache key.
let hostBuildRuntimeEnvironment : (string * string) list = [ "DOTNET_TieredPGO", "0" ]

/// The assembly identity the host's Harmony carries. It is NOT `0Harmony`: a project that references Lib.Harmony must never
/// collide with the agent's own copy, so the agent's is a differently-named assembly of the same build.
[<Literal>]
let HostHarmonyName = "SageFs.HostHarmony"

/// Pure over bytes: the same assembly under another simple name. Types and namespaces are untouched (`HarmonyLib.*`), so
/// source compiled against it is identical; only the identity the loader binds by changes.
let renameAssembly (newName: string) (source: byte[]) : byte[] =
  use input = new MemoryStream(source)
  use assembly = Mono.Cecil.AssemblyDefinition.ReadAssembly input
  assembly.Name.Name <- newName
  assembly.MainModule.Name <- newName + ".dll"
  use output = new MemoryStream()
  assembly.Write output
  output.ToArray()

/// SageFs's Harmony, renamed for the host: (its bytes, a hash that identifies them for the cache key).
let hostHarmony () : Result<byte[] * string, HostBuildError> =
  let path = typeof<HarmonyLib.Harmony>.Assembly.Location
  try
    let renamed = renameAssembly HostHarmonyName (File.ReadAllBytes path)
    Ok(renamed, Convert.ToHexString(SHA256.HashData renamed).ToLowerInvariant())
  with ex ->
    Error(HarmonyUnavailable(path, ex.Message))

let private readEmbedded (name: string) : Result<string, HostBuildError> =
  match Assembly.GetExecutingAssembly().GetManifestResourceStream("FsiHost/" + name) with
  | null -> Error(EmbeddedSourceMissing name)
  | stream ->
    use stream = stream
    use reader = new StreamReader(stream, Encoding.UTF8)
    Ok(reader.ReadToEnd())

/// The embedded host sources as (file name, content).
let embeddedSources () : Result<(string * string) list, HostBuildError> =
  hostSourceNames
  |> List.fold
       (fun acc name ->
         acc |> Result.bind (fun sources -> readEmbedded name |> Result.map (fun content -> (name, content) :: sources)))
       (Ok [])
  |> Result.map List.rev

let private runCaptureWith
  (environment: (string * string) list)
  (file: string)
  (arguments: string list)
  (workingDir: string)
  (timeoutMs: int)
  : Result<string, ProcessFailure> =
  let command = file + " " + String.concat " " arguments
  let psi = ProcessStartInfo(file)
  for argument in arguments do
    psi.ArgumentList.Add argument
  psi.WorkingDirectory <- workingDir
  psi.RedirectStandardOutput <- true
  psi.RedirectStandardError <- true
  psi.UseShellExecute <- false
  psi.CreateNoWindow <- true
  // See SageFs.ProcessEnvironment for why this scrub exists and what it strips
  // (Ionide.ProjInfo pins MSBuild's own resolution variables on this process;
  // every child would otherwise inherit them and load the wrong SDK's MSBuild).
  applyTo psi (("DOTNET_NOLOGO", "1") :: ("DOTNET_CLI_TELEMETRY_OPTOUT", "1") :: environment)
  try
    use proc = Process.Start psi
    // Drain both pipes concurrently or a chatty child deadlocks before it exits.
    let stdout' = proc.StandardOutput.ReadToEndAsync()
    let stderr' = proc.StandardError.ReadToEndAsync()
    match proc.WaitForExit timeoutMs with
    | false ->
      (try proc.Kill true with _ -> ())
      Error(TimedOut(command, timeoutMs))
    | true ->
      let output = stdout'.Result + stderr'.Result
      match proc.ExitCode with
      | 0 -> Ok output
      | code -> Error(ExitedWith(command, code, output))
  with ex ->
    Error(CouldNotStart(file, ex.Message))

/// The same, with nothing added to the environment.
let private runCapture (file: string) (arguments: string list) (workingDir: string) (timeoutMs: int) : Result<string, ProcessFailure> =
  runCaptureWith [] file arguments workingDir timeoutMs

/// Which SDK builds the host, and which dotnet owns it. They are not always the
/// same install: an Arcade repo (dotnet/fsharp, dotnet/runtime, most of
/// dotnet/*) ships its SDK inside the checkout and points global.json at it
/// with `"paths": [".dotnet", "$host$"]`. Resolving the version from the
/// project's directory finds that SDK, but the host is built somewhere else,
/// where the repo's .dotnet isn't on the search path. Carrying the root along
/// is what makes the build use the SDK the project actually asked for.
type SdkSelection = { Version: string; DotnetRoot: string option }

module SdkSelection =
  /// The muxer to build with: the SDK's own, when it lives outside the default
  /// install, and the one we already have otherwise.
  let muxer (fallback: string) (selection: SdkSelection) : string =
    match selection.DotnetRoot with
    | None -> fallback
    | Some root ->
      let candidates = [ Path.Combine(root, "dotnet.exe"); Path.Combine(root, "dotnet") ]
      match candidates |> List.tryFind File.Exists with
      | Some muxer -> muxer
      | None -> fallback

/// Pure: the dotnet root that owns `version`, from `dotnet --list-sdks` output
/// ("11.0.100 [/path/to/.dotnet/sdk]"). The root is the sdk directory's parent.
let sdkRootOf (version: string) (listSdksOutput: string) : string option =
  listSdksOutput.Split([| '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries)
  |> Array.tryPick (fun line ->
    let line = line.Trim()
    let openAt = line.IndexOf '['
    let closeAt = line.LastIndexOf ']'
    match openAt > 0 && closeAt > openAt with
    | false -> None
    | true ->
      match line.Substring(0, openAt).Trim() = version with
      | false -> None
      | true -> line.Substring(openAt + 1, closeAt - openAt - 1).Trim() |> Path.GetDirectoryName |> Option.ofObj)

/// The SDK version `dotnet` would use in `workingDir` (honouring global.json).
let resolveSdkVersion (dotnet: string) (workingDir: string) : Result<string, HostBuildError> =
  runCapture dotnet [ "--version" ] workingDir (int Timeouts.dotnetSdkQuery.TotalMilliseconds)
  |> Result.map (fun output -> output.Trim())
  |> Result.mapError (fun failure -> SdkUnavailable(workingDir, failure))

/// The SDK for `workingDir`, and where it lives. Listing from the project's own
/// directory is what makes a repo-local SDK visible at all.
let resolveSdk (dotnet: string) (workingDir: string) : Result<SdkSelection, HostBuildError> =
  resolveSdkVersion dotnet workingDir
  |> Result.map (fun version ->
    let root =
      runCapture dotnet [ "--list-sdks" ] workingDir (int Timeouts.dotnetSdkQuery.TotalMilliseconds)
      |> Result.toOption
      |> Option.bind (sdkRootOf version)
    { Version = version; DotnetRoot = root })

/// Pure: the SDK versions in `dotnet --list-sdks` output ("10.0.401 [/home/x/.dotnet/sdk]" per line).
let parseSdkList (output: string) : string list =
  output.Split([| '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries)
  |> Array.choose (fun line ->
    let version = line.Trim().Split(' ').[0]
    match version.Length > 0 && Char.IsDigit version.[0] with
    | true -> Some version
    | false -> None)
  |> Array.toList

/// Every SDK installed on this machine. The host must build with each of them: FCS's API differs between SDKs.
let installedSdkVersions (dotnet: string) : Result<string list, HostBuildError> =
  runCapture dotnet [ "--list-sdks" ] (Path.GetTempPath()) (int Timeouts.dotnetSdkQuery.TotalMilliseconds)
  |> Result.map parseSdkList
  |> Result.mapError (fun failure -> SdkUnavailable(Path.GetTempPath(), failure))

/// Cross-process lock so two sessions starting together build a given host once. Held for the whole build.
let private withBuildLock (lockPath: string) (timeoutMs: int) (work: unit -> Result<'a, HostBuildError>) : Result<'a, HostBuildError> =
  let deadline = DateTime.UtcNow.AddMilliseconds(float timeoutMs)
  let rec acquire () =
    try
      Ok(new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
    with
    | :? IOException when DateTime.UtcNow < deadline ->
      // `ensureBuiltWith` is a whole synchronous build that its async callers hand to `Task.Run`, so this poll parks the
      // thread that is already doing the build, and it gives up at `hostBuildLockWait`.
      Thread.Sleep Timeouts.hostBuildLockPoll
      acquire ()
    | ex -> Error(BuildLockUnavailable(lockPath, ex.Message))
  match acquire () with
  | Error reason -> Error reason
  | Ok handle ->
    use _ = handle
    work ()

/// Record that a session is about to run this host, so the cache can tell one in use from one nobody has used
/// for a month (workspace hygiene prunes by that age). Best effort: a host that cannot be marked is only judged
/// by its directory's own time, which is the safe direction for a host that was just built.
[<Literal>]
let HostLastUsedMarker = ".last-used"

let private markUsed (directory: string) : unit =
  try File.WriteAllText(Path.Combine(directory, HostLastUsedMarker), DateTime.UtcNow.ToString "o")
  with _ -> ()

/// The environment the host's `dotnet build` runs in: what every SageFs build gets, the tiering knobs, and the
/// SDK root when the project pinned a repo-local SDK. DOTNET_ROOT is inherited, and it points at whichever
/// install started us. A repo-local SDK loses to it: the muxer runs, then MSBuild loads its targets from the
/// inherited root instead. Point the whole build at the SDK the project asked for.
let hostBuildEnvironment (dotnet: string) (selection: SdkSelection) : (string * string) list =
  ProcessEnvironment.buildEnvironment
  @ hostBuildRuntimeEnvironment
  @ (match selection.DotnetRoot with
     | None -> []
     | Some root -> [ "DOTNET_ROOT", root; "DOTNET_HOST_PATH", SdkSelection.muxer dotnet selection ])

/// Ensure a host built by `selection`'s SDK exists under `cacheRoot`, building it if not.
let ensureBuiltWith (dotnet: string) (selection: SdkSelection) (cacheRoot: string) : Result<HostBuild, HostBuildError> =
  let sdkVersion = selection.Version
  let dotnet = SdkSelection.muxer dotnet selection
  embeddedSources ()
  |> Result.bind (fun sources ->
    hostHarmony ()
    |> Result.bind (fun (harmonyBytes, harmonyHash) ->
    // The renamed Harmony is part of what the host is built from, so it is part of the key.
    let directory = Path.Combine(cacheRoot, cacheKey sdkVersion ((HostHarmonyName + ".dll", harmonyHash) :: sources))
    let dll = Path.Combine(directory, "bin", "FsiHost.dll")
    let stamp = Path.Combine(directory, ".built")
    let isBuilt () = File.Exists stamp && File.Exists dll
    match isBuilt () with
    | true ->
      markUsed directory
      Ok(Reused dll)
    | false ->
      Directory.CreateDirectory directory |> ignore
      withBuildLock (Path.Combine(directory, ".lock")) (int Timeouts.hostBuildLockWait.TotalMilliseconds) (fun () ->
        // Another session may have finished the build while we waited for the lock.
        match isBuilt () with
        | true ->
          markUsed directory
          Ok(Reused dll)
        | false ->
          let source = Path.Combine(directory, "src")
          Directory.CreateDirectory source |> ignore
          for name, content in sources do
            File.WriteAllText(Path.Combine(source, name), content)
          File.WriteAllBytes(Path.Combine(source, HostHarmonyName + ".dll"), harmonyBytes)
          File.WriteAllText(Path.Combine(source, "global.json"), globalJson sdkVersion)
          runCaptureWith
            (hostBuildEnvironment dotnet selection)
            dotnet
            [ "build"; "FsiHost.fsproj"; "-c"; "Release"; "-o"; Path.Combine(directory, "bin"); "--nologo"; "-v"; "q" ]
            source
            (int Timeouts.hostBuildRun.TotalMilliseconds)
          |> Result.mapError (fun failure -> BuildFailed(sdkVersion, failure))
          |> Result.bind (fun _ ->
            match File.Exists dll with
            | false -> Error(BuildOutputMissing dll)
            | true ->
              File.WriteAllText(stamp, sdkVersion)
              markUsed directory
              Ok(Built dll)))))

/// The files of a built host that must be real copies in a variant. The runtime resolves the app's folder
/// from the host dll's real path, so a symlinked FsiHost.dll would run beside the ORIGINAL FSharp.Core.
let private variantCopies = [ "FsiHost.dll"; "FsiHost.pdb"; "FsiHost.deps.json"; "FsiHost.runtimeconfig.json"; "FsiHost"; "FsiHost.exe" ]

/// What the variant's FSharp.Core replaces. Its xml docs and satellite resources belong to the host's build.
[<Literal>]
let private FSharpCoreFile = "FSharp.Core.dll"

let private linkOrCopyFile (source: string) (destination: string) : unit =
  try File.CreateSymbolicLink(destination, source) |> ignore
  with _ -> File.Copy(source, destination)

let rec private linkOrCopyDirectory (source: string) (destination: string) : unit =
  try Directory.CreateSymbolicLink(destination, source) |> ignore
  with _ ->
    Directory.CreateDirectory destination |> ignore
    for file in Directory.GetFiles source do
      File.Copy(file, Path.Combine(destination, Path.GetFileName file))
    for directory in Directory.GetDirectories source do
      linkOrCopyDirectory directory (Path.Combine(destination, Path.GetFileName directory))

/// A copy of the built host at `hostDll` that runs on `fsharpCore` instead of the SDK's own FSharp.Core.
///
/// This is how a project that pins a NEWER FSharp.Core gets it in the host. The runtime will not take a
/// newer copy of an app-local assembly from an extra dependency manifest (the host's own FSharp.Core is
/// listed in its manifest, and the app wins), and a default-context load of a second FSharp.Core is
/// refused. What does work is a host whose FSharp.Core IS the project's. FSharp.Core is backward
/// compatible, so the host's compiler service, compiled against the SDK's, runs on the newer one.
///
/// The variant is content-addressed (host folder + the SHA-256 of the FSharp.Core), built once behind a
/// cross-process lock, and cheap: only the files that must be real are copied; the rest are symbolic
/// links to the original host (copies on a platform that refuses links).
let ensureFSharpCoreVariant (hostDll: string) (fsharpCore: string) : Result<string, HostBuildError> =
  let fail (detail: string) = Error(FSharpCoreVariantUnavailable(fsharpCore, detail))
  try
    let hostBin = Path.GetDirectoryName(hostDll: string)
    let hostRoot = Path.GetDirectoryName(hostBin: string)
    let hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes fsharpCore)).Substring(0, 12).ToLowerInvariant()
    let variantRoot = hostRoot + "+fsharp-core-" + hash
    let variantBin = Path.Combine(variantRoot, "bin")
    let variantDll = Path.Combine(variantBin, "FsiHost.dll")
    let stamp = Path.Combine(variantRoot, ".built")
    let isBuilt () = File.Exists stamp && File.Exists variantDll
    match isBuilt () with
    | true -> Ok variantDll
    | false ->
      Directory.CreateDirectory variantRoot |> ignore
      withBuildLock (Path.Combine(variantRoot, ".lock")) (int Timeouts.hostBuildLockWait.TotalMilliseconds) (fun () ->
        match isBuilt () with
        | true -> Ok variantDll
        | false ->
          // A half-built folder from a crash is not a variant.
          (match Directory.Exists variantBin with
           | true -> Directory.Delete(variantBin, true)
           | false -> ())
          Directory.CreateDirectory variantBin |> ignore
          for file in Directory.GetFiles hostBin do
            let name = Path.GetFileName file
            let destination = Path.Combine(variantBin, name)
            match name with
            | FSharpCoreFile -> File.Copy(fsharpCore, destination)
            | "FSharp.Core.xml" -> ()
            | _ when List.contains name variantCopies -> File.Copy(file, destination)
            | _ -> linkOrCopyFile file destination
          for directory in Directory.GetDirectories hostBin do
            linkOrCopyDirectory directory (Path.Combine(variantBin, Path.GetFileName directory))
          File.WriteAllText(stamp, fsharpCore)
          Ok variantDll)
  with ex -> fail ex.Message

/// Kept for callers that already know the version and nothing about where it lives.
let ensureBuilt (dotnet: string) (sdkVersion: string) (cacheRoot: string) : Result<HostBuild, HostBuildError> =
  ensureBuiltWith dotnet { Version = sdkVersion; DotnetRoot = None } cacheRoot
