---
tier: 4
concepts: checkout-marker-boundary, deep-route-without-fallback, session-availability-states, warming-is-not-gone
covers: SageFs.Core/Checkout.fs, SageFs/McpSessionRouting.fs
already: You know a git worktree is a full checkout whose admin file points at the main repository.
learns: This page reads checkout classification and session routing, so you can say which marker a worktree matches, when a deep route is refused, and why warming is not gone.
tools: proof, grill, quiz-why
---

# a worktree is a session boundary

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a worktree is a session boundary" data-config="%5B%7B%22title%22%3A%22Checkout%20marker%20boundary%22%2C%22detail%22%3A%22Grug%20classifies%20a%20checkout%20from%20the%20filesystem%20because%20routing%20must%20work%20without%20a%20git%20subprocess.%22%7D%2C%7B%22title%22%3A%22Deep%20route%20without%20fallback%22%2C%22detail%22%3A%22Grug%20classifies%20a%20checkout%20from%20the%20filesystem%20because%20routing%20must%20work%20without%20a%20git%20subprocess.%22%7D%2C%7B%22title%22%3A%22Session%20availability%20states%22%2C%22detail%22%3A%22A%20request%20may%20name%20a%20subdirectory%20of%20a%20session%20root.%22%7D%2C%7B%22title%22%3A%22Warming%20is%20not%20gone%22%2C%22detail%22%3A%22The%20routing%20result%20also%20keeps%20absence%20separate%20from%20condition.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Grug classifies a checkout from the filesystem because routing must work without a `git` subprocess.

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="A facts slip feeds a pure standing press that sorts into three doors, and a Guard arch admits a path strictly inside a managed root while refusing one that escapes.">
  <figcaption>A boundary guard admits a path inside its root and refuses the one that escapes.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`hasCheckoutMarker` accepts a `.git` directory and a `.git` file (SageFs.Core/Checkout.fs:13#disk). `classify` stops at the first marker of either shape and reads a worktree's branch from that worktree's own admin HEAD (SageFs.Core/Checkout.fs:38#FIRST). The file is the boundary that the old directory-only walk crossed.

A request may name a subdirectory of a session root. Deep matching allows that path ancestry, but `crossesCheckoutBoundaryWith` refuses the match when a nested checkout marker sits between the root and the target (SageFs/McpSessionRouting.fs:59#between). A worktree under the main checkout keeps its own session.

The routing result also keeps absence separate from condition. `classifySessionAvailability` returns `Gone` only when the registry has no record (SageFs/McpSessionRouting.fs:263#classifySessionAvailability). A starting or restarting worker is `WarmingUp`, and its guidance says not to create another session (SageFs/McpSessionRouting.fs:288#compete). Grug gets the registry state and the matching next step.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Checkout%20marker%20boundary%22%2C%22detail%22%3A%22A%20directory-only%20marker%20check%20walks%20past%20the%20worktree's.git%20file%20and%20finds%20the%20main%20checkout%20above%20it.%22%7D%2C%7B%22title%22%3A%22Session%20availability%20states%22%2C%22detail%22%3A%22A%20plain%20path-prefix%20match%20treats.claude%2Fworktrees%2Fagent-x%20as%20part%20of%20the%20main%20session.%22%7D%2C%7B%22title%22%3A%22Warming%20is%20not%20gone%22%2C%22detail%22%3A%22Reporting%20every%20unresolved%20id%20as%20gone%20sends%20the%20caller%20after%20a%20create%20operation%20for%20a%20session%20that%20already%20exists.%22%7D%2C%7B%22title%22%3A%22Warming%20is%20not%20gone%22%2C%22detail%22%3A%22Grug%20classifies%20a%20checkout%20from%20the%20filesystem%20because%20routing%20must%20work%20without%20a%20git%20subprocess.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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
