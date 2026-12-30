---
tier: 4
requires: connection-retarget
concepts: keyboard-navigation, post-payload
covers: SageFs/DashboardTypes.fs, SageFs/Dashboard.fs
already: You know each tab keeps its own session target through the viewing signal.
learns: This page reads the keyboard handler and the workflow picker's post, so you can say what a shortcut leaves alone and how the target signal reaches the payload.
tools: proof, grill, quiz-why, fit-map
---

# the keyboard leaves typing alone, and the workflow rides the signal payload

```diagram
kind: flow
tag: dashboard
title: one region morphs; the shell keeps browser state
sub: shell state sits outside #main; native open state stays inside
node: cream | shell: browser state | +connection monitor · banners; +OutputPinned; +elapsed clock; +dock filter and pins; +declared once, outside #main
node: moss | #main region | +server-rendered snapshot; +one render per push; +SSE push morphs this region only; +browser keeps one diff job
node: amber | native <details> | +open → summary; +data-preserve-attr: open; +bound signal reverts the click
footer: a morph never resets shell signals; open state remains the element own.
caption: The keyboard handler and workflow picker work inside the browser-owned shell that survives each morph.
```

<figure class="toy-figure" data-concepts="keyboard-navigation, post-payload">
<div class="toy" data-toy="trace-model" data-model="sagefs-workflow-payload" data-title="Where does the workflow target reach the request?"></div>
<figcaption>Move the shortcut focus rule and workflow payload. Shortcuts leave typing alone, and the target rides the signal into the post.</figcaption>
</figure>

## why

The keyboard handler leaves text entry and native controls alone (`SageFs/Dashboard.fs:284#adjustment`).

<details class="why-more">
<summary>more explanation and source anchors</summary>

A shortcut that fires while a person types into the code box would steal a keystroke the person meant for the session, so the handler checks what the focus is before it acts.

The workflow picker sets `$workflowTarget` before its post, because Datastar's second `@post` argument holds request options and an arbitrary key there is silently dropped (`SageFs/DashboardTypes.fs:340#WorkflowTarget`). Setting the signal puts the value into `@post`'s default payload, the current filtered signal set, and the server reads it back by name (`SageFs/Dashboard.fs:2347#Signals.WorkflowTarget`). The same `$sig = value` idiom the cursor-position tracker already uses carries the pick.

</details>

## what breaks

A shortcut handler with no focus check turns a jump key into a letter in the code box.

<details class="breaks-more">
<summary>more failure modes</summary>

Text entry and native controls keep their own keys.

A workflow value written as an arbitrary key in `@post` options never reaches the server. Set the signal first and let the default payload carry it.

A server that guesses the target from the active pointer retargets another tab's session. The posted payload names the session and the pick together.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-session-target` for the signal that names the session, and `sagefs-dashboard-shell` for the shell the handler and signals live in. `sagefs-theme-vars` is the other picker that carries its choice the same way.

```diagram
kind: flow
tag: system
title: one daemon, many sessions
sub: clients share one daemon; each session gets a worker and an isolated FSI host
node: cream | clients | +editor; +dashboard; +MCP; shared over HTTP + SSE
node: amber | daemon | +one per machine; +session registry; +MCP endpoints
node: moss | worker | +one per session; +talks HTTP to daemon; +owns IFsiSession
node: rust | isolated FSI host | +separate process; +runs user code; +state stays here
footer: one daemon owns sessions; workers do the work; user code stays in its own host.
caption: A client's posted pick crosses HTTP into the daemon, which reads the signal by name.
```

## try it

The server reads the posted payload by signal name, and a pick that never reached the payload arrives as an empty target.

the decisive line is SageFs/DashboardTypes.fs:340#WorkflowTarget.

```proof
sed -n '334,341p' SageFs/DashboardTypes.fs
---
  /// (`payload`/`headers`/`contentType`/...) out of that second argument, so
  /// an arbitrary `{workflowTarget: w}` there is silently dropped and never
  /// reaches the server. Setting the signal puts the value into `@post`'s
  /// default payload (the current filtered signal set) instead — the same
  /// `$sig = value` idiom the cursor-position tracker already uses
  /// (`Signals.CursorPos`, the completions onEvent script).
  let [<Literal>] WorkflowTarget = "workflowTarget"
  let [<Literal>] CursorPos = "cursorPos"
```

The workflow-switch handler reads both the session and the pick from the posted signals.

the decisive line is SageFs/Dashboard.fs:2347#Signals.WorkflowTarget.

```proof
sed -n '2340,2350p' SageFs/Dashboard.fs
---
        try
          use! doc = readSignalsJsonSized ctx
          let sidResult =
            match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
            | true, prop -> WorkerProtocol.SessionId.validate (prop.GetString())
            | _ -> Error "Missing viewingSessionId"
          let target =
            match doc.RootElement.TryGetProperty(Signals.WorkflowTarget) with
            | true, prop when prop.ValueKind = Text.Json.JsonValueKind.String -> prop.GetString()
            | _ -> ""
          return sidResult, target
```

</details>
