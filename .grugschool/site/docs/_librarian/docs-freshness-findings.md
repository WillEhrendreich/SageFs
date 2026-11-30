# Docs freshness and style findings

Librarian pass over the docs, 2026-11-29. Each entry names the claim or phrase, the
file and line it sits on, and the in-repo source that proves it wrong or out of voice.

## Stale claims

### 1. "master is at v0.6.1015" in progress.md

- File: `docs/progress.md`, line 3.
- Claim: master is at v0.6.1015.
- Proof it is stale: `Directory.Build.props` line 29 pins `<Version>0.6.1016</Version>`.
  The release bump just before the current head is `dd09e945 chore: release v0.6.1016`.
  Master is at 0.6.1016, not 0.6.1015.
- The page already names the newest tag as v0.6.960, which matches
  `git tag --sort=-v:refname`, so the tag and the `git log` example stay as they are.

## AI-slop phrases (marketing register)

The repo rule is `AGENTS.md` "Writing: no slop" (lines 206-213), which bans marketing
register and points at the catalogue in `~/.claude/CLAUDE.md` ("Writing: no slop").

### 2. "A supercharged F# Interactive session"

- File: `docs/workflow-modes.md`, line 52.
- Phrase: "supercharged".
- Proof: `~/.claude/CLAUDE.md` lists "supercharge" under "No marketing register".

### 3. "Crucially, the cost was near zero"

- File: `docs/ecosystem-compatibility.md`, line 253.
- Phrase: "Crucially".
- Proof: `~/.claude/CLAUDE.md` lists "crucial" under "No marketing register".

### 4. "The short version is that" in vs-dotnet-watch.md

- File: `docs/vs-dotnet-watch.md`, line 3.
- Phrase: "The short version is that".
- Proof: Will's revised voice removes staged "short version" openers. Fixed by stating the two behaviours directly.

## Broken relative links

None found. The link checker resolved every relative Markdown link in `docs/` and the
root Markdown files. `docs/warmup-design-next.md` links to `fsi%20warmup.md`, which
resolves to the real file `docs/fsi warmup.md`; the `%20` is a URL-encoded space and the
link is not broken.
