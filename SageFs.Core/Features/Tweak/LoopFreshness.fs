/// How current the values in the live bindings pane are, said from what the test loop is doing (docs/plans/live-bindings-watch-view.md,
/// step 10). The loop already knows (`LiveTestActivity`); the pane borrows its answer and names it in a word, a sentence for the tooltip
/// and a semantic tone, so the pane never says "current" while the loop is held back by compile errors.
module SageFs.Features.Tweak.LoopFreshness

open SageFs.Features.LiveTestActivity
open SageFs.Features.LiveTesting

/// What the pane says about its values, from the loop.
[<RequireQualifiedAccess>]
type Freshness =
  /// Tests are running or the session is rebuilding to run them: the values are from the last eval until the loop settles.
  | Updating
  /// The loop settled: the values are the ones the last eval left.
  | Current
  /// A file has compile errors, so the loop is held back and the values are from the last good eval.
  | HeldByErrors of file: string * errorCount: int
  /// The rebuild failed, so the loop could not re-run and the values are from the last good eval.
  | HeldByRebuild of reason: string
  /// The loop settled, but the live buffer has moved since the eval its values came from.
  | BufferAhead

/// Where the live buffer stands against the content the last evaluated run used.
[<RequireQualifiedAccess>]
type BufferStanding =
  /// The buffer is the content the last eval ran.
  | AtLastEval
  /// The buffer has moved past the last eval.
  | Ahead
  /// The basis carries no preserved identity, or the latest identity is missing.
  | Unknown

module BufferStanding =
  /// The standing from the identity the basis carries against the latest analysis identity:
  /// a compiled basis carries none, every other basis carries one (the evaluated content, the
  /// finished-evaluated content, or the preserved content a confirming build carries). Equal
  /// identities are at the last eval, differing ones are ahead, a missing latest is unknown.
  let ofCycle (cycle: LiveTestCycleState) : BufferStanding =
    let compare preserved =
      match cycle.LatestAnalysisIdentity with
      | Some latest when latest = preserved -> BufferStanding.AtLastEval
      | Some _ -> BufferStanding.Ahead
      | None -> BufferStanding.Unknown
    match cycle.RunBasis with
    | RunBasis.Compiled -> BufferStanding.Unknown
    | RunBasis.Evaluated(content, _) -> compare content
    | RunBasis.FinishedEvaluated content -> compare content
    | RunBasis.ConfirmingBuild(_, preserved) -> compare preserved

/// The semantic colour a freshness takes, by meaning. Red is for failure only.
[<RequireQualifiedAccess>]
type FreshnessTone =
  | Current
  | Moving
  | Held
  | Failed

/// What the chip draws.
type Chip = { Word: string; Detail: string; Tone: FreshnessTone }

/// What the loop says about the values, or nothing when the loop has no say (live testing is off, or no tests are known yet).
let ofActivity (activity: LiveTestActivity) : Freshness option =
  match activity with
  | LiveTestActivity.Off
  | LiveTestActivity.Discovering
  | LiveTestActivity.DiscoveryFailed _
  | LiveTestActivity.NoTestsFound _ -> None
  | LiveTestActivity.BlockedByCompileErrors(file, errorCount, _) -> Some(Freshness.HeldByErrors(file, errorCount))
  | LiveTestActivity.BlockedByFailedRebuild(reason, _) -> Some(Freshness.HeldByRebuild reason)
  | LiveTestActivity.Rebuilding _
  | LiveTestActivity.Running _ -> Some Freshness.Updating
  | LiveTestActivity.Settled _ -> Some Freshness.Current

let word (freshness: Freshness) : string =
  match freshness with
  | Freshness.Updating -> "updating"
  | Freshness.Current -> "current"
  | Freshness.HeldByErrors _ -> "held back"
  | Freshness.HeldByRebuild _ -> "rebuild failed"
  | Freshness.BufferAhead -> "buffer ahead"

let detail (freshness: Freshness) : string =
  match freshness with
  | Freshness.Updating -> "The tests are running, so these values are from the last eval until the run settles."
  | Freshness.Current -> "The test loop has settled, so these values are the ones the last eval left."
  | Freshness.HeldByErrors(file, errorCount) ->
    let name =
      match System.IO.Path.GetFileName file with
      | null
      | "" -> file
      | fileName -> fileName
    let plural =
      match errorCount with
      | 1 -> ""
      | _ -> "s"
    sprintf "Values from the last good eval: %s has %d error%s, so the test loop is waiting for it to compile." name errorCount plural
  | Freshness.HeldByRebuild reason -> sprintf "Values from the last good eval: the rebuild failed (%s), so the test loop could not re-run." reason
  | Freshness.BufferAhead -> "These values are as of the last eval, buffer ahead of them: the buffer has changed since they ran."

let tone (freshness: Freshness) : FreshnessTone =
  match freshness with
  | Freshness.Updating -> FreshnessTone.Moving
  | Freshness.Current -> FreshnessTone.Current
  | Freshness.HeldByErrors _ -> FreshnessTone.Held
  | Freshness.HeldByRebuild _ -> FreshnessTone.Failed
  | Freshness.BufferAhead -> FreshnessTone.Moving

/// The chip for an activity, or nothing.
let chipOf (activity: LiveTestActivity) : Chip option =
  ofActivity activity |> Option.map (fun freshness -> { Word = word freshness; Detail = detail freshness; Tone = tone freshness })

/// The chip for an activity and where the buffer stands, or nothing. Only a settled loop can be
/// ahead of its buffer: every other activity answers exactly as `chipOf` does today, whatever the
/// buffer, and a settled loop at or unknown against its buffer stays `current`.
let chip (activity: LiveTestActivity) (buffer: BufferStanding) : Chip option =
  match activity with
  | LiveTestActivity.Settled _ ->
    match buffer with
    | BufferStanding.Ahead ->
      Some { Word = word Freshness.BufferAhead; Detail = detail Freshness.BufferAhead; Tone = tone Freshness.BufferAhead }
    | BufferStanding.AtLastEval
    | BufferStanding.Unknown -> chipOf activity
  | LiveTestActivity.Off -> chipOf activity
  | LiveTestActivity.Discovering -> chipOf activity
  | LiveTestActivity.DiscoveryFailed _ -> chipOf activity
  | LiveTestActivity.NoTestsFound _ -> chipOf activity
  | LiveTestActivity.BlockedByCompileErrors _ -> chipOf activity
  | LiveTestActivity.BlockedByFailedRebuild _ -> chipOf activity
  | LiveTestActivity.Rebuilding _ -> chipOf activity
  | LiveTestActivity.Running _ -> chipOf activity
