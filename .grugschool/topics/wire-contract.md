---
tier: 4
concepts: shared-wire-boundary, per-type-codec-plan, plan-cache-evidence, typed-decode-errors
covers: SageFs.FsiHost/FsiProtocol.fs, SageFs.Tests/FsiProtocolTests.fs
already: You know the FSI host runs as its own process and can read F# discriminated unions.
learns: This page reads FsiProtocol's shared types and the codec's plan, so you can explain the codec's first error, why it fires before the host starts, and what holds the wire shape fixed.
tools: proof, grill, quiz-why, demon-watch, claim, mutation
breadth: component
depth: implementation
competency: explain the codec's first error, why it fires before the host starts, and what holds the wire shape fixed
tests: SageFs.Tests/FsiProtocolTests.fs, SageFs.Tests/FsiProtocolWireGoldenTests.fs
claims: wire-codec-plan-cache-history, wire-compat-range-gate
---

# one wire shape, one plan per type, one first error

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="one wire shape, one plan per type, one first error" data-config="%5B%7B%22title%22%3A%22Shared%20wire%20boundary%22%2C%22detail%22%3A%22malformed%20input%20is%20a%20value.%22%7D%2C%7B%22title%22%3A%22Per%20type%20codec%20plan%22%2C%22detail%22%3A%22these%20windows%20prove%20the%20supported%20shape%2C%20the%20publication%20rule%2C%20the%20measured%20floors%20and%20the%20error%20path.%22%7D%2C%7B%22title%22%3A%22Plan%20cache%20evidence%22%2C%22detail%22%3A%22malformed%20input%20is%20a%20value.%22%7D%2C%7B%22title%22%3A%22Typed%20decode%20errors%22%2C%22detail%22%3A%22malformed%20input%20is%20a%20value.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

<figure class="thesis-diagram">
  <img src="art/wire-contract.svg" alt="One FsiProtocol sheet is cut into a worker and an isolated host, and a NotRepresentable seal holds the host door shut at the shape gate.">
  <figcaption>The shared codec proves its shape before the host door opens.</figcaption>
</figure>

## why

malformed input is a value.

<figure class="thesis-diagram">
  <img src="art/cadence-a-wire-plan.svg" alt="Three large replies pass through one plan for Response; reflection tools sit aside after the first build, and malformed input lands in a MissingField or NotJson tray.">
  <figcaption>Reflection is paid once; the first error travels back typed.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

ProtocolError names NotJson, MissingField, WrongShape, UnknownCase and NotRepresentable (SageFs.FsiHost/FsiProtocol.fs:224#encoded). stop records the first error in document order, and later readers return a placeholder that the caller never uses (SageFs.FsiHost/FsiProtocol.fs:486#reported). decode returns Result and catches JSON syntax failures as NotJson (SageFs.FsiHost/FsiProtocol.fs:637#JsonDocument.Parse).

<details>
<summary>reference: the wire contract in full</summary>

the host runs user code beside as little SageFs as possible. FsiProtocol.fs therefore compiles into both processes and may reference only the BCL and FSharp.Core (SageFs.FsiHost/FsiProtocol.fs:3#BCL). Request and Response are the protocol's only message definition, from EvalConfig's host-only evaluation to Ready's runtime and core pair (SageFs.FsiHost/FsiProtocol.fs:142#daemon, SageFs.FsiHost/FsiProtocol.fs:195#fsharpCore). the generic codec reads those types, so a new case or field changes both directions together.

the codec refuses a type it cannot carry before the host starts. checkSupported walks Request and Response through strings, integers, booleans, dates, durations, lists, arrays, records and unions (SageFs.FsiHost/FsiProtocol.fs:284#Proves). an unsupported member becomes NotRepresentable, so the failure arrives during the proof instead of during a user's reply.
---
the decisive line is SageFs.FsiHost/FsiProtocol.fs:284#Proves.

```proof
sed -n '269,284p' SageFs.FsiHost/FsiProtocol.fs
---
  | true -> Result.Ok()
  | false ->
    let seen = seen.Add(string t)
    let all (types: Type seq) =
      types |> Seq.fold (fun acc next -> acc |> Result.bind (fun () -> isSupported seen next)) (Result.Ok())
    if t = typeof<string> || t = typeof<int> || t = typeof<int64> || t = typeof<bool> || t = typeof<DateTimeOffset> || t = typeof<TimeSpan> then Result.Ok()
    elif isFSharpList t then isSupported seen (t.GetGenericArguments().[0])
    elif t.IsArray && t.GetArrayRank() = 1 then isSupported seen (t.GetElementType())
    elif FSharpType.IsRecord t then FSharpType.GetRecordFields t |> Seq.map (fun f -> f.PropertyType) |> all
    elif FSharpType.IsUnion t then
      FSharpType.GetUnionCases t
      |> Seq.collect (fun case -> case.GetFields() |> Seq.map (fun f -> f.PropertyType))
      |> all
    else Result.Error(NotRepresentable(string t))

/// Proves every type the protocol mentions is representable by the codec. Run at host start and in tests.
```

reflection answers the same questions for every value of a type. the codec pays that cost once. PlanSlot holds a place for a recursive type, planCache stores finished slots, and planBuildLock serializes construction until every slot is complete (SageFs.FsiHost/FsiProtocol.fs:315#complete, SageFs.FsiHost/FsiProtocol.fs:348#ConcurrentDictionary, SageFs.FsiHost/FsiProtocol.fs:376#field.PropertyType). later values run through the published plan. TimeSpan crosses as ticks, and DateTimeOffset uses round-trip text (SageFs.FsiHost/FsiProtocol.fs:444#independent, SageFs.FsiHost/FsiProtocol.fs:443#System.Globalization.CultureInfo.InvariantCulture).

the decisive line is SageFs.FsiHost/FsiProtocol.fs:423#serialized.

```proof
sed -n '419,430p' SageFs.FsiHost/FsiProtocol.fs
---
  else
    Unrepresentable t

/// The finished plan of a type. A plan, once published, is never changed, so readers need no lock; building is
/// serialized so two threads never build (or half-publish) the same recursive type.
let private slotFor (t: Type) : PlanSlot =
  match planCache.TryGetValue t with
  | true, slot -> slot
  | false, _ ->
    lock planBuildLock (fun () ->
      let building = System.Collections.Generic.Dictionary<Type, PlanSlot>()
      let slot = slotWithin building t
```

the plan cache has a measured reason. a late AgentAfterEvalResult grows to about 276 KB, and per-value reflection used to cost 262 to 331 ms, with spikes up to 1.5 s (SageFs.Tests/FsiProtocolThroughputTests.fs:5#Measured, SageFs.Tests/FsiProtocolThroughputTests.fs:6#262). the throughput test keeps a realistic reply band of 200 to 330 KB and records best-of-seven floors of 8 MB/s decode and 18 MB/s encode (SageFs.Tests/FsiProtocolThroughputTests.fs:33#band, SageFs.Tests/FsiProtocolThroughputTests.fs:38#Floors). its comment records idle plan-codec rates of about 64 MB/s decode and 270 MB/s encode (SageFs.Tests/FsiProtocolThroughputTests.fs:39#270).

the decisive line is SageFs.Tests/FsiProtocolThroughputTests.fs:5#Measured.

```proof
sed -n '3,8p' SageFs.Tests/FsiProtocolThroughputTests.fs
---
/// How fast the FSI host protocol's codec reads and writes the reply that grows late in a live-testing session.
///
/// Measured in production: an `AgentAfterEvalResult` grows to about 276 KB (every discovered test, every redirected
/// method), and the worker spent 262 to 331 ms (up to 1.5 s) decoding one, about 1 ms per KB. The codec reasoned
/// about the type AGAIN for every value (reflection per record, per union case, per list), which is where that time
/// went. The floors below hold the codec to a plan worked out once per type.
```

the decisive line is SageFs.Tests/FsiProtocolThroughputTests.fs:38#Floors.

```proof
sed -n '30,42p' SageFs.Tests/FsiProtocolThroughputTests.fs
---
/// Timed runs; the fastest counts (`PerfBudget.minMs` also warms the code up first, so the plans and the JIT are ready).
let private timedRuns = 7

/// The size of the reply the production samples describe, in bytes: any measured reply must be in this band, so the
/// floors are about a reply of that size and not about a toy.
let private smallestRealisticReply = 200000
let private largestRealisticReply = 330000

/// Floors, in megabytes of JSON per second. Each is about the geometric mean of what the per-value reflection reaches
/// (decode 0.8 to 1.1, encode 0.8 to 1.7) and what the plan codec reaches idle (decode about 64, encode about 270),
/// so a loaded machine still clears them with a wide margin and the old codec cannot.
let private decodeFloorMBps = 8.0
let private encodeFloorMBps = 18.0
```

</details>

these windows prove the supported shape, the publication rule, the measured floors and the error path. the floors are test thresholds on realistic replies, and they do not promise a live socket rate.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Shared%20wire%20boundary%22%2C%22detail%22%3A%22a%20SageFs%20package%20reference%20in%20the%20shared%20file%20pulls%20a%20package%20into%20the%20user's%20host.%22%7D%2C%7B%22title%22%3A%22Per%20type%20codec%20plan%22%2C%22detail%22%3A%22a%20hand-written%20wire%20string%20can%20drift%20from%20the%20union%20it%20names.%22%7D%2C%7B%22title%22%3A%22Plan%20cache%20evidence%22%2C%22detail%22%3A%22publishing%20a%20PlanSlot%20before%20its%20recursive%20child%20is%20filled%20lets%20a%20reader%20see%20Text%20where%20a%20node%20belongs.%22%7D%2C%7B%22title%22%3A%22Plan%20cache%20evidence%22%2C%22detail%22%3A%22replacing%20the%20plan%20cache%20with%20a%20simpler%20codec%20needs%20evidence%20on%20realistic%20replies.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

a SageFs package reference in the shared file pulls a package into the user's host.

<figure class="thesis-diagram">
  <img src="art/cadence-b-recorder-edge.svg" alt="A standalone recorder box holds a pure planner and one plugboard named DemoRuntime; a browser card waits for Load, reads a live bounding box and separates PageShows from PageTextContains.">
  <figcaption>The recorder keeps its planner pure and gathers browser evidence through one plugboard. A codec swap needs measured replies before it replaces the plan.</figcaption>
</figure>

<details class="breaks-more">
<summary>more failure modes</summary>

the built-host ratchet rejects SageFs-owned assemblies in that closure, with the renamed host Harmony as its one exception (SageFs.Tests/FsiHostBuildTests.fs:282#closure).

a hand-written wire string can drift from the union it names. the golden tests sample every union case and compare each encoded line with pinned text (SageFs.Tests/FsiProtocolTests.fs:138#reach, SageFs.Tests/FsiProtocolWireGoldenTests.fs:343#encodes). a missing union field is an error, not a default value (SageFs.FsiHost/FsiProtocol.fs:510#JsonValueKind.Object).

publishing a PlanSlot before its recursive child is filled lets a reader see Text where a node belongs. the cache publishes only after slotWithin finishes the whole building dictionary (SageFs.FsiHost/FsiProtocol.fs:432#entry.Key, SageFs.FsiHost/FsiProtocol.fs:432#entry.Value).

replacing the plan cache with a simpler codec needs evidence on realistic replies. a toy message or one warm run can hide the per-value reflection cost that produced the 262 to 331 ms decode (SageFs.Tests/FsiProtocolThroughputTests.fs:6#262). the replacement must clear the same size band and floors while keeping the golden wire contract.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read `host-build-cache` first for the SDK and source closure. then read FsiProtocol.fs in this order: Request, Response, ProtocolError, checkSupported, Plan, slotFor and decode. `host-lifecycle` adds request ids, pending calls and process endings. `session-seam` maps these wire values into the worker-facing session port.

## try it

1. take the malformed request {"case":"Eval","fields":{"id":1}}.
2. follow propertyOf as it asks for code, then follow stop as it records MissingField.
3. run the decoder window below. the Result.Error path returns the typed reason, and the JSON exception path returns NotJson.

the decisive line is SageFs.FsiHost/FsiProtocol.fs:637#JsonDocument.Parse.

```proof
sed -n '632,641p' SageFs.FsiHost/FsiProtocol.fs
---
    index <- index + 1
  values

let private decode<'T> (line: string) : Result<'T, ProtocolError> =
  try
    use document = JsonDocument.Parse line
    let outcome = ReadOutcome()
    let value = readPlan outcome (slotFor typeof<'T>).Plan document.RootElement
    match outcome.Verdict with
    | Result.Ok _ -> Result.Ok(value :?> 'T)
```

</details>
