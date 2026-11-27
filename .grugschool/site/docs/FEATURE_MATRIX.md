# SageFs Feature Matrix

The product surfaces are the web dashboard, editor integrations (VS Code and Neovim), and MCP.

Raylib application and game projects are supported too. The demos in `samples/demos/` show SageFs
providing live development for Raylib projects.

> **Legend**: Supported = dedicated client experience | Shared = available through the daemon or MCP | Partial = client support is incomplete | N/A = not meaningful for that client

## Core Evaluation

| Feature | VS Code | Neovim | Web Dashboard | MCP |
|:--------|:-------:|:------:|:-------------:|:---:|
| Evaluate code, blocks, or files | Supported | Supported | Supported | Supported |
| Display evaluation results | Supported | Supported | Supported | Supported |
| Cancel a running evaluation | Supported | Supported | Supported | Supported |
| Evaluation history | Supported | Supported | Supported | Supported |
| Session-scoped diagnostics | Supported | Supported | Supported | Supported |

## Session Management

| Feature | VS Code | Neovim | Web Dashboard | MCP |
|:--------|:-------:|:------:|:-------------:|:---:|
| Create and switch sessions | Supported | Supported | Supported | Supported |
| Soft reset | Supported | Supported | Supported | Supported |
| Hard reset and rebuild | Supported | Supported | Supported | Supported |
| Multi-session selection | Supported | Supported | Supported | Supported |
| Per-client active session | Supported | Supported | Supported | Supported |

## Live Testing

Live testing is the capability I've put the most proof behind: a CI integration test boots a real daemon and a
real session, edits a source file on disk, and asserts the affected test flips to failing without anyone asking
for a rerun. That's not a claim in a README, it's a test that runs on every push. Rough edges remain around
session switching and test discovery timing. I'm not going to pretend those are solved yet. Expecto has the
best coverage and is the only framework driven end to end. xUnit (including v3), NUnit, MSTest, and TUnit share one
attribute path that is tested only with made-up attributes, so for those four discovery and runs are expected to work
and unproven.

Live testing is also a workflow, not only a toggle. See [Workflow Modes](workflow-modes.html).

| Feature | VS Code | Neovim | Web Dashboard | MCP |
|:--------|:-------:|:------:|:-------------:|:---:|
| Test discovery and execution | Supported | Supported | Supported | Supported |
| Run affected tests on save | Supported | Supported | Shared | Shared |
| Test result panel | Supported | Supported | Supported | N/A |
| Test marks (VS Code: end of line and overview ruler, Neovim: sign column) | Supported | Supported | N/A | N/A |
| Coverage marks (VS Code: text before the code, Neovim: sign column) | Supported | Supported | N/A | N/A |
| Failure narratives | Supported | Supported | Supported | Supported |
| Explain test failures and causal changes | Shared | Shared | Supported | Supported |

## Code Intelligence

| Feature | VS Code | Neovim | Web Dashboard | MCP |
|:--------|:-------:|:------:|:-------------:|:---:|
| Completions | Supported | Supported | N/A | N/A |
| CodeLens | Supported | Supported | N/A | N/A |
| Dependency and coverage queries | Shared | Shared | Supported | Supported |
| Domain model and pipeline analysis | Shared | Shared | Partial | Supported |

Completions and CodeLens are editor features backed by FSharp.Compiler.Service; they are not MCP tools. Neither
is the tests covering a symbol, the test-run policy control, or the test trace. Those are HTTP endpoints
the editors and the dashboard call (`GET /api/dependency-graph`, `POST /api/live-testing/policy`,
`GET /api/live-testing/test-trace`). Completions have a route (`POST /api/completions`) and no MCP tool; I deleted
the unregistered `get_completions` and `explore_type` members that used to suggest otherwise. The type explorer
is a tool now: `list_members` lists what a namespace, module or type holds, one level per call, and the editors
keep their own route (`POST /api/explore`). There is neither a tool nor an HTTP route for a domain-model diagram. In the
domain model and pipeline row, the MCP cell is `decompose_pipeline`. I checked, this table isn't guessing. [`LIVE_TESTING_GUIDE.html`](LIVE_TESTING_GUIDE.html) is the
authoritative list of what is and isn't an MCP tool.

## Hot Reload and Health

Hot reload watches `.fs` files, emits the functions that changed, and uses Harmony to re-point those methods in
the already-running process, including apps whose route table was built once at startup (the
`module App.Program` + `let routes = [...]` pattern). Browser auto-refresh works. An app you start with `run_app`
runs in the worker, out of the reload agent's reach. In v0.6.875 a save to one restarts it. From v0.6.882
(merged on 2026-10-01 after v0.6.875, tagged on 2026-10-02) the save is patched into the running process as a
metadata delta instead, and generic functions patch in every instantiation. [Hot Reload](hot-reload.html) says which is which.

Because it re-points **methods**, a handler that is *called* per request reloads, and a handler whose output
was *computed once* at startup cannot. Prefer `let getHome (ctx: HttpContext) = ...` over
`let getHome : HttpHandler = Response.ofHtml (pageLayout [])`. A `let mutable` you didn't touch keeps its live
value across a save, and a changed signature is patched too (callers saved in the same save move onto the new
method). What restarts the app is a type whose fields, cases or members changed, startup code, a value the running
app kept a copy of, and a `let mutable` whose type changed. SageFs says which one it was rather than silently
serving stale code. [Hot Reload](hot-reload.html) carries the full what-reloads / what-restarts table, each row
pinned by an executable test; this page deliberately doesn't duplicate it.

| Feature | VS Code | Neovim | Web Dashboard | MCP |
|:--------|:-------:|:------:|:-------------:|:---:|
| File watching and reload state | Supported | Supported | Supported | Supported |
| Browser refresh status | Supported | Supported | Supported | Supported |
| Health and connection state | Supported | Supported | Supported | Supported |
| Warmup progress | Supported | Supported | Supported | Supported |
| Typed errors and recovery guidance | Supported | Supported | Supported | Supported |

## Client Roles

| Client | Primary Role | Transport |
|:-------|:-------------|:----------|
| **VS Code** | Full editor workflow: inline results, testing, coverage, and navigation | HTTP commands + SSE |
| **Neovim** | Full editor workflow: inline results, testing, coverage, and navigation | HTTP commands + SSE |
| **Web Dashboard** | Browser-based session operations, output, test state, diagnostics, and observability | Falco.Datastar + SSE |
| **MCP** | Agent and programmatic access to FSI, sessions, tests, and diagnostics | Streamable HTTP at `/`; legacy SSE at `/sse` |

## Common Editor Commands

| Action | VS Code | Neovim |
|:-------|:--------|:-------|
| Evaluate selection/cell | `Alt+Enter` | `<Alt-Enter>` (or `<leader>re`) |
| Evaluate file | `Alt+Shift+Enter` | `<leader>rf` |
| Cancel evaluation | `Ctrl+Shift+C` | `<leader>rx` |
| Reset session | Command palette | `:SageFsReset` |
| Hard reset | Command palette | `:SageFsHardReset` |
| Switch project | Command palette | `:SageFsSwitchProject` |
| Enable / disable live testing | Command palette | `:SageFsEnableTesting` / `:SageFsDisableTesting` |
| Switch workflow | Command palette | `:SageFsWorkflow [name]` (`interactive`, `livetesting`, `hotreload`; no name opens a picker) |
| Open dashboard | Command palette | `:SageFsDashboard` |

> The Neovim column is a copy of the plugin's own keymaps, which live in the separate [`sagefs.nvim`](https://github.com/WillEhrendreich/sagefs.nvim#keymaps) repository. That README is authoritative, and nothing in this repo verifies it. This table used to list `<leader>se` / `<leader>sf` / `<leader>sc`, which the plugin doesn't bind: it puts everything under `<leader>r` precisely because LazyVim reserves `<leader>s` for Search. It also listed `:SageFsResetSession` and `:SageFsToggleLiveTesting`, neither of which exists. Both were my mistakes, now fixed.

## MCP

MCP gives programmatic access for session-aware F# evaluation, test discovery and execution, failure
explanation, targeted verification, and diagnostics. The daemon advertises every tool regardless of session
state (a member token is shown only what its role allows); calling one that doesn't apply yet is rejected with a structured error instead of the tool being hidden.
Call `get_session_status` to see which tools currently apply.
