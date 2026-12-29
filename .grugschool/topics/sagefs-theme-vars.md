---
tier: 4
requires: browser-state-shell
concepts: theme-vars, preset-refusal
covers: SageFs/Theme.fs, SageFs/ThemePresets.fs
already: You know the dashboard's browser-owned state sits in a shell no morph can reset.
learns: This page reads the theme variables and presets, so you can say how one config write repaints the page and why an unknown preset name is refused before it is saved.
tools: proof, grill, quiz-why, fit-map
---

# one theme becomes root variables, and an unknown name is refused

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="one theme becomes root variables, and an unknown name is refused" data-config="%5B%7B%22title%22%3A%22Theme%20vars%22%2C%22detail%22%3A%22One%20ThemeConfig%20becomes%20CSS%20custom%20properties%2C%20and%20the%20page%20repaints%20because%20every%20colour%20reads%20a%20root%20variable.%22%7D%2C%7B%22title%22%3A%22Preset%20refusal%22%2C%22detail%22%3A%22An%20unknown%20preset%20is%20refused%20before%20a%20saved%20name%20reaches%20later%20tabs.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

One `ThemeConfig` becomes CSS custom properties, and the page repaints because every colour reads a root variable (`SageFs/Theme.fs:157#toCssVariables`).

<details class="why-more">
<summary>more explanation and source anchors</summary>

The style element rewrites the properties and the browser follows them, so one theme change is one style write and no per-element colour touches.

An unknown preset is refused before a saved name reaches later tabs (`SageFs/ThemePresets.fs:122#spelling`, `SageFs/ThemePresets.fs:123#directory`). The dashboard writes a saved name into the page of every later tab for that directory, so a name that is not a preset is never saved and never drawn. The refusal names the theme and the themes there are.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Theme%20vars%22%2C%22detail%22%3A%22A%20hard-coded%20colour%20survives%20a%20theme%20change%2C%20because%20the%20style%20write%20reaches%20only%20the%20properties.%22%7D%2C%7B%22title%22%3A%22Preset%20refusal%22%2C%22detail%22%3A%22A%20saved%20unknown%20theme%20reaches%20every%20later%20tab%2C%20so%20one%20bad%20name%20turns%20into%20a%20page%20that%20cannot%20render%20its%20own%20colours.%22%7D%2C%7B%22title%22%3A%22Theme%20vars%22%2C%22detail%22%3A%22A%20per-element%20repaint%20turns%20one%20theme%20change%20into%20one%20write%20per%20element.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

A hard-coded colour survives a theme change, because the style write reaches only the properties.

<details class="breaks-more">
<summary>more failure modes</summary>

Every surface reads the same root variables or the next theme leaves it behind.

A saved unknown theme reaches every later tab, so one bad name turns into a page that cannot render its own colours. The preset table refuses the name before it is saved.

A per-element repaint turns one theme change into one write per element. The properties are the single place the colour decision lands.

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

Read `sagefs-dashboard-shell` for the shell the style element sits in, and `sagefs-encoding-sinks` for why theme values are code the school wrote rather than text a session named. `sagefs-workflow-payload` shows how the theme pick travels to the server.


## try it

The theme becomes one property per colour, in one string the style element can swap wholesale.

the decisive line is SageFs/Theme.fs:157#toCssVariables.

```proof
sed -n '156,165p' SageFs/Theme.fs
---
  /// Generate CSS custom properties from a theme config (hex passthrough).
  let toCssVariables (theme: ThemeConfig) : string =
    [| sprintf "--fg-default: %s;" theme.FgDefault
       sprintf "--fg-dim: %s;" theme.FgDim
       sprintf "--fg-green: %s;" theme.FgGreen
       sprintf "--fg-red: %s;" theme.FgRed
       sprintf "--fg-yellow: %s;" theme.FgYellow
       sprintf "--fg-cyan: %s;" theme.FgCyan
       sprintf "--fg-blue: %s;" theme.FgBlue
       sprintf "--fg-magenta: %s;" theme.FgMagenta
```

A name that matches no preset is refused with the names that exist, before anything is saved.

the decisive line is SageFs/ThemePresets.fs:126#preset.Equals.

```proof
sed -n '121,129p' SageFs/ThemePresets.fs
---

  /// The preset a theme name means, in the preset's own spelling, matched without regard to case. Anything else is
  /// refused: the dashboard writes a saved name into the page of every later tab for that directory, so a name that is not
  /// a preset is never saved and never drawn.
  let known (name: string) : Result<string, UnknownTheme> =
    match all |> List.tryFind (fun (preset, _) -> preset.Equals(name, System.StringComparison.OrdinalIgnoreCase)) with
    | Some(preset, _) -> Ok preset
    | None -> Error(UnknownTheme(match isNull name with | true -> "" | false -> name))

```

</details>
