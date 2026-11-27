# Docs freshness and style findings

Librarian pass over the docs, 2026-11-20. Each entry names the claim or phrase, the
file and line it sits on, and the in-repo source that proves it wrong or out of voice.

## Stale claims

### 1. "the latest release is v0.6.909, and master is at it"

- File: `docs/progress.md`, line 3.
- Claim: the latest release is v0.6.909 and master is at it.
- Proof it is stale: `Directory.Build.props` line 29 pins `<Version>0.6.957</Version>`.
  `git log --oneline -1` shows `e5d19a12 chore: release v0.6.957`. The newest tag in the
  repo is `v0.6.950` (`git tag --sort=-v:refname`). Master is at 0.6.957, not 0.6.909.
- The same paragraph points readers at `git log v0.6.909 --oneline` for recent commits;
  the newest tag is now v0.6.950, so that example is stale too.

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

### 5. Repeated provider-error sentence in pure-outcome-scoring.md

- File: `.grugschool/topics/pure-outcome-scoring.md`, line 14.
- Phrase: "A provider error wins only when the oracle has not passed."
- Proof: the sentence before it already states that rule and cites
  `scripts/lemmings/LemScore/Classify.fs:327#ProviderQuota`. The proof block in
  the same doc shows the one guard at `Classify.fs:326#oraclePassed`. The second
  sentence adds no fact, so it goes.

## Broken relative links

None found. The link checker resolved every relative Markdown link in `docs/` and the
root Markdown files. `docs/warmup-design-next.md` links to `fsi%20warmup.md`, which
resolves to the real file `docs/fsi warmup.md`; the `%20` is a URL-encoded space and the
link is not broken.
