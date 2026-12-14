# S-99 r3 (adaptive-s-99-1994a826448c-r3): basis-carried preserved identity, 2026-12-10

Implementation of the admitted r3 package: remodel `RunBasis` to carry the preserved evaluated
identity (`FinishedEvaluated`, `ConfirmingBuild(generation, preserved)`), delete the parallel
`LastEvaluatedAnalysisIdentity` option field, and thereby remove the DomainBudgets overage
(154 vs 153) without touching `DomainBudgetsTests.fs`. This handoff records actual commands,
results and unknowns. It claims **no objective or owner acceptance**.

## Preconditions verified before editing

- All seven scope sha256 hashes matched the plan exactly; `SageFsApp.fs` 2455 lines;
  `DomainBudgetsTests.fs` at `0663944d…` (budget 153); `SageFsSseDedup.fs` `2661726a…` and
  `LiveTestingBrowserTests.fs` `bb9bc7c9…` (prior verified work) present.
- Build lease `muse-s99-r3` granted (`7a33e56b…`, expiry 2026-12-11T03:12Z) and **released**
  at the end of this slice (`release_work_lease` → `released`). Prior leases from earlier
  slices (`b253b953…`, `3f0c4134…`, `de12ec54…`) have no recorded release in this history:
  *unknown*, not assumed.
- Shared daemon read-only throughout (PID 1567, `0.6.1023+6e87b7c`).

## RED (recorded before any product edit)

Filtered domain-budgets case on the pre-slice tree:
`Over: SageFs.Core: option fields has 154, budget 153`, TRUST `ran=1 failed=1`.
Log: `${TMPDIR:-/tmp}/s99r3/red.log` (TMPDIR was unset in the shell; resolved to `/tmp/s99r3/red.log`).

## Changes (only the seven scoped paths; all still uncommitted)

- `SageFs.Core/Features/BuildConfirmation.fs`: `RunBasis` gains
  `FinishedEvaluated of content` and `ConfirmingBuild of generation:int64 * preserved:AnalysisIdentity`;
  `provenanceOf` handles both new shapes as Compiled, explicitly.
- `SageFs.Core/Features/LiveTestingCycle.fs`: `LastEvaluatedAnalysisIdentity` field and its
  `empty` entry deleted; `CoverageReading.store` gains `FinishedEvaluated` on the
  Compiled/ConfirmingBuild arm; `finishRun` rewritten to the pinned table
  (Evaluated→FinishedEvaluated(content); FinishedEvaluated/Compiled/ConfirmingBuild→Compiled).
- `SageFs.Core/Features/Tweak/LoopFreshness.fs`: `BufferStanding.ofCycle` re-derived -
  Compiled→Unknown; Evaluated/FinishedEvaluated compare their content vs latest;
  ConfirmingBuild compares its carried preserved. Doc comments updated; no basis claim remains.
- `SageFs/SageFsApp.fs` (line-neutral, still exactly 2455 lines): `RunAgainstBuild` construction
  reads preserved from `RunningBuilt(confirmation, .Content)` with Idle/Quiet/Building/
  mismatched-generation enumerated explicitly leaving the basis unchanged; `confirmFinishedRun`
  groups `FinishedEvaluated` with `Compiled` on the ValueNone arm and matches
  `ConfirmingBuild(generation, _)`; `completeRunBasis` drops the preservedBefore read
  (Compiled returns model untouched; everything else routes to `confirmFinishedRun`);
  `EvaluatedRunBegan` sets only the basis. All joins are on existing lines.
- Tests remodelled in place, no case-count change in LoopFreshness/Provenance/Dedup files:
  `LoopFreshnessTests` standing case rewritten to the pinned 12-row table (helper drops the
  preserved parameter; synthetic Evaluated-no-preserved cell gone, stated in the case);
  `LiveTestingProvenanceTests` case asserts basis shapes
  `FinishedEvaluated(edited)` → `Compiled` → verifying `FinishedEvaluated(edited)` →
  `ConfirmingBuild(generation, edited)` → `Compiled` with VerifiedByBuild rows;
  `SseDedupKeyTests` helpers construct `FinishedEvaluated(content)` cycles.
- Untouched as required: `SageFsSseDedup.fs` (2661726a), `LiveTestingBrowserTests.fs` (bb9bc7c9),
  `DomainBudgetsTests.fs` (0663944d, budget still 153), roadmap/RoadmapItems, plan doc
  (check-6 docs are sequenced after the lt tier, not in this slice).

## Results (all builds/tests serial with the dotnetup dotnet; filtered = inner loop only)

- Build `SageFs.Tests -c Release`: **succeeded** (all `RunBasis` matches exhaustive;
  `LiveTestingPerTestCoverageTests` Evaluated constructions compile untouched).
- Filtered: freshness list 8/8; pane-drawing 2/2; provenance lists 16/16 (incl. remodelled case);
  SseDedupKey lists 15/15 (incl. equivalence oracle); DomainBudgets case **passes** filtered
  (was RED 154/153 before edits).
- **Ratchets unfiltered: Trusted** - `registered=593 ran=593 passed=593 failed=0 errored=0`.
  This is the falsifier: green with `DomainBudgetsTests.fs` byte-identical.
- **Default tier unfiltered: NOT obtained.** Two serial attempts aborted:
  attempt 1 exit 134 (core dumped) during the run, log `/tmp/opencode/s99r3-default.log`
  (28672 B, last `[E]` line in "Core adoption, as told… surface cache");
  attempt 2 exit 134 during test discovery, log `/tmp/opencode/s99r3-default2.log` (4096 B).
  Afterwards even a previously-green trivial filtered case aborted with a 0-byte log
  (`/tmp/opencode/s99r3-coreadoption.log`, `s99r3-sanity.log`), while other workers' MSBuild
  nodes were active in this same tree (`ps` showed MSBuild processes from another worker).
  Root cause of the aborts: *unknown* (environment/concurrency suspected, not proven; the same
  binary had run filtered suites green minutes earlier). No TRUST line exists for the default
  tier in this slice; registered count at last successful filtered run: 17307 (unchanged by
  this slice: remodels are assertions-only in existing cases). Default tier result: **unknown**.
- `--integration-lt`: explicitly not claimed in this slice (plan check 6), not run.

## Verification lenses

- **core.outcome:** the observable outcomes are the pinned standing table (12 rows), the Elm
  finish/clearing route through real `SageFsUpdate`, and the budget falsifier - all green
  filtered; full-tier outcome outstanding (above).
- **core.regression:** provenance judging unchanged on reachable paths (VerifiedByBuild rows in
  the remodelled case); dedup tokens unchanged through the confirming window (carried payload);
  equivalence oracle green filtered. Full default regression evidence is the missing tier run.
- **engineering.design:** one home restored - identity lives only in `RunBasis`; illegal
  combinations (Compiled+preserved, Evaluated-without-content) unrepresentable; no new wildcard
  arms (ratchet metrics green in the Trusted lane); SageFsApp net-zero lines.
- **engineering.evidence:** RED log `/tmp/s99r3/red.log`; filtered TRUST lines quoted above;
  ratchets TRUST quoted above; default-tier abort logs quoted above. No skipped/unknown result
  counted as a pass anywhere in this handoff.
- **sagefs.workflow:** acceptance rides the shipped suites (ratchets scan the real projects;
  provenance journeys drive the actual Elm finish paths incl. the RunAgainstBuild transition),
  on the shared tree's own test processes - no daemon, session or wire surface touched.

## Known equivalence caveat (from the r3 critique, recorded honestly)

In two transient interleavings the confirmation-sourced preserved identity can differ from the
old field value (an intervening ordinary compiled finish before BuildFinished; a newer evaluated
run in flight at BuildFinished). Behaviour there is fully determined by the pinned construction
rule (preserved := RunningBuilt confirmation content, matching how the basis was set
unconditionally at that site before), and chip impact is Settled-gated, so it is a transient
dedup-token difference during Updating, not a standing mis-read at settle.

## Next action

Rerun the unfiltered default tier once when the tree is quiet (no concurrent builds), expecting
`registered=17307 ran=17307 Trusted`; then the sequenced lt debug-breakpoint slice, unfiltered
`--integration-lt`, and only then check-6 docs (plan Resume-here + the 301cd r1 handoff).

## Amendment 2026-12-11 (S-99 5d246b6c r1, Stage A): discovery-abort fix

The default-tier aborts above are now root-caused and fixed at construction scope, test-only.
Full record: `docs/handoffs/continuous-s-99-5d246b6c41d5-r1.md`.

- **Cause:** `SessionAccessTests.fs:129` (`let lookups = …sharedCtx()`) and `:171`
  (`let ctx = sharedCtx()`) forced a friction-store-backed context during testList
  construction, so a transient SQLite/temp failure aborted the whole test process at
  discovery (`TypeInitializationException` at `:129`, via `sharedCtx :1383` →
  `testDatabaseDir :1262`) instead of failing cases.
- **Falsifier (pre-fix):** dedicated sabotage TMPDIR with `sagefs-test-db` as a regular file:
  unmodified build aborted exit 134 at `SessionAccessTests.fs:129`, no TRUST line
  (log `${TMPDIR:-/tmp}/s99-5d24-sabotage/pre.log`).
- **Fix (only `SageFs.Tests/SessionAccessTests.fs`, hash now `dbdfbbc0…`):** both constructions
  are now distinct lazy-once values forced only inside `refusedFor` and `gate` respectively,
  preserving today's two separate contexts and their reuse; no per-call creation introduced.
- **Post-fix sabotage (identical):** completes discovery, `ran=18 passed=11 errored=7`,
  verdict TestsFailed, exit 2, no abort - the 11 passes are the rule/who-is-calling/
  five-actions/refusal cases; the 7 errors are exactly the 2 HTTP and 5 tool-gate cases.
  Normal temp: **18/18 passed**. Log: `${TMPDIR:-/tmp}/s99-5d24-sabotage/post.log`.
- **Scope audit:** every other `sharedCtx`/`sharedCtxWith`/`tempFrictionStore` site in
  `SageFs.Tests` sits in a helper or test body; the only other construction-scope sites are
  `scratchDir`/`reserveLoopbackPort` module lets (different families, unaffected by the
  sabotage by design). Zero construction-scope sharedCtx-family sites remain - also proven
  by the sabotaged run completing discovery.
- **Stage A ratchets:** unfiltered Trusted 593/593
  (log `${TMPDIR:-/tmp}/s99-5d24-ratchets.log`); `DomainBudgetsTests.fs` byte-identical
  (`0663944d…`, budget 153), so the r3 overage removal above still holds.
- **Stage B (this handoff's default-tier check) remains explicitly unproven:** no dated
  freeze-lift receipt exists in `docs/handoffs`, and the tree was not quiet (other workers'
  MSBuild processes active at check time), so per the r1 plan's staging the default run was
  not attempted in this slice. Lease for this slice (`71320b96…`, muse-s99-5d24) was
  acquired before building and **released** (recorded known state).
