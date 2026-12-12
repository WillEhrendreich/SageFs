# S-99 e1ac1709 r1: token-less patch callers no longer throw out of the getter, 2026-12-11

Defect (docs/handoffs/fsadvent-native-gui-runtime-failures-2026-12-11.md, defect 3): when live
discovery reads a test binding through hot-reload patch code while startup tracking is on,
naming the caller threw from `readerIdOf`, discovery dropped the binding, and a healthy project
showed missing tests. This slice makes the one identity function total. No claim of objective
or owner acceptance.

## Actual SageFS operations this slice

Via MCP, only build-lease coordination on the shared daemon: `acquire_full_build_lease`
(granted, `ee0d8a29…`, agent `muse-s99-e1ac`) before building, and `release_work_lease` at the
end (returned `released`). No session was created, switched, reset or stopped, and no code was
evaluated in a session: the recording freeze bars heavy work on the shared daemon, and the
defect's journey is a test-process Tracker over an emitted assembly (no daemon involved), so a
session would have added load without covering the path. That is the specific reason, recorded
per OWNER-EMPOWERMENT.md rather than claimed as use.

## RED first (stack matched to production before any product edit)

New case in `SageFs.Tests/ReflectionReadTrackingTests.fs`: real `Tracker` over the emitted app,
window left open (no `EvalFinished`), invoking the tracked getter through an owner-typed
`DynamicMethod("get_greeting_Patch1", …, getter.DeclaringType)`.
Pre-fix result: 1 errored, exception escaping the getter with stack
`MemberInfo.get_MetadataToken <- readerIdOf (ValueReadTracking.fs:94) <- knownReader (:1101)
<- onGetterRead (:1109) <- GetterEntered (:388) <- get_greeting_Patch1` — the production chain
from `~/.SageFs/workers/1b3bf64a.log` (77 frames). Log: `${TMPDIR:-/tmp}/s99-e1ac/red2.log`
(TMPDIR was unset in the shell, so `/tmp/s99-e1ac/red2.log`). Baseline ratchets before the
product edit: **Trusted 593/593** (`${TMPDIR:-/tmp}/s99-e1ac/ratchets-baseline.log`).

## Fix (one product line, line-neutral)

`SageFs.Core/Middleware/ValueReadTracking.fs:93-94` — `readerIdOf` now:

```fsharp
let private readerIdOf (m: MethodBase) : ReaderId =
  try sprintf "%O:%08x" m.Module.ModuleVersionId m.MetadataToken with :? System.InvalidOperationException -> sprintf "generated:%s" (displayName m)
```

- File stays exactly **1650 lines**; `RatchetBudgets.fs` untouched (hash `5983b82f…`).
- The catch is typed, not a wildcard: the thrown type is exactly
  `System.InvalidOperationException` (RED log), and a with-wildcard form was tried first and
  measured over budget (`with wildcard has 199, budget 198`, post-change ratchets 592/593) —
  the typed form keeps every DomainBudgets metric unchanged (post-change ratchets Trusted,
  below). *Unknown:* whether a different token-less shape could throw a different type; none
  is evidenced in the worker logs (277 frames, same type/chain).
- Fallback format `generated:<displayName>` is disjoint from real `GUID:token` ids,
  deterministic per method, distinct per display name. Note: a `DynamicMethod`'s
  `DeclaringType` is null at runtime, so its displayName is the bare method name — measured
  in the GREEN run (`unknown=["get_greeting_Patch1"; "get_other_Patch1"]`), and the test
  expectation was corrected to that actual semantics.

## GREEN evidence (verbatim TRUST lines)

- Reflection list: `registered=17308 ran=14 passed=14 failed=0 errored=0` — new case plus all
  pre-existing cases, including second distinct caller filed Unknown under its own name,
  no `generated:` entry in `Readers`, no generated key in `Status` (no ReaderRan sighting).
- HarmonyCanary lists: `HarmonyCanary integration` 3/3 and
  `user code that ends in a call to a function value` 3/3 (real scanned readers still filed
  known and probes still fire).
- Ratchets post-change (unfiltered): `registered=593 ran=593 passed=593 failed=0 errored=0
  verdict=Trusted` — identical outcome to baseline. Log `${TMPDIR:-/tmp}/s99-e1ac/ratchets-post2.log`.
- Scan/probe/registration safety: `readerIdOf` uses at :1439/:1450 and direct `MetadataToken`
  reads at :1405/:1409 run only over loaded-assembly populations via `typesOf`/`bodiesOf`/
  `moduleValuesOf` (`Track` :1489-1491, `ScanEval` :1506, :1528-1529) — no DynamicMethod
  there, exercised by the emitted-app cases above passing unchanged.

## Lenses

- **core.outcome:** a healthy project's bindings no longer vanish when discovery reads through
  patch code; the read is filed Unknown under the caller's name and the getter still returns.
- **core.regression:** known-reader filing, probes, rewiring and tail-call cases all green;
  ratchets identical to baseline.
- **engineering.design:** one identity home made total; no new types/flags/effects; the typed
  catch follows the file's existing try-fallback identities (:442, :827) without spending budget.
- **engineering.evidence:** RED stack matched to production logs before editing; GREEN counts
  above are whole-list runs (ran=registered within each list), not single-case filters.
- **sagefs.workflow:** the journey exercised is the production one (Tracker → GetterEntered →
  knownReader during discovery) in-process; the shared daemon/sessions untouched (lease ops
  only, recorded above).

## Scope and limits

Only the three scoped paths changed (`ValueReadTracking.fs` 1 line, `ReflectionReadTrackingTests.fs`
+32 lines, this handoff). No wire surface, no Dashboard hot-reload-off workaround removal
(that browser re-proof is a named follow-on), no default-tier run (recording freeze).
Still unproven, in canonical priority order: desktop context, unexplained worker disappearance,
compiler pairing, and the default tier. Next action: re-prove the browser journey with hot
reload on (removing the workaround only then), in its own slice.
