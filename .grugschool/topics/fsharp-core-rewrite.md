---
tier: 6
concepts: same-version-mismatch, selective-member-rewrite, metadata-shape-traps, nested-closure-walk, inline-hint-removal, shadow-copy-libpath
covers: SageFs.Core/IsolatedFsiSession.fs, SageFs.Core/ActorCreation.fs
already: You know FSharp.Core is the assembly every F# program loads, and the first core in the process wins.
learns: This page reads the FSharp.Core rewrite in IsolatedFsiSession, so you can say why two same-version cores differ, what the rewrite edits, and which metadata shapes refuse it.
tools: proof, grill, quiz-why
task: core-rewrite-shape-drill
---

# issue 141 needs a narrow rewrite on the shadow copy

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="issue 141 needs a narrow rewrite on the shadow copy" data-config="%5B%7B%22title%22%3A%22Same%20version%20mismatch%22%2C%22detail%22%3A%22two%20FSharp.Core%20files%20can%20carry%20the%20same%20version%20and%20still%20hold%20different%20members.%22%7D%2C%7B%22title%22%3A%22Selective%20member%20rewrite%22%2C%22detail%22%3A%22the%20rewrite%20runs%20on%20the%20shadow%20solution.%22%7D%2C%7B%22title%22%3A%22Metadata%20shape%20traps%22%2C%22detail%22%3A%22the%20metadata%20shape%20decides%20whether%20a%20call%20is%20found.%22%7D%2C%7B%22title%22%3A%22Nested%20closure%20walk%22%2C%22detail%22%3A%22the%20nested%20walk%20begins%20at%22%7D%2C%7B%22title%22%3A%22Inline%20hint%20removal%22%2C%22detail%22%3A%22a%20rewritten%20call%20can%20still%20be%20inlined%20by%20FCS%20against%20the%20caller's%20ambient%20core.%22%7D%2C%7B%22title%22%3A%22Shadow%20copy%20libpath%22%2C%22detail%22%3A%22these%20windows%20prove%20the%20mismatch%20signal%2C%20the%20narrow%20retarget%20rule%20and%20the%20shadow-copy%20handoff.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

## why

two FSharp.Core files can carry the same version and still hold different members.

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Three reply sheets feed one plan for Response; reflection tools rest on a shelf after the first build, and a workbench names PlanSlot and planCache.">
  <figcaption>Reflection walks the type once and leaves the tools on the shelf. The Cecil walk reaches the nested closure to find the one missing call.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/http-api-version-gate.svg" alt="An amber bead stops at a release gate whose rail still ends at max 4; after the range moves to max 5 the bead passes.">
  <figcaption>The gate admits one version inside a declared range. The rewrite retargets the one missing member and leaves the shared call where it is.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

the project's debug build can call a TaskBuilderBase.Using overload that the host's copy lacks, and the first core loaded in the process wins (SageFs.Core/IsolatedFsiSession.fs:157#BUILD). detectFSharpCoreMismatchWith uses file length as the cheap proof that two builds differ. an unreadable file or equal lengths returns None (SageFs.Core/IsolatedFsiSession.fs:179#positive).
---
the mismatch signal is at SageFs.Core/IsolatedFsiSession.fs:190#hostLen.

```proof
sed -n '190,197p' SageFs.Core/IsolatedFsiSession.fs
---
        HostSizeBytes = hostLen
        ProjectCopy = projectFSharpCore
        ProjectSizeBytes = projLen }
  | _ -> None

let private fileLengthOrNone (path: string) : int64 option =
  try Some(FileInfo(path).Length)
  with _ -> None
```

a file-size difference proves that the builds differ. it does not prove that the project calls a missing member. missingMethodKeys subtracts the host's public and family method keys from the project's keys (SageFs.Core/IsolatedFsiSession.fs:311#posture). rewriteReferenceWith redirects only call sites whose declaring type scopes to FSharp.Core and whose normalized signature belongs to that set (SageFs.Core/IsolatedFsiSession.fs:346#Scoping, SageFs.Core/IsolatedFsiSession.fs:399#Set.contains).

the retarget rule turns on SageFs.Core/IsolatedFsiSession.fs:399#Set.contains.

```proof
sed -n '390,409p' SageFs.Core/IsolatedFsiSession.fs
---
          (mr.Parameters |> Seq.map (fun p -> normalizeTypeName p.ParameterType) |> List.ofSeq)

      // Retargets an ordinary (non-generic-instantiated) MethodReference's declaring type + signature, IF
      // it both scopes to FSharp.Core and names one of the missing members. Returns whether it touched
      // anything so the GenericInstanceMethod case below can share the one rule — Cecil throws
      // InvalidOperationException if DeclaringType/ReturnType/Parameters are set directly on a
      // MethodSpecification, so a generic call's ElementMethod (an ordinary MethodReference) is what
      // actually needs retargeting.
      let retargetIfMissing (mr: Mono.Cecil.MethodReference) : bool =
        match scopesToOriginal mr.DeclaringType && Set.contains (keyOf mr) missingFromHost with
        | true ->
          mr.DeclaringType <- retarget mr.DeclaringType
          mr.ReturnType <- retarget mr.ReturnType
          for p in mr.Parameters do
            p.ParameterType <- retarget p.ParameterType
          true
        | false -> false

      // `modul.Types` lists TOP-LEVEL types only — Cecil does not recurse into `NestedTypes` on its own.
      // Live-verified this is where the actual bug was: `task { use r = ... }`'s `TaskBuilderBase.Using`
```

the metadata shape decides whether a call is found. Cecil renders a generic parameter by name in a MethodDefinition and by position in a MethodReference, so normalizeTypeName maps both to positional keys (SageFs.Core/IsolatedFsiSession.fs:278#POSITION). F# puts task { use ... } inside compiler-generated nested closure classes, so allTypes walks NestedTypes as well as top-level types (SageFs.Core/IsolatedFsiSession.fs:416#Mono.Cecil.TypeDefinition).

the nested walk begins at SageFs.Core/IsolatedFsiSession.fs:416#Mono.Cecil.TypeDefinition.

```proof
sed -n '412,425p' SageFs.Core/IsolatedFsiSession.fs
---
      // `Delay`/`Using`/continuation step in its own nested "Pipe #N input at line L" class). A walk over
      // `modul.Types` alone finds zero FSharp.Core call sites for this exact shape and silently returns
      // `None` — reproducing #141's own bug, which is exactly what the narrower rewrite regressed to
      // before this fix.
      let rec allTypes (t: Mono.Cecil.TypeDefinition) : Mono.Cecil.TypeDefinition seq =
        seq {
          yield t
          for nested in t.NestedTypes do
            yield! allTypes nested
        }

      let mutable touchedAny = false
      for t in modul.Types |> Seq.collect allTypes do
        for m in t.Methods do
```

a rewritten call can still be inlined by FCS against the caller's ambient core. when any call is retargeted, the rewrite removes FSharpOptimizationCompressedData resources and keeps the signature resources that type checking needs (SageFs.Core/IsolatedFsiSession.fs:446#List.exists). the renamed assembly then enters through a --lib search directory, which keeps it out of FCS's explicit references while the CLR resolves it at run time (SageFs.Core/IsolatedFsiSession.fs:230#avoids).

the hint strip sits at SageFs.Core/IsolatedFsiSession.fs:446#List.exists.

```proof
sed -n '445,455p' SageFs.Core/IsolatedFsiSession.fs
---
        modul.Resources
        |> Seq.filter (fun res -> optimizationResourcePrefixes |> List.exists (fun prefix -> res.Name.StartsWith(prefix, StringComparison.Ordinal)))
        |> Seq.toList // materialize before mutating the collection we're iterating
        |> List.iter (fun res -> modul.Resources.Remove res |> ignore)
        use output = new MemoryStream()
        assembly.Write output
        Some(output.ToArray())

  let private readAssemblyFromBytes (bytes: byte[]) : Mono.Cecil.AssemblyDefinition =
    Mono.Cecil.AssemblyDefinition.ReadAssembly(new MemoryStream(bytes))

```

the rewrite runs on the shadow solution. ActorCreation copies the assemblies and instruments those shadow target paths, then calls prepareHost on that solution and folds its shadow directory into LibPaths (SageFs.Core/ActorCreation.fs:124#ShadowCopy.shadowCopySolution, SageFs.Core/ActorCreation.fs:148#IsolatedFsiSession.prepareHost, SageFs.Core/ActorCreation.fs:150#fixedShadowDir). rewriteProjectFSharpCoreReferences writes the changed bytes to the shadow target and places the renamed core beside them (SageFs.Core/IsolatedFsiSession.fs:534#ProjectFSharpCoreIdentity.RewriteResult.Rewritten).

these windows prove the mismatch signal, the narrow retarget rule and the shadow-copy handoff. they do not swap the host's own FSharp.Core or claim that every third-party call shape is covered.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Same%20version%20mismatch%22%2C%22detail%22%3A%22comparing%20version%20strings%20misses%20issue%20141%20because%20both%20copies%20can%20report%20the%20same%20version.%22%7D%2C%7B%22title%22%3A%22Selective%20member%20rewrite%22%2C%22detail%22%3A%22renaming%20the%20whole%20AssemblyNameReference%20retargets%20shared%20Cecil%20TypeReferences.%22%7D%2C%7B%22title%22%3A%22Nested%20closure%20walk%22%2C%22detail%22%3A%22walking%20only%20modul.Types%20misses%20the%20nested%20resumable-code%20class%20that%20holds%20the%20Using%20call.%22%7D%2C%7B%22title%22%3A%22Inline%20hint%20removal%22%2C%22detail%22%3A%22keeping%20the%20optimization%20hints%20lets%20FCS%20inline%20a%20rewritten%20function%20into%20the%20caller%20and%20compile%20that%20body%20against%20the%20host%20core.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

comparing version strings misses issue 141 because both copies can report the same version.

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three worker terminals sit in a row beneath the daemon, each plugged in by an HTTP line, and a jagged process boundary holds an isolated FSI host with a lit ember core.">
  <figcaption>The rewritten core lands on the shadow copy before the isolated host behind this boundary starts.</figcaption>
</figure>

<details class="breaks-more">
<summary>more failure modes</summary>

equal file lengths also return None, so that answer means no mismatch was proven (SageFs.Core/IsolatedFsiSession.fs:178#testable).

renaming the whole AssemblyNameReference retargets shared Cecil TypeReferences. one FSharpFunc type can occur in a project closure and in Expecto's TestCaseBuilder.Run signature, so a blanket rewrite moves MissingMethodException to the third-party boundary (SageFs.Core/IsolatedFsiSession.fs:333#blanket, SageFs.Core/IsolatedFsiSession.fs:342#based).

walking only modul.Types misses the nested resumable-code class that holds the Using call. comparing raw FullName strings misses generic methods because the two metadata forms spell parameters differently (SageFs.Core/IsolatedFsiSession.fs:408#recurse, SageFs.Core/IsolatedFsiSession.fs:268#Renders).

keeping the optimization hints lets FCS inline a rewritten function into the caller and compile that body against the host core. exposing the renamed core through -r corrupts FCS unification, so the search path uses --lib (SageFs.Core/IsolatedFsiSession.fs:227#Exposing, SageFs.Core/IsolatedFsiSession.fs:230#avoids).

a late patch on flattened fsiArgs loses to earlier readers of the project's original build output. the rewrite belongs on the shadow target paths that session startup consumes (SageFs.Core/IsolatedFsiSession.fs:476#REAL, SageFs.Core/ActorCreation.fs:139#Fixed).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read `fsharp-core-variant` first for the SDK core and the FSharp.Core variant. then read the issue-141 comment above ProjectFSharpCoreIdentity before the code. `session-seam` explains why the rewrite must happen before the remote session starts. `host-lifecycle` covers process failure after startup. `core-rewrite-premise` questions whether this rewrite should exist and names the evidence that would settle it.

## try it

1. follow a debug-built task { use ... } call into its nested closure.
2. find the Using signature in missingMethodKeys, then retarget that call alone.
3. strip the optimization hints, write the shadow assembly, and add its directory to LibPaths.

the shadow handoff starts at SageFs.Core/ActorCreation.fs:148#IsolatedFsiSession.prepareHost.

```proof
sed -n '145,152p' SageFs.Core/ActorCreation.fs
---
  let sln, hostPrep =
    match a.FsiKind, shadowDir with
    | SageFs.SessionKinds.Isolated, Some _ ->
      let prep = IsolatedFsiSession.prepareHost a.Logger a.LoadConfig.WorkingDir sln
      match prep.ShadowLibDir with
      | Some fixedShadowDir -> { sln with LibPaths = fixedShadowDir :: sln.LibPaths }, prep
      | None -> sln, prep
    | _ -> sln, IsolatedFsiSession.noPreparation
```

the write lands at SageFs.Core/IsolatedFsiSession.fs:534#ProjectFSharpCoreIdentity.RewriteResult.Rewritten.

```proof
sed -n '538,547p' SageFs.Core/IsolatedFsiSession.fs
---
            match File.Exists renamedPath with
            | true -> ()
            | false ->
              let renamedBytes = renameAssembly ProjectFSharpCoreIdentity.RewrittenName (File.ReadAllBytes mismatch.ProjectCopy)
              File.WriteAllBytes(renamedPath, renamedBytes)
            fixedShadowDir <- Some shadowDir
            logger.LogWarning(
              sprintf
                "  Rewrote %s's FSharp.Core reference to its own identity in place for %d member(s) the host's build lacks (host: %s, %d bytes; project: %s, %d bytes)"
                (Path.GetFileName(po.TargetPath: string))
```

</details>
