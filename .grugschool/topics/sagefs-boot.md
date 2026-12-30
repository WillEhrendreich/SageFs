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

```diagram
kind: flow
tag: boot
title: settings and port ownership are seated before work starts
sub: saved settings, machine tier and one port answer are fixed before a wait begins
node: cream | saved settings | +data dir; +saved settings; +tier; +snapshot
node: stone | one port rule | +flag over configured; +environment over saved; +default last
node: amber | two pins seated | +settings; +port; +no reads past here
node: moss | work starts | +watchdog; +bridge; +Timeouts first read
node: rust | side path | +help / version; +skip the probe
footer: an early read before the pins is the bug the gate refuses.
concepts: settings-before-timeouts, one-port, closed-verbs, fail-closed-sweeps
caption: Settings and port ownership are seated before the clock starts.
```

<figure class="toy-figure" data-concepts="settings-before-timeouts, one-port, closed-verbs, fail-closed-sweeps">
<div class="toy" data-toy="trace-model" data-model="sagefs-boot" data-title="What is fixed before the daemon starts work?"></div>
<figcaption>Change the settings read, port resolver, verb list and temp sweep. Boot fixes one settings snapshot and ownership before the work clock starts.</figcaption>
</figure>

## why

This is the lifecycle half of the journey.

```diagram
kind: flow
tag: processes
title: one daemon owns every session
sub: a worker crash never takes the daemon or another session with it
node: cream | clients | +editor; +dashboard; +MCP
node: amber | daemon | +one mailbox; +session registry; +respawns workers
node: moss | worker A | +session A; +FSI host process
node: moss | worker B | +session B; +FSI host process
note: crash → daemon respawns a fresh worker; user code and state stay in the FSI host.
footer: HTTP asks out · SSE streams state back.
caption: The daemon's mailbox and registry shelf sit beside its session workers. Boot seats settings and port ownership before those workers start.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

Before any worker exists, boot fixes the settings, the port and the ownership rules that make the process model in `daemon-worker-process-model` trustworthy.

SageFs scales its waits to the machine and fixes each scaled wait on the first read. The top-level `do` in `Program.fs` runs before `main`, reads the saved settings, establishes the machine tier and publishes one settings snapshot. Help and version skip the probe. The order matters because an early module value can read `Timeouts` before the tier exists (`SageFs/Program.fs:36#SettingsSnapshot.add`).

The daemon port has one home for the same reason. The command line wins over the configured port, and the configured port already holds the environment, saved setting and default. The watchdog and stdio bridge call that one rule. A plain `sagefs` reaches the shared daemon even when `SAGEFS_MCP_PORT` names its port (`SageFs.Core/DaemonPort.fs:69#Whether`).

The command line is a closed set. `Verb.all` reads every union case through reflection, so a new verb reaches the unknown-command refusal without a second hand-written list (`SageFs/Program.fs:203#union`, `SageFs/Program.fs:205#FSharpType.GetUnionCases`). A typo gets a nearby suggestion when one exists. Starting a daemon for an unknown word would leave a terminal attached to a process that keeps running.

Temp cleanup fails closed. A directory needs a recorded owner pid and proof that the owner is gone. A missing marker, a live owner or an owner whose liveness cannot be determined leaves the directory alone (`SageFs.Core/OrphanTempDirSweep.fs:65#OwnerLiveness.Gone`, `SageFs.Core/OrphanTempDirSweep.fs:67#OwnerLiveness.Unknown`). The daemon writes its own marker and re-runs the sweep on a timer (`SageFs/DaemonMode.fs:135#daemon.pid`, `SageFs/DaemonMode.fs:4363#15-minute`).

</details>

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
caption: A sweep removes a directory only after a recorded owner is gone. An owner whose liveness stays unknown leaves the directory alone.
```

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
