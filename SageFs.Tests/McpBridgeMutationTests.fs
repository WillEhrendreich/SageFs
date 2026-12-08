/// ## McpBridge mutation tests
///
/// McpBridgeTests says the transitions do the right thing. These ask the other question: if one
/// branch of the reconnect/resume decision were wrong, would anything notice? Each mutant breaks
/// exactly one branch and each case passes only when the mutant's answer differs from the real one.
///
/// The branches under test are the ones a lost daemon goes through: `Starting` carrying the held
/// session across a bridge-started daemon, `resumeWithSession` minting before releasing a queued
/// request, `resumeColdStart` waiting for the client's own initialize on an empty queue, and the
/// reconnect window's exhaustion moving to `Starting` instead of giving up or starting twice.
module McpBridgeMutationTests

open Expecto
open SageFs.McpBridge
open MutationTestingFramework

let private policy = { MaxProbeAttempts = 3; MaxReconnectProbes = 4; QueueCap = 5 }

let private req id method =
  RpcMessage.Request(RpcId.N(int64 id), method, sprintf """{"jsonrpc":"2.0","id":%d,"method":"%s"}""" id method)

let private state transport pending : State =
  { Transport = transport; Pending = Backlog.ofList pending }

let private forwards (actions: Action list) =
  actions
  |> List.choose (function
    | Action.ForwardToDaemon m -> Some m
    | _ -> None)

let private rehandshakes (actions: Action list) =
  actions
  |> List.choose (function
    | Action.Rehandshake held -> Some held
    | _ -> None)

let private starts (actions: Action list) = actions |> List.filter ((=) Action.StartDaemon) |> List.length

// ── Starting keeps the held session across the Probe ───────────────────────

/// The held session is dropped on the next probe tick, so a bridge that started its own daemon
/// forgets the id the dead one knew and later forwards under no session.
let private startingForgetsHeld : Mutant<State -> (State * Action list)> =
  { Name = "starting_forgets_held_on_probe"
    Description = "a probe while Starting must carry the held session forward, or the mint after the restart has no id to replace"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting(n, _)) ->
        real { s with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Starting(n, HeldSession.Never)) }
      | _ -> real s }

let private probeInStarting =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Starting(1, HeldSession.Id "sid"))) []

let startingMutants = [
  detectsOutputMutant startingForgetsHeld probeInStarting (fun s -> decide policy s Event.Probe)
    (fun (next, _) ->
      match next.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, HeldSession.Id "sid")) -> true
      | _ -> false)
]

// ── Starting(_, Never): a daemon the bridge started itself, holding nothing ───

/// With nothing queued the bridge waits for the client's own initialize; a mutant that mints on the spot
/// opens a session nobody asked for.
let private startingNeverMintsOnEmpty : Mutant<State -> (State * Action list)> =
  { Name = "starting_never_mints_on_empty"
    Description = "a healthy probe with nothing held and nothing queued waits in Ready None instead of minting"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, HeldSession.Never)) when Backlog.count s.Pending = 0 ->
        { s with Transport = TransportState.Rehandshaking HeldSession.Never }, [ Action.Rehandshake HeldSession.Never ]
      | _ -> real s }

let private startingNeverEmpty =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Starting(1, HeldSession.Never))) []

/// A queued non-initialize must NOT be released while the bridge holds no session; the mutant forwards it
/// bare — the 400 the bridge cannot heal (the heal only fires for a request that carried an id).
let private startingNeverDrainsBare : Mutant<State -> (State * Action list)> =
  { Name = "starting_never_drains_bare"
    Description = "a queued request with no session waits for the mint; released bare it earns an unhealable 400"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, HeldSession.Never)) ->
        { s with Transport = TransportState.Ready None }, s.Pending |> Backlog.toList |> List.map Action.ForwardToDaemon
      | _ -> real s }

let private startingNeverQueued =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Starting(1, HeldSession.Never))) [ req 7 "tools/list" ]

/// The client's own initialize queued behind a bridge-started daemon IS the handshake: minting first puts a
/// second session beside the one the initialize response will mint.
let private startingNeverMintsBeforeInitialize : Mutant<State -> (State * Action list)> =
  { Name = "starting_never_mints_before_initialize"
    Description = "a queued initialize drains as the handshake; a mint beside it is a session nobody uses"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, HeldSession.Never)) when pendingStartsWithInitialize s ->
        { s with Transport = TransportState.Rehandshaking HeldSession.Never }, [ Action.Rehandshake HeldSession.Never ]
      | _ -> real s }

let private startingNeverInitializeLed =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Starting(1, HeldSession.Never))) [ req 7 "initialize" ]

/// A bridge-started daemon that answers while an id is held mints the replacement BEFORE releasing anything.
let private startingIdDrains : Mutant<State -> (State * Action list)> =
  { Name = "starting_id_drains_before_mint"
    Description = "an id carried through Starting belongs to the dead daemon; draining under it forwards the unproven"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting(_, HeldSession.Id _)) ->
        { s with Transport = TransportState.Ready(Some "stale") },
        s.Pending |> Backlog.toList |> List.map Action.ForwardToDaemon
      | _ -> real s }

let private startingId =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Starting(1, HeldSession.Id "stale"))) [ req 7 "tools/list" ]

let startingNeverMutants = [
  detectsOutputMutant startingNeverMintsOnEmpty startingNeverEmpty (fun s -> decide policy s (Event.ProbeResult true))
    (fun (next, actions) -> next.Transport = TransportState.Ready None && List.isEmpty actions)
  detectsOutputMutant startingNeverDrainsBare startingNeverQueued (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> rehandshakes actions = [ HeldSession.Never ] && forwards actions = [])
  detectsOutputMutant startingNeverMintsBeforeInitialize startingNeverInitializeLed (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> forwards actions = [ req 7 "initialize" ] && List.isEmpty (rehandshakes actions))
  detectsOutputMutant startingIdDrains startingId (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> rehandshakes actions = [ HeldSession.Id "stale" ] && forwards actions = [])
]

// ── resumeWithSession: a stale id is never released before the mint ────────

/// A healthy daemon with a held id drains the queue under the stale id instead of minting.
let private heldIdDrains : Mutant<State -> (State * Action list)> =
  { Name = "held_id_drains_before_mint"
    Description = "the new daemon never minted the held id, so nothing may be forwarded under it"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(_, HeldSession.Id _)) ->
        let _, actions = real s
        match actions with
        | Action.Rehandshake _ :: _ ->
          { s with Transport = TransportState.Ready(Some "stale") }, s.Pending |> Backlog.toList |> List.map Action.ForwardToDaemon
        | _ -> real s
      | _ -> real s }

let private reconnectHeld =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(1, HeldSession.Id "stale"))) [ req 7 "tools/list" ]

/// `Never` with a queued non-initialize forwards it with no session, which is the 400 the bridge cannot heal.
let private neverForwardsWithoutMint : Mutant<State -> (State * Action list)> =
  { Name = "never_forwards_without_mint"
    Description = "a queued non-initialize with no session id must wait for a mint, not go out bare"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(_, HeldSession.Never)) ->
        { s with Transport = TransportState.Ready None }, s.Pending |> Backlog.toList |> List.map Action.ForwardToDaemon
      | _ -> real s }

let private reconnectNever =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(1, HeldSession.Never))) [ req 7 "tools/list" ]

/// An initialize-led queue mints a second session instead of draining as the handshake.
let private initializeLedQueueMints : Mutant<State -> (State * Action list)> =
  { Name = "initialize_led_queue_mints"
    Description = "the client's own initialize IS the handshake; minting beside it is a session nobody uses"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(_, HeldSession.Never)) when pendingStartsWithInitialize s ->
        real { s with Pending = Backlog.empty }
      | _ -> real s }

let private reconnectInitializeLed =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(1, HeldSession.Never))) [ req 7 "initialize"; req 8 "tools/list" ]

/// An empty `Reconnecting(_, Never)` is a re-handshake that failed and is being retried (its queued lines were
/// answered with the reason when it failed). Parking it in `Ready None` would leave a bridge that just lost its
/// handshake holding no session and no pending work ever to pull it out.
let private reconnectNeverEmptyParks : Mutant<State -> (State * Action list)> =
  { Name = "reconnecting_never_empty_parks"
    Description = "an empty reconnect with nothing held re-handshakes; parked in Ready None the failed handshake is never retried"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(_, HeldSession.Never)) when Backlog.count s.Pending = 0 ->
        { s with Transport = TransportState.Ready None }, []
      | _ -> real s }

let private reconnectNeverEmpty =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(1, HeldSession.Never))) []

let resumeMutants = [
  detectsOutputMutant heldIdDrains reconnectHeld (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> rehandshakes actions = [ HeldSession.Id "stale" ] && forwards actions = [])
  detectsOutputMutant neverForwardsWithoutMint reconnectNever (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> rehandshakes actions = [ HeldSession.Never ] && forwards actions = [])
  detectsOutputMutant initializeLedQueueMints reconnectInitializeLed (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> forwards actions = [ req 7 "initialize"; req 8 "tools/list" ])
  detectsOutputMutant reconnectNeverEmptyParks reconnectNeverEmpty (fun s -> decide policy s (Event.ProbeResult true))
    (fun (next, actions) ->
      next.Transport = TransportState.Rehandshaking HeldSession.Never
      && actions = [ Action.Rehandshake HeldSession.Never ])
]

// ── resumeColdStart: an empty queue waits, a led one drains ────────────────

/// An empty cold queue mints a session nobody asked for.
let private coldEmptyMints : Mutant<State -> (State * Action list)> =
  { Name = "cold_empty_mints"
    Description = "with nothing queued there is no request to protect, so the bridge waits for the client's initialize"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Probing _) when (Backlog.toList s.Pending).IsEmpty ->
        { s with Transport = TransportState.Rehandshaking HeldSession.Never }, [ Action.Rehandshake HeldSession.Never ]
      | _ -> real s }

let private coldEmpty = state (TransportState.AwaitingDaemon(DaemonReadiness.Probing 1)) []

/// A cold queue led by initialize mints first instead of draining the handshake.
let private coldInitializeLedMints : Mutant<State -> (State * Action list)> =
  { Name = "cold_initialize_led_mints"
    Description = "a queued initialize is already the handshake; a mint before it defeats the drain"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Probing _) when pendingStartsWithInitialize s ->
        { s with Transport = TransportState.Rehandshaking HeldSession.Never }, [ Action.Rehandshake HeldSession.Never ]
      | _ -> real s }

let private coldInitializeLed = state (TransportState.AwaitingDaemon(DaemonReadiness.Probing 1)) [ req 7 "initialize" ]

let coldStartMutants = [
  detectsOutputMutant coldEmptyMints coldEmpty (fun s -> decide policy s (Event.ProbeResult true))
    (fun (next, actions) -> next.Transport = TransportState.Ready None && actions = [])
  detectsOutputMutant coldInitializeLedMints coldInitializeLed (fun s -> decide policy s (Event.ProbeResult true))
    (fun (_, actions) -> forwards actions = [ req 7 "initialize" ])
]

// ── Reconnect window: exhaustion starts once, and never gives up ──────────

/// The last allowed probe starts the daemon one probe late.
let private windowOffByOne : Mutant<State -> (State * Action list)> =
  { Name = "reconnect_window_off_by_one"
    Description = "the daemon is started exactly when MaxReconnectProbes probes have found none"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(n, held)) when n >= policy.MaxReconnectProbes ->
        real { s with Transport = TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(n - 1, held)) }
      | _ -> real s }

let private atWindowEnd =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(policy.MaxReconnectProbes, HeldSession.Id "sid"))) []

/// Exhaustion gives up instead of waiting for the daemon it just started.
let private windowGivesUp : Mutant<State -> (State * Action list)> =
  { Name = "reconnect_window_gives_up"
    Description = "the reconnect window ends in a start, never in Fatal"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Reconnecting(n, _)) when n >= policy.MaxReconnectProbes ->
        { s with Transport = TransportState.Fatal "gave up" }, [ Action.Shutdown ]
      | _ -> real s }

/// Exhaustion starts the daemon again on every later unhealthy probe.
let private windowStartsTwice : Mutant<State -> (State * Action list)> =
  { Name = "reconnect_window_starts_twice"
    Description = "once Starting, an unhealthy probe must not ask for another start"
    Apply = fun real s ->
      match s.Transport with
      | TransportState.AwaitingDaemon(DaemonReadiness.Starting _) -> s, [ Action.StartDaemon ]
      | _ -> real s }

let private inStarting =
  state (TransportState.AwaitingDaemon(DaemonReadiness.Starting(1, HeldSession.Id "sid"))) []

let windowMutants = [
  detectsOutputMutant windowOffByOne atWindowEnd (fun s -> decide policy s (Event.ProbeResult false))
    (fun (_, actions) -> starts actions = 1)
  detectsOutputMutant windowGivesUp atWindowEnd (fun s -> decide policy s (Event.ProbeResult false))
    (fun (next, actions) -> starts actions = 1 && not (isTerminal next))
  detectsOutputMutant windowStartsTwice inStarting (fun s -> decide policy s (Event.ProbeResult false))
    (fun (_, actions) -> starts actions = 0)
]

[<Tests>]
let mcpBridgeMutationTests =
  testList "McpBridge mutations" (startingMutants @ startingNeverMutants @ resumeMutants @ coldStartMutants @ windowMutants)
