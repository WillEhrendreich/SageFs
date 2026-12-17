module SageFs.Tests.PackageRuntimeAssetsTests

// A package that ships a reference assembly (`ref/<tfm>/X.dll`) next to the file that runs (`lib/<tfm>/X.dll`) used
// to reach FSI as its reference assembly, because Ionide's `PackageReferences` and the `-r:` options are MSBuild's
// compile assets. FSI then failed every use of the package with "Reference assemblies cannot be loaded for execution"
// (SkiaSharp 4.153.1). These pin that a session runs the runtime asset MSBuild names in `RuntimeCopyLocalItems`.

open System
open System.IO
open Expecto
open Expecto.Flip
open FsCheck
open FsCheck.FSharp
open Ionide.ProjInfo.Types
open SageFs
open SageFs.PackageRuntimeAssets
open SageFs.Tests.SharedGenerators

let nugetRoot = Path.Combine(Path.GetTempPath(), "sagefs-package-runtime-assets", "packages")

let assetPath (package: string) (version: string) (folder: string) (file: string) =
  Path.Combine(nugetRoot, package.ToLowerInvariant(), version, folder, "net10.0", file)

let runtimeItem (package: string) (version: string) (path: string) : string * Map<string, string> =
  path,
  Map.ofList
    [ "NuGetPackageId", package
      "NuGetPackageVersion", version
      "AssetType", "runtime"
      "CopyLocal", "true"
      "DestinationSubPath", Path.GetFileName path ]

let project (references: PackageReference list) (otherOptions: string list) (runtime: (string * Map<string, string>) list) : ProjectOptions =
  { ProjectId = None
    ProjectFileName = Path.Combine(nugetRoot, "App", "App.fsproj")
    TargetFramework = "net10.0"
    SourceFiles = []
    OtherOptions = otherOptions
    ReferencedProjects = []
    PackageReferences = references
    LoadTime = DateTime.UtcNow
    TargetPath = Path.Combine(nugetRoot, "App", "bin", "App.dll")
    TargetRefPath = None
    ProjectOutputType = ProjectOutputType.Library
    ProjectSdkInfo =
      { IsTestProject = false
        Configuration = "Debug"
        IsPackable = false
        TargetFramework = "net10.0"
        TargetFrameworkIdentifier = ".NETCoreApp"
        TargetFrameworkVersion = "v10.0"
        MSBuildAllProjects = []
        MSBuildToolsVersion = ""
        ProjectAssetsFile = ""
        RestoreSuccess = true
        Configurations = []
        TargetFrameworks = []
        RunArguments = None
        RunCommand = None
        IsPublishable = None }
    Items = []
    Properties = []
    CustomProperties = []
    AllProperties = Map.empty
    AllItems =
      match runtime with
      | [] -> Map.empty
      | items -> Map.ofList [ "RuntimeCopyLocalItems", Set.ofList items ]
    Analyzers = [] }

let frameworkRef = "-r:" + Path.Combine(Path.GetTempPath(), "packs", "Microsoft.NETCore.App.Ref", "ref", "net10.0", "System.Runtime.dll")

/// How a generated package lays out the one assembly it ships.
type Layout =
  /// `ref/` to compile against, `lib/` to run.
  | RefAndLib
  /// `lib/` only: the compile asset is the runtime asset.
  | LibOnly
  /// A compile asset and no runtime asset at all (`ExcludeAssets="runtime"`).
  | CompileOnly

type GeneratedPackage = { Name: string; Version: string; File: string; Layout: Layout }

let compileAsset (p: GeneratedPackage) =
  match p.Layout with
  | RefAndLib
  | CompileOnly -> assetPath p.Name p.Version "ref" p.File
  | LibOnly -> assetPath p.Name p.Version "lib" p.File

let runtimeAsset (p: GeneratedPackage) =
  match p.Layout with
  | RefAndLib
  | LibOnly -> Some(assetPath p.Name p.Version "lib" p.File)
  | CompileOnly -> None

/// Packages with distinct names (one reference each, as MSBuild reports them); a small pool of file names, so two
/// packages often ship an assembly of the same name.
let genPackages : Gen<GeneratedPackage list> =
  gen {
    let! count = Gen.choose (0, 6)
    let! files = Gen.listOfLength count (Gen.elements [ "Shared.dll"; "Skia.dll"; "Other.dll" ])
    let! versions = Gen.listOfLength count (Gen.elements [ "1.0.0"; "4.153.1" ])
    let! layouts = Gen.listOfLength count (Gen.elements [ RefAndLib; LibOnly; CompileOnly ])
    return
      List.zip3 files versions layouts
      |> List.mapi (fun i (file, version, layout) -> { Name = sprintf "Pkg%d" i; Version = version; File = file; Layout = layout })
  }

let projectOf (packages: GeneratedPackage list) : ProjectOptions =
  let references =
    packages |> List.map (fun p -> { Name = p.Name; Version = p.Version; FullPath = compileAsset p })
  let options =
    [ yield "--debug:portable"
      yield frameworkRef
      for p in packages do
        yield "--define:TRACE"
        yield "-r:" + compileAsset p ]
  let runtime =
    packages |> List.choose (fun p -> runtimeAsset p |> Option.map (runtimeItem p.Name p.Version))
  project references options runtime

let skiaCompile = assetPath "SkiaSharp" "4.153.1" "ref" "SkiaSharp.dll"
let skiaRuntime = assetPath "SkiaSharp" "4.153.1" "lib" "SkiaSharp.dll"

/// The shape of the report: SkiaSharp compiles against ref/net10.0 and runs lib/net10.0.
let skiaProject () =
  project
    [ { Name = "SkiaSharp"; Version = "4.153.1"; FullPath = skiaCompile } ]
    [ "--debug:portable"; frameworkRef; "-r:" + skiaCompile; "--optimize-" ]
    [ runtimeItem "SkiaSharp" "4.153.1" skiaRuntime ]

// Microsoft.Data.SqlClient 7.0.2: `lib/` holds a file that throws PlatformNotSupportedException for everything, and the
// real implementations are in `runtimes/unix/lib` and `runtimes/win/lib`.

let mac = hostRuntimes { Running = "osx-arm64"; Os = "osx"; Arch = "arm64" }
let windows = hostRuntimes { Running = "win-x64"; Os = "win"; Arch = "x64" }
let alpine = hostRuntimes { Running = "linux-musl-x64"; Os = "linux"; Arch = "x64" }

let sqlPortable = assetPath "SqlClient" "7.0.2" "lib" "SqlClient.dll"
let sqlFor (rid: string) = assetPath "SqlClient" "7.0.2" (Path.Combine("runtimes", rid, "lib")) "SqlClient.dll"
let sqlReference = { Name = "SqlClient"; Version = "7.0.2"; FullPath = sqlPortable }

let runtimeTargetItem (assetType: string) (rid: string) (path: string) : string * Map<string, string> =
  let _, metadata = runtimeItem "SqlClient" "7.0.2" path
  path, metadata |> Map.add "AssetType" assetType |> Map.add "RuntimeIdentifier" rid

let sqlItems (targets: (string * Map<string, string>) list) =
  Map.ofList
    [ "RuntimeCopyLocalItems", Set.ofList [ runtimeItem "SqlClient" "7.0.2" sqlPortable ]
      "RuntimeTargetsCopyLocalItems", Set.ofList targets ]

let sqlUnixAndWin = sqlItems [ runtimeTargetItem "runtime" "unix" (sqlFor "unix"); runtimeTargetItem "runtime" "win" (sqlFor "win") ]

let sqlRestore =
  sprintf
    """{
  "targets": {
    "net10.0": {
      "SqlClient/7.0.2": {
        "type": "package",
        "runtime": { "lib/net10.0/SqlClient.dll": {} },
        "runtimeTargets": {
          "runtimes/unix/lib/net10.0/SqlClient.dll": { "assetType": "runtime", "rid": "unix" },
          "runtimes/win/lib/net10.0/SqlClient.dll": { "assetType": "runtime", "rid": "win" },
          "runtimes/win-x64/native/SqlClient.SNI.dll": { "assetType": "native", "rid": "win-x64" }
        }
      }
    }
  },
  "libraries": { "SqlClient/7.0.2": { "type": "package", "path": "sqlclient/7.0.2" } },
  "packageFolders": { "%s": {} }
}"""
    (nugetRoot.Replace('\\', '/'))

[<Tests>]
let tests =
  testList "PackageRuntimeAssets" [
    testList "a package that ships a reference assembly" [
      test "its package reference names the file that runs, not the reference assembly" {
        (withRuntimeAssets (skiaProject ())).PackageReferences
        |> List.map _.FullPath
        |> Expect.equal "SkiaSharp should run lib/net10.0, as dotnet build's output does" [ skiaRuntime ]
      }

      test "its -r: option names the file that runs, and no other option moves" {
        (withRuntimeAssets (skiaProject ())).OtherOptions
        |> Expect.equal "only the SkiaSharp -r: changes" [ "--debug:portable"; frameworkRef; "-r:" + skiaRuntime; "--optimize-" ]
      }

      test "runAs names the runtime file" {
        { Name = "SkiaSharp"; Version = "4.153.1"; FullPath = skiaCompile }
        |> runAs (runtimeAssetsOf (skiaProject ()).AllItems)
        |> Expect.equal "the lib/ file is what runs" (RuntimeFile skiaRuntime)
      }

      test "the package id is matched without case, as NuGet does" {
        let items = Map.ofList [ "RuntimeCopyLocalItems", Set.ofList [ runtimeItem "skiasharp" "4.153.1" skiaRuntime ] ]
        { Name = "SkiaSharp"; Version = "4.153.1"; FullPath = skiaCompile }
        |> runAs (runtimeAssetsOf items)
        |> Expect.equal "a lower-case NuGetPackageId is the same package" (RuntimeFile skiaRuntime)
      }
    ]

    testList "what is not a package's runtime asset" [
      test "a file of the same name from another package is not used" {
        let other = assetPath "SkiaSharp.Fork" "4.153.1" "lib" "SkiaSharp.dll"
        let items = Map.ofList [ "RuntimeCopyLocalItems", Set.ofList [ runtimeItem "SkiaSharp.Fork" "4.153.1" other ] ]
        { Name = "SkiaSharp"; Version = "4.153.1"; FullPath = skiaCompile }
        |> runAs (runtimeAssetsOf items)
        |> Expect.equal "another package's SkiaSharp.dll is not this package's runtime asset" NoRuntimeAsset
      }

      test "the same package at another version is not used" {
        let older = assetPath "SkiaSharp" "3.119.0" "lib" "SkiaSharp.dll"
        let items = Map.ofList [ "RuntimeCopyLocalItems", Set.ofList [ runtimeItem "SkiaSharp" "3.119.0" older ] ]
        { Name = "SkiaSharp"; Version = "4.153.1"; FullPath = skiaCompile }
        |> runAs (runtimeAssetsOf items)
        |> Expect.equal "a different version is a different package" NoRuntimeAsset
      }

      test "a runtime item that no package owns is not a package's runtime asset" {
        let items = Map.ofList [ "RuntimeCopyLocalItems", Set.ofList [ skiaRuntime, Map.ofList [ "AssetType", "runtime" ] ] ]
        runtimeAssetsOf items |> Expect.isEmpty "an item without NuGetPackageId came from somewhere else"
      }

      test "a project with no runtime items is left as it is" {
        let compileOnly =
          project [ { Name = "SkiaSharp"; Version = "4.153.1"; FullPath = skiaCompile } ] [ "-r:" + skiaCompile ] []
        withRuntimeAssets compileOnly
        |> Expect.equal "nothing names a file to run instead" compileOnly
      }
    ]

    testList "a package that ships a managed assembly per runtime" [
      test "macOS runs the unix assembly and Windows the win one, not the portable file that only throws" {
        [ mac; windows ]
        |> List.map (fun runtimes -> runAs (runtimeAssetsFor runtimes sqlUnixAndWin) sqlReference)
        |> Expect.equal "each machine runs its own" [ RuntimeFile(sqlFor "unix"); RuntimeFile(sqlFor "win") ]
      }

      test "the most specific runtime wins" {
        let items = sqlItems [ runtimeTargetItem "runtime" "unix" (sqlFor "unix"); runtimeTargetItem "runtime" "osx" (sqlFor "osx") ]
        runAs (runtimeAssetsFor mac items) sqlReference
        |> Expect.equal "osx is closer to osx-arm64 than unix" (RuntimeFile(sqlFor "osx"))
      }

      test "the runtimes are the .NET host's list for each machine" {
        [ mac; windows; alpine ]
        |> Expect.equal
             "s_host_rids in the host's deps_format.cpp"
             [ [ "osx-arm64"; "osx"; "unix-arm64"; "unix"; "any" ]
               [ "win-x64"; "win"; "any" ]
               [ "linux-musl-x64"; "linux-musl"; "linux-x64"; "linux"; "unix-x64"; "unix"; "any" ] ]
      }

      test "musl takes linux-musl before linux-x64" {
        let items = sqlItems [ for rid in [ "linux-x64"; "linux-musl" ] -> runtimeTargetItem "runtime" rid (sqlFor rid) ]
        runAs (runtimeAssetsFor alpine items) sqlReference
        |> Expect.equal "the glibc build is not for this machine" (RuntimeFile(sqlFor "linux-musl"))
      }

      test "an any assembly runs where nothing closer does" {
        let items = sqlItems [ runtimeTargetItem "runtime" "any" (sqlFor "any"); runtimeTargetItem "runtime" "unix" (sqlFor "unix") ]
        [ mac; windows ]
        |> List.map (fun runtimes -> runAs (runtimeAssetsFor runtimes items) sqlReference)
        |> Expect.equal "unix on macOS, any on Windows" [ RuntimeFile(sqlFor "unix"); RuntimeFile(sqlFor "any") ]
      }

      test "the chosen runtime's files replace the package's other files, as in the .NET host" {
        let file (folder: string) (name: string) = assetPath "SqlClient" "7.0.2" folder name
        let other = assetPath "Other" "1.0.0" "lib" "Other.dll"
        let items =
          Map.ofList
            [ "RuntimeCopyLocalItems",
              Set.ofList
                [ runtimeItem "SqlClient" "7.0.2" (file "lib" "A.dll")
                  runtimeItem "SqlClient" "7.0.2" (file "lib" "PortableOnly.dll")
                  runtimeItem "Other" "1.0.0" other ]
              "RuntimeTargetsCopyLocalItems",
              Set.ofList
                [ runtimeTargetItem "runtime" "osx" (file "osx" "A.dll")
                  runtimeTargetItem "runtime" "unix" (file "unix" "UnixOnly.dll") ] ]
        runtimeAssetsFor mac items
        |> List.map _.Path
        |> Expect.equal "one group of this package, and another package untouched" [ other; file "osx" "A.dll" ]
      }

      test "a runtime with only NuGet's placeholder is skipped, as in the deps.json the SDK writes" {
        let placeholder = "\"runtimes/osx/lib/net10.0/_._\": { \"assetType\": \"runtime\", \"rid\": \"osx\" }, "
        let unix = "\"runtimes/unix/lib/net10.0/SqlClient.dll\": {"
        let json = sqlRestore.Replace(unix, placeholder + unix)
        [ mac; windows; [ "osx" ] ]
        |> List.map (fun runtimes ->
          runtimeAssetsOfRestore runtimes [ "net10.0" ] json (fun _ -> true)
          |> List.map (fun asset -> Path.GetRelativePath(Path.Combine(nugetRoot, "sqlclient", "7.0.2"), asset.Path).Replace('\\', '/')))
        |> Expect.equal
             "the next runtime that has a file, or lib/ when none has"
             [ [ "runtimes/unix/lib/net10.0/SqlClient.dll" ]
               [ "runtimes/win/lib/net10.0/SqlClient.dll" ]
               [ "lib/net10.0/SqlClient.dll" ] ]
      }

      test "a package with nothing for this machine runs its portable file" {
        let items = sqlItems [ runtimeTargetItem "runtime" "win" (sqlFor "win") ]
        runAs (runtimeAssetsFor mac items) sqlReference |> Expect.equal "lib/ is what is left" SameFile
      }

      test "a native file of the same name is not a managed assembly" {
        let items = sqlItems [ runtimeTargetItem "native" "unix" (sqlFor "unix") ]
        runAs (runtimeAssetsFor mac items) sqlReference |> Expect.equal "native assets are NativeAssets' business" SameFile
      }

      test "a restore record gives one file for the assembly, the one for the machine" {
        [ mac; windows ]
        |> List.map (fun runtimes ->
          runtimeAssetsOfRestore runtimes [ "net10.0" ] sqlRestore (fun _ -> true) |> List.map (fun asset -> Path.GetFullPath asset.Path))
        |> Expect.equal "two copies of one assembly is what FSI rejects"
          [ [ Path.GetFullPath(Path.Combine(nugetRoot, "sqlclient", "7.0.2", "runtimes", "unix", "lib", "net10.0", "SqlClient.dll")) ]
            [ Path.GetFullPath(Path.Combine(nugetRoot, "sqlclient", "7.0.2", "runtimes", "win", "lib", "net10.0", "SqlClient.dll")) ] ]
      }
    ]

    testList "properties" [
      testPropertyWithConfig propConfig "every package runs its runtime asset when it has one, and its compile asset otherwise" <|
        Prop.forAll (Arb.fromGen genPackages) (fun packages ->
          let result = withRuntimeAssets (projectOf packages)
          let expected = packages |> List.map (fun p -> runtimeAsset p |> Option.defaultValue (compileAsset p))
          let actualReferences = result.PackageReferences |> List.map _.FullPath
          let actualOptions = result.OtherOptions |> List.filter (fun o -> o.StartsWith "-r:" && o <> frameworkRef) |> List.map (fun o -> o.Substring 3)
          actualReferences = expected && actualOptions = expected)

      testPropertyWithConfig propConfig "no option other than a package's -r: changes, and none moves" <|
        Prop.forAll (Arb.fromGen genPackages) (fun packages ->
          let before = projectOf packages
          let after = withRuntimeAssets before
          let packageRefs = packages |> List.map (fun p -> "-r:" + compileAsset p) |> Set.ofList
          after.OtherOptions.Length = before.OtherOptions.Length
          && List.forall2 (fun b a -> packageRefs.Contains b || a = b) before.OtherOptions after.OtherOptions)

      testPropertyWithConfig propConfig "a package with no reference assembly is untouched" <|
        Prop.forAll (Arb.fromGen genPackages) (fun packages ->
          let libOnly = packages |> List.map (fun p -> { p with Layout = LibOnly })
          let before = projectOf libOnly
          withRuntimeAssets before = before)

      testPropertyWithConfig propConfig "applying it twice is applying it once" <|
        Prop.forAll (Arb.fromGen genPackages) (fun packages ->
          let once = withRuntimeAssets (projectOf packages)
          withRuntimeAssets once = once)
    ]
  ]
