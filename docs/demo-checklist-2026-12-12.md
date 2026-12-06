# FS Advent demo: the rehearsal and the recovery

FS Advent is 2026-12-12. This is the checklist I run against the version the audience
can install (`dotnet tool install --global SageFs`), not against this tree, and it names
the command that gets me back on stage when a step fails. Everything here was run on
2026-12-06 against 0.6.1021 from nuget.org.

## The rehearsal, from cold

Each step has the answer that means it worked. If an answer differs, stop and use the
recovery table below rather than carrying on.

1. **Install as a user does.**

   ```
   dotnet tool install --global SageFs
   sagefs --version
   ```

   A good answer is one line: `SageFs version 0.6.1021.0 (net11.0, .NET 11.0.0)`. The
   version matters on the day: the demo must be the published one, so a `-preview` or a
   local build is the wrong tool.

2. **Check the machine before the room is full.**

   ```
   sagefs check
   ```

   Read every line. `Client path` (added 2026-12-06) says whether a client launched from a
   desktop icon can find `sagefs`: if it warns, the editor's config needs the absolute path
   (`/home/will/.dotnet/tools/sagefs mcp`) instead of the bare command.

3. **Start the daemon and read where it is.**

   ```
   sagefs
   sagefs status
   ```

   A good answer names a PID, the MCP port (37749), the dashboard URL on 37750 and the
   version it runs.

4. **Create a session for the demo project.**

   ```
   sagefs call create_project_session --project <demo>.fsproj --working_directory <dir>
   sagefs call get_session_status --session_id <id> --wait_seconds 90
   ```

   A good answer reaches `"state":"Ready"` with `loadedProjects` naming the project. On a
   three-file sample that took 6.7 s; the warmup message already says minutes on a large
   repo, which is why the demo project is small.

5. **Evaluate something and see the value come back.**

   ```
   sagefs call send_fsharp_code --agentName demo --session_id <id> --code 'let doubled = [1..5] |> List.map (fun x -> x * 2)\ndoubled |> List.sum'
   ```

   A good answer is `val it: int = 30`.

6. **Run the tests.**

   ```
   sagefs call run_tests --session_id <id>
   ```

   A good answer is one line: `15 passed, 0 failed, 0 skipped, 0 did not report (session …,
   run 1).`

7. **Break the worker on purpose and watch it come back.**

   ```
   kill -9 <workerPid from get_session_status>
   sagefs call get_session_status --session_id <id> --wait_seconds 90
   ```

   A good answer is `Ready` again with a new `workerPid`; on 2026-12-06 that took under ten
   seconds. If this is slow on the day, the machine is busy and the demo will stall.

8. **Stop and leave nothing behind.**

   ```
   sagefs stop
   ```

## The ten minutes before the talk

- `sagefs --version` is the published version.
- `sagefs check` has no `✗` line, and I have read the `⚠` lines out loud so they cannot
  surprise me.
- The demo project builds from cold once (`dotnet build`), so the first session is warm.
- The editor is already open on the project, with the MCP server registered by absolute
  path, and it has listed the tools once.
- Nothing of the release machinery is running: no gate, no `ship`, no poller.

## What has failed before, and the command that recovers it

| What I see | What it is | What to run |
|---|---|---|
| `sagefs: command not found` in an editor's log | the editor was launched from a desktop icon, whose PATH never read a shell rc file | register `/home/will/.dotnet/tools/sagefs mcp` in that client, then `sagefs check` |
| `sagefs status` says no daemon, but `sagefs` was started | two different data directories or ports | `sagefs check` names the port it probed; kill strays with `sagefs stop` and start once |
| a session stuck in `Starting` past a minute | a worker that never attached, or a stale `bin` copy of the core | `sagefs call list_sessions`, then `sagefs stop` and start again; the session is not the demo |
| a tool answers `404 Session not found` | the session died with a daemon restart | create a session again; the bridge keeps working |
| `sagefs call <tool> ` says `No active session` | the call carried no token, so the daemon saw a new anonymous connection | pass `--session_id`, or mint a token and pass `--token` |
| the dashboard is blank | the page loaded before the daemon settled | reload; the page is server-rendered and needs no session to show its shell |
| an edit does not reload | the session is in REPL workflow (`lastReload` null is normal there) | switch the session's workflow to `hotreload`/`live` before the demo |
| tests run green but nothing changed on screen | live testing is off for the session | `switch_workflow --target live` as the session's maker |

## What is not covered here

- VS Code and Neovim journeys are exercised by the release gate's own stages, not by this
  checklist; on the day I open both once and read their panels.
- The MCP-from-a-fresh-process case is covered by `sagefs check`'s `Client path` row, which
  checks PATH membership, not a real client's spawn.
- Hot reload was observed as `sourceState: Stale` with `changedFiles: EditedAfterBuild` after
  a shell edit; the workflow switch that applies it needs a member token, which the CLI
  could not mint against a non-default port on 2026-12-06. Rehearse that step in the editor,
  which holds its own connection.
