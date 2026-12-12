# FSAdvent final rehearsal checklist and fallback, assembled 2026-12-10

Final practical checklist for the Dec 12 FSAdvent demo, assembled by inspecting the actual
receipts (handoffs, raw logs, diffs) rather than re-running anything. The talk script remains
`docs/demo-checklist-2026-12-12.md`; this file adds only what the evidence now proves and what it
does not. Installed version throughout: **SageFs 0.6.1023** (`0.6.1023+6e87b7c`, apiVersion 5).

## Evidence index (inspected for this assembly)

| Receipt | Path | What it shows |
|---|---|---|
| Terminal rehearsal, Dec 9 | `docs/handoffs/fsadvent-rehearsal-2026-12-09.md`; `/tmp/opencode/rehearsal2.log` | Cold isolated run: session Ready 7.9 s, tests 15 passed, worker kill → Ready 4.0 s |
| Final terminal rehearsals, Dec 9 | `docs/handoffs/fsadvent-final-rehearsal-fb4f614037dc.md`, `...-c361aba290dc.md`; `/tmp/opencode/final-rehearsal-2.log` | One-line eval `val it: int = 30` (549 ms), tests 15 passed (267 ms), fallback sequence answers |
| Clean-environment checks, Dec 9 | session record (no single file) | `dotnet tool install sagefs --version 0.6.1023` from nuget.org in fresh HOME/NuGet/tool dirs; `sagefs check` clean in isolated env; `scripts/smoke-test.fsx` **PASS** (all 8 steps) with the published tool |
| MCP restart recovery, Dec 8–9 | `scripts/prove-mcp-self-heal.fsx`; session timing probe `/tmp/opencode/restart-timing-check.fsx` | One bridge healed across 3 daemon restarts, no session-id errors. Timing: in-flight call failed fast (8 ms), next call ok after ~60 s |
| Neovim eval journey | `docs/handoffs/fsadvent-editor-muse-2026-12-10.md`; `/tmp/opencode/sagefs-nvim-e2e-eval-fixed2-20261210-005014.log` | **9 passed, 0 failed** (headless) after the fixture session-creation correction |
| Neovim hot reload | `docs/handoffs/fsadvent-hotreload-livevalues-2026-12-10.md`, `fsadvent-hot-reload-muse-2026-12-10.md`; `/tmp/opencode/sagefs-nvim-e2e-hotreload-fixed-20261210-080940.log` | **6 passed, 0 failed** (headless) after the same fixture correction; unmodified run was 0/5 |
| Neovim live values | same handoffs; `/tmp/opencode/sagefs-nvim-e2e-livevalues-20261210-081037.log` | **11 passed, 0 failed** as-is, incl. `:SageFsWorkflow` → Hot Reload in place |
| Live OpenCode MCP | read-only `get_daemon_status` calls on Dec 9 and again at this assembly | Succeeds on core `0.6.1023+6e87b7c` |

## Proved paths (do not re-prove on the day)

1. **Install and first run:** `dotnet tool install --global SageFs --version 0.6.1023` from nuget.org in a clean environment; `sagefs --version` → `0.6.1023.0 (net11.0, .NET 11.0.0)`; `sagefs check` has no `✗` and names any missing skill/PATH problem.
2. **Terminal demo, cold:** isolated daemon → `create_project_session` → `get_session_status --wait_seconds 90` → `"lifecycle":"Ready"` with `loadedProjects` correct (~8 s on the sample).
3. **Evaluate:** the one-line `'[1..5] |> List.map (fun x -> x * 2) |> List.sum'` → `val it: int = 30`.
4. **Tests:** `run_tests` → `15 passed, 0 failed`.
5. **Worker recovery:** killing the session worker returned to Ready with a new worker pid in ~4 s (terminal rehearsal, Dec 9).
6. **Packed-tool smoke:** `scripts/smoke-test.fsx` PASS (daemon start, api version, session warmup, 50 completions, discovery, run accepted, mark-all-stale, clean stop) against the published tool.
7. **Neovim headless eval journey:** session creation, health/version, four `/exec` cases (incl. project modules), status, reset — 9/9, once the fixture creates its session.
8. **Neovim headless live-values journey:** 11/11 as-is, including Safe-mode bindings (run-on-click, error shown with reason) and workflow switch to Hot Reload keeping the session id.
9. **Neovim headless hot-reload journey:** 6/6 after the fixture correction — project evals before and after a temp-file edit.
10. **MCP across daemon restarts:** bridge heals with no session-id errors; expect one fast failure, then a retry that can take ~60 s on this machine.

## Untested / not proved (say so on stage rather than discovering it)

- **The interactive edit beat:** edit a file in a live editor → reload applied → evaluate the *new* code. The watcher-applied path is now proved only with the file watched (`:SageFsWatchAll` before editing, verified 2026-12-10 in headless Neovim through the plugin; unwatched, the watcher detects `Stale` but never applies). The human-keyboard loop at a real terminal remains unrehearsed — do that once on the talk machine.
- **VS Code journey:** covered by the release gate's stages, not rehearsed here. Open it once on the day and read its panels (per the checklist).
- **Interactive (non-headless) Neovim:** all Neovim receipts are `--headless` spec runs.
- **Fresh OpenCode registration on a clean machine:** docs snippet exists (`docs/mcp-tools.md`, OpenCode section) but names `~/.opencode.json`; current global config is `~/.config/opencode/opencode.json`, and `sagefs setup` does not print an OpenCode entry. Preconfigure the talk machine.
- **macOS / Windows:** untested (README says so). Demo on Linux.
- **Fixture corrections are uncommitted** in `~/Work/sagefs.nvim` (`spec/e2e/e2e_eval_spec.lua`, `spec/e2e/e2e_hotreload_spec.lua`). They affect only the test harness, not the demo, but commit them before relying on the specs elsewhere.

## Final checklist

### Before the room fills (about 10 minutes)

```bash
sagefs --version                                        # 0.6.1023.0 (net11.0, ...)
sagefs check                                            # no ✗; read every ⚠ aloud
dotnet build <demo>.fsproj                              # cold build once, so the first session is warm
sagefs status                                           # daemon up, version 0.6.1023+6e87b7c
sagefs call list_sessions                               # then warm the demo session:
sagefs call create_project_session --project <demo>.fsproj --working_directory <dir>
sagefs call get_session_status --session_id <id> --wait_seconds 90   # "lifecycle":"Ready"
```

- Editor already open on the demo project, MCP registered by absolute path
  (`/home/will/.dotnet/tools/sagefs mcp`), tools listed once. Skill installed
  (`sagefs install-skill`) if an agent will drive.
- Nothing heavy running: no gate, no `ship`, no other build/test jobs (memory pressure has
  flaked suites before; the machine is the demo).

### On stage, in order

1. Evaluate the one-liner → `val it: int = 30`.
2. `run_tests` → `15 passed, 0 failed`.
3. Switch the session to Hot Reload (`:SageFsWorkflow hotreload`), then **watch the demo files**
   (`:SageFsWatchAll` — without this the watcher detects the edit as `Stale` but never applies it;
   verified 2026-12-10 on installed 0.6.1023, `docs/handoffs/delivery-sagefs-1210-correct.md`).
   Edit a demo file in the editor and evaluate something that uses the new code; with the file
   watched, the new value answers within seconds. If the eval still shows the old value, hard-reset
   with rebuild from the editor's own connection (`:SageFsHardReset`) and poll the eval until the
   new value answers — that fallback is proven, the unwatched watcher path is not.
4. Optional, only if rehearsed that morning: live values pane (`:SageFsBindings`).

### Fallback ladder (each rung was exercised in the receipts)

**Rung 1 — editor tools stall; stay on the terminal against the warmed session:**

```bash
sagefs call list_sessions
sagefs call send_fsharp_code --session_id <id> --agentName demo --code 'let doubled = [1..5] |> List.map (fun x -> x * 2)'
sagefs call run_tests --session_id <id>
sagefs call get_recent_fsi_events --count 5 --working_directory <demo dir>
```

**Rung 2 — no session at all:** `sagefs --ttl 30m` in one terminal,
`sagefs call create_project_session --project <demo>.fsproj --working_directory <dir>` in another,
wait with `get_session_status --wait_seconds 90`. About a minute; read the checklist aloud meanwhile.

**Rung 3 — daemon restarted under you (e.g. an upgrade):** expect the in-flight call to fail fast and
the *next* call to take up to ~60 s; then it recovers with no session-id errors. Do not restart-loop:
one retry, then rung 2.

**Rung 4 — session stuck in Starting / stale answers:** follow the recovery table in
`docs/demo-checklist-2026-12-12.md` (`sagefs check` names the probed port; pass `--session_id` or a
token; switch workflow as the session's maker). If the editor's `sagefs` is not found, register the
absolute path above and re-run `sagefs check`.

## Next bounded action

Rehearse the single unproven beat — interactive edit → reload applied → eval new code — once on the
talk machine, and commit the two fixture specs in `sagefs.nvim`. Everything else on this list has a
receipt.
