// For more information see https://aka.ms/fsharp-console-apps
open System
open System.IO
open System.Text
open System.Reflection
open SageFs
open SageFs.Server

// The first thing this executable does: work out which saved settings apply and what machine it is on, and put both
// in the process's settings snapshot BEFORE anything reads `Timeouts`, which fixes every scaled wait the moment it is
// first read. Nothing is written to the environment: workers get the snapshot as an argument, and a daemon this
// process starts inherits only what a person set. A
// top-level `do` in the last file runs at entry, in order, ahead of every binding below it and ahead of `main`.
// (A first version did this inside `main`, and the daemon's own log said so: "Timeouts were read before the
// machine tier was established". A top-level `do` in an EARLIER file did not run at all: those files initialise
// when something in them is first used. And asking `DaemonState.SageFsDir` for the directory to read the profile
// from fixed the waits at Fast on a slow machine, because DaemonState's static values build an HttpClient from
// `Timeouts`: hence `DataDirChoice.dataDirectory`, a function that touches neither.) Help and version read nothing and wait for nothing, so they skip it,
// and its probe.
do
  let asksForNothing =
    Environment.GetCommandLineArgs()
    |> Array.skip 1
    |> Array.exists (fun a -> a = "--help" || a = "-h" || a = "--version" || a = "-v")
  match asksForNothing with
  | true -> ()
  | false ->
    // What the Settings page saved is resolved against the environment (a person's variable wins), before the tier
    // is worked out (a saved tier is a person's choice, like the variable) and before `Timeouts` is first read.
    // It reads the layer file and nothing else: `SettingsBootstrap` and `EnvBackedSettings` do not touch `Timeouts`.
    let dataDir = DataDirChoice.dataDirectory ()
    let saved = SettingsBootstrap.resolveSaved dataDir
    let forcedTier = SettingsInForce.lookup Environment.GetEnvironmentVariable saved.Snapshot MachineTier.envVar
    let resolution = MachineStartup.establish dataDir forcedTier
    let tierName, tierText = MachineStartup.tierEntry resolution
    match SettingsSnapshot.add tierName tierText saved.Snapshot with
    | Ok snapshot -> SettingsInForce.establish snapshot |> ignore
    | Error why -> eprintfn "sagefs: the machine tier could not be added to the settings snapshot: %A" why

/// Wraps a TextWriter to normalize lone LF to CRLF.
/// Some console modes on Windows cause \n alone to not carriage-return.
/// This wrapper ensures all output uses \r\n.
type NewlineNormalizingWriter(inner: TextWriter) =
  inherit TextWriter()
  let mutable lastCharWasCR = false
  override _.Encoding = inner.Encoding
  override _.FormatProvider = inner.FormatProvider
  override _.NewLine
    with get () = inner.NewLine
    and set v = inner.NewLine <- v
  override _.Write(value: char) =
    match value with
    | '\n' ->
      match lastCharWasCR with
      | false -> inner.Write '\r'
      | true -> ()
      inner.Write '\n'
      lastCharWasCR <- false
    | '\r' ->
      lastCharWasCR <- true
      inner.Write value
    | _ ->
      lastCharWasCR <- false
      inner.Write value
  override _.Write(value: string) =
    match isNull value with
    | true -> ()
    | false ->
      let normalized = value.Replace("\r\n", "\n").Replace("\n", "\r\n")
      inner.Write normalized
  override _.Write(buffer: char[], index: int, count: int) =
    let s = new string(buffer, index, count)
    let normalized = s.Replace("\r\n", "\n").Replace("\n", "\r\n")
    inner.Write normalized
  override _.Flush() = inner.Flush()
  override _.FlushAsync() = inner.FlushAsync()

/// The port the daemon and its clients talk to: the command line first, then the
/// environment, then the port the Settings panel persisted, then the default. The
/// panel's row says it applies on the next daemon restart, and this is where that
/// promise is kept — the persisted value was written and then read by nobody.
/// `DaemonPort` owns the order because the watchdog and the stdio bridge have to
/// reach the same answer, and three places deciding it is three answers.
let resolveMcpPort (args: string array) : int = DaemonPort.resolve (Array.toList args)

/// True when the command line asks for a port that is NOT the configured one, which is
/// what makes an invocation "a port of one's own". A plain `sagefs`, and `sagefs
/// --mcp-port` naming exactly what is configured, both mean the daemon everybody shares;
/// only a flag that names something else starts a daemon of the caller's own. The
/// configured port — environment, panel, default — is the baseline, not the hard default:
/// a `SAGEFS_MCP_PORT` set for the whole machine used to read as "a port of one's own"
/// and made every plain `sagefs` spawn a second daemon beside the running one.
let explicitDaemonInvocationUsesAlternatePort (args: string array) : bool =
  DaemonPort.hasOwnPort (Array.toList args)

let deprecatedClientMessage name =
  sprintf "The '%s' client is deprecated and no longer shipped. Use http://localhost:37750/dashboard." name

let waitForDaemonReady
  (sleep: int -> unit)
  (readOnPort: int -> DaemonInfo option)
  (mcpPort: int)
  =
  let mutable attempts = 0
  let mutable info = None
  let probeMs = int Timeouts.stdioBridgeProbeInterval.TotalMilliseconds
  let maxAttempts = int (Math.Ceiling(Timeouts.daemonStartWait / Timeouts.stdioBridgeProbeInterval))
  while attempts < maxAttempts && Option.isNone info do
    sleep probeMs
    info <- readOnPort mcpPort
    attempts <- attempts + 1
  match info with
  | Some daemon -> Ok daemon
  | None -> Error (SageFsError.DaemonStartFailed (sprintf "Daemon started but did not become ready in %.0fs" Timeouts.daemonStartWait.TotalSeconds))


/// What `sagefs hygiene` was asked to do: show the plan, run its safe part, or put a worktree's work on a branch.
[<RequireQualifiedAccess>]
type HygieneAction =
  | ShowPlan
  | TidySafe
  | Rescue of worktreeName: string

/// CLI command parsed from arguments — replaces if/elif chain with pattern matching.
type CliCommand =
  | ShowHelp
  | ShowVersion
  | Stop
  | Status
  | Check
  | InstallSkill of args: string list
  /// `sagefs setup ...`: the arguments after `setup`.
  | Setup of args: string list
  /// `sagefs member ...`: the arguments after `member`, with `--mcp-port` still among them.
  | Member of args: string list
  /// `sagefs cohort seat ...`: the arguments after `cohort`, with `--mcp-port` still among them.
  | Cohort of args: string list
  /// `sagefs data clear ...`: the arguments after `data`, with `--mcp-port` still among them.
  | Data of args: string list
  /// `sagefs call ...`: the words after `call`, with every flag still among them. A tool's own flags are read against
  /// the tool's input schema, so none of them may be taken for the CLI's here (`-v` is a value as often as a flag).
  | Call of args: string list
  | Sweep of kill: bool
  | Hygiene of HygieneAction * repo: string
  | DeprecatedClient of name: string
  | Daemon of args: string array
  | Jupyter of connectionFile: string
  | Play of ledgerPath: string
  | CohortExport of args: string list
  | Mcp of args: string array
  /// `sagefs uninstall ...`: the arguments after `uninstall`.
  | Uninstall of args: string list
  /// A first word that is not a flag and not a verb `sagefs` knows. It is refused: starting a daemon for a typo leaves a
  /// terminal hanging on a process that never returns.
  | UnknownCommand of word: string
  /// A verb given without an argument it cannot do without (`sagefs play` with no ledger).
  | MissingArgument of usage: string

/// The first words `sagefs` knows. Anything else that is not a flag is refused.
[<RequireQualifiedAccess>]
type Verb =
  | Call
  | Stop
  | Status
  | Check
  | InstallSkill
  | Setup
  | Member
  | Cohort
  | Data
  | Sweep
  | Hygiene
  | Play
  | CohortExport
  | Mcp
  | Help
  | Tui
  | Gui
  | Uninstall

module Verb =
  let text (verb: Verb) : string =
    match verb with
    | Verb.Call -> "call"
    | Verb.Stop -> "stop"
    | Verb.Status -> "status"
    | Verb.Check -> "check"
    | Verb.InstallSkill -> "install-skill"
    | Verb.Setup -> "setup"
    | Verb.Member -> "member"
    | Verb.Cohort -> "cohort"
    | Verb.Data -> "data"
    | Verb.Sweep -> "sweep"
    | Verb.Hygiene -> "hygiene"
    | Verb.Play -> "play"
    | Verb.CohortExport -> CohortExportCommand.commandName
    | Verb.Mcp -> "mcp"
    | Verb.Help -> "help"
    | Verb.Tui -> "tui"
    | Verb.Gui -> "gui"
    | Verb.Uninstall -> "uninstall"

  /// Every case, read off the union so a new verb cannot be left out of the refusal's list.
  let all : Verb list =
    Microsoft.FSharp.Reflection.FSharpType.GetUnionCases typeof<Verb>
    |> Array.map (fun case -> Microsoft.FSharp.Reflection.FSharpValue.MakeUnion(case, [||]) :?> Verb)
    |> List.ofArray

  let tryParse (word: string) : Verb option = all |> List.tryFind (fun verb -> text verb = word)

  /// The verbs a person can still use: the deprecated clients are refused with their own message.
  let current : Verb list =
    all |> List.filter (fun verb -> verb <> Verb.Tui && verb <> Verb.Gui)

  /// How many single-character edits a typo may be from a verb and still be offered as it.
  let nearestRadius = 2

  /// The verb a mistyped word most likely meant: one it starts (`install` for `install-skill`), or one at most
  /// `nearestRadius` edits away. Nothing near gets nothing, since a guess would only mislead.
  let nearest (word: string) : Verb option =
    let wanted = word.ToLowerInvariant()
    current
    |> List.map (fun verb ->
      let known = text verb
      let distance =
        match wanted.Length >= 3 && known.StartsWith wanted with
        | true -> 0
        | false -> McpCall.ToolSpec.editDistance { From = wanted; To = known }
      verb, distance)
    |> List.filter (fun (_, distance) -> distance <= nearestRadius)
    |> List.sortBy snd
    |> List.tryHead
    |> Option.map fst

/// The exit code for a command line `sagefs` cannot act on: an unknown word or a missing argument.
let unknownCommandExitCode = 2

/// What `sagefs <word>` says when it does not know the word.
let describeUnknownCommand (word: string) : string =
  let suggestion =
    match Verb.nearest word with
    | Some verb -> sprintf " Did you mean `sagefs %s`?" (Verb.text verb)
    | None -> ""
  let verbs = Verb.current |> List.map Verb.text |> String.concat ", "
  sprintf
    "sagefs: `%s` is not a command.%s\nCommands: %s.\n`sagefs` with no command (or with only flags) starts the daemon. `sagefs --help` shows what each command does."
    word suggestion verbs

module CliCommand =
  let parse (args: string array) =
    let hasFlag flag = args |> Array.exists (fun a -> a = flag)
    let rest () = args |> Array.skip 1 |> List.ofArray
    let first = Array.tryHead args
    match first |> Option.bind Verb.tryParse with
    | Some Verb.Call -> Call(rest ())
    | _ when hasFlag "--help" || hasFlag "-h" -> ShowHelp
    | _ when hasFlag "--version" || hasFlag "-v" -> ShowVersion
    | Some verb ->
      match verb with
      | Verb.Call -> Call(rest ())
      | Verb.Help -> ShowHelp
      | Verb.Stop -> Stop
      | Verb.Status -> Status
      | Verb.Check -> Check
      | Verb.InstallSkill -> InstallSkill(rest ())
      | Verb.Setup -> Setup(rest ())
      | Verb.Member -> Member(rest ())
      | Verb.Cohort -> Cohort(rest ())
      | Verb.Data -> Data(rest ())
      | Verb.Sweep -> Sweep (hasFlag "--kill")
      | Verb.Hygiene ->
        let repo =
          match args |> Array.tryFindIndex (fun a -> a = "--repo") with
          | Some i when i + 1 < args.Length -> args.[i + 1]
          | _ -> ""
        let action =
          match args |> Array.tryFindIndex (fun a -> a = "--rescue") with
          | Some i when i + 1 < args.Length -> HygieneAction.Rescue args.[i + 1]
          | Some _
          | None ->
            match hasFlag "--tidy" with
            | true -> HygieneAction.TidySafe
            | false -> HygieneAction.ShowPlan
        Hygiene (action, repo)
      | Verb.Play ->
        (match args.Length > 1 with
         | true -> Play args.[1]
         | false -> MissingArgument "sagefs play <ledger.jsonl>: name the ledger file to replay.")
      | Verb.CohortExport -> CohortExport (List.ofArray args.[1..])
      | Verb.Mcp -> Mcp args
      | Verb.Tui -> DeprecatedClient "tui"
      | Verb.Gui -> DeprecatedClient "gui"
      | Verb.Uninstall -> Uninstall(rest ())
    | None ->
      match first with
      | Some word when not (word.StartsWith "-") -> UnknownCommand word
      | _ when hasFlag "--jupyter" ->
        let idx = args |> Array.findIndex (fun a -> a = "--jupyter")
        match idx + 1 < args.Length with
        | true -> Jupyter args.[idx + 1]
        | false -> ShowHelp
      | _ -> Daemon args

/// Human guidance for why an unimplemented daemon-startup flag was refused,
/// and what to do instead. This is CLI presentation text, kept separate from
/// `Args.UnimplementedFlag` (SageFs.Core), which only carries the closed set
/// of flags and detects their presence.
let private unimplementedFlagGuidance =
  function
  | Args.UnimplementedFlag.Proj
  | Args.UnimplementedFlag.Sln ->
    "The daemon no longer loads a project at startup — it always starts bare. Start `sagefs`, then create a session for your project from your editor, an MCP client, or the dashboard (http://localhost:37750/dashboard)."
  | Args.UnimplementedFlag.NoWatch ->
    "File watching has no daemon-startup or session-creation control today — every worker is spawned with watching on, and no client (MCP, dashboard, editors) can request otherwise yet. This flag is accepted for recognition but does nothing."

/// `sagefs <unimplemented flags>` must refuse rather than silently start a
/// daemon that ignored what was asked of it. Pure decision over the raw args:
/// which unimplemented flags (if any) block startup, paired with the message
/// to show for each.
let unimplementedFlagRejection (args: string array) : (Args.UnimplementedFlag * string) list =
  Args.UnimplementedFlag.detectAll (Array.toList args)
  |> List.map (fun f -> f, unimplementedFlagGuidance f)

/// Ownership rule 2 (multi-agent vision §3.1/§10 item 2): resolve
/// `--owner-pid`/`--owner-start`/`--ttl` off the raw args, applying the
/// nested-checkout default (a daemon started inside another checkout, with
/// neither flag, defaults to a 30-minute TTL rather than running forever
/// unowned) and logging loudly when that default kicks in. A flag that is
/// present and wrong is an `Error`, so the daemon is refused at start rather
/// than running unowned.
let resolveOwnership
  (args: string array)
  (cwd: string)
  : Result<DaemonOwnership.Ownership, DaemonOwnership.OwnershipArgError list> =
  DaemonOwnership.Ownership.parse (Array.toList args)
  |> Result.map (fun parsed ->
    let nested = DaemonOwnership.isNestedCheckout SageFs.FileWatcher.hasCheckoutMarker cwd
    let effective = DaemonOwnership.applyNestedCheckoutDefault nested parsed
    match effective with
    | DaemonOwnership.Ownership.ExpiresAfter (ttl, DaemonOwnership.TtlSource.NestedCheckoutDefault) ->
      eprintfn "sagefs: started inside a nested checkout (%s) with no --owner-pid or --ttl — defaulting to --ttl %s so it self-terminates if abandoned"
        cwd (string ttl)
    | DaemonOwnership.Ownership.Unowned
    | DaemonOwnership.Ownership.OwnedByPid _
    | DaemonOwnership.Ownership.ExpiresAfter (_, DaemonOwnership.TtlSource.Explicit)
    | DaemonOwnership.Ownership.OwnedAndExpiring _ -> ()
    effective)

/// What `sagefs` says when an ownership flag is wrong, one line per problem. The daemon is not
/// started: these flags exist to stop leaked daemons.
let describeOwnershipRefusal (errors: DaemonOwnership.OwnershipArgError list) : string =
  errors
  |> List.map (fun error -> "sagefs: " + DaemonOwnership.OwnershipArgError.describe error)
  |> String.concat Environment.NewLine

/// The exit code for a daemon that was refused at start, before it bound anything.
let startupRefusedExitCode = 2

/// Whether starting a daemon on `mcpPort` is allowed given the ownership
/// flags it was given. Refused, not allowed.
[<RequireQualifiedAccess>]
type CustomPortOwnershipDecision =
  | Allowed
  | Refused of message: string

/// A daemon on a port other than the default is, by construction, somebody's
/// temporary daemon: a test harness, an agent's throwaway session, a demo
/// runner. The user's own long-lived daemon always runs on the default
/// port — that one is never gated, no matter what. Everything else has to
/// say who owns it (`--owner-pid`, so it dies with its spawner) or when it
/// should give up (`--ttl`, so an abandoned one self-terminates); this
/// closes the incident where a custom-port test daemon outlived the agent
/// that started it and nobody noticed until it had eaten hours of memory.
let decideCustomPortOwnership
  (defaultMcpPort: int)
  (mcpPort: int)
  (ownership: DaemonOwnership.Ownership)
  : CustomPortOwnershipDecision =
  match mcpPort = defaultMcpPort, ownership with
  | true, _ -> CustomPortOwnershipDecision.Allowed
  | false, DaemonOwnership.Ownership.Unowned ->
    CustomPortOwnershipDecision.Refused
      (sprintf "sagefs: --mcp-port %d needs --owner-pid <pid> or --ttl <duration> — a daemon on a non-default port is somebody's temporary daemon, and it has to say who owns it or when to give up." mcpPort)
  | false, DaemonOwnership.Ownership.OwnedByPid _
  | false, DaemonOwnership.Ownership.ExpiresAfter _
  | false, DaemonOwnership.Ownership.OwnedAndExpiring _ -> CustomPortOwnershipDecision.Allowed

/// The one place the process entry point waits for the work its command started to end. `main` has nothing else to
/// do, and nothing else waits on the pool, so holding its thread cannot starve a handler.
let awaitAtEntryPoint (work: System.Threading.Tasks.Task<'a>) : 'a =
  work.GetAwaiter().GetResult()

/// Run daemon mode (default behavior).
let runDaemon (args: string array) =
  // Fail fast on a non-loopback SAGEFS_BIND_HOST before anything binds. The
  // supervised watchdog's child daemon runs this check again.
  match SageFsConfig.BindHost with
  | Error message ->
    eprintfn "%s" message
    startupRefusedExitCode
  | Ok bindHost ->
  let mcpPort = resolveMcpPort args
  let flags = Args.DaemonFlags.parse (Array.toList args)
  // What this daemon was started with, so the Settings page can show the port it bound and the flags in force.
  SettingsBootstrap.recordLaunch mcpPort (Array.toList args)
  match resolveOwnership args Environment.CurrentDirectory with
  | Error errors ->
    eprintfn "%s" (describeOwnershipRefusal errors)
    startupRefusedExitCode
  | Ok ownership ->
  match decideCustomPortOwnership (DaemonPort.configured ()) mcpPort ownership with
  | CustomPortOwnershipDecision.Refused message ->
    eprintfn "%s" message
    startupRefusedExitCode
  | CustomPortOwnershipDecision.Allowed ->
  let isSupervised = args |> Array.exists (fun a -> a = "--supervised")
  match isSupervised with
  | true ->
    let daemonArgs =
      args
      |> Array.filter (fun a -> a <> "--supervised")
      |> Array.toList
    use cts = new System.Threading.CancellationTokenSource()
    Console.CancelKeyPress.Add(fun e ->
      e.Cancel <- true
      cts.Cancel())
    // The daemon below the watchdog has the same owner and exits when it dies. The watchdog has to end with it: left
    // running it sees a daemon that "crashed" and starts another for an owner that is gone, again and again (seven
    // restarts in seven minutes when measured), and nothing on the machine says whose they are.
    match DaemonOwnership.Ownership.monitoredOwner ownership with
    | Some owner ->
      Async.Start(
        OwnerMonitor.run OwnerMonitor.getProcessById owner cts (fun message -> eprintfn "[watchdog] %s" message),
        cts.Token)
    | None -> ()
    // `main` is the process entry point: it has to wait for the daemon to end, and nothing else is waiting on the pool.
    WatchdogRunner.run
      SageFs.Watchdog.defaultConfig
      daemonArgs
      Environment.CurrentDirectory
      cts.Token
    |> awaitAtEntryPoint
    |> WatchdogRunner.WatchdogEnd.exitCode
  | false ->
    // The same entry-point wait, for the daemon itself.
    DaemonMode.run bindHost mcpPort flags ownership
    |> awaitAtEntryPoint
    0

/// `sagefs sweep [--kill]` — reap daemons whose recorded owner is gone.
/// Read-only by default (report only); `--kill` also terminates the
/// process and removes its stale daemon-info/registry entry. Never matches
/// by process name or PPID — only by the owner (pid, startTime) recorded
/// in the daemon's own info file.
let sweepCommand (kill: bool) =
  let isOwnerAlive (pid: int) (startTicks: int64 option) =
    OwnerMonitor.isAlive OwnerMonitor.getProcessById { Pid = pid; StartTimeTicks = startTicks }
  let realDir = DaemonOwnership.realHomeSageFsDir ()
  let results = DaemonOwnership.sweep isOwnerAlive realDir
  match results with
  | [] ->
    printfn "sweep: no known daemons under %s" realDir
    0
  | _ ->
    let mutable reaped = 0
    for (registryPath, info, verdict) in results do
      match verdict with
      | DaemonOwnership.SweepVerdict.Leave reason ->
        printfn "sweep: leave  pid=%d (%s)" info.Pid reason
      | DaemonOwnership.SweepVerdict.Reap reason ->
        reaped <- reaped + 1
        match kill with
        | false ->
          printfn "sweep: reapable pid=%d (%s) — re-run with --kill to reap it" info.Pid reason
        | true ->
          let killOutcome =
            try
              let proc = System.Diagnostics.Process.GetProcessById(info.Pid)
              match proc.HasExited with
              | true -> "already exited"
              | false ->
                // The whole tree: the daemon's FSI host workers are its children, and a daemon-only kill orphans them.
                proc.Kill(entireProcessTree = true)
                "killed"
            with ex -> sprintf "could not kill: %s" ex.Message
          DaemonOwnership.DaemonInfoFile.delete info.DataDir
          try
            match String.Equals(Path.GetFullPath info.DataDir, Path.GetFullPath realDir, StringComparison.OrdinalIgnoreCase) with
            | true -> ()
            | false -> DaemonOwnership.unregisterSpawned realDir info.Pid
          with _ -> ()
          // The registry entry might be the primary daemon-info.json itself
          // (already handled by `delete info.DataDir` above) or a spawned
          // registration file — remove whichever path this verdict came from.
          try
            match File.Exists registryPath with
            | true -> File.Delete registryPath
            | false -> ()
          with _ -> ()
          printfn "sweep: reaped pid=%d (%s, %s)" info.Pid reason killOutcome
    match kill, reaped with
    | false, 0 -> printfn "sweep: nothing reapable"
    | _ -> ()
    0

/// What the running daemon knows that hygiene cannot read off the disk: its sessions as (id, working directory), and the
/// checkouts a cohort holds as (path, who). A daemon that did not answer is `DidNotAnswer`, which is not "holds nothing": a tidy
/// run on it could remove a checkout the cohort holds.
let private fetchDaemonFacts (info: DaemonInfo) : System.Threading.Tasks.Task<HygieneService.DaemonFacts> =
  task {
    try
      use client = new System.Net.Http.HttpClient(Timeout = Timeouts.daemonSessionsProbe)
      let! resp = client.GetAsync(sprintf "http://localhost:%d/api/sessions" info.Port)
      match resp.IsSuccessStatusCode with
      | false -> return HygieneService.DaemonFacts.DidNotAnswer(sprintf "it answered HTTP %d" (int resp.StatusCode))
      | true ->
        let! body = resp.Content.ReadAsStringAsync()
        return HygieneService.parseSessionsReply body
    with
    | :? System.Net.Http.HttpRequestException as ex -> return HygieneService.DaemonFacts.DidNotAnswer ex.Message
    | :? System.Threading.Tasks.TaskCanceledException -> return HygieneService.DaemonFacts.DidNotAnswer "it did not answer in time"
  }

/// `sagefs hygiene --rescue <name>`: the work of one worktree on `rescue/<name>`, rebased on the base, and what the base
/// already has of it.
let private rescueCommand (repo: string) (name: string) : System.Threading.Tasks.Task<int> =
  task {
    let ctx : HygieneRescue.RescueContext =
      { Git = HygieneGather.runGit
        GitEnv = HygieneGather.runGitEnv
        Repo = repo
        ScratchDir = Path.GetTempPath() }
    let! result = HygieneRescue.rescue ctx name
    printfn "%s" (HygieneRescue.describe result)
    match result with
    | HygieneRescue.RescueResult.Rescued _ -> return 0
    | HygieneRescue.RescueResult.NoSuchWorktree _
    | HygieneRescue.RescueResult.CouldNotRescue _ -> return 1
  }

/// `sagefs hygiene [--tidy | --rescue NAME] [--repo PATH]` — what agents left behind, as a dry-run plan. `--tidy` runs only the
/// safe part, for the plan it just printed, and every step looks at its target again before it acts. `--rescue` makes a branch
/// of one worktree's work.
let hygieneCommand (action: HygieneAction) (repoArg: string) (mcpPort: int) : System.Threading.Tasks.Task<int> =
  task {
    let start = match repoArg with | "" -> Environment.CurrentDirectory | given -> Path.GetFullPath given
    match HygieneService.mainRepoOf start with
    | None ->
      eprintfn "hygiene: %s is not inside a git checkout. Run it from the repository, or pass --repo PATH." start
      return 1
    | Some repo ->
      match action with
      | HygieneAction.Rescue name -> return! rescueCommand repo name
      | HygieneAction.ShowPlan
      | HygieneAction.TidySafe ->
        let loc = HygieneService.locationsFor repo
        let daemon = DaemonState.readOnPort mcpPort
        let! facts =
          match daemon with
          | Some info -> fetchDaemonFacts info
          | None -> System.Threading.Tasks.Task.FromResult HygieneService.DaemonFacts.NoDaemon
        let sessions, cohortHeld =
          match facts with
          | HygieneService.DaemonFacts.Answered(sessions, held) -> sessions, held
          | HygieneService.DaemonFacts.NoDaemon
          | HygieneService.DaemonFacts.DidNotAnswer _ -> [], []
        let owners = HygieneService.OwnerLedger.read loc.DataDir
        let connection = match daemon with | Some _ -> (fun (_: string) -> true) | None -> (fun (_: string) -> false)
        // This process has no capability table: what the daemon says a cohort holds is what counts here.
        let live () = { HygieneService.liveFactsOf sessions owners connection with CohortHeld = cohortHeld }
        let! snapshot = HygieneService.take loc (live ())
        printfn "%s" (WorkspaceHygieneRender.renderPlan snapshot.Leftovers snapshot.Plan)
        match SalvageRefs.describe DateTime.UtcNow snapshot.Salvage with
        | Some line -> printfn "\n%s" line
        | None -> ()
        match facts with
        | HygieneService.DaemonFacts.DidNotAnswer why ->
          eprintfn "hygiene: the daemon on port %d did not answer (%s), so what it holds is unknown. The plan above does not know the cohort's checkouts." mcpPort why
        | HygieneService.DaemonFacts.Answered _
        | HygieneService.DaemonFacts.NoDaemon -> ()
        match action, facts with
        | HygieneAction.ShowPlan, _
        | HygieneAction.Rescue _, _ -> return 0
        | HygieneAction.TidySafe, HygieneService.DaemonFacts.DidNotAnswer _ ->
          eprintfn "hygiene: nothing was tidied. Run it again once the daemon answers (`sagefs status`), or stop it first."
          return 1
        | HygieneAction.TidySafe, (HygieneService.DaemonFacts.Answered _ | HygieneService.DaemonFacts.NoDaemon) ->
          printfn ""
          match! HygieneService.tidy loc live snapshot.Plan.Id with
          | HygieneService.TidyOutcome.Tidied(report, _) ->
            printfn "%s" (WorkspaceHygieneRender.renderReport report)
            return 0
          | HygieneService.TidyOutcome.NotConfirmed _ ->
            eprintfn "hygiene: the workspace changed while it was being looked at; run it again to see the new plan."
            return 1
  }

type DaemonLaunchDecision =
  | AttachToExistingDaemon of DaemonInfo
  | StartNewDaemon

let decideDaemonLaunch
  (readOnPort: int -> DaemonInfo option)
  (mcpPort: int)
  =
  match readOnPort mcpPort with
  | Some info -> AttachToExistingDaemon info
  | None -> StartNewDaemon

/// Result of the fallback force-kill performed when graceful shutdown fails.
type StopKillResult =
  /// Process was found and terminated.
  | StopKilled
  /// Process is gone (stale PID from a dead daemon's state file).
  | StopProcessGone of message: string
  /// Process exists but could not be killed for another reason.
  | StopKillFailed of message: string

/// The `sagefs stop` command with every daemon interaction injected so exit
/// codes are testable without touching a real daemon:
///   readOnPort     - the HTTP probe (stale-pid / no-daemon / running cases)
///   wedgedPid      - a locally-recorded pid for this port, valid only while
///                    that process is still alive (see DaemonPresence) — the
///                    third state readOnPort alone cannot see: a daemon that
///                    is holding the port but never answers HTTP
///   requestShutdown - graceful HTTP shutdown request
///   killProcess    - fallback force-kill of the recorded PID
///   waitForExit    - whether the daemon's process actually exited after the request
/// A stop that did nothing is NOT success: "No daemon running" and
/// "Daemon was not running (stale PID N)" both exit NON-zero so automation can
/// tell a successful stop from a no-op.
/// Whether the daemon's process exited after a graceful shutdown request.
[<RequireQualifiedAccess>]
type StopWait =
  | Exited
  | StillRunning

/// The exit code for a stop that ended the daemon while something will start a new one: a service unit, a watchdog,
/// or an agent's bridge. Exit 0 would tell a script there is no daemon, and five seconds later there is one.
let stopWillRestartExitCode = 3

let stopCommand
  (readOnPort: int -> DaemonInfo option)
  (wedgedPid: int -> int option)
  (requestShutdown: int -> bool)
  (killProcess: int -> StopKillResult)
  (waitForExit: int -> StopWait)
  (restartersOf: int -> WatchdogRunner.Restarter list)
  (mcpPort: int)
  =
  // `restarters` is read before the stop: what restarts a daemon is read off its process, which is gone afterwards.
  let stopped (restarters: WatchdogRunner.Restarter list) (pid: int) =
    printfn "Daemon stopped (PID %d)" pid
    match restarters with
    | [] -> 0
    | found ->
      printfn "It will come back:"
      for restarter in found do
        printfn "  - %s" (WatchdogRunner.Restarter.describe restarter)
      stopWillRestartExitCode
  let reportKill (restarters: WatchdogRunner.Restarter list) (pid: int) =
    match killProcess pid with
    | StopKilled -> stopped restarters pid
    | StopProcessGone message ->
      eprintfn "Stop daemon error for PID %d: %s" pid message
      printfn "Daemon was not running (stale PID %d)" pid
      1
    | StopKillFailed message ->
      eprintfn "Stop daemon error for PID %d: %s" pid message
      printfn "Daemon was not running (stale PID %d)" pid
      1
  match DaemonPresence.classify (readOnPort mcpPort) (wedgedPid mcpPort) with
  | DaemonPresence.Running info ->
    let restarters = restartersOf info.Pid
    match requestShutdown mcpPort with
    | true ->
      // Accepting the request is not stopping: report success once the process is gone.
      match waitForExit info.Pid with
      | StopWait.Exited -> stopped restarters info.Pid
      | StopWait.StillRunning ->
        eprintfn "Daemon PID %d did not exit after the shutdown request; killing it" info.Pid
        reportKill restarters info.Pid
    | false -> reportKill restarters info.Pid
  | DaemonPresence.Wedged pid ->
    // It never answered HTTP, so a graceful shutdown request would just time
    // out — go straight to the kill this state exists to enable.
    eprintfn "Daemon on port %d is wedged: process %d is holding the port but never answered. Killing it directly." mcpPort pid
    reportKill (restartersOf pid) pid
  | DaemonPresence.NotRunning ->
    printfn "No daemon running"
    1

let private stopKillProcess (pid: int) =
  try
    let proc = System.Diagnostics.Process.GetProcessById(pid)
    if proc.HasExited then
      StopProcessGone (sprintf "process %d has already exited" pid)
    else
      // The whole tree: the daemon's FSI host workers are its children, and a daemon-only kill orphans them.
      proc.Kill(entireProcessTree = true)
      proc.WaitForExit(int Timeouts.stopKillExit.TotalMilliseconds) |> ignore
      StopKilled
  with ex ->
    StopProcessGone ex.Message

/// Waits for the daemon's process to exit after a shutdown request.
let private stopWaitForExit (pid: int) : StopWait =
  try
    use proc = System.Diagnostics.Process.GetProcessById(pid)
    // Room for a normal graceful shutdown (manifest save, stopping workers) before the fallback kill.
    match proc.WaitForExit(int Timeouts.stopGracefulExit.TotalMilliseconds) with
    | true -> StopWait.Exited
    | false -> StopWait.StillRunning
  with
  | :? ArgumentException -> StopWait.Exited
  | :? InvalidOperationException -> StopWait.Exited

/// `sagefs uninstall`: what SageFs left on this machine, and how each piece goes. The plan is pure over what was
/// found; the edge (`uninstallCommand`) finds the pieces and carries out only what a flag asked for. By default it
/// prints, and user data goes only with both `--purge-data` and `--yes`.
module UninstallPlan =
  /// The data folders SageFs writes outside a project.
  [<RequireQualifiedAccess>]
  type DataKind =
    /// `~/.SageFs`: manifests, worker logs, daemon-info, settings, operator.token, the friction and cohort stores.
    | State
    /// The daemon's own log folder.
    | Logs
    /// The config folder (`ApplicationData/SageFs`).
    | Config
    /// The working directory a service runs the daemon in.
    | ServiceWorkingDirectory
    /// The macOS service's console logs.
    | ServiceLogs
    /// `scripts/install-local.fsx`'s state, on a machine that builds SageFs from source.
    | DeveloperInstallState
    /// The release gate's checkouts and records, on a machine that builds SageFs from source.
    | GateState

  module DataKind =
    let describe (kind: DataKind) : string =
      match kind with
      | DataKind.State -> "SageFs state (sessions, settings, tokens, stores)"
      | DataKind.Logs -> "Daemon logs"
      | DataKind.Config -> "SageFs config"
      | DataKind.ServiceWorkingDirectory -> "The service's working directory"
      | DataKind.ServiceLogs -> "The service's console logs"
      | DataKind.DeveloperInstallState -> "install-local.fsx state"
      | DataKind.GateState -> "Release gate state"

  /// One thing SageFs left behind.
  [<RequireQualifiedAccess>]
  type Leftover =
    | Daemon of pid: int
    /// The unit file, then its drop-in folder when it has one.
    | SystemdUnit of paths: string list
    | LaunchdAgent of plist: string
    | AgentSkill of directory: string
    | Data of kind: DataKind * path: string

  type Options = { Stop: bool; RemoveService: bool; PurgeData: bool; Yes: bool }

  /// What the edge does for a step a flag asked for.
  [<RequireQualifiedAccess>]
  type Effect =
    | StopDaemon of pid: int
    | RemoveSystemdUnit of paths: string list
    | RemoveLaunchdAgent of plist: string
    | DeletePath of path: string

  [<RequireQualifiedAccess>]
  type Run =
    | Perform of Effect
    | PrintOnly

  type Step = { What: string; Command: string; Run: Run }

  /// The shell the printed commands are written for.
  [<RequireQualifiedAccess>]
  type Shell =
    | Posix
    | PowerShell

  let toolCommand = "dotnet tool uninstall --global SageFs"

  let parseArgs (args: string list) : Result<Options, string> =
    let rec go (options: Options) (rest: string list) =
      match rest with
      | [] -> Ok options
      | "--stop" :: tail -> go { options with Stop = true } tail
      | "--remove-service" :: tail -> go { options with RemoveService = true } tail
      | "--purge-data" :: tail -> go { options with PurgeData = true } tail
      | "--yes" :: tail -> go { options with Yes = true } tail
      // The daemon to look for is read by the caller.
      | "--mcp-port" :: _ :: tail -> go options tail
      | other :: _ ->
        Error (sprintf "`%s` is not an uninstall flag. The flags are --stop, --remove-service, --purge-data, --yes and --mcp-port." other)
    go { Stop = false; RemoveService = false; PurgeData = false; Yes = false } args

  /// The service goes first (it would start the daemon again), then the daemon, the skill and the data. The tool
  /// itself is last.
  let private rank (leftover: Leftover) : int =
    match leftover with
    | Leftover.SystemdUnit _
    | Leftover.LaunchdAgent _ -> 0
    | Leftover.Daemon _ -> 1
    | Leftover.AgentSkill _ -> 2
    | Leftover.Data _ -> 3

  let private removeCommand (shell: Shell) (path: string) : string =
    match shell with
    | Shell.Posix -> sprintf "rm -rf '%s'" path
    | Shell.PowerShell -> sprintf "Remove-Item -LiteralPath '%s' -Recurse -Force" path

  let plan (options: Options) (shell: Shell) (found: Leftover list) : Step list =
    let purge = options.PurgeData && options.Yes
    let performIf flag effect =
      match flag with
      | true -> Run.Perform effect
      | false -> Run.PrintOnly
    let stepOf leftover =
      match leftover with
      | Leftover.SystemdUnit paths ->
        let quoted = paths |> List.map (sprintf "'%s'") |> String.concat " "
        { What = sprintf "The systemd user unit %s (it restarts the daemon)" (List.head paths)
          Command = sprintf "systemctl --user disable --now sagefs && rm -rf %s && systemctl --user daemon-reload" quoted
          Run = performIf options.RemoveService (Effect.RemoveSystemdUnit paths) }
      | Leftover.LaunchdAgent plist ->
        { What = sprintf "The launchd agent %s (it restarts the daemon)" plist
          Command = sprintf "launchctl bootout gui/$(id -u)/%s; rm -f '%s'" WatchdogRunner.Restarter.launchdLabel plist
          Run = performIf options.RemoveService (Effect.RemoveLaunchdAgent plist) }
      | Leftover.Daemon pid ->
        { What = sprintf "The running daemon (PID %d) and its FSI host workers" pid
          Command = "sagefs stop"
          Run = performIf options.Stop (Effect.StopDaemon pid) }
      | Leftover.AgentSkill dir ->
        { What = sprintf "The sagefs agent skill in %s" dir
          Command = removeCommand shell dir
          Run = performIf purge (Effect.DeletePath dir) }
      | Leftover.Data (kind, path) ->
        { What = sprintf "%s: %s" (DataKind.describe kind) path
          Command = removeCommand shell path
          Run = performIf purge (Effect.DeletePath path) }
    let tool = { What = "The SageFs tool itself (run this last, from outside any SageFs process)"; Command = toolCommand; Run = Run.PrintOnly }
    (found |> List.sortBy rank |> List.map stepOf) @ [ tool ]

  /// The plan as text: each step, and whether it was done here or is the person's to run.
  let render (options: Options) (steps: Step list) : string list =
    let lines =
      steps
      |> List.collect (fun step ->
        let mark =
          match step.Run with
          | Run.Perform _ -> "doing"
          | Run.PrintOnly -> "run"
        [ sprintf "- %s" step.What; sprintf "    %s: %s" mark step.Command ])
    let refusedPurge =
      match options.PurgeData, options.Yes with
      | true, false -> [ "--purge-data deletes your SageFs data only together with --yes, so nothing was deleted." ]
      | _ -> []
    let notes =
      refusedPurge
      @ [ "Projects you opened keep a .SageFs folder (a warmup cache and its .gitignore). Delete those by hand if you want them gone." ]
    [ "SageFs on this machine:" ] @ lines @ [ "" ] @ notes

/// The `sagefs status` command with the daemon lookup and the optional live
/// session count injected — mirrors `stopCommand`'s shape so the "no daemon
/// running" exit code/message is testable without touching a real daemon or
/// a real HTTP call. `fetchSessionCount` returns `None` on any failure to
/// reach the daemon's own `/api/sessions` (matching the original inline
/// try/with, which silently omitted the line rather than failing `status`).
/// What `sagefs status` found, one exit code each, so a script can tell a daemon that is down from one that is up with
/// a failed component or one that holds the port and never answers.
[<RequireQualifiedAccess>]
type StatusOutcome =
  | Healthy
  | NotRunning
  | Degraded
  | Wedged

module StatusOutcome =
  let exitCode (outcome: StatusOutcome) : int =
    match outcome with
    | StatusOutcome.Healthy -> 0
    | StatusOutcome.NotRunning -> 1
    | StatusOutcome.Degraded -> 3
    | StatusOutcome.Wedged -> 4

let statusCommand
  (readOnPort: int -> DaemonInfo option)
  (wedgedPid: int -> int option)
  (fetchSessionCount: DaemonInfo -> int option)
  (mcpPort: int)
  =
  match DaemonPresence.classify (readOnPort mcpPort) (wedgedPid mcpPort) with
  | DaemonPresence.Running info ->
    printfn "SageFs daemon running"
    printfn "  PID:        %d" info.Pid
    printfn "  Port:       %d" info.Port
    printfn "  Started:    %s" (DaemonStart.describe info.StartedAt)
    printfn "  Directory:  %s" info.WorkingDirectory
    printfn "  Version:    %s" info.Version
    printfn "  Dashboard:  http://localhost:%d/dashboard" info.DashboardPort
    printfn "  MCP (SSE):  http://localhost:%d/sse" info.Port
    match fetchSessionCount info with
    | Some count -> printfn "  Sessions:   %d active" count
    | None -> ()
    // Issue #136: read the daemon's own periodic NuGet check (cached under
    // its data dir — no network call from this one-shot CLI invocation) and
    // say so if it's genuinely behind. Silent for current/unknown/opted-out
    // — see UpdateCheck.describe's own doc comment on why.
    UpdateCheckService.evaluateForCli DaemonState.SageFsDir info.Version
    |> UpdateCheck.describe
    |> Option.iter (printfn "\n%s")
    // The daemon process answering this probe is not the same thing as
    // every component it depends on actually working — a dead MCP server
    // or a file watcher that gave up on a session's directory both show up
    // here (see DaemonInfoContract.ComponentFailures), so "running" alone
    // never gets the last word.
    match info.ComponentFailures with
    | [] -> StatusOutcome.exitCode StatusOutcome.Healthy
    | failures ->
      printfn ""
      printfn "  DEGRADED — %d component(s) reporting a failure:" failures.Length
      for f in failures do
        printfn "    - %s" f
      StatusOutcome.exitCode StatusOutcome.Degraded
  | DaemonPresence.Wedged _ as presence ->
    DaemonPresence.unreachableLines mcpPort presence |> List.iter (printfn "%s")
    StatusOutcome.exitCode StatusOutcome.Wedged
  | DaemonPresence.NotRunning as presence ->
    DaemonPresence.unreachableLines mcpPort presence |> List.iter (printfn "%s")
    StatusOutcome.exitCode StatusOutcome.NotRunning

/// The pid a wedged-daemon recovery targets: a daemon-info file recorded
/// locally (written at daemon startup — see `DaemonOwnership.DaemonInfoFile`)
/// that names this exact port, whose process is still alive right now. Read
/// failures and stale records (process already gone) fall back to `None` —
/// a wedged-daemon report is a recovery hint on top of the HTTP probe,
/// never a reason to fail `stop`/`status` outright.
let private wedgedPidFor (mcpPort: int) : int option =
  DaemonOwnership.DaemonInfoFile.tryRead DaemonState.SageFsDir
  |> Option.filter (fun info -> info.McpPort = mcpPort && DaemonState.isProcessAlive info.Pid)
  |> Option.map (fun info -> info.Pid)

/// The real session-count fetch: a real HTTP GET against the daemon's own
/// `/api/sessions`, exactly as the original inline `Status` branch did.
let private fetchSessionCountHttp (info: DaemonInfo) : int option =
  try
    use client = new System.Net.Http.HttpClient(Timeout = Timeouts.daemonSessionsProbe)
    let resp = client.GetAsync(sprintf "http://localhost:%d/api/sessions" info.Port).Result
    match resp.IsSuccessStatusCode with
    | true ->
      let json = resp.Content.ReadAsStringAsync().Result
      let doc = System.Text.Json.JsonDocument.Parse(json)
      let sessions = doc.RootElement.GetProperty("sessions")
      Some (sessions.GetArrayLength())
    | false -> None
  with _ -> None

/// `sagefs --version`: the version, the payload the tool was installed as (the package carries a net10.0 and a net11.0
/// build, and `dotnet tool install` picks one by the SDK it runs under) and the runtime running it. A net10.0 payload
/// cannot load a net11.0 project, and this line is how a person finds out which one they have.
type VersionFacts = { Tool: Version; TargetFrameworkName: string; Runtime: Version }

let versionLine (facts: VersionFacts) : string =
  // ".NETCoreApp,Version=v11.0" is how the runtime names net11.0.
  let payload =
    match facts.TargetFrameworkName with
    | null -> "unknown payload"
    | name ->
      match name.Split("Version=v") with
      | [| _; number |] -> "net" + number
      | _ -> name
  sprintf "SageFs version %O (%s, .NET %O)" facts.Tool payload facts.Runtime

/// The help's Examples section, as the words after `sagefs` and what they do. Kept as data so a test can run each one
/// through the parser and the ownership gate: the help once advertised `--mcp-port 47700`, which the gate refuses.
let helpExamples : (string list * string) list =
  [ [], "Start the bare daemon"
    [ "--mcp-port"; "47700"; "--ttl"; "8h" ], "Start a throwaway daemon on another port (it stops after 8h idle)"
    [ "--supervised" ], "Start with auto-restart"
    [ "--jupyter"; "conn.json" ], "Run as Jupyter kernel"
    [ "status" ], "Show daemon status"
    [ "check" ], "Check environment before first run"
    [ "install-skill"; "[--force]" ], "Install the sagefs agent skill (--dir <folder> for another skills folder)" ]

/// Who will start a new daemon on `mcpPort` once the daemon at a pid is stopped.
let private restartersOn (mcpPort: int) : int -> WatchdogRunner.Restarter list =
  fun pid -> WatchdogRunner.Supervision.restartersOf ({ Port = mcpPort; Pid = pid } : WatchdogRunner.Supervision.Stopping)

/// Runs a program to its end and says whether it succeeded, with its error output when it did not.
let private runToEnd (program: string) (arguments: string list) : Result<unit, string> =
  try
    let psi = System.Diagnostics.ProcessStartInfo(program, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true)
    arguments |> List.iter psi.ArgumentList.Add
    use proc = System.Diagnostics.Process.Start psi
    let errors = proc.StandardError.ReadToEndAsync()
    proc.StandardOutput.ReadToEnd() |> ignore
    proc.WaitForExit()
    match proc.ExitCode with
    | 0 -> Ok ()
    | code -> Error (sprintf "%s %s exited %d: %s" program (String.concat " " arguments) code (errors.Result.Trim()))
  with :? System.ComponentModel.Win32Exception as ex -> Error (sprintf "%s could not run: %s" program ex.Message)

/// Deletes files and folders, saying which one could not go and why.
let private deletePaths (paths: string list) : Result<unit, string> =
  try
    for path in paths do
      match Directory.Exists path with
      | true -> Directory.Delete(path, true)
      | false -> File.Delete path
    Ok ()
  with
  | :? IOException as ex -> Error ex.Message
  | :? UnauthorizedAccessException as ex -> Error ex.Message

/// What SageFs left on this machine, found on disk and in the daemon's port.
let private findLeftovers (mcpPort: int) : UninstallPlan.Leftover list =
  let home = Environment.GetFolderPath Environment.SpecialFolder.UserProfile
  let under (parts: string list) = Path.Combine(Array.ofList (home :: parts))
  let daemon =
    match DaemonPresence.classify (DaemonState.readOnPort mcpPort) (wedgedPidFor mcpPort) with
    | DaemonPresence.Running info -> [ UninstallPlan.Leftover.Daemon info.Pid ]
    | DaemonPresence.Wedged pid -> [ UninstallPlan.Leftover.Daemon pid ]
    | DaemonPresence.NotRunning -> []
  let configHome =
    match Environment.GetEnvironmentVariable "XDG_CONFIG_HOME" with
    | null
    | "" -> under [ ".config" ]
    | set -> set
  let unitFile = Path.Combine(configHome, "systemd", "user", "sagefs.service")
  let systemd =
    match File.Exists unitFile with
    | true -> [ UninstallPlan.Leftover.SystemdUnit(unitFile :: ([ unitFile + ".d" ] |> List.filter Directory.Exists)) ]
    | false -> []
  let plist = under [ "Library"; "LaunchAgents"; WatchdogRunner.Restarter.launchdLabel + ".plist" ]
  let launchd =
    match File.Exists plist with
    | true -> [ UninstallPlan.Leftover.LaunchdAgent plist ]
    | false -> []
  let skillDir = SkillFiles.skillDirectory (SkillFiles.defaultRoot ())
  let skill =
    match Directory.Exists skillDir with
    | true -> [ UninstallPlan.Leftover.AgentSkill skillDir ]
    | false -> []
  let data =
    [ UninstallPlan.DataKind.State, DataDirChoice.dataDirectory ()
      UninstallPlan.DataKind.Logs, DaemonLog.userLogDirectory ()
      UninstallPlan.DataKind.Config, Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.ApplicationData, "SageFs")
      UninstallPlan.DataKind.ServiceWorkingDirectory, under [ ".local"; "state"; "sagefs" ]
      UninstallPlan.DataKind.ServiceWorkingDirectory, under [ "Library"; "Application Support"; "sagefs-daemon" ]
      UninstallPlan.DataKind.ServiceLogs, under [ "Library"; "Logs"; "sagefs" ]
      UninstallPlan.DataKind.DeveloperInstallState, under [ ".local"; "state"; "sagefs-install" ]
      UninstallPlan.DataKind.GateState, under [ ".local"; "share"; "sagefs-gate" ] ]
    |> List.distinctBy (fun (_, path) -> Path.GetFullPath path)
    |> List.filter (fun (_, path) -> Directory.Exists path)
    |> List.map UninstallPlan.Leftover.Data
  systemd @ launchd @ daemon @ skill @ data

/// Carries out one step a flag asked for.
let private performUninstallEffect (mcpPort: int) (effect: UninstallPlan.Effect) : Result<unit, string> =
  match effect with
  | UninstallPlan.Effect.StopDaemon _ ->
    // The same stop as `sagefs stop`: the graceful request first, then the tree kill.
    match
      stopCommand
        DaemonState.readOnPort wedgedPidFor DaemonState.requestShutdown stopKillProcess stopWaitForExit
        (restartersOn mcpPort) mcpPort
      with
    | 0 -> Ok ()
    | code -> Error (sprintf "sagefs stop exited %d" code)
  | UninstallPlan.Effect.RemoveSystemdUnit paths ->
    runToEnd "systemctl" [ "--user"; "disable"; "--now"; "sagefs" ]
    |> Result.bind (fun () -> deletePaths paths)
    |> Result.bind (fun () -> runToEnd "systemctl" [ "--user"; "daemon-reload" ])
  | UninstallPlan.Effect.RemoveLaunchdAgent plist ->
    // `launchctl remove` unloads the agent by label in this user's domain. It fails when the agent is not loaded,
    // which is the state it is meant to reach, so only the plist's removal decides the step.
    match runToEnd "launchctl" [ "remove"; WatchdogRunner.Restarter.launchdLabel ] with
    | Ok ()
    | Error _ -> deletePaths [ plist ]
  | UninstallPlan.Effect.DeletePath path -> deletePaths [ path ]

/// `sagefs uninstall [--stop] [--remove-service] [--purge-data --yes]`.
let uninstallCommand (mcpPort: int) (options: UninstallPlan.Options) : int =
  let shell =
    match OperatingSystem.IsWindows() with
    | true -> UninstallPlan.Shell.PowerShell
    | false -> UninstallPlan.Shell.Posix
  let steps = UninstallPlan.plan options shell (findLeftovers mcpPort)
  UninstallPlan.render options steps |> List.iter (printfn "%s")
  let failures =
    steps
    |> List.choose (fun step ->
      match step.Run with
      | UninstallPlan.Run.Perform effect ->
        match performUninstallEffect mcpPort effect with
        | Ok () ->
          printfn "done: %s" step.What
          None
        | Error why ->
          eprintfn "failed: %s: %s" step.What why
          Some why
      | UninstallPlan.Run.PrintOnly -> None)
  match failures with
  | [] -> 0
  | _ -> 1

[<EntryPoint>]
let main args =
  let command = CliCommand.parse args
  match command with
  | Mcp _ -> () // stdout IS the JSON-RPC protocol stream: no CRLF-normalizing wrapper, ever.
  | _ ->
    // Wrap Console.Out to normalize \n to \r\n on Windows console.
    Console.SetOut(new NewlineNormalizingWriter(Console.Out))

  match command with
  | ShowHelp ->
    printfn "SageFs - F# Interactive daemon with MCP, hot reloading, and live dashboard"
    printfn ""
    printfn "Usage: sagefs [options]                Start daemon (default mode)"
    printfn "       sagefs help                     Show this help (also --help, -h)"
    printfn "       sagefs check                    Check environment before first run"
    printfn "       sagefs install-skill [--force]  Install the sagefs agent skill (~/.claude/skills; --dir <folder>)"
    printfn "       sagefs setup [--client C] [--dir D] [--write]"
    printfn "                                       Register SageFs as a stdio server in Claude Code, VS Code, Cursor and Claude Desktop (C is claude-code, vscode,"
    printfn "                                       cursor or claude-desktop). Prints what it would do; --write merges the entry into the client's config and installs the skill"
    printfn "       sagefs member mint --role <Observer|Analysis|Verifier|Implementer> (--dir D | --session ID) [--scope S] [--ttl MINUTES] [--print-env VAR]"
    printfn "                                       Mint a member token with the operator credential (operator.token); --print-env prints an export line"
    printfn "       sagefs cohort seat [<member id> [--replace <holder id>]] [--dir D]"
    printfn "                                       Fill an empty conductor seat with a present member (operator.token); with --replace, take the seat from a holder whose connection is gone;"
    printfn "                                       with no member id, list who is present and where the seat stands (and whether the holder is silent)"
    printfn "       sagefs data clear [--store friction|cohort|all]"
    printfn "                                       Clear the local stores SageFs keeps (operator.token); a running cohort's ledger is left alone"
    printfn "       sagefs call --list              List the daemon's tools (name and first line of the description)"
    printfn "       sagefs call <tool> [--<parameter> <value> ...] | --json '{...}'"
    printfn "                                       Call one tool and print its answer. Values are typed from the tool's own input schema;"
    printfn "                                       a tool error goes to stderr with exit code 1. --token T or SAGEFS_MEMBER_TOKEN is the member"
    printfn "                                       it calls as (none is anonymous); --port P picks the daemon. Reaches the tools when the client has none."
    printfn "       sagefs --supervised [options]   Start with watchdog auto-restart"
    printfn "       sagefs --jupyter <conn.json>    Run as Jupyter kernel"
    printfn "       sagefs mcp                      Speak MCP over stdio (spawns the daemon if needed)"
    printfn "       sagefs stop                     Stop running daemon (and its FSI host workers)"
    printfn "       sagefs uninstall [--stop] [--remove-service] [--purge-data --yes]"
    printfn "                                       List what SageFs left on this machine and the command that removes each; the flags do"
    printfn "                                       those steps here. Your data goes only with both --purge-data and --yes"
    printfn "       sagefs status                   Show daemon info"
    printfn "       sagefs sweep [--kill]           Reap daemons whose owner process is gone"
    printfn "       sagefs hygiene [--tidy]         Show what agents left behind (worktrees, gate checkouts, caches, temp dirs) as a dry-run plan; --tidy runs only the safe part"
    printfn "       sagefs hygiene --rescue <name>  Put the work of worktree <name> (commits and uncommitted files) on branch rescue/<name>, rebased on the base, and say whether the base already has it"
    printfn "       sagefs play <ledger.jsonl>      Replay a portable cohort ledger file offline"
    printfn "       sagefs %s <out.jsonl>   Write the cohort ledger to a file play can replay (%s <path>, %s <dir>)" CohortExportCommand.commandName (CohortExportCommand.Flag.text CohortExportCommand.Flag.Scope) (CohortExportCommand.Flag.text CohortExportCommand.Flag.DataDir)
    printfn ""
    printfn "Options:"
    printfn "  --version, -v          Show version information"
    printfn "  --help, -h             Show this help message"
    printfn "  --mcp-port PORT        Run on PORT for this run only (default: 37749). A port other than the configured"
    printfn "                         one needs --ttl or --owner-pid; to move your daemon for good, set SAGEFS_MCP_PORT."
    printfn "  --jupyter FILE         Run as Jupyter kernel with given connection file"
    printfn "  --supervised           Run under watchdog supervisor (auto-restart on crash)"
    printfn "  --no-resume            Skip restoring previous sessions on daemon startup"
    printfn "  --prune                Mark all stale sessions as stopped and exit"
    printfn "  --owner-pid PID        Exit when the process at PID exits (fenced by --owner-start"
    printfn "                         when given). For daemons an agent, test, or demo spawns."
    printfn "  --owner-start TICKS    UTC ticks of the owner's own start time, pairs with"
    printfn "                         --owner-pid to close the pid-reuse race."
    printfn "  --ttl DURATION         Self-terminate after DURATION (e.g. 30m, 1h, 90s) with no"
    printfn "                         live sessions and no MCP/SSE clients."
    printfn "                         A value that is not valid (--ttl 30min) stops the daemon at"
    printfn "                         start with exit code 2; it never starts unowned."
    printfn ""
    printfn "  A small number of legacy or not-yet-wired flags are still recognized but"
    printfn "  are refused with an explanation instead of being silently accepted — pass"
    printfn "  one and read the error for what to do instead."
    printfn ""
    printfn "Exit codes:"
    printfn "  sagefs check     0 = no check failed (warnings and notes are listed)   1 = at least one check failed"
    printfn "  sagefs stop      0 = stopped   1 = there was nothing to stop   3 = stopped, but a service, watchdog"
    printfn "                   or agent bridge will start a new one (the output names it and the command that stops it)"
    printfn "  sagefs status    0 = running and healthy   1 = not running   3 = running, a component failed"
    printfn "                   4 = wedged (a process holds the port and never answers)"
    printfn "  a word sagefs does not know, or a missing argument: 2"
    printfn ""
    printfn "Environment Variables:"
    printfn "  SAGEFS_MCP_PORT           The MCP port your daemon and its clients use (the dashboard takes the port after it)"
    printfn "  SAGEFS_BIND_HOST          Loopback bind address: localhost (default), 127.0.0.1 or ::1."
    printfn "                            Non-loopback addresses are refused — SageFs has no authentication."
    printfn ""
    printfn "Daemon:"
    printfn "  SageFs runs as a daemon by default. The daemon provides:"
    printfn "    MCP server      http://localhost:37749/     (Streamable HTTP)"
    printfn "                    http://localhost:37749/sse (SSE for older clients)"
    printfn "    Dashboard       http://localhost:37750/dashboard  (live web UI)"
    printfn "    File watcher    Auto-reload .fs/.fsx changes via #load"
    printfn "    Hot reload      Runtime function redefinition"
    printfn ""
    printfn "  The dashboard, MCP agents, and editor integrations are clients of the daemon."
    printfn "  If a daemon is already running, `sagefs` reports its dashboard URL."
    printfn ""
    printfn "Quick Start:"
    printfn "  1. sagefs check                      Verify your environment (SDK, ports, fsi)"
    printfn "  2. sagefs                            Start the daemon — it starts BARE, with no"
    printfn "                                        project loaded and no session created yet"
    printfn "  3. Open your editor (VS Code or Neovim), or visit the dashboard"
    printfn "  4. Create a session for your project — this is the concrete next step; the"
    printfn "                                        daemon does not do it for you"
    printfn "  5. Edit an F# file and save — live test results appear automatically"
    printfn "  Or visit http://localhost:37750/dashboard in your browser."
    printfn ""
    printfn "Examples:"
    for (words, what) in helpExamples do
      printfn "  %-36s%s" (String.concat " " ("sagefs" :: words)) what
    printfn ""
    0

  | ShowVersion ->
    let assembly = Assembly.GetExecutingAssembly()
    printfn "%s" (versionLine { Tool = assembly.GetName().Version; TargetFrameworkName = AppContext.TargetFrameworkName; Runtime = Environment.Version })
    0

  | Stop ->
    match DaemonPort.argumentProblem "stop" [ "--mcp-port"; "--port"; "--help" ] (args |> Array.skip 1 |> Array.toList) with
    | Some message ->
      eprintfn "%s Nothing was stopped." message
      2
    | None ->
      let mcpPort = resolveMcpPort args
      stopCommand
        DaemonState.readOnPort wedgedPidFor DaemonState.requestShutdown stopKillProcess stopWaitForExit
        (restartersOn mcpPort) mcpPort

  | Status ->
    match DaemonPort.argumentProblem "status" [ "--mcp-port"; "--port"; "--help" ] (args |> Array.skip 1 |> Array.toList) with
    | Some message ->
      eprintfn "%s" message
      2
    | None ->
      let mcpPort = resolveMcpPort args
      statusCommand DaemonState.readOnPort wedgedPidFor fetchSessionCountHttp mcpPort

  | Check ->
    let mcpPort  = resolveMcpPort args
    let dashPort = mcpPort + 1
    let dir      = Environment.CurrentDirectory
    let results  = EnvCheck.runAll dir mcpPort dashPort
    let failures = EnvCheck.print results
    match failures with
    | 0 -> 0
    | _ -> 1

  | InstallSkill skillArgs ->
    SkillInstallCommand.run (SkillInstallCommand.parseArgs skillArgs)

  | Setup setupArgs ->
    match SetupCommand.parseArgs setupArgs with
    | Ok parsed -> SetupCommand.run parsed
    | Error error ->
      eprintfn "sagefs setup: %s" (SetupCommand.describeArgError error)
      1

  | Member memberArgs ->
    // `--mcp-port` names the daemon to ask; the verb's own parser takes only the verb's flags.
    let port = resolveMcpPort (Array.ofList memberArgs)
    let verbArgs =
      memberArgs
      |> List.fold
        (fun (kept, skipNext) arg ->
          match skipNext, arg with
          | true, _ -> kept, false
          | false, "--mcp-port" -> kept, true
          | false, _ -> arg :: kept, false)
        ([], false)
      |> fst
      |> List.rev
    match MemberMintCommand.parseArgs verbArgs with
    | Ok mintArgs -> MemberMintCommand.run port (DataDirChoice.dataDirectory ()) mintArgs |> awaitAtEntryPoint
    | Error refusal ->
      eprintfn "sagefs member: %s" (MemberMintCommand.UsageRefusal.describe refusal)
      eprintfn "%s" MemberMintCommand.usage
      2

  | Cohort cohortArgs ->
    let port = resolveMcpPort (Array.ofList cohortArgs)
    let verbArgs =
      cohortArgs
      |> List.fold
        (fun (kept, skipNext) arg ->
          match skipNext, arg with
          | true, _ -> kept, false
          | false, "--mcp-port" -> kept, true
          | false, _ -> arg :: kept, false)
        ([], false)
      |> fst
      |> List.rev
    match CohortSeatCommand.parseArgs Environment.CurrentDirectory verbArgs with
    | Ok ask -> CohortSeatCommand.run port (DataDirChoice.dataDirectory ()) ask |> awaitAtEntryPoint
    | Error refusal ->
      eprintfn "sagefs cohort: %s" (CohortSeatCommand.UsageRefusal.describe refusal)
      eprintfn "%s" CohortSeatCommand.usage
      2

  | Data dataArgs ->
    let port = resolveMcpPort (Array.ofList dataArgs)
    let verbArgs =
      dataArgs
      |> List.fold
        (fun (kept, skipNext) arg ->
          match skipNext, arg with
          | true, _ -> kept, false
          | false, "--mcp-port" -> kept, true
          | false, _ -> arg :: kept, false)
        ([], false)
      |> fst
      |> List.rev
    match LocalDataCommand.parseArgs verbArgs with
    | Ok ask -> LocalDataCommand.run port (DataDirChoice.dataDirectory ()) ask |> awaitAtEntryPoint
    | Error refusal ->
      eprintfn "sagefs data: %s" (LocalDataCommand.UsageRefusal.describe refusal)
      eprintfn "%s" LocalDataCommand.usage
      2

  | Call callArgs ->
    // A port named by `--port`/`--mcp-port` is read by the command itself; with none, the configured one answers.
    SageFs.Server.McpCallCommand.execute
      (fun port -> DaemonPresence.classify (DaemonState.readOnPort port) (wedgedPidFor port))
      (fun () -> resolveMcpPort [||])
      Environment.GetEnvironmentVariable
      callArgs
      Console.Out
      Console.Error
    |> awaitAtEntryPoint

  | Sweep kill ->
    sweepCommand kill

  | Hygiene(action, repo) ->
    hygieneCommand action repo (resolveMcpPort args) |> awaitAtEntryPoint

  | Mcp mcpArgs ->
    let mcpPort = resolveMcpPort mcpArgs
    // The process entry point waiting for the bridge to end; the bridge is the whole process.
    SageFs.Server.McpStdioBridge.runMcpStdio mcpPort
    |> awaitAtEntryPoint

  | Play ledgerPath ->
    match CohortPlay.runPlay ledgerPath with
    | Ok summary ->
      printfn "%s" summary
      0
    | Error message ->
      eprintfn "sagefs play: %s" message
      1

  | CohortExport exportArgs ->
    match CohortExportCommand.run exportArgs with
    | Ok summary ->
      printfn "%s" summary
      0
    | Error error ->
      eprintfn "sagefs %s: %s" CohortExportCommand.commandName (CohortExportCommand.describe error)
      1

  | DeprecatedClient name ->
    eprintfn "%s" (deprecatedClientMessage name)
    2

  | UnknownCommand word ->
    eprintfn "%s" (describeUnknownCommand word)
    unknownCommandExitCode

  | Uninstall uninstallArgs ->
    match UninstallPlan.parseArgs uninstallArgs with
    | Ok options -> uninstallCommand (resolveMcpPort args) options
    | Error why ->
      eprintfn "sagefs uninstall: %s" why
      unknownCommandExitCode

  | MissingArgument usage ->
    eprintfn "sagefs: %s" usage
    unknownCommandExitCode

  | Jupyter connectionFile ->
    match File.Exists connectionFile with
    | false ->
      eprintfn "Connection file not found: %s" connectionFile
      1
    | true ->
      let json = File.ReadAllText connectionFile
      match JupyterKernel.ConnectionInfo.parse json with
      | Error msg ->
        eprintfn "Invalid connection file: %s" msg
        1
      | Ok connInfo ->
        let mcpPort = resolveMcpPort args
        match DaemonState.readOnPort mcpPort with
        | None ->
          eprintfn "SageFs daemon is not running on port %d." mcpPort
          eprintfn "Start it first with 'sagefs' (or 'sagefs --mcp-port %d' if you passed a custom port), then reconnect the Jupyter kernel." mcpPort
          1
        | Some _ ->
          printfn "SageFs Jupyter kernel starting (transport=%s, ip=%s)" connInfo.Transport connInfo.Ip
          printfn "  Shell:   %d" connInfo.ShellPort
          printfn "  IOPub:   %d" connInfo.IoPubPort
          printfn "  Stdin:   %d" connInfo.StdinPort
          printfn "  Control: %d" connInfo.ControlPort
          printfn "  HB:      %d" connInfo.HbPort
          printfn "  Daemon:  http://localhost:%d (working directory %s)" mcpPort Environment.CurrentDirectory

          // Route EvalCode to the running daemon over the same /exec
          // contract every editor integration already uses
          // (McpServer.fs's mapExecutionRoutes). See JupyterDaemonBridge
          // for session selection and the no-daemon/no-session error paths.
          let httpClient =
            new System.Net.Http.HttpClient(
              BaseAddress = Uri(sprintf "http://localhost:%d" mcpPort),
              Timeout = Timeouts.workerHttpRequest)
          let proxy =
            JupyterDaemonBridge.makeSessionProxy
              (JupyterDaemonBridge.httpPostJson httpClient (ApiPath "/exec"))
              (JupyterDaemonBridge.httpPostJson httpClient (ApiPath "/api/sessions/create"))
              (JupyterDaemonBridge.httpGetJson httpClient (ApiPath "/api/sessions"))
              Environment.CurrentDirectory
              Timeouts.jupyterSessionWarmup
          let exec, complete, isComplete = JupyterKernel.FsiBridge.fromProxy proxy

          use cts = new System.Threading.CancellationTokenSource()
          Console.CancelKeyPress.Add(fun e ->
            e.Cancel <- true
            cts.Cancel())
          printfn "Kernel running. Press Ctrl+C to stop."
          JupyterTransport.run connInfo exec complete isComplete cts.Token
          0

  | Daemon _ ->
    match unimplementedFlagRejection args with
    | (_ :: _) as rejected ->
      for (flag, guidance) in rejected do
        eprintfn "sagefs: %s is accepted for recognition but not implemented — refusing to start." (Args.UnimplementedFlag.text flag)
        eprintfn "  -> %s" guidance
      2
    | [] ->
    let mcpPort = resolveMcpPort args
    let forceDedicatedDaemon = explicitDaemonInvocationUsesAlternatePort args
    match forceDedicatedDaemon, decideDaemonLaunch DaemonState.readOnPort mcpPort with
    | true, _ ->
      runDaemon args
    | false, AttachToExistingDaemon info ->
      printfn "SageFs daemon already running (PID %d, port %d)." info.Pid info.Port
      printfn "Dashboard: http://localhost:%d/dashboard" info.DashboardPort
      0
    | false, StartNewDaemon ->
      runDaemon args
