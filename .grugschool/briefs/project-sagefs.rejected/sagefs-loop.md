---
tier: 4
concepts: one-message, effect-edge, bounded-summary, source-bound
covers: SageFs/SageFsApp.fs, SageFs/SageFsEffectHandler.fs
---

# one message in, one effect edge out

## why

SageFs runs a user interface, a file watcher, a test runner and a set of workers in one daemon. One rule keeps that manageable: every state change is a value. A keystroke, a worker reply and a debounce tick all arrive as `SageFsMsg` (SageFs/SageFsApp.fs:155#unified), and the same type carries user actions and system events (SageFs/SageFsApp.fs:156#changes). `update` takes the model and one message and returns a new model with a list of effects. A test calls it with plain values and reads the answer. Ordering becomes data a person can inspect.

Impure work sits outside that function. The model returns `SageFsEffect` values (SageFs/SageFsApp.fs:205#Side), and `SageFsEffectHandler` is the impure edge of the Elm loop (SageFs/SageFsEffectHandler.fs:12#interprets). The handler interprets each effect against dependencies it is given (SageFs/SageFsEffectHandler.fs:13#dependencies). Those dependencies arrive as a record the caller supplies (SageFs/SageFsEffectHandler.fs:94#hard-coded). The seam between pure Elm and impure infrastructure is the record's own comment (SageFs/SageFsEffectHandler.fs:95#between). Results come back as messages, so the loop closes with values on both ends.

The same discipline applies to memory. `PendingRunSummary` exists for one consumer, the run-complete line, so it keeps counts (SageFs/SageFsApp.fs:62#outcomes). The old array of every result grew without bound when a completion event never arrived (SageFs/SageFsApp.fs:63#retaining), and the daemon reached about 16 GB that way (SageFs/SageFsApp.fs:68#reached). The aggregate caps the distinct reasons it keeps (SageFs/SageFsApp.fs:87#retained). A long run costs the same memory as a short one.

One hook carries the fact that a session holds a particular text. Every source-binding path makes the same announcement (SageFs/SageFsEffectHandler.fs:15#announcement), so the landing gate reconciles a reused session by what it holds (SageFs/SageFsEffectHandler.fs:19#reconciles). The blob id is computed over the text the session took (SageFs/SageFsEffectHandler.fs:54#computed). Reading the file would record a different fact for an unsaved buffer, which is why `CohortGit.hashObject` is the wrong tool here (SageFs/SageFsEffectHandler.fs:57#hashObject). The header counts bytes, because git hashes bytes (SageFs/SageFsEffectHandler.fs:62#chars).

## what breaks

A view that writes model fields splits ordering across two places. Two events that arrived in one order can land in another, and a replay of the same messages gives a different screen.

A worker callback that calls a model setter runs on a pool thread, so its write can land between two updates. The interleaving changes per run.

Impure work inside `update` makes every test need a real directory or a real worker. The pure core disappears at the first such call, and the cheap test is gone.

Retaining results for a summary ties memory to run length. A run whose completion event goes missing has no drain, so the list keeps every result body. Keep counts, and cap the reason list.

Hashing the file for a source-bound note records a fact the session never took. The editor buffer is often ahead of the disk, so the note points at text nobody evaluated. Hash the exact string that went into the session.

## where it fits

Read .grugschool/start.md first. Then read `SageFs/SageFsApp.fs` from `SageFsMsg` through `update`, and `SageFs/SageFsEffectHandler.fs` from `EffectDeps` through the handler. This topic sits under the daemon: the dashboard renders the model, the MCP surface dispatches messages into it, and the boot page explains how the model is built before the first message arrives. `SageFs.Core/WorkerProtocol.fs` defines the worker messages the handler turns into `SageFsMsg` values.

## try it

Open `SageFs/SageFsApp.fs` at `SageFsMsg` (SageFs/SageFsApp.fs:155#unified). Follow one arm of `update` until it returns an empty list or a one-element effect list. Then follow that effect value into `SageFs/SageFsEffectHandler.fs` and find the arm that handles it. The proof below prints the aggregate that keeps a long run flat.

```proof
sed -n '72,84p' SageFs/SageFsApp.fs
---
type PendingRunSummary = {
  Passed: int
  Failed: int
  Skipped: int
  /// Total results observed this run — the "N of M never reported" denominator.
  Total: int
  TotalDurationMs: float
  /// Count of results that ended without reporting (NoResult).
  NeverReportedCount: int
  /// Distinct never-reported reasons for the summary text, capped so a run that
  /// produces many distinct TransportFailed messages cannot grow this unbounded.
  NeverReportedReasons: Features.LiveTesting.NoResultReason list
}
```

Four integers and a capped list hold the whole summary. No field keeps a `TestRunResult`. Change the cap to a very large number and a run with many distinct transport failures grows the list again.
