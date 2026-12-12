# Delivery advance, 2026-12-10: installed-release verification and the plugin edit beat

Advances the FSAdvent readiness work without repeating any completed manual turn.
Everything below was run this turn against the **installed SageFs 0.6.1023** on isolated
daemons (own temp data dirs and port pairs 39620-39670). The shared daemon
(PID 1567, `0.6.1023+6e87b7c`, 1 active session) was only read; no package was installed,
nothing published, no process killed except isolated daemons this work started.

## Inspected first (no duplicated turns)

- `sagefs --version` → `0.6.1023.0 (net11.0, .NET 11.0.0)`; `sagefs status` → PID 1567 on 37749.
- `sagefs check` → no failures; skill installed and matching; 2 expected warnings
  (no `.fsproj` directly in this checkout; no session for this checkout on the daemon).
- Live MCP read-only `get_daemon_status` → core `0.6.1023+6e87b7c…`, `componentFailures: []`.
- Latest receipts re-read: `fsadvent-final-checklist-2026-12-10.md` (proved paths),
  `fsadvent-edit-beat-2026-12-10.md` (CLI/bridge edit attempts), raw logs under `/tmp/opencode/`.
  Tree state: S-99 r2/step-5/step-6 changes and other workers' edits all still uncommitted and
  preserved; this turn changed no repo source (only this handoff).

## The one unproved beat, now rehearsed through the plugin

Beat: in an editor, edit a file, have the reload apply, evaluate the new code.
Three attempts this turn, in order (logs `/tmp/opencode/edit-beat.log`, `edit-beat2.log`,
`edit-beat3.log`, `plugin-edit-beat3.log`; scripts `/tmp/opencode/rehearse-edit-beat*.sh`,
`edit-beat-bridge.fsx`, `plugin-edit-beat.lua` in `/tmp/opencode/`):

1. **CLI calls, linked-file sample (DemoEnv).** Hot-reload session, eval `parseSeed (Some "21")`
   → `Some 21`; disk edit doubling the value; status went `Stale` → one `Restarting`/`Starting`
   cycle → `Ready` but `sourceState` stayed `Stale`, `lastReload` null for 90 s; eval still `Some 21`.
2. **CLI calls, in-project file (FromCSharp `Hello.fs`).** `add 2 3` → `5`; disk edit to `a + b + 1`;
   status `Stale` (`EditedAfterBuild`, file and both timestamps named), never `InSync` in 90 s,
   eval still `5` despite a `reloaded Hello.fs` event. `hard_reset_fsi_session --rebuild true` via
   `sagefs call` **refused**: session made by another member (each CLI call is a new anonymous
   connection; the error names the maker and the token route).
3. **Bridge connection (previous turn) and plugin buffer (this turn).** Same edit sequence over
   one persistent connection that made the session: watcher reload still did not apply
   (eval stayed old), then maker hard-reset with rebuild applied it.

This turn's plugin run (`nvim --headless` driving the real plugin: `create_session`, buffer edit
+ `:write`, `:SageFsWorkflow hotreload`, `:SageFsHardReset`) — verbatim sequence:

- `active_session: 5033bea1`, wait Ready true, eval-before `val it: int = 5`.
- Workflow notice seen: `Session 5033bea1 is now Hot Reload… Hard reset accepted — replacement worker spawning.`
- Buffer edited at line 3, written (185B).
- Eval after edit: still `5` (watcher reload did not apply).
- `:SageFsHardReset` → `Hard reset started: building first, and the current worker keeps serving…`
  → poll 1 eval `5` (old worker) → poll 2 `Session … is still warming up (Restarting)` →
  `Rebuild finished: the session runs the new build` → poll 3 `val it: int = 6`.
- `BEAT_RESULT=APPLIED`, nvim exit 0, isolated port 39670 free afterwards.

Earlier script failures in this turn's path, honestly recorded: a `Substring` crash in my probe
script (daemon from that run stopped by exact pid 378731), and a first plugin run that evaluated
too early during the rebuild (old worker still serving) before the poll-until-6 fix. Neither
touched any shared process.

## Fallback demo sequence (final)

1. Warm the demo session before the room fills; eval the unedited code once.
2. Edit on disk/in the editor; point at status naming the file `Stale`/`EditedAfterBuild` — detection works live.
3. Eval again; expect the **old** value (watcher reload did not apply in any of the three attempts above).
4. Hard-reset with rebuild **from the session-owning connection** (editor plugin `:SageFsHardReset`,
   or bridge/MCP `hard_reset_fsi_session` with `rebuild: true`); the old worker serves during the
   build, evals may briefly answer "still warming up"; poll the eval until the new value answers.
5. If even that stalls, the terminal ladder in `fsadvent-final-checklist-2026-12-10.md`
   (warmed session: `list_sessions`, one-line eval, `run_tests`, `get_recent_fsi_events --count 5`).

## Remaining blockers / unknowns

- **Watcher reload-applied path does not apply on installed 0.6.1023** for either sample shape
  (restart and `reloaded` events occur; `lastReload` stays null, `sourceState` stays `Stale`,
  eval unchanged). Root cause *unknown* from these receipts; daemon logs from the isolated runs
  contain no reload error line. This is the one concrete product-facing demo limitation.
- VS Code interactive journey still unrehearsed by me; Neovim here was headless-driving the real
  plugin, not a person at a keyboard.
- Uncommitted in-tree work untouched by this turn: S-99 step-6 (browser case still fails its final
  flip-back wait; unfiltered default/lt tiers not run for that slice) and the two `sagefs.nvim`
  fixture specs. None of it is in installed 0.6.1023 and none of it blocks the Dec 12 demo as
  long as the demo does not promise the buffer-ahead chip or watcher-applied reload.

## Next action

Rehearse step 2–4 above once by hand in the actual editor on the talk machine (the beat is proven
over a bridge and through the plugin in headless Neovim; the human-keyboard loop is the only
unproven inch), then the demo is ready except for the watcher-applied limitation, which step 4 covers.
