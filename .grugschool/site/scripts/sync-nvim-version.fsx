<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/sync-nvim-version.fsx</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>scripts/sync-nvim-version.fsx</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">// scripts/sync-nvim-version.fsx -- keeps sagefs.nvim moving with SageFs.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">// Run with: dotnet fsi scripts/sync-nvim-version.fsx -- &lt;mode&gt; [args]</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">//</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">//   &lt;version&gt;        sync: the SageFs release just made gets a plugin commit with the same version,</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">//                    tested and pushed. scripts/ship.fsx runs this after it pushes, so the plugin never lags.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">//   --check &lt;ver&gt;    report whether the plugin&#39;s version matches, change nothing (exit 1 on a mismatch)</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">//   --compat         the daemon&#39;s apiVersion (SageFs.Core/EndpointContracts.fs) against the api_range the</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">//                    plugin declares in lua/sagefs/compat.lua; exit 1 when the daemon is outside it.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">//                    The plugin reaches users commit by commit, so the version string is only a marker and</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">//                    this range is what decides whether an installed plugin can talk to this daemon.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">//   --impact &lt;sha&gt;   every commit that touches the wire surface carries a `Plugin: done &lt;what&gt;` or</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">//                    `Plugin: n/a &lt;why&gt;` trailer; exit 1 listing the ones that do not. Commits at or before</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">//                    the sha in scripts/plugin-impact-baseline are exempt (a one-time audit covered them).</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">//</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">// This script is the ONLY writer of the plugin&#39;s lua/sagefs/version.lua (the file&#39;s shape is</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">// ReleaseRules.pluginVersionFile). The publish workflow runs `--check` against a fresh clone and warns; it writes nothing.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">//</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">// The plugin repo is found at $SAGEFS_NVIM_DIR (default ~/Work/sagefs.nvim). It is its own repo so Neovim</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">// distribution works, and it moves with SageFs. Sync never blocks a release: a plugin repo that is missing,</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">// dirty, off master, diverged, or red in its own tests is reported and left alone (exit 0). Exit 1 is only for</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">// --check, --compat and --impact findings, and exit 64 for bad arguments.</span>
<a id="L22"></a><span class="ln">  22</span>  #load <span class="hljs-string">&quot;ReleaseRules.fs&quot;</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">// ── named values ─────────────────────────────────────────────────────────────</span>
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">let</span> home <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">let</span> nvimDir <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_NVIM_DIR&quot;</span> <span class="hljs-keyword">with</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;Work&quot;</span>, <span class="hljs-string">&quot;sagefs.nvim&quot;</span>)
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-symbol">|</span> p <span class="hljs-symbol">-&gt;</span> p
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> versionFile <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nvimDir, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>, <span class="hljs-string">&quot;version.lua&quot;</span>)
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">let</span> compatFile <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nvimDir, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>, <span class="hljs-string">&quot;compat.lua&quot;</span>)
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> endpointContracts <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-string">&quot;SageFs.Core&quot;</span>, <span class="hljs-string">&quot;EndpointContracts.fs&quot;</span>)
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> baselineFile <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-string">&quot;scripts&quot;</span>, <span class="hljs-string">&quot;plugin-impact-baseline&quot;</span>)
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">let</span> primaryBranch <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;master&quot;</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">let</span> remote <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;origin&quot;</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">let</span> versionShape <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;^\d+\.\d+\.\d+$&quot;</span>)
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">let</span> pluginTrailer <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;^Plugin: (done|n/a)&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Multiline</span>)
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// The files whose changes a Neovim user could want to take advantage of.</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">let</span> wireSurface <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>    [ <span class="hljs-string">&quot;SageFs.Core/EndpointContracts.fs&quot;</span>; <span class="hljs-string">&quot;SageFs/McpTools.fs&quot;</span>; <span class="hljs-string">&quot;SageFs/McpServer.fs&quot;</span>; <span class="hljs-string">&quot;SageFs/McpLeaseWire.fs&quot;</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-string">&quot;SageFs/DashboardTypes.fs&quot;</span>; <span class="hljs-string">&quot;SageFs.Core/SessionOperations.fs&quot;</span>; <span class="hljs-string">&quot;SageFs.Core/SessionStatusPayload.fs&quot;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-string">&quot;docs/mcp-tools.md&quot;</span> ]
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Mode</span> <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Sync</span> <span class="hljs-keyword">of</span> version<span class="hljs-symbol">:</span> string
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span> <span class="hljs-keyword">of</span> version<span class="hljs-symbol">:</span> string
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Compat</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Impact</span> <span class="hljs-keyword">of</span> sha<span class="hljs-symbol">:</span> string
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// What a run of the plugin&#39;s own tests said.</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SuiteResult</span> <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Green</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunnerMissing</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Red</span> <span class="hljs-keyword">of</span> outputFile<span class="hljs-symbol">:</span> string
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// The publish decision lives in ReleaseRules (and is pinned by ReleaseRulesTests): only a suite that RAN and</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// failed holds the bump back. A missing local runner still pushes, because the warning below promises the</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// plugin&#39;s CI will run the suite on the push — a promise that was empty when the script committed and pushed</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// only in the Green branch, leaving version.lua dirty and the plugin a release behind.</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">let</span> releaseDecision (result<span class="hljs-symbol">:</span> <span class="hljs-title">SuiteResult</span>) <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Green</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ReleaseRules</span>.publishPluginVersion <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">PluginSuiteGreen</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunnerMissing</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ReleaseRules</span>.publishPluginVersion <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">PluginSuiteRunnerMissing</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Red</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ReleaseRules</span>.publishPluginVersion <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">PluginSuiteRed</span>
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">// ── processes ────────────────────────────────────────────────────────────────</span>
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-keyword">let</span> run (file<span class="hljs-symbol">:</span> string) (args<span class="hljs-symbol">:</span> string list) (cwd<span class="hljs-symbol">:</span> string) (env<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> string <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessStartInfo</span>(file)
<a id="L77"></a><span class="ln">  77</span>    psi.<span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">&lt;-</span> cwd
<a id="L78"></a><span class="ln">  78</span>    psi.<span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L79"></a><span class="ln">  79</span>    psi.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L80"></a><span class="ln">  80</span>    psi.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L81"></a><span class="ln">  81</span>    args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L82"></a><span class="ln">  82</span>    env <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (k, v) <span class="hljs-symbol">-&gt;</span> psi.<span class="hljs-title">Environment</span>[k] <span class="hljs-symbol">&lt;-</span> v)
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">use</span> p <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psi
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> out <span class="hljs-symbol">=</span> p.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-keyword">let</span> err <span class="hljs-symbol">=</span> p.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L86"></a><span class="ln">  86</span>    p.<span class="hljs-title">WaitForExit</span>()
<a id="L87"></a><span class="ln">  87</span>    p.<span class="hljs-title">ExitCode</span>, out.<span class="hljs-title">Result</span> <span class="hljs-symbol">+</span> err.<span class="hljs-title">Result</span>
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-keyword">let</span> git (repo<span class="hljs-symbol">:</span> string) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span> run <span class="hljs-string">&quot;git&quot;</span> (<span class="hljs-string">&quot;-C&quot;</span> <span class="hljs-symbol">::</span> repo <span class="hljs-symbol">::</span> args) repo []
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-keyword">let</span> gitOk (repo<span class="hljs-symbol">:</span> string) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span> fst (git repo args) <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-keyword">let</span> gitOut (repo<span class="hljs-symbol">:</span> string) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">match</span> git repo args <span class="hljs-keyword">with</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, o <span class="hljs-symbol">-&gt;</span> o.<span class="hljs-title">Trim</span>()
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> _, o <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;git %s: %s&quot;</span> (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot; &quot;</span>, args)) o
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-keyword">let</span> warn (m<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> eprintfn <span class="hljs-string">&quot;sync-nvim-version: %s&quot;</span> m
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-keyword">let</span> say (m<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> printfn <span class="hljs-string">&quot;%s&quot;</span> m
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">// Locate the repo at RUNTIME, walking up from this script&#39;s own location until we</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">// find the solution file. A build-time constant would bake in the directory the</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">// script was COMPILED, which is not where it RUNS.</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">=</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> walk (dir<span class="hljs-symbol">:</span> string) (depth<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-keyword">if</span> depth <span class="hljs-symbol">&gt;</span> <span class="hljs-number">24</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-keyword">try</span>
<a id="L106"></a><span class="ln"> 106</span>          <span class="hljs-keyword">let</span> f <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> dir
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-keyword">let</span> r <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetPathRoot</span> f
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-keyword">if</span> f <span class="hljs-symbol">=</span> r <span class="hljs-keyword">then</span> f <span class="hljs-keyword">else</span> <span class="hljs-title">Path</span>.<span class="hljs-title">TrimEndingDirectorySeparator</span> f
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> dir
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-keyword">if</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(full, <span class="hljs-string">&quot;SageFs.slnx&quot;</span>)) <span class="hljs-keyword">then</span> full
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-keyword">else</span>
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-keyword">let</span> parent <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> full
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> parent <span class="hljs-symbol">||</span> parent <span class="hljs-symbol">=</span> full <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-keyword">else</span> walk parent (depth <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">// Start from the directory this script lives in, so the walk up finds the repo root at run time</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">// rather than a build-time constant naming where it was compiled.</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-keyword">try</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> __SOURCE_DIRECTORY__ <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;.&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>    walk start <span class="hljs-number">0</span>
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-keyword">let</span> sageFsRepo <span class="hljs-symbol">=</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-keyword">if</span> repoRoot <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">then</span>
<a id="L122"></a><span class="ln"> 122</span>      failwith <span class="hljs-string">&quot;Could not locate the SageFs repository (no SageFs.slnx found walking up from this script).&quot;</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">else</span> repoRoot
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-keyword">let</span> firstGroup (pattern<span class="hljs-symbol">:</span> string) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-keyword">let</span> m <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">Match</span>(text, pattern, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Multiline</span>)
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">if</span> m.<span class="hljs-title">Success</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Some</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span> <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-keyword">let</span> readFile path <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> path <span class="hljs-keyword">then</span> <span class="hljs-title">Some</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path) <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">// ── --compat ─────────────────────────────────────────────────────────────────</span>
<a id="L132"></a><span class="ln"> 132</span>  
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">let</span> compat () <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> api <span class="hljs-symbol">=</span> readFile (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsRepo, endpointContracts)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (firstGroup <span class="hljs-string">@&quot;let apiVersion = (\d+)&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map int
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">let</span> plugin <span class="hljs-symbol">=</span> readFile compatFile
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">let</span> bound name <span class="hljs-symbol">=</span> plugin <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (firstGroup (sprintf <span class="hljs-string">@&quot;^  %s = (\d+)&quot;</span> name)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map int
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-keyword">match</span> api, bound <span class="hljs-string">&quot;min&quot;</span>, bound <span class="hljs-string">&quot;max&quot;</span> <span class="hljs-keyword">with</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, _, _ <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>      warn <span class="hljs-string">&quot;could not read apiVersion from SageFs.Core/EndpointContracts.fs&quot;</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-number">1</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> api, <span class="hljs-title">None</span>, _ <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> api, _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L142"></a><span class="ln"> 142</span>      warn (sprintf <span class="hljs-string">&quot;could not read the api_range from %s. The plugin was NOT checked against apiVersion %d.&quot;</span> compatFile api)
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-number">0</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> api, <span class="hljs-title">Some</span> lo, <span class="hljs-title">Some</span> hi <span class="hljs-keyword">when</span> api <span class="hljs-symbol">&gt;=</span> lo <span class="hljs-symbol">&amp;&amp;</span> api <span class="hljs-symbol">&lt;=</span> hi <span class="hljs-symbol">-&gt;</span>
<a id="L145"></a><span class="ln"> 145</span>      say (sprintf <span class="hljs-string">&quot;sagefs.nvim understands apiVersion %d (declares %d to %d)&quot;</span> api lo hi)
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-number">0</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> api, <span class="hljs-title">Some</span> lo, <span class="hljs-title">Some</span> hi <span class="hljs-symbol">-&gt;</span>
<a id="L148"></a><span class="ln"> 148</span>      warn (sprintf <span class="hljs-string">&quot;SageFs speaks apiVersion %d but sagefs.nvim declares %d to %d.&quot;</span> api lo hi)
<a id="L149"></a><span class="ln"> 149</span>      warn (sprintf <span class="hljs-string">&quot;  Update the plugin first: change what it calls and lua/sagefs/compat.lua api_range in %s, test it, push it, then ship SageFs.&quot;</span> nvimDir)
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-number">1</span>
<a id="L151"></a><span class="ln"> 151</span>  
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">// ── --impact ─────────────────────────────────────────────────────────────────</span>
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-keyword">let</span> impact (sha<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-keyword">let</span> baseline <span class="hljs-symbol">=</span> readFile (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsRepo, baselineFile)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Trim</span>()) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-keyword">let</span> exempt <span class="hljs-symbol">=</span> baseline <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> gitOk sageFsRepo [ <span class="hljs-string">&quot;merge-base&quot;</span>; <span class="hljs-string">&quot;--is-ancestor&quot;</span>; baseline; sha ]
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-keyword">let</span> from <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> exempt <span class="hljs-keyword">then</span> baseline <span class="hljs-keyword">else</span> gitOut sageFsRepo [ <span class="hljs-string">&quot;merge-base&quot;</span>; sprintf <span class="hljs-string">&quot;%s/%s&quot;</span> remote primaryBranch; sha ]
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">let</span> commits <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>      gitOut sageFsRepo ([ <span class="hljs-string">&quot;log&quot;</span>; <span class="hljs-string">&quot;--no-merges&quot;</span>; <span class="hljs-string">&quot;--format=%H&quot;</span>; sprintf <span class="hljs-string">&quot;%s..%s&quot;</span> from sha; <span class="hljs-string">&quot;--&quot;</span> ] <span class="hljs-symbol">@</span> wireSurface)
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> o.<span class="hljs-title">Split</span>(&#39;\n&#39;, <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> missing <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>      commits <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (pluginTrailer.<span class="hljs-title">IsMatch</span>(gitOut sageFsRepo [ <span class="hljs-string">&quot;show&quot;</span>; <span class="hljs-string">&quot;-s&quot;</span>; <span class="hljs-string">&quot;--format=%B&quot;</span>; c ])))
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-keyword">match</span> missing <span class="hljs-keyword">with</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L165"></a><span class="ln"> 165</span>      say <span class="hljs-string">&quot;every commit that touches the wire surface says what happened to sagefs.nvim&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-number">0</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L168"></a><span class="ln"> 168</span>      warn <span class="hljs-string">&quot;these commits change the wire surface without a Plugin: trailer:&quot;</span>
<a id="L169"></a><span class="ln"> 169</span>      missing <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> eprintfn <span class="hljs-string">&quot;  %s&quot;</span> (gitOut sageFsRepo [ <span class="hljs-string">&quot;log&quot;</span>; <span class="hljs-string">&quot;-1&quot;</span>; <span class="hljs-string">&quot;--format=%h %s&quot;</span>; c ]))
<a id="L170"></a><span class="ln"> 170</span>      warn <span class="hljs-string">&quot;  Add &#39;Plugin: done &lt;what&gt;&#39; (and make the sagefs.nvim change) or &#39;Plugin: n/a &lt;why&gt;&#39; to each, then ship.&quot;</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-number">1</span>
<a id="L172"></a><span class="ln"> 172</span>  
<a id="L173"></a><span class="ln"> 173</span>  <span class="hljs-comment">// ── --check and sync ─────────────────────────────────────────────────────────</span>
<a id="L174"></a><span class="ln"> 174</span>  
<a id="L175"></a><span class="ln"> 175</span>  <span class="hljs-keyword">let</span> currentPluginVersion () <span class="hljs-symbol">=</span> readFile versionFile <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind <span class="hljs-title">ReleaseRules</span>.pluginVersionIn
<a id="L176"></a><span class="ln"> 176</span>  <span class="hljs-keyword">let</span> isGitCheckout dir <span class="hljs-symbol">=</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;.git&quot;</span>)) <span class="hljs-symbol">||</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;.git&quot;</span>))
<a id="L177"></a><span class="ln"> 177</span>  
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-keyword">let</span> check (version<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-keyword">match</span> currentPluginVersion () <span class="hljs-keyword">with</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">=</span> version <span class="hljs-symbol">-&gt;</span>
<a id="L181"></a><span class="ln"> 181</span>      say (sprintf <span class="hljs-string">&quot;sagefs.nvim is at %s, matching SageFs %s&quot;</span> v version)
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-number">0</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span>
<a id="L184"></a><span class="ln"> 184</span>      warn (sprintf <span class="hljs-string">&quot;sagefs.nvim is at %s, SageFs is at %s&quot;</span> (defaultArg other <span class="hljs-string">&quot;unknown&quot;</span>) version)
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-number">1</span>
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>  <span class="hljs-comment">/// The plugin&#39;s tests run under LuaJIT with the Lua 5.1 LuaRocks tree: Neovim&#39;s Lua is LuaJIT and that is the</span>
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-comment">/// only Lua the plugin supports, so the suite never runs under a newer Lua.</span>
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-keyword">let</span> runSuite () <span class="hljs-symbol">:</span> <span class="hljs-title">SuiteResult</span> <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-keyword">let</span> rocks <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;.luarocks&quot;</span>)
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-keyword">let</span> runner <span class="hljs-symbol">=</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(rocks, <span class="hljs-string">&quot;lib&quot;</span>, <span class="hljs-string">&quot;luarocks&quot;</span>, <span class="hljs-string">&quot;rocks-5.1&quot;</span>, <span class="hljs-string">&quot;busted&quot;</span>)
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-keyword">if</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-keyword">then</span>
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">GetDirectories</span> dir
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(d, <span class="hljs-string">&quot;bin&quot;</span>, <span class="hljs-string">&quot;busted&quot;</span>))
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFind <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-keyword">let</span> luajitAvailable <span class="hljs-symbol">=</span> fst (run <span class="hljs-string">&quot;which&quot;</span> [ <span class="hljs-string">&quot;luajit&quot;</span> ] nvimDir []) <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-keyword">match</span> runner <span class="hljs-keyword">with</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-keyword">when</span> luajitAvailable <span class="hljs-symbol">-&gt;</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-keyword">let</span> lib <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(rocks, <span class="hljs-string">&quot;share&quot;</span>, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;5.1&quot;</span>)
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-keyword">let</span> cpath <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(rocks, <span class="hljs-string">&quot;lib&quot;</span>, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;5.1&quot;</span>)
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-keyword">let</span> env <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>        [ <span class="hljs-string">&quot;LUA_PATH&quot;</span>, sprintf <span class="hljs-string">&quot;%s/?.lua;%s/?/init.lua;;&quot;</span> lib lib
<a id="L205"></a><span class="ln"> 205</span>          <span class="hljs-string">&quot;LUA_CPATH&quot;</span>, sprintf <span class="hljs-string">&quot;%s/?.so;;&quot;</span> cpath ]
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-keyword">match</span> run <span class="hljs-string">&quot;luajit&quot;</span> [ r ] nvimDir env <span class="hljs-keyword">with</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Green</span>
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-symbol">|</span> _, output <span class="hljs-symbol">-&gt;</span>
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-keyword">let</span> file <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetTempFileName</span>()
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(file, output)
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-title">Red</span> file
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RunnerMissing</span>
<a id="L213"></a><span class="ln"> 213</span>  
<a id="L214"></a><span class="ln"> 214</span>  <span class="hljs-keyword">let</span> sync (version<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (versionShape.<span class="hljs-title">IsMatch</span> version) <span class="hljs-keyword">then</span>
<a id="L216"></a><span class="ln"> 216</span>      warn (sprintf <span class="hljs-string">&quot;&#39;%s&#39; is not a version like 0.6.880&quot;</span> version)
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-number">64</span>
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-keyword">elif</span> <span class="hljs-keyword">not</span> (isGitCheckout nvimDir) <span class="hljs-keyword">then</span>
<a id="L219"></a><span class="ln"> 219</span>      warn (sprintf <span class="hljs-string">&quot;no plugin repo at %s (set SAGEFS_NVIM_DIR). The plugin version was NOT synced to %s.&quot;</span> nvimDir version)
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-number">0</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-keyword">elif</span> currentPluginVersion () <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> version <span class="hljs-keyword">then</span>
<a id="L222"></a><span class="ln"> 222</span>      say (sprintf <span class="hljs-string">&quot;sagefs.nvim already at %s&quot;</span> version)
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-number">0</span>
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-keyword">else</span>
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-keyword">let</span> hint <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;run: dotnet fsi scripts/sync-nvim-version.fsx -- %s&quot;</span> version
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">let</span> branch <span class="hljs-symbol">=</span> gitOut nvimDir [ <span class="hljs-string">&quot;branch&quot;</span>; <span class="hljs-string">&quot;--show-current&quot;</span> ]
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-keyword">if</span> branch <span class="hljs-symbol">&lt;&gt;</span> primaryBranch <span class="hljs-keyword">then</span>
<a id="L228"></a><span class="ln"> 228</span>        warn (sprintf <span class="hljs-string">&quot;%s is on &#39;%s&#39;, not %s. Not syncing; %s from a clean %s.&quot;</span> nvimDir branch primaryBranch hint primaryBranch)
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-number">0</span>
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">elif</span> gitOut nvimDir [ <span class="hljs-string">&quot;status&quot;</span>; <span class="hljs-string">&quot;--porcelain&quot;</span>; <span class="hljs-string">&quot;--untracked-files=no&quot;</span> ] <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">then</span>
<a id="L231"></a><span class="ln"> 231</span>        warn (sprintf <span class="hljs-string">&quot;%s has uncommitted changes to tracked files. Not syncing; commit or stash them, then %s&quot;</span> nvimDir hint)
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-number">0</span>
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-keyword">elif</span> <span class="hljs-keyword">not</span> (gitOk nvimDir [ <span class="hljs-string">&quot;fetch&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; remote; primaryBranch ]) <span class="hljs-keyword">then</span>
<a id="L234"></a><span class="ln"> 234</span>        warn <span class="hljs-string">&quot;could not fetch origin for the plugin. Not syncing.&quot;</span>
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-number">0</span>
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-keyword">else</span>
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-keyword">let</span> remoteRef <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s/%s&quot;</span> remote primaryBranch
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-keyword">let</span> upToDate <span class="hljs-symbol">=</span>
<a id="L239"></a><span class="ln"> 239</span>          <span class="hljs-keyword">if</span> gitOk nvimDir [ <span class="hljs-string">&quot;merge-base&quot;</span>; <span class="hljs-string">&quot;--is-ancestor&quot;</span>; remoteRef; <span class="hljs-string">&quot;HEAD&quot;</span> ] <span class="hljs-keyword">then</span> <span class="hljs-literal">true</span>
<a id="L240"></a><span class="ln"> 240</span>          <span class="hljs-keyword">elif</span> gitOk nvimDir [ <span class="hljs-string">&quot;merge-base&quot;</span>; <span class="hljs-string">&quot;--is-ancestor&quot;</span>; <span class="hljs-string">&quot;HEAD&quot;</span>; remoteRef ] <span class="hljs-keyword">then</span> gitOk nvimDir [ <span class="hljs-string">&quot;merge&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; <span class="hljs-string">&quot;--ff-only&quot;</span>; remoteRef ]
<a id="L241"></a><span class="ln"> 241</span>          <span class="hljs-keyword">else</span> <span class="hljs-literal">false</span>
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> upToDate <span class="hljs-keyword">then</span>
<a id="L243"></a><span class="ln"> 243</span>          warn (sprintf <span class="hljs-string">&quot;the plugin&#39;s %s has diverged from %s. Not syncing; resolve it, then %s&quot;</span> primaryBranch remoteRef hint)
<a id="L244"></a><span class="ln"> 244</span>          <span class="hljs-number">0</span>
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-keyword">else</span>
<a id="L246"></a><span class="ln"> 246</span>          <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(versionFile, <span class="hljs-title">ReleaseRules</span>.pluginVersionFile version)
<a id="L247"></a><span class="ln"> 247</span>          say (sprintf <span class="hljs-string">&quot;sagefs.nvim version file now says %s&quot;</span> version)
<a id="L248"></a><span class="ln"> 248</span>          <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> runSuite ()
<a id="L249"></a><span class="ln"> 249</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (releaseDecision result) <span class="hljs-keyword">then</span>
<a id="L250"></a><span class="ln"> 250</span>            <span class="hljs-keyword">let</span> output <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Red</span> file <span class="hljs-symbol">-&gt;</span> file <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L251"></a><span class="ln"> 251</span>            warn (sprintf <span class="hljs-string">&quot;the plugin&#39;s busted suite is RED. Reverting the version change and leaving it unpushed. Output: %s&quot;</span> output)
<a id="L252"></a><span class="ln"> 252</span>            git nvimDir [ <span class="hljs-string">&quot;checkout&quot;</span>; <span class="hljs-string">&quot;--&quot;</span>; <span class="hljs-string">&quot;lua/sagefs/version.lua&quot;</span> ] <span class="hljs-symbol">|&gt;</span> ignore
<a id="L253"></a><span class="ln"> 253</span>          <span class="hljs-keyword">else</span>
<a id="L254"></a><span class="ln"> 254</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L255"></a><span class="ln"> 255</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">RunnerMissing</span> <span class="hljs-symbol">-&gt;</span>
<a id="L256"></a><span class="ln"> 256</span>              warn <span class="hljs-string">&quot;busted (with luajit and the Lua 5.1 rocks tree) is not usable on this machine, so the plugin&#39;s tests were not run here; its CI will run them on the push.&quot;</span>
<a id="L257"></a><span class="ln"> 257</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Green</span> <span class="hljs-symbol">-&gt;</span> say <span class="hljs-string">&quot;sagefs.nvim busted suite green&quot;</span>
<a id="L258"></a><span class="ln"> 258</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Red</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L259"></a><span class="ln"> 259</span>            <span class="hljs-keyword">let</span> message <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;chore: release v%s\n\nMatches SageFs v%s. The plugin version always equals the SageFs release it was tested against.\n&quot;</span> version version
<a id="L260"></a><span class="ln"> 260</span>            <span class="hljs-keyword">let</span> messageFile <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetTempFileName</span>()
<a id="L261"></a><span class="ln"> 261</span>            <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(messageFile, message)
<a id="L262"></a><span class="ln"> 262</span>            git nvimDir [ <span class="hljs-string">&quot;commit&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; <span class="hljs-string">&quot;-F&quot;</span>; messageFile; <span class="hljs-string">&quot;--&quot;</span>; <span class="hljs-string">&quot;lua/sagefs/version.lua&quot;</span> ] <span class="hljs-symbol">|&gt;</span> ignore
<a id="L263"></a><span class="ln"> 263</span>            <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> messageFile
<a id="L264"></a><span class="ln"> 264</span>            <span class="hljs-keyword">if</span> gitOk nvimDir [ <span class="hljs-string">&quot;push&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; remote; primaryBranch ] <span class="hljs-keyword">then</span> say (sprintf <span class="hljs-string">&quot;sagefs.nvim v%s pushed&quot;</span> version)
<a id="L265"></a><span class="ln"> 265</span>            <span class="hljs-keyword">else</span> warn (sprintf <span class="hljs-string">&quot;committed v%s in the plugin but the push failed. Run: git -C %s push %s %s&quot;</span> version nvimDir remote primaryBranch)
<a id="L266"></a><span class="ln"> 266</span>          <span class="hljs-number">0</span>
<a id="L267"></a><span class="ln"> 267</span>  
<a id="L268"></a><span class="ln"> 268</span>  <span class="hljs-comment">// ── entry ────────────────────────────────────────────────────────────────────</span>
<a id="L269"></a><span class="ln"> 269</span>  
<a id="L270"></a><span class="ln"> 270</span>  <span class="hljs-keyword">let</span> parse (argv<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Mode</span> option <span class="hljs-symbol">=</span>
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-keyword">match</span> argv <span class="hljs-keyword">with</span>
<a id="L272"></a><span class="ln"> 272</span>    <span class="hljs-symbol">|</span> [ <span class="hljs-string">&quot;--compat&quot;</span> ] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Compat</span>
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-symbol">|</span> [ <span class="hljs-string">&quot;--impact&quot;</span>; sha ] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Impact</span> sha)
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-symbol">|</span> [ <span class="hljs-string">&quot;--check&quot;</span>; v ] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Check</span> v)
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-symbol">|</span> [ v ] <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (v.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;-&quot;</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Sync</span> v)
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L277"></a><span class="ln"> 277</span>  
<a id="L278"></a><span class="ln"> 278</span>  <span class="hljs-keyword">let</span> argv <span class="hljs-symbol">=</span> fsi.<span class="hljs-title">CommandLineArgs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tail <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;--&quot;</span>)
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>  <span class="hljs-keyword">let</span> code <span class="hljs-symbol">=</span>
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-keyword">match</span> parse argv <span class="hljs-keyword">with</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Compat</span> <span class="hljs-symbol">-&gt;</span> compat ()
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Impact</span> sha) <span class="hljs-symbol">-&gt;</span> impact sha
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Check</span> v) <span class="hljs-symbol">-&gt;</span> check v
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Sync</span> v) <span class="hljs-symbol">-&gt;</span> sync v
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L287"></a><span class="ln"> 287</span>      warn <span class="hljs-string">&quot;usage: dotnet fsi scripts/sync-nvim-version.fsx -- &lt;version&gt; | --check &lt;version&gt; | --compat | --impact &lt;sha&gt;&quot;</span>
<a id="L288"></a><span class="ln"> 288</span>      <span class="hljs-number">64</span>
<a id="L289"></a><span class="ln"> 289</span>  
<a id="L290"></a><span class="ln"> 290</span>  exit code
<a id="L291"></a><span class="ln"> 291</span>  
</pre></body></html>