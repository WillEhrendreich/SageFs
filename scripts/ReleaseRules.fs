/// The pure decisions behind the release scripts: bump-version.fsx, pre-push.fsx and local-gate.fsx.
///
/// Pure: strings and values in, values out. No IO and no clock in here, so SageFs.Tests compiles this same
/// file and tests it (ReleaseRulesTests.fs), and the scripts `#load` it and do the IO around it. It must stay
/// standalone: no `Timeouts`, no `SageFs.Json`, nothing past FSharp.Core and the BCL, because a script that
/// loads it has no other SageFs file to resolve them from (see StandaloneSourceTests).
module ReleaseRules

open System
open System.Security.Cryptography
open System.Text
open System.Text.RegularExpressions

// ── versions ─────────────────────────────────────────────────────────────────

let private versionTag = Regex(@"<Version>([^<]+)</Version>", RegexOptions.Compiled)

/// The `<Version>` a Directory.Build.props text carries, if it carries one.
let versionIn (propsText: string) : string option =
  match versionTag.Match propsText with
  | m when m.Success -> Some m.Groups[1].Value
  | _ -> None

let private runs = Regex(@"\d+|\D+", RegexOptions.Compiled)

/// Digit runs compared as numbers (by length once leading zeros are gone, then by digits, so no run is ever
/// too big to compare), anything else ordinally.
let private compareRun (a: string) (b: string) : int =
  match Char.IsDigit a[0] && Char.IsDigit b[0] with
  | false -> String.CompareOrdinal(a, b)
  | true ->
    let a, b = a.TrimStart '0', b.TrimStart '0'
    match compare a.Length b.Length with
    | 0 -> String.CompareOrdinal(a, b)
    | byLength -> byLength

/// Version order the way `sort -V` gave it, which is what the pre-push hook used: run by run, numbers as
/// numbers, so 0.6.9 < 0.6.10, and a version that is a prefix of another is the lower one.
let compareVersions (a: string) (b: string) : int =
  let left = [ for m in runs.Matches a -> m.Value ]
  let right = [ for m in runs.Matches b -> m.Value ]
  let rec go (l: string list) (r: string list) =
    match l, r with
    | [], [] -> 0
    | [], _ -> -1
    | _, [] -> 1
    | x :: xs, y :: ys ->
      match compareRun x y with
      | 0 -> go xs ys
      | other -> sign other
  go left right

/// Whether `pushed` is a higher version than `published`. Equal is not higher: NuGet's --skip-duplicate turns a
/// repeated version into a release that publishes nothing and still goes green.
let raisesVersion (pushed: string) (published: string) : bool =
  pushed <> published && compareVersions pushed published > 0

/// Why a version could not be bumped.
type BumpError =
  | NotMajorMinorPatch of version: string

/// `major.minor.patch` with the patch one higher. Anything that is not three dot-separated parts with a numeric
/// last one is refused rather than guessed at.
let bumpPatch (version: string) : Result<string, BumpError> =
  match version.Split '.' with
  | [| major; minor; patch |] ->
    match Int32.TryParse patch with
    | true, n when n >= 0 -> Ok(sprintf "%s.%s.%d" major minor (n + 1))
    | _ -> Error(NotMajorMinorPatch version)
  | _ -> Error(NotMajorMinorPatch version)

/// Directory.Build.props with its `<Version>` moved from `current` to `next`, first occurrence only. Nothing
/// else in the file is touched.
let withPropsVersion (current: string) (next: string) (propsText: string) : string =
  let old = sprintf "<Version>%s</Version>" current
  match propsText.IndexOf(old, StringComparison.Ordinal) with
  | -1 -> propsText
  | at -> propsText.Substring(0, at) + sprintf "<Version>%s</Version>" next + propsText.Substring(at + old.Length)

let private packageVersion = Regex("\"version\": \"[^\"]*\"", RegexOptions.Compiled)

/// The vscode extension's package.json with its first `"version": "..."` set to `next`, the rest of the text
/// byte for byte as it was.
let withPackageVersion (next: string) (packageJson: string) : string =
  packageVersion.Replace(packageJson, sprintf "\"version\": \"%s\"" next, 1)

/// The root `VERSION` file: one plain line naming the version this checkout is on, for tools outside the build that
/// read a file. Directory.Build.props stays the one authority; `bump-version.fsx` rewrites both, and the
/// "one version everywhere" tests refuse a checkout where they disagree.
let versionFileText (version: string) : string = sprintf "sagefs %s\n" version

let private versionFileLine = Regex("^sagefs\\s+([^\\s#]+)\\s*$", RegexOptions.Compiled)

/// The version a plain `sagefs <version>` file names. None when its text names none.
let versionFileIn (text: string) : string option =
  match versionFileLine.Match(text.Trim()) with
  | m when m.Success -> Some m.Groups[1].Value
  | _ -> None

/// `.grugschool/source-versions.tsv` with the `sagefs` row's version set to `next`, the rest of
/// the text (header, evidence column, other rows) byte for byte as it was. None when the table
/// has no `sagefs` row — the school pin reads this row, so a missing row is drift the bump must
/// refuse rather than silently leave behind (0.6.1025 bumped VERSION while this row stayed on
/// 0.6.1023, and the downstream school pin could not tell which revision it was looking at).
let withSourceVersionsVersion (next: string) (text: string) : string option =
  let mutable found = false
  let rewritten =
    text.Split('\n')
    |> Array.map (fun line ->
      match line.Split('\t') with
      | [| "sagefs"; _version; evidence |] ->
        found <- true
        String.Join("\t", [| "sagefs"; next; evidence |])
      | _ -> line)
  match found with
  | true -> Some(String.Join("\n", rewritten))
  | false -> None

/// The text of sagefs.nvim's `lua/sagefs/version.lua` for a release. `sync-nvim-version.fsx` is the only writer; the
/// publish workflow only checks (`sync-nvim-version.fsx -- --check`).
let pluginVersionFile (version: string) : string = sprintf "return \"%s\"\n" version

let private pluginVersionLine = Regex("^\\s*return\\s+[\"']([0-9][^\"']*)[\"']", RegexOptions.Multiline ||| RegexOptions.Compiled)

/// The version a plugin version file names, written with either quote style. None when it names none.
let pluginVersionIn (text: string) : string option =
  match pluginVersionLine.Match text with
  | m when m.Success -> Some m.Groups[1].Value
  | _ -> None

// ── the pre-push hook ────────────────────────────────────────────────────────

/// The all-zero sha git uses for "no such ref" in a push line.
let zeroSha = String('0', 40)

/// One line git feeds a pre-push hook: `<local ref> <local sha> <remote ref> <remote sha>`.
type PushedRef = { LocalRef: string; LocalSha: string; RemoteRef: string; RemoteSha: string }

let parsePushLine (line: string) : PushedRef option =
  match line.Split([| ' '; '\t' |], StringSplitOptions.RemoveEmptyEntries) with
  | [| localRef; localSha; remoteRef; remoteSha |] ->
    Some { LocalRef = localRef; LocalSha = localSha; RemoteRef = remoteRef; RemoteSha = remoteSha }
  | _ -> None

/// GitHub's hard limit for one file, applied to every commit a push carries. A blob over it is refused
/// with GH001, and the refusal covers the whole push, not the one file.
let githubBlobLimitBytes : int64 = 100L * 1024L * 1024L

/// One file the push would carry that the server will refuse.
type OversizedBlob =
  { /// The path the blob had in the commit that carried it.
    Path: string
    Bytes: int64 }

/// Roots whose changes never ship in the product, so a range touching only them is not a release.
/// The school under .grugschool/ is educational content about the product, kept current by its own
/// lifecycle: it advances as lessons improve, independently of product releases.
let private nonProductRoots = [ ".grugschool/"; "docs/"; "scripts/"; "SageFs.Tests/"; ".github/"; ".claude/" ]

/// Root files that describe the repository rather than ship in it.
let private nonProductFiles = [ "README.md"; "AGENTS.md"; "CLAUDE.md"; ".gitignore"; ".gitattributes"; "LICENSE"; "LICENSE.md" ]

/// Whether one changed path ships in the product. Anything outside the non-product roots and files is a
/// product path, so a new shipped tree holds the raise by default. This is the release boundary: product
/// version belongs to the product's own development process, and school-only work never forces a release.
let isProductPath (path: string) : bool =
  let normalized =
    let p = path.Replace('\\', '/')
    if p.StartsWith "./" then p.Substring 2 else p
  let nonProduct =
    List.contains normalized nonProductFiles
    || (nonProductRoots |> List.exists (fun root -> normalized.StartsWith root))
  not nonProduct

/// Whether a pushed range must raise the product version. A range git cannot read (None) fails closed
/// and requires the raise; a readable range requires it exactly when it carries a product path.
let requiresVersionRaise (changedPaths: string list option) : bool =
  match changedPaths with
  | None -> true
  | Some paths -> paths |> List.exists isProductPath

/// What the hook knows about the world, handed in so the decision stays pure.
type PushFacts =
  { /// The `<Version>` a commit carries; None when it cannot be read.
    VersionAt: string -> string option
    /// Whether the local gate recorded a pass for this commit.
    HasPass: string -> bool
    /// SAGEFS_SKIP_GATE=1.
    SkipGate: bool
    /// How many release commits the pushed range adds. One push to master is one release: the pipeline
    /// publishes the version at the tip, so a range carrying two releases loses the first one silently.
    ReleaseCountInRange: (string -> string -> int)
    /// Blobs over githubBlobLimitBytes that the pushed range carries but the remote does not have. The
    /// server rejects the whole push for one of these, and removing the file in a later commit does not
    /// help: the blob is still in a commit the push carries.
    OversizedBlobsInRange: (string -> string -> OversizedBlob list)
    /// The paths the pushed range changes, by merge-base diff; None when git cannot name the range.
    /// A range carrying no product path is school, docs, tooling or tests work and needs no version raise.
    ProductPathsChangedInRange: (string -> string -> string list option) }

/// What the hook says about one pushed ref.
type PushVerdict =
  | NotMaster
  | Deleting
  | RepeatsVersion of sha: string * pushed: string * published: string
  | StackedReleases of sha: string * count: int
  | OversizedObjects of sha: string * blobs: OversizedBlob list
  | AlreadyGated
  | SkippedGate of sha: string
  | NotGated of sha: string
  /// The range carries no product path, so the product gate has nothing to prove about it: the school
  /// check at regeneration and the CI gate on the pushed tip are its relevant validation.
  | SchoolOnly of sha: string

/// Only a push to master is checked. A master push carrying product paths must raise the version (checked
/// first, and a refusal ends the ref there); a push whose range touches only school content, docs, scripts
/// and tests carries no release and needs no raise. The push must carry ONE release (the pipeline publishes
/// the version at the tip, so a second release in the same push never reaches NuGet), and a product push
/// must be a commit the gate has passed, unless the override is set. A school-only push needs no product
/// gate pass: it ships no product code, so the school check at regeneration and the CI gate on the pushed
/// tip are its relevant validation, and no logged override is spent on it.
let judgePush (facts: PushFacts) (push: PushedRef) : PushVerdict =
  match push.RemoteRef = "refs/heads/master", push.LocalSha = zeroSha with
  | false, _ -> NotMaster
  | _, true -> Deleting
  | true, false ->
    let rangePaths =
      match push.RemoteSha <> zeroSha with
      | true -> facts.ProductPathsChangedInRange push.RemoteSha push.LocalSha
      | false -> None
    let needsRaise = push.RemoteSha <> zeroSha && requiresVersionRaise rangePaths
    let schoolOnly =
      match rangePaths with
      | Some paths -> not (paths |> List.exists isProductPath)
      | None -> false
    let repeated =
      match needsRaise, facts.VersionAt push.LocalSha, facts.VersionAt push.RemoteSha with
      | true, Some pushed, Some published when not (raisesVersion pushed published) -> Some(pushed, published)
      | _ -> None
    match repeated with
    | Some(pushed, published) -> RepeatsVersion(push.LocalSha, pushed, published)
    | None ->
      // The first push to master has no range to count: every commit in it is new, and only one release can
      // ever be in a tip that was just created.
      let stacked =
        match push.RemoteSha <> zeroSha with
        | true ->
          let count = facts.ReleaseCountInRange push.RemoteSha push.LocalSha
          match count > 1 with
          | true -> Some count
          | false -> None
        | false -> None
      match stacked with
      | Some count -> StackedReleases(push.LocalSha, count)
      | None ->
        // Before the gate: a push the server will refuse wastes the gate that just passed.
        let oversized =
          match push.RemoteSha <> zeroSha with
          | true -> facts.OversizedBlobsInRange push.RemoteSha push.LocalSha
          | false -> []
        match oversized with
        | _ :: _ -> OversizedObjects(push.LocalSha, oversized)
        | [] ->
          match facts.HasPass push.LocalSha, facts.SkipGate, schoolOnly with
          | true, _, _ -> AlreadyGated
          | false, true, _ -> SkippedGate push.LocalSha
          | false, false, true -> SchoolOnly push.LocalSha
          | false, false, false -> NotGated push.LocalSha

/// A refusal fails the push; everything else lets it through.
let refuses (verdict: PushVerdict) : bool =
  match verdict with
  | RepeatsVersion _
  | StackedReleases _
  | OversizedObjects _
  | NotGated _ -> true
  | NotMaster
  | Deleting
  | AlreadyGated
  | SchoolOnly _
  | SkippedGate _ -> false

let shortSha (sha: string) : string = sha.Substring(0, min 8 sha.Length)

/// What the hook prints to stderr for a verdict, one string per line.
let messagesFor (verdict: PushVerdict) : string list =
  match verdict with
  | NotMaster
  | Deleting
  | AlreadyGated -> []
  | SchoolOnly sha ->
    [ sprintf "pre-push: %s touches no product paths; the school check at regeneration and the CI gate are its validation." (shortSha sha) ]
  | RepeatsVersion(sha, pushed, published) ->
    [ sprintf "pre-push: %s is version %s, and master already has %s." (shortSha sha) pushed published
      "          a repeated version publishes nothing (NuGet --skip-duplicate) and still goes green."
      "          run: dotnet fsi scripts/ship.fsx       (bump + gate + push)"
      "          or:  dotnet fsi scripts/bump-version.fsx && git commit -- Directory.Build.props sagefs-vscode/package.json" ]
  | StackedReleases(sha, count) ->
    [ sprintf "pre-push: this push carries %d releases (%s), and only the last one can ship." count (shortSha sha)
      "          the pipeline publishes the version at the tip of master, so the earlier ones never reach NuGet."
      "          a bump a failed ship left behind is one of them. A plain ship now reuses a single bump, and names"
      "          the commands that drop the extra ones when there are several:"
      "          run: dotnet fsi scripts/ship.fsx" ]
  | OversizedObjects(sha, blobs) ->
    [ sprintf "pre-push: %s would carry %d file(s) over GitHub's 100 MB limit; the server refuses the whole push." (shortSha sha) blobs.Length
      for blob in blobs do
        sprintf "          %8.1f MB  %s" (float blob.Bytes / 1048576.0) blob.Path
      "          removing the file in a later commit does not help: the blob is in a commit this push carries."
      "          find the commit that added it: git log --oneline --diff-filter=A -- <path>"
      "          the fix is to drop it from the unpushed history, which needs the owner's approval and every"
      "          branch that sits on it rebased onto the new shas." ]
  | SkippedGate sha ->
    [ sprintf "pre-push: WARNING pushing ungated %s (SAGEFS_SKIP_GATE=1); the runner will gate it" (shortSha sha) ]
  | NotGated sha ->
    [ sprintf "pre-push: %s has not passed the local gate." (shortSha sha)
      "          run: dotnet fsi scripts/ship.fsx        (gate + push)"
      sprintf "          or:  dotnet fsi scripts/local-gate.fsx -- %s && git push" (shortSha sha) ]

// ── the release bump ─────────────────────────────────────────────────────────

/// The start of a release commit's subject. ship.fsx writes it, the pre-push hook counts it, and the bump plan
/// finds it: this is the one place the text lives.
let releaseSubjectPrefix = "chore: release v"

/// The subject of the commit that bumps the version to `version`.
let releaseSubject (version: string) : string = releaseSubjectPrefix + version

/// Whether a commit subject is a release commit's.
let isReleaseSubject (subject: string) : bool =
  subject.StartsWith(releaseSubjectPrefix, StringComparison.Ordinal)

/// The release commits in the output of `git log --format="%H %s"`, as full shas in the order git printed them.
/// A line with no subject, or a subject that only mentions the marker, is not one.
let releaseShasIn (log: string) : string list =
  log.Replace("\r\n", "\n").Split('\n')
  |> Array.choose (fun line ->
    match line.IndexOf ' ' with
    | -1 -> None
    | at when isReleaseSubject (line.Substring(at + 1)) -> Some(line.Substring(0, at))
    | _ -> None)
  |> List.ofArray

/// A version read from a commit's Directory.Build.props, or the fact that it could not be.
type VersionRead =
  | Read of version: string
  | Unreadable

/// What a plain `ship.fsx` does about the version, decided from the release commits still waiting to be pushed.
type BumpPlan =
  /// None waiting: bump, as ever.
  | BumpAnew
  /// One waiting, and it raises the published version: gate HEAD with it, add no second one.
  | ReuseBump of sha: string * version: string
  /// Several waiting: one push is one release, so refuse before any gate.
  | RefuseStacked of shas: string list
  /// One waiting, but it does not raise what is published, so it would publish nothing.
  | RefuseNotRaised of sha: string * version: string * published: string
  /// One waiting, and its Directory.Build.props carries no readable version.
  | RefuseUnreadable of sha: string

/// The plan for the release commits in `origin/master..HEAD`, oldest first. `published` is the version on
/// origin/master; when it cannot be read the waiting commit is reused, which is what the pre-push hook does too
/// (it refuses a repeat only when both versions are known).
let planBump (releasesOldestFirst: string list) (versionAt: string -> VersionRead) (published: VersionRead) : BumpPlan =
  match releasesOldestFirst with
  | [] -> BumpAnew
  | [ only ] ->
    match versionAt only, published with
    | Unreadable, _ -> RefuseUnreadable only
    | Read version, Read onMaster when not (raisesVersion version onMaster) -> RefuseNotRaised(only, version, onMaster)
    | Read version, _ -> ReuseBump(only, version)
  | several -> RefuseStacked several

/// The command that removes one commit from the branch and replays what came after it.
let dropCommitCommand (sha: string) : string = sprintf "git rebase --onto %s^ %s" sha sha

/// What ship prints about the plan, one string per line. A refusal ends with the commands that fix it. For a
/// stack it keeps the oldest bump and drops the others newest first, so each command names a sha the earlier
/// ones left alone, and no replay touches the version line a later bump had changed.
let bumpPlanMessages (plan: BumpPlan) : string list =
  match plan with
  | BumpAnew -> []
  | ReuseBump(sha, version) ->
    [ sprintf "ship: %s already carries the release bump to v%s and is not pushed yet." (shortSha sha) version
      "      gating HEAD with that bump in place, and not adding a second one." ]
  | RefuseStacked shas ->
    let oldest = List.head shas
    let extra = shas |> List.tail |> List.rev
    [ sprintf "ship: %d release commits are waiting to be pushed, and one push is one release: %s" shas.Length (shas |> List.map shortSha |> String.concat ", ")
      "      nothing was bumped or gated. The earlier ones never reach NuGet."
      sprintf "      keep the oldest, %s, and drop the others, newest first:" (shortSha oldest) ]
    @ (extra |> List.map (fun sha -> "        " + dropCommitCommand sha))
    @ [ "      then run dotnet fsi scripts/ship.fsx again; it gates HEAD with the bump that is left." ]
  | RefuseNotRaised(sha, version, published) ->
    [ sprintf "ship: %s is an unpushed bump to v%s, and origin/master is already at v%s." (shortSha sha) version published
      "      a repeated version publishes nothing (NuGet --skip-duplicate) and still goes green. Nothing was gated."
      sprintf "      drop it: %s" (dropCommitCommand sha)
      "      then run dotnet fsi scripts/ship.fsx again; it bumps from the version on master." ]
  | RefuseUnreadable sha ->
    [ sprintf "ship: %s is a release commit but its Directory.Build.props has no readable <Version>. Nothing was gated." (shortSha sha)
      sprintf "      drop it: %s" (dropCommitCommand sha)
      "      then run dotnet fsi scripts/ship.fsx again." ]

// ── the release package ─────────────────────────────────────────────────────

/// The entries whose DIRECTORY path repeats a block of segments back to back, or has an empty segment:
/// `host/runtimes/linux-x64/native/runtimes/linux-x64/native/libtree-sitter.so`, `pl/pl/…`,
/// `host//SageFs.Host.dll`. A repeated directory block is never a deliberate layout. It means a
/// `PackagePath` and a `Link` each carried the same directory, which is how the FSI host shipped:
/// 43.2 MB of native libraries and every locale satellite landed one level too deep. ci-pipeline's
/// verifyToolInstallable refuses a package that has one, so the same mistake cannot ship twice.
/// Only directory segments are compared (the last segment is the file name, so `a/a` is a file in a
/// directory, not a repeat), a directory entry's trailing slash is layout rather than an empty
/// segment, and the compare is ordinal: package paths are case-sensitive, so `Pl/pl/…` is a different
/// directory than `pl/pl/…`, not a doubled one.
let entriesWithDoubledPaths (entries: string list) : string list =
  let isDoubled (entry: string) =
    if entry = "" then true
    else
      let raw = entry.Replace('\\', '/').Split('/')
      let isDirectoryEntry = raw.Length > 1 && raw[raw.Length - 1] = ""
      let segments = if isDirectoryEntry then raw[0 .. raw.Length - 2] else raw
      let hasEmpty = segments |> Array.exists (fun s -> s = "")
      let dirs =
        if isDirectoryEntry || segments.Length <= 1 then segments
        else segments[0 .. segments.Length - 2]
      // The repeated unit can be one segment (`pl/pl/`) or several
      // (`runtimes/linux-x64/native/runtimes/linux-x64/native/`), so compare every block with the block
      // right after it rather than only neighbouring segments.
      let hasRepeatedBlock =
        seq { 1 .. dirs.Length / 2 }
        |> Seq.exists (fun size ->
          seq { 0 .. dirs.Length - 2 * size }
          |> Seq.exists (fun start -> dirs[start .. start + size - 1] = dirs[start + size .. start + 2 * size - 1]))
      hasEmpty || hasRepeatedBlock
  entries |> List.filter isDoubled |> List.distinct

// ── the local gate ───────────────────────────────────────────────────────────

/// What the gate does when a tier goes red. A release stops at the first red and cancels the rest, which is the quick answer
/// to "can this ship". `--keep-going` lets every tier run, so one run lists every red instead of one per run, which is what
/// fixing a pile of failures needs. It gates; it never bumps or pushes (that is `ship`).
type FailureMode =
  | StopAtFirstRed
  | KeepGoing

/// What `local-gate.fsx` was asked to do.
type GateRequest =
  | Gate of commit: string * force: bool * mode: FailureMode
  | Promote of commit: string * into: string
  | Usage of string

/// What local-gate says about a flag it does not know. It names the flags that exist, because the caller who typed
/// `--status` wanted something (the running gate's progress is `scripts/gate-tail.fsx -- --status`) and a bare
/// "unknown option" makes them guess.
let unknownOption (flag: string) : string =
  sprintf "unknown option %s (flags: --force, --keep-going, --supersede, --promote <commit> <dir>; a commit is positional)" flag

/// The arguments the script was started with, with fsi's own `--` already dropped. A commit defaults to HEAD.
/// `--keep-going`, `--force` and `--supersede` are read from anywhere (a flag a caller drops silently is how a
/// forced re-gate once reused a pass); `splitSupersede` owns the supersede policy and runs first in the one
/// caller, so filtering `--supersede` here only gives a caller who forgot the safe refuse-other default.
/// An unknown flag is a usage error, wherever it sits: it used to be read as a commit name, so
/// `local-gate.fsx -- --status` ran `git rev-parse --status^{commit}` and wrote a junk record the next gate had to
/// read. A flag is never a commit and never a promote target, `--force`/`--keep-going` beside `--promote`
/// are refused rather than dropped, and surplus positionals are refused by name, so nothing reaches the
/// gate's state on a mistyped command.
let parseGateArgs (argv: string list) : GateRequest =
  let keepGoing = List.contains "--keep-going" argv
  let mode = if keepGoing then KeepGoing else StopAtFirstRed
  let force = List.contains "--force" argv
  let args = argv |> List.filter (fun a -> a <> "--keep-going" && a <> "--force" && a <> "--supersede")
  // A commit a git rev-parse would read as an option, or an empty one: refused here, by name.
  let commitRefusal (commit: string) : string option =
    if commit = "" then Some "unexpected empty argument (usage: [<commit>] [--force], or --promote <commit> <dir>)"
    elif commit.StartsWith "-" then Some(unknownOption commit)
    else None
  match args |> List.tryFind (fun a -> a.StartsWith "--" && a <> "--promote") with
  | Some flag -> Usage(unknownOption flag)
  | None ->
    match args with
    | "--promote" :: commit :: into :: [] ->
      if force || keepGoing then Usage "--force and --keep-going do not apply to --promote (usage: --promote <commit> <dir>)"
      else
        match commitRefusal commit with
        | Some message -> Usage message
        | None ->
          if into = "" then Usage "unexpected empty argument (usage: --promote <commit> <dir>)"
          else Promote(commit, into)
    | "--promote" :: commit :: into :: extra -> Usage(sprintf "unexpected arguments %s (usage: --promote <commit> <dir>)" (String.concat " " extra))
    | "--promote" :: _ -> Usage "--promote needs a commit and a directory"
    | [] -> Gate("HEAD", force, mode)
    | [ commit ] ->
      match commitRefusal commit with
      | Some message -> Usage message
      | None -> Gate(commit, force, mode)
    | extra -> Usage(sprintf "unexpected arguments %s (usage: [<commit>] [--force], or --promote <commit> <dir>)" (String.concat " " extra))

/// What `ship.fsx` was asked to do with the arguments left after `splitFresh` and `splitSupersede` have
/// taken theirs: gate a named commit, or gate HEAD through the bump plan.
type ShipRequest =
  | ShipGate of commit: string option
  | ShipUsage of string

/// Ship's one usage line, named in every refusal below.
let shipUsageText = "[<commit>] [--fresh] [--supersede]"

/// The arguments ship still holds once `--fresh` and `--supersede` are split out. Ship used to take the
/// first token as the commit and ignore the rest, so `ship one two` shipped `one` and `ship --bogus` died
/// inside git with a raw rev-parse error. Both are usage errors here, refused before any bump or gate,
/// naming what ship actually accepts. A commit is positional and never starts with `-`.
let parseShipArgs (argv: string list) : ShipRequest =
  match argv with
  | [] -> ShipGate None
  | [ commit ] when commit <> "" && not (commit.StartsWith "-") -> ShipGate(Some commit)
  | [ commit ] when commit.StartsWith "-" -> ShipUsage(sprintf "unknown option %s (usage: ship.fsx %s; a commit is positional)" commit shipUsageText)
  | [ "" ] -> ShipUsage(sprintf "unexpected empty argument (usage: ship.fsx %s)" shipUsageText)
  | extra -> ShipUsage(sprintf "unexpected arguments %s (usage: ship.fsx %s)" (String.concat " " extra) shipUsageText)

/// What a gate does when another gate, for a DIFFERENT commit, already holds the lock. Several agents ship from one
/// checkout, and the older gate may be the other agent's disjoint work: its verdict is not worthless just because a
/// newer commit exists. So the default is to leave it alone, and stopping it takes `--supersede`.
type SupersedePolicy =
  | RefuseOtherCommit
  | StopOtherCommit

/// `--supersede` anywhere in `argv` (the gate's own or ship's arguments), and the arguments without it, in their order.
let splitSupersede (argv: string list) : SupersedePolicy * string list =
  let kept = argv |> List.filter (fun a -> a <> "--supersede")
  match kept.Length = argv.Length with
  | true -> RefuseOtherCommit, kept
  | false -> StopOtherCommit, kept

/// The gate that holds the lock: what its `current` file names, and whether that pid is still a live process.
type RunningGate = { Pid: int; Sha: string; Alive: bool }

/// What a gate that could not take the lock does next.
type TurnDecision =
  /// The holder is gating this same commit and is doing the work: wait for it, then take its pass.
  | WaitForSameCommit of RunningGate
  /// The holder is gating another commit and the user asked to stop it.
  | StopRunningGate of RunningGate
  /// The holder is gating another commit and nobody asked to stop it: exit and kill nothing.
  | RefuseBusy of RunningGate
  /// The lock is held but no live gate is named for it (no `current` file, or its pid is gone): kill nothing, wait.
  | WaitForUnnamedHolder

/// Pure: decides from the commit this gate wants, the policy, and who holds the lock. Never kills anything by itself;
/// `StopRunningGate` is the only case that does, and it needs `StopOtherCommit`.
let decideTurn (sha: string) (policy: SupersedePolicy) (running: RunningGate option) : TurnDecision =
  match running with
  | Some gate when gate.Alive && gate.Sha = sha -> WaitForSameCommit gate
  | Some gate when gate.Alive ->
    match policy with
    | StopOtherCommit -> StopRunningGate gate
    | RefuseOtherCommit -> RefuseBusy gate
  | Some _
  | None -> WaitForUnnamedHolder

/// What the refused gate prints: whose gate is running, which commit and pid, and the two ways forward.
let busyMessages (mine: string) (gate: RunningGate) : string list =
  [ sprintf "a gate for %s is already running (pid %d) and this one is for %s, so it was left alone." (shortSha gate.Sha) gate.Pid (shortSha mine)
    "that gate may be another agent's work; stopping it throws away up to an hour of its wall clock and gives it no verdict."
    "  see it:    dotnet fsi scripts/gate-tail.fsx -- --status"
    "  wait:      run this again after it ends (its pass or failure is recorded under the gate's logs)"
    sprintf "  stop it:   kill %d   (or rerun with --supersede, which stops that gate and gates %s instead)" gate.Pid (shortSha mine) ]

/// Whether the pipeline may take a green tier's record from an earlier run of the same commit.
type PassReuse =
  | AllowReuse
  | ForceFresh

/// `--fresh` anywhere in `argv` (ship's own arguments), and the arguments without it, in their order.
let splitFresh (argv: string list) : PassReuse * string list =
  let kept = argv |> List.filter (fun a -> a <> "--fresh")
  match kept.Length = argv.Length with
  | true -> AllowReuse, kept
  | false -> ForceFresh, kept

/// `--force` re-gates a commit that already passed, so it must not be answered with records of that pass.
let freshnessOfForce (force: bool) : PassReuse =
  match force with
  | true -> ForceFresh
  | false -> AllowReuse

/// The arguments `dotnet` gets to run the pipeline: every stage, the release bundle, and `--fresh` when asked.
let pipelineArgs (reuse: PassReuse) : string list =
  [ "fsi"; "ci-pipeline.fsx"; "--"; "ci"; "release" ]
  @ (match reuse with
     | AllowReuse -> []
     | ForceFresh -> [ "--fresh" ])

/// What the pipeline reads for `FailureMode`: `SAGEFS_KEEP_GOING=1` (ci-pipeline.fsx). It is the environment and not an
/// argument because the pipeline's command-line parser declares its options and refuses `--keep-going` after `ci release`.
let failureModeEnvironment (mode: FailureMode) : (string * string) list =
  match mode with
  | StopAtFirstRed -> []
  | KeepGoing -> [ "SAGEFS_KEEP_GOING", "1" ]

/// The gate runs on a machine that has a managed debugger (netcoredbg), so the debug journeys and the extension-host debug case
/// must run and a machine without one must fail them. The tests read this variable (`DebugAttachJourneyTests`,
/// `VscodeCommandProofTests`, the extension-host suite). The hosted pull-request job has no debugger and does not set it.
let debuggerRequirementEnvironment : (string * string) list = [ "SAGEFS_REQUIRE_DEBUGGER", "1" ]

/// Where the pipeline keeps its tier pass records: beside the gate's passes, outside every checkout.
let tierPassesDirectory (gateHome: string) : string = gateHome.TrimEnd('/') + "/tier-passes"

/// `3m7s`, the way a gate reports how long it took (minutes and seconds, no padding).
let formatElapsed (elapsed: TimeSpan) : string =
  let total = int elapsed.TotalSeconds
  sprintf "%dm%ds" (total / 60) (total % 60)

/// What the `ok` file of a pass records: when, and how long it took.
let passRecord (isoNow: string) (elapsed: TimeSpan) : string =
  sprintf "%s in %s" isoNow (formatElapsed elapsed)

/// The name of a persistent clean checkout for a source repo: one per repo path, so an agent's worktree gets a
/// checkout of its own. It is `checkout-` plus the first eight hex of the SHA-1 of the path, which is what the
/// bash gate named them, so the warm checkouts already on disk keep being reused.
let checkoutName (repoPath: string) : string =
  let hash = SHA1.HashData(Encoding.UTF8.GetBytes repoPath)
  "checkout-" + (Convert.ToHexString hash).ToLowerInvariant().Substring(0, 8)

/// The git commands that bring the gate's persistent checkout to a commit. The checkout is the gate's own and nobody's
/// work lives in it, so the checkout is forced: a plain one refused when the index had lost files its HEAD still had
/// (the plan files showed as staged deletions and untracked at once) and the gate died before it ran anything. The tidy
/// steps follow it and may fail without stopping the run; the checkout may not.
type CheckoutSync = { Checkout: string list; Tidy: string list list }

let syncCheckoutSteps (sha: string) : CheckoutSync =
  { Checkout = [ "checkout"; "--detach"; "-q"; "-f"; sha ]
    Tidy = [ [ "reset"; "--hard"; "-q" ]; [ "clean"; "-fdq" ] ] }

/// Extra environment for the gate's pipeline process and what it starts, and for nothing else: `SAGEFS_PIPELINE_ENV` holds
/// `NAME=value` entries separated by semicolons (a value may hold an equals sign). It exists so a diagnostic such as a
/// preloaded descriptor canary can ride one gate run without reaching the daemon that `install-local` restarts from the same
/// shell. A name is an identifier (letters, digits and underscores, not starting with a digit; the runtime's own switches are
/// mixed case, like `DOTNET_PerfMapEnabled`), and an entry that is not `NAME=value` is refused by name, so a typo cannot run an
/// unmeasured gate that looks like a measured one.
let parsePipelineEnvironment (text: string) : Result<(string * string) list, string> =
  let validName = Regex(@"^[A-Za-z_][A-Za-z0-9_]*$")
  let entry (raw: string) : Result<string * string, string> =
    match raw.IndexOf '=' with
    | at when at > 0 && validName.IsMatch(raw.Substring(0, at)) -> Ok(raw.Substring(0, at), raw.Substring(at + 1))
    | _ -> Error(sprintf "SAGEFS_PIPELINE_ENV entry '%s' is not NAME=value with an identifier for NAME" raw)
  text.Split([| ';' |], StringSplitOptions.RemoveEmptyEntries ||| StringSplitOptions.TrimEntries)
  |> Array.toList
  |> List.fold
    (fun acc raw ->
      match acc, entry raw with
      | Ok parsed, Ok one -> Ok(parsed @ [ one ])
      | (Error _ as failed), _ -> failed
      | Ok _, Error message -> Error message)
    (Ok [])

/// The three-line record that says who a checkout is for (repo, pid, when), which the reaper reads.
let ownerRecord (repo: string) (pid: int) (isoNow: string) : string =
  sprintf "%s\n%d\n%s\n" repo pid isoNow

let private ansi = Regex(@"\x1b\[[0-9;]*[A-Za-z]", RegexOptions.Compiled)

/// The text with terminal colour and cursor sequences removed.
let stripAnsi (text: string) : string = ansi.Replace(text, "")

let private progress =
  Regex(@"^── (tier|background)|^FAILURE |^cleanup:|^pass records:|STAGE #|^Tiers:|^Expected wall|trust report:|^\| |error", RegexOptions.Compiled)

/// The pipeline lines worth showing on the console while it runs: stage boundaries, one line per finished tier,
/// the trust table, failures. Everything else goes to the log only.
let isProgressLine (rawLine: string) : bool = progress.IsMatch rawLine

let private failureSummary =
  Regex(@"^\s*(──|::error)|^FAILURE |STAGE .* (failed|finished)|error ", RegexOptions.Compiled)

/// The lines a failed gate repeats at the end, so the cause is on screen without opening the log.
let isFailureSummaryLine (rawLine: string) : bool = failureSummary.IsMatch rawLine

/// What asking a daemon for a build lease got back.
type LeaseReply =
  | LeaseGranted of leaseId: string
  | LeaseWait
  | LeaseOther

/// Reads the daemon's reply to `POST /api/lease/request`. Anything that is not a clear `granted` or `wait`
/// (a refusal, an error body, a daemon that is not there) is `LeaseOther`: not this script's problem to solve.
let parseLeaseReply (body: string) : LeaseReply =
  try
    use doc = System.Text.Json.JsonDocument.Parse body
    let root = doc.RootElement
    let text (name: string) =
      match root.TryGetProperty name with
      | true, v when v.ValueKind = System.Text.Json.JsonValueKind.String -> v.GetString()
      | _ -> ""
    match text "decision" with
    | "granted" -> LeaseGranted(text "leaseId")
    | "wait" -> LeaseWait
    | _ -> LeaseOther
  with _ -> LeaseOther

// ── the failure report of a pass ──────────────────────────────────────────────

/// The failure report a pass leaves in the checkout (`test-results/failure-report.txt`), as the gate found it on disk.
type ReportFile =
  | NoReportFile
  | ReportWrittenAt of writtenAt: DateTimeOffset * text: string

/// Which report, if any, belongs to the pass that just ended.
type ReportChoice =
  | ShowReport of text: string
  | StaleReport of writtenAt: DateTimeOffset
  | NoReport

/// The report to print for the pass that started at `passStartedAt`: one written during this pass, never one that was
/// already in the checkout. The gate reuses one checkout per repository and `git clean` keeps ignored files, and the
/// pipeline only writes the report in its last stage, so a pass that was cancelled before that stage (the time cap)
/// left the PREVIOUS pass's report in place, and the ship printed it as this pass's first failure (2026-10-18).
let chooseFailureReport (passStartedAt: DateTimeOffset) (file: ReportFile) : ReportChoice =
  match file with
  | NoReportFile -> NoReport
  | ReportWrittenAt (writtenAt, text) ->
    match writtenAt >= passStartedAt with
    | true -> ShowReport text
    | false -> StaleReport writtenAt

/// A fixture daemon the gate may reap before a run. Browser and integration fixtures start `sagefs --no-resume`
/// on a reserved port; if the gate kills a tier (time cap, SIGKILL), the fixture's `finally` never runs and the
/// daemon is reparented to PID 1. It then spins for hours and loads the machine for the NEXT gate, which fails
/// wall-clock and file-read assertions for reasons that have nothing to do with the commit under test.
/// The persistent daemon (`sagefs`, no --no-resume) and a daemon still owned by a live test are left alone.
/// Reparenting goes to PID 1 in a container but to the USER systemd manager on a desktop session, so the rule
/// names the parent process rather than comparing its pid: `systemd` or `init` means its owner is gone.
let isOrphanFixtureDaemon (commandLine: string) (parentName: string) : bool =
  commandLine.Contains "sagefs --no-resume"
  && (parentName = "systemd" || parentName = "init")

/// What the sagefs.nvim repo's own suite said when a release synced its version file.
type PluginSuite =
  /// It ran here and passed.
  | PluginSuiteGreen
  /// No local runner: the plugin's CI runs it on the push.
  | PluginSuiteRunnerMissing
  /// It ran here and failed.
  | PluginSuiteRed

/// Whether the version bump is committed and pushed. Only a suite that RAN and failed holds the release back.
let publishPluginVersion (suite: PluginSuite) : bool =
  match suite with
  | PluginSuiteGreen -> true
  | PluginSuiteRunnerMissing -> true
  | PluginSuiteRed -> false

/// Exit codes that mean the pass was stopped, not that a case failed: `timeout(1)` (124), SIGINT (130), SIGTERM (143).
let cancelledExitCodes = [ 124; 130; 143 ]

/// Whether a pass ended because something stopped it. Every tier that finished before then is still green.
let endedByCancel (exitCode: int) : bool = List.contains exitCode cancelledExitCodes

/// What the gate prints about a pass's failure after the pipeline's own output: the report when this pass wrote one,
/// otherwise a plain statement that it wrote none, saying why that is not a mystery.
let failureNotice (exitCode: int) (choice: ReportChoice) : string list =
  match choice with
  | ShowReport text -> [ text.TrimEnd() ]
  | StaleReport writtenAt ->
    let older =
      sprintf "this pass wrote no failure report. An older one from %s was left in the checkout and is NOT shown: it describes another pass." (writtenAt.ToString "yyyy-MM-dd HH:mm:ss zzz")
    match endedByCancel exitCode with
    | true -> [ older; sprintf "exit %d means the pass was cancelled or timed out, not that a case failed. The tiers that finished before then are green; rerun to reuse them." exitCode ]
    | false -> [ older; "read the pass's own `tier ... exit=` lines and its log." ]
  | NoReport ->
    match endedByCancel exitCode with
    | true -> [ sprintf "exit %d means the pass was cancelled or timed out, not that a case failed. No failure report was written; the tiers that finished before then are green." exitCode ]
    | false -> [ "no failure report was written by this pass; the log has the reason." ]
