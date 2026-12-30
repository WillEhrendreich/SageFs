---
tier: 4
concepts: presence-before-authority, typed-conductor-vacancy, claim-fence-ownership, veto-standing-and-state, bounded-proof-with-twins
covers: SageFs.Core/Cohort.fs, SageFs.Simulation/CohortSpec.fs, SageFs.Simulation/CohortVacancySpec.fs, SageFs.Simulation/CohortVetoSpec.fs
already: You can read F# discriminated unions and record types in the core.
learns: This page reads Cohort's state rules and their simulations, so you can say how presence gates authority, what a conductor vacancy records, and what standing a veto needs.
tools: proof, grill, quiz-why
---

# cohort authority lives in state that can tell the truth

<figure class="toy-figure" data-concepts="presence-before-authority, typed-conductor-vacancy, veto-standing-and-state">
<div class="toy" data-toy="veto-standing" data-title="Who can veto a landing?"></div>
<figcaption>The veto has a reason. Change the member’s seat and the landing state to see which requests the cohort accepts.</figcaption>
</figure>

## why

Grug checks presence before authority.

```diagram
kind: grid
cols: 3
tag: types
title: name the fields, name the states, carry the failure
sub: records name fields; closed unions name states; Result carries failure beside success
node: cream | FsiDiagnostic | +Severity; +ErrorNumber; +Message; +StartLine; one field per fact
node: amber | EvalOutcome doors | +EvalSucceeded; +EvalFailed; +EvalInterrupted; +EvalNeverRan; no fifth door fits
node: moss | Result | +Ok carries a value; +Error carries typed failure
node: stone | match bench byGit | +UnmergedCommits → CleanButUnmerged; +MergeNotDecidable → Unknown; +MergedInto → Merged
node: rust | wildcard slip | +hides a state; +until a worktree gets it wrong
node: cream | wildcard-free | +every evidence slip gets its own named answer
footer: records, closed unions and Result make illegal states hard to write.
caption: A closed set gives a departed seat no fifth door to slip through.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

`Authority.present` returns `Anonymous` for a departed or unknown member, and only a present member bound to the conductor seat gets `Conductor` (SageFs.Core/Cohort.fs:570#PRESENCE). The old lookup read the seat first, so a departed conductor kept every conductor-only command.

`ConductorBinding` makes the seat a closed set. `Bound` means the member is present, `Vacant` records who left, when and why, and `NeverBound` means nobody has held the seat (SageFs.Core/Cohort.fs:305#conflated). There is no automatic promotion. A person fills an empty seat, and a sitting conductor delegates a held seat.

Claim ownership sits inside `ClaimState`, and every mutation moves a fence (SageFs.Core/Cohort.fs:323#beside). Acquire refuses overlapping held scope (SageFs.Core/Cohort.fs:1447#Another). Release compares the presented fence before holder identity. A stale writer cannot release a newer claim by naming its old fence.

A veto needs standing and a live landing. The core admits a seated conductor, implementer or verifier, rejects an observer or stranger, and requires a reason (SageFs.Core/Cohort.fs:1989#WHO, SageFs.Core/Cohort.fs:2016#JoinableRole.Observer). A veto pops the blocked landing from the serial queue (SageFs.Core/Cohort.fs:2042#NEXT). Only the conductor resolves it, and resolution re-queues the original request (SageFs.Core/Cohort.fs:2057#CONDUCTOR, SageFs.Core/Cohort.fs:2066#SAFE).

The simulations bound the claim. `CohortVacancySpec` deduplicates on the projection its rules read and explores planted defects (SageFs.Simulation/CohortVacancySpec.fs:253#above, SageFs.Simulation/CohortVacancySpec.fs:360#FIX). `CohortVetoSpec` checks state rules and accepted or refused steps, then runs a twin for each removed rule (SageFs.Simulation/CohortVetoSpec.fs:24#STATE, SageFs.Simulation/CohortVetoSpec.fs:25#including, SageFs.Simulation/CohortVetoSpec.fs:582#twins). `CohortSpec` states the commands its own proof leaves out (SageFs.Simulation/CohortSpec.fs:43#COVERAGE).

</details>

## what breaks

An option-valued seat can say both departed and conductor.


<details class="breaks-more">
<summary>more failure modes</summary>

The transport stays alive, so the stale authority keeps deciding work after the member stopped renewing.

Auto-promotion gives a timer the power to choose a conductor. A silent lease lapse becomes a political decision.

A clear or release without a fence check acts on a claim that changed under the caller. Two members can then hold overlapping work.

A veto accepted after a landing settles becomes a silent no-op. A veto left in the queue blocks every landing behind it. Resolving another blocker as if it were a veto loses the real diagnosis.

An empty violation list proves little when the alphabet never reaches the defect. A twin that breaks no named rule shows the checker has no teeth. A bounded proof also cannot claim the whole unbounded cohort core.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs.Core/Cohort.fs first, then the rule lists in CohortSpec, CohortVacancySpec and CohortVetoSpec. Grug reads `mcp-bridge-and-test-contracts` for the tool boundary that issues these commands. `run-app-delta-serialization` shows the same use of bounded simulation and planted twins.

## try it

Seat a conductor, acquire a claim and request a landing. Let an implementer veto the live landing with a reason. The landing waits for the conductor and leaves the queue. Ask an observer to veto and the command is refused. Ask the implementer to resolve the veto and the command is refused. Let the conductor resolve it and the original request returns to the queue.

The decisive line is SageFs.Simulation/CohortVetoSpec.fs:197#object.

```proof
grep -n "let vetoNeedsStanding" SageFs.Simulation/CohortVetoSpec.fs
---
207:  let vetoNeedsStanding (step: Step) : bool =
```

The build widens the rule to `hasStanding`. Read that helper beside the core's standing match. Then run the same bounded space through `faultVetoWithoutStanding`. The named rule must fail.

</details>
