---
tier: 1
concepts: daemon-worker-model, worker-per-session, http-sse-client-edge, separate-fsi-host
covers: SageFs/Program.fs, SageFs.Core/SessionManager.fs, SageFs.Host/Program.fs
---

# the daemon owns sessions and workers do the work

## why

SageFs starts one long-running daemon by default. `runDaemon` resolves the connection settings and hands the process to `DaemonMode.run` (SageFs/Program.fs:446#DaemonMode.run). The dashboard, MCP agents and editor integrations are clients of that daemon (SageFs/Program.fs:1199#integrations).

Each session gets a worker subprocess. `SessionManager` supervises those workers through one mailbox, and each managed session carries a spawned worker, a process, a proxy and a worker URL (SageFs.Core/SessionManager.fs:11#ROLE, SageFs.Core/SessionManager.fs:24#WorkerSpawn.SpawnedWorker, SageFs.Core/SessionManager.fs:30#endpoint). When the worker reports its port, the manager installs an HTTP proxy for that session (SageFs.Core/SessionManager.fs:309#HttpWorkerClient.httpProxy).

Clients read through HTTP and SSE without waiting behind every worker mutation. The manager publishes a query snapshot after each command so dashboard and SSE reads stay off the slow write path (SageFs.Core/SessionManager.fs:16#SSE). A slow build belongs to one session worker.

The FSI host is a separate process again. `SageFs.Host.Program` calls itself the minimal FSI host, and the daemon's supervisor spawns it with a session id and HTTP port (SageFs.Host/Program.fs:3#minimal, SageFs.Host/Program.fs:5#Spawned). Its entry point waits for `WorkerMain.run` (SageFs.Host/Program.fs:63#SageFs.Server.WorkerMain.run). User code and interactive state stay isolated from the daemon and from other sessions.

## what breaks

Running every FSI session inside the daemon couples unrelated projects. One broken eval or slow build can disturb the process that serves every client.

Putting session reads inside the supervisor mailbox makes a dashboard wait behind a build. The snapshot exists so reads keep moving while writes serialize.

Treating the daemon as the FSI host removes the process boundary that lets a worker restart without replacing the daemon. It also weakens isolation between sessions.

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

The build widens the entry point to its argument contract. The first argument names the session. The second names the worker's HTTP port. The FSI host runs in that worker process.
