/// How the worker reaches the agent of the session it drives: what the agent starts from, and a handle on whichever
/// session is active now.
module SageFs.SessionAgent

open SageFs.Features
open SageFs.ProjectLoading
open SageFs.Middleware.ValueReads

/// Rule 2's reflection read mode, as a setting: the values are exactly the
/// modes' names (`ReflectionReadMode.name`), so config, the MCP tool and the
/// dashboard spell it one way. It's read when a hot reload session starts; a
/// running session switches from its Hot Reload panel or with the
/// set_reflection_read_mode MCP tool, without a restart.
let reflectionReadModeSetting : SettingDescriptor =
  let names = ReflectionReadMode.all |> List.map ReflectionReadMode.name
  let enumOf (raw: string) = EnumValue.create names raw |> Result.map VEnum
  { Key = "hotreload.reflectionReadMode"
    Name = "Reflection reads"
    Description =
      ReflectionReadMode.all
      |> List.map (fun mode -> sprintf "%s: %s." (ReflectionReadMode.name mode) (ReflectionReadMode.consequence mode))
      |> String.concat " "
      |> sprintf "How hot reload watches values read through reflection. New sessions start in it; a running one switches from its Hot Reload panel. %s"
    Category = SessionSettings
    Scope = RepoOverridable
    Applicability = RestartRequired
    Default =
      match enumOf (ReflectionReadMode.name ReflectionReadMode.standard) with
      | Result.Ok v -> v
      | Result.Error _ -> failwith "the default reflection read mode must be one of the modes"
    Parse = enumOf
    Render =
      fun v ->
        match v with
        | VEnum e -> EnumValue.value e
        | _ -> ""
    Apply = ignore
    External = NoExternalSource
    Current = InUseReadEachTime }

/// Rule 2's tiering choice, as a setting: RestartRequired because it's an
/// env var the isolated host only reads when the process starts. Read
/// alongside the reflection read mode when a session starts.
let tieredCompilationSetting : SettingDescriptor =
  let names = TieringChoice.all |> List.map TieringChoice.name
  let enumOf (raw: string) = EnumValue.create names raw |> Result.map VEnum
  { Key = "hotreload.tieredCompilation"
    Name = "Tiered compilation while watching"
    Description =
      TieringChoice.all
      |> List.map (fun choice -> sprintf "%s: %s." (TieringChoice.name choice) (TieringChoice.consequence choice))
      |> String.concat " "
      |> sprintf "Whether hot reload turns the runtime's tiered compilation off in the app's process so its reflection watch can't lapse. Applies on the next session start. %s"
    Category = SessionSettings
    Scope = RepoOverridable
    Applicability = RestartRequired
    Default =
      match enumOf (TieringChoice.name TieringChoice.standard) with
      | Result.Ok v -> v
      | Result.Error _ -> failwith "the default tiering choice must be one of the choices"
    Parse = enumOf
    Render =
      fun v ->
        match v with
        | VEnum e -> EnumValue.value e
        | _ -> ""
    Apply = ignore
    External = NoExternalSource
    Current = InUseReadEachTime }

/// The reflection settings a new session starts with, from the config layers
/// at `paths`. A value that doesn't parse falls back to the default and says
/// so in the log: a broken config line must not stop a session starting.
let reflectionSettingsAt (paths: ConfigPaths) : ReflectionReadSettings =
  let mode =
    match SettingsCatalog.resolve paths reflectionReadModeSetting with
    | Result.Ok provenance ->
      match ReflectionReadMode.parse (reflectionReadModeSetting.Render provenance.Effective) with
      | Result.Ok mode -> mode
      | Result.Error _ -> ReflectionReadMode.standard
    | Result.Error why ->
      Utils.Log.warn "[ValueReads] the reflection read mode setting can't be read (%s); using %s" (ConfigError.describe why) (ReflectionReadMode.name ReflectionReadMode.standard)
      ReflectionReadMode.standard
  let tiering =
    match SettingsCatalog.resolve paths tieredCompilationSetting with
    | Result.Ok provenance ->
      match TieringChoice.parse (tieredCompilationSetting.Render provenance.Effective) with
      | Result.Ok choice -> choice
      | Result.Error _ -> TieringChoice.standard
    | Result.Error why ->
      Utils.Log.warn "[ValueReads] the tiered compilation setting can't be read (%s); using %s" (ConfigError.describe why) (TieringChoice.name TieringChoice.standard)
      TieringChoice.standard
  { Mode = mode; HotLoop = HotLoopThreshold.standard; Tiering = tiering }

/// The reflection settings for a session started in `workingDir`.
let reflectionSettingsFor (workingDir: string) : ReflectionReadSettings =
  reflectionSettingsAt { GlobalDir = DaemonState.SageFsDir; Repo = RepoRootAt workingDir }

/// Whether the session's agent injects the browser reload into the app's pages. The same decision the worker makes for
/// its reload strategy (the workflow and the kind of project), plus somewhere for the page's script to connect:
/// `reloadPort` is the worker's HTTP port, and a session outside a worker has none.
let webDevReloadFor (workflow: WorkflowTypes.SessionWorkflow) (kind: WorkflowTypes.ProjectKind) (reloadPort: int option) : HostAgent.WebDevReload =
  let strategy = WorkflowTypes.SessionWorkflow.reloadStrategy workflow kind
  match WorkflowTypes.ReloadStrategy.installsWebDevReload strategy, reloadPort with
  | true, Some port when port > 0 -> HostAgent.WebDevReload.Inject port
  | _ -> HostAgent.WebDevReload.Off

/// What the session's agent starts from, derived from the solution: every project's output is loaded, and dependencies
/// resolve from the projects' outputs, their package directories and the reference assemblies FSI was given. A package can
/// need another one only when it runs (its compile asset is `_._`, as System.Configuration.ConfigurationManager is for
/// Microsoft.Data.SqlClient). It is in no reference, so the runtime assets are named too.
let agentInitOf (sln: Solution) (hotReload: bool) (webDevReload: HostAgent.WebDevReload) (reflection: ReflectionReadSettings) : HostAgent.AgentInit =
  let referenced (options: string list) =
    options
    |> List.filter (fun s -> s.StartsWith("-r:", System.StringComparison.Ordinal) && s.EndsWith(".dll", System.StringComparison.Ordinal))
    |> List.map (fun s -> s.Substring 3)
  { Projects = sln.Projects |> List.map (fun p -> p.TargetPath)
    ResolveFrom =
      sln.Projects
      |> List.collect (fun p ->
        (p.PackageReferences |> List.map (fun pr -> pr.FullPath))
        @ referenced p.OtherOptions
        @ (PackageRuntimeAssets.runtimeAssetsOf p.AllItems |> List.map (fun asset -> asset.Path)))
    // Only hot reload redefines values, so only hot reload pays for watching them.
    ValueReads =
      match hotReload with
      | true -> SageFs.Middleware.ValueReadTracking.ValueReadWatch.WatchValueReads reflection
      | false -> SageFs.Middleware.ValueReadTracking.ValueReadWatch.IgnoreValueReads
    WebDevReload = webDevReload }

/// Reaches the agent of whichever session is active now, without a round-trip through the eval actor. A session that is
/// not active has no agent, and says so.
type SessionAgent =
  { DiscoverLoaded: unit -> HostAgent.AgentReply<HostAgent.Discovery>
    TakeCoverage: unit -> HostAgent.AgentReply<HostAgent.CoverageReading>
    RunTest: LiveTesting.TestCase -> Async<HostAgent.AgentReply<LiveTesting.TestResult>>
    /// Hold one test where it runs, for a debugger.
    DebugBegin: LiveTesting.TestCase -> Async<HostAgent.AgentReply<HostAgent.TestDebug.DebugBegin>>
    /// Release a held test and wait up to the bound for it to finish.
    DebugContinue: HostAgent.TestDebug.DebugTicket -> System.TimeSpan -> Async<HostAgent.AgentReply<HostAgent.TestDebug.DebugProgress>>
    ValueReads: string list -> HostAgent.AgentReply<SageFs.Middleware.ValueReads.ValueEvidence list>
    /// Wait until every probe has been sighted or the bound passes, then say what is known.
    AwaitEntries: int64 list -> System.TimeSpan -> Async<HostAgent.AgentReply<SageFs.Middleware.EntryProbes.EntryReading>>
    ReflectionReads: unit -> HostAgent.AgentReply<ReflectionReadsReport>
    SetReflectionMode: ReflectionReadMode -> HostAgent.AgentReply<ReflectionReadsReport>
    /// The process the user's code runs in, for the profile tool to record.
    HostProcess: unit -> WorkerProtocol.HostProcess }

/// The agent accessors for whichever session `current` returns right now (null when none is active): the caller reads the
/// live session on every call, so a hard reset that swaps the session is followed without re-wiring.
let ofCurrentSession (current: unit -> FsiSession.IFsiSession) : SessionAgent =
  let inactive = HostAgent.AgentUnavailable "the session is not active"
  let withSession (ask: FsiSession.IFsiSession -> 'a) (whenInactive: 'a) : 'a =
    match current () with
    | null -> whenInactive
    | session -> ask session
  { DiscoverLoaded = fun () -> withSession (fun s -> s.DiscoverLoaded()) inactive
    TakeCoverage = fun () -> withSession (fun s -> s.TakeCoverage()) inactive
    RunTest = fun test -> withSession (fun s -> s.RunTest test) (async { return inactive })
    DebugBegin = fun test -> withSession (fun s -> s.DebugBegin test) (async { return inactive })
    DebugContinue = fun ticket park -> withSession (fun s -> s.DebugContinue(ticket, park)) (async { return inactive })
    ValueReads = fun values -> withSession (fun s -> s.ValueReads values) (HostAgent.AgentUnavailable "the session is not active")
    AwaitEntries = fun probes bound -> withSession (fun s -> s.AwaitEntries(probes, bound)) (async { return HostAgent.AgentUnavailable "the session is not active" })
    ReflectionReads = fun () -> withSession (fun s -> s.ReflectionReads()) (HostAgent.AgentUnavailable "the session is not active")
    SetReflectionMode = fun mode -> withSession (fun s -> s.SetReflectionMode mode) (HostAgent.AgentUnavailable "the session is not active")
    HostProcess =
      fun () ->
        withSession
          (fun s ->
            match box s with
            | :? RemoteFsiSession.RemoteFsiSession as remote -> WorkerProtocol.HostProcess.Isolated remote.Host.ProcessId
            | _ -> WorkerProtocol.HostProcess.InWorker)
          WorkerProtocol.HostProcess.NotRunning }
