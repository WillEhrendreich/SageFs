---
tier: 4
concepts: one-morph, escape-once, name-the-session, theme-vars
covers: SageFs/DashboardTypes.fs, SageFs/DashboardFragments.fs, SageFs/Dashboard.fs, SageFs/dashboard.css
---

# the page is a render of state, and every route names its session

## why

The dashboard follows one rendering rule. The server renders the entire page from state on every push (SageFs/Dashboard.fs:8#PRINCIPLE). There is one main region, and Datastar diffs it (SageFs/Dashboard.fs:9#diffs). Every state change flows through that single morph (SageFs/Dashboard.fs:28#flows), and the source says plainly not to add per-element patches (SageFs/Dashboard.fs:30#DIVERGE). A complete render cannot leave a stale fragment, because no fragment survives a push.

Computed text reaches the document through one encoder. `htmlEscape` covers the five characters that can open a tag, close a quoted attribute or start an entity (SageFs/DashboardFragments.fs:27#That), so the result is inert in text and in quoted values (SageFs/DashboardFragments.fs:32#security). `textEnc` is the one place a runtime string reaches `Text.raw` (SageFs/DashboardFragments.fs:36#messages), and a structural test holds that line (SageFs/DashboardFragments.fs:38#DashboardEscapingTests). Falco's own encoder also entity-encodes every character at or above U+00A0, which rewrites benign text (SageFs/DashboardFragments.fs:30#WebUtility).

Session choice is a decision. A mutating, session-scoped route takes an explicit session id, and resolution is delegated to the shared pure function (SageFs/DashboardTypes.fs:31#Resolution). The ambiguous case refuses (SageFs/DashboardTypes.fs:38#caused), because most-recently-active is the ambient guess that caused the bug (SageFs/DashboardTypes.fs:39#refuses). One session and no id still succeeds, which keeps the single-client case working (SageFs/DashboardTypes.fs:101#unambiguous). The route target is a DU, and each refusal maps to one `SageFsError` (SageFs/DashboardTypes.fs:47#indistinguishable). `targetForRoute` projects the one rule (SageFs/DashboardTypes.fs:108#restating). A condition the resolver cannot raise fails loudly (SageFs/DashboardTypes.fs:137#invalidArg).

Theme is data too. The stylesheet holds Kanagawa fallbacks that a `<style id="theme-vars">` element overrides once SSE arrives (SageFs/dashboard.css:11#overridden). Secondary text uses a colour checked for AA contrast on all three surfaces it sits on (SageFs/dashboard.css:19#surfaces). The theme element is rendered from the preset table (SageFs/DashboardFragments.fs:140#toCssVariables).

## what breaks

A per-element patch reintroduces the question the whole design removes: which element changed. A missed target leaves the page inconsistent with the model, and the browser console fills with patch errors.

A second escaping path lets one fragment ship an unescaped computed string. The safe path already exists, so the second path only adds a place to forget.

A mutating route that falls back to the active pointer lands on another client's session when two clients are connected. The refusal tells the caller which sessions exist, so the caller can name one.

A colour written into a fragment bypasses the theme variables, so it keeps its old value when the theme changes. Put colours in the root variables.

## where it fits

Read .grugschool/start.md first, then `SageFs/DashboardTypes.fs` for the routing decision, `SageFs/DashboardFragments.fs` for the fragment builders, `SageFs/Dashboard.fs` for the shell and the push, and `SageFs/dashboard.css` for the variables. This topic sits between the Elm model and the browser: the model supplies the snapshot, the fragments render it, and the SSE morph replaces the main region.

## try it

Open `SageFs/DashboardFragments.fs` at `htmlEscape`. The encoder is the same one the attribute sinks use (SageFs/DashboardFragments.fs:32#security). Run the proof and read the two definitions: a computed string reaches `Text.raw` only through `htmlEscape`.

```proof
sed -n '33,39p' SageFs/DashboardFragments.fs
---
let htmlEscape (s: string) : string = DashboardSinks.Encode.html s

/// Text node for any runtime string (session ids, dirs, project names,
/// messages, eval output). The ONE place a computed string reaches
/// `Text.raw` — every other `Text.raw` in the dashboard takes a string
/// literal, which DashboardEscapingTests enforces structurally.
let textEnc (s: string) : XmlNode = Text.raw (htmlEscape s)
```

Now add a fragment that calls `Text.raw` with a session id. `DashboardEscapingTests` fails, and the failure names the new line.
