---
tier: 4
concepts: project-core-host-variant, variant-copy-layout
covers: SageFs.Core/FsiHostBuild.fs, SageFs.Tests/FsiHostBuildTests.fs
already: You know an F# process loads one FSharp.Core and the runtime refuses a second in the default context.
learns: This page reads the FSharp.Core variant in FsiHostBuild, so you can say how the project's copy becomes the host's own and why the variant folder is content-addressed.
tools: proof, grill, quiz-why
---

# give a newer project core its own host folder

## why

a project can pin a newer FSharp.Core. an extra dependency manifest cannot replace the host's app-local copy, and the runtime refuses a second FSharp.Core in the default context. the variant makes the project's copy the host's own FSharp.Core (SageFs.Core/FsiHostBuild.fs:408#ensureFSharpCoreVariant). the host DLL and its manifests stay real copies because the runtime finds the app folder from the host's real path (SageFs.Core/FsiHostBuild.fs:378#FsiHost.deps.json).

the variant folder is content-addressed by the host folder and the SHA-256 of the project's FSharp.Core. a cross-process lock builds it once, and only the files that must be real are copied while the rest are symbolic links (SageFs.Core/FsiHostBuild.fs:406#symbolic).
---
the decisive line is SageFs.Core/FsiHostBuild.fs:406#symbolic.

```proof
sed -n '405,418p' SageFs.Core/FsiHostBuild.fs
---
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
```

these windows prove why the variant exists and how its folder is named. they do not swap the SDK host's own core in place.

<figure class="thesis-diagram">
  <img src="art/wire-contract.svg" alt="The same FsiProtocol source sheet is cut into both a worker and an isolated host, and a checkSupported stamp holds a NotRepresentable seal against the host door at startup.">
  <figcaption>The protocol source is shared by the original host and every variant. The app-local core is the part that changes.</figcaption>
</figure>

## what breaks

a symlinked FsiHost.dll in a variant makes the runtime find the original host folder. the project core then sits in the variant while the app folder still points at the SDK core. FSharp.Core.xml belongs to the SDK build and is skipped, while satellite folders remain available (SageFs.Core/FsiHostBuild.fs:437#FSharp.Core.xml, SageFs.Core/FsiHostBuild.fs:438#List.contains, SageFs.Tests/FsiHostBuildTests.fs:182#folders).

a variant folder keyed only by the host path reuses the first project core for every later project. hashing the core bytes gives different builds different folders and lets identical bytes reuse the same variant (SageFs.Core/FsiHostBuild.fs:406#symbolic).

copying every file as a symbolic link breaks the runtime's app-folder decision. copying every file as a real file loses the cheap shared closure. the variantCopies list draws that boundary (SageFs.Core/FsiHostBuild.fs:378#FsiHost.deps.json).

## where it fits

read `host-build-cache` first for the SDK host and its cache key. then read ensureFSharpCoreVariant and the copy loop. `fsharp-core-rewrite` handles the narrower same-version call-site problem after the host core is chosen. `wire-contract` explains the protocol source shared by the original host and every variant.

## try it

1. hash two different FSharp.Core builds and predict two variant folders under one host.
2. run the copy window below and find the branch that replaces FSharp.Core.dll.
3. check FsiHost.dll in the same window. it uses a real copy, so the runtime keeps the variant as its app folder.

the decisive line is SageFs.Core/FsiHostBuild.fs:438#List.contains.

```proof
sed -n '432,443p' SageFs.Core/FsiHostBuild.fs
---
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
```
