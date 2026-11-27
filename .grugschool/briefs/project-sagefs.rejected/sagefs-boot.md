---
tier: 3
concepts: settings-before-timeouts, one-port, closed-verbs, fail-closed-sweeps
covers: SageFs/Program.fs, SageFs/DaemonMode.fs
---

# boot puts the settings in place before any wait is read

## why

SageFs scales its waits to the machine. The scaling is fixed the first time `Timeouts` is read, so the settings snapshot must exist before anything touches it. A top-level `do` in the last file runs at entry, in order, ahead of every binding below it and ahead of `main` (SageFs/Program.fs:13#binding). That `do` skips the work when the command line asks for help or version (SageFs/Program.fs:18#touches). Otherwise it reads the saved settings (SageFs/Program.fs:32#resolveSaved), works out the tier (SageFs/Program.fs:33#MachineTier), and establishes the snapshot (SageFs/Program.fs:36#SettingsSnapshot). The comment states the goal at the top (SageFs/Program.fs:9#executable) and the order that matters (SageFs/Program.fs:10#BEFORE).

The order was learned from a failure. A first version did the work inside `main`, and the daemon's log said the waits were read before the tier was established (SageFs/Program.fs:15#established). A `do` in an earlier file stayed uninitialised until something used it. Asking `DaemonState` for the directory also read `Timeouts` through its static values (SageFs/Program.fs:17#static). `DataDirChoice.dataDirectory` touches neither, which is why the boot uses it (SageFs/Program.fs:18#touches).

The port has one home for the same reason. `DaemonPort` owns the order, because the watchdog and the stdio bridge have to reach the same answer (SageFs/Program.fs:83#deciding), and `resolveMcpPort` calls it (SageFs/Program.fs:84#DaemonPort.resolve). A plain `sagefs`, or a flag naming the configured port, means the shared daemon (SageFs/Program.fs:88#everybody). Only a flag naming something else starts a daemon of the caller's own. A machine-wide variable used to read as an own port and spawn a second daemon beside the running one (SageFs/Program.fs:92#beside).

The command line is a closed set. `Verb` lists the words `sagefs` knows (SageFs/Program.fs:159#Anything), and the full list is read off the union by reflection (SageFs/Program.fs:203#union), so a new case cannot be left out of the refusal. A typo gets a suggestion within a small edit radius (SageFs/Program.fs:215#character), and a near miss is offered (SageFs/Program.fs:218#mistyped). An unknown word is refused, because starting a daemon for a typo leaves a terminal hanging (SageFs/Program.fs:153#leaves).

Temp cleanup fails closed. A directory is removed only when its recorded owner pid is provably gone (SageFs/DaemonMode.fs:157#determined). The daemon writes its own pid into its data dir (SageFs/DaemonMode.fs:142#scanned). The sweep runs at startup (SageFs/DaemonMode.fs:148#Reclaims) and again on a timer (SageFs/DaemonMode.fs:161#periodically), so one long-lived daemon does not sit beside another dead process's leak (SageFs/DaemonMode.fs:160#depending).

The worker call path turns a pipe break into one error and one notification. A broken pipe reveals a dead worker (SageFs/DaemonMode.fs:24#reveals), and the handler posts a session command to close the race with the process exit (SageFs/DaemonMode.fs:25#Posts). An empty session id returns `SessionNotFound` before any proxy is asked (SageFs/DaemonMode.fs:44#SessionNotFound).

## what breaks

A module-level value that reads `Timeouts` in an early file freezes the waits at the default tier. The snapshot is not in place yet, and every later read returns the same wrong number.

Asking `DaemonState` for the data directory during boot reads `Timeouts` through its static values. A slow machine then runs with fast-machine waits for the life of the process.

A second port resolver gives the watchdog and the bridge different answers. A client reaches one daemon while the bridge watches another.

A verb that skips the union-derived list disappears from the refusal, so a typo gets no suggestion and the person sees a shorter command set.

A sweep that removes a directory with no marker deletes a live daemon's data. The fail-closed rule is the only thing between a stale name and a live process.

## where it fits

Read .grugschool/start.md first, then `SageFs/Program.fs` for the top-level `do`, `DaemonPort` and `CliCommand`, then `SageFs/DaemonMode.fs` for the daemon infrastructure and the proxy. This topic sits before the loop: it explains the process that owns the sessions and the values that must exist before any wait is read. The loop page starts where this one ends, with a model and a message.

## try it

Open `SageFs/Program.fs` at the top-level `do`. Run the proof and follow the calls in order: settings, tier, snapshot. Then move the first `Timeouts` read above `SettingsSnapshot.add`, and the daemon log names the failure again.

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

The first statement decides whether the probe runs at all. The rest is ordered: directory, saved settings, tier, snapshot.
