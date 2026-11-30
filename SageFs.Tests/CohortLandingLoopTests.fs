/// Item 14b of sagefs-multiagent-vision.md: `CohortOwner`'s effect-dispatch
/// loop is the KEYSTONE that makes a queued landing actually progress —
/// `Cohort.decide` (SageFs.Core/Cohort.fs, untouched by this item) only
/// returns `CohortEffect`s as data; `CohortOwner.handle` now performs them
/// via an injected `LandingPerformer` and posts the typed completion command
/// back onto its own mailbox. These tests drive a real landing end-to-end
/// through `CohortOwner.startWithPerformer` with FAKE, deterministic
/// performers — no real git, no real sessions — proving the wiring, not the
/// git/test integration (that is item 14c).
module SageFs.Tests.CohortLandingLoopTests

open System
open System.Threading.Tasks
open Expecto
open Expecto.Flip
open SageFs
open SageFs.Cohort
open SageFs.Measures
open SageFs.MemberTable
open SageFs.Features
open SageFs.Features.CohortLedger

let private silentLogger =
  { new SageFs.Utils.ILogger with
      member _.LogInfo _ = ()
      member _.LogDebug _ = ()
      member _.LogWarning _ = ()
      member _.LogError _ = () }

let private epoch = DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
let private fixedClock (at: DateTime) : unit -> DateTime = fun () -> at

/// Deterministic, distinct entropy per call, exactly `CohortOwnerTests`'s
/// helper — real landing ids are minted from this.
let private counterEntropy () : unit -> byte[] =
  let mutable n = 0
  fun () ->
    let bytes = BitConverter.GetBytes n
    n <- n + 1
    bytes

let private alice = MemberId.Minted "alice"
let private bob = MemberId.Minted "bob"

/// Every owner in this file is started `Machine`-scoped, which is exactly what
/// a v1 test cohort WAS: one machine-wide cohort, one conductor seat, one
/// landing queue. Passing `CohortScope.Machine` therefore leaves every
/// assertion below meaning what it was written to mean — the tests still talk
/// about the landing pipeline, not about scoping. The one test that IS about
/// scoping (two cohorts, independent queues) names its own scopes explicitly
/// instead of using this.
let private machine = CohortScope.Machine

/// Starts a landing-loop owner on `machine` with the given ledger and
/// performer. The scope is fixed here rather than threaded through each test
/// because no test in this file needs a second scope; the two-scope test
/// constructs its owners directly.
let private startOwner (ledger: LedgerPort<MemberId>) (performer: CohortOwner.LandingPerformer<MemberId>) : CohortOwner.Handle =
  CohortOwner.startWithPerformer silentLogger machine ledger (fixedClock epoch) (counterEntropy ()) (fun _ -> ([], [], [], 0L)) performer

/// An `Async<'a>` that never completes — used for effects a test deliberately
/// never wants to resolve (e.g. to freeze a landing mid-`Rebasing` so a
/// second, queued landing's state can be inspected without a timing race).
let private neverCompletes<'a> () : Async<'a> = Async.AwaitTask(TaskCompletionSource<'a>().Task)

/// A performer whose `Rebase` never completes; the other fields are never
/// meant to be reached by the scenarios that use this (nothing past
/// `Rebasing` can happen), so they also never complete — reaching them would
/// itself be a test bug, not a value worth returning.
let private frozenAtRebasePerformer : CohortOwner.LandingPerformer<MemberId> = {
  Rebase = fun _ _ _ -> neverCompletes ()
  ComputeAffected = fun _ _ _ -> neverCompletes ()
  RunTests = fun _ _ -> neverCompletes ()
  FastForward = fun _ _ _ -> neverCompletes ()
  Notify = fun _ _ -> ()
}

/// A performer that always succeeds. `Rebase` returns a DISTINCT new head
/// (`onto + "-rebased"`), NOT an echo of `onto` — a real rebase always
/// produces a fresh commit that differs from the base it sits on. This is the
/// regression guard for the HeadMoved bug: `decide` must compare the landing's
/// BASE (what it rebased onto) — not its rebased head — against IntegrationHead
/// at land time, so a landing whose head hasn't moved still reaches `Landed`.
/// An earlier echo here masked the bug entirely. `affectedTests`/`failingTests`/
/// `fastForwardSha` are injected so each test controls what gets verified.
let private happyPathPerformer
  (affectedTests: TestId list)
  (failingTests: TestId list)
  (fastForwardShaOf: string -> string)
  : CohortOwner.LandingPerformer<MemberId> =
  { Rebase = fun _ onto _ -> async { return Ok(onto + "-rebased") }
    ComputeAffected = fun _ _ _ -> async { return Ok affectedTests }
    RunTests = fun _ _ -> async { return Ok failingTests }
    FastForward = fun _ toSha _ -> async { return Ok(fastForwardShaOf toSha) }
    Notify = fun _ _ -> () }

/// Polls (via `Flush` + a short async sleep — never `Thread.Sleep`, never an
/// unbounded wait) until `check` holds or `deadline` passes. The effect
/// loop's completions arrive on the mailbox from background `Async.Start`
/// workers, not from any message the test itself posts, so there is no
/// single `Flush` that is guaranteed to observe the fully-settled state —
/// this is the standard "wait for eventual consistency" shape for that.
let rec private waitUntil (owner: CohortOwner.Handle) (deadline: DateTime) (describe: unit -> string) (check: unit -> bool) : Async<unit> =
  async {
    do! owner.Flush() |> Async.AwaitTask
    if check () then
      return ()
    elif DateTime.UtcNow > deadline then
      failtestf "condition not met within timeout: %s" (describe ())
    else
      do! Async.Sleep (TestTimeouts.asMs TestTimeouts.inProcessPoll)
      return! waitUntil owner deadline describe check
  }

let private defaultDeadline () = DateTime.UtcNow.Add TestTimeouts.patience

let private landingOf (owner: CohortOwner.Handle) (id: LandingId) : LandingRequest<MemberId> =
  owner.ReadCohortState().Landings
  |> Map.tryFind id
  |> Option.defaultWith (fun () -> failtestf "expected landing %A to exist" id)

/// Extracts the freshly-minted `LandingId` from a `RequestLanding` commit's
/// own events — `decide` always emits `LandingQueued(id, requester)` first
/// for an accepted `RequestLanding` (Cohort.fs).
let private landingIdFrom (events: CohortEvent<MemberId> list) : LandingId =
  events
  |> List.tryPick (function
    | CohortEvent.LandingQueued(id, _) -> Some id
    | _ -> None)
  |> Option.defaultWith (fun () -> failtestf "expected a LandingQueued event, got %A" events)

let private requestLanding (owner: CohortOwner.Handle) (who: MemberId) (statement: string) : Task<LandingId> =
  task {
    let! result = owner.Commit(CohortCommand.RequestLanding(who, [], [ "c1" ], statement, machine))
    match result with
    | Ok(events, _) -> return landingIdFrom events
    | Error err -> return failtestf "RequestLanding was refused: %A" err
  }

[<Tests>]
let cohortLandingLoopTests =
  testList "CohortLandingLoop" [

    testTask "WHY — a landing with no conflicts and no failing tests reaches Landed and moves IntegrationHead (item 14b)" {
      let ledger = InMemory.create<MemberId> ()
      let performer = happyPathPerformer [ TestId "t1" ] [] (fun toSha -> toSha + "-committed")
      use owner = startOwner ledger performer
      let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! landingId = requestLanding owner alice "land my change" |> Async.AwaitTask

      do!
        waitUntil owner (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf owner landingId).State) (fun () ->
          match (landingOf owner landingId).State with
          | LandingState.Landed _ -> true
          | _ -> false)

      match (landingOf owner landingId).State with
      | LandingState.Landed sha -> sha |> Expect.equal "the landed commit is the fast-forward of the REAL rebased head (onto -> onto-rebased -> onto-rebased-committed)" (nullSha + "-rebased-committed")
      | other -> failtestf "expected Landed, got %A" other

      owner.ReadCohortState().IntegrationHead
      |> Expect.equal "IntegrationHead moved to the landed commit" (nullSha + "-rebased-committed")

      owner.ReadCohortState().Queue
      |> Expect.equal "the landed landing is popped off the queue" []
    }

    testTask "WHY — a rebase conflict blocks the landing with the real conflicting files (item 14b)" {
      let ledger = InMemory.create<MemberId> ()
      let performer = {
        frozenAtRebasePerformer with
          Rebase = fun _ _ _ -> async { return Error [ "Conflicting.fs" ] }
      }
      use owner = startOwner ledger performer
      let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! landingId = requestLanding owner alice "land my change" |> Async.AwaitTask

      do!
        waitUntil owner (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf owner landingId).State) (fun () ->
          match (landingOf owner landingId).State with
          | LandingState.Blocked _ -> true
          | _ -> false)

      match (landingOf owner landingId).State with
      | LandingState.Blocked(LandingBlocker.RebaseConflict files, NextAction.RebaseAndResubmit) ->
        files |> Expect.equal "the blocker names the real conflicting file" [ "Conflicting.fs" ]
      | other -> failtestf "expected Blocked(RebaseConflict, RebaseAndResubmit), got %A" other
    }

    testTask "WHY — a failing test blocks the landing with the failing TestIds (item 14b)" {
      let ledger = InMemory.create<MemberId> ()
      let failing = [ TestId "SomeTest.fails" ]
      let performer = happyPathPerformer [ TestId "SomeTest.fails" ] failing (fun toSha -> toSha + "-committed")
      use owner = startOwner ledger performer
      let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! landingId = requestLanding owner alice "land my change" |> Async.AwaitTask

      do!
        waitUntil owner (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf owner landingId).State) (fun () ->
          match (landingOf owner landingId).State with
          | LandingState.Blocked _ -> true
          | _ -> false)

      match (landingOf owner landingId).State with
      | LandingState.Blocked(LandingBlocker.FailingTests fails, NextAction.FixTests fixTests) ->
        fails |> Expect.equal "the blocker names the failing test" failing
        fixTests |> Expect.equal "the next action names the same failing test" failing
      | other -> failtestf "expected Blocked(FailingTests, FixTests), got %A" other
    }

    testTask "WHY — an INCONCLUSIVE verification (couldn't run the tests, NOT a real failure) blocks with Inconclusive, is popped from the queue, and lets the next landing advance — it never jams the serial queue (Gap 3, roast-7 mode-shift)" {
      let ledger = InMemory.create<MemberId> ()
      // Rebase and ComputeAffected succeed; the verifier cannot reach a verdict
      // (e.g. the integration session is still warming up after the rebase
      // rebuild). This is `Error`, distinct from `Ok failingTests`.
      let performer =
        { happyPathPerformer [ TestId "t1" ] [] (fun toSha -> toSha + "-committed") with
            RunTests = fun _ _ -> async { return Error "integration session still warming up" } }
      use owner = startOwner ledger performer
      let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! _ = owner.Commit(CohortCommand.Join(bob, JoinableRole.Verifier, None, machine))
      let! landingA = requestLanding owner alice "A" |> Async.AwaitTask
      let! landingB = requestLanding owner bob "B" |> Async.AwaitTask

      // A cannot verify -> Blocked(Inconclusive) and is popped; B then ADVANCES
      // (proving the queue un-jammed) and hits the same inconclusive. If a
      // blocked landing jammed the queue, B would stay Queued forever and this
      // would time out.
      do!
        waitUntil owner (defaultDeadline ())
          (fun () -> sprintf "A=%A B=%A" (landingOf owner landingA).State (landingOf owner landingB).State)
          (fun () ->
            match (landingOf owner landingA).State, (landingOf owner landingB).State with
            | LandingState.Blocked(LandingBlocker.Inconclusive _, _), LandingState.Blocked(LandingBlocker.Inconclusive _, _) -> true
            | _ -> false)

      match (landingOf owner landingA).State with
      | LandingState.Blocked(LandingBlocker.Inconclusive reason, NextAction.RebaseAndResubmit) ->
        reason |> Expect.stringContains "the blocker carries the verifier's own reason, not a fabricated test failure" "warming up"
      | other -> failtestf "expected Blocked(Inconclusive, RebaseAndResubmit), got %A" other

      owner.ReadCohortState().Queue
      |> Expect.equal "an inconclusive landing is popped (it never jams the serial queue); B advanced past it and was popped too" []
    }

    testTask "WHY — a second queued landing does not start rebasing while the first is still in flight (item 14b, strict FIFO)" {
      let ledger = InMemory.create<MemberId> ()
      // `Rebase` never completes, so landing A is pinned in `Rebasing`
      // forever — this removes any timing race from the assertion below:
      // `decide`'s own `advanceQueue` (Cohort.fs, untouched) is what keeps B
      // at `Queued`, not luck about how fast a fake async resolves.
      use owner = startOwner ledger frozenAtRebasePerformer
      let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! _ = owner.Commit(CohortCommand.Join(bob, JoinableRole.Verifier, None, machine))
      let! landingA = requestLanding owner alice "A" |> Async.AwaitTask
      let! landingB = requestLanding owner bob "B" |> Async.AwaitTask

      match (landingOf owner landingA).State with
      | LandingState.Rebasing _ -> ()
      | other -> failtestf "expected landing A to be Rebasing, got %A" other

      match (landingOf owner landingB).State with
      | LandingState.Queued -> ()
      | other -> failtestf "expected landing B to still be Queued while A is in flight, got %A" other

      owner.ReadCohortState().Queue
      |> Expect.equal "the queue is strictly FIFO: A in front, B behind it" [ landingA; landingB ]
    }

    testTask "WHY — a real FAILING test blocks THIS landing but is POPPED so it never dead-locks the cohort: the next landing advances past it, just like an inconclusive one (roast-10 queue-jam fix)" {
      let ledger = InMemory.create<MemberId> ()
      // Rebase + ComputeAffected succeed and the run reaches a verdict where a
      // test GENUINELY fails (Ok [failing], distinct from an Error/inconclusive).
      let failing = [ TestId "SomeTest.fails" ]
      let performer = happyPathPerformer failing failing (fun toSha -> toSha + "-committed")
      use owner = startOwner ledger performer
      let! _ = owner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! _ = owner.Commit(CohortCommand.Join(bob, JoinableRole.Verifier, None, machine))
      let! landingA = requestLanding owner alice "A" |> Async.AwaitTask
      let! landingB = requestLanding owner bob "B" |> Async.AwaitTask

      // A fails a real test -> Blocked(FailingTests) and is POPPED; B then
      // ADVANCES (proving the queue un-jammed) and hits the same failing test.
      // Before the fix, A's FailingTests head was never popped, so B stayed
      // Queued forever and this would time out — one member's failing test
      // dead-locking every other member's landing.
      do!
        waitUntil owner (defaultDeadline ())
          (fun () -> sprintf "A=%A B=%A" (landingOf owner landingA).State (landingOf owner landingB).State)
          (fun () ->
            match (landingOf owner landingA).State, (landingOf owner landingB).State with
            | LandingState.Blocked(LandingBlocker.FailingTests _, _), LandingState.Blocked(LandingBlocker.FailingTests _, _) -> true
            | _ -> false)

      match (landingOf owner landingA).State with
      | LandingState.Blocked(LandingBlocker.FailingTests fails, NextAction.FixTests fixTests) ->
        fails |> Expect.equal "the blocker names the real failing test" failing
        fixTests |> Expect.equal "the next action is FixTests (fix the code and resubmit), not RebaseAndResubmit" failing
      | other -> failtestf "expected Blocked(FailingTests, FixTests), got %A" other

      owner.ReadCohortState().Queue
      |> Expect.equal "a failing landing is popped (it never jams the serial queue); B advanced past it and was popped too" []
    }

    testTask "WHY — two cohorts with DIFFERENT scopes run their landing queues independently: one scope's queue, landings and conductor seat are invisible to the other, and a command addressed across scopes is refused by name" {
      // The property the scope feature exists to provide. Before it, the
      // daemon held exactly ONE cohort for its whole lifetime, so an agent
      // working one repository was in the same landing queue as — and shared a
      // conductor seat with — an agent working an unrelated one.
      //
      // ONE ledger, TWO owners over it: that is what makes this a test of
      // scoping rather than of two separately-allocated ledgers. Each owner
      // reads only its own scope's rows (`startCore`'s `ledger.ReadAll scope`)
      // and appends into the scope its commands carry, so if the cohort were
      // still machine-global both owners would replay both owners' rows.
      let repo = CohortScope.Repository "/home/will/Work/SageFs"
      let other = CohortScope.Repository "/home/will/Work/nehemiah"
      let ledger = InMemory.create<MemberId> ()

      // Both performers are FROZEN at `Rebase`: the landing reaches `Rebasing`
      // and stays there. So "A's landing is progressing" is not something this
      // test proves, and it never has to — the point is that each cohort sees
      // exactly its own queue. No `waitUntil` anywhere below, so no timing.
      use repoOwner =
        CohortOwner.startWithPerformer silentLogger repo ledger (fixedClock epoch) (counterEntropy ()) (fun _ -> ([], [], [], 0L)) frozenAtRebasePerformer
      use otherOwner =
        CohortOwner.startWithPerformer silentLogger other ledger (fixedClock epoch) (counterEntropy ()) (fun _ -> ([], [], [], 0L)) frozenAtRebasePerformer

      // Each cohort opens at ITS OWN scope — the same way a daemon derives one
      // from a caller's working directory — and admits a DIFFERENT conductor.
      // The seat is read through `Cohort.Authority.present`, the ONLY door onto
      // it (§4.2), never off the binding's raw shape.
      let! openedRepo = repoOwner.Commit(CohortCommand.OpenCohort repo)
      let! openedOther = otherOwner.Commit(CohortCommand.OpenCohort other)
      [ openedRepo; openedOther ]
      |> List.forall (function Ok _ -> true | Error _ -> false)
      |> Expect.isTrue "both cohorts opened at their own scope; neither OpenCohort was refused"

      let! _ = repoOwner.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, repo))
      let! _ = otherOwner.Commit(CohortCommand.Join(bob, JoinableRole.Verifier, None, other))

      // A landing in ONE cohort, and nothing at all in the other. The id comes
      // off the `RequestLanding` commit's own `LandingQueued` event, so a
      // refused request fails here by name rather than quietly comparing an
      // empty queue against an empty id.
      let! queued = repoOwner.Commit(CohortCommand.RequestLanding(alice, [], [ "c1" ], "land in the SageFs cohort", repo))
      let repoLandingId =
        match queued with
        | Ok(events, _) -> landingIdFrom events
        | Error err -> failtestf "RequestLanding in the SageFs cohort was refused: %A" err

      (repoOwner.ReadCohortState().Queue)
      |> Expect.equal "the cohort that queued the landing holds exactly that landing in its queue" [ repoLandingId ]

      (otherOwner.ReadCohortState().Queue)
      |> Expect.equal "the other cohort's queue is empty: a landing queued in one scope is invisible in the other" []

      (otherOwner.ReadCohortState().Landings)
      |> Expect.equal "the other cohort has no record of the landing at all — not a copy, not a peek" Map.empty

      // The conductor seat is per-scope too. Alice is conductor HERE because
      // she joined this cohort first; bob is conductor THERE for the same
      // reason. Neither seat leaks across — and note alice is not even a MEMBER
      // of the other cohort, so she resolves `Anonymous` there, not `Member`.
      let repoState = repoOwner.ReadCohortState()
      let otherState = otherOwner.ReadCohortState()
      let seatOf who state =
        match Cohort.Authority.present who state with
        | Authority.Conductor _ -> "conductor"
        | Authority.Member _ -> "member"
        | Authority.Anonymous -> "anonymous"

      (seatOf alice repoState, seatOf alice otherState)
      |> Expect.equal "alice is conductor of the cohort she joined and of no other" ("conductor", "anonymous")

      (seatOf bob otherState, seatOf bob repoState)
      |> Expect.equal "bob is conductor of his own cohort and of no other" ("conductor", "anonymous")

      // Nor is the progress made in one cohort visible in the other: the frozen
      // performer drove `repo`'s landing out of `Queued`, and `other`'s
      // IntegrationHead is untouched by it.
      match (landingOf repoOwner repoLandingId).State with
      | LandingState.Rebasing _ -> ()
      | wrongState -> failtestf "expected the SageFs cohort's landing to be Rebasing, got %A" wrongState

      otherState.IntegrationHead
      |> Expect.equal "the other cohort's integration head is untouched by a landing in this one" nullSha

      // A command addressed ACROSS scopes is refused BY NAME rather than
      // applied to the wrong cohort — the check that makes two cohorts on one
      // daemon safe rather than merely separate.
      let! crossed = repoOwner.Commit(CohortCommand.Join(bob, JoinableRole.Verifier, None, other))
      match crossed with
      | Error(CohortError.WrongCohortScope(requested, cohort)) ->
        (requested, cohort) |> Expect.equal "the refusal names both the scope asked for and the scope actually addressed" (other, repo)
      | Ok _ -> failtest "a Join carrying another cohort's scope was APPLIED instead of refused"
      | Error wrongErr -> failtestf "expected WrongCohortScope, got %A" wrongErr

      repoState.Scope |> Expect.equal "the cohort records the scope it was opened at" repo
      otherState.Scope |> Expect.equal "the other cohort records its own scope, not this one's" other
    }
  ]

/// An owner started over a ledger that ends mid-landing. `replayAuditIn` discards effects, so before this the head
/// landing's work died with the old owner and nothing ever finished it: the landing stayed `Rebasing` or `Verifying`
/// and every landing behind it waited for good. The first owner here stands in for the daemon before an upgrade; it is
/// disposed with its effect still in flight, and the second owner is the daemon after it.
[<Tests>]
let cohortOwnerRestartTests =
  testList "CohortOwner restart with a landing in flight" [

    testTask "WHY — a head landing left Verifying is recorded inconclusive on restart, and the landing behind it starts" {
      let ledger = InMemory.create<MemberId> ()
      let stopsInVerification = { frozenAtRebasePerformer with Rebase = fun _ onto _ -> async { return Ok(onto + "-rebased") } }
      let first = startOwner ledger stopsInVerification
      let! _ = first.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! _ = first.Commit(CohortCommand.Join(bob, JoinableRole.Implementer, None, machine))
      let! head = requestLanding first alice "the head landing"
      let! behind = requestLanding first bob "the landing behind it"
      do!
        waitUntil first (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf first head).State) (fun () ->
          match (landingOf first head).State with
          | LandingState.Verifying _ -> true
          | _ -> false)
      (first :> IDisposable).Dispose()

      use second = startOwner ledger frozenAtRebasePerformer
      do!
        waitUntil second (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf second head).State) (fun () ->
          match (landingOf second head).State with
          | LandingState.Blocked _ -> true
          | _ -> false)
      (landingOf second head).State
      |> Expect.equal "the cut-off verification is recorded as inconclusive, with the restart named"
           (LandingState.Blocked(LandingBlocker.Inconclusive CohortOwner.restartedDuringVerification, NextAction.RebaseAndResubmit))
      match (landingOf second behind).State with
      | LandingState.Rebasing _ -> ()
      | other -> failtestf "the landing behind it should have started, it is %A" other
      // A ledger row, so the next replay agrees with what this owner holds.
      let replayed = replayIn machine (ledger.ReadAll machine)
      replayed.Landings.[head].State |> Expect.equal "a replay of the ledger reaches the same verdict" (landingOf second head).State
    }

    testTask "WHY — a head landing left Rebasing is rebased again on restart and goes on to land" {
      let ledger = InMemory.create<MemberId> ()
      let first = startOwner ledger frozenAtRebasePerformer
      let! _ = first.Commit(CohortCommand.Join(alice, JoinableRole.Implementer, None, machine))
      let! head = requestLanding first alice "the head landing"
      do!
        waitUntil first (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf first head).State) (fun () ->
          match (landingOf first head).State with
          | LandingState.Rebasing _ -> true
          | _ -> false)
      (first :> IDisposable).Dispose()

      use second = startOwner ledger (happyPathPerformer [ TestId "t1" ] [] (fun toSha -> toSha + "-committed"))
      do!
        waitUntil second (defaultDeadline ()) (fun () -> sprintf "%A" (landingOf second head).State) (fun () ->
          match (landingOf second head).State with
          | LandingState.Landed _ -> true
          | _ -> false)
      second.ReadCohortState().Queue |> Expect.equal "the landing left the queue" []
    }

    testCase "WHY — restartRecovery re-drives a Rebasing head, settles a Verifying one, and leaves the rest alone" <| fun _ ->
      let state = CohortState.forScope machine
      let lid = LandingId "l-1"
      let withHead (landingState: LandingState<MemberId>) =
        let request =
          { Id = lid; Requester = alice; Claims = []; Commits = [ "c1" ]; BaseAtQueue = "h1"
            Statement = (match Statement.tryCreate "s" with Ok s -> s | Error e -> failwith e)
            State = landingState; FastForwardAttempts = 0; Settlement = LandingSettlement.Unsettled }
        { state with Landings = Map.add lid request state.Landings; Queue = [ lid ] }
      CohortOwner.restartRecovery (withHead (LandingState.Rebasing "h1"))
      |> Expect.equal "a rebase is run again onto the same head" (CohortOwner.RestartRecovery.Redrive(CohortEffect.Rebase(lid, "h1", [ "c1" ])))
      CohortOwner.restartRecovery (withHead (LandingState.Verifying("h1", "r1", 2, 1)))
      |> Expect.equal "a verification is settled inconclusive"
           (CohortOwner.RestartRecovery.Settle(CohortCommand.VerificationInconclusive(lid, CohortOwner.restartedDuringVerification, machine)))
      CohortOwner.restartRecovery (withHead (LandingState.Landed "x"))
      |> Expect.equal "a settled head has nothing in flight" CohortOwner.RestartRecovery.NothingInFlight
      CohortOwner.restartRecovery state
      |> Expect.equal "an empty queue has nothing in flight" CohortOwner.RestartRecovery.NothingInFlight
  ]
