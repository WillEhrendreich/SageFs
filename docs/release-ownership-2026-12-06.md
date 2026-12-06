# Release ownership: what is now measured, and what is still open

2026-12-06. 0.6.1021 is published and verified (NuGet, GitHub release, tag, plugin
bump). This page records the work that followed: gates that survive an interruption,
a budget derived from the real deadlines, a runner that says when it cannot publish,
one version authority, and an installed-user run against the public artifact.
Every receipt below is a line of output from the machine.

## Gates that survive an interruption

A tier's pass record holds the inputs digest, the commit, the ledger row and an end
line. It is written with a temp file, `FileStream` with `Flush(true)` and a rename, so a
reader sees a whole record or none. Reuse asks, in this order: is a store configured,
is the checkout dirty, does a record exist, was the run cancelled, was the verdict
Trusted, is the commit the same, is there a ledger row, and are the inputs the same.
Any `no` runs the tier.

**The proof, on 4257a53b (the commit that made the hook read the tier's own ledger).**

- A gate started at 12:10. `--ratchets` went green in 18 s (no inputs, so no record),
  `--integration-hr` went green in 837 s, and its record appeared *during* the stage:
  `tier-passes/4257a53bf8da…/integration-hr.pass`.
- The pipeline was killed with the host shards running. The log ends with
  `no failure report was written by this pass`, which is what an interruption looks like.
- The tier-passes directory held `integration-hr.pass` and `partition.json` after the kill.
- A resume of the same commit printed:
  `── tier --integration-hr  reused: green in 837s on 2026-12-06T12:26:35-06:00, the same
  commit and the same bytes (record 013b7f9135b3)`. The 14 minutes were not spent twice.

**A record that is not whole does not authorize a release.** The same record was cut back
to its header and key line, the gate was killed and resumed again, and it printed:
`pass records: --integration-hr  runs (record unreadable (cut short: no end line))`. The
tier ran.

Changed inputs, a stale record, a cancelled run, a non-Trusted verdict, a mismatched
commit and a dirty checkout are unit cases in `PassRecordTests` (32 green), and the
authorize order is asserted there in the same order the gate relies on.

**A defect this proof found.** The hook added in 9f46d8f7 read the *merged* trust ledger,
which the stage writes only after the last tier exits, so every tier found no row, kept
nothing and said nothing: the 9f46d8f7 run had `--ratchets` green in 18 s and an empty
tier-passes directory. The fix (4257a53b) reads the tier's own ledger file first and now
prints the reason whenever it keeps nothing.

## The budget comes from one deadline

`TierPlan` now derives every ceiling from the workflow's own kill: a 7200 s workflow, a
300 s publish handoff, so the pipeline gets 6900 s, the pass 6840 s, and each tier stage
`pipeline - elapsed - 120 s` with a ten-minute floor.

The defect this replaces: on 2026-12-06 a gate died at
`── STAGE #12 test tiers finished. 5400403ms` with 9 of 18 tiers green and ~35 minutes
of pipeline unused, because the step cap was a flat 5400 s. 5,400,403 ms is the
measurement that names it.

Measured on the last green gate: analyzers 141.7 s, test tiers 4,480.9 s (74.7 min),
classify and report under a second, package and pack 9.1 s, packaged tool smoke 32.8 s,
so the post-test work is about 42 s, well inside the 120 s reserve. Tier peaks: host
shards 3.6–5.8 GiB, browser 6.6 GiB, defaults 5.4–5.9 GiB, ratchets 0.9 GiB against a
3 GiB reserve and 30 GiB of RAM.

## The runner says when it cannot publish

- `scripts/github-runner-sagefs.service` restarts on any exit (`Restart=always`), kills
  its whole cgroup (`KillMode=control-group`), and bounds a start loop at six tries in
  ten minutes. The old `Restart=on-failure` is what left it down eighteen hours after a
  clean exit on 2026-12-05.
- `scripts/runner-health.fsx` exits 1 when no `sagefs-local` runner is online, 2 when a
  recent job has queued past the threshold, and 3 when `--commit <sha>` finds no run for
  a pushed commit. `ship` runs it before the push and again after it, so a push nobody
  takes is reported as a queued release instead of a published one.
- The abandoned 2026-10-01 run 36803869097 was cancelled on 2026-12-06.
- The same script silently ignored every documented `--flag` until this work: FSI drops
  the `--` separator, and the parser that skipped to it consumed the whole argument list.

## One version authority

`Directory.Build.props` is the version. The root `VERSION` file said 0.6.1016 while the
release was 0.6.1021; `scripts/bump-version.fsx` now writes it from `ReleaseRules.versionFileText`,
and a test reads both and fails when they differ (proved red at 0.6.1016, green at 0.6.1021).

## The installed user's run, against nuget.org

All of this ran in a throwaway `DOTNET_CLI_HOME`, `NUGET_PACKAGES` and `SAGEFS_DATA_DIR`,
so the machine's own daemon was never touched.

- `dotnet tool install --global SageFs --version 0.6.1021` →
  `SageFs version 0.6.1021.0 (net11.0, .NET 11.0.0)`.
- Upgrade: install 0.6.1016, then `dotnet tool update --global SageFs` → 0.6.1021.
- Uninstall removes the command; reinstall restores it.
- `sagefs check` runs every row, and `sagefs` starts a daemon on its own port pair;
  `sagefs status` names the PID, versions and both URLs.
- A session on a three-file sample reached Ready in 6.7 s with the project loaded; an eval
  returned `val it: int = 30`; `run_tests` returned `15 passed, 0 failed, 0 skipped, 0 did
  not report`.
- A worker killed with `kill -9` came back in under ten seconds with a new `workerPid` and
  `lifecycle: Ready`.
- An edit from a shell turned the session's `sourceState` to `Stale` with
  `changedFiles: [{because: EditedAfterBuild}]`, so file watching does not depend on an
  editor.

**The PATH defect this found.** `sagefs setup` writes `"command": "sagefs"`, and a client
launched from a desktop icon never reads a shell rc file: `env -i PATH=/usr/bin:/bin sagefs
mcp` answers `command not found` while the same editor started from a terminal works.
`sagefs check` gained a `Client path` row that names the absolute path to register. Both
states were verified against the built CLI.

**Two limits worth knowing.** A `sagefs call` carries no member token, so tools that take
no session id (`list_tests`, `switch_workflow`) cannot reach another process's session, and
say so with the token command; `sagefs member mint` cannot be pointed at a daemon on a
non-default port and answers `HTTP 400 with a body this command cannot read` when tried.

## The independent review, and what it changed

An independent reviewer audited the five commits against the doctrine and returned `Needs
rework` with two critical findings. Both were real, both are fixed below.

**The post-push check measured the wrong thing.** GitHub creates a workflow run object the
moment a push lands, even with no runner listening, and leaves it `queued`; run 36803869097
is that shape, queued since 2026-10-01. The check counted the object, so it reported a
healthy release during exactly the outage it was written for. `runner-health --commit` now
exits 3 unless a run has started (`in_progress`) or finished (`completed`), and `ship` asks
at once, then after 20 s, then after 45 s. Proven against a queued commit
(5750ac4e, exit 3) and a released one (23af073c, exit 0).

**`sagefs check` could hand a user a command that starts nothing.** Run as `dotnet
SageFs.dll check`, `Environment.ProcessPath` is the dotnet host, and the row told the user
to register `/usr/share/dotnet/dotnet mcp`. The row now stands aside unless the process is
named `sagefs`, with a test for the host case.

Also from the review: `ship` exits non-zero when GitHub cannot be asked (it used to print a
warning and exit 0, which reads as released); `runner-health` refuses unknown or valueless
arguments instead of silently checking nothing; a tier's ledger file is cleared at the start
of a run, and a tier's own row outranks the merged copy of an older one; the `Client path`
property now generates a PATH that may lack the tool.

Round two found the check still passing on a run that was cancelled by a later push, and
`ship` treating a finished-but-failed run as published. Both are closed: only an
`in_progress` run or a `completed` run whose conclusion is `success` counts as taken, a
run that finished any other way exits 4 and stops `ship` with the run's URL. A flag in a
value position (`--repo --commit`) is refused as usage.

One round-two finding is wrong and is recorded as such rather than patched: it read the
own-file ledger preference as certifying two runs, when a record is kept by the tier process
that just finished, on a clean tree, with its own ledger row and a `Trusted` verdict, and a
reused tier is refused a record by the `reused` branch of `authorize`.
Queued and not fixed here: a ledger row that fails to parse is reported as a missing row
(`PassRecord.tierOfRow` swallows the reason, so `authorize` says "wrote no ledger row");
the tier stage keeps a ten-minute floor past the pipeline ceiling, which a stage that
starts after 113 minutes can hand out past the run's own deadline; `postTestReserveSeconds`
is 120 s while the pass ceiling reserves 60 s, and the two sentences describing the same
post-test work should be one number.
## Still open

- The tip of this work (through eaffc91f) has not had a full 18-tier gate. Each slice was
  built and its own suites were run unfiltered at tier scope; the whole-gate confirmation
  is the next run.
- `sagefs member mint` on a non-default port, and the session-scoped tools reachable from
  `sagefs call`, are open usability defects with the receipts above.
- The plugin's `api_range` and the daemon's `apiVersion` were not touched by these commits;
  no wire surface changed.