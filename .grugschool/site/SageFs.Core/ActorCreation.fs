<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/ActorCreation.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/ActorCreation.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ActorCreation</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">Tracing</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">AppState</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// The functions of `Tracing.namedCommonMiddleware`, in its order: the stage list and the names the</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// eval trace gives them come from the same entries, so the two cannot drift apart.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">let</span> commonMiddleware<span class="hljs-symbol">:</span> <span class="hljs-title">AppState</span>.<span class="hljs-title">Middleware</span> list <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-title">Tracing</span>.namedCommonMiddleware <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> stage <span class="hljs-symbol">-&gt;</span> stage.<span class="hljs-title">Middleware</span>)
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// Hot reload used to seed its registry here, loading every project&#39;s assemblies into the WORKER. The session&#39;s agent owns</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// that now, in whichever process the user&#39;s code runs, so nothing is loaded on the worker&#39;s behalf.</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">let</span> commonInitFunctions <span class="hljs-symbol">:</span> (<span class="hljs-title">Solution</span> <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">*</span> obj) list <span class="hljs-symbol">=</span> []
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// Project directories for the file watcher. Derives from BOTH the Ionide</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// ProjectOptions list AND the manual-parse FSharpProjectOptions fallback</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// (FsProjects): when Ionide&#39;s WorkspaceLoader returns 0 projects (e.g. an</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// MSBuild eval failure in-process), loadSolution falls back to a manual</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// fsproj parse that fills only FsProjects. Without this, ProjectDirectories</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// is empty, the file watcher is skipped, and hot reload silently never fires</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// on file saves — the exact P0 hot-reload gap.</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">let</span> projectDirectories (sln<span class="hljs-symbol">:</span> <span class="hljs-title">Solution</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-keyword">let</span> dirOf (projectFile<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(projectFile)
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span>(dir) <span class="hljs-keyword">with</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>(dir))
<a id="L34"></a><span class="ln">  34</span>    sln.<span class="hljs-title">Projects</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> dirOf p.<span class="hljs-title">ProjectFileName</span>)
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.append (sln.<span class="hljs-title">FsProjects</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> dirOf p.<span class="hljs-title">ProjectFileName</span>))
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ActorArgs</span> <span class="hljs-symbol">=</span> {
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-title">Middleware</span><span class="hljs-symbol">:</span> <span class="hljs-title">AppState</span>.<span class="hljs-title">Middleware</span> list
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-title">InitFunctions</span><span class="hljs-symbol">:</span> (<span class="hljs-title">Solution</span> <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">*</span> obj) list
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-title">Logger</span><span class="hljs-symbol">:</span> <span class="hljs-title">Utils</span>.<span class="hljs-title">ILogger</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-title">OutStream</span><span class="hljs-symbol">:</span> <span class="hljs-title">TextWriter</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-title">UseAsp</span><span class="hljs-symbol">:</span> bool
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-title">LoadConfig</span><span class="hljs-symbol">:</span> <span class="hljs-title">Args</span>.<span class="hljs-title">ProjectLoadConfig</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-title">AutoOpenNamespaces</span><span class="hljs-symbol">:</span> bool
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-title">OnEvent</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Events</span>.<span class="hljs-title">SageFsEvent</span> <span class="hljs-symbol">-&gt;</span> unit
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-title">Workflow</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// Where the sessions&#39; FSI lives. Production reads it from the environment (isolated by default); the test constructor</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// pins the in-process reference implementation.</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-title">FsiKind</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionKinds</span>.<span class="hljs-title">FsiSessionKind</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// The worker&#39;s HTTP port, which serves the browser reload stream. A web app&#39;s pages get a script that connects</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// to it, so without one (outside a worker) no page is given the script.</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-title">ReloadPort</span><span class="hljs-symbol">:</span> int option
<a id="L55"></a><span class="ln">  55</span>  }
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-comment">/// Backward-compatible accessor.</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-keyword">member</span> this.<span class="hljs-title">HotReloadEnabled</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.isHotReloadActive this.<span class="hljs-title">Workflow</span>
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ActorResult</span> <span class="hljs-symbol">=</span> {
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-title">Actor</span><span class="hljs-symbol">:</span> <span class="hljs-title">AppActor</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-title">DiagnosticsChanged</span><span class="hljs-symbol">:</span> <span class="hljs-title">IEvent</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Features</span>.<span class="hljs-title">DiagnosticsStore</span>.<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-title">CancelEval</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-title">GetSessionState</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// What the worker reports as its status. Richer than the state: a crashed host keeps its crash.</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-title">GetSessionStatus</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionStatus</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-title">GetEvalStats</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">EvalStats</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-title">GetWarmupFailures</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmupFailure</span> list
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-title">GetWarmupContext</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmupContext</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-title">GetStartupConfig</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StartupConfig</span> option
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-title">GetStatusMessage</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> string option
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// Scan the session&#39;s process for the project&#39;s tests (the agent runs where the user&#39;s code runs).</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-title">Agent</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionAgent</span>.<span class="hljs-title">SessionAgent</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-title">ProjectDirectories</span><span class="hljs-symbol">:</span> string list
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// Shared hot-reload state — file watcher reads, API writes.</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-title">HotReloadStateRef</span><span class="hljs-symbol">:</span> <span class="hljs-title">HotReloadState</span>.<span class="hljs-title">T</span> ref
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// IL coverage instrumentation maps from shadow-copy instrumentation — a live holder, because an</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// in-worker hard reset re-instruments a FRESH shadow copy: `EvalHardReset` writes the holder with</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// the fresh maps, and the worker&#39;s `GetInstrumentationMaps` answer reads the holder, so the</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// answer always names the copy the FSI host NOW runs rather than the array frozen at actor</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// creation (whose probe numbering belonged to the disposed copy).</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-title">InstrumentationMapsRef</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">InstrumentationMap</span> array ref
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// Each project file with the assembly path the session actually loads</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// (the shadow copy when shadowing), for running its entry point.</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-title">ProjectTargets</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// Each loaded project classified as executable, library or test.</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-title">ProjectRoles</span><span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">ClassifiedProject</span> list
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// Each loaded project as the compiler checks it: its source files in compile order and its references. What a</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// save that re-signs a function is checked with, to find the callers in the project&#39;s other files</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// (`CallerCheck.callersAsync`). Empty for a bare session, which has no project to check.</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-title">CheckOptions</span><span class="hljs-symbol">:</span> <span class="hljs-title">FSharp</span>.<span class="hljs-title">Compiler</span>.<span class="hljs-title">CodeAnalysis</span>.<span class="hljs-title">FSharpProjectOptions</span> list
<a id="L92"></a><span class="ln">  92</span>  }
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-comment">/// Phase 1: Create the actor and return callbacks immediately.</span>
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// The FSI session init runs in the background — callers can start</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// serving MCP (get_fsi_status etc.) right away while warm-up proceeds.</span>
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-keyword">let</span> createActorImmediate a <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">// Every phase below reports through the SAME `SessionWarmUpProgress` event</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-comment">// `createFsiSession`&#39;s own onProgress already uses — one wire</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-comment">// (`WARMUP_PROGRESS=`), fed by discovery, shadow-copy, instrumentation AND</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">// FSI warm-up in turn, so a newcomer watching a big repo warm up sees</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">// motion the whole way through, not just once FSI itself starts.</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-keyword">let</span> emitWarmupProgress step total message <span class="hljs-symbol">=</span>
<a id="L104"></a><span class="ln"> 104</span>      a.<span class="hljs-title">OnEvent</span>(<span class="hljs-title">Features</span>.<span class="hljs-title">Events</span>.<span class="hljs-title">SageFsEvent</span>.<span class="hljs-title">SessionWarmUpProgress</span> {<span class="hljs-symbol">|</span> <span class="hljs-title">Step</span> <span class="hljs-symbol">=</span> step; <span class="hljs-title">Total</span> <span class="hljs-symbol">=</span> total; <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> message <span class="hljs-symbol">|</span>})
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">let</span> originalSln <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-keyword">match</span> a.<span class="hljs-title">LoadConfig</span>.<span class="hljs-title">Targets</span> <span class="hljs-keyword">with</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> [ <span class="hljs-title">SessionProjectTarget</span>.<span class="hljs-title">Bare</span> ] <span class="hljs-symbol">-&gt;</span>
<a id="L108"></a><span class="ln"> 108</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> <span class="hljs-string">&quot;Bare session — skipping project loading&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-title">ProjectLoading</span>.emptySolution
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-symbol">|</span> targets <span class="hljs-symbol">-&gt;</span>
<a id="L111"></a><span class="ln"> 111</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> (sprintf <span class="hljs-string">&quot;Loading explicit session target: %s&quot;</span> (<span class="hljs-title">SessionProjectTarget</span>.describe targets))
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-keyword">let</span> sln <span class="hljs-symbol">=</span> loadSolution a.<span class="hljs-title">Logger</span> a.<span class="hljs-title">LoadConfig</span> emitWarmupProgress
<a id="L113"></a><span class="ln"> 113</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> <span class="hljs-string">&quot;Project loading complete.&quot;</span>
<a id="L114"></a><span class="ln"> 114</span>        sln
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> shadowDir, sln, instrumentationMaps <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.isEmpty originalSln.<span class="hljs-title">Projects</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">List</span>.isEmpty originalSln.<span class="hljs-title">References</span> <span class="hljs-keyword">with</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-title">None</span>, originalSln, ([<span class="hljs-symbol">||</span>] <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">InstrumentationMap</span> array)
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L121"></a><span class="ln"> 121</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> <span class="hljs-string">&quot;Creating shadow copies of assemblies...&quot;</span>
<a id="L122"></a><span class="ln"> 122</span>        emitWarmupProgress <span class="hljs-number">1</span> <span class="hljs-number">2</span> <span class="hljs-string">&quot;Creating shadow copies of assemblies&quot;</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">ShadowCopy</span>.createShadowDir ()
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-keyword">let</span> shadowSln <span class="hljs-symbol">=</span> <span class="hljs-title">ShadowCopy</span>.shadowCopySolution dir originalSln
<a id="L125"></a><span class="ln"> 125</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> (sprintf <span class="hljs-string">&quot;  Shadow copies in %s&quot;</span> dir)
<a id="L126"></a><span class="ln"> 126</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> <span class="hljs-string">&quot;  Instrumenting assemblies for IL coverage...&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>        emitWarmupProgress <span class="hljs-number">2</span> <span class="hljs-number">2</span> <span class="hljs-string">&quot;Instrumenting assemblies for IL coverage&quot;</span>
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-keyword">let</span> targetPaths <span class="hljs-symbol">=</span> shadowSln.<span class="hljs-title">Projects</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> po <span class="hljs-symbol">-&gt;</span> po.<span class="hljs-title">TargetPath</span>)
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-keyword">let</span> maps <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageInstrumenter</span>.instrumentShadowSolution targetPaths
<a id="L131"></a><span class="ln"> 131</span>        sw.<span class="hljs-title">Stop</span>()
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-keyword">let</span> totalProbes <span class="hljs-symbol">=</span> maps <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sumBy (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">TotalProbes</span>)
<a id="L133"></a><span class="ln"> 133</span>        a.<span class="hljs-title">Logger</span>.<span class="hljs-title">LogInfo</span> (sprintf <span class="hljs-string">&quot;  IL coverage: %d probes across %d assemblies in %.0fms&quot;</span> totalProbes maps.<span class="hljs-title">Length</span> sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L134"></a><span class="ln"> 134</span>        <span class="hljs-title">Some</span> dir, shadowSln, maps
<a id="L135"></a><span class="ln"> 135</span>  
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">// #141: for an Isolated session, the host already has ITS OWN FSharp.Core loaded to run FSI/FCS itself —</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">// a project&#39;s own assembly whose FSharp.Core differs from the host&#39;s (same version, commonly, different</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">// build) silently resolves against the HOST&#39;s copy at runtime and fails on any member the host&#39;s build</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">// lacks. Fixed HERE, on the shadow copy `shadowCopySolution` just produced — the ONE file every</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">// downstream step (namespace scanning below, coverage instrumentation above, FSI&#39;s own `-r:` loading)</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">// reads from — because a later fix on the flattened `fsiArgs` string list inside</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">// `IsolatedFsiSession.start` is provably too late: something upstream always wins the race and re-derives</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">// the loaded bytes from the project&#39;s original build output before that code ever runs (see</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">// `IsolatedFsiSession.fixShadowCopiedFSharpCoreReferences`&#39;s own doc comment for the live evidence).</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-keyword">let</span> sln, hostPrep <span class="hljs-symbol">=</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-keyword">match</span> a.<span class="hljs-title">FsiKind</span>, shadowDir <span class="hljs-keyword">with</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionKinds</span>.<span class="hljs-title">Isolated</span>, <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-keyword">let</span> prep <span class="hljs-symbol">=</span> <span class="hljs-title">IsolatedFsiSession</span>.prepareHost a.<span class="hljs-title">Logger</span> a.<span class="hljs-title">LoadConfig</span>.<span class="hljs-title">WorkingDir</span> sln
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-keyword">match</span> prep.<span class="hljs-title">ShadowLibDir</span> <span class="hljs-keyword">with</span>
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> fixedShadowDir <span class="hljs-symbol">-&gt;</span> { sln <span class="hljs-keyword">with</span> <span class="hljs-title">LibPaths</span> <span class="hljs-symbol">=</span> fixedShadowDir <span class="hljs-symbol">::</span> sln.<span class="hljs-title">LibPaths</span> }, prep
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> sln, prep
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> sln, <span class="hljs-title">IsolatedFsiSession</span>.noPreparation
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-title">AspireSetup</span>.configureAspireIfNeeded a.<span class="hljs-title">Logger</span> sln
<a id="L155"></a><span class="ln"> 155</span>  
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-keyword">let</span> customData <span class="hljs-symbol">=</span> a.<span class="hljs-title">InitFunctions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> fn <span class="hljs-symbol">-&gt;</span> fn sln) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofSeq
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-keyword">let</span> tracedBuild<span class="hljs-symbol">:</span> <span class="hljs-title">AppState</span>.<span class="hljs-title">PipelineBuildFn</span> <span class="hljs-symbol">=</span>
<a id="L158"></a><span class="ln"> 158</span>      <span class="hljs-keyword">fun</span> middleware evalFn <span class="hljs-symbol">-&gt;</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-title">Tracing</span>.buildTracedPipeline (<span class="hljs-title">Tracing</span>.nameStages <span class="hljs-title">Tracing</span>.namedCommonMiddleware middleware) <span class="hljs-string">&quot;CoreEval&quot;</span> evalFn
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-comment">// Classifying reads every .fsproj, so it is done once for the reload decision and the session&#39;s ProjectRoles.</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> classified <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.classifiedProjectsOf sln
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-keyword">let</span> webDevReload <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-keyword">let</span> kind <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>        classified
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">PackageRefs</span>)
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">ProjectKind</span>.classify
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-title">SessionAgent</span>.webDevReloadFor a.<span class="hljs-title">Workflow</span> kind a.<span class="hljs-title">ReloadPort</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-comment">// The ONE holder of what GetInstrumentationMaps serves: initialised with the maps just computed</span>
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-comment">// for the copy actor creation instrumented, written again by EvalHardReset&#39;s fresh copy.</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-keyword">let</span> appActor, diagnosticsChanged, cancelEval, getSessionState, getSessionStatus, getEvalStats, getWarmupFailures, getWarmupContext, getStartupConfig, getStatusMessage, sessionAgent, liveInstrumentationMaps <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>      mkAppStateActor a.<span class="hljs-title">FsiKind</span> a.<span class="hljs-title">Logger</span> customData a.<span class="hljs-title">OutStream</span> a.<span class="hljs-title">UseAsp</span> originalSln shadowDir a.<span class="hljs-title">AutoOpenNamespaces</span> a.<span class="hljs-title">HotReloadEnabled</span> webDevReload a.<span class="hljs-title">OnEvent</span> tracedBuild sln (ref instrumentationMaps)
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-keyword">let</span> projDirs <span class="hljs-symbol">=</span> projectDirectories originalSln
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-keyword">let</span> hotReloadStateRef <span class="hljs-symbol">=</span> ref <span class="hljs-title">HotReloadState</span>.empty
<a id="L174"></a><span class="ln"> 174</span>    { <span class="hljs-title">Actor</span> <span class="hljs-symbol">=</span> appActor; <span class="hljs-title">DiagnosticsChanged</span> <span class="hljs-symbol">=</span> diagnosticsChanged; <span class="hljs-title">CancelEval</span> <span class="hljs-symbol">=</span> cancelEval; <span class="hljs-title">GetSessionState</span> <span class="hljs-symbol">=</span> getSessionState; <span class="hljs-title">GetSessionStatus</span> <span class="hljs-symbol">=</span> getSessionStatus; <span class="hljs-title">GetEvalStats</span> <span class="hljs-symbol">=</span> getEvalStats; <span class="hljs-title">GetWarmupFailures</span> <span class="hljs-symbol">=</span> getWarmupFailures; <span class="hljs-title">GetWarmupContext</span> <span class="hljs-symbol">=</span> getWarmupContext; <span class="hljs-title">GetStartupConfig</span> <span class="hljs-symbol">=</span> getStartupConfig; <span class="hljs-title">GetStatusMessage</span> <span class="hljs-symbol">=</span> getStatusMessage; <span class="hljs-title">Agent</span> <span class="hljs-symbol">=</span> sessionAgent; <span class="hljs-title">ProjectDirectories</span> <span class="hljs-symbol">=</span> projDirs; <span class="hljs-title">HotReloadStateRef</span> <span class="hljs-symbol">=</span> hotReloadStateRef; <span class="hljs-title">InstrumentationMapsRef</span> <span class="hljs-symbol">=</span> liveInstrumentationMaps; <span class="hljs-title">ProjectTargets</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.projectTargetsOf sln; <span class="hljs-title">ProjectRoles</span> <span class="hljs-symbol">=</span> classified <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.withConcerns hostPrep.<span class="hljs-title">Concerns</span>; <span class="hljs-title">CheckOptions</span> <span class="hljs-symbol">=</span> originalSln.<span class="hljs-title">FsProjects</span> }
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>  <span class="hljs-comment">/// Phase 2: Add middleware — blocks until init() completes and the</span>
<a id="L177"></a><span class="ln"> 177</span>  <span class="hljs-comment">/// eval actor is ready to process messages in its main loop.</span>
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-keyword">let</span> addMiddleware (result<span class="hljs-symbol">:</span> <span class="hljs-title">ActorResult</span>) (middleware<span class="hljs-symbol">:</span> <span class="hljs-title">AppState</span>.<span class="hljs-title">Middleware</span> list) <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>    result.<span class="hljs-title">Actor</span>.<span class="hljs-title">PostAndAsyncReply</span>(<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AddMiddleware</span>(middleware, r))
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-comment">/// Combined for callers that don&#39;t need MCP before warm-up.</span>
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-keyword">let</span> createActor a <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>    task {
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> createActorImmediate a
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> addMiddleware result a.<span class="hljs-title">Middleware</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-keyword">return</span> result
<a id="L187"></a><span class="ln"> 187</span>    }
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-keyword">let</span> mkCommonActorArgs logger useAsp (onEvent<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Events</span>.<span class="hljs-title">SageFsEvent</span> <span class="hljs-symbol">-&gt;</span> unit) (loadConfig<span class="hljs-symbol">:</span> <span class="hljs-title">Args</span>.<span class="hljs-title">ProjectLoadConfig</span>) <span class="hljs-symbol">=</span> {
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-title">Middleware</span> <span class="hljs-symbol">=</span> commonMiddleware
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-title">InitFunctions</span> <span class="hljs-symbol">=</span> commonInitFunctions
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-title">UseAsp</span> <span class="hljs-symbol">=</span> useAsp
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-title">LoadConfig</span> <span class="hljs-symbol">=</span> loadConfig
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-title">AutoOpenNamespaces</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-title">OutStream</span> <span class="hljs-symbol">=</span> stdout
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-title">Logger</span> <span class="hljs-symbol">=</span> logger
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-title">OnEvent</span> <span class="hljs-symbol">=</span> onEvent
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-title">Workflow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">Interactive</span>
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-title">FsiKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionKinds</span>.<span class="hljs-title">InProcess</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-title">ReloadPort</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L201"></a><span class="ln"> 201</span>  }
<a id="L202"></a><span class="ln"> 202</span>  
</pre></body></html>