---
tier: 4
requires: one-morph
concepts: escape-once, user-text-type
covers: SageFs/DashboardSinks.fs
already: You know the dashboard's main region is server-rendered and morphed into place.
learns: This page reads the encoding sinks, so you can say why outside text has its own type and why HTML, attribute and JavaScript contexts escape differently.
tools: proof, grill, quiz-why, fit-map
---

# outside text crosses one named sink for the context it reaches

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="outside text crosses one named sink for the context it reaches" data-config="%5B%7B%22title%22%3A%22Escape%20once%22%2C%22detail%22%3A%22The%20page%20origin%20runs%20F%23%2C%20so%20an%20unescaped%20value%20is%20no%20layout%20bug%3A%20a%20quote%20ending%20a%20quoted%20attribute%2C%20or%20a%20string%20ending%20a%20JavaScript%20literal%2C%20becomes%20code%20execution%20in%E2%80%A6%22%7D%2C%7B%22title%22%3A%22User%20text%20type%22%2C%22detail%22%3A%22Computed%20text%20crosses%20named%20encoding%20sinks.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

Computed text crosses named encoding sinks.

<details class="why-more">
<summary>more explanation and source anchors</summary>

`UserText` marks outside text and the sinks take that type, so a raw string must be named before it reaches one (`SageFs/DashboardSinks.fs:24#private`). `Sink.signal` applies JavaScript-string encoding before attribute encoding (`SageFs/DashboardSinks.fs:139#Encode.jsInner`). HTML text, attributes and expressions need different escapes, and one raw Falco call cannot serve all three.

The page origin runs F#, so an unescaped value is no layout bug: a quote ending a quoted attribute, or a string ending a JavaScript literal, becomes code execution in the user's session. Sink order matters. A value encoded for HTML but dropped into a script context is live code.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Escape%20once%22%2C%22detail%22%3A%22A%20raw%20attribute%20can%20end%20a%20quoted%20value%3B%20a%20raw%20signal%20can%20end%20a%20JavaScript%20string.%22%7D%2C%7B%22title%22%3A%22User%20text%20type%22%2C%22detail%22%3A%22Reusing%20one%20encoding%20in%20another%20context%20re-escapes%20in%20the%20wrong%20grammar%3A%20safe%20HTML%20text%20can%20still%20close%20a%20script%20string.%22%7D%2C%7B%22title%22%3A%22User%20text%20type%22%2C%22detail%22%3A%22A%20helper%20taking%20a%20plain%20string%20invites%20the%20next%20caller%20to%20skip%20the%20type.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A raw attribute can end a quoted value; a raw signal can end a JavaScript string.

<details class="breaks-more">
<summary>more failure modes</summary>

Both mistakes become code execution, so the sinks refuse raw strings by type.

Reusing one encoding in another context re-escapes in the wrong grammar: safe HTML text can still close a script string. Each context gets its own sink call where the value enters.

A helper taking a plain string invites the next caller to skip the type. `UserText` makes outside text explicit at every call site, and a source scan refuses computed values in raw calls.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-dashboard-shell` for the render this text enters, and `sagefs-route-refusal` for the refusal sentences that are themselves outside text once they name a session. `sagefs-theme-vars` shows the one value allowed raw: a theme is school code, not session text.

## try it

The signal sink encodes outside text for a JavaScript string, then for its attribute. The type stops a raw string reaching either call.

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

</details>
