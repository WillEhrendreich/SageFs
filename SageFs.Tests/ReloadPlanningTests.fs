module SageFs.Tests.ReloadPlanningTests

open Expecto
open Expecto.Flip
open FsCheck
open FsCheck.FSharp
open SageFs.Features.ReloadPlanning

type private Outcome = SageFs.Features.ReloadOutcome.ReloadOutcome

let private baselineSource = """// header comment
module Demo.Web.Program

open System

type TodoItem = { Id: int; Text: string }

let mutable todos: TodoItem list = []

let render (items: TodoItem list) =
  sprintf "%d remaining" items.Length

let getHome : string = "home"

[<EntryPoint>]
let main args =
  0
"""

let private declsOf (source: string) =
  match extractDecls source with
  | Ok decls -> decls
  | Error reason -> failtestf "extractDecls failed: %s" reason

/// Line endings in the fixture follow the checkout (CRLF on Windows), while
/// edit targets are written with "\n" — compare and edit in LF so an edit can
/// never silently miss (the planner itself is line-ending agnostic).
let private lf (text: string) = text.Replace("\r\n", "\n")

let private replace (oldText: string) (newText: string) (source: string) =
  let source, oldText, newText = lf source, lf oldText, lf newText
  match source.Contains oldText with
  | true -> source.Replace(oldText, newText)
  | false -> failtestf "fixture edit target not found: %s" oldText

let private plan (edited: string) =
  planReload (declsOf baselineSource) (declsOf edited)

let private patchedNames (p: ReloadPlan) =
  match p with
  | ReloadPlan.PatchFunctions fs -> fs |> List.map _.Name
  | ReloadPlan.PatchKeepingState (fs, first, rest) -> failtestf "expected a plain patch, got %A keeping %A" (fs |> List.map _.Name) (first :: rest)
  | ReloadPlan.RestartRequired (first, rest) -> failtestf "expected a patch, got restart %A" (first :: rest)

let private restartChanges (p: ReloadPlan) =
  match p with
  | ReloadPlan.RestartRequired (first, rest) -> first :: rest
  | ReloadPlan.PatchFunctions fs -> failtestf "expected a restart, got patch %A" (fs |> List.map _.Name)
  | ReloadPlan.PatchKeepingState (fs, first, rest) -> failtestf "expected a restart, got patch %A keeping %A" (fs |> List.map _.Name) (first :: rest)

[<Tests>]
let extractDeclsTests =
  testList "ReloadPlanning extractDecls" [
    testCase "WHY — ReloadPlanning.extractDecls — reads the module path and each declaration's kind because the reload decision is made per declaration" <| fun _ ->
      let decls = declsOf baselineSource
      decls.ModulePath |> Expect.equal "file-level module path" [ "Demo"; "Web"; "Program" ]
      decls.Opens |> Expect.equal "opens, for re-emitting" [ "System" ]
      decls.Decls
      |> List.map (fun d -> d.Name, d.Kind)
      |> Expect.equal "kinds in source order"
        [ "TodoItem", DeclKind.TypeDecl
          "todos", DeclKind.MutableValueDecl
          "render", DeclKind.FunctionDecl
          "getHome", DeclKind.ValueDecl
          "main", DeclKind.EntryPointDecl ]
  ]

[<Tests>]
let planReloadTests =
  testList "ReloadPlanning planReload" [
    testCase "WHY — ReloadPlanning.planReload — an unchanged file patches nothing because a save with no code change must not disturb the app" <| fun _ ->
      plan baselineSource |> patchedNames |> Expect.isEmpty "nothing to patch"

    testCase "WHY — ReloadPlanning.planReload — a comment-only edit patches nothing because comments do not change behaviour" <| fun _ ->
      plan (replace "// header comment" "// a different comment" baselineSource)
      |> patchedNames |> Expect.isEmpty "nothing to patch"

    testCase "WHY — ReloadPlanning.planReload — a function body edit patches just that function because it can be swapped in place" <| fun _ ->
      plan (replace "\"%d remaining\"" "\"%d left to do\"" baselineSource)
      |> patchedNames |> Expect.equal "only render" [ "render" ]

    testCase "WHY — ReloadPlanning.planReload — a type edit requires a restart because the running app's values have the old shape" <| fun _ ->
      plan (replace "Text: string }" "Text: string; Done: bool }" baselineSource)
      |> restartChanges |> Expect.equal "TodoItem changed" [ ReloadChange.TypeChanged "TodoItem" ]

    testCase "WHY — ReloadPlanning.planReload — a public value edit is planned as a redefinition, because only the running app knows whether it kept a copy (rule 2)" <| fun _ ->
      match plan (replace "\"home\"" "\"welcome\"" baselineSource) with
      | ReloadPlan.PatchKeepingState ([], LiveState.Redefined d, []) -> d.Name |> Expect.equal "getHome waits on the app's evidence" "getHome"
      | other -> failtestf "expected getHome to be planned as a redefinition, got %A" other

    testCase "WHY - ReloadPlanning.planReload - a function signature edit is patched in as a new method because the callers saved with it are what the running app is moved onto, and the old method stays for whatever still holds it" <| fun _ ->
      plan (replace "let render (items: TodoItem list) =" "let render (title: string) (items: TodoItem list) =" baselineSource)
      |> patchedNames |> Expect.equal "render, with its new signature" [ "render" ]

    testCase "WHY — ReloadPlanning.planReload — an entry point edit requires a restart because it only runs at startup" <| fun _ ->
      plan (replace "  0\n" "  1\n" baselineSource)
      |> restartChanges |> Expect.equal "main changed" [ ReloadChange.EntryPointChanged ]

    testCase "WHY - ReloadPlanning.planReload - removing a function leaves the running app as it was because the old one is still there for whatever holds it, and what stopped using it is saved in the same breath" <| fun _ ->
      plan (replace "let render (items: TodoItem list) =\n  sprintf \"%d remaining\" items.Length\n" "" baselineSource)
      |> patchedNames |> Expect.isEmpty "nothing to patch and nothing to restart"

    testCase "WHY - ReloadPlanning.planReload - removing the entry point still requires a restart because it only runs at startup" <| fun _ ->
      plan (replace "[<EntryPoint>]\nlet main args =\n  0\n" "" baselineSource)
      |> restartChanges |> Expect.equal "main removed" [ ReloadChange.EntryPointChanged ]

    testCase "WHY - ReloadPlanning.planReload - a new type is patched in because it is defined in FSI and the saved code that uses it is patched to call it" <| fun _ ->
      plan (baselineSource + "\ntype Extra = { Note: string }\n")
      |> patchedNames |> Expect.equal "the new type" [ "Extra" ]

    testCase "WHY - ReloadPlanning.planReload - a new value is patched in for the same reason as a new function" <| fun _ ->
      plan (baselineSource + "\nlet label = \"todo\"\n")
      |> patchedNames |> Expect.equal "the new value" [ "label" ]

    testCase "WHY - ReloadPlanning.planReload - a new bare expression still requires a restart because it runs at startup" <| fun _ ->
      plan (baselineSource + "\nprintfn \"hello\"\n")
      |> restartChanges |> Expect.equal "startup code" [ ReloadChange.StartupCodeChanged ]

    testCase "WHY — ReloadPlanning.planReload — a new function is patched in because nothing compiled references it yet" <| fun _ ->
      plan (baselineSource + "\nlet helper (x: int) = x + 1\n")
      |> patchedNames |> Expect.equal "helper added" [ "helper" ]

    testCase "WHY — ReloadPlanning.planReload — an edited initializer on a let mutable keeps the live value instead of restarting, because the app's state is data you didn't ask to lose (rule 3)" <| fun _ ->
      match plan (replace "let mutable todos: TodoItem list = []" "let mutable todos: TodoItem list = [ { Id = 1; Text = \"seed\" } ]" baselineSource) with
      | ReloadPlan.PatchKeepingState ([], LiveState.Kept d, []) -> d.Name |> Expect.equal "todos is kept" "todos"
      | other -> failtestf "expected todos to be kept with nothing else to do, got %A" other

    testCase "WHY — ReloadPlanning.planReload — a let mutable whose declared type changed restarts as retyped, because a live value of the old type can't be kept (rule 4)" <| fun _ ->
      plan (replace "let mutable todos: TodoItem list = []" "let mutable todos: string list = []" baselineSource)
      |> restartChanges
      |> Expect.equal "todos changed type" [ ReloadChange.MutableStateRetyped ("todos", "TodoItem list", "string list") ]

    testCase "WHY — ReloadPlanning.planReload — every restart reason is reported because the card must say what changed" <| fun _ ->
      baselineSource
      |> replace "Text: string }" "Text: string; Done: bool }"
      |> replace "\"home\"" "\"welcome\""
      |> plan
      |> restartChanges
      |> Expect.equal "both reasons, source order" [ ReloadChange.TypeChanged "TodoItem"; ReloadChange.ValueChanged "getHome" ]
  ]

[<Tests>]
let realSourceTests =
  testList "ReloadPlanning real sources" [
    testCase "WHY — ReloadPlanning — every Core source file with one top-level module plans against itself as a no-op because an unchanged save must never restart a running app" <| fun _ ->
      let repoRoot = RepoPaths.repoPathFull [||]
      let coreDir = System.IO.Path.Combine(repoRoot, "SageFs.Core")
      let results =
        System.IO.Directory.GetFiles(coreDir, "*.fs", System.IO.SearchOption.AllDirectories)
        |> Array.filter (fun f -> not (f.Contains "/obj/" || f.Contains "\\obj\\"))
        |> Array.map (fun f -> f, extractDecls (System.IO.File.ReadAllText f))
      let extracted =
        results |> Array.choose (fun (f, r) -> match r with Ok d -> Some (f, d) | Error _ -> None)
      extracted.Length > 50 |> Expect.isTrue (sprintf "most Core files have one top-level module (%d did)" extracted.Length)
      extracted
      |> Array.choose (fun (f, d) ->
        let file = System.IO.Path.GetFileName f
        match planReload d d with
        | ReloadPlan.PatchFunctions [] -> None
        | ReloadPlan.PatchFunctions patched -> Some (sprintf "%s patches %A" file (patched |> List.map _.Name))
        | ReloadPlan.PatchKeepingState (patched, first, rest) -> Some (sprintf "%s patches %A keeping %A" file (patched |> List.map _.Name) (first :: rest))
        | ReloadPlan.RestartRequired (first, rest) -> Some (sprintf "%s restarts %A" file (first :: rest)))
      |> Array.toList
      |> Expect.equal "files that do not plan against themselves as a no-op" []
  ]

[<Tests>]
let companionModuleTests =
  let source = "module Demo.State\n\ntype Phase = Idle | Busy\n\nmodule Phase =\n  let label (p: Phase) = string p\n"
  testList "ReloadPlanning companion modules" [
    testCase "WHY — ReloadPlanning.planReload — a type and its same-named companion module plan against themselves as a no-op because sharing a name is not a change" <| fun _ ->
      planReload (declsOf source) (declsOf source) |> patchedNames |> Expect.isEmpty "nothing to patch"

    // This used to assert a RESTART naming `ModuleChanged "Phase"`, and the
    // restart was a limitation of the emitter rather than a property of the
    // change. `CompilationContext.emitStableIdentity` flattened declarations
    // into the file's top-level module, so a function inside `module Phase =`
    // could not be re-emitted where its compiled counterpart lives
    // (`Demo.State.Phase.label`) and the only safe answer was "restart".
    //
    // It now re-emits the nested module tree with `open global.Demo.State.Phase`,
    // so the companion module's function is reachable and gets PATCHED. The
    // capability moved past what this case documented; the assertion follows it
    // rather than the emitter being held back to keep an old expectation green.
    testCase "WHY — ReloadPlanning.planReload — editing only the companion module's function patches it, because the nested-module re-emit can now reach it where the compiled copy lives" <| fun _ ->
      let edited = replace "string p" "sprintf \"%A\" p" source
      planReload (declsOf source) (declsOf edited)
      |> patchedNames |> Expect.equal "the companion module's own function" [ "label" ]
  ]

/// What a type edit and a lambda-bound value are, against REAL F# source.
///
/// Both used to read as restarts. A static member's body edit was
/// `TypeChanged`, because any text change inside a type was; and
/// `let f : a -> b = fun x -> ...` was a value, because its head takes no
/// arguments. Measured against a real host, both edits reach the running app —
/// the shape matrix's `member` and `lambda` cells served the new body — so the
/// restart was a false refusal. The negative cases pin that a REAL shape or
/// signature change still restarts: live instances were laid out by the old
/// definition, and no re-point reaches that.
[<Tests>]
let typeShapeAndLambdaTests =
  let source =
    "module Demo.Shapes\n\ntype Reply = { Body: string }\n\ntype Renderer() =\n  static member Render() : string = \"A\"\n\nlet lambdaHandler : string -> string = fun who -> \"A\" + who\n\nlet private computeEager () = \"A\"\nlet eagerHandler : unit -> string =\n  let computedAtStartup = computeEager ()\n  fun () -> computedAtStartup\n"
  let planFor find repl = planReload (declsOf source) (declsOf (replace find repl source))
  testList "ReloadPlanning type shape and lambda values" [
    testCase "WHY — ReloadPlanning.planReload — a static member's BODY edit patches its type, because the type's shape did not change" <| fun _ ->
      planFor "static member Render() : string = \"A\"" "static member Render() : string = \"B\""
      |> patchedNames |> Expect.equal "the type whose member body moved" [ "Renderer" ]

    testCase "WHY — ReloadPlanning.planReload — a static member's SIGNATURE edit still restarts, because the type's shape changed" <| fun _ ->
      planFor "static member Render() : string" "static member Render(x: int) : string"
      |> restartChanges |> Expect.equal "a shape change" [ ReloadChange.TypeChanged "Renderer" ]

    testCase "WHY — ReloadPlanning.planReload — adding a record field still restarts, because live instances have the old layout" <| fun _ ->
      planFor "type Reply = { Body: string }" "type Reply = { Body: string; Extra: int }"
      |> restartChanges |> Expect.equal "a shape change" [ ReloadChange.TypeChanged "Reply" ]

    testCase "WHY — ReloadPlanning.planReload — a value bound directly to a lambda patches, because F# compiles it to a method" <| fun _ ->
      planFor "fun who -> \"A\" + who" "fun who -> \"B\" + who"
      |> patchedNames |> Expect.equal "the lambda-bound value" [ "lambdaHandler" ]

    // The edit is inside the value's lambda, so the planner takes it as a closure patch (the value is not
    // redefined, so there is no "the value changed" to report). The patch is the value written out as a
    // function, and compiling it still needs the private function its initializer calls, which FSI can't reach.
    testCase "WHY - ReloadPlanning.planReload - a lambda edit in a value whose initializer calls a private function still restarts, because FSI can't reach the private function to compile the patch" <| fun _ ->
      planFor "  fun () -> computedAtStartup" "  fun () -> computedAtStartup + \"!\""
      |> restartChanges
      |> Expect.equal "the private function the patch can't reach"
           [ ReloadChange.UsesNonPublicMember ("eagerHandler", "computeEager") ]
  ]

[<Tests>]
let changeWordingTests =
  testList "ReloadPlanning change wording" [
    testCase "WHY — ReloadChange.describeAll — reads every reason as one sentence because the card has one line for it" <| fun _ ->
      ReloadChange.describeAll
        (ReloadChange.TypeChanged "TodoItem")
        [ ReloadChange.SignatureChanged "render"; ReloadChange.DeclarationRemoved "old"; ReloadChange.EntryPointChanged ]
      |> Expect.equal "joined in order" "type TodoItem changed; the signature of render changed; old was removed; the entry point changed"
  ]

[<Tests>]
let confirmPatchTests =
  let before = declsOf baselineSource
  let render = before.Decls |> List.find (fun d -> d.Name = "render")
  let helper =
    { render with Name = "helper"; Header = "let helper (x: int)"; Text = "let helper (x: int) = x + 1" }
  testList "ReloadPlanning confirmPatch" [
    testCase "WHY — ReloadPlanning.confirmPatch — a patched function that was detoured is applied because the running app now calls the new body" <| fun _ ->
      confirmPatch before [ render ] [ "Demo.Web.Program.render" ]
      |> Expect.equal "applied" PatchOutcome.Applied

    testCase "WHY — ReloadPlanning.confirmPatch — a new function needs no detour because nothing compiled calls it yet" <| fun _ ->
      confirmPatch before [ helper ] []
      |> Expect.equal "applied" PatchOutcome.Applied

    testCase "WHY — ReloadPlanning.confirmPatch — an existing function that was not detoured requires a restart because its compiled signature changed" <| fun _ ->
      confirmPatch before [ render ] []
      |> Expect.equal "restart for render" (PatchOutcome.RestartNeeded (ReloadChange.SignatureChanged "render", []))

    testCase "WHY — ReloadPlanning.confirmPatch — a detour of a same-suffixed method does not count because prerender is not render" <| fun _ ->
      confirmPatch before [ render ] [ "Demo.Web.Program.prerender" ]
      |> Expect.equal "restart for render" (PatchOutcome.RestartNeeded (ReloadChange.SignatureChanged "render", []))

    let resigned = { render with Header = "let render (title: string) (items: TodoItem list)"; Text = "let render (title: string) (items: TodoItem list) = title" }

    testCase "WHY - ReloadPlanning.confirmPatch - a function whose signature changed needs no detour because it is a new method, and the callers saved with it are what the app is moved onto" <| fun _ ->
      confirmPatch before [ resigned ] []
      |> Expect.equal "applied" PatchOutcome.Applied

    testCase "WHY - ReloadPlanning.confirmPatchLanding - an added function is applied and the re-pointed caller is what is watched, because only the caller has a probe" <| fun _ ->
      let caller = { render with Name = "caller"; Header = "let caller ()"; Text = "let caller () = 1" }
      let callerBefore = { before with Decls = before.Decls @ [ caller ] }
      let watched, outcome =
        confirmPatchLanding callerBefore [ helper; caller ] [ "Demo.Web.Program.caller" ] [ "Demo.Web.Program.caller" ]
      watched |> List.map _.Name |> Expect.equal "the caller" [ "caller" ]
      outcome |> Expect.equal "both applied, neither seen running yet" (Outcome.PatchPending (2, 2, []))

    testCase "WHY - ReloadPlanning.confirmPatchLanding - a save that only adds is watched with no probe, so it ends never-entered when nothing calls it" <| fun _ ->
      let watched, outcome = confirmPatchLanding before [ helper ] [] []
      watched |> List.map _.Name |> Expect.equal "the added function" [ "helper" ]
      outcome |> Expect.equal "applied, nothing has run it" (Outcome.PatchPending (1, 1, []))

    testCase "WHY - ReloadPlanning.confirmPatchLanding - a re-signed function is applied, not missed, because there was no compiled original to reach" <| fun _ ->
      let _, outcome = confirmPatchLanding before [ resigned ] [] []
      outcome |> Expect.equal "applied" (Outcome.PatchPending (1, 1, []))
  ]

[<Tests>]
let baselineIsTrustworthyTests =
  let epoch = System.DateTime(2026, 1, 1, 0, 0, 0, System.DateTimeKind.Utc)
  // How much older than the build a source file is when it was written well before it.
  let writtenBeforeBuild = TestTimeouts.sourceWrittenBeforeBuildBy
  // How much newer than the build a source file is when it was edited right after it: any
  // positive gap counts, so the smallest whole second.
  let editedAfterBuild = TestTimeouts.sourceEditedAfterBuildBy
  testList "ReloadPlanning baselineIsTrustworthy" [
    testCase "WHY — ReloadPlanning.baselineIsTrustworthy — a source file untouched since the build is a trustworthy baseline because it is exactly what the loaded assembly compiled from" <| fun _ ->
      baselineIsTrustworthy epoch epoch
      |> Expect.isTrue "source written at the same instant as the build is trustworthy"

    testCase "WHY — ReloadPlanning.baselineIsTrustworthy — a source file written before the build is trustworthy because the build necessarily read it as-is" <| fun _ ->
      baselineIsTrustworthy epoch (epoch - writtenBeforeBuild)
      |> Expect.isTrue "source older than the build is trustworthy"

    testCase "WHY — ReloadPlanning.baselineIsTrustworthy — a source file edited after the build is NOT trustworthy because capturing it as \"baseline\" would silently absorb an edit the running assembly never saw, and planReload would then see current = baseline and never surface it" <| fun _ ->
      baselineIsTrustworthy epoch (epoch + editedAfterBuild)
      |> Expect.isFalse "source newer than the build must not be trusted as the baseline"
  ]

[<Tests>]
let accessTests =
  let source =
    "module Demo.Access\n\ntype internal Hidden = { V: int }\n\nlet private secret () = 41\n\nlet answer () =\n  secret () + 1\n\nlet shout (s: string) = s.ToUpper()\n"
  let accessOf (name: string) = (declsOf source).Decls |> List.find (fun d -> d.Name = name) |> _.Access
  testList "ReloadPlanning access" [
    testCase "WHY — ReloadPlanning.extractDecls — records each declaration's access because a patch compiled outside the assembly cannot see private or internal members" <| fun _ ->
      [ accessOf "Hidden"; accessOf "secret"; accessOf "answer" ]
      |> Expect.equal "internal, private, public" [ DeclAccess.Internal; DeclAccess.Private; DeclAccess.Public ]

    testCase "WHY — ReloadPlanning.planReload — a changed function that uses a private member restarts because the patch would not compile" <| fun _ ->
      planReload (declsOf source) (declsOf (replace "secret () + 1" "secret () + 2" source))
      |> restartChanges
      |> Expect.equal "answer uses secret" [ ReloadChange.UsesNonPublicMember ("answer", "secret") ]

    testAsync "WHY — PatchRoute.plan — an in-assembly delta can call an unchanged private helper; an FSI detour still cannot" {
      let baseline = declsOf source
      let current = declsOf (replace "secret () + 1" "secret () + 2" source)
      let! delta = SageFs.Features.PatchRoute.plan AppPlacement.InWorkerProcess SageFs.Features.MetadataDelta.MetadataDeltaMode.On baseline current
      match SageFs.Features.PatchRoute.choose AppPlacement.InWorkerProcess SageFs.Features.MetadataDelta.MetadataDeltaMode.On delta with
      | SageFs.Features.SaveRoute.ByMetadataDelta functions ->
        functions |> List.map _.Name |> Expect.equal "the changed public caller is patched" [ "answer" ]
      | other -> failtestf "expected an in-assembly delta, got %A" other
      let! detour = SageFs.Features.PatchRoute.plan AppPlacement.InAgentProcess SageFs.Features.MetadataDelta.MetadataDeltaMode.On baseline current
      detour |> restartChanges |> Expect.equal "FSI visibility rule remains" [ ReloadChange.UsesNonPublicMember ("answer", "secret") ]
      let! disabled = SageFs.Features.PatchRoute.plan AppPlacement.InWorkerProcess SageFs.Features.MetadataDelta.MetadataDeltaMode.Off baseline current
      disabled |> restartChanges |> Expect.equal "disabled delta retains the old restriction" [ ReloadChange.UsesNonPublicMember ("answer", "secret") ]
    }

    testCase "WHY — ReloadPlanning.planReload — a changed function that uses only public members is patched because FSI can compile it" <| fun _ ->
      planReload (declsOf source) (declsOf (replace "s.ToUpper()" "s.ToLower()" source))
      |> patchedNames
      |> Expect.equal "shout" [ "shout" ]

    testCase "WHY — ReloadChange.describe — names the function and the member it cannot reach because the card must say why the app restarted" <| fun _ ->
      ReloadChange.describe (ReloadChange.UsesNonPublicMember ("answer", "secret"))
      |> Expect.equal "wording" "answer uses secret, which is not public, so it cannot be patched in place"
  ]

[<Tests>]
let carriedStateTests =
  let source =
    "module Demo.Carry\n\nlet mutable private hits = 0\n\nlet private helper () = 1\n\nlet show () =\n  string hits\n\nlet both () =\n  helper () + hits\n"
  testList "ReloadPlanning carried live state" [
    testCase "WHY — ReloadPlanning.planReload — a patch that reads a private let mutable carries it instead of restarting, because the storage is reachable and re-declaring it would lose the live value" <| fun _ ->
      match planReload (declsOf source) (declsOf (replace "string hits" "sprintf \"%d\" hits" source)) with
      | ReloadPlan.PatchKeepingState (patched, first, rest) ->
        patched |> List.map _.Name |> Expect.equal "only the edited function is re-emitted" [ "show" ]
        first :: rest
        |> List.map (function
          | LiveState.Carried d -> "carried " + d.Name
          | LiveState.Kept d -> "kept " + d.Name
          | LiveState.Redefined d -> "redefined " + d.Name)
        |> Expect.equal "hits is carried, not re-declared" [ "carried hits" ]
      | other -> failtestf "expected a patch that carries hits, got %A" other

    testCase "WHY — ReloadPlanning.planReload — a patch that also uses a private function still restarts, because FSI needs that function's code and carrying only covers storage" <| fun _ ->
      planReload (declsOf source) (declsOf (replace "helper () + hits" "helper () + hits + 1" source))
      |> restartChanges
      |> Expect.equal "both uses the private helper" [ ReloadChange.UsesNonPublicMember ("both", "helper") ]
  ]

[<Tests>]
let hiddenViaMembersTests =
  let unionSource =
    "module Demo.Shapes\n\ntype internal Shape =\n  | Circle of radius: float\n  | Square of side: float\n\nlet describe () =\n  Circle 1.0\n"
  let recordSource =
    "module Demo.Config\n\ntype internal Config = { Retries: int }\n\nlet build () =\n  { Retries = 5 }\n"
  let commentSource =
    "module Demo.Comment\n\nlet private secret () = 41\n\nlet answer () =\n  // secret is mentioned only here, never called\n  \"the word secret in a string\"\n  99\n"
  testList "ReloadPlanning access — case, field and prose uses" [
    testCase "WHY — ReloadPlanning.planReload — a patch that constructs a hidden type's union case restarts because the case never spells the type's own name" <| fun _ ->
      planReload (declsOf unionSource) (declsOf (replace "Circle 1.0" "Circle 2.0" unionSource))
      |> restartChanges
      |> Expect.equal "describe uses Shape via its case" [ ReloadChange.UsesNonPublicMember ("describe", "Shape") ]

    testCase "WHY — ReloadPlanning.planReload — a patch that builds a hidden record type's literal restarts because the literal never spells the type's own name" <| fun _ ->
      planReload (declsOf recordSource) (declsOf (replace "{ Retries = 5 }" "{ Retries = 6 }" recordSource))
      |> restartChanges
      |> Expect.equal "build uses Config via its field" [ ReloadChange.UsesNonPublicMember ("build", "Config") ]

    testCase "WHY — ReloadPlanning.planReload — a hidden name that appears only in a comment or string literal is patched because prose is not a reference" <| fun _ ->
      planReload (declsOf commentSource) (declsOf (replace "99" "100" commentSource))
      |> patchedNames
      |> Expect.equal "answer" [ "answer" ]
  ]

[<Tests>]
let exactSymbolResolutionTests =
  testList "ReloadPlanning access — exact FCS symbol resolution, not name matching" [
    testCase "WHY — ReloadPlanning.planReload — a function parameter that shadows a private module value does not force a restart because the patch never touches the private value" <| fun _ ->
      let source = "module Demo.Shadow\n\nlet private limit = 30\n\nlet describe (limit: int) =\n  sprintf \"waiting %d\" limit\n"
      planReload (declsOf source) (declsOf (replace "\"waiting %d\"" "\"wait %d\"" source))
      |> patchedNames
      |> Expect.equal "describe patches — its own parameter shadows the private value, it never references it" [ "describe" ]

    testCase "WHY — ReloadPlanning.planReload — a local let that shadows a private module value does not force a restart because the patch never touches the private value" <| fun _ ->
      let source = "module Demo.Shadow2\n\nlet private secret = 41\n\nlet answer () =\n  let secret = 99\n  secret + 1\n"
      planReload (declsOf source) (declsOf (replace "secret + 1" "secret + 2" source))
      |> patchedNames
      |> Expect.equal "answer patches — its own local `secret` shadows the private value, it never references it" [ "answer" ]

    testCase "WHY — ReloadPlanning.planReload — a genuine reference to a private module value still restarts because exact resolution is not weaker than the identifier heuristic" <| fun _ ->
      let source = "module Demo.Shadow3\n\nlet private secret = 41\n\nlet answer () =\n  secret + 1\n"
      planReload (declsOf source) (declsOf (replace "secret + 1" "secret + 2" source))
      |> restartChanges
      |> Expect.equal "answer genuinely uses the private secret" [ ReloadChange.UsesNonPublicMember ("answer", "secret") ]

    testCase "WHY — ReloadPlanning.planReload — when the file cannot be type-checked standalone (an unresolvable open, the common case for a real app with NuGet/ASP.NET references), a name that only shadows a private value still forces a restart because an incomplete symbol table must never be trusted to say \"unused\"" <| fun _ ->
      // `open Unresolvable.Namespace.Does.Not.Exist` parses fine (Fantomas only
      // checks syntax) but fails FCS's standalone type-check with FS0039 — so
      // `symbolUsesOf` returns Error and `unreachableOf` must fall back to the
      // identifier-set heuristic, which is fail-closed toward restart.
      let source =
        "module Demo.Shadow4\n\nopen Unresolvable.Namespace.Does.Not.Exist\n\nlet private secret = 41\n\nlet describe (secret: int) =\n  sprintf \"got %d\" secret\n"
      planReload (declsOf source) (declsOf (replace "\"got %d\"" "\"have %d\"" source))
      |> restartChanges
      |> Expect.equal
        "fallback flags describe as using secret by name — even though it only shadows the private value — because the exact check could not run"
        [ ReloadChange.UsesNonPublicMember ("describe", "secret") ]
  ]

// ── Planner laws over generated declaration sets ──

let private namePool = [ "alpha"; "beta"; "gamma"; "delta"; "epsilon"; "zeta"; "eta"; "theta" ]

let private allKinds =
  [ DeclKind.TypeDecl; DeclKind.ValueDecl; DeclKind.MutableValueDecl; DeclKind.FunctionDecl
    DeclKind.EntryPointDecl; DeclKind.NestedModuleDecl; DeclKind.StartupCode ]

/// A body that may mention other declarations by name, so the
/// non-public-member rule is exercised.
let private genBody =
  gen {
    let! a = Gen.elements ("x" :: "0" :: namePool)
    let! op = Gen.elements [ "+"; "*"; "-" ]
    let! b = Gen.elements ("1" :: "x" :: namePool)
    return sprintf "%s %s %s" a op b
  }

let private mkDecl (name: string) (kind: DeclKind) (access: DeclAccess) (body: string) : SourceDecl =
  let accessText =
    match access with
    | DeclAccess.Public -> ""
    | DeclAccess.Internal -> "internal "
    | DeclAccess.Private -> "private "
  let header, text =
    match kind with
    | DeclKind.FunctionDecl -> sprintf "let %s%s x" accessText name, sprintf "let %s%s x = %s" accessText name body
    | DeclKind.ValueDecl -> sprintf "let %s%s" accessText name, sprintf "let %s%s = %s" accessText name body
    | DeclKind.ValueClosures -> sprintf "let %s%s" accessText name, sprintf "let %s%s () = %s" accessText name body
    | DeclKind.MutableValueDecl -> sprintf "let mutable %s%s" accessText name, sprintf "let mutable %s%s = %s" accessText name body
    | DeclKind.EntryPointDecl -> sprintf "let %s args" name, sprintf "[<EntryPoint>]\nlet %s args = %s" name body
    | DeclKind.TypeDecl -> "", sprintf "type %s%s = { Value: int } // %s" accessText name body
    | DeclKind.NestedModuleDecl -> "", sprintf "module %s%s =\n  let inner = %s" accessText name body
    | DeclKind.StartupCode -> "", sprintf "printfn \"%%d\" (%s)" body
  { Name = name; Kind = kind; Access = access; Container = []; Header = header; Text = text; StartLine = 1; EndLine = 1 }

let private genDeclNamed (name: string) =
  gen {
    let! kind = Gen.elements allKinds
    let! access =
      Gen.frequency [
        4, Gen.constant DeclAccess.Public
        1, Gen.constant DeclAccess.Internal
        1, Gen.constant DeclAccess.Private ]
    let! body = genBody
    return mkDecl name kind access body
  }

// RawSource = None: these files are synthetic SourceDecl lists built directly,
// not parsed by extractDecls, so there is no real text for the FCS-exact path
// to check — planReload falls back to the identifier-set heuristic for them,
// which is exactly what these generated-declaration-set laws exercise.
let private fileOf (decls: SourceDecl list) = { ModulePath = [ "Demo"; "App" ]; Opens = [ "System" ]; Decls = decls; RawSource = None; QualifiedAccessModules = [] }

/// Every declaration has its own name.
let private genUniqueFile =
  gen {
    let! count = Gen.choose (1, namePool.Length)
    let! decls = namePool |> List.truncate count |> Gen.collectToList genDeclNamed
    return fileOf decls
  }

/// Names may repeat (shadowing, a type and its companion module).
let private genFileWithRepeats =
  gen {
    let! count = Gen.choose (0, 10)
    let! names = Gen.listOfLength count (Gen.elements namePool)
    let! decls = names |> Gen.collectToList genDeclNamed
    return fileOf decls
  }

/// A genuine edit to a declaration's code; a function keeps its header.
/// An edit of the kind each property means. A function's edit is BODY-only
/// (its Header, the signature, is untouched — changing it is a different
/// case, SignatureChanged). A type's edit changes its SHAPE, because a type's
/// Header is now its shape with member bodies cut out (`typeShape`): a Text-only
/// edit to a type is a member-body change, which patches, and would no longer
/// model the startup-only change these properties are about.
let private edit (d: SourceDecl) =
  match d.Kind with
  | DeclKind.TypeDecl -> { d with Text = d.Text + " + 7"; Header = d.Header + " | Extra of int" }
  | _ -> { d with Text = d.Text + " + 7" }

let private reasonsOf (plan: ReloadPlan) =
  match plan with
  | ReloadPlan.PatchFunctions _
  | ReloadPlan.PatchKeepingState _ -> Set.empty
  | ReloadPlan.RestartRequired (first, rest) -> Set.ofList (first :: rest)

/// What editing a declaration other than a function body must report.
let private expectedChangeFor (d: SourceDecl) =
  match d.Kind with
  | DeclKind.TypeDecl -> ReloadChange.TypeChanged d.Name
  | DeclKind.ValueDecl -> ReloadChange.ValueChanged d.Name
  | DeclKind.MutableValueDecl -> ReloadChange.MutableStateChanged d.Name
  | DeclKind.FunctionDecl -> ReloadChange.SignatureChanged d.Name
  | DeclKind.ValueClosures -> ReloadChange.ValueChanged d.Name
  | DeclKind.EntryPointDecl -> ReloadChange.EntryPointChanged
  | DeclKind.NestedModuleDecl -> ReloadChange.ModuleChanged d.Name
  | DeclKind.StartupCode -> ReloadChange.StartupCodeChanged

/// What removing a declaration must report, when it must report anything.
let private expectedRemovalFor (d: SourceDecl) : ReloadChange option =
  match d.Kind with
  | DeclKind.EntryPointDecl -> Some ReloadChange.EntryPointChanged
  | DeclKind.StartupCode -> Some ReloadChange.StartupCodeChanged
  | DeclKind.NestedModuleDecl -> Some(ReloadChange.DeclarationRemoved d.Name)
  | DeclKind.TypeDecl
  | DeclKind.ValueDecl
  | DeclKind.MutableValueDecl
  | DeclKind.FunctionDecl
  | DeclKind.ValueClosures -> None

let private tokens (text: string) = text.Split([| ' '; '\n'; '('; ')' |], System.StringSplitOptions.RemoveEmptyEntries) |> Set.ofArray

[<Tests>]
let planReloadPropertyTests =
  let config = { FsCheckConfig.defaultConfig with maxTest = 300 }
  testList "ReloadPlanning planReload laws" [
    testPropertyWithConfig config
      "WHY — ReloadPlanning.planReload — any declaration set planned against itself patches nothing because a save with no code change must never disturb the app"
    <| Prop.forAll (Arb.fromGen genFileWithRepeats) (fun file ->
      planReload file file = ReloadPlan.PatchFunctions [])

    testPropertyWithConfig config
      "WHY — ReloadPlanning.planReload — trailing whitespace on any declaration patches nothing because an editor's whitespace trim is not a code change"
    <| Prop.forAll (Arb.fromGen genFileWithRepeats) (fun file ->
      let padded =
        { file with Decls = file.Decls |> List.map (fun d -> { d with Text = d.Text.Replace("\n", "  \n") + "   "; Header = d.Header + " " }) }
      planReload file padded = ReloadPlan.PatchFunctions [])

    testPropertyWithConfig config
      "WHY — ReloadPlanning.planReload — body-only function edits patch exactly the edited functions, carrying the non-public let mutables they use and restarting only for a non-public member they cannot reach, because nothing else changed"
    <| Prop.forAll
         (Arb.fromGen (gen {
            let! file = genUniqueFile
            let! flags = Gen.listOfLength file.Decls.Length (Gen.elements [ true; false ])
            return file, flags }))
         (fun (file, flags) ->
           let editedDecls =
             List.zip file.Decls flags
             |> List.map (fun (d, flag) ->
               match flag && d.Kind = DeclKind.FunctionDecl with
               | true -> edit d
               | false -> d)
           let edited =
             List.zip file.Decls flags
             |> List.filter (fun (d, flag) -> flag && d.Kind = DeclKind.FunctionDecl)
             |> List.map (fst >> edit)
           let editedNames = edited |> List.map _.Name |> Set.ofList
           let hidden =
             file.Decls |> List.filter (fun d -> d.Access <> DeclAccess.Public && not (editedNames.Contains d.Name))
           let usedBy (f: SourceDecl) =
             hidden |> List.filter (fun h -> h.Name <> f.Name && (tokens f.Text).Contains h.Name)
           // A hidden `let mutable` is only storage, and the patch gets a
           // stand-in bound to it. Anything else hidden still can't be reached.
           let unreachable =
             edited
             |> List.choose (fun f ->
               usedBy f
               |> List.tryFind (fun h -> h.Kind <> DeclKind.MutableValueDecl)
               |> Option.map (fun h -> ReloadChange.UsesNonPublicMember (f.Name, h.Name)))
           let carried =
             edited
             |> List.collect usedBy
             |> List.filter (fun h -> h.Kind = DeclKind.MutableValueDecl)
             |> List.map _.Name
             |> Set.ofList
           let carriedIn (state: LiveState list) =
             // Only function bodies were edited here, so nothing can be kept;
             // a Kept entry is tagged so it can never pass for a carried name.
             state
             |> List.map (function
               | LiveState.Carried d -> d.Name
               | LiveState.Kept d -> "kept:" + d.Name
               | LiveState.Redefined d -> "redefined:" + d.Name)
             |> Set.ofList
           match planReload file (fileOf editedDecls), unreachable with
           | ReloadPlan.PatchFunctions patched, [] ->
             Set.isEmpty carried && (patched |> List.map _.Name |> Set.ofList) = editedNames
           | ReloadPlan.PatchKeepingState (patched, first, rest), [] ->
             carriedIn (first :: rest) = carried && (patched |> List.map _.Name |> Set.ofList) = editedNames
           | ReloadPlan.RestartRequired (first, rest), _ :: _ -> Set.ofList (first :: rest) = Set.ofList unreachable
           | _ -> false)

    testPropertyWithConfig config
      "WHY — ReloadPlanning.planReload — editing one more startup-only declaration keeps every earlier restart reason and adds its own because restart reasons only accumulate"
    <| Prop.forAll
         (Arb.fromGen (gen {
            let! file = genUniqueFile
            // The extra edit targets a declaration that only takes effect at startup.
            // Not a function (patched) and not a `let mutable` either: an edited
            // initializer on live state is kept, not restarted (rule 3). And
            // not a public value: that's a redefinition the running app decides
            // (rule 2), so only a non-public value is startup-only here.
            let! targetKind =
              Gen.elements (allKinds |> List.filter (fun k -> k <> DeclKind.FunctionDecl && k <> DeclKind.MutableValueDecl))
            let! target =
              genDeclNamed "omega"
              |> Gen.map (fun d ->
                let access =
                  match targetKind, d.Access with
                  | DeclKind.ValueDecl, DeclAccess.Public -> DeclAccess.Private
                  | _, access -> access
                mkDecl d.Name targetKind access "0")
            let! flags = Gen.listOfLength file.Decls.Length (Gen.elements [ true; false ])
            return fileOf (file.Decls @ [ target ]), flags, target }))
         (fun (file, flags, target) ->
           let before =
             List.zip file.Decls (flags @ [ false ])
             |> List.map (fun (d, flag) ->
               match flag with
               | true -> edit d
               | false -> d)
           let after = before |> List.map (fun d -> match d.Name = target.Name with | true -> edit d | false -> d)
           let reasonsBefore = reasonsOf (planReload file (fileOf before))
           let reasonsAfter = reasonsOf (planReload file (fileOf after))
           Set.isSubset reasonsBefore reasonsAfter && reasonsAfter.Contains (expectedChangeFor target))

    testPropertyWithConfig config
      "WHY - ReloadPlanning.planReload - removing a declaration that runs at startup requires a restart naming it, and removing any other leaves the running app as it was, because the old one is still there for whatever holds it"
    <| Prop.forAll
         (Arb.fromGen (gen {
            let! file = genUniqueFile
            let! removed = Gen.choose (0, file.Decls.Length - 1)
            return file, removed }))
         (fun (file, removed) ->
           let target = file.Decls.[removed]
           let current = fileOf (file.Decls |> List.indexed |> List.filter (fun (i, _) -> i <> removed) |> List.map snd)
           let reasons = reasonsOf (planReload file current)
           match expectedRemovalFor target with
           | Some change -> reasons.Contains change
           | None -> Set.isEmpty reasons)
  ]
