/// Regression tests for a warmup bug reported live, verbatim:
///
///   FS0039 unknown — The namespace or module 'WaitForGraph' is not defined.
///   ✖ Failed to open WaitForGraph (namespace) — Operation could not be completed due to earlier error
///   FS0039 unknown — The namespace or module 'MushroomKingdom' is not defined.
///   ✖ Failed to open MushroomKingdom (namespace) — Operation could not be completed due to earlier error
///
/// Root cause: `extractOpensFromLines` (AppState.fs) scrapes `open X` lines
/// out of project source with no awareness of scope, and warmup replayed
/// them verbatim into the FSI session. Both names are opens that are legal
/// exactly where they're written and cannot possibly resolve from a
/// separately loaded FSI session:
///   - samples/from-koans/SageFs.Samples.Koans/AboutModules.fs:21
///     `open MushroomKingdom` — a PUBLIC module NESTED inside
///     `module SageFs.Samples.Koans.AboutModules`, opened by its bare name.
///   - SageFs.Tests/ArchitectureTests.fs:764 `open WaitForGraph` — a
///     PRIVATE module NESTED inside `module SageFs.Tests.ArchitectureTests`.
///
/// The pre-existing mitigation (`internalTopLevelModuleFullNames`, roast-7
/// F7) only excludes INTERNAL TOP-LEVEL modules — it filters on
/// `not t.IsNested`, so it never even looks at either shape above. This file
/// pins the fix: `resolveWarmupOpens` folds F7's rule and the nested-module
/// rule into one decision, using real reflection (`ArchitectureTests`'s own
/// `WaitForGraph` lives in this very test assembly) wherever possible so the
/// test exercises the real bug, not a hand-built stand-in.
module SageFs.Tests.WarmupOpenReplayTests

open Expecto
open Expecto.Flip
open FsCheck
open SageFs.WarmUp
open SageFs.OpenReplay
open SageFs.Tests.SharedGenerators

// ---------------------------------------------------------------------------
// A same-assembly stand-in for AboutModules.fs's shape: a PUBLIC module
// nested inside another module, opened by its bare name. The real
// samples/from-koans project isn't referenced by SageFs.Tests, so this
// mirrors its exact structure (public nested-inside-public) instead.
// ---------------------------------------------------------------------------
module PublicNestedSample =
  module MushroomKingdom =
    let mario = "Mario"

let private thisAssemblyTypes () =
  System.Reflection.Assembly.GetExecutingAssembly().GetTypes()

/// The REAL `WaitForGraph` fact — reflected out of this very test assembly,
/// off `SageFs.Tests.ArchitectureTests`'s own `module private WaitForGraph`
/// (ArchitectureTests.fs:669), the exact module the live bug report named.
let private realWaitForGraphFact () =
  thisAssemblyTypes ()
  |> reflectedModuleFacts
  |> List.tryFind (fun f -> f.BareName = "WaitForGraph")
  |> Option.defaultWith (fun () ->
    failwith "expected reflection to find SageFs.Tests.ArchitectureTests's own WaitForGraph nested module")

/// The REAL internal-namespaced-module fact — `module internal
/// WarmupReplayCache` inside `namespace SageFs` in SageFs.Core, reflected out
/// of that assembly. This is the Nehemiah `Wire` shape exactly: a module
/// declared inside a namespace, `internal`, therefore top-level (not nested)
/// in CLR terms with dotted full name `SageFs.WarmupReplayCache` while its
/// bare name is just `WarmupReplayCache`. The pre-fix classifier keyed its
/// invisible-module map by dotted full name and looked it up by bare name, so
/// this fact's bare open replayed into FSI and failed there on every start.
let private realInternalNamespacedFact () =
  let coreAssembly =
    System.AppDomain.CurrentDomain.GetAssemblies()
    |> Array.tryFind (fun a -> a.GetName().Name = "SageFs.Core")
    |> Option.defaultWith (fun () -> failwith "expected SageFs.Core to be loaded in the test session")
  coreAssembly.GetTypes()
  |> reflectedModuleFacts
  |> List.tryFind (fun f -> f.BareName = "WarmupReplayCache")
  |> Option.defaultWith (fun () ->
    failwith "expected reflection to find SageFs.WarmupReplayCache (internal module in a namespace)")

/// The stand-in `MushroomKingdom` fact — reflected out of `PublicNestedSample` above.
let private sampleMushroomKingdomFact () =
  thisAssemblyTypes ()
  |> reflectedModuleFacts
  |> List.tryFind (fun f -> f.BareName = "MushroomKingdom")
  |> Option.defaultWith (fun () ->
    failwith "expected reflection to find PublicNestedSample.MushroomKingdom")

[<Tests>]
let extractOpensStillCapturesBothShapesTests =
  // WHY no tracking token in this list name (outcome-gate-sweep.md §2.3): the
  // token "roast-8" used to live only here, in the LIST name — invisible to
  // `--filter-test-case`, which matches leaf case names only. Every leaf below
  // is named "WHY — ...", so a case-filter selecting for "roast-8" silently
  // matched zero of the eight, exited 0, and reported "Failed: 0, Errored: 0".
  // Dropping the token from the list name (rather than duplicating it onto
  // every case) is the simpler of the two fixes the sweep offers.
  testList "extractOpensFromLines (shapes are scraped verbatim — dropping happens later, not here)" [
    test "WHY — a bare open of a nested PUBLIC module is captured verbatim, same as any other open" {
      [| "module SageFs.Samples.Koans.AboutModules"; ""; "module MushroomKingdom ="; "  let x = 1"; ""; "open MushroomKingdom" |]
      |> extractOpensFromLines
      |> Array.toList
      |> Expect.equal "captures the bare nested open verbatim" [ "MushroomKingdom" ]
    }

    test "WHY — a bare open of a nested PRIVATE module is captured verbatim, same as any other open" {
      [| "module SageFs.Tests.ArchitectureTests"; ""; "module private WaitForGraph ="; "  let x = 1"; ""; "open WaitForGraph" |]
      |> extractOpensFromLines
      |> Array.toList
      |> Expect.equal "captures the bare nested open verbatim" [ "WaitForGraph" ]
    }

    // WHY — `open type X` (F# 6+, e.g. `open type System.Math`) is a DIFFERENT
    // directive: it opens a type's static members, and its name sits one token
    // further along. Splitting on whitespace and taking token 1 yielded the
    // literal name "type", which warmup then replayed as the malformed
    // `open type` — producing exactly the FS0039 noise class this file exists
    // to eliminate, for any project that uses the directive. The name must be
    // carried WITH its `type` qualifier so replay re-emits the directive the
    // user actually wrote, rather than `open System.Math` (different meaning)
    // or nothing at all (silently losing the open).
    test "WHY — open type carries its qualifier so replay re-emits the same directive" {
      [| "open type System.Math" |]
      |> extractOpensFromLines
      |> Array.toList
      |> Expect.equal "keeps the type qualifier with the name" [ "type System.Math" ]
    }

    test "WHY — extra whitespace around open type does not change what is captured" {
      [| "  open  type  Foo.Bar" |]
      |> extractOpensFromLines
      |> Array.toList
      |> Expect.equal "normalises to a single directive form" [ "type Foo.Bar" ]
    }

    test "WHY — a plain open is unaffected by the open-type handling" {
      [| "open System.Text"; "open type System.Math"; "open Foo" |]
      |> extractOpensFromLines
      |> Array.toList
      |> Expect.equal "plain opens keep their bare names" [ "System.Text"; "type System.Math"; "Foo" ]
    }

    // A bare `open type` with nothing after it is not a name at all; capturing
    // "type" from it would reintroduce the bug in its purest form.
    test "WHY — a malformed bare 'open type' captures nothing" {
      [| "open type" |]
      |> extractOpensFromLines
      |> Array.toList
      |> Expect.equal "nothing to open" []
    }
  ]

[<Tests>]
let reflectedModuleFactsTests =
  testList "AppState.reflectedModuleFacts (roast-8)" [
    test "WHY — a PUBLIC nested module IS reported nested, and IS visible (its whole chain is public)" {
      let fact = sampleMushroomKingdomFact ()
      fact.IsNested |> Expect.isTrue "MushroomKingdom must be reported nested"
      fact.IsVisibleOutsideAssembly
      |> Expect.isTrue "public + all-public-ancestors means genuinely reachable fully-qualified"
    }

    test "WHY — the REAL ArchitectureTests.WaitForGraph is reported nested AND not visible (it's declared private)" {
      let fact = realWaitForGraphFact ()
      fact.IsNested |> Expect.isTrue "WaitForGraph must be reported nested"
      fact.IsVisibleOutsideAssembly
      |> Expect.isFalse "a private nested module is not visible outside its assembly even fully qualified"
    }
  ]

[<Tests>]
let resolveWarmupOpensRegressionTests =
  testList "AppState.resolveWarmupOpens (roast-8: warmup must not replay opens that cannot resolve)" [

    test "WHY — RED/GREEN pin: 'open MushroomKingdom' (bare, nested, public) is dropped — this is the exact live bug, samples/from-koans/.../AboutModules.fs:21" {
      let result = resolveWarmupOpens [ "MushroomKingdom" ] [ sampleMushroomKingdomFact () ]
      result.Replayable |> Expect.isEmpty "must not be replayed into FSI"
      match result.Dropped with
      | [ (name, NestedModuleBareReference _) ] -> name |> Expect.equal "dropped name" "MushroomKingdom"
      | other -> failtestf "expected exactly one NestedModuleBareReference drop, got %A" other
    }

    test "WHY — RED/GREEN pin: 'open WaitForGraph' (bare, nested, private) is dropped — this is the exact live bug, ArchitectureTests.fs:764" {
      let result = resolveWarmupOpens [ "WaitForGraph" ] [ realWaitForGraphFact () ]
      result.Replayable |> Expect.isEmpty "must not be replayed into FSI"
      match result.Dropped with
      | [ (name, _) ] -> name |> Expect.equal "dropped name" "WaitForGraph"
      | other -> failtestf "expected exactly one drop, got %A" other
    }

    test "WHY — both real modules together drop exactly the two reported names and nothing else" {
      let facts = [ sampleMushroomKingdomFact (); realWaitForGraphFact () ]
      let result = resolveWarmupOpens [ "MushroomKingdom"; "WaitForGraph"; "System.Collections.Generic" ] facts
      result.Replayable |> Expect.equal "the unrelated namespace is kept" [ "System.Collections.Generic" ]
      result.Dropped |> List.map fst |> List.sort
      |> Expect.equal "both reported names dropped" [ "MushroomKingdom"; "WaitForGraph" ]
    }

    test "WHY — a name reflection has no evidence against (e.g. a BCL/NuGet namespace) is kept — dropping is only ever a positive finding, never a default" {
      let result = resolveWarmupOpens [ "System.Collections.Generic"; "TotallyUnknownNamespace" ] [ realWaitForGraphFact () ]
      result.Dropped |> Expect.isEmpty "nothing to drop — no evidence either way"
      result.Replayable
      |> Expect.equal "both kept" [ "System.Collections.Generic"; "TotallyUnknownNamespace" ]
    }

    test "WHY — a public top-level module is still replayed (must not regress the case F7 was careful never to break)" {
      let publicTopLevel: ReflectedModuleFact =
        { BareName = "Cohort"; DottedFullName = "SageFs.Cohort"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      let result = resolveWarmupOpens [ "SageFs.Cohort" ] [ publicTopLevel ]
      result.Replayable |> Expect.equal "kept" [ "SageFs.Cohort" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — an internal top-level module (roast-7 F7) is still dropped — the original rule, folded into this one decision" {
      let internalTopLevel: ReflectedModuleFact =
        { BareName = "WarmupReplayCache"; DottedFullName = "SageFs.WarmupReplayCache"; IsNested = false; IsVisibleOutsideAssembly = false; IsRequireQualifiedAccess = false }
      let result = resolveWarmupOpens [ "SageFs.WarmupReplayCache" ] [ internalTopLevel ]
      result.Replayable |> Expect.isEmpty "must not be replayed"
      match result.Dropped with
      | [ (name, InternalTopLevelModule "SageFs.WarmupReplayCache") ] -> name |> Expect.equal "dropped name" "SageFs.WarmupReplayCache"
      | other -> failtestf "expected InternalTopLevelModule drop, got %A" other
    }

    test "WHY — a FULLY QUALIFIED reference to a PUBLIC nested module IS kept — it genuinely resolves from FSI, unlike the bare form" {
      let publicNested: ReflectedModuleFact =
        { BareName = "MushroomKingdom"
          DottedFullName = "SageFs.Samples.Koans.AboutModules.MushroomKingdom"
          IsNested = true
          IsVisibleOutsideAssembly = true
          IsRequireQualifiedAccess = false }
      let result = resolveWarmupOpens [ "SageFs.Samples.Koans.AboutModules.MushroomKingdom" ] [ publicNested ]
      result.Replayable
      |> Expect.equal "kept — fully-qualified public nested opens resolve fine" [ "SageFs.Samples.Koans.AboutModules.MushroomKingdom" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — a fully qualified reference to a nested module that is NOT visible is still dropped, even qualified" {
      let notVisibleNested: ReflectedModuleFact =
        { BareName = "WaitForGraph"
          DottedFullName = "SageFs.Tests.ArchitectureTests.WaitForGraph"
          IsNested = true
          IsVisibleOutsideAssembly = false
          IsRequireQualifiedAccess = false }
      let result = resolveWarmupOpens [ "SageFs.Tests.ArchitectureTests.WaitForGraph" ] [ notVisibleNested ]
      result.Replayable |> Expect.isEmpty "must not be replayed — genuinely inaccessible even fully qualified"
      match result.Dropped with
      | [ (name, NestedModuleNotVisible _) ] -> name |> Expect.equal "dropped name" "SageFs.Tests.ArchitectureTests.WaitForGraph"
      | other -> failtestf "expected NestedModuleNotVisible drop, got %A" other
    }
  ]

[<Tests>]
let resolveWarmupOpensScopeTests =
  testList "AppState.resolveWarmupOpens (scoped bare names: the Nehemiah Wire incident and its neighbours)" [

    test "WHY — RED/GREEN pin: a bare open of an internal module declared inside a namespace is dropped — the Nehemiah 'open Wire' incident (namespace Nehemiah.Protocol, module internal Wire, opened bare inside sibling modules)" {
      let fact = realInternalNamespacedFact ()
      fact.IsNested
      |> Expect.isFalse "a module declared in a namespace is top-level in CLR terms, not nested — the shape the dotted-keyed lookup missed"
      fact.IsVisibleOutsideAssembly
      |> Expect.isFalse "internal module is invisible outside its assembly (reflection over the real SageFs.Core)"
      fact.DottedFullName
      |> Expect.equal "dotted form carries the namespace" "SageFs.WarmupReplayCache"
      let result = resolveWarmupOpens [ fact.BareName ] [ fact ]
      result.Replayable |> Expect.isEmpty "bare open of an internal namespaced module must not replay into FSI"
      match result.Dropped with
      | [ (name, InternalTopLevelModule "SageFs.WarmupReplayCache") ] ->
        name |> Expect.equal "dropped name" "WarmupReplayCache"
      | other -> failtestf "expected InternalTopLevelModule drop naming the dotted module, got %A" other
    }

    test "WHY — the hand-built Wire fact (Nehemiah's exact names) drops the same way" {
      let wire: ReflectedModuleFact =
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; IsVisibleOutsideAssembly = false; IsRequireQualifiedAccess = false }
      let result = resolveWarmupOpens [ "Wire" ] [ wire ]
      result.Replayable |> Expect.isEmpty "must not replay"
      match result.Dropped with
      | [ "Wire", InternalTopLevelModule "Nehemiah.Protocol.Wire" ] -> ()
      | other -> failtestf "expected Wire dropped as internal namespaced module, got %A" other
    }

    test "WHY — an accessible global module sharing a bare name with an internal namespaced one is NOT suppressed" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; IsVisibleOutsideAssembly = false; IsRequireQualifiedAccess = false }
        { BareName = "Wire"; DottedFullName = "Wire"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      ]
      let result = resolveWarmupOpens [ "Wire" ] facts
      result.Replayable |> Expect.equal "the global public Wire resolves from FSI's top-level scope" [ "Wire" ]
      result.Dropped |> Expect.isEmpty "nothing dropped — the accessible candidate wins"
      // Order of facts (reflection order) must not change the outcome.
      let reversed = resolveWarmupOpens [ "Wire" ] (List.rev facts)
      reversed.Replayable |> Expect.equal "fact order does not decide" [ "Wire" ]
    }

    test "WHY — an accessible namespaced module sharing a bare name with an inaccessible nested one is NOT suppressed" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Helper"; DottedFullName = "Outer.Inner.Helper"; IsNested = true; IsVisibleOutsideAssembly = false; IsRequireQualifiedAccess = false }
        { BareName = "Helper"; DottedFullName = "SomeNs.Helper"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      ]
      let result = resolveWarmupOpens [ "Helper" ] facts
      result.Replayable
      |> Expect.equal "the unique accessible namespaced candidate replays (warmup retry rounds resolve it once its namespace is open)" [ "Helper" ]
    }

    test "WHY — a bare open of a unique PUBLIC namespaced module is kept — FSI resolves it once the enclosing namespace opens, as verified live against Nehemiah.Protocol.StreamJson" {
      let streamJson: ReflectedModuleFact =
        { BareName = "StreamJson"; DottedFullName = "Nehemiah.Protocol.StreamJson"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      let result = resolveWarmupOpens [ "StreamJson"; "Nehemiah.Protocol" ] [ streamJson ]
      result.Replayable
      |> Expect.equal "both kept" [ "StreamJson"; "Nehemiah.Protocol" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — a bare name shared by two accessible modules in different namespaces (none global) is ambiguous from FSI's scope and drops with both dotted names" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Shared"; DottedFullName = "AmbOne.Shared"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
        { BareName = "Shared"; DottedFullName = "AmbTwo.Shared"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      ]
      let result = resolveWarmupOpens [ "Shared" ] facts
      result.Replayable |> Expect.isEmpty "ambiguous bare name must not replay into a not-defined/ambiguous failure"
      match result.Dropped with
      | [ "Shared", AmbiguousBareModuleReference [ "AmbOne.Shared"; "AmbTwo.Shared" ] ] -> ()
      | other -> failtestf "expected AmbiguousBareModuleReference naming both, got %A" other
      // ... while each qualified form still resolves on its own merits.
      let qualified = resolveWarmupOpens [ "AmbOne.Shared" ] facts
      qualified.Replayable |> Expect.equal "qualified accessible form kept" [ "AmbOne.Shared" ]
    }

    test "WHY — a RequireQualifiedAccess module is dropped even when public and global — opening it is a compiler error (verified live: 'opens the module RepoPaths, which is marked RequireQualifiedAccess')" {
      let rq: ReflectedModuleFact =
        { BareName = "RepoPaths"; DottedFullName = "RepoPaths"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = true }
      let result = resolveWarmupOpens [ "RepoPaths" ] [ rq ]
      result.Replayable |> Expect.isEmpty "RQ module must not be opened"
      match result.Dropped with
      | [ "RepoPaths", RequireQualifiedAccessModule "RepoPaths" ] -> ()
      | other -> failtestf "expected RequireQualifiedAccessModule drop, got %A" other
      let qualified = resolveWarmupOpens [ "RepoPaths" ] [ rq ]
      qualified.Replayable |> Expect.isEmpty "still dropped bare; qualified use in source needs no open at all"
    }

    test "WHY — an accessible non-RQ candidate wins over an RQ module sharing its bare name" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Tools"; DottedFullName = "SomeNs.Tools"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = true }
        { BareName = "Tools"; DottedFullName = "Tools"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      ]
      let result = resolveWarmupOpens [ "Tools" ] facts
      result.Replayable |> Expect.equal "global non-RQ Tools resolves bare" [ "Tools" ]
    }

    test "WHY — 'open type X' is never classified by module facts: it targets a type, module facts say nothing about types, and a genuine failure stays visible at warmup" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Math"; DottedFullName = "Math"; IsNested = false; IsVisibleOutsideAssembly = false; IsRequireQualifiedAccess = false }
      ]
      let result = resolveWarmupOpens [ "type System.Math"; "type Math" ] facts
      result.Replayable
      |> Expect.equal "open-type directives replay verbatim" [ "type System.Math"; "type Math" ]
      result.Dropped |> Expect.isEmpty "a module fact must never suppress an open-type directive"
    }

    test "WHY — a qualified accessible name replays even when an inaccessible module shares its bare name" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; IsVisibleOutsideAssembly = false; IsRequireQualifiedAccess = false }
        { BareName = "Wire"; DottedFullName = "Other.Wire"; IsNested = false; IsVisibleOutsideAssembly = true; IsRequireQualifiedAccess = false }
      ]
      let result = resolveWarmupOpens [ "Other.Wire" ] facts
      result.Replayable |> Expect.equal "the qualifier disambiguates" [ "Other.Wire" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }
  ]

[<Tests>]
let resolveWarmupOpensPropertyTests =
  testList "AppState.resolveWarmupOpens properties" [

    testPropertyWithConfig propConfig
      "every scraped name lands in exactly one of Replayable/Dropped — never both, never neither" <|
      fun (facts: ReflectedModuleFact list) (names: string list) ->
        let result = resolveWarmupOpens names facts
        let inputNames = names |> Set.ofList
        let replayable = result.Replayable |> Set.ofList
        let dropped = result.Dropped |> List.map fst |> Set.ofList
        Set.isEmpty (Set.intersect replayable dropped)
        && Set.union replayable dropped = inputNames

    testPropertyWithConfig propConfig
      "a name is never dropped without a reflected module fact naming it — dropping is only ever a positive finding" <|
      fun (facts: ReflectedModuleFact list) (names: string list) ->
        let result = resolveWarmupOpens names facts
        result.Dropped
        |> List.forall (fun (name, _) ->
          facts |> List.exists (fun f -> f.BareName = name || f.DottedFullName = name))

    // The properties below state invariants of FSI's top-level scope (the
    // scope replay happens in), not a re-statement of the classifier: the
    // compiler resolves a bare name against the global namespace and opened
    // namespaces only, so (a) a bare name whose every candidate is invisible
    // or RequireQualifiedAccess can never resolve there, (b) a bare name with
    // an accessible global candidate always can, (c) a bare name that only
    // nested modules carry can never resolve there (their enclosing module is
    // not a namespace warmup opens), and (d) a qualified accessible name
    // resolves by its full dotted form regardless of bare-name collisions.
    // The shapes behind (a)-(d) are pinned against real compiled assemblies
    // and a real FSI session in the scope tests above and in
    // WarmupOpenReplayIntegrationTests, so these properties guard the
    // decision's invariants over generated hierarchies instead of teaching
    // the implementation to itself.
    testPropertyWithConfig propConfig
      "a bare name whose every candidate is invisible or RequireQualifiedAccess is always dropped" <|
      fun (facts: ReflectedModuleFact list) ->
        facts
        |> List.filter (fun f ->
          f.BareName <> "" && not (f.BareName.Contains '.') && not (f.BareName.StartsWith("type ", System.StringComparison.Ordinal)))
        |> List.forall (fun f ->
          let candidates = facts |> List.filter (fun c -> c.BareName = f.BareName)
          let noneAccessible =
            candidates |> List.forall (fun c -> not c.IsVisibleOutsideAssembly || c.IsRequireQualifiedAccess)
          match noneAccessible with
          | false -> true
          | true ->
            let result = resolveWarmupOpens [ f.BareName ] facts
            List.contains f.BareName (result.Dropped |> List.map fst))

    testPropertyWithConfig propConfig
      "a bare name with an accessible candidate in the global namespace is always replayed, whatever else shares the name" <|
      fun (facts: ReflectedModuleFact list) ->
        facts
        |> List.filter (fun f ->
          f.DottedFullName = f.BareName && f.BareName <> "" && not (f.BareName.Contains '.')
          && f.IsVisibleOutsideAssembly && not f.IsRequireQualifiedAccess && not f.IsNested)
        |> List.forall (fun f ->
          let result = resolveWarmupOpens [ f.BareName ] facts
          List.contains f.BareName result.Replayable)

    testPropertyWithConfig propConfig
      "a bare name carried only by nested modules is always dropped" <|
      fun (facts: ReflectedModuleFact list) ->
        facts
        |> List.filter (fun f -> f.IsNested && f.BareName <> "" && not (f.BareName.Contains '.'))
        |> List.forall (fun f ->
          let candidates = facts |> List.filter (fun c -> c.BareName = f.BareName)
          match candidates |> List.forall (fun c -> c.IsNested) with
          | false -> true
          | true ->
            let result = resolveWarmupOpens [ f.BareName ] facts
            List.contains f.BareName (result.Dropped |> List.map fst))

    testPropertyWithConfig propConfig
      "a qualified name with an accessible exact-dotted candidate is always replayed" <|
      fun (facts: ReflectedModuleFact list) ->
        facts
        |> List.filter (fun f ->
          f.DottedFullName.Contains '.' && f.IsVisibleOutsideAssembly && not f.IsRequireQualifiedAccess)
        |> List.forall (fun f ->
          let result = resolveWarmupOpens [ f.DottedFullName ] facts
          List.contains f.DottedFullName result.Replayable)

    testPropertyWithConfig propConfig
      "reversing the fact list (reflection order) never changes the decision" <|
      fun (facts: ReflectedModuleFact list) (names: string list) ->
        let forward = resolveWarmupOpens names facts
        let reversed = resolveWarmupOpens names (List.rev facts)
        forward.Replayable = reversed.Replayable && forward.Dropped = reversed.Dropped
  ]

[<Tests>]
let warmupFcsDiagnosticFormattingTests =
  testList "WarmupFcsDiagnostic (roast-8: no fake 'unknown' placeholder, no cascade-message masking)" [

    test "WHY — a diagnostic with no file omits the location entirely instead of printing a fake 'unknown' placeholder" {
      let d: WarmupFcsDiagnostic = {
        Message = "The namespace or module 'WaitForGraph' is not defined."
        Severity = WarmupSeverity.Blocking; ErrorNumber = 39; FileName = None
        StartLine = 0; EndLine = 0; StartColumn = 0; EndColumn = 0
      }
      let line = WarmupFcsDiagnostic.formatLine d
      line |> Expect.equal "no location segment at all" "FS0039 — The namespace or module 'WaitForGraph' is not defined."
      line.Contains("unknown") |> Expect.isFalse "no placeholder text at all"
    }

    test "WHY — a diagnostic WITH a file still renders its location" {
      let d: WarmupFcsDiagnostic = {
        Message = "boom"; Severity = WarmupSeverity.Blocking; ErrorNumber = 39
        FileName = Some "Foo.fs"; StartLine = 3; EndLine = 3; StartColumn = 5; EndColumn = 9
      }
      WarmupFcsDiagnostic.formatLine d
      |> Expect.equal "location rendered" "FS0039 Foo.fs:3:5 — boom"
    }

    test "WHY — the real first-error diagnostic message is preferred over FSI's generic cascade wrapper" {
      let diagnostics : WarmupFcsDiagnostic list = [
        { Message = "The namespace or module 'WaitForGraph' is not defined."
          Severity = WarmupSeverity.Blocking; ErrorNumber = 39; FileName = None
          StartLine = 0; EndLine = 0; StartColumn = 0; EndColumn = 0 }
      ]
      WarmupFcsDiagnostic.pickErrorMessage "Operation could not be completed due to earlier error(s)" diagnostics
      |> Expect.equal "the real diagnostic wins" "The namespace or module 'WaitForGraph' is not defined."
    }

    test "WHY — the cascade wrapper is the honest fallback when FSI genuinely captured no diagnostics" {
      WarmupFcsDiagnostic.pickErrorMessage "Operation could not be completed due to earlier error(s)" []
      |> Expect.equal "falls back to the exception message" "Operation could not be completed due to earlier error(s)"
    }
  ]

[<Tests>]
let warmupOpenFailureSuggestedActionTests =
  testList "WarmupOpenFailure.suggestedAction (roast-8: actionable remediation)" [

    test "WHY — a discovery-time warning (missing/partial project assembly) already IS the actionable explanation, so it gets no separate suggestion" {
      let f: WarmupOpenFailure = {
        Name = WarmupOpenFailure.DiscoveryWarningName
        Kind = OpenableKind.Namespace
        ErrorMessage = "Project assembly not found: /x.dll — run 'dotnet build' first."
        Diagnostics = []; RetryCount = 1; DurationMs = FixtureDurations.instantOpenMs
      }
      WarmupOpenFailure.suggestedAction f |> Expect.isNone "no separate suggestion needed"
    }

    test "WHY — a genuine per-name open failure gets a concrete, actionable next step naming the actual name" {
      let f: WarmupOpenFailure = {
        Name = "WaitForGraph"; Kind = OpenableKind.Namespace
        ErrorMessage = "The namespace or module 'WaitForGraph' is not defined."
        Diagnostics = []; RetryCount = 1; DurationMs = FixtureDurations.instantOpenMs
      }
      match WarmupOpenFailure.suggestedAction f with
      | Some action ->
        action |> Expect.stringContains "names the failing open" "WaitForGraph"
        action |> Expect.stringContains "mentions the mechanical fix" "dotnet build"
      | None -> failtest "expected a concrete suggestion"
    }
  ]

[<Tests>]
let emptyDiscoveryTests =
  testList "OpenReplay.emptyDiscoveryWarnings" [

    test "WHY — a bare session has no project, so nothing was expected to open and no warning is owed (it used to print a red 'no source files for this project' line and count it as a failed warmup)" {
      emptyDiscoveryWarnings true 0 0 0
      |> Expect.isEmpty "bare session: nothing to report"
    }

    test "WHY — a real project with no source files is still a finding, and it says to check the project path" {
      match emptyDiscoveryWarnings true 1 0 0 with
      | [ message ] -> message |> Expect.stringContains "points at the project path" "project path"
      | other -> failtestf "expected one warning, got %A" other
    }

    test "WHY — scanned files with nothing to open is a different finding from no files at all, and names the file count" {
      match emptyDiscoveryWarnings true 1 0 7 with
      | [ message ] -> message |> Expect.stringContains "names how many files were scanned" "7 source file(s)"
      | other -> failtestf "expected one warning, got %A" other
    }

    test "WHY — auto-open off, or something found to open, is silent" {
      emptyDiscoveryWarnings false 1 0 0 |> Expect.isEmpty "auto-open off"
      emptyDiscoveryWarnings true 1 3 7 |> Expect.isEmpty "names were found"
    }
  ]
