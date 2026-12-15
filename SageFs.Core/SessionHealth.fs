namespace SageFs

open SageFs.WorkerProtocol
open SageFs.ProjectLoading
open SageFs.WarmUp

/// A session's actual, user-meaningful usability — distinct from
/// `SessionLifecycleStatus`/`SessionStatus`, which describe only whether the
/// WORKER PROCESS is alive. The repo's own VS Code client already admits the
/// gap (`sagefs-vscode/src/SessionsTreePure.fs`: "`Ready` only ever meant
/// 'the worker process is alive'"), and two independent audits measured the
/// consequence: a session can be Ready, green, `faultReason: null`, having
/// loaded nothing — every symbol lookup then fails with "not defined" — and
/// nothing in the daemon log or status ever says so.
///
/// `SessionHealth` is computed ONCE, PURELY, from facts the daemon already
/// has (worker lifecycle status, what the session actually loaded, what
/// warmup reported), and surfaced on every client-facing session view so
/// "Ready" stops silently meaning "usable."
[<RequireQualifiedAccess>]
type SessionHealth =
  /// Worker lifecycle hasn't reached a judgeable state yet (starting,
  /// building, restarting) — health cannot be assessed yet.
  | Starting
  /// Worker is Ready/Evaluating and what warmup expected to load, loaded.
  /// The common case — must stay quiet, not noisy.
  | Healthy
  /// Worker is Ready/Evaluating, but something a user would expect to work
  /// will not. `reason` names what is wrong and what to do about it.
  | Degraded of reason: string
  /// The worker died and a replacement is coming up. The definitions and
  /// unsaved buffers the old worker held went with it; `reason` says so.
  /// Distinct from `Starting` so an agent can tell a cold start from a loss.
  | Recovering of reason: string
  /// Worker is not usable at all (faulted or stopped). `reason` names why.
  | Failed of reason: string

/// The verdict as the HTTP APIs send it. A named record, not an anonymous one, so
/// a payload in another assembly can carry it with its shape checked. The
/// lowercase field names are the wire names.
type HealthView = { status: string; reason: string option }

module SessionHealth =

  let label = function
    | SessionHealth.Starting -> "Starting"
    | SessionHealth.Healthy -> "Healthy"
    | SessionHealth.Degraded _ -> "Degraded"
    | SessionHealth.Recovering _ -> "Recovering"
    | SessionHealth.Failed _ -> "Failed"

  /// The reason string, when the verdict carries one.
  let reason = function
    | SessionHealth.Starting
    | SessionHealth.Healthy -> None
    | SessionHealth.Degraded r
    | SessionHealth.Recovering r
    | SessionHealth.Failed r -> Some r

  /// One advisory line for text status output (get_fsi_status), matching the
  /// convention already used there for rebuild/self-host advisory lines.
  /// `None` for the quiet, common-case verdicts — never adds noise to Healthy.
  let describeForAgent (health: SessionHealth) : string option =
    match health with
    | SessionHealth.Starting
    | SessionHealth.Healthy -> None
    | SessionHealth.Degraded r -> Some (sprintf "⚠️  Health: Degraded — %s" r)
    | SessionHealth.Recovering r -> Some (sprintf "⚠️  Health: Recovering — %s" r)
    | SessionHealth.Failed r -> Some (sprintf "❌ Health: Failed — %s" r)

  /// JSON-friendly projection for HTTP APIs (`/api/sessions`).
  let toJson (health: SessionHealth) : HealthView =
    { status = label health; reason = reason health }

  /// Reuses the real warmup failure data (name + the actual error message
  /// warmup recorded) rather than inventing new prose that could drift from
  /// it — the auto-open failure text already exists and is good.
  let private autoOpenFailureReason (failures: WarmupOpenFailure list) =
    let detail =
      failures
      |> List.map (fun f -> sprintf "%s — %s" f.Name f.ErrorMessage)
      |> String.concat "; "
    sprintf "Warmup reported %d failed open(s): %s" (List.length failures) detail

  /// Each project that loaded through the manual fallback, with why. A session
  /// like that evaluates code fine, so it is Degraded, not Failed: it cannot
  /// run_app or hot reload, and its cause is worth reading before you try.
  let private fallbackReasons (projectRoles: ClassifiedProject list) : string list =
    projectRoles
    |> List.choose (fun project ->
      match project.LoadMode with
      | LoadMode.ManualFallback cause ->
        Some (sprintf "%s: %s" (System.IO.Path.GetFileName project.Path) (FallbackCause.describe cause))
      | LoadMode.EvaluatedWithConcerns concerns ->
        Some (sprintf "%s: %s" (System.IO.Path.GetFileName project.Path) (concerns |> List.map HostConcern.describe |> String.concat " "))
      | LoadMode.Evaluated -> None)

  /// Each project whose assembly was built with optimizations, worded once by
  /// `BuildOptimization.warning`. The session evaluates fine, so it is Degraded, not
  /// Failed: what it cannot promise is that a hot-reload patch reaches the caller.
  let private optimizedReasons (projectRoles: ClassifiedProject list) : string list =
    projectRoles
    |> List.choose (fun project ->
      BuildOptimization.warning (System.IO.Path.GetFileName project.Path) project.Build)

  let private nothingLoadedReason =
    "Session is Ready but nothing was loaded: 0 assemblies, 0 namespaces opened, though a project was resolved. " +
    "The project likely has never been built — run `dotnet build` on it, then hard_reset_fsi_session (rebuild=true)."

  /// The one place a session's actual usability is decided. Pure — no IO, no
  /// worker/daemon dependency — so the dashboard, MCP, and any future client
  /// all classify the exact same three facts into the exact same verdict.
  ///
  /// The single Degraded trigger is "a project was expected but NOTHING
  /// usable came out of warmup" — zero assemblies loaded AND zero namespaces
  /// opened. Both measured cases fit this exactly ("Warmup: 0 assemblies, 0
  /// opened, 1 failed" and the silent un-built-project variant). Live
  /// verification (see SessionHealthTests.fs) also proved the OBVIOUS-looking
  /// alternative — "any recorded FailedOpens is Degraded" — is wrong and
  /// noisy: a normal, freshly-`dotnet build`-ed single-entry-point project
  /// legitimately has nothing for auto-open to open (there is no other
  /// module/namespace to discover), so warmup records the exact same
  /// "no namespaces/modules were found to open" failure text as the broken
  /// case — yet its assembly DID load and evaluating fully-qualified code
  /// against it succeeds. The assemblies-loaded fact is what tells them
  /// apart, not the presence of a warmup failure entry.
  ///
  /// A bare/empty session (`projectRoles = []`) that loaded nothing is NOT
  /// degraded either — nothing was expected, so nothing is wrong.
  let classify
    (status: SessionLifecycleStatus)
    (projectRoles: ClassifiedProject list)
    (warmup: WarmupContext option)
    : SessionHealth =
    match status with
    | SessionLifecycleStatus.Faulted(reason, _) ->
      SessionHealth.Failed (FaultReason.describe reason)
    | SessionLifecycleStatus.HostCrashed(_, crash) ->
      SessionHealth.Failed (sprintf "%s %s" (HostCrash.describe crash) HostCrash.recovery)
    | SessionLifecycleStatus.Stopped ->
      SessionHealth.Failed "Session is stopped."
    | SessionLifecycleStatus.Starting _
    | SessionLifecycleStatus.Building _ ->
      SessionHealth.Starting
    | SessionLifecycleStatus.Restarting _ ->
      // A restart is a loss, not a cold start. The old worker's definitions and
      // unsaved buffers are gone; say so in the verdict every surface reads.
      SessionHealth.Recovering "The worker restarted; definitions and unsaved buffers it held are gone. Re-run them, then continue."
    | SessionLifecycleStatus.Ready _
    | SessionLifecycleStatus.Evaluating _ ->
      match fallbackReasons projectRoles @ optimizedReasons projectRoles with
      | _ :: _ as reasons -> SessionHealth.Degraded (String.concat " " reasons)
      | [] ->
      match warmup with
      // No warmup data available (yet) — nothing to be suspicious about;
      // don't invent a problem the daemon can't yet see.
      | None -> SessionHealth.Healthy
      | Some ctx ->
        let nothingLoaded =
          not (List.isEmpty projectRoles)
          && List.isEmpty ctx.AssembliesLoaded
          && List.isEmpty ctx.NamespacesOpened
        match nothingLoaded with
        | false -> SessionHealth.Healthy
        | true ->
          // Reuse the real warmup failure text when warmup recorded one
          // (both measured cases did) rather than inventing new prose;
          // fall back to a generic reason only if warmup somehow reported
          // no failure at all despite loading nothing.
          match ctx.FailedOpens with
          | _ :: _ as failures -> SessionHealth.Degraded (autoOpenFailureReason failures)
          | [] -> SessionHealth.Degraded nothingLoadedReason

  /// A rebuild that failed leaves the previous worker serving, so the lifecycle
  /// stays Ready and the worker verdict alone reads Healthy beside a build that
  /// never happened. This folds the rebuild record into that verdict: the
  /// session is degraded (usable, but running code that is not what the files
  /// say), and the build error is the reason. A reason the verdict already had
  /// is kept beside it, and a real fault outranks the note.
  let applyRebuild (rebuild: LastRebuild) (verdict: SessionHealth) : SessionHealth =
    let degraded (message: string) =
      match verdict with
      | SessionHealth.Failed _ -> verdict
      | SessionHealth.Degraded other -> SessionHealth.Degraded(sprintf "%s %s" message other)
      | SessionHealth.Recovering _
      | SessionHealth.Starting
      | SessionHealth.Healthy -> SessionHealth.Degraded message
    let failed (message: string) =
      match verdict with
      | SessionHealth.Failed _ -> verdict
      | SessionHealth.Degraded other -> SessionHealth.Failed(sprintf "%s %s" message other)
      | SessionHealth.Recovering _
      | SessionHealth.Starting
      | SessionHealth.Healthy -> SessionHealth.Failed message
    match rebuild with
    | LastRebuild.NeverRebuilt -> verdict
    | LastRebuild.Latest (RebuildOutcome.InProgress _) -> verdict
    | LastRebuild.Latest (RebuildOutcome.Succeeded _) -> verdict
    | LastRebuild.Latest (RebuildOutcome.FailedStillServing (error, _)) ->
      degraded (sprintf "The last rebuild failed, so the previous build is still serving. %s" (SageFsError.describeForAgent error))
    | LastRebuild.Latest (RebuildOutcome.FailedNotServing (error, _)) ->
      failed (sprintf "The last rebuild failed and no worker is serving this session. %s" (SageFsError.describeForAgent error))

  /// The health of a session, from the facts every surface already has: the
  /// worker it is running, what it loaded, what warmup said, and what its last
  /// requested rebuild did. Surfaces call this instead of `classify` so a failed
  /// rebuild cannot read Healthy on one and Degraded on another.
  let ofSession (info: SessionInfo) (warmup: WarmupContext option) : SessionHealth =
    classify info.Status info.ProjectRoles warmup |> applyRebuild info.Rebuild
