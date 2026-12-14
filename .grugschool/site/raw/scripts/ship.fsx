// scripts/ship.fsx [<commit>] [--fresh]   run it as: dotnet fsi scripts/ship.fsx [-- <commit>] [--fresh]
//
// A rerun of a commit whose gate failed does not rerun the tiers that were green (pass records, see
// local-gate.fsx); `--fresh` runs every tier.
//
// A gate for a DIFFERENT commit that is already running is left alone: this ship stops with exit 65 and a message
// naming that gate's commit and pid. `--supersede` stops that gate and gates this commit instead.
//
// Bump the version, gate that commit on this machine, then push exactly it to master.
//
// Pushes the GATED sha, never a moving HEAD: other agents may commit while
// the gate runs, and their commits were not gated. Publish follows from the
// self-hosted "main build" job, which promotes this gate's release bundle.
//
// The bump lives here, not in a commit hook, so an ordinary commit never
// touches Directory.Build.props and parallel worktrees never collide on it.
// One push to master is one release, so one ship is one bump. A failed gate leaves its bump commit on master,
// and a plain rerun after the fix looks at the release commits in origin/master..HEAD first
// (ReleaseRules.planBump): none, it bumps; exactly one that raises the published version, it keeps that bump
// and gates HEAD; several, it stops before any gate and prints the commands that drop the extra ones.
// Pass a commit to gate and push something that already carries its bump (a commit made elsewhere); the bump
// is skipped then, and the pre-push hook still refuses anything that doesn't raise the version.
//
// Before it bumps anything or calls the gate it builds SageFs.Tests in Release and runs the ratchet lane
// (`SageFs.Tests.dll --ratchets`) on the working tree, which has to be exactly the commit being shipped.

#load "ReleaseRules.fs"

open System
open System.Diagnostics
open System.IO
open System.Text.RegularExpressions

// Every build this script starts (the test build, the pack, the child fsi scripts) is one-shot, and MSBuild node reuse
// made them die with MSB4223 under load. Children inherit this, so recovery never depends on remembering a shell variable.
Environment.SetEnvironmentVariable("MSBUILDDISABLENODEREUSE", "1")

// ---- running things ------------------------------------------------------------------------------------

/// What a finished process left behind.
type Outcome = { Code: int; Output: string }

let private start (cwd: string) (exe: string) (args: string list) (capture: bool) : Outcome =
  let psi = ProcessStartInfo(exe)
  args |> List.iter psi.ArgumentList.Add
  psi.WorkingDirectory <- cwd
  psi.UseShellExecute <- false
  psi.RedirectStandardOutput <- capture
  psi.RedirectStandardError <- capture
  use p = Process.Start psi
  match capture with
  | false ->
    p.WaitForExit()
    { Code = p.ExitCode; Output = "" }
  | true ->
    let stdout = p.StandardOutput.ReadToEndAsync()
    let stderr = p.StandardError.ReadToEndAsync()
    p.WaitForExit()
    { Code = p.ExitCode; Output = stdout.Result + stderr.Result }

/// Stop the ship with a reason, the way `set -e` plus an echo to stderr did.
let private die (lines: string list) : 'a =
  lines |> List.iter (eprintfn "%s")
  exit 1

// Locate the repo at RUNTIME, walking up from this script's own location until we
// find the solution file. A build-time constant would bake in the directory the
// script was COMPILED, which is not where it RUNS.
let repoRoot =
  let rec walk (dir: string) (depth: int) : string =
    if depth > 24 then "" else
    let full =
      try
        let f = Path.GetFullPath dir
        let r = Path.GetPathRoot f
        if f = r then f else Path.TrimEndingDirectorySeparator f
      with _ -> dir
    if File.Exists(Path.Combine(full, "SageFs.slnx")) then full
    else
      let parent = Path.GetDirectoryName full
      if String.IsNullOrEmpty parent || parent = full then ""
      else walk parent (depth + 1)
  // Start from the directory this script lives in, so the walk up finds the repo root at run time
  // rather than a build-time constant naming where it was compiled.
  let start =
    try Path.GetDirectoryName __SOURCE_DIRECTORY__ with _ -> "."
  walk start 0
let repo =
  if repoRoot = "" then die [ "ship: could not locate the SageFs repository (no SageFs.slnx found walking up from this script)." ]
  else repoRoot

/// The scripts directory, from the repo root, so the sibling scripts ship drives are found by name at
/// run time rather than at a directory baked in when this file was compiled.
let scriptsDir = Path.Combine(repo, "scripts")

/// A git command in the repo, output captured and trimmed. Fails the ship when git does.
let private git (args: string list) : string =
  match start repo "git" ("-C" :: repo :: args) true with
  | { Code = 0; Output = text } -> text.Trim()
  | { Output = text } -> die [ sprintf "ship: git %s failed: %s" (String.Join(" ", args)) (text.Trim()) ]

/// A command that talks to the terminal as it runs; a non-zero exit stops the ship.
let private mustRun (what: string) (cwd: string) (exe: string) (args: string list) : unit =
  match (start cwd exe args false).Code with
  | 0 -> ()
  | code -> die [ sprintf "ship: %s failed (exit %d)." what code ]

// ---- the ratchet lane ------------------------------------------------------------------------------------

let private testDll = "SageFs.Tests/bin/Release/net11.0/SageFs.Tests.dll"

/// The failures in a lane's output by name: each `[E]` line, then the message line under it.
let private failuresIn (output: string) : string list =
  let lines = output.Replace("\r\n", "\n").Split('\n')
  [ for i in 0 .. lines.Length - 1 do
      match lines[i].StartsWith "[E] " with
      | false -> ()
      | true ->
        yield lines[i]
        if i + 1 < lines.Length then yield "    " + lines[i + 1] ]

/// The ratchets (line and blocking-call budgets, literal counts, a stale generated page, CI wiring) are pure
/// reads of the tree, so they run here, seconds after one Release build, instead of twenty minutes into the
/// gate. They read the WORKING TREE, so it has to be exactly the commit being shipped: a green run on some
/// other tree proves nothing about it.
let runRatchets (target: string) : unit =
  let head = git [ "rev-parse"; "HEAD" ]
  let tracked = git [ "status"; "--porcelain"; "--untracked-files=no" ]
  match head = target && tracked = "" with
  | false ->
    die
      [ sprintf "ship: the ratchets read the working tree, which must be exactly %s (HEAD, no tracked changes)." (target.Substring(0, 8))
        "      commit or stash the rest, or ship from a clean worktree of that commit." ]
  | true -> ()
  // The ratchets that read only source text (file-size and blocking-call budgets) run first, in seconds, with
  // nothing built: an over-budget file is reported before the Release build, not after it. The compiled lane below
  // reads the same table, so this is the same check run earlier, not a different one.
  printfn "ship: source ratchets, before any build"
  mustRun "the source-only ratchets" repo "dotnet" [ "fsi"; Path.Combine(scriptsDir, "ratchets-source.fsx"); "--"; repo ]
  printfn "ship: building SageFs.Tests (Release), then the ratchets"
  mustRun "the SageFs.Tests build" repo "dotnet" [ "build"; Path.Combine(repo, "SageFs.Tests"); "-c"; "Release"; "--nologo"; "-v"; "minimal" ]
  // From the repo root: three ratchets find the repo by walking up from the working directory.
  // The output is kept so a red run can name the failing ratchets without the lane's other noise.
  let lane = start repo "dotnet" [ testDll; "--ratchets" ] true
  let trustLine = lane.Output.Replace("\r\n", "\n").Split('\n') |> Array.tryFind (fun l -> l.StartsWith "TRUST")
  match lane.Code with
  | 0 -> trustLine |> Option.iter (printfn "%s")
  | _ ->
    let failures = failuresIn lane.Output
    die
      ([ "ship: a ratchet is red; nothing was bumped or gated. The failing ratchets:" ]
       @ (match failures with
          | [] -> lane.Output.Replace("\r\n", "\n").Split('\n') |> Array.rev |> Array.truncate 40 |> Array.rev |> List.ofArray
          | named -> named)
       @ (trustLine |> Option.toList)
       @ [ sprintf "      reproduce: dotnet %s --ratchets" testDll
           "      a budget that only went DOWN is fixed by adding --tighten to that command." ])

// ---- the ship -------------------------------------------------------------------------------------------

// `--fresh` runs every tier even if the gate has a green record for it from an earlier run of this commit.
let reuse, withSupersede =
  fsi.CommandLineArgs |> Array.skip 1 |> Array.filter (fun a -> a <> "--") |> List.ofArray |> ReleaseRules.splitFresh

// `--supersede` lets this ship stop a gate that is running a different commit. Without it the gate refuses (exit 65)
// and leaves the other gate alone.
let supersede, shipArguments = ReleaseRules.splitSupersede withSupersede

let private given =
  match ReleaseRules.parseShipArgs shipArguments with
  | ReleaseRules.ShipGate commit -> commit
  | ReleaseRules.ShipUsage message -> die [ sprintf "ship: %s" message ]

match reuse with
| ReleaseRules.ForceFresh -> Environment.SetEnvironmentVariable("SAGEFS_FRESH", "1")
| ReleaseRules.AllowReuse -> ()

/// The arguments for `dotnet` to run one of the sibling scripts.
let private fsiScript (name: string) (args: string list) = "fsi" :: Path.Combine(scriptsDir, name) :: args

/// Bump the version (scripts/bump-version.fsx prints it and stages nothing), then commit exactly the files it writes.
/// The version is the last line of what the script printed that reads as one: fsi may print its own notes
/// around the script's output, and a note must never become a commit message.
let private bumpAndCommit () : unit =
  let isVersion (line: string) = Regex.IsMatch(line, @"^\d+\.\d+\.\d+$")
  let version =
    match start repo "dotnet" (fsiScript "bump-version.fsx" []) true with
    | { Code = 0; Output = text } ->
      match text.Replace("\r\n", "\n").Split('\n') |> Array.map (fun l -> l.Trim()) |> Array.filter isVersion |> Array.tryLast with
      | Some v -> v
      | None -> die [ sprintf "ship: bump-version printed no version: %s" (text.Trim()) ]
    | { Output = text } -> die [ sprintf "ship: bump-version failed: %s" (text.Trim()) ]
  // VERSION is the plain mirror that tools outside the build read. bump-version.fsx writes it, so it has to ride
  // in this commit: left behind it is a dirty tree the gate does not see and the ratchet it must mirror goes red.
  // The school evidence files ride for the same reason: bump-version.fsx rewrites them with the
  // new version, and a bump commit that left them claiming the old one broke the downstream
  // school pin (0.6.1025 shipped 0.6.1023 evidence).
  git [ "commit"; "--quiet"; "--no-verify"; "-m"; ReleaseRules.releaseSubject version; "--"; "Directory.Build.props"; "sagefs-vscode/package.json"; "VERSION"; ".grugschool/version-evidence.txt"; ".grugschool/source-versions.tsv" ] |> ignore
  printfn "ship: bumped to %s" version

/// What a plain ship does about the version, from the release commits already waiting in origin/master..HEAD.
/// A failed gate leaves its bump commit there; the rule (ReleaseRules.planBump) reuses one and refuses several.
/// The fetch keeps a release somebody else pushed meanwhile out of the range.
let private planTheBump () : ReleaseRules.BumpPlan * string list =
  match (start repo "git" [ "-C"; repo; "fetch"; "--quiet"; "origin"; "master" ] true).Code with
  | 0 -> ()
  | _ -> eprintfn "ship: could not fetch origin/master, so the unpushed range is read against the last fetch."
  let versionAt (rev: string) : ReleaseRules.VersionRead =
    match start repo "git" [ "-C"; repo; "show"; rev + ":Directory.Build.props" ] true with
    | { Code = 0; Output = props } ->
      match ReleaseRules.versionIn props with
      | Some version -> ReleaseRules.Read version
      | None -> ReleaseRules.Unreadable
    | _ -> ReleaseRules.Unreadable
  let waiting = git [ "log"; "--reverse"; "--format=%H %s"; "origin/master..HEAD" ] |> ReleaseRules.releaseShasIn
  (ReleaseRules.planBump waiting versionAt (versionAt "origin/master"), waiting)

/// Whether the tip carries a release commit that is already published. A gate that publishes re-gates the commit its
/// predecessor gated, so the version at the tip is the one origin/master already has: bumping again would put two
/// release commits in one push, and the first is a version that never reached NuGet. The green tiers and pass
/// records are kept, only the tier that was red runs again.
let private regatesTheSameVersion (waiting: string list) : bool =
  let at (rev: string) =
    match start repo "git" [ "-C"; repo; "show"; rev + ":Directory.Build.props" ] true with
    | { Code = 0; Output = props } -> ReleaseRules.versionIn props
    | _ -> None
  match waiting with
  | [] -> false
  | _ -> at "HEAD" <> None && at "HEAD" = at "origin/master"

let private sha : string =
  match given with
  | Some commit ->
    // STEP ratchets given
    let resolved = git [ "rev-parse"; commit + "^{commit}" ]
    runRatchets resolved
    resolved
  | None ->
    // STEP plan: before the roadmap refresh, the ratchets or any gate, so a stack is refused in seconds.
    let plan, waiting = planTheBump ()
    let said = ReleaseRules.bumpPlanMessages plan
    match plan with
    | ReleaseRules.BumpAnew
    | ReleaseRules.ReuseBump _ -> said |> List.iter (printfn "%s")
    | ReleaseRules.RefuseStacked _
    | ReleaseRules.RefuseNotRaised _
    | ReleaseRules.RefuseUnreadable _ -> die said
    match git [ "status"; "--porcelain"; "--"; "Directory.Build.props"; "sagefs-vscode/package.json"; "VERSION" ] with
    | "" -> ()
    | _ ->
      die
        [ "ship: Directory.Build.props, sagefs-vscode/package.json or VERSION has uncommitted changes."
          "      commit or revert them first, so the bump lands on a clean version." ]
    // The roadmap page moves items to Built when their landmark is in the tree, so a ship refreshes it.
    // RoadmapDocTests (a ratchet) fails on a stale page, which is why it is regenerated here and committed
    // BEFORE the ratchets run: the page a ship refreshes is not a failure of the commit being shipped.
    mustRun "the roadmap refresh" repo "dotnet" [ "fsi"; Path.Combine(scriptsDir, "gen-roadmap.fsx") ]
    match git [ "status"; "--porcelain"; "--"; "docs/roadmap.md" ] with
    | "" -> ()
    | _ ->
      git [ "commit"; "--quiet"; "--no-verify"; "-m"; "docs(roadmap): refresh the roadmap"; "--"; "docs/roadmap.md" ] |> ignore
      printfn "ship: roadmap refreshed"
    // STEP ratchets head
    runRatchets (git [ "rev-parse"; "HEAD" ])
    // STEP bump
    match plan with
    | ReleaseRules.BumpAnew when regatesTheSameVersion waiting ->
      printfn "ship: re-gating %s, the version the last release attempt bumped and never published" (git [ "rev-parse"; "--short=8"; "HEAD" ])
    | ReleaseRules.BumpAnew -> bumpAndCommit ()
    | ReleaseRules.ReuseBump _ -> ()
    | ReleaseRules.RefuseStacked _
    | ReleaseRules.RefuseNotRaised _
    | ReleaseRules.RefuseUnreadable _ -> die said
    git [ "rev-parse"; "HEAD" ]

// The plugin reaches users commit by commit, so a daemon change that moves the wire contract has to land
// with its plugin change first. This refuses a release the current sagefs.nvim cannot talk to.
mustRun "the plugin compatibility check" repo "dotnet" (fsiScript "sync-nvim-version.fsx" [ "--"; "--compat" ])
mustRun "the plugin impact check" repo "dotnet" (fsiScript "sync-nvim-version.fsx" [ "--"; "--impact"; sha ])

// STEP gate
let gateFailureFile : string =
  let home =
    match Environment.GetEnvironmentVariable "SAGEFS_GATE_HOME" with
    | null | "" -> Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.UserProfile, ".local", "share", "sagefs-gate")
    | path -> path
  Path.Combine(home, "logs", sha.Substring(0, 8) + ".failure.txt")

let private gateArguments =
  [ "--"; sha ]
  @ (match supersede with
     | ReleaseRules.StopOtherCommit -> [ "--supersede" ]
     | ReleaseRules.RefuseOtherCommit -> [])

match (start repo "dotnet" (fsiScript "local-gate.fsx" gateArguments) false).Code with
| 0 -> ()
| 65 ->
  die
    [ "ship: another gate, for a different commit, is running, so this ship stopped before it gated anything; nothing was installed or pushed."
      "      the gate's message above names that gate's commit and pid. Wait for it, stop it yourself, or run ship again with --supersede." ]
| code ->
  die
    [ sprintf "ship: the local gate failed (exit %d); nothing was installed or pushed." code
      (match File.Exists gateFailureFile with
       | true -> sprintf "      the first failure is printed above and kept in %s" gateFailureFile
       | false -> "      no per-case failure was captured; the gate log named above has the reason") ]

// The daemon this machine runs must be the build being shipped: install the nupkg the gate just built and
// restart the daemon on it, and prove the daemon reports that version, before anything is pushed. Open
// sessions on the daemon are dropped on purpose (Will: knocking other agents out so they get the upgraded
// SageFs is always the right call). A version-skewed daemon costs signal, so this is not optional.
mustRun "the local install" repo "dotnet" (fsiScript "install-local.fsx" [ "--"; sha; "--force" ])

// A push only becomes a release if the self-hosted runner picks it up. On 2026-12-05 the runner's listener exited
// cleanly and its unit, which restarted only failures, stayed down eighteen hours; a push in that window would
// have queued forever while every step above this one reported success. Ask first, and refuse rather than push into
// a queue nothing is draining. The gate and the local install are already done at this point, so the commit is
// still the one to push once the runner is back.
match start repo "dotnet" (fsiScript "runner-health.fsx" []) true with
  | { Code = 0; Output = report } -> printfn "%s" (report.TrimEnd())
  | { Code = code; Output = report } ->
    die
      [ report.TrimEnd()
        sprintf "ship: the self-hosted runner cannot take a job (exit %d), so nothing was pushed and no release was queued." code
        "      the commit above is gated and installed on this machine: fix the runner, then run ship again with the same commit." ]

mustRun "the push" repo "git" [ "-C"; repo; "push"; "origin"; sprintf "%s:refs/heads/master" sha ]
let pushedAt = DateTimeOffset.UtcNow
printfn "ship: pushed %s; the self-hosted runner promotes its bundle to publish" (sha.Substring(0, 8))

// The pre-push check saw a runner online. This one asks whether a run actually took the commit, because a runner can
// die in the seconds between the two checks: on 2026-12-05 its listener exited cleanly and nothing in the release path
// noticed. GitHub creates the run object the moment the push lands even when no runner is listening, and leaves it
// queued, so the question is whether a run has STARTED; that takes a few seconds past the push. Ask, look again after
// twenty seconds, then once more after forty-five: a runner that is up takes the job well inside that.
let runFor (what: string) = start repo "dotnet" (fsiScript "runner-health.fsx" [ "--"; "--commit"; what ]) true
let commitCheck =
  match runFor sha with
  | { Code = 3 } ->
    System.Threading.Thread.Sleep(TimeSpan.FromSeconds 20.)
    match runFor sha with
    | { Code = 3 } ->
      System.Threading.Thread.Sleep(TimeSpan.FromSeconds 45.)
      runFor sha
    | other -> other
  | other -> other

match commitCheck with
| { Code = 0; Output = runs } -> printfn "%s" (runs.TrimEnd())
| { Code = 4; Output = report } ->
  die
    [ report.TrimEnd()
      "ship: the push succeeded, and the run for it finished without publishing the version."
      sprintf "      the run:      gh run list --commit %s" sha
      "      nothing below ran; a failed build is a red gate, and a cancelled run was superseded by a newer push." ]
| { Code = 3; Output = report } ->
  die
    [ report.TrimEnd()
      "ship: the push succeeded, but no workflow run has taken it, so nothing is publishing this version."
      "      start the runner: systemctl --user start github-runner-sagefs.service"
      "      the queued run starts by itself once a runner is back, and no step below ran because the release is not out."
      "      the version this push carried stays unpublished; the next push bumps it again." ]
| { Code = code; Output = report } ->
  die
    [ report.TrimEnd()
      sprintf "ship: the push succeeded, and GitHub could not be asked whether a run took the commit (exit %d), so this" code
      "      ship cannot say the version is out. The run list is the source of truth:"
      sprintf "      gh run list --commit %s" sha
      "      nothing below ran; re-run ship once that command answers, and the next push bumps the version again." ]

// sagefs.nvim is part of SageFs and its version always matches the release. This bumps, tests and
// pushes the plugin once the SageFs push has gone through. It never blocks a release: a plugin repo
// that is dirty, off master or red says so and is left alone (see scripts/sync-nvim-version.fsx).
let released =
  match start repo "git" [ "-C"; repo; "show"; sprintf "%s:Directory.Build.props" sha ] true with
  | { Code = 0; Output = props } ->
    let m = Regex.Match(props, "<Version>([^<]+)</Version>")
    match m.Success with
    | true -> m.Groups[1].Value
    | false -> ""
  | _ -> ""

// The one wait after a green publish nobody had measured: push to the version being downloadable from nuget.org's
// flat container. A poller, detached and bounded (it gives up after 15 minutes), appends one line to
// <gate home>/nuget-lag.log. It does not hold the ship up and it changes nothing; it only records the number.
match released with
| "" -> ()
| version ->
  let gateHome = Path.GetDirectoryName(Path.GetDirectoryName gateFailureFile)
  let psi = ProcessStartInfo("dotnet")
  for a in fsiScript "nuget-visible.fsx" [ "SageFs"; version; "--since"; pushedAt.ToString "o"; "--log"; Path.Combine(gateHome, "nuget-lag.log") ] do
    psi.ArgumentList.Add a
  psi.WorkingDirectory <- repo
  psi.UseShellExecute <- false
  // Output is NOT redirected: a pipe closed by the ship's exit would kill the poller before it wrote its line.
  try Process.Start psi |> ignore with _ -> ()

match released with
| "" -> ()
| version ->
  match (start repo "dotnet" (fsiScript "sync-nvim-version.fsx" [ "--"; version ]) false).Code with
  | 0 -> ()
  | _ -> eprintfn "ship: the sagefs.nvim version sync failed; run dotnet fsi scripts/sync-nvim-version.fsx -- %s" version

// Last act: reap any fixture daemon orphaned by ANY stage. The gate sweeps at its own start and end, but the
// packaged-tool smoke and install stages run after it and can leave a `sagefs --no-resume` daemon reparented
// to systemd — one survived 0.6.949 at ~700% CPU for the next gate to inherit. Nothing in a finished ship
// depends on a live fixture daemon, so reaping here is always safe. The same tested predicate decides which
// processes are ours: a no-resume daemon whose parent is systemd or init.
let rec killTree pid =
  match start repo "pgrep" [ "-P"; string pid ] true with
  | { Code = 0; Output = out } ->
    for line in out.Split([| '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries) do
      match Int32.TryParse(line.Trim()) with
      | true, child -> killTree child
      | _ -> ()
  | _ -> ()
  start repo "kill" [ "-TERM"; string pid ] false |> ignore

match start repo "pgrep" [ "-f"; "sagefs --no-resume" ] true with
| { Code = 0; Output = out } ->
  for line in out.Split([| '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries) do
    match Int32.TryParse(line.Trim()) with
    | false, _ -> ()
    | true, pid ->
      let parentName =
        match start repo "ps" [ "-o"; "ppid="; "-p"; string pid ] true with
        | { Code = 0; Output = ppid } ->
          match Int32.TryParse(ppid.Trim()) with
          | true, parent ->
            (match start repo "ps" [ "-o"; "comm="; "-p"; string parent ] true with
             | { Code = 0; Output = name } -> name.Trim()
             | _ -> "")
          | _ -> ""
        | _ -> ""
      match ReleaseRules.isOrphanFixtureDaemon "sagefs --no-resume" parentName with
      | true ->
        printfn "ship: reaped an orphaned fixture daemon (pid %d) left by a stage" pid
        killTree pid
      | false -> ()
| _ -> ()
