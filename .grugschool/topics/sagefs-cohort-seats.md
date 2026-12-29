---
tier: 4
requires: one-morph, browser-state-shell, panel-presence
concepts: present-seats, holder-lookup
covers: SageFs/DashboardFragments.fs, SageFs.Tests/CohortPanelTests.fs
already: You know the dashboard renders one morphed main region and how a panel decides shown, hidden or quiet.
learns: This page reads the cohort panel's counts, so you can say why present seats and claim-holder lookups answer two different questions with two bounds.
tools: proof, grill, quiz-why, fit-map
---

# the panel counts present seats, and the ledger keeps history

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the panel counts present seats, and the ledger keeps history" data-config="%5B%7B%22title%22%3A%22Present%20seats%22%2C%22detail%22%3A%22A%20cohort%20keeps%20every%20member%20id%20it%20has%20seen%20so%20an%20old%20claim%20can%20still%20name%20its%20holder.%22%7D%2C%7B%22title%22%3A%22Holder%20lookup%22%2C%22detail%22%3A%22A%20cohort%20keeps%20every%20member%20id%20it%20has%20seen%20so%20an%20old%20claim%20can%20still%20name%20its%20holder.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

A cohort keeps every member id it has seen so an old claim can still name its holder.

<details class="why-more">
<summary>more explanation and source anchors</summary>

The panel counts present seats instead. A departed member stays in `MemberIds` and leaves `MemberSeat`, so the header can say zero while history remains (`SageFs/DashboardFragments.fs:3309#MEMBERS`). Claim lookup still uses the full `MemberIds` bound. Using the present count there drops a departed holder's name (`SageFs/DashboardFragments.fs:3473#frame.ClaimHolderIndex`).

The two questions have two different bounds. "Who is here now" reads the seat. "Who held this claim" reads the id history, because a claim outlives the member who took it and the row must still say what happened to it.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Present%20seats%22%2C%22detail%22%3A%22Counting%20MemberIds%20shows%20a%20member%20after%20the%20last%20member%20leaves%20and%20keeps%20the%20panel%20alive.%22%7D%2C%7B%22title%22%3A%22Holder%20lookup%22%2C%22detail%22%3A%22A%20panel%20that%20hides%20itself%20whenever%20the%20count%20reaches%20zero%20hides%20a%20real%20orphaned%20claim%20too.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Counting `MemberIds` shows a member after the last member leaves and keeps the panel alive.

<details class="breaks-more">
<summary>more failure modes</summary>

Counting only present seats during claim lookup loses departed holders. The header and the claim index need different bounds for different questions.

A panel that hides itself whenever the count reaches zero hides a real orphaned claim too. Presence controls the heading; claims and landings decide whether detail still has something to say.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-live-tweaks` for panel presence, and `sagefs-dashboard-shell` for the region this panel renders into. `sagefs-cohort-rows` bounds the lists under this header. `sagefs-cohort-owner` wires the events that keep the count moving.


## try it

The header counts `Present` seats and ignores `Departed` seats. The surrounding comment records the old wrong count.

the decisive line is SageFs/DashboardFragments.fs:3309#MEMBERS.

```proof
sed -n '3302,3317p' SageFs/DashboardFragments.fs
---
/// the caller decides which store the tickets come from.
let rec renderCohortPanelCore
  (seatTicket: string -> string)
  (silence: Features.CohortStatusText.HolderSilence)
  (now: DateTime)
  (frame: SageFs.Cohort.CohortFrame<MemberTable.MemberId>)
  : XmlNode =
  // MEMBERS PRESENT, not members ever known. `frame.MemberIds` is every id the cohort has
  // ever seen — a departed member stays in it with `SeatState.Departed`, which is what the
  // ledger keeps and what `ClaimHolderIndex` must still resolve. Counting that array said
  // "Cohort — 1 member" after the last member had LEFT, so the header contradicted
  // `PanelFacts.cohortPresence` (which filters on the seat) and the panel could never go away.
  let memberCount =
    frame.MemberSeat
    |> Array.filter (fun seat ->
      match seat with
```

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="Below the update seam a cycle rack keys state to the session that owns discovery, and a bounded sack keeps counts and a capped reason list.">
  <figcaption>A cycle rack keys state to the session that owns it, and a bounded sack keeps counts and reasons.</figcaption>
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

</details>
