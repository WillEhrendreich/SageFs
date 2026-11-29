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

Computed text crosses named encoding sinks. `UserText` marks outside text, and the sinks take it in that type, so a raw string has to be named as text before it reaches one (`SageFs/DashboardSinks.fs:24#private`). `Sink.signal` applies JavaScript-string encoding before attribute encoding (`SageFs/DashboardSinks.fs:139#Encode.jsInner`). HTML text, attributes and expressions need different escapes, so one raw Falco call cannot serve all three.

The page origin runs F#, so an unescaped value is not a layout bug: a quote that ends a quoted attribute value, or a string that ends a JavaScript literal, becomes code execution in the user's session. The sink order matters as much as the sinks themselves. A value encoded for HTML but dropped into a script context is still live code.

<figure class="thesis-diagram">
  <img src="art/cadence-b-shell-morph.svg" alt="A dashboard shell holds signal canisters, banners and a clock outside one dashed main window that an SSE push morphs into place.">
  <figcaption>Outside text lands in the shell's signals and in the region the stream morphs, so each context needs its own sink.</figcaption>
</figure>

## what breaks

A raw computed attribute can end a quoted value. A raw computed signal can end a JavaScript string. Both mistakes become code execution in the user's session, so the sinks refuse raw strings by type.

An encoding done once and reused in another context re-escapes in the wrong grammar. A value that is safe as HTML text can still close a script string. Each context gets its own sink call at the place the value enters it.

A helper that takes a plain string invites the next caller to skip the type. `UserText` makes the outside text explicit at every call site, and a source scan refuses computed values in raw renderer calls.

## where it fits

Read `sagefs-dashboard-shell` for the render this text enters, and `sagefs-route-refusal` for the refusal sentences that are themselves outside text once they name a session. `sagefs-theme-vars` shows the one kind of value that is allowed to be raw, because a theme is code the school wrote, not text a session named.

## try it

The signal sink encodes outside text for a JavaScript string and then for the attribute that carries it. The type stops a raw string from reaching either call.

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
