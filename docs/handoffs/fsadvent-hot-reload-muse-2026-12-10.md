# Recovery handoff: S-hot-reload-1210 (hot-reload and live-values rehearsal, 2026-12-10)

**Status: reconstruction only.** This file was written after the task it describes had completed,
from this session's history, the two repositories' current diffs, and the raw log artifacts still on
disk. It is a report of what was observed. **It is not product acceptance**, and nothing in it was
re-run for this recovery. Facts that cannot be recovered from those sources are marked *unknown*.

## Original objective

Rehearse the remaining hot-reload and live-values editor journeys against the installed
SageFs 0.6.1023 using the existing disposable `sagefs.nvim` e2e fixtures, only after verifying
isolated ports, normal launch and cleanup. Record actual results and the remaining demo limitation;
make fixture-only corrections if necessary. Never touch the shared daemon, install packages, or
perform process-kill drills. End after that one task, with evidence, not inferred success.

## What exists now (verified during this recovery, 2026-12-10)

Raw artifacts still present under `/tmp/opencode/` (sizes and mtimes as listed by `ls`):

| Artifact | Bytes | mtime (local) |
|---|---|---|
| `sagefs-nvim-e2e-hotreload-raw-20261210-080858.log` | 2180 | Dec 10 08:09 |
| `sagefs-nvim-e2e-hotreload-fixed-20261210-080940.log` | 1044 | Dec 10 08:10 |
| `sagefs-nvim-e2e-livevalues-20261210-081037.log` | 2053 | Dec 10 08:10 |

Result lines grepped from those files during recovery match the session record:
`0 passed, 5 failed` (hot-reload unmodified), `6 passed, 0 failed` (hot-reload corrected),
`11 passed, 0 failed` (live values).

Repository changes attributable to that task, still uncommitted:

- `~/Work/sagefs.nvim`: `spec/e2e/e2e_hotreload_spec.lua` modified, **+23 lines, 0 deletions**
  (`git diff`: one inserted block after line 14 — a "project session" describe that posts
  `/api/sessions/create` for the temp `MultiFile` project and waits for `Ready`).
  The same repo also shows `spec/e2e/e2e_eval_spec.lua` modified (+29/−4); that change belongs to
  the preceding eval task, not to S-hot-reload-1210.
- `/home/will/Work/SageFs`: `docs/handoffs/fsadvent-hotreload-livevalues-2026-12-10.md` (4948 bytes,
  Dec 10 08:10) was written by that task. Other entries in `git status` (`docs/demo-checklist-2026-12-12.md`,
  `scripts/ship.fsx`, `docs/RELEASE-FOCUS-2026-12-06.md`, other handoffs) are other workers' and were
  not changed by that task.

## Test results as recorded in session history

Versions at the time: SageFs `0.6.1023.0 (net11.0, .NET 11.0.0)`, core `0.6.1023+6e87b7c`,
apiVersion 5; plugin `v0.5.249-474-gfe2e182`, `version.lua` = `"0.6.1023"`, api range 3..5;
Neovim `NVIM v0.12.6`. (Taken from the preceding tasks' recorded output; *unknown* whether any of
these changed between that task and this recovery — they were not re-queried here.)

Isolation as recorded then: hot-reload ports 47753/47754, live-values ports 47811/47812, free before
and after; harness daemon from a temp `SAGEFS_DATA_DIR` with `--no-resume --owner-pid <nvim> --ttl 4h`;
shared daemon PID 1567 read only, unchanged.

| Run | Command | Result |
|---|---|---|
| Hot reload, unmodified fixture | `nvim --headless --clean -u NONE -l spec/e2e/e2e_hotreload_spec.lua` (exit 1) | **0 passed, 5 failed.** First failure: `can use Domain types` at `e2e_hotreload_spec.lua:21`, expected 200 got 404, after `FSI warmup did not succeed within 30s` |
| Hot reload, fixture corrected | same command (exit 0) | **6 passed, 0 failed**: session Ready; `Domain`, `Logic.toFahrenheit`, `Api.formatTemperature` evals; file-modification case; eval after change |
| Live values, unmodified fixture | `nvim --headless --clean -u NONE -l spec/e2e/e2e_live_values_spec.lua` (exit 0) | **11 passed, 0 failed**, including Safe-mode bindings and `:SageFsWorkflow` to Hot Reload |

The hot-reload correction was the session-creation block described above, mirroring
`e2e_debug_spec.lua`. Live values needed no correction (it already creates its own session).

## Remaining gaps

- **Hot reload is proven only to the level the fixture asserts.** The file-modification case checks
  that the daemon still answers 200 after an edit; it does not prove the reload had been applied, nor
  that the new `Pressure` type binds. The edit→reload-applied beat remains unrehearsed.
- The `FSI warmup did not succeed within 30s` warning still appears on the hot-reload run (expected:
  the harness warmup probes `/exec` before any session exists).
- Runs were **headless** (`nvim --headless`); an interactive-editor journey was not exercised.
- Both fixture corrections (eval spec from the preceding task, hot-reload spec from this one) are
  **uncommitted** in `~/Work/sagefs.nvim`.
- *Unknown:* exact wall-clock duration of each run (the logs carry no elapsed total; the shell
  timeouts were 900 s / 1200 s), machine load/memory during the runs, and whether the temp project
  paths in the two hot-reload logs differ beyond the recorded `/tmp/nvim.will/...` prefixes.

## Next bounded action

One interactive Neovim rehearsal of the edit beat only: open the disposable `MultiFile` sample in a
real (non-headless) Neovim against an isolated daemon, edit `Domain.fs`, wait for the session status
to report the reload applied, then evaluate the new type. That closes the one unproven beat above
without touching the shared daemon.
