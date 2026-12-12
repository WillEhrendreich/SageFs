# FSAdvent rehearsal, 2026-12-09

Rehearsal of the demo in [demo-checklist-2026-12-12.html](../demo-checklist-2026-12-12.html) against the
version an audience installs, **SageFs 0.6.1023** from nuget.org. This day's date is 2026-12-09; the
port numbers, pids and timings below are from that machine at that time.

## Setup, and what was left alone

The rehearsal ran in an isolated environment so nothing shared was under test:

- `HOME`, `DOTNET_CLI_HOME`, `NUGET_PACKAGES` and `SAGEFS_DATA_DIR` all under
  `/tmp/opencode/fsadvent-rehearsal-2026-12-09/`.
- Its own daemon on port pair **39560/39561** (`SAGEFS_MCP_PORT=39560`, `sagefs --mcp-port 39560 --ttl 30m`).
- The demo sample was copied to the temp dir (`samples/DemoEnv.fs` and `samples/SageFs.Samples.DemoEnv.Tests`),
  so the repo's sample was not built in place.
- The shared daemon on 37749 was only ever read: PID 1567, `0.6.1023+6e87b7c`, before and after. It was
  never stopped or restarted. Every process stopped in the rehearsal was started by it.

## Measured outcomes

| Step (checklist) | Command | Result | Measured |
|---|---|---|---|
| 1. Install as a user does | `dotnet tool install --global SageFs --version 0.6.1023` then `sagefs --version` | **PASS** | install 11.0 s; `SageFs version 0.6.1023.0 (net11.0, .NET 11.0.0)` |
| 2. Check the machine | `sagefs check` | **PASS** (no `✗`) | 1 warning: no `.fsproj` in the empty working dir; also notes no agent skill installed. Ports 39560/39561 free, no daemon running |
| 3. Start and read it | `sagefs --mcp-port 39560 --ttl 30m` then `sagefs status` | **PASS** | PID, MCP port 39560, dashboard on 39561, `Version: 0.6.1023+6e87b7c` |
| 4. Create a session | `sagefs call create_project_session --project <fsproj> --working_directory <dir>` | **FAIL, then PASS** | First try: `error NETSDK1241: The TargetFramework property is empty` because the copied sample lost the repo's `Directory.Build.props`. After a minimal `Directory.Build.props` (`net11.0`) and `Directory.Packages.props` (`Expecto 11.0.0-alpha8`): create call 3.9 s |
| 4b. Wait for Ready | `sagefs call get_session_status --session_id <id> --wait_seconds 90` | **PASS** | `"lifecycle":"Ready"`, `loadedProjects` named the sample, 7.9 s |
| 5. Evaluate | `sagefs call send_fsharp_code --agentName demo --session_id <id> --code '...\n...'` | **FAIL as written, PASS when fixed** | The checklist's command, exactly, fails: `[error] (1,49) Unexpected character '\' in binding` (in bash, `\n` inside single quotes is two characters, not a newline). With a real newline: `val it: int = 30`. As a one-liner: `val it: int = 30` |
| 6. Run the tests | `sagefs call run_tests --session_id <id>` | **PASS** | `15 passed, 0 failed, 0 skipped, 0 did not report (session ..., run 1)`, 273 ms |
| 7. Break the worker | verify `ps -o ppid=` of the worker = the isolated daemon, `kill -9 <workerPid>`, then `get_session_status --wait_seconds 90` | **PASS** | worker 1136500 → new worker 1137064, `Ready` again in 4.0 s |
| 8. Stop | `sagefs stop` | **PASS** | `Daemon stopped (PID 1136113)`, port 39560 free |

The step 7 kill was allowed only because the worker's parent was verified to be the rehearsal's own
isolated daemon; no pre-existing process was signalled.

## What the rehearsal found

1. **The step 5 command in the checklist does not work in bash as written.** `--code '...\n...'`
   passes a literal backslash-n, and F# rejects it. On the day, pass a real newline
   (`--code "$(printf 'line1\nline2')"`) or use a one-liner.
2. **The checklist's version line (0.6.1021) is superseded by 0.6.1023.** Everything else in its
   timed table still matched the shape: session Ready in seconds on the small sample, `run_tests` well
   under a second, worker recovery in single-digit seconds.
3. **A copied sample needs its build props.** `samples/SageFs.Samples.DemoEnv.Tests` relies on the
   repo root's `Directory.Build.props`/`Directory.Packages.props` for `TargetFramework` and the
   `Expecto` version. Outside the repo they must be supplied, or `create_project_session` fails with
   NETSDK1241 (the failure is clear about its cause).
4. **`sagefs stop` prints "It will come back" advice** listing `sagefs mcp` bridges even when the
   stopped daemon was an isolated one. Those bridges were on the shared daemon and did not start it
   again; the message is generic advice, not what happened.
5. Anonymous CLI connections: each `sagefs call` from a shell is a new anonymous connection, so a
   session made by one call belongs to that connection. Creating, waiting, evaluating and testing
   all worked anyway; only operations that check ownership (reset, workflow switch) would need a
   member token, as the checklist already says.

## Minimal fallback demo

If the live session or the editor's tools stall, this terminal sequence was verified end to end
against 0.6.1023 (on a warmed session) and needs no editor:

```bash
# one terminal: a daemon with a lifetime, on the demo port
sagefs --mcp-port 39560 --ttl 30m

# another: create and warm a session on the demo project
sagefs call create_project_session --project /tmp/opencode/fsadvent-rehearsal-2026-12-09/sample/SageFs.Samples.DemoEnv.Tests/SageFs.Samples.DemoEnv.Tests.fsproj --working_directory /tmp/opencode/fsadvent-rehearsal-2026-12-09/sample/SageFs.Samples.DemoEnv.Tests
sagefs call get_session_status --session_id <id> --wait_seconds 90      # until "Ready"

# the talk itself
sagefs call send_fsharp_code --agentName demo --session_id <id> --code '[1..5] |> List.map (fun x -> x * 2) |> List.sum'   # val it: int = 30
sagefs call run_tests --session_id <id>                                 # 15 passed, 0 failed
sagefs call get_recent_fsi_events --session_id <id> --limit 5
```

Every step above answered in under a second on the warmed sample, except session warmup (about 8 s).

## Missing prerequisites

None for steps 1 to 4, 6 to 8. For step 5, the command in the checklist must be corrected (a real
newline or a one-liner) before it is read aloud; that is a checklist fix, not a product blocker.

## Next step

Correct step 5 in `docs/demo-checklist-2026-12-12.md`, update its version line to 0.6.1023, and rehearse
once more from a fresh isolated home to confirm the corrected command reads well aloud.
