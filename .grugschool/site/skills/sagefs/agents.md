# Sub-agents and getting back on track

Read this when you are writing a brief for a sub-agent that will touch F#, or the user says you have drifted off the REPL.

## Getting back on track

If the user says "back to the REPL", "mandate 1", or invokes the SageFs
`back_to_the_repl` prompt, you've drifted. Stop what you're doing, name the
step where you left the loop, and pick the loop back up from the REPL. Don't
argue it, and don't finish the slow way first.

## Briefing another agent

Sub-agents don't inherit any of this. Every brief for F# work must include the
loop explicitly:

1. `get_daemon_status`, then `get_available_projects` and the matching
   `create_project_session` / `create_solution_session` /
   `create_bare_session` for the agent's own worktree
2. Wait for that session's `get_session_status` to say Ready
3. show the failure with `send_fsharp_code`
4. make it pass with `send_fsharp_code`
5. persist to the file
6. `hard_reset_fsi_session` with `rebuild=true`
7. re-verify, then commit
8. `dotnet` only as the final gate, run in the BACKGROUND, do not block on it
9. if the REPL will not load a session, say so in the report with the exact error. In
   the SageFs repo itself that is a bug in the thing being worked on: fix it or file
   it with the paths it names before going on, do not build around it. Anywhere else
   report it and use `dotnet` for that one step only. Never write "use the REPL where
   it works, otherwise fall back" into a brief: it is a permission slip and agents
   take it. Ask for the actual `send_fsharp_code` submissions in the report as the
   evidence the loop was used; "I used dotnet build" is not that evidence
10. edit with exact editor calls, never `sed`/python/bulk regex; prove the
    change in the REPL before persisting it
11. finish by removing nothing you do not own, and report your worktree path
    and branch so the orchestrator can reap them (`tidy_workspace`)
12. no worktree unless the work must not touch the trunk. An agent that reads or
    edits a file or two works in the shared checkout under a claim (`acquire_claim`).
    A worktree is the exception that gets a ledger entry: the daemon records who
    made it, saves its uncommitted files to `refs/sagefs/salvage/<name>`, and removes it only
    after its work has reached the base branch and it has been quiet for a day. Work
    that exists nowhere else is listed first by `sagefs hygiene`, and
    `sagefs hygiene --rescue <name>` puts it on a branch

The easiest way is to tell it to load this skill.

## Multi-agent work: SageFs cohorts are the coordination authority

When more than one agent touches a repository, **read `agents.md` and `docs/mcp-tools.md` ("Cohort and multi-agent coordination") before spawning workers**. Do not mistake multiple processes or Git worktrees for a working cohort.

1. Call `get_cohort_status` for the exact repository `working_directory`; join that repository with `join_cohort`. A vacant conductor seat is **not** permission to appoint yourself: follow the human-approved `seat_conductor` / `sagefs cohort seat` flow. Never replace a live conductor.
2. Give each real worker a distinct SageFs identity, preferably a least-privilege scoped `mint_member` token. Sub-agents sharing their parent's MCP connection are the **same member** unless separately tokenized. Never print member tokens in prompts, logs, shell arguments or reports.
3. Before edits, acquire nonoverlapping `file:` or `project:` claims with `acquire_claim`; preserve claim fences. A Git worktree alone is not a claim. Test/build leases are separate from ownership claims. Use a worktree when isolation is needed, not automatically for every tiny edit.
4. Each worker uses the SageFs live session RED/GREEN loop, freshness checks, `hard_reset_fsi_session(rebuild=true)`, affected tests and the final unfiltered gate. `Incomplete`, stale receipts, or a hung suite are **not** green.
5. Integrate through `request_landing` into the conductor-configured integration ref. SageFs serializes, rebases and verifies landings; a Verifier can `veto_landing`, and only the conductor can resolve a veto. Never bypass a failed/stale/vetoed landing with a manual merge. Check `get_cohort_status` for actual outcomes.
6. On completion release owned claims with the correct fence, preserve the ledger, and report actual member IDs (not credentials), claims, test receipts, landing outcomes and blockers. If your client cannot access cohort tools, repair its persistent MCP connection first. A properly scoped member token may support stateless CLI calls as that Implementer/Verifier/Observer member, but it cannot grant conductor authority. Report a blocked conductor operation instead of using repeated `sagefs call` invocations as one persistent conductor identity.

**Security limit:** cohort roles and claims govern SageFs operations, not arbitrary shell writes or all local daemon endpoints. Do not treat the cohort as an untrusted-code sandbox.

## Hermes clients: persistent SageFs MCP connection

Hermes must register `sagefs mcp` as a **persistent stdio MCP server** and invoke the cohort tools through that registered server. A `sagefs call` shell invocation creates a fresh connection identity on every invocation. A `join_cohort` followed by `set_integration_ref` through separate unauthenticated shell invocations will be different members, and the latter must be refused as non-conductor. Member tokens preserve an authorized member across shell calls, but cannot act as the conductor.

If Hermes reports `Connection closed` or has no SageFs tools, run `hermes mcp test sagefs`, inspect the MCP stderr log, and verify the runtime environment passed to the child. Hermes may filter environment variables inherited from the shell; for a .NET installation requiring `DOTNET_ROOT`, set `mcp_servers.sagefs.env.DOTNET_ROOT` in Hermes configuration to the machine's actual .NET root. Confirm `hermes tools list` exposes the SageFs tools before attempting a cohort operation. A `timeout: 300` setting is a per-tool-call timeout, not proof that the bridge is recycled after five minutes. Preserve the live MCP connection and follow the conductor seating/authorization flow below.

Hermes-specific operational diagnosis and machine-local paths belong in the Hermes runbook, not this cross-client skill. Never create a custom Python socket or JSON-RPC bridge to work around a missing tool connection.

## When the agent's client has no SageFs tools

A client configured with an HTTP URL loses its SageFs tools when the daemon restarts, because the restart ends the one
session id the client holds (`claude mcp add sagefs -- sagefs mcp` is the durable fix on the client's side). A
sub-agent in that state still has the loop: `sagefs call` reaches every tool from a shell.

- `sagefs call --list` shows the tools. `sagefs call <tool> --<parameter> <value>` calls one; `--json '{...}'` passes
  the arguments as an object. A name the tool does not have is refused with the names it does.
- Put `eval "$(sagefs member mint --role Implementer --dir "$PWD" --print-env SAGEFS_MEMBER_TOKEN)"` in the brief's
  setup, or pass `--token-file <path>`. Every call is a new connection, so with no token a session one call made cannot be
  stopped by the next, and `stop_session` is refused. With the token every call is the same member. Do not pass
  `--token <token>`: it prints a warning, because the token lands in the process list and the shell history.
- The answer is on stdout. A tool error is on stderr with exit code 1. Read the exit code.

## When the cohort's conductor seat is empty

`get_cohort_status` says `VACANT` when the conductor left, was revoked or went silent, and nobody holds the conductor's
tools until a person says who does. A seated member can ask: `seat_conductor` (it takes `toMember`, default yourself, and
`working_directory` of your repository) puts the question to the person at your client, naming the repository, who would
sit, who held the seat and why it is empty. Only their explicit yes seats anyone.

- A decline, a dismissal, no answer and a client that offers no elicitation all refuse, and nothing changes. Do not ask
  again unless the person tells you to. The refusal names the other routes: `sagefs cohort seat <member id>` from a shell on
  the machine that runs the daemon, and the Seat button on the dashboard's cohort panel.
- A seat that is held by a conductor whose connection is gone (`get_cohort_status` says the holder is silent and for how
  long) is replaced the same way: call `seat_conductor` with `replaces` set to that holder's member id. The person is
  asked, with the holder and its silence named, and only their explicit yes moves the seat. A holder that is not the
  holder any more is refused with the actual holder named, and the former holder stays a member with its claims.
- Under a member token the tool is not callable, and a member under a token is never the one seated. If you hold a token,
  the person seats a member that joined on its own connection.
- Meanwhile do what needs no conductor: `acquire_claim`, `release_claim`, `request_landing`, `withdraw_landing`, `veto_landing`.

## When a scope is shut by a member that went quiet

`acquire_claim` is refused while a member holds the scope, and a member that has gone silent keeps its claims until its lease
lapses (30 minutes). `get_cohort_status` marks such a claim `| clearable: ...` on its line: its holder has had no open stream
and no call for two minutes, or nobody holds it. If you are the conductor, call `release_claim` with that claim's id and the
fence on the same line. Naming a claim that is not yours is a clear. It is refused while the holder is here (the refusal says
how long it has been silent), and the old holder's late `release_claim` is refused as stale. If you are not the conductor, ask
the conductor; do not retry. A landing the holder had queued is blocked as stale when it reaches the front: withdraw it and
request it again. A call under a member token never clears.
