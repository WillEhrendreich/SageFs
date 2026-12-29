---
tier: 4
requires: present-seats
concepts: bounded-rows, overflow-line
covers: SageFs.Core/Features/CohortBoundedView.fs, SageFs.Tests/CohortPanelTests.fs
already: You know the cohort panel counts present seats, not every member it has seen.
learns: This page reads the cohort bounded view, so you can say what the row cap hides, why the header keeps the true total, and what the overflow line owes a reader.
tools: proof, grill, quiz-why, fit-map
---

# lists keep the true total and draw a bounded ten

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="lists keep the true total and draw a bounded ten" data-config="%5B%7B%22title%22%3A%22Bounded%20rows%22%2C%22detail%22%3A%22Lists%20keep%20true%20totals%20and%20bounded%20rows.%22%7D%2C%7B%22title%22%3A%22Overflow%20line%22%2C%22detail%22%3A%22The%20bound%20is%20a%20rendering%20bound%2C%20not%20a%20data%20bound.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Lists keep true totals and bounded rows.

<details class="why-more">
<summary>more explanation and source anchors</summary>

`rowCap` is 10, rows are ordered most-actionable-first, and every hidden class appears in an overflow line (`SageFs.Core/Features/CohortBoundedView.fs:19#rowCap`, `SageFs.Tests/CohortPanelTests.fs:129#BOUNDED`). A burst of orphaned claims can fill the ledger without filling the page.

The bound is a rendering bound, not a data bound. The ledger still holds all 43 claims, the header still says 43, and the overflow line says what the page hid and why. A reader who needs the full list knows a number to ask for.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Bounded%20rows%22%2C%22detail%22%3A%22A%20silent%20truncation%20hides%20live%20work%20behind%20stale%20rows.%22%7D%2C%7B%22title%22%3A%22Overflow%20line%22%2C%22detail%22%3A%22A%20cap%20without%20an%20overflow%20line%20looks%20like%20a%20short%20ledger.%22%7D%2C%7B%22title%22%3A%22Bounded%20rows%22%2C%22detail%22%3A%22A%20cap%20that%20also%20bounds%20the%20claim%20index%20changes%20claim%20resolution.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A silent truncation hides live work behind stale rows.

<details class="breaks-more">
<summary>more failure modes</summary>

Keep the total in the header, order by actionability and say how many rows each class hid.

A cap without an overflow line looks like a short ledger. The page must name the gap between what it drew and what it holds.

A cap that also bounds the claim index changes claim resolution. `rowCap` bounds rows on the page, and the holder index stays full.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-cohort-seats` for the header this bound sits under. `sagefs-cohort-owner` keeps the events coming that fill these lists. `sagefs-live-tweaks` holds the same habit for test rectangles: bound the drawing, never the data.


## try it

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

Forty-three orphaned claims render one true total, ten rows and an overflow line that names what was hidden.

the decisive line is SageFs.Tests/CohortPanelTests.fs:142#TRUE.

```proof
sed -n '129,145p' SageFs.Tests/CohortPanelTests.fs
---
    testCase "WHY — a burst of orphaned claims renders a BOUNDED list with an honest overflow line, never 43 rows" <| fun _ ->
      // The live symptom: 43 orphaned claims, hours old, all listed. Each of
      // 43 members holds one claim, then departs (orphaning it).
      let members = [ for i in 1 .. 43 -> MemberId.Minted (sprintf "agent-%d" i) ]
      let frame =
        frameAfter
          // bob conducts and leaves last, empty-handed: a conductor holding a claim may not leave.
          [ yield CohortCommand.Join(bob, JoinableRole.Implementer, None, machine)
            for m in members -> CohortCommand.Join(m, JoinableRole.Implementer, None, machine)
            for i, m in List.indexed members -> CohortCommand.AcquireClaim(m, ClaimScope.File (sprintf "src/F%d.fs" i), "editing", machine)
            for m in members -> CohortCommand.Depart(m, machine)
            yield CohortCommand.Depart(bob, machine) ]
      let html = renderCohortPanel frame |> render
      html |> Expect.stringContains "the heading still reports the TRUE total" "Claims (43)"
      let cap = Features.CohortBoundedView.rowCap
      (html.Split("fence ").Length - 1)
      |> Expect.equal "only `rowCap` claim rows are drawn" cap
```

</details>
