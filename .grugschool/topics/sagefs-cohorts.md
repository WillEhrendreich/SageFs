---
tier: 5
concepts: present-seats, bounded-rows, owner-subscription, heartbeat-proof, snapshot-cache-guard
covers: SageFs/DashboardFragments.fs, SageFs.Core/Features/CohortBoundedView.fs, SageFs/DaemonMode.fs, SageFs/DashboardConnection.fs, SageFs/Dashboard.fs, SageFs.Tests/CohortPanelTests.fs, SageFs.Tests/SnapshotRenderGuardTests.fs
---

# cohort panels count seats and prove the stream is alive

## why

A cohort keeps every member id it has seen so an old claim can still name its holder. The panel counts present seats instead. A departed member stays in `MemberIds` and leaves `MemberSeat`, so the header can say zero while history remains (`SageFs/DashboardFragments.fs:3313#MEMBERS`). Claim lookup still uses the full `MemberIds` bound. Using the present count there drops a departed holder's name (`SageFs/DashboardFragments.fs:3477#frame.ClaimHolderIndex`).

Lists keep true totals and bounded rows. `rowCap` is 10, rows are ordered most-actionable-first, and every hidden class appears in an overflow line (`SageFs.Core/Features/CohortBoundedView.fs:19#rowCap`, `SageFs.Tests/CohortPanelTests.fs:129#BOUNDED`). A burst of orphaned claims can fill the ledger without filling the page.

Cohort owners need one subscription each. The daemon's own owner is created before `SetOnOwnerStarted`, so startup subscribes that owner by hand. The hook covers owners created later (`SageFs/DaemonMode.fs:3720#ORDER`, `SageFs/DaemonMode.fs:3828#cohortOwners.SetOnOwnerStarted`). Lease renewals stay quiet because they change no visible fact. Other events carry their scope so one tab redraws the cohort that changed.

A late heartbeat starts a probe. The browser timestamps arrival with its own `Date.now()`, then asks `/api/daemon-info` when the stream is late. Any answer proves life. A refusal means nothing is listening. A timeout needs two consecutive failures before the hard banner appears (`SageFs/DashboardConnection.fs:108#busy-looking`). A paused page gets a fresh window because its own timer may have been throttled.

Worker answers have a two-second cache (`SageFs/Dashboard.fs:1657#dashboardWorkerDataTtl`). That cache stays safe because each connection compares the whole snapshot before it renders, then compares the serialized `#main` again before it sends (`SageFs/Dashboard.fs:821#monotonic`). The first tick always renders. An identical snapshot skips the renderer, and a real change still reaches the wire (`SageFs.Tests/SnapshotRenderGuardTests.fs:34#identical`).

## what breaks

Counting `MemberIds` shows a member after the last member leaves and keeps the panel alive. Counting only present seats during claim lookup loses departed holders. The header and the claim index need different bounds for different questions.

A silent truncation hides live work behind stale rows. Keep the total in the header, order by actionability and say how many rows each class hid.

A hook registered after the seeded owner misses that owner forever. The daemon's own cohort renders once and then freezes while later scopes keep working. Subscribe the seed and register the hook.

A late heartbeat can mean a busy daemon, a dropped stream or a throttled page. Calling the daemon down at once turns a suspicion into a false verdict. Comparing the server token with the browser clock also breaks under clock skew.

A TTL cache without the snapshot guard can resend stale HTML. The byte compare alone comes after the expensive render. The snapshot guard skips that work, and the byte compare catches a second unchanged result before send.

## where it fits

Read `sagefs-dashboard` for the per-connection stream and `sagefs-live-tweaks` for panel presence. Then read `SageFs/DashboardFragments.fs` at `renderCohortPanelCore`, `SageFs.Core/Features/CohortBoundedView.fs` for row bounds, and `SageFs/DaemonMode.fs` around the owner seed. `sagefs-loop` explains why a session's discovery ownership can differ from the active pointer.

## try it

The header counts `Present` seats and ignores `Departed` seats. The surrounding comment records the old wrong count.

the decisive line is SageFs/DashboardFragments.fs:3313#MEMBERS.

```proof
sed -n '3313,3330p' SageFs/DashboardFragments.fs
---
  // MEMBERS PRESENT, not members ever known. `frame.MemberIds` is every id the cohort has
  // ever seen — a departed member stays in it with `SeatState.Departed`, which is what the
  // ledger keeps and what `ClaimHolderIndex` must still resolve. Counting that array said
  // "Cohort — 1 member" after the last member had LEFT, so the header contradicted
  // `PanelFacts.cohortPresence` (which filters on the seat) and the panel could never go away.
  let memberCount =
    frame.MemberSeat
    |> Array.filter (fun seat ->
      match seat with
      | SageFs.Cohort.SeatState.Present -> true
      | SageFs.Cohort.SeatState.Departed _ -> false)
    |> Array.length
  let claimCount = frame.ClaimIds.Length
  // Bounded rows (CohortBoundedView): headers keep the TOTAL, the lists draw at
  // most `rowCap` rows most-actionable-first, and an overflow line says what
  // was hidden — never a silent truncation.
  let memberView = Features.CohortBoundedView.members Features.CohortBoundedView.rowCap frame
  let claimView = Features.CohortBoundedView.claims Features.CohortBoundedView.rowCap frame
```

The shared row cap is a named value. Declaration order gives held claims priority over orphaned and released claims.

the decisive line is SageFs.Core/Features/CohortBoundedView.fs:19#rowCap.

```proof
sed -n '18,26p' SageFs.Core/Features/CohortBoundedView.fs
---
  /// Rows drawn per list before the overflow indicator takes over.
  let rowCap = 10

  /// Declaration order = display priority. Do not reorder casually.
  [<RequireQualifiedAccess>]
  type ClaimClass =
    | HeldClaim
    | OrphanedClaim
    | ReleasedClaim
```

The subscription filters lease renewals and raises a scoped change for every visible event. The line after the function subscribes the owner created before the hook.

the decisive line is SageFs/DaemonMode.fs:3742#LeaseRenewed.

```proof
sed -n '3736,3751p' SageFs/DaemonMode.fs
---
  let subscribeCohortEvents (scope: SageFs.CohortScope) (owner: Features.CohortOwner.Handle) =
    owner.Events.Add(fun events ->
      let visible =
        events
        |> List.exists (fun ev ->
          match ev with
          | SageFs.Cohort.CohortEvent.LeaseRenewed _ -> false
          | _ -> true)
      // The scope travels with the event, so a client redraws the cohort that actually
      // changed rather than every cohort it happens to be showing — and a stale panel is
      // then distinguishable from a live one instead of looking identical.
      match visible with
      | true -> stateChangedEvent.Trigger(CohortChanged scope)
      | false -> ())

  subscribeCohortEvents cohortScope cohortOwner
```
