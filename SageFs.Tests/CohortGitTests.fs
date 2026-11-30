module SageFs.Tests.CohortGitTests

open System
open System.Diagnostics
open System.IO
open Expecto
open Expecto.Flip
open SageFs.Features

module Integration = SageFs.Tests.TestInfrastructure.Integration

/// RED tests for sagefs-multiagent-vision.md item 14a: the cohort landing
/// git performer. `SageFs.Features.CohortGit` is the pure-IO layer a LATER
/// slice injects into `CohortOwner`'s effect loop — this suite exercises it
/// standalone, against real throwaway git repos, never against the working
/// repo these tests run from (every repo/worktree path here is a fresh
/// `Directory.CreateTempSubdirectory`, cleaned up in a `finally`).
///
/// These tests spawn a real `git` process per assertion, so they are
/// `[Integration]` (run via `--integration-host`), not part of the fast
/// default suite.
///
/// Independent oracle: the `git` helper below is a SEPARATE, minimal
/// process-spawning implementation from `CohortGit`'s own — assertions
/// compare CohortGit's results against this independent git invocation,
/// never against CohortGit's own output, so a bug shared by both
/// implementations can't hide.
[<Tests>]
let tests =
  Integration.hostList "CohortGit" [

    let gitAvailable () : bool =
      try
        let psi =
          ProcessStartInfo(
            "git", "--version",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false)
        SageFs.Tests.TestInfrastructure.SpawnEnvironment.apply psi
        use proc = Process.Start psi
        proc.WaitForExit(TestTimeouts.childExit) |> ignore
        proc.HasExited && proc.ExitCode = 0
      with _ -> false

    /// Independent oracle: spawns `git` directly, checks the exit code, and
    /// returns trimmed stdout. Used for BOTH fixture setup (init/commit/
    /// checkout) and for verifying CohortGit's results — a fail-loud helper
    /// (throws on nonzero exit) since a broken fixture must never masquerade
    /// as a CohortGit bug.
    let git (dir: string) (args: string list) : Async<string> =
      async {
        let psi =
          ProcessStartInfo(
            "git",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            WorkingDirectory = dir)
        for a in args do psi.ArgumentList.Add a
        SageFs.Tests.TestInfrastructure.SpawnEnvironment.apply psi
        use proc = new Process(StartInfo = psi)
        proc.Start() |> ignore
        let! stdout = proc.StandardOutput.ReadToEndAsync() |> Async.AwaitTask
        let! stderr = proc.StandardError.ReadToEndAsync() |> Async.AwaitTask
        do! proc.WaitForExitAsync() |> Async.AwaitTask
        match proc.ExitCode with
        | 0 -> return stdout.Trim()
        | code -> return failwithf "git %s failed (%d) in %s: %s" (String.concat " " args) code dir stderr
      }

    let initRepo (dir: string) : Async<unit> =
      async {
        let! _ = git dir [ "init"; "--quiet"; "-b"; "main" ]
        let! _ = git dir [ "config"; "user.email"; "sagefs-test@example.com" ]
        let! _ = git dir [ "config"; "user.name"; "SageFs Test" ]
        return ()
      }

    let writeAndCommit (dir: string) (relPath: string) (content: string) (message: string) : Async<unit> =
      async {
        let full = Path.Combine(dir, relPath)
        let parent = Path.GetDirectoryName full
        if not (String.IsNullOrEmpty parent) then Directory.CreateDirectory parent |> ignore
        File.WriteAllText(full, content)
        let! _ = git dir [ "add"; relPath ]
        let! _ = git dir [ "commit"; "--quiet"; "-m"; message ]
        return ()
      }

    let isRebaseInProgress (dir: string) : bool =
      Directory.Exists(Path.Combine(dir, ".git", "rebase-merge"))
      || Directory.Exists(Path.Combine(dir, ".git", "rebase-apply"))

    if not (gitAvailable ()) then
      testCase "git must be available on PATH" <| fun () ->
        failtest "git is not available on PATH — CohortGit's performer requires a real git executable; install git rather than skip this suite"
    else

    yield! [

      testAsync "currentHead returns the HEAD sha after a commit" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-head-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "hello" "initial"
          let! expectedSha = git repo [ "rev-parse"; "HEAD" ]
          let! result = CohortGit.currentHead repo
          match result with
          | Ok sha -> sha |> Expect.equal "sha should match the independent git rev-parse HEAD" expectedSha
          | Error e -> failtestf "expected Ok, got Error %s" e
        finally Directory.Delete(repo, true)
      }

      // `set_integration_ref` hands a caller's string to `rev-parse`. `--show-toplevel` is an option to git, which printed the
      // repository's path, and the cohort then treated that path as the integration sha.
      testAsync "WHY - revParse refuses a reference git would read as an option, so a caller's ref cannot become a flag" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-option-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "hello" "initial"
          for reference in [ "--show-toplevel"; "--output=/tmp/x"; "-h" ] do
            let! result = CohortGit.revParse repo reference
            match result with
            | Error _ -> ()
            | Ok answer -> failtestf "%s was answered as a revision: %s" reference answer
        finally Directory.Delete(repo, true)
      }

      testAsync "diffNames lists exactly the files changed between two commits" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-diff-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "1" "base"
          let! baseSha = git repo [ "rev-parse"; "HEAD" ]
          do! writeAndCommit repo "b.txt" "2" "add b"
          do! writeAndCommit repo "c.txt" "3" "add c"
          let! headSha = git repo [ "rev-parse"; "HEAD" ]
          let! result = CohortGit.diffNames repo baseSha headSha
          match result with
          | Ok files ->
            files |> List.sort |> Expect.equal "should list exactly b.txt and c.txt" [ "b.txt"; "c.txt" ]
          | Error e -> failtestf "expected Ok, got Error %s" e
        finally Directory.Delete(repo, true)
      }

      testAsync "fileAt reads a file as a commit has it, and a commit without the file answers None, which is how an added or deleted project file reads" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-fileat-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "App.fsproj" "<Project />" "base"
          let! baseSha = git repo [ "rev-parse"; "HEAD" ]
          do! writeAndCommit repo "App.fsproj" "<Project Sdk=\"x\" />" "edit the project"
          do! writeAndCommit repo "New.fs" "module New" "add a source file"
          let! headSha = git repo [ "rev-parse"; "HEAD" ]
          let! was = CohortGit.fileAt repo { AtCommit = baseSha; FilePath = "App.fsproj" }
          let! now = CohortGit.fileAt repo { AtCommit = headSha; FilePath = "App.fsproj" }
          was |> Expect.equal "the base's text" (Ok (Some "<Project />"))
          now |> Expect.equal "the head's text" (Ok (Some "<Project Sdk=\"x\" />"))
          let! absent = CohortGit.fileAt repo { AtCommit = baseSha; FilePath = "New.fs" }
          absent |> Expect.equal "the base has no New.fs" (Ok None)
          let! presentAtBase = CohortGit.existsAt repo { AtCommit = baseSha; FilePath = "App.fsproj" }
          let! presentAtHead = CohortGit.existsAt repo { AtCommit = headSha; FilePath = "New.fs" }
          let! missingAtBase = CohortGit.existsAt repo { AtCommit = baseSha; FilePath = "New.fs" }
          presentAtBase |> Expect.isTrue "App.fsproj is in the base"
          presentAtHead |> Expect.isTrue "New.fs is in the head"
          missingAtBase |> Expect.isFalse "New.fs is not in the base"
        finally Directory.Delete(repo, true)
      }

      testAsync "a git answer far larger than the pipe buffer still comes back whole, so both streams are drained while git runs" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-bigout-").FullName
        try
          do! initRepo repo
          let fileCount = 3000
          // 3000 paths of ~200 characters: ~600 KB of `git ls-files` output against a 64 KB pipe.
          for i in 1 .. fileCount do
            File.WriteAllText(Path.Combine(repo, sprintf "%05d-%s.fs" i (String('a', 190))), "")
          let! _ = git repo [ "add"; "." ]
          let! _ = git repo [ "commit"; "--quiet"; "-m"; "many files" ]
          let! result = CohortGit.trackedFsFiles repo
          match result with
          | Ok files -> files |> List.length |> Expect.equal "every tracked path comes back" fileCount
          | Error e -> failtestf "expected Ok, got Error %s" e
        finally Directory.Delete(repo, true)
      }

      testAsync "rebase of a non-conflicting commit onto an advanced main returns Ok and leaves the worktree clean" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-rebase-ok-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "shared.txt" "base\n" "base"
          let! _ = git repo [ "checkout"; "-b"; "feature" ]
          do! writeAndCommit repo "feature.txt" "feature work\n" "feature commit"
          let! _ = git repo [ "checkout"; "main" ]
          do! writeAndCommit repo "main-only.txt" "main progressed\n" "main commit"
          let! ontoSha = git repo [ "rev-parse"; "main" ]
          let! _ = git repo [ "checkout"; "feature" ]
          let! result = CohortGit.rebase repo ontoSha
          match result with
          | Ok newHead ->
            (newHead <> "") |> Expect.isTrue "the returned sha should not be empty"
            let! status = git repo [ "status"; "--porcelain" ]
            status |> Expect.isEmpty "worktree should be clean after a successful rebase"
            isRebaseInProgress repo |> Expect.isFalse "no rebase should be left in progress"
          | Error files -> failtestf "expected Ok, got %A" files
        finally Directory.Delete(repo, true)
      }

      testAsync "rebase with a conflicting change returns Error with the conflicting file, and leaves the worktree clean" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-rebase-conflict-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "shared.txt" "base\n" "base"
          let! _ = git repo [ "checkout"; "-b"; "feature" ]
          do! writeAndCommit repo "shared.txt" "feature change\n" "feature edits shared"
          let! _ = git repo [ "checkout"; "main" ]
          do! writeAndCommit repo "shared.txt" "main change\n" "main edits shared"
          let! ontoSha = git repo [ "rev-parse"; "main" ]
          let! _ = git repo [ "checkout"; "feature" ]
          let! result = CohortGit.rebase repo ontoSha
          match result with
          | Error files ->
            files |> Expect.equal "should report shared.txt as the conflicting file" [ "shared.txt" ]
            do
              match CohortGit.classifyRebaseFailure files with
              | CohortGit.RebaseFailure.Conflict _ -> ()
              | CohortGit.RebaseFailure.InfraFailure reason ->
                failtestf "expected a Conflict, got InfraFailure %s" reason
            let! status = git repo [ "status"; "--porcelain" ]
            status |> Expect.isEmpty "worktree should be clean after an aborted rebase"
            isRebaseInProgress repo |> Expect.isFalse "no rebase should be left in progress"
          | Ok sha -> failtestf "expected a conflict, got Ok %s" sha
        finally Directory.Delete(repo, true)
      }

      testAsync "rebase onto a nonexistent ref is an infra failure, not a conflict, and leaves the worktree clean" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-rebase-infra-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "1" "base"
          let! result = CohortGit.rebase repo "refs/heads/does-not-exist"
          match result with
          | Error files ->
            do
              match CohortGit.classifyRebaseFailure files with
              | CohortGit.RebaseFailure.InfraFailure _ -> ()
              | CohortGit.RebaseFailure.Conflict conflictFiles ->
                failtestf "expected an InfraFailure, got Conflict %A" conflictFiles
            let! status = git repo [ "status"; "--porcelain" ]
            status |> Expect.isEmpty "worktree should be clean after an infra failure too"
            isRebaseInProgress repo |> Expect.isFalse "no rebase should be left in progress"
          | Ok sha -> failtestf "expected Error for a nonexistent onto ref, got Ok %s" sha
        finally Directory.Delete(repo, true)
      }

      testAsync "fastForwardBranch fast-forwards when possible and returns the sha" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-ff-ok-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "1" "base"
          let! _ = git repo [ "checkout"; "-b"; "integration" ]
          do! writeAndCommit repo "b.txt" "2" "advance"
          let! headSha = git repo [ "rev-parse"; "integration" ]
          let! _ = git repo [ "checkout"; "main" ]
          let! mainShaBefore = git repo [ "rev-parse"; "main" ]
          let! result = CohortGit.fastForwardBranch repo "main" headSha mainShaBefore
          match result with
          | Ok sha ->
            sha |> Expect.equal "should return the target sha" headSha
            let! mainSha = git repo [ "rev-parse"; "main" ]
            mainSha |> Expect.equal "main should now point at the target sha" headSha
          | Error e -> failtestf "expected Ok, got Error %s" e
        finally Directory.Delete(repo, true)
      }

      testAsync "fastForwardBranch refuses a branch that moved after the decision, without overwriting it" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-ff-cas-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "1" "base"
          let! verifiedSha = git repo [ "rev-parse"; "main" ]
          do! writeAndCommit repo "b.txt" "2" "advance"
          let! targetSha = git repo [ "rev-parse"; "main" ]
          // A stale landing or the conductor moves the branch between the cohort's decision and the push.
          do! writeAndCommit repo "c.txt" "3" "moved"
          let! movedSha = git repo [ "rev-parse"; "main" ]
          let! result = CohortGit.fastForwardBranch repo "main" targetSha verifiedSha
          match result with
          | Error _ ->
            let! mainShaAfter = git repo [ "rev-parse"; "main" ]
            mainShaAfter |> Expect.equal "the branch stays where the concurrent writer left it" movedSha
          | Ok sha -> failtestf "a moved branch was overwritten, got Ok %s" sha
        finally Directory.Delete(repo, true)
      }

      testAsync "fastForwardBranch returns Error (no merge commit) when ff is impossible" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-ff-fail-").FullName
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "1" "base"
          let! baseSha = git repo [ "rev-parse"; "main" ]
          do! writeAndCommit repo "b.txt" "2" "main diverges"
          let! mainShaBefore = git repo [ "rev-parse"; "main" ]
          let! _ = git repo [ "checkout"; "-b"; "other"; baseSha ]
          do! writeAndCommit repo "c.txt" "3" "other diverges"
          let! otherSha = git repo [ "rev-parse"; "other" ]
          let! result = CohortGit.fastForwardBranch repo "main" otherSha mainShaBefore
          match result with
          | Error _ ->
            let! mainShaAfter = git repo [ "rev-parse"; "main" ]
            mainShaAfter |> Expect.equal "main must be untouched when a fast-forward isn't possible" mainShaBefore
          | Ok sha -> failtestf "expected Error when fast-forward is impossible, got Ok %s" sha
        finally Directory.Delete(repo, true)
      }

      testAsync "addWorktree creates a worktree on a new branch at a base ref, and removeWorktree cleans it up" {
        let repo = Directory.CreateTempSubdirectory("cohortgit-wt-repo-").FullName
        let worktreeParent = Directory.CreateTempSubdirectory("cohortgit-wt-parent-").FullName
        let worktreePath = Path.Combine(worktreeParent, "wt")
        try
          do! initRepo repo
          do! writeAndCommit repo "a.txt" "1" "base"
          let! baseSha = git repo [ "rev-parse"; "main" ]
          let! addResult = CohortGit.addWorktree repo worktreePath "cohort-branch" baseSha
          match addResult with
          | Ok () ->
            Directory.Exists worktreePath |> Expect.isTrue "the worktree directory should exist"
            File.Exists(Path.Combine(worktreePath, "a.txt")) |> Expect.isTrue "the worktree should contain the base ref's files"
            let! removeResult = CohortGit.removeWorktree repo worktreePath
            match removeResult with
            | Ok () -> Directory.Exists worktreePath |> Expect.isFalse "the worktree directory should be removed"
            | Error e -> failtestf "expected removeWorktree to succeed, got Error %s" e
          | Error e -> failtestf "expected addWorktree to succeed, got Error %s" e
        finally
          (try Directory.Delete(repo, true) with _ -> ())
          (try Directory.Delete(worktreeParent, true) with _ -> ())
      }
    ]
  ]

[<Tests>]
let referenceArgumentTests =
  testList "CohortGit.referenceArgument" [
    testCase "WHY - a reference that starts with '-' is refused with a sentence, because git reads it as an option" <| fun _ ->
      for reference in [ "--show-toplevel"; "--output=/tmp/x"; "-h"; "-" ] do
        match CohortGit.referenceArgument reference with
        | Error reason -> reason |> Expect.stringContains "names the reference" reference
        | Ok _ -> failtestf "%s was accepted" reference

    testCase "WHY - an ordinary branch, tag, sha or revision expression passes unchanged" <| fun _ ->
      for reference in [ "HEAD"; "main"; "refs/heads/feature-x"; "v1.2.3"; "56fcabbc"; "HEAD~1"; "main^{commit}" ] do
        CohortGit.referenceArgument reference |> Expect.equal reference (Ok reference)

    testCase "WHY - an empty reference is refused, never handed to git as nothing" <| fun _ ->
      for reference in [ ""; "   " ] do
        CohortGit.referenceArgument reference |> Result.isError |> Expect.isTrue (sprintf "'%s' is refused" reference)
  ]
