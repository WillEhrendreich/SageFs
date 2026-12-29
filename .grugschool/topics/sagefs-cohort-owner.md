---
tier: 4
requires: present-seats, one-message
concepts: owner-subscription, scoped-events
covers: SageFs/DaemonMode.fs
already: You know the cohort panel counts present seats and that daemon state changes enter as one message.
learns: This page reads the cohort owner registry's subscriptions, so you can say why the daemon's own owner is subscribed by hand and why lease renewals stay quiet.
tools: proof, grill, quiz-why, fit-map
---

# the owner seeded before the hook gets its subscription by hand

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the owner seeded before the hook gets its subscription by hand" data-config="%5B%7B%22title%22%3A%22Owner%20subscription%22%2C%22detail%22%3A%22Cohort%20owners%20need%20one%20subscription%20each.%22%7D%2C%7B%22title%22%3A%22Scoped%20events%22%2C%22detail%22%3A%22The%20hook%20fires%20when%20an%20owner%20is%20created%2C%20and%20this%20owner%20was%20created%20before%20the%20hook%20was%20registered%2C%20so%20the%20hook%20never%20saw%20it.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Cohort owners need one subscription each.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="A SageFsMsg envelope enters a pure update press while browser signals travel on a dotted side path; the press emits state and an Effect parcel that reaches worker, session and watcher calls, and the worker's answer loops back as a message.">
  <figcaption>One change event carries its scope into the message path, so the tab that owns the cohort is the tab that redraws.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

The daemon's own owner is created before `SetOnOwnerStarted`, so startup subscribes that owner by hand. The hook covers owners created later (`SageFs/DaemonMode.fs:3700#ORDER`, `SageFs/DaemonMode.fs:3806#cohortOwners.SetOnOwnerStarted`).

The hook fires when an owner is created, and this owner was created before the hook was registered, so the hook never saw it. The daemon's own cohort would get no subscriber, no `CohortChanged` would ever fire for it, and the dashboard's cohort panel would freeze on the frame it first rendered. A member who joined or left would change nothing on screen, while every later scope kept working.

The registry holds one owner per scope, and the tests pin that two repositories get two owners with separate conductor seats while two agents in one repository still contend (`SageFs.Tests/CohortOwnersTests.fs:83#CONDUCTOR`, `SageFs.Tests/CohortOwnersTests.fs:103#contend`). The subscription story sits on top of that registry: every owner, seeded or lazy, needs its events wired to a redraw.

Lease renewals stay quiet because they change no visible fact. Other events carry their scope so one tab redraws the cohort that changed.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Owner%20subscription%22%2C%22detail%22%3A%22A%20hook%20registered%20after%20the%20seeded%20owner%20misses%20that%20owner%20forever.%22%7D%2C%7B%22title%22%3A%22Scoped%20events%22%2C%22detail%22%3A%22A%20loop%20over%20scopes%20at%20startup%20only%20ever%20sees%20the%20daemon's%20own%20cohort%2C%20because%20owners%20are%20created%20lazily%20the%20first%20time%20a%20scope%20is%20asked%20for.%22%7D%2C%7B%22title%22%3A%22Owner%20subscription%22%2C%22detail%22%3A%22A%20subscription%20that%20redraws%20on%20lease%20renewal%20floods%20every%20tab%20with%20renders%20that%20change%20nothing.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A hook registered after the seeded owner misses that owner forever.

<details class="breaks-more">
<summary>more failure modes</summary>

The daemon's own cohort renders once and then freezes while later scopes keep working. Subscribe the seed and register the hook.

A loop over scopes at startup only ever sees the daemon's own cohort, because owners are created lazily the first time a scope is asked for. The hook fires as each owner appears, so one registration covers every cohort the daemon will ever serve.

A subscription that redraws on lease renewal floods every tab with renders that change nothing. Filter the quiet events and carry the scope on the loud ones.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-cohort-seats` for the panel this subscription keeps moving, and `sagefs-loop` for the message path the change event joins. `sagefs-dashboard-stream` is the stream that carries the redraw to the tab.


## try it

The subscription filters lease renewals and raises a scoped change for every visible event. The line after the function subscribes the owner created before the hook.

the decisive line is SageFs/DaemonMode.fs:3722#LeaseRenewed.

```proof
sed -n '3722,3737p' SageFs/DaemonMode.fs
---
          | SageFs.Cohort.CohortEvent.LeaseRenewed _ -> false
          | _ -> true)
      // The scope travels with the event, so a client redraws the cohort that actually
      // changed rather than every cohort it happens to be showing — and a stale panel is
      // then distinguishable from a live one instead of looking identical.
      match visible with
      | true -> stateChangedEvent.Trigger(CohortChanged scope)
      | false -> ())

  subscribeCohortEvents cohortScope cohortOwner

  // Create a diagnostics-changed event (aggregated from workers)
  let diagnosticsChanged = Event<Features.DiagnosticsStore.T>()

  // Partially applied worker helpers (capture httpClient + readSnapshot)
  let getWorkerBaseUrl = getWorkerBaseUrl readSnapshot
```

The order comment records the defect: an owner created before the hook never reached it.

the decisive line is SageFs/DaemonMode.fs:3700#ORDER.

```proof
sed -n '3698,3710p' SageFs/DaemonMode.fs
---
  // refused for want of an owner. Every other scope gets its owner on first use.
  //
  // ORDER MATTERS AND WAS WRONG. `SetOnOwnerStarted` fires when an owner is CREATED, so a
  // hook registered after this line never sees the owner seeded here — the daemon's own
  // cohort would get NO subscriber, so no `CohortChanged` would ever fire for it and the
  // dashboard's cohort panel would freeze on the frame it first rendered. A member who
  // joined or left would change nothing on screen. Every LATER scope worked, which is why
  // this looked like a stale-count bug rather than a missing subscription.
  let cohortOwner = cohortOwners.OwnerFor cohortScope

  // WHY THE DAEMON'S OWN OWNER IS SUBSCRIBED HERE, BY HAND, RATHER THAN ONLY BY THE HOOK
  // BELOW. `SetOnOwnerStarted` fires when an owner is CREATED, and this owner was created
  // four hundred lines ABOVE the hook — so the hook never saw it. The daemon's own cohort
```

</details>
