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
      sprintf "bare name is shared by several public modules (%s) — the source file's enclosing scope picked one, and FSI's top-level scope cannot tell which" (String.concat ", " dottedFullNames)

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
  /// True only when the module AND every enclosing module/type is public —
  /// genuinely reachable, by its fully-qualified name, from outside its own
  /// assembly. `System.Type.IsVisible` already encodes exactly this for
  /// both top-level and nested types.
  IsVisibleOutsideAssembly: bool
  /// True when the module carries `[<RequireQualifiedAccess>]`: opening it is a
  /// compiler error (FS... "opens the module ... marked as
  /// 'RequireQualifiedAccess'") in any scope, so a visible-but-RQ module is
  /// still not replayable. Discovery already excludes RQ modules from the
  /// opens it generates itself; this field makes a scraped RQ open (which no
  /// valid source file contains, kept so the decision stays total and typed)
  /// drop with a named reason instead of replaying into that error.
  IsRequireQualifiedAccess: bool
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
      IsVisibleOutsideAssembly = t.IsVisible
      IsRequireQualifiedAccess =
        t.GetCustomAttributes(typeof<Microsoft.FSharp.Core.RequireQualifiedAccessAttribute>, false).Length > 0 })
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
  // Facts are GROUPED, never collapsed into one-entry-per-name maps: two
  // modules can share a bare name (an internal `Nehemiah.Protocol.Wire` and a
  // public global `Wire`), and which shape wins must be a decision over the
  // whole candidate set, not whichever entry a map build happened to keep
  // last. Grouping also makes the decision independent of reflection order.
  let byBareName =
    moduleFacts |> List.groupBy (fun m -> m.BareName) |> Map.ofList
  let byDottedFullName =
    moduleFacts |> List.groupBy (fun m -> m.DottedFullName) |> Map.ofList
  // Accessible from the FSI session: visible outside its own assembly, and not
  // RequireQualifiedAccess (opening an RQ module is an error anywhere).
  let isAccessible (m: ReflectedModuleFact) =
    m.IsVisibleOutsideAssembly && not m.IsRequireQualifiedAccess
  // The reason ONE candidate cannot be replayed, in the order the causes
  // matter: invisibility first (nothing else about the module can rescue it),
  // then RQ, then the bare-nested shape (reachable for a bare name only; a
  // visible nested module addressed by its full dotted name is accessible and
  // never reaches this function).
  let reasonOf (m: ReflectedModuleFact) : DroppedOpenReason =
    match m.IsVisibleOutsideAssembly, m.IsRequireQualifiedAccess, m.IsNested with
    | false, _, true -> NestedModuleNotVisible m.DottedFullName
    | false, _, false -> InternalTopLevelModule m.DottedFullName
    | true, true, _ -> RequireQualifiedAccessModule m.DottedFullName
    | true, false, true -> NestedModuleBareReference m.DottedFullName
    | true, false, false -> InternalTopLevelModule m.DottedFullName
  let reasonPriority (m: ReflectedModuleFact) =
    match reasonOf m with
    | InternalTopLevelModule _ -> 0
    | NestedModuleNotVisible _ -> 1
    | RequireQualifiedAccessModule _ -> 2
    | NestedModuleBareReference _ -> 3
    | AmbiguousBareModuleReference _ -> 4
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
        // A qualified name is matched against the FULL dotted name — the form
        // FSI resolution uses. An exact accessible match replays even when an
        // inaccessible module elsewhere shares the bare name: the qualifier
        // already disambiguated.
        let candidates =
          byDottedFullName
          |> Map.tryFind name
          |> Option.defaultValue []
        match candidates |> List.exists isAccessible || List.isEmpty candidates with
        | true -> Choice1Of2 name
        | false -> Choice2Of2 (name, dropReasonOf candidates)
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
        let accessibleGlobal =
          accessibleNonNested |> List.filter (fun m -> m.DottedFullName = name)
        let accessibleDottedNames =
          accessibleNonNested
          |> List.map (fun m -> m.DottedFullName)
          |> List.distinct
          |> List.sort
        match candidates with
        | [] -> Choice1Of2 name
        | _
          when not (List.isEmpty accessibleGlobal) ->
          // An accessible module in the global namespace resolves by its bare
          // name from FSI's top-level scope, whatever else shares the name.
          Choice1Of2 name
        | _
          when accessibleDottedNames.Length > 1 ->
          // Several accessible modules, in different namespaces, share this
          // bare name and none is global: the source file's enclosing scope
          // chose between them, FSI's top-level scope cannot. Dropping with a
          // named reason beats replaying into an ambiguous-or-not-defined
          // failure; each module stays reachable by its qualified name.
          Choice2Of2 (name, AmbiguousBareModuleReference accessibleDottedNames)
        | _
          when not (List.isEmpty accessibleNonNested) ->
          // Exactly one accessible candidate and it is a namespace-level
          // module: replay as written. Warmup opens in retry rounds, so once
          // the enclosing namespace has opened, the bare name resolves there
          // exactly as it did in the source file; if it still cannot, warmup
          // reports that failure visibly rather than this function hiding an
          // accessible module.
          Choice1Of2 name
        | _ -> Choice2Of2 (name, dropReasonOf candidates)
  let results = scrapedNames |> Seq.map classify |> Seq.toList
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
