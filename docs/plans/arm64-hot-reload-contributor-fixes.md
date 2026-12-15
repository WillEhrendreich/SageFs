# ARM64 hot reload: contributor integration

Roadmap item: `arm64-hot-reload-contributor-fixes` (Next, HotReload). Plan written 2026-12-15 against master after 28eeb492.

## Resume here

| Field | Now |
|:--|:--|
| Status | Blocked. Awaiting external contribution: Lukasz Krzywizna's three fixes are accepted and reserved; do not reimplement them here. SageFs-side prep: canary arm64 reading belongs to his SageFs PR, tier-promotion behavioral tests exist on x86_64 (TierPromotionTests), and the package propagation below is ready to run when his PRs land. |
| Size | M (integration) + his MonoMod PR |
| Branch and worktree | none, work on master; MonoMod PR targets WillEhrendreich/MonoMod branch `reorganize`, SageFS PR targets `master` |
| Last green commit | `28eeb492` (0.6.1025 shipped); tier tests green on x86_64 Linux |
| Next action | When his PRs appear: review evidence, merge MonoMod first, bump the LibHarmony submodule pin + SageFsBuild, repack the committed nupkg, refresh locks, merge the SageFs canary change, run gates. Detection: check both repos for PRs from lukaszkrzywizna before starting any ARM64 detour work. |
| Decisions made | His three fixes stay his: (1) MonoMod Arm64Arch generic-context stub patterns for 0-7 shifted arguments with/without padding, (2) MonoMod BytePatternCollection start-anchored masked-first-byte skip (`offset != coll.Offset`), (3) SageFS canary reads bytes at MonoMod's resolved body on arm64 instead of the precode stub. Tier promotion is tracked separately: do not change the call-counting register 9 to 10 in isolation (measured regression: during-counting detours lost at tier-up). |
| Surprises | On x86_64 the detour jump overwrites the tier-0 counting prologue, so promotion never fires through a patched entry (code address unchanged after 100k calls, measured 2026-12-15); arm64 counting lives in the precode stub, so it keeps counting past a patch and promotion fires. The fork's Arm64Arch encodes register 9 for TargetForThresholdReached while the stub template loads x10 (line 300, full-byte mask), so that pattern cannot match a real counting stub today. |

## What done looks like

The five `the real detours` tests pass on arm64 (macOS today, Linux arm64
anywhere the runner exists), the canary confirms detours on arm64 instead
of warning falsely, and a detour made before or during call counting is
still in effect after tier promotion. The dependency chain carries the
fix end to end: MonoMod `reorganize` -> LibHarmony submodule pin ->
SageFs.Harmony nupkg (committed, locked) -> SageFs canary, with original
authorship preserved.

## Dependency chain (verified 2026-12-15)

- `WillEhrendreich/MonoMod` branch `reorganize`, consumed as the
  `LocalMonoMod` submodule of LibHarmony, currently pinned at `1c27405`.
- `WillEhrendreich/LibHarmony` at `ffb6e9c` (ci-pipeline.fsx
  `harmonyCommit`), built with `SageFsBuild=1` into the committed
  `harmony-nupkg/SageFs.Harmony.2.4.2-sagefs.1.nupkg`; the version is also
  in `Directory.Packages.props`, and `packages.lock.json` pins its hash.
  The nupkg is committed because repacking is not byte-reproducible.
- Propagation recipe (owner-confirmed order): merge his MonoMod PR ->
  bump the submodule pin in LibHarmony and build/pack there -> in this
  repo delete the nupkg, let ci-pipeline's "restore harmony fork" stage
  repack at the new commit/build number, refresh locks
  (`dotnet restore`), update `harmonyCommit`/`harmonyBuild` in
  ci-pipeline.fsx and the PackageVersion together, commit the new nupkg.
  `scripts/propagate-harmony.fsx` (when present) is the repeatable form
  of these steps; the pinning test in ReleaseRulesTests refuses drift
  between the four places that name the build.
- Verification of the loaded assembly: tests load the merged Harmony
  assembly from the committed nupkg; GenericReloadTests "the real
  detours" exercise it for real on every arch the runner has.

## Tier promotion (separate track)

MonoMod's survival mechanism is the compile-method hook: on recompilation
`ManagedDetourBox.OnMethodCompiled` re-patches the new code. Open
questions for the fork, in his territory to judge with evidence: whether
the hook fires for tier-up recompiles on arm64 CoreCLR 11, and whether
the re-patch write succeeds on arm64 W^X pages. SageFs-side behavioral
tests (TierPromotionTests) pin before/during/after on x86_64 today; the
arm64 reproduction belongs to his MonoMod work plus an arm64 runner.
