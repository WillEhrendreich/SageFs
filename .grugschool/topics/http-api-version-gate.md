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

```diagram
kind: flow
tag: wire change
title: the wire change crosses before the release
sub: the plugin moves its api range first; the gate refuses the host until it does
node: cream | 1 · sagefs.nvim | +compat.lua: min 4, max 5; +old max 4 crossed out; +POST /exec + writeBack; +widen and push first
node: rust | 2 · release gate --compat | +range still max 4; +apiVersion 5 stops; +UPDATE THE PLUGIN FIRST; +exit 1
node: moss | 3 · release gate --compat | +range now max 5; +apiVersion 5 inside range; +UNDERSTANDS apiVersion 5; +exit 0
note: NuGet version equality is a separate ledger; the gate reads the wire contract, apiVersion 5 in 4..5.
footer: POST /exec gained writeBack; apiVersion moved 4 to 5.
caption: The plugin understands the new wire version before the host accepts it.
```

<figure class="toy-figure" data-concepts="api-version-contract, plugin-first-wire, compat-release-refusal">
<div class="toy" data-toy="trace-model" data-model="http-api-version-gate" data-title="Does package version equal wire compatibility?"></div>
<figcaption>Change the contract, release order and compat check. The plugin must understand the new wire range before the host ships it.</figcaption>
</figure>

## why

The release version and the wire compatibility live on two different ledgers, and grug keeps them apart.

```diagram
kind: flow
tag: boot
title: settings and port ownership are seated before work starts
sub: saved settings, machine tier and one port answer are fixed before a wait begins
node: cream | saved settings | +data dir; +saved settings; +tier; +snapshot
node: stone | one port rule | +flag over configured; +environment over saved; +default last
node: amber | two pins seated | +settings; +port; +no reads past here
node: moss | work starts | +watchdog; +bridge; +Timeouts first read
node: rust | side path | +help / version; +skip the probe
footer: an early read before the pins is the bug the gate refuses.
caption: Boot seats settings and one port rule before work begins. The release gate seats the plugin range before the host version passes.
```

<details class="why-more">
<summary>more explanation and source anchors</summary>

The package version is a marker: it moves with each release, and matching versions prove nothing about the routes. What decides compatibility is the daemon's `apiVersion` against the `api_range` the client plugin declares, and a wire change lands in the plugin first (AGENTS.md:326#api_range).

The number itself is one constant in the endpoint contracts, and it moves when a route is added, removed or reshaped (SageFs.Core/EndpointContracts.fs:41#apiVersion). Each bump carries its reason in the comment above it: version 5 exists because `POST /exec` gained a `writeBack` field, so an editor can say whether a submission changed the file without parsing the result text (SageFs.Core/EndpointContracts.fs:38#writeBack). A client that speaks version 4 does not know that field, and the gate catches exactly that gap.

The gate is a script, not a hope. `scripts/sync-nvim-version.fsx -- --compat` reads the daemon's `apiVersion` and the plugin's declared `min` and `max`, and it answers two ways: the plugin understands the daemon's version when the number sits inside the range (scripts/sync-nvim-version.fsx:145#understands), and the release is refused when it does not (scripts/sync-nvim-version.fsx:149#Update).

</details>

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

```diagram
kind: flow
tag: protocol
title: one source sheet, cut into two processes
sub: a check at host start stops an unsupported shape before a reply
node: cream | FsiProtocol.fs | +Request / Response; +BCL + FSharp.Core only; +one source ships in both processes
node: amber | worker | +SageFs.Core; +one plan per type; +later values ride through it
node: stone | isolated host | +checkSupported at host start; +NotRepresentable stops before a reply
node: rust | door stays shut | +unsupported shape never reaches a reply
footer: the shape is proved before the host takes a request.
caption: The shape gate holds the host door shut for an unsupported shape. The plugin range holds the release shut until its calls match.
```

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
