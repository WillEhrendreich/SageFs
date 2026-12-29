---
tier: 4
concepts: session-invalid-heal, single-heal-owner, run-tests-receipt, structured-verdict-tokens, absent-tool-contract, trust-over-exit-zero
covers: SageFs/McpStdioBridge.fs, SageFs/McpRunTests.fs, SageFs/McpTools.fs, SageFs.Core/Features/TestRunReceipt.fs, SageFs.Tests/ToolDescriptionTests.fs, SageFs.Tests/LiveTestingDiscoveryStateTests.fs, SageFs.Tests/TestInfrastructure.fs
already: You know MCP tools reach the daemon through a stdio bridge and a daemon restart breaks an in-memory session id.
learns: This page reads the stdio bridge and the run_tests receipt, so you can say when one heal is legal, what a receipt's verdict tokens carry, and why a green exit is not trusted alone.
tools: proof, grill, quiz-why, demon-watch
---

# mcp must answer once and mean what it says

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="mcp must answer once and mean what it says" data-config="%5B%7B%22title%22%3A%22Session%20invalid%20heal%22%2C%22detail%22%3A%22Grug%20heals%20one%20narrow%20bridge%20failure.%22%7D%2C%7B%22title%22%3A%22Single%20heal%20owner%22%2C%22detail%22%3A%22Grug%20heals%20one%20narrow%20bridge%20failure.%22%7D%2C%7B%22title%22%3A%22Run%20tests%20receipt%22%2C%22detail%22%3A%22run_tests%20opens%20the%20existing%20live-testing%20engine.%22%7D%2C%7B%22title%22%3A%22Structured%20verdict%20tokens%22%2C%22detail%22%3A%22The%20receipt%20uses%20closed%20verdict%20tokens.%22%7D%2C%7B%22title%22%3A%22Absent%20tool%20contract%22%2C%22detail%22%3A%22Some%20absences%20are%20contracts%20too.%22%7D%2C%7B%22title%22%3A%22Trust%20over%20exit%20zero%22%2C%22detail%22%3A%22A%20green%20process%20exit%20can%20still%20hide%20an%20empty%20test%20run.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Grug heals one narrow bridge failure.

<figure class="thesis-diagram">
  <img src="art/diagram-daemon-worker.svg" alt="One daemon owns every session through a registry and one mailbox, in front of isolated FSI hosts.">
  <figcaption>The daemon's own runner serves the receipt through the same registry.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

A daemon restart destroys the in-memory MCP session id, and the bridge recognizes only a 404 that carries both `-32001` and `Session not found` (SageFs/McpStdioBridge.fs:77#halves). Every other rejection belongs to the request and reaches the client. `HealGate` lets one request mint the replacement while the others reuse it (SageFs/McpStdioBridge.fs:112#others).

`run_tests` opens the existing live-testing engine. It dispatches `RunTestsRequested` with a request id, then reads the engine's own record (SageFs/McpRunTests.fs:11#run_tests, SageFs/McpRunTests.fs:206#TuiEvent.RunTestsRequested). Grug gets a receipt from the same runner that serves the dashboard and editors. The daemon adds disk source readings at dispatch and when the run first settles (SageFs/McpRunTests.fs:187#Whether).

The receipt uses closed verdict tokens. `RunVerdict.token` spells each case, and `verdictOf` reserves `AllPassed` for a complete pass over an in-sync source (SageFs.Core/Features/TestRunReceipt.fs:96#Stable, SageFs.Core/Features/TestRunReceipt.fs:157#needs). `McpTools` puts that receipt in `StructuredContent` beside the human summary (SageFs/McpTools.fs:596#node.ToJsonString).

Some absences are contracts too. The description tests refuse a redirect to `get_live_test_status`, and the discovery tests refuse text that advertises it as a registered MCP tool (SageFs.Tests/ToolDescriptionTests.fs:237#get_live_test_status, SageFs.Tests/LiveTestingDiscoveryStateTests.fs:205#daemon). Live-testing status stays on HTTP and SSE.

A green process exit can still hide an empty test run. `TrustSignal` reads Expecto's summary, prints registered and ran counts, and gives `NothingRan` a failing exit (SageFs.Tests/TestInfrastructure.fs:976#outranks, SageFs.Tests/TestInfrastructure.fs:1011#Print).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Session%20invalid%20heal%22%2C%22detail%22%3A%22Healing%20every%20404%20retries%20a%20real%20request%20error%20under%20a%20new%20session.%22%7D%2C%7B%22title%22%3A%22Single%20heal%20owner%22%2C%22detail%22%3A%22Letting%20each%20concurrent%20request%20heal%20creates%20several%20MCP%20sessions%2C%20push%20streams%20and%20idle%20records.%22%7D%2C%7B%22title%22%3A%22Run%20tests%20receipt%22%2C%22detail%22%3A%22Parsing%20the%20text%20summary%20makes%20an%20agent%20depend%20on%20prose.%22%7D%2C%7B%22title%22%3A%22Absent%20tool%20contract%22%2C%22detail%22%3A%22Adding%20a%20phantom%20live-testing%20tool%20splits%20the%20contract.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Healing every 404 retries a real request error under a new session.

<details class="breaks-more">
<summary>more failure modes</summary>

The client sees a delayed answer to a question the daemon already refused.

Letting each concurrent request heal creates several MCP sessions, push streams and idle records. One daemon restart turns into a new leak.

Parsing the text summary makes an agent depend on prose. `Incomplete`, `PassedOnStaleSource`, `PassedWhileRebuilding` and `PassedOnUnknownSource` all forbid a green reading.

Adding a phantom live-testing tool splits the contract. Editors keep using HTTP while agents follow a description into a call that does not exist.

A filtered Expecto run with zero tests exits zero. Without the trust row, the stage colour says pass and no behavior ran.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read SageFs/McpStdioBridge.fs first, then SageFs/McpRunTests.fs and SageFs.Core/Features/TestRunReceipt.fs. Grug reads `daemon-port-ownership-ttl` for the connection lifetime behind the bridge. `buffer-vs-disk-freshness` explains the source verdict that qualifies a receipt.

## try it

Send a request under a session id minted before a daemon restart. The bridge sees the narrow 404, mints one replacement through `HealGate`, resends the same request and returns one answer. Send a different 404 and the bridge rejects that request without healing.

The decisive line is SageFs/McpStdioBridge.fs:87#body.Contains.

```proof
sed -n '86,88p' SageFs/McpStdioBridge.fs
---
let internal isSessionInvalid (statusCode: int) (body: string) : bool =
  statusCode = 404 && body.Contains("-32001") && body.Contains("Session not found")

```

The saved window includes the status predicate. Both halves must hold. Then read `run_tests` through `StructuredContent` and branch on the verdict token.

</details>
