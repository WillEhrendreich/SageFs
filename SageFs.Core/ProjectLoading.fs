module SageFs.ProjectLoading

open System
open System.Diagnostics
open System.IO
open System.Xml.Linq

open FSharp.Compiler.CodeAnalysis
open Ionide.ProjInfo

open Ionide.ProjInfo.Types
open SageFs.Utils

type FileName = string
type DllName = string
type DirName = string

/// Why a session's projects did not come from MSBuild evaluation.
[<RequireQualifiedAccess>]
type FallbackCause =
  /// The project loader threw.
  | Threw of message: string
  /// The loader returned no projects and no error: MSBuild evaluation failed
  /// in-process without saying so.
  | ReturnedNothing
  /// Not tried on purpose: the project's SDK is a newer major than SageFs's own
  /// runtime, and loading that SDK's MSBuild in-process would corrupt it.
  | SkippedNewerSdk of sdkMajor: int * hostMajor: int

/// Something the FSI host could not make right for a project, and that the user has to be told about.
/// Each of these used to be a log line: a session that is Ready and Healthy while one of them holds
/// is a session that will give a wrong answer or an unhelpful exception later, with nothing to say why.
[<RequireQualifiedAccess>]
type HostConcern =
  /// The runtime the project needs could not be read (a runtimeconfig.json that is not JSON, names no
  /// framework, or names a version nobody can parse), so the host's default runtime was used on a guess.
  | RuntimeUndetermined of reason: string
  /// MSBuild evaluated the project to a target framework that is not a moniker SageFs recognises, so it
  /// could not say whether the host can load it.
  | TargetFrameworkUnrecognised of tfm: string * reason: string
  /// The project's FSharp.Core call sites could not be redirected to the project's own build, so code
  /// that calls a member the host's FSharp.Core lacks will throw MissingMethodException.
  | FSharpCoreRewriteFailed of assembly: string * detail: string
  /// The project references a FSharp.Compiler.Service that is not the one the host runs on. One process
  /// holds one, and the host's own code is compiled against the SDK's, so the project's copy cannot
  /// replace it.
  | CompilerServiceShadowed of projectVersion: string * hostVersion: string * hostSdk: string

/// How a project's options reached the session.
[<RequireQualifiedAccess>]
type LoadMode =
  | Evaluated
  /// MSBuild evaluated the project, and the host could not make everything right for it. The session
  /// evaluates code, so it is Degraded, not Failed; `concerns` is never empty.
  | EvaluatedWithConcerns of concerns: HostConcern list
  /// Parsed from the .fsproj by hand. Source files load and code evaluates, but
  /// there is no build output, so there is nothing to run and nothing to patch.
  | ManualFallback of cause: FallbackCause

module HostConcern =
  /// The concern and what to do about it, in words a reader can act on. Never blank.
  let describe (concern: HostConcern) : string =
    match concern with
    | HostConcern.RuntimeUndetermined reason ->
      sprintf
        "SageFs could not tell which .NET runtime this project needs (%s), so it started the session on the default runtime as a guess. Rebuild the project (dotnet build) so its runtimeconfig.json is rewritten, then hard_reset_fsi_session."
        reason
    | HostConcern.TargetFrameworkUnrecognised(tfm, reason) ->
      sprintf
        "This project targets '%s' and SageFs cannot say whether its FSI host can load that (%s). The session started anyway; if it fails to load the project's assemblies, target a plain netX.0 framework."
        tfm
        reason
    | HostConcern.FSharpCoreRewriteFailed(assembly, detail) ->
      sprintf
        "SageFs could not redirect %s to the project's own FSharp.Core (%s), so it runs against the host's FSharp.Core. Code that calls a member only the project's build has will throw MissingMethodException. Building the project with `dotnet build -c Release` inlines most of those calls away."
        assembly
        detail
    | HostConcern.CompilerServiceShadowed(projectVersion, hostVersion, hostSdk) ->
      sprintf
        "This project references FSharp.Compiler.Service %s, but the FSI host runs on .NET SDK %s's FSharp.Compiler.Service %s, and one process holds one. Code that calls a compiler-service member the host's copy lacks will throw MissingMethodException or TypeLoadException. Pin the SDK that ships FSharp.Compiler.Service %s in global.json and the session gets a host built with it."
        projectVersion
        hostSdk
        hostVersion
        projectVersion

/// A project SDK newer than SageFs's runtime: `dotnet tool install` picks the net10.0 or net11.0 build by the SDK it
/// runs under, and keeps it through updates. The SDK refusal, the in-process skip and the loader failure say this.
module NewerSdkAdvice =
  let reinstallRecipe (neededMajor: int) : string =
    sprintf "To get the net%d.0 build of SageFs: install the .NET %d SDK, run `sagefs stop` (with the service, `systemctl --user stop sagefs`), then `dotnet tool uninstall --global SageFs`, then `dotnet tool install --global SageFs` from a folder where `dotnet --version` prints %d.x (your home directory, when no global.json there pins an older SDK). `sagefs --version` then says net%d.0." neededMajor neededMajor neededMajor neededMajor
  let describe (cause: {| ProjectSdkMajor: int; RuntimeMajor: int |}) : string =
    sprintf "This project's .NET SDK is %d.x, newer than the .NET %d this SageFs runs on, so its MSBuild cannot load in-process. %s If the project also builds on .NET %d, pinning an installed SDK %d.x with a global.json in its folder works too (`dotnet --list-sdks` lists them)." cause.ProjectSdkMajor cause.RuntimeMajor (reinstallRecipe cause.ProjectSdkMajor) cause.RuntimeMajor cause.RuntimeMajor

module FallbackCause =
  let private whatToDo =
    "Run `dotnet build` on the project and read the first MSBuild error. A session loaded this way can evaluate code but cannot run_app or hot reload."

  /// The cause and what to do about it, in words a reader can act on. Never blank.
  let describe (cause: FallbackCause) : string =
    match cause with
    | FallbackCause.Threw message when not (String.IsNullOrWhiteSpace message) ->
      sprintf "MSBuild evaluation failed: %s. %s" message whatToDo
    | FallbackCause.Threw _ ->
      sprintf "MSBuild evaluation failed with no message. %s" whatToDo
    | FallbackCause.ReturnedNothing ->
      sprintf "MSBuild evaluation failed in-process without reporting an error (the project loader returned no projects). %s" whatToDo
    | FallbackCause.SkippedNewerSdk (sdkMajor, hostMajor) ->
      sprintf "%s %s" (NewerSdkAdvice.describe {| ProjectSdkMajor = sdkMajor; RuntimeMajor = hostMajor |}) whatToDo

/// Project role classification for session management.
/// Determines which projects are suitable for hot-reloading vs. testing.
type ProjectRole =
  | Executable    // Has OutputType = Exe and is meant to be run as a web app
  | Library       // Shared libraries, static assemblies
  | Test          // Test projects (contained in test packages or marked with IsTestProject)

/// A loaded project with its role. The entry point of an executable is not
/// stored here: the compiled assembly's Assembly.EntryPoint is authoritative.
and ClassifiedProject = {
  Path: string
  Role: ProjectRole
  PackageRefs: string list
  LoadMode: LoadMode
  /// Whether the project's compiled assembly is one a hot-reload patch can be trusted
  /// to reach, read from the assembly itself when the project was evaluated.
  Build: BuildOptimization
}

/// Minimal manual .fsproj parse used as a fallback when Ionide's workspace
/// loader silently returns zero projects (MSBuild evaluation can fail
/// in-process without throwing). Produces FSharpProjectOptions directly so
/// warm-up still finds source files and can open namespaces.
module ManualProjectParse =

  let private xname (local: string) = XName.Get(local)

  let rec private collectSourceFiles (projPath: string) (visited: Set<string>) (acc: FileName list) =
    let full = Path.GetFullPath projPath
    match visited.Contains full with
    | true -> acc, visited
    | false ->
      let visited' = visited.Add full
      match File.Exists full with
      | false -> acc, visited'
      | true ->
        try
          let doc = XDocument.Load full
          let dir = Path.GetDirectoryName full
          let ns = doc.Root.Attribute(xname "xmlns") |> Option.ofObj |> Option.map (fun a -> XNamespace.Get a.Value) |> Option.defaultValue (XNamespace.None)
          let compileIncludes =
            doc.Descendants(ns + "Compile")
            |> Seq.choose (fun el -> el.Attribute(xname "Include") |> Option.ofObj |> Option.map (fun a -> a.Value))
            |> Seq.map (fun inc -> Path.GetFullPath(Path.Combine(dir, inc.Replace('\\', Path.DirectorySeparatorChar))))
            |> Seq.filter (fun p -> p.EndsWith(".fs", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".fsx", StringComparison.OrdinalIgnoreCase))
            |> Seq.filter File.Exists
            |> Seq.toList
          // Recurse into ProjectReferences
          let refs =
            doc.Descendants(ns + "ProjectReference")
            |> Seq.choose (fun el -> el.Attribute(xname "Include") |> Option.ofObj |> Option.map (fun a -> a.Value))
            |> Seq.map (fun inc -> Path.GetFullPath(Path.Combine(dir, inc.Replace('\\', Path.DirectorySeparatorChar))))
            |> Seq.toList
          let recAcc, recVisited =
            refs |> List.fold (fun (a, v) r -> collectSourceFiles r v a) (acc, visited')
          recAcc @ compileIncludes, recVisited
        with _ ->
          acc, visited'

  /// Which of an Arcade-style repo's `artifacts` subdirectories to look in.
  [<RequireQualifiedAccess>]
  type ArcadeKind =
    | Bin
    | Obj

  module ArcadeKind =
    let directoryName (kind: ArcadeKind) : string =
      match kind with
      | ArcadeKind.Bin -> "bin"
      | ArcadeKind.Obj -> "obj"

  /// A project as the Arcade-layout walk sees it: the directory it starts from and the project file's name.
  type ArcadeProject = { StartDirectory: string; ProjectFile: string }

  /// Arcade-style repos (fsharp/fsharp-compiler-services, dotnet/runtime,
  /// dotnet/sdk, and other .NET-eng-templated repos) route ALL build output
  /// through `<repoRoot>/artifacts/bin/<ProjectName>/<Config>/<Tfm>/` and
  /// never create a `<projectDir>/bin/` at all — confirmed on
  /// fsharp-compiler-services: `src/Compiler/` has no `bin/` anywhere under
  /// it, real output lives at `artifacts/bin/FSharp.Compiler.Service/`. The
  /// conventional-layout probe below finds nothing there and reports "not
  /// built yet" on a project that IS built. Walk up from the project's own
  /// directory looking for an ancestor `artifacts/bin/<ProjectName>/` —
  /// bounded (8 levels) so a project with no Arcade layout anywhere in its
  /// ancestry (the common case) doesn't walk to the filesystem root.
  let arcadeDir (kind: ArcadeKind) (project: ArcadeProject) : string option =
    let projectName = Path.GetFileNameWithoutExtension project.ProjectFile
    let kindDirectory = ArcadeKind.directoryName kind
    let rec walk (dir: string) (depth: int) =
      match depth > 8 with
      | true -> None
      | false ->
        let candidate = Path.Combine(dir, "artifacts", kindDirectory, projectName)
        match Directory.Exists candidate with
        | true -> Some candidate
        | false ->
          match Path.GetDirectoryName dir with
          | null
          | "" -> None
          | parent when parent = dir -> None
          | parent -> walk parent (depth + 1)
    walk project.StartDirectory 0

  /// `artifacts/bin/<ProjectName>` of an Arcade-style repo, found from the project's directory (see `arcadeDir`).
  let arcadeBinDir (project: ArcadeProject) : string option =
    arcadeDir ArcadeKind.Bin project

  /// The restore's `project.assets.json` for `projPath`: the conventional `<projectDir>/obj/` one, or the Arcade-style
  /// `artifacts/obj/<ProjectName>/` one found in an ancestor directory. `None` when the project was never restored.
  let assetsFile (projPath: string) : string option =
    let projDir = Path.GetDirectoryName(Path.GetFullPath projPath)
    let conventional = Path.Combine(projDir, "obj", "project.assets.json")
    match File.Exists conventional with
    | true -> Some conventional
    | false ->
      arcadeDir ArcadeKind.Obj { StartDirectory = projDir; ProjectFile = projPath }
      |> Option.map (fun dir -> Path.Combine(dir, "project.assets.json"))
      |> Option.filter File.Exists

  /// The package assemblies each project's restore says it carries. A class library's build output does not hold
  /// them, so the fallback's `bin` collection misses every package of a library (only an executable's or a test
  /// project's `bin` has copies). A project with no restore, or one whose restore cannot be read, adds nothing and
  /// says so.
  let collectPackageReferences (logger: ILogger) (runtimeMajor: int) (projPaths: string list) : DllName list =
    projPaths
    |> List.collect (fun projPath ->
      match assetsFile projPath with
      | None ->
        logger.LogWarning (sprintf "  No restore (obj/project.assets.json) for %s, so its packages are not referenced" (Path.GetFileName projPath))
        []
      | Some assets ->
        let reading =
          try
            ManagedAssets.read Directory.Exists File.Exists runtimeMajor (File.ReadAllText assets)
          with
          | :? IOException as ex -> RestoreUnreadable ex.Message
          | :? UnauthorizedAccessException as ex -> RestoreUnreadable ex.Message
        match reading with
        | AssembliesRead dlls ->
          logger.LogInfo (sprintf "  Collected %d package assembly(ies) from the restore of %s" (List.length dlls) (Path.GetFileName projPath))
          dlls
        | RestoreUnreadable reason ->
          logger.LogWarning (sprintf "  Could not read the restore of %s (%s), so its packages are not referenced" (Path.GetFileName projPath) reason)
          [])
    |> List.distinct

  /// The `bin` references, then the package assemblies the `bin` does not already hold. A copy in `bin` wins by file
  /// name, so the project's own dependency version is the one FSI loads (the same rule the shared-framework
  /// assemblies already follow).
  let mergeReferences (binRefs: DllName list) (packageRefs: DllName list) : DllName list =
    let held = binRefs |> List.map (fun dll -> (Path.GetFileName dll).ToLowerInvariant()) |> Set.ofList
    let extra =
      packageRefs
      |> List.filter (fun dll -> not (Set.contains ((Path.GetFileName dll).ToLowerInvariant()) held))
    binRefs @ extra

  /// The directory the manual fallback should collect build output from for
  /// `projPath`: the conventional `<projectDir>/bin` when it exists, or the
  /// Arcade-style `artifacts/bin/<ProjectName>` found in an ancestor
  /// directory otherwise. `None` when neither layout has been built yet.
  let outputBinDir (projPath: string) : string option =
    let projDir = Path.GetDirectoryName (Path.GetFullPath projPath)
    let conventional = Path.Combine(projDir, "bin")
    match Directory.Exists conventional with
    | true -> Some conventional
    | false -> arcadeBinDir { StartDirectory = projDir; ProjectFile = projPath }

  /// Collect the built assembly and its dependencies for a project that was
  /// already compiled (bin/<config>/<tfm>/, or the Arcade-style
  /// artifacts/bin/<ProjectName>/<config>/<tfm>/ layout — see `outputBinDir`).
  /// Used by the manual fallback so FSI still gets project + NuGet references
  /// even when MSBuild evaluation fails.
  let collectBinReferences (logger: ILogger) (projPaths: string list) : DllName list =
    projPaths
    |> List.collect (fun projPath ->
      match outputBinDir projPath with
      | None ->
        logger.LogWarning (sprintf "  No bin dir for %s — project may not be built yet" (Path.GetFileName projPath))
        []
      | Some binDir ->
        // Layout varies: some builds put DLLs in bin/<cfg>/ directly, others in
        // bin/<cfg>/<tfm>/. Collect from ONE config dir only (newest by write
        // time) — mixing Debug + Release DLLs produces duplicate assembly
        // versions that FSI rejects with 0x80131040.
        let cfgDirs = Directory.EnumerateDirectories binDir |> Seq.sortByDescending (fun d -> Directory.GetLastWriteTimeUtc d) |> Seq.toList
        match cfgDirs with
        | [] -> []
        | cfgDir :: _ ->
          let cfgRootDlls =
            Directory.EnumerateFiles(cfgDir, "*.dll", SearchOption.TopDirectoryOnly)
          let tfmDirs = Directory.EnumerateDirectories cfgDir |> Seq.toList
          let tfmSubDlls =
            tfmDirs
            |> Seq.collect (fun tfmDir ->
              Directory.EnumerateFiles(tfmDir, "*.dll", SearchOption.TopDirectoryOnly))
          Seq.append cfgRootDlls tfmSubDlls
          // Exclude satellite/resource assemblies (they live in culture subdirs
          // and would collide in the shadow dir) and native/non-managed DLLs that
          // FSI can't load via -r: (e.g. aspnetcorev2_inprocess.dll).
          |> Seq.filter (fun dll ->
            let name = Path.GetFileName dll
            not (name.EndsWith(".resources.dll", StringComparison.OrdinalIgnoreCase))
            && not (name.Contains("aspnetcorev2", StringComparison.OrdinalIgnoreCase))
            && not (name.EndsWith(".ni.dll", StringComparison.OrdinalIgnoreCase))
            && not (name.StartsWith("lib", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)))
          // Same-named DLLs can appear in MULTIPLE TFM subdirs (a project's bin
          // may hold orphans from old target layouts, e.g. a net10 copy of
          // SageFs.Core.dll left behind after the project targeted a different
          // TFM (net11-only during the preview era, or a net9 orphan)). Passing
          // both to FSI lets the stale one shadow the fresh build, so the REPL
          // compiles against ancient metadata. Dedupe by file name, keeping the
          // NEWEST copy — an orphan can never shadow a fresh build.
          |> Seq.groupBy (fun dll -> Path.GetFileName dll)
          |> Seq.map (fun (_, group) ->
            group |> Seq.maxBy (fun dll -> File.GetLastWriteTimeUtc dll))
          |> Seq.toList
          |> fun dlls ->
          // ASP.NET Core framework DLLs (Microsoft.AspNetCore.*, etc.) are NOT in
          // bin/ — they come from the shared framework. MSBuild's FrameworkReference
          // normally adds them; the manual fallback must add them explicitly or FSI
          // fails with "type ... is defined in an assembly that is not referenced".
          let dotnetRoot =
            Environment.GetEnvironmentVariable("DOTNET_ROOT")
            |> Option.ofObj
            |> Option.defaultWith (fun () ->
              // typeof<obj>.Assembly.Location = .../shared/Microsoft.NETCore.App/<ver>/System.Private.CoreLib.dll
              // ../../../ = dotnet root
              let runtimeDir = Path.GetDirectoryName(typeof<obj>.Assembly.Location)
              Path.GetFullPath(Path.Combine(runtimeDir, "..", "..", "..")))
          // *.dll of the shared framework version that matches the runtime THIS process
          // is running on (see RuntimeCompat.selectFrameworkDir), or [] when that
          // framework is not installed. A FrameworkReference normally adds these; the
          // manual fallback must add them or FSI fails with "type ... is defined in an
          // assembly that is not referenced". Taking the "newest" directory instead
          // handed a net10 worker net11's reference assemblies on a box with both.
          let sharedFrameworkDlls (frameworkName: string) =
            let dir = Path.Combine(dotnetRoot, "shared", frameworkName)
            match Directory.Exists dir with
            | false -> []
            | true ->
              let versionDirs = Directory.EnumerateDirectories dir |> Seq.toList
              match RuntimeCompat.selectFrameworkDir Environment.Version (versionDirs |> List.map Path.GetFileName) with
              | Error _ -> []
              | Ok chosen ->
                Directory.EnumerateFiles(Path.Combine(dir, chosen), "*.dll", SearchOption.TopDirectoryOnly) |> Seq.toList
          let aspNetShared = sharedFrameworkDlls "Microsoft.AspNetCore.App"
          // WPF/WinForms assemblies come from the Microsoft.WindowsDesktop.App shared
          // framework (Windows only), exactly the way ASP.NET Core does. The directory
          // is absent on Linux/macOS, so this is a no-op there and present only on a
          // Windows box with the Desktop runtime installed.
          let windowsDesktopShared = sharedFrameworkDlls "Microsoft.WindowsDesktop.App"
          // Apply the same safety filter to BOTH lists (native DLLs like
          // aspnetcorev2_inprocess.dll exist in the shared framework and must
          // never be passed to FSI as -r: references).
          let isManagedRef (dll: string) =
            let name = Path.GetFileName dll
            not (name.EndsWith(".resources.dll", StringComparison.OrdinalIgnoreCase))
            && not (name.Contains("aspnetcorev2", StringComparison.OrdinalIgnoreCase))
            && not (name.EndsWith(".ni.dll", StringComparison.OrdinalIgnoreCase))
          // Shared-framework entries are only used when the app's own bin
          // doesn't already provide that assembly — the bin version is the
          // exact dependency the app was built against.
          let binNames = dlls |> List.map Path.GetFileName |> Set.ofList
          // The packages a CLASS LIBRARY uses are not in its bin/: since .NET Core 3.0 only an
          // executable's or a test project's output copies them. The manual fallback has no MSBuild
          // evaluation to ask, so the packages come from the restore record, which every restored
          // project has. A bin/ copy of the same file name still wins: it is the project's own, and
          // two copies of one assembly is what FSI rejects with 0x80131040.
          let packageAssets =
            PackageRuntimeAssets.assetsFilesOf projPath File.Exists
            |> List.collect (fun file ->
              let json =
                try
                  File.ReadAllText file
                with
                // A record nobody can read names no packages. It is a case, not a wildcard.
                | :? IOException -> ""
                | :? UnauthorizedAccessException -> ""
              PackageRuntimeAssets.runtimeAssetsOfRestore (PackageRuntimeAssets.hostRuntimes (NativeAssets.currentMachine ()))
                (tfmDirs |> List.map Path.GetFileName)
                json
                Directory.Exists)
            |> List.filter (fun asset -> not (binNames.Contains(Path.GetFileName asset.Path)))
          let combined =
            dlls
            |> List.append (aspNetShared |> List.filter (fun d -> not (binNames.Contains(Path.GetFileName d))))
            |> List.append (windowsDesktopShared |> List.filter (fun d -> not (binNames.Contains(Path.GetFileName d))))
            |> List.append (packageAssets |> List.map (fun asset -> asset.Path))
            |> List.filter isManagedRef
            |> List.distinct
          logger.LogInfo (sprintf "  Collected %d reference DLL(s) from %s (%d ASP.NET + %d WindowsDesktop shared framework, %d package)" combined.Length binDir aspNetShared.Length windowsDesktopShared.Length packageAssets.Length)
          combined)

  /// Parse an .fsproj (and its project references) into FSharpProjectOptions.
  /// Returns None if the file doesn't exist or has no source files.
  let parseFsproj (logger: ILogger) (projPath: string) : FSharpProjectOptions list =
    let files, _ = collectSourceFiles projPath Set.empty []
    match files with
    | [] ->
      logger.LogWarning (sprintf "  Manual parse of %s found no source files" (Path.GetFileName projPath))
      []
    | _ ->
      logger.LogInfo (sprintf "  Manual parse of %s found %d source file(s)" (Path.GetFileName projPath) files.Length)
      [ { ProjectFileName = Path.GetFullPath projPath
          ProjectId = None
          SourceFiles = files |> List.toArray
          OtherOptions = [||]
          ReferencedProjects = [||]
          IsIncompleteTypeCheckEnvironment = false
          UseScriptResolutionRules = false
          LoadTime = DateTime.UtcNow
          OriginalLoadReferences = []
          UnresolvedReferences = None
          Stamp = None } ]

type Solution = {
  FsProjects: FSharpProjectOptions list
  Projects: ProjectOptions list
  StartupFiles: FileName list
  References: DllName list
  LibPaths: DirName list
  OtherArgs: string list
  Mode: LoadMode
}

let emptySolution = {
  FsProjects = []
  Projects = []
  StartupFiles = []
  References = []
  LibPaths = []
  OtherArgs = []
  Mode = LoadMode.Evaluated
}

/// If a build output does not exist, probe the same path under the sibling
/// configuration (Debug ↔ Release) and return it when it exists. Ionide
/// evaluates projects with MSBuild's default Configuration (Debug), so after a
/// Release-only build every Debug path it reports is missing — the project's
/// own bin/<Config>/<TFM>/x.dll AND the referenced projects' reference
/// assemblies at obj/<Config>/<TFM>/ref/x.dll. The nearest Debug/Release
/// directory in the path is the configuration, whatever the layout.
/// The same build-output path under the OTHER configuration (Debug ↔ Release),
/// or None when the path contains no Debug/Release segment. The nearest such
/// segment (searched from the end) is the configuration, whatever the layout.
let siblingConfigPath (dllPath: string) : string option =
  let separators = [| Path.DirectorySeparatorChar; Path.AltDirectorySeparatorChar |]
  let segments = dllPath.Split separators
  let isConfig (segment: string) =
    String.Equals(segment, "Debug", StringComparison.OrdinalIgnoreCase)
    || String.Equals(segment, "Release", StringComparison.OrdinalIgnoreCase)
  match segments |> Array.tryFindIndexBack isConfig with
  | None -> None
  | Some index ->
    let sibling =
      match String.Equals(segments.[index], "Debug", StringComparison.OrdinalIgnoreCase) with
      | true -> "Release"
      | false -> "Debug"
    segments
    |> Array.mapi (fun i segment -> match i = index with | true -> sibling | false -> segment)
    |> String.concat (string Path.DirectorySeparatorChar)
    |> Some

let resolveSiblingConfigOutput (dllPath: string) : string option =
  try
    match File.Exists dllPath with
    | true -> Some dllPath
    | false ->
      match siblingConfigPath dllPath with
      | Some candidate when File.Exists candidate -> Some candidate
      | _ -> None
  with _ -> None

/// The FRESHEST existing build output across the Debug/Release sibling
/// configurations. Existence alone is not enough: Ionide evaluates projects
/// with MSBuild's default Configuration (Debug), so it reports a bin/Debug
/// TargetPath even when the user's real, current build is Release — and if a
/// STALE Debug output happens to exist, `resolveSiblingConfigOutput` (which
/// stops at the first path that exists) would load that stale assembly into the
/// REPL. That was a genuine dogfood failure: a session ran a project's OLD code
/// while the freshly-built Release output sat unused. Picking the newest write
/// time across configs means the code you built is the code the REPL runs,
/// regardless of which config Ionide named. Pure: existence + write time are
/// injected so the selection is unit-testable without a filesystem.
let chooseFreshestConfigOutputWith
    (exists: string -> bool)
    (writeTimeUtc: string -> DateTime)
    (dllPath: string) : string option =
  let candidates =
    dllPath :: (siblingConfigPath dllPath |> Option.toList)
    |> List.filter exists
  match candidates with
  | [] -> None
  | xs -> xs |> List.maxBy writeTimeUtc |> Some

let resolveFreshestConfigOutput (dllPath: string) : string option =
  try chooseFreshestConfigOutputWith File.Exists File.GetLastWriteTimeUtc dllPath
  with _ -> None

/// Which framework folder of a multi-targeted project a session loads, for the
/// projects the user asked for (issue #153).
///
/// Ionide loads a project that declares `<TargetFrameworks>net10.0;net11.0</TargetFrameworks>`
/// at the FIRST framework. SageFs.Core is that shape, and so is every project in the
/// shipped tool closure. After `dotnet build SageFs.Tests` only net11.0 output exists,
/// so a session on SageFs.Core looked in `bin/<config>/net10.0` and faulted with "Not
/// all DLLs are found" on a project that was built. That is the one thing that kept
/// agents out of the REPL on this repo, and they fell back to 8 to 15 minute builds.
///
/// The rule: from the frameworks the project declares, take the best one this host can
/// load (never newer than the host) that has a build on disk. Prefer the host's own
/// framework, then the highest older one. Fail only when none has a build, and then
/// say every folder that was checked, which frameworks would be accepted, and the
/// command that builds one. Everything here is pure: existence and write times are
/// passed in.
module FrameworkPicker =

  let netPrefix = "net"
  let netStandardPrefix = "netstandard"
  /// What the build hint tells you to build. A session accepts either configuration.
  let recommendedConfiguration = "Release"

  /// A target framework moniker as far as loading is concerned. A platform suffix
  /// (`net10.0-windows`), .NET Framework (`net48`) and `netcoreapp` are
  /// `Unrecognised`: this host cannot say they load, so they are never chosen.
  [<RequireQualifiedAccess>]
  type Moniker =
    | Net of major: int * minor: int
    | NetStandard of major: int * minor: int
    | Unrecognised of string

  [<RequireQualifiedAccess>]
  module Moniker =
    let parse (raw: string) : Moniker =
      let trimmed = raw.Trim()
      let versionAfter (prefix: string) =
        match trimmed.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) with
        | false -> None
        | true ->
          match Version.TryParse(trimmed.Substring prefix.Length) with
          | true, v -> Some (v.Major, v.Minor)
          | false, _ -> None
      match versionAfter netStandardPrefix with
      | Some (major, minor) -> Moniker.NetStandard (major, minor)
      | None ->
        match versionAfter netPrefix with
        | Some (major, minor) when major >= 5 -> Moniker.Net (major, minor)
        | _ -> Moniker.Unrecognised trimmed

  /// The declared frameworks a host of this major version can load, best first:
  /// `net` at or below the host, highest first (so the host's own framework leads),
  /// then `netstandard`, highest first. A newer framework is dropped, since it cannot
  /// load, and so is anything unrecognised.
  let preference (hostMajor: int) (declared: string list) : string list =
    let rank (raw: string) =
      match Moniker.parse raw with
      | Moniker.Net (major, minor) when major <= hostMajor -> Some (0, -major, -minor)
      | Moniker.NetStandard (major, minor) -> Some (1, -major, -minor)
      | Moniker.Net _
      | Moniker.Unrecognised _ -> None
    declared
    |> List.distinct
    |> List.choose (fun raw -> rank raw |> Option.map (fun r -> r, raw))
    |> List.sortBy fst
    |> List.map snd

  [<RequireQualifiedAccess>]
  type Pick =
    /// The framework to load and the freshest build output of it.
    | Chosen of tfm: string * dllPath: string
    /// Frameworks this host can load exist, but none has a build. Every output path
    /// that was checked, and the frameworks that would be accepted, best first.
    | NoneBuilt of lookedIn: string list * wouldAccept: string list
    /// The project declares frameworks, and this host can load none of them.
    | NoLoadableFramework of declared: string list * hostMajor: int

  /// Where the same project's output for `tfm` would be, in both configurations,
  /// derived from the TargetPath Ionide reported for `evaluatedAt`. A layout with no
  /// framework folder (Arcade's flat artifacts/bin) can only be translated to the
  /// framework it was evaluated at, so any other framework has no known output.
  let outputsFor (targetPath: string) (evaluatedAt: string) (tfm: string) : string list =
    let dir = Path.GetDirectoryName targetPath
    let isEvaluatedFramework = String.Equals(tfm, evaluatedAt, StringComparison.OrdinalIgnoreCase)
    match String.Equals(Path.GetFileName dir, evaluatedAt, StringComparison.OrdinalIgnoreCase) with
    | true ->
      let there = Path.Combine(Path.GetDirectoryName dir, tfm, Path.GetFileName targetPath)
      there :: (siblingConfigPath there |> Option.toList)
    | false ->
      match isEvaluatedFramework with
      | true -> targetPath :: (siblingConfigPath targetPath |> Option.toList)
      | false -> []

  /// The decision. The first framework in `preference` with any output wins, and
  /// within it the freshest output across configurations, so a stale Debug build
  /// never shadows a fresh Release one.
  let choose
      (hostMajor: int)
      (declared: string list)
      (outputsOf: string -> string list)
      (exists: string -> bool)
      (writeTimeUtc: string -> DateTime) : Pick =
    match preference hostMajor declared with
    | [] -> Pick.NoLoadableFramework (declared, hostMajor)
    | accepted ->
      let built =
        accepted
        |> List.tryPick (fun tfm ->
          match outputsOf tfm |> List.filter exists with
          | [] -> None
          | present -> Some (tfm, present |> List.maxBy writeTimeUtc))
      match built with
      | Some (tfm, dll) -> Pick.Chosen (tfm, dll)
      | None -> Pick.NoneBuilt (accepted |> List.collect outputsOf, accepted)

  /// One message per outcome. `NoneBuilt` names every folder checked, the frameworks
  /// it would accept in order, and the exact command that builds the first of them.
  let describe (projectFile: string) (pick: Pick) : string =
    let projectName = Path.GetFileName projectFile
    match pick with
    | Pick.Chosen (tfm, dll) ->
      sprintf "%s loads from its %s build: %s" projectName tfm dll
    | Pick.NoLoadableFramework (declared, hostMajor) ->
      sprintf
        "%s targets %s, and none of those can load into this .NET %d host (a framework newer than the host, or one this host cannot recognise, is not loadable)."
        projectName (String.concat ", " declared) hostMajor
    | Pick.NoneBuilt (lookedIn, wouldAccept) ->
      let folders =
        lookedIn
        |> List.map Path.GetDirectoryName
        |> List.distinct
        |> List.map (sprintf "      %s")
        |> String.concat "\n"
      let preferred = List.head wouldAccept
      sprintf
        "%s has no build output for any framework this host can load. Looked in these framework folders:\n%s\nIt would accept %s (in that order). Build one with: dotnet build %s -c %s -f %s"
        projectName folders (String.concat ", then " wouldAccept) projectFile recommendedConfiguration preferred

  /// A project the user asked for, as Ionide loaded it.
  type Root = {
    ProjectFile: string
    EvaluatedAt: string
    TargetPath: string
    Declared: string list
  }

  /// The roots Ionide loaded at the wrong framework, with the framework to reload
  /// each at. A project that declares fewer than two frameworks has nothing to
  /// choose between, and one with no build for any acceptable framework is left
  /// alone so the missing-DLL message can say where it looked.
  let reloads
      (hostMajor: int)
      (exists: string -> bool)
      (writeTimeUtc: string -> DateTime)
      (roots: Root list) : (string * string) list =
    roots
    |> List.choose (fun root ->
      match List.distinct root.Declared with
      | []
      | [ _ ] -> None
      | declared ->
        match choose hostMajor declared (outputsFor root.TargetPath root.EvaluatedAt) exists writeTimeUtc with
        | Pick.Chosen (tfm, _) when not (String.Equals(tfm, root.EvaluatedAt, StringComparison.OrdinalIgnoreCase)) ->
          Some (root.ProjectFile, tfm)
        | Pick.Chosen _
        | Pick.NoneBuilt _
        | Pick.NoLoadableFramework _ -> None)

  /// The frameworks an evaluated project declares in `<TargetFrameworks>`, empty for
  /// a single-framework project (MSBuild only has the plural property when it is set).
  let declaredFrameworksOf (po: ProjectOptions) : string list =
    po.AllProperties.TryFind "TargetFrameworks"
    |> Option.defaultValue Set.empty
    |> Seq.collect (fun value -> value.Split(';', StringSplitOptions.RemoveEmptyEntries ||| StringSplitOptions.TrimEntries))
    |> Seq.toList

/// Which target framework each referenced project has to be loaded at.
///
/// Ionide loads every project in the closure on its own, and for a project with
/// `<TargetFrameworks>net10.0;net11.0</TargetFrameworks>` it just takes the
/// FIRST one. It never asks the project that references it. So a net11.0 test
/// project referencing a multi-targeted library got the library's net10.0
/// TargetPath. After a normal `dotnet build` of the test project only the
/// net11.0 output exists, and warmup died with "Not all DLLs are found" on a
/// project that was built. When the net10.0 output did exist, it was worse:
/// the session quietly loaded the wrong build.
///
/// MSBuild already worked out the right answer. During the consumer's
/// design-time build the SDK's `_GetProjectReferenceTargetFrameworkProperties`
/// target runs NuGet's nearest-framework pick for every ProjectReference and
/// stamps it on the `_MSBuildProjectReferenceExistent` item as
/// `NearestTargetFramework`. That's the TFM `dotnet build` actually builds the
/// reference at, so that's the one we load. No guessing from folder names.
module ReferenceFrameworks =

  /// One loaded project as far as TFM planning cares: where it lives, what TFM
  /// it was evaluated at, and the TFM MSBuild picked for each project it
  /// references (keyed by full project path).
  type Node = {
    ProjectFile: string
    EvaluatedAt: string
    ReferencesAt: Map<string, string>
  }

  let private normalize (path: string) = Path.GetFullPath path

  /// The `NearestTargetFramework` MSBuild resolved for each of a project's
  /// ProjectReferences, read from the design-time build's items. A reference
  /// without that metadata (a non-SDK project, a failed resolution) is left out,
  /// so it keeps whatever TFM it was loaded at.
  let referencesAtOf (projectFile: string) (allItems: Map<string, Set<string * Map<string, string>>>) : Map<string, string> =
    let dir = Path.GetDirectoryName(normalize projectFile)
    match allItems.TryFind "_MSBuildProjectReferenceExistent" with
    | None -> Map.empty
    | Some items ->
      items
      |> Seq.choose (fun (include', metadata) ->
        match metadata.TryFind "NearestTargetFramework" with
        | Some tfm when not (String.IsNullOrWhiteSpace tfm) ->
          let relative = include'.Replace('\\', Path.DirectorySeparatorChar)
          Some (normalize (Path.Combine(dir, relative)), tfm)
        | _ -> None)
      |> Map.ofSeq

  /// Projects nothing else in the closure references: the ones the user asked
  /// for. They keep the TFM they were loaded at.
  let roots (nodes: Node list) : Node list =
    let referenced = nodes |> Seq.collect (fun n -> n.ReferencesAt.Keys) |> Set.ofSeq
    nodes |> List.filter (fun n -> not (referenced.Contains n.ProjectFile))

  /// The TFM every reachable project should be loaded at, walking breadth-first
  /// from the roots. A project referenced by two consumers that want different
  /// TFMs gets the first one reached: FSI can only load one copy of an
  /// assembly, and the one closest to what the user asked for wins.
  ///
  /// The walk only goes THROUGH a project that's already loaded at the TFM it
  /// should be. A project loaded at the wrong TFM reports the references of
  /// that wrong build (a net10.0 SageFs.fsproj says "Core at net10.0"), so its
  /// children wait until it's been reloaded. `settle` does that.
  let plan (nodes: Node list) : Map<string, string> =
    let byPath = nodes |> List.map (fun n -> n.ProjectFile, n) |> Map.ofList
    let rec walk (queue: (string * string) list) (wanted: Map<string, string>) =
      match queue with
      | [] -> wanted
      | (path, _) :: rest when wanted.ContainsKey path -> walk rest wanted
      | (path, tfm) :: rest ->
        let children =
          match byPath.TryFind path with
          | Some node when node.EvaluatedAt = tfm -> node.ReferencesAt |> Map.toList
          | _ -> []
        walk (rest @ children) (wanted.Add(path, tfm))
    walk (roots nodes |> List.map (fun n -> n.ProjectFile, n.EvaluatedAt)) Map.empty

  /// Projects loaded at a TFM other than the one `plan` says, with the TFM
  /// they should be reloaded at.
  let mismatches (nodes: Node list) : (string * string) list =
    let wanted = plan nodes
    nodes
    |> List.choose (fun n ->
      match wanted.TryFind n.ProjectFile with
      | Some tfm when tfm <> n.EvaluatedAt -> Some (n.ProjectFile, tfm)
      | _ -> None)

  /// Reload mismatched projects until every project sits at the TFM its
  /// consumer needs. `reload tfm paths` evaluates those projects at that TFM
  /// (a real MSBuild evaluation, so TargetPath, compiler args and package
  /// references all come from the right build). Each (project, TFM) pair is
  /// tried once: when a reload can't produce it, the original stays and the
  /// missing-DLL check reports exactly where it looked. That bounds the loop
  /// at one attempt per pair.
  let settle (toNode: 'P -> Node) (reload: string -> string list -> 'P list) (projects: 'P list) : 'P list =
    let rec go (projects: 'P list) (attempted: Set<string * string>) =
      let pending =
        projects
        |> List.map toNode
        |> mismatches
        |> List.filter (attempted.Contains >> not)
      match pending with
      | [] -> projects
      | _ ->
        let pendingSet = Set.ofList pending
        let reloaded =
          pending
          |> List.groupBy snd
          |> List.collect (fun (tfm, group) -> reload tfm (group |> List.map fst))
          |> List.choose (fun p ->
            let node = toNode p
            match pendingSet.Contains (node.ProjectFile, node.EvaluatedAt) with
            | true -> Some (node.ProjectFile, p)
            | false -> None)
          |> Map.ofList
        let projects' =
          projects
          |> List.map (fun p ->
            reloaded.TryFind (toNode p).ProjectFile |> Option.defaultValue p)
        go projects' (Set.union attempted pendingSet)
    go projects Set.empty

  let ofProjectOptions (po: ProjectOptions) : Node =
    { ProjectFile = normalize po.ProjectFileName
      EvaluatedAt = po.TargetFramework
      ReferencesAt = referencesAtOf po.ProjectFileName po.AllItems }

/// Per-project progress while `loadSolution` asks Ionide's `IWorkspaceLoader`
/// to evaluate MSBuild projects — the "project 34 of 61" a warming-up session
/// couldn't say before this existed. A pure fold over the loader's own
/// `WorkspaceProjectState` notifications, reduced to what progress reporting
/// needs, so it is replayable and testable with no MSBuild involved. State is
/// two ints: no per-project list, no string accumulation, so a thousand
/// projects cost the same few bytes as one.
module ProjectLoadProgress =
  /// `KnownTotal` is the loader's own running project count — Ionide never
  /// tells you up front how many projects a solution load will touch (it
  /// discovers transitively-referenced projects as it goes), so this is the
  /// best "total" available DURING the load. It only ever grows, which is
  /// what keeps `step <= total` true at every report.
  type State = { Completed: int; KnownTotal: int }

  let initial = { Completed = 0; KnownTotal = 0 }

  /// One MSBuild-project-evaluation update, reduced from Ionide's
  /// `WorkspaceProjectState` to what progress reporting needs.
  type Update =
    | Loading of projectFile: string
    | Loaded of projectFile: string * knownProjectCount: int
    | Failed of projectFile: string

  /// Fold one update through the state. Returns `None` for `Loading` — nothing
  /// has completed yet, so there is no honest `step` to report (a `0/N` line
  /// would violate the same "step must be positive" rule the wire format
  /// already enforces) — and `Some (step, total, message)` once a project
  /// finishes, one way or the other.
  let step (s: State) (update: Update) : State * (int * int * string) option =
    match update with
    | Loading _ ->
      let total = max s.KnownTotal (s.Completed + 1)
      { s with KnownTotal = total }, None
    | Loaded (file, knownCount) ->
      let completed = s.Completed + 1
      let total = max knownCount completed
      { Completed = completed; KnownTotal = total },
      Some(completed, total, sprintf "Loaded %s" (Path.GetFileName file))
    | Failed file ->
      let completed = s.Completed + 1
      let total = max s.KnownTotal completed
      { Completed = completed; KnownTotal = total },
      Some(completed, total, sprintf "Failed to load %s" (Path.GetFileName file))

  /// Reduce Ionide's `WorkspaceProjectState` to an `Update` this module knows
  /// how to fold. The one place that DU becomes ours, so `loadSolution` never
  /// has to pattern-match the library's type directly.
  let ofWorkspaceProjectState (state: WorkspaceProjectState) : Update =
    match state with
    | WorkspaceProjectState.Loading projFile -> Loading projFile
    | WorkspaceProjectState.Loaded(loadedProject, knownProjects, _fromCache) ->
      Loaded(loadedProject.ProjectFileName, List.length knownProjects)
    | WorkspaceProjectState.Failed(projFile, _errors) -> Failed projFile

/// Pure: the leading major version number from a `dotnet --version`-style string
/// ("11.0.100-rc.1.26425.128" -> 11, "10.0.401" -> 10).
let sdkMajorOf (version: string) : int option =
  match version.Split '.' with
  | [||] -> None
  | parts ->
    match Int32.TryParse parts.[0] with
    | true, major -> Some major
    | false, _ -> None

/// Whether attempting Ionide's in-process MSBuild loader is safe for this process.
///
/// `Ionide.ProjInfo.Init.init` hooks a PROCESS-WIDE `AssemblyLoadContext.Default.Resolving` handler pointed
/// at the resolved SDK's own directory (see `Init.setupForSdkVersion`) — and that handler is only ever
/// swapped out by a LATER call to `Init.init`, never removed when the load it was installed for fails. A
/// project whose ambient or global.json-pinned SDK major is NEWER than this process's own runtime major (a
/// preview SDK installed alongside the stable one this daemon is pinned to, or an Arcade-style repo — see
/// `FsiHostBuild.SdkSelection`) makes the subsequent MSBuild.dll load throw a `System.Runtime,
/// Version=N.0.0.0` bind failure inside THIS already-running process. That failure is caught and the caller
/// falls back to the manual fsproj parse — but by then the resolving handler for the wrong SDK is already
/// attached and stays attached, so it can intercept and corrupt assembly resolution for anything this SAME
/// process (this worker, or its later attach to an isolated FSI host) resolves afterward, for the rest of
/// the process's life. Reproduced live: a session for an unbuilt net10.0 project pinned to a newer SDK never
/// reaches Ready — depending on what gets resolved through the poisoned handler and when, the worker either
/// exits before reporting its port or warmup simply times out. Skipping the in-process attempt entirely,
/// straight to the manual parse, is cheap insurance: the manual parse never calls `Init.init`, so nothing is
/// ever installed to leak.
let shouldSkipInProcessLoad (hostMajor: int) (ambientSdkMajor: int) : bool = ambientSdkMajor > hostMajor

/// The .NET SDK `dotnet --version` would use in `workingDir` (honouring any global.json on the way up), or
/// None if the muxer can't be run or the call times out. A short timeout: this ambient pre-check must never
/// itself hang a warmup — a failure here just means the normal in-process path is attempted as before.
let private ambientSdkVersion (workingDir: string) : string option =
  try
    let psi = ProcessStartInfo("dotnet", "--version")
    psi.WorkingDirectory <- workingDir
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    psi.UseShellExecute <- false
    psi.CreateNoWindow <- true
    use proc = Process.Start psi
    let stdout' = proc.StandardOutput.ReadToEndAsync()
    match proc.WaitForExit(int Timeouts.ambientSdkProbe.TotalMilliseconds) with
    | false ->
      (try proc.Kill true with _ -> ())
      None
    | true when proc.ExitCode = 0 -> Some(stdout'.Result.Trim())
    | true -> None
  with _ -> None

/// Whether an Ionide project-loader failure is exactly the in-process SDK/runtime bind failure
/// `shouldSkipInProcessLoad` exists to head off — used only as defense in depth for a path that check
/// missed (the ambient `dotnet --version` probe itself failed or timed out, so the normal attempt still
/// ran). Never the different, earlier message .NET uses when a whole FRAMEWORK is missing ("You must
/// install or update .NET") — this is specifically an in-process assembly bind, one file, one version.
let private systemRuntimeBindFailure = System.Text.RegularExpressions.Regex(@"System\.Runtime, Version=(\d+)\.")

let classifyProjectLoaderFailure (hostMajor: int) (exceptionMessage: string) : string option =
  let m = systemRuntimeBindFailure.Match exceptionMessage
  match m.Success with
  | false -> None
  | true ->
    match Int32.TryParse m.Groups.[1].Value with
    | true, sdkMajor when sdkMajor > hostMajor ->
      Some(
        sprintf
          "%s Falling back to a manual fsproj parse, which gets source files but not full MSBuild-derived project metadata."
          (NewerSdkAdvice.describe {| ProjectSdkMajor = sdkMajor; RuntimeMajor = hostMajor |})
      )
    | _ -> None

let loadSolution (logger: ILogger) (config: Args.ProjectLoadConfig) (onProgress: int -> int -> string -> unit) =
  let directory = config.WorkingDir

  // Closed target: an explicit target set is authoritative. Bare has no paths
  // and therefore creates an empty solution. No branch here enumerates the
  // working directory to discover a project or solution.
  let solutions = config.Solutions |> List.map Path.GetFullPath
  let projects = config.Projects |> List.map Path.GetFullPath

  match solutions, projects with
  | [], [] ->
    if not config.IsBare then logger.LogWarning "Couldnt load the requested project or solution"
    {
      FsProjects = []
      Projects = []
      StartupFiles = []
      References = []
      LibPaths = []
      OtherArgs = []
      Mode = LoadMode.Evaluated
    }
  | _ ->

    for s in solutions do
      logger.LogInfo (sprintf "Found solution: %s" (Path.GetFileName s))
    for p in projects do
      logger.LogInfo (sprintf "Found project: %s" (Path.GetFileName p))

    let hostMajor = Environment.Version.Major
    let ambientMajor = ambientSdkVersion directory |> Option.bind sdkMajorOf
    // toolsPathOpt is Some only when Init.init actually ran — the only case loadedProjects can come back
    // non-empty, since both the skip branch and a failed/empty Ionide load produce []. reloadAt (below)
    // needs it for the multi-TFM re-evaluation pass, which only ever runs on a non-empty loadedProjects.
    // `emptyBecause` says why loadedProjects is empty; it means nothing when it is not.
    let loadedProjects, toolsPathOpt, emptyBecause =
      match ambientMajor with
      | Some sdkMajor when shouldSkipInProcessLoad hostMajor sdkMajor ->
        // See `shouldSkipInProcessLoad`: Init.init's process-wide resolving handler for a newer-major SDK
        // never gets unhooked after a failed load, so the safe move is never to attempt it at all.
        logger.LogWarning (
          sprintf
            "Skipping in-process MSBuild project load (loading a newer SDK's MSBuild would corrupt this process for the rest of its life), so the project is read by hand from its fsproj. %s"
            (NewerSdkAdvice.describe {| ProjectSdkMajor = sdkMajor; RuntimeMajor = hostMajor |})
        )
        [], None, FallbackCause.SkippedNewerSdk (sdkMajor, hostMajor)
      | _ ->
        logger.LogInfo "Initializing build tooling..."
        let toolsPath = Init.init (DirectoryInfo directory) None
        logger.LogInfo (sprintf "  MSBuild/tools path: %A" toolsPath)
        let defaultLoader: IWorkspaceLoader = WorkspaceLoader.Create(toolsPath, SessionOptions.propertiesFromEnvironment Environment.GetEnvironmentVariable)
        // Fold Ionide's own per-project notifications through ProjectLoadProgress
        // so "project 34 of 61" is real, live progress from inside LoadSln/
        // LoadProjects — not a guess computed before or after the call.
        let mutable progressState = ProjectLoadProgress.initial
        defaultLoader.Notifications.Add(fun notification ->
          let next, reported = ProjectLoadProgress.step progressState (ProjectLoadProgress.ofWorkspaceProjectState notification)
          progressState <- next
          match reported with
          | Some(step, total, message) -> onProgress step total message
          | None -> ())

        logger.LogInfo "Loading solution and project references..."
        let attempt =
          try
            let slnProjects =
              solutions
              |> List.collect (fun s ->
                logger.LogInfo (sprintf "  Loading %s..." (Path.GetFileName s))
                defaultLoader.LoadSln s |> Seq.toList)
            slnProjects
            |> Seq.append (defaultLoader.LoadProjects projects)
            |> Seq.toList
            |> Result.Ok
          with ex ->
            match classifyProjectLoaderFailure hostMajor ex.Message with
            | Some explanation -> logger.LogWarning (sprintf "  Project loader failed: %s" explanation)
            | None -> logger.LogWarning (sprintf "  Project loader failed (%s) — falling back to manual fsproj parse" ex.Message)
            Result.Error ex.Message
        match attempt with
        | Result.Ok loaded -> loaded, Some toolsPath, FallbackCause.ReturnedNothing
        | Result.Error message -> [], Some toolsPath, FallbackCause.Threw message

    logger.LogInfo (sprintf "  Loaded %d project(s)." (List.length loadedProjects))

    match loadedProjects with
    | [] when not (List.isEmpty projects) ->
      // Ionide's loader can silently return empty (no exception) when MSBuild
      // evaluation fails in-process. Fall back to a manual parse so sessions
      // still get source files — better than a silent 0.
      logger.LogWarning "  Loader returned 0 projects — attempting manual fsproj parse"
      let totalManual = List.length projects
      let manual =
        projects
        |> List.indexed
        |> List.collect (fun (i, projPath) ->
          onProgress (i + 1) totalManual (sprintf "Parsing %s (manual)" (Path.GetFileName projPath))
          ManualProjectParse.parseFsproj logger projPath)
      let binRefs = ManualProjectParse.collectBinReferences logger projects
      // A class library's bin holds its own assembly and none of its packages, so the packages come from the restore.
      let packageRefs = ManualProjectParse.collectPackageReferences logger Environment.Version.Major projects
      let refs = ManualProjectParse.mergeReferences binRefs packageRefs
      // LibPaths must lead with the project's bin dir so FSI's assembly probe
      // resolves the project's own dependency versions (Falco, Npgsql, ...)
      // BEFORE the worker process's own copies (SageFs bundles Falco for its
      // dashboard — a version collision breaks #load with 0x80131040).
      let binLibPaths =
        projects
        |> List.map (fun projPath ->
          // Same layout ManualProjectParse.collectBinReferences reads from —
          // conventional <projectDir>/bin, or the Arcade-style
          // artifacts/bin/<ProjectName> found in an ancestor directory.
          match ManualProjectParse.outputBinDir projPath with
          | None -> None
          | Some binDir ->
            Directory.EnumerateDirectories binDir
            |> Seq.sortByDescending (fun d -> Directory.GetLastWriteTimeUtc d)
            |> Seq.tryHead)
        |> List.choose id
        |> List.filter Directory.Exists
      {
        FsProjects = manual
        Projects = []
        StartupFiles = []
        References = refs
        LibPaths = binLibPaths
        // Match the language version a normal build would use. FSI defaults to
        // an older language version than the SDK's default, which rejects
        // modern constructs (e.g. "A type parameter is missing a constraint
        // 'when 'T: not struct'" from try/with null patterns). With the manual
        // fallback there are no ProjectOptions to carry --langversion, so set
        // it explicitly.
        OtherArgs = [ "--langversion:preview" ]
        Mode = LoadMode.ManualFallback emptyBecause
      }
    | _ ->
      // Ionide's loader evaluates projects with MSBuild defaults (Debug
      // output), so TargetPath points at bin/Debug even when the user's real,
      // current build is Release (or vice versa). Rewrite each project's
      // TargetPath to the FRESHEST config output across Debug/Release — not
      // merely one that exists — so a stale Debug artifact can never shadow a
      // freshly-built Release one in the REPL (a real dogfood failure: a
      // session ran a project's old code while its new build sat unused). When
      // neither exists the original path is kept so the missing-DLL error stays
      // accurate.
      //
      // First, put every multi-targeted reference at the TFM its consumer
      // builds it at (see ReferenceFrameworks). Ionide loaded each one at its
      // first TFM, which is the wrong output for a consumer on another TFM.
      let reloadAt (tfm: string) (paths: string list) : ProjectOptions list =
        match toolsPathOpt with
        | None -> [] // unreachable in practice: loadedProjects is non-empty only when Init.init ran
        | Some toolsPath ->
          logger.LogInfo (
            sprintf "  Reloading %s at %s (the framework that has a build, or that the referencing project builds it at)"
              (paths |> List.map Path.GetFileName |> String.concat ", ") tfm)
          try
            (WorkspaceLoader.Create(toolsPath, SessionOptions.propertiesFromEnvironment Environment.GetEnvironmentVariable @ [ ("TargetFramework", tfm) ])).LoadProjects paths
            |> Seq.toList
          with ex ->
            logger.LogWarning (sprintf "  Reloading at %s failed: %s" tfm ex.Message)
            []
      // Then the projects the user asked for. Ionide loaded a multi-targeted one at
      // its first framework, and nothing references it to say otherwise, so it gets
      // the best framework this host can load that has a build (FrameworkPicker).
      let atRootFrameworks =
        let rootFiles =
          loadedProjects
          |> List.map ReferenceFrameworks.ofProjectOptions
          |> ReferenceFrameworks.roots
          |> List.map _.ProjectFile
          |> Set.ofList
        let roots : FrameworkPicker.Root list =
          loadedProjects
          |> List.filter (fun po -> rootFiles.Contains (Path.GetFullPath po.ProjectFileName))
          |> List.map (fun po ->
            { ProjectFile = Path.GetFullPath po.ProjectFileName
              EvaluatedAt = po.TargetFramework
              TargetPath = po.TargetPath
              Declared = FrameworkPicker.declaredFrameworksOf po })
        let wanted = FrameworkPicker.reloads hostMajor File.Exists File.GetLastWriteTimeUtc roots
        let reloaded =
          wanted
          |> List.groupBy snd
          |> List.collect (fun (tfm, group) -> reloadAt tfm (group |> List.map fst))
          |> List.map (fun po -> Path.GetFullPath po.ProjectFileName, po)
          |> Map.ofList
        loadedProjects
        |> List.map (fun po ->
          reloaded.TryFind (Path.GetFullPath po.ProjectFileName) |> Option.defaultValue po)
      let atConsumerFrameworks =
        ReferenceFrameworks.settle ReferenceFrameworks.ofProjectOptions reloadAt atRootFrameworks
      // A package that ships a reference assembly is run from its runtime asset (see PackageRuntimeAssets):
      // FSI runs what `-r:` names, and the runtime refuses to execute a reference assembly.
      let runningRuntimeAssets (po: ProjectOptions) =
        let runtime = PackageRuntimeAssets.runtimeAssetsOf po.AllItems
        for reference in po.PackageReferences do
          match PackageRuntimeAssets.runAs runtime reference with
          | PackageRuntimeAssets.RuntimeFile path ->
            logger.LogInfo (
              sprintf "  %s %s runs a different file than it compiles against; the session runs %s instead of %s"
                reference.Name reference.Version path reference.FullPath)
          | PackageRuntimeAssets.SameFile
          | PackageRuntimeAssets.NoRuntimeAsset -> ()
        PackageRuntimeAssets.withRuntimeAssets po
      let loadedProjects' =
        atConsumerFrameworks
        |> Seq.map (fun po ->
          match resolveFreshestConfigOutput po.TargetPath with
          | Some fresh -> { po with TargetPath = fresh }
          | None -> po)
        |> Seq.map runningRuntimeAssets
        |> Seq.toList
      let fcsProjectOptions = List.ofSeq <| FCS.mapManyOptions loadedProjects'
      {
        FsProjects = fcsProjectOptions
        Projects = loadedProjects'
        StartupFiles = []
        References = []
        LibPaths = []
        OtherArgs = []
        Mode = LoadMode.Evaluated
      }

/// Package names that mark a project as a test project (Expecto, xUnit,
/// NUnit, MSTest, or the .NET test SDK). Shared by the Ionide `ProjectOptions`
/// path (`isTestProject`, matching `PackageReferences`) and the manual-parse
/// fallback path (`classifyFallbackProject`, matching raw
/// `<PackageReference Include="...">` names read straight from the fsproj
/// XML) so the two paths can never drift on what counts as a test package.
let private isTestPackageName = TestProviderCatalog.isTestPackageName

/// Detect if a project is a test project via MSBuild property or package references.
let isTestProject (proj: ProjectOptions) : bool =
  match proj.AllProperties.TryFind "IsTestProject" with
  | Some vals when vals |> Set.exists (fun v -> String.Equals(v, "true", StringComparison.OrdinalIgnoreCase)) -> true
  | _ ->
    proj.PackageReferences
    |> List.exists (fun pr -> isTestPackageName (Path.GetFileNameWithoutExtension(pr.FullPath)))

/// Desktop-UI frameworks are enabled by MSBuild properties, not packages
/// (WPF/WinForms have no package — they are `<UseWPF>`/`<UseWindowsForms>` on a
/// `-windows` TFM; MAUI/WinUI add `<UseMaui>`/`<UseWinUI>` alongside packages).
/// Surface the active ones as classification markers so ProjectKind can see a
/// desktop UI it could never detect from package references alone.
let private activeUiPropertyMarkers (proj: ProjectOptions) : string list =
  [ "UseWPF"; "UseWindowsForms"; "UseMaui"; "UseWinUI" ]
  |> List.filter (fun prop ->
    match proj.AllProperties.TryFind prop with
    | Some vals -> vals |> Set.exists (fun v -> String.Equals(v, "true", StringComparison.OrdinalIgnoreCase))
    | None -> false)

/// Classify a single project by its role (Executable, Library, or Test).
/// Uses MSBuild OutputType property and test package reference heuristics.
let classifyProject (proj: ProjectOptions) : ClassifiedProject =
  let role =
    match proj.AllProperties.TryFind "OutputType" with
    | Some vals when vals |> Set.exists (fun v -> String.Equals(v, "Exe", StringComparison.OrdinalIgnoreCase)) -> ProjectRole.Executable
    | _ ->
      if isTestProject proj then ProjectRole.Test
      else ProjectRole.Library
  let packageRefs = proj.PackageReferences |> List.map (fun pr -> Path.GetFileNameWithoutExtension(pr.FullPath))
  { Path = proj.ProjectFileName
    Role = role
    // Package refs plus active desktop-UI property markers (UseWPF/…), so a
    // WPF/WinForms/MAUI/WinUI project — whose UI framework is a property, not a
    // package — still classifies as native-GUI; plus the .fsproj's own SDK and
    // FrameworkReference markers, so a plain ASP.NET Core / Minimal API project
    // — which reaches ASP.NET through `Sdk="Microsoft.NET.Sdk.Web"` and a
    // FrameworkReference, and carries NO web PackageReference — still
    // classifies as web instead of falling through to Console.
    PackageRefs =
      packageRefs
      @ activeUiPropertyMarkers proj
      @ WorkflowTypes.ProjectFileMarkers.read proj.ProjectFileName
    LoadMode = LoadMode.Evaluated
    Build = BuildOptimization.ofAssemblyFile proj.TargetPath }

/// Classify all projects in a solution, returning a map of path to classification.
let classifyProjects (projects: ProjectOptions list) : ClassifiedProject list =
  projects |> List.map classifyProject

/// Classification-relevant properties read directly from an .fsproj's XML —
/// used only for the manual-parse fallback path, whose `FSharpProjectOptions`
/// carry no Ionide `AllProperties`/`PackageReferences` to read `classifyProject`
/// from. Best-effort: a read/parse failure yields all-unknown rather than
/// throwing — this only degrades UI classification, never the eval path the
/// fallback exists to keep alive.
type private FallbackProjectProps = {
  OutputType: string option
  IsTestProject: bool option
  PackageRefs: string list
}

let private readFallbackProjectProps (projPath: string) : FallbackProjectProps =
  try
    let doc = XDocument.Load (Path.GetFullPath projPath)
    let propValue (name: string) =
      doc.Descendants(XName.Get name) |> Seq.tryHead |> Option.map (fun e -> e.Value.Trim())
    let outputType = propValue "OutputType"
    let isTestProjectProp =
      propValue "IsTestProject"
      |> Option.map (fun v -> String.Equals(v, "true", StringComparison.OrdinalIgnoreCase))
    let packageRefs =
      doc.Descendants(XName.Get "PackageReference")
      |> Seq.choose (fun el -> el.Attribute(XName.Get "Include") |> Option.ofObj |> Option.map (fun a -> a.Value))
      |> Seq.toList
    // Same desktop-UI markers as activeUiPropertyMarkers, read straight from
    // the XML since there is no ProjectOptions.AllProperties here.
    let uiMarkers =
      [ "UseWPF"; "UseWindowsForms"; "UseMaui"; "UseWinUI" ]
      |> List.filter (fun prop ->
        match propValue prop with
        | Some v -> String.Equals(v, "true", StringComparison.OrdinalIgnoreCase)
        | None -> false)
    // Same SDK/FrameworkReference markers the Ionide path gets, from the same
    // single reader — so the fallback path cannot classify a Minimal API
    // project differently from the normal one.
    let projectFileMarkers = WorkflowTypes.ProjectFileMarkers.read projPath
    { OutputType = outputType
      IsTestProject = isTestProjectProp
      PackageRefs = packageRefs @ uiMarkers @ projectFileMarkers }
  with _ ->
    { OutputType = None; IsTestProject = None; PackageRefs = [] }

/// Classify a manual-parse fallback project (`FSharpProjectOptions` — no
/// Ionide `AllProperties`/`PackageReferences`) by reading its .fsproj XML
/// directly. Conservative by construction: `OutputType = Exe` is the ONLY
/// signal that can ever produce `Executable` — when it is absent, unreadable,
/// or anything else, the project is classified `Library` rather than guessed.
/// A wrongly-`Executable` fallback project would put a Run button on
/// something that cannot run; that is a worse lie than reporting Library on
/// something that happens to be runnable.
let classifyFallbackProject (mode: LoadMode) (fp: FSharpProjectOptions) : ClassifiedProject =
  let props = readFallbackProjectProps fp.ProjectFileName
  let role =
    match props.OutputType with
    | Some v when String.Equals(v, "Exe", StringComparison.OrdinalIgnoreCase) -> ProjectRole.Executable
    | _ ->
      match props.IsTestProject with
      | Some true -> ProjectRole.Test
      | _ when props.PackageRefs |> List.exists isTestPackageName -> ProjectRole.Test
      | _ -> ProjectRole.Library
  { Path = fp.ProjectFileName
    Role = role
    PackageRefs = props.PackageRefs
    LoadMode = mode
    // Parsed by hand: there is no evaluated TargetPath, so nothing to inspect.
    Build = BuildOptimization.Unknown "the project was parsed by hand, so there is no build output to inspect" }

/// Classify every project a Solution actually loaded — covering BOTH the
/// normal Ionide path (`Projects`) and the manual-parse fallback path
/// (`FsProjects` only) that `loadSolution` falls back to when Ionide's
/// workspace loader silently returns zero projects. Before this function,
/// `ProjectRoles` (ActorCreation.fs) read `sln.Projects` alone, so a fallback
/// session — which WORKS, `FsProjects` carries real source files — reported
/// `loadedProjects: []` everywhere: `/api/sessions`, the VS Code tree, and the
/// dashboard's project picker/Run button. Every caller must derive from this
/// one function so neither half of a Solution can be read alone again —
/// mirroring `projectDirectories` above, which already merges both sources
/// for the file watcher. Deduped by project path: a project present in both
/// (the normal case) is classified once, from the richer Ionide data.
let classifiedProjectsOf (sln: Solution) : ClassifiedProject list =
  let normal = classifyProjects sln.Projects
  let normalPaths = normal |> List.map (fun cp -> cp.Path) |> Set.ofList
  let fallback =
    sln.FsProjects
    |> List.filter (fun fp -> not (normalPaths.Contains fp.ProjectFileName))
    |> List.map (classifyFallbackProject sln.Mode)
  normal @ fallback

/// Attaches what the host could not make right to the projects it is about, keyed by project path. A
/// project that was parsed by hand keeps its fallback cause (the session is already Degraded for that and
/// the host's concerns are about evaluated build output); a project with no concerns is returned as is.
let withConcerns (concerns: (string * HostConcern) list) (roles: ClassifiedProject list) : ClassifiedProject list =
  let samePath (a: string) (b: string) =
    String.Equals(Path.GetFullPath a, Path.GetFullPath b, StringComparison.Ordinal)
  roles
  |> List.map (fun role ->
    let mine = concerns |> List.filter (fun (project, _) -> samePath project role.Path) |> List.map snd
    match mine, role.LoadMode with
    | [], _ -> role
    | _, LoadMode.ManualFallback _ -> role
    | _, LoadMode.Evaluated -> { role with LoadMode = LoadMode.EvaluatedWithConcerns(List.distinct mine) }
    | _, LoadMode.EvaluatedWithConcerns existing ->
      { role with LoadMode = LoadMode.EvaluatedWithConcerns(List.distinct (existing @ mine)) })

/// Best-effort target assembly for a fallback project: the manual fallback
/// never builds, so there is no per-project TargetPath — only the flat DLL
/// list `ManualProjectParse.collectBinReferences` gathered from every
/// project's bin dir. Match by expected output filename (`<ProjectName>.dll`).
/// When no match exists, the project has no known target — omitted rather
/// than pointing `run_app` at a guessed, possibly wrong, assembly.
let private fallbackProjectTarget (references: DllName list) (fp: FSharpProjectOptions) : (string * string) option =
  let expectedName = Path.GetFileNameWithoutExtension(fp.ProjectFileName) + ".dll"
  references
  |> List.tryFind (fun dll -> String.Equals(Path.GetFileName dll, expectedName, StringComparison.OrdinalIgnoreCase))
  |> Option.map (fun target -> fp.ProjectFileName, target)

/// Each loaded project paired with the assembly path the session actually
/// runs from — covering both the normal Ionide path (`Projects.TargetPath`)
/// and the manual-parse fallback path (best-effort, see
/// `fallbackProjectTarget`). See `classifiedProjectsOf` for why both sources
/// must be merged by one function.
let projectTargetsOf (sln: Solution) : (string * string) list =
  let normal = sln.Projects |> List.map (fun po -> po.ProjectFileName, po.TargetPath)
  let normalPaths = normal |> List.map fst |> Set.ofList
  let fallback =
    sln.FsProjects
    |> List.filter (fun fp -> not (normalPaths.Contains fp.ProjectFileName))
    |> List.choose (fallbackProjectTarget sln.References)
  normal @ fallback

/// Orders projects so every project appears AFTER all of its own project
/// references (a dependency-first topological sort by `ReferencedProjects`).
///
/// WHY: Ionide's `WorkspaceLoader` returns the explicitly-requested project(s)
/// first, followed by their transitive references in discovery order — NOT
/// dependency order. Feeding FSI `-r:` flags in that order (the dependent
/// project's assembly referenced BEFORE the assembly it depends on) makes FCS
/// resolve an ambiguous cross-assembly name incorrectly: verified live, when
/// `SageFs.Tests.dll` (declaring namespace `SageFs.Tests`) was referenced
/// before `SageFs.dll` (declaring `[<RequireQualifiedAccess>] PaneId` — a
/// union type living directly in namespace `SageFs`, with a case named
/// `Tests`), resolving `SageFs.Tests.EvalTimelineTests` failed with "the
/// union case 'Tests' ... requires the union type name ('PaneId')" instead of
/// finding the sibling namespace — a bogus ambiguity between the namespace
/// segment and the qualified-access union case. Referencing `SageFs.dll`
/// first (as a normal build's dependency order does) resolves it correctly.
/// (roast-4 #0, dogfood REPL gate.)
let private topoSortByProjectReferences (projects: ProjectOptions list) : ProjectOptions list =
  let byPath =
    projects
    |> List.map (fun p -> Path.GetFullPath p.ProjectFileName, p)
    |> Map.ofList
  let visited = System.Collections.Generic.HashSet<string>()
  let result = System.Collections.Generic.List<ProjectOptions>()
  let rec visit (p: ProjectOptions) =
    let key = Path.GetFullPath p.ProjectFileName
    match visited.Add(key) with
    | false -> ()
    | true ->
      for r in p.ReferencedProjects do
        match byPath.TryFind(Path.GetFullPath r.ProjectFileName) with
        | Some referenced -> visit referenced
        | None -> ()
      result.Add(p)
  for p in projects do
    visit p
  result |> List.ofSeq

/// Where a missing DLL was supposed to come from.
[<RequireQualifiedAccess>]
type MissingDllSource =
  /// The build output of a loaded project, at the TFM it was loaded at.
  | ProjectOutput of project: string * targetFramework: string
  /// A package or compiler reference (not something a project here builds).
  | Reference

/// A DLL warmup needed and couldn't find, and every path it tried.
type MissingDll = {
  Dll: string
  LookedIn: string list
  Source: MissingDllSource
}

/// The warmup error for missing DLLs. It used to say "this project isn't
/// built yet" no matter what, which was a lie when SageFs was looking in the
/// wrong TFM folder of a project that WAS built. So it names every path it
/// tried, with the project and TFM each one belongs to. Then you can check
/// the folder yourself and tell "not built" from "looked in the wrong place".
let describeMissingDlls (missing: MissingDll list) : string =
  let describe (m: MissingDll) =
    let owner =
      match m.Source with
      | MissingDllSource.ProjectOutput (project, tfm) ->
        sprintf "%s, the %s output of %s" (Path.GetFileName m.Dll) tfm (Path.GetFileName project)
      | MissingDllSource.Reference -> sprintf "%s (a referenced assembly)" (Path.GetFileName m.Dll)
    let paths = m.LookedIn |> List.map (sprintf "      %s") |> String.concat "\n"
    sprintf "  - %s. Looked in:\n%s" owner paths
  let frameworks =
    missing
    |> List.choose (fun m ->
      match m.Source with
      | MissingDllSource.ProjectOutput (_, tfm) -> Some tfm
      | MissingDllSource.Reference -> None)
    |> List.distinct
  let notBuiltHint =
    match frameworks with
    | [] -> "the project isn't built yet"
    | tfms -> sprintf "the project isn't built for %s yet" (String.concat "/" tfms)
  sprintf
    "Not all DLLs are found (%d missing). These are the exact paths SageFs checked:\n%s\n\
     If those files don't exist, %s. If the DLL is sitting in some other folder, SageFs looked in the wrong place, \
     and that's a SageFs bug worth reporting with this message.\n\
     Recover without leaving SageFs: run hard_reset_fsi_session with rebuild:true (or click HARD_RESET on the dashboard). \
     SageFs builds the project and shows any compiler errors (e.g. FS0001) right here, so you never have to switch to a \
     terminal to find out why the build fails. (You can also build it yourself first: dotnet build.)"
    missing.Length
    (missing |> List.map describe |> String.concat "\n")
    notBuiltHint

let solutionToFsiArgs (logger: ILogger) (_useAsp: bool) (hotReload: bool) sln =
  let orderedProjects = topoSortByProjectReferences sln.Projects
  let projectDlls = orderedProjects |> Seq.map _.TargetPath

  let nugetDlls =
    orderedProjects |> Seq.collect _.PackageReferences |> Seq.map _.FullPath

  let otherDlls = sln.References

  let allDlls =
    projectDlls
    |> Seq.append nugetDlls
    |> Seq.append otherDlls
    |> Seq.distinct
    |> List.ofSeq

  // The -r: references each project passes its compiler (framework assemblies
  // and referenced projects' reference assemblies), resolved to outputs that
  // exist — after a Release-only build they point into obj/Debug and would
  // otherwise kill FSI at startup with a bare StopProcessingExn.
  //
  // WHY the file-name dedupe against allDlls: Ionide's OtherOptions carries
  // each project's OWN "-r:" flags as MSBuild originally emitted them —
  // including project-to-project references resolved to their COMPILE-TIME
  // "obj/<Config>/<TFM>/ref/X.dll" reference assemblies, which are NEVER
  // rewritten to the shadow-copy path the way projectDlls' TargetPath is.
  // Feeding FSI both "-r:<shadow>/X.dll" (allDlls, real IL, the assembly the
  // session actually executes) AND "-r:.../obj/.../ref/X.dll" (compilerRefs,
  // a distinct file with the SAME assembly identity) hands the compiler two
  // separate physical files for one logical assembly — a needless duplicate
  // reference (and, on a Release-only build, a stale/missing-DLL risk since
  // the ref/ path is never shadow-copied). allDlls already carries the one
  // copy FSI should execute against, so any compilerRefs entry naming the
  // same file is dropped.
  let allDllNames =
    allDlls
    |> Seq.map Path.GetFileName
    |> Set.ofSeq

  let compilerRefs =
    orderedProjects
    |> Seq.collect _.OtherOptions
    |> Seq.filter (fun s ->
      s.StartsWith("-r:", System.StringComparison.Ordinal)
      && s.EndsWith(".dll", System.StringComparison.Ordinal))
    |> Seq.map (fun s ->
      let path = s.Substring 3
      resolveSiblingConfigOutput path |> Option.defaultValue path)
    |> Seq.filter (fun path -> not (allDllNames.Contains(Path.GetFileName path)))
    |> Seq.distinct
    |> List.ofSeq

  match (allDlls @ compilerRefs) |> List.filter (File.Exists >> not) |> List.distinct with
  | [] -> ()
  | missing ->
    for dll in missing do
      logger.LogError (sprintf "Missing DLL: %s" dll)
    let producedBy =
      orderedProjects
      |> List.map (fun po -> po.TargetPath, MissingDllSource.ProjectOutput (po.ProjectFileName, po.TargetFramework))
      |> Map.ofList
    let message =
      missing
      |> List.map (fun dll ->
        { Dll = dll
          LookedIn = dll :: (siblingConfigPath dll |> Option.toList)
          Source = producedBy.TryFind dll |> Option.defaultValue MissingDllSource.Reference })
      |> describeMissingDlls
    // A multi-targeted project with no build for any framework this host can load:
    // say every framework folder checked, which would be accepted, and the build command.
    let frameworkAdvice =
      orderedProjects
      |> List.filter (fun po -> List.contains po.TargetPath missing)
      |> List.choose (fun po ->
        match FrameworkPicker.declaredFrameworksOf po with
        | []
        | [ _ ] -> None
        | declared ->
          match FrameworkPicker.choose Environment.Version.Major declared (FrameworkPicker.outputsFor po.TargetPath po.TargetFramework) File.Exists File.GetLastWriteTimeUtc with
          | FrameworkPicker.Pick.Chosen _ -> None
          | unbuilt -> Some (FrameworkPicker.describe po.ProjectFileName unbuilt))
    failwith (String.concat "\n" (message :: frameworkAdvice))
  // Flags from project OtherOptions that FSI should inherit for source-level
  // compatibility (e.g. --checknulls+ from <Nullable>enable</Nullable>).
  // We explicitly exclude --warnaserror (too strict for REPL) and --optimize
  // (irrelevant for interactive eval).
  let fsiSafeFlags =
    orderedProjects
    |> Seq.collect _.OtherOptions
    |> Seq.filter (fun s ->
      s.StartsWith("--checknulls", System.StringComparison.Ordinal)
      || s.StartsWith("--nowarn", System.StringComparison.Ordinal)
      || s.StartsWith("--langversion", System.StringComparison.Ordinal))
    |> Seq.distinct

  [|
    "fsi"
    // "--multiemit-" disables FSI multi-assembly mode, keeping all code in a single
    // assembly. This prevents the canonical F# pattern (type T + module T) from breaking
    // across submission boundaries. Always enable to ensure type references remain valid.
    "--multiemit-"
    // Hot reload compiles a patch the way the app was built. SageFs builds a session's project with
    // `Optimize=false` (BuildOptimization), and FSI's own default is to optimize: it turns a `task { }`
    // into a static state machine where the build made a chain of closures, and folds a captured
    // constant into the closure, which changes the closure's fields. A patch compiled differently
    // from the code it replaces cannot be matched against it closure for closure, so a lambda with a
    // `task` or `async` in it would be a restart for no reason a user could name.
    if hotReload then
      "--optimize-"
    yield! allDlls |> Seq.map (sprintf "-r:%s")
    yield! sln.LibPaths |> Seq.map (sprintf "--lib:%s")
    yield! sln.OtherArgs
    yield! fsiSafeFlags
    // Always include the projects' compiler references (framework assemblies
    // such as ASP.NET Core, and referenced projects) — resolved above.
    yield! compilerRefs |> Seq.map (sprintf "-r:%s")
  |]
