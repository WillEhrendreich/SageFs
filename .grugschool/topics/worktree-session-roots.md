---
tier: 4
concepts: checkout-marker-boundary, deep-route-without-fallback, session-availability-states, warming-is-not-gone
covers: SageFs.Core/Checkout.fs, SageFs/McpSessionRouting.fs
already: You know a git worktree is a full checkout whose admin file points at the main repository.
learns: This page reads checkout classification and session routing, so you can say which marker a worktree matches, when a deep route is refused, and why warming is not gone.
tools: proof, grill, quiz-why
---

# a worktree is a session boundary

<figure class="toy-figure" data-concepts="checkout-marker-boundary, deep-route-without-fallback, session-availability-states, warming-is-not-gone">
<div class="toy" data-toy="trace-model" data-model="worktree-session-roots" data-title="Where does a worktree session end?"></div>
<figcaption>Change the checkout marker, deep route, missing session and warming state. A nested checkout refuses the old session root while warming stays alive.</figcaption>
</figure>

## why

Grug classifies a checkout from the filesystem because routing must work without a `git` subprocess.

```diagram
kind: flow
tag: hygiene
title: decide from facts before touching a disk
sub: a decision from facts, a confirmation for one plan, and a path that stays put
node: cream | facts at the edge | +git status; +process table; +size · owner liveness; decides nothing
node: stone | standingOf | +total · no disk; +same facts, same answer
node: amber | what a standing allows | +Reclaimable: one confirm; +NeedsReview: rescue cmd; +Untouchable: left alone; +unknown: stays shut
node: moss | plan and afterLook | +safeOnly confirms shown id; +identity still same?; +fresh standing reclaimable?
node: rust | Guard inside root | +symlink escapes refused; +operations run last
footer: changed after the plan? skip; never operate.
caption: A boundary guard admits a path inside its root and refuses the one that escapes.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

`hasCheckoutMarker` accepts a `.git` directory and a `.git` file (SageFs.Core/Checkout.fs:13#disk). `classify` stops at the first marker of either shape and reads a worktree's branch from that worktree's own admin HEAD (SageFs.Core/Checkout.fs:38#FIRST). The file is the boundary that the old directory-only walk crossed.

A request may name a subdirectory of a session root. Deep matching allows that path ancestry, but `crossesCheckoutBoundaryWith` refuses the match when a nested checkout marker sits between the root and the target (SageFs/McpSessionRouting.fs:59#between). A worktree under the main checkout keeps its own session.

The routing result also keeps absence separate from condition. `classifySessionAvailability` returns `Gone` only when the registry has no record (SageFs/McpSessionRouting.fs:263#classifySessionAvailability). A starting or restarting worker is `WarmingUp`, and its guidance says not to create another session (SageFs/McpSessionRouting.fs:288#compete). Grug gets the registry state and the matching next step.

</details>

## what breaks

A directory-only marker check walks past the worktree's `.git` file and finds the main checkout above it.

<details class="breaks-more">
<summary>more failure modes</summary>

The call then runs code from the wrong root.

A plain path-prefix match treats `.claude/worktrees/agent-x` as part of the main session. Two agents edit different branches through one worker.

Reporting every unresolved id as gone sends the caller after a create operation for a session that already exists. A warming session gets a competing worker and warmup takes longer.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs.Core/Checkout.fs before SageFs/McpSessionRouting.fs. Grug reads `daemon-port-ownership-ttl` first when the question is which daemon owns the connection. `watcher-mailbox` explains how the watcher applies the same nested-checkout boundary to file events.

## try it

Start with a main checkout that contains a worktree directory. Classify a source path inside the worktree, then ask deep routing to match it against a session rooted at the main checkout. The boundary helper rejects the fallback. With no worktree session in the registry, the caller gets a missing-session answer. With a worktree session still starting, the caller gets `WarmingUp`.

The decisive line is SageFs/McpSessionRouting.fs:280#create_solution_session.

```proof
sed -n '263,280p' SageFs/McpSessionRouting.fs
---
  let classifySessionAvailability
    (info: WorkerProtocol.SessionInfo option)
    (proxyAvailable: bool)
    : SessionResolution =
    match info with
    | Some i when proxyAvailable -> Routable (WorkerProtocol.SessionId.value i.Id)
    | Some i ->
      match i.Status with
      | WorkerProtocol.SessionLifecycleStatus.Starting _
      | WorkerProtocol.SessionLifecycleStatus.Restarting _ ->
        WarmingUp (WorkerProtocol.SessionId.value i.Id, i.Status)
      | WorkerProtocol.SessionLifecycleStatus.Faulted _
      | WorkerProtocol.SessionLifecycleStatus.Stopped ->
        FaultedSession (WorkerProtocol.SessionId.value i.Id, FaultCause.ofStatus i.Status)
      | _ ->
        Unroutable (WorkerProtocol.SessionId.value i.Id, i.Status)
    | None ->
      Gone "Session is no longer running. Use get_available_projects, then create_project_session, create_solution_session, or create_bare_session to start a new one."
```

The `None` branch is the only place that produces `Gone`.

</details>
