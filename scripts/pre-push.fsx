// scripts/pre-push.fsx   the git pre-push hook: refuse a master push that is not shippable.
//
// Not run by hand. git runs it as the pre-push hook through the shim next to it, `scripts/pre-push`, which
// `scripts/install-hooks.fsx` links into .git/hooks. (`dotnet fsi` only runs files that end in .fsx, and git
// runs the hook under the name `pre-push`, so the shim is a one-line shebang that names this file.)
//
// Refuses to push master to a commit that has not passed scripts/local-gate.fsx on this machine. The check is
// only a file lookup, so pushing a gated commit is instant. To gate and push in one step, run
// `dotnet fsi scripts/ship.fsx`.
//
// A master push carrying product paths must also RAISE the version. Publishing is keyed on it, and NuGet's
// --skip-duplicate means a repeated version ships nothing at all while the pipeline stays green. Nothing
// bumps on commit any more (scripts/ship.fsx owns it), so this is where the rule is enforced. A push whose
// range touches only school content (.grugschool/), docs, scripts or tests carries no product change and
// needs no raise: the school edition advances on its own lifecycle, and a school-only commit forces no
// product release, and needs no product gate pass either: the school check at regeneration and the CI
// gate on the pushed tip are the relevant validation for a range that ships no product code. The gate
// requirement above applies to every push that carries product paths.
//
// Emergency override (logged, never silent): SAGEFS_SKIP_GATE=1 git push ...
// The self-hosted "main build" job still runs the full gate on an ungated commit before promoting anything,
// so the override skips only the local wait.
//
// The decisions are ReleaseRules.judgePush, tested in SageFs.Tests; this file is the IO around it: stdin
// (the lines git feeds a pre-push hook), `git show`, the gate's pass records, stderr and the override log.
//
// Exit codes: 0 every pushed ref is fine; 1 at least one is refused.
#load "ReleaseRules.fs"

open System
open System.Diagnostics
open System.IO

// ── named values ─────────────────────────────────────────────────────────────

let gitTimeout = TimeSpan.FromSeconds 30.
let gateHome =
  match Environment.GetEnvironmentVariable "SAGEFS_GATE_HOME" with
  | null | "" -> Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.UserProfile, ".local", "share", "sagefs-gate")
  | path -> path
let overridesLog = Path.Combine(gateHome, "overrides.log")
let skipGate = Environment.GetEnvironmentVariable "SAGEFS_SKIP_GATE" = "1"

// ── facts about the world ────────────────────────────────────────────────────

/// `git show <sha>:Directory.Build.props`, or None when git cannot show it (an object this clone lacks).
let propsAt (sha: string) : string option =
  try
    let psi = ProcessStartInfo("git")
    [ "show"; sha + ":Directory.Build.props" ] |> List.iter psi.ArgumentList.Add
    psi.UseShellExecute <- false
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    use p = Process.Start psi
    let out = p.StandardOutput.ReadToEndAsync()
    let err = p.StandardError.ReadToEndAsync()
    match p.WaitForExit gitTimeout && p.ExitCode = 0 with
    | true -> Some out.Result
    | false -> None
  with _ -> None

/// How many release commits the pushed range carries. One push to master is one release: the pipeline
/// publishes the version at the tip, so a range with two release commits in it loses the first one
/// silently. The marker is the commit subject `scripts/ship.fsx` writes (ReleaseRules.releaseSubject), and
/// ReleaseRules.releaseShasIn is the one reader of it, shared with ship's own bump plan.
/// A count of zero when git cannot answer means "nothing to say about the range", not "no releases":
/// the rule below refuses only on a count above one, so an unreadable range never blocks a push on its own.
let releaseCommitsInRange (fromSha: string) (toSha: string) : int =
  try
    let psi = ProcessStartInfo("git")
    [ "log"; "--format=%H %s"; fromSha + ".." + toSha ] |> List.iter psi.ArgumentList.Add
    psi.UseShellExecute <- false
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    use p = Process.Start psi
    let out = p.StandardOutput.ReadToEndAsync()
    let err = p.StandardError.ReadToEndAsync()
    match p.WaitForExit gitTimeout && p.ExitCode = 0 with
    | true -> out.Result |> ReleaseRules.releaseShasIn |> List.length
    | false -> 0
  with _ -> 0

/// The blobs over GitHub's 100 MB limit that the pushed range carries. "git rev-list --objects" names
/// every object the range adds, including blobs a later commit deleted, and "git cat-file --batch-check"
/// sizes them, so this finds the file a push would be refused for rather than the one the tip is missing.
/// An empty list when git cannot answer: the server is the last word, and a broken probe must not block
/// a push on its own.
let oversizedBlobsInRange (fromSha: string) (toSha: string) : ReleaseRules.OversizedBlob list =
  try
    let psiList = ProcessStartInfo("git")
    [ "rev-list"; "--objects"; fromSha + ".." + toSha ] |> List.iter psiList.ArgumentList.Add
    psiList.UseShellExecute <- false
    psiList.RedirectStandardOutput <- true
    psiList.RedirectStandardError <- true
    use listProc = Process.Start psiList
    let objects = listProc.StandardOutput.ReadToEndAsync()
    let listErr = listProc.StandardError.ReadToEndAsync()
    match listProc.WaitForExit gitTimeout && listProc.ExitCode = 0 with
    | false -> []
    | true ->
      let psiCheck = ProcessStartInfo("git")
      [ "cat-file"; "--batch-check=%(objecttype) %(objectsize) %(rest)" ] |> List.iter psiCheck.ArgumentList.Add
      psiCheck.UseShellExecute <- false
      psiCheck.RedirectStandardInput <- true
      psiCheck.RedirectStandardOutput <- true
      psiCheck.RedirectStandardError <- true
      use checkProc = Process.Start psiCheck
      // Read before writing: the object list is longer than a pipe buffer, so the child fills stdout while
      // the parent is still writing stdin and both wait forever.
      let sized = checkProc.StandardOutput.ReadToEndAsync()
      let checkErr = checkProc.StandardError.ReadToEndAsync()
      checkProc.StandardInput.Write objects.Result
      checkProc.StandardInput.Close()
      match checkProc.WaitForExit gitTimeout && checkProc.ExitCode = 0 with
      | false -> []
      | true ->
        sized.Result.Replace("\r\n", "\n").Split('\n')
        |> Array.choose (fun line ->
          match line.Split(' ') with
          | [| "blob"; bytes; path |] when path <> "" ->
            match Int64.TryParse bytes with
            | true, size when size > ReleaseRules.githubBlobLimitBytes ->
              Some({ ReleaseRules.Path = path; ReleaseRules.Bytes = size })
            | _ -> None
          | _ -> None)
        |> Array.sortByDescending (fun blob -> blob.Bytes)
        |> List.ofArray
  with _ -> []

/// The paths the pushed range changes, by merge-base diff. None when git cannot answer: judgePush then
/// fails closed and requires the version raise, so a broken probe never waives a release on its own.
let changedPathsInRange (fromSha: string) (toSha: string) : string list option =
  try
    let psi = ProcessStartInfo("git")
    [ "diff"; "--name-only"; fromSha + "..." + toSha ] |> List.iter psi.ArgumentList.Add
    psi.UseShellExecute <- false
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    use p = Process.Start psi
    let out = p.StandardOutput.ReadToEndAsync()
    let err = p.StandardError.ReadToEndAsync()
    match p.WaitForExit gitTimeout && p.ExitCode = 0 with
    | true ->
      Some(
        out.Result.Replace("\r\n", "\n").Split('\n')
        |> Array.filter (fun line -> line.Trim() <> "")
        |> Array.map (fun line -> line.Trim())
        |> List.ofArray)
    | false -> None
  with _ -> None

let facts : ReleaseRules.PushFacts =
  { VersionAt = fun sha -> propsAt sha |> Option.bind ReleaseRules.versionIn
    HasPass = fun sha -> File.Exists(Path.Combine(gateHome, "passed", sha, "ok"))
    SkipGate = skipGate
    ReleaseCountInRange = releaseCommitsInRange
    OversizedBlobsInRange = oversizedBlobsInRange
    ProductPathsChangedInRange = changedPathsInRange }

/// The override is logged, never silent: one line per ungated push, kept next to the gate's own state.
let recordOverride (sha: string) : unit =
  try
    Directory.CreateDirectory gateHome |> ignore
    File.AppendAllText(overridesLog, sprintf "%s skip-gate %s\n" (DateTimeOffset.Now.ToString "yyyy-MM-dd'T'HH:mm:sszzz") sha)
  with _ -> ()

// ── the hook ─────────────────────────────────────────────────────────────────

let pushedRefs : ReleaseRules.PushedRef list =
  Seq.initInfinite (fun _ -> Console.In.ReadLine())
  |> Seq.takeWhile (fun line -> not (isNull line))
  |> Seq.choose ReleaseRules.parsePushLine
  |> List.ofSeq

let verdicts = pushedRefs |> List.map (ReleaseRules.judgePush facts)

for verdict in verdicts do
  ReleaseRules.messagesFor verdict |> List.iter (eprintfn "%s")
  match verdict with
  | ReleaseRules.SkippedGate sha -> recordOverride sha
  | _ -> ()

exit (if List.exists ReleaseRules.refuses verdicts then 1 else 0)
