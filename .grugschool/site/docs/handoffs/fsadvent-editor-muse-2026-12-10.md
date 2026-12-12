# FSAdvent editor journey: Neovim spec against an isolated 0.6.1023 daemon, 2026-12-10

The remaining editor-to-isolated-daemon evaluation journey, run with the existing
`sagefs.nvim` e2e fixture (`spec/e2e/e2e_eval_spec.lua`) against the installed SageFs.
One bounded run per attempt, no downloads, no process-kill drills.

## Versions

- SageFs (installed tool): `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)`; daemon
  reports core `0.6.1023+6e87b7c`, `apiVersion 5`.
- Plugin: `sagefs.nvim v0.5.249-474-gfe2e182` (`fe2e182`), `lua/sagefs/version.lua` =
  `"0.6.1023"`, declared api range 3..5 (`lua/sagefs/compat.lua`). Compatible.
- Neovim: `NVIM v0.12.6`.
- Sample: the fixture's disposable `Minimal` copy (`Library.fs`, `Minimal.fsproj`), made by the harness in a temp dir.

## Isolation confirmed before the run

- Fixed ports 47749 (MCP) and 47750 (dashboard): free before and after every run.
- The harness starts its own daemon from a temp `SAGEFS_DATA_DIR` with
  `--mcp-port 47749 --no-resume --owner-pid <nvim pid> --ttl 4h`
  (`spec/e2e/daemon_launch.lua`), and stops it and removes its temp dirs itself.
- Launch flags and cleanup match what installed 0.6.1023 supports.
- Shared daemon untouched throughout: PID 1567, port 37749, `0.6.1023+6e87b7c`, 1 active session,
  before and after. No shared session was created, switched or reset.

## First run (unmodified fixture)

Command: `nvim --headless --clean -u NONE -l spec/e2e/e2e_eval_spec.lua` (exit 1).
Raw output: `/tmp/opencode/sagefs-nvim-e2e-eval-20261209-204037.log`.

Result: **3 passed, 5 failed.**

- PASS: health 200; version 200 (apiVersion present); `/api/status` 200.
- **Exact first failure:** `POST /exec > evaluates simple expression` at
  `spec/e2e/e2e_eval_spec.lua:36`: `exec status: expected 200, got 404`, preceded by
  `[harness] Warning: FSI warmup did not succeed within 30s`.
- Then the other three `/exec` cases 404, and `POST /reset` 400.

Diagnosis: the spec assumed the bare (`--no-resume`) daemon would present a session for the fixture
project. In 0.6.1023 it has none, so `/exec` answers 404 ("No active session" in the body, which the
harness warmup even checks for). `POST /exec` itself exists (`SageFs/McpServer.fs:2887`); this is a
fixture assumption, not a daemon or plugin-source defect. Other suites in the same harness already
create their own session (`warmup = false`, e.g. `e2e_debug_spec.lua`).

## Smallest fixture-only correction

Only `spec/e2e/e2e_eval_spec.lua` was changed (29 insertions, 4 deletions; no daemon code, no plugin
source under `lua/`). Two changes, both inside the spec:

1. Before the original cases, create the fixture's project session
   (`POST /api/sessions/create` with `projectSelection = "these"`, `projects = { <Minimal.fsproj> }`,
   `workingDirectory = <temp project>`; route at `SageFs/McpServer.fs:4154`) and wait until
   `GET /api/sessions` reports it `Ready`, capturing its id.
2. The reset case now posts `{ sessionId = <id> }`. A body-less reset is ambiguous (400) because the
   bare daemon's own session plus the fixture's make more than one; the route names a session
   explicitly rather than guessing (`resolveMutatingRouteSession`, `SageFs/McpServer.fs:2709`).

## Rerun after the correction

Command: same, exit 0. Raw output: `/tmp/opencode/sagefs-nvim-e2e-eval-fixed2-20261210-005014.log`
(an intermediate run with only change 1 is at `...-fixed-20261210-004916.log`: 8 passed, 1 failed on `/reset`).

**9 passed, 0 failed**, including: session Ready; health/version 200; `/exec` evaluates
`let x = 42`, reports an error for invalid code, evaluates `Library.add 2 3` and
`Library.factorial 5`; `/api/status` 200; `/reset` 200 with the session named; daemon healthy after.

One residual harness warning remains and is expected: `FSI warmup did not succeed within 30s`.
The harness warmup probes `/exec` before the spec creates its session, finds none, and warns; the
session the spec then creates is what the cases use.

## State after

- Daemon stopped by the harness (`Daemon stopped.` in both runs); ports 47749/47750 free; temp project and data dirs removed.
- Shared daemon unchanged (PID 1567).
- In `~/Work/sagefs.nvim`, exactly one file is modified: `spec/e2e/e2e_eval_spec.lua`. Uncommitted, like the rest of the work in flight. Nothing was pushed or published for this task.

## Remaining evidence / next step

- VS Code and the Neovim hot-reload/live-values journeys were not part of this run; other spec files exist for those (`e2e_hotreload_spec.lua`, `e2e_live_values_spec.lua`) and can be run the same way. The eval journey on the talk is now rehearsed end to end on 0.6.1023.
