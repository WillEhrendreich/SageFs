---
tier: 4
concepts: sdk-pinned-host, host-last-used-marker
covers: SageFs.Core/FsiHostBuild.fs
already: You know each session's FSI host is built as its own small project from the project's SDK and sources.
learns: This page reads the host build cache, so you can say what the cache key hashes, why roll-forward is disabled, and what the last-used marker records.
tools: proof, grill, quiz-why, demon-watch
---

# cache the host by SDK and source, then record its last use

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="cache the host by SDK and source, then record its last use" data-config="%5B%7B%22title%22%3A%22Sdk%20pinned%20host%22%2C%22detail%22%3A%22a%20cached%20host%20also%20needs%20evidence%20of%20recent%20use.%22%7D%2C%7B%22title%22%3A%22Host%20last%20used%20marker%22%2C%22detail%22%3A%22these%20windows%20prove%20the%20cache%20identity%20and%20the%20recency%20marker.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

## why

a cached host also needs evidence of recent use.

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Reflection tools sit on a shelf after the first build, with PlanSlot, planCache and planBuildLock named on the workbench.">
  <figcaption>The first build leaves a keyed cache behind a lock. A host cache that drops source bytes from its key reuses the wrong build.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

markUsed writes .last-used when a session is about to run that host, so workspace hygiene can separate a live cache entry from one nobody has used for a month (SageFs.Core/FsiHostBuild.fs:325#Record). the write is best effort. if it fails, hygiene falls back to the directory's own time, which is the safe direction for a host that was just built (SageFs.Core/FsiHostBuild.fs:332#DateTime.UtcNow.ToString).

the isolated host needs the project's compiler, so its build carries the project's SDK identity and the exact embedded source bytes. one source list drives the resources, the cache copy and the host project (SageFs.Core/FsiHostBuild.fs:35#written). the cache key hashes the SDK version and those sources, and ensureBuiltWith adds the renamed Harmony bytes before it chooses the directory (SageFs.Core/FsiHostBuild.fs:135#either, SageFs.Core/FsiHostBuild.fs:348#selection.Version). the generated global.json disables roll-forward, so a nearby SDK cannot silently replace the selected one (SageFs.Core/FsiHostBuild.fs:145#previews).
---
the decisive line is SageFs.Core/FsiHostBuild.fs:147#rollForward.

```proof
sed -n '140,155p' SageFs.Core/FsiHostBuild.fs
---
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
```

these windows prove the cache identity and the recency marker. they do not measure a live host build or claim that every installed SDK passed.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Sdk%20pinned%20host%22%2C%22detail%22%3A%22a%20host%20source%20added%20in%20one%20place%20and%20missed%20in%20another%20fails%20inside%20a%20materialized%20cache%20folder.%22%7D%2C%7B%22title%22%3A%22Host%20last%20used%20marker%22%2C%22detail%22%3A%22a%20cache%20key%20that%20ignores%20source%20bytes%20reuses%20a%20stale%20host%20after%20a%20protocol%20or%20compiler%20fix.%22%7D%2C%7B%22title%22%3A%22Host%20last%20used%20marker%22%2C%22detail%22%3A%22without.last-used%2C%20hygiene%20loses%20the%20session-level%20recency%20signal%20and%20judges%20the%20directory%20time%20instead.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

a host source added in one place and missed in another fails inside a materialized cache folder.

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="A jagged process boundary on the right holds an isolated FSI host with a lit ember core, while the daemon and its workers sit to the left.">
  <figcaption>The isolated FSI host sits behind that boundary. Its cache is keyed by the project's SDK and source bytes.</figcaption>
</figure>

<details class="breaks-more">
<summary>more failure modes</summary>

the ratchet compares the fsproj compile and resource list with hostSourceNames (SageFs.Tests/FsiHostBuildTests.fs:85#System.Xml.Linq.XDocument.Load). a second ratchet checks that the embedded protocol bytes equal the source file the tests compiled (SageFs.Tests/FsiHostBuildTests.fs:95#protocol).

a cache key that ignores source bytes reuses a stale host after a protocol or compiler fix. a key that ignores the SDK can reuse a host built against a different FSharp.Compiler.Service API (SageFs.Core/FsiHostBuild.fs:135#either).

without .last-used, hygiene loses the session-level recency signal and judges the directory time instead (SageFs.Core/FsiHostBuild.fs:325#Record). the marker must be written on reuse as well as after a build.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read `repo-root-resolution` first so the build starts from the right checkout. then read FsiHostBuild.fs from hostSourceNames through ensureBuiltWith and markUsed. `fsharp-core-variant` handles the one library that needs a different app-local copy. `hygiene-decisions` reads the marker when it judges an old host cache.

## try it

1. change one embedded host source and predict a new cache directory under the same SDK.
2. run the same host twice and find markUsed on both the built and reused paths.
3. run the window below and identify the timestamp hygiene can read. a failed write leaves the directory time as the fallback.

the decisive line is SageFs.Core/FsiHostBuild.fs:332#DateTime.UtcNow.ToString.

```proof
sed -n '325,340p' SageFs.Core/FsiHostBuild.fs
---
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
```

</details>
