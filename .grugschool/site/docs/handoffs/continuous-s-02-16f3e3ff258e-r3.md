# Continuous S-02 (adaptive-s-02-16f3e3ff258e-r3): live-testing docs rewrite, 2026-12-10

Implementation of the admitted local work package in
`adaptive-s-02-16f3e3ff258e-r3/plan.json`, as reviewed in `critique.json` (verdict: admit).
This handoff records what was actually done and measured. It makes **no claim of objective or
owner acceptance**.

## Scope and preconditions checked

- Approved scope ceiling: `docs/how-live-testing-works.md` only.
- Before editing: `sha256sum docs/how-live-testing-works.md` =
  `db152309821e5d8ac2e338cf32877d6e5470d3010ea1bb0741803a4f1f2f26d2`, matching the plan scope
  hash; the file was clean in `git status`.
- Cited sources re-read before rewriting: `docs/LIVE_TESTING_GUIDE.md` (debug verdict on the row
  with provenance and no duration; VS Code pauses while holding and resumes however the run ends;
  VS Code attaches once and takes several in turn while the host holds one; Neovim one at a time;
  eval code has no PDB; Microsoft adapter hand-checked, netcoredbg shim in the extension-host case),
  `docs/roadmap.md` lines 16-22 (VS Code item, verdict recording, several under one client-driven
  attach, Microsoft adapter still unproven) and the Built Neovim item, `docs/decisions.md`
  (pause-while-debugging is the editor's; battery and memory cap left out daemon-side), and
  `SageFs.Tests/ParityClaimsTests.fs:63-86` (`hasPlanMarker` over row text; roadmap link counts
  only in the row itself, a dated Plan marker counts via the opener).

## Change made (only `docs/how-live-testing-works.md`, 6 lines replaced)

1. **Debugging section (former line 135):** removed "I haven't run a full attach from this repo's
   tests, for Neovim or for VS Code". Now states the attach is proven in this repo's own tests
   (`DebugAttachJourneyTests.fs`, `--integration-lt` tier), the Neovim item is Built, Neovim debugs
   one test at a time, and Neovim does not pause live testing around its debug run.
2. **Comparison table, Pause row (former line 149):** replaced the unqualified "No battery or
   debugger detection, no memory cap" with the bounded form: on the daemon side no battery
   detection and no memory cap, and no pause-while-debugging of its own because a debug session is
   the editor's to pause (VS Code client pauses while holding and resumes however the run ends;
   Neovim does not pause), per `decisions.md`.
3. **Comparison table, Debugging row (former line 150):** replaced blanket "VS Code and Neovim, one
   test at a time" with: VS Code attaches once and takes several tests one after another while the
   host holds one at a time; Neovim through nvim-dap, one test at a time.
4. **Still-ahead Debugging bullet (former line 159):** rewritten. Removed the "only the host side
   against a real isolated host, plus contract tests that run without VS Code" enumeration, the
   "debug run isn't recorded in the live-testing state" claim, "several tests ... further out", and
   the queued Neovim item. Now states: the single-test extension-host case passing in a real VS Code
   with netcoredbg as the `coreclr` adapter; the debug verdict on the row with provenance, no
   duration, no normal run in between; the three-test extension-host run still unproved (the
   unwritten first step of the VS Code plan); Microsoft's adapter hand-checked per release rather
   than proved by the shim; breakpoints in evaluated code do not bind for lack of a PDB; no
   compiled-copy offer claimed. A `roadmap.md` link is retained **in the bullet's own text**, per
   the `hasPlanMarker` rule.
5. **Still-ahead Scale bullet (former line 161):** replaced the unqualified "pausing on battery or
   while debugging ... left out on purpose" with the same bounded daemon-side wording as the table
   (battery and memory cap left out daemon-side; pause-while-debugging is the editor's, VS Code
   pauses/resumes, Neovim does not pause). Its dated Plan marker is untouched.
6. **"What's still rough" (former line 185):** replaced "Debugging is one test at a time in VS Code
   and in Neovim" with the bounded form (VS Code several in turn under one client-driven attach,
   host holds one; three-test proof still unproved; Neovim one at a time), keeping the PDB limit.

After: `sha256sum` = `24ae37e9de819c3033e92fdde60595f4bb12a6dd6443bbdc3510bc5ccf7fcf13`;
`git diff --stat` = 1 file, 6 insertions, 6 deletions. Nothing else was edited for this task:
`docs/roadmap.md`, `docs/plans/debug-failing-tests-in-vscode.md`, `docs/LIVE_TESTING_GUIDE.md`, all
code, daemon, sessions and wire surface untouched. Step 1 (sagefs-vscode/, outside scope) and the
owner-gated step 2 were not taken, per plan.

## Commands and results

- File-wide stale-phrase grep (`haven't run a full attach`, `isn't recorded in the live-testing`,
  `further out`, `left out on purpose`, `No battery or debugger detection`, `only the host side`,
  the blanket one-at-a-time rows): **none found**.
- Required-fact grep (attaches once; single-test/three-test extension-host; no normal run in
  between; Neovim does not pause; `Compiled`-style provenance wording; compiled-copy not claimed):
  all present at lines 135, 149, 150, 159, 161, 185 as shown in the diff above.
- `dotnet build SageFs.Tests -c Release` (serial, no other jobs): **Build succeeded**, 0 errors.
- `dotnet SageFs.Tests/bin/Release/net11.0/SageFs.Tests.dll --ratchets` (unfiltered):
  `TRUST tier=--ratchets registered=593 ran=593 passed=593 failed=0 errored=0 verdict=Trusted`.
  The Parity claims cases are registered in this lane (`ParityClaimsTests.fs:407`), so the
  retained roadmap link in the rewritten bullet is covered by this Trusted run.

## Unknowns and limits

- *Unknown:* whether the plan's cited line numbers in `docs/LIVE_TESTING_GUIDE.md` /
  `docs/roadmap.md` are still exact at some future date; they were verified at implementation time
  (file hash above) and quoted by content, not only by line.
- The three-test extension-host proof and the Microsoft-adapter proof remain unproved by design;
  this slice states them as unproved and does not change that.
- No interactive editor run was made for this docs slice; the claim-level evidence is the
  already-green `--integration-lt`/extension-host receipts cited in the sources above, not a new run.

## Next action

When `sagefs-vscode/` is in scope for a future cycle: step 1 (three ids in one `sagefs.debugTest`
command, three rows at `00:00:00`), then the owner venue decision gating step 2. Neither is taken here.
