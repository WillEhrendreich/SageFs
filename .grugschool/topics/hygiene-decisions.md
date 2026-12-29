---
tier: 4
concepts: standing-before-risk, pure-plan-confirm, recheck-before-effects, guarded-reclamation
covers: SageFs.Core/WorkspaceHygiene.fs
already: You know workspace cleanup touches directories other processes may still be using.
learns: This page reads WorkspaceHygiene's standing and risk rules, so you can say how a decision is made from gathered facts and why effects re-check before they run.
tools: proof, grill, quiz-why
---

# hygiene decides before it touches a disk

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="hygiene decides before it touches a disk" data-config="%5B%7B%22title%22%3A%22Standing%20before%20risk%22%2C%22detail%22%3A%22reclaimability%20keeps%20three%20answers.%22%7D%2C%7B%22title%22%3A%22Pure%20plan%20confirm%22%2C%22detail%22%3A%22a%20plan%20describes%20work.%22%7D%2C%7B%22title%22%3A%22Recheck%20before%20effects%22%2C%22detail%22%3A%22the%20world%20can%20change%20after%20the%20plan.%22%7D%2C%7B%22title%22%3A%22Guarded%20reclamation%22%2C%22detail%22%3A%22these%20windows%20prove%20the%20decision%20pipeline%20and%20the%20path%20gate.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="Edge facts feed a pure standing press that sorts into three doors: Reclaimable, NeedsReview and Untouchable. A plan ticket holds a plan id, an afterLook gate rechecks identity and standing, and a Guard arch admits only a path inside a managed root before operations run.">
  <figcaption>Facts become a named standing, then a plan, then a recheck before any effect.</figcaption>
</figure>

## why

reclaimability keeps three answers.

<figure class="thesis-diagram">
  <img src="art/cadence-a-host-id.svg" alt="A dispatch desk stamps an id onto a waiter; a cancel follows that id through a grace check while the pending board keeps the ticket.">
  <figcaption>The desk stamps one id on the waiter and the cancel carries that id. The plan binds its confirmation clip to the id the reader saw.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Three reply sheets reach one plan for Response; malformed replies land in MissingField and NotJson trays.">
  <figcaption>Three reply shapes reach one plan and bad shapes land in typed trays. Edge facts reach one standing press and sort into three doors.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

merged, generated, orphaned, expired and superseded things can be reclaimed. unmerged commits and real uncommitted work need review. in-use, retained, newest and unknown things stay untouchable. the type's contract allows one confirm for reclaimable work, presents review work with its rescue command, and leaves untouchable work alone (SageFs.Core/WorkspaceHygiene.fs:213#allows, SageFs.Core/WorkspaceHygiene.fs:214#presented).

deleting a leftover needs evidence. workspace hygiene gathers git state, process facts, sizes and ownership at the edge, then decides from those facts (SageFs.Core/WorkspaceHygiene.fs:4#pure, SageFs.Core/WorkspaceHygiene.fs:5#WorkspaceHygieneGather.fs). Standing says why a thing is in use, merged, dirty, orphaned, retained or unknown (SageFs.Core/WorkspaceHygiene.fs:8#WHY). Risk turns that standing into an execution rule (SageFs.Core/WorkspaceHygiene.fs:262#tell).
---
the decisive line is SageFs.Core/WorkspaceHygiene.fs:674#subject.Uses.

```proof
sed -n '672,681p' SageFs.Core/WorkspaceHygiene.fs
---
/// Decide a standing from the facts. Total and deterministic: the same subject and clock give the same answer.
let standingOf (now: DateTime) (subject: Subject) : Standing =
  match subject.Uses with
  | first :: more -> Standing.InUse(first, more)
  | [] ->
    match subject.Git with
    | GitEvidence.GitUnreadable why -> Standing.Unknown why
    | GitEvidence.Branch merge -> byGit merge []
    | GitEvidence.Worktree(merge, changes) -> byGit merge changes |> withinGrace now subject
    | GitEvidence.NoGitEvidence -> byLineage now subject
```

a plan describes work. it touches no disk, and a confirmation belongs to the plan id the caller saw (SageFs.Core/WorkspaceHygiene.fs:10#description). safeOnly compares the current id with the shown id before it creates ConfirmedSafe (SageFs.Core/WorkspaceHygiene.fs:1025#safeOnly). Planner.execution sends every risk except Safe to PresentedOnly (SageFs.Core/WorkspaceHygiene.fs:267#allowed).

the decisive line is SageFs.Core/WorkspaceHygiene.fs:1025#safeOnly.

```proof
sed -n '1023,1028p' SageFs.Core/WorkspaceHygiene.fs
---
module Confirmation =
  /// A confirmation for `shown`, only while it is still the plan that exists.
  let safeOnly (current: Plan) (shown: PlanId) : Result<Confirmation, ConfirmError> =
    match current.Id = shown
    | true -> Result.Ok(ConfirmedSafe shown)
    | false -> Result.Error(ConfirmError.PlanChanged(shown, current.Id))
```

the world can change after the plan. afterLook checks the target's identity again, reads its fresh standing, and refuses operations when that standing needs review or stays untouchable (SageFs.Core/WorkspaceHygiene.fs:1120#SkipReason.IdentityChanged, SageFs.Core/WorkspaceHygiene.fs:1123#Standing.reclaimability). Guard.accept then requires the lexical path and its resolved path to stay strictly inside a managed root (SageFs.Core/WorkspaceHygiene.fs:777#following, SageFs.Core/WorkspaceHygiene.fs:801#Refusal.SymlinkEscapes).

the decisive line is SageFs.Core/WorkspaceHygiene.fs:801#Refusal.SymlinkEscapes.

```proof
sed -n '788,801p' SageFs.Core/WorkspaceHygiene.fs
---
    match known |> List.tryFind (fun (_, root) -> root = normalized) with
    | Some _ -> Result.Error(Refusal.IsARoot normalized)
    | None ->
      match known |> List.tryFind (fun (kind, root) -> insideOf root normalized && namedRight kind root) with
      | None -> Result.Error(Refusal.OutsideKnownRoots normalized)
      | Some(kind, root) ->
        match resolve normalized, resolve root with
        | Result.Error why, _
        | _, Result.Error why -> Result.Error(Refusal.CannotResolve(normalized, why))
        | Result.Ok real, Result.Ok realRoot ->
          let real = normalize real
          match insideOf (normalize realRoot) real with
          | true -> Result.Ok { AcceptedPath = normalized; AcceptedRoot = kind }
          | false -> Result.Error(Refusal.SymlinkEscapes(normalized, real))
```

these windows prove the decision pipeline and the path gate. the effect interpreters own the actual git, process and file operations.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Standing%20before%20risk%22%2C%22detail%22%3A%22age%20alone%20cannot%20judge%20a%20worktree.%22%7D%2C%7B%22title%22%3A%22Pure%20plan%20confirm%22%2C%22detail%22%3A%22treating%20Unknown%20as%20reclaimable%20deletes%20something%20whose%20git%20or%20owner%20facts%20could%20not%20be%20read.%22%7D%2C%7B%22title%22%3A%22Pure%20plan%20confirm%22%2C%22detail%22%3A%22a%20confirmation%20for%20an%20old%20plan%20can%20name%20a%20path%20that%20now%20holds%20another%20branch.%22%7D%2C%7B%22title%22%3A%22Recheck%20before%20effects%22%2C%22detail%22%3A%22a%20managed-root%20prefix%20is%20not%20containment.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

age alone cannot judge a worktree.

<figure class="thesis-diagram">
  <img src="art/wire-contract.svg" alt="A NotRepresentable seal stops at the host door at the shape gate, and the protocol sheet names the checkSupported stamp.">
  <figcaption>The shape gate stops an unsupported shape at the door. The Guard arch stops a path that resolves outside the managed root.</figcaption>
</figure>

<details class="breaks-more">
<summary>more failure modes</summary>

holdsWork protects unmerged commits and real dirty files, and withinGrace adds time only to a merged worktree (SageFs.Core/WorkspaceHygiene.fs:548#holdsWork, SageFs.Core/WorkspaceHygiene.fs:643#Standing.isMerged). a fresh unmerged branch still needs review.

treating Unknown as reclaimable deletes something whose git or owner facts could not be read. fail closed sends unreadable git, escaping symlinks and undecidable liveness to Unknown (SageFs.Core/WorkspaceHygiene.fs:14#liveness). the contract leaves untouchable work alone (SageFs.Core/WorkspaceHygiene.fs:214#presented).

a confirmation for an old plan can name a path that now holds another branch. afterLook compares Leftover.identity before it builds operations, so the step skips with IdentityChanged (SageFs.Core/WorkspaceHygiene.fs:1120#SkipReason.IdentityChanged).

a managed-root prefix is not containment. Guard.accept refuses the root itself, a sibling with the same prefix and a symlink whose resolved path leaves the root (SageFs.Core/WorkspaceHygiene.fs:789#Refusal.IsARoot, SageFs.Core/WorkspaceHygiene.fs:801#Refusal.SymlinkEscapes).

a recycled pid can name a different process. RunningProcess carries start ticks beside the pid, and the executor carries both into Terminate (SageFs.Core/WorkspaceHygiene.fs:1094#Operation.Terminate). the test pins the start time in the emitted operation (SageFs.Tests/WorkspaceHygieneTests.fs:490#recycled).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read `host-build-cache` first for the host cache and its .last-used marker. then read WorkspaceHygiene.fs from Subject through Standing, reclaimability, Planner, Confirmation, Guard and Executor. `dock-view-state` shows the matching split on the client side: the server decides facts, and the browser owns interaction state.

## try it

1. plan a Safe step for a merged worktree.
2. make the worktree busy before the run.
3. follow afterLook into StandingChanged. the fresh standing stops the step before operationsFor builds an effect.

the decisive line is SageFs.Core/WorkspaceHygiene.fs:1120#SkipReason.IdentityChanged.

```proof
sed -n '1115,1129p' SageFs.Core/WorkspaceHygiene.fs
---
    match looked with
    | Rechecked.Gone -> AfterLook.Settled StepResult.AlreadyGone
    | Rechecked.CouldNotLook why -> AfterLook.Settled(StepResult.Skipped(SkipReason.LookFailed why))
    | Rechecked.Fresh fresh ->
      match Leftover.identity fresh = Leftover.identity step.Target
      | false -> AfterLook.Settled(StepResult.Skipped SkipReason.IdentityChanged)
      | true ->
        let standing = (Leftover.entry fresh).Standing
        match Standing.reclaimability standing
        | Reclaimability.NeedsReview
        | Reclaimability.Untouchable -> AfterLook.Settled(StepResult.Skipped(SkipReason.StandingChanged standing))
        | Reclaimability.Reclaimable ->
          match operationsFor roots resolve step fresh
          | Result.Error skip -> AfterLook.Settled(StepResult.Skipped skip)
          | Result.Ok operations -> AfterLook.Operate operations
```

</details>
