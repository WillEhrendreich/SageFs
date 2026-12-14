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
open FsCheck.FSharp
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
  testList "OpenReplay.reflectedModuleFacts (roast-8)" [
    test "WHY — a PUBLIC nested module IS reported nested, and IS visible (its whole chain is public)" {
      let fact = sampleMushroomKingdomFact ()
      fact.IsNested |> Expect.isTrue "MushroomKingdom must be reported nested"
      fact.Accessibility
      |> Expect.equal "public + all-public-ancestors means genuinely reachable fully-qualified" AccessibleOutsideAssembly
    }

    test "WHY — the REAL ArchitectureTests.WaitForGraph is reported nested AND not visible (it's declared private)" {
      let fact = realWaitForGraphFact ()
      fact.IsNested |> Expect.isTrue "WaitForGraph must be reported nested"
      fact.Accessibility
      |> Expect.equal "a private nested module is not visible outside its assembly even fully qualified" NotVisibleOutsideAssembly
    }
  ]

[<Tests>]
let resolveWarmupOpensRegressionTests =
  testList "OpenReplay.resolveWarmupOpens (roast-8: warmup must not replay opens that cannot resolve)" [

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
        { BareName = "Cohort"; DottedFullName = "SageFs.Cohort"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      let result = resolveWarmupOpens [ "SageFs.Cohort" ] [ publicTopLevel ]
      result.Replayable |> Expect.equal "kept" [ "SageFs.Cohort" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — an internal top-level module (roast-7 F7) is still dropped — the original rule, folded into this one decision" {
      let internalTopLevel: ReflectedModuleFact =
        { BareName = "WarmupReplayCache"; DottedFullName = "SageFs.WarmupReplayCache"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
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
          Accessibility = AccessibleOutsideAssembly }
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
          Accessibility = NotVisibleOutsideAssembly }
      let result = resolveWarmupOpens [ "SageFs.Tests.ArchitectureTests.WaitForGraph" ] [ notVisibleNested ]
      result.Replayable |> Expect.isEmpty "must not be replayed — genuinely inaccessible even fully qualified"
      match result.Dropped with
      | [ (name, NestedModuleNotVisible _) ] -> name |> Expect.equal "dropped name" "SageFs.Tests.ArchitectureTests.WaitForGraph"
      | other -> failtestf "expected NestedModuleNotVisible drop, got %A" other
    }
  ]

[<Tests>]
let resolveWarmupOpensScopeTests =
  testList "OpenReplay.resolveWarmupOpens (scoped bare names: the Nehemiah Wire incident and its neighbours)" [

    test "WHY — RED/GREEN pin: a bare open of an internal module declared inside a namespace is dropped — the Nehemiah 'open Wire' incident (namespace Nehemiah.Protocol, module internal Wire, opened bare inside sibling modules)" {
      let fact = realInternalNamespacedFact ()
      fact.IsNested
      |> Expect.isFalse "a module declared in a namespace is top-level in CLR terms, not nested — the shape the dotted-keyed lookup missed"
      fact.Accessibility
      |> Expect.equal "internal module is invisible outside its assembly (reflection over the real SageFs.Core)" NotVisibleOutsideAssembly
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
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
      let result = resolveWarmupOpens [ "Wire" ] [ wire ]
      result.Replayable |> Expect.isEmpty "must not replay"
      match result.Dropped with
      | [ "Wire", InternalTopLevelModule "Nehemiah.Protocol.Wire" ] -> ()
      | other -> failtestf "expected Wire dropped as internal namespaced module, got %A" other
    }

    test "WHY — an accessible global module sharing a bare name with an internal namespaced one is NOT suppressed" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
        { BareName = "Wire"; DottedFullName = "Wire"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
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
        { BareName = "Helper"; DottedFullName = "Outer.Inner.Helper"; IsNested = true; Accessibility = NotVisibleOutsideAssembly }
        { BareName = "Helper"; DottedFullName = "SomeNs.Helper"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      // The enclosing namespace must be among the opens warmup replays: FSI
      // resolves the bare name only once SomeNs itself has opened (measured
      // against the real compiler — see the depth-2 cases below).
      let result = resolveWarmupOpens [ "Helper"; "SomeNs" ] facts
      result.Replayable
      |> Expect.equal "the unique in-scope accessible namespaced candidate replays" [ "Helper"; "SomeNs" ]
    }

    test "WHY — a bare open of a unique PUBLIC namespaced module is kept — FSI resolves it once the enclosing namespace opens, as verified live against Nehemiah.Protocol.StreamJson" {
      let streamJson: ReflectedModuleFact =
        { BareName = "StreamJson"; DottedFullName = "Nehemiah.Protocol.StreamJson"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      let result = resolveWarmupOpens [ "StreamJson"; "Nehemiah.Protocol" ] [ streamJson ]
      result.Replayable
      |> Expect.equal "both kept" [ "StreamJson"; "Nehemiah.Protocol" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — a bare name shared by two accessible modules in different namespaces (none global) is ambiguous from FSI's scope and drops with both dotted names" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Shared"; DottedFullName = "AmbOne.Shared"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
        { BareName = "Shared"; DottedFullName = "AmbTwo.Shared"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      // Both enclosing namespaces are in the open set, so both modules are
      // in scope for the bare name — the compiler would tolerate opening it
      // and bind one of them, possibly not the source file's sibling.
      let result = resolveWarmupOpens [ "Shared"; "AmbOne"; "AmbTwo" ] facts
      result.Replayable
      |> Expect.equal "only the namespaces replay" [ "AmbOne"; "AmbTwo" ]
      match result.Dropped with
      | [ "Shared", AmbiguousBareModuleReference [ "AmbOne.Shared"; "AmbTwo.Shared" ] ] -> ()
      | other -> failtestf "expected AmbiguousBareModuleReference naming both, got %A" other
      // ... while each qualified form still resolves on its own merits.
      let qualified = resolveWarmupOpens [ "AmbOne.Shared" ] facts
      qualified.Replayable |> Expect.equal "qualified accessible form kept" [ "AmbOne.Shared" ]
    }

    test "WHY — a RequireQualifiedAccess module is dropped even when public and global — opening it is a compiler error (verified live: 'opens the module RepoPaths, which is marked RequireQualifiedAccess')" {
      let rq: ReflectedModuleFact =
        { BareName = "RepoPaths"; DottedFullName = "RepoPaths"; IsNested = false; Accessibility = RequireQualifiedAccessOutsideAssembly }
      let result = resolveWarmupOpens [ "RepoPaths" ] [ rq ]
      result.Replayable |> Expect.isEmpty "RQ module must not be opened"
      match result.Dropped with
      | [ "RepoPaths", RequireQualifiedAccessModule "RepoPaths" ] -> ()
      | other -> failtestf "expected RequireQualifiedAccessModule drop, got %A" other
      // Qualified form of a NAMESPACED RQ module drops the same way (a global
      // RQ module's qualified form is its bare name, covered above).
      let rqNamespaced: ReflectedModuleFact =
        { BareName = "Tools"; DottedFullName = "SomeNs.Tools"; IsNested = false; Accessibility = RequireQualifiedAccessOutsideAssembly }
      let qualified = resolveWarmupOpens [ "SomeNs.Tools" ] [ rqNamespaced ]
      qualified.Replayable |> Expect.isEmpty "qualified RQ open is still an error anywhere"
      match qualified.Dropped with
      | [ "SomeNs.Tools", RequireQualifiedAccessModule "SomeNs.Tools" ] -> ()
      | other -> failtestf "expected RequireQualifiedAccessModule drop for the qualified form, got %A" other
    }

    test "WHY — an accessible non-RQ candidate wins over an RQ module sharing its bare name" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Tools"; DottedFullName = "SomeNs.Tools"; IsNested = false; Accessibility = RequireQualifiedAccessOutsideAssembly }
        { BareName = "Tools"; DottedFullName = "Tools"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      let result = resolveWarmupOpens [ "Tools" ] facts
      result.Replayable |> Expect.equal "global non-RQ Tools resolves bare" [ "Tools" ]
    }

    test "WHY — 'open type X' is never classified by module facts: it targets a type, module facts say nothing about types, and a genuine failure stays visible at warmup" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Math"; DottedFullName = "Math"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
      ]
      let result = resolveWarmupOpens [ "type System.Math"; "type Math" ] facts
      result.Replayable
      |> Expect.equal "open-type directives replay verbatim" [ "type System.Math"; "type Math" ]
      result.Dropped |> Expect.isEmpty "a module fact must never suppress an open-type directive"
    }

    test "WHY — a qualified accessible name replays even when an inaccessible module shares its bare name" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
        { BareName = "Wire"; DottedFullName = "Other.Wire"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      let result = resolveWarmupOpens [ "Other.Wire" ] facts
      result.Replayable |> Expect.equal "the qualifier disambiguates" [ "Other.Wire" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — a bare open whose enclosing namespace warmup never opens is dropped naming that namespace — measured: 'open DeepNs' (root only) then 'open OnlyDeep' fails FS0039, 'open DeepNs.Sub' then 'open OnlyDeep' succeeds" {
      let streamJson: ReflectedModuleFact =
        { BareName = "StreamJson"; DottedFullName = "Nehemiah.Protocol.StreamJson"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      // Root-segment open alone does not put the depth-2 module in scope.
      let rootOnly = resolveWarmupOpens [ "StreamJson"; "Nehemiah" ] [ streamJson ]
      rootOnly.Replayable
      |> Expect.equal "the root namespace still replays" [ "Nehemiah" ]
      match rootOnly.Dropped with
      | [ "StreamJson", EnclosingNamespaceNotOpened "Nehemiah.Protocol.StreamJson" ] -> ()
      | other -> failtestf "expected EnclosingNamespaceNotOpened drop, got %A" other
      // The qualifying condition, positively: with the full enclosing
      // namespace in the open set the same bare name replays.
      let inScope = resolveWarmupOpens [ "StreamJson"; "Nehemiah.Protocol" ] [ streamJson ]
      inScope.Replayable
      |> Expect.equal "both kept once the enclosing namespace is opened" [ "StreamJson"; "Nehemiah.Protocol" ]
    }

    test "WHY — global public + namespaced public sharing a bare name: with only the global in scope it binds the global (measured), with the enclosing namespace also opened it is ambiguous in intent and drops" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Clash"; DottedFullName = "Clash"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
        { BareName = "Clash"; DottedFullName = "DeepNs.Sub.Clash"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      let globalOnly = resolveWarmupOpens [ "Clash" ] facts
      globalOnly.Replayable
      |> Expect.equal "only the global candidate is in scope, so the bare name binds it" [ "Clash" ]
      globalOnly.Dropped |> Expect.isEmpty "nothing dropped"
      let bothInScope = resolveWarmupOpens [ "Clash"; "DeepNs.Sub" ] facts
      bothInScope.Replayable
      |> Expect.equal "only the namespace replays; the bare name drops" [ "DeepNs.Sub" ]
      match bothInScope.Dropped with
      | [ "Clash", AmbiguousBareModuleReference [ "Clash"; "DeepNs.Sub.Clash" ] ] -> ()
      | other -> failtestf "expected AmbiguousBareModuleReference naming both in-scope modules, got %A" other
    }

    test "WHY — a RELATIVE qualified open of an internal module ('open Protocol.Wire' inside namespace Nehemiah) drops by suffix match instead of replaying verbatim into FSI" {
      let wire: ReflectedModuleFact =
        { BareName = "Wire"; DottedFullName = "Nehemiah.Protocol.Wire"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
      let result = resolveWarmupOpens [ "Protocol.Wire" ] [ wire ]
      result.Replayable |> Expect.isEmpty "relative internal open must not replay"
      match result.Dropped with
      | [ "Protocol.Wire", InternalTopLevelModule "Nehemiah.Protocol.Wire" ] -> ()
      | other -> failtestf "expected suffix-matched InternalTopLevelModule drop, got %A" other
    }

    test "WHY — a RELATIVE qualified open of an accessible module replays as written (measured: 'open DeepNs' then 'open Sub.Clash' binds DeepNs.Sub.Clash)" {
      let clash: ReflectedModuleFact =
        { BareName = "Clash"; DottedFullName = "DeepNs.Sub.Clash"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      let result = resolveWarmupOpens [ "Sub.Clash" ] [ clash ]
      result.Replayable |> Expect.equal "relative accessible form kept verbatim" [ "Sub.Clash" ]
      result.Dropped |> Expect.isEmpty "nothing dropped"
    }

    test "WHY — exact dotted matches take precedence over suffix matches: an exact internal module drops even when an accessible namesake exists under a longer prefix" {
      let facts: ReflectedModuleFact list = [
        { BareName = "AmbShared"; DottedFullName = "AmbOne.AmbShared"; IsNested = false; Accessibility = NotVisibleOutsideAssembly }
        { BareName = "AmbShared"; DottedFullName = "Other.AmbOne.AmbShared"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      let result = resolveWarmupOpens [ "AmbOne.AmbShared" ] facts
      result.Replayable |> Expect.isEmpty "the exact (internal) module is the target; the accessible suffix namesake must not rescue it"
      match result.Dropped with
      | [ "AmbOne.AmbShared", InternalTopLevelModule "AmbOne.AmbShared" ] -> ()
      | other -> failtestf "expected exact-match InternalTopLevelModule drop, got %A" other
    }

    test "WHY — several accessible suffix candidates for one relative name drop as ambiguous (measured: FSI merges both modules' members and binds shared names silently)" {
      let facts: ReflectedModuleFact list = [
        { BareName = "Clash"; DottedFullName = "RootA.Sub.Clash"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
        { BareName = "Clash"; DottedFullName = "RootB.Sub.Clash"; IsNested = false; Accessibility = AccessibleOutsideAssembly }
      ]
      let result = resolveWarmupOpens [ "Sub.Clash" ] facts
      result.Replayable |> Expect.isEmpty "multi-candidate relative name must not replay"
      match result.Dropped with
      | [ "Sub.Clash", AmbiguousBareModuleReference [ "RootA.Sub.Clash"; "RootB.Sub.Clash" ] ] -> ()
      | other -> failtestf "expected AmbiguousBareModuleReference naming both suffix candidates, got %A" other
    }

    test "WHY — RQ reflection is real: reflecting SageFs.Core reports RepoPaths (a genuine [<RequireQualifiedAccess>] module) as RequireQualifiedAccessOutsideAssembly, and its bare open drops" {
      let coreAssembly =
        System.AppDomain.CurrentDomain.GetAssemblies()
        |> Array.tryFind (fun a -> a.GetName().Name = "SageFs.Core")
        |> Option.defaultWith (fun () -> failwith "expected SageFs.Core loaded")
      let facts = coreAssembly.GetTypes() |> reflectedModuleFacts
      let repoPaths =
        facts
        |> List.tryFind (fun f -> f.BareName = "RepoPaths")
        |> Option.defaultWith (fun () -> failwith "expected reflection to find the real RQ module RepoPaths in SageFs.Core")
      repoPaths.Accessibility
      |> Expect.equal "reflection reads the real RequireQualifiedAccess attribute" RequireQualifiedAccessOutsideAssembly
      let result = resolveWarmupOpens [ "RepoPaths" ] facts
      List.contains "RepoPaths" result.Replayable
      |> Expect.isFalse "the real RQ module's bare open must not replay"
    }

    test "WHY — a schema-5 warmup plan is never served again: lookup against the current fingerprint misses, forcing rediscovery under schema 6" {
      let dir =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), "sagefs-schema5-" + System.Guid.NewGuid().ToString("N"))
      System.IO.Directory.CreateDirectory(dir) |> ignore
      try
        let current =
          SageFs.WarmupReplayCache.buildFingerprint true [| "fsi" |] [] [] [] []
        let storedFingerprint = { current with SchemaVersion = 5 }
        let storedPlan =
          SageFs.WarmupReplayCache.createPlan storedFingerprint 0 [] [] [ "Wire", SageFs.WarmUp.OpenableKind.Namespace ] []
        let path = System.IO.Path.Combine(dir, "warmup-replay-cache.json")
        SageFs.WarmupReplayCache.save path storedPlan
        match SageFs.WarmupReplayCache.lookupValidPlan path current with
        | Result.Error SageFs.WarmupReplayCache.PlanMiss.FingerprintChanged -> ()
        | other -> failtestf "expected the schema-5 plan to miss as FingerprintChanged, got %A" other
      finally
        if System.IO.Directory.Exists dir then System.IO.Directory.Delete(dir, true)
    }
  ]

/// Well-formed fact generator for the property tests: bare names carry no
/// dots, a global fact's dotted name is its bare name, a namespaced fact's
/// dotted name ends with its bare name behind 1–2 namespace segments, and a
/// nested fact's dotted name has a parent path. Segments come from a small
/// pool so collisions (the interesting cases) are frequent. This is the
/// shape reflection can actually produce, unlike FsCheck's default record
/// arbitrary, which invents dotted bare names and nested globals.
let genFactSegment = Gen.elements [ "Alpha"; "Beta"; "Shared"; "Wire"; "Tools" ]

let genWellFormedFact : Gen<ReflectedModuleFact> =
  gen {
    let! bare = genFactSegment
    let! accessibility =
      Gen.elements [ AccessibleOutsideAssembly; RequireQualifiedAccessOutsideAssembly; NotVisibleOutsideAssembly ]
    let! prefixDepth = Gen.choose (1, 2)
    let! prefix = Gen.listOfLength prefixDepth genFactSegment
    let! shape = Gen.choose (0, 2)
    let dotted = String.concat "." (prefix @ [ bare ])
    return
      match shape with
      | 0 -> { BareName = bare; DottedFullName = bare; IsNested = false; Accessibility = accessibility }
      | 1 -> { BareName = bare; DottedFullName = dotted; IsNested = false; Accessibility = accessibility }
      | _ -> { BareName = bare; DottedFullName = dotted; IsNested = true; Accessibility = accessibility }
  }

let genScrapedName : Gen<string> =
  gen {
    let! depth = Gen.choose (1, 3)
    let! segments = Gen.listOfLength depth genFactSegment
    return String.concat "." segments
  }

let genFactsAndNames : Gen<ReflectedModuleFact list * string list> =
  Gen.zip (Gen.listOf genWellFormedFact) (Gen.listOf genScrapedName)

[<Tests>]
let resolveWarmupOpensPropertyTests =
  testList "OpenReplay.resolveWarmupOpens properties" [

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
          facts
          |> List.exists (fun f ->
            f.BareName = name
            || f.DottedFullName = name
            || f.DottedFullName.EndsWith("." + name, System.StringComparison.Ordinal)))

    // Safety invariants over generated well-formed hierarchies, derived from
    // compiler probes (recorded in the scope tests above), NOT from the
    // classifier's branches: a replayed bare name must have an accessible
    // in-scope candidate (global namespace, or enclosing namespace among the
    // opened names); a bare name with accessible candidates but none in
    // scope must drop; a dotted name whose every suffix candidate is
    // inaccessible must drop. The independent oracle for the underlying
    // compiler behavior is the real-daemon fixture in
    // WarmupOpenReplayIntegrationTests; these properties check the decision
    // never violates the probed rules on generated shapes.
    testPropertyWithConfig propConfig
      "INVARIANT — a bare name with candidate facts is never replayed when none of its accessible candidates is in scope (global, or enclosing namespace among the opened names); a bare name with no facts at all still replays (no evidence, no drop)" <|
      Prop.forAll (Arb.fromGen genFactsAndNames) (fun (facts, names) ->
        let openSet = Set.ofList names
        let result = resolveWarmupOpens names facts
        names
        |> List.forall (fun name ->
          let candidates = facts |> List.filter (fun f -> f.BareName = name)
          match name.Contains '.', List.contains name result.Replayable, List.isEmpty candidates with
          | true, _, _ -> true
          | _, false, _ -> true
          | false, true, true -> true
          | false, true, false ->
            candidates
            |> List.filter (fun f -> f.Accessibility = AccessibleOutsideAssembly && not f.IsNested)
            |> List.exists (fun f ->
              match f.DottedFullName.LastIndexOf '.' with
              | -1 -> true
              | i -> Set.contains (f.DottedFullName.Substring(0, i)) openSet)))

    testPropertyWithConfig propConfig
      "INVARIANT — a bare name with accessible candidates but none in scope is always dropped" <|
      Prop.forAll (Arb.fromGen genFactsAndNames) (fun (facts, names) ->
        let openSet = Set.ofList names
        let result = resolveWarmupOpens names facts
        names
        |> List.forall (fun name ->
          match name.Contains '.' with
          | true -> true
          | false ->
            let accessible =
              facts
              |> List.filter (fun f ->
                f.BareName = name && f.Accessibility = AccessibleOutsideAssembly && not f.IsNested)
            let anyInScope =
              accessible
              |> List.exists (fun f ->
                match f.DottedFullName.LastIndexOf '.' with
                | -1 -> true
                | i -> Set.contains (f.DottedFullName.Substring(0, i)) openSet)
            match List.isEmpty accessible, anyInScope with
            | true, _ -> true
            | false, true -> true
            | false, false -> List.contains name (result.Dropped |> List.map fst)))

    testPropertyWithConfig propConfig
      "INVARIANT — a dotted name whose every suffix candidate is inaccessible (invisible or RQ) is always dropped" <|
      Prop.forAll (Arb.fromGen genFactsAndNames) (fun (facts, names) ->
        let result = resolveWarmupOpens names facts
        names
        |> List.forall (fun name ->
          match name.Contains '.' with
          | false -> true
          | true ->
            let suffixCandidates =
              facts
              |> List.filter (fun f ->
                f.DottedFullName = name
                || f.DottedFullName.EndsWith("." + name, System.StringComparison.Ordinal))
            match
              List.isEmpty suffixCandidates,
              suffixCandidates |> List.exists (fun f -> f.Accessibility = AccessibleOutsideAssembly)
            with
            | true, _ -> true
            | _, true -> true
            | false, false -> List.contains name (result.Dropped |> List.map fst)))

    testPropertyWithConfig propConfig
      "INVARIANT — a bare name carried only by nested modules is always dropped" <|
      Prop.forAll (Arb.fromGen genFactsAndNames) (fun (facts, names) ->
        let result = resolveWarmupOpens names facts
        names
        |> List.forall (fun name ->
          match name.Contains '.' with
          | true -> true
          | false ->
            let candidates = facts |> List.filter (fun c -> c.BareName = name)
            match
              not (List.isEmpty candidates),
              candidates |> List.forall (fun c -> c.IsNested)
            with
            | true, true -> List.contains name (result.Dropped |> List.map fst)
            | _ -> true))

    testPropertyWithConfig propConfig
      "INVARIANT — a bare name with more than one in-scope accessible candidate is always dropped ambiguous (the compiler would bind one silently)" <|
      (Prop.forAll (Arb.fromGen genFactsAndNames) (fun (facts, names) ->
        let openSet = Set.ofList names
        let result = resolveWarmupOpens names facts
        names
        |> List.forall (fun name ->
          match name.Contains '.' with
          | true -> true
          | false ->
            let inScopeCount =
              facts
              |> List.filter (fun f ->
                f.BareName = name && f.Accessibility = AccessibleOutsideAssembly && not f.IsNested)
              |> List.filter (fun f ->
                match f.DottedFullName.LastIndexOf '.' with
                | -1 -> true
                | i -> Set.contains (f.DottedFullName.Substring(0, i)) openSet)
              |> List.map (fun f -> f.DottedFullName)
              |> List.distinct
              |> List.length
            match inScopeCount > 1 with
            | false -> true
            | true ->
              result.Dropped
              |> List.exists (fun (droppedName, reason) ->
                droppedName = name
                && (match reason with AmbiguousBareModuleReference _ -> true | _ -> false)))))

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
