/// Pure decision core for warmup's source-scanned `open` replay (roast-7 F7,
/// roast-8). Kept as its own standalone file — compiled BEFORE AppState.fs —
/// so the reflection/decision logic stays unit-testable over plain data and
/// AppState.fs (already one of the repo's larger files) doesn't grow to hold
/// it; mirrors why `EvalActorDecision.fs` is its own file rather than nested
/// in AppState.fs. AppState.fs's `discoverWarmupReplayPlan` is the only
/// caller: it does the actual reflection (an IO/reflection edge) and passes
/// the results in here for a pure decision.
module SageFs.OpenReplay

open System

/// Extract all `open` namespace/module names from a source file's lines.
/// Returns distinct names preserving first-occurrence order.
/// Ignores commented-out lines and any non-`open` lines.
let extractOpensFromLines (lines: string[]) : string[] =
  lines
  |> Array.choose (fun line ->
    let trimmed = line.Trim()
    match trimmed.StartsWith("open ", System.StringComparison.Ordinal) && not (trimmed.StartsWith("//", System.StringComparison.Ordinal)) with
    | false -> None
    | true ->
      let parts = trimmed.Split([|' '; '\t'|], StringSplitOptions.RemoveEmptyEntries)
      // `open type X` (F# 6+, e.g. `open type System.Math`) opens a TYPE's
      // static members, and its name sits one token further along. Taking
      // parts.[1] blindly captured the literal name "type", which warmup then
      // replayed as the malformed `open type` — the same FS0039 noise class
      // this module exists to eliminate. Carry the qualifier WITH the name so
      // replay re-emits the directive the user wrote: `open System.Math` means
      // something different, and dropping it would silently lose the open.
      match parts with
      | [| _; "type" |] -> None
      | [| _; "type"; name |] -> Some ("type " + name.TrimEnd(';'))
      | _ when parts.Length >= 2 -> Some (parts.[1].TrimEnd(';'))
      | _ -> None)
  |> Array.distinct

/// The full names of the INTERNAL top-level F# modules among `types` (e.g.
/// `SageFs.WarmupReplayCache`). Warmup must not replay a source file's own
/// `open` of such a module: it is legal inside the assembly but fails from the
/// FSI session, which cannot see internal members of a separately-loaded
/// assembly ("namespace not defined") — non-fatal warmup noise (roast-7 F7).
/// A top-level module is a non-nested type carrying the F# Module construct
/// flag; `internal` shows up in reflection as `not IsPublic` on a non-nested
/// type. Pure over the reflected types so it is unit-testable against a real
/// assembly.
let internalTopLevelModuleFullNames (types: System.Type[]) : Set<string> =
  types
  |> Array.filter (fun t ->
    (not t.IsPublic) && (not t.IsNested) && not (isNull t.FullName)
    && (t.GetCustomAttributes(typeof<Microsoft.FSharp.Core.CompilationMappingAttribute>, false)
        |> Array.exists (fun attr ->
          let cma = attr :?> Microsoft.FSharp.Core.CompilationMappingAttribute
          cma.SourceConstructFlags = Microsoft.FSharp.Core.SourceConstructFlags.Module)))
  |> Array.map (fun t -> t.FullName)
  |> Set.ofArray

/// Why a source-scanned `open` cannot be replayed into the FSI session.
/// Never shown to the user as an error — the open was legal exactly where
/// the source wrote it; these are the reasons warmup drops it before ever
/// attempting the replay, kept as evidence (never a bare bool/Option) for a
/// debug-level trace line. Extends roast-7 F7's internal-top-level-module
/// case (`InternalTopLevelModule`) to the shapes it missed: a module nested
/// inside another module/type, whether opened by its bare unqualified name
/// (never resolvable from FSI's top-level scope, public or not — e.g.
/// samples/from-koans/.../AboutModules.fs's `open MushroomKingdom`) or one
/// that is itself, or has an ancestor, not public (inaccessible even fully
/// qualified — e.g. ArchitectureTests.fs's `module private WaitForGraph`).
type DroppedOpenReason =
  | InternalTopLevelModule of dottedFullName: string
  | NestedModuleBareReference of dottedFullName: string
  | NestedModuleNotVisible of dottedFullName: string
  | RequireQualifiedAccessModule of dottedFullName: string
  | AmbiguousBareModuleReference of dottedFullNames: string list
  | EnclosingNamespaceNotOpened of dottedFullName: string

module DroppedOpenReason =
  let describe = function
    | InternalTopLevelModule dottedFullName ->
      sprintf "module '%s' is not public — legal in its own assembly, invisible from the separately loaded FSI session" dottedFullName
    | NestedModuleBareReference dottedFullName ->
      sprintf "nested module '%s' referenced by its bare name — only resolvable inside the file that declares its enclosing scope" dottedFullName
    | NestedModuleNotVisible dottedFullName ->
      sprintf "nested module '%s' is not public (or an enclosing module isn't) — inaccessible from outside its assembly even fully qualified" dottedFullName
    | RequireQualifiedAccessModule dottedFullName ->
      sprintf "module '%s' is marked RequireQualifiedAccess — opening it is an error anywhere, including the FSI session" dottedFullName
    | AmbiguousBareModuleReference dottedFullNames ->
      sprintf "name is shared by several public modules (%s) — the source file's enclosing scope picked one, and FSI's top-level scope cannot tell which" (String.concat ", " dottedFullNames)
    | EnclosingNamespaceNotOpened dottedFullName ->
      let enclosing =
        match dottedFullName.LastIndexOf '.' with
        | -1 -> dottedFullName
        | i -> dottedFullName.Substring(0, i)
      sprintf "module '%s' is public, but its namespace '%s' is not among the opens warmup replays, so its bare name cannot resolve at FSI top level — open '%s' explicitly" dottedFullName enclosing enclosing

/// How a reflected module stands to code outside its own assembly. One DU
/// with three cases, because the two facts it combines fail differently:
/// invisibility (`System.Type.IsVisible` false — the module or an enclosing
/// module/type is not public) makes the module unreachable even qualified,
/// while visibility combined with `[<RequireQualifiedAccess>]` leaves the
/// module reachable qualified but makes `open` itself a compiler error
/// ("opens the module ... marked as 'RequireQualifiedAccess'"). Only the
/// first case can be replayed as an `open`. Discovery already excludes RQ
/// modules from the opens it generates itself; keeping RQ as a named case
/// makes a scraped RQ open (which no valid source file contains) drop with
/// its own reason instead of replaying into that error, and keeps the
/// decision total over the shapes reflection can report.
type ModuleAccessibility =
  | AccessibleOutsideAssembly
  | RequireQualifiedAccessOutsideAssembly
  | NotVisibleOutsideAssembly

/// One F# module discovered via reflection, reduced to exactly what
/// `resolveWarmupOpens` needs to decide whether a scraped `open` of it could
/// ever resolve from a separately loaded FSI session. Pure data — computed
/// once per assembly at the reflection edge (`reflectedModuleFacts`),
/// consumed here with no further reflection calls, so the decision itself
/// is unit-testable against plain records.
type ReflectedModuleFact = {
  /// The module's own simple name, in F#-source form: the CLR "Module"
  /// suffix the compiler adds on a name clash is stripped, matching the
  /// convention the top-level module scan below already applies.
  BareName: string
  /// Fully-qualified F#-source form — the CLR FullName with nested
  /// separators ('+') rewritten to '.', the form a fully-qualified `open`
  /// would use.
  DottedFullName: string
  IsNested: bool
  /// Visibility from outside the module's own assembly, with the
  /// RequireQualifiedAccess distinction folded in (see the DU). Computed as:
  /// not `System.Type.IsVisible` (which already requires the module AND
  /// every enclosing module/type to be public) is invisibility; visible
  /// plus the RequireQualifiedAccess attribute is the middle case.
  Accessibility: ModuleAccessibility
}

/// Reduces reflected types to the F# module facts `resolveWarmupOpens`
/// needs — real F# modules only (`CompilationMapping.Module`), skipping
/// compiler-generated/closure junk the same way the top-level module scan
/// below already does.
let reflectedModuleFacts (types: System.Type[]) : ReflectedModuleFact list =
  types
  |> Array.filter (fun t ->
    not (isNull t.FullName)
    && not (
      t.Name.StartsWith("<", System.StringComparison.Ordinal)
      || t.Name.StartsWith("$", System.StringComparison.Ordinal)
      || t.Name.Contains("@")
      || t.Name.Contains("+"))
    && (t.GetCustomAttributes(typeof<Microsoft.FSharp.Core.CompilationMappingAttribute>, false)
        |> Array.exists (fun attr ->
          let cma = attr :?> Microsoft.FSharp.Core.CompilationMappingAttribute
          cma.SourceConstructFlags = Microsoft.FSharp.Core.SourceConstructFlags.Module)))
  |> Array.map (fun t ->
    let hasModuleSuffix = t.Name.EndsWith("Module", System.StringComparison.Ordinal)
    let stripSuffix (s: string) =
      match hasModuleSuffix with
      | true -> s.Substring(0, s.Length - 6)
      | false -> s
    { BareName = stripSuffix t.Name
      DottedFullName = stripSuffix (t.FullName.Replace('+', '.'))
      IsNested = t.IsNested
      Accessibility =
        match t.IsVisible with
        | false -> NotVisibleOutsideAssembly
        | true ->
          match t.GetCustomAttributes(typeof<Microsoft.FSharp.Core.RequireQualifiedAccessAttribute>, false).Length > 0 with
          | true -> RequireQualifiedAccessOutsideAssembly
          | false -> AccessibleOutsideAssembly })
  |> Array.toList

/// Decides which source-scanned `open` names can safely be replayed into
/// the FSI session and which cannot resolve there (invisible, nested-bare,
/// RequireQualifiedAccess, or ambiguous bare) — folding roast-7 F7's
/// internal-module rule and the nested/private-module rule (both reported
/// live, roast-8) into ONE decision instead of two parallel filters. The
/// decision is made from FSI's top-level scope, the scope replay happens in:
/// a bare name answers to the global namespace and to namespaces warmup has
/// opened, never to the source file's enclosing namespace/module. A scraped name this function has no evidence against —
/// e.g. a BCL or NuGet-package namespace, since `reflectedModuleFacts` only
/// ever reflects the solution's OWN project assemblies — is kept: dropping
/// is always a positive finding from real reflection evidence, never a
/// default, so this can only ever make warmup MORE permissive of names it
/// can't evaluate, never silently reject something it hasn't actually
/// proven unresolvable.
let resolveWarmupOpens
  (scrapedNames: string seq)
  (moduleFacts: ReflectedModuleFact list)
  : {| Replayable: string list; Dropped: (string * DroppedOpenReason) list |} =
  // The names warmup will actually open, scraped and discovery-generated
  // alike (AppState passes both in one list). Bare-name resolution in FSI is
  // relative to this set plus the global namespace — measured against the
  // real compiler: opening only a namespace's root segment does NOT make a
  // depth-2 module's bare name resolvable (`open DeepNs` then
  // `open OnlyDeep` fails FS0039; `open DeepNs.Sub` then `open OnlyDeep`
  // succeeds), and an opened enclosing namespace beats a global namesake
  // (`open DeepNs.Sub` then `open Clash` binds the namespaced module, while
  // `open Clash` alone binds the global one). The decision below counts
  // only candidates in scope for exactly that reason.
  let scrapedList = List.ofSeq scrapedNames
  let openSet = Set.ofList scrapedList
  // Facts are GROUPED, never collapsed into one-entry-per-name maps: two
  // modules can share a bare name (an internal `Nehemiah.Protocol.Wire` and a
  // public global `Wire`), and which shape wins must be a decision over the
  // whole candidate set, not whichever entry a map build happened to keep
  // last. Grouping also makes the decision independent of reflection order.
  let byBareName =
    moduleFacts |> List.groupBy (fun m -> m.BareName) |> Map.ofList
  let enclosingNamespaceOf (dottedFullName: string) =
    match dottedFullName.LastIndexOf '.' with
    | -1 -> ""
    | i -> dottedFullName.Substring(0, i)
  let inScope (m: ReflectedModuleFact) =
    match enclosingNamespaceOf m.DottedFullName with
    | "" -> true
    | enclosing -> Set.contains enclosing openSet
  // Accessible from the FSI session: reachable outside its own assembly and
  // openable (an RQ module's module is reachable qualified, but opening it is
  // an error anywhere — the DU keeps those apart).
  let isAccessible (m: ReflectedModuleFact) =
    m.Accessibility = AccessibleOutsideAssembly
  // The reason ONE candidate cannot be replayed, in the order the causes
  // matter: invisibility first (nothing else about the module can rescue it),
  // then RQ, then the bare-nested shape (reachable for a bare name only; a
  // visible nested module addressed by its full dotted name is accessible and
  // never reaches this function).
  // Total over the DU by construction. The last arm is unreachable from the
  // callers below (they only ask for a drop reason when no accessible
  // non-nested candidate is in play); it exists so the match stays exhaustive
  // over the accessibility cases instead of by caller discipline.
  let reasonOf (m: ReflectedModuleFact) : DroppedOpenReason =
    match m.Accessibility, m.IsNested with
    | NotVisibleOutsideAssembly, true -> NestedModuleNotVisible m.DottedFullName
    | NotVisibleOutsideAssembly, false -> InternalTopLevelModule m.DottedFullName
    | RequireQualifiedAccessOutsideAssembly, _ -> RequireQualifiedAccessModule m.DottedFullName
    | AccessibleOutsideAssembly, true -> NestedModuleBareReference m.DottedFullName
    | AccessibleOutsideAssembly, false -> InternalTopLevelModule m.DottedFullName
  let reasonPriority (m: ReflectedModuleFact) =
    match reasonOf m with
    | InternalTopLevelModule _ -> 0
    | NestedModuleNotVisible _ -> 1
    | RequireQualifiedAccessModule _ -> 2
    | NestedModuleBareReference _ -> 3
    | AmbiguousBareModuleReference _ -> 4
    | EnclosingNamespaceNotOpened _ -> 5
  // Deterministic even when several candidates share the bare name: the most
  // fundamental cause wins, ties break on the dotted name.
  let dropReasonOf (candidates: ReflectedModuleFact list) : DroppedOpenReason =
    candidates
    |> List.sortBy (fun m -> reasonPriority m, m.DottedFullName)
    |> List.head
    |> reasonOf
  let classify (name: string) =
    match name.StartsWith("type ", System.StringComparison.Ordinal) with
    // `open type X` targets a TYPE's static members. Module facts say nothing
    // about types, so there is no evidence either way: replay as written and
    // let warmup report a genuine failure (an internal type) visibly, exactly
    // like a name reflection has never seen.
    | true -> Choice1Of2 name
    | false ->
      match name.Contains('.') with
      | true ->
        // A dotted scraped name may be fully qualified OR relative to the
        // source file's enclosing namespace (`open Protocol.Wire` inside
        // `namespace Nehemiah`). Match it suffix-wise: every module whose
        // dotted full name is the name or ends with "." + name is a
        // candidate the source scope could have meant. An accessible
        // candidate replays as written (relative forms resolve in FSI once
        // their prefix namespace is opened, which warmup's root-namespace
        // opens provide for the solution's own assemblies — measured:
        // `open DeepNs` then `open Sub.Clash` binds DeepNs.Sub.Clash); when
        // every candidate is inaccessible the relative form drops with that
        // candidate's reason instead of failing in FSI on every start.
        // Exact matches take precedence over suffix matches: a fully
        // qualified scraped name means the module it names, even when a
        // public namesake exists under a longer prefix (replaying on the
        // suffix candidate's accessibility would let FSI bind the exact —
        // possibly internal — one and fail, or bind the wrong one).
        let suffix = "." + name
        let exactCandidates =
          moduleFacts |> List.filter (fun m -> m.DottedFullName = name)
        let candidates =
          match exactCandidates with
          | [] ->
            moduleFacts
            |> List.filter (fun m ->
              m.DottedFullName.EndsWith(suffix, System.StringComparison.Ordinal))
          | _ -> exactCandidates
        let accessibleDottedNames =
          candidates
          |> List.filter isAccessible
          |> List.map (fun m -> m.DottedFullName)
          |> List.distinct
          |> List.sort
        match candidates, accessibleDottedNames.Length with
        | [], _ -> Choice1Of2 name
        | _, 1 -> Choice1Of2 name
        | _, 0 -> Choice2Of2 (name, dropReasonOf candidates)
        | _ ->
          // Several accessible modules match this (relative) name. Measured:
          // FSI tolerates the open and merges both modules' members, so a
          // shared member name binds one of them silently — the same
          // misbinding hazard the bare branch drops. Drop naming all.
          Choice2Of2 (name, AmbiguousBareModuleReference accessibleDottedNames)
      | false ->
        // A bare name is matched against EVERY module with that simple name.
        // This is the lookup the pre-fix code got wrong for a module declared
        // in a namespace (`namespace Nehemiah.Protocol` + `module internal
        // Wire`): such a module is top-level (not nested) with dotted full
        // name `Nehemiah.Protocol.Wire`, so a map keyed by dotted full name
        // never answered a lookup by bare name, and `open Wire` replayed into
        // FSI and failed there. Matching on the bare name first is what puts
        // that shape — internal, private, RQ, or nested — under one decision.
        let candidates =
          byBareName
          |> Map.tryFind name
          |> Option.defaultValue []
        let accessibleNonNested =
          candidates |> List.filter (fun m -> isAccessible m && not m.IsNested)
        // Only candidates FSI's top-level scope can actually see compete for
        // a bare name: the global namespace, and namespaces in the open set.
        // (An accessible module in a namespace warmup never opens is not a
        // candidate there at all — see the measured probes above.)
        let inScopeDottedNames =
          accessibleNonNested
          |> List.filter inScope
          |> List.map (fun m -> m.DottedFullName)
          |> List.distinct
          |> List.sort
        match candidates with
        | [] -> Choice1Of2 name
        | _
          when inScopeDottedNames.Length = 1 ->
          // Exactly one accessible candidate is in scope (global, or its
          // enclosing namespace is itself being opened, in which case
          // warmup's retry rounds resolve the bare name once it opens).
          // Inaccessible namesakes outside the scope do not compete.
          Choice1Of2 name
        | _
          when inScopeDottedNames.Length > 1 ->
          // Several in-scope accessible modules share this bare name. The
          // compiler tolerates the open and binds one of them (an opened
          // enclosing namespace beats the global one) — which may not be the
          // one the source file's scope meant. That silent misbinding is
          // worse than a dropped convenience: drop with both names, each
          // module stays reachable by its qualified name.
          Choice2Of2 (name, AmbiguousBareModuleReference inScopeDottedNames)
        | _
          when not (List.isEmpty accessibleNonNested) ->
          // Accessible, but its enclosing namespace is not among the opens
          // warmup replays (depth-2 namespace, or a namespace no file
          // opens): the bare name cannot resolve. Drop naming the namespace
          // to open, instead of a per-start FS0039.
          let dotted =
            accessibleNonNested
            |> List.map (fun m -> m.DottedFullName)
            |> List.sort
            |> List.head
          Choice2Of2 (name, EnclosingNamespaceNotOpened dotted)
        | _ -> Choice2Of2 (name, dropReasonOf candidates)
  let results = scrapedList |> List.map classify
  {|
    Replayable = results |> List.choose (function Choice1Of2 n -> Some n | _ -> None)
    Dropped = results |> List.choose (function Choice2Of2 (n, r) -> Some (n, r) | _ -> None)
  |}

/// What to tell the user when auto-open found nothing to open. A session with no
/// project (a bare session) was never expected to open anything, so it gets no
/// warning: saying "check that the project path is correct" to a session that
/// has no project read as a failed warmup in the dashboard.
let emptyDiscoveryWarnings (autoOpen: bool) (projectCount: int) (namesToOpen: int) (filesScanned: int) : string list =
  match autoOpen, projectCount, namesToOpen, filesScanned with
  | true, projects, 0, 0 when projects > 0 ->
    [ "Auto-open was enabled but no source files were found for this project. " +
      "Nothing could be auto-opened — check that the project path is correct and the .fs/.fsx files exist." ]
  | true, projects, 0, scanned when projects > 0 && scanned > 0 ->
    [ sprintf "Auto-open was enabled and %d source file(s) were scanned, but no namespaces/modules were found to open. If the project defines modules, ensure they are compiled into the project assembly (dotnet build) and are not hidden behind RequireQualifiedAccess." scanned ]
  | _ -> []
