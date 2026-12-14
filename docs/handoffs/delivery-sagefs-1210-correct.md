# Delivery correction, 2026-12-10: watcher-applied edit beat closed with its precondition (S-delivery-1210-correct)

Controller assignment: `S-delivery-1210-correct / 1796954046536034`. This handoff records actual
commands, artifacts and results. It makes **no claim of release or owner acceptance**.
Predecessor `docs/handoffs/delivery-sagefs-1210-verify.md` was read as evidence only: its verdict
was *rework* (candidate only), its watcher-failure finding is the defect addressed here, and its
unverified claims (tree cleanliness, live state) were re-checked locally below rather than trusted.

## Inspected first (no completed manual turn duplicated)

- Installed release: `sagefs --version` → `0.6.1023.0 (net11.0, .NET 11.0.0)`; shared daemon
  PID 1567, `0.6.1023+6e87b7c`, 1 active session - read only, untouched throughout.
- Receipts re-read: final checklist, edit-beat handoff, delivery-advance handoff, predecessor
  verify. Large remaining defect per all of them: watcher-applied hot reload (eval stayed old,
  `lastReload` null, `sourceState` `Stale`) in unwatched attempts.
- Tree: pre-existing modifications preserved (S-99 r2/step-5/step-6 work, workflows, checklist,
  ship.fsx, plugin fixture specs). This turn edited no source; only the two documentation lines
  noted below and this handoff.

## Bounded isolated test (the correction)

Hypothesis: the watcher reloads only files selected for watching; every prior failed attempt
edited without `:SageFsWatchAll` or a file pick. Test: identical plugin beat as the previous
turn, with `:SageFsWatchAll` added after the workflow switch and **no hard-reset in the path**.

Setup (isolated, installed tool): daemon `sagefs --mcp-port 39680 --ttl 30m` with temp
`SAGEFS_DATA_DIR`/`HOME`, disposable copy of `sagefs.nvim/samples/Minimal` including
`Library.fs` (`let add x y = x + y`). Driver: headless Neovim (`nvim --headless --clean -u NONE -l`)
loading the real plugin from `~/Work/sagefs.nvim`, script
`/tmp/opencode/plugin-edit-beat-watch.lua`, wrapper `/tmp/opencode/rehearse-plugin-beat-watch.sh`,
raw log `/tmp/opencode/plugin-edit-beat-watch.log`.

Sequence and verbatim key outcomes:

1. Plugin `create_session` → active session `1460f8db`, Ready; HTTP eval `Library.add 2 3` → `val it: int = 5`.
2. `:SageFsWorkflow hotreload` → notice `Session 1460f8db is now Hot Reload… Hard reset accepted — replacement worker spawning.`
3. `:SageFsWatchAll` → notice `Watching all 1 files`.
4. Buffer edit `let add x y = x + y` → `let add x y = x + y + 1`, `:write` (temp copy only).
5. Eval poll 1: still `5`. Eval poll 2 (~2 s later): **`val it: int = 6`**, no reset issued.
6. Final session row shows `lastReload` set (non-null object) and `health.status = "Healthy"`.
   `BEAT_RESULT=WATCHER-APPLIED`, nvim exit 0, isolated port 39680 free afterwards.

Contrast with the three unwatched attempts on record: edit detected as `Stale`/`EditedAfterBuild`
in all of them, but eval never changed and `lastReload` stayed null. With the file watched, the
same edit applied by the watcher alone. The precondition - watch the demo files before editing -
is therefore the difference, and it is now a documented demo step rather than a mystery.

## Documentation corrected (only these)

`docs/handoffs/fsadvent-final-checklist-2026-12-10.md`, on-stage step 3 and the untested list:
step 3 now reads watch-then-edit (`:SageFsWorkflow hotreload` → `:SageFsWatchAll` → edit →
evaluate; hard-reset fallback if the old value persists), and the interactive-beat bullet now
records the watched path as proved in headless plugin runs with the human-keyboard loop still
unrehearsed. No other checklist text changed; `docs/demo-checklist-2026-12-12.md` untouched.

## Tested fallback (unchanged, already proven)

If the watched edit still does not apply on the day: maker-connection
`hard_reset_fsi_session` with `rebuild: true` (editor `:SageFsHardReset`), poll the eval until
the new value answers - proven twice (bridge `5 -> 6`, plugin poll sequence `5 -> warming -> 6`).
Anonymous `sagefs call` cannot reset (maker ownership, proven refusal); editor/bridge connection required.

## Unknowns

- Why an unwatched edit marks `Stale` and restarts once yet never applies: *unknown* from the
  receipts (consistent with watch-selection being the reload trigger by design; not root-caused here,
  and no daemon/source change was made or attempted).
- Human-keyboard loop in a real terminal Neovim/VS Code: unproven. These runs drive the real plugin
  in headless Neovim (`-l` script, real buffers, real `:write`).
- Whether `WatchAll` selection persists in the form the talk machine needs if the presenter
  switches sessions mid-talk: *unknown*, untested.

## Next action

On the talk machine, once: open the demo project in the editor, `:SageFsWorkflow hotreload`,
`:SageFsWatchAll`, edit, evaluate the new behaviour. If it answers, the beat is closed; if it
does not, use the maker hard-reset fallback above and nominate the unwatched-reload root cause
as the first post-FSAdvent product item. Nothing is committed or pushed by this task.
