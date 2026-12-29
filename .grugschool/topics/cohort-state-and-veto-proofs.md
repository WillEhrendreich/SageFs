---
tier: 4
concepts: presence-before-authority, typed-conductor-vacancy, claim-fence-ownership, veto-standing-and-state, bounded-proof-with-twins
covers: SageFs.Core/Cohort.fs, SageFs.Simulation/CohortSpec.fs, SageFs.Simulation/CohortVacancySpec.fs, SageFs.Simulation/CohortVetoSpec.fs
already: You can read F# discriminated unions and record types in the core.
learns: This page reads Cohort's state rules and their simulations, so you can say how presence gates authority, what a conductor vacancy records, and what standing a veto needs.
tools: proof, grill, quiz-why
---

# cohort authority lives in state that can tell the truth

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="cohort authority lives in state that can tell the truth" data-config="%5B%7B%22title%22%3A%22Presence%20before%20authority%22%2C%22detail%22%3A%22Grug%20checks%20presence%20before%20authority.%22%7D%2C%7B%22title%22%3A%22Typed%20conductor%20vacancy%22%2C%22detail%22%3A%22ConductorBinding%20makes%20the%20seat%20a%20closed%20set.%22%7D%2C%7B%22title%22%3A%22Claim%20fence%20ownership%22%2C%22detail%22%3A%22Claim%20ownership%20sits%20inside%20ClaimState%2C%20and%20every%20mutation%20moves%20a%20fence.%22%7D%2C%7B%22title%22%3A%22Veto%20standing%20and%20state%22%2C%22detail%22%3A%22A%20veto%20needs%20standing%20and%20a%20live%20landing.%22%7D%2C%7B%22title%22%3A%22Bounded%20proof%20with%20twins%22%2C%22detail%22%3A%22The%20simulations%20bound%20the%20claim.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Grug checks presence before authority.

<figure class="thesis-diagram">
  <img src="art/diagram-values-states.svg" alt="A record holds named fields; a timber wall has four state doors and one torn empty slot, and a Result parcel carries a value or a typed error.">
  <figcaption>A closed set gives a departed seat no fifth door to slip through.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`Authority.present` returns `Anonymous` for a departed or unknown member, and only a present member bound to the conductor seat gets `Conductor` (SageFs.Core/Cohort.fs:570#PRESENCE). The old lookup read the seat first, so a departed conductor kept every conductor-only command.

`ConductorBinding` makes the seat a closed set. `Bound` means the member is present, `Vacant` records who left, when and why, and `NeverBound` means nobody has held the seat (SageFs.Core/Cohort.fs:305#conflated). There is no automatic promotion. A person fills an empty seat, and a sitting conductor delegates a held seat.

Claim ownership sits inside `ClaimState`, and every mutation moves a fence (SageFs.Core/Cohort.fs:323#beside). Acquire refuses overlapping held scope (SageFs.Core/Cohort.fs:1447#Another). Release compares the presented fence before holder identity. A stale writer cannot release a newer claim by naming its old fence.

A veto needs standing and a live landing. The core admits a seated conductor, implementer or verifier, rejects an observer or stranger, and requires a reason (SageFs.Core/Cohort.fs:1989#WHO, SageFs.Core/Cohort.fs:2016#JoinableRole.Observer). A veto pops the blocked landing from the serial queue (SageFs.Core/Cohort.fs:2042#NEXT). Only the conductor resolves it, and resolution re-queues the original request (SageFs.Core/Cohort.fs:2057#CONDUCTOR, SageFs.Core/Cohort.fs:2066#SAFE).

The simulations bound the claim. `CohortVacancySpec` deduplicates on the projection its rules read and explores planted defects (SageFs.Simulation/CohortVacancySpec.fs:253#above, SageFs.Simulation/CohortVacancySpec.fs:360#FIX). `CohortVetoSpec` checks state rules and accepted or refused steps, then runs a twin for each removed rule (SageFs.Simulation/CohortVetoSpec.fs:24#STATE, SageFs.Simulation/CohortVetoSpec.fs:25#including, SageFs.Simulation/CohortVetoSpec.fs:582#twins). `CohortSpec` states the commands its own proof leaves out (SageFs.Simulation/CohortSpec.fs:43#COVERAGE).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Typed%20conductor%20vacancy%22%2C%22detail%22%3A%22An%20option-valued%20seat%20can%20say%20both%20departed%20and%20conductor.%22%7D%2C%7B%22title%22%3A%22Presence%20before%20authority%22%2C%22detail%22%3A%22Auto-promotion%20gives%20a%20timer%20the%20power%20to%20choose%20a%20conductor.%22%7D%2C%7B%22title%22%3A%22Claim%20fence%20ownership%22%2C%22detail%22%3A%22A%20clear%20or%20release%20without%20a%20fence%20check%20acts%20on%20a%20claim%20that%20changed%20under%20the%20caller.%22%7D%2C%7B%22title%22%3A%22Veto%20standing%20and%20state%22%2C%22detail%22%3A%22A%20veto%20accepted%20after%20a%20landing%20settles%20becomes%20a%20silent%20no-op.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

An option-valued seat can say both departed and conductor.

<figure class="thesis-diagram">
  <p><em>Figure omitted: A model report stops at a wall; the oracle reads stream, diff and filesystem slips and returns one sealed verdict.</em></p>
  <figcaption>The verdict needs evidence the rules can read; a twin that breaks no rule proves nothing.</figcaption>
</figure>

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
