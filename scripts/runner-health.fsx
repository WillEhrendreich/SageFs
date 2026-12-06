// Is the self-hosted runner in a state where a push to master would actually be published?
//
// A push is only a release when the runner picks the job up. On 2026-12-05 the runner's listener exited cleanly
// and the unit, which restarted only failures, stayed down; nothing in the release path noticed, so a push in that
// window would have queued forever while every local step said everything was fine. This script is the check
// `scripts/ship.fsx` runs before it pushes, and it can be read by hand whenever a release seems to sit still.
//
//   dotnet fsi scripts/runner-health.fsx                 the runner for this checkout's origin
//   dotnet fsi scripts/runner-health.fsx -- --repo o/r   another repository
//   dotnet fsi scripts/runner-health.fsx -- --queued-minutes 10
//
//   dotnet fsi scripts/runner-health.fsx -- --commit <sha>   did a run take this commit yet
//
// Exit 0: a runner with the `sagefs-local` label is online and nothing has been queued longer than the threshold.
// Exit 1: no such runner is online, so nothing pushed now would run.
// Exit 2: the runner is online but a job has been queued past the threshold, which is what a runner that is
//         wedged, out of disk, or pointed at another repository looks like from the outside.
// Exit 3: --commit was given and GitHub has no run for that commit yet, so the push is queued with nothing taking
//         it. `ship` asks this seconds after its push, when the runner died in the window the pre-push check
//         could not see.

open System
open System.Diagnostics
open System.IO
open System.Text.Json

/// The checkout this script lives in, so `gh` answers about the repository being shipped whatever the caller's
/// working directory is.
let repoRoot = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, ".."))

// FSI drops the `--` that separates its own options from the script's: `dotnet fsi x.fsx -- --repo o/r` reaches the
// script as ["x.fsx"; "--repo"; "o/r"]. Keep the separator handling for a host that passes it through, and otherwise
// take everything after the script name, so a documented `-- --flag` invocation is not silently the default.
let argv =
  let raw = Environment.GetCommandLineArgs() |> Array.skip 1
  match raw |> Array.tryFindIndex (fun a -> a = "--") with
  | Some i -> raw |> Array.skip (i + 1)
  | None -> raw |> Array.skip 1

let optionOr (name: string) (fallback: string) =
  argv
  |> Array.tryFindIndex (fun a -> a = name)
  |> Option.bind (fun i -> if i + 1 < argv.Length then Some argv[i + 1] else None)
  |> Option.defaultValue fallback

// An argument list this script did not understand used to read as the default check, so a misspelt flag or a
// `--commit` with no value reported a healthy runner without asking anything. Every token is one of the options
// below, and each one but the help flag takes a value.
let knownOptions = [ "--repo"; "--queued-minutes"; "--recent-hours"; "--commit" ]
let helpFlags = [ "--help"; "-h" ]

let refuseUsage () =
  eprintfn "runner-health: could not read the arguments: %s" (String.concat " " argv)
  eprintfn "  usage: dotnet fsi scripts/runner-health.fsx [-- --repo <owner/name>] [--queued-minutes <n>] [--recent-hours <n>] [--commit <sha>]"
  exit 2

if argv |> Array.exists (fun a -> List.contains a helpFlags) then
  printfn "runner-health: checks the self-hosted runner, and whether a run took a commit."
  printfn "  --repo <owner/name>      another repository (default: this checkout's origin)"
  printfn "  --queued-minutes <n>     how long a queued job may sit before it is red (default 10)"
  printfn "  --recent-hours <n>       the window for the last-job history (default 6)"
  printfn "  --commit <sha>           did a run take this commit; exit 3 when none has started"
  exit 0

let rec checkArguments (index: int) =
  if index < argv.Length then
    let a = argv[index]
    // `--repo --commit` used to read the next flag as the value and then run the default check.
    if List.contains a knownOptions && index + 1 < argv.Length && not (argv[index + 1].StartsWith "--") then checkArguments (index + 2)
    elif List.contains a knownOptions then
      eprintfn "runner-health: %s takes a value and had none" a
      refuseUsage ()
    else
      eprintfn "runner-health: %s is not an option this script knows" a
      refuseUsage ()

checkArguments 0

/// One `gh` call, captured. Anything gh itself fails at is this script's failure to say so, so it carries gh's text.
let gh (args: string list) : Result<string, string> =
  let psi = ProcessStartInfo "gh"
  psi.RedirectStandardOutput <- true
  psi.RedirectStandardError <- true
  psi.UseShellExecute <- false
  psi.WorkingDirectory <- repoRoot
  for a in args do psi.ArgumentList.Add a
  try
    use proc = Process.Start psi
    let err = proc.StandardError.ReadToEndAsync()
    let out = proc.StandardOutput.ReadToEnd()
    proc.WaitForExit()
    let stderr = err.Result
    match proc.ExitCode with
    | 0 -> Result.Ok out
    | code -> Result.Error(sprintf "gh %s exited %d: %s" (String.concat " " args) code (stderr.Trim()))
  with e -> Result.Error(sprintf "could not run gh (%s)" e.Message)

let repository =
  match optionOr "--repo" "" with
  | "" ->
    match gh [ "repo"; "view"; "--json"; "nameWithOwner"; "-q"; ".nameWithOwner" ] with
    | Result.Ok name -> name.Trim()
    | Result.Error e -> eprintfn "runner-health: could not read the repository: %s" e; exit 1
  | name -> name

// The one question a push needs answered seconds later: did a run take this commit? GitHub creates the run object
// from the moment the push lands, whether or not a runner is listening, and leaves it `queued`; that is exactly
// the shape of run 36803869097, which sat queued for two months. An existing run therefore proves nothing about
// publication. Only a run that has started (`in_progress`) or finished (`completed`) says a runner took the commit.
match optionOr "--commit" "" with
| "" -> ()
| requested ->
  // gh's --commit filter compares against head_sha exactly, so a short sha answers "no runs" for a commit that has
  // them. Resolve first, and fail loudly rather than report a queued release for a sha that is not a commit here.
  let sha =
    let psi = ProcessStartInfo "git"
    psi.RedirectStandardOutput <- true
    psi.RedirectStandardError <- true
    psi.UseShellExecute <- false
    psi.WorkingDirectory <- repoRoot
    for a in [ "rev-parse"; "--verify"; requested + "^{commit}" ] do psi.ArgumentList.Add a
    use proc = Process.Start psi
    let text = proc.StandardOutput.ReadToEnd()
    proc.WaitForExit()
    match proc.ExitCode with
    | 0 -> text.Trim()
    | _ -> eprintfn "runner-health: --commit %s is not a commit in %s" requested repoRoot; exit 1
  match gh [ "run"; "list"; "--repo"; repository; "--commit"; sha; "--limit"; "5"; "--json"; "databaseId,workflowName,status,conclusion,url" ] with
  | Result.Error e -> eprintfn "runner-health: could not list the runs for %s: %s" sha e; exit 1
  | Result.Ok json ->
    use doc = JsonDocument.Parse json
    let rows = [ for r in doc.RootElement.EnumerateArray() -> r ]
    let statusOf (r: JsonElement) = r.GetProperty("status").GetString()
    let describeRun (r: JsonElement) =
      let conclusion =
        match r.TryGetProperty "conclusion" with
        | true, c when c.ValueKind = JsonValueKind.String -> c.GetString()
        | _ -> ""
      sprintf "run %d %s: %s%s" (r.GetProperty("databaseId").GetInt64()) (r.GetProperty("workflowName").GetString()) (statusOf r) (if conclusion = "" then "" else " " + conclusion)
    // A cancelled or failed run for this commit is a run nobody will finish: `cancel-in-progress` cancels the older
    // run when a newer push arrives, and a red build publishes nothing. Only `in_progress`, or a `completed` run that
    // succeeded, says a runner took this commit and the version is on its way out.
    let conclusionOf (r: JsonElement) =
      match r.TryGetProperty "conclusion" with
      | true, c when c.ValueKind = JsonValueKind.String -> c.GetString()
      | _ -> ""
    let outcome (r: JsonElement) =
      match statusOf r with
      | "in_progress" -> Some "running"
      | "completed" when conclusionOf r = "success" -> Some "success"
      | "completed" -> Some(if conclusionOf r = "" then "finished" else conclusionOf r)
      | _ -> None
    let queued (rows: JsonElement list) =
      for r in rows do eprintfn "  %s" (describeRun r)
      eprintfn "runner-health: no runner has started a run for %s, so nothing is publishing this version." sha
      eprintfn "      the runner:   systemctl --user status github-runner-sagefs.service"
      eprintfn "      the queue:    gh run list --commit %s" sha
      eprintfn "      a queued run starts on its own once a runner is back; until it does, the version this push carried is not on any feed."
      exit 3
    match rows |> List.tryFind (fun r -> outcome r = Some "running" || outcome r = Some "success") with
    | Some _ ->
      for r in rows do printfn "%s" (describeRun r)
      exit 0
    | None ->
      match rows |> List.tryFind (fun r -> (outcome r).IsSome) with
      | None -> queued rows
      | Some dead ->
        for r in rows do eprintfn "  %s" (describeRun r)
        eprintfn "runner-health: the run for %s finished without publishing it (%s)." sha (defaultArg (outcome dead) "unknown")
        eprintfn "      the run:      %s" (match dead.TryGetProperty "url" with | true, u -> u.GetString() | _ -> "gh run list --commit " + sha)
        eprintfn "      a cancelled run was superseded by a newer push, and a failed one is a red build. Either way this version is not on a feed."
        exit 4

let queuedMinutes = Int32.TryParse(optionOr "--queued-minutes" "10") |> function
  | true, minutes -> minutes
  | false, _ -> 10

let now = DateTimeOffset.UtcNow

let runners =
  match gh [ "api"; sprintf "repos/%s/actions/runners" repository ] with
  | Result.Error e -> eprintfn "runner-health: could not list the runners: %s" e; exit 1
  | Result.Ok json ->
    use doc = JsonDocument.Parse json
    match doc.RootElement.TryGetProperty "runners" with
    | true, list ->
      [ for r in list.EnumerateArray() ->
          let busy =
            match r.TryGetProperty "busy" with
            | true, flag -> flag.GetBoolean()
            | _ -> false
          let labels =
            match r.TryGetProperty "labels" with
            | true, names -> [ for l in names.EnumerateArray() -> l.GetProperty("name").GetString() ]
            | _ -> []
          (r.GetProperty("name").GetString(), r.GetProperty("status").GetString(), busy, labels) ]
    | _ -> []

let ours = runners |> List.filter (fun (_, _, _, labels) -> labels |> List.contains "sagefs-local")
let online = ours |> List.filter (fun (_, status, _, _) -> status = "online")

let queued =
  match gh [ "run"; "list"; "--repo"; repository; "--status"; "queued"; "--limit"; "30"; "--json"; "databaseId,createdAt,workflowName,displayTitle" ] with
  | Result.Error e -> eprintfn "runner-health: could not list queued runs: %s" e; []
  | Result.Ok json ->
    use doc = JsonDocument.Parse json
    [ for r in doc.RootElement.EnumerateArray() ->
        let created = DateTimeOffset.Parse(r.GetProperty("createdAt").GetString())
        (r.GetProperty("workflowName").GetString(), r.GetProperty("displayTitle").GetString(), r.GetProperty("databaseId").GetInt64(), (now - created).TotalMinutes) ]

// A queued run older than a few hours is abandoned, not waiting: this repository has carried one since 2026-10-01.
// Only a recent run past the threshold shows a runner that is up and not taking work.
let recentHours = Int32.TryParse(optionOr "--recent-hours" "6") |> function
  | true, hours -> float hours
  | false, _ -> 6.
let stuck = queued |> List.filter (fun (_, _, _, minutes) -> minutes > float queuedMinutes && minutes <= recentHours * 60.)
let abandoned = queued |> List.filter (fun (_, _, _, minutes) -> minutes > recentHours * 60.)

let describe () =
  for (name, status, busy, _) in ours do
    printfn "runner %s: %s%s" name status (match busy with true -> ", busy" | false -> ", idle")
  match ours.IsEmpty with
  | true -> printfn "runner-health: no runner carries the sagefs-local label on %s" repository
  | false -> ()

describe ()
for (workflow, title, id, minutes) in stuck do
  printfn "queued: %s \"%s\" (run %d) has waited %.0f minutes" workflow title id minutes
for (workflow, title, id, minutes) in abandoned do
  printfn "abandoned: %s \"%s\" (run %d) has been queued %.0f days; it will never run, and it costs nothing now (cancel it with: gh run cancel %d)" workflow title id (minutes / 1440.) id

match online.IsEmpty, stuck, ours.IsEmpty with
| true, _, true ->
  eprintfn "runner-health: no self-hosted runner is registered for %s, so a push would never be built." repository
  eprintfn "      register one (see docs/ with the runner setup), then run this again."
  exit 1
| true, _, false ->
  eprintfn "runner-health: every sagefs-local runner is offline, so a push now would queue forever and never publish."
  eprintfn "      start it: systemctl --user start github-runner-sagefs.service"
  eprintfn "      then:     dotnet fsi scripts/runner-health.fsx"
  exit 1
| false, (_ :: _), _ ->
  eprintfn "runner-health: a sagefs-local runner is online but a job has waited past %d minutes, so it is not taking work:" queuedMinutes
  eprintfn "      check the listener: systemctl --user status github-runner-sagefs.service"
  eprintfn "      and its log:      journalctl --user -u github-runner-sagefs.service -n 50"
  exit 2
| false, [], _ ->
  printfn "runner-health: %s online and taking work; nothing queued past %d minutes" ((online |> List.map (fun (n, _, _, _) -> n)) |> String.concat ", ") queuedMinutes
  exit 0
