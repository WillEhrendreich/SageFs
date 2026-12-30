---
tier: 4
requires: one-morph, browser-state-shell
concepts: connection-retarget, viewing-signal
covers: SageFs/Dashboard.fs, SageFs/DashboardTypes.fs
already: You know the dashboard renders one morphed region whose browser state lives in a shell outside the morph.
learns: This page reads the session-target signal and the retarget, so you can say why two tabs can watch two sessions and what a retarget clears first.
tools: proof, grill, quiz-why, fit-map
---

# one connection names the session it is watching

<figure class="toy-figure" data-concepts="connection-retarget, viewing-signal">
<div class="toy" data-toy="trace-model" data-model="sagefs-session-target" data-title="Which session does one tab watch?"></div>
<figcaption>Change the per-tab target and retarget clearing. Each connection carries its own viewing signal and clears stale content first.</figcaption>
</figure>

## why

Session choice belongs to one browser connection.

```diagram
kind: flow
tag: system
title: one daemon, many sessions
sub: clients share one daemon; each session gets a worker and an isolated FSI host
node: cream | clients | +editor; +dashboard; +MCP; shared over HTTP + SSE
node: amber | daemon | +one per machine; +session registry; +MCP endpoints
node: moss | worker | +one per session; +talks HTTP to daemon; +owns IFsiSession
node: rust | isolated FSI host | +separate process; +runs user code; +state stays here
footer: one daemon owns sessions; workers do the work; user code stays in its own host.
caption: Each client reaches the daemon through its own line, carrying the session it watches.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

The `viewingSessionId` signal names the session in that tab, and the stream keeps its own current session and cohort scrub position. There is no daemon-global active-session accessor for the dashboard, and the signal is the per-connection source of truth synced with the backend (`SageFs/DashboardTypes.fs:1469#GetActiveSessionId`, `SageFs/DashboardTypes.fs:1477#synced`). Two tabs can watch two sessions at once, and neither read can borrow the other's answer.

A retarget clears the old worker cache, fetch time and live-bindings subscription before it follows the new session (`SageFs/Dashboard.fs:1677#artifact`). Every cached artifact belongs to the session it was fetched for, so the reset happens first and the new watch starts after. The connection keeps its own render memory across the switch, so the first render for the new session is a real render, not a skipped byte compare (`SageFs/Dashboard.fs:823#monotonic`).

</details>

## what breaks

A retarget that reuses the old cache shows session A's data while the header names B.

<details class="breaks-more">
<summary>more failure modes</summary>

The cache reset and subscription disposal happen before the new watch starts, not after.

An accessor that answers "the active session" for the whole daemon makes two tabs fight over one pointer. Each connection reads its own signal and passes that id to the per-session queries.

A subscription left subscribed keeps the old session's live bindings pushing into a view that no longer shows them. Dispose before the new subscribe.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-dashboard-shell` for the region and shell this session choice renders into. `sagefs-route-refusal` refuses a mutating call that names no session at all. `sagefs-dashboard-stream` keeps the stream and its snapshot guard once a connection has picked. `sagefs-cohort-seats` counts the seats of the cohort that session belongs to.

## try it

A session switch drops every artifact that belonged to the old view. The cache reset and subscription disposal happen before the new watch starts.

the decisive line is SageFs/Dashboard.fs:1677#artifact.

```proof
sed -n '1674,1684p' SageFs/Dashboard.fs
---
    let liveBindingsSub : (IDisposable option) ref = ref None

    /// Point this connection at another session (or the picker when None):
    /// every cached artifact is stale and the live-bindings watch follows.
    let retargetTo (sidOpt: WorkerProtocol.SessionId option) =
      currentSessionOpt <- sidOpt
      workerCache <- None
      lastWorkerFetch <- DateTime.MinValue
      lastSessionId <- currentSessionOpt |> Option.defaultValue (WorkerProtocol.SessionId.newId ())
      lastWorkingDir <- ""
      liveBindingsSub.Value |> Option.iter (fun d -> d.Dispose())
```

</details>
