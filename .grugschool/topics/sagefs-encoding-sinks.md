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

## why

<figure class="toy-figure" data-concepts="escape-once">
<div class="toy" data-toy="encoding-path" data-title="Follow the quotes in a session name"></div>
<figcaption>HTML text needs one encoding pass. A signal sits inside a JavaScript string inside an HTML attribute. Encode the inner string first.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

`UserText` marks outside text and the sinks take that type, so a raw string must be named before it reaches one (`SageFs/DashboardSinks.fs:24#private`). `Sink.signal` applies JavaScript-string encoding before attribute encoding (`SageFs/DashboardSinks.fs:139#Encode.jsInner`). HTML text, attributes and expressions need different escapes, and one raw Falco call cannot serve all three.

The page origin runs F#, so an unescaped value is no layout bug: a quote ending a quoted attribute, or a string ending a JavaScript literal, becomes code execution in the user's session. Sink order matters. A value encoded for HTML but dropped into a script context is live code.

</details>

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
