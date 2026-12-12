# FSAdvent remaining editor journeys: hot reload and live values, 2026-12-10

Rehearsal of the two remaining Neovim journeys against the installed SageFs, with the existing
disposable `sagefs.nvim` e2e fixtures. One bounded run per spec (plus one rerun after the fixture
correction below). No downloads, no process-kill drills, no shared-daemon contact beyond reading
its status.

## Versions

- SageFs (installed tool): `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)`; core `0.6.1023+6e87b7c`, apiVersion 5.
- Plugin: `sagefs.nvim v0.5.249-474-gfe2e182`, `lua/sagefs/version.lua` = `"0.6.1023"`, api range 3..5.
- Neovim: `NVIM v0.12.6`.

## Isolation (verified before each run)

- Hot reload: ports 47753/47754. Live values: ports 47811/47812. Both pairs free before and after.
- Each run's daemon is the harness's own: temp `SAGEFS_DATA_DIR`, `--mcp-port <n> --no-resume
  --owner-pid <nvim pid> --ttl 4h` (`spec/e2e/daemon_launch.lua`); stopped by the harness, temp
  project and data dirs removed.
- Samples are harness copies in temp dirs (`MultiFile` for hot reload, `Minimal` for live values);
  the hot-reload spec edits only its temp copy and restores it.
- Shared daemon untouched: PID 1567, port 37749, `0.6.1023+6e87b7c`, 1 active session, before and after.

## Hot reload (`spec/e2e/e2e_hotreload_spec.lua`)

Unmodified first run (`nvim --headless --clean -u NONE -l spec/e2e/e2e_hotreload_spec.lua`, exit 1,
raw output `/tmp/opencode/sagefs-nvim-e2e-hotreload-raw-20261210-080858.log`): **0 passed, 5 failed.**
Exact first failure: `initial eval with project modules > can use Domain types` at
`e2e_hotreload_spec.lua:21`: `exec status: expected 200, got 404`, after
`FSI warmup did not succeed within 30s`. Same cause as the eval spec: the bare `--no-resume` daemon
has no session for `/exec` to resolve.

Smallest fixture-only correction (one file, `spec/e2e/e2e_hotreload_spec.lua`, +23 lines): create
the fixture's project session (`POST /api/sessions/create`, `projectSelection = "these"`,
`projects = { <MultiFile.fsproj> }`, `workingDirectory = <temp project>`) and wait for `Ready`,
before the original cases. No daemon code, no plugin source changed.

Rerun (exit 0, raw output `/tmp/opencode/sagefs-nvim-e2e-hotreload-fixed-20261210-080940.log`):
**6 passed, 0 failed** — session Ready; `Domain` types, `Logic.toFahrenheit` and `Api.formatTemperature`
evaluate from the project; a file modification is written and the daemon stays responsive;
evaluation still works after the change (`1 + 1`).

**Limitation, recorded in the spec itself:** the file-modification case asserts only that the daemon
still answers 200 after the edit (its comment says whether the new type binds depends on hot-reload
timing). So this journey proves the daemon survives an edit cycle and keeps evaluating; it does not
prove the reload had been applied when the eval ran. On stage, after editing, wait for the session
status to report the reload before evaluating something that depends on the new code.

The `FSI warmup did not succeed` warning still appears on the hot-reload run: the harness warmup
probes `/exec` before any session exists. It is expected and harmless here; the spec's own session
creation follows it.

## Live values (`spec/e2e/e2e_live_values_spec.lua`)

Run as-is (exit 0, raw output `/tmp/opencode/sagefs-nvim-e2e-livevalues-20261210-081037.log`):
**11 passed, 0 failed.** No fixture change was needed: this suite already creates its own bare
session (`warmup = false`). Covered: session Ready; plugin follows the session and an eval binds a
class with getters; `:SageFsBindings` in Safe mode lists held getters and says they run only on a
click; `<CR>` on a `RunsCode` getter runs that one getter and shows its value; a throwing getter
shows unknown with the reason; cursor position survives; `m` toggles Off/Safe; `:SageFsWorkflow`
rejects an unknown name in the daemon's words; switching to Hot Reload restarts the session in
place (`[SageFs] Session a06b75bb is now Hot Reload … Hard reset accepted — replacement worker spawning … Warmup complete!`);
the plugin's held session id is still the same session afterwards.

## State after

- Both isolated daemons stopped by the harness; all 477xx/478xx ports free.
- Shared daemon unchanged (PID 1567).
- In `~/Work/sagefs.nvim`: two modified fixture files, both uncommitted —
  `spec/e2e/e2e_eval_spec.lua` (2026-12-10 eval correction) and `spec/e2e/e2e_hotreload_spec.lua`
  (+23 lines, this task). No plugin source (`lua/`) modified.
- In this repo: nothing modified for this task except this handoff.

## Remaining demo limitation / next step

The hot-reload spec is a responsiveness check, not a reload-applied check. For the talk, rehearse the
edit step by hand once (edit, watch the session status report the reload, then eval the new thing),
because that is the beat the audience will notice. Everything else in the two journeys is green on
0.6.1023.
