<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>AGENTS.md</title>
<link rel="stylesheet" href="grug.css">
<link rel="stylesheet" href="art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="index.html">back to the school</a></p>
<h1>AGENTS.md</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  # SageFs: Coding Agent Guidelines
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  ## STOP: Read This Before Anything Else
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  **The SageFs daemon is a long-running process that never exits on its own.** It hosts the FSI session, MCP server, and dashboard on ports 37749/37750. You will be tempted to wait for it. DO NOT.
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  **The cardinal rule, stated three times because it is the only thing you keep getting wrong:**
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  1. **NEVER narrate a wait to the user.** After starting a daemon, do not write &quot;verifying&quot; or &quot;checking&quot; or &quot;started&quot; and then stop. The next thing you produce must be a tool result: specifically a screenshot, an HTTP probe with a hard timeout, or the next concrete step. A chat message that is not a result or a question is the failure mode.
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  2. **NEVER call a command that blocks on the daemon&#39;s lifetime.** `Wait-Process`, `Start-Process -Wait`, waiting for a process to exit, `taskkill /T /F` on the daemon while also awaiting the result, all of these will hang forever because the daemon is not supposed to exit.
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  3. **NEVER treat `Start-Sleep` as &quot;wait for the daemon to be ready&quot; without a follow-up tool call in the same turn.** `Start-Sleep 3` followed by a chat message is the same hang, just shorter. `Start-Sleep 3` followed by a screenshot is fine. The sleep is not the problem. The text after the sleep is the problem.
<a id="L14"></a><span class="ln">  14</span>  
<a id="L15"></a><span class="ln">  15</span>  4. **NEVER re-derive an MCP connection from scratch. Run `dotnet fsi scripts/reconnect-mcp.fsx`.** If every MCP tool answers `404 Session not found`, the connection is live and points at a session the daemon no longer has (installing a build restarts the daemon, so the client&#39;s id dies). The script re-initializes and proves it; `OK` means you are live. The durable fix is the stdio bridge, `claude mcp add sagefs -- sagefs mcp`. Details: &quot;404 Session not found&quot; in `docs/mcp-tools.md` and `skills/sagefs/troubleshooting.md` (which also says to check the daemon&#39;s version first).
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  5. **NEVER hand-roll an MCP client over HTTP, and never script an edit with `python3 -c`.** A hand-rolled client initializes fine, then hangs on `tools/call`, because the bridge writes diagnostics to stderr and an unread pipe fills and blocks it. Drain stderr on its own thread and read until the response ID you asked for, since responses are SSE-framed and a fixed line count deadlocks. For edits use the exact editor tool (`skills/sagefs/design.md`).
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  6. **A tool that never answers is a BUG in the product, not a timeout to work around.** A scope-colliding `join_cohort` leaves the bridge alive and streaming notifications while producing NO response at all, so the caller&#39;s only signal is a hang. An agent that reads that concludes &quot;hard limit, no workaround&quot;, which is a wrong conclusion produced by a missing answer. If a tool call you made produced no response, say so and treat it as a defect; do not re-derive the answer from the absence.
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  7. **A lazy registry&#39;s &quot;on create&quot; hook misses everything seeded before it.** `CohortOwners.SetOnOwnerStarted` fires when an owner is created. `DaemonMode.fs` seeded the daemon&#39;s own owner about 100 lines before registering the hook, so that cohort had no subscriber and the dashboard&#39;s cohort panel froze after its first render. Later scopes worked, which made it read as a stale-count bug. Subscribe anything created before the hook by hand, and if the hook body is more than a line, name it and call it from both places.
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>  8. **A count can measure a different collection than readers assume.** `CohortFrame.MemberIds` holds every member a cohort has ever seen (departed members stay so their claims resolve); `MemberSeat` says who is present. Both renderers counted `MemberIds` and showed &quot;1 member&quot; beside a VACANT conductor. Fixing that broke two other things, pinned in `CohortPanelTests`: `ClaimHolderIndex` indexes `MemberIds`, and the claims list sits inside the &quot;has members&quot; branch. Before changing a count, grep every use of the old collection&#39;s length: it is also a loop bound and an index bound.
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  9. **A failing &quot;the fixture assembly loads&quot; assertion describes the fixture.** Read the assertion&#39;s subject before concluding the feature under test is broken. The inlined-callee hot-reload case died there because an `AssemblyBuilder` assembly reports an empty `Location`; its fixture is now a real `.dll` written with `Mono.Cecil`.
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>  ## Concrete patterns:
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>  - Starting the daemon: one `Start-Process ... -WindowStyle Hidden` (no `-Wait`), one `Start-Sleep -Seconds 3` for warmup, then the next tool call is the screenshot. Nothing in between.
<a id="L30"></a><span class="ln">  30</span>  - Verifying the daemon is up: `Invoke-WebRequest -TimeoutSec 3` with a hard timeout. If it returns, great. If it throws a timeout exception, kill the request and report the state. Do not retry indefinitely.
<a id="L31"></a><span class="ln">  31</span>  - Killing the daemon: `Get-Process -Name &quot;SageFs&quot; | Stop-Process -Force` returns immediately. Never combine that with a `Wait-Process`.
<a id="L32"></a><span class="ln">  32</span>  - The &quot;is it up&quot; check is the screenshot. Not a chat message, not a sleep, not a status probe. The screenshot.
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>  **If you catch yourself writing a sentence that contains &quot;waiting&quot;, &quot;let me check&quot;, &quot;verifying&quot;, &quot;starting up&quot;, or &quot;should be ready&quot;** between starting a process and your next tool call, stop. Skip the sentence. Make the tool call.
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  **You have failed this rule on the very first turn of this session, and on the turn immediately after being told about it, and on multiple turns after that. The next failure is a refusal to do the work, not a sentence of acknowledgment.**
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  ## The inner loop: the SageFs REPL, always
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>  Load and follow [`skills/sagefs/SKILL.md`](skills/sagefs/SKILL.md) before
<a id="L41"></a><span class="ln">  41</span>  touching F#. The short version: the SageFs REPL (MCP) is the inner loop, and
<a id="L42"></a><span class="ln">  42</span>  `dotnet build` / `dotnet test` is the final gate only. If you brief a
<a id="L43"></a><span class="ln">  43</span>  sub-agent, put the loop in the brief. Sub-agents don&#39;t inherit it.
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>  Working on SageFs itself has two extra catches:
<a id="L46"></a><span class="ln">  46</span>  - **Build before `create_session`.** A session loads compiled output. If it
<a id="L47"></a><span class="ln">  47</span>    still fails with &quot;Not all DLLs are found&quot; after a build, treat it as a SageFs
<a id="L48"></a><span class="ln">  48</span>    bug and report the paths it names. SageFs.Core, SageFs.Host and SageFs
<a id="L49"></a><span class="ln">  49</span>    multi-target net10.0;net11.0, and 0.6.782 resolved those references wrong,
<a id="L50"></a><span class="ln">  50</span>    so a session on SageFs.Tests faulted even when everything was built.
<a id="L51"></a><span class="ln">  51</span>    **In this repo that bug is yours to fix, not to route around.** On 2026-10-18
<a id="L52"></a><span class="ln">  52</span>    about twenty agents hit it in fresh worktrees (#153), took the `dotnet build`
<a id="L53"></a><span class="ln">  53</span>    escape hatch, and reported it, each correctly by the letter of the skill, and
<a id="L54"></a><span class="ln">  54</span>    the hatch quietly became the normal path. So if a session on this repo will
<a id="L55"></a><span class="ln">  55</span>    not load, stop and fix the cause (or file it with the exact paths) before you
<a id="L56"></a><span class="ln">  56</span>    carry on with the task; do not build around it.
<a id="L57"></a><span class="ln">  57</span>  - **The daemon runs the build you are working against, always.** A lagging daemon costs signal: sessions
<a id="L58"></a><span class="ln">  58</span>    refuse on a version mismatch, `hard_reset_fsi_session rebuild=true` fails on bugs already fixed, and a
<a id="L59"></a><span class="ln">  59</span>    merged fix that is not running looks broken. Run `dotnet fsi scripts/install-local.fsx -- --status` at the start of
<a id="L60"></a><span class="ln">  60</span>    work. If it says master is ahead, run `dotnet fsi scripts/install-local.fsx -- --build --force` (or pass a
<a id="L61"></a><span class="ln">  61</span>    `&lt;sha&gt;` with `--force` to install the nupkg a gate built). It installs the package as the global tool, restarts the
<a id="L62"></a><span class="ln">  62</span>    daemon and reads the version back. Open sessions are dropped on purpose, and nobody asks first:
<a id="L63"></a><span class="ln">  63</span>    upgrading the daemon always wins. `scripts/ship.fsx` does this itself after the gate and before the push.
<a id="L64"></a><span class="ln">  64</span>  - **Self-hosting skew.** A worktree&#39;s `SageFs.Core` can be newer than the
<a id="L65"></a><span class="ln">  65</span>    installed daemon (the daemon is whatever was last published). A
<a id="L66"></a><span class="ln">  66</span>    session that loads Core can then refuse with a version mismatch, or a
<a id="L67"></a><span class="ln">  67</span>    &quot;type not found, Version=...&quot; error. That&#39;s a known SageFs bug. Report the
<a id="L68"></a><span class="ln">  68</span>    exact error, work in a session that doesn&#39;t load Core if you can (pure files
<a id="L69"></a><span class="ln">  69</span>    can be `#load`ed into any session), and only then fall back to `dotnet` for
<a id="L70"></a><span class="ln">  70</span>    that step. Never silently.
<a id="L71"></a><span class="ln">  71</span>  - **A project&#39;s own `bin` can hold a STALE `SageFs.Core.dll`, and the symptom
<a id="L72"></a><span class="ln">  72</span>    hides.** A project that references SageFs.Core carries a copy of it in
<a id="L73"></a><span class="ln">  73</span>    `bin/&lt;config&gt;/&lt;tfm&gt;/`, and MSBuild only refreshes that copy when it thinks
<a id="L74"></a><span class="ln">  74</span>    it must. Change SageFs.Core, build the daemon, and the project&#39;s copy can
<a id="L75"></a><span class="ln">  75</span>    still be the old build: same version, different code. The daemon adopted it
<a id="L76"></a><span class="ln">  76</span>    (the adoption check compared the version, which matches) and the worker died
<a id="L77"></a><span class="ln">  77</span>    with a `MissingMethodException` for a method the daemon&#39;s own code calls. The
<a id="L78"></a><span class="ln">  78</span>    session then never reached Ready, and the only trace was a stack trace in a
<a id="L79"></a><span class="ln">  79</span>    worker log: a 120-second timeout with nothing to read. The daemon now
<a id="L80"></a><span class="ln">  80</span>    refuses that candidate with a message that says which file to rebuild, and it
<a id="L81"></a><span class="ln">  81</span>    refuses it in seconds. Creating a session now goes one step further: it removes
<a id="L82"></a><span class="ln">  82</span>    such a stale copy (same version, different bytes, older than the daemon&#39;s build)
<a id="L83"></a><span class="ln">  83</span>    and rebuilds the project before the spawn (`HostCoreAdoption.removeStaleCopiesFor`),
<a id="L84"></a><span class="ln">  84</span>    so the refusal is left for a copy the rebuild could not replace. If a session on this repo hangs in warmup, check the
<a id="L85"></a><span class="ln">  85</span>    timestamp on the project&#39;s `bin/**/SageFs.Core.dll` against the tree&#39;s before
<a id="L86"></a><span class="ln">  86</span>    you read anything else.
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>  ## Editing: exact calls, and never a bulk rewrite
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>  The loop above is for CODE. This is for CHANGING it, and the rule is narrow on
<a id="L91"></a><span class="ln">  91</span>  purpose: a scripted edit that might land wrong is worse than no edit, because a
<a id="L92"></a><span class="ln">  92</span>  silent no-op reads exactly like a successful one.
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>  - **No `sed -i`, no `python3 -c` file rewrites, no regex bulk edits.** They
<a id="L95"></a><span class="ln">  95</span>    rewrite what they did not read, they swallow the one file that differed, and
<a id="L96"></a><span class="ln">  96</span>    they cannot tell you which of thirty call sites they actually changed.
<a id="L97"></a><span class="ln">  97</span>  - **Use the editor tool for a specific change**: read the region, then replace
<a id="L98"></a><span class="ln">  98</span>    that exact text. A call that did not match is a bug to investigate, not
<a id="L99"></a><span class="ln">  99</span>    something to widen until something sticks.
<a id="L100"></a><span class="ln"> 100</span>  - **Scripting is F#, and it is dogfooded.** A repeated mechanical change goes
<a id="L101"></a><span class="ln"> 101</span>    in an `.fsx` run through SageFs, because the script is then F# you can
<a id="L102"></a><span class="ln"> 102</span>    evaluate, and it reports its own result. It MUST assert that each
<a id="L103"></a><span class="ln"> 103</span>    replacement matched, and say so out loud, rather than exiting quietly.
<a id="L104"></a><span class="ln"> 104</span>  - **Verify the diff after any scripted change.** A pattern that matched in
<a id="L105"></a><span class="ln"> 105</span>    4 files and silently missed a 5th is the failure mode this rule exists to
<a id="L106"></a><span class="ln"> 106</span>    prevent.
<a id="L107"></a><span class="ln"> 107</span>  - **Gates run in a background agent you do not block on.** The release gate is
<a id="L108"></a><span class="ln"> 108</span>    a decision, not an iteration tool; re-rolling it to escape a flake costs
<a id="L109"></a><span class="ln"> 109</span>    minutes and proves nothing. Launch it, keep working, read the result when you
<a id="L110"></a><span class="ln"> 110</span>    need it. Never poll it in a loop, that is the same waste as blocking.
<a id="L111"></a><span class="ln"> 111</span>  - **Never `#load` an already-loaded project.** `#load`ing a Core file into a
<a id="L112"></a><span class="ln"> 112</span>    session that has Core loaded produces two copies of every type, and the
<a id="L113"></a><span class="ln"> 113</span>    symptom is a misleading incompatibility error
<a id="L114"></a><span class="ln"> 114</span>    (`The type &#39;FSI_0035.SageFs.H&#39; is not compatible with the type &#39;SageFs.H&#39;`),
<a id="L115"></a><span class="ln"> 115</span>    not a load failure. Use the loaded types directly; `#load` only a PURE file
<a id="L116"></a><span class="ln"> 116</span>    with no dependency on the loaded project.
<a id="L117"></a><span class="ln"> 117</span>  - **Prove the change in the REPL before you write it to a file.** An eval is
<a id="L118"></a><span class="ln"> 118</span>    under a second; a build that catches your misread type is two minutes, and it
<a id="L119"></a><span class="ln"> 119</span>    catches it *after* you have edited. The full sequence, prove, persist, then
<a id="L120"></a><span class="ln"> 120</span>    `hard_reset_fsi_session rebuild=true` to re-verify, is in
<a id="L121"></a><span class="ln"> 121</span>    [`skills/sagefs/editing.md`](skills/sagefs/editing.md) under &quot;Editing: prove
<a id="L122"></a><span class="ln"> 122</span>    it, then write it&quot;. Read that section before your first edit in a session.
<a id="L123"></a><span class="ln"> 123</span>  - **&quot;I can&#39;t verify that in the session&quot; is a conclusion you have not earned
<a id="L124"></a><span class="ln"> 124</span>    yet.** A session that loads `SageFs.Core` has Core&#39;s whole dependency closure
<a id="L125"></a><span class="ln"> 125</span>    loaded with it. A Fantomas/FCS type that Core walks is in the live session, and
<a id="L126"></a><span class="ln"> 126</span>    `AppDomain.CurrentDomain.GetAssemblies()` will name it:
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    ```
<a id="L129"></a><span class="ln"> 129</span>    PROBE Fantomas SynField = Range:Range | ... | fieldType:SynType | idOpt:...
<a id="L130"></a><span class="ln"> 130</span>    ```
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>    That answer took **seven `dotnet build` cycles** to get by fighting the
<a id="L133"></a><span class="ln"> 133</span>    compiler about it, and **one `send_fsharp_code` eval** to get by asking. If
<a id="L134"></a><span class="ln"> 134</span>    you catch yourself reaching for a build to find out what a type looks like,
<a id="L135"></a><span class="ln"> 135</span>    stop: reflect over the loaded assemblies instead. Use `dotnet build` to check
<a id="L136"></a><span class="ln"> 136</span>    that an edit COMPILES, never to discover what a type IS.
<a id="L137"></a><span class="ln"> 137</span>  - **`Editing.fs` is the executable form of the rules above.** If you are about
<a id="L138"></a><span class="ln"> 138</span>    to do a repeated mechanical change, `SageFs.Editing.applyInOrder` is the
<a id="L139"></a><span class="ln"> 139</span>    total-or-reported version: a replacement either applies or says why it did
<a id="L140"></a><span class="ln"> 140</span>    not, an ambiguous find refuses rather than guessing, and the find text
<a id="L141"></a><span class="ln"> 141</span>    travels with the refusal. Prefer it to a hand-rolled loop.
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  ## Instructions for agents in this repo
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>  - **`AGENTS.md` is the single source of truth.** `CLAUDE.md` is `@AGENTS.md`
<a id="L146"></a><span class="ln"> 146</span>    plus an auto-synced taste mirror; the `@` import means the live instructions
<a id="L147"></a><span class="ln"> 147</span>    always arrive. Do not duplicate rules between the two, that is how they
<a id="L148"></a><span class="ln"> 148</span>    drift. The skill, not this file, is what loads automatically on an F# task,
<a id="L149"></a><span class="ln"> 149</span>    so anything an agent must obey *before its first edit* belongs there.
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>  
<a id="L152"></a><span class="ln"> 152</span>  ## Project Overview
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  SageFs is F# Interactive that already has your project loaded, re-runs the affected tests on unsaved edits, and patches the running app on save. VS Code, Neovim, a web dashboard and an MCP server for agents all share its sessions. A daemon hosts persistent, isolated F# Interactive sessions, one worker process each.
<a id="L155"></a><span class="ln"> 155</span>  
<a id="L156"></a><span class="ln"> 156</span>  The built-in SageTUI client and legacy TUI are deprecated, and their source stays inside `SageFs/`. Do not treat them as current product surfaces or add new product documentation for them. The `SageFs.Gui` Raylib frontend and the Visual Studio extension (`sagefs-vs/`) were removed from the tree on 2026-11-03 and are in git history; do not bring either back or route new engineering effort into them. Preserve the Raylib application and game demos under `samples/`, because they demonstrate SageFs support for game projects and do not depend on the removed GUI frontend.
<a id="L157"></a><span class="ln"> 157</span>  
<a id="L158"></a><span class="ln"> 158</span>  ## Language &amp; Stack
<a id="L159"></a><span class="ln"> 159</span>  
<a id="L160"></a><span class="ln"> 160</span>  - **Primary language**: F# (functional programming)
<a id="L161"></a><span class="ln"> 161</span>  - **Target framework**: `net11.0` (the shipped tool closure. SageFs, SageFs.Core, SageFs.Host, multi-targets `net10.0;net11.0`; see `Directory.Build.props`)
<a id="L162"></a><span class="ln"> 162</span>  - **Solution format**: `.slnx` (not `.sln`)
<a id="L163"></a><span class="ln"> 163</span>  - **Web framework**: Falco (functional web framework for ASP.NET Core)
<a id="L164"></a><span class="ln"> 164</span>  - **HTML rendering**: Falco.Markup
<a id="L165"></a><span class="ln"> 165</span>  - **Real-time UI**: Falco.Datastar (SSE-based)
<a id="L166"></a><span class="ln"> 166</span>  - **Testing**: Expecto (behavior-driven, property-based with FsCheck)
<a id="L167"></a><span class="ln"> 167</span>  - **Snapshot testing**: Verify
<a id="L168"></a><span class="ln"> 168</span>  - **Persistence**: Binary manifest format (.sagefm) for session and test state
<a id="L169"></a><span class="ln"> 169</span>  - **Package management**: Central package management via `Directory.Packages.props`
<a id="L170"></a><span class="ln"> 170</span>  
<a id="L171"></a><span class="ln"> 171</span>  ## Critical Coding Standards
<a id="L172"></a><span class="ln"> 172</span>  
<a id="L173"></a><span class="ln"> 173</span>  ### Indentation
<a id="L174"></a><span class="ln"> 174</span>  - **ALWAYS use 2 spaces**, never 4 spaces: this is non-negotiable across the entire codebase.
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>  ### One home for each kind of decision (ratcheted, never magic)
<a id="L177"></a><span class="ln"> 177</span>  
<a id="L178"></a><span class="ln"> 178</span>  A value that several places must agree on has one named home, and a test counts the places
<a id="L179"></a><span class="ln"> 179</span>  that still decide for themselves. Each count only goes down. A file that is not in a
<a id="L180"></a><span class="ln"> 180</span>  budget table has a budget of zero, and a budget above the real count is itself a failure.
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>  - **Durations.** `Timeouts` (`SageFs.Core/Timeouts.fs`) is the product&#39;s. A constant says
<a id="L183"></a><span class="ln"> 183</span>    what the wait is FOR and why that long, is named for that purpose and never for its
<a id="L184"></a><span class="ln"> 184</span>    value, and takes an `envOrDefault` override only if an operator could need to tune it.
<a id="L185"></a><span class="ln"> 185</span>    A test takes a production duration from `Timeouts`, never from a copy. A duration a test
<a id="L186"></a><span class="ln"> 186</span>    picks on purpose lives in `SageFs.Tests/TestTimeouts.fs` (`TestTimeouts`, and
<a id="L187"></a><span class="ln"> 187</span>    `FixtureDurations` for made-up result durations that nothing reads back). No bare
<a id="L188"></a><span class="ln"> 188</span>    `TimeSpan.FromSeconds 20.`, `Task.Delay 250`, `60_000` or `timeout = 5000` at a call site.
<a id="L189"></a><span class="ln"> 189</span>    `TimeoutLiteralsTests` is the ratchet.
<a id="L190"></a><span class="ln"> 190</span>  - **JSON.** `SageFs.Json` (`SageFs.Core/Json.fs`) is the one place that serializes and
<a id="L191"></a><span class="ln"> 191</span>    deserializes. A call site names a profile (naming, layout, nulls, union encoding) and never
<a id="L192"></a><span class="ln"> 192</span>    builds a `JsonSerializerOptions` or calls `JsonSerializer` itself. Every profile carries the
<a id="L193"></a><span class="ln"> 193</span>    F# converter, so a value is the same text on .NET 10 and .NET 11 (.NET 11 writes an F#
<a id="L194"></a><span class="ln"> 194</span>    union and .NET 10 throws). Read a record that clients may send with optional fields left
<a id="L195"></a><span class="ln"> 195</span>    out with the `omitNulls` profile. `JsonCentralizationTests` is the ratchet.
<a id="L196"></a><span class="ln"> 196</span>  - **Closed sets of strings** are discriminated unions with one exhaustive to-string function.
<a id="L197"></a><span class="ln"> 197</span>  
<a id="L198"></a><span class="ln"> 198</span>  ### Package References
<a id="L199"></a><span class="ln"> 199</span>  - **NEVER** include `Version` attributes in `&lt;PackageReference&gt;` elements in `.fsproj` files.
<a id="L200"></a><span class="ln"> 200</span>  - All versions are defined centrally in `Directory.Packages.props` at the repo root.
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>  ### Commit Messages
<a id="L203"></a><span class="ln"> 203</span>  - Use **Conventional Commits** format: `type(scope): description`
<a id="L204"></a><span class="ln"> 204</span>  - Types: `feat`, `fix`, `refactor`, `docs`, `test`, `chore`, `perf`, `style`, `ci`, `build`
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  ### Writing: no slop
<a id="L207"></a><span class="ln"> 207</span>  Will finds every Claude-ism gross, and none of them outranks another: negative parallelisms,
<a id="L208"></a><span class="ln"> 208</span>  staged openers, staged emphasis, closing beats, weasel attribution, fake-insight tails, marketing
<a id="L209"></a><span class="ln"> 209</span>  register, stock phrases, transition crutches, filler grammar, hyphenated clich&#233;s, business jargon,
<a id="L210"></a><span class="ln"> 210</span>  template residue, and the landing beat. The full rules with examples are in `~/.claude/CLAUDE.md`
<a id="L211"></a><span class="ln"> 211</span>  under &quot;Writing: no slop&quot;, and the catalogue with replacements is the `plain-english` skill
<a id="L212"></a><span class="ln"> 212</span>  (`~/.agents/skills/plain-english/SKILL.md`). They apply to every kind of prose an agent writes: docs,
<a id="L213"></a><span class="ln"> 213</span>  release notes, commit messages, code comments, issue text, PR descriptions, chat replies.
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>  
<a id="L216"></a><span class="ln"> 216</span>  ### F# Style
<a id="L217"></a><span class="ln"> 217</span>  - Favor immutable types, discriminated unions, pattern matching, and pipeline operators (`|&gt;`)
<a id="L218"></a><span class="ln"> 218</span>  - Use `Result&lt;&#39;T, &#39;TError&gt;` for operations that can fail
<a id="L219"></a><span class="ln"> 219</span>  - Keep domain logic pure: side effects only at system edges
<a id="L220"></a><span class="ln"> 220</span>  - Small, composable functions with clear intent
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>  ### Testing
<a id="L223"></a><span class="ln"> 223</span>  - Tests use Expecto with `Expecto.Flip`, **message is always the first argument**:
<a id="L224"></a><span class="ln"> 224</span>    ```fsharp
<a id="L225"></a><span class="ln"> 225</span>    actual |&gt; Expect.equal &quot;should be 42&quot; 42
<a id="L226"></a><span class="ln"> 226</span>    actual |&gt; Expect.isTrue &quot;should be true&quot;
<a id="L227"></a><span class="ln"> 227</span>    ```
<a id="L228"></a><span class="ln"> 228</span>  - Run tests via the SageFs REPL, not `dotnet test`
<a id="L229"></a><span class="ln"> 229</span>  - Run the ratchet lane after any edit and before committing: `dotnet build SageFs.Tests -c Release`, then `dotnet SageFs.Tests/bin/Release/net11.0/SageFs.Tests.dll --ratchets`. It runs only the ratchets (the budget, literal-count, stale-generated-page and CI-wiring tests, registered by reference with `Ratchet.register` in `TestInfrastructure.fs`) and takes seconds after the build. The release gate and `scripts/ship.fsx` run the same lane first and stop on red, so a red ratchet costs minutes, not twenty. A budget that went down is lowered by `--ratchets --tighten`, never by hand.
<a id="L230"></a><span class="ln"> 230</span>  - Property-based tests (FsCheck) are preferred over example-based tests
<a id="L231"></a><span class="ln"> 231</span>  - **Work a test starts and then bounds starts without a pool thread.** `Async.StartAsTask`, `Async.Start` and `Task.Run` queue the first step to the thread pool, and a deadline or a &quot;nothing happened&quot; window that opens before a pool thread is free times the queue as well as the work. The suite measured it (`SAGEFS_POOL_SAMPLE=&lt;file&gt;` writes how long a marker item waited to start; one default run read 1.36 s): CPU-bound simulations and blocking cases hold the pool&#39;s threads at times. Use `Started.asTask` / `Started.andForget` (`SageFs.Tests/Started.fs`, first step on the calling thread) for async work and `TestInfrastructure.DedicatedThread.run` for blocking work. `PoolDeadlineRatchetTests` counts the spawns that still carry a deadline; the budget is zero.
<a id="L232"></a><span class="ln"> 232</span>  - **A perf budget measures the work.** `PerfBudget.minMs` and the Cohort budgets read the calling thread&#39;s CPU time (`PerfBudget.nowMs`), so a busy machine cannot fail them, and a budget list is `testSequenced`. Anything else that has to be a wall-clock number runs in a tier that runs alone, never in the parallel default suite. An assertion that a route finished inside N seconds is a ceiling on an event (`waitFor...`, `Task.WhenAny` against a delay) with the work started by `Started.asTask`, never a stopwatch compared to a constant.
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>  #### Filters: `--filter-test-list` matches LISTS, `--filter-test-case` matches LEAVES
<a id="L235"></a><span class="ln"> 235</span>  
<a id="L236"></a><span class="ln"> 236</span>  Expecto exposes three filter flags and they do **not** mean the same thing:
<a id="L237"></a><span class="ln"> 237</span>  
<a id="L238"></a><span class="ln"> 238</span>  | Flag | Matches against |
<a id="L239"></a><span class="ln"> 239</span>  |---|---|
<a id="L240"></a><span class="ln"> 240</span>  | `--filter &lt;path&gt;` | a slash-separated hierarchy prefix |
<a id="L241"></a><span class="ln"> 241</span>  | `--filter-test-list &lt;substring&gt;` | **`testList` names only** |
<a id="L242"></a><span class="ln"> 242</span>  | `--filter-test-case &lt;substring&gt;` | **leaf case names only** |
<a id="L243"></a><span class="ln"> 243</span>  
<a id="L244"></a><span class="ln"> 244</span>  If the token you are filtering on lives in the `testList` name and not in any leaf
<a id="L245"></a><span class="ln"> 245</span>  case name, `--filter-test-case` matches **nothing**, and the run still prints
<a id="L246"></a><span class="ln"> 246</span>  `Failed: 0, Errored: 0` and **exits 0**. This has already happened here: an agent ran
<a id="L247"></a><span class="ln"> 247</span>  `--filter-test-case &quot;roast-8&quot;` against a list literally named for `roast-8` whose eight
<a id="L248"></a><span class="ln"> 248</span>  cases all begin `&quot;WHY — &quot;`, read the green result, and concluded the behaviour was
<a id="L249"></a><span class="ln"> 249</span>  covered. Nothing had executed. Exit 0 means *nothing that ran failed*; it says nothing
<a id="L250"></a><span class="ln"> 250</span>  about what was excluded.
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>  **Now enforced, not just documented.** Every tier (default, `--integration-host`,
<a id="L253"></a><span class="ln"> 253</span>  each dedicated entry point, `--mutation-score`) runs through
<a id="L254"></a><span class="ln"> 254</span>  `TestInfrastructure.TrustSignal.run`, which reads Expecto&#39;s own summary and prints
<a id="L255"></a><span class="ln"> 255</span>  one `TRUST tier=… registered=N ran=N … verdict=…` line:
<a id="L256"></a><span class="ln"> 256</span>  
<a id="L257"></a><span class="ln"> 257</span>  | Verdict | Meaning | Exit |
<a id="L258"></a><span class="ln"> 258</span>  |---|---|---|
<a id="L259"></a><span class="ln"> 259</span>  | `Trusted` | unfiltered, everything registered ran, nothing failed | 0 |
<a id="L260"></a><span class="ln"> 260</span>  | `NarrowedRun` | passed, but a filter/`--run`/`--stress` narrowed it, inner loop only | 0 |
<a id="L261"></a><span class="ln"> 261</span>  | `TestsFailed` | something failed or errored | 1/2 |
<a id="L262"></a><span class="ln"> 262</span>  | `NothingRan` | zero tests executed (the trap above): filtered or not | **3** |
<a id="L263"></a><span class="ln"> 263</span>  | `CountMismatch` | unfiltered, but ran ≠ registered | **3** |
<a id="L264"></a><span class="ln"> 264</span>  
<a id="L265"></a><span class="ln"> 265</span>  CI runs every test stage even after one goes red, collects each tier&#39;s row in a
<a id="L266"></a><span class="ln"> 266</span>  ledger (`SAGEFS_TRUST_LEDGER`), and its final `trust report` stage prints one
<a id="L267"></a><span class="ln"> 267</span>  table and fails on any tier that is not Trusted, including a tier whose process
<a id="L268"></a><span class="ln"> 268</span>  died before reporting (`NoReport`). `TrustSignalTests` fails the fast suite if a
<a id="L269"></a><span class="ln"> 269</span>  registered tier is not invoked by `ci-pipeline.fsx`, or if a test run there
<a id="L270"></a><span class="ln"> 270</span>  bypasses the ledgered `testTier` step. Read the table, not a stage colour.
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>  The packed tool is smoked too, past `--version`: the `packaged tool smoke` stage (the `release` leg) installs the nupkg it packed under each SDK and runs `scripts/smoke-test.fsx` against that install (its own daemon on a free port pair, a session on the C# sample, completions, live testing), and any red step fails the pipeline. It is a stage and not a ledgered tier because the ledger&#39;s rows come from the Expecto process and the trust report is judged before the nupkg exists; `PackagedToolSmokeWiringTests` fails the fast suite if the stage stops invoking the script.
<a id="L273"></a><span class="ln"> 273</span>  
<a id="L274"></a><span class="ln"> 274</span>  The default suite runs on every framework the tool ships for, because the net10
<a id="L275"></a><span class="ln"> 275</span>  tool asset is the one most users install and a bug that exists on .NET 10 only
<a id="L276"></a><span class="ln"> 276</span>  (a raw F# union reaching System.Text.Json, which .NET 11 writes and .NET 10
<a id="L277"></a><span class="ln"> 277</span>  throws on) is invisible to a net11 run. Each framework is its own tier and its
<a id="L278"></a><span class="ln"> 278</span>  own trust row: `default` on net11, `default-net10` on net10. The `build other
<a id="L279"></a><span class="ln"> 279</span>  frameworks` stage (after `ratchets`) builds the net10 test assembly with
<a id="L280"></a><span class="ln"> 280</span>  `TierPlan.testBuildCommands`, which leaves the
<a id="L281"></a><span class="ln"> 281</span>  tracked lock files and the net11 `obj/` alone. It compiles only the test
<a id="L282"></a><span class="ln"> 282</span>  assembly, against the shipped closure that `build/GateProducts.proj` built for
<a id="L283"></a><span class="ln"> 283</span>  both frameworks, once `TierPlan.seedScript` has copied that closure&#39;s
<a id="L284"></a><span class="ln"> 284</span>  intermediate outputs into the private obj directory. To run it by hand, first
<a id="L285"></a><span class="ln"> 285</span>  build net11 with `dotnet build SageFs.Tests -c Release`, then run these five
<a id="L286"></a><span class="ln"> 286</span>  commands in order from the repo root. The first one writes the net10
<a id="L287"></a><span class="ln"> 287</span>  ReadyToRun report under `SageFs/obj/Release/net10.0/`, which the net10
<a id="L288"></a><span class="ln"> 288</span>  `HostManifestTests` case reads. `BuildPlanTests` compares this block with what
<a id="L289"></a><span class="ln"> 289</span>  `TierPlan` produces and fails on any difference, so it cannot drift:
<a id="L290"></a><span class="ln"> 290</span>  
<a id="L291"></a><span class="ln"> 291</span>  ```
<a id="L292"></a><span class="ln"> 292</span>  dotnet build build/GateProducts.proj -c Release
<a id="L293"></a><span class="ln"> 293</span>  dotnet restore SageFs.Tests -p:TargetFramework=net10.0 -p:NuGetLockFilePath=obj/tier-net10.0/packages.lock.json -p:RestoreLockedMode=false -p:BaseIntermediateOutputPath=obj/tier-net10.0/
<a id="L294"></a><span class="ln"> 294</span>  sh -c &#39;test -d SageFs.Core/obj/Release/net10.0 &amp;&amp; rm -rf SageFs.Core/obj/tier-net10.0/Release/net10.0 &amp;&amp; mkdir -p SageFs.Core/obj/tier-net10.0/Release &amp;&amp; cp -a --reflink=auto SageFs.Core/obj/Release/net10.0 SageFs.Core/obj/tier-net10.0/Release/net10.0 &amp;&amp; test -d SageFs.Simulation/obj/Release/net10.0 &amp;&amp; rm -rf SageFs.Simulation/obj/tier-net10.0/Release/net10.0 &amp;&amp; mkdir -p SageFs.Simulation/obj/tier-net10.0/Release &amp;&amp; cp -a --reflink=auto SageFs.Simulation/obj/Release/net10.0 SageFs.Simulation/obj/tier-net10.0/Release/net10.0 &amp;&amp; test -d SageFs/obj/Release/net10.0 &amp;&amp; rm -rf SageFs/obj/tier-net10.0/Release/net10.0 &amp;&amp; mkdir -p SageFs/obj/tier-net10.0/Release &amp;&amp; cp -a --reflink=auto SageFs/obj/Release/net10.0 SageFs/obj/tier-net10.0/Release/net10.0 &amp;&amp; test -d SageFs.Host/obj/Release/net10.0 &amp;&amp; rm -rf SageFs.Host/obj/tier-net10.0/Release/net10.0 &amp;&amp; mkdir -p SageFs.Host/obj/tier-net10.0/Release &amp;&amp; cp -a --reflink=auto SageFs.Host/obj/Release/net10.0 SageFs.Host/obj/tier-net10.0/Release/net10.0&#39;
<a id="L295"></a><span class="ln"> 295</span>  dotnet build SageFs.Tests -c Release --no-restore --no-dependencies -p:TargetFramework=net10.0 -p:NuGetLockFilePath=obj/tier-net10.0/packages.lock.json -p:RestoreLockedMode=false -p:BaseIntermediateOutputPath=obj/tier-net10.0/
<a id="L296"></a><span class="ln"> 296</span>  dotnet SageFs.Tests/bin/Release/net10.0/SageFs.Tests.dll --summary
<a id="L297"></a><span class="ln"> 297</span>  ```
<a id="L298"></a><span class="ln"> 298</span>  
<a id="L299"></a><span class="ln"> 299</span>  Do not run `dotnet restore -p:TargetFramework=net10.0` in a working tree: it
<a id="L300"></a><span class="ln"> 300</span>  rewrites `packages.lock.json` with only the net10.0 sections. Only the default
<a id="L301"></a><span class="ln"> 301</span>  suite runs on net10; the integration, mutation and browser tiers stay on net11.
<a id="L302"></a><span class="ln"> 302</span>  
<a id="L303"></a><span class="ln"> 303</span>  Consequences, in order of importance:
<a id="L304"></a><span class="ln"> 304</span>  
<a id="L305"></a><span class="ln"> 305</span>  1. **A filtered run is never the acceptance check.** A gate is done when its own test
<a id="L306"></a><span class="ln"> 306</span>     name appears in the output of a real, **unfiltered** run, `dotnet {testDll} --summary`,
<a id="L307"></a><span class="ln"> 307</span>     or the relevant whole-suite entry point. Filters are for the inner loop only.
<a id="L308"></a><span class="ln"> 308</span>  2. **Never add a gate that is only reachable by a name filter.** Put it in the default
<a id="L309"></a><span class="ln"> 309</span>     suite as a plain `[&lt;Tests&gt;]` value, or select it structurally through the
<a id="L310"></a><span class="ln"> 310</span>     `Integration` registry in `TestInfrastructure.fs` (reference-based exclusion, which a
<a id="L311"></a><span class="ln"> 311</span>     typo cannot defeat). CI itself uses no filter expressions, every stage runs a whole
<a id="L312"></a><span class="ln"> 312</span>     suite. Keep it that way.
<a id="L313"></a><span class="ln"> 313</span>  3. **Do not put tracking tokens (`roast-N`, bug ids) in `testList` names.** Put them on
<a id="L314"></a><span class="ln"> 314</span>     the leaf cases where a case filter can see them, or leave them out entirely.
<a id="L315"></a><span class="ln"> 315</span>  
<a id="L316"></a><span class="ln"> 316</span>  ## Project Structure
<a id="L317"></a><span class="ln"> 317</span>  
<a id="L318"></a><span class="ln"> 318</span>  ```
<a id="L319"></a><span class="ln"> 319</span>  SageFs.Core/       — Shared engine, session, testing, persistence, and protocol logic
<a id="L320"></a><span class="ln"> 320</span>  SageFs/            — CLI tool, daemon, MCP server, dashboard, and retained deprecated TUI source
<a id="L321"></a><span class="ln"> 321</span>  SageFs.Tests/      — Expecto test project
<a id="L322"></a><span class="ln"> 322</span>  sagefs-vscode/     — VS Code extension (Fable F#→JS)
<a id="L323"></a><span class="ln"> 323</span>  docs/              — Markdown docs, linked from Readme.md and shown on sagetech.dev/sagefs (that site is the SageTech repo; GitHub Pages is retired)
<a id="L324"></a><span class="ln"> 324</span>  ```
<a id="L325"></a><span class="ln"> 325</span>  
<a id="L326"></a><span class="ln"> 326</span>  The Neovim plugin lives in a separate repo, `WillEhrendreich/sagefs.nvim` (checked out at `~/Work/sagefs.nvim`), only so Neovim distribution works. It is a first-class part of SageFs: when a need shows up there, fix and improve it like any other project (busted spec first, verified in real Neovim against the daemon), push it once it is verified, and keep it from falling behind. Its version always equals the SageFs release: `scripts/ship.fsx` runs `scripts/sync-nvim-version.fsx` after each release push, which bumps, tests and pushes the plugin. The version is only a marker, because the plugin reaches users commit by commit. What decides compatibility is the daemon&#39;s `apiVersion` against the `api_range` in the plugin&#39;s `lua/sagefs/compat.lua`, and `scripts/ship.fsx` refuses to release (`scripts/sync-nvim-version.fsx -- --compat`) when the daemon speaks a version the plugin does not declare. A wire change lands in the plugin first.
<a id="L327"></a><span class="ln"> 327</span>  
<a id="L328"></a><span class="ln"> 328</span>  The plugin stays its own repo (so it can be distributed to Neovim users), but it moves with SageFs: when the daemon gains something a Neovim user would want (a new tool, endpoint, resource, field, status or event), the plugin takes advantage of it in the same stretch of work, not later. Every commit that touches the wire surface (`SageFs.Core/EndpointContracts.fs`, `SageFs/McpTools.fs`, `McpServer.fs`, `McpLeaseWire.fs`, `DashboardTypes.fs`, `SageFs.Core/SessionOperations.fs`, `SessionStatusPayload.fs`, `docs/mcp-tools.md`) carries a trailer, `Plugin: done &lt;what changed in sagefs.nvim&gt;` or `Plugin: n/a &lt;why it needs nothing&gt;`, and `scripts/ship.fsx` refuses a release with one missing (`scripts/sync-nvim-version.fsx -- --impact`). Commits at or before `scripts/plugin-impact-baseline` are exempt. Sub-agent briefs that change the wire surface say so.
<a id="L329"></a><span class="ln"> 329</span>  
<a id="L330"></a><span class="ln"> 330</span>  ## Build &amp; Test
<a id="L331"></a><span class="ln"> 331</span>  
<a id="L332"></a><span class="ln"> 332</span>  ```bash
<a id="L333"></a><span class="ln"> 333</span>  dotnet build           # Build all projects
<a id="L334"></a><span class="ln"> 334</span>  dotnet test            # Run tests (CI only — prefer SageFs REPL locally)
<a id="L335"></a><span class="ln"> 335</span>  dotnet pack SageFs -o nupkg  # Package the CLI tool
<a id="L336"></a><span class="ln"> 336</span>  ```
<a id="L337"></a><span class="ln"> 337</span>  
<a id="L338"></a><span class="ln"> 338</span>  The release gate runs detached, so a shell list shows only the command and the output is in
<a id="L339"></a><span class="ln"> 339</span>  files. `dotnet fsi scripts/gate-tail.fsx -- --status` prints each tier, running or finished,
<a id="L340"></a><span class="ln"> 340</span>  with its size and its last line; with no arguments it follows every tier live; a tier name
<a id="L341"></a><span class="ln"> 341</span>  follows one. It only reads, so Ctrl-C ends the viewer and never the gate.
<a id="L342"></a><span class="ln"> 342</span>  
<a id="L343"></a><span class="ln"> 343</span>  The gate stops at the first red tier and cancels the rest, so a pile of failures costs one 20-minute
<a id="L344"></a><span class="ln"> 344</span>  run per failure. To see every red in one run, gate HEAD with `dotnet fsi scripts/local-gate.fsx --
<a id="L345"></a><span class="ln"> 345</span>  --keep-going` (it only gates: `ship` still decides, bumps and pushes). A tier&#39;s `ran=N` and the trust
<a id="L346"></a><span class="ln"> 346</span>  table then list each red together, and a rerun reuses the tiers that went green. Fix them all, then
<a id="L347"></a><span class="ln"> 347</span>  `ship`. An integration case does not run in a SageFs session (the engine skips it after 5 seconds), so
<a id="L348"></a><span class="ln"> 348</span>  the fast loop for one is its own list through the runner, for example `dotnet
<a id="L349"></a><span class="ln"> 349</span>  SageFs.Tests/bin/Release/net11.0/SageFs.Tests.dll --integration-host --summary --filter-test-list
<a id="L350"></a><span class="ln"> 350</span>  &quot;TrunkLanding&quot;`.
<a id="L351"></a><span class="ln"> 351</span>  
<a id="L352"></a><span class="ln"> 352</span>  ### The analyzers
<a id="L353"></a><span class="ln"> 353</span>  
<a id="L354"></a><span class="ln"> 354</span>  `analyzers/sageAnalyzers.dll` is a custom analyzer pack (source: `WillEhrendreich/SageAnalyzers`) that checks the house
<a id="L355"></a><span class="ln"> 355</span>  rules by machine: a `Result` or `Async` passed to `ignore` (SAGE-001, 003), `raise` in a domain module (004), swappable
<a id="L356"></a><span class="ln"> 356</span>  primitive parameters (005), `try`/`with` mixed with `Result` (006), `let mutable` in a domain function (007), ref cells
<a id="L357"></a><span class="ln"> 357</span>  (009). The gate&#39;s `analyzers` stage runs it over `SageFs.Core`, `SageFs` and `SageFs.Host` (about two and a half minutes) and
<a id="L358"></a><span class="ln"> 358</span>  judges the counts against `RatchetBudgets.analyzerFindings`. A new finding fails the gate. So does a budget above the real
<a id="L359"></a><span class="ln"> 359</span>  count, and lowering it is `--ratchets --tighten`, never by hand. `SAGE-000` means an analyzer threw on a file and that file
<a id="L360"></a><span class="ln"> 360</span>  went unchecked, so it has no budget and always fails.
<a id="L361"></a><span class="ln"> 361</span>  
<a id="L362"></a><span class="ln"> 362</span>  The stage is `dotnet fsi scripts/analyzer-counts.fsx` (the logic is `build/AnalyzerBudget.fs`; the script is the glue). It
<a id="L363"></a><span class="ln"> 363</span>  writes `test-results/analyzer-counts.txt` before it judges, so when a finding is fixed or the pack improves and a budget is
<a id="L364"></a><span class="ln"> 364</span>  now too high, run the script, let it fail on the slack, then run `--ratchets --tighten`: it reads that file, or the last
<a id="L365"></a><span class="ln"> 365</span>  passed gate&#39;s copy, whichever is newer.
<a id="L366"></a><span class="ln"> 366</span>  
<a id="L367"></a><span class="ln"> 367</span>  To run it by hand, with the CLI that `dotnet-tools.json` pins (the two environment variables are for a machine whose newest
<a id="L368"></a><span class="ln"> 368</span>  runtime is a release candidate):
<a id="L369"></a><span class="ln"> 369</span>  
<a id="L370"></a><span class="ln"> 370</span>  ```bash
<a id="L371"></a><span class="ln"> 371</span>  dotnet tool restore
<a id="L372"></a><span class="ln"> 372</span>  DOTNET_ROLL_FORWARD=LatestMajor DOTNET_ROLL_FORWARD_TO_PRERELEASE=1 \
<a id="L373"></a><span class="ln"> 373</span>    dotnet fsharp-analyzers --project SageFs.Core/SageFs.Core.fsproj --analyzers-path analyzers \
<a id="L374"></a><span class="ln"> 374</span>    -c Release -p TargetFramework=net11.0
<a id="L375"></a><span class="ln"> 375</span>  ```
<a id="L376"></a><span class="ln"> 376</span>  
<a id="L377"></a><span class="ln"> 377</span>  `analyzers/` holds exactly one DLL: the CLI loads every DLL under the folder, so a second build counts each finding twice.
<a id="L378"></a><span class="ln"> 378</span>  When the pack changes, rebuild it in the SageAnalyzers repo, copy the one DLL here, and the SDK version in its project must
<a id="L379"></a><span class="ln"> 379</span>  match the CLI version in `dotnet-tools.json`.
<a id="L380"></a><span class="ln"> 380</span>  
<a id="L381"></a><span class="ln"> 381</span>  ## Multi-agent / worktree sessions
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>  - **Sessions are checkout-aware.** A session&#39;s working directory is classified against the filesystem (`SageFs.Checkout.classify`, no `git` subprocess): a plain repository, a git **worktree** (its own root and branch, worktrees have a `.git` FILE, not a directory, pointing at the main checkout&#39;s `.git/worktrees/&lt;name&gt;` admin dir), or not a git checkout at all. `list_sessions` and the dashboard show a worktree session&#39;s branch.
<a id="L384"></a><span class="ln"> 384</span>  - **A git worktree is a routing boundary.** If you are working inside a worktree (e.g. `.claude/worktrees/agent-x`) and no session exists for it yet, tool calls resolve to `Gone` with a create hint, they never silently fall back to a session rooted at the main checkout, even though your directory is textually nested under it. Create a session for the worktree; do not assume the main checkout&#39;s session is yours to use.
<a id="L385"></a><span class="ln"> 385</span>  - **For a project the running daemon already serves, create a session in it.** Only spawn a second daemon when you are testing daemon code itself (changes to `SageFs.Core`/`SageFs`/`SageFs.Host`) that the running daemon cannot execute because it predates your change, and then give that daemon an explicit owner/TTL rather than leaving it to leak.
<a id="L386"></a><span class="ln"> 386</span>  - **Identity is bound to your MCP connection, not to the `agentName` you pass.** Two different connections that happen to declare the same `agentName` are tracked as two separate members, you cannot see or clear another connection&#39;s active session by reusing its name.
<a id="L387"></a><span class="ln"> 387</span>  
<a id="L388"></a><span class="ln"> 388</span>  ## Orchestrator hygiene
<a id="L389"></a><span class="ln"> 389</span>  
<a id="L390"></a><span class="ln"> 390</span>  Agents leave things behind: worktrees, merged branches, the gate&#39;s checkouts and pass records, built FSI hosts,
<a id="L391"></a><span class="ln"> 391</span>  test temp dirs, orphaned processes. One machine ended up with a hundred worktrees (150 GB) and a 172 GB gate
<a id="L392"></a><span class="ln"> 392</span>  dir that nothing ever removed. SageFs sees the mess and tells you what it is and what is safe to remove. Keeping
<a id="L393"></a><span class="ln"> 393</span>  the workspace tidy is the orchestrator&#39;s job, and these are the calls that do it.
<a id="L394"></a><span class="ln"> 394</span>  
<a id="L395"></a><span class="ln"> 395</span>  - **Before you spawn,** look: call `get_workspace_hygiene`, or read the `workspace:` line that
<a id="L396"></a><span class="ln"> 396</span>    `create_*_session`, `get_session_status` and `get_daemon_status` add once a repo has a pile (more than a
<a id="L397"></a><span class="ln"> 397</span>    handful of leftover worktrees, or a gate dir past 40 GB). If there is already a pile, tidy it first.
<a id="L398"></a><span class="ln"> 398</span>  - **After an agent&#39;s work merges,** call `get_workspace_hygiene`, read the dry-run plan, then call
<a id="L399"></a><span class="ln"> 399</span>    `tidy_workspace` with `confirm=true` and the plan id. That removes its merged worktree and branch. From a
<a id="L400"></a><span class="ln"> 400</span>    shell it is `sagefs hygiene` for the plan and `sagefs hygiene --tidy` for the safe part.
<a id="L401"></a><span class="ln"> 401</span>  - **In every sub-agent brief,** say: finish by removing nothing you do not own, and report your worktree path
<a id="L402"></a><span class="ln"> 402</span>    and branch so the orchestrator can reap them. Sub-agents do not tidy up after themselves, and they do not
<a id="L403"></a><span class="ln"> 403</span>    tidy up after each other.
<a id="L404"></a><span class="ln"> 404</span>  - **What tidy will and will not do.** It removes what is merged (by ancestry, by rebase or squash, or by an
<a id="L405"></a><span class="ln"> 405</span>    identical tree), what only differs by build output, what an owner that is gone left, and what has expired.
<a id="L406"></a><span class="ln"> 406</span>    It never touches a worktree with uncommitted work, a branch with commits the base lacks, anything a session,
<a id="L407"></a><span class="ln"> 407</span>    lease or process is using, anything it could not judge, or any path outside the directories SageFs manages.
<a id="L408"></a><span class="ln"> 408</span>    Those are listed with the command that saves the work first (a patch, or a branch), and you run it
<a id="L409"></a><span class="ln"> 409</span>    yourself. A plan that changed since you looked is refused, and every step looks at its target again right
<a id="L410"></a><span class="ln"> 410</span>    before it acts.
<a id="L411"></a><span class="ln"> 411</span>  - **Who made it.** A session records which MCP connection created it and where, so a plan can say &quot;made by
<a id="L412"></a><span class="ln"> 412</span>    agent X, which is gone&quot;. The connection is the identity; the name an agent gives itself is only a label.
<a id="L413"></a><span class="ln"> 413</span>  
<a id="L414"></a><span class="ln"> 414</span>  ## Architecture Principles
<a id="L415"></a><span class="ln"> 415</span>  
<a id="L416"></a><span class="ln"> 416</span>  - **Current clients**: VS Code, Neovim, the web dashboard, and MCP use session-scoped daemon contracts
<a id="L417"></a><span class="ln"> 417</span>  - **Web dashboard**: Falco.Datastar and SSE provide browser-based session control and observability
<a id="L418"></a><span class="ln"> 418</span>  - **Binary persistence**: Session/test state via CRC-validated binary manifest (.sagefm)
<a id="L419"></a><span class="ln"> 419</span>  - **CQRS**: Separate read/write models
<a id="L420"></a><span class="ln"> 420</span>  - **Vertical slices**: Features as single files for locality of behavior
<a id="L421"></a><span class="ln"> 421</span>  - **Daemon architecture**: Long-running FSI session with MCP server for editor communication
<a id="L422"></a><span class="ln"> 422</span>  
<a id="L423"></a><span class="ln"> 423</span>  ## Things to Avoid
<a id="L424"></a><span class="ln"> 424</span>  
<a id="L425"></a><span class="ln"> 425</span>  - Do not introduce new NuGet dependencies without discussion
<a id="L426"></a><span class="ln"> 426</span>  - Do not change the indentation style (2 spaces)
<a id="L427"></a><span class="ln"> 427</span>  - Do not use `dotnet test` for local development, use the SageFs REPL
<a id="L428"></a><span class="ln"> 428</span>  - Do not modify `Directory.Build.props` version numbers. Nothing bumps on commit: `scripts/ship.fsx` bumps once per push, and the pre-push hook (`scripts/pre-push.fsx`) refuses a master push that doesn&#39;t raise the version
<a id="L429"></a><span class="ln"> 429</span>  - One push to master is one release. The pipeline publishes the version at the tip, so a push carrying two release bumps loses the first one silently: 0.6.920, 0.6.921 and 0.6.922 were committed and pushed this way and never reached NuGet. The pre-push hook refuses a range that carries more than one release commit
<a id="L430"></a><span class="ln"> 430</span>  - Do not add Version attributes to PackageReference elements
<a id="L431"></a><span class="ln"> 431</span>  
<a id="L432"></a><span class="ln"> 432</span>  ## Mandatory roast and sign-off gate
<a id="L433"></a><span class="ln"> 433</span>  Owner instruction (2026-12-05): Before signing off on every completed work package, load and follow the actual `roast-me` skill at `~/Work/skills/roast-me/SKILL.md` (or invoke `/roast-me` if supported). Audit the changed slice and its integration boundaries, preferably through an independent reviewer. Record file:line evidence, verdict, risks and fix queue. Do not modify code during the roast itself. Afterward fix critical findings, rerun relevant validation and repeat the roast until approved; document unresolved blockers honestly. Do not claim completion without this gate. Continue to the next independent task after sign-off. Re-read this instruction before every sign-off.
<a id="L434"></a><span class="ln"> 434</span>  
<a id="L435"></a><span class="ln"> 435</span>  ## Engineering trade-offs - 2026-12-13
<a id="L436"></a><span class="ln"> 436</span>  
<a id="L437"></a><span class="ln"> 437</span>  Source: https://youtu.be/vwCx2FraWYg. The job is immediate, correct feedback
<a id="L438"></a><span class="ln"> 438</span>  during real development. Measure edit/evaluation/affected-test/hot-reload
<a id="L439"></a><span class="ln"> 439</span>  latency and resource usage on representative real F# code, warm and cold;
<a id="L440"></a><span class="ln"> 440</span>  record baseline, actual workload and observed correctness. Investigate
<a id="L441"></a><span class="ln"> 441</span>  unexplained stalls and unnecessary work. Favor externally meaningful
<a id="L442"></a><span class="ln"> 442</span>  editor/CLI/MCP behavior and fault tests over implementation coupling or
<a id="L443"></a><span class="ln"> 443</span>  test totals. Preserve user workflows, and record consequential decisions,
<a id="L444"></a><span class="ln"> 444</span>  prior art, trade-offs and incident lessons in existing project documents.
<a id="L445"></a><span class="ln"> 445</span>  
<a id="L446"></a><span class="ln"> 446</span>  ## Bounded tool evolution - 2026-12-13
<a id="L447"></a><span class="ln"> 447</span>  
<a id="L448"></a><span class="ln"> 448</span>  Source: https://youtu.be/yDLnn9OAHbE. Apply bounded self-evolution through
<a id="L449"></a><span class="ln"> 449</span>  the existing friction-feedback loop: reproduce actual blocked workflows,
<a id="L450"></a><span class="ln"> 450</span>  improve the smallest tool contract, and compare real task performance.
<a id="L451"></a><span class="ln"> 451</span>  Prefer live, source-linked explanations of changes and affected tests.
<a id="L452"></a><span class="ln"> 452</span>  Preserve compact tool discovery, user workflows and authority boundaries.
<a id="L453"></a><span class="ln"> 453</span>  No separate feedback subsystem or speculative protocol adoption.
<a id="L454"></a><span class="ln"> 454</span>  
<a id="L455"></a><span class="ln"> 455</span>  ## Semantic compression and internal contracts
<a id="L456"></a><span class="ln"> 456</span>  
<a id="L457"></a><span class="ln"> 457</span>  Use Muratori&#39;s https://caseymuratori.com/blog_0015 and
<a id="L458"></a><span class="ln"> 458</span>  https://caseymuratori.com/blog_0016 with Seemann&#39;s
<a id="L459"></a><span class="ln"> 459</span>  https://blog.ploeh.dk/2026/02/02/code-that-fits-in-a-context-window/.
<a id="L460"></a><span class="ln"> 460</span>  Compress real recurring domain operations, not syntax or speculative
<a id="L461"></a><span class="ln"> 461</span>  patterns. Callers should know a small set of meaningful concepts;
<a id="L462"></a><span class="ln"> 462</span>  prefer composable operations, typed invariants and one canonical policy
<a id="L463"></a><span class="ln"> 463</span>  over duplicated decisions, temporal coupling or generic frameworks.
<a id="L464"></a><span class="ln"> 464</span>  Keep lower-level operations available when genuinely useful and safe.
<a id="L465"></a><span class="ln"> 465</span>  Never disguise complexity to satisfy a metric or expose an authority
<a id="L466"></a><span class="ln"> 466</span>  bypass. Preserve behavioral contracts and existing priorities.
<a id="L467"></a><span class="ln"> 467</span>  
</pre></body></html>