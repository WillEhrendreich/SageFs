# S-99 corrective slice (adaptive-s-99-797e2e27b8b4-r0): diagnostic result — blocked outside scope

**Status: stopped at plan check 1 (diagnosis), by the plan's own rule.** The repost failure
classifies as a dashboard-render problem whose home is outside this slice's seven paths, so per
check 1 work stops here and reports blocked with the diagnostic evidence. No fix was landed, no
acceptance tier was run, and this handoff claims no acceptance. The r1 implementation already in
the tree is preserved byte-for-byte (all seven scope hashes re-verify below).

## Objective (as planned)

Finish the buffer half of work-order step 6: diagnose why the `--integration-lt` case
(`SageFs.Tests/LiveTestingBrowserTests.fs:225`) fails its repost leg at `:292` on final
assemblies (chip never returns to `current` after reposting the evaluated content), fix only the
diagnostically indicted home among the seven listed paths, then complete docs, handoff and
unfiltered tier evidence. Diagnosis first; if the indicted home is outside the seven paths,
stop and report blocked instead of expanding scope.

## Preconditions verified

- All seven scope sha256 hashes match `plan.json`/`critique.json` exactly (recomputed before and
  after this slice; see hashes at the end). `docs/handoffs/continuous-s-99-301cd66cf9bc-r1.md`
  was absent, as the plan states. `SageFsApp.fs` 2455 lines.
- Build lease acquired for this slice's builds (`muse-s99-r1-step6`, granted; *unknown* whether
  released — no release call was made in this slice).
- Shared daemon untouched: PID 1567, `0.6.1023+6e87b7c`, read only. All runs used the lt
  fixture's own daemon/sample on the harness's ports.

## Diagnostic run (check 1 evidence)

Method: one filtered `--integration-lt` run of the existing case, instrumented temporarily in
`LiveTestingBrowserTests.fs` at the repost wait: poll chip text/title + status
Generation/Failed every ~0.5–2 s for 15 polls, then reload the dashboard page and re-read the
chip. Instrumentation was removed afterwards (file restored to its scoped hash `bb9bc7c9…`).

Artifacts: `/tmp/opencode/s99r1-step6-diag2.log` (passing run under instrumentation),
`/tmp/opencode/s99r1-step6-red.log` (pre-fix RED at `:285`),
`/tmp/opencode/s99r1-step6-green2.log` (uninstrumented failure at `:292`, 107993 ms wait).

Observed sequence in the diagnostic run:

1. Semantic post settles (Generation 2), chip `current`; trivia post → chip `buffer ahead` with
   exact BufferAhead title (assertions at `:285-289` passed in this and the green2 run).
2. Repost of the evaluated (semantic) content → **Generation stays 2 for all 15 polls** (no run
   starts or finishes after the repost), while the DOM chip stays `buffer ahead` with the
   BufferAhead title throughout.
3. Page reload (GET dashboard only, no buffer writes between poll 15 and the reload read):
   chip renders `current` with the Current detail title. The case then passed its final
   `waitForText chip "current"` against the reloaded page.

## Classification (exactly one of the plan's four classes)

**Standing correct at the daemon but the DOM never re-renders.**

- *Latest identity never returns*: excluded — a fresh server render after reload reads `current`,
  which requires `LatestAnalysisIdentity` to match the preserved identity (or be absent, see caveat).
- *Preserved identity cleared or replaced*: excluded as the cause of the visible symptom —
  clearing would make the daemon standing `Unknown`, which also renders `current`; the pre-reload
  DOM showed `buffer ahead`, i.e. `Settled+Ahead`, so at poll time the daemon was not rendering
  `Unknown` either. Generation stability (2 throughout) also shows no finish ran after the repost
  that could have cleared or replaced it via `finishRun` (`LiveTestingCycle.fs:733-739`).
- *Activity no longer Settled*: excluded — before reload the chip read exactly the
  `Settled+Ahead` word/detail/tone; a non-Settled activity would have rendered `updating`,
  `held back`, `rebuild failed`, or nothing.
- *DOM never re-renders on the repost*: consistent with all observations — daemon standing after
  the repost is not `Ahead` (reload renders `current` with no intervening writes), yet the live
  page kept the pre-repost `buffer ahead` chip for the full poll window and, in the
  uninstrumented green2 run, for the full 108 s wait.

Caveat, honestly recorded: chip word alone cannot distinguish `AtLastEval` from `Unknown`
(both render `current` when Settled), so the reload read proves only "daemon standing is not
`Ahead`", not which of the two it is. Either way the failure class is the same: the live DOM did
not re-render a standing change that a fresh snapshot render reflects immediately.

## Indicted home and why work stops

The re-render path — dashboard snapshot rebuild/push deciding what changed between the trivia
post (which *did* update the DOM to `buffer ahead`) and the repost (which did not update it back)
— lives in `SageFs/Dashboard.fs` (snapshot build and push) and the snapshot/query surface in
`SageFs/DashboardTypes.fs`. **Neither is among this slice's seven paths.** Per check 1, work
stops here: no fix was attempted in the listed homes, because the diagnostic evidence does not
point at `LiveTestingCycle.fs`, `BuildConfirmation.fs`, `SageFsApp.fs` (`completeRunBasis`/
`confirmContentEdited` joins), `SageFsEffectHandler.fs`, or the test. Widening to those files
needs a new admitted slice.

## Verification lenses (evidence gathered)

- **core.outcome:** the observable browser behaviour is the acceptance unit; diagnostic run
  proves daemon standing vs DOM divergence at the repost leg (above), RED/green2 logs cited.
- **core.regression:** no source change was retained from this slice (test file restored to its
  scoped hash; all seven hashes unchanged), so the verified r1/r2 behaviour in the tree is
  byte-identical to before this slice. Filtered Elm/pure suites were not re-run; they were green
  in the r1 slice and untouched here.
- **engineering.design:** clearing rule still has its single home (`finishRun`); the indicted
  home is snapshot invalidation, a separate locality. No new store/flag/state added.
- **engineering.evidence:** RED (`s99r1-step6-red.log`), uninstrumented failure
  (`s99r1-step6-green2.log`, :292, 107993 ms), diagnostic classification with reload control
  (`s99r1-step6-diag2.log`). Unfiltered tiers (check 4) were **not run**: ratchets/default/lt
  acceptance cannot pass while the lt case fails its repost leg, and running the default tier
  would not change the classification. Recorded as not run, not as pass.
- **sagefs.workflow:** the diagnostic used the real lt fixture journey (absolute mcpPort URLs,
  `buffer-changed` posts, generation polling, real DOM chip) — the editor-buffer-to-daemon-to-pane
  path — isolated to the fixture daemon/sample in every run.

## Unknowns

- Why the snapshot push updated on the trivia post but not on the symmetric repost (invalidation
  key, change detection, or push dedup in `Dashboard.fs`): *unknown*; not investigated beyond
  the classification, per the stop rule.
- Whether daemon standing at reload was `AtLastEval` or `Unknown` (chip-identical; above).
- Lease release state; exact diagnostic run duration beyond the log timestamps.

## Hashes after this slice (all match plan scope, i.e. no retained change)

`LiveTestingCycle.fs 248abfca…`, `BuildConfirmation.fs c041fb43…`, `SageFsApp.fs dad666bd…`,
`SageFsEffectHandler.fs 235c0f4c…`, `LiveTestingBrowserTests.fs bb9bc7c9…`,
`live-bindings-watch-view.md eefaa207…` (full hashes in plan.json/critique.json scope blocks).

## Next bounded action

One new scoped slice over `SageFs/Dashboard.fs` (+ `SageFs/DashboardTypes.fs` if the invalidation
key lives there): reproduce with the same filtered lt case, find why a
`LatestAnalysisIdentity`-only change (trivia-path repost, no run, Generation unchanged) does not
rebuild/re-push the bindings panel snapshot, fix at that home, then run the three unfiltered
tiers and complete the r1 docs/handoff per checks 4 and 6. Until then the step-6 buffer half
remains unproven live, and the plan doc correctly still shows it as remaining.
