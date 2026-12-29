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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="one connection names the session it is watching" data-config="%5B%7B%22title%22%3A%22Connection%20retarget%22%2C%22detail%22%3A%22Session%20choice%20belongs%20to%20one%20browser%20connection.%22%7D%2C%7B%22title%22%3A%22Viewing%20signal%22%2C%22detail%22%3A%22A%20retarget%20clears%20the%20old%20worker%20cache%2C%20fetch%20time%20and%20live-bindings%20subscription%20before%20it%20follows%20the%20new%20session.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

## why

Session choice belongs to one browser connection.

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three client slips feed one daemon in the centre, with three workers beneath it and an isolated FSI host behind a process boundary; dotted lines carry snapshots back to the clients.">
  <figcaption>Each client reaches the daemon through its own line, carrying the session it watches.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

The `viewingSessionId` signal names the session in that tab, and the stream keeps its own current session and cohort scrub position. There is no daemon-global active-session accessor for the dashboard, and the signal is the per-connection source of truth synced with the backend (`SageFs/DashboardTypes.fs:1469#GetActiveSessionId`, `SageFs/DashboardTypes.fs:1477#synced`). Two tabs can watch two sessions at once, and neither read can borrow the other's answer.

A retarget clears the old worker cache, fetch time and live-bindings subscription before it follows the new session (`SageFs/Dashboard.fs:1677#artifact`). Every cached artifact belongs to the session it was fetched for, so the reset happens first and the new watch starts after. The connection keeps its own render memory across the switch, so the first render for the new session is a real render, not a skipped byte compare (`SageFs/Dashboard.fs:823#monotonic`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Connection%20retarget%22%2C%22detail%22%3A%22A%20retarget%20that%20reuses%20the%20old%20cache%20shows%20session%20A's%20data%20while%20the%20header%20names%20B.%22%7D%2C%7B%22title%22%3A%22Viewing%20signal%22%2C%22detail%22%3A%22An%20accessor%20that%20answers%20%5C%22the%20active%20session%5C%22%20for%20the%20whole%20daemon%20makes%20two%20tabs%20fight%20over%20one%20pointer.%22%7D%2C%7B%22title%22%3A%22Connection%20retarget%22%2C%22detail%22%3A%22A%20subscription%20left%20subscribed%20keeps%20the%20old%20session's%20live%20bindings%20pushing%20into%20a%20view%20that%20no%20longer%20shows%20them.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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
