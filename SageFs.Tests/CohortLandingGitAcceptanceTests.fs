/// Item 14c of sagefs-multiagent-vision.md — LIVE end-to-end acceptance test:
/// this is the one place that proves `request_landing` actually rebases a
/// member's commits, verifies them, and fast-forwards them onto a
/// per-cohort integration branch using REAL `git` subprocesses, not fakes.
///
/// What is REAL here:
///  - `Rebase`  → the real `SageFs.Features.CohortGit.rebase`, run against a
///    real integration git worktree of a real throwaway temp repo.
///  - `FastForward` → the real `SageFs.Features.CohortGit.fastForwardBranch`,
///    run against that same temp repo's main checkout.
///  - The cohort state machine (`Cohort.decide`) and its effect-dispatch
///    loop (`CohortOwner.startWithPerformer`) — untouched by this item,
///    driving the real performer exactly as production's DaemonMode.fs does.
///
/// What is STUBBED (documented, not real, and explicitly allowed by this
/// item's brief): `ComputeAffected` and `RunTests` return `[]` (no tests) —
/// there is no live FSI session or discovered test suite in a throwaway git
/// fixture, and item 14d's `CohortLandingVerify.runTestsInSession` requires
/// one. Production's DaemonMode.fs wires those to the real live-testing
/// session (see the performer built there); this test only proves the git
/// mechanics, which is item 14c's actual, stated risk.
///
/// Test-repo topology, once per test:
///   - A throwaway temp repo (never the SageFs repo, never the live daemon)
///     with one base commit C0 on `main`.
///   - A real integration git worktree, checked out on a fresh branch
///     `sagefs-cohort-test` at C0 — the same shape `set_integration_ref`
///     (Mcp.fs) produces at runtime, built here directly with
///     `CohortGit.addWorktree` since this test drives the git mechanics
///     without a daemon.
///   - "The member's commit" is made on a SEPARATE local branch
///     (`member-work`) checked out IN the integration worktree, off the
///     same base — never committed directly onto `sagefs-cohort-test`
///     itself (committing directly onto the shared branch would advance
///     its ref immediately, as a side effect of the commit, making the
///     later "landing" a no-op that proves nothing). `member-work` is what
///     stays checked out when the landing's `Rebase` effect fires —
///     matching `CohortGit.rebase`'s documented contract, "rebases the
///     checked-out branch in repoDir".
///
/// The performer here is honest: `Rebase` returns the REAL rebased head and
/// `FastForward` targets decide's `toSha`. `Cohort.decide`'s
/// `LandingState.Verifying` carries `base` and `rebasedHead` separately, so
/// its land-time HeadMoved guard compares the BASE (what the landing rebased
/// onto) against `IntegrationHead` — not the rebased head, which is always a
/// fresh commit and would misfire HeadMoved on every real landing. (An
/// earlier version conflated the two, worked around in the performer; the
/// root cause is now fixed in the state machine.)
module SageFs.Tests.CohortLandingGitAcceptanceTests

open System
open System.Diagnostics
open System.IO
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open SageFs
open SageFs.Cohort
open SageFs.MemberTable
open SageFs.Features
open SageFs.Features.CohortLedger

module Integration = SageFs.Tests.TestInfrastructure.Integration

let private silentLogger =
  { new SageFs.Utils.ILogger with
      member _.LogInfo _ = ()
      member _.LogDebug _ = ()
      member _.LogWarning _ = ()
      member _.LogError _ = () }

let private epoch = DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
let private fixedClock (at: DateTime) : unit -> DateTime = fun () -> at

let private counterEntropy () : unit -> byte[] =
  let mutable n = 0
  fun () ->
    let bytes = BitConverter.GetBytes n
    n <- n + 1
    bytes

let private alice = MemberId.Minted "alice"

/// The cohort this file drives is `Machine`. A v1 cohort WAS machine-wide —
/// there was no scope anywhere in the ledger — so every assertion below means
/// exactly what it was written to mean; none of this file's invariants (landing
/// git mechanics, the rebase/fast-forward path) are about scoping. Bound once
/// here rather than repeated at each `startWithPerformer` call.
let private scope = CohortScope.Machine

let private gitAvailable () : bool =
  try
    let psi =
      ProcessStartInfo(
        "git", "--version",
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false)
    SageFs.Tests.TestInfrastructure.SpawnEnvironment.apply psi
    use proc = Process.Start psi
    proc.WaitForExit(TestTimeouts.childExit) |> ignore
    proc.HasExited && proc.ExitCode = 0
  with _ -> false

/// Independent oracle: a SEPARATE, minimal git-process invocation from
/// `CohortGit`'s own (mirrors `CohortGitTests.fs`'s discipline) — fixture
/// setup and the final "did the integration branch really get the member's
/// commit" verification never go through `CohortGit`, so a bug shared by
/// both implementations can't hide.
let private git (dir: string) (args: string list) : Async<string> =
  async {
    let psi =
      ProcessStartInfo(
        "git",
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        WorkingDirectory = dir)
    for a in args do psi.ArgumentList.Add a
    SageFs.Tests.TestInfrastructure.SpawnEnvironment.apply psi
    use proc = new Process(StartInfo = psi)
    proc.Start() |> ignore
    let! stdout = proc.StandardOutput.ReadToEndAsync() |> Async.AwaitTask
    let! stderr = proc.StandardError.ReadToEndAsync() |> Async.AwaitTask
    do! proc.WaitForExitAsync() |> Async.AwaitTask
    match proc.ExitCode with
    | 0 -> return stdout.Trim()
    | code -> return failwithf "git %s failed (%d) in %s: %s" (String.concat " " args) code dir stderr
  }

let private initRepo (dir: string) : Async<unit> =
  async {
    let! _ = git dir [ "init"; "--quiet"; "-b"; "main" ]
    let! _ = git dir [ "config"; "user.email"; "sagefs-test@example.com" ]
    let! _ = git dir [ "config"; "user.name"; "SageFs Test" ]
    return ()
  }

let private writeAndCommit (dir: string) (relPath: string) (content: string) (message: string) : Async<unit> =
  async {
    let full = Path.Combine(dir, relPath)
    let parent = Path.GetDirectoryName full
    if not (String.IsNullOrEmpty parent) then Directory.CreateDirectory parent |> ignore
    File.WriteAllText(full, content)
    let! _ = git dir [ "add"; relPath ]
    let! _ = git dir [ "commit"; "--quiet"; "-m"; message ]
    return ()
  }

/// The real, production-shaped `LandingPerformer` for this test: `Rebase`
/// and `FastForward` are the real `CohortGit` functions against the real
/// temp repo (with the DISCOVERED GAP workaround from this file's header —
/// exactly mirroring `DaemonMode.fs`'s production performer);
/// `ComputeAffected`/`RunTests` are the documented stubs (see this file's
/// header).
let private gitBackedPerformer (integrationWorktree: string) (mainRepo: string) (branch: string) : CohortOwner.LandingPerformer<MemberId> =
  { Rebase = fun _ onto commits ->
      async {
        let! result = CohortGit.rebaseCommitsOnto (DirPath integrationWorktree) onto commits
        match result with
        | Ok realNewHead -> return Ok realNewHead
        | Error files -> return Error files
      }
    ComputeAffected = fun _ _ _ -> async { return Ok [] }
    RunTests = fun _ _ -> async { return Ok [] }
    FastForward = fun _ toSha expectedOld -> async { return! CohortGit.fastForwardBranch mainRepo branch toSha expectedOld }
    Notify = fun _ _ -> () }

/// Poll cadence for `waitUntil` below — named rather than a bare literal, so
/// the cadence and the give-up bound (`landingWaitBudget`) are independently
/// visible at their use site.
let private landingWaitPoll = SageFs.Tests.TestTimeouts.pollLanding

/// Give-up bound for a real-git-backed landing to reach a terminal state
/// (Landed or Blocked). Generous relative to `landingWaitPoll` because each
/// poll drives real `git` subprocesses (rebase/fast-forward), not an
/// in-memory check.
let private landingWaitBudget = SageFs.Tests.TestTimeouts.landingBudget

/// Polls (via `Flush` + a short async sleep, never `Thread.Sleep`) until
/// `check` holds or `deadline` passes — completions from the real git
/// subprocesses arrive on the mailbox from background `Async.Start` workers,
/// same pattern as `CohortLandingLoopTests.fs`'s `waitUntil`.
let rec private waitUntil (owner: CohortOwner.Handle) (deadline: DateTime) (describe: unit -> string) (check: unit -> bool) : Async<unit> =
  async {
    do! owner.Flush() |> Async.AwaitTask
    if check () then
      return ()
    elif DateTime.UtcNow > deadline then
      failtestf "condition not met within timeout: %s" (describe ())
    else
      do! Async.Sleep landingWaitPoll
      return! waitUntil owner deadline describe check
  }

let private defaultDeadline () = DateTime.UtcNow.Add landingWaitBudget

let private landingOf (owner: CohortOwner.Handle) (id: LandingId) : LandingRequest<MemberId> =
  owner.ReadCohortState().Landings
  |> Map.tryFind id
  |> Option.defaultWith (fun () -> failtestf "expected landing %A to exist" id)

let private landingIdFrom (events: CohortEvent<MemberId> list) : LandingId =
  events
  |> List.tryPick (function
    | CohortEvent.LandingQueued(id, _) -> Some id
    | _ -> None)
  |> Option.defaultWith (fun () -> failtestf "expected a LandingQueued event, got %A" events)

let private requestLanding (owner: CohortOwner.Handle) (who: MemberId) (commits: string list) (statement: string) : Task<LandingId> =
  task {
    let! result = owner.Commit(CohortCommand.RequestLanding(who, [], commits, statement, scope))
    match result with
    | Ok(events, _) -> return landingIdFrom events
    | Error err -> return failtestf "RequestLanding was refused: %A" err
  }

[<Tests>]
let tests =
  Integration.hostList "CohortLandingGit" [

    if not (gitAvailable ()) then
      testCase "git must be available on PATH" <| fun () ->
        failtest "git is not available on PATH — item 14c's real landing pipeline requires a real git executable"
    else

    yield! [

      testTask "WHY — request_landing really rebases, verifies, and fast-forwards a member's commit onto the integration branch (item 14c, real git)" {
        let mainRepo = Directory.CreateTempSubdirectory("cohort14c-main-").FullName
        let worktreeParent = Directory.CreateTempSubdirectory("cohort14c-wt-").FullName
        let integrationWorktree = Path.Combine(worktreeParent, "integration")
        let branch = "sagefs-cohort-test"
        try
          // ── Fixture: base commit, then the real integration worktree ──
          do! initRepo mainRepo
          do! writeAndCommit mainRepo "shared.txt" "base\n" "base commit"
          let! c0 = git mainRepo [ "rev-parse"; "HEAD" ]
          let! addResult = CohortGit.addWorktree mainRepo integrationWorktree branch c0
          match addResult with
          | Error e -> failtestf "fixture setup: addWorktree failed: %s" e
          | Ok () -> ()

          // "The member's commit" — on a SEPARATE local branch checked out
          // in the integration worktree (see this file's header: committing
          // directly onto `branch` would advance its ref immediately as a
          // side effect of the commit, making the later "landing" a no-op).
          let! _ = git integrationWorktree [ "checkout"; "-b"; "member-work" ]
          do! writeAndCommit integrationWorktree "member-feature.txt" "member work\n" "member commit"
          let! memberSha = git integrationWorktree [ "rev-parse"; "HEAD" ]

          // ── Drive the real cohort state machine + real performer ──
          let ledger = InMemory.create<MemberId> ()
          let performer = gitBackedPerformer integrationWorktree mainRepo branch
          use owner = CohortOwner.startWithPerformer silentLogger scope ledger (fixedClock epoch) (counterEntropy ()) (fun _ -> ([], [], [], 0L)) performer
          let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, scope)) // alice: first joiner, becomes conductor
          let! setHeadResult = owner.Commit(CohortCommand.SetIntegrationHead(alice, c0, scope))
          setHeadResult |> Result.isOk |> Expect.isTrue "the conductor can configure the integration head"

          let! landingId = requestLanding owner alice [ memberSha ] "land the member's feature" |> Async.AwaitTask

          do!
            waitUntil owner (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf owner landingId).State) (fun () ->
              match (landingOf owner landingId).State with
              | LandingState.Landed _ -> true
              | LandingState.Blocked _ -> true // fail fast with a real reason rather than timing out
              | _ -> false)

          match (landingOf owner landingId).State with
          | LandingState.Landed landedSha ->
            landedSha |> Expect.equal "the landed sha is the member's real commit sha" memberSha
          | LandingState.Blocked(blocker, _) -> failtestf "expected Landed, landing was Blocked: %A" blocker
          | other -> failtestf "expected Landed, got %A" other

          owner.ReadCohortState().IntegrationHead
          |> Expect.equal "IntegrationHead moved to the member's commit" memberSha
          owner.ReadCohortState().Queue
          |> Expect.equal "the landed landing is popped off the queue" []

          // ── Independent oracle verification: real `git log` on the real branch ──
          let! branchSha = git mainRepo [ "rev-parse"; sprintf "refs/heads/%s" branch ]
          branchSha |> Expect.equal "the integration branch's ref now points at the member's commit" memberSha
          let! log = git mainRepo [ "log"; branch; "--oneline" ]
          log.Contains "member commit" |> Expect.isTrue "the integration branch's real git log contains the member's commit"

          // ── Worktree left clean ──
          let! status = git integrationWorktree [ "status"; "--porcelain" ]
          status |> Expect.isEmpty "the integration worktree is clean after a successful landing"
        finally
          (try Directory.Delete(mainRepo, true) with _ -> ())
          (try Directory.Delete(worktreeParent, true) with _ -> ())
      }

      testTask "WHY — a real rebase conflict blocks the landing, and the integration branch is left untouched (item 14c, real git)" {
        let mainRepo = Directory.CreateTempSubdirectory("cohort14c-conflict-main-").FullName
        let worktreeParent = Directory.CreateTempSubdirectory("cohort14c-conflict-wt-").FullName
        let integrationWorktree = Path.Combine(worktreeParent, "integration")
        let branch = "sagefs-cohort-conflict"
        try
          do! initRepo mainRepo
          do! writeAndCommit mainRepo "shared.txt" "base\n" "base commit"
          let! c0 = git mainRepo [ "rev-parse"; "HEAD" ]
          let! addResult = CohortGit.addWorktree mainRepo integrationWorktree branch c0
          match addResult with
          | Error e -> failtestf "fixture setup: addWorktree failed: %s" e
          | Ok () -> ()

          // The member's commit, on a SEPARATE local branch checked out in
          // the integration worktree (see this file's header — same reason
          // as the happy-path test), edits shared.txt.
          let! _ = git integrationWorktree [ "checkout"; "-b"; "member-work" ]
          do! writeAndCommit integrationWorktree "shared.txt" "member change\n" "member commit"
          let! memberSha = git integrationWorktree [ "rev-parse"; "HEAD" ]

          // The conductor independently advances the integration head (in the
          // MAIN repo's own checkout of `main`) with a CONFLICTING edit to the
          // same file — this is what makes the later rebase onto the new head
          // a real conflict, not a fast-forward no-op.
          do! writeAndCommit mainRepo "shared.txt" "conductor change\n" "conductor commit"
          let! c1 = git mainRepo [ "rev-parse"; "main" ]

          let ledger = InMemory.create<MemberId> ()
          let performer = gitBackedPerformer integrationWorktree mainRepo branch
          use owner = CohortOwner.startWithPerformer silentLogger scope ledger (fixedClock epoch) (counterEntropy ()) (fun _ -> ([], [], [], 0L)) performer
          let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, scope))
          let! setHeadResult = owner.Commit(CohortCommand.SetIntegrationHead(alice, c1, scope))
          setHeadResult |> Result.isOk |> Expect.isTrue "the conductor can configure the integration head"

          let! landingId = requestLanding owner alice [ memberSha ] "land the member's conflicting feature" |> Async.AwaitTask

          do!
            waitUntil owner (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf owner landingId).State) (fun () ->
              match (landingOf owner landingId).State with
              | LandingState.Blocked _ -> true
              | LandingState.Landed _ -> true // fail fast with a real reason rather than timing out
              | _ -> false)

          match (landingOf owner landingId).State with
          | LandingState.Blocked(LandingBlocker.RebaseConflict files, NextAction.RebaseAndResubmit) ->
            files |> Expect.equal "the real conflicting file is named" [ "shared.txt" ]
          | LandingState.Landed sha -> failtestf "expected a rebase conflict to block the landing, but it Landed at %s" sha
          | other -> failtestf "expected Blocked(RebaseConflict, RebaseAndResubmit), got %A" other

          // The integration branch must be untouched — FastForward was never
          // dispatched because the rebase never even reached Verifying.
          let! branchSha = git mainRepo [ "rev-parse"; sprintf "refs/heads/%s" branch ]
          branchSha |> Expect.equal "the integration branch ref is untouched by a blocked landing" c0
          owner.ReadCohortState().IntegrationHead
          |> Expect.equal "IntegrationHead is untouched by a blocked landing" c1

          // The integration worktree itself must be clean — CohortGit.rebase
          // always aborts a genuinely-in-progress rebase before returning.
          let! status = git integrationWorktree [ "status"; "--porcelain" ]
          status |> Expect.isEmpty "the integration worktree is clean after an aborted rebase"
        finally
          (try Directory.Delete(mainRepo, true) with _ -> ())
          (try Directory.Delete(worktreeParent, true) with _ -> ())
      }
    ]
  ]
