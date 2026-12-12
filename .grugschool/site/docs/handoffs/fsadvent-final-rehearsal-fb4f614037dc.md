# Final FSAdvent rehearsal, 2026-12-09 (task fb4f614037dc)

Rehearsal of the corrected [demo checklist](../demo-checklist-2026-12-12.html) against the installed
**SageFs 0.6.1023**, on a disposable copy of the demo sample. FSAdvent is 2026-12-12.

## Scope and isolation

- Tool: `sagefs --version` -> `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)`. Nothing was installed.
- Isolated environment: `HOME`, `DOTNET_CLI_HOME`, `NUGET_PACKAGES` and `SAGEFS_DATA_DIR` under
  `/tmp/opencode/fsadvent-final-1796864992/`; its own daemon on port pair **39570/39571**
  (`sagefs --mcp-port 39570 --ttl 30m`).
- Disposable sample: `samples/DemoEnv.fs` and `samples/SageFs.Samples.DemoEnv.Tests` copied out of the
  repo into the temp dir, with minimal `Directory.Build.props` (`net11.0`) and
  `Directory.Packages.props` (`Expecto 11.0.0-alpha8`), because the sample relies on the repo root's.
- Shared daemon (37749) was not addressed, stopped or restarted. No process was killed, no package
  installed, no production configuration changed, no worktree created, nothing pushed or published.
- The only process stopped was the isolated daemon this rehearsal started.

## Actual commands and outcomes

| # | Command (as run) | Outcome |
|---|---|---|
| 0 | `sagefs --version` | **PASS**: `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)` |
| 1 | `sagefs --mcp-port 39570 --ttl 30m` then `sagefs status` | **PASS**: isolated daemon PID 1213147, port 39570, dashboard 39571, `0.6.1023+6e87b7c` |
| 2 | `sagefs call create_project_session --project <tmp>/.../SageFs.Samples.DemoEnv.Tests.fsproj --working_directory <tmp>/...` | **PASS**: session `cb083f41`, call 4205 ms |
| 3 | `sagefs call get_session_status --session_id cb083f41 --wait_seconds 90` | **PASS**: `"lifecycle":"Ready"` in 8437 ms, `loadedProjects` named the temp sample |
| 4 | `sagefs call send_fsharp_code --agentName demo --session_id cb083f41 --code '[1..5] \|> List.map (fun x -> x * 2) \|> List.sum'` | **PASS**: `val it: int = 30`, 553 ms |
| 5 | `sagefs call run_tests --session_id cb083f41` | **PASS**: `15 passed, 0 failed, 0 skipped, 0 did not report (session cb083f41, run 1).`, 271 ms |
| 6 | the fallback block, below | **PASS** after one correction (see the documentation error) |
| 7 | `sagefs stop` (isolated daemon only) | **PASS**: `Daemon stopped (PID 1213147)`, port 39570 free |

The one-line expression in step 4 is the checklist's corrected step 5, and it returned exactly
`val it: int = 30`. The demo tests in step 5 are the checklist's step 6, and all fifteen pass.

## The exact fallback (as documented, verified)

```
sagefs call list_sessions
sagefs call send_fsharp_code --session_id <id> --agentName demo --code 'let doubled = [1..5] |> List.map (fun x -> x * 2)'
sagefs call run_tests --session_id <id>
sagefs call get_recent_fsi_events --count 5 --working_directory <demo dir>
```

Measured against the warmed session above:

- `list_sessions` -> `1 active session(s):` and the line `cb083f41  SageFs.Samples.DemoEnv.Tests … Ready (PID 1213455)`.
- `send_fsharp_code …` -> `val doubled: int list = [2; 4; 6; 8; 10]`.
- `run_tests` -> `15 passed, 0 failed, 0 skipped, 0 did not report (session cb083f41, run 2).`
- `get_recent_fsi_events --count 5 --working_directory <dir>` -> `Recent events (1, oldest first):` with the eval line. `--count 5` alone also works.

## Documentation error found and corrected

The checklist's fallback said `get_recent_fsi_events --session_id <id> --limit 5`. That tool takes
`count` and `working_directory`, not `session_id` or `limit`; the call answers
`'--session_id' is not a parameter of get_recent_fsi_events`. The line was corrected to
`--count 5 --working_directory <demo dir>` after verifying both forms against 0.6.1023. This was the
only checklist line changed by this rehearsal; the rest of the file, including another worker's
uncommitted edits, was left as it was. `--count 5` alone was also verified and works (it uses the
default session).

## What remains unproven

- The editor journeys (VS Code and Neovim panels) were not rehearsed; the checklist says the release gate covers them.
- The hot-reload save step and the worker-recovery drill were not re-run: this task forbids process-kill drills, and the 2026-12-09 rehearsal report recorded recovery at 4.0 s.
- The install step (checklist step 1) was not repeated, because this task forbids installing packages; it was verified on 2026-12-09 from nuget.org (see [the rehearsal report](fsadvent-rehearsal-2026-12-09.html)).
- macOS and Windows are untested here; this is Linux only.

## Next step

Rehearse the editor journeys once on the talk machine (open the project, list the MCP tools, press the keybinding), then the checklist is fully covered on the installed 0.6.1023.
