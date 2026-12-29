---
tier: 4
concepts: runtime-repo-root, worktree-sibling-lookup
covers: SageFs.Core/RepoPaths.fs
already: You know a worktree's checkout looks different on disk from a normal clone.
learns: This page reads RepoPaths, so you can say how the checkout is found at runtime, what each fallback costs, and why the walk stops after a bounded depth.
tools: proof, grill, quiz-why
---

# find the checkout from the run, then follow a worktree home

<figure class="toy-figure">
<div class="toy" data-toy="concept-flow" data-title="find the checkout from the run, then follow a worktree home" data-config="%5B%7B%22title%22%3A%22Runtime%20repo%20root%22%2C%22detail%22%3A%22these%20windows%20prove%20the%20runtime%20signals%20and%20the%20worktree%20route.%22%7D%2C%7B%22title%22%3A%22Worktree%20sibling%20lookup%22%2C%22detail%22%3A%22a%20worktree%20carries%20a.git%20file%20instead%20of%20a.git%20directory.%22%7D%5D"></div>
<figcaption>Tap a card to follow how each part works.</figcaption>
</figure>

<figure class="thesis-diagram">
<img src="art/hero-sagefs.svg" alt="One daemon owns every session, one worker runs each session and one isolated FSI host runs the user code; the diagram shows the system those parts belong to.">
<figcaption>The SageFS shape this lesson sits in: one daemon, one worker per session, one isolated FSI host.</figcaption>
</figure>

## why

a worktree carries a .git file instead of a .git directory.

<figure class="thesis-diagram">
  <img src="art/cadence-b-hygiene-decisions.svg" alt="a paper-cutout assembly line: a facts slip feeds a pure standing press that sorts into three doors; a plan ticket carries a plan id and one confirmation clip; a guard arch admits a path strictly inside a managed root and refuses a symlink that escapes it.">
  <figcaption>a plan ticket holds one confirmation clip, and a guard arch admits a path inside a managed root.</figcaption>
</figure>

<details class="why-more">
<summary>more explanation and source anchors</summary>

that file points into the main checkout's admin directory. mainCheckoutRoot reads the gitdir: pointer, resolves a relative pointer against the worktree, and walks up to the .git directory whose parent is the main checkout (SageFs.Core/RepoPaths.fs:204#gitdir, SageFs.Core/RepoPaths.fs:222#StringComparison.OrdinalIgnoreCase). siblingCheckoutDir then looks beside the main checkout (SageFs.Core/RepoPaths.fs:240#NEXT).

compiled code remembers where the compiler saw it. a moved test assembly can then read a fixture from a tree that no longer exists. RepoPaths resolves the checkout during the run. an explicit SAGEFS_REPO_ROOT wins, then the executing assembly location leads, and the working directory is the last fallback (SageFs.Core/RepoPaths.fs:174#Environment.GetEnvironmentVariable, SageFs.Core/RepoPaths.fs:166#operator). the walk looks for SageFs.slnx and stops after 24 levels (SageFs.Core/RepoPaths.fs:51#SageFs.slnx, SageFs.Core/RepoPaths.fs:57#unbounded). it accepts .git as a file or a directory, so a worktree passes the same probe as a normal checkout (SageFs.Core/RepoPaths.fs:74#Directory.Exists).
---
the decisive line is SageFs.Core/RepoPaths.fs:139#Reflection.Assembly.GetExecutingAssembly.

```proof
sed -n '136,152p' SageFs.Core/RepoPaths.fs
---
let assemblyRepoRoot () : string option =
    let asmDir =
        try
            let loc = Reflection.Assembly.GetExecutingAssembly().Location
            if String.IsNullOrWhiteSpace loc then None else Some loc
        with _ ->
            // A shadow-copied or otherwise relocated assembly can refuse to report its
            // location. Falling back to the host base directory is still better than
            // inventing a path, and the caller falls back again if it is not in a repo.
            Some AppContext.BaseDirectory

    match asmDir with
    | None -> None
    | Some loc ->
        match Path.GetDirectoryName loc with
        | d when not (String.IsNullOrWhiteSpace d) -> findRepoRootUpward d
        | _ -> findRepoRootUpward AppContext.BaseDirectory
```

these windows prove the runtime signals and the worktree route. they do not invent a root when the marker or pointer cannot be read.

</details>

<figure class="toy-figure">
<div class="toy" data-toy="flip-deck" data-title="What breaks when this rule is missed?" data-config="%5B%7B%22title%22%3A%22Runtime%20repo%20root%22%2C%22detail%22%3A%22a%20hardcoded%20build%20path%20sends%20a%20moved%20fixture%20to%20the%20wrong%20checkout.%22%7D%2C%7B%22title%22%3A%22Worktree%20sibling%20lookup%22%2C%22detail%22%3A%22using%20the%20worktree%20root's%20parent%20finds%20the%20worktree%20admin%20directory%2C%20which%20holds%20no%20sibling%20repositories.%22%7D%2C%7B%22title%22%3A%22Runtime%20repo%20root%22%2C%22detail%22%3A%22guessing%20another%20main%20checkout%20makes%20an%20unreadable%20pointer%20worse.%22%7D%5D"></div>
<figcaption>Turn a card over to see what breaks.</figcaption>
</figure>

## what breaks

a hardcoded build path sends a moved fixture to the wrong checkout.

<details class="breaks-more">
<summary>more failure modes</summary>

AppContext.BaseDirectory names the current host, so under dotnet fsi it can name the compiler install instead of the calling assembly (SageFs.Core/RepoPaths.fs:118#HOST). a caller that treats a missing root as success then reads from a plausible wrong tree.

using the worktree root's parent finds the worktree admin directory, which holds no sibling repositories (SageFs.Core/RepoPaths.fs:241#holds). sagefs.nvim then looks missing even when it sits beside the main checkout.

guessing another main checkout makes an unreadable pointer worse. mainCheckoutRoot answers the supplied root when the file cannot be read (SageFs.Core/RepoPaths.fs:212#unreadable).

</details>

<details class="lesson-more">
<summary>go deeper: where it fits · try it</summary>

## where it fits

read this page before fixture code or workspace cleanup. `host-build-cache` uses the resolved working directory to choose the project's SDK. `hygiene-decisions` consumes paths that can name either a main checkout or a worktree. `wire-contract` starts after the host location is settled.

<figure class="thesis-diagram">
  <img src="art/sagefs-boot.svg" alt="Saved settings sheets and one port rule plug into a stone gate while the work clock stays dark and help and version leave by a side path.">
  <figcaption>Saved settings and one port rule plug into a stone gate while the work clock stays dark.</figcaption>
</figure>

## try it

1. create a worktree with a relative gitdir: pointer and call mainCheckoutRoot from its root.
2. call siblingCheckoutDir for a repository that sits beside the main checkout.
3. compare that answer with a lookup made from the worktree root's parent. the first finds the sibling, and the second lands in the admin directory.

the decisive line is SageFs.Core/RepoPaths.fs:222#StringComparison.OrdinalIgnoreCase.

```proof
sed -n '214,228p' SageFs.Core/RepoPaths.fs
---
let mainCheckoutRoot (root: string) : string =
    let gitPath = Path.Combine(root, GitDirName)
    match File.Exists gitPath with
    | false -> root
    | true ->
        try
            let contents = (File.ReadAllText gitPath).Trim()
            let pointer =
                match contents.StartsWith(GitFilePointerPrefix, StringComparison.OrdinalIgnoreCase) with
                | true -> contents.Substring(GitFilePointerPrefix.Length).Trim()
                | false -> contents
            let adminDir =
                match Path.IsPathRooted pointer with
                | true -> pointer
                | false -> Path.GetFullPath(Path.Combine(root, pointer))
```

the decisive line is SageFs.Core/RepoPaths.fs:240#NEXT.

```proof
sed -n '240,244p' SageFs.Core/RepoPaths.fs
---
/// Where a repository that lives NEXT TO this one (`sagefs.nvim`) is checked out: a child of the main checkout's
/// parent. From a worktree the repo root's own parent is `<main>/.claude/worktrees`, which holds no siblings,
/// so the lookup goes through `mainCheckoutRoot` and finds the same directory from either kind of checkout.
let siblingCheckoutDir (root: string) (name: string) : string =
    Path.Combine(Path.GetDirectoryName(mainCheckoutRoot root), name) |> Path.GetFullPath
```

</details>
