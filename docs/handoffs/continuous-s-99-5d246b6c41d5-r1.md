# S-99 5d246b6c r1: discovery-abort fix in SessionAccessTests (Stage A), 2026-12-11

Implementation of the admitted r1 package (`adaptive-s-99-5d246b6c41d5-r1`, verdict admit).
Only the two scoped paths changed: `SageFs.Tests/SessionAccessTests.fs` and the amendment
appended to `docs/handoffs/continuous-s-99-1994a826448c-r3.md`. This handoff makes **no claim
of objective or owner acceptance**; Stage B (default tier) is explicitly unproven, below.

## Falsifier first (pre-fix reproduction, plan check 1)

Sabotage: dedicated test-process `TMPDIR` (`${TMPDIR:-/tmp}/s99-5d24-sabotage`, TMPDIR was
unset in the shell) containing `sagefs-test-db` as a **regular file**, so the sweep returns []
for a non-directory parent and `CreateDirectory` throws inside `testDatabaseDir` forcing.
Unmodified build, filtered SessionAccess run:

- exit **134**, `TypeInitializationException` for `SageFs.Tests.SessionAccessTests`,
  stack `SessionAccessTests.fs:129 -> TestInfrastructure.sharedCtx :1383 -> testDatabaseDir :1262`,
  **no TRUST line**. Log: `/tmp/s99-5d24-sabotage/pre.log` (TMPDIR-resolved path; the directory
  was created this slice and no other worker's artifacts were touched).
- The abort named this module first, so the sole-offender hypothesis held and work proceeded.

## Fix (SessionAccessTests.fs only, sha256 f7bfb53a… → dbdfbbc0…)

- `:129` lookups: `let lookups = lazy (McpTools.sessionAccessLookups (TestInfrastructure.sharedCtx ()))`,
  forced as `lookups.Value` only inside `refusedFor`.
- `:171` ctx: `let ctx = lazy (TestInfrastructure.sharedCtx ())`, forced as `ctx.Value` only
  inside `gate`.
- Two distinct lazy-once contexts, matching `testDatabaseDir`/`globalActorResult` patterns;
  no per-call creation, no retry, no discovery catch. `TestInfrastructure.sharedCtx()` itself
  and `Mcp.fs` untouched.

## Post-fix sabotage and normal runs (plan checks 1 and 3)

Same sabotage, same invocation, rebuilt assembly:

- `TRUST tier=default registered=17307 ran=18 passed=11 failed=0 errored=7 ignored=0 verdict=TestsFailed`,
  exit 2, no `TypeInitialization`/abort text. The 11 passes are exactly the rule (4),
  who-is-calling (3), five-actions (2) and refusal (2) cases; the 7 errors are exactly the
  2 HTTP cases and 5 tool-gate cases, each surfacing the friction-store forcing inside the case.
  Log: `/tmp/s99-5d24-sabotage/post.log`.
- Normal temp directory: `ran=18 passed=18 failed=0 errored=0` (filtered, inner-loop only).
  Log: `/tmp/s99-5d24-normal.log`.

## Scope audit (plan check 2, summary; full grep in session)

Every `sharedCtx`/`sharedCtxWith`/`tempFrictionStore` site in `SageFs.Tests` outside
`TestInfrastructure.fs` was classified by enclosing scope. All sit in helper functions
(e.g. `mkSqliteCtx`, `ctxWith`, per-case `let ctx = …` inside test bodies) except the two
fixed sites. Zero construction-scope sharedCtx-family sites remain — independently proven by
the sabotaged run completing discovery over the whole assembly. Construction-scope sites in
the excluded families, recorded and unaffected by design: `scratchDir` module lets
(MultiClientOutcomeTests:42, SessionBindingIsolationOutcomeTests:47-48,
OriginGuardOutcomeTests:56-57) and `reserveLoopbackPort` module lets
(HttpApiIntegrationTests:370, MultiClientOutcomeTests:40,
SessionBindingIsolationOutcomeTests:42, OriginGuardOutcomeTests:50).

## Stage A ratchets (plan check 4)

Unfiltered `--ratchets`: `TRUST tier=--ratchets registered=593 ran=593 passed=593 failed=0
errored=0 ignored=0 verdict=Trusted`. Log: `/tmp/s99-5d24-ratchets.log`.
`DomainBudgetsTests.fs` byte-identical at `0663944d…` (budget 153), so r3's overage removal
still holds. Registered default count: 17307 (unchanged by this slice; no case added/removed).

## Stage B (plan check 5): not run, explicitly unproven

Both gates fail today, verified by inspection not assertion:

- **No dated freeze-lift receipt** exists in `docs/handoffs` (grep for freeze-lift / recording
  complete finds only the freeze itself at
  `orchestrator-delivery-frontier-sagefs-2026-12-10.md:15-16`).
- **Tree not quiet:** `ps` at check time showed other workers' MSBuild processes
  (PIDs 1398845+, 1416661+) in this tree beyond the shared daemon.

So no default-tier run was attempted this slice; r3 check 6 remains unproven without failing
Stage A. Lease `71320b96…` (muse-s99-5d24) was acquired before building and **released**
(recorded known state). Prior slices' leases remain *unknown* as recorded in their handoffs.

## Boundaries and lenses

- Only the two scoped paths changed. The seven r3 files, `SageFsSseDedup.fs`,
  `LiveTestingBrowserTests.fs`, `DomainBudgetsTests.fs`, `TestInfrastructure.fs`,
  `RunnerDirs.fs`, `docs/roadmap.md` keep their hashes; S-99 stays open at roadmap.md:36.
  Test-only file, no wire surface, no Plugin trailer owed. Shared daemon PID 1567 untouched;
  sabotage TMPDIR applied only to test processes I launched.
- **core.outcome:** discovery no longer performs SQLite I/O; a store failure is now 7 case
  errors with a TRUST line, not a process abort (sabotage before/after above).
- **core.regression:** normal-temp SessionAccess 18/18 unchanged; ratchets Trusted;
  semantics preserved (two distinct lazy-once contexts, forced once each on first use).
- **engineering.design:** invariant restored at the construction site itself via the existing
  lazy patterns; `sharedCtx()` per-call freshness for its other 61 call sites untouched.
- **engineering.evidence:** falsifier logs pre/post (above), normal run, unfiltered ratchets;
  no filtered run counted as tier acceptance; Stage B stated unproven, not passed.
- **sagefs.workflow:** real built assembly suites only; sabotage is per-test-process
  environment, never the daemon's data dir or environment.

## Next action

When a dated freeze-lift receipt exists and the tree is quiet (no MSBuild/test processes
beyond the shared daemon): acquire lease, record both checks, run the unfiltered default tier
once (expect 17307 Trusted), close r3 check 6, then the sequenced lt debug slice.
