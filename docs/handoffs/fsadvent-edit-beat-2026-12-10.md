# FSAdvent edit-to-reload-applied beat rehearsal, 2026-12-10

The one beat the earlier checklists left unproven: edit a file on disk, watch the session report
the reload applied, then evaluate code that uses the new definition. Rehearsed on the **installed
SageFs 0.6.1023** (`sagefs --version` → `0.6.1023.0 (net11.0, .NET 11.0.0)`), each attempt on its
own isolated daemon (temp `SAGEFS_DATA_DIR`, own port pair 39620/39630/39640/39660, disposable
sample copies under `/tmp/opencode/fsadvent-editbeat*/`). The shared daemon (PID 1567) was only
read; the repo sample was never edited (verified: `Hello.fs` line 49 still `let add a b = a + b`).
Logs: `/tmp/opencode/edit-beat.log`, `edit-beat2.log`, `edit-beat3.log`, `edit-beat-bridge2.log`;
scripts in `/tmp/opencode/rehearse-edit-beat*.sh`, `edit-beat-bridge.fsx`.

## What happened, attempt by attempt

1. **CLI, linked parent-dir file (DemoEnv sample).** Session in `hotreload` workflow;
   `parseSeed (Some "21")` → `Some 21`. Edited the temp `DemoEnv.fs` to double the value.
   Status: `Stale` immediately, one `Restarting`/`Starting` cycle at ~20 s, then `Ready` but
   `sourceState` stayed `Stale`, `lastReload` stayed null for 90 s. Eval after: still `Some 21`.
2. **CLI, in-project file (FromCSharp `Hello.fs`).** `Hello.add 2 3` → `5`. Edited temp `Hello.fs`
   to `a + b + 1`. Status: `Stale` at once (`EditedAfterBuild`, file and times named), never
   returned to `InSync` in 90 s; a `reloaded Hello.fs` event appeared, but eval still returned `5`.
   Full status reason: `STALE SOURCE: 1 file(s) changed on disk after the build ...`.
   `hard_reset_fsi_session --rebuild true` via `sagefs call` was **refused**: the session was made
   by another member (each `sagefs call` is a new anonymous connection; the error names the maker
   and the token route).
3. **One bridge connection (the editor shape), in-project file.** Same edit sequence over a single
   `sagefs mcp` connection that created the session:
   eval `5` → disk edit → `Stale`, one `Starting` cycle, never `InSync` in 90 s, eval still `5` →
   **maker `hard_reset_fsi_session` with `rebuild: true` on that same connection: accepted**
   ("Hard reset initiated — building first; the current worker keeps serving until the new build
   is ready"), wait Ready → eval `add 2 3` → **`val it: int = 6`**.

## Conclusion for the demo

- The watcher detects the edit instantly and says so (`sourceState: Stale`, `EditedAfterBuild`,
  file + edit time vs build time). That part is presentable as-is.
- On installed 0.6.1023 the watcher reload did **not** apply the new code in either sample shape:
  the session went through a restart, `lastReload` stayed null, `sourceState` stayed `Stale`, and
  evaluation kept returning the old result. Do not demo "edit and it just reloads" expecting the
  new value to appear by itself.
- The **fallback beat works and is now proven end to end**: from the same connection that owns the
  session (editor or bridge), `hard_reset_fsi_session` with `rebuild: true`, wait for Ready, then
  evaluate — the new code answers (`5 → 6` above). Via anonymous `sagefs call` shells this reset
  is refused by design; use the editor's own connection, which is the connection that made the session.

## Fallback demo sequence (for the talk)

1. Warm a session before the room fills; eval the unedited code once (e.g. `add 2 3` → `5`).
2. Edit the file on disk in the editor. Point at the status: it says `Stale` and names the file
   and both times — that detection beat works live.
3. If the eval still shows the old value, hard-reset with rebuild **from the editor's connection**
   (`:SageFsHardReset` / the MCP `hard_reset_fsi_session` tool with `rebuild: true`), wait for
   Ready, eval again → new value. Narrate this as "rebuild the worker onto the new text".
4. If even that stalls, drop to the terminal fallback in
   `docs/handoffs/fsadvent-final-checklist-2026-12-10.md` (warmed-session `list_sessions` /
   `send_fsharp_code` / `run_tests` / `get_recent_fsi_events --count 5`).

## Remaining limitation

Why the watcher reload does not apply (restart without `lastReload`, source stays `Stale`) is
*unknown* from these receipts — the daemon logs from the isolated runs contain no reload error
line. That is a product question for after FSAdvent, not a demo blocker as long as step 3 above
is rehearsed. VS Code's interactive journey remains unrehearsed here; Neovim was exercised
headless by the e2e specs, and this beat was exercised over a bridge connection.
