---
tier: 4
concepts: one-morph, escape-once, name-the-session, theme-vars, browser-state-shell, connection-retarget, keyboard-navigation
covers: SageFs/Dashboard.fs, SageFs/DashboardTypes.fs, SageFs/DashboardFragments.fs, SageFs/DashboardSinks.fs, SageFs/DashboardRequests.fs, SageFs/Theme.fs, SageFs/ThemePresets.fs
---

# each tab owns its view, and the server renders the truth

## why

The dashboard server builds one main region and Datastar morphs that region into place. The shell carries the scripts, banners and browser-owned signals beside it (`SageFs/Dashboard.fs:400#DomIds.Main`). Output pinning, elapsed clocks and open details live outside `#main`, so a one-second fallback morph cannot reset them (`SageFs/Dashboard.fs:389#OutputPinned`).

Session choice belongs to one browser connection. The `viewingSessionId` signal names the session in that tab, and the stream keeps its own current session and cohort scrub position. There is no daemon-global active-session accessor for the dashboard (`SageFs/DashboardTypes.fs:1469#GetActiveSessionId`). A retarget clears the old worker cache, fetch time and live-bindings subscription before it follows the new session (`SageFs/Dashboard.fs:1675#artifact`).

A mutating route takes an explicit session id. One live session and no id still works. Several sessions and no id returns `AmbiguousSessions` with the candidates, because the ambient pointer can move between a second client's clicks (`SageFs/DashboardTypes.fs:101#unambiguous`). The Evaluate click makes the same choice before it runs code, and each refusal keeps the code in the box (`SageFs/DashboardRequests.fs:45#String.IsNullOrWhiteSpace`).

Computed text crosses named encoding sinks. `UserText` marks outside text, and `Sink.signal` applies JavaScript-string encoding before attribute encoding. HTML text, attributes and expressions need different escapes, so one raw Falco call cannot serve all three (`SageFs/DashboardSinks.fs:24#private`, `SageFs/DashboardSinks.fs:139#Encode.jsInner`). A source scan refuses computed values in raw renderer calls.

Theme and navigation use the same state rules. One `ThemeConfig` becomes CSS custom properties, and an unknown preset is refused before a saved name reaches later tabs (`SageFs/Theme.fs:157#toCssVariables`, `SageFs/ThemePresets.fs:122#spelling`). The keyboard handler leaves text entry and native controls alone (`SageFs/Dashboard.fs:284#adjustment`). The workflow picker sets `$workflowTarget` before its post because Datastar's second `@post` argument holds request options (`SageFs/DashboardTypes.fs:340#WorkflowTarget`).

## what breaks

A per-element patch asks the server to track one more target. A missed target leaves part of the page on an old snapshot. One `#main` render keeps the browser's diffing job small and predictable.

Browser state placed inside `#main` disappears on a morph. A pinned output panel starts following again, an elapsed clock restarts and a details panel closes. Keep that state in the shell or preserve the native attribute.

A mutating route that reads the active pointer can change another tab's session. The refusal names the candidates so the caller can send an id.

A raw computed attribute can end a quoted value. A raw computed signal can end a JavaScript string. The page origin can run F#, so both mistakes become code execution in the user's session.

A hard-coded colour survives a theme change. A saved unknown theme reaches every later tab. Root variables and the preset table keep those choices in one place.

A workflow value written as an arbitrary key in `@post` options never reaches the server. Set the signal first and let the default payload carry it.

## where it fits

Read `sagefs-loop` for the model and effect edge that feed the dashboard. Then read `SageFs/DashboardTypes.fs` for routing and per-connection state, `SageFs/DashboardSinks.fs` for encoding, and `SageFs/Dashboard.fs` for the shell and stream. `sagefs-live-tweaks` covers panel presence and live controls inside that shell. `sagefs-cohorts` covers the cohort frame and the stream guards.

## try it

The signal sink encodes outside text for a JavaScript string and then for the attribute that carries it.

the decisive line is SageFs/DashboardSinks.fs:139#Encode.jsInner.

```proof
sed -n '132,139p' SageFs/DashboardSinks.fs
---
module Sink =
  /// An attribute whose value is outside text.
  let attr (name: string) (value: UserText) : XmlAttribute =
    Attr.create name (Encode.html (UserText.value value))

  /// A string signal whose first value is outside text.
  let signal (name: string) (value: UserText) : XmlAttribute =
    Ds.signal (name, Encode.attrValue (Encode.jsInner (UserText.value value)))
```

A session switch drops every artifact that belonged to the old view. The cache reset and subscription disposal happen before the new watch starts.

the decisive line is SageFs/Dashboard.fs:1675#artifact.

```proof
sed -n '1674,1684p' SageFs/Dashboard.fs
---
    /// Point this connection at another session (or the picker when None):
    /// every cached artifact is stale and the live-bindings watch follows.
    let retargetTo (sidOpt: WorkerProtocol.SessionId option) =
      currentSessionOpt <- sidOpt
      workerCache <- None
      lastWorkerFetch <- DateTime.MinValue
      lastSessionId <- currentSessionOpt |> Option.defaultValue (WorkerProtocol.SessionId.newId ())
      lastWorkingDir <- ""
      liveBindingsSub.Value |> Option.iter (fun d -> d.Dispose())
      liveBindingsSub.Value <- None
      currentSessionOpt |> Option.iter (subscribeLiveBindings infra clientId liveBindingsSub)
```
