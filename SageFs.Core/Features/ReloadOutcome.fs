/// What a saved change ACTUALLY did to the running process, and — when it could
/// not be applied — why, in terms of the user's own code, plus what to do.
///
/// This type exists because of a failure we shipped: a save that patched a few
/// incidental helpers but none of the handlers the user edited still broadcast
/// `Reload`, so the browser refreshed and served the old code. The tool reported
/// success; the user experienced "hot reload is broken".
///
/// Every mature hot-reload implementation surveyed (JVMTI, the Dart VM, Erlang,
/// Vite, React Fast Refresh) converged on the same three rules, and this module
/// encodes all three:
///
///   1. A refusal is TYPED and named after the SHAPE of the change — not after
///      the internal step that refused it. JVMTI has eight such codes; the Dart
///      VM defines a `ClassReasonForCancelling` subclass per shape.
///   2. The message CARRIES THE REMEDY. Every Dart VM refusal renders as
///      "<reason>.\nTry performing a hot restart instead."; React's names the
///      refactor that restores fast refresh.
///   3. "SUCCEEDED BUT HAD NO EFFECT" IS ITS OWN NAMED OUTCOME, WITH A COUNT.
///      Flutter prints "Reloaded 1 of 448 libraries", so "0 of 448" is visible
///      as a non-event. A generic "reload failed" is the anti-pattern every one
///      of these systems explicitly moved away from.
module SageFs.Features.ReloadOutcome

open SageFs.Features.MetadataDelta

/// Why a saved change could not be re-pointed into the already-running process.
///
/// Named after the shape of the change the user made, because that is what they
/// can act on. "The detour planner found no matching parameter types" is true
/// and useless; "`routes` is computed once at startup" is actionable.
///
/// `RestartScope` lives in its own file (`Features/RestartScope.fs`) so the
/// pure scope decision can be folded by the DST harness on its own, without
/// this file's outcome algebra.
[<RequireQualifiedAccess>]
type RestartReason =
  /// A binding whose VALUE was computed during module initialisation, so the
  /// running app captured the finished result. Re-pointing methods cannot reach
  /// it. The Falco/Giraffe/Saturn `let routes = [...]` shape, and
  /// `let getHome : HttpHandler = Response.ofHtml (...)`.
  | StartupComputedValue of binding: string
  /// Module-level mutable state. Its value is live data, not code; carrying it
  /// forward would ignore a deliberate initialiser edit and resetting it would
  /// destroy the running state, so SageFs refuses to guess (the posture Flutter
  /// and Erlang both take).
  | MutableModuleState of binding: string
  /// A `let mutable` whose type changed. The live value has the old type, so
  /// keeping it isn't safe and there's nothing to carry.
  | MutableStateTypeChanged of binding: string * was: string * now: string
  /// The compiled signature changed, so the old and new methods are not the
  /// same method and no detour can pair them.
  | SignatureChanged of declaration: string
  /// A type's shape changed. Existing instances in the running process were
  /// laid out by the old definition.
  ///
  /// The scope says how wide the restart has to be. It defaults to
  /// `Everything` at every construction site that cannot attribute the change,
  /// which is the only safe default: a restart that is too wide costs time,
  /// while one that is too narrow strands old instances in the process.
  | TypeShapeChanged of typeName: string * scope: RestartScope
  /// Something that did not exist when the process started. There is no
  /// original to re-point.
  | NewDeclaration of name: string
  /// A shape SageFs does not handle YET, as distinct from one it cannot handle.
  /// The Dart VM prefixes exactly this distinction with "Limitation: ", and it
  /// matters: one is a bug report worth filing, the other is physics.
  | NotYetSupported of shape: string
  /// The patch re-pointed a copy of the function, but only an earlier eval's
  /// copy: nothing proves the redirect reached a compiled entry point the
  /// running process calls. The running process is untouched and the user has
  /// to restart to see the edit.
  ///
  /// The verdict is the planner's (`ReloadPlanning.confirmPatchAsOutcome`): a
  /// declaration the running build already had must show, from the app's own
  /// records of what it captured, that the redirect reached it. It is NOT the
  /// canary's. The canary compares a method's JIT-compiled bytes either side of
  /// the patch, and that was measured to read "unchanged" for reloads that do
  /// change what the app serves (a reload can reach the app through a copy the
  /// canary does not sample), so `HotReloadCore.applyDetourPlan` still counts
  /// `DetourApplied.Ineffective` as redirected and carries it only as a signal.
  | PatchIneffective of declaration: string
  /// An immutable value you redefined, and the running app kept a copy of the
  /// old one (a closure built at startup, a lazy, a field). A patch of its
  /// getter can't reach a copy. `holder` says who kept it and how.
  | ValueCopiedByApp of binding: string * holder: string
  /// An immutable value you redefined, and SageFs can't see where the running
  /// app's copies went (an optimized build, say), so it won't claim a patch.
  | ValueUntraceable of binding: string * why: string
  /// Harmony re-pointed A copy of this function, but nothing here proves it
  /// is the copy the running process actually calls: no `AppHolds` record of
  /// which copy the app captured, or a different one than the redirect moved.
  /// Reached only when there is no known-good build baseline to diff a save
  /// against (`ReloadRoute.ReevaluateWholeFile`), which is exactly the shape
  /// an `.SageFs/init.fsx`-started app takes during warmup: a body edit still
  /// gets detoured onto SOME same-named copy, and without the baseline-driven
  /// `confirmPatchAsOutcome` check that ordinary saves get, that redirect used
  /// to be counted as a landed patch outright. On a project where FSI's
  /// multiemit keeps several distinct copies of "the same" function alive at
  /// once, that is a guess dressed as a fact — the honest default is a
  /// restart, not a claim this can't back up.
  | UnverifiedCopy of declaration: string
  /// The lambdas of a declaration changed in a way the closures the running app
  /// already built cannot take. A lambda's body is re-pointed in place while it
  /// captures the same values and holds the same lambdas inside it; a lambda that
  /// starts capturing something new, or gains or loses a lambda inside it, needs
  /// a closure the app never built.
  | ClosureShapeChanged of declaration: string * detail: string
  /// An instance member's type gained, lost or re-typed a field, so the objects
  /// the running app already built are laid out without it. A member's body is
  /// re-pointed in place while the type's fields stay the same.
  | InstanceLayoutChanged of typeName: string * detail: string
  /// A generic function whose instantiations SageFs cannot all list. The runtime compiles it once per
  /// value-type instantiation and once for all reference types, and a patch has to reach every body the
  /// program can run, the ones that ran and the ones that have not. When the program can make an
  /// instantiation no code names (reflection), a patch that is right for some calls and wrong for others
  /// is not one to claim. The detail says what stops the list.
  | GenericInstantiationsUnknown of declaration: string * detail: string
  /// An app SageFs started with `run_app` is patched by a metadata delta against the assembly it loaded, and this edit is
  /// one a delta cannot carry: a field added, a type added, a signature changed, a startup value changed. The cause
  /// is the emitter's own closed `RudeCause`, which names the declaration.
  | RudeEdit of cause: RudeCause
  /// The metadata-delta route could not be used for this app at all (the process was not started so the runtime
  /// will edit the assembly, a debugger is attached, the runtime lacks a capability, the build is not unoptimized).
  /// Nothing about the edit is wrong; the app has to restart to take it.
  | MetadataDeltaUnavailable of why: string
  /// A step of the metadata-delta save threw an exception nothing turned into an answer (a file the build did not
  /// write where it was expected, a body the reader could not parse, a key the writer did not index). The process may
  /// still run the old body, so SageFs restarts the app to run the saved code. This is a SageFs defect, and the
  /// exception's type and message are kept for the report.
  | MetadataDeltaFaulted of exceptionType: string * message: string

module RestartReason =

  /// What happened, in terms of the user's own code. No call to action — every
  /// surface words its own from `remedy`.
  let describe =
    function
    | RestartReason.StartupComputedValue binding ->
      sprintf "'%s' is computed once when the module loads, so the running app captured the finished value" binding
    | RestartReason.MutableModuleState binding ->
      sprintf "'%s' is mutable module state, which is live data rather than code" binding
    | RestartReason.MutableStateTypeChanged(binding, was, now) ->
      sprintf "'%s' changed type from %s to %s, so its live value can't carry over" binding was now
    | RestartReason.SignatureChanged decl ->
      sprintf "'%s' changed signature, so it is no longer the same method the running app calls" decl
    | RestartReason.TypeShapeChanged(typeName, scope) ->
      match scope with
      | RestartScope.Scoped unitName ->
        sprintf
          "the shape of type '%s' changed, and only unit '%s' can hold values laid out by the old definition"
          typeName
          unitName
      | RestartScope.Everything ->
        sprintf "the shape of type '%s' changed, and the running app holds values laid out by the old definition" typeName
    | RestartReason.NewDeclaration name ->
      sprintf "'%s' did not exist when the app started, so there is nothing running to re-point" name
    | RestartReason.NotYetSupported shape ->
      sprintf "Limitation: SageFs does not re-point %s yet" shape
    | RestartReason.PatchIneffective decl ->
      sprintf
        "'%s' was re-pointed but the running code did not change, so the app is still executing the old body"
        decl
    | RestartReason.ValueCopiedByApp(binding, holder) ->
      sprintf "the running app kept a copy of '%s', and a patch can't reach a copy: %s" binding holder
    | RestartReason.ValueUntraceable(binding, why) ->
      sprintf "SageFs can't see where the running app's copies of '%s' went, so it won't claim a patch: %s" binding why
    | RestartReason.UnverifiedCopy declaration ->
      sprintf
        "SageFs re-pointed a copy of '%s', but this file has no build baseline to confirm it's the copy the running app calls"
        declaration
    | RestartReason.ClosureShapeChanged(declaration, detail) ->
      sprintf "the lambdas in '%s' changed shape (%s), and the closures the running app already built have no room for the change" declaration detail
    | RestartReason.InstanceLayoutChanged(typeName, detail) ->
      sprintf "the fields of '%s' changed (%s), and the objects the running app already built were laid out without them" typeName detail
    | RestartReason.GenericInstantiationsUnknown(declaration, detail) ->
      sprintf "'%s' is generic, and SageFs cannot list every instantiation the app can run (%s), so a patch could leave one on the old body" declaration detail
    | RestartReason.RudeEdit cause -> RudeCause.describe cause
    | RestartReason.MetadataDeltaUnavailable why -> sprintf "SageFs cannot patch this app in place: %s" why
    | RestartReason.MetadataDeltaFaulted (exceptionType, message) ->
      sprintf "the metadata-delta save failed with %s (%s), so the app was restarted to run the code you saved instead of the old body" exceptionType message
  /// What the user can actually do. Never empty — a refusal a user cannot act
  /// on is a dead end, and this is the field that stops it being one.
  let remedy =
    function
    | RestartReason.StartupComputedValue binding ->
      sprintf
        "Restart the app to pick it up. To make '%s' reloadable, make it a function of its input — 'let getHome (ctx: HttpContext) = ...' is re-pointed on every request; 'let getHome : HttpHandler = ...' is built once at startup."
        binding
    | RestartReason.MutableModuleState binding ->
      sprintf
        "Restart the app to re-run the initialiser for '%s'. SageFs will not carry the old value forward or reset it, because both silently lose something: carrying it forward ignores your edit, resetting it destroys live state."
        binding
    | RestartReason.MutableStateTypeChanged(binding, _, _) ->
      sprintf "Restart the app to start '%s' over with its new type. The running app is left exactly as it was until you do." binding
    | RestartReason.SignatureChanged _ ->
      "Restart the app — this change takes effect when the process starts."
    | RestartReason.TypeShapeChanged(typeName, scope) ->
      match scope with
      | RestartScope.Scoped unitName ->
        sprintf
          "Restart unit '%s' to pick up the new shape of '%s'. Nothing outside it can hold an old instance, so the rest of the app keeps running."
          unitName
          typeName
      | RestartScope.Everything ->
        sprintf "Restart the app to pick up the new shape of '%s'." typeName
    | RestartReason.NewDeclaration _ ->
      "Restart the app — this change takes effect when the process starts."
    | RestartReason.NotYetSupported _ ->
      "Restart the app to pick this change up. If this shape matters to you, it is worth reporting — it is unimplemented, not impossible."
    | RestartReason.PatchIneffective decl ->
      sprintf
        "Restart the app to pick it up. The usual cause is that '%s' was inlined into its caller before the edit, so the caller holds its own copy of the old body and there is no entry point left to re-point. Marking it [<MethodImpl(MethodImplOptions.NoInlining)>] keeps it reloadable."
        decl
    | RestartReason.ValueCopiedByApp(binding, _) ->
      sprintf
        "Restart the app to pick it up. A value only reloads while nothing has kept a copy of it: code that reads '%s' when it's needed (a function of its input) gets the new value, code that stored it at startup or cached it doesn't."
        binding
    | RestartReason.ValueUntraceable _ ->
      "Restart the app to pick it up. Build through SageFs (it builds with -p:Optimize=false) and a redefined value can be checked and patched."
    | RestartReason.UnverifiedCopy _ ->
      "Restart the app to be sure this change takes effect. This file has no known-good build baseline yet — rebuild the project and hard_reset_fsi_session (rebuild=true) so future saves to it can be confirmed precisely."
    | RestartReason.ClosureShapeChanged(declaration, _) ->
      sprintf
        "Restart the app to pick it up. A lambda's body reloads in place while it captures the same values and holds the same lambdas inside it; '%s' now captures something new or holds a different number of lambdas, which the closures already built cannot take."
        declaration
    | RestartReason.InstanceLayoutChanged(typeName, _) ->
      sprintf
        "Restart the app to pick it up. A member's body reloads in place while '%s' keeps the same fields; a member that starts using a constructor argument gives the type a new field, which the objects already built do not have."
        typeName
    | RestartReason.GenericInstantiationsUnknown(declaration, _) ->
      sprintf "Restart the app to pick it up. A generic function is re-pointed in every instantiation while the program's own code names them all; if '%s' only needs to work for one type, annotate its arguments with it and it is re-pointed like any other function." declaration
    | RestartReason.RudeEdit _ ->
      "Restart the app to pick it up. A method body, a closure body and a method added to a type the app already runs are patched in place; this edit changes something that only takes effect when the process starts."
    | RestartReason.MetadataDeltaUnavailable _ ->
      "Restart the app to pick it up. Nothing is wrong with the edit: the running process cannot take an in-place patch right now, and a restart starts a process that can."
    | RestartReason.MetadataDeltaFaulted _ ->
      "Nothing is wrong with the edit, and the app runs it after the restart. The failure is a SageFs defect: report it with the exception type and message above."
/// A `let mutable` whose initializer you edited while the app was running. The
/// app kept its live value (rule 3 of the state spec), and this is what the
/// save says about it.
type KeptValue = {
  /// The qualified binding, e.g. `StateFixture.State.tuned`.
  Binding: string
  /// `%A` of the live value it kept, as the save found it.
  KeptValue: string
  /// The edited initializer's source text. It runs on reset, not before.
  NewInitializer: string
}

/// What a save did to the process that is already running.
///
/// How a patch reached the process. A client reads this from the report's `mechanism`, never from the prose.
[<RequireQualifiedAccess>]
type PatchMechanism =
  /// The outcome is not a patch (a restart, a compile failure, nothing changed).
  | NoPatch
  /// A method was re-pointed with a detour, in the process the reload agent lives in.
  | Detour
  /// A metadata delta was applied to the assembly the process loaded.
  | MetadataDelta

module PatchMechanism =
  /// The wire spelling. Empty for no patch, so a payload for a restart is what it always was.
  let wireName (mechanism: PatchMechanism) : string =
    match mechanism with
    | PatchMechanism.NoPatch -> ""
    | PatchMechanism.Detour -> "detour"
    | PatchMechanism.MetadataDelta -> "metadata-delta"

  /// The mechanism a payload names. A spelling nobody knows is no mechanism, so a client older than the worker shows
  /// a patch with nothing to say about how, never a wrong how.
  let ofWireName (name: string) : PatchMechanism =
    match name with
    | "detour" -> PatchMechanism.Detour
    | "metadata-delta" -> PatchMechanism.MetadataDelta
    | _ -> PatchMechanism.NoPatch

/// The stages of a patch applied as a metadata delta, which mirror the detour's: applied and not yet seen running,
/// seen running, never seen. A separate type so a delta's outcome cannot be built as anything but one of the three.
[<RequireQualifiedAccess>]
type MetadataDeltaOutcome =
  /// The runtime took the delta, and nobody has seen the new code run. `applied` of `considered` changed methods wait.
  | Pending of applied: int * considered: int * declarations: string list
  /// The new bodies have been seen running.
  | Patched of patched: int * considered: int
  /// The bound passed and these changed methods' new bodies have not run (`first` and `rest`); `entered` have.
  | NeverEntered of first: string * rest: string list * entered: int * considered: int

/// Why a save's evaluation did not finish when the compiler had no complaint about the user's code. Each case is a
/// different thing for the user to do, which is why "CompileFailed" for all of them was a lie: "fix the compile error"
/// is the wrong advice for a fault in SageFs itself, an interrupt, or a host that died.
[<RequireQualifiedAccess>]
type EvalFault =
  /// SageFs's own eval path threw (the middleware chain), carrying the exception's type and message. Not the user's code.
  | InternalFault of exceptionType: string * message: string
  /// The evaluation threw, or the host reported a failure with no compiler diagnostic. The type and message say what.
  | EvalThrew of exceptionType: string * message: string
  /// The evaluation was interrupted before it finished.
  | Interrupted
  /// A reset replaced the session while the save was evaluating, so its result was discarded.
  | RefusedByReset
  /// The session would not take the evaluation (faulted, resetting, a cancelled eval not yet confirmed stopped).
  | RefusedBySession of reason: string
  /// The isolated FSI host process died while the save was evaluating; `description` is how it ended.
  | HostCrashed of description: string

/// What stopped an evaluation: the compiler's own diagnostics, or one of the faults that are not a compile error.
/// Two cases and not seven, so a compile failure has exactly one spelling.
[<RequireQualifiedAccess>]
type EvalFailureCause =
  | CompileDiagnostics of summary: string
  | NotACompileError of fault: EvalFault

module EvalFault =

  /// A stable token, taken from the case, that a client can branch on. Sent as the one `Reasons` entry's `Case`.
  let caseName (fault: EvalFault) : string =
    match fault with
    | EvalFault.InternalFault _ -> "InternalFault"
    | EvalFault.EvalThrew _ -> "EvalThrew"
    | EvalFault.Interrupted -> "Interrupted"
    | EvalFault.RefusedByReset -> "RefusedByReset"
    | EvalFault.RefusedBySession _ -> "RefusedBySession"
    | EvalFault.HostCrashed _ -> "HostCrashed"

  /// What happened, with no call to action.
  let describe (fault: EvalFault) : string =
    match fault with
    | EvalFault.InternalFault(exceptionType, message) ->
      sprintf "SageFs hit an internal error while applying the save (%s: %s)" exceptionType message
    | EvalFault.EvalThrew(exceptionType, message) -> sprintf "applying the save threw %s: %s" exceptionType message
    | EvalFault.Interrupted -> "the evaluation was interrupted before it finished"
    | EvalFault.RefusedByReset -> "the session was reset while the save was being applied, so its result was discarded"
    | EvalFault.RefusedBySession reason -> sprintf "the session would not take the save: %s" reason
    | EvalFault.HostCrashed description -> sprintf "the FSI host stopped while applying the save: %s" description

  /// What to do next. None of these is "fix the compile error", because none of them is one.
  let remedy (fault: EvalFault) : string =
    match fault with
    | EvalFault.InternalFault _ ->
      "This is a fault in SageFs, not in your code. Save again. If it repeats, report it with report_friction and attach the worker log."
    | EvalFault.EvalThrew _ -> "The evaluation threw instead of failing to compile. Read the exception, fix the code and save again."
    | EvalFault.Interrupted -> "Save again once nothing else is interrupting the session. The app kept its last code."
    | EvalFault.RefusedByReset -> "Save again: the fresh session has not seen this change."
    | EvalFault.RefusedBySession _ -> "Wait for the session to be ready, or run hard_reset_fsi_session, then save again."
    | EvalFault.HostCrashed _ -> "Run hard_reset_fsi_session to start a new FSI host, then save again."

/// Construct through `ofPatchCounts` rather than directly, so `Patched(0, n)` —
/// "succeeded, changed nothing", the exact lie this type exists to prevent — is
/// unrepresentable.
[<RequireQualifiedAccess>]
type ReloadOutcome =
  /// At least one method was re-pointed AND its new body has been seen
  /// running, so the running process serves the new code for those. Both
  /// numbers are reported so a partial reload is visible as partial rather than
  /// as success. Only `PatchConfirmation` produces this, after a `PatchPending`.
  | Patched of patched: int * considered: int
  /// The save was processed, nothing could be re-pointed, and SageFs does not
  /// own the app's lifetime — so the user has to act. This is the case that
  /// used to broadcast a plain `Reload`.
  | NoEffect of considered: int * reasons: RestartReason list
  /// Nothing could be re-pointed, and SageFs restarted the app itself. The
  /// running process IS current; the user need do nothing.
  | Restarted of reasons: RestartReason list
  /// Nothing could be re-pointed, SageFs cannot restart the app for the user
  /// (it did not start it), and here is what to do.
  | RestartRequired of reasons: RestartReason list
  /// The file did not compile. The running app is untouched and still serving
  /// the last code that did compile — which is a feature, and worth saying.
  | CompileFailed of summary: string
  /// The save's evaluation did not finish and the compiler had no complaint about the user's code: SageFs faulted, the
  /// eval was interrupted or superseded, the host died, or the new code threw. The running app is untouched. Built
  /// through `ReloadOutcome.ofEvalFailure`, so a compile diagnostic can only ever be `CompileFailed`.
  | EvalFailed of fault: EvalFault
  /// You edited the initializer of live state, and the app KEPT the live value
  /// instead of throwing it away. Anything else the save changed was patched
  /// as usual (`patched` of `considered`, which counts the kept bindings too).
  /// Head and rest: there's always at least one kept binding, or this is some
  /// other outcome.
  | KeptLiveState of patched: int * considered: int * first: KeptValue * rest: KeptValue list
  /// The detours landed, and nobody has seen the new code run yet. Whether the
  /// app now serves the new code is unknown: a function the compiler or the JIT
  /// inlined into its caller keeps running the caller's own copy of the old
  /// body while every other signal reads as success. Only the new body running
  /// shows the patch is live. `applied` of `considered` changed definitions
  /// are waiting to be seen; `kept` are live values the save kept.
  ///
  /// The page refreshes on this (the change may well be live), and the outcome
  /// resolves into `Patched` or `NeverEntered`.
  | PatchPending of applied: int * considered: int * kept: KeptValue list
  /// The bound passed and these changed definitions' new bodies have not run:
  /// `first` and `rest` are the ones still silent, `entered` counts the ones
  /// that have run (and so are live). Not a claim that the patch failed. An
  /// idle app looks exactly like one that never calls the function, so this
  /// says "unconfirmed, exercise it" and never names a cause.
  | NeverEntered of first: string * rest: string list * entered: int * considered: int * kept: KeptValue list
  /// A patch applied as a metadata delta, at whichever stage it has reached. Read with `MetadataDeltaOutcome`; the
  /// report names the same stage as the detour's outcomes do (`PatchPending`, `Patched`, `NeverEntered`) and says
  /// `metadata-delta` in its `mechanism`.
  | ByMetadataDelta of MetadataDeltaOutcome
  /// The save never reached the compiler because the previous compile held it past the bounded queue
  /// wait. The running app is untouched, and saving again is the remedy: the stuck compile is bounded
  /// and releases on its own, so the next save goes through.
  | CompilerBusy of fileName: string * waited: System.TimeSpan
  /// The save's own re-evaluation ran past its budget and was abandoned, so the compiler was handed back
  /// for the next save. The running app is untouched.
  | EvalTimedOut of fileName: string * budget: System.TimeSpan
  /// The file's declarations are byte-identical to what the running build already has. Not a reload and
  /// not a failure: there is nothing to fetch and nothing for the user to do.
  | Unchanged of fileName: string
  /// The file was saved in a Hot Reload session and hot reload is not watching it, so the save was dropped before anything
  /// was compiled. The running app is untouched, and the remedy is to watch the file.
  | NotWatched of fileName: string
  /// The file-watch buffer overflowed under `directory`, so events were lost and the session was reset
  /// as a precaution. The save may not have been picked up; saving again is the remedy.
  | WatcherOverflow of directory: string

module ReloadOutcome =

  /// The only way to build a patch result from what a save did. A patch count
  /// of zero is not a success with a small number in it: it is a different
  /// outcome, and gets a different case. A patch count above zero is PENDING,
  /// never `Patched`: re-pointing a function says nothing about whether the
  /// app runs the new body, so `Patched` is reached only through
  /// `PatchConfirmation`, after the new body has been seen running.
  let ofPatchCounts (patched: int) (considered: int) (reasons: RestartReason list) : ReloadOutcome =
    match patched > 0 with
    | true -> ReloadOutcome.PatchPending(patched, considered, [])
    | false -> ReloadOutcome.NoEffect(considered, reasons)

  /// Did the running process change? The single question every caller actually
  /// has, answered once here rather than by each surface re-deriving it from
  /// counts — which is how the "broadcast Reload anyway" bug happened.
  let processChanged =
    function
    | ReloadOutcome.Patched _
    | ReloadOutcome.PatchPending _
    | ReloadOutcome.Restarted _ -> true
    // Keeping a value changes nothing the app serves. Only a patch alongside it does.
    | ReloadOutcome.KeptLiveState(patched, _, _, _) -> patched > 0
    // Some of the new bodies ran, so the process changed for those.
    | ReloadOutcome.NeverEntered(_, _, entered, _, _) -> entered > 0
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Pending _)
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Patched _) -> true
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.NeverEntered(_, _, entered, _)) -> entered > 0
    | ReloadOutcome.NoEffect _
    | ReloadOutcome.RestartRequired _
    | ReloadOutcome.CompileFailed _
    | ReloadOutcome.EvalFailed _
    | ReloadOutcome.CompilerBusy _
    | ReloadOutcome.EvalTimedOut _
    | ReloadOutcome.Unchanged _
    | ReloadOutcome.NotWatched _
    | ReloadOutcome.WatcherOverflow _ -> false

  /// The outcome of a failed evaluation. The only way to build `CompileFailed` or `EvalFailed` from a cause, so a
  /// compile failure keeps its one spelling and a fault never borrows it.
  let ofEvalFailure (cause: EvalFailureCause) : ReloadOutcome =
    match cause with
    | EvalFailureCause.CompileDiagnostics summary -> ReloadOutcome.CompileFailed summary
    | EvalFailureCause.NotACompileError fault -> ReloadOutcome.EvalFailed fault

  /// How the outcome reached the process. Read by the report, so a client never infers it from the words.
  let mechanismOf =
    function
    | ReloadOutcome.ByMetadataDelta _ -> PatchMechanism.MetadataDelta
    | ReloadOutcome.Patched _
    | ReloadOutcome.PatchPending _
    | ReloadOutcome.NeverEntered _
    | ReloadOutcome.KeptLiveState _ -> PatchMechanism.Detour
    | ReloadOutcome.NoEffect _
    | ReloadOutcome.Restarted _
    | ReloadOutcome.RestartRequired _
    | ReloadOutcome.CompileFailed _
    | ReloadOutcome.EvalFailed _
    | ReloadOutcome.CompilerBusy _
    | ReloadOutcome.EvalTimedOut _
    | ReloadOutcome.Unchanged _
    | ReloadOutcome.NotWatched _
    | ReloadOutcome.WatcherOverflow _ -> PatchMechanism.NoPatch

  /// A browser reload is honest only when the bytes it will fetch may be new.
  /// Telling a page to refresh into identical code is the failure users read as
  /// "the tool is broken".
  ///
  /// A pending patch refreshes: the change may well be live, and the refresh is
  /// usually what makes the new body run. The confirmation that follows does
  /// not refresh again, and neither does never-entered, which has nothing new
  /// to fetch.
  let shouldRefreshBrowser =
    function
    | ReloadOutcome.PatchPending _
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Pending _)
    | ReloadOutcome.Restarted _ -> true
    | ReloadOutcome.Patched _
    | ReloadOutcome.KeptLiveState _
    | ReloadOutcome.NeverEntered _
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Patched _)
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.NeverEntered _)
    | ReloadOutcome.NoEffect _
    | ReloadOutcome.RestartRequired _
    | ReloadOutcome.CompileFailed _
    | ReloadOutcome.EvalFailed _
    | ReloadOutcome.CompilerBusy _
    | ReloadOutcome.EvalTimedOut _
    | ReloadOutcome.Unchanged _
    | ReloadOutcome.NotWatched _
    | ReloadOutcome.WatcherOverflow _ -> false

  /// One line, always carrying the count when there was one — the
  /// "Reloaded 1 of 448 libraries" discipline, so a no-op is visible.
  let describe =
    function
    | ReloadOutcome.Patched(patched, considered) ->
      sprintf "Hot reloaded %d of %d changed definition(s)" patched considered
    | ReloadOutcome.NoEffect(considered, reasons) ->
      let why =
        match reasons with
        | [] -> "none of them can be re-pointed into the running process"
        | r :: _ -> RestartReason.describe r
      sprintf "No effect: 0 of %d changed definition(s) reached the running app — %s" considered why
    | ReloadOutcome.Restarted reasons ->
      let why =
        match reasons with
        | [] -> "the change takes effect at startup"
        | r :: _ -> RestartReason.describe r
      sprintf "Restarted the app: %s" why
    | ReloadOutcome.RestartRequired reasons ->
      let why =
        match reasons with
        | [] -> "the change takes effect at startup"
        | r :: _ -> RestartReason.describe r
      sprintf "Restart needed: %s" why
    | ReloadOutcome.CompileFailed summary ->
      sprintf "Not applied — the file did not compile, so the app is still serving the last good code: %s" summary
    | ReloadOutcome.EvalFailed fault ->
      sprintf "Not applied — the save did not finish evaluating, so the app is still serving the last good code: %s" (EvalFault.describe fault)
    | ReloadOutcome.KeptLiveState(patched, considered, first, rest) ->
      let kept =
        first :: rest
        |> List.map (fun k -> sprintf "kept '%s' = %s (your new initializer %s applies when you reset it)" k.Binding k.KeptValue k.NewInitializer)
        |> String.concat "; "
      match patched with
      | 0 -> sprintf "Live state kept: %s" kept
      | n -> sprintf "Hot reloaded %d of %d changed definition(s), and %s" n considered kept
    | ReloadOutcome.PatchPending(applied, considered, kept) ->
      let keptText =
        match kept with
        | [] -> ""
        | ks ->
          ks
          |> List.map (fun k -> sprintf "kept '%s' = %s (your new initializer %s applies when you reset it)" k.Binding k.KeptValue k.NewInitializer)
          |> String.concat "; "
          |> sprintf ", and %s"
      sprintf
        "Applied %d of %d changed definition(s), not confirmed yet: the new code has not run%s"
        applied
        considered
        keptText
    | ReloadOutcome.NeverEntered(first, rest, entered, considered, _) ->
      let silent = first :: rest |> String.concat ", "
      sprintf
        "Not confirmed: the new code for %s has not run since the save (%d of %d changed definition(s) seen running)"
        silent
        entered
        considered
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Pending(applied, considered, _)) ->
      sprintf
        "Applied %d of %d changed method(s) by metadata delta, not confirmed yet: the new code has not run"
        applied
        considered
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Patched(patched, considered)) ->
      sprintf "Patched %d of %d changed method(s) in place by metadata delta" patched considered
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.NeverEntered(first, rest, entered, considered)) ->
      let silent = first :: rest |> String.concat ", "
      sprintf
        "Not confirmed: the new code for %s has not run since the save, applied by metadata delta (%d of %d changed method(s) seen running)"
        silent
        entered
        considered
    | ReloadOutcome.CompilerBusy(fileName, waited) ->
      sprintf "%s was not compiled: the previous hot-reload compile has held the compiler for over %.0fs" fileName waited.TotalSeconds
    | ReloadOutcome.EvalTimedOut(fileName, budget) ->
      sprintf "%s did not finish compiling within %.0fs, so nothing was applied and the app is still serving the last good code" fileName budget.TotalSeconds
    | ReloadOutcome.Unchanged fileName ->
      sprintf "%s saved — no declaration changed" fileName
    | ReloadOutcome.NotWatched fileName ->
      sprintf "%s was saved, but hot reload is not watching it, so the save was not applied" fileName
    | ReloadOutcome.WatcherOverflow directory ->
      sprintf "The file-watch buffer overflowed under %s, so SageFs can't tell exactly what changed there. It reset the session to bring it back in sync with disk." directory

  /// How to put files in the watch set. Said by a dropped save and by `enable_hot_reload`, so the two agree.
  let howToWatch =
    "Watch the file from the Hot Reload panel on the dashboard, or start the daemon with SAGEFS_HOT_RELOAD_ALL_FILES=1 to watch every project file, then save again. run_app watches the files of the app it starts."

  /// What to do next, when there is something to do. `None` means the outcome
  /// is already resolved and the user needs no instruction.
  let remedy =
    function
    | ReloadOutcome.Patched _
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Patched _)
    | ReloadOutcome.Restarted _ -> None
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.Pending _) ->
      Some "Exercise the changed code, for example by loading the page or calling the endpoint. This updates when the new code runs. If it never does, the running app is not calling the patched method, and restarting the app picks the change up."
    | ReloadOutcome.ByMetadataDelta(MetadataDeltaOutcome.NeverEntered _) ->
      Some "Exercise that code path. If the new code still does not run, the running app is not calling the patched method, so restart the app to pick the change up."
    | ReloadOutcome.NoEffect(_, reasons)
    | ReloadOutcome.RestartRequired reasons ->
      match reasons with
      | [] -> Some "Restart the app to pick this change up."
      | r :: _ -> Some(RestartReason.remedy r)
    | ReloadOutcome.CompileFailed _ -> Some "Fix the compile error; the app reloads automatically once it builds."
    | ReloadOutcome.EvalFailed fault -> Some(EvalFault.remedy fault)
    | ReloadOutcome.KeptLiveState _ ->
      Some "To run the new initializer, reset it from the Hot Reload panel on the dashboard or with the reset_hot_reload_state MCP tool. Otherwise there's nothing to do, the app kept going."
    | ReloadOutcome.PatchPending _ ->
      Some "Exercise the changed code, for example by loading the page or calling the endpoint. This updates when the new code runs. If it never does, the running app is not calling the patched function, and restarting the app picks the change up."
    | ReloadOutcome.NeverEntered _ ->
      Some "Exercise that code path. If the new code still does not run, the running app is not calling the patched function, so restart the app to pick the change up."
    | ReloadOutcome.CompilerBusy _ ->
      Some "Save again — the stuck compile is bounded and releases on its own, so the next save goes through."
    | ReloadOutcome.EvalTimedOut _ ->
      Some "Save again, or hard-reset the session if the file keeps timing out."
    | ReloadOutcome.Unchanged _ -> None
    | ReloadOutcome.NotWatched _ -> Some howToWatch
    | ReloadOutcome.WatcherOverflow _ ->
      Some "If you were mid-save, save that file again to make sure the change was picked up."

  /// The whole user-facing message: what happened, and what to do about it.
  let describeForUser (outcome: ReloadOutcome) : string =
    match remedy outcome with
    | None -> describe outcome
    | Some action -> sprintf "%s\n→ %s" (describe outcome) action

  /// Folds in reasons for things that were attempted and missed OUTSIDE the
  /// accounting `outcome` was built from — a mutable binding that was
  /// declined or could not be re-pointed, which a function-only patch count
  /// never saw. Only `NoEffect`/`RestartRequired` have a reasons list to
  /// extend, so `considered` grows with them there (the "0 of N" honesty the
  /// whole type exists for); `Patched` already reported real successes for
  /// the functions it counted, and gets no reasons field to lose them in —
  /// the same partial-visibility limit an ordinary missed function already
  /// has today. A binding that TORE, not merely missed, does not belong
  /// here: it forces a restart of its own rather than joining this list.
  let withExtraMisses (extra: RestartReason list) (outcome: ReloadOutcome) : ReloadOutcome =
    match extra with
    | [] -> outcome
    | _ ->
      match outcome with
      | ReloadOutcome.NoEffect(considered, reasons) ->
        ReloadOutcome.NoEffect(considered + List.length extra, reasons @ extra)
      | ReloadOutcome.RestartRequired reasons -> ReloadOutcome.RestartRequired(reasons @ extra)
      | ReloadOutcome.Patched _
      | ReloadOutcome.PatchPending _
      | ReloadOutcome.NeverEntered _
      | ReloadOutcome.Restarted _
      | ReloadOutcome.KeptLiveState _
      | ReloadOutcome.ByMetadataDelta _
      | ReloadOutcome.CompileFailed _
      | ReloadOutcome.EvalFailed _
      | ReloadOutcome.CompilerBusy _
      | ReloadOutcome.EvalTimedOut _
      | ReloadOutcome.Unchanged _
      | ReloadOutcome.NotWatched _
      | ReloadOutcome.WatcherOverflow _ -> outcome

  /// Folds the bindings a save KEPT into what its patch did. Only outcomes
  /// where the process is still the one running can keep anything: a patch
  /// that landed, or a save that patched nothing. A restart or a compile
  /// failure has nothing to keep, and a partial no-effect keeps its reasons
  /// (the kept bindings still show up in the worker's pending list).
  let withKept (kept: KeptValue list) (outcome: ReloadOutcome) : ReloadOutcome =
    match kept, outcome with
    | [], _ -> outcome
    | first :: rest, ReloadOutcome.Patched(patched, considered) ->
      ReloadOutcome.KeptLiveState(patched, considered + List.length kept, first, rest)
    | first :: rest, ReloadOutcome.NoEffect(0, []) -> ReloadOutcome.KeptLiveState(0, List.length kept, first, rest)
    // Not confirmed yet: the kept values wait with the patch and appear in whatever it resolves into.
    | _ :: _, ReloadOutcome.PatchPending(applied, considered, already) ->
      ReloadOutcome.PatchPending(applied, considered + List.length kept, already @ kept)
    | _ :: _, ReloadOutcome.NeverEntered(first, rest, entered, considered, already) ->
      ReloadOutcome.NeverEntered(first, rest, entered, considered + List.length kept, already @ kept)
    | _ :: _, ReloadOutcome.NoEffect _
    | _ :: _, ReloadOutcome.Restarted _
    | _ :: _, ReloadOutcome.RestartRequired _
    | _ :: _, ReloadOutcome.CompileFailed _
    | _ :: _, ReloadOutcome.EvalFailed _
    // A delta patches methods and the objects keep their fields, so it has no bindings to keep.
    | _ :: _, ReloadOutcome.ByMetadataDelta _
    | _ :: _, ReloadOutcome.CompilerBusy _
    | _ :: _, ReloadOutcome.EvalTimedOut _
    | _ :: _, ReloadOutcome.Unchanged _
    | _ :: _, ReloadOutcome.NotWatched _
    | _ :: _, ReloadOutcome.WatcherOverflow _
    | _ :: _, ReloadOutcome.KeptLiveState _ -> outcome
