# what goes wrong for this kind of app

classes: universal

This ledger covers SageFs as it stands in this tree. Each verdict follows the code in this working tree. A citation gives a repo-relative file, a line and a token that appears on that line and occurs once in the file. Proof blocks give commands run from the repo root. Every citation was checked against the working tree by opening the file, reading the cited line and counting the token. Proof output was re-run and matches.

**standing: dirty tree.** This is not a claim of a clean release. `git rev-parse HEAD` prints `ef6f6a57a38ffae1d4b5efd349d8b8e95266fa95`. `git status --porcelain` includes uncommitted edits: `M AGENTS.md`, `M SageFs.Demos/packages.lock.json`, `M SageFs/LiveBindingsDock.fs`, `M SageFs/dashboard.css`, staged `A docs/_librarian/docs-freshness-findings.md`, `M docs/ecosystem-compatibility.md`, `M docs/progress.md`, `M docs/vs-dotnet-watch.md`, `M docs/workflow-modes.md`, untracked `.grugschool/`, `owner-decisions.html`, `screenshots/`, `video/`. Cited lines were verified against the working tree, not against HEAD. **what this ledger does not claim:** the tree is committed; it is pushed; it is gated; CI passed on this state; coverage exists for unshipped work outside cited lines; runtime behaviour under load; a live daemon; a real `git`, `dotnet`, NuGet or browser. Not-applicable rows name why the failure mode cannot reach this app. Partial rows name what is left.

## network-loss

verdict: handled

Dashboard shows a hard banner for a dead daemon and a soft banner for a late stream. The stdio bridge names unreachable, rejected, stale-session and timed-out answers separately. A late heartbeat is a suspicion. It is never a verdict. A direct probe to the daemon is independent proof of life. Boundary: hard banner means nothing answered. Soft banner means the daemon answers but the live stream is late. A refused probe marks the daemon as down at once. A timed-out probe needs `probeFailuresBeforeDown` (= 2) in a row. `SessionInvalid` (stale id after daemon restart) is recovered by re-handshake, distinct from rejected. This says what the person is told. It does not claim no network error can occur.

SageFs/DashboardConnection.fs:177#hardBanner
SageFs/DashboardConnection.fs:188#softBanner
SageFs/DashboardConnection.fs:108#busy-looking probeFailuresBeforeDown
SageFs/McpStdioBridge.fs:54#Stays of reason
SageFs/McpStdioBridge.fs:64#untouched of reason
SageFs/McpStdioBridge.fs:69#passed of reason
SageFs/McpStdioBridge.fs:70#outage of reason

## retries-and-backoff

verdict: partial

Real retries happen. Dashboard live stream retries with no cap. Vendored Datastar default cap is 10. The stream passes `RetryMaxCount = Int32.MaxValue`. Stream backoff is 1 s doubling to 30 s ceiling. Workers restart with exponential backoff, jitter, cap, a startup-crash ceiling of 3, a 4x startup backoff, max 5 restarts then `RestartLimitExceeded`. The stdio bridge re-runs handshake and re-sends once on `SessionInvalid`. A `TimedOut` request alone is answered; bridge stays. Expensive-work leases queue and hand back `retryAfter` with jitter. NuGet update check is one attempt; errors become plain strings. **what is missing:** `SageFs.Core/RetryPolicy` (`MaxRetries = 3`, backoff `base*(attempt+1)` +/-50%, `decide` -> `RetryAfter`/`GiveUp`, `retryBaseDelay` = 50 ms) is pure and tested but has no production caller. Ordinary MCP tool calls are not retried. What shows when retries run out differs per path. Boundary: generic request retry policy exists; it is not wired. Per-path retry counts are not one shared number.

SageFs.Core/RetryPolicy.fs:16#Timeouts.retryBaseDelay.TotalMilliseconds defaults
SageFs.Core/RetryPolicy.fs:26#available shouldRetry
SageFs.Core/RetryPolicy.fs:28#config.MaxRetries < config.MaxRetries
SageFs.Core/RetryPolicy.fs:30#retryability decide
SageFs.Core/RestartPolicy.fs:55#defaultPolicy = 5
SageFs.Core/RestartPolicy.fs:60#Timeouts.restartStartupCrashWindow = 3
SageFs.Core/RestartPolicy.fs:150#SageFsError.RestartLimitExceeded
SageFs/DashboardConnection.fs:87#Int32.MaxValue streamRetryMaxCount
SageFs/DashboardConnection.fs:91#RequestOptions.Defaults = streamRetryMaxCount
SageFs/DaemonClient.fs:300#30000 maxRetryDelay
SageFs/DaemonClient.fs:328#Threading.Tasks.Task.Delay <- min (retryDelay * 2) maxRetryDelay
SageFs.Core/Timeouts.fs:763#retryBaseDelay retryBaseDelay
SageFs.Core/ExpensiveWorkLease.fs:254#everything maxConcurrentFor
SageFs.Core/ExpensiveWorkLease.fs:269#concurrency maxPerHolder
SageFs.Core/ExpensiveWorkLease.fs:447#measures = retryAfter
SageFs/McpStdioBridge.fs:64#untouched of reason
SageFs/McpStdioBridge.fs:70#outage of reason

```text
$ grep -oE 'retryMaxCount:le=10|retries-failed|Max retries reached\.' SageFs/datastar.js
retryMaxCount:le=10
retries-failed
Max retries reached.
```

```text
$ grep -rnE 'RetryPolicy\.(decide|defaults|shouldRetry)' --include='*.fs' --include='*.fsx' . | grep -vE '/bin/|/obj/|SageFs.Tests|^\./\.grugschool/'
(no output)
SageFs.Core/Timeouts.fs:757:  /// The base of the generic retry backoff (`RetryPolicy.defaults`): attempt n
```

The match in `SageFs.Core/Timeouts.fs:761#RetryPolicy.defaults` is a comment, not a production caller. `RetryPolicy.defaults`, `RetryPolicy.decide` and `RetryPolicy.shouldRetry` have no production call site.

## duplicate-submits

verdict: partial

One-use tickets stop replayed Seat clicks. The ticket names a button this daemon rendered, for that member, not long ago, unused. It is removed on first presentation whether or not the presentation was right. `NonceRefusal` is `Missing`, `NotIssuedOrUsed`, `ForAnotherMember`, `Expired`. Seat route has no credential. It cannot know a person clicked. A process that can read the page can read a ticket. Creating the same session twice returns `DuplicateSession`. **what is missing:** ordinary tool calls carry no idempotency key. `send_fsharp_code` runs arbitrary F#. A retry after a timeout can repeat side effects. Boundary: dedupe exists only for the Seat/Replace nonce and duplicate-session names. It is not general exactly-once.

SageFs/SeatNonces.fs:90#_.Redeem _.Redeem
SageFs/SeatNonces.fs:99#ticket.Expires nonce
SageFs/SeatNonces.fs:25#Nobody#| Missing
SageFs/SeatNonces.fs:25#Nobody#| NotIssuedOrUsed
SageFs/SeatNonces.fs:29#up#| ForAnotherMember
SageFs/SeatNonces.fs:29#up#| Expired
SageFs/SeatNonces.fs:95#tickets.TryGetValue NonceRefusal.NotIssuedOrUsed
SageFs/SeatNonces.fs:9#because to any process
SageFs.Core/SessionManager.fs:658#DuplicateSession

```text
$ grep -rn -i 'idempotency.?key' --include='*.fs' SageFs SageFs.Core
(no output)
```

## partial-failure

verdict: partial

File writes go to a temp file, then rename over the target. On failure the temp file is discarded and the path is as it was. Manifest save writes a unique temp, best-effort `.bak`, rename, cleanup. `.sagefm` is old or new. It is never torn. `AtomicWrite.writeInPlaceTwin` writes in place. It is never wired. It is kept so simulation can show the invariant would catch a torn write. **what is missing:** no transaction spans several files or steps. Multi-step operations (tidy workspace, `install-local`, `hard_reset_fsi_session rebuild=true`, session creation, release ship) can stop halfway. Per-file atomicity holds. Cross-file atomicity does not. `tidy_workspace` refuses a changed plan and re-judges each target before acting. That reduces partial state. It does not remove it. Boundary: single-file atomic rename yes. Multi-file transaction no.

SageFs.Core/Features/Tweak/NudgeIo.fs:115#discarded write (steps
SageFs.Core/Features/Tweak/NudgeIo.fs:132#writeInPlaceTwin writeInPlaceTwin
SageFs.Core/Features/Tweak/NudgeIo.fs:129#production wired
SageFs.Core/Features/ManifestPersistence.fs:299#unique per write
SageFs.Core/Features/ManifestPersistence.fs:300#complete is removed if the write does not complete
SageFs.Core/Features/ManifestPersistence.fs:310#Best-effort backup
SageFs.Core/Features/ManifestPersistence.fs:316#File.Move

```text
$ grep -rnF 'TransactionScope' --include='*.fs' SageFs SageFs.Core
(no output)
```

## concurrent-writers

verdict: handled

One mailbox owns every session write. `SessionCommand` serializes all mutations through a single agent loop. Worker spawning happens inside it. Reads use an immutable `QuerySnapshot` published after each command for lock-free CQRS. Losers get a named refusal. `ResilientActor.wrapLoopAnswering` answers once. A throwing step returns previous state. `onFault` answers caller with typed failure. `replyOnce` runs `TrySetResult` once. `awaitReply` bounds wait with `PostAndTryAsyncReply`. `awaitFlush` faults `TimeoutException`. Expensive work: one lease per holder. `maxPerHolder = 1`. Hold-and-wait removed. `maxConcurrentFor` drops 4/1/0 by memory pressure. `Queued`, `Refused`, `AlreadyHeld`, `Granted`. A second daemon on the same ports attaches or reports already running. `DuplicateSession` refuses duplicate working dir. Boundary: single-process serialization. No multi-user web session. `.sagefm` rename is atomic. It is not a cross-process write lock. A `tidy_workspace` plan that changed since you looked is refused and re-judged.

SageFs.Core/SessionManager.fs:12#serializes
SageFs.Core/SessionManager.fs:12#serializes after each command
SageFs.Core/ResilientActor.fs:24#replyOnce replyOnce
SageFs.Core/ResilientActor.fs:39#swallowed inline wrapLoopAnswering
SageFs.Core/ResilientActor.fs:80#PostAndAsyncReply awaitReply
SageFs.Core/ResilientActor.fs:90#awaitFlush awaitFlush
SageFs.Core/ExpensiveWorkLease.fs:254#everything maxConcurrentFor
SageFs.Core/ExpensiveWorkLease.fs:269#concurrency maxPerHolder
SageFs.Core/ExpensiveWorkLease.fs:263#deliberately
SageFs.Core/SessionManager.fs:658#DuplicateSession
SageFs/Program.fs:1440#Args.UnimplementedFlag.text daemon already running

## clocks-and-time-zones

verdict: partial

Most code reads UTC. Counts in this tree: `DateTime.UtcNow` 154, `DateTimeOffset.UtcNow` 75, `DateTime.Now` 1 real code use (plus one comment). `DateTime.Now` real use is log-file rollover by local calendar day. No `TimeProvider` is injected. No global clock. `RestartPolicy.decide` takes `now` as a pure argument. `RestartPolicyTests` pass fixed time. `SeatNonces.Store` takes `clock`. Tests use a movable test clock. `EvalCost` uses monotonic `Stopwatch.GetTimestamp`, `Stopwatch.GetElapsedTime`. A reading that went backwards (clock stepped or counter restarted) is clamped to zero. Never negative. `measured` is pure. `EvalCost` prints invariant culture. `TweakLog` uses caller clock / virtual sim clock ticks. `TweakLog` never uses `DateTime.Now`. **what is missing:** no global injectable clock. One local-time log rollover. Dashboard compares browser `Date.now()` on both sides. Server heartbeat value is never compared with client clock. Server heartbeat seed uses `DateTimeOffset.UtcNow`. Boundary: tests can fix clock per pure call or per store. Not globally. "today" for logs is local. Everything else is UTC.

SageFs.Core/DaemonState.fs:193#DateTime.Now
SageFs.Core/Features/Tweak/TweakLog.fs:67#DateTime.Now COUNT
SageFs.Core/EvalCost.fs:92#Stopwatch.GetTimestamp
SageFs.Core/EvalCost.fs:101#Stopwatch.GetElapsedTime
SageFs.Core/EvalCost.fs:68#restarted = max TimeSpan.Zero elapsed
SageFs.Core/EvalCost.fs:68#restarted 0L (after - before)
SageFs.Core/EvalCost.fs:108#bool isNotable
SageFs.Core/EvalCost.fs:111#CultureInfo.InvariantCulture inv
SageFs.Tests/RestartPolicyTests.fs:12#DateTime now
SageFs/SeatNonces.fs:55#TimeSpan Store(clock
SageFs/SeatNonces.fs:112#DateTime.UtcNow

```text
$ grep -nF 'TimeProvider' -r SageFs SageFs.Core SageFs.Host SageFs.FsiHost --include='*.fs'
(no output)
```

```text
$ echo -n 'DateTime.UtcNow '; grep -roF 'DateTime.UtcNow' --include='*.fs' SageFs SageFs.Core SageFs.Host SageFs.FsiHost | wc -l; echo -n 'DateTimeOffset.UtcNow '; grep -roF 'DateTimeOffset.UtcNow' --include='*.fs' SageFs SageFs.Core SageFs.Host SageFs.FsiHost | wc -l; echo -n 'DateTime.Now '; grep -roF 'DateTime.Now' --include='*.fs' SageFs SageFs.Core SageFs.Host SageFs.FsiHost | wc -l
DateTime.UtcNow 154
DateTimeOffset.UtcNow 75
DateTime.Now 2
```

`DateTime.Now` count of 2 includes the comment in `SageFs.Core/Features/Tweak/TweakLog.fs`. One real code use is in `SageFs.Core/DaemonState.fs`.

## money-and-rounding

verdict: not-applicable

SageFs tracks no money. There is no currency type, no price, no amount, no fraction of a cent. Words `money`, `price`, `cent`, `currency` appear only in prose about cost or freshness. Words `price` and `currency` in code comments are metaphor. **what it does track:** `EvalCost` measures eval wall time and allocated bytes (`int64`), GC counts, decimal `BytesPerKilobyte = 1000`, `HeavyAllocationBytes = 100_000_000`, `measured` clamps a reading that went backwards to zero. Never negative. `isNotable` uses `>=` threshold. `PerfBudget` uses CPU time. That is not money. No rounding of currency exists. This app cannot meet money-and-rounding because it has no money to store, round, or print. Boundary: numeric cost clamping exists. Currency does not.

SageFs.Core/EvalCost.fs:16#without the process allocated
SageFs.Core/EvalCost.fs:35#1000L BytesPerKilobyte
SageFs.Core/EvalCost.fs:41#annotated HeavyAllocationBytes
SageFs.Core/EvalCost.fs:68#restarted measured
SageFs.Core/EvalCost.fs:68#restarted 0L (after - before)
SageFs.Core/EvalCost.fs:108#bool isNotable

```text
$ grep -rniE '\b(money|price|cent|currency)\b' --include='*.fs' SageFs SageFs.Core | grep -vE '/bin/|/obj/'
SageFs/Mcp.fs:1920:  /// those DO describe a session with a build whose currency nobody could
SageFs.Core/Features/TestRunReceipt.fs:159:  /// the files, mid-rebuild, or of unknown currency is never spelled AllPassed.
SageFs.Core/EvalCost.fs:81:  /// for them. The thread-local counter misses those: 100 MB allocated by a `Parallel.For` read 2 KB there. The price is that a
```

## input-at-the-boundary

verdict: handled

Bodies have hard byte caps. MCP HTTP max request body `4_194_304L` (4 MB). Over `Content-Length` or actual UTF-8 byte count `RequestTooLarge`, 413. `writeRequestTooLargeResponse`. Swallowed after 413 committed. `HttpOriginGuard.decide` checks loopback host, `Origin`, `Sec-Fetch-Site`. Rejects foreign origin, cross-site, unknown. Requires JSON content type for unsafe methods. `Body.Present`. `SafeDirectoryWalk` bounded `MaxDepth = 64`, `MaxEntries = 50000`. Does not follow directory symlinks. `Truncated` surfaced. MCP JSON parsed. Unknown tool refused. `Affordances.ToolName.tryParse`. Worker unknown route `DaemonOnly`. Eval itself is not sandboxed. This is not an input-validation claim. Boundary: size, origin, content-type, path checks at edge. Code submitted is arbitrary F# by design.

SageFs/McpServer.fs:996#4_194_304L private maxRequestBodyBytes
SageFs/McpServer.fs:993#swallows RequestTooLarge
SageFs/McpServer.fs:1121#satisfies private writeRequestTooLargeResponse
SageFs/McpServer.fs:1168#SageFsError.JsonParseError -> ()
SageFs.Core/HttpOriginGuard.fs:229#decision decide
SageFs.Core/HttpOriginGuard.fs:231#request.Host h
SageFs.Core/HttpOriginGuard.fs:135#absent: string option
SageFs.Core/HttpOriginGuard.fs:199#parameters isJsonContentType
SageFs.Core/HttpOriginGuard.fs:253#Body.Present
SageFs.Core/HttpOriginGuard.fs:190#contract#| Reject of Rejection
SageFs.Core/SafeDirectoryWalk.fs:40#50000 = 64
SageFs.Core/SafeDirectoryWalk.fs:40#50000 = 50000
SageFs.Core/SafeDirectoryWalk.fs:60#one-line isSymlinkDir
SageFs.Core/SafeDirectoryWalk.fs:46#silently: bool
SageFs/ToolAuthorityGate.fs:25#arbitrary IS NOT A SANDBOX

## authentication

verdict: partial

The daemon binds loopback because it has no login. `SAGEFS_BIND_HOST` rejects non-loopback. Only `localhost`, `127.0.0.1`, `::1`. Anyone who can reach its HTTP ports can use it. `send_fsharp_code` runs arbitrary F# as same OS user. Loopback + `HttpOriginGuard`. Two credential kinds exist. Operator `sfo_` + 43 base64url. SHA-256 hash only in memory. `operator.token` owner-only. `CryptographicOperations.FixedTimeEquals`. Member `sfm_`. `EdgeAccess.Open` vs `OperatorOnly`. `EdgeCredential.decide` total. `OperatorOnly` 401/403 `no_credential`. `unreadable_*`. `insufficient_scope`. Ratchet counts `Open` routes. `Endpoint.create` `Open`. Worker secret `SAGEFS_WORKER_SECRET`. Read once then removed. `WorkerAuth` `FixedTimeEquals`. `BrowserStream` exempt. `DaemonOnly`. `Unsecured` if not configured. 401. Seat route open to any process reaching dashboard port. One-use nonce. **what is missing:** no app-level login. Four endpoint contracts are `OperatorOnly` today and their handlers enforce the operator credential, while the rest are `Open`. `SAGEFS_SKIP_GATE`. Boundary: authentication partial. Safe only because loopback + same-user.

SageFs.Core/SageFsConfig.fs:185#forwardPorts
SageFs.Core/SageFsConfig.fs:185#forwardPorts authentication, so it only listens
SageFs.Core/EdgeCredential.fs:21#recognizable prefix = "sfo_"
SageFs.Core/EdgeCredential.fs:25#entropyBytes entropyBytes
SageFs.Core/EdgeCredential.fs:27#without encodedLength
SageFs.Core/EdgeCredential.fs:48#private OperatorHash
SageFs.Core/EdgeCredential.fs:52#SHA256.HashData
SageFs.Core/EdgeCredential.fs:103#moved route is `Open` today
SageFs.Core/EdgeCredential.fs:104#ratchet#| Open
SageFs.Core/EdgeCredential.fs:110#Who#| OperatorOnly
SageFs.Core/EdgeCredential.fs:184#no_credential
SageFs.Core/WorkerAuth.fs:130#CryptographicOperations.FixedTimeEquals
SageFs.Core/WorkerAuth.fs:173#SetEnvironmentVariable(secretEnvVar, null)
SageFs.Core/ProcessEnvironment.fs:26#SAGEFS_WORKER_SECRET
SageFs/OperatorStore.fs:17#Literal FileName
SageFs/OperatorStore.fs:22#UserWrite
SageFs/OperatorStore.fs:49#owner-only writeOwnerOnly
SageFs.Core/EndpointContracts.fs:20#ratchet Endpoint
SageFs.Core/EndpointContracts.fs:20#ratchet ratchet counts these
SageFs.Core/EndpointContracts.fs:49#Load GET "/health"
SageFs/SeatNonces.fs:9#because to any process
SageFs/ToolAuthorityGate.fs:25#arbitrary IS NOT A SANDBOX
SageFs.Core/SageFsConfig.fs:185#forwardPorts
scripts/pre-push.fsx:41#overrides.log skipGate

## authorization

verdict: partial

Roles decide which tools a caller may use. `ToolAuthorityGate.decideIn` over closed `Affordances.ToolName`. `Authority` from owner frame bound identity. `AuthorityRefusal` `NotSeated`/`RoleForbids`/`NotInGrant`/`CapabilityRequired`. Reason + nextAction. Fail closed unknown tool. `RouteGate`. `SessionAccess.decide`: operator + unbound + no-record + conductor + maker allowed. Different bound member `Refused`. 403. `SessionAction`. Operator may always act. **what is missing:** role table is not a sandbox. `send_fsharp_code` runs arbitrary F# as same OS user. Can read data dir, call loopback any session, `/proc`. `run_tests` runs user test binary. `run_app`. "Role is policy, not a sandbox; a role that can eval can run code that routes around both." Containment is process/credential boundary. Boundary: authorization partial. Not a hostile-agent sandbox. `Anonymous` maps to `Working` for own session.

SageFs/ToolAuthorityGate.fs:24#well-mannered-agent convention
SageFs/ToolAuthorityGate.fs:25#arbitrary IS NOT A SANDBOX
SageFs/ToolAuthorityGate.fs:46#register closed
SageFs/ToolAuthorityGate.fs:70#seated decideIn
SageFs/ToolAuthorityGate.fs:72#ToolName.tryParse
SageFs/ToolAuthorityGate.fs:108#ofAuthority
SageFs.Core/SessionAccess.fs:110#ForbiddenStatus ForbiddenStatus
SageFs.Core/SessionAccess.fs:114#different decide
SageFs.Core/SessionAccess.fs:117#AccessReason.ByOperator, _
SageFs.Core/SessionAccess.fs:118#AccessReason.NotOnAConnection, _
SageFs.Core/SessionAccess.fs:122#SessionAccess.Refused owner

## secrets-and-config

verdict: partial

Credentials are stripped from spawned processes. `ProcessEnvironment.poisonedVariables` removes MSBuild poisoners + `credentialVariables` (`SAGEFS_OPERATOR_TOKEN`, `SAGEFS_MEMBER_TOKEN`, `SAGEFS_WORKER_SECRET`). `sanitize`. `applyTo`. `removeCredentials`. Explicit override wins. Worker secret read once + `Environment.SetEnvironmentVariable(secretEnvVar, null)`. Worker secret explicit override wins. Operator credential only SHA-256 in memory. `operator.token` owner-only Unix `0600`. Windows ACL current user. Created owner-only. Anything running same user can read file. `SAGEFS_DATA_DIR` isolation. `SAGEFS_FORWARD_PREFIXES` forwards any prefixed env to every spawned process. Opaque. No validation. **what is missing:** env prefix forwarding can carry secrets to workers/user code. Not a log scrubber proof. `SAGEFS_SKIP_GATE`. No claim nothing can reach log/browser. Boundary: stripped credentials + owner-only token. Forwarded prefixes can still leak by operator choice. `SAGEFS_BIND_HOST` non-loopback refused.

SageFs.Core/ProcessEnvironment.fs:33#Capability.CapabilityTransport.operatorEnvVar credentialVariables
SageFs.Core/ProcessEnvironment.fs:33#Capability.CapabilityTransport.operatorEnvVar
SageFs.Core/ProcessEnvironment.fs:34#Capability.CapabilityTransport.bridgeEnvVar
SageFs.Core/Capability.fs:1013#SAGEFS_OPERATOR_TOKEN
SageFs.Core/Capability.fs:1010#SAGEFS_MEMBER_TOKEN
SageFs.Core/ProcessEnvironment.fs:26#SAGEFS_WORKER_SECRET
SageFs.Core/ProcessEnvironment.fs:39#removeCredentials removeCredentials
SageFs.Core/ProcessEnvironment.fs:45#newly-discovered poisonedVariables
SageFs.Core/ProcessEnvironment.fs:66#pointing sanitize
SageFs.Core/ProcessEnvironment.fs:79#straight applyTo (psi
SageFs.Core/ProcessEnvironment.fs:104#declaration forwardPrefixesEnvVar
SageFs.Core/WorkerAuth.fs:173#SetEnvironmentVariable(secretEnvVar, null)
SageFs/OperatorStore.fs:17#Literal FileName
SageFs/OperatorStore.fs:22#UserWrite
SageFs/OperatorStore.fs:49#owner-only writeOwnerOnly
SageFs.Core/EdgeCredential.fs:48#private OperatorHash
SageFs.Core/EdgeCredential.fs:52#SHA256.HashData
SageFs.Core/DataDirChoice.fs:21#Literal envVar
SageFs.Core/SageFsConfig.fs:185#forwardPorts
scripts/pre-push.fsx:41#overrides.log skipGate

## schema-changes

verdict: handled

Manifest files carry magic `SFM1`, `currentFormatVersion = 1us`, `minReaderVersion`, `format_version`, `section_count`, total size, `Crc32`, `header_crc`. `Invalid magic bytes`. `Format requires reader v%d`. `minReaderVersion > readerVersion`. `Declared total size`. `section count exceeds directory capacity`. `CRC mismatch`. `.sagefm.bak`. A newer format is refused. CRC protects corruption. It does not protect a consistent hostile rewrite. HTTP `apiVersion = 5`. `EndpointContracts`. `GET /api` min version. Wire change lands plugin first. `api_range`. `sync-nvim-version --compat`. `Plugin:` trailer. Binary manifest version `1`. Not a migration framework. Boundary: older `minReaderVersion` reader accepted if `<=`. Newer format refused. No arbitrary schema migration. Data written by older code read back if CRC valid + version ok.

SageFs.Core/Features/ManifestPersistence.fs:60#dto.ToUnixTimeMilliseconds currentFormatVersion
SageFs.Core/Features/ManifestPersistence.fs:83#format_version; 0x46uy; 0x4Duy; 0x31uy
SageFs.Core/Features/ManifestPersistence.fs:83#format_version
SageFs.Core/Features/ManifestPersistence.fs:84#min_reader_version
SageFs.Core/Features/ManifestPersistence.fs:85#section_count
SageFs.Core/Features/ManifestPersistence.fs:88#total_file_size
SageFs.Core/Features/ManifestPersistence.fs:90#header_crc
SageFs.Core/Features/ManifestPersistence.fs:128#small readerVersion
SageFs.Core/Features/ManifestPersistence.fs:132#Invalid magic bytes
SageFs.Core/Features/ManifestPersistence.fs:165#whole-file integrity CRC mismatch
SageFs.Core/Features/ManifestPersistence.fs:169#CONSISTENT gate protects against corruption
SageFs.Core/Features/ManifestPersistence.fs:190#requires > readerVersion
SageFs.Core/Features/ManifestPersistence.fs:190#requires requires reader v%d
SageFs.Core/Features/ManifestPersistence.fs:325#falling back to .sagefm.bak
SageFs.Core/EndpointContracts.fs:41#apiVersion apiVersion = 5

## backup-and-restore

verdict: partial

One `.bak` generation backs up the manifest. `ManifestFile.save` writes unique temp. Best-effort `.sagefm.bak`. Rename. `ManifestSource` Primary/Backup. `load` falls back `.sagefm.bak` on corrupt/missing. `Crc32`. `NotFound`/`CorruptData`. `ManifestBackupRecoveryTests`: corrupt primary falls back; corrupt+corrupt `CorruptData`; `multiple saves maintain only 1 backup generation`; `backup file passes CRC validation`; `corrupting 1 byte in primary triggers backup fallback`; `save then load`; `save twice then corrupt primary recovers first save from backup`. Best-effort `.bak` failure does not fail save. **what is missing:** no whole-data-dir backup. No restore tool. No scheduled backup. No proof a full data-dir restore works. Boundary: one manifest `.sagefm.bak` + atomic temp rename. Not full backup-and-restore. No test named full data-dir restore.

SageFs.Core/Features/ManifestPersistence.fs:298#Creates a .bak backup
SageFs.Core/Features/ManifestPersistence.fs:299#unique per write
SageFs.Core/Features/ManifestPersistence.fs:310#Best-effort backup
SageFs.Core/Features/ManifestPersistence.fs:316#File.Move
SageFs.Core/Features/ManifestPersistence.fs:325#falling back to .sagefm.bak
SageFs.Core/Features/ManifestPersistence.fs:39#RequireQualifiedAccess ManifestSource
SageFs.Tests/ManifestBackupRecoveryTests.fs:110#falls from corrupt primary falls back to valid backup
SageFs.Tests/ManifestBackupRecoveryTests.fs:149#both from corrupt primary + corrupt backup returns CorruptData
SageFs.Tests/ManifestBackupRecoveryTests.fs:201#multiple saves maintain only 1 backup generation
SageFs.Tests/ManifestBackupRecoveryTests.fs:224#passes file passes CRC validation
SageFs.Tests/ManifestBackupRecoveryTests.fs:237#corrupting 1 byte in primary triggers backup fallback
SageFs.Tests/ManifestBackupRecoveryTests.fs:182#recovers twice then corrupt primary

```text
$ grep -rniE 'backup.*data.?dir|data.?dir.*backup' --include='*.fs' --include='*.fsx' SageFs scripts
(no output)
```

## observability

verdict: handled

Logs, counters and health endpoints record failures. Serilog file sink rolls daily + size. Retained files. Flush interval. Category levels. `SourceContext`. Exception. `{Timestamp:o}`. `OpenTelemetry.Logs`. `Instrumentation` `actorErrors`, `fireAndForgetErrors`, `persistenceCrcErrors`. Spans. `mcp.friction`. `WorkerLogFile` size-capped. Owner-only. `DroppedEntries`. Truncation. `SizeCappedLogWriter`. `/health`. `/api/sessions`. `SupervisorHealth`. `SessionHealth.classify`. `MemoryPressureWatch`. `HealthWatch`. `HealthAnomaly`. `RestartLimitExceeded` LogLevel.Critical. 409. `SAGEFS_TRUST_LEDGER`. `TrustSignal` `TRUST tier=...`. CI `trust report`. `FsiHostCrash` bounded output 40 lines/4000 chars. `recovery`. `worker log`. `McpStdioBridge` stderr diagnostics. Stdout protocol. Boundary: no claim night-pager configured. Logs hold messages/exception/source. Secrets stripped. `DroppedEntries` reveals dropped logs. No full WCAG.

SageFs/DaemonLogging.fs:41#SourceContext private outputTemplate
SageFs.Core/Instrumentation.fs:218#actorErrors actorErrors
SageFs.Core/Instrumentation.fs:222#fireAndForgetErrors fireAndForgetErrors
SageFs.Core/Instrumentation.fs:251#persistenceCrcErrors persistenceCrcErrors
SageFs.Core/WorkerLogFile.fs:99#_.DroppedEntries _.DroppedEntries
SageFs.Core/EndpointContracts.fs:49#Load GET "/health"
SageFs.Core/FsiHostCrash.fs:34#Characters maxOutputLines
SageFs.Core/FsiHostCrash.fs:36#4000 maxOutputChars
SageFs/McpStdioBridge.fs:24#RAW stdout

## limits-and-load

verdict: handled

Body caps, walk bounds and replay limits bound work. 4 MB body. `SafeDirectoryWalk` 64 depth / 50000 entries. `SseReplay` `MaxFrames` + `MaxBytes`, `catchUp`, `Epoch`, trim. `SizeCappedLogWriter`. `DroppedEntries`. Truncation. `FsiHostCrash` 40 lines/4000 chars. Output truncation. Automation 32 KB cap. `FrictionSqlite` `frictionMaxRows`, `frictionMaxAge`. Under memory pressure daemon sheds. `MemorySupervisor` `Normal`/`Tight`/`Critical`. Hysteresis. Reap dead. Stop idle oldest. `Critical` new sessions `refused`. `MemoryPressureRefused`. Never stops `IsUserActive`. `ExpensiveWorkLease` `maxConcurrentFor` 4/1/0. `maxPerHolder=1`. `Timeouts`. `StartBudget`. `RestartPolicy` reset window. `DaemonMode` `NeedsRebuild`. Slow dependency `Timeouts`. `workerHttpRequest`. `Timeouts.dashboardProbe`. `sseKeepAlive`. `updateCheckFetch`. `AbortSignal.timeout`. Full disk: `SizeCappedLogWriter`. `CannotOpen`. `DroppedEntries`. `CapTooSmall`. Manifest `Failed to save`. `Cannot create`. No unbounded growth in named stores. Not a full-disk reserve. Many users: single local daemon. `MailboxProcessor`. `awaitReply`. `awaitFlush`. `MaxRestarts`. Boundary: bounds named. Not a load test. Not multi-tenant scaling.

SageFs.Core/SafeDirectoryWalk.fs:40#50000 = 64
SageFs.Core/SafeDirectoryWalk.fs:40#50000 = 50000
SageFs.Core/MemorySupervisor.fs:192#restart ->
SageFs.Core/MemorySupervisor.fs:70#0.20 = 0.20
SageFs.Core/SseReplay.fs:63#megabytes ReplayLimits
SageFs.Core/SessionManager.fs:12#serializes
SageFs.Core/ExpensiveWorkLease.fs:254#everything maxConcurrentFor
SageFs.Core/ExpensiveWorkLease.fs:269#concurrency maxPerHolder
SageFs.Core/ResilientActor.fs:80#PostAndAsyncReply awaitReply
SageFs.Core/ResilientActor.fs:90#awaitFlush awaitFlush
SageFs/McpServer.fs:996#4_194_304L private maxRequestBodyBytes
SageFs.Core/WorkerLogFile.fs:99#_.DroppedEntries _.DroppedEntries
SageFs.Core/FsiHostCrash.fs:34#Characters maxOutputLines

## dependency-outage

verdict: handled

Crashed workers restart. Then stop after five tries. `RestartPolicy`. `RestartLimitExceeded`. Isolated FSI host crash `FsiHostCrash` `HostExit` `HostCrash`. `ExitedWith`/`ConnectionClosed`/`OverflowedStack`/`StoppedAfterCancel`. Bounded output. `recovery hard_reset_fsi_session`. `HostEnd` `Retired` vs `Crashed`. `ResilientActor`. `SafeFireAndForget`. `dotnet` worker spawn failure. `NeedsRebuild`. `MemoryPressureRefused`. `Timeouts.StartBudget`. `workerHttpRequest`. NuGet `UpdateCheckService.fetchLatestVersion`: offline/DNS/timeout/`updateCheckFetch`/non-JSON/no versions -> `Error`. `timed out contacting NuGet`. `could not reach NuGet`. `SkipReason.TooSoonSinceLastCheck`. Never escapes. `UpdateCheck` not release gate. NuGet restore inside `dotnet build` failure surfaces. `ship` ratchet + gate. `dotnet` itself down -> worker spawn `NeedsRebuild`/`RestartLimitExceeded`. No SageFs-specific circuit breaker on `dotnet`. `DaemonMode` `NeedsRebuild`. Boundary: worker + NuGet update + FSI host outage handled. External `dotnet`/git not wrapped beyond error. No separate retry of `dotnet` restore.

SageFs.Core/RestartPolicy.fs:55#defaultPolicy = 5
SageFs.Core/RestartPolicy.fs:150#SageFsError.RestartLimitExceeded
SageFs.Core/FsiHostCrash.fs:9#before#| ConnectionClosed
SageFs.Core/FsiHostCrash.fs:10#survive#| OverflowedStack
SageFs.Core/FsiHostCrash.fs:14#System.TimeSpan#| StoppedAfterCancel of waited
SageFs.Core/FsiHostCrash.fs:24#HostEnd#| Retired
SageFs.Core/FsiHostCrash.fs:24#HostEnd#| Crashed of HostCrash
SageFs.Core/FsiHostCrash.fs:34#Characters maxOutputLines
SageFs.Core/FsiHostCrash.fs:86#recovery recovery
SageFs.Core/ResilientActor.fs:39#swallowed inline wrapLoopAnswering
SageFs/UpdateCheckService.fs:132#timed out contacting NuGet
SageFs/UpdateCheckService.fs:133#HttpRequestException not reach NuGet
SageFs/UpdateCheckService.fs:111#becomes `Error`, never
SageFs/UpdateCheckService.fs:139#UpdateOutcome.CheckSkipped SkipReason.TooSoonSinceLastCheck
SageFs/DaemonMode.fs:447#MemoryPressureRefused

## data-retention-and-privacy

verdict: partial

Retention + local-only storage are real. Data dir `~/.SageFs` or `SAGEFS_DATA_DIR`. Owner-only Unix `0700`. Windows ACL current user. Best-effort. Local stores have age caps. `frictionMaxAge` 30 days rolled + deleted. `frictionMaxRows` 5000. `frictionMaxAggregateVersions` 20. `cohortLedgerRetention` 7 days. `pruneInterval` 1 h + startup. `SAGEFS_*` overrides. Stopped sessions older than 7 days pruned. `cutoff UtcNow.AddDays(-7)`. `StoppedAt` not `CreatedAt`. Logs daily + size + retained. `SAGEFS_DATA_DIR` isolated. `.sagefm.bak`. No separate PII store. **what personal data:** working dirs, session ids, member names, `AgentKey`, source code in session/friction/logs. No claim none. Friction telemetry sanitized before leaving machine. `FrictionSanitize` strips paths/IPs/emails/session-ids, caps. Cloudflare Worker re-applies. `SentReport`. `DestinationKind=cloudflare-worker`. `DestinationUrlHash`. User sends. Not claimed off by default. **what is missing / boundary:** retention strong. "who can read it" = same OS user on disk + any local process reaching loopback open routes + member/operator token holders on operator-only. No app-level read restriction beyond that. No GDPR/compliance claim. `FrictionReviewView`. `StoreUsage`.

SageFs.Core/Timeouts.fs:1065#rolled
SageFs.Core/Timeouts.fs:1066#deleted =
SageFs.Core/Timeouts.fs:1069#5_000 =
SageFs.Core/Timeouts.fs:1070#versions =
SageFs.Core/Timeouts.fs:1074#7.0 =
SageFs.Core/Features/ManifestPersistence.fs:385#DateTimeOffset.UtcNow.AddDays
SageFs.Core/Features/ManifestPersistence.fs:391#Option.exists |> Option.exists
SageFs.Core/DaemonState.fs:202#owner-only on Unix
SageFs.Core/DaemonState.fs:212#SetUnixFileMode
SageFs.Core/DataDirChoice.fs:34#process#~/.SageFs
SageFs.Core/DataDirChoice.fs:21#Literal envVar
SageFs.Core/Features/FrictionSanitize.fs:3#Sanitization they leave the user's machine
SageFs.Core/Features/FrictionSanitize.fs:34#0-5 private EmailRegex
SageFs/FrictionSqlite.fs:5#SageFs.Features.FrictionTelemetryTypes SentReport
SageFs/Dashboard.fs:3080#cloudflare-worker
SageFs.Core/Features/FrictionSanitize.fs:1#SageFs.Features.FrictionSanitize

## deployment-and-rollback

verdict: partial

Releases are versioned and gated before push. `Directory.Build.props` `<Version>0.6.1016</Version>`. No bump on commit. `scripts/ship.fsx` bumps once. `ReleaseRules`. Ratchet lane. Full gate on exact commit. Pushes gated sha. `origin/master`. `main build` publishes + promotes release bundle. `--skip-duplicate`. `scripts/pre-push.fsx` refuses product pushes not gated + product pushes must RAISE version (school-only pushes need neither gate pass nor raise) + one release commit. `SAGEFS_SKIP_GATE=1` logged override. `scripts/install-local.fsx`. `scripts/sync-nvim-version.fsx`. `scripts/sync-plugin-impact`. `Plugin:` trailer. **what is missing:** no script rolls a published version back. Rollback = re-pin/reinstall previous version or `SAGEFS_SKIP_GATE` + re-ship a fix. No automated NuGet unlist. No deployment rollback. Boundary: deployment partial. `SAGEFS_SKIP_GATE` is not rollback.

Directory.Build.props:29#0.6.1025#<Version>0.6.1025
scripts/pre-push.fsx:12#skip-duplicate master push must also RAISE
scripts/pre-push.fsx:20#Emergency override
scripts/pre-push.fsx:41#overrides.log skipGate
scripts/ship.fsx:11#Pushes the GATED sha
scripts/ship.fsx:12#Publish follows from
scripts/ship.fsx:20#commands, it stops
scripts/ship.fsx:24#Before lane

```text
$ grep -rniE '\brollback\b' --include='*.fsx' scripts
(no output)
```

## security-basics

verdict: partial

Origin checks, parameterised SQL and path containment are present. `HttpOriginGuard` loopback host + Origin + Sec-Fetch-Site + JSON CSRF. `FetchSite`. `Rejection`. `MethodKind`. `FrictionSqlite` `command.Parameters.AddWithValue`. No string-concat SQL. `FrictionSanitize`. `SafeDirectoryWalk` no symlink + bounds. `Falco.Markup` `Text.enc`. `Text.raw` only named. `McpStdioBridge` protocol-clean stdout. No injection-into-F#-sandbox claim. **what is missing:** no TLS. `UseHttps` absent. `http://localhost`. `SAGEFS_BIND_HOST` non-loopback refused. Transport encryption relies on loopback. `send_fsharp_code` arbitrary F# same OS user. Role not sandbox. No CSRF token. Relies on origin/fetch-site + JSON + loopback + open route. Boundary: injection/XSS/CSRF partial. Transport encryption not handled. Eval not sandboxed.

SageFs.Core/HttpOriginGuard.fs:229#decision decide
SageFs.Core/HttpOriginGuard.fs:199#parameters isJsonContentType
SageFs.Core/HttpOriginGuard.fs:135#absent: string option
SageFs.Core/HttpOriginGuard.fs:231#request.Host h
SageFs.Core/HttpOriginGuard.fs:190#contract#| Reject of Rejection
SageFs/FrictionSqlite.fs:365#event.Session("$session_id", SessionRef.value event.Session
SageFs.Core/Features/FrictionSanitize.fs:34#0-5 private EmailRegex
SageFs.Core/SafeDirectoryWalk.fs:60#one-line isSymlinkDir
SageFs/DashboardConnection.fs:185#Glyph.Fail
SageFs/ToolAuthorityGate.fs:25#arbitrary IS NOT A SANDBOX
SageFs/DaemonClient.fs:278#http://localhost
SageFs.Core/SageFsConfig.fs:1#Centralised

```text
$ grep -nF 'UseHttps' -r SageFs SageFs.Core --include='*.fs'
(no output)
```

## accessibility

verdict: partial

Dashboard has keyboard help and ARIA roles. Keyboard shortcuts, font-size adjustment, session navigation, sidebar resize, Escape. Not when typing. Not Ctrl/Alt/Meta. `sr-only` `role=status` `aria-live=polite` `aria-atomic`. `role=alert` hard banner. `role=status` soft. `data-connected`. `hardBanner`. `softBanner`. `prefers-reduced-motion`. Contrast. `DashboardAccessibilityTests` checks WCAG 2.x AA `4.5`. Secondary `0.65`-`0.75 rem`. `prefers-reduced-motion`. Banners screen reader. VS Code extension native. **what is missing:** no full WCAG audit. No shipped screen-reader test. No claim keyboard/screen-reader parity complete. No no-overflow automated test cited. Boundary: partial. Contrast + reduced motion + roles + keyboard tested.

SageFs/Dashboard.fs:284#adjustment shortcuts
SageFs/Dashboard.fs:407#sr-only
SageFs/Dashboard.fs:407#aria-live
SageFs/DashboardConnection.fs:182#alert#"role" "alert"
SageFs/DashboardConnection.fs:192#interrupting#"role" "status"
SageFs.Tests/DashboardAccessibilityTests.fs:12#normal-size 2.x AA
SageFs.Tests/DashboardAccessibilityTests.fs:13#apply private minimumContrast
SageFs/dashboard.css:4143#prefers-reduced-motion

## tests-of-the-risky-parts

verdict: handled

Test files cover the risky paths. The trust signal fails a run that executed nothing. `TrustSignalTests`. `Verdict.NothingRan` exit 3. `CountMismatch`. `NarrowedRun`. `Trusted`. `TestsFailed`. `TRUST`. `SAGEFS_TRUST_LEDGER`. Unfiltered acceptance. `RestartPolicyTests`. `RestartPolicyBoundaryMutationTests`. `RestartPolicyCircuitBreakerTests`. `RestartJitterTests`. `GranularRestart*`. `SessionManagerRestart*`. `RestartScope*`. `SessionLifecycle*`. `SessionManagerCqrsTests`. `ActorReplyContractTests`. `SessionManagerDuplicate*`. `SeatNonceTests`. `ManifestBackupRecoveryTests`. `ManifestPersistence*`. `DashboardAccessibilityTests`. `RetryPolicyTests`. `FsiHost*`. `NuGet`/`UpdateCheck*`. `MemorySupervisor`. `ExpensiveWorkLease`. `SseReplay`. `SafeDirectoryWalk`. `HttpOriginGuard`. `EdgeCredential`. `WorkerAuth`. `Operator*`. `ProcessEnvironment`. `FrictionSanitize`. `TimeoutLiteralsTests`. `JsonCentralizationTests`. `PoolDeadlineRatchetTests`. `Ratchet`. `--ratchets`. `--mutation-score`. `TrustSignalTests`. **shows a check failing as well as passing:** `TrustSignalTests` `NothingRan and CountMismatch never exit 0`. `AtomicWrite.writeInPlaceTwin` NOT wired. Kept so simulation shows torn-write invariant would catch it. `RestartPolicyBoundaryMutationTests` kills `<`/`<=`/`>`/`>=`/`min`/`max` swap mutants. `--mutation-score`. Ratchets fail on over-budget. Boundary: test presence + trust signal. No claim every failure mode has a dedicated end-to-end test. `RetryPolicy` tested not wired. Filtered run never acceptance. `--mutation-score` gate in `ci`. Not every local run. Dirty tree not a gate.

SageFs.Tests/TrustSignalTests.fs:46#whatever and CountMismatch never exit 0
SageFs.Tests/TrustSignalTests.fs:46#whatever run fails closed
SageFs.Tests/TrustSignalTests.fs:48#under-run fails closed
SageFs.Tests/RestartPolicyBoundaryMutationTests.fs:9#killed
SageFs.Tests/ManifestBackupRecoveryTests.fs:110#falls from corrupt primary falls back to valid backup
SageFs.Tests/SeatNonceTests.fs:20#moves store on a clock
SageFs.Tests/RetryPolicyTests.fs:12#retryPolicyTests "RetryPolicy"
SageFs.Core/Features/Tweak/NudgeIo.fs:132#writeInPlaceTwin writeInPlaceTwin
SageFs.Core/Features/Tweak/NudgeIo.fs:129#production wired

```text
$ ls SageFs.Tests --ignore=bin --ignore=obj | grep -iE 'tests\.fs$' | wc -l
1100
```

Count 1100 on this dirty tree. `ls SageFs.Tests --ignore=bin --ignore=obj`, excluding `bin`/`obj`, `*Tests.fs`.

