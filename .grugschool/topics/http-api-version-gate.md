---
tier: 4
requires: daemon-worker-model
concepts: api-version-contract, plugin-first-wire, compat-release-refusal
covers: SageFs.Core/EndpointContracts.fs, scripts/sync-nvim-version.fsx
already: You know the daemon serves its clients over HTTP and SSE.
learns: This page reads the api-version contract and the compat gate, so you can decide what a wire change does to a client before you ship and say what moves first.
tools: proof, grill, quiz-why, claim, fit-map
breadth: component
depth: mechanism
competency: decide what a wire change does to a client before you ship, and say what moves first
tests: SageFs.Tests/EndpointContractTests.fs, SageFs.Tests/ReleaseRulesTests.fs
claims: wire-compat-range-gate, plugin-first-release-order
---

# a package version is not a wire contract

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="a package version is not a wire contract" data-config="%5B%7B%22title%22%3A%22Api%20version%20contract%22%2C%22detail%22%3A%22The%20release%20version%20and%20the%20wire%20compatibility%20live%20on%20two%20different%20ledgers%2C%20and%20grug%20keeps%20them%20apart.%22%7D%2C%7B%22title%22%3A%22Plugin%20first%20wire%22%2C%22detail%22%3A%22The%20release%20version%20and%20the%20wire%20compatibility%20live%20on%20two%20different%20ledgers%2C%20and%20grug%20keeps%20them%20apart.%22%7D%2C%7B%22title%22%3A%22Compat%20release%20refusal%22%2C%22detail%22%3A%22The%20release%20version%20and%20the%20wire%20compatibility%20live%20on%20two%20different%20ledgers%2C%20and%20grug%20keeps%20them%20apart.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/http-api-version-gate.svg" alt="A version bead passes a plugin-first gate on a paper range rail after the plugin is updated, then reaches the host gate.">
  <figcaption>The plugin understands the new wire version before the host accepts it.</figcaption>
</figure>

## why

The release version and the wire compatibility live on two different ledgers, and grug keeps them apart.

<figure class="thesis-diagram">
  <img src="art/sagefs-boot.svg" alt="Saved settings sheets and one port rule plug into a stone gate; the work clock stays dark while that gate is closed.">
  <figcaption>Boot seats settings and one port rule before work begins. The release gate seats the plugin range before the host version passes.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

The package version is a marker: it moves with each release, and matching versions prove nothing about the routes. What decides compatibility is the daemon's `apiVersion` against the `api_range` the client plugin declares, and a wire change lands in the plugin first (AGENTS.md:326#api_range).

The number itself is one constant in the endpoint contracts, and it moves when a route is added, removed or reshaped (SageFs.Core/EndpointContracts.fs:41#apiVersion). Each bump carries its reason in the comment above it: version 5 exists because `POST /exec` gained a `writeBack` field, so an editor can say whether a submission changed the file without parsing the result text (SageFs.Core/EndpointContracts.fs:38#writeBack). A client that speaks version 4 does not know that field, and the gate catches exactly that gap.

The gate is a script, not a hope. `scripts/sync-nvim-version.fsx -- --compat` reads the daemon's `apiVersion` and the plugin's declared `min` and `max`, and it answers two ways: the plugin understands the daemon's version when the number sits inside the range (scripts/sync-nvim-version.fsx:145#understands), and the release is refused when it does not (scripts/sync-nvim-version.fsx:149#Update).

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Api%20version%20contract%22%2C%22detail%22%3A%22Shipping%20on%20package%20version%20equality%20breaks%20the%20Neovim%20user%20first.%22%7D%2C%7B%22title%22%3A%22Plugin%20first%20wire%22%2C%22detail%22%3A%22Treating%20a%20missing%20range%20as%20checked%20is%20the%20quiet%20failure.%22%7D%2C%7B%22title%22%3A%22Compat%20release%20refusal%22%2C%22detail%22%3A%22Updating%20the%20daemon%20first%20breaks%20the%20plugin%20in%20the%20gap%20between%20releases.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

Shipping on package version equality breaks the Neovim user first.

<details class="breaks-more">
<summary>more failure modes</summary>

The NuGet version can match while the daemon added a breaking route, and a plugin built for the old shape answers requests the new daemon refuses, or reads fields that are no longer there.

Treating a missing range as checked is the quiet failure. When the script cannot read the plugin's `api_range`, it warns that the plugin was NOT checked and lets the release through; a green exit with that warning means nobody compared anything.

Updating the daemon first breaks the plugin in the gap between releases. The order is fixed: change what the plugin calls, move its `api_range`, test it in a real editor, push it, then ship SageFs.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

<figure class="thesis-diagram">
  <img src="art/wire-contract.svg" alt="One protocol sheet is cut into a worker and an isolated host, and a NotRepresentable seal holds the host door shut at the shape gate.">
  <figcaption>The shape gate holds the host door shut for an unsupported shape. The plugin range holds the release shut until its calls match.</figcaption>
</figure>

Read `daemon-worker-process-model` first: the HTTP endpoints this version names are the daemon edge that lesson draws. `mcp-bridge-and-test-contracts` comes after; the stdio bridge rides the same daemon but heals a dead session id at its own layer, and it does not consult `apiVersion` to do it.

## try it

Find the constant the plugins read, then find the refusal that guards it.

The decisive line is SageFs.Core/EndpointContracts.fs:41#apiVersion.

```proof
grep -n "let apiVersion = 5" SageFs.Core/EndpointContracts.fs
---
41:  let apiVersion = 5
```

The build widens that line to its history: the comment above it names what version 4 and version 5 changed, so a plugin author can tell at a glance which routes moved. Then read the refusal itself.

The decisive line for the refusal is scripts/sync-nvim-version.fsx:149#Update.

```proof
grep -n "Update the plugin first" scripts/sync-nvim-version.fsx
---
149:    warn (sprintf "  Update the plugin first: change what it calls and lua/sagefs/compat.lua api_range in %s, test it, push it, then ship SageFs." nvimDir)
```

The build widens that line to the whole comparison: `compat` reads `apiVersion` from the endpoint contracts and `min` and `max` from the plugin's `lua/sagefs/compat.lua`, prints the range it verified when the version sits inside, and refuses the release with exit 1 when it does not. Run `dotnet fsi scripts/sync-nvim-version.fsx -- --compat` from the repository root to see the real answer; the plugin checkout it reads lives outside this repository.

</details>
