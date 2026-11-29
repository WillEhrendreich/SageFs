---
tier: 5
requires: one-morph, browser-state-shell, panel-presence
concepts: present-seats, holder-lookup
covers: SageFs/DashboardFragments.fs, SageFs.Tests/CohortPanelTests.fs
already: You know the dashboard renders one morphed main region and how a panel decides shown, hidden or quiet.
learns: This page reads the cohort panel's counts, so you can say why present seats and claim-holder lookups answer two different questions with two bounds.
tools: proof, grill, quiz-why, fit-map
---

# the panel counts present seats, and the ledger keeps history

## why

A cohort keeps every member id it has seen so an old claim can still name its holder. The panel counts present seats instead. A departed member stays in `MemberIds` and leaves `MemberSeat`, so the header can say zero while history remains (`SageFs/DashboardFragments.fs:3313#MEMBERS`). Claim lookup still uses the full `MemberIds` bound. Using the present count there drops a departed holder's name (`SageFs/DashboardFragments.fs:3477#frame.ClaimHolderIndex`).

The two questions have two different bounds. "Who is here now" reads the seat. "Who held this claim" reads the id history, because a claim outlives the member who took it and the row must still say what happened to it.

## what breaks

Counting `MemberIds` shows a member after the last member leaves and keeps the panel alive. Counting only present seats during claim lookup loses departed holders. The header and the claim index need different bounds for different questions.

A panel that hides itself whenever the count reaches zero hides a real orphaned claim too. Presence controls the heading; claims and landings decide whether detail still has something to say.

## where it fits

Read `sagefs-live-tweaks` for panel presence, and `sagefs-dashboard-shell` for the region this panel renders into. `sagefs-cohort-rows` bounds the lists under this header. `sagefs-cohort-owner` wires the events that keep the count moving.

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="A live binding row gets its label, tone and sentence from one exhaustive match; panel presence has three cutouts, with Shown drawing the node, Hidden keeping a reason and Quiet keeping an empty node with a stable id; the test grid uses uniform cells with label thresholds.">
  <figcaption>Presence controls the heading. A cohort with zero present seats can still hold an orphaned claim that needs a row.</figcaption>
</figure>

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

<figure class="thesis-diagram">
  <img src="art/cadence-a-live-tweaks.svg" alt="A live binding row gets its label, tone and sentence from one exhaustive match; panel presence has three cutouts, with Shown drawing the node, Hidden keeping a reason and Quiet keeping an empty node with a stable id; the test grid uses uniform cells with label thresholds.">
  <figcaption>Quiet keeps an empty node with a stable id. An orphaned claim keeps its row and names no holder.</figcaption>
</figure>

A claim whose holder departed still renders, as an orphan that names no holder.

the decisive line is SageFs.Tests/CohortPanelTests.fs:125#labelled.

```proof
sed -n '107,125p' SageFs.Tests/CohortPanelTests.fs
---
    testCase "WHY — a claim whose holder DEPARTED renders as an orphan, and says so" <| fun _ ->
      // The counterexample to the fix above, and the reason the holder index must not be
      // bounded by the PRESENT count: `MemberIds` keeps departed members, but DEPARTING
      // ORPHANS the claim (`ClaimState.Orphaned`), which is what sets `ClaimHolderIndex` to
      // -1. So the row must fall through to the orphan label, not name a holder — and it must
      // still be RENDERED, which is what the `hasAnythingToShow` gate protects: a cohort with
      // no present members and one orphaned claim still has something to say.
      let m = MemberId.Minted "agent-1"
      let frame =
        frameAfter
          // bob conducts and leaves last, empty-handed: a conductor holding a claim may not leave.
          [ CohortCommand.Join(bob, JoinableRole.Implementer, None, machine)
            CohortCommand.Join(m, JoinableRole.Implementer, None, machine)
            CohortCommand.AcquireClaim(m, ClaimScope.File "src/F1.fs", "editing", machine)
            CohortCommand.Depart(m, machine)
            CohortCommand.Depart(bob, machine) ]
      let html = renderCohortPanel frame |> render
      html |> Expect.stringContains "the claim is still counted" "Claims (1)"
      html |> Expect.stringContains "and is labelled orphaned, not dropped" "orphaned"
```
