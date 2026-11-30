/// Pure-IO performer for cohort landing git operations
/// (sagefs-multiagent-vision.md item 14a): rebasing a member's commits onto
/// the integration branch, fast-forwarding the integration branch, diffing
/// files between two commits, and managing the per-cohort integration
/// worktree.
///
/// This module is standalone and wired into NOTHING yet — a later slice
/// injects it into `SageFs.Core.Features.CohortOwner`'s effect loop as the
/// performer for `CohortEffect.Rebase`/`FastForward`/`ComputeAffected`
/// (`ComputeAffected` maps onto `diffNames`; `Cohort.CohortCommand
/// .RebaseCompleted`'s payload is `Result<string, string list>`, exactly
/// `rebase`'s return type, so the wiring slice can pass it straight
/// through).
///
/// Mirrors `SessionManager.runBuildAsync`'s process shape (SessionManager.fs
/// ~563-627): `ProcessStartInfo` with `ArgumentList` (never a shell string —
/// no value here is ever interpolated into a command line), stdout/stderr
/// drained on background `Task.Run` threads, a bounded timeout racing the
/// process's `Exited` event via `Task.WhenAny`, and
/// `proc.Kill(entireProcessTree = true)` on timeout. Every public function is
/// total: a failed process start, a nonzero exit, or a timeout are all
/// caught and returned as `Error`, never thrown.
///
/// The budgets are `Timeouts.gitQuick`, `gitRebase` and `gitWorktreeAdd`
/// (SageFs.Core/Timeouts.fs), kept apart from `buildCompletion` because a git
/// subprocess is a different operation with a different cost profile:
/// short-lived plumbing commands (rev-parse, diff, update-ref, worktree remove),
/// a rebase (which may run hooks and touch many commits), and `worktree add`
/// (a checkout of a whole tree).
module SageFs.Features.CohortGit

open System
open System.Diagnostics
open System.IO
open System.Threading.Tasks
open SageFs

let private shortTimeout = SageFs.Timeouts.gitQuick
let private rebaseTimeout = SageFs.Timeouts.gitRebase
let private worktreeTimeout = SageFs.Timeouts.gitWorktreeAdd

let private trim (s: string) = s.Trim()

let private splitLines (text: string) : string list =
  text.Split([| '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries)
  |> Array.toList

let private mapOk (f: 'a -> 'b) (result: Async<Result<'a, 'e>>) : Async<Result<'b, 'e>> =
  async {
    let! r = result
    return Result.map f r
  }

/// Runs `git <args>` in `repoDir` with a bounded timeout, returning the raw
/// (exitCode, stdout, stderr) — never throws. exitCode -1 marks a timeout or
/// a process-start failure (git missing, `repoDir` unreadable, etc); the
/// stderr slot always carries a human-readable reason in that case.
let private runExeExitCode (exe: string) (repoDir: string) (timeout: TimeSpan) (args: string list) : Async<int * string * string> =
  async {
    let argsText = exe + " " + String.concat " " args
    try
      let psi =
        ProcessStartInfo(
          exe,
          RedirectStandardOutput = true,
          RedirectStandardError = true,
          UseShellExecute = false,
          WorkingDirectory = repoDir)
      for a in args do
        psi.ArgumentList.Add a
      use proc = new Process(StartInfo = psi)
      proc.Start() |> ignore
      // Drain both streams, or a git process whose stdout/stderr pipe fills
      // would deadlock against this process waiting on it. Each drain gets its
      // own dedicated thread, never a Task.Run: a blocking read parked on a
      // pool thread is what locked the daemon up on 2026-09-22 (see
      // WorkerSpawn.runOnDedicatedThread). BlockingReaderRatchetTests counts it.
      let stdoutText = ref ""
      let stderrText = ref ""
      let stdoutTask =
        SageFs.WorkerSpawn.runOnDedicatedThread "cohort-git-stdout" (fun () -> stdoutText.Value <- proc.StandardOutput.ReadToEnd())
      let stderrTask =
        SageFs.WorkerSpawn.runOnDedicatedThread "cohort-git-stderr" (fun () -> stderrText.Value <- proc.StandardError.ReadToEnd())
      let tcs = TaskCompletionSource<bool>()
      proc.EnableRaisingEvents <- true
      proc.Exited.Add(fun _ -> tcs.TrySetResult true |> ignore)
      do
        match proc.HasExited with
        | true -> tcs.TrySetResult true |> ignore
        | false -> ()
      let timeoutTask = Task.Delay(int timeout.TotalMilliseconds)
      let! completed = Task.WhenAny(tcs.Task, timeoutTask) |> Async.AwaitTask
      match Object.ReferenceEquals(completed, timeoutTask) with
      | true ->
        do (try proc.Kill(entireProcessTree = true) with _ -> ())
        return -1, "", sprintf "%s timed out after %A in %s" argsText timeout repoDir
      | false ->
        let! _ = Task.WhenAll(stdoutTask, stderrTask) |> Async.AwaitTask
        return proc.ExitCode, stdoutText.Value, stderrText.Value
    with ex ->
      return -1, "", sprintf "failed to run %s in %s: %s" argsText repoDir ex.Message
  }

let private runGitExitCode (repoDir: string) (timeout: TimeSpan) (args: string list) : Async<int * string * string> =
  runExeExitCode "git" repoDir timeout args

/// Runs `git <args>` in `repoDir`, collapsing a nonzero exit (or a timeout /
/// start failure) into `Error` carrying stderr (falling back to stdout, then
/// a generic message, so the caller always gets a non-empty reason).
let private runGit (repoDir: string) (timeout: TimeSpan) (args: string list) : Async<Result<string, string>> =
  async {
    let! exitCode, stdout, stderr = runGitExitCode repoDir timeout args
    match exitCode with
    | 0 -> return Ok stdout
    | _ ->
      let reason =
        [ stderr; stdout ]
        |> List.tryFind (String.IsNullOrWhiteSpace >> not)
        |> Option.map trim
        |> Option.defaultValue (sprintf "git %s exited %d" (String.concat " " args) exitCode)
      return Error reason
  }

/// The absolute path of a per-repo git admin path (e.g. `rebase-merge`),
/// resolved via `git rev-parse --path-format=absolute --git-path` so it is
/// correct for a linked worktree too (whose `rebase-merge`/`rebase-apply`
/// live under `.git/worktrees/<name>/`, NOT a naive `<repoDir>/.git/...`
/// join).
let private gitAdminPath (repoDir: string) (relative: string) : Async<Result<string, string>> =
  runGit repoDir shortTimeout [ "rev-parse"; "--path-format=absolute"; "--git-path"; relative ]
  |> mapOk trim

let private isRebaseInProgress (repoDir: string) : Async<bool> =
  async {
    let! mergePath = gitAdminPath repoDir "rebase-merge"
    let! applyPath = gitAdminPath repoDir "rebase-apply"
    let exists =
      function
      | Ok (path: string) -> Directory.Exists path
      | Error _ -> false
    return exists mergePath || exists applyPath
  }

/// A rebase's error channel is `string list` — the exact shape of
/// `Cohort.CohortCommand.RebaseCompleted`'s payload — so the wiring slice can
/// pass `rebase`'s result straight through without adapting it. Two distinct
/// failure kinds share that one channel:
///  - `Conflict files`: a genuine merge conflict. `files` are the real
///    conflicting paths from `git diff --name-only --diff-filter=U`, read
///    while the rebase was still in progress, immediately before
///    `git rebase --abort` cleans it up.
///  - `InfraFailure reason`: NOT a conflict — a bad `onto` ref, git missing,
///    a dirty worktree that refused to even start rebasing, etc. It still
///    has to fit the `string list` channel, so it is encoded as a
///    single-element list whose element starts with a NUL byte
///    (`infraFailureMarker`). Git can never emit a NUL byte inside a real
///    path (NUL is git's own path separator/terminator in `-z` output), so
///    this encoding can never be produced by, or mistaken for, a real
///    conflicting file name. `classifyRebaseFailure` is the one place that
///    knows this encoding — callers should always go through it rather than
///    inspecting the raw list.
let private infraFailureMarker : string = string (char 0) + "cohort-git-infra-failure:"

type RebaseFailure =
  | Conflict of files: string list
  | InfraFailure of reason: string

/// The single, exhaustive classifier for a `rebase` error list — see
/// `infraFailureMarker`'s doc comment for why this encoding is unambiguous.
let classifyRebaseFailure (failure: string list) : RebaseFailure =
  match failure with
  | [ only ] when only.StartsWith(infraFailureMarker, StringComparison.Ordinal) ->
    InfraFailure(only.Substring(infraFailureMarker.Length))
  | files -> Conflict files

let private infraError (reason: string) : string list =
  [ infraFailureMarker + reason ]

/// A reference a caller names, as git's argument. One that starts with `-` is refused, because git reads it as an
/// option (`--show-toplevel` printed a path that was then taken for a sha), and an empty one names nothing.
let referenceArgument (reference: string) : Result<string, string> =
  match reference with
  | null -> Error "no reference was given; name a branch, tag or commit"
  | r when String.IsNullOrWhiteSpace r -> Error "the reference is empty; name a branch, tag or commit"
  | r when r.StartsWith("-", StringComparison.Ordinal) ->
    Error (sprintf "'%s' starts with '-', so git would read it as an option; name a branch, tag or commit" r)
  | r -> Ok r

/// `git rev-parse --verify <reference>`, trimmed. `--end-of-options` keeps git from reading the reference as a flag even
/// if a caller's text gets past `referenceArgument`.
let revParse (repoDir: string) (reference: string) : Async<Result<string, string>> =
  match referenceArgument reference with
  | Error reason -> async { return Error reason }
  | Ok argument ->
    runGit repoDir shortTimeout [ "rev-parse"; "--verify"; "--end-of-options"; argument ]
    |> mapOk trim

/// The repo's current HEAD sha.
let currentHead (repoDir: string) : Async<Result<string, string>> =
  revParse repoDir "HEAD"

/// Whether `refs/heads/<branch>` exists.
let branchExists (repoDir: string) (branch: string) : Async<bool> =
  async {
    let! exitCode, _, _ =
      runGitExitCode repoDir shortTimeout [ "show-ref"; "--verify"; "--quiet"; sprintf "refs/heads/%s" branch ]
    return exitCode = 0
  }

/// The file paths that differ between `baseSha` and `headSha`
/// (`git diff --name-only <base>..<head>`).
let diffNames (repoDir: string) (baseSha: string) (headSha: string) : Async<Result<string list, string>> =
  runGit repoDir shortTimeout [ "diff"; "--name-only"; sprintf "%s..%s" baseSha headSha ]
  |> mapOk splitLines

/// A file as one commit has it: the commit, and the path inside it.
type CommitFile = { AtCommit: string; FilePath: string }

/// Whether the commit has the file (`git cat-file -e <sha>:<path>`). A commit or path git cannot resolve is "no".
let existsAt (repoDir: string) ({ AtCommit = sha; FilePath = path }: CommitFile) : Async<bool> =
  async {
    let! exitCode, _, _ = runGitExitCode repoDir shortTimeout [ "cat-file"; "-e"; sprintf "%s:%s" sha path ]
    return exitCode = 0
  }

/// The text of the file as its commit has it (`git show <sha>:<path>`). `Ok None` when that commit has no such file, which is how a
/// project file a landing adds (or deletes) reads on the side that lacks it; any other failure is an `Error`.
let fileAt (repoDir: string) (file: CommitFile) : Async<Result<string option, string>> =
  async {
    match! existsAt repoDir file with
    | true -> return! runGit repoDir shortTimeout [ "show"; sprintf "%s:%s" file.AtCommit file.FilePath ] |> mapOk Some
    | false -> return Ok None
  }

/// The `.fs` files git tracks in `repoDir`, as paths relative to it (`git ls-files "*.fs"`).
///
/// A CHECKOUT, not a commit, so the answer is the worktree's own inputs as they are right now —
/// which is what a worker has to be given, and the same answer whether git resolves the pathspec
/// against the index or the working tree, since it reads the working tree for files it lists.
let trackedFsFiles (repoDir: string) : Async<Result<string list, string>> =
  runGit repoDir shortTimeout [ "ls-files"; "--full-name"; "*.fs" ]
  |> mapOk splitLines

/// `path` with every symlink in it resolved: git answers with the physical path, so the disk reading below does too.
let physicalPath (path: string) : string =
  let full = Path.GetFullPath path
  let root = Path.GetPathRoot full
  full.Substring(root.Length).Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries)
  |> Array.fold (fun parent segment ->
    let next = Path.Combine(parent, segment)
    match DirectoryInfo(next).ResolveLinkTarget true with
    | null -> next
    | target -> target.FullName) root

/// Where a `.git` FILE points, when it is a `gitdir:` pointer.
let gitFilePointer (gitFile: string) : string option =
  let text = (File.ReadAllText gitFile).Trim()
  match text.StartsWith("gitdir:", StringComparison.OrdinalIgnoreCase) with
  | false -> None
  | true -> Some(Path.GetFullPath(Path.Combine(Path.GetDirectoryName gitFile, text.Substring("gitdir:".Length).Trim())))

/// The git directory that governs `dir`: the nearest `.git` directory, `.git` pointer file, or bare repository
/// at or above it.
let rec gitDirGoverning (dir: string) : string option =
  let marker = Path.Combine(dir, ".git")
  let above () =
    match Path.GetDirectoryName dir with
    | null -> None
    | parent when parent = dir -> None
    | parent -> gitDirGoverning parent
  match Directory.Exists marker, File.Exists marker with
  | true, _ -> Some marker
  | false, true -> gitFilePointer marker |> Option.orElseWith above
  | false, false ->
    let isBare =
      File.Exists(Path.Combine(dir, "HEAD")) && Directory.Exists(Path.Combine(dir, "objects")) && Directory.Exists(Path.Combine(dir, "refs"))
    match isBare with
    | true -> Some dir
    | false -> above ()

/// The MAIN checkout of the repository that owns `repoDir`, which is the one place two checkouts of
/// one repository can be recognised as the same repository (what `git rev-parse --path-format=absolute
/// --git-common-dir` answers).
///
/// A worktree's own `.git` is a POINTER FILE into the main checkout's `.git/worktrees/<name>`, so
/// every walk-up that stops at the first checkout marker resolves a worktree to ITSELF and not to its
/// repository — one repository would then read as several roots, and anything keyed by "the repository"
/// (a cohort's scope, a gate's owner) would come out once per checkout. The pointer's admin directory
/// names the shared one in its `commondir` file, so the answer is the same absolute path from any
/// checkout of the repository; a plain checkout answers with its own `.git`.
///
/// Read off the disk, not by running git. Every cohort tool call resolves its caller's directory to a
/// scope through this (`ScopeOf.ofWorkingDirectory`), so it is on the request path of every one of
/// them, and a `git` process the caller then has to block on was a pool thread parked per call.
/// `ProductBlockingCallsTests` checks it against `git rev-parse` for a checkout, a subdirectory, a
/// worktree, a symlinked path, a bare repository and a directory that is not a repository.
///
/// `None` when `repoDir` is not a checkout at all — the caller then has no repository to name, and
/// decides for itself rather than being handed a guess.
let commonRepositoryRoot (repoDir: string) : string option =
  match Directory.Exists repoDir with
  | false -> None
  | true ->
    try
      gitDirGoverning (physicalPath repoDir)
      |> Option.bind (fun gitDir ->
        let commonFile = Path.Combine(gitDir, "commondir")
        let common =
          match File.Exists commonFile with
          | true -> Path.GetFullPath(Path.Combine(gitDir, (File.ReadAllText commonFile).Trim()))
          | false -> gitDir
        let full = physicalPath (Path.TrimEndingDirectorySeparator common)
        // `<repo>/.git` -> `<repo>`. A BARE repository's common dir is the repository itself and is
        // not named `.git`, so it is already its own root and is left alone.
        match Path.GetFileName full with
        | ".git" -> Path.GetDirectoryName full |> Option.ofObj
        | _ -> Some full)
    with
    | :? ArgumentException
    | :? NotSupportedException
    | :? PathTooLongException
    | :? IOException
    | :? UnauthorizedAccessException -> None

/// The git blob id of a file's text as git would hash it (`git hash-object <path>`), which is the
/// same id the object has if it is already stored — so it answers "is this file's text the same
/// text git already has" for a path that was never committed, not only for one that was.
///
/// `repoDir` is the directory git runs in and `filePath` is passed to git as given, so a caller
/// with an absolute path passes that and a caller in the checkout passes the relative one.
let hashObject (DirPath repoDir) (filePath: string) : Async<Result<string, string>> =
  runGit repoDir shortTimeout [ "hash-object"; filePath ]
  |> mapOk (fun text -> text.Split('\n', StringSplitOptions.RemoveEmptyEntries) |> Array.tryFind (fun l -> l.Trim().Length = 40) |> Option.map (fun l -> l.Trim()) |> Option.defaultValue "")

/// What each `git diff --name-status` line says happened to a file, as the trunk's save pipeline is told. A type change (`T`) is
/// the file's content changing, and a copy or rename never appears because the diff is taken without rename detection, so a
/// rename is a delete and a create.
let private saveKindOfStatus (status: char) : SageFs.Features.TrunkFollow.SaveKind =
  match status with
  | 'A' -> SageFs.Features.TrunkFollow.SaveKind.Created
  | 'D' -> SageFs.Features.TrunkFollow.SaveKind.Deleted
  | _ -> SageFs.Features.TrunkFollow.SaveKind.Changed

/// Parse `git diff --name-status --no-renames` output (`<status>\t<path>` per line) into the files a checkout rooted at `root`
/// changed, as absolute paths.
let savedFilesOfNameStatus (root: string) (text: string) : SageFs.Features.TrunkFollow.SavedFile list =
  splitLines text
  |> List.choose (fun line ->
    match line.Split('\t', 2) with
    | [| status; path |] when status.Length > 0 ->
      Some { SageFs.Features.TrunkFollow.SavedFile.Path = Path.GetFullPath(Path.Combine(root, path))
             Kind = saveKindOfStatus status.[0] }
    | _ -> None)

/// The files that differ between `baseSha` and `headSha`, with what happened to each, as absolute paths under `repoDir`.
let diffSavedFiles (repoDir: string) (baseSha: string) (headSha: string) : Async<Result<SageFs.Features.TrunkFollow.SavedFile list, string>> =
  runGit repoDir shortTimeout [ "diff"; "--name-status"; "--no-renames"; sprintf "%s..%s" baseSha headSha ]
  |> mapOk (savedFilesOfNameStatus repoDir)

/// Rebases the checked-out branch in `repoDir` onto `onto`.
///
/// - On success: `Ok <new HEAD sha>`.
/// - On a genuine conflict: `Error (Conflict files)` (via
///   `classifyRebaseFailure`) — the conflicting files are read BEFORE
///   `git rebase --abort` runs, and the abort always runs whenever a rebase
///   is actually left in progress, so the worktree is guaranteed clean
///   (never left mid-rebase) on every Error path.
/// - On an infra failure (bad `onto`, git missing, a dirty worktree that
///   never even started rebasing, etc.): `Error (InfraFailure reason)`. When
///   `git rebase` fails without ever entering a rebase (no
///   `rebase-merge`/`rebase-apply` admin dir created), there is nothing to
///   abort — the worktree was never touched.
let rebase (repoDir: string) (onto: string) : Async<Result<string, string list>> =
  async {
    let! rebaseResult = runGit repoDir rebaseTimeout [ "rebase"; onto ]
    match rebaseResult with
    | Ok _ ->
      let! head = revParse repoDir "HEAD"
      match head with
      | Ok sha -> return Ok sha
      | Error reason -> return Error(infraError reason)
    | Error rebaseReason ->
      let! inProgress = isRebaseInProgress repoDir
      match inProgress with
      | false ->
        // The rebase never started (e.g. an invalid `onto`, or the working
        // tree was already dirty and git refused before creating any
        // rebase-merge/rebase-apply admin dir) — nothing to abort or clean up.
        return Error(infraError rebaseReason)
      | true ->
        let! conflictResult = runGit repoDir shortTimeout [ "diff"; "--name-only"; "--diff-filter=U" ]
        let conflictFiles =
          match conflictResult with
          | Ok text -> splitLines text
          | Error _ -> []
        // Always abort once a rebase is genuinely in progress, regardless of
        // outcome below, so the worktree is never left mid-rebase.
        let! _abort = runGit repoDir shortTimeout [ "rebase"; "--abort" ]
        match conflictFiles with
        | [] ->
          return
            Error(
              infraError (
                sprintf "rebase onto %s left a rebase in progress with no conflicting files detected: %s" onto rebaseReason
              )
            )
        | files -> return Error files
  }

/// Replay the member's OWN commits onto `onto` in the integration worktree —
/// the realistic cohort model: a member's commits live on their own
/// branch/checkout (reachable in the shared object store), and landing brings
/// them onto the integration head. Takes the member's commit tip (the last of
/// `commits`), force-checks-it-out detached (`--force` discards any dirty
/// tracked build output the integration session's warmup rebuild may have left,
/// which would otherwise block the checkout), computes the merge base with
/// `onto`, and rebases `--onto onto` so ONLY the member's own commits are
/// replayed — never `onto`'s own history. Returns the new head sha (the
/// FastForward target) or the conflicting files, exactly like `rebase`. A
/// landing with no commits is a caller error, never a silent no-op land.
let rebaseCommitsOntoSettling (settles: string list -> bool) (DirPath repoDir) (onto: string) (commits: string list) : Async<Result<string, string list>> =
  async {
    match commits |> List.tryLast with
    | None -> return Error(infraError "landing carries no commits to replay onto the integration head")
    | Some memberTip ->
      let! checkoutResult = runGit repoDir worktreeTimeout [ "checkout"; "--force"; "--detach"; memberTip ]
      match checkoutResult with
      | Error reason -> return Error(infraError (sprintf "could not check out member commit %s: %s" memberTip reason))
      | Ok _ ->
        let! mbResult = runGit repoDir shortTimeout [ "merge-base"; onto; memberTip ]
        match mbResult with
        | Error reason -> return Error(infraError (sprintf "could not find the merge base of %s and %s: %s" onto memberTip reason))
        | Ok mergeBaseRaw ->
          let mergeBase = mergeBaseRaw.Trim()
          let! rebaseResult = runGit repoDir rebaseTimeout [ "rebase"; "--onto"; onto; mergeBase ]
          match rebaseResult with
          | Ok _ ->
            let! head = revParse repoDir "HEAD"
            match head with
            | Ok sha -> return Ok sha
            | Error reason -> return Error(infraError reason)
          | Error rebaseReason ->
            let! inProgress = isRebaseInProgress repoDir
            match inProgress with
            | false -> return Error(infraError rebaseReason)
            | true ->
              // A conflict in files that are all generated pages is settled by taking the side being rebased onto: the page is
              // regenerated from the merged tree afterwards, so neither side's text of it survives. Any other conflict is the
              // member's to resolve. Bounded by the number of commits being replayed, since each can conflict once.
              // Takes our side of each file and stages it, in order, and stops at the first file that cannot be taken or staged.
              let rec takeOurs (files: string list) : Async<bool> =
                async {
                  match files with
                  | [] -> return true
                  | file :: rest ->
                    let! taken = runGit repoDir shortTimeout [ "checkout"; "--ours"; "--"; file ]
                    let! added = runGit repoDir shortTimeout [ "add"; "--"; file ]
                    match Result.isOk taken && Result.isOk added with
                    | false -> return false
                    | true -> return! takeOurs rest
                }
              let rec settle (attemptsLeft: int) (reason: string) : Async<Result<string, string list>> =
                async {
                  let! conflictResult = runGit repoDir shortTimeout [ "diff"; "--name-only"; "--diff-filter=U" ]
                  let conflictFiles =
                    match conflictResult with
                    | Ok text -> splitLines text
                    | Error _ -> []
                  let! settled =
                    match attemptsLeft > 0 && settles conflictFiles with
                    | false -> async { return false }
                    | true -> takeOurs conflictFiles
                  match settled with
                  | false ->
                    let! _abort = runGit repoDir shortTimeout [ "rebase"; "--abort" ]
                    match conflictFiles with
                    | [] -> return Error(infraError (sprintf "rebase --onto %s left a rebase in progress with no conflicting files: %s" onto reason))
                    | files -> return Error files
                  | true ->
                    let! continued = runGit repoDir rebaseTimeout [ "-c"; "core.editor=true"; "rebase"; "--continue" ]
                    match continued with
                    | Ok _ ->
                      let! head = revParse repoDir "HEAD"
                      match head with
                      | Ok sha -> return Ok sha
                      | Error r -> return Error(infraError r)
                    | Error again ->
                      let! stillInProgress = isRebaseInProgress repoDir
                      match stillInProgress with
                      | true -> return! settle (attemptsLeft - 1) again
                      | false -> return Error(infraError (sprintf "rebase --continue failed: %s" again))
                }
              return! settle (List.length commits) rebaseReason
  }

/// Replay the member's commits onto `onto`; any conflict refuses the landing. See `rebaseCommitsOntoSettling`.
let rebaseCommitsOnto (repoDir: DirPath) (onto: string) (commits: string list) : Async<Result<string, string list>> =
  rebaseCommitsOntoSettling (fun _ -> false) repoDir onto commits

/// Fast-forwards `refs/heads/<branch>` to `toSha` without ever creating a
/// merge commit and without requiring `branch` to be checked out: resolves
/// the branch's current sha, verifies it is an ancestor of `toSha` via
/// `git merge-base --is-ancestor`, then moves the ref with
/// `git update-ref refs/heads/<branch> <toSha> <currentSha>` — a
/// compare-and-swap that fails closed if the branch moved concurrently or
/// the fast-forward isn't possible, rather than silently overwriting or
/// falling back to a merge.
let fastForwardBranch (repoDir: string) (branch: string) (toSha: string) (expectedOld: string) : Async<Result<string, string>> =
  async {
    let! ancestorExit, _, ancestorErr =
      runGitExitCode repoDir shortTimeout [ "merge-base"; "--is-ancestor"; expectedOld; toSha ]
    match ancestorExit with
    | 0 ->
      // The compare-and-swap uses the head the COHORT verified against, not a sha read one subprocess earlier.
      // A conductor or a stale landing that moved the branch in between makes this refuse instead of moving a
      // branch the ledger no longer describes.
      let! updateResult =
        runGit repoDir shortTimeout [ "update-ref"; sprintf "refs/heads/%s" branch; toSha; expectedOld ]
      match updateResult with
      | Ok _ -> return Ok toSha
      | Error reason -> return Error(sprintf "fast-forward of '%s' to %s failed: %s" branch toSha reason)
    | 1 ->
      return
        Error(sprintf "'%s' at %s is not an ancestor of %s — not a fast-forward" branch expectedOld toSha)
      | code ->
        return Error(sprintf "git merge-base --is-ancestor exited %d: %s" code ancestorErr)
  }

/// Creates the per-cohort integration worktree: `git worktree add -b
/// <branch> <worktreePath> <baseRef>`.
let addWorktree (repoDir: string) (worktreePath: string) (branch: string) (baseRef: string) : Async<Result<unit, string>> =
  runGit repoDir worktreeTimeout [ "worktree"; "add"; "-b"; branch; worktreePath; baseRef ]
  |> mapOk ignore

/// Creates a worktree with no branch of its own, at `sha`: `git worktree add --detach <worktreePath> <sha>`. The trunk checkout
/// is one, so the integration branch stays free for the landing step to move.
let addDetachedWorktree (repoDir: string) (worktreePath: string) (sha: string) : Async<Result<unit, string>> =
  runGit repoDir worktreeTimeout [ "worktree"; "add"; "--detach"; worktreePath; sha ]
  |> mapOk ignore

/// Moves the checkout in `checkoutDir` to `sha`, detached, discarding whatever tracked files differ. The trunk checkout is
/// daemon-owned and only ever holds what landed, so there is nothing of anyone's to keep.
let moveCheckoutTo (checkoutDir: string) (sha: string) : Async<Result<unit, string>> =
  runGit checkoutDir worktreeTimeout [ "checkout"; "--force"; "--detach"; sha ]
  |> mapOk ignore

/// Removes a worktree created by `addWorktree`.
let removeWorktree (repoDir: string) (worktreePath: string) : Async<Result<unit, string>> =
  runGit repoDir shortTimeout [ "worktree"; "remove"; "--force"; worktreePath ]
  |> mapOk ignore

/// The names of the local branches under `refs/heads/<prefix>`: what `set_integration_ref` checks so a repeated call for the same commit
/// cuts a branch of its own instead of failing on the one the first call left, which may hold landings.
let branchNamesUnder (DirPath repoDir) (prefix: string) : Async<Result<Set<string>, string>> =
  runGit repoDir shortTimeout [ "for-each-ref"; "--format=%(refname:short)"; sprintf "refs/heads/%s" prefix ]
  |> mapOk (splitLines >> List.map trim >> Set.ofList)

/// Is `commit` in the history of `descendant` (`git merge-base --is-ancestor`)? A commit that is not reachable, or one git
/// cannot resolve, is not: the caller reads "no" as "the head does not have it".
let isAncestor (repoDir: string) (commit: string) (descendant: string) : Async<bool> =
  async {
    let! exitCode, _, _ = runGitExitCode repoDir shortTimeout [ "merge-base"; "--is-ancestor"; commit; descendant ]
    return exitCode = 0
  }

/// The files git tracks in `repoDir` that match `pattern`, as paths relative to it (`git ls-files <pattern>`).
let trackedFiles (DirPath repoDir) (pattern: string) : Async<Result<string list, string>> =
  runGit repoDir shortTimeout [ "ls-files"; "--full-name"; pattern ]
  |> mapOk splitLines

/// A rebase's error channel carries an infrastructure failure as a marked single-element list (see `classifyRebaseFailure`).
/// This builds that list for a caller that failed a step of the rebase it is part of (regenerating a page, say).
let infraFailureOf (reason: string) : string list = infraError reason

/// Run `exe args` in `dir` and answer its exit code and combined output, bounded by `timeout`. For the one external tool a
/// landing runs after a rebase: the script that regenerates a page. Total: a failure to start is an `Error`.
let runTool (DirPath dir) (timeout: TimeSpan) (exe: string) (args: string list) : Async<Result<string, string>> =
  async {
    let! exitCode, stdout, stderr = runExeExitCode exe dir timeout args
    match exitCode with
    | 0 -> return Ok stdout
    | _ ->
      let tail (text: string) =
        let lines = splitLines text
        lines |> List.skip (max 0 (List.length lines - 20)) |> String.concat "\n"
      let said = [ stderr; stdout ] |> List.tryFind (String.IsNullOrWhiteSpace >> not) |> Option.map tail |> Option.defaultValue "no output"
      return Error(sprintf "%s %s exited %d: %s" exe (String.concat " " args) exitCode said)
  }

/// Commit the working-tree changes to `paths` on the checked-out (detached) HEAD and answer the new head. `Ok None` when
/// nothing changed, so the caller can tell a page that was already right from one that had to be rewritten.
let commitPaths (DirPath dir) (paths: string list) (message: string) : Async<Result<string option, string>> =
  async {
    let! status = runGit dir shortTimeout ([ "status"; "--porcelain"; "--" ] @ paths)
    match status with
    | Error reason -> return Error reason
    | Ok text when String.IsNullOrWhiteSpace text -> return Ok None
    | Ok _ ->
      let! added = runGit dir shortTimeout ([ "add"; "--" ] @ paths)
      match added with
      | Error reason -> return Error reason
      | Ok _ ->
        let! committed =
          runGit dir worktreeTimeout
            [ "-c"; "user.name=SageFs"; "-c"; "user.email=sagefs@localhost"; "commit"; "--quiet"; "--no-verify"; "-m"; message ]
        match committed with
        | Error reason -> return Error reason
        | Ok _ ->
          let! head = revParse dir "HEAD"
          return head |> Result.map Some
  }
