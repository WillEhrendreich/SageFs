---
tier: 6
concepts: same-version-mismatch, selective-member-rewrite, metadata-shape-traps, nested-closure-walk, inline-hint-removal, shadow-copy-libpath
covers: SageFs.Core/IsolatedFsiSession.fs, SageFs.Core/ActorCreation.fs
already: You know FSharp.Core is the assembly every F# program loads, and the first core in the process wins.
learns: This page reads the FSharp.Core rewrite in IsolatedFsiSession, so you can say why two same-version cores differ, what the rewrite edits, and which metadata shapes refuse it.
tools: proof, grill, quiz-why
---

# issue 141 needs a narrow rewrite on the shadow copy

## why

two FSharp.Core files can carry the same version and still hold different members. the project's debug build can call a TaskBuilderBase.Using overload that the host's copy lacks, and the first core loaded in the process wins (SageFs.Core/IsolatedFsiSession.fs:161#BUILD). detectFSharpCoreMismatchWith uses file length as the cheap proof that two builds differ. an unreadable file or equal lengths returns None (SageFs.Core/IsolatedFsiSession.fs:183#positive).
---
the mismatch signal is at SageFs.Core/IsolatedFsiSession.fs:191#hostLen.

```proof
sed -n '190,197p' SageFs.Core/IsolatedFsiSession.fs
---
  match fileLength hostFSharpCore, fileLength projectFSharpCore with
  | Some hostLen, Some projLen when hostLen <> projLen ->
    Some
      { HostCopy = hostFSharpCore
        HostSizeBytes = hostLen
        ProjectCopy = projectFSharpCore
        ProjectSizeBytes = projLen }
  | _ -> None
```

<figure class="thesis-diagram">
  <img src="art/cadence-a-core-rewrite.svg" alt="The project core and the host core both say version 13.1, but one sheet is thicker, and a method-key ledger holds the keys the host lacks.">
  <figcaption>The two same-version cores differ in length. A method-key ledger names the member the host lacks.</figcaption>
</figure>

a file-size difference proves that the builds differ. it does not prove that the project calls a missing member. missingMethodKeys subtracts the host's public and family method keys from the project's keys (SageFs.Core/IsolatedFsiSession.fs:315#posture). rewriteReferenceWith redirects only call sites whose declaring type scopes to FSharp.Core and whose normalized signature belongs to that set (SageFs.Core/IsolatedFsiSession.fs:350#Scoping, SageFs.Core/IsolatedFsiSession.fs:403#Set.contains).

the retarget rule turns on SageFs.Core/IsolatedFsiSession.fs:403#Set.contains.

```proof
sed -n '390,409p' SageFs.Core/IsolatedFsiSession.fs
---
      let keyOf (mr: Mono.Cecil.MethodReference) =
        methodKey
          mr.DeclaringType.FullName
          mr.Name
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
```

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Three reply sheets feed one plan for Response; reflection tools rest on a shelf after the first build, and a workbench names PlanSlot and planCache.">
  <figcaption>Reflection walks the type once and leaves the tools on the shelf. The Cecil walk reaches the nested closure to find the one missing call.</figcaption>
</figure>

the metadata shape decides whether a call is found. Cecil renders a generic parameter by name in a MethodDefinition and by position in a MethodReference, so normalizeTypeName maps both to positional keys (SageFs.Core/IsolatedFsiSession.fs:282#POSITION). F# puts task { use ... } inside compiler-generated nested closure classes, so allTypes walks NestedTypes as well as top-level types (SageFs.Core/IsolatedFsiSession.fs:420#Mono.Cecil.TypeDefinition).

the nested walk begins at SageFs.Core/IsolatedFsiSession.fs:420#Mono.Cecil.TypeDefinition.

```proof
sed -n '412,425p' SageFs.Core/IsolatedFsiSession.fs
---
      // `modul.Types` lists TOP-LEVEL types only — Cecil does not recurse into `NestedTypes` on its own.
      // Live-verified this is where the actual bug was: `task { use r = ... }`'s `TaskBuilderBase.Using`
      // call does not live on `Repro`'s own top-level methods at all — it lives on the `Invoke` method of
      // a compiler-generated closure class NESTED inside `Repro` (F#'s resumable-code desugaring puts each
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
```

<figure class="thesis-diagram">
  <img src="art/cadence-a-session-cancel.svg" alt="On the remote lane a worker interrupt stops at the seam while the eval token reaches the host; a value snapshot waits for the reply.">
  <figcaption>The remote lane puts work behind a seam and sends the token through it. The renamed core reaches the isolated host through a --lib path before that work starts.</figcaption>
</figure>

a rewritten call can still be inlined by FCS against the caller's ambient core. when any call is retargeted, the rewrite removes FSharpOptimizationCompressedData resources and keeps the signature resources that type checking needs (SageFs.Core/IsolatedFsiSession.fs:450#List.exists). the renamed assembly then enters through a --lib search directory, which keeps it out of FCS's explicit references while the CLR resolves it at run time (SageFs.Core/IsolatedFsiSession.fs:234#avoids).

the hint strip sits at SageFs.Core/IsolatedFsiSession.fs:450#List.exists.

```proof
sed -n '445,455p' SageFs.Core/IsolatedFsiSession.fs
---
      match touchedAny with
      | false -> None // every candidate call site already matches what the host has — nothing to rewrite
      | true ->
        modul.AssemblyReferences.Add(renamed)
        modul.Resources
        |> Seq.filter (fun res -> optimizationResourcePrefixes |> List.exists (fun prefix -> res.Name.StartsWith(prefix, StringComparison.Ordinal)))
        |> Seq.toList // materialize before mutating the collection we're iterating
        |> List.iter (fun res -> modul.Resources.Remove res |> ignore)
        use output = new MemoryStream()
        assembly.Write output
        Some(output.ToArray())
```

the rewrite runs on the shadow solution. ActorCreation copies the assemblies and instruments those shadow target paths, then calls prepareHost on that solution and folds its shadow directory into LibPaths (SageFs.Core/ActorCreation.fs:124#ShadowCopy.shadowCopySolution, SageFs.Core/ActorCreation.fs:148#IsolatedFsiSession.prepareHost, SageFs.Core/ActorCreation.fs:150#fixedShadowDir). rewriteProjectFSharpCoreReferences writes the changed bytes to the shadow target and places the renamed core beside them (SageFs.Core/IsolatedFsiSession.fs:538#ProjectFSharpCoreIdentity.RewriteResult.Rewritten).

<figure class="thesis-diagram">
  <img src="art/http-api-version-gate.svg" alt="An amber bead stops at a release gate whose rail still ends at max 4; after the range moves to max 5 the bead passes.">
  <figcaption>The gate admits one version inside a declared range. The rewrite retargets the one missing member and leaves the shared call where it is.</figcaption>
</figure>

these windows prove the mismatch signal, the narrow retarget rule and the shadow-copy handoff. they do not swap the host's own FSharp.Core or claim that every third-party call shape is covered.

## what breaks

comparing version strings misses issue 141 because both copies can report the same version. equal file lengths also return None, so that answer means no mismatch was proven (SageFs.Core/IsolatedFsiSession.fs:182#testable).

renaming the whole AssemblyNameReference retargets shared Cecil TypeReferences. one FSharpFunc type can occur in a project closure and in Expecto's TestCaseBuilder.Run signature, so a blanket rewrite moves MissingMethodException to the third-party boundary (SageFs.Core/IsolatedFsiSession.fs:337#blanket, SageFs.Core/IsolatedFsiSession.fs:346#based).

walking only modul.Types misses the nested resumable-code class that holds the Using call. comparing raw FullName strings misses generic methods because the two metadata forms spell parameters differently (SageFs.Core/IsolatedFsiSession.fs:412#recurse, SageFs.Core/IsolatedFsiSession.fs:272#Renders).

keeping the optimization hints lets FCS inline a rewritten function into the caller and compile that body against the host core. exposing the renamed core through -r corrupts FCS unification, so the search path uses --lib (SageFs.Core/IsolatedFsiSession.fs:231#Exposing, SageFs.Core/IsolatedFsiSession.fs:234#avoids).

a late patch on flattened fsiArgs loses to earlier readers of the project's original build output. the rewrite belongs on the shadow target paths that session startup consumes (SageFs.Core/IsolatedFsiSession.fs:480#REAL, SageFs.Core/ActorCreation.fs:139#Fixed).

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three worker terminals sit in a row beneath the daemon, each plugged in by an HTTP line, and a jagged process boundary holds an isolated FSI host with a lit ember core.">
  <figcaption>The rewritten core lands on the shadow copy before the isolated host behind this boundary starts.</figcaption>
</figure>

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

the write lands at SageFs.Core/IsolatedFsiSession.fs:538#ProjectFSharpCoreIdentity.RewriteResult.Rewritten.

```proof
sed -n '538,547p' SageFs.Core/IsolatedFsiSession.fs
---
          | ProjectFSharpCoreIdentity.RewriteResult.Rewritten rewrittenBytes ->
            File.WriteAllBytes(po.TargetPath, rewrittenBytes)
            let shadowDir = Path.GetDirectoryName(po.TargetPath: string)
            let renamedPath = Path.Combine(shadowDir, ProjectFSharpCoreIdentity.RewrittenName + ".dll")
            match File.Exists renamedPath with
            | true -> ()
            | false ->
              let renamedBytes = renameAssembly ProjectFSharpCoreIdentity.RewrittenName (File.ReadAllBytes mismatch.ProjectCopy)
              File.WriteAllBytes(renamedPath, renamedBytes)
            fixedShadowDir <- Some shadowDir
```
