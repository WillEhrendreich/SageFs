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

## why

One `ThemeConfig` becomes CSS custom properties, and the page repaints because every colour reads a root variable (`SageFs/Theme.fs:157#toCssVariables`). The style element rewrites the properties and the browser follows them, so one theme change is one style write and no per-element colour touches.

An unknown preset is refused before a saved name reaches later tabs (`SageFs/ThemePresets.fs:122#spelling`, `SageFs/ThemePresets.fs:123#directory`). The dashboard writes a saved name into the page of every later tab for that directory, so a name that is not a preset is never saved and never drawn. The refusal names the theme and the themes there are.

## what breaks

A hard-coded colour survives a theme change, because the style write reaches only the properties. Every surface reads the same root variables or the next theme leaves it behind.

A saved unknown theme reaches every later tab, so one bad name turns into a page that cannot render its own colours. The preset table refuses the name before it is saved.

A per-element repaint turns one theme change into one write per element. The properties are the single place the colour decision lands.

## where it fits

Read `sagefs-dashboard-shell` for the shell the style element sits in, and `sagefs-encoding-sinks` for why theme values are code the school wrote rather than text a session named. `sagefs-workflow-payload` shows how the theme pick travels to the server.

<figure class="thesis-diagram">
  <img src="art/cadence-b-shell-morph.svg" alt="A dashboard shell holds signalled canisters and banners outside one dashed main window that an SSE push morphs into place.">
  <figcaption>The style element sits in the shell that a morph leaves alone.</figcaption>
</figure>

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
