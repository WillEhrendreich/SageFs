namespace SageFs.Features.LiveTesting

open System
open System.Diagnostics
open System.Reflection
open SageFs
open SageFs.Utils

// --- Executor Types (IO side — functions that actually run tests) ---

/// Tier 1: Attribute-based test executor.
/// Core discovers tests via tree-sitter + reflection, executor just runs them.
type AttributeTestExecutor = {
  Description: AttributeProviderDescription
  Execute: MethodInfo -> Async<TestResult>
  /// Attribute names (without the "Attribute" suffix) that mark parameterised /
  /// theory tests. Methods with one of these attributes AND with InlineData
  /// counterparts are expanded into one TestCase per data row.
  /// For xunit this is ["Theory"]; for frameworks without data-driven expansion, [].
  TheoryAttributes: string list
}

/// Pure result from discovery: tests + how to run them.
/// The RunTest closure captures cache/lookup from the SAME discovery call.
/// No mutable ref needed — this IS the execution capability.
type DiscoveryResult = {
  Tests: TestCase list
  RunTest: TestCase -> Async<TestResult>
}

/// Tier 2: Custom test executor.
/// Provider handles its own discovery (e.g., Expecto value-based tests).
/// Discover returns DiscoveryResult — both tests AND execution capability.
type CustomTestExecutor = {
  Description: CustomProviderDescription
  Discover: Assembly -> DiscoveryResult
}

[<RequireQualifiedAccess>]
type TestExecutor =
  | AttributeBased of AttributeTestExecutor
  | Custom of CustomTestExecutor

module TestExecutor =
  let description (executor: TestExecutor) : ProviderDescription =
    match executor with
    | TestExecutor.AttributeBased ap -> ProviderDescription.AttributeBased ap.Description
    | TestExecutor.Custom cp -> ProviderDescription.Custom cp.Description

// --- Reflection-based execution ---
// Defined before AttributeDiscovery so discoverWithRunner can reference executeMethodWithArgs.

module ReflectionExecutor =

  /// FsCheck.Xunit `[<Property>]` methods that TAKE generated arguments (issue #196):
  /// invoking them with an empty argument array is the "Parameter count mismatch"
  /// failure. Samples are drawn from the same FsCheck arbitraries xUnit would use
  /// (the attribute's Arbitrary override per position, else the parameter type's
  /// registered arbitrary), and the method runs once per sampled tuple.
  let private fsCheckAssembly () : Assembly option =
    System.AppDomain.CurrentDomain.GetAssemblies()
    |> Array.tryFind (fun a -> a.GetName().Name = "FsCheck")

  let private propertyAttributeOf (mi: MethodInfo) : obj option =
    mi.GetCustomAttributes(true)
    |> Array.tryFind (fun attr -> attr.GetType().Name = "PropertyAttribute")

  /// The arbitrary for `paramType`: an `[<Property(Arbitrary = ...)>]` override type
  /// contributes arbitraries through its static members returning
  /// `Arbitrary<paramType>` (the FsCheck.Xunit shape, e.g. a NonNegative type whose
  /// `Int()` returns `Arbitrary<int>`); without a usable override member, the
  /// registered default arbitrary for the parameter type itself.
  let private arbitraryFor (fsCheck: Assembly) (overrideType: Type option) (paramType: Type) : obj option =
    let fromOverride =
      overrideType
      |> Option.bind (fun t ->
        let returnsArbitraryOfParam (returnType: Type) =
          returnType.IsGenericType
          && returnType.GetGenericTypeDefinition().Name = "Arbitrary`1"
          && returnType.GetGenericArguments()[0] = paramType
        let members =
          [ for m in t.GetMethods(BindingFlags.Public ||| BindingFlags.Static) do
              if m.GetParameters().Length = 0 && returnsArbitraryOfParam m.ReturnType then
                yield (fun () -> m.Invoke(null, [||]))
            for p in t.GetProperties(BindingFlags.Public ||| BindingFlags.Static) do
              if returnsArbitraryOfParam p.PropertyType then
                yield (fun () -> p.GetValue null) ]
        members |> List.tryHead |> Option.map (fun invoke -> try invoke () with _ -> null) |> Option.filter (fun v -> not (isNull v)))
    match fromOverride with
    | Some arb -> Some arb
    | None ->
      try
        let arbMapType = fsCheck.GetType("FsCheck.FSharp.ArbMap")
        let defaults = arbMapType.GetProperty("defaults", BindingFlags.Public ||| BindingFlags.Static).GetValue null
        let arbFor = fsCheck.GetType("FsCheck.IArbMap").GetMethod("ArbFor", [| typeof<Type> |])
        arbFor.Invoke(defaults, [| box paramType |]) |> Some
      with _ -> None

  let private sampleValues (arb: obj) (count: int) : obj array =
    let generator = arb.GetType().GetProperty("Generator").GetValue arb
    let sampleMethod =
      generator.GetType().Assembly.GetType("FsCheck.Fluent.Gen").GetMethods()
      |> Array.find (fun m -> m.Name = "Sample" && m.GetParameters().Length = 2)
    let valueType = generator.GetType().GetGenericArguments()[0]
    let sampled =
      sampleMethod.MakeGenericMethod([| valueType |]).Invoke(null, [| generator; box count |]) :?> Array
    [| for i in 0 .. sampled.Length - 1 -> sampled.GetValue i |]

  let private invokeWith (mi: MethodInfo) (args: obj array) : Async<TestResult> =
    async {
      let sw = Stopwatch.StartNew()
      try
        let instance =
          match mi.IsStatic with
          | true -> null
          | false -> Activator.CreateInstance(mi.DeclaringType)
        // One invocation's post-checks: Tasks are awaited, FsCheck Property
        // results are thrown on by QuickThrowOnFailure, anything else passes.
        let checkResult (result: obj) : Async<unit> =
          async {
            match result with
            | :? Threading.Tasks.Task as task ->
              do! Async.AwaitTask task
            | result when result <> null ->
              let t = result.GetType()
              match t.Name.StartsWith("Property") with
              | true ->
                // FsCheck.Xunit Property<_> — invoke FsCheck.Check.QuickThrowOnFailure via reflection
                let fsCheckAssembly =
                  System.AppDomain.CurrentDomain.GetAssemblies()
                  |> Array.tryFind (fun a -> a.GetName().Name = "FsCheck")
                match fsCheckAssembly with
                | None -> ()
                | Some asm ->
                  let checkType = asm.GetType("FsCheck.Check")
                  match checkType with
                  | null -> ()
                  | checkT ->
                    let methods = checkT.GetMethods() |> Array.filter (fun m -> m.Name = "QuickThrowOnFailure")
                    let genericArg = t.GetGenericArguments() |> Array.tryHead |> Option.defaultValue typeof<unit>
                    let method = methods |> Array.tryFind (fun m -> m.GetParameters().Length = 1)
                    match method with
                    | None -> ()
                    | Some m ->
                      let gm = m.MakeGenericMethod([| genericArg |])
                      gm.Invoke(null, [| result |]) |> ignore
              | false -> ()
            | _ -> ()
          }
        let! outcome : TestResult option =
          async {
            match (if args.Length = 0 && mi.GetParameters().Length > 0 then propertyAttributeOf mi else None) with
            | Some attr when (fsCheckAssembly()).IsSome ->
              let fsCheck = fsCheckAssembly().Value
              let overrides =
                try
                  match attr.GetType().GetProperty("Arbitrary") with
                  | null -> [||]
                  | prop -> prop.GetValue(attr) :?> Type[] |> Option.ofObj |> Option.defaultValue [||]
                with _ -> [||]
              let sampleSets =
                mi.GetParameters()
                |> Array.mapi (fun i p ->
                  let overrideType =
                    if i < overrides.Length && not (isNull overrides[i]) then Some overrides[i] else None
                  match arbitraryFor fsCheck overrideType p.ParameterType with
                  | Some arb -> sampleValues arb 100
                  | None -> failwithf "no FsCheck arbitrary for %s" p.ParameterType.FullName)
              let count = sampleSets |> Array.map Array.length |> Array.min
              let rec runSamples (index: int) : Async<string option> =
                async {
                  if index >= count then
                    return None
                  else
                    let sampleArgs = sampleSets |> Array.map (fun samples -> samples[index])
                    let result = mi.Invoke(instance, sampleArgs)
                    match result with
                    | :? bool as ok when not ok ->
                      return
                        Some(
                          sprintf "property falsified for arguments %s"
                            (sampleArgs |> Array.map (fun a -> sprintf "%A" a) |> String.concat ", "))
                    | _ ->
                      do! checkResult result
                      return! runSamples (index + 1)
                }
              let! falsified = runSamples 0
              return falsified |> Option.map (fun why -> TestResult.Failed(TestFailure.AssertionFailed why, sw.Elapsed))
            | _ ->
              let result = mi.Invoke(instance, args)
              do! checkResult result
              return None
          }
        sw.Stop()
        return defaultArg outcome (TestResult.Passed sw.Elapsed)
      with
      | :? MissingMethodException ->
        sw.Stop()
        return TestResult.Skipped "Constructor injection not yet supported"
      | :? TargetInvocationException as tie ->
        sw.Stop()
        let inner =
          match tie.InnerException <> null with
          | true -> tie.InnerException
          | false -> tie :> exn
        let isAssertion =
          inner.GetType().Name.Contains("Assert")
          || inner.GetType().Name.Contains("Expect")
        match isAssertion with
        | true ->
          return TestResult.Failed (TestFailure.AssertionFailed inner.Message, sw.Elapsed)
        | false ->
          return TestResult.Failed (TestFailure.ExceptionThrown (inner.Message, inner.StackTrace), sw.Elapsed)
      | ex ->
        sw.Stop()
        return TestResult.Failed (TestFailure.ExceptionThrown (ex.Message, ex.StackTrace), sw.Elapsed)
    }

  let executeMethod (mi: MethodInfo) : Async<TestResult> = invokeWith mi [||]

  /// Runs a [Theory] test method with the given [InlineData] arguments.
  let executeMethodWithArgs (mi: MethodInfo) (args: obj array) : Async<TestResult> = invokeWith mi args

// --- Attribute-based discovery ---

module AttributeDiscovery =

  let exportedTypesForDiscovery (asm: Assembly) : Type array =
    SageFs.Features.ReflectionDiscovery.exportedTypes asm

  let hasTestAttribute (attrs: string list) (mi: MethodInfo) : bool =
    mi.GetCustomAttributes(true)
    |> Array.exists (fun attr ->
      let attrName = attr.GetType().Name
      attrs
      |> List.exists (fun testAttr ->
        attrName = testAttr || attrName = sprintf "%sAttribute" testAttr))

  /// FSI wraps a whole-file eval's types in an incrementing `FSI_NNNN` container
  /// and renders the nested-module path with `+` separators, so an FSI-eval'd
  /// test's `DeclaringType.FullName` (`FSI_0005+A+B+C`) never matches the
  /// compiled assembly's dotted name (`A.B.C`). Normalize both to the same dotted
  /// form so a re-eval'd test shares identity with its compiled twin and the
  /// discovery merge overrides instead of double-counting. A compiled name has no
  /// wrapper and no `+`, so this is a no-op there.
  ///
  /// Chesterton's fence — this delegates to `FsiNaming` and must NOT go back to
  /// the `Regex "^FSI_\d+\+"` it replaced. That pattern required the wrapper to be
  /// followed by the NESTED-TYPE separator, which is only how FSI spells a
  /// `module`-declared file. A `namespace Foo.Bar` file's types come back as
  /// top-level types named `FSI_0042.Foo.Bar.Greeting` — DOTTED — so the regex
  /// matched nothing, the wrapper survived normalization, and every test in a
  /// namespace-declared file got a different `TestId` from its compiled twin:
  /// `TestDiscoveryMerge.merge` then appended it as dynamic-only instead of
  /// overriding, and the same test was counted twice. `FsiNaming` uses the
  /// compiler's own rule (`CheckDeclarations.TryStripPrefixPath`) over BOTH
  /// separators, so both spellings normalize to the compiled name.
  let normalizeTypeFullName (name: string) : string =
    SageFs.FsiNaming.normalizeReflectionFullName name

  /// The PURE core of `toTestCase`: every decision that fixes a discovered
  /// test's IDENTITY, given only the two strings reflection supplies. Split out
  /// from the `MethodInfo` so the identity rule can be driven directly over a
  /// model of FSI's emit topology (`SageFs.Simulation.FsiDiscoveryIdentitySim`)
  /// instead of only through a real host that has to be spawned, warmed and
  /// re-evaluated before it can disagree with you.
  let testCaseOfReflectedName
    (framework: TestFramework)
    (category: TestCategory)
    (declaringTypeFullName: string)
    (methodName: string)
    : TestCase =
    let fullName = sprintf "%s.%s" (normalizeTypeFullName declaringTypeFullName) methodName
    { Id = TestId.create fullName framework
      FullName = fullName
      DisplayName = methodName
      NamePath = []
      Origin = TestOrigin.ReflectionOnly
      Labels = []
      Framework = framework
      Category = category }

  let toTestCase (framework: TestFramework) (category: TestCategory) (mi: MethodInfo) : TestCase =
    testCaseOfReflectedName framework category mi.DeclaringType.FullName mi.Name

  /// Returns true if the method carries an annotation from the given theory attribute names.
  /// Checks both bare name and "Attribute"-suffixed form (e.g. "Theory" matches "TheoryAttribute").
  let private isTheoryMethod (theoryAttrNames: string list) (mi: MethodInfo) : bool =
    match theoryAttrNames with
    | [] -> false
    | names ->
      mi.GetCustomAttributes(true)
      |> Array.exists (fun attr ->
        let name = attr.GetType().Name
        names |> List.exists (fun ta -> name = ta || name = sprintf "%sAttribute" ta))

  /// Extracts the data rows from every InlineData attribute on the method.
  /// Matches attributes by "InlineDataAttribute" suffix convention (covers all xunit variants).
  /// Returns an empty array when there are no InlineData attributes (e.g. MemberData).
  let private getInlineDataRows (mi: MethodInfo) : obj array array =
    mi.GetCustomAttributes(true)
    |> Array.choose (fun attr ->
      if attr.GetType().Name.EndsWith("InlineDataAttribute") then
        match attr.GetType().GetProperty("Data") with
        | null -> None
        | prop ->
          match prop.GetValue(attr) with
          | :? (obj array) as data -> Some data
          | _ -> None
      else None)

  /// Creates a TestCase for a single Theory data row. The full name and display
  /// name include the stringified arguments so each row gets a unique identity.
  let private toTheoryTestCase (framework: TestFramework) (category: TestCategory) (mi: MethodInfo) (args: obj array) : TestCase =
    let argsStr = args |> Array.map (fun a -> if a = null then "null" else string a) |> String.concat ", "
    let fullName = sprintf "%s.%s(%s)" (normalizeTypeFullName mi.DeclaringType.FullName) mi.Name argsStr
    { Id = TestId.create fullName framework
      FullName = fullName
      DisplayName = sprintf "%s(%s)" mi.Name argsStr
      NamePath = []
      Origin = TestOrigin.ReflectionOnly
      Labels = []
      Framework = framework
      Category = category }

  /// Expands a single MethodInfo into one or more TestCases.
  /// Theory methods with InlineData rows produce N cases (one per row);
  /// all other methods (including Theory without InlineData) produce one case.
  let toTestCases (framework: TestFramework) (category: TestCategory) (theoryAttrNames: string list) (mi: MethodInfo) : TestCase list =
    match isTheoryMethod theoryAttrNames mi with
    | false -> [ toTestCase framework category mi ]
    | true ->
      match getInlineDataRows mi with
      | [||] -> [ toTestCase framework category mi ]
      | rows -> rows |> Array.map (toTheoryTestCase framework category mi) |> Array.toList

  let discoverInAssembly
    (desc: AttributeProviderDescription)
    (theoryAttrNames: string list)
    (category: TestCategory)
    (asm: Assembly)
    : TestCase list =
    exportedTypesForDiscovery asm
    |> Array.collect (fun t ->
      t.GetMethods(BindingFlags.Public ||| BindingFlags.Instance ||| BindingFlags.Static)
      |> Array.filter (hasTestAttribute desc.TestAttributes))
    |> Array.collect (fun mi -> toTestCases desc.Name category theoryAttrNames mi |> List.toArray)
    |> Array.toList

  /// Discover tests with their runner closures retained for execution wiring.
  /// Theory+InlineData methods are expanded: each data row becomes a separate
  /// (TestCase * runner) pair whose runner invokes the method with that row's args.
  /// Theory expansion is triggered by attributes listed in ae.TheoryAttributes.
  /// categoryFn is called per-method to derive the correct TestCategory (e.g. Property vs Unit).
  let discoverWithRunner
    (ae: AttributeTestExecutor)
    (categoryFn: MethodInfo -> TestCategory)
    (asm: Assembly)
    : (TestCase * Async<TestResult>) list =
    exportedTypesForDiscovery asm
    |> Array.collect (fun t ->
      t.GetMethods(BindingFlags.Public ||| BindingFlags.Instance ||| BindingFlags.Static)
      |> Array.filter (hasTestAttribute ae.Description.TestAttributes)
      |> Array.collect (fun mi ->
        let category = categoryFn mi
        match isTheoryMethod ae.TheoryAttributes mi with
        | false ->
          let tc = toTestCase ae.Description.Name category mi
          let runner = ae.Execute mi
          [| (tc, runner) |]
        | true ->
          match getInlineDataRows mi with
          | [||] ->
            // Theory without InlineData (e.g. MemberData) — one case, no args
            let tc = toTestCase ae.Description.Name category mi
            let runner = ae.Execute mi
            [| (tc, runner) |]
          | rows ->
            rows |> Array.map (fun args ->
              let tc = toTheoryTestCase ae.Description.Name category mi args
              let runner = ReflectionExecutor.executeMethodWithArgs mi args
              (tc, runner))))
    |> Array.toList

// --- Expecto focus: which tests Expecto itself would run ---

/// Expecto's FocusState for one flattened test: `ptest` is Pending, `ftest` is Focused, and a pending
/// or focused list passes its state down to every test inside it.
[<RequireQualifiedAccess>]
type ExpectoFocusState =
  | Normal
  | Focused
  | Pending

/// Whether anything in the scanned assembly is focused. Expecto then runs only the focused tests.
[<RequireQualifiedAccess>]
type ExpectoFocusScope =
  | NoFocusedTests
  | SomeFocused

/// What Expecto says about one flattened test: its own state, and whether its test tree has focus on
/// (Expecto's `FlatTest.focusOn`, which already counts a focused list that holds no test at all and
/// ignores a focused test inside a pending list).
type ExpectoFlatFocus = {
  State: ExpectoFocusState
  TreeFocus: ExpectoFocusScope
}

/// Why Expecto itself would not run a test.
[<RequireQualifiedAccess>]
type ExpectoSkipCause =
  | Pending
  | NotFocused

[<RequireQualifiedAccess>]
type ExpectoDisposition =
  | RunIt
  | SkipIt of ExpectoSkipCause

/// Why a flattened Expecto test's focus state could not be read. The test is then never run.
[<RequireQualifiedAccess>]
type ExpectoFocusUnreadable =
  | NoStateProperty
  | NoFocusOnProperty
  | StateWasNull
  | FocusOnNotBool
  | UnknownStateCase of caseName: string
  | ReadThrew of message: string

module ExpectoFocusUnreadable =
  let describe (why: ExpectoFocusUnreadable) : string =
    match why with
    | ExpectoFocusUnreadable.NoStateProperty -> "this Expecto's FlatTest has no 'state' property"
    | ExpectoFocusUnreadable.NoFocusOnProperty -> "this Expecto's FlatTest has no 'focusOn' property"
    | ExpectoFocusUnreadable.StateWasNull -> "FlatTest.state was null"
    | ExpectoFocusUnreadable.FocusOnNotBool -> "FlatTest.focusOn was not a bool"
    | ExpectoFocusUnreadable.UnknownStateCase caseName -> sprintf "unknown Expecto FocusState case '%s'" caseName
    | ExpectoFocusUnreadable.ReadThrew message -> sprintf "reading FlatTest.state failed: %s" message

module ExpectoFocusState =
  /// The case name Expecto's union carries, read back into a closed set. An unknown name is an
  /// Error, never a guess: the caller must not run a test whose state it could not read.
  let tryParse (caseName: string) : Result<ExpectoFocusState, ExpectoFocusUnreadable> =
    match caseName with
    | "Normal" -> Result.Ok ExpectoFocusState.Normal
    | "Focused" -> Result.Ok ExpectoFocusState.Focused
    | "Pending" -> Result.Ok ExpectoFocusState.Pending
    | other -> Result.Error (ExpectoFocusUnreadable.UnknownStateCase other)

module ExpectoSkipCause =
  /// The reason a skipped test carries in its result and in the run receipt.
  let reason (cause: ExpectoSkipCause) : string =
    match cause with
    | ExpectoSkipCause.Pending -> "pending (ptest)"
    | ExpectoSkipCause.NotFocused -> "not focused"

module ExpectoFocusScope =
  /// Focus is on for the whole assembly when it is on for any test in it, which is how Expecto
  /// treats the one tree it builds from every [<Tests>] value.
  let ofFlats (flats: ExpectoFlatFocus seq) : ExpectoFocusScope =
    match flats |> Seq.exists (fun flat -> flat.TreeFocus = ExpectoFocusScope.SomeFocused) with
    | true -> ExpectoFocusScope.SomeFocused
    | false -> ExpectoFocusScope.NoFocusedTests

module ExpectoDisposition =
  /// Pending is skipped whatever else is focused. A Normal test is skipped when anything is focused.
  /// A Focused test always runs. This is Expecto's own rule, checked against its runner in
  /// ExpectoFocusTests.
  let decide (state: ExpectoFocusState) (scope: ExpectoFocusScope) : ExpectoDisposition =
    match state, scope with
    | ExpectoFocusState.Pending, _ -> ExpectoDisposition.SkipIt ExpectoSkipCause.Pending
    | ExpectoFocusState.Normal, ExpectoFocusScope.SomeFocused -> ExpectoDisposition.SkipIt ExpectoSkipCause.NotFocused
    | ExpectoFocusState.Normal, ExpectoFocusScope.NoFocusedTests -> ExpectoDisposition.RunIt
    | ExpectoFocusState.Focused, _ -> ExpectoDisposition.RunIt

// --- Built-in framework executors ---

module BuiltInExecutors =

  let private attributeDescription (capability: TestProviderCapability) =
    { Name = capability.Framework
      TestAttributes = capability.ExecutableAttributes
      AssemblyMarker = capability.AssemblyMarkers.Head }

  let xunit : TestExecutor =
    TestExecutor.AttributeBased {
      Description = attributeDescription TestProviderCatalog.xunitV2
      Execute = ReflectionExecutor.executeMethod
      TheoryAttributes = TestProviderCatalog.xunitV2.TheoryAttributes
    }

  let xunitV3 : TestExecutor =
    TestExecutor.AttributeBased {
      Description = attributeDescription TestProviderCatalog.xunitV3
      Execute = ReflectionExecutor.executeMethod
      TheoryAttributes = TestProviderCatalog.xunitV3.TheoryAttributes
    }

  let nunit : TestExecutor =
    TestExecutor.AttributeBased {
      Description = attributeDescription TestProviderCatalog.nunit
      Execute = ReflectionExecutor.executeMethod
      TheoryAttributes = TestProviderCatalog.nunit.TheoryAttributes
    }

  let mstest : TestExecutor =
    TestExecutor.AttributeBased {
      Description = attributeDescription TestProviderCatalog.mstest
      Execute = ReflectionExecutor.executeMethod
      TheoryAttributes = TestProviderCatalog.mstest.TheoryAttributes
    }

  let tunit : TestExecutor =
    TestExecutor.AttributeBased {
      Description = attributeDescription TestProviderCatalog.tunit
      Execute = ReflectionExecutor.executeMethod
      TheoryAttributes = TestProviderCatalog.tunit.TheoryAttributes
    }

  /// Reflection-based Expecto executor — no compile-time Expecto dependency.
  /// Uses reflection to call Expecto.TestModule.toTestCodeList, access FlatTest
  /// properties, and invoke test code. Exception types resolved at runtime.
  module ExpectoExecutor =
    open System.Threading

    /// Cached reflection handles for Expecto types (resolved once per assembly).
    type ReflectionCache = {
      ToTestCodeList: MethodInfo
      TestType: System.Type
      FlatTestNameProp: PropertyInfo
      FlatTestTestProp: PropertyInfo
      /// FlatTest.state (Normal | Focused | Pending). May be absent in an Expecto that predates it.
      FlatTestStateProp: PropertyInfo
      /// FlatTest.focusOn: whether the test tree this test came from has focus on.
      FlatTestFocusOnProp: PropertyInfo
      TestCodeTagProp: PropertyInfo
      AssertExceptionType: System.Type
      FailedExceptionType: System.Type
      IgnoreExceptionType: System.Type
      /// FsCheckConfig.defaultConfig — used when testConfig is None for AsyncFsCheck.
      FsCheckDefaultConfig: obj option
    }

    /// Per-leaf-test: the boxed TestCode DU value + its tag for dispatch.
    type ReflectedFlatTest = {
      TestCodeObj: obj
      Tag: int
      /// What Expecto says about this test's focus state. An Error means the state could not be read,
      /// and the test is then never run: running a test whose state is unknown is how a pending test
      /// became a pass.
      Focus: Result<ExpectoFlatFocus, ExpectoFocusUnreadable>
      /// Whether anything in the scanned assembly is focused, the same for every test in one lookup.
      Scope: ExpectoFocusScope
    }

    /// Build the reflection cache from the Expecto assembly itself. Split out of tryBuildCache so a
    /// caller that already holds the Expecto assembly (a test, the REPL) needs no referencing assembly.
    let tryBuildCacheFromExpecto (expAsm: Assembly) : ReflectionCache option =
      let testModule = expAsm.GetType("Expecto.TestModule")
      let testType = expAsm.GetType("Expecto.Test")
      let flatTestType = expAsm.GetType("Expecto.FlatTest")
      let testCodeType = expAsm.GetType("Expecto.TestCode")
      match testModule = null || testType = null || flatTestType = null || testCodeType = null with
      | true -> None
      | false ->
        let toTestCodeList =
          testModule.GetMethod("toTestCodeList", BindingFlags.Public ||| BindingFlags.Static)
        match toTestCodeList = null with
        | true -> None
        | false ->
          let fsCheckDefaultConfig =
            try
              let fscType = expAsm.GetType("Expecto.FsCheckConfig")
              match fscType <> null with
              | true ->
                let defaultProp = fscType.GetProperty("defaultConfig", BindingFlags.Public ||| BindingFlags.Static)
                match defaultProp <> null with
                | true -> Some (defaultProp.GetValue(null))
                | false -> None
              | false -> None
            with _ -> None
          Some {
            ToTestCodeList = toTestCodeList
            TestType = testType
            FlatTestNameProp = flatTestType.GetProperty("name")
            FlatTestTestProp = flatTestType.GetProperty("test")
            FlatTestStateProp = flatTestType.GetProperty("state")
            FlatTestFocusOnProp = flatTestType.GetProperty("focusOn")
            TestCodeTagProp = testCodeType.GetProperty("Tag")
            AssertExceptionType = expAsm.GetType("Expecto.AssertException")
            FailedExceptionType = expAsm.GetType("Expecto.FailedException")
            IgnoreExceptionType = expAsm.GetType("Expecto.IgnoreException")
            FsCheckDefaultConfig = fsCheckDefaultConfig
          }

    /// Try to build reflection cache from an assembly that references Expecto.
    let tryBuildCache (asm: Assembly) : ReflectionCache option =
      try
        let expectoRef =
          asm.GetReferencedAssemblies()
          |> Array.tryFind (fun a -> a.Name = "Expecto")
        match expectoRef with
        | None -> None
        | Some asmName -> tryBuildCacheFromExpecto (Assembly.Load(asmName))
      with ex ->
        Log.warn "[LiveTesting] Expecto reflection cache build failed for %s: %s\n%s" asm.FullName ex.Message (ex.StackTrace |> Option.ofObj |> Option.defaultValue "")
        Instrumentation.liveTestingAssemblyLoadErrors.Add(1L)
        None

    type private ExpectoTestBinding = {
      Name: string
      ReadValue: unit -> obj
    }

    let private normalizeBindingName (memberName: string) =
      match memberName.StartsWith("get_", StringComparison.Ordinal) with
      | true -> memberName.Substring("get_".Length)
      | false -> memberName

    let private getTestBindings (cache: ReflectionCache) (t: Type) =
      let propertyBindings =
        t.GetProperties(BindingFlags.Public ||| BindingFlags.Static)
        |> Array.filter (fun (pi: PropertyInfo) ->
          pi.GetCustomAttributes(true)
          |> Array.exists (fun attr -> attr.GetType().Name = "TestsAttribute"))
        |> Array.map (fun (pi: PropertyInfo) ->
          { Name = pi.Name
            ReadValue = fun () -> pi.GetValue(null) })

      let propertyNames =
        propertyBindings
        |> Array.map (fun binding -> binding.Name)
        |> Set.ofArray

      let getterBindings =
        t.GetMethods(BindingFlags.Public ||| BindingFlags.Static)
        |> Array.choose (fun (mi: MethodInfo) ->
          let bindingName = normalizeBindingName mi.Name
          match mi.IsSpecialName
                && mi.Name.StartsWith("get_", StringComparison.Ordinal)
                && mi.GetParameters().Length = 0
                && mi.ReturnType = cache.TestType
                && not (Set.contains bindingName propertyNames) with
          | true ->
            Some {
              Name = bindingName
              ReadValue = fun () -> mi.Invoke(null, [||])
            }
          | false -> None)

      Array.append propertyBindings getterBindings

    /// Map an exception to TestResult using reflection-resolved Expecto types.
    let mapException (cache: ReflectionCache) (ex: exn) (elapsed: TimeSpan) =
      let exType = ex.GetType()
      match cache.AssertExceptionType <> null && cache.AssertExceptionType.IsAssignableFrom(exType) with
      | true ->
        TestResult.Failed(TestFailure.AssertionFailed ex.Message, elapsed)
      | false ->
        match cache.FailedExceptionType <> null && cache.FailedExceptionType.IsAssignableFrom(exType) with
        | true ->
          TestResult.Failed(TestFailure.AssertionFailed ex.Message, elapsed)
        | false ->
          match cache.IgnoreExceptionType <> null && cache.IgnoreExceptionType.IsAssignableFrom(exType) with
          | true ->
            TestResult.Skipped ex.Message
          | false ->
            match ex :? OperationCanceledException with
            | true ->
              TestResult.NoResult NoResultReason.RunCancelled
            | false ->
              TestResult.Failed(
                TestFailure.ExceptionThrown(
                  ex.Message,
                  ex.StackTrace |> Option.ofObj |> Option.defaultValue ""),
                elapsed)

    /// Run a reflected test's body via reflection, whatever its focus state: executeReflected decides
    /// first whether to call this at all.
    /// Tag 0=Sync (stest), 1=SyncWithCancel (stest), 2=Async (atest),
    /// 3=AsyncFsCheck (testConfig, stressConfig, test).
    let private runReflectedBody
      (cache: ReflectionCache)
      (rft: ReflectedFlatTest)
      (ct: CancellationToken)
      : Async<TestResult> =
      async {
        let sw = Stopwatch.StartNew()
        try
          match rft.Tag with
          | 0 -> // Sync: stest is FSharpFunc<unit, unit>
            ct.ThrowIfCancellationRequested()
            let stestProp = rft.TestCodeObj.GetType().GetProperty("stest")
            let syncFn = stestProp.GetValue(rft.TestCodeObj)
            let invokeMethod = syncFn.GetType().GetMethod("Invoke", [|typeof<unit>|])
            invokeMethod.Invoke(syncFn, [|box ()|]) |> ignore
          | 1 -> // SyncWithCancel: stest is FSharpFunc<CancellationToken, unit>
            let stestProp = rft.TestCodeObj.GetType().GetProperty("stest")
            let cancelFn = stestProp.GetValue(rft.TestCodeObj)
            let invokeMethod =
              cancelFn.GetType().GetMethod("Invoke", [|typeof<CancellationToken>|])
            invokeMethod.Invoke(cancelFn, [|box ct|]) |> ignore
          | 2 -> // Async: atest is FSharpAsync<unit>
            let atestProp = rft.TestCodeObj.GetType().GetProperty("atest")
            let asyncComp = atestProp.GetValue(rft.TestCodeObj)
            let runSyncMethod =
              typeof<Async>.GetMethods()
              |> Array.find (fun m ->
                m.Name = "RunSynchronously" && m.GetParameters().Length = 3)
            let genericMethod = runSyncMethod.MakeGenericMethod([|typeof<unit>|])
            genericMethod.Invoke(
              null,
              [| asyncComp
                 box (None: int option)
                 box (Some ct: CancellationToken option) |]) |> ignore
          | 3 -> // AsyncFsCheck: testConfig * stressConfig * test
            // Expecto.TestCode.AsyncFsCheck fields:
            //   testConfig  : FsCheckConfig option
            //   stressConfig: FsCheckConfig option
            //   test        : FsCheckConfig -> Async<unit>
            ct.ThrowIfCancellationRequested()
            let testObjType = rft.TestCodeObj.GetType()
            // Resolve the FsCheck config to use: prefer testConfig if Some, else default
            let config =
              match testObjType.GetProperty("testConfig") with
              | null -> cache.FsCheckDefaultConfig
              | tcProp ->
                let tcVal = tcProp.GetValue(rft.TestCodeObj)
                // testConfig is FSharpOption<FsCheckConfig> — extract via Value if Some
                match tcVal with
                | null -> cache.FsCheckDefaultConfig
                | opt ->
                  let optType = opt.GetType()
                  match optType.GetProperty("Value") with
                  | null -> cache.FsCheckDefaultConfig
                  | valProp ->
                    try Some (valProp.GetValue(opt))
                    with :? TargetInvocationException -> cache.FsCheckDefaultConfig
            // Resolve the test function: FsCheckConfig -> Async<unit>
            let testFn =
              match testObjType.GetProperty("test") with
              | null ->
                raise (System.InvalidOperationException(
                  "AsyncFsCheck: could not reflect 'test' field — " +
                  "expected a property named 'test' on the TestCode.AsyncFsCheck DU case."))
              | p -> p.GetValue(rft.TestCodeObj)
            // Invoke test(config) to get Async<unit>
            match config with
            | None ->
              raise (System.InvalidOperationException(
                "AsyncFsCheck: no FsCheckConfig available — " +
                "neither testConfig nor FsCheckConfig.defaultConfig could be resolved."))
            | Some cfg ->
              let invokeMethod = testFn.GetType().GetMethod("Invoke")
              let asyncUnit = invokeMethod.Invoke(testFn, [| cfg |])
              // Run the Async<unit> synchronously
              let runSyncMethod =
                typeof<Async>.GetMethods()
                |> Array.find (fun m ->
                  m.Name = "RunSynchronously" && m.GetParameters().Length = 3)
              let genericMethod = runSyncMethod.MakeGenericMethod([|typeof<unit>|])
              genericMethod.Invoke(
                null,
                [| asyncUnit
                   box (None: int option)
                   box (Some ct: CancellationToken option) |]) |> ignore
          | _ -> // unknown tag — skip
            ct.ThrowIfCancellationRequested()
          sw.Stop()
          return TestResult.Passed sw.Elapsed
        with
        | :? TargetInvocationException as tie ->
          sw.Stop()
          let inner =
            match tie.InnerException <> null with
            | true -> tie.InnerException
            | false -> tie :> exn
          return mapException cache inner sw.Elapsed
        | :? OperationCanceledException ->
          return TestResult.NoResult NoResultReason.RunCancelled
        | ex ->
          sw.Stop()
          return mapException cache ex sw.Elapsed
      }

    /// Execute one reflected test the way Expecto's own runner would. A pending test (`ptest`) and, when
    /// anything is focused, a test that is not focused are reported as Skipped and their bodies never run.
    /// A test whose state could not be read is reported as NotRun and never run: fail closed, because
    /// running a test whose state is unknown is how a pending test used to come back as passed.
    let executeReflected
      (cache: ReflectionCache)
      (rft: ReflectedFlatTest)
      (ct: CancellationToken)
      : Async<TestResult> =
      match rft.Focus with
      | Result.Error why ->
        Log.warn "[LiveTesting] not running an Expecto test whose focus state could not be read: %s" (ExpectoFocusUnreadable.describe why)
        async { return TestResult.NotRun }
      | Result.Ok flat ->
        match ExpectoDisposition.decide flat.State rft.Scope with
        | ExpectoDisposition.SkipIt cause -> async { return TestResult.Skipped (ExpectoSkipCause.reason cause) }
        | ExpectoDisposition.RunIt -> runReflectedBody cache rft ct

    /// What actually went wrong when reading a test binding threw: reflection wraps whatever the getter (a
    /// module's static initializer, here) raised in a TargetInvocationException whose own message says
    /// nothing, so a log that printed only that left "zero tests" with no reason.
    let describeBindingFailure (ex: exn) : string =
      let rec root (e: exn) =
        match e with
        | :? TargetInvocationException as wrapped when not (isNull wrapped.InnerException) -> root wrapped.InnerException
        | _ -> e
      let cause = root ex
      sprintf "%s: %s\n%s" (cause.GetType().Name) cause.Message (cause.StackTrace |> Option.ofObj |> Option.defaultValue "")

    /// Read one flattened test's state and focus from Expecto. Anything missing or unrecognised is an Error
    /// that says what, because the caller must not run a test whose state it could not read.
    let private readFocus (cache: ReflectionCache) (flatTest: obj) : Result<ExpectoFlatFocus, ExpectoFocusUnreadable> =
      match box cache.FlatTestStateProp, box cache.FlatTestFocusOnProp with
      | null, _ -> Result.Error ExpectoFocusUnreadable.NoStateProperty
      | _, null -> Result.Error ExpectoFocusUnreadable.NoFocusOnProperty
      | _ ->
        try
          match cache.FlatTestStateProp.GetValue(flatTest), cache.FlatTestFocusOnProp.GetValue(flatTest) with
          | null, _ -> Result.Error ExpectoFocusUnreadable.StateWasNull
          | stateValue, (:? bool as focusOn) ->
            let case, _ = Microsoft.FSharp.Reflection.FSharpValue.GetUnionFields(stateValue, stateValue.GetType())
            ExpectoFocusState.tryParse case.Name
            |> Result.map (fun state ->
              { State = state
                TreeFocus =
                  match focusOn with
                  | true -> ExpectoFocusScope.SomeFocused
                  | false -> ExpectoFocusScope.NoFocusedTests })
          | _ -> Result.Error ExpectoFocusUnreadable.FocusOnNotBool
        with ex ->
          Result.Error (ExpectoFocusUnreadable.ReadThrew ex.Message)

    /// Flatten each named Expecto test value into FullName → ReflectedFlatTest. A binding whose value cannot
    /// be read or flattened is logged and contributes nothing. This is the seam buildLookup runs through, so
    /// a caller holding Expecto `Test` values (a test, the REPL) needs no assembly to scan.
    ///
    /// Focus is read across all the bindings before any test is stamped: Expecto builds one tree from every
    /// [<Tests>] value, so a focused test in one binding makes the unfocused tests in every other binding
    /// skipped. A binding that holds no test at all (an empty focused list) has nothing to read it from.
    let lookupFromBindings
      (cache: ReflectionCache)
      (bindings: (string * (unit -> obj)) list)
      : Map<string, ReflectedFlatTest> =
      let flattened =
        bindings
        |> List.toArray
        |> Array.collect (fun (propertyFullName, readValue) ->
          try
            let testValue = readValue ()
            let flatTests = cache.ToTestCodeList.Invoke(null, [|testValue|])
            let enumerable = flatTests :?> System.Collections.IEnumerable
            [ for ft in enumerable do
                let name = cache.FlatTestNameProp.GetValue(ft) :?> string list
                let testCode = cache.FlatTestTestProp.GetValue(ft)
                let tag = cache.TestCodeTagProp.GetValue(testCode) :?> int
                let testPath = name |> String.concat "/"
                let fullName = sprintf "%s/%s" propertyFullName testPath
                yield fullName, testCode, tag, readFocus cache ft ]
            |> List.toArray
          with ex ->
            Log.warn "[LiveTesting] buildLookup binding %s failed: %s" propertyFullName (describeBindingFailure ex)
            [||])
      let scope =
        flattened
        |> Array.choose (fun (_, _, _, focus) ->
          match focus with
          | Result.Ok flat -> Some flat
          | Result.Error _ -> None)
        |> ExpectoFocusScope.ofFlats
      flattened
      |> Array.map (fun (fullName, testCode, tag, focus) ->
        fullName, { TestCodeObj = testCode; Tag = tag; Focus = focus; Scope = scope })
      |> Map.ofArray

    /// Build a lookup from FullName → ReflectedFlatTest for leaf-level execution.
    let buildLookup (cache: ReflectionCache) (asm: Assembly) : Map<string, ReflectedFlatTest> =
      try
        AttributeDiscovery.exportedTypesForDiscovery asm
        |> Array.collect (fun t ->
          getTestBindings cache t
          |> Array.map (fun binding ->
            sprintf "%s.%s" (AttributeDiscovery.normalizeTypeFullName t.FullName) binding.Name, binding.ReadValue))
        |> Array.toList
        |> lookupFromBindings cache
      with ex ->
        Log.warn "[LiveTesting] buildLookup assembly scan failed for %s: %s\n%s" asm.FullName ex.Message (ex.StackTrace |> Option.ofObj |> Option.defaultValue "")
        Instrumentation.liveTestingAssemblyLoadErrors.Add(1L)
        Map.empty

    /// Discover individual leaf-level tests from all public Expecto test bindings.
    let discoverLeafTests (cache: ReflectionCache) (asm: Assembly) : TestCase list =
      try
        AttributeDiscovery.exportedTypesForDiscovery asm
        |> Array.collect (fun t ->
          getTestBindings cache t
          |> Array.collect (fun binding ->
            try
              let testValue = binding.ReadValue ()
              let propertyFullName = sprintf "%s.%s" (AttributeDiscovery.normalizeTypeFullName t.FullName) binding.Name
              let flatTests = cache.ToTestCodeList.Invoke(null, [|testValue|])
              let enumerable = flatTests :?> System.Collections.IEnumerable
              [ for ft in enumerable do
                  let name = cache.FlatTestNameProp.GetValue(ft) :?> string list
                  let testPath = name |> String.concat "/"
                  let fullName = sprintf "%s/%s" propertyFullName testPath
                  let displayName = name |> List.last
                  yield { Id = TestId.create fullName TestFramework.Expecto
                          FullName = fullName
                          DisplayName = displayName
                          NamePath = name
                          Origin = TestOrigin.ReflectionOnly
                          Labels = []
                          Framework = TestFramework.Expecto
                          Category =
                            fst (LiveTestingCategories.categoryOf
                                   { ListLabels = List.truncate (max 0 (name.Length - 1)) name
                                     FilePath = ""
                                     Body = "" }) } ]
              |> List.toArray
            with ex ->
              Log.warn "[LiveTesting] discoverLeafTests binding %s.%s failed: %s" t.FullName binding.Name (describeBindingFailure ex)
              [||]))
        |> Array.toList
      with
      // Mirrors buildLookup's own outer catch just above (and ReflectionDiscovery.exportedTypes's own fix
      // for the exact same failure mode one layer down): an assembly-level scan failure is not "this
      // assembly has no tests" — it is "discovery could not run", and a caller reading an empty list has
      // no way to tell the two apart. A broad catch, not just the three exception types this used to
      // handle, because GetExportedTypes() can also propagate a bare FileNotFoundException/
      // FileLoadException/BadImageFormatException directly (live-verified: that happens for a single
      // unresolvable type, where .NET skips the ReflectionTypeLoadException wrapper it only uses for a
      // PARTIAL failure) — those were not being silently swallowed before this fix, they were entirely
      // uncaught.
      | ex ->
        Log.warn "[LiveTesting] discoverLeafTests assembly scan failed for %s: %s\n%s" asm.FullName ex.Message (ex.StackTrace |> Option.ofObj |> Option.defaultValue "")
        Instrumentation.liveTestingAssemblyLoadErrors.Add(1L)
        []

  let expecto : TestExecutor =
    TestExecutor.Custom {
      Description = {
        Name = TestProviderCatalog.expecto.Framework
        AssemblyMarker = TestProviderCatalog.expecto.AssemblyMarkers.Head
      }
      Discover = fun asm ->
        let sw = Stopwatch.StartNew()
        let result =
          match ExpectoExecutor.tryBuildCache asm with
          | Some cache ->
            let lookup = ExpectoExecutor.buildLookup cache asm
            let tests = ExpectoExecutor.discoverLeafTests cache asm
            { Tests = tests
              RunTest = fun testCase ->
                async {
                  let! ct = Async.CancellationToken
                  match Map.tryFind testCase.FullName lookup with
                  | Some rft -> return! ExpectoExecutor.executeReflected cache rft ct
                  | None -> return TestResult.NotRun
                } }
          | None ->
            { Tests = []; RunTest = fun _ -> async { return TestResult.NotRun } }
        sw.Stop()
        Instrumentation.liveTestingDiscoveryMs.Record(sw.Elapsed.TotalMilliseconds)
        result
    }

  let builtIn = [ xunit; xunitV3; nunit; mstest; tunit; expecto ]

  let descriptions : ProviderDescription list =
    builtIn |> List.map TestExecutor.description

// --- Test orchestration ---

module TestOrchestrator =

  /// Discovery result with composed RunTest from all executors
  type DiscoverAllResult = {
    Tests: TestCase list
    RunTest: TestCase -> Async<TestResult>
  }

  /// One test per id: of the tests that share an id, the last one found. A test evaluated again in an FSI session lands in a new
  /// `FSI_NNNN` container and the session's assembly keeps every container, so a scan finds the same test once per evaluation,
  /// each with the id its name gives it. The runner already resolves an id to the last copy (the map below is built last
  /// wins) and the daemon merges by id, so the earlier copies say nothing, but they were sent across the process boundary on
  /// every evaluation: after 35 saves, 385 entries for 11 tests, 89% of the reply. Keeping the last keeps the list in step
  /// with what the runner runs.
  let distinctKeepingLast (tests: TestCase list) : TestCase list =
    tests |> List.rev |> List.distinctBy (fun test -> test.Id) |> List.rev

  let discoverAll
    (executors: TestExecutor list)
    (asm: Assembly)
    : DiscoverAllResult =
    // Custom executors: discovery + execution bundled together
    let customResults =
      executors
      |> List.choose (fun executor ->
        match executor with
        | TestExecutor.Custom ce ->
          let dr = ce.Discover asm
          Some (ce.Description.Name, dr)
        | _ -> None)

    // Attribute-based: discover with runner closures retained.
    // Each MethodInfo is captured via partial application — never stored on TestCase.
    // [<Property>] (FsCheck.Xunit) is assigned TestCategory.Property; all others get Unit.
    let attrMethodCategory (mi: MethodInfo) : TestCategory =
      let isProperty =
        mi.GetCustomAttributes(true)
        |> Array.exists (fun attr ->
          let n = attr.GetType().Name
          n = "PropertyAttribute" || n = "Property")
      match isProperty with
      | true -> TestCategory.Property
      | false -> TestCategory.Unit
    let attrDiscoveries =
      executors
      |> List.collect (fun executor ->
        match executor with
        | TestExecutor.AttributeBased ae ->
          AttributeDiscovery.discoverWithRunner ae attrMethodCategory asm
        | _ -> [])

    let attrTests = attrDiscoveries |> List.map fst
    // Keyed by TestId — each attr test needs its own runner closure
    let attrRunMap =
      attrDiscoveries
      |> List.map (fun (tc, runner) -> TestId.value tc.Id, runner)
      |> Map.ofList

    let allTests =
      (customResults |> List.collect (fun (_, dr) -> dr.Tests))
      @ attrTests

    // Custom executors keyed by framework (their RunTest has internal dispatch)
    let customRunMap =
      customResults
      |> List.map (fun (fw, dr) -> fw, dr.RunTest)
      |> Map.ofList

    { Tests = distinctKeepingLast allTests
      RunTest = fun testCase ->
        match Map.tryFind testCase.Framework customRunMap with
        | Some runTest -> runTest testCase
        | None ->
          match Map.tryFind (TestId.value testCase.Id) attrRunMap with
          | Some runner -> runner
          | None -> async { return TestResult.NotRun } }

  /// Thread-safe stdout capture: a single TextWriter installed on Console.Out
  /// that routes writes to the current thread's capture StringWriter (if any).
  /// Falls through to the original writer when no capture is active.
  [<Sealed>]
  type private ThreadLocalCapture(original: IO.TextWriter) =
    inherit IO.TextWriter()
    let captures = new Threading.ThreadLocal<IO.StringWriter option>(fun () -> None)
    member _.SetCapture(sw: IO.StringWriter) = captures.Value <- Some sw
    member _.ClearCapture() =
      let sw = captures.Value
      captures.Value <- None
      sw
    override _.Encoding = original.Encoding
    override _.Write(c: char) =
      match captures.Value with
      | Some sw -> sw.Write(c)
      | None -> original.Write(c)
    override _.Write(s: string) =
      match captures.Value with
      | Some sw -> sw.Write(s)
      | None -> original.Write(s)
    override _.WriteLine(s: string) =
      match captures.Value with
      | Some sw -> sw.WriteLine(s)
      | None -> original.WriteLine(s)
    override _.Flush() = original.Flush()

  let private threadCapture =
    let tc = new ThreadLocalCapture(Console.Out)
    Console.SetOut(tc)
    tc

  let executeOneWithin
    (perTestTimeout: TimeSpan)
    (runTest: TestCase -> Async<TestResult>)
    (testCase: TestCase)
    : Async<TestRunResult> =
    async {
      let activity = LiveTestingInstrumentation.activitySource.StartActivity("live_testing.test.execute")
      match isNull activity with
      | false ->
        activity.SetTag("test.id", testCase.Id) |> ignore
        activity.SetTag("test.name", testCase.DisplayName) |> ignore
        activity.SetTag("test.framework", testCase.Framework) |> ignore
      | true -> ()
      let sw = Stopwatch.StartNew()
      let stdoutCapture = new IO.StringWriter()
      // Install per-thread capture — no global SetOut calls needed
      threadCapture.SetCapture(stdoutCapture)
      let! result =
        async {
          try
            use cts = new Threading.CancellationTokenSource()
            let testTask = Async.StartAsTask(runTest testCase, cancellationToken = cts.Token)
            let timeoutTask = Threading.Tasks.Task.Delay(perTestTimeout)
            let! winner = Threading.Tasks.Task.WhenAny(testTask, timeoutTask) |> Async.AwaitTask
            match Object.ReferenceEquals(winner, timeoutTask) with
            | true ->
              cts.Cancel()
              sw.Stop()
              return TestResult.Failed (TestFailure.TimedOut perTestTimeout, sw.Elapsed)
            | false ->
              return! testTask |> Async.AwaitTask
          with
          // A test that outlives the timeout failed by timing out (above); a cancelled one never reported. Neither is a skip.
          | :? OperationCanceledException -> return TestResult.NoResult NoResultReason.RunCancelled
          | :? AggregateException as ae when (ae.InnerException :? OperationCanceledException) ->
            return TestResult.NoResult NoResultReason.RunCancelled
          | ex ->
            sw.Stop()
            return TestResult.Failed(
              TestFailure.ExceptionThrown(
                ex.Message,
                ex.StackTrace |> Option.ofObj |> Option.defaultValue ""),
              sw.Elapsed)
        }
      threadCapture.ClearCapture() |> ignore
      sw.Stop()
      let durationMs = sw.Elapsed.TotalMilliseconds
      LiveTestingInstrumentation.perTestDurationMs.Record(durationMs)
      LiveTestingInstrumentation.testsCompleted.Add(1L)
      let resultKind =
        match result with
        | TestResult.Passed _ ->
          LiveTestingInstrumentation.testsPassed.Add(1L)
          "passed"
        | TestResult.Failed (TestFailure.TimedOut _, _) ->
          LiveTestingInstrumentation.testsTimedOut.Add(1L)
          "timed_out"
        | TestResult.Failed _ ->
          LiveTestingInstrumentation.testsFailed.Add(1L)
          "failed"
        | TestResult.Skipped _ -> "skipped"
        | TestResult.NotRun -> "not_run"
        | TestResult.NoResult _ -> "no_result"
      match isNull activity with
      | false ->
        activity.SetTag("test.result", resultKind) |> ignore
        activity.SetTag("test.duration_ms", durationMs) |> ignore
        match result with
        | TestResult.Failed (failure, _) ->
          activity.SetTag("error", true) |> ignore
          activity.SetTag("error.message", sprintf "%A" failure) |> ignore
          activity.SetStatus(ActivityStatusCode.Error, sprintf "%A" failure) |> ignore
        | _ -> ()
        activity.Stop()
        activity.Dispose()
      | true -> ()
      let captured = stdoutCapture.ToString()
      let output =
        match String.IsNullOrWhiteSpace captured with
        | true -> None
        | false -> Some (captured.TrimEnd())
      return {
        TestId = testCase.Id
        TestName = testCase.DisplayName
        Result = result
        Timestamp = DateTimeOffset.UtcNow
        Output = output
      }
    }

  let executeOne runTest testCase = executeOneWithin (Timeouts.perTestDefault ()) runTest testCase

  /// Run `tests` in chunks of `maxParallelism`, calling `onResult` as each one finishes. The run has no deadline of its own: a
  /// hung test is bounded by the per-test timeout in `executeOne`, and a caller that wants a run ended cancels `ct`. The worker
  /// cancels it through `RunStall.watch` when no test has reported for a stall window, which names the tests that did not.
  /// (It used to cancel itself `Timeouts.globalTestRun` after it started, so a run that was still reporting was cut.)
  let executeFiltered
    (runTest: TestCase -> Async<TestResult>)
    (onResult: TestRunResult -> unit)
    (maxParallelism: int)
    (tests: TestCase array)
    (ct: Threading.CancellationToken)
    : Async<unit> =
    async {
      let totalSw = Stopwatch.StartNew()
      let totalChunks = (tests.Length + maxParallelism - 1) / maxParallelism
      let mutable chunkIndex = 0
      // Process in chunks to avoid scheduling all tests to ThreadPool at once
      let chunkSize = maxParallelism
      for chunkStart in 0 .. chunkSize .. tests.Length - 1 do
        ct.ThrowIfCancellationRequested()
        let chunkEnd = min (chunkStart + chunkSize) tests.Length
        let chunk = tests.[chunkStart .. chunkEnd - 1]
        let chunkActivity = LiveTestingInstrumentation.activitySource.StartActivity("live_testing.chunk")
        match isNull chunkActivity with
        | false ->
          chunkActivity.SetTag("chunk.index", chunkIndex) |> ignore
          chunkActivity.SetTag("chunk.size", chunk.Length) |> ignore
          chunkActivity.SetTag("chunk.total", totalChunks) |> ignore
        | true -> ()
        let chunkSw = Stopwatch.StartNew()
        let! _ =
          chunk
          |> Array.map (fun tc ->
            async {
              let! result = executeOne runTest tc
              onResult result
            })
          |> Async.Parallel
        chunkSw.Stop()
        LiveTestingInstrumentation.chunkDurationMs.Record(chunkSw.Elapsed.TotalMilliseconds)
        LiveTestingInstrumentation.chunksCompleted.Add(1L)
        match isNull chunkActivity with
        | false ->
          chunkActivity.SetTag("chunk.duration_ms", chunkSw.Elapsed.TotalMilliseconds) |> ignore
          chunkActivity.Stop()
          chunkActivity.Dispose()
        | true -> ()
        chunkIndex <- chunkIndex + 1
      totalSw.Stop()
      LiveTestingInstrumentation.executionHistogram.Record(totalSw.Elapsed.TotalMilliseconds)
    }

// --- Hot-reload integration hook ---

/// Pure data returned by the live testing hook after a hot reload.
/// The Elm loop dispatches this as events (ProvidersDetected, TestsDiscovered, etc.)
/// RunTest is the composed execution function from all discoverers.
type LiveTestHookResult = {
  DetectedProviders: ProviderDescription list
  DiscoveredTests: TestCase array
  AffectedTestIds: TestId array
  /// The dotted qualified names of the symbols this reload changed (from the
  /// hot-reload middleware's `Method.FullName`). Carried so the daemon can
  /// AUGMENT the name-matched AffectedTestIds with the live FCS symbol-use
  /// graph (TestDependencyGraph) — catching cross-module tests that USE a
  /// changed symbol but share no name with it, which name-matching alone
  /// misses (roast-7 §4 follow-up).
  ChangedSymbolNames: string list
  RunTest: TestCase -> Async<TestResult>
}

module LiveTestHookResult =
  let noOp : TestCase -> Async<TestResult> =
    fun _ -> async { return TestResult.NotRun }
  let empty = {
    DetectedProviders = []
    DiscoveredTests = [||]
    AffectedTestIds = [||]
    ChangedSymbolNames = []
    RunTest = noOp
  }

/// Serializable subset of LiveTestHookResult for cross-process transport.
/// RunTest is a closure and cannot cross process boundaries.
type LiveTestHookResultDto = {
  DetectedProviders: ProviderDescription list
  DiscoveredTests: TestCase array
  AffectedTestIds: TestId array
  ChangedSymbolNames: string array
}

module LiveTestHookResultDto =
  let fromResult (r: LiveTestHookResult) : LiveTestHookResultDto =
    { DetectedProviders = r.DetectedProviders
      DiscoveredTests = r.DiscoveredTests
      AffectedTestIds = r.AffectedTestIds
      ChangedSymbolNames = r.ChangedSymbolNames |> List.toArray }

module LiveTestingHook =

  /// Detect which providers apply to an assembly by checking referenced assemblies.
  let detectProviders
    (executors: TestExecutor list)
    (asm: Assembly)
    : ProviderDescription list =
    let referencedNames =
      try
        asm.GetReferencedAssemblies()
        |> Array.map (fun a -> a.Name)
        |> Set.ofArray
      with ex ->
        Log.warn "[LiveTesting] GetReferencedAssemblies failed for %s: %s" (asm.GetName().Name) ex.Message
        Set.empty
    executors
    |> List.choose (fun executor ->
      match executor with
      | TestExecutor.AttributeBased ae ->
        match referencedNames.Contains ae.Description.AssemblyMarker with
        | true -> Some (ProviderDescription.AttributeBased ae.Description)
        | false -> None
      | TestExecutor.Custom ce ->
        match referencedNames.Contains ce.Description.AssemblyMarker with
        | true -> Some (ProviderDescription.Custom ce.Description)
        | false -> None)

  /// Discover all tests in an assembly using matching executors.
  /// Returns tests and a composed RunTest function.
  let discoverTests
    (executors: TestExecutor list)
    (asm: Assembly)
    : TestOrchestrator.DiscoverAllResult =
    let referencedNames =
      try
        asm.GetReferencedAssemblies()
        |> Array.map (fun a -> a.Name)
        |> Set.ofArray
      with ex ->
        Log.warn "[LiveTesting] GetReferencedAssemblies failed for %s: %s" (asm.GetName().Name) ex.Message
        Set.empty
    let matchingExecutors =
      executors
      |> List.filter (fun executor ->
        match executor with
        | TestExecutor.AttributeBased ae ->
          referencedNames.Contains ae.Description.AssemblyMarker
        | TestExecutor.Custom ce ->
          referencedNames.Contains ce.Description.AssemblyMarker)
    TestOrchestrator.discoverAll matchingExecutors asm

  /// Returns ALL discovered test IDs. Used by explicit "run all" triggers
  /// and as conservative fallback when no specific match is found.
  let findAllTestIds (discoveredTests: TestCase array) : TestId array =
    discoveredTests |> Array.map (fun t -> t.Id)

  /// Split a dotted qualified name into its non-empty segments, e.g.
  /// "MyModule.Tests.test_add" -> ["MyModule"; "Tests"; "test_add"].
  let private qualifiedSegments (qualifiedName: string) : string list =
    qualifiedName.Split('.')
    |> Array.filter (fun s -> s <> "")
    |> Array.toList

  /// The declaring container of a qualified name — every segment except the
  /// last (leaf member) one, e.g. "MyModule.Tests.test_add" -> ["MyModule"; "Tests"].
  let private container (segs: string list) : string list =
    match segs with
    | [] -> []
    | _ -> segs |> List.take (segs.Length - 1)

  /// True when `updatedSymbol` and `testFullName` name the same symbol
  /// identity on whole dot-segment boundaries — never on raw substring
  /// containment. Matches when:
  ///  - the two qualified names are identical, or
  ///  - `updatedSymbol` is a dotted SUFFIX of the test's qualified name
  ///    (a changed leaf method/type, e.g. "Tests.test_add" or "test_add",
  ///    affects the test declared under it), or
  ///  - `updatedSymbol` is a dotted PREFIX of the test's qualified name
  ///    (a changed module/class, e.g. "MyModule.Tests", affects every test
  ///    beneath it), or
  ///  - the test's qualified name is a dotted PREFIX of `updatedSymbol`
  ///    (a changed symbol nested inside the test itself, e.g. a local
  ///    helper closure, affects that exact test), or
  ///  - both names share the same non-empty declaring CONTAINER (module/type)
  ///    — e.g. "MyModule.helper" and "MyModule.test1" are siblings under
  ///    "MyModule" — so a change to any member of a module affects the tests
  ///    declared in that same module.
  /// Segment-boundary anchoring is the point: "Session" no longer matches
  /// inside "SessionManager", and "Run" no longer matches inside
  /// "TestRunner" — the previous `String.Contains` heuristic matched both.
  let private qualifiedNameMatches (testFullName: string) (updatedSymbol: string) : bool =
    let testSegs = qualifiedSegments testFullName
    let updatedSegs = qualifiedSegments updatedSymbol
    match testSegs, updatedSegs with
    | [], _ | _, [] -> false
    | _ ->
      testFullName = updatedSymbol
      || (updatedSegs.Length <= testSegs.Length
          && (testSegs |> List.skip (testSegs.Length - updatedSegs.Length)) = updatedSegs)
      || (updatedSegs.Length <= testSegs.Length
          && (testSegs |> List.truncate updatedSegs.Length) = updatedSegs)
      || (testSegs.Length <= updatedSegs.Length
          && (updatedSegs |> List.truncate testSegs.Length) = testSegs)
      || (let testContainer = container testSegs
          not (List.isEmpty testContainer) && testContainer = container updatedSegs)

  /// Find which discovered tests are affected by updated method names.
  ///
  /// Matches on whole dotted-qualified-name segments (see
  /// `qualifiedNameMatches`) — never on raw `String.Contains`, which
  /// previously let an unrelated symbol that merely CONTAINED a test's
  /// module name as a substring (or vice versa) select tests sharing no
  /// real relationship (roast-7 §4).
  ///
  /// HONEST GAP: `updatedMethodNames` today carries Harmony's reflected
  /// `Method.FullName` values from the hot-reload middleware
  /// (SageFs.Core/Middleware/HotReloading.fs, `handleNewAsmFromRepl`, the
  /// sole production caller via `afterReload` below) — dotted-qualified
  /// reflection names, NOT the compiler's own symbol-use table. The richer
  /// input roast-7 §4 points at — the FCS `WorkerSymbolRef`/`SymbolReference`
  /// data already produced by `GetAllUsesOfAllSymbolsInFile`
  /// (SageFs.Core/Features/Diagnostics.fs:88, SageFs.Core/WorkerProtocol.fs:289)
  /// and already consumed by the separate `TestDependencyGraph`
  /// exact-symbol-map machinery (SageFs.Core/Features/LiveTestingTypes.fs:3712+,
  /// `TestDependencyGraph.findAffected`) — is not threaded to this call site.
  /// Wiring that would mean changing `HotReloading.fs`'s call into
  /// `afterReload` to pass real FCS symbol-use data (or routing affected-set
  /// selection through `TestDependencyGraph.findAffected` instead of this
  /// function), which is outside this change's owned files. This function is
  /// qualified-name-correct for whatever symbol names it is given today; it
  /// does not fabricate a connection to data that isn't actually wired.
  ///
  /// Empty updatedMethodNames means nothing changed — returns empty.
  /// Conservative fallback: when methods changed but none match by
  /// qualified name, run ALL discovered tests rather than silently skipping them.
  let findAffectedTests
    (discoveredTests: TestCase array)
    (updatedMethodNames: string list)
    : TestId array =
    match List.isEmpty updatedMethodNames with
    | true -> Array.empty
    | false ->
      let matched =
        discoveredTests
        |> Array.filter (fun tc ->
          updatedMethodNames
          |> List.exists (qualifiedNameMatches tc.FullName))
        |> Array.map (fun t -> t.Id)
      match Array.isEmpty matched with
      | true ->
        LiveTestingInstrumentation.depGraphFallbackTotal.Add(1L)
        findAllTestIds discoveredTests
      | false ->
        LiveTestingInstrumentation.depGraphMatchTotal.Add(1L)
        matched

  /// Main hook: given executors and a freshly loaded assembly,
  /// produce the full result for the Elm loop.
  let afterReload
    (executors: TestExecutor list)
    (asm: Assembly)
    (updatedMethodNames: string list)
    : LiveTestHookResult =
    let providers = detectProviders executors asm
    let discovery = discoverTests executors asm
    let tests = discovery.Tests |> Array.ofList
    let affected = findAffectedTests tests updatedMethodNames
    { DetectedProviders = providers
      DiscoveredTests = tests
      AffectedTestIds = affected
      ChangedSymbolNames = updatedMethodNames
      RunTest = discovery.RunTest }

  /// AUGMENT a name-matched affected-test set with the live FCS symbol-use
  /// graph: union the name-matched ids with every test the graph says
  /// (transitively) USES one of the changed symbols. This is the roast-7 §4
  /// follow-up — name matching alone misses a test in module B that calls a
  /// changed function in module A. FAIL-SAFE BY CONSTRUCTION: the result is a
  /// superset of `nameMatched`, so it can only ADD correct, evidence-based
  /// tests, never DROP one (an under-selected suite would hide a real failure
  /// as a false green — the outcome that must be impossible). When the graph
  /// has no entry for a changed symbol (e.g. names don't line up, or the FCS
  /// cycle hasn't populated it yet) it adds nothing — neutral, never wrong.
  let augmentAffectedWithGraph
    (nameMatched: TestId array)
    (changedSymbolNames: string list)
    (graph: TestDependencyGraph)
    : TestId array =
    match changedSymbolNames with
    | [] -> nameMatched
    | _ ->
      Array.append nameMatched (TestDependencyGraph.findAffected changedSymbolNames graph)
      |> Array.distinct

// --- Cancellation chaining for stale work ---

/// Manages CancellationTokenSource chaining for stale work cancellation.
/// Each `next()` cancels the previous CTS and returns a fresh one.
type CancellationChain() =
  let mutable current: System.Threading.CancellationTokenSource option = None

  member _.next() =
    match current with
    | Some cts ->
      cts.Cancel()
      // Don't dispose here — mid-flight async code may still reference the token.
      // Let GC collect cancelled CTS instances. dispose() handles orderly shutdown.
    | None -> ()
    let fresh = new System.Threading.CancellationTokenSource()
    current <- Some fresh
    fresh.Token

  member _.currentToken =
    match current with
    | Some cts -> cts.Token
    | None -> System.Threading.CancellationToken.None

  member _.dispose() =
    match current with
    | Some cts ->
      cts.Cancel()
      cts.Dispose()
      current <- None
    | None -> ()

  interface IDisposable with
    member this.Dispose() = this.dispose()

type RebuildCancellationRegistry() =
  let gate = obj()
  let currentBySession = System.Collections.Generic.Dictionary<string, int64>()
  let tokensByIdentity =
    System.Collections.Generic.Dictionary<string * int64, System.Threading.CancellationTokenSource>()

  let sessionKey targetSession =
    targetSession |> Option.defaultValue ""

  member _.start(targetSession: string option, generation: int64) =
    lock gate (fun () ->
      let key = sessionKey targetSession
      match currentBySession.TryGetValue key with
      | true, previousGeneration ->
          match tokensByIdentity.TryGetValue((key, previousGeneration)) with
          | true, previousCts ->
              previousCts.Cancel()
          | _ ->
              ()
      | _ ->
          ()

      let fresh = new System.Threading.CancellationTokenSource()
      currentBySession.[key] <- generation
      tokensByIdentity.[(key, generation)] <- fresh
      fresh.Token)

  member _.cancel(targetSession: string option, generation: int64) =
    lock gate (fun () ->
      let key = sessionKey targetSession
      match tokensByIdentity.TryGetValue((key, generation)) with
      | true, cts ->
          cts.Cancel()
          true
      | _ ->
          false)

  member _.complete(targetSession: string option, generation: int64) =
    lock gate (fun () ->
      let key = sessionKey targetSession
      match tokensByIdentity.TryGetValue((key, generation)) with
      | true, cts ->
          tokensByIdentity.Remove((key, generation)) |> ignore
          match currentBySession.TryGetValue key with
          | true, currentGeneration when currentGeneration = generation ->
              currentBySession.Remove key |> ignore
          | _ ->
              ()
          cts.Dispose()
      | _ ->
          ())

  member _.dispose() =
    lock gate (fun () ->
      for KeyValue(_, cts) in tokensByIdentity do
        cts.Cancel()
        cts.Dispose()
      tokensByIdentity.Clear()
      currentBySession.Clear())

  interface System.IDisposable with
    member this.Dispose() = this.dispose()

/// Manages cancellation tokens for each test cycle stage.
type TestCycleCancellation = {
  Discovery: CancellationChain
  TreeSitter: CancellationChain
  Fcs: CancellationChain
  TestRun: CancellationChain
  Rebuild: RebuildCancellationRegistry
}

module TestCycleCancellation =
  let create () = {
    Discovery = new CancellationChain()
    TreeSitter = new CancellationChain()
    Fcs = new CancellationChain()
    TestRun = new CancellationChain()
    Rebuild = new RebuildCancellationRegistry()
  }

  /// Cancel previous work and get a fresh token for the specified effect.
  let tokenForEffect (effect: TestCycleEffect) (pc: TestCycleCancellation) : System.Threading.CancellationToken =
    match effect with
    | TestCycleEffect.RequestInitialDiscovery -> pc.Discovery.next()
    | TestCycleEffect.ParseTreeSitter _ -> pc.TreeSitter.next()
    | TestCycleEffect.RequestFcsTypeCheck _ -> pc.Fcs.next()
    | TestCycleEffect.RunAffectedTests _ -> pc.TestRun.next()
    | TestCycleEffect.RunRequestedTests _ -> pc.TestRun.next()
    // Brief 4 (live-testing-asyoutype-plan.md): the eval-then-affected path
    // still ends in a test run superseding any prior one — same cancellation
    // chain as RunAffectedTests.
    | TestCycleEffect.EvalBufferThenRunAffected _ -> pc.TestRun.next()
    | TestCycleEffect.CancelRebuild (sessionId, generation) ->
        pc.Rebuild.cancel(sessionId, generation) |> ignore
        System.Threading.CancellationToken.None
    | TestCycleEffect.RequestRebuild (generation, req) ->
        pc.Rebuild.start(req.SessionId, generation)
    | TestCycleEffect.RegisterFileWatcher _ -> System.Threading.CancellationToken.None
    | TestCycleEffect.DisposeFileWatcher _ -> System.Threading.CancellationToken.None

  let dispose (pc: TestCycleCancellation) =
    pc.Discovery.dispose()
    pc.TreeSitter.dispose()
    pc.Fcs.dispose()
    pc.TestRun.dispose()
    pc.Rebuild.dispose()
