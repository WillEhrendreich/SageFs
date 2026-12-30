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

<figure class="toy-figure" data-concepts="same-version-mismatch, selective-member-rewrite, metadata-shape-traps, nested-closure-walk, inline-hint-removal, shadow-copy-libpath">
<div class="toy" data-toy="trace-model" data-model="fsharp-core-rewrite" data-title="What survives the shadow-copy rewrite?"></div>
<figcaption>Change the core pair, call shape and rewrite target. A nested closure or raw generic name hides the call; the original project copy stays untouched.</figcaption>
</figure>

## why

two FSharp.Core files can carry the same version and still hold different members.

```diagram
kind: flow
tag: cached plan
title: one plan per type, built once
sub: one first error kept in document order
node: cream | reply sheets | +reply 1; +reply 2; +reply 3; about 276 KB each
node: amber | plan for Response | +PlanSlot; +planCache; +lock; +published after children fill
node: rust | decode stops on first error | +MissingField: document order; +NotJson: broken syntax
node: moss | later readers | +placeholders until published
footer: cost is paid once; the reason travels back typed.
caption: Reflection walks the type once and leaves the tools on the shelf. The Cecil walk reaches the nested closure to find the one missing call.
```

```diagram
kind: flow
tag: wire change
title: the wire change crosses before the release
sub: the plugin moves its api range first; the gate refuses the host until it does
node: cream | 1 · sagefs.nvim | +compat.lua: min 4, max 5; +old max 4 crossed out; +POST /exec + writeBack; +widen and push first
node: rust | 2 · release gate --compat | +range still max 4; +apiVersion 5 stops; +UPDATE THE PLUGIN FIRST; +exit 1
node: moss | 3 · release gate --compat | +range now max 5; +apiVersion 5 inside range; +UNDERSTANDS apiVersion 5; +exit 0
note: NuGet version equality is a separate ledger; the gate reads the wire contract, apiVersion 5 in 4..5.
footer: POST /exec gained writeBack; apiVersion moved 4 to 5.
caption: The gate admits one version inside a declared range. The rewrite retargets the one missing member and leaves the shared call where it is.
```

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

## what breaks

comparing version strings misses issue 141 because both copies can report the same version.

```diagram
kind: flow
tag: system
title: one daemon, many sessions
sub: clients share one daemon; each session gets a worker and an isolated FSI host
node: cream | clients | +editor; +dashboard; +MCP; shared over HTTP + SSE
node: amber | daemon | +one per machine; +session registry; +MCP endpoints
node: moss | worker | +one per session; +talks HTTP to daemon; +owns IFsiSession
node: rust | isolated FSI host | +separate process; +runs user code; +state stays here
footer: one daemon owns sessions; workers do the work; user code stays in its own host.
caption: The rewritten core lands on the shadow copy before the isolated host behind this boundary starts.
```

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
