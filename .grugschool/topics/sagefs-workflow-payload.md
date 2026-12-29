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

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="the keyboard leaves typing alone, and the workflow rides the signal payload" data-config="%5B%7B%22title%22%3A%22Keyboard%20navigation%22%2C%22detail%22%3A%22The%20keyboard%20handler%20leaves%20text%20entry%20and%20native%20controls%20alone.%22%7D%2C%7B%22title%22%3A%22Post%20payload%22%2C%22detail%22%3A%22The%20workflow%20picker%20sets%20%24workflowTarget%20before%20its%20post%2C%20because%20Datastar's%20second%20%40post%20argument%20holds%20request%20options%20and%20an%20arbitrary%20key%20there%20is%20silently%20dropped.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/cadence-b-shell-morph.svg" alt="One main region morphs in place while the shell keeps scripts, banners and browser-owned signals around it.">
<figcaption>The keyboard handler and workflow picker work inside the browser-owned shell that survives each morph.</figcaption>
</figure>

## why

The keyboard handler leaves text entry and native controls alone (`SageFs/Dashboard.fs:284#adjustment`).

<details class="why-more">
<summary>more explanation and source anchors</summary>

A shortcut that fires while a person types into the code box would steal a keystroke the person meant for the session, so the handler checks what the focus is before it acts.

The workflow picker sets `$workflowTarget` before its post, because Datastar's second `@post` argument holds request options and an arbitrary key there is silently dropped (`SageFs/DashboardTypes.fs:340#WorkflowTarget`). Setting the signal puts the value into `@post`'s default payload, the current filtered signal set, and the server reads it back by name (`SageFs/Dashboard.fs:2347#Signals.WorkflowTarget`). The same `$sig = value` idiom the cursor-position tracker already uses carries the pick.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Keyboard%20navigation%22%2C%22detail%22%3A%22A%20shortcut%20handler%20with%20no%20focus%20check%20turns%20a%20jump%20key%20into%20a%20letter%20in%20the%20code%20box.%22%7D%2C%7B%22title%22%3A%22Post%20payload%22%2C%22detail%22%3A%22A%20workflow%20value%20written%20as%20an%20arbitrary%20key%20in%20%40post%20options%20never%20reaches%20the%20server.%22%7D%2C%7B%22title%22%3A%22Keyboard%20navigation%22%2C%22detail%22%3A%22A%20server%20that%20guesses%20the%20target%20from%20the%20active%20pointer%20retargets%20another%20tab's%20session.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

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

<figure class="thesis-diagram">
  <img src="art/hero-sagefs.svg" alt="Three client slips feed one daemon in the centre, with three workers beneath it and an isolated FSI host behind a process boundary; dotted lines carry HTTP and SSE snapshots between daemon and clients.">
  <figcaption>A client's posted pick crosses HTTP into the daemon, which reads the signal by name.</figcaption>
</figure>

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
