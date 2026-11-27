---
tier: 4
concepts: state-said-once, signal-not-morph, stale-refusal
covers: SageFs/LiveBindingsTweakView.fs
---

# a row says what it knows, and the file has the last word

## why

A live binding row shows what it knows and offers the one control that can change it. The persistence state is said in words by one exhaustive function, so a state cannot be added without deciding how it reads (SageFs/LiveBindingsTweakView.fs:2#persistence). That function also decides the tone and the sentence of advice beside the label. A row that cannot be tweaked says why, instead of showing a control that does nothing (SageFs/LiveBindingsTweakView.fs:3#deciding). The reader gets a page where every control has a reason to be there.

What the person is dragging lives in a client signal. The controls are Datastar's typed helpers and nothing else (SageFs/LiveBindingsTweakView.fs:5#helpers). The client counts steps in one signal per row, and the daemon turns the count into the literal with the same pure function the tests pin (SageFs/LiveBindingsTweakView.fs:8#literalAfter). Because the count lives in a signal, the one main morph never undoes it. What the file holds stays the server's, so the morph after a write shows the truth (SageFs/LiveBindingsTweakView.fs:9#truth).

A write is checked against the address it was drawn from. A row remembers the text it showed, and a file that changed underneath it turns the write into a refusal that says nothing was written (SageFs/LiveBindingsTweakView.fs:241#stale.Seen.Text). The refusal names what the row showed and what the file holds now. The reader gets a page that never writes a value onto a line whose text it has not seen.

## what breaks

A new persistence state without a new saying makes the compiler stop, which is the point. A fallback that prints the case name turns that stop into a page that speaks in code.

A drag value kept only on the server is overwritten by the next morph, so the knob jumps back mid-drag. Keep the in-flight value in the signal the morph leaves alone.

A write at a remembered line number lands on different text when the file changed, and the person's value overwrites a line they never saw. The stale check is the only thing between the row and the wrong line.

## where it fits

Read `.grugschool/start.md` first. Then read `SageFs/LiveBindingsTweakView.fs` from the signals through `describe`, and keep the pure state types in `SageFs.Features.Tweak.BindingTweak` beside it: the view renders a state that another module decides. This topic sits in the dashboard: the same page shell and the same single morph carry these rows, and the dashboard topic explains that morph.

## try it

Print the one function that says every state:

```proof
sed -n '175,190p' SageFs/LiveBindingsTweakView.fs
---
/// The one exhaustive saying of a state: a short label for the chip, a tone, and a sentence that says what is true and what to do.
let describe (state: PersistenceState) : Described =
  match state with
  | PersistenceState.InSource place ->
    { Label = tagLabel StateTag.InSource
      Tone = Tone.Good
      Detail = sprintf "%s is %s in %s. A change here is written to that file." (SourceRef.addressText place) place.Text (whereOf place) }
  | PersistenceState.NotInAFile NotInFileWhy.NoOwnedFileBindsIt ->
    { Label = tagLabel StateTag.NotInAFile
      Tone = Tone.Quiet
      Detail = "Bound in the REPL. No file of this session holds a literal, a record field or a formula by this name, so there is nothing to save it to." }
  | PersistenceState.NotInAFile(NotInFileWhy.OwnedFilesUnknown reason) ->
    { Label = tagLabel StateTag.FilesUnknown
      Tone = Tone.Notice
      Detail =
        sprintf "The session's files could not all be read, so the pane cannot say whether one holds this. The problem: %s. This row has no control until the files read cleanly, so fix the file it names." reason }
```

Every arm returns a label, a tone and a sentence. Add a state and the match stops compiling.

Print the signals the row stages before it posts:

```proof
sed -n '60,74p' SageFs/LiveBindingsTweakView.fs
---
  /// The initial value of every staging signal, for the page shell.
  let initial : XmlAttribute list =
    [ Ds.signal (Row, "")
      Ds.signal (File, "")
      Ds.signal (Address, "")
      Ds.signal (Seen, "")
      Ds.signal (SeenText, "")
      Ds.signal (Verb, "")
      Ds.signal (Value, "")
      Ds.signal (LimLow, "")
      Ds.signal (LimHigh, "")
      Ds.signal (LimStep, "")
      Ds.signal (Via, "")
      Ds.signal (Batch, "")
      Ds.signal (Adopt, "") ]
```

`Row` names the row and `Seen` carries the text the row showed, which is the fact the stale check compares later. Move the drag count out of a signal and into the model, and the morph has a value to overwrite.

Print the refusal that keeps a write off a stale line:

```proof
sed -n '233,241p' SageFs/LiveBindingsTweakView.fs
---
  | PersistenceState.StaleAddress stale ->
    let nowText =
      match stale.Now with
      | StaleNow.Edited(text, _) -> sprintf "the file now holds %s" text
      | StaleNow.MovedTo candidate -> sprintf "the same expression is now at %s" (NudgeAddress.format candidate)
      | StaleNow.Gone reason -> sprintf "that expression is gone: %s" reason
    { Label = tagLabel StateTag.FileChanged
      Tone = Tone.Bad
      Detail = sprintf "The file changed after this row was drawn. The row showed %s, and %s. Nothing was written." stale.Seen.Text nowText }
```

The three `StaleNow` cases cover the ways a file moves: new text, the same expression somewhere else, or no expression at all. Each one refuses, and the sentence says so.
