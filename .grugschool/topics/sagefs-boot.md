---
tier: 3
concepts: settings-before-timeouts, one-port, closed-verbs, fail-closed-sweeps
covers: SageFs/Program.fs, SageFs.Core/DaemonPort.fs, SageFs.Core/OrphanTempDirSweep.fs, SageFs/DaemonMode.fs
already: You know which processes SageFs runs and that the dashboard, MCP agents and editor integrations are clients of one daemon.
learns: This page follows boot from the settings snapshot through the one-port rule and closed verbs to the fail-closed temp sweep, so you can predict what a too-early read captures.
tools: proof, grill, quiz-why, claim
breadth: subsystem
depth: mechanism
competency: predict what a too-early read captures at boot, and say why the port rule and the temp sweep fail closed
tests: SageFs.Tests/SettingsSnapshotTests.fs, SageFs.Tests/CustomPortOwnershipTests.fs, SageFs.Tests/OrphanTempDirSweepTests.fs
claims: boot-port-one-resolver
---

# boot fixes settings and ownership before work starts

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="boot fixes settings and ownership before work starts" data-config="%5B%7B%22title%22%3A%22Settings%20before%20timeouts%22%2C%22detail%22%3A%22This%20is%20the%20lifecycle%20half%20of%20the%20journey.%22%7D%2C%7B%22title%22%3A%22One%20port%22%2C%22detail%22%3A%22The%20daemon%20port%20has%20one%20home%20for%20the%20same%20reason.%22%7D%2C%7B%22title%22%3A%22Closed%20verbs%22%2C%22detail%22%3A%22The%20command%20line%20is%20a%20closed%20set.%22%7D%2C%7B%22title%22%3A%22Fail%20closed%20sweeps%22%2C%22detail%22%3A%22Temp%20cleanup%20fails%20closed.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/sagefs-boot.svg" alt="Saved settings sheets and one port rule seat two pins in a stone gate while the clock for work stays dark on the far side.">
  <figcaption>Settings and port ownership are seated before the clock starts.</figcaption>
</figure>

## why

This is the lifecycle half of the journey.

<figure class="thesis-diagram">
  <img src="art/diagram-daemon-worker.svg" alt="A daemon building holds one mailbox and a session registry shelf; per-session island huts hold benches and kilns behind process cones, with HTTP and SSE roads between them.">
  <figcaption>The daemon's mailbox and registry shelf sit beside its session workers. Boot seats settings and port ownership before those workers start.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

Before any worker exists, boot fixes the settings, the port and the ownership rules that make the process model in `daemon-worker-process-model` trustworthy.

SageFs scales its waits to the machine and fixes each scaled wait on the first read. The top-level `do` in `Program.fs` runs before `main`, reads the saved settings, establishes the machine tier and publishes one settings snapshot. Help and version skip the probe. The order matters because an early module value can read `Timeouts` before the tier exists (`SageFs/Program.fs:36#SettingsSnapshot.add`).

The daemon port has one home for the same reason. The command line wins over the configured port, and the configured port already holds the environment, saved setting and default. The watchdog and stdio bridge call that one rule. A plain `sagefs` reaches the shared daemon even when `SAGEFS_MCP_PORT` names its port (`SageFs.Core/DaemonPort.fs:69#Whether`).

The command line is a closed set. `Verb.all` reads every union case through reflection, so a new verb reaches the unknown-command refusal without a second hand-written list (`SageFs/Program.fs:203#union`, `SageFs/Program.fs:205#FSharpType.GetUnionCases`). A typo gets a nearby suggestion when one exists. Starting a daemon for an unknown word would leave a terminal attached to a process that keeps running.

Temp cleanup fails closed. A directory needs a recorded owner pid and proof that the owner is gone. A missing marker, a live owner or an owner whose liveness cannot be determined leaves the directory alone (`SageFs.Core/OrphanTempDirSweep.fs:65#OwnerLiveness.Gone`, `SageFs.Core/OrphanTempDirSweep.fs:67#OwnerLiveness.Unknown`). The daemon writes its own marker and re-runs the sweep on a timer (`SageFs/DaemonMode.fs:135#daemon.pid`, `SageFs/DaemonMode.fs:4363#15-minute`).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Settings%20before%20timeouts%22%2C%22detail%22%3A%22A%20module-level%20value%20that%20reads%20Timeouts%20freezes%20the%20default%20tier%20for%20the%20whole%20process.%22%7D%2C%7B%22title%22%3A%22One%20port%22%2C%22detail%22%3A%22A%20second%20port%20resolver%20lets%20the%20bridge%2C%20watchdog%20and%20daemon%20disagree.%22%7D%2C%7B%22title%22%3A%22Closed%20verbs%22%2C%22detail%22%3A%22A%20hand-written%20verb%20list%20drifts%20from%20the%20union.%22%7D%2C%7B%22title%22%3A%22Fail%20closed%20sweeps%22%2C%22detail%22%3A%22A%20sweep%20that%20guesses%20at%20ownership%20can%20delete%20a%20live%20daemon's%20data.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A module-level value that reads `Timeouts` freezes the default tier for the whole process.

<details class="breaks-more">
<summary>more failure modes</summary>

The settings snapshot arrives later and cannot repair that first read. A slow machine then runs with fast-machine waits.

A second port resolver lets the bridge, watchdog and daemon disagree. A client reaches one port while the supervisor watches another. A machine-wide port variable also starts a second daemon when plain `sagefs` treats that variable as a request for a private port.

A hand-written verb list drifts from the union. A new command disappears from the refusal and a typo loses its suggestion. Reflection keeps the list complete and the exhaustive `text` function keeps each spelling beside its case.

A sweep that guesses at ownership can delete a live daemon's data. The safe failure leaves a stale directory on disk. The unsafe failure removes files that a running process still needs.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `.grugschool/start.md` first, then `SageFs/Program.fs` for the top-level `do`, `DaemonPort` and `Verb`. Read `SageFs.Core/OrphanTempDirSweep.fs` for the ownership proof. This page sits before `sagefs-loop`, which explains the model and effect edge that boot brings to life. `sagefs-mcp` later shows how tool calls reach the workers that boot starts.

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="A paper-cutout assembly line: a facts slip feeds a pure standing press that sorts into three doors; a plan ticket carries a plan id and one confirmation clip; a guard arch admits a path strictly inside a managed root and refuses a symlink that escapes it.">
  <figcaption>A sweep removes a directory only after a recorded owner is gone. An owner whose liveness stays unknown leaves the directory alone.</figcaption>
</figure>

## try it

Run the first proof from the repository root. The sequence is directory, saved settings, tier, snapshot. The help and version branch returns before the probe.

the decisive line is `SageFs/Program.fs:36#SettingsSnapshot.add`.

```proof
sed -n '20,38p' SageFs/Program.fs
---
do
  let asksForNothing =
    Environment.GetCommandLineArgs()
    |> Array.skip 1
    |> Array.exists (fun a -> a = "--help" || a = "-h" || a = "--version" || a = "-v")
  match asksForNothing with
  | true -> ()
  | false ->
    // What the Settings page saved is resolved against the environment (a person's variable wins), before the tier
    // is worked out (a saved tier is a person's choice, like the variable) and before `Timeouts` is first read.
    // It reads the layer file and nothing else: `SettingsBootstrap` and `EnvBackedSettings` do not touch `Timeouts`.
    let dataDir = DataDirChoice.dataDirectory ()
    let saved = SettingsBootstrap.resolveSaved dataDir
    let forcedTier = SettingsInForce.lookup Environment.GetEnvironmentVariable saved.Snapshot MachineTier.envVar
    let resolution = MachineStartup.establish dataDir forcedTier
    let tierName, tierText = MachineStartup.tierEntry resolution
    match SettingsSnapshot.add tierName tierText saved.Snapshot with
    | Ok snapshot -> SettingsInForce.establish snapshot |> ignore
    | Error why -> eprintfn "sagefs: the machine tier could not be added to the settings snapshot: %A" why
```

The sweep reaches `Gone` as the only removing answer. `Running` and `Unknown` both return false.

the decisive line is `SageFs.Core/OrphanTempDirSweep.fs:65#OwnerLiveness.Gone`.

```proof
sed -n '61,67p' SageFs.Core/OrphanTempDirSweep.fs
---
    match readMarker dir with
    | None -> false
    | Some pid ->
      match liveness pid with
      | ShadowCopy.OwnerLiveness.Gone -> true
      | ShadowCopy.OwnerLiveness.Running
      | ShadowCopy.OwnerLiveness.Unknown -> false)
```

</details>
