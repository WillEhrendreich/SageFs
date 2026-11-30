---
tier: 4
concepts: sdk-pinned-host, host-last-used-marker
covers: SageFs.Core/FsiHostBuild.fs
already: You know each session's FSI host is built as its own small project from the project's SDK and sources.
learns: This page reads the host build cache, so you can say what the cache key hashes, why roll-forward is disabled, and what the last-used marker records.
tools: proof, grill, quiz-why, demon-watch
---

# cache the host by SDK and source, then record its last use

## why

the isolated host needs the project's compiler, so its build carries the project's SDK identity and the exact embedded source bytes. one source list drives the resources, the cache copy and the host project (SageFs.Core/FsiHostBuild.fs:18#written). the cache key hashes the SDK version and those sources, and ensureBuiltWith adds the renamed Harmony bytes before it chooses the directory (SageFs.Core/FsiHostBuild.fs:118#either, SageFs.Core/FsiHostBuild.fs:331#selection.Version). the generated global.json disables roll-forward, so a nearby SDK cannot silently replace the selected one (SageFs.Core/FsiHostBuild.fs:128#previews).
---
the decisive line is SageFs.Core/FsiHostBuild.fs:130#rollForward.

```proof
sed -n '118,130p' SageFs.Core/FsiHostBuild.fs
---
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
```

a cached host also needs evidence of recent use. markUsed writes .last-used when a session is about to run that host, so workspace hygiene can separate a live cache entry from one nobody has used for a month (SageFs.Core/FsiHostBuild.fs:308#Record). the write is best effort. if it fails, hygiene falls back to the directory's own time, which is the safe direction for a host that was just built (SageFs.Core/FsiHostBuild.fs:315#DateTime.UtcNow.ToString).

these windows prove the cache identity and the recency marker. they do not measure a live host build or claim that every installed SDK passed.

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Reflection tools sit on a shelf after the first build, with PlanSlot, planCache and planBuildLock named on the workbench.">
  <figcaption>The first build leaves a keyed cache behind a lock. A host cache that drops source bytes from its key reuses the wrong build.</figcaption>
</figure>

## what breaks

a host source added in one place and missed in another fails inside a materialized cache folder. the ratchet compares the fsproj compile and resource list with hostSourceNames (SageFs.Tests/FsiHostBuildTests.fs:85#System.Xml.Linq.XDocument.Load). a second ratchet checks that the embedded protocol bytes equal the source file the tests compiled (SageFs.Tests/FsiHostBuildTests.fs:95#protocol).

a cache key that ignores source bytes reuses a stale host after a protocol or compiler fix. a key that ignores the SDK can reuse a host built against a different FSharp.Compiler.Service API (SageFs.Core/FsiHostBuild.fs:118#either).

without .last-used, hygiene loses the session-level recency signal and judges the directory time instead (SageFs.Core/FsiHostBuild.fs:308#Record). the marker must be written on reuse as well as after a build.

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="A jagged process boundary on the right holds an isolated FSI host with a lit ember core, while the daemon and its workers sit to the left.">
  <figcaption>The isolated FSI host sits behind that boundary. Its cache is keyed by the project's SDK and source bytes.</figcaption>
</figure>

## where it fits

read `repo-root-resolution` first so the build starts from the right checkout. then read FsiHostBuild.fs from hostSourceNames through ensureBuiltWith and markUsed. `fsharp-core-variant` handles the one library that needs a different app-local copy. `hygiene-decisions` reads the marker when it judges an old host cache.

## try it

1. change one embedded host source and predict a new cache directory under the same SDK.
2. run the same host twice and find markUsed on both the built and reused paths.
3. run the window below and identify the timestamp hygiene can read. a failed write leaves the directory time as the fallback.

the decisive line is SageFs.Core/FsiHostBuild.fs:315#DateTime.UtcNow.ToString.

```proof
sed -n '308,316p' SageFs.Core/FsiHostBuild.fs
---
/// Record that a session is about to run this host, so the cache can tell one in use from one nobody has used
/// for a month (workspace hygiene prunes by that age). Best effort: a host that cannot be marked is only judged
/// by its directory's own time, which is the safe direction for a host that was just built.
[<Literal>]
let HostLastUsedMarker = ".last-used"

let private markUsed (directory: string) : unit =
  try File.WriteAllText(Path.Combine(directory, HostLastUsedMarker), DateTime.UtcNow.ToString "o")
  with _ -> ()
```
