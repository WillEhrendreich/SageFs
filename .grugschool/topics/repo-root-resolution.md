---
tier: 4
concepts: runtime-repo-root, worktree-sibling-lookup
covers: SageFs.Core/RepoPaths.fs
already: You know a worktree's checkout looks different on disk from a normal clone.
learns: This page reads RepoPaths, so you can say how the checkout is found at runtime, what each fallback costs, and why the walk stops after a bounded depth.
tools: proof, grill, quiz-why
---

# find the checkout from the run, then follow a worktree home

<figure class="toy-figure" data-concepts="runtime-repo-root, worktree-sibling-lookup">
<div class="toy" data-toy="trace-model" data-model="repo-root-resolution" data-title="How does the run find its checkout?"></div>
<figcaption>Change the root lookup and worktree pointer. Runtime paths follow a moved checkout and the worktree gitdir identifies its main home.</figcaption>
</figure>

## why

a worktree carries a .git file instead of a .git directory.

```diagram
kind: flow
tag: hygiene
title: decide from facts before touching a disk
sub: a decision from facts, a confirmation for one plan, and a path that stays put
node: cream | facts at the edge | +git status; +process table; +size · owner liveness; decides nothing
node: stone | standingOf | +total · no disk; +same facts, same answer
node: amber | what a standing allows | +Reclaimable: one confirm; +NeedsReview: rescue cmd; +Untouchable: left alone; +unknown: stays shut
node: moss | plan and afterLook | +safeOnly confirms shown id; +identity still same?; +fresh standing reclaimable?
node: rust | Guard inside root | +symlink escapes refused; +operations run last
footer: changed after the plan? skip; never operate.
caption: a plan ticket holds one confirmation clip, and a guard arch admits a path inside a managed root.
```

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

```diagram
kind: flow
tag: boot
title: settings and port ownership are seated before work starts
sub: saved settings, machine tier and one port answer are fixed before a wait begins
node: cream | saved settings | +data dir; +saved settings; +tier; +snapshot
node: stone | one port rule | +flag over configured; +environment over saved; +default last
node: amber | two pins seated | +settings; +port; +no reads past here
node: moss | work starts | +watchdog; +bridge; +Timeouts first read
node: rust | side path | +help / version; +skip the probe
footer: an early read before the pins is the bug the gate refuses.
caption: Saved settings and one port rule plug into a stone gate while the work clock stays dark.
```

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
