# Final FSAdvent rehearsal, 2026-12-09 (task c361aba290dc)

Rehearsal of the corrected [demo checklist](../demo-checklist-2026-12-12.html) against the installed
**SageFs 0.6.1023**, on a disposable copy of the demo sample. FSAdvent is 2026-12-12.

## Exact scope and isolation

- Tool: `sagefs --version` -> `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)`. Nothing was installed.
- Isolated environment: `HOME`, `DOTNET_CLI_HOME`, `NUGET_PACKAGES` and `SAGEFS_DATA_DIR` under
  `/tmp/opencode/fsadvent-final-1796865270/`; its own daemon on port pair **39570/39571**
  (`sagefs --mcp-port 39570 --ttl 30m`), plus a second isolated run on **39590/39591** for the
  corrected `get_recent_fsi_events` line.
- Disposable sample: `samples/DemoEnv.fs` and `samples/SageFs.Samples.DemoEnv.Tests` copied into the
  temp dir, with minimal `Directory.Build.props` (`net11.0`) and `Directory.Packages.props`
  (`Expecto 11.0.0-alpha8`), because the sample relies on the repo root's.
- The shared daemon (37749, PID 1567, `0.6.1023+6e87b7c`, 1 active session) was only read before and
  after; it was not addressed, stopped or restarted. No process was killed, no package installed, no
  production configuration changed, no worktree created, nothing pushed or published, no credentials
  or permissions touched. The only processes stopped were the isolated daemons this rehearsal started.

## Actual commands and outcomes

| # | Command (as run) | Outcome |
|---|---|---|
| 0 | `sagefs --version` | **PASS**: `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)` |
| 1 | `sagefs --mcp-port 39570 --ttl 30m` then `sagefs status` | **PASS**: isolated daemon listening on 39570 |
| 2 | `sagefs call create_project_session --project <tmp>/.../SageFs.Samples.DemoEnv.Tests.fsproj --working_directory <tmp>/...` | **PASS**: session `5124f886` |
| 3 | `sagefs call get_session_status --session_id 5124f886 --wait_seconds 90` | **PASS**: `"lifecycle":"Ready"` in 8294 ms, `loadedProjects` named the temp sample |
| 4 | `sagefs call send_fsharp_code --agentName demo --session_id 5124f886 --code '[1..5] \|> List.map (fun x -> x * 2) \|> List.sum'` | **PASS**: `val it: int = 30`, 549 ms |
| 5 | `sagefs call run_tests --session_id 5124f886` | **PASS**: `15 passed, 0 failed, 0 skipped, 0 did not report (session 5124f886, run 1).`, 267 ms |
| 6 | the fallback block (below) | **PASS**: all four commands answer |
| 7 | `sagefs stop` (isolated daemon only) | **PASS**: port 39570 free |

Step 4 is the checklist's step 5 (the one-line expression) and returned exactly
`val it: int = 30`. Step 5 is the checklist's step 6 and all fifteen demo tests passed.

## The exact fallback, and its measured answers

```
sagefs call list_sessions
sagefs call send_fsharp_code --session_id <id> --agentName demo --code 'let doubled = [1..5] |> List.map (fun x -> x * 2)'
sagefs call run_tests --session_id <id>
sagefs call get_recent_fsi_events --count 5 --working_directory <demo dir>
```

- `list_sessions` -> `1 active session(s):` / `5124f886  SageFs.Samples.DemoEnv.Tests  <tmp dir>  Ready  (PID 1222213)`.
- `send_fsharp_code …` -> `Result: val doubled: int list = [2; 4; 6; 8; 10]`.
- `run_tests` -> `15 passed, 0 failed, 0 skipped, 0 did not report (session 5124f886, run 2).`
- `get_recent_fsi_events --count 5 --working_directory <demo dir>` (second isolated daemon) ->
  `Recent events (1, oldest first):` / `[01:15:57.243] #0 (363ms) Eval: [1..3] |> List.sum -> Result: val it: int = 6`.

The workshop script this task ran still carried the OLD `get_recent_fsi_events --session_id <id> --limit 5`,
which errors (`'--session_id' is not a parameter of get_recent_fsi_events. … takes: count (integer), working_directory (string)`).
That error came from the script's stale copy, not from the checklist: the checklist was already corrected
on disk, and no checklist line was altered in this run.

## Documentation errors found this run

None. The checklist on disk already carries the corrected one-line step 5, the 0.6.1023 version line and
the corrected `get_recent_fsi_events` line; nothing was altered by this task.

## Remaining evidence (unproven here)

- The editor journeys (VS Code and Neovim panels) were not rehearsed; the checklist says the release gate covers them.
- The hot-reload save step and the worker-recovery drill were not run: process-kill drills are out of scope for this task (the 2026-12-09 rehearsal recorded recovery at 4.0 s).
- The install step was not repeated (installing packages is out of scope for this task); it was verified on 2026-12-09 from nuget.org.
- macOS and Windows are untested; this is Linux only.

## Next step

Rehearse the editor journeys once on the talk machine (open the project, list the MCP tools, press the keybinding). With that, every checklist step is covered on 0.6.1023.
