namespace SageFs.Features.LiveTesting

open System
open System.Diagnostics
open System.Reflection

// --- Reflection-based execution ---
// Split out of LiveTestingExecutors.fs for the file-size budget; the module is unchanged.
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
        members |> List.tryHead |> Option.map (fun invoke -> try invoke () with :? TargetInvocationException -> null) |> Option.filter (fun v -> not (isNull v)))
    match fromOverride with
    | Some arb -> Some arb
    | None ->
      try
        let arbMapType = fsCheck.GetType("FsCheck.FSharp.ArbMap")
        let defaults = arbMapType.GetProperty("defaults", BindingFlags.Public ||| BindingFlags.Static).GetValue null
        let arbFor = fsCheck.GetType("FsCheck.IArbMap").GetMethod("ArbFor", [| typeof<Type> |])
        arbFor.Invoke(defaults, [| box paramType |]) |> Some
      with :? TargetInvocationException | :? NullReferenceException | :? ArgumentException -> None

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
                with :? TargetInvocationException | :? InvalidCastException -> [||]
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

