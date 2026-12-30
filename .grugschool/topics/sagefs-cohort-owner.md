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

<figure class="toy-figure" data-concepts="owner-subscription, scoped-events">
<div class="toy" data-toy="trace-model" data-model="sagefs-cohort-owner" data-title="Who subscribes the cohort owner?"></div>
<figcaption>Change the owner setup and lease scope. The seeded daemon owner needs its own subscription, and only its scope redraws.</figcaption>
</figure>

## why

Cohort owners need one subscription each.

```diagram
kind: flow
tag: loop
title: one message changes state; effects cross one edge
sub: one SageFsMsg enters a pure update press; one Effect parcel reaches the edge
node: cream | SageFsMsg | +one envelope; +no direct field writes
node: amber | SageFsUpdate | +pure press; +reads message and model
node: moss | output | +new model state; +Effect (data)
node: stone | EffectDeps | +worker; +session ops; +watcher; +reply → msg
note: cycle owned by discovery · bounded while a run streams · source hashes exact buffer text to a blob id
footer: state changes in the pure core; effects leave through one injected edge.
caption: One change event carries its scope into the message path, so the tab that owns the cohort is the tab that redraws.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

The daemon's own owner is created before `SetOnOwnerStarted`, so startup subscribes that owner by hand. The hook covers owners created later (`SageFs/DaemonMode.fs:3700#ORDER`, `SageFs/DaemonMode.fs:3806#cohortOwners.SetOnOwnerStarted`).

The hook fires when an owner is created, and this owner was created before the hook was registered, so the hook never saw it. The daemon's own cohort would get no subscriber, no `CohortChanged` would ever fire for it, and the dashboard's cohort panel would freeze on the frame it first rendered. A member who joined or left would change nothing on screen, while every later scope kept working.

The registry holds one owner per scope, and the tests pin that two repositories get two owners with separate conductor seats while two agents in one repository still contend (`SageFs.Tests/CohortOwnersTests.fs:83#CONDUCTOR`, `SageFs.Tests/CohortOwnersTests.fs:103#contend`). The subscription story sits on top of that registry: every owner, seeded or lazy, needs its events wired to a redraw.

Lease renewals stay quiet because they change no visible fact. Other events carry their scope so one tab redraws the cohort that changed.

</details>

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
