---
tier: 1
class: architectural-interpretation
concepts: daemon-worker-model, worker-per-session, http-sse-client-edge, separate-fsi-host
covers: SageFs/Program.fs, SageFs.Core/SessionManager.fs, SageFs.Host/Program.fs
already: You can tell one long-running process from a child process it spawns. The words daemon, FSI host, MCP and SSE are defined where they first appear below.
learns: This page traces one session from the daemon through the per-session worker to the isolated FSI host, so you can say which process evaluates user code.
tools: proof, grill, quiz-why, demon-watch, claim, oracle, mutation
scene: access
scene-of: session state
scene-writer: worker
scene-reader: dashboard
breadth: subsystem
depth: mechanism
competency: trace one session from the daemon through the worker to the isolated host, and say which process evaluates user code
tests: SageFs.Tests/SessionManagerMailboxSupervisionTests.fs, SageFs.Tests/SessionManagerCqrsTests.fs, SageFs.Tests/IsolatedFsiSessionTests.fs
claims: daemon-entry, daemon-worker-split
---

# the daemon owns sessions and workers do the work

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the daemon owns sessions and workers do the work" data-config="%5B%7B%22title%22%3A%22Daemon%20worker%20model%22%2C%22detail%22%3A%22SageFs%20starts%20one%20long-running%20daemon%20by%20default.%22%7D%2C%7B%22title%22%3A%22Worker%20per%20session%22%2C%22detail%22%3A%22Each%20session%20gets%20a%20worker%20subprocess.%22%7D%2C%7B%22title%22%3A%22Http%20sse%20client%20edge%22%2C%22detail%22%3A%22Clients%20read%20through%20HTTP%20and%20SSE%20without%20waiting%20behind%20every%20worker%20mutation.%22%7D%2C%7B%22title%22%3A%22Separate%20fsi%20host%22%2C%22detail%22%3A%22The%20FSI%20host%20is%20a%20separate%20process%20again.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

The hierarchy in one line: editors, the dashboard and MCP clients talk to the daemon; the daemon holds the session registry and endpoints and spawns one worker per session; each worker launches an isolated FSI host where user code and state live; and the daemon answers clients with HTTP and SSE snapshots of that state.

## why

SageFs starts one long-running daemon by default.

<figure class="thesis-diagram">
  <img src="art/cadence-a-host-id.svg" alt="Dispatch stamps an id onto a pending board; the read loop routes replies by that id and the first HostEnd sweeps the waiting callers.">
  <figcaption>One id routes a reply without making dashboard reads wait behind a worker write.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/session-seam.svg" alt="One IFsiSession port connects a worker to an isolated host; thread.Interrupt is barred and the host ends generation on its own side of the seam.">
  <figcaption>The worker holds the port; the host owns the eval and says when it ends.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`runDaemon` resolves the connection settings and hands the process to `DaemonMode.run` (SageFs/Program.fs:446#DaemonMode.run). The daemon's own help text names the dashboard, MCP agents and editor integrations as its clients (SageFs/Program.fs:1199#integrations). Three words carry the rest of this page: FSI is F# Interactive, the eval host each session runs in; MCP is the tool protocol agents call; SSE is the server-sent events stream the dashboard reads.

Each session gets a worker subprocess. `SessionManager` supervises those workers through one mailbox, and each managed session carries a spawned worker, a process, a proxy and a worker URL (SageFs.Core/SessionManager.fs:11#ROLE, SageFs.Core/SessionManager.fs:24#WorkerSpawn.SpawnedWorker, SageFs.Core/SessionManager.fs:30#endpoint). When the worker reports its port, the manager installs an HTTP proxy for that session (SageFs.Core/SessionManager.fs:309#HttpWorkerClient.httpProxy).

Clients read through HTTP and SSE without waiting behind every worker mutation. The manager publishes a query snapshot after each command so dashboard and SSE reads stay off the slow write path (SageFs.Core/SessionManager.fs:16#SSE). A slow build belongs to one session worker.

The FSI host is a separate process again. `SageFs.Host.Program` calls itself the minimal FSI host, and the daemon's supervisor spawns it with a session id and HTTP port (SageFs.Host/Program.fs:3#minimal, SageFs.Host/Program.fs:5#Spawned). Its entry point waits for `WorkerMain.run` (SageFs.Host/Program.fs:63#SageFs.Server.WorkerMain.run). User code and interactive state stay isolated from the daemon and from other sessions.

Inside the worker, `IsolatedFsiSession` builds the host start options and starts the host, then attaches the session agent to it (SageFs.Core/IsolatedFsiSession.fs:816#ProcessId, SageFs.Core/IsolatedFsiSession.fs:817#attach). The start it calls is `FsiHostClient.start`, and that start launches the host DLL as a child process of the worker, with the muxer options for the project's libraries in front of it (SageFs.Core/FsiHostClient.fs:634#ProcessStartInfo). The worker supervises and relays; the isolated host is the process that runs FSI. The literal trace is `daemon` → `SageFs.Host` worker → isolated `FsiHost`.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Daemon%20worker%20model%22%2C%22detail%22%3A%22Running%20every%20FSI%20session%20inside%20the%20daemon%20couples%20unrelated%20projects.%22%7D%2C%7B%22title%22%3A%22Worker%20per%20session%22%2C%22detail%22%3A%22Putting%20session%20reads%20inside%20the%20supervisor%20mailbox%20makes%20a%20dashboard%20wait%20behind%20a%20build.%22%7D%2C%7B%22title%22%3A%22Separate%20fsi%20host%22%2C%22detail%22%3A%22Treating%20the%20daemon%20as%20the%20FSI%20host%20removes%20the%20process%20boundary%20that%20lets%20a%20worker%20restart%20without%20replacing%20the%20daemon.%22%7D%2C%7B%22title%22%3A%22Separate%20fsi%20host%22%2C%22detail%22%3A%22The%20FSI%20host%20is%20a%20separate%20process%20again.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Running every FSI session inside the daemon couples unrelated projects.

<figure class="thesis-diagram">
  <img src="art/cadence-b-loop-seam.svg" alt="One SageFsMsg enters SageFsUpdate, an Effect parcel reaches EffectDeps, and the cycle stays owned by one session.">
  <figcaption>The update loop keeps one session's message cycle inside its own boundary.</figcaption>
</figure>

<details class="breaks-more">
<summary>more failure modes</summary>

One broken eval or slow build can disturb the process that serves every client.

Putting session reads inside the supervisor mailbox makes a dashboard wait behind a build. The snapshot exists so reads keep moving while writes serialize. {{design:session-manager-snapshot-bypass}}

Treating the daemon as the FSI host removes the process boundary that lets a worker restart without replacing the daemon. It also weakens isolation between sessions.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read this process model before the oracle lesson and before `daemon-port-ownership-ttl`. `sse-snapshot-contract` explains the read stream that sits on the daemon side of this boundary. `core-adoption-version-gate` explains which Core assembly a new worker receives.

## try it

Trace one project session from the command line. `sagefs` enters `runDaemon`. The daemon creates a managed session. `SessionManager` starts a worker and waits for its port. `SageFs.Host.Program` parses the session id and HTTP port, then enters `WorkerMain.run`.

The decisive line is SageFs.Host/Program.fs:5#Spawned.

```proof
grep -n "let main args" SageFs.Host/Program.fs
---
12:let main args =
```

The build widens the entry point to its argument contract. The first argument names the session. The second names the worker's HTTP port. The worker supervises a separate isolated FSI host; user code and interactive state run in that host, one process further out than the worker.

The decisive line for the spawn is SageFs.Core/FsiHostClient.fs:634#ProcessStartInfo.

```proof
grep -n "let psi = ProcessStartInfo" SageFs.Core/FsiHostClient.fs
---
634:    let psi = ProcessStartInfo(options.Dotnet)
```

The build widens that line to the launch: the host client runs `dotnet` with the muxer options for the project's libraries first (SageFs.Core/FsiHostClient.fs:636#HostAdaptation.muxerOptions), then the host DLL, then the settings snapshot arguments (SageFs.Core/FsiHostClient.fs:641#SettingsInForce.current). The host is a child process of the worker, and the worker never evaluates user code itself.

The decisive line for the attach is SageFs.Core/IsolatedFsiSession.fs:816#ProcessId.

```proof
grep -n "Isolated FSI host started" SageFs.Core/IsolatedFsiSession.fs
---
816:            logger.LogInfo(sprintf "  Isolated FSI host started: %s, FSharp.Core %s (pid %d)" host.Runtime host.FSharpCoreVersion host.ProcessId)
```

The build widens that line to the hand-off: the isolated host reports its pid and FSharp.Core version, and `IsolatedFsiSession` attaches the session agent to it. Trace one session end to end: the daemon spawns the `SageFs.Host` worker, the worker launches the isolated host, and the host answers for that one session until it is replaced.

</details>
