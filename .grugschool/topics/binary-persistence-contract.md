---
tier: 4
concepts: persistence-file-split, crc-version-contract, atomic-write-one-backup, corruption-quarantine, opaque-format-cost
covers: SageFs.Core/Features/ManifestPersistence.fs, SageFs.Core/Features/TestCachePersistence.fs, SageFs.Core/Features/DaemonPersistence.fs
already: You know the daemon and its test cache write state that must survive a restart.
learns: This page reads the daemon.sagefm and .sagetc writers and readers, so you can say what each file holds, what the CRC proves, and when a corrupt manifest is quarantined.
tools: proof, grill, quiz-why
---

# two binary files, checked writes, explicit readers

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="two binary files, checked writes, explicit readers" data-config="%5B%7B%22title%22%3A%22Persistence%20file%20split%22%2C%22detail%22%3A%22This%20page%20reads%20the%20daemon.sagefm%20and.sagetc%20writers%20and%20readers%2C%20so%20you%20can%20say%20what%20each%20file%20holds%2C%20what%20the%20CRC%20proves%2C%20and%20when%20a%20corrupt%20manifest%20is%20quarantined.%22%7D%2C%7B%22title%22%3A%22Crc%20version%20contract%22%2C%22detail%22%3A%22This%20page%20reads%20the%20daemon.sagefm%20and.sagetc%20writers%20and%20readers%2C%20so%20you%20can%20say%20what%20each%20file%20holds%2C%20what%20the%20CRC%20proves%2C%20and%20when%20a%20corrupt%20manifest%20is%20quarantined.%22%7D%2C%7B%22title%22%3A%22Atomic%20write%20one%20backup%22%2C%22detail%22%3A%22This%20page%20reads%20the%20daemon.sagefm%20and.sagetc%20writers%20and%20readers%2C%20so%20you%20can%20say%20what%20each%20file%20holds%2C%20what%20the%20CRC%20proves%2C%20and%20when%20a%20corrupt%20manifest%20is%20quarantined.%22%7D%2C%7B%22title%22%3A%22Corruption%20quarantine%22%2C%22detail%22%3A%22This%20page%20reads%20the%20daemon.sagefm%20and.sagetc%20writers%20and%20readers%2C%20so%20you%20can%20say%20what%20each%20file%20holds%2C%20what%20the%20CRC%20proves%2C%20and%20when%20a%20corrupt%20manifest%20is%20quarantined.%22%7D%2C%7B%22title%22%3A%22Opaque%20format%20cost%22%2C%22detail%22%3A%22This%20page%20reads%20the%20daemon.sagefm%20and.sagetc%20writers%20and%20readers%2C%20so%20you%20can%20say%20what%20each%20file%20holds%2C%20what%20the%20CRC%20proves%2C%20and%20when%20a%20corrupt%20manifest%20is%20quarantined.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why



<details class="why-more">
<summary>more explanation and source anchors</summary>

<details>
<summary>reference: the persistence contract in full</summary>

ADR-3 now has a two-file split. daemon.sagefm holds the daemon's session registry, while .sagetc holds test outcomes, coverage, flaky history and quarantine state (docs/architecture-decisions.md:9#Today). DaemonPersistence keeps those routes separate: saveTestCache maps LiveTestState into TestCacheFile, and saveManifest maps daemon state into ManifestFile (SageFs.Core/Features/DaemonPersistence.fs:25#saveTestCache, SageFs.Core/Features/DaemonPersistence.fs:37#saveManifest).
---
start with SageFs.Core/Features/DaemonPersistence.fs:25#saveTestCache.

```proof
sed -n '24,34p' SageFs.Core/Features/DaemonPersistence.fs
---
  /// Save LiveTestState to .sagetc binary cache.
  let saveTestCache (sageFsDir: string) (projects: string list) (state: LiveTestState) : Result<string, string> =
    let hash = projectHash projects
    let stcData = TestCacheMapping.fromLiveTestState state
    TestCacheFile.save sageFsDir hash stcData

  /// Load LiveTestState from .sagetc binary cache.
  let loadTestCache (sageFsDir: string) (projects: string list) : Result<LiveTestState, string> =
    let hash = projectHash projects
    TestCacheFile.load sageFsDir hash
    |> Result.map TestCacheMapping.toLiveTestState
```

the other route begins at SageFs.Core/Features/DaemonPersistence.fs:37#saveManifest.

```proof
sed -n '36,46p' SageFs.Core/Features/DaemonPersistence.fs
---
  /// Save daemon session manifest to .sagefm binary.
  let saveManifest (sageFsDir: string) (state: DaemonManifest.DaemonManifestState) : Result<string, string> =
    let data = ManifestMapping.fromManifestState state
    ManifestFile.save sageFsDir data

  /// Load daemon session manifest from .sagefm binary.
  /// W26(R12): Returns ManifestLoadError DU instead of stringly-typed error string.
  /// Strips ManifestSource — backup fallback is logged inside ManifestFile.load.
  let loadManifest (sageFsDir: string) : Result<DaemonManifest.DaemonManifestState, ManifestTypes.ManifestLoadError> =
    ManifestFile.load sageFsDir
    |> Result.map (fun (data, _source) -> ManifestMapping.toManifestState data)
```

the reader checks the format version before it trusts the payload. a newer format or a higher minimum reader version is refused (SageFs.Core/Features/ManifestPersistence.fs:142#0us). the whole-file CRC covers header and payload with the stored CRC bytes zeroed, so one flipped payload byte fails the read (SageFs.Core/Features/ManifestPersistence.fs:155#ENTIRE).

grug reads the version check at SageFs.Core/Features/ManifestPersistence.fs:142#0us.

```proof
sed -n '141,145p' SageFs.Core/Features/ManifestPersistence.fs
---
      match formatVersion with
      | 0us -> err (sprintf "Unsupported format version %d" formatVersion)
      | v when v > ManifestWriter.currentFormatVersion ->
        err (sprintf "Unsupported format version %d (expected %d)" v ManifestWriter.currentFormatVersion)
      | _ ->
```

the checksum's reach shows at SageFs.Core/Features/ManifestPersistence.fs:155#ENTIRE.

```proof
sed -n '155,165p' SageFs.Core/Features/ManifestPersistence.fs
---
      // W15(R10): The stored CRC covers the ENTIRE file (header + payload) with bytes [36..39]
      // zeroed, so payload corruption also trips it. The error message below says
      // "File integrity CRC" for that reason and never calls it a header CRC.
      let forCrc = Array.copy data
      forCrc.[36] <- 0uy; forCrc.[37] <- 0uy; forCrc.[38] <- 0uy; forCrc.[39] <- 0uy
      let computedCrc = Crc32.computeAll forCrc
      match storedCrc = computedCrc with
      | false ->
        Instrumentation.persistenceCrcErrors.Add(
          1L, System.Collections.Generic.KeyValuePair("format", box "sfm1"))
        err (sprintf "File integrity CRC mismatch (whole-file check): stored=%08x computed=%08x" storedCrc computedCrc)
```


the test cache reader starts at SageFs.Core/Features/TestCachePersistence.fs:388#expected.

```proof
sed -n '385,397p' SageFs.Core/Features/TestCachePersistence.fs
---
  let read (data: byte[]) : Result<StcData, string> =
    if data.Length < 64 then err "File too short for STC1 header"
    elif data.[0] <> 0x53uy || data.[1] <> 0x54uy || data.[2] <> 0x43uy || data.[3] <> 0x31uy then
      err "Invalid magic: expected STC1"
    else
      let storedCrc = BitConverter.ToUInt32(data, 36)
      let forCrc = Array.copy data
      forCrc.[36] <- 0uy; forCrc.[37] <- 0uy; forCrc.[38] <- 0uy; forCrc.[39] <- 0uy
      let computed = Crc32.computeAll forCrc
      if storedCrc <> computed then
        Instrumentation.persistenceCrcErrors.Add(
          1L, System.Collections.Generic.KeyValuePair("format", box "stc1"))
        err (sprintf "Header CRC mismatch: stored=%08X computed=%08X" storedCrc computed)
```

a manifest save stages bytes in a unique temp file, keeps one best-effort .bak, then renames the temp over the primary (SageFs.Core/Features/ManifestPersistence.fs:303#Guid.NewGuid, SageFs.Core/Features/ManifestPersistence.fs:316#File.Move). the reader falls back to that backup when the primary is missing or corrupt.

the final rename sits at SageFs.Core/Features/ManifestPersistence.fs:316#File.Move.

```proof
sed -n '301,316p' SageFs.Core/Features/ManifestPersistence.fs
---
  let save (sageFsDir: string) (data: DaemonManifestData) : Result<string, string> =
    let path = manifestPath sageFsDir
    let tmpPath = sprintf "%s.%s.tmp" path (Guid.NewGuid().ToString("N"))
    try
      try
        Directory.CreateDirectory(sageFsDir) |> ignore
        let bakPath = path + ".bak"
        let bytes = ManifestWriter.write data
        File.WriteAllBytes(tmpPath, bytes)
        // Best-effort backup — don't fail the save if .bak creation fails
        match File.Exists(path) with
        | true ->
          try File.Copy(path, bakPath, overwrite = true)
          with _ -> ()
        | false -> ()
        File.Move(tmpPath, path, overwrite = true)
```

corruption quarantine is narrower than a retry. renameCorruptManifest moves only a permanent CorruptData primary to daemon.sagefm.corrupt.<ms>, so the next load is NotFound and a new save can proceed (SageFs.Core/Features/DaemonPersistence.fs:54#renameCorruptManifest). an IoError can be transient, so the same rename must not swallow it.
---
quarantine starts at SageFs.Core/Features/DaemonPersistence.fs:54#renameCorruptManifest.

```proof
sed -n '48,62p' SageFs.Core/Features/DaemonPersistence.fs
---
  /// W35(R14): Rename a corrupt manifest file to unblock future saves.
  /// CorruptData is permanent — the file will never become readable again.
  /// Renaming to daemon.sagefm.corrupt.<ms> lets loadManifest return NotFound,
  /// so subsequent mergeManifestWithExisting calls can proceed normally.
  /// Returns true if renamed successfully, false if file does not exist or rename fails.
  /// NOTE: Only call on CorruptData — do NOT call on IoError (transient lock; file may recover).
  let renameCorruptManifest (sageFsDir: string) : bool =
    let path = System.IO.Path.Combine(sageFsDir, "daemon.sagefm")
    match System.IO.File.Exists(path) with
    | false -> false
    | true ->
      let backupPath =
        sprintf "%s.corrupt.%d" path (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
      try
        System.IO.File.Move(path, backupPath)
```

the format is opaque. a person cannot read it with cat, and another tool needs a reader or a deliberate export (docs/architecture-decisions.md:84#opaque). CRC proves that the bytes match the stored checksum. it does not prove who wrote them, that a hostile writer kept the original meaning, or that the records describe reality.

<figure class="thesis-diagram">
  <img src="art/http-api-version-gate.svg" alt="A version bead on a paper rail stops at a release gate until the plugin range includes it; the gate then admits the bead.">
  <figcaption>The release gate admits a bead only inside the declared range. The reader checks a file version before it trusts the payload.</figcaption>
</figure>

</details>

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Atomic%20write%20one%20backup%22%2C%22detail%22%3A%22putting%20test%20state%20back%20into.sagefm%20couples%20two%20write%20frequencies%20and%20two%20recovery%20paths.%22%7D%2C%7B%22title%22%3A%22Crc%20version%20contract%22%2C%22detail%22%3A%22trusting%20a%20header%20because%20its%20CRC%20passes%20accepts%20a%20consistent%20hostile%20rewrite%20that%20recomputes%20the%20checksum.%22%7D%2C%7B%22title%22%3A%22Persistence%20file%20split%22%2C%22detail%22%3A%22a%20shared%20temp%20name%20lets%20two%20saves%20clobber%20each%20other's%20staging%20bytes.%22%7D%2C%7B%22title%22%3A%22Corruption%20quarantine%22%2C%22detail%22%3A%22renaming%20an%20IoError%20quarantines%20a%20file%20that%20may%20recover%20from%20a%20transient%20lock.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

putting test state back into .sagefm couples two write frequencies and two recovery paths.

<details class="breaks-more">
<summary>more failure modes</summary>

the current split gives the daemon registry and test cache separate files and readers (docs/architecture-decisions.md:9#Today).

trusting a header because its CRC passes accepts a consistent hostile rewrite that recomputes the checksum. the reader also checks declared sizes, offsets, counts and section capacity (SageFs.Core/Features/ManifestPersistence.fs:169#CONSISTENT).

a shared temp name lets two saves clobber each other's staging bytes. the unique temp path and final rename keep one completed file at the primary path (SageFs.Core/Features/ManifestPersistence.fs:303#Guid.NewGuid).

renaming an IoError quarantines a file that may recover from a transient lock. the note restricts quarantine to CorruptData (SageFs.Core/Features/DaemonPersistence.fs:53#NOTE).

CRC catches byte changes relative to the stored checksum, while version and bounds checks reject shapes the reader cannot safely parse (SageFs.Core/Features/ManifestPersistence.fs:155#ENTIRE).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read `fsharp-values-make-state-explicit` first for records, closed states and Result. then read DaemonPersistence.fs to see the two routes, ManifestPersistence.fs for the registry contract, and TestCachePersistence.fs for test state. `hygiene-decisions` can remove cache files only after their standing is known.

## try it

1. flip one payload byte and predict a whole-file CRC error.
2. rewrite a declared size and recompute the CRC. predict the separate size refusal.
3. corrupt the primary, keep a valid .bak, and follow ManifestFile.load to the backup.
4. quarantine a CorruptData primary and predict NotFound before the next save.

the backup handoff lands at SageFs.Core/Features/ManifestPersistence.fs:347#recovered.

```proof
sed -n '341,348p' SageFs.Core/Features/ManifestPersistence.fs
---
    match tryReadFile path with
    | Some (Ok data) -> Ok (data, ManifestSource.Primary)
    | primaryResult ->
      // Primary failed or missing — try backup
      match tryReadFile bakPath with
      | Some (Ok data) ->
        Utils.Log.warn "[ManifestPersistence] Primary manifest corrupt or missing, recovered from backup"
        Ok (data, ManifestSource.Backup)
```

</details>
