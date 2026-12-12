<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/TestInfrastructure.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/TestInfrastructure.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">TestInfrastructure</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ActorCreation</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">AppState</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">McpTools</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkflowTypes</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// Harness-root Verify configuration — the ONE place that owns the snapshot</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// directory, the unique-prefix setting and the line-ending scrubber. Program.fs</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// calls `configure` before any test runs; snapshot tests call `verify` and never</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// configure Verify themselves (per-file `do try ... with _ -&gt; ()` re-configuration</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// silently swallowed &quot;settings must be set before the first Verify&quot; failures).</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Snapshots</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// Committed snapshots live next to the test sources, in every configuration</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-comment">/// (Debug/Release, local/CI) — they are never copied or regenerated per build.</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-comment">/// Located from the repository root at RUNTIME; only the `.verified.txt`</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-comment">/// subset is copied to the output directory, so the source tree is the only</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// complete one.</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> directory <span class="hljs-symbol">=</span> <span class="hljs-title">RepoPaths</span>.repoPath [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;SageFs.Tests&quot;</span>; <span class="hljs-string">&quot;snapshots&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> configured <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-keyword">lazy</span> (
<a id="L25"></a><span class="ln">  25</span>        <span class="hljs-title">VerifyTests</span>.<span class="hljs-title">VerifierSettings</span>.<span class="hljs-title">DisableRequireUniquePrefix</span>()
<a id="L26"></a><span class="ln">  26</span>        <span class="hljs-comment">// Normalize CRLF to LF so comparisons are immune to git autocrlf /</span>
<a id="L27"></a><span class="ln">  27</span>        <span class="hljs-comment">// editor line-ending differences (verified files are committed with LF).</span>
<a id="L28"></a><span class="ln">  28</span>        <span class="hljs-title">VerifyTests</span>.<span class="hljs-title">VerifierSettings</span>.<span class="hljs-title">AddScrubber</span>(<span class="hljs-keyword">fun</span> builder <span class="hljs-symbol">-&gt;</span>
<a id="L29"></a><span class="ln">  29</span>          builder.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> directory) <span class="hljs-keyword">then</span>
<a id="L31"></a><span class="ln">  31</span>          <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> directory <span class="hljs-symbol">|&gt;</span> ignore
<a id="L32"></a><span class="ln">  32</span>        <span class="hljs-title">VerifyExpecto</span>.<span class="hljs-title">Verifier</span>.<span class="hljs-title">DerivePathInfo</span>(<span class="hljs-keyword">fun</span> _ _ typeName methodName <span class="hljs-symbol">-&gt;</span>
<a id="L33"></a><span class="ln">  33</span>          <span class="hljs-title">VerifyTests</span>.<span class="hljs-title">PathInfo</span>(directory <span class="hljs-symbol">=</span> directory, typeName <span class="hljs-symbol">=</span> typeName, methodName <span class="hljs-symbol">=</span> methodName)))
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">/// Idempotent: safe to call from every entry point — and it has to be called from more than one.</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">let</span> configure () <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> configured.<span class="hljs-title">Force</span>()
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// Verify `value` as a `&lt;typeName&gt;.&lt;name&gt;.verified.&lt;extension&gt;` snapshot.</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// `typeName` is explicit because VerifyExpecto derives it from the CALLER&#39;s</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// source file — which would be this file, not the snapshot test&#39;s.</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">let</span> verify (typeName<span class="hljs-symbol">:</span> string) (name<span class="hljs-symbol">:</span> string) (extension<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-comment">// Forced HERE as well as from Program.fs. `run_tests` loads the assembly and runs the tests</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-comment">// without ever reaching the entry point, so a configure() that lives only there leaves Verify</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-comment">// on its default path — directory = the SOURCE directory, no `snapshots/` — and every committed</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-comment">// snapshot reads as `New:`, i.e. as though none existed. That is 20 false failures on</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-comment">// DashboardSnapshotTests through the one tool agents are told to use instead of `dotnet test`,</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-comment">// while the identical file passes on the CLI lane. Idempotent, so forcing it here costs nothing.</span>
<a id="L48"></a><span class="ln">  48</span>      configured.<span class="hljs-title">Force</span>()
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">let</span> settings <span class="hljs-symbol">=</span> <span class="hljs-title">VerifyTests</span>.<span class="hljs-title">VerifySettings</span>()
<a id="L50"></a><span class="ln">  50</span>      settings.<span class="hljs-title">UseTypeName</span> typeName
<a id="L51"></a><span class="ln">  51</span>      settings.<span class="hljs-title">DisableDiff</span>()
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">VerifyExpecto</span>.<span class="hljs-title">Verifier</span>.<span class="hljs-title">Verify</span>(name, value, extension, settings).<span class="hljs-title">ToTask</span>()
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// The repo-built SageFs daemon executable that real-process integration</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// suites spawn. Resolves the platform&#39;s apphost name (SageFs.exe on Windows,</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// the extensionless SageFs on Linux/macOS) across Debug and Release outputs,</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// newest build wins. It deliberately NEVER falls back to a bare &quot;SageFs&quot; on</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">/// PATH: that silently runs whatever (possibly stale) global tool is installed</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// instead of the code under test — and on Linux the global tool is named</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// `sagefs`, so the fallback simply failed to start.</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFsBinary</span> <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> repoRoot <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-title">RepoPaths</span>.repoPathFull [<span class="hljs-symbol">||</span>]
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fileName <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SageFs.exe&quot;</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SageFs&quot;</span>
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// Every location a repo build can place the daemon executable.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">let</span> candidates <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>      [ <span class="hljs-string">&quot;Debug&quot;</span>; <span class="hljs-string">&quot;Release&quot;</span> ]
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> cfg <span class="hljs-symbol">-&gt;</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;SageFs&quot;</span>, <span class="hljs-string">&quot;bin&quot;</span>, cfg, <span class="hljs-string">&quot;net11.0&quot;</span>, fileName))
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">/// The newest built executable. When none is built, the first candidate is</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// returned so Process.Start fails naming the exact expected path.</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">let</span> path () <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>      candidates
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue candidates.<span class="hljs-title">Head</span>
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// Readiness for a daemon a test spawned itself. &quot;Something answered on the</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// port&quot; is not readiness: ports are reserved then released before the daemon</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// binds, so another suite&#39;s daemon can be the one answering, and a daemon</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">/// binds its MCP port and its dashboard (MCP+1) separately, so one can answer</span>
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// before the other listens. Both mistakes have produced flakes here. The rule</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// is: the dashboard&#39;s /api/daemon-info reports the pid we spawned.</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonIdentity</span> <span class="hljs-symbol">=</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// Does a /api/daemon-info body name this pid?</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-keyword">let</span> reportsPid (body<span class="hljs-symbol">:</span> string) (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">try</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">use</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span> body
<a id="L96"></a><span class="ln">  96</span>        doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;pid&quot;</span>).<span class="hljs-title">GetInt32</span>() <span class="hljs-symbol">=</span> pid
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// Serialize process-global environment-variable mutations across test lists.</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// Expecto runs test LISTS in parallel, so two lists mutating the same env</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-comment">/// var (SAGEFS_DEVRELOAD kill-switch tests + HotReloadTool env-reading tests)</span>
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-comment">/// race: one test&#39;s SetEnvironmentVariable can be observed mid-flight by the</span>
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-comment">/// other, producing intermittent failures that pass in isolation.</span>
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// Defined ahead of `TestPorts`, whose allocator reads an environment variable</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-comment">/// that `TestPortsTests` sets, so it takes the same lock.</span>
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-keyword">let</span> envLock <span class="hljs-symbol">=</span> obj()
<a id="L107"></a><span class="ln"> 107</span>  
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// The one port allocator every real-daemon-spawning test harness goes</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-comment">/// through. A daemon binds two ports — the MCP port it is given, and the</span>
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-comment">/// dashboard at that port + 1 — so &quot;free&quot; means both are free, proven by</span>
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-comment">/// binding real loopback listeners and releasing them immediately (the</span>
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-comment">/// resulting reserve-then-release window is why every caller that actually</span>
<a id="L113"></a><span class="ln"> 113</span>  <span class="hljs-comment">/// spawns a daemon re-verifies the answering daemon&#39;s own pid afterwards —</span>
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// see `DaemonIdentity` above).</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">///</span>
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// `ci-pipeline.fsx` runs several test tiers CONCURRENTLY, each in its own</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// checkout clone and its own /tmp, but every tier shares ONE network</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-comment">/// namespace — mount namespaces do not isolate ports. Before this module</span>
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-comment">/// existed, every harness that needed a daemon port picked its own</span>
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// &quot;preferred&quot; literal plus a small random offset (`38700 + Random().Next</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// 100`, `39100 + Random.Shared.Next 300`, ...), spread out only enough to</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// avoid the OTHER literals in the SAME process — never another tier&#39;s</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// process. Two tiers whose literal ranges overlapped could both</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// reserve-then-release the identical pair in the same instant; the daemon</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// that lost that race kept running and logged &quot;ready&quot; anyway (fixed</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">/// alongside this module in SageFs/DaemonMode.fs — a failed required bind is</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">/// now a fatal, non-zero-exit startup failure), and the test that spawned it</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">/// spent its whole timeout waiting on a port nobody would ever answer on.</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">///</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">/// `SAGEFS_TEST_PORT_RANGE=&lt;lo&gt;-&lt;hi&gt;` (set by ci-pipeline.fsx, one disjoint</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// slice of the pool per concurrently-running tier — see build/TierPlan.fs&#39;s</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// `portRangeOf`) makes that cross-tier collision structurally impossible:</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-comment">/// every harness that spawns a daemon scans ONLY inside its own tier&#39;s</span>
<a id="L134"></a><span class="ln"> 134</span>  <span class="hljs-comment">/// slice. Outside the pipeline (a developer running one tier by hand, the</span>
<a id="L135"></a><span class="ln"> 135</span>  <span class="hljs-comment">/// env var absent) scanning falls back to the OS&#39;s own ephemeral-port</span>
<a id="L136"></a><span class="ln"> 136</span>  <span class="hljs-comment">/// assignment — the pre-existing behaviour.</span>
<a id="L137"></a><span class="ln"> 137</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestPorts</span> <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Sockets</span>
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rangeEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_TEST_PORT_RANGE&quot;</span>
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// Attempts scanning a caller-assigned range before giving up — wide enough</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// that a handful of daemons reserving ports at the same moment inside one</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-comment">/// tier essentially never exhausts it by chance.</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> maxRangeAttempts <span class="hljs-symbol">=</span> <span class="hljs-number">200</span>
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// Attempts asking the OS for an ephemeral port before giving up — mirrors</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// the pre-existing `HttpApiIntegrationTests.reserveLoopbackPort` fallback:</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// the port itself is always free (the OS just handed it out), so only its</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// +1 dashboard neighbour can be taken, which is uncommon.</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> maxEphemeralAttempts <span class="hljs-symbol">=</span> <span class="hljs-number">20</span>
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseRange (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-keyword">match</span> raw.<span class="hljs-title">Split</span>(&#39;<span class="hljs-symbol">-</span>&#39;) <span class="hljs-keyword">with</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-symbol">|</span> [<span class="hljs-symbol">|</span> lo; hi <span class="hljs-symbol">|</span>] <span class="hljs-symbol">-&gt;</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> lo, <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> hi <span class="hljs-keyword">with</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-symbol">|</span> (<span class="hljs-literal">true</span>, lo), (<span class="hljs-literal">true</span>, hi) <span class="hljs-keyword">when</span> hi <span class="hljs-symbol">&gt;</span> lo <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(lo, hi)
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L162"></a><span class="ln"> 162</span>  
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-comment">/// This tier&#39;s assigned slice, or None outside the pipeline.</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> assignedRange () <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> rangeEnvVar <span class="hljs-keyword">with</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-symbol">|</span> raw <span class="hljs-symbol">-&gt;</span> parseRange raw
<a id="L168"></a><span class="ln"> 168</span>  
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-comment">/// Both the mcp port and its dashboard neighbour (port + 1) bind — held</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-comment">/// only long enough to prove they are free right now, then released so the</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-comment">/// daemon can bind them itself.</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-comment">///</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-comment">/// BOTH stacks are checked. The dashboard binds `http://[::1]:PORT` — IPv6</span>
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-comment">/// loopback — while this check used to bind only `IPAddress.Loopback`</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// (IPv4). Different address, same port number, so a port held by another</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-comment">/// daemon&#39;s IPv6 dashboard passed the check and was then handed to a second</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-comment">/// daemon, which died with</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-comment">///</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-comment">///   Failed to bind to address http://[::1]:PORT: address already in use.</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-comment">///   Dashboard failed to start: the dashboard listener did not stay up.</span>
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-comment">///</span>
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-comment">/// Checking both stacks is what makes a port safe to hand out, because the</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-comment">/// OS tracks them separately.</span>
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// Every port this process has handed out, for the life of the process.</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">///</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// The scan above only proves a pair is free RIGHT NOW, and the caller releases it so a daemon can bind it</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// seconds later. Journeys in one tier start their daemons at the same moment, so a second scan in that gap</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-comment">/// saw the pair as free and handed it out again (or a neighbour: pair p holds p and p + 1, pair p + 1 holds</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// p + 1 and p + 2), and the daemon that bound second died with &quot;Port 23203 is already in use&quot;. A port in</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// this set is never offered again, and a pair takes both of its ports. Tiers in other processes cannot</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// reach these ports because their ranges are disjoint (`TierPlan.portRangeOf`).</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> handedOut <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>()
<a id="L193"></a><span class="ln"> 193</span>  
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> claimPair (bound<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L195"></a><span class="ln"> 195</span>      lock handedOut (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-keyword">if</span> handedOut.<span class="hljs-title">Contains</span> bound <span class="hljs-symbol">||</span> handedOut.<span class="hljs-title">Contains</span>(bound <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) <span class="hljs-keyword">then</span> <span class="hljs-literal">false</span>
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-keyword">else</span>
<a id="L198"></a><span class="ln"> 198</span>          handedOut.<span class="hljs-title">Add</span> bound <span class="hljs-symbol">|&gt;</span> ignore
<a id="L199"></a><span class="ln"> 199</span>          handedOut.<span class="hljs-title">Add</span>(bound <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-literal">true</span>)
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryReservePair (port<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-keyword">try</span>
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-keyword">use</span> mcp <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpListener</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">IPv6Loopback</span>, port)
<a id="L205"></a><span class="ln"> 205</span>        mcp.<span class="hljs-title">Start</span>()
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-keyword">let</span> bound <span class="hljs-symbol">=</span> (mcp.<span class="hljs-title">LocalEndpoint</span> <span class="hljs-symbol">:?&gt;</span> <span class="hljs-title">IPEndPoint</span>).<span class="hljs-title">Port</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-keyword">use</span> dashboard <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpListener</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">IPv6Loopback</span>, bound <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L208"></a><span class="ln"> 208</span>        dashboard.<span class="hljs-title">Start</span>()
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-comment">// The mcp socket must ALSO be bindable on IPv4, or a daemon that dials</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-comment">// 127.0.0.1 will find nothing there.</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-keyword">use</span> mcpV4 <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpListener</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">Loopback</span>, bound)
<a id="L212"></a><span class="ln"> 212</span>        mcpV4.<span class="hljs-title">Start</span>()
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-keyword">use</span> dashboardV4 <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpListener</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">Loopback</span>, bound <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L214"></a><span class="ln"> 214</span>        dashboardV4.<span class="hljs-title">Start</span>()
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-keyword">if</span> claimPair bound <span class="hljs-keyword">then</span> <span class="hljs-title">Some</span> bound <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">SocketException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// One (mcpPort, dashboardPort) pair, free right now, from whatever range is assigned at this moment.</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-keyword">let</span> reservePairNow () <span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> int <span class="hljs-symbol">=</span>
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span>
<a id="L221"></a><span class="ln"> 221</span>        <span class="hljs-keyword">match</span> assignedRange () <span class="hljs-keyword">with</span>
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(lo, hi) <span class="hljs-symbol">-&gt;</span>
<a id="L223"></a><span class="ln"> 223</span>          <span class="hljs-comment">// `hi` is exclusive: a candidate at hi - 1 would push the dashboard</span>
<a id="L224"></a><span class="ln"> 224</span>          <span class="hljs-comment">// neighbour (candidate + 1) to hi — one port past this tier&#39;s slice,</span>
<a id="L225"></a><span class="ln"> 225</span>          <span class="hljs-comment">// and, at a slice boundary, into the next tier&#39;s.</span>
<a id="L226"></a><span class="ln"> 226</span>          <span class="hljs-keyword">let</span> span <span class="hljs-symbol">=</span> max <span class="hljs-number">1</span> (hi <span class="hljs-symbol">-</span> lo <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>)
<a id="L227"></a><span class="ln"> 227</span>          <span class="hljs-title">Seq</span>.init maxRangeAttempts (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> lo <span class="hljs-symbol">+</span> <span class="hljs-title">Random</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">Next</span> span)
<a id="L228"></a><span class="ln"> 228</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose tryReservePair
<a id="L229"></a><span class="ln"> 229</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryHead
<a id="L230"></a><span class="ln"> 230</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultWith (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L231"></a><span class="ln"> 231</span>            failwithf <span class="hljs-string">&quot;TestPorts.reservePair: no free port pair in the assigned range %d-%d (%s)&quot;</span> lo hi rangeEnvVar)
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>          <span class="hljs-title">Seq</span>.init maxEphemeralAttempts (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> tryReservePair <span class="hljs-number">0</span>)
<a id="L234"></a><span class="ln"> 234</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryPick id
<a id="L235"></a><span class="ln"> 235</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultWith (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L236"></a><span class="ln"> 236</span>            failwith <span class="hljs-string">&quot;TestPorts.reservePair: unable to reserve a free ephemeral loopback port pair&quot;</span>)
<a id="L237"></a><span class="ln"> 237</span>      mcpPort, mcpPort <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L238"></a><span class="ln"> 238</span>  
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// One (mcpPort, dashboardPort) pair, free right now. It reads `SAGEFS_TEST_PORT_RANGE`, which `TestPortsTests`</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-comment">/// sets to made-up ranges (one of them fully occupied on purpose) under `envLock`, so a caller in another list</span>
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-comment">/// takes the same lock: without it a daemon harness running beside those cases is handed their range and</span>
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-comment">/// fails with &quot;no free port pair in the assigned range&quot;. The lock is held for the scan only.</span>
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-keyword">let</span> reservePair () <span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> int <span class="hljs-symbol">=</span> lock envLock reservePairNow
<a id="L244"></a><span class="ln"> 244</span>  
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// N free ports, for a process that binds several of its own (the Jupyter</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// kernel binds five ZMQ sockets: shell, iopub, stdin, control, heartbeat).</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-comment">///</span>
<a id="L248"></a><span class="ln"> 248</span>    <span class="hljs-comment">/// Same allocator and same tier range as `reservePair`, and the same</span>
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-comment">/// bind-then-release: the ports are held only long enough to prove they</span>
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-comment">/// are free, then released for the process that will bind them. A test</span>
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-comment">/// that asked the OS for ports itself (binding port 0) would ignore the</span>
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-comment">/// tier&#39;s assigned range, which is how a neighbouring tier&#39;s daemon ends</span>
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// up fighting for the same port.</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-comment">///</span>
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-comment">/// The reservations are held ALL AT ONCE and released together, so the N</span>
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-comment">/// ports are distinct: releasing each one as it was found would hand back</span>
<a id="L257"></a><span class="ln"> 257</span>    <span class="hljs-comment">/// the same port twice, and the caller would be told to bind one socket</span>
<a id="L258"></a><span class="ln"> 258</span>    <span class="hljs-comment">/// twice.</span>
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-keyword">let</span> reservePorts (count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int list <span class="hljs-symbol">=</span>
<a id="L260"></a><span class="ln"> 260</span>      lock envLock (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-keyword">if</span> count <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> []
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-keyword">else</span>
<a id="L263"></a><span class="ln"> 263</span>          <span class="hljs-comment">// Each reservation takes a PAIR (the port and its +1 neighbour),</span>
<a id="L264"></a><span class="ln"> 264</span>          <span class="hljs-comment">// because that is what a daemon needs; the kernel&#39;s sockets are</span>
<a id="L265"></a><span class="ln"> 265</span>          <span class="hljs-comment">// single, so only the first of each pair is handed out and the</span>
<a id="L266"></a><span class="ln"> 266</span>          <span class="hljs-comment">// neighbours are left alone for whatever else wants them.</span>
<a id="L267"></a><span class="ln"> 267</span>          <span class="hljs-keyword">let</span> held <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TcpListener</span><span class="hljs-symbol">&gt;</span>()
<a id="L268"></a><span class="ln"> 268</span>          <span class="hljs-keyword">try</span>
<a id="L269"></a><span class="ln"> 269</span>            <span class="hljs-keyword">let</span> chosen <span class="hljs-symbol">=</span>
<a id="L270"></a><span class="ln"> 270</span>              <span class="hljs-title">List</span>.init count (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L271"></a><span class="ln"> 271</span>                <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span>
<a id="L272"></a><span class="ln"> 272</span>                  <span class="hljs-keyword">match</span> assignedRange () <span class="hljs-keyword">with</span>
<a id="L273"></a><span class="ln"> 273</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(lo, hi) <span class="hljs-symbol">-&gt;</span>
<a id="L274"></a><span class="ln"> 274</span>                    <span class="hljs-keyword">let</span> span <span class="hljs-symbol">=</span> max <span class="hljs-number">1</span> (hi <span class="hljs-symbol">-</span> lo <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>)
<a id="L275"></a><span class="ln"> 275</span>                    <span class="hljs-title">Seq</span>.init maxRangeAttempts (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> lo <span class="hljs-symbol">+</span> <span class="hljs-title">Random</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">Next</span> span)
<a id="L276"></a><span class="ln"> 276</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose tryReservePair
<a id="L277"></a><span class="ln"> 277</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryHead
<a id="L278"></a><span class="ln"> 278</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultWith (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L279"></a><span class="ln"> 279</span>                      failwithf <span class="hljs-string">&quot;TestPorts.reservePorts: no free port in the assigned range %d-%d (%s)&quot;</span> lo hi rangeEnvVar)
<a id="L280"></a><span class="ln"> 280</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L281"></a><span class="ln"> 281</span>                    <span class="hljs-title">Seq</span>.init maxEphemeralAttempts (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> tryReservePair <span class="hljs-number">0</span>)
<a id="L282"></a><span class="ln"> 282</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryPick id
<a id="L283"></a><span class="ln"> 283</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultWith (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L284"></a><span class="ln"> 284</span>                      failwith <span class="hljs-string">&quot;TestPorts.reservePorts: unable to reserve free ephemeral loopback ports&quot;</span>)
<a id="L285"></a><span class="ln"> 285</span>                <span class="hljs-comment">// Keep the pair bound until every port is chosen, so the next</span>
<a id="L286"></a><span class="ln"> 286</span>                <span class="hljs-comment">// candidate cannot be the one just released.</span>
<a id="L287"></a><span class="ln"> 287</span>                <span class="hljs-keyword">let</span> keep <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpListener</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">IPv6Loopback</span>, mcpPort)
<a id="L288"></a><span class="ln"> 288</span>                keep.<span class="hljs-title">Start</span>()
<a id="L289"></a><span class="ln"> 289</span>                held.<span class="hljs-title">Add</span> keep
<a id="L290"></a><span class="ln"> 290</span>                mcpPort)
<a id="L291"></a><span class="ln"> 291</span>            <span class="hljs-keyword">for</span> listener <span class="hljs-keyword">in</span> held <span class="hljs-keyword">do</span>
<a id="L292"></a><span class="ln"> 292</span>              (listener <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IDisposable</span>).<span class="hljs-title">Dispose</span>()
<a id="L293"></a><span class="ln"> 293</span>            chosen
<a id="L294"></a><span class="ln"> 294</span>          <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L295"></a><span class="ln"> 295</span>            <span class="hljs-keyword">for</span> listener <span class="hljs-keyword">in</span> held <span class="hljs-keyword">do</span>
<a id="L296"></a><span class="ln"> 296</span>              (listener <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IDisposable</span>).<span class="hljs-title">Dispose</span>()
<a id="L297"></a><span class="ln"> 297</span>            raise ex)
<a id="L298"></a><span class="ln"> 298</span>  
<a id="L299"></a><span class="ln"> 299</span>  <span class="hljs-comment">/// Releasing the SQLite files a test wrote before it deletes their directory.</span>
<a id="L300"></a><span class="ln"> 300</span>  <span class="hljs-comment">///</span>
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-comment">/// `SqliteConnection.ClearAllPools()` does that job for one test by disposing EVERY pooled connection in</span>
<a id="L302"></a><span class="ln"> 302</span>  <span class="hljs-comment">/// the process, including the ones another test is in the middle of a query on, which then fails with</span>
<a id="L303"></a><span class="ln"> 303</span>  <span class="hljs-comment">/// &quot;Cannot access a disposed object. Object name: &#39;SQLitePCL.sqlite3&#39;&quot;. The suite runs its cases in</span>
<a id="L304"></a><span class="ln"> 304</span>  <span class="hljs-comment">/// parallel in one process, so whichever test finished first broke a neighbour (seen once in a gate run</span>
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-comment">/// on default-net10, passing 3 of 3 reruns alone). A pool is keyed by connection string, and every store</span>
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-comment">/// here opens `Data Source=&lt;path&gt;`, so clearing the pool of each file under the test&#39;s own directory</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-comment">/// releases exactly that test&#39;s handles and nobody else&#39;s. `ClearPool` only looks the pool up: it never</span>
<a id="L308"></a><span class="ln"> 308</span>  <span class="hljs-comment">/// opens the file, so it is safe on a file that is not a database.</span>
<a id="L309"></a><span class="ln"> 309</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SqlitePools</span> <span class="hljs-symbol">=</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-keyword">let</span> releaseFilesIn (directory<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L311"></a><span class="ln"> 311</span>      <span class="hljs-keyword">if</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> directory <span class="hljs-keyword">then</span>
<a id="L312"></a><span class="ln"> 312</span>        <span class="hljs-keyword">for</span> file <span class="hljs-keyword">in</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">EnumerateFiles</span>(directory, <span class="hljs-string">&quot;*&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">SearchOption</span>.<span class="hljs-title">AllDirectories</span>) <span class="hljs-keyword">do</span>
<a id="L313"></a><span class="ln"> 313</span>          <span class="hljs-keyword">use</span> connection <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Data</span>.<span class="hljs-title">Sqlite</span>.<span class="hljs-title">SqliteConnection</span>(sprintf <span class="hljs-string">&quot;Data Source=%s&quot;</span> file)
<a id="L314"></a><span class="ln"> 314</span>          <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Data</span>.<span class="hljs-title">Sqlite</span>.<span class="hljs-title">SqliteConnection</span>.<span class="hljs-title">ClearPool</span> connection
<a id="L315"></a><span class="ln"> 315</span>  
<a id="L316"></a><span class="ln"> 316</span>  <span class="hljs-comment">/// The environment a child process starts with, when a test starts one.</span>
<a id="L317"></a><span class="ln"> 317</span>  <span class="hljs-comment">///</span>
<a id="L318"></a><span class="ln"> 318</span>  <span class="hljs-comment">/// A test process runs its cases in parallel, and some of them load a project through Ionide.ProjInfo, which pins</span>
<a id="L319"></a><span class="ln"> 319</span>  <span class="hljs-comment">/// MSBUILD_EXE_PATH, MSBuildSDKsPath, MSBuildExtensionsPath and DOTNET_ROOT on the PROCESS to the SDK it found</span>
<a id="L320"></a><span class="ln"> 320</span>  <span class="hljs-comment">/// (`ProcessEnvironment` documents it). Every child another case starts afterwards inherits those pins, so its</span>
<a id="L321"></a><span class="ln"> 321</span>  <span class="hljs-comment">/// `dotnet build` runs under a different SDK&#39;s MSBuild and fails with nothing printed: the app-runner harness, red</span>
<a id="L322"></a><span class="ln"> 322</span>  <span class="hljs-comment">/// in nine gate runs, always in the shard that held a project-loading case, green alone (#185). The product drops</span>
<a id="L323"></a><span class="ln"> 323</span>  <span class="hljs-comment">/// the pins at every place it starts a build (`ProcessEnvironment.applyTo`); a test does the same through this.</span>
<a id="L324"></a><span class="ln"> 324</span>  <span class="hljs-comment">///</span>
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-comment">/// DOTNET_ROOT is not simply dropped: an apphost launcher (the daemon&#39;s `SageFs`) finds its runtime through it</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-comment">/// where .NET is not installed in a default location. It is set from the installation that hosts THIS process,</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-comment">/// which does not depend on what the environment holds at the moment.</span>
<a id="L328"></a><span class="ln"> 328</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SpawnEnvironment</span> <span class="hljs-symbol">=</span>
<a id="L329"></a><span class="ln"> 329</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parentOf (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> path
<a id="L330"></a><span class="ln"> 330</span>  
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">/// `&lt;root&gt;/shared/Microsoft.NETCore.App/&lt;version&gt;/` is the runtime&#39;s directory; the root is three above it.</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> dotnetRoot <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L333"></a><span class="ln"> 333</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">InteropServices</span>.<span class="hljs-title">RuntimeEnvironment</span>.<span class="hljs-title">GetRuntimeDirectory</span>().<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;)
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-symbol">|&gt;</span> parentOf
<a id="L335"></a><span class="ln"> 335</span>      <span class="hljs-symbol">|&gt;</span> parentOf
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-symbol">|&gt;</span> parentOf
<a id="L337"></a><span class="ln"> 337</span>  
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-keyword">let</span> apply (psi<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">ProcessStartInfo</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L339"></a><span class="ln"> 339</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProcessEnvironment</span>.applyTo psi [ <span class="hljs-string">&quot;DOTNET_ROOT&quot;</span>, dotnetRoot ]
<a id="L340"></a><span class="ln"> 340</span>      <span class="hljs-comment">// An agent shell or editor that itself runs inside Electron exports this. A VS Code started with it runs as</span>
<a id="L341"></a><span class="ln"> 341</span>      <span class="hljs-comment">// plain Node, reads the workspace folder as the module to execute, and dies before the extension host loads</span>
<a id="L342"></a><span class="ln"> 342</span>      <span class="hljs-comment">// (&quot;Cannot find module .../samples/from-csharp&quot;). No child a test starts needs Electron&#39;s Node mode.</span>
<a id="L343"></a><span class="ln"> 343</span>      psi.<span class="hljs-title">Environment</span>.<span class="hljs-title">Remove</span> <span class="hljs-string">&quot;ELECTRON_RUN_AS_NODE&quot;</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L344"></a><span class="ln"> 344</span>  
<a id="L345"></a><span class="ln"> 345</span>  <span class="hljs-comment">/// Work that a test puts a deadline on starts on a thread of its own, not on the pool.</span>
<a id="L346"></a><span class="ln"> 346</span>  <span class="hljs-comment">///</span>
<a id="L347"></a><span class="ln"> 347</span>  <span class="hljs-comment">/// `Task.Run(work).WaitAsync(deadline)` starts the clock when the item is queued, and a queued item waits until a</span>
<a id="L348"></a><span class="ln"> 348</span>  <span class="hljs-comment">/// pool thread is free. The test process runs thousands of cases at once and some of them block, so the queue can</span>
<a id="L349"></a><span class="ln"> 349</span>  <span class="hljs-comment">/// outlast the deadline while `work` itself takes a fraction of a second: the case then fails with a timeout that</span>
<a id="L350"></a><span class="ln"> 350</span>  <span class="hljs-comment">/// says nothing about `work`. A thread made for the work starts at once, so the deadline times the work.</span>
<a id="L351"></a><span class="ln"> 351</span>  <span class="hljs-comment">/// `PoolDeadlineRatchetTests` counts the `Task.Run` calls that still carry a deadline.</span>
<a id="L352"></a><span class="ln"> 352</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DedicatedThread</span> <span class="hljs-symbol">=</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-comment">/// Runs `work` on a new background thread called `name` and answers with a task that completes with its result</span>
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-comment">/// or its exception. The task&#39;s continuations run on the pool, never on the dedicated thread.</span>
<a id="L355"></a><span class="ln"> 355</span>    <span class="hljs-keyword">let</span> run (name<span class="hljs-symbol">:</span> string) (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">T</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-keyword">let</span> completion <span class="hljs-symbol">=</span>
<a id="L357"></a><span class="ln"> 357</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">TaskCompletionSource</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">TaskCreationOptions</span>.<span class="hljs-title">RunContinuationsAsynchronously</span>)
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-keyword">let</span> body () <span class="hljs-symbol">=</span>
<a id="L359"></a><span class="ln"> 359</span>        <span class="hljs-keyword">try</span>
<a id="L360"></a><span class="ln"> 360</span>          completion.<span class="hljs-title">SetResult</span>(work ())
<a id="L361"></a><span class="ln"> 361</span>        <span class="hljs-keyword">with</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L362"></a><span class="ln"> 362</span>          completion.<span class="hljs-title">SetException</span> e
<a id="L363"></a><span class="ln"> 363</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Thread</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">ThreadStart</span> body, <span class="hljs-title">IsBackground</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> name).<span class="hljs-title">Start</span>()
<a id="L364"></a><span class="ln"> 364</span>      completion.<span class="hljs-title">Task</span>
<a id="L365"></a><span class="ln"> 365</span>  
<a id="L366"></a><span class="ln"> 366</span>  <span class="hljs-comment">/// A diagnostic that answers &quot;does this run starve its thread pool, and when&quot;. Off unless `SAGEFS_POOL_SAMPLE` names</span>
<a id="L367"></a><span class="ln"> 367</span>  <span class="hljs-comment">/// a file. A sampler thread of its own (never a pool thread) queues a trivial work item every `interval`, and the</span>
<a id="L368"></a><span class="ln"> 368</span>  <span class="hljs-comment">/// time that item waited before a pool thread started it is the queue delay a deadline on pool work would be charged.</span>
<a id="L369"></a><span class="ln"> 369</span>  <span class="hljs-comment">/// Each sample is one line: seconds since start, queue delay in ms, pool thread count, pending work items. An item</span>
<a id="L370"></a><span class="ln"> 370</span>  <span class="hljs-comment">/// that has waited `stallAfter` without starting writes a `STALL` line at once (so the file shows a stall that has not</span>
<a id="L371"></a><span class="ln"> 371</span>  <span class="hljs-comment">/// ended yet), and with `SAGEFS_POOL_SAMPLE_STACKS` set to a directory it runs `dotnet-stack report` on this process</span>
<a id="L372"></a><span class="ln"> 372</span>  <span class="hljs-comment">/// into that directory, at most `stackLimit` times, to name what holds the pool.</span>
<a id="L373"></a><span class="ln"> 373</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PoolSampler</span> <span class="hljs-symbol">=</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Sample</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">At</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">DelayMs</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">Threads</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Pending</span><span class="hljs-symbol">:</span> int64 }
<a id="L375"></a><span class="ln"> 375</span>  
<a id="L376"></a><span class="ln"> 376</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Summary</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Count</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">MaxDelayMs</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">MaxAt</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">P99DelayMs</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">MaxThreads</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">MaxPending</span><span class="hljs-symbol">:</span> int64 }
<a id="L377"></a><span class="ln"> 377</span>  
<a id="L378"></a><span class="ln"> 378</span>    <span class="hljs-comment">/// The sorted-rank 99th percentile: the smallest delay that at least 99 % of the samples are at or under.</span>
<a id="L379"></a><span class="ln"> 379</span>    <span class="hljs-keyword">let</span> summarize (samples<span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Summary</span> option <span class="hljs-symbol">=</span>
<a id="L380"></a><span class="ln"> 380</span>      <span class="hljs-keyword">match</span> samples <span class="hljs-keyword">with</span>
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L382"></a><span class="ln"> 382</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L383"></a><span class="ln"> 383</span>        <span class="hljs-keyword">let</span> delays <span class="hljs-symbol">=</span> samples <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">DelayMs</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sort <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.ofList
<a id="L384"></a><span class="ln"> 384</span>        <span class="hljs-keyword">let</span> rank <span class="hljs-symbol">=</span> int (<span class="hljs-title">System</span>.<span class="hljs-title">Math</span>.<span class="hljs-title">Ceiling</span>(<span class="hljs-number">0.99</span> <span class="hljs-symbol">*</span> float delays.<span class="hljs-title">Length</span>)) <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>
<a id="L385"></a><span class="ln"> 385</span>        <span class="hljs-keyword">let</span> worst <span class="hljs-symbol">=</span> samples <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.maxBy (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">DelayMs</span>)
<a id="L386"></a><span class="ln"> 386</span>        <span class="hljs-title">Some</span>
<a id="L387"></a><span class="ln"> 387</span>          { <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> samples.<span class="hljs-title">Length</span>
<a id="L388"></a><span class="ln"> 388</span>            <span class="hljs-title">MaxDelayMs</span> <span class="hljs-symbol">=</span> worst.<span class="hljs-title">DelayMs</span>
<a id="L389"></a><span class="ln"> 389</span>            <span class="hljs-title">MaxAt</span> <span class="hljs-symbol">=</span> worst.<span class="hljs-title">At</span>
<a id="L390"></a><span class="ln"> 390</span>            <span class="hljs-title">P99DelayMs</span> <span class="hljs-symbol">=</span> delays.[max <span class="hljs-number">0</span> rank]
<a id="L391"></a><span class="ln"> 391</span>            <span class="hljs-title">MaxThreads</span> <span class="hljs-symbol">=</span> samples <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Threads</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.max
<a id="L392"></a><span class="ln"> 392</span>            <span class="hljs-title">MaxPending</span> <span class="hljs-symbol">=</span> samples <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Pending</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.max }
<a id="L393"></a><span class="ln"> 393</span>  
<a id="L394"></a><span class="ln"> 394</span>    <span class="hljs-comment">/// Reads the lines `start` wrote. A `STALL` line and anything else that is not a sample is skipped.</span>
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-keyword">let</span> parse (lines<span class="hljs-symbol">:</span> string seq) <span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span> list <span class="hljs-symbol">=</span>
<a id="L396"></a><span class="ln"> 396</span>      [ <span class="hljs-keyword">for</span> line <span class="hljs-keyword">in</span> lines <span class="hljs-keyword">do</span>
<a id="L397"></a><span class="ln"> 397</span>          <span class="hljs-keyword">match</span> line.<span class="hljs-title">Split</span>(&#39; &#39;) <span class="hljs-keyword">with</span>
<a id="L398"></a><span class="ln"> 398</span>          <span class="hljs-symbol">|</span> [<span class="hljs-symbol">|</span> at; delay; threads; pending <span class="hljs-symbol">|</span>] <span class="hljs-symbol">-&gt;</span>
<a id="L399"></a><span class="ln"> 399</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span> at, <span class="hljs-title">System</span>.<span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span> delay, <span class="hljs-title">System</span>.<span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> threads, <span class="hljs-title">System</span>.<span class="hljs-title">Int64</span>.<span class="hljs-title">TryParse</span> pending <span class="hljs-keyword">with</span>
<a id="L400"></a><span class="ln"> 400</span>            <span class="hljs-symbol">|</span> (<span class="hljs-literal">true</span>, a), (<span class="hljs-literal">true</span>, d), (<span class="hljs-literal">true</span>, t), (<span class="hljs-literal">true</span>, p) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> { <span class="hljs-title">At</span> <span class="hljs-symbol">=</span> a; <span class="hljs-title">DelayMs</span> <span class="hljs-symbol">=</span> d; <span class="hljs-title">Threads</span> <span class="hljs-symbol">=</span> t; <span class="hljs-title">Pending</span> <span class="hljs-symbol">=</span> p }
<a id="L401"></a><span class="ln"> 401</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L402"></a><span class="ln"> 402</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> () ]
<a id="L403"></a><span class="ln"> 403</span>  
<a id="L404"></a><span class="ln"> 404</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> interval <span class="hljs-symbol">=</span> <span class="hljs-title">TestTimeouts</span>.poolSampleEvery
<a id="L405"></a><span class="ln"> 405</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stallAfter <span class="hljs-symbol">=</span> <span class="hljs-title">TestTimeouts</span>.poolStallAfter
<a id="L406"></a><span class="ln"> 406</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stackLimit <span class="hljs-symbol">=</span> <span class="hljs-title">TestMagnitudes</span>.poolStackCaptures
<a id="L407"></a><span class="ln"> 407</span>  
<a id="L408"></a><span class="ln"> 408</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> captureStacks (directory<span class="hljs-symbol">:</span> string) (index<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-keyword">let</span> pid <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">ProcessId</span>
<a id="L410"></a><span class="ln"> 410</span>      <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">ProcessStartInfo</span>(<span class="hljs-string">&quot;dotnet-stack&quot;</span>, sprintf <span class="hljs-string">&quot;report -p %d&quot;</span> pid)
<a id="L411"></a><span class="ln"> 411</span>      psi.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L412"></a><span class="ln"> 412</span>      psi.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L413"></a><span class="ln"> 413</span>      <span class="hljs-title">SpawnEnvironment</span>.apply psi
<a id="L414"></a><span class="ln"> 414</span>      <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psi
<a id="L415"></a><span class="ln"> 415</span>      <span class="hljs-keyword">let</span> out <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L416"></a><span class="ln"> 416</span>      proc.<span class="hljs-title">WaitForExit</span>()
<a id="L417"></a><span class="ln"> 417</span>      <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, sprintf <span class="hljs-string">&quot;stall-%d.txt&quot;</span> index), out.<span class="hljs-title">Result</span>)
<a id="L418"></a><span class="ln"> 418</span>  
<a id="L419"></a><span class="ln"> 419</span>    <span class="hljs-comment">/// Starts the sampler when `SAGEFS_POOL_SAMPLE` names a file; does nothing otherwise.</span>
<a id="L420"></a><span class="ln"> 420</span>    <span class="hljs-keyword">let</span> startIfRequested () <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L421"></a><span class="ln"> 421</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_POOL_SAMPLE&quot;</span> <span class="hljs-keyword">with</span>
<a id="L422"></a><span class="ln"> 422</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L423"></a><span class="ln"> 423</span>      <span class="hljs-symbol">|</span> requested <span class="hljs-symbol">-&gt;</span>
<a id="L424"></a><span class="ln"> 424</span>        <span class="hljs-comment">// A test can start this assembly again (and the child inherits the variable), so each process writes its own file.</span>
<a id="L425"></a><span class="ln"> 425</span>        <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s.%d&quot;</span> requested <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">ProcessId</span>
<a id="L426"></a><span class="ln"> 426</span>        <span class="hljs-keyword">let</span> stacks <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_POOL_SAMPLE_STACKS&quot;</span>
<a id="L427"></a><span class="ln"> 427</span>        <span class="hljs-keyword">let</span> clock <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L428"></a><span class="ln"> 428</span>        <span class="hljs-keyword">let</span> body () <span class="hljs-symbol">=</span>
<a id="L429"></a><span class="ln"> 429</span>          <span class="hljs-keyword">use</span> writer <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">StreamWriter</span>(path, <span class="hljs-literal">false</span>)
<a id="L430"></a><span class="ln"> 430</span>          <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> captured <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L431"></a><span class="ln"> 431</span>          <span class="hljs-keyword">use</span> pause <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ManualResetEventSlim</span>(<span class="hljs-literal">false</span>)
<a id="L432"></a><span class="ln"> 432</span>          <span class="hljs-keyword">while</span> <span class="hljs-literal">true</span> <span class="hljs-keyword">do</span>
<a id="L433"></a><span class="ln"> 433</span>            <span class="hljs-keyword">let</span> queuedAt <span class="hljs-symbol">=</span> clock.<span class="hljs-title">Elapsed</span>
<a id="L434"></a><span class="ln"> 434</span>            <span class="hljs-keyword">let</span> started <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ManualResetEventSlim</span>(<span class="hljs-literal">false</span>)
<a id="L435"></a><span class="ln"> 435</span>            <span class="hljs-keyword">let</span> startedAt <span class="hljs-symbol">=</span> ref queuedAt
<a id="L436"></a><span class="ln"> 436</span>            <span class="hljs-title">ThreadPool</span>.<span class="hljs-title">UnsafeQueueUserWorkItem</span>((<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> startedAt.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> clock.<span class="hljs-title">Elapsed</span>; started.<span class="hljs-title">Set</span>()), <span class="hljs-keyword">null</span>, <span class="hljs-literal">false</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L437"></a><span class="ln"> 437</span>            <span class="hljs-keyword">match</span> started.<span class="hljs-title">Wait</span> stallAfter <span class="hljs-keyword">with</span>
<a id="L438"></a><span class="ln"> 438</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L439"></a><span class="ln"> 439</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L440"></a><span class="ln"> 440</span>              writer.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;STALL queued-at=%.2f threads=%d pending=%d&quot;</span> queuedAt.<span class="hljs-title">TotalSeconds</span> <span class="hljs-title">ThreadPool</span>.<span class="hljs-title">ThreadCount</span> <span class="hljs-title">ThreadPool</span>.<span class="hljs-title">PendingWorkItemCount</span>)
<a id="L441"></a><span class="ln"> 441</span>              writer.<span class="hljs-title">Flush</span>()
<a id="L442"></a><span class="ln"> 442</span>              <span class="hljs-keyword">match</span> stacks <span class="hljs-keyword">with</span>
<a id="L443"></a><span class="ln"> 443</span>              <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L444"></a><span class="ln"> 444</span>              <span class="hljs-symbol">|</span> directory <span class="hljs-keyword">when</span> captured <span class="hljs-symbol">&lt;</span> stackLimit <span class="hljs-symbol">-&gt;</span>
<a id="L445"></a><span class="ln"> 445</span>                captured <span class="hljs-symbol">&lt;-</span> captured <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L446"></a><span class="ln"> 446</span>                captureStacks directory captured
<a id="L447"></a><span class="ln"> 447</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L448"></a><span class="ln"> 448</span>              started.<span class="hljs-title">Wait</span> <span class="hljs-title">Timeout</span>.<span class="hljs-title">InfiniteTimeSpan</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L449"></a><span class="ln"> 449</span>            <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> startedAt.<span class="hljs-title">Value</span> <span class="hljs-symbol">-</span> queuedAt
<a id="L450"></a><span class="ln"> 450</span>            writer.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;%.2f %.1f %d %d&quot;</span> queuedAt.<span class="hljs-title">TotalSeconds</span> delay.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-title">ThreadPool</span>.<span class="hljs-title">ThreadCount</span> <span class="hljs-title">ThreadPool</span>.<span class="hljs-title">PendingWorkItemCount</span>)
<a id="L451"></a><span class="ln"> 451</span>            writer.<span class="hljs-title">Flush</span>()
<a id="L452"></a><span class="ln"> 452</span>            pause.<span class="hljs-title">Wait</span> interval <span class="hljs-symbol">|&gt;</span> ignore
<a id="L453"></a><span class="ln"> 453</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Thread</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">ThreadStart</span> body, <span class="hljs-title">IsBackground</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;pool-sampler&quot;</span>).<span class="hljs-title">Start</span>()
<a id="L454"></a><span class="ln"> 454</span>  
<a id="L455"></a><span class="ln"> 455</span>  <span class="hljs-comment">/// Structural registry of [Integration] suites. Every integration suite is</span>
<a id="L456"></a><span class="ln"> 456</span>  <span class="hljs-comment">/// registered here together with the runner that owns it, so:</span>
<a id="L457"></a><span class="ln"> 457</span>  <span class="hljs-comment">///  - the default run excludes registered suites by the IDENTITY of their test</span>
<a id="L458"></a><span class="ln"> 458</span>  <span class="hljs-comment">///    bodies (not by a name convention a suite can forget), and refuses to run</span>
<a id="L459"></a><span class="ln"> 459</span>  <span class="hljs-comment">///    if any &quot;[Integration]&quot;-tagged test bypassed the registry;</span>
<a id="L460"></a><span class="ln"> 460</span>  <span class="hljs-comment">///  - --integration-host runs EVERY suite registered as Host, so a new</span>
<a id="L461"></a><span class="ln"> 461</span>  <span class="hljs-comment">///    self-contained suite joins CI by construction — no curated list.</span>
<a id="L462"></a><span class="ln"> 462</span>  <span class="hljs-comment">/// Registration happens in each test file&#39;s module initialization, which is</span>
<a id="L463"></a><span class="ln"> 463</span>  <span class="hljs-comment">/// LAZY: a file registers only when something touches it (measured: 0 suites</span>
<a id="L464"></a><span class="ln"> 464</span>  <span class="hljs-comment">/// registered before assembly discovery, 73 after). `registered` therefore</span>
<a id="L465"></a><span class="ln"> 465</span>  <span class="hljs-comment">/// forces discovery once before answering.</span>
<a id="L466"></a><span class="ln"> 466</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Integration</span> <span class="hljs-symbol">=</span>
<a id="L467"></a><span class="ln"> 467</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Runner</span> <span class="hljs-symbol">=</span>
<a id="L468"></a><span class="ln"> 468</span>      <span class="hljs-comment">/// Self-contained: real processes, FSI sessions, daemons on reserved ports</span>
<a id="L469"></a><span class="ln"> 469</span>      <span class="hljs-comment">/// with isolated SAGEFS_DATA_DIRs — runs on a bare CI runner via</span>
<a id="L470"></a><span class="ln"> 470</span>      <span class="hljs-comment">/// --integration-host.</span>
<a id="L471"></a><span class="ln"> 471</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Host</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-comment">/// Needs infrastructure a dedicated entry point provisions (a browser, VS</span>
<a id="L473"></a><span class="ln"> 473</span>      <span class="hljs-comment">/// Code, a daemon that runner owns); the payload names that entry point.</span>
<a id="L474"></a><span class="ln"> 474</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Dedicated</span> <span class="hljs-keyword">of</span> entryPoint<span class="hljs-symbol">:</span> string
<a id="L475"></a><span class="ln"> 475</span>  
<a id="L476"></a><span class="ln"> 476</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> registry <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">List</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Runner</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span><span class="hljs-symbol">&gt;</span>()
<a id="L477"></a><span class="ln"> 477</span>  
<a id="L478"></a><span class="ln"> 478</span>    <span class="hljs-comment">/// Register an existing test (list or case) as an integration suite.</span>
<a id="L479"></a><span class="ln"> 479</span>    <span class="hljs-keyword">let</span> register (runner<span class="hljs-symbol">:</span> <span class="hljs-title">Runner</span>) (test<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L480"></a><span class="ln"> 480</span>      lock registry (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> registry.<span class="hljs-title">Add</span>((runner, test)))
<a id="L481"></a><span class="ln"> 481</span>      test
<a id="L482"></a><span class="ln"> 482</span>  
<a id="L483"></a><span class="ln"> 483</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tagged (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;[Integration] &quot;</span> <span class="hljs-symbol">+</span> name
<a id="L484"></a><span class="ln"> 484</span>  
<a id="L485"></a><span class="ln"> 485</span>    <span class="hljs-comment">/// A self-contained integration test list (runs under --integration-host).</span>
<a id="L486"></a><span class="ln"> 486</span>    <span class="hljs-keyword">let</span> hostList (name<span class="hljs-symbol">:</span> string) (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list) <span class="hljs-symbol">=</span>
<a id="L487"></a><span class="ln"> 487</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testList (tagged name) tests <span class="hljs-symbol">|&gt;</span> register <span class="hljs-title">Host</span>
<a id="L488"></a><span class="ln"> 488</span>  
<a id="L489"></a><span class="ln"> 489</span>    <span class="hljs-comment">/// A self-contained integration test case inside an otherwise-unit list.</span>
<a id="L490"></a><span class="ln"> 490</span>    <span class="hljs-keyword">let</span> hostCase (name<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">=</span>
<a id="L491"></a><span class="ln"> 491</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testCase (tagged name) body <span class="hljs-symbol">|&gt;</span> register <span class="hljs-title">Host</span>
<a id="L492"></a><span class="ln"> 492</span>  
<a id="L493"></a><span class="ln"> 493</span>    <span class="hljs-comment">/// How a host suite&#39;s cases run inside their process.</span>
<a id="L494"></a><span class="ln"> 494</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Concurrency</span> <span class="hljs-symbol">=</span>
<a id="L496"></a><span class="ln"> 496</span>      <span class="hljs-comment">/// One after another, as every host suite did: the cases share something or measure something a neighbour would move.</span>
<a id="L497"></a><span class="ln"> 497</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Sequential</span>
<a id="L498"></a><span class="ln"> 498</span>      <span class="hljs-comment">/// A few at a time (`HostSlots`): each case is a host, a run dir and a port of its own.</span>
<a id="L499"></a><span class="ln"> 499</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Concurrent</span>
<a id="L500"></a><span class="ln"> 500</span>  
<a id="L501"></a><span class="ln"> 501</span>    <span class="hljs-comment">/// The cases marked to run in parallel. Inside the host entry point&#39;s `testSequenced` wrapper the nearest sequencing</span>
<a id="L502"></a><span class="ln"> 502</span>    <span class="hljs-comment">/// wins, so these run in parallel and the rest of the wrapper still runs in sequence. The case itself is untouched, so</span>
<a id="L503"></a><span class="ln"> 503</span>    <span class="hljs-comment">/// the registry and the default run find its body by identity as before.</span>
<a id="L504"></a><span class="ln"> 504</span>    <span class="hljs-keyword">let</span> concurrentCases (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list <span class="hljs-symbol">=</span>
<a id="L505"></a><span class="ln"> 505</span>      tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> test <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>.<span class="hljs-title">Sequenced</span> (<span class="hljs-title">Expecto</span>.<span class="hljs-title">SequenceMethod</span>.<span class="hljs-title">InParallel</span>, test))
<a id="L506"></a><span class="ln"> 506</span>  
<a id="L507"></a><span class="ln"> 507</span>    <span class="hljs-comment">/// The suites registered as concurrent, by their tagged name.</span>
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-keyword">let</span> concurrentSuites <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>()
<a id="L509"></a><span class="ln"> 509</span>  
<a id="L510"></a><span class="ln"> 510</span>    <span class="hljs-comment">/// A self-contained integration test list whose cases are independent hosts and run a few at a time. Every body that</span>
<a id="L511"></a><span class="ln"> 511</span>    <span class="hljs-comment">/// starts a host takes a slot (`HostSlots.withSlot`), which is what bounds them.</span>
<a id="L512"></a><span class="ln"> 512</span>    <span class="hljs-keyword">let</span> hostListConcurrent (name<span class="hljs-symbol">:</span> string) (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list) <span class="hljs-symbol">=</span>
<a id="L513"></a><span class="ln"> 513</span>      lock concurrentSuites (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> concurrentSuites.<span class="hljs-title">Add</span> (tagged name) <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L514"></a><span class="ln"> 514</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testList (tagged name) (concurrentCases tests) <span class="hljs-symbol">|&gt;</span> register <span class="hljs-title">Host</span>
<a id="L515"></a><span class="ln"> 515</span>  
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-comment">/// The seconds a suite takes in its process, from the sum of its cases&#39; seconds: a concurrent suite&#39;s cases overlap, so</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-comment">/// their sum is spread over the slots. This is the figure the partition balances shards on.</span>
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-keyword">let</span> suiteWallSeconds (concurrency<span class="hljs-symbol">:</span> <span class="hljs-title">Concurrency</span>) (seconds<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> float <span class="hljs-symbol">=</span>
<a id="L519"></a><span class="ln"> 519</span>      <span class="hljs-keyword">match</span> concurrency <span class="hljs-keyword">with</span>
<a id="L520"></a><span class="ln"> 520</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Concurrency</span>.<span class="hljs-title">Sequential</span> <span class="hljs-symbol">-&gt;</span> seconds
<a id="L521"></a><span class="ln"> 521</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Concurrency</span>.<span class="hljs-title">Concurrent</span> <span class="hljs-symbol">-&gt;</span> seconds <span class="hljs-symbol">/</span> float <span class="hljs-title">TestMagnitudes</span>.concurrentHosts
<a id="L522"></a><span class="ln"> 522</span>  
<a id="L523"></a><span class="ln"> 523</span>    <span class="hljs-comment">/// `hostCase` for a body that awaits, so the case does not block a thread to run it.</span>
<a id="L524"></a><span class="ln"> 524</span>    <span class="hljs-keyword">let</span> hostCaseTask (name<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L525"></a><span class="ln"> 525</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testCaseTask (tagged name) body <span class="hljs-symbol">|&gt;</span> register <span class="hljs-title">Host</span>
<a id="L526"></a><span class="ln"> 526</span>  
<a id="L527"></a><span class="ln"> 527</span>    <span class="hljs-comment">/// An integration test case whose subject is a capability that does NOT work</span>
<a id="L528"></a><span class="ln"> 528</span>    <span class="hljs-comment">/// yet, so it cannot gate the main pipeline — but which must stay runnable,</span>
<a id="L529"></a><span class="ln"> 529</span>    <span class="hljs-comment">/// named, and un-weakened, so the day the capability lands it goes green on</span>
<a id="L530"></a><span class="ln"> 530</span>    <span class="hljs-comment">/// its own. `entryPoint` is the CLI flag that runs it; Program.fs fails</span>
<a id="L531"></a><span class="ln"> 531</span>    <span class="hljs-comment">/// closed if no dispatch branch exists for it, which is what keeps this from</span>
<a id="L532"></a><span class="ln"> 532</span>    <span class="hljs-comment">/// degrading into the silent no-op gate this repo has been bitten by before.</span>
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-keyword">let</span> dedicatedCase (entryPoint<span class="hljs-symbol">:</span> string) (name<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">=</span>
<a id="L534"></a><span class="ln"> 534</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testCase (tagged name) body <span class="hljs-symbol">|&gt;</span> register (<span class="hljs-title">Dedicated</span> entryPoint)
<a id="L535"></a><span class="ln"> 535</span>  
<a id="L536"></a><span class="ln"> 536</span>    <span class="hljs-comment">/// `dedicatedCase` for a body that awaits, so a case that does real async work does not block a</span>
<a id="L537"></a><span class="ln"> 537</span>    <span class="hljs-comment">/// thread to run it (and does not add to the blocking-call debt the architecture ratchet counts).</span>
<a id="L538"></a><span class="ln"> 538</span>    <span class="hljs-keyword">let</span> dedicatedCaseTask (entryPoint<span class="hljs-symbol">:</span> string) (name<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L539"></a><span class="ln"> 539</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testCaseTask (tagged name) body <span class="hljs-symbol">|&gt;</span> register (<span class="hljs-title">Dedicated</span> entryPoint)
<a id="L540"></a><span class="ln"> 540</span>  
<a id="L541"></a><span class="ln"> 541</span>    <span class="hljs-comment">/// Touch every [&lt;Tests&gt;] value in this assembly so every file&#39;s lazy module</span>
<a id="L542"></a><span class="ln"> 542</span>    <span class="hljs-comment">/// initialization — and with it every registration — has run.</span>
<a id="L543"></a><span class="ln"> 543</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> discovery <span class="hljs-symbol">=</span>
<a id="L544"></a><span class="ln"> 544</span>      <span class="hljs-keyword">lazy</span> (
<a id="L545"></a><span class="ln"> 545</span>        <span class="hljs-title">Expecto</span>.<span class="hljs-title">Impl</span>.testFromAssembly (<span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>())
<a id="L546"></a><span class="ln"> 546</span>        <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L547"></a><span class="ln"> 547</span>  
<a id="L548"></a><span class="ln"> 548</span>    <span class="hljs-comment">/// Every registry in this file fills during module initialization, so each one</span>
<a id="L549"></a><span class="ln"> 549</span>    <span class="hljs-comment">/// forces this before it answers (the Ratchet registry below shares it).</span>
<a id="L550"></a><span class="ln"> 550</span>    <span class="hljs-keyword">let</span> ensureDiscovered () <span class="hljs-symbol">=</span> discovery.<span class="hljs-title">Force</span>()
<a id="L551"></a><span class="ln"> 551</span>  
<a id="L552"></a><span class="ln"> 552</span>    <span class="hljs-comment">/// How the suite called `suite` (its tagged name) runs its cases. A suite nobody registered as concurrent is sequential.</span>
<a id="L553"></a><span class="ln"> 553</span>    <span class="hljs-comment">/// Registration happens in module initialization, which is lazy, so this asks only once every file has registered.</span>
<a id="L554"></a><span class="ln"> 554</span>    <span class="hljs-keyword">let</span> concurrencyOf (suite<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Concurrency</span> <span class="hljs-symbol">=</span>
<a id="L555"></a><span class="ln"> 555</span>      ensureDiscovered ()
<a id="L556"></a><span class="ln"> 556</span>      <span class="hljs-keyword">match</span> lock concurrentSuites (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> concurrentSuites.<span class="hljs-title">Contains</span> suite) <span class="hljs-keyword">with</span>
<a id="L557"></a><span class="ln"> 557</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Concurrency</span>.<span class="hljs-title">Concurrent</span>
<a id="L558"></a><span class="ln"> 558</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Concurrency</span>.<span class="hljs-title">Sequential</span>
<a id="L559"></a><span class="ln"> 559</span>  
<a id="L560"></a><span class="ln"> 560</span>    <span class="hljs-keyword">let</span> registered () <span class="hljs-symbol">=</span>
<a id="L561"></a><span class="ln"> 561</span>      ensureDiscovered ()
<a id="L562"></a><span class="ln"> 562</span>      lock registry (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.ofSeq registry)
<a id="L563"></a><span class="ln"> 563</span>  
<a id="L564"></a><span class="ln"> 564</span>    <span class="hljs-comment">/// Every suite registered as Host, in registration (compile) order.</span>
<a id="L565"></a><span class="ln"> 565</span>    <span class="hljs-keyword">let</span> hostSuites () <span class="hljs-symbol">=</span>
<a id="L566"></a><span class="ln"> 566</span>      registered ()
<a id="L567"></a><span class="ln"> 567</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (runner, test) <span class="hljs-symbol">-&gt;</span>
<a id="L568"></a><span class="ln"> 568</span>        <span class="hljs-keyword">match</span> runner <span class="hljs-keyword">with</span>
<a id="L569"></a><span class="ln"> 569</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Host</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> test
<a id="L570"></a><span class="ln"> 570</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Dedicated</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L571"></a><span class="ln"> 571</span>  
<a id="L572"></a><span class="ln"> 572</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> leaves (t<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestCode</span> list <span class="hljs-symbol">=</span>
<a id="L573"></a><span class="ln"> 573</span>      <span class="hljs-keyword">match</span> t <span class="hljs-keyword">with</span>
<a id="L574"></a><span class="ln"> 574</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestCase</span> (code, _) <span class="hljs-symbol">-&gt;</span> [ code ]
<a id="L575"></a><span class="ln"> 575</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> (tests, _) <span class="hljs-symbol">-&gt;</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect leaves
<a id="L576"></a><span class="ln"> 576</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestLabel</span> (_, inner, _) <span class="hljs-symbol">-&gt;</span> leaves inner
<a id="L577"></a><span class="ln"> 577</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Sequenced</span> (_, inner) <span class="hljs-symbol">-&gt;</span> leaves inner
<a id="L578"></a><span class="ln"> 578</span>  
<a id="L579"></a><span class="ln"> 579</span>    <span class="hljs-comment">/// The identity set of every test body inside `suites`.</span>
<a id="L580"></a><span class="ln"> 580</span>    <span class="hljs-keyword">let</span> bodiesOf (suites<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>obj<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L581"></a><span class="ln"> 581</span>      <span class="hljs-keyword">let</span> bodies <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>obj<span class="hljs-symbol">&gt;</span>(<span class="hljs-title">HashIdentity</span>.<span class="hljs-title">Reference</span>)
<a id="L582"></a><span class="ln"> 582</span>      <span class="hljs-keyword">for</span> suite <span class="hljs-keyword">in</span> suites <span class="hljs-keyword">do</span>
<a id="L583"></a><span class="ln"> 583</span>        <span class="hljs-keyword">for</span> code <span class="hljs-keyword">in</span> leaves suite <span class="hljs-keyword">do</span>
<a id="L584"></a><span class="ln"> 584</span>          bodies.<span class="hljs-title">Add</span>(box code) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L585"></a><span class="ln"> 585</span>      bodies
<a id="L586"></a><span class="ln"> 586</span>  
<a id="L587"></a><span class="ln"> 587</span>    <span class="hljs-comment">/// Keep only the leaves of `tree` whose body satisfies `keep`; containers the</span>
<a id="L588"></a><span class="ln"> 588</span>    <span class="hljs-comment">/// pruning empties are dropped. Shared by `exclude` and the ratchet lane.</span>
<a id="L589"></a><span class="ln"> 589</span>    <span class="hljs-keyword">let</span> filterLeaves (keep<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestCode</span> <span class="hljs-symbol">-&gt;</span> bool) (tree<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L590"></a><span class="ln"> 590</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> prune (t<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> option <span class="hljs-symbol">=</span>
<a id="L591"></a><span class="ln"> 591</span>        <span class="hljs-keyword">match</span> t <span class="hljs-keyword">with</span>
<a id="L592"></a><span class="ln"> 592</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestCase</span> (code, _) <span class="hljs-symbol">-&gt;</span>
<a id="L593"></a><span class="ln"> 593</span>          <span class="hljs-keyword">match</span> keep code <span class="hljs-keyword">with</span>
<a id="L594"></a><span class="ln"> 594</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> t
<a id="L595"></a><span class="ln"> 595</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L596"></a><span class="ln"> 596</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> (tests, focus) <span class="hljs-symbol">-&gt;</span>
<a id="L597"></a><span class="ln"> 597</span>          <span class="hljs-keyword">match</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose prune <span class="hljs-keyword">with</span>
<a id="L598"></a><span class="ln"> 598</span>          <span class="hljs-symbol">|</span> [] <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> tests.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L599"></a><span class="ln"> 599</span>          <span class="hljs-symbol">|</span> kept <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> (kept, focus))
<a id="L600"></a><span class="ln"> 600</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestLabel</span> (name, inner, focus) <span class="hljs-symbol">-&gt;</span>
<a id="L601"></a><span class="ln"> 601</span>          prune inner <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestLabel</span> (name, i, focus))
<a id="L602"></a><span class="ln"> 602</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Sequenced</span> (how, inner) <span class="hljs-symbol">-&gt;</span>
<a id="L603"></a><span class="ln"> 603</span>          prune inner <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Sequenced</span> (how, i))
<a id="L604"></a><span class="ln"> 604</span>      prune tree
<a id="L605"></a><span class="ln"> 605</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> ([], <span class="hljs-title">Expecto</span>.<span class="hljs-title">FocusState</span>.<span class="hljs-title">Normal</span>))
<a id="L606"></a><span class="ln"> 606</span>  
<a id="L607"></a><span class="ln"> 607</span>    <span class="hljs-comment">/// Remove from `tree` every test whose BODY (its TestCode object) belongs to</span>
<a id="L608"></a><span class="ln"> 608</span>    <span class="hljs-comment">/// one of the `excluded` suites; containers the pruning empties are dropped.</span>
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-comment">/// Matching is by reference on the test-body objects, never on names:</span>
<a id="L610"></a><span class="ln"> 610</span>    <span class="hljs-comment">/// Expecto&#39;s assembly discovery rebuilds the root node of each [&lt;Tests&gt;]</span>
<a id="L611"></a><span class="ln"> 611</span>    <span class="hljs-comment">/// value but keeps every leaf&#39;s TestCode object (measured: all 169</span>
<a id="L612"></a><span class="ln"> 612</span>    <span class="hljs-comment">/// registered leaves found by reference in the discovered tree, while no</span>
<a id="L613"></a><span class="ln"> 613</span>    <span class="hljs-comment">/// registered root node was). Pure — `excluded` is passed in — so it is</span>
<a id="L614"></a><span class="ln"> 614</span>    <span class="hljs-comment">/// testable in isolation.</span>
<a id="L615"></a><span class="ln"> 615</span>    <span class="hljs-keyword">let</span> exclude (excluded<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list) (tree<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L616"></a><span class="ln"> 616</span>      <span class="hljs-keyword">let</span> bodies <span class="hljs-symbol">=</span> bodiesOf excluded
<a id="L617"></a><span class="ln"> 617</span>      filterLeaves (<span class="hljs-keyword">fun</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (bodies.<span class="hljs-title">Contains</span>(box code))) tree
<a id="L618"></a><span class="ln"> 618</span>  
<a id="L619"></a><span class="ln"> 619</span>    <span class="hljs-comment">/// The default-suite tree: everything except the registered integration suites.</span>
<a id="L620"></a><span class="ln"> 620</span>    <span class="hljs-keyword">let</span> excludeRegistered (tree<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">=</span>
<a id="L621"></a><span class="ln"> 621</span>      exclude (registered () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map snd) tree
<a id="L622"></a><span class="ln"> 622</span>  
<a id="L623"></a><span class="ln"> 623</span>    <span class="hljs-comment">/// Prune every leaf whose full accumulated name (every ancestor TestLabel,</span>
<a id="L624"></a><span class="ln"> 624</span>    <span class="hljs-comment">/// joined top-down with &quot;.&quot;) satisfies `excludeName`, WITHOUT flattening the</span>
<a id="L625"></a><span class="ln"> 625</span>    <span class="hljs-comment">/// survivors&#39; own name hierarchy — unlike `Expecto.Test.filter`, which</span>
<a id="L626"></a><span class="ln"> 626</span>    <span class="hljs-comment">/// rebuilds each surviving leaf as a single TestLabel holding the whole</span>
<a id="L627"></a><span class="ln"> 627</span>    <span class="hljs-comment">/// joined name as ONE string. That flattening is the root cause of the</span>
<a id="L628"></a><span class="ln"> 628</span>    <span class="hljs-comment">/// AGENTS.md `--filter-test-list` trap FOR OUR OWN SUITE: Expecto&#39;s</span>
<a id="L629"></a><span class="ln"> 629</span>    <span class="hljs-comment">/// `getTestList` slices a leaf&#39;s name list on the assumption it has at</span>
<a id="L630"></a><span class="ln"> 630</span>    <span class="hljs-comment">/// least the enclosing list PLUS the case name as separate elements; once</span>
<a id="L631"></a><span class="ln"> 631</span>    <span class="hljs-comment">/// `defaultSuite` used to run every survivor through `Test.filter` (for the</span>
<a id="L632"></a><span class="ln"> 632</span>    <span class="hljs-comment">/// `[Benchmark]` exclusion below), every leaf&#39;s name list collapsed to</span>
<a id="L633"></a><span class="ln"> 633</span>    <span class="hljs-comment">/// exactly one element, so `--filter-test-list` could never see a &quot;list&quot;</span>
<a id="L634"></a><span class="ln"> 634</span>    <span class="hljs-comment">/// component to match against again — confirmed with a minimal repro</span>
<a id="L635"></a><span class="ln"> 635</span>    <span class="hljs-comment">/// against bare Expecto (11.0.0-alpha8): a hand-built two-level tree</span>
<a id="L636"></a><span class="ln"> 636</span>    <span class="hljs-comment">/// filters correctly with `--filter-test-list`, and filters correctly</span>
<a id="L637"></a><span class="ln"> 637</span>    <span class="hljs-comment">/// after this recursive prune, but ALWAYS matches zero once put through</span>
<a id="L638"></a><span class="ln"> 638</span>    <span class="hljs-comment">/// `Expecto.Test.filter`, independent of the substring. `--filter-test-case`</span>
<a id="L639"></a><span class="ln"> 639</span>    <span class="hljs-comment">/// was unaffected only because `getTestCase` reads the LAST name element,</span>
<a id="L640"></a><span class="ln"> 640</span>    <span class="hljs-comment">/// which after flattening still holds the full joined string.</span>
<a id="L641"></a><span class="ln"> 641</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> pruneByName (excludeName<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (parents<span class="hljs-symbol">:</span> string list) (t<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> option <span class="hljs-symbol">=</span>
<a id="L642"></a><span class="ln"> 642</span>      <span class="hljs-keyword">match</span> t <span class="hljs-keyword">with</span>
<a id="L643"></a><span class="ln"> 643</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestCase</span> (_, _) <span class="hljs-symbol">-&gt;</span>
<a id="L644"></a><span class="ln"> 644</span>        <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;.&quot;</span> (<span class="hljs-title">List</span>.rev parents)
<a id="L645"></a><span class="ln"> 645</span>        <span class="hljs-keyword">match</span> excludeName full <span class="hljs-keyword">with</span>
<a id="L646"></a><span class="ln"> 646</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L647"></a><span class="ln"> 647</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> t
<a id="L648"></a><span class="ln"> 648</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> (tests, focus) <span class="hljs-symbol">-&gt;</span>
<a id="L649"></a><span class="ln"> 649</span>        <span class="hljs-keyword">match</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (pruneByName excludeName parents) <span class="hljs-keyword">with</span>
<a id="L650"></a><span class="ln"> 650</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> tests.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L651"></a><span class="ln"> 651</span>        <span class="hljs-symbol">|</span> kept <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> (kept, focus))
<a id="L652"></a><span class="ln"> 652</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestLabel</span> (name, inner, focus) <span class="hljs-symbol">-&gt;</span>
<a id="L653"></a><span class="ln"> 653</span>        pruneByName excludeName (name <span class="hljs-symbol">::</span> parents) inner
<a id="L654"></a><span class="ln"> 654</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">TestLabel</span> (name, i, focus))
<a id="L655"></a><span class="ln"> 655</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Sequenced</span> (how, inner) <span class="hljs-symbol">-&gt;</span>
<a id="L656"></a><span class="ln"> 656</span>        pruneByName excludeName parents inner
<a id="L657"></a><span class="ln"> 657</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Sequenced</span> (how, i))
<a id="L658"></a><span class="ln"> 658</span>  
<a id="L659"></a><span class="ln"> 659</span>    <span class="hljs-keyword">let</span> excludeByName (excludeName<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (tree<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L660"></a><span class="ln"> 660</span>      pruneByName excludeName [] tree
<a id="L661"></a><span class="ln"> 661</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Expecto</span>.<span class="hljs-title">TestList</span> ([], <span class="hljs-title">Expecto</span>.<span class="hljs-title">FocusState</span>.<span class="hljs-title">Normal</span>))
<a id="L662"></a><span class="ln"> 662</span>  
<a id="L663"></a><span class="ln"> 663</span>    <span class="hljs-comment">/// Full names in `tree` that still carry the &quot;[Integration]&quot; tag — tests that</span>
<a id="L664"></a><span class="ln"> 664</span>    <span class="hljs-comment">/// bypassed the registry. The default runner refuses to run while any exist.</span>
<a id="L665"></a><span class="ln"> 665</span>    <span class="hljs-keyword">let</span> unregisteredTagged (tree<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">=</span>
<a id="L666"></a><span class="ln"> 666</span>      tree
<a id="L667"></a><span class="ln"> 667</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>.toTestCodeList
<a id="L668"></a><span class="ln"> 668</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> flat <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;/&quot;</span> flat.name)
<a id="L669"></a><span class="ln"> 669</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> name <span class="hljs-symbol">-&gt;</span> name.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;[Integration]&quot;</span>)
<a id="L670"></a><span class="ln"> 670</span>  
<a id="L671"></a><span class="ln"> 671</span>    <span class="hljs-comment">/// Every distinct `Dedicated` entry point currently registered (in</span>
<a id="L672"></a><span class="ln"> 672</span>    <span class="hljs-comment">/// registration order).</span>
<a id="L673"></a><span class="ln"> 673</span>    <span class="hljs-keyword">let</span> dedicatedEntryPoints () <span class="hljs-symbol">=</span>
<a id="L674"></a><span class="ln"> 674</span>      registered ()
<a id="L675"></a><span class="ln"> 675</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (runner, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> runner <span class="hljs-keyword">with</span> <span class="hljs-title">Dedicated</span> ep <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> ep <span class="hljs-symbol">|</span> <span class="hljs-title">Host</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L676"></a><span class="ln"> 676</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct
<a id="L677"></a><span class="ln"> 677</span>  
<a id="L678"></a><span class="ln"> 678</span>    <span class="hljs-comment">/// A `Dedicated` payload that names a real, single-token CLI flag (e.g.</span>
<a id="L679"></a><span class="ln"> 679</span>    <span class="hljs-comment">/// &quot;--integration-hr&quot;) rather than a documented on-demand suite whose</span>
<a id="L680"></a><span class="ln"> 680</span>    <span class="hljs-comment">/// payload is a human-readable note (e.g. VscodeExtensionTests.fs&#39;s</span>
<a id="L681"></a><span class="ln"> 681</span>    <span class="hljs-comment">/// &quot;--all (on demand: VS Code + a daemon already running on 37749)&quot;).</span>
<a id="L682"></a><span class="ln"> 682</span>    <span class="hljs-comment">/// Only bare-flag entry points are expected to have a Program.fs dispatch</span>
<a id="L683"></a><span class="ln"> 683</span>    <span class="hljs-comment">/// branch; an on-demand suite is intentionally reached only via --all,</span>
<a id="L684"></a><span class="ln"> 684</span>    <span class="hljs-comment">/// which runs the whole discovered assembly unfiltered.</span>
<a id="L685"></a><span class="ln"> 685</span>    <span class="hljs-keyword">let</span> isBareFlagEntryPoint (entryPoint<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L686"></a><span class="ln"> 686</span>      entryPoint.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;--&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (entryPoint.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot; &quot;</span>)
<a id="L687"></a><span class="ln"> 687</span>  
<a id="L688"></a><span class="ln"> 688</span>    <span class="hljs-comment">/// Bare-flag `Dedicated` entry points with no matching dispatch branch in</span>
<a id="L689"></a><span class="ln"> 689</span>    <span class="hljs-comment">/// `knownEntryPoints` — the same fail-closed discipline `unregisteredTagged`</span>
<a id="L690"></a><span class="ln"> 690</span>    <span class="hljs-comment">/// already applies in the other direction (a suite that bypassed the</span>
<a id="L691"></a><span class="ln"> 691</span>    <span class="hljs-comment">/// registry). Without this, a suite registered as</span>
<a id="L692"></a><span class="ln"> 692</span>    <span class="hljs-comment">/// `Integration.Dedicated &quot;--some-flag&quot;` but never given a Program.fs</span>
<a id="L693"></a><span class="ln"> 693</span>    <span class="hljs-comment">/// dispatch branch would run NOWHERE — not in CI, not locally — while</span>
<a id="L694"></a><span class="ln"> 694</span>    <span class="hljs-comment">/// looking wired from the test file&#39;s own header comment (the exact dark-</span>
<a id="L695"></a><span class="ln"> 695</span>    <span class="hljs-comment">/// gate class documented in outcome-gate-sweep.md &#167;2.2/Fact 2).</span>
<a id="L696"></a><span class="ln"> 696</span>    <span class="hljs-keyword">let</span> unwiredDedicated (knownEntryPoints<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L697"></a><span class="ln"> 697</span>      dedicatedEntryPoints ()
<a id="L698"></a><span class="ln"> 698</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter isBareFlagEntryPoint
<a id="L699"></a><span class="ln"> 699</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> ep <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">List</span>.contains ep knownEntryPoints))
<a id="L700"></a><span class="ln"> 700</span>  
<a id="L701"></a><span class="ln"> 701</span>    <span class="hljs-comment">/// The tiers of the two `run_app` hot-reload latency series. Each starts the daemon it measures and reads nothing the</span>
<a id="L702"></a><span class="ln"> 702</span>    <span class="hljs-comment">/// `--integration-hr` runner set up, so each is a tier of its own: the 20-save restart journey is the longest case in</span>
<a id="L703"></a><span class="ln"> 703</span>    <span class="hljs-comment">/// the gate, and behind the runner&#39;s journeys it set the wall of the whole hr tier.</span>
<a id="L704"></a><span class="ln"> 704</span>    <span class="hljs-keyword">let</span> hrRestartEntryPoint <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--integration-hr-restart&quot;</span>
<a id="L705"></a><span class="ln"> 705</span>    <span class="hljs-keyword">let</span> hrDeltaEntryPoint <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--integration-hr-delta&quot;</span>
<a id="L706"></a><span class="ln"> 706</span>  
<a id="L707"></a><span class="ln"> 707</span>    <span class="hljs-comment">/// The tier of the patched-save growth series (PERF-1): 150 patched saves on one session, read as three windows</span>
<a id="L708"></a><span class="ln"> 708</span>    <span class="hljs-comment">/// to see whether a save gets slower as the session ages. It needs the HR runner&#39;s daemon and fixture, so it has</span>
<a id="L709"></a><span class="ln"> 709</span>    <span class="hljs-comment">/// the runner&#39;s setup (minus the journeys and the net10 copy) and a tier of its own: 150 saves behind the</span>
<a id="L710"></a><span class="ln"> 710</span>    <span class="hljs-comment">/// journeys would set the wall of `--integration-hr`, and the series is only a measurement if nothing else has</span>
<a id="L711"></a><span class="ln"> 711</span>    <span class="hljs-comment">/// aged or loaded its session.</span>
<a id="L712"></a><span class="ln"> 712</span>    <span class="hljs-keyword">let</span> hrGrowthEntryPoint <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--integration-hr-growth&quot;</span>
<a id="L713"></a><span class="ln"> 713</span>  
<a id="L714"></a><span class="ln"> 714</span>    <span class="hljs-comment">/// The `Dedicated` entry points Program.fs has a dispatch branch for. ONE</span>
<a id="L715"></a><span class="ln"> 715</span>    <span class="hljs-comment">/// list, read by Program.fs&#39;s fail-closed `unwiredDedicated` check and by the</span>
<a id="L716"></a><span class="ln"> 716</span>    <span class="hljs-comment">/// &quot;every tier is invoked by CI&quot; structural test — so &quot;dispatched&quot; and</span>
<a id="L717"></a><span class="ln"> 717</span>    <span class="hljs-comment">/// &quot;invoked&quot; are checked against the same set rather than two hand copies.</span>
<a id="L718"></a><span class="ln"> 718</span>    <span class="hljs-keyword">let</span> dispatchedEntryPoints <span class="hljs-symbol">=</span>
<a id="L719"></a><span class="ln"> 719</span>      [ <span class="hljs-string">&quot;--integration-browser&quot;</span>; <span class="hljs-string">&quot;--integration-hr&quot;</span>; <span class="hljs-string">&quot;--integration-lt&quot;</span>; <span class="hljs-string">&quot;--integration-disconnect&quot;</span>
<a id="L720"></a><span class="ln"> 720</span>        hrRestartEntryPoint; hrDeltaEntryPoint; hrGrowthEntryPoint ]
<a id="L721"></a><span class="ln"> 721</span>  
<a id="L722"></a><span class="ln"> 722</span>    <span class="hljs-comment">/// The tree a plain default run (`--summary`, no `--all`/`--integration`)</span>
<a id="L723"></a><span class="ln"> 723</span>    <span class="hljs-comment">/// actually executes: every [&lt;Tests&gt;] value in this assembly, minus the</span>
<a id="L724"></a><span class="ln"> 724</span>    <span class="hljs-comment">/// registered Integration suites and the [Benchmark]-tagged wall-clock perf</span>
<a id="L725"></a><span class="ln"> 725</span>    <span class="hljs-comment">/// tests excluded from the fast default run (roast-5 &#167;12). Program.fs&#39;s</span>
<a id="L726"></a><span class="ln"> 726</span>    <span class="hljs-comment">/// default runner and TestCountBadge&#39;s README stamp both call this ONE</span>
<a id="L727"></a><span class="ln"> 727</span>    <span class="hljs-comment">/// function so the &quot;how many tests actually ran&quot; count and the &quot;how many</span>
<a id="L728"></a><span class="ln"> 728</span>    <span class="hljs-comment">/// tests does the badge claim&quot; count can never drift apart — previously the</span>
<a id="L729"></a><span class="ln"> 729</span>    <span class="hljs-comment">/// badge counted the whole assembly (including suites the default run never</span>
<a id="L730"></a><span class="ln"> 730</span>    <span class="hljs-comment">/// executes), which is why the badge, the auto-stamp and the real run</span>
<a id="L731"></a><span class="ln"> 731</span>    <span class="hljs-comment">/// reported three different numbers.</span>
<a id="L732"></a><span class="ln"> 732</span>    <span class="hljs-keyword">let</span> defaultSuite () <span class="hljs-symbol">=</span>
<a id="L733"></a><span class="ln"> 733</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Impl</span>.testFromThisAssembly ()
<a id="L734"></a><span class="ln"> 734</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testList <span class="hljs-string">&quot;empty&quot;</span> [])
<a id="L735"></a><span class="ln"> 735</span>      <span class="hljs-symbol">|&gt;</span> excludeRegistered
<a id="L736"></a><span class="ln"> 736</span>      <span class="hljs-symbol">|&gt;</span> excludeByName (<span class="hljs-keyword">fun</span> full <span class="hljs-symbol">-&gt;</span> full.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;[Benchmark]&quot;</span>)
<a id="L737"></a><span class="ln"> 737</span>  
<a id="L738"></a><span class="ln"> 738</span>  <span class="hljs-comment">/// Structural registry of RATCHETS: the tests that count or scan the repo&#39;s own</span>
<a id="L739"></a><span class="ln"> 739</span>  <span class="hljs-comment">/// files to hold a number that only goes down or a rule that must hold (line and</span>
<a id="L740"></a><span class="ln"> 740</span>  <span class="hljs-comment">/// blocking-call budgets, literal counts, a generated page that must match its</span>
<a id="L741"></a><span class="ln"> 741</span>  <span class="hljs-comment">/// generator, the CI wiring). They are pure in-process reads, so they take</span>
<a id="L742"></a><span class="ln"> 742</span>  <span class="hljs-comment">/// seconds, and `--ratchets` runs them ALONE, right after the build, so a red one</span>
<a id="L743"></a><span class="ln"> 743</span>  <span class="hljs-comment">/// stops the release gate in minutes instead of twenty minutes in.</span>
<a id="L744"></a><span class="ln"> 744</span>  <span class="hljs-comment">///</span>
<a id="L745"></a><span class="ln"> 745</span>  <span class="hljs-comment">/// Same mechanism as `Integration`, for the same reason: a lane picked by a name</span>
<a id="L746"></a><span class="ln"> 746</span>  <span class="hljs-comment">/// filter drops a ratchet silently when its name is mistyped, and a filter that</span>
<a id="L747"></a><span class="ln"> 747</span>  <span class="hljs-comment">/// matches nothing exits 0. Here every ratchet is registered by the IDENTITY of</span>
<a id="L748"></a><span class="ln"> 748</span>  <span class="hljs-comment">/// its test body, the lane is &quot;the default tree, kept to those bodies&quot;, and</span>
<a id="L749"></a><span class="ln"> 749</span>  <span class="hljs-comment">/// `--ratchets` runs through TrustSignal.run, so zero registered or zero ran is</span>
<a id="L750"></a><span class="ln"> 750</span>  <span class="hljs-comment">/// NothingRan (exit 3). A ratchet stays in the default suite too (the ledger needs</span>
<a id="L751"></a><span class="ln"> 751</span>  <span class="hljs-comment">/// registered = ran there); the lane is a second, faster way to run the same bodies.</span>
<a id="L752"></a><span class="ln"> 752</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Ratchet</span> <span class="hljs-symbol">=</span>
<a id="L753"></a><span class="ln"> 753</span>    <span class="hljs-comment">/// Why a ratchet exists, so a reader can judge whether it earns its place.</span>
<a id="L754"></a><span class="ln"> 754</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Class</span> <span class="hljs-symbol">=</span>
<a id="L755"></a><span class="ln"> 755</span>      <span class="hljs-comment">/// Prevents a bug class (a blocking call, a port reservation, a duplicated</span>
<a id="L756"></a><span class="ln"> 756</span>      <span class="hljs-comment">/// decision, a stale generated page, a dark CI gate).</span>
<a id="L757"></a><span class="ln"> 757</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Invariant</span>
<a id="L758"></a><span class="ln"> 758</span>      <span class="hljs-comment">/// Counts lines or members as a stand-in for design quality.</span>
<a id="L759"></a><span class="ln"> 759</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SizeProxy</span>
<a id="L760"></a><span class="ln"> 760</span>  
<a id="L761"></a><span class="ln"> 761</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Class</span> <span class="hljs-symbol">=</span>
<a id="L762"></a><span class="ln"> 762</span>      <span class="hljs-keyword">let</span> name (c<span class="hljs-symbol">:</span> <span class="hljs-title">Class</span>) <span class="hljs-symbol">=</span>
<a id="L763"></a><span class="ln"> 763</span>        <span class="hljs-keyword">match</span> c <span class="hljs-keyword">with</span>
<a id="L764"></a><span class="ln"> 764</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Invariant&quot;</span>
<a id="L765"></a><span class="ln"> 765</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SizeProxy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SizeProxy&quot;</span>
<a id="L766"></a><span class="ln"> 766</span>  
<a id="L767"></a><span class="ln"> 767</span>    <span class="hljs-comment">/// The tier flag: `dotnet SageFs.Tests.dll --ratchets`.</span>
<a id="L768"></a><span class="ln"> 768</span>    <span class="hljs-keyword">let</span> entryPoint <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--ratchets&quot;</span>
<a id="L769"></a><span class="ln"> 769</span>  
<a id="L770"></a><span class="ln"> 770</span>    <span class="hljs-comment">/// The one place that says which classes the lane runs. Delete a case here and</span>
<a id="L771"></a><span class="ln"> 771</span>    <span class="hljs-comment">/// that class leaves the lane (it still runs in the default suite); delete a</span>
<a id="L772"></a><span class="ln"> 772</span>    <span class="hljs-comment">/// `register` line and that ratchet leaves both.</span>
<a id="L773"></a><span class="ln"> 773</span>    <span class="hljs-keyword">let</span> laneClasses <span class="hljs-symbol">=</span> [ <span class="hljs-title">Invariant</span>; <span class="hljs-title">SizeProxy</span> ]
<a id="L774"></a><span class="ln"> 774</span>  
<a id="L775"></a><span class="ln"> 775</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> registry <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">List</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Class</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span><span class="hljs-symbol">&gt;</span>()
<a id="L776"></a><span class="ln"> 776</span>  
<a id="L777"></a><span class="ln"> 777</span>    <span class="hljs-comment">/// Register an existing test (list or case) as a ratchet of the given class.</span>
<a id="L778"></a><span class="ln"> 778</span>    <span class="hljs-keyword">let</span> register (cls<span class="hljs-symbol">:</span> <span class="hljs-title">Class</span>) (test<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L779"></a><span class="ln"> 779</span>      lock registry (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> registry.<span class="hljs-title">Add</span>((cls, test)))
<a id="L780"></a><span class="ln"> 780</span>      test
<a id="L781"></a><span class="ln"> 781</span>  
<a id="L782"></a><span class="ln"> 782</span>    <span class="hljs-comment">/// A ratchet that is one test case inside an otherwise-unit list.</span>
<a id="L783"></a><span class="ln"> 783</span>    <span class="hljs-keyword">let</span> case (cls<span class="hljs-symbol">:</span> <span class="hljs-title">Class</span>) (name<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L784"></a><span class="ln"> 784</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testCase name body <span class="hljs-symbol">|&gt;</span> register cls
<a id="L785"></a><span class="ln"> 785</span>  
<a id="L786"></a><span class="ln"> 786</span>    <span class="hljs-comment">/// Every registered ratchet with its class, in registration order.</span>
<a id="L787"></a><span class="ln"> 787</span>    <span class="hljs-keyword">let</span> registered () <span class="hljs-symbol">:</span> (<span class="hljs-title">Class</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) list <span class="hljs-symbol">=</span>
<a id="L788"></a><span class="ln"> 788</span>      <span class="hljs-title">Integration</span>.ensureDiscovered ()
<a id="L789"></a><span class="ln"> 789</span>      lock registry (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.ofSeq registry)
<a id="L790"></a><span class="ln"> 790</span>  
<a id="L791"></a><span class="ln"> 791</span>    <span class="hljs-comment">/// The ratchets the lane runs (their class is in `laneClasses`).</span>
<a id="L792"></a><span class="ln"> 792</span>    <span class="hljs-keyword">let</span> laneTests () <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list <span class="hljs-symbol">=</span>
<a id="L793"></a><span class="ln"> 793</span>      registered ()
<a id="L794"></a><span class="ln"> 794</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (cls, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.contains cls laneClasses)
<a id="L795"></a><span class="ln"> 795</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map snd
<a id="L796"></a><span class="ln"> 796</span>  
<a id="L797"></a><span class="ln"> 797</span>    <span class="hljs-comment">/// Keep, in `tree`, only the tests whose bodies are in `selected`. Matching is</span>
<a id="L798"></a><span class="ln"> 798</span>    <span class="hljs-comment">/// by reference on the test-body objects, never on names. Pure.</span>
<a id="L799"></a><span class="ln"> 799</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">select</span> (selected<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> list) (tree<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L800"></a><span class="ln"> 800</span>      <span class="hljs-keyword">let</span> bodies <span class="hljs-symbol">=</span> <span class="hljs-title">Integration</span>.bodiesOf selected
<a id="L801"></a><span class="ln"> 801</span>      <span class="hljs-title">Integration</span>.filterLeaves (<span class="hljs-keyword">fun</span> code <span class="hljs-symbol">-&gt;</span> bodies.<span class="hljs-title">Contains</span>(box code)) tree
<a id="L802"></a><span class="ln"> 802</span>  
<a id="L803"></a><span class="ln"> 803</span>    <span class="hljs-comment">/// The tree `--ratchets` runs: every [&lt;Tests&gt;] value in this assembly, kept to</span>
<a id="L804"></a><span class="ln"> 804</span>    <span class="hljs-comment">/// the lane&#39;s ratchets.</span>
<a id="L805"></a><span class="ln"> 805</span>    <span class="hljs-keyword">let</span> laneSuite () <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">=</span>
<a id="L806"></a><span class="ln"> 806</span>      <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span> laneTests ()
<a id="L807"></a><span class="ln"> 807</span>      <span class="hljs-title">Expecto</span>.<span class="hljs-title">Impl</span>.testFromThisAssembly ()
<a id="L808"></a><span class="ln"> 808</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.testList <span class="hljs-string">&quot;empty&quot;</span> [])
<a id="L809"></a><span class="ln"> 809</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">select</span> tests
<a id="L810"></a><span class="ln"> 810</span>  
<a id="L811"></a><span class="ln"> 811</span>    <span class="hljs-comment">/// A budget table a ratchet enforces, kept as data so `--ratchets --tighten`</span>
<a id="L812"></a><span class="ln"> 812</span>    <span class="hljs-comment">/// can lower it. `SourceFile` is repo-relative; the entries are the literals</span>
<a id="L813"></a><span class="ln"> 813</span>    <span class="hljs-comment">/// `&quot;&lt;key&gt;&quot;, &lt;number&gt;` in that file; `Actual` is the live count per key (a key</span>
<a id="L814"></a><span class="ln"> 814</span>    <span class="hljs-comment">/// it does not list counts 0).</span>
<a id="L815"></a><span class="ln"> 815</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Table</span> <span class="hljs-symbol">=</span>
<a id="L816"></a><span class="ln"> 816</span>      { <span class="hljs-title">Name</span><span class="hljs-symbol">:</span> string
<a id="L817"></a><span class="ln"> 817</span>        <span class="hljs-title">SourceFile</span><span class="hljs-symbol">:</span> string
<a id="L818"></a><span class="ln"> 818</span>        <span class="hljs-title">Budgets</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> int) list
<a id="L819"></a><span class="ln"> 819</span>        <span class="hljs-title">Actual</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> (string <span class="hljs-symbol">*</span> int) list }
<a id="L820"></a><span class="ln"> 820</span>  
<a id="L821"></a><span class="ln"> 821</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tableRegistry <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">List</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Table</span><span class="hljs-symbol">&gt;</span>()
<a id="L822"></a><span class="ln"> 822</span>  
<a id="L823"></a><span class="ln"> 823</span>    <span class="hljs-comment">/// Register a budget table (returns it, so a ratchet file keeps using it).</span>
<a id="L824"></a><span class="ln"> 824</span>    <span class="hljs-keyword">let</span> table (t<span class="hljs-symbol">:</span> <span class="hljs-title">Table</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Table</span> <span class="hljs-symbol">=</span>
<a id="L825"></a><span class="ln"> 825</span>      lock tableRegistry (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> tableRegistry.<span class="hljs-title">Add</span> t)
<a id="L826"></a><span class="ln"> 826</span>      t
<a id="L827"></a><span class="ln"> 827</span>  
<a id="L828"></a><span class="ln"> 828</span>    <span class="hljs-keyword">let</span> tables () <span class="hljs-symbol">:</span> <span class="hljs-title">Table</span> list <span class="hljs-symbol">=</span>
<a id="L829"></a><span class="ln"> 829</span>      <span class="hljs-title">Integration</span>.ensureDiscovered ()
<a id="L830"></a><span class="ln"> 830</span>      lock tableRegistry (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.ofSeq tableRegistry)
<a id="L831"></a><span class="ln"> 831</span>  
<a id="L832"></a><span class="ln"> 832</span>    <span class="hljs-comment">/// One budget lowered to its current count.</span>
<a id="L833"></a><span class="ln"> 833</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Change</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Table</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Key</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">From</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">To</span><span class="hljs-symbol">:</span> int }
<a id="L834"></a><span class="ln"> 834</span>  
<a id="L835"></a><span class="ln"> 835</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Tighten</span> <span class="hljs-symbol">=</span>
<a id="L836"></a><span class="ln"> 836</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> literal (key<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L837"></a><span class="ln"> 837</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>(<span class="hljs-string">&quot;\&quot;&quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>.<span class="hljs-title">Escape</span> key <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\&quot;(\\s*,\\s*)([0-9]+)&quot;</span>)
<a id="L838"></a><span class="ln"> 838</span>  
<a id="L839"></a><span class="ln"> 839</span>      <span class="hljs-comment">/// The keys over their budget: a tighten never touches these.</span>
<a id="L840"></a><span class="ln"> 840</span>      <span class="hljs-keyword">let</span> overBudget (table<span class="hljs-symbol">:</span> <span class="hljs-title">Table</span>) (actual<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> int <span class="hljs-symbol">*</span> int) list <span class="hljs-symbol">=</span>
<a id="L841"></a><span class="ln"> 841</span>        table.<span class="hljs-title">Budgets</span>
<a id="L842"></a><span class="ln"> 842</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (key, budget) <span class="hljs-symbol">-&gt;</span>
<a id="L843"></a><span class="ln"> 843</span>          <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> actual <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind key <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L844"></a><span class="ln"> 844</span>          <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&gt;</span> budget <span class="hljs-keyword">with</span>
<a id="L845"></a><span class="ln"> 845</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (key, count, budget)
<a id="L846"></a><span class="ln"> 846</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L847"></a><span class="ln"> 847</span>  
<a id="L848"></a><span class="ln"> 848</span>      <span class="hljs-comment">/// Rewrite `text` so each budget that is above its current count equals it.</span>
<a id="L849"></a><span class="ln"> 849</span>      <span class="hljs-comment">/// Never raises a budget. Every rewrite must match exactly one literal that</span>
<a id="L850"></a><span class="ln"> 850</span>      <span class="hljs-comment">/// still holds the number the table loaded, otherwise the whole call is an</span>
<a id="L851"></a><span class="ln"> 851</span>      <span class="hljs-comment">/// Error naming the key (a quiet no-op reads like success, so there is none).</span>
<a id="L852"></a><span class="ln"> 852</span>      <span class="hljs-keyword">let</span> apply (table<span class="hljs-symbol">:</span> <span class="hljs-title">Table</span>) (actual<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span>) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string <span class="hljs-symbol">*</span> <span class="hljs-title">Change</span> list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L853"></a><span class="ln"> 853</span>        table.<span class="hljs-title">Budgets</span>
<a id="L854"></a><span class="ln"> 854</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> state (key, budget) <span class="hljs-symbol">-&gt;</span>
<a id="L855"></a><span class="ln"> 855</span>          <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L856"></a><span class="ln"> 856</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> state
<a id="L857"></a><span class="ln"> 857</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (current, changes) <span class="hljs-symbol">-&gt;</span>
<a id="L858"></a><span class="ln"> 858</span>            <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> actual <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind key <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L859"></a><span class="ln"> 859</span>            <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&lt;</span> budget <span class="hljs-keyword">with</span>
<a id="L860"></a><span class="ln"> 860</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> state
<a id="L861"></a><span class="ln"> 861</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L862"></a><span class="ln"> 862</span>              <span class="hljs-keyword">let</span> pattern <span class="hljs-symbol">=</span> literal key
<a id="L863"></a><span class="ln"> 863</span>              <span class="hljs-keyword">match</span> pattern.<span class="hljs-title">Matches</span> current <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList <span class="hljs-keyword">with</span>
<a id="L864"></a><span class="ln"> 864</span>              <span class="hljs-symbol">|</span> [ m ] <span class="hljs-keyword">when</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Value</span> <span class="hljs-symbol">=</span> string budget <span class="hljs-symbol">-&gt;</span>
<a id="L865"></a><span class="ln"> 865</span>                <span class="hljs-keyword">let</span> rewritten <span class="hljs-symbol">=</span>
<a id="L866"></a><span class="ln"> 866</span>                  current.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Index</span>) <span class="hljs-symbol">+</span> string count <span class="hljs-symbol">+</span> current.<span class="hljs-title">Substring</span>(m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Index</span> <span class="hljs-symbol">+</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Length</span>)
<a id="L867"></a><span class="ln"> 867</span>                <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (rewritten, changes <span class="hljs-symbol">@</span> [ { <span class="hljs-title">Table</span> <span class="hljs-symbol">=</span> table.<span class="hljs-title">Name</span>; <span class="hljs-title">Key</span> <span class="hljs-symbol">=</span> key; <span class="hljs-title">From</span> <span class="hljs-symbol">=</span> budget; <span class="hljs-title">To</span> <span class="hljs-symbol">=</span> count } ])
<a id="L868"></a><span class="ln"> 868</span>              <span class="hljs-symbol">|</span> [ m ] <span class="hljs-symbol">-&gt;</span>
<a id="L869"></a><span class="ln"> 869</span>                <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;%s: the literal for \&quot;%s\&quot; in %s says %s but the loaded table says %d (rebuild, then tighten)&quot;</span> table.<span class="hljs-title">Name</span> key table.<span class="hljs-title">SourceFile</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Value</span> budget)
<a id="L870"></a><span class="ln"> 870</span>              <span class="hljs-symbol">|</span> found <span class="hljs-symbol">-&gt;</span>
<a id="L871"></a><span class="ln"> 871</span>                <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;%s: expected exactly one \&quot;%s\&quot;, &lt;n&gt; literal in %s, found %d&quot;</span> table.<span class="hljs-title">Name</span> key table.<span class="hljs-title">SourceFile</span> found.<span class="hljs-title">Length</span>))
<a id="L872"></a><span class="ln"> 872</span>          (<span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (text, []) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string <span class="hljs-symbol">*</span> <span class="hljs-title">Change</span> list, string<span class="hljs-symbol">&gt;</span>)
<a id="L873"></a><span class="ln"> 873</span>  
<a id="L874"></a><span class="ln"> 874</span>      <span class="hljs-comment">/// Tighten every table through `read` and `write` (repo-relative paths), so a</span>
<a id="L875"></a><span class="ln"> 875</span>      <span class="hljs-comment">/// test can run it against a fake tree. Returns what changed and what was left alone.</span>
<a id="L876"></a><span class="ln"> 876</span>      <span class="hljs-keyword">let</span> run
<a id="L877"></a><span class="ln"> 877</span>        (read<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string)
<a id="L878"></a><span class="ln"> 878</span>        (write<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L879"></a><span class="ln"> 879</span>        (tables<span class="hljs-symbol">:</span> <span class="hljs-title">Table</span> list)
<a id="L880"></a><span class="ln"> 880</span>        <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Change</span> list <span class="hljs-symbol">*</span> (string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> int <span class="hljs-symbol">*</span> int) list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L881"></a><span class="ln"> 881</span>        tables
<a id="L882"></a><span class="ln"> 882</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> state (table<span class="hljs-symbol">:</span> <span class="hljs-title">Table</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L883"></a><span class="ln"> 883</span>          <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L884"></a><span class="ln"> 884</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> state
<a id="L885"></a><span class="ln"> 885</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (changes, over) <span class="hljs-symbol">-&gt;</span>
<a id="L886"></a><span class="ln"> 886</span>            <span class="hljs-keyword">let</span> actual <span class="hljs-symbol">=</span> table.<span class="hljs-title">Actual</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L887"></a><span class="ln"> 887</span>            <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> read table.<span class="hljs-title">SourceFile</span>
<a id="L888"></a><span class="ln"> 888</span>            <span class="hljs-keyword">match</span> apply table actual before <span class="hljs-keyword">with</span>
<a id="L889"></a><span class="ln"> 889</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> reason
<a id="L890"></a><span class="ln"> 890</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (after, made) <span class="hljs-symbol">-&gt;</span>
<a id="L891"></a><span class="ln"> 891</span>              <span class="hljs-keyword">match</span> after <span class="hljs-symbol">=</span> before <span class="hljs-keyword">with</span>
<a id="L892"></a><span class="ln"> 892</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L893"></a><span class="ln"> 893</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> write table.<span class="hljs-title">SourceFile</span> after
<a id="L894"></a><span class="ln"> 894</span>              <span class="hljs-keyword">let</span> leftOver <span class="hljs-symbol">=</span> overBudget table actual <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (key, count, budget) <span class="hljs-symbol">-&gt;</span> table.<span class="hljs-title">Name</span>, key, count, budget)
<a id="L895"></a><span class="ln"> 895</span>              <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (changes <span class="hljs-symbol">@</span> made, over <span class="hljs-symbol">@</span> leftOver))
<a id="L896"></a><span class="ln"> 896</span>          (<span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> ([], []) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Change</span> list <span class="hljs-symbol">*</span> (string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> int <span class="hljs-symbol">*</span> int) list, string<span class="hljs-symbol">&gt;</span>)
<a id="L897"></a><span class="ln"> 897</span>  
<a id="L898"></a><span class="ln"> 898</span>  <span class="hljs-comment">/// One trust signal for every test tier (default, host, each dedicated entry</span>
<a id="L899"></a><span class="ln"> 899</span>  <span class="hljs-comment">/// point, mutation).</span>
<a id="L900"></a><span class="ln"> 900</span>  <span class="hljs-comment">///</span>
<a id="L901"></a><span class="ln"> 901</span>  <span class="hljs-comment">/// An exit code alone has repeatedly hidden the thing that mattered:</span>
<a id="L902"></a><span class="ln"> 902</span>  <span class="hljs-comment">///  - a filter that matches nothing exits 0 having run nothing (AGENTS.md);</span>
<a id="L903"></a><span class="ln"> 903</span>  <span class="hljs-comment">///  - a runner can execute a different list than the one its suites registered;</span>
<a id="L904"></a><span class="ln"> 904</span>  <span class="hljs-comment">///  - a runner can die in setup before any test ran, which the pipeline then</span>
<a id="L905"></a><span class="ln"> 905</span>  <span class="hljs-comment">///    reads as &quot;that stage failed&quot; while every later stage never ran at all.</span>
<a id="L906"></a><span class="ln"> 906</span>  <span class="hljs-comment">/// So every tier runs through `run`, which captures Expecto&#39;s own summary,</span>
<a id="L907"></a><span class="ln"> 907</span>  <span class="hljs-comment">/// compares what RAN against what was REGISTERED, prints one `TRUST` line and</span>
<a id="L908"></a><span class="ln"> 908</span>  <span class="hljs-comment">/// appends one JSON row to the ledger named by SAGEFS_TRUST_LEDGER. The CI</span>
<a id="L909"></a><span class="ln"> 909</span>  <span class="hljs-comment">/// pipeline&#39;s final stage renders that ledger as one table and fails on any</span>
<a id="L910"></a><span class="ln"> 910</span>  <span class="hljs-comment">/// row that is not Trusted — or on any tier that wrote no row.</span>
<a id="L911"></a><span class="ln"> 911</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TrustSignal</span> <span class="hljs-symbol">=</span>
<a id="L912"></a><span class="ln"> 912</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Tally</span> <span class="hljs-symbol">=</span>
<a id="L913"></a><span class="ln"> 913</span>      { <span class="hljs-title">Passed</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Failed</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Errored</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Ignored</span><span class="hljs-symbol">:</span> int }
<a id="L914"></a><span class="ln"> 914</span>      <span class="hljs-keyword">member</span> t.<span class="hljs-title">Ran</span> <span class="hljs-symbol">=</span> t.<span class="hljs-title">Passed</span> <span class="hljs-symbol">+</span> t.<span class="hljs-title">Failed</span> <span class="hljs-symbol">+</span> t.<span class="hljs-title">Errored</span> <span class="hljs-symbol">+</span> t.<span class="hljs-title">Ignored</span>
<a id="L915"></a><span class="ln"> 915</span>  
<a id="L916"></a><span class="ln"> 916</span>    <span class="hljs-comment">/// Whether the run was shaped to be an acceptance signal. A filter, a `--run`</span>
<a id="L917"></a><span class="ln"> 917</span>    <span class="hljs-comment">/// selection or a stress loop narrows or repeats the tree, so its count can</span>
<a id="L918"></a><span class="ln"> 918</span>    <span class="hljs-comment">/// never be compared against the registered set.</span>
<a id="L919"></a><span class="ln"> 919</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span>
<a id="L920"></a><span class="ln"> 920</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Acceptance</span>
<a id="L921"></a><span class="ln"> 921</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Narrowed</span>
<a id="L922"></a><span class="ln"> 922</span>  
<a id="L923"></a><span class="ln"> 923</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L924"></a><span class="ln"> 924</span>      <span class="hljs-comment">/// Unfiltered, everything registered ran, nothing failed.</span>
<a id="L925"></a><span class="ln"> 925</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Trusted</span>
<a id="L926"></a><span class="ln"> 926</span>      <span class="hljs-comment">/// Passed, but filtered — an inner-loop result, never an acceptance check.</span>
<a id="L927"></a><span class="ln"> 927</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NarrowedRun</span>
<a id="L928"></a><span class="ln"> 928</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestsFailed</span> <span class="hljs-keyword">of</span> failed<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> errored<span class="hljs-symbol">:</span> int
<a id="L929"></a><span class="ln"> 929</span>      <span class="hljs-comment">/// Zero tests executed. Expecto exits 0 for this; we do not.</span>
<a id="L930"></a><span class="ln"> 930</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NothingRan</span>
<a id="L931"></a><span class="ln"> 931</span>      <span class="hljs-comment">/// Unfiltered, yet the executed count differs from the registered count:</span>
<a id="L932"></a><span class="ln"> 932</span>      <span class="hljs-comment">/// the runner ran some other tree than the one its suites registered</span>
<a id="L933"></a><span class="ln"> 933</span>      <span class="hljs-comment">/// (or a focused test silently narrowed it).</span>
<a id="L934"></a><span class="ln"> 934</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CountMismatch</span> <span class="hljs-keyword">of</span> registered<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> ran<span class="hljs-symbol">:</span> int
<a id="L935"></a><span class="ln"> 935</span>      <span class="hljs-comment">/// Mutation tier only: the score meets its threshold, yet mutants</span>
<a id="L936"></a><span class="ln"> 936</span>      <span class="hljs-comment">/// survived. Not a failure (Program.fs explains why the bar, not every</span>
<a id="L937"></a><span class="ln"> 937</span>      <span class="hljs-comment">/// survivor, gates) — but reported as its own verdict so a green table</span>
<a id="L938"></a><span class="ln"> 938</span>      <span class="hljs-comment">/// can never hide surviving mutants.</span>
<a id="L939"></a><span class="ln"> 939</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SurvivorsUnderBar</span> <span class="hljs-keyword">of</span> survived<span class="hljs-symbol">:</span> int
<a id="L940"></a><span class="ln"> 940</span>  
<a id="L941"></a><span class="ln"> 941</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L942"></a><span class="ln"> 942</span>      <span class="hljs-keyword">let</span> name (v<span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span>) <span class="hljs-symbol">=</span>
<a id="L943"></a><span class="ln"> 943</span>        <span class="hljs-keyword">match</span> v <span class="hljs-keyword">with</span>
<a id="L944"></a><span class="ln"> 944</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Trusted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Trusted&quot;</span>
<a id="L945"></a><span class="ln"> 945</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NarrowedRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;NarrowedRun&quot;</span>
<a id="L946"></a><span class="ln"> 946</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TestsFailed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;TestsFailed&quot;</span>
<a id="L947"></a><span class="ln"> 947</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NothingRan</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;NothingRan&quot;</span>
<a id="L948"></a><span class="ln"> 948</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CountMismatch</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CountMismatch&quot;</span>
<a id="L949"></a><span class="ln"> 949</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SurvivorsUnderBar</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SurvivorsUnderBar&quot;</span>
<a id="L950"></a><span class="ln"> 950</span>  
<a id="L951"></a><span class="ln"> 951</span>      <span class="hljs-keyword">let</span> describe (v<span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span>) <span class="hljs-symbol">=</span>
<a id="L952"></a><span class="ln"> 952</span>        <span class="hljs-keyword">match</span> v <span class="hljs-keyword">with</span>
<a id="L953"></a><span class="ln"> 953</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Trusted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;every registered test ran and passed&quot;</span>
<a id="L954"></a><span class="ln"> 954</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NarrowedRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;passed, but filtered: not an acceptance signal&quot;</span>
<a id="L955"></a><span class="ln"> 955</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TestsFailed</span> (f, e) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d failed, %d errored&quot;</span> f e
<a id="L956"></a><span class="ln"> 956</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NothingRan</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;zero tests executed&quot;</span>
<a id="L957"></a><span class="ln"> 957</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CountMismatch</span> (r, n) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;registered %d but %d ran&quot;</span> r n
<a id="L958"></a><span class="ln"> 958</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SurvivorsUnderBar</span> n <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;score meets the threshold, but %d mutant(s) survived&quot;</span> n
<a id="L959"></a><span class="ln"> 959</span>  
<a id="L960"></a><span class="ln"> 960</span>      <span class="hljs-comment">/// Exit code for the verdict. `NothingRan` and `CountMismatch` get their</span>
<a id="L961"></a><span class="ln"> 961</span>      <span class="hljs-comment">/// own code (3) so they are never mistaken for Expecto&#39;s 1/2.</span>
<a id="L962"></a><span class="ln"> 962</span>      <span class="hljs-keyword">let</span> exitCode (expectoExit<span class="hljs-symbol">:</span> int) (v<span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span>) <span class="hljs-symbol">=</span>
<a id="L963"></a><span class="ln"> 963</span>        <span class="hljs-keyword">match</span> v <span class="hljs-keyword">with</span>
<a id="L964"></a><span class="ln"> 964</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Trusted</span> <span class="hljs-symbol">|</span> <span class="hljs-title">NarrowedRun</span> <span class="hljs-symbol">|</span> <span class="hljs-title">SurvivorsUnderBar</span> _ <span class="hljs-symbol">-&gt;</span> expectoExit
<a id="L965"></a><span class="ln"> 965</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TestsFailed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> expectoExit <span class="hljs-keyword">with</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span> <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> code
<a id="L966"></a><span class="ln"> 966</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NothingRan</span> <span class="hljs-symbol">|</span> <span class="hljs-title">CountMismatch</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">3</span>
<a id="L967"></a><span class="ln"> 967</span>  
<a id="L968"></a><span class="ln"> 968</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> narrowingFlags <span class="hljs-symbol">=</span>
<a id="L969"></a><span class="ln"> 969</span>      set [ <span class="hljs-string">&quot;--filter&quot;</span>; <span class="hljs-string">&quot;--filter-test-list&quot;</span>; <span class="hljs-string">&quot;--filter-test-case&quot;</span>; <span class="hljs-string">&quot;--run&quot;</span>; <span class="hljs-string">&quot;--stress&quot;</span> ]
<a id="L970"></a><span class="ln"> 970</span>  
<a id="L971"></a><span class="ln"> 971</span>    <span class="hljs-keyword">let</span> scopeOf (argv<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">=</span>
<a id="L972"></a><span class="ln"> 972</span>      <span class="hljs-keyword">match</span> argv <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists narrowingFlags.<span class="hljs-title">Contains</span> <span class="hljs-keyword">with</span>
<a id="L973"></a><span class="ln"> 973</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Narrowed</span>
<a id="L974"></a><span class="ln"> 974</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Acceptance</span>
<a id="L975"></a><span class="ln"> 975</span>  
<a id="L976"></a><span class="ln"> 976</span>    <span class="hljs-comment">/// Pure: the verdict for a run. A failure outranks everything; an empty run</span>
<a id="L977"></a><span class="ln"> 977</span>    <span class="hljs-comment">/// is never green, filtered or not; only an acceptance-shaped run can be</span>
<a id="L978"></a><span class="ln"> 978</span>    <span class="hljs-comment">/// Trusted, and only when it ran exactly what was registered.</span>
<a id="L979"></a><span class="ln"> 979</span>    <span class="hljs-keyword">let</span> judge (scope<span class="hljs-symbol">:</span> <span class="hljs-title">Scope</span>) (registered<span class="hljs-symbol">:</span> int) (tally<span class="hljs-symbol">:</span> <span class="hljs-title">Tally</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L980"></a><span class="ln"> 980</span>      <span class="hljs-keyword">match</span> tally <span class="hljs-keyword">with</span>
<a id="L981"></a><span class="ln"> 981</span>      <span class="hljs-symbol">|</span> t <span class="hljs-keyword">when</span> t.<span class="hljs-title">Failed</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> t.<span class="hljs-title">Errored</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestsFailed</span> (t.<span class="hljs-title">Failed</span>, t.<span class="hljs-title">Errored</span>)
<a id="L982"></a><span class="ln"> 982</span>      <span class="hljs-symbol">|</span> t <span class="hljs-keyword">when</span> t.<span class="hljs-title">Ran</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">NothingRan</span>
<a id="L983"></a><span class="ln"> 983</span>      <span class="hljs-symbol">|</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L984"></a><span class="ln"> 984</span>        <span class="hljs-keyword">match</span> scope <span class="hljs-keyword">with</span>
<a id="L985"></a><span class="ln"> 985</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Narrowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">NarrowedRun</span>
<a id="L986"></a><span class="ln"> 986</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Acceptance</span> <span class="hljs-keyword">when</span> t.<span class="hljs-title">Ran</span> <span class="hljs-symbol">&lt;&gt;</span> registered <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CountMismatch</span> (registered, t.<span class="hljs-title">Ran</span>)
<a id="L987"></a><span class="ln"> 987</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Acceptance</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Trusted</span>
<a id="L988"></a><span class="ln"> 988</span>  
<a id="L989"></a><span class="ln"> 989</span>    <span class="hljs-comment">/// One ledger row. Plain record so the JSON shape is the field list.</span>
<a id="L990"></a><span class="ln"> 990</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Row</span> <span class="hljs-symbol">=</span>
<a id="L991"></a><span class="ln"> 991</span>      { <span class="hljs-title">Tier</span><span class="hljs-symbol">:</span> string
<a id="L992"></a><span class="ln"> 992</span>        <span class="hljs-title">Registered</span><span class="hljs-symbol">:</span> int
<a id="L993"></a><span class="ln"> 993</span>        <span class="hljs-title">Ran</span><span class="hljs-symbol">:</span> int
<a id="L994"></a><span class="ln"> 994</span>        <span class="hljs-title">Passed</span><span class="hljs-symbol">:</span> int
<a id="L995"></a><span class="ln"> 995</span>        <span class="hljs-title">Failed</span><span class="hljs-symbol">:</span> int
<a id="L996"></a><span class="ln"> 996</span>        <span class="hljs-title">Errored</span><span class="hljs-symbol">:</span> int
<a id="L997"></a><span class="ln"> 997</span>        <span class="hljs-title">Ignored</span><span class="hljs-symbol">:</span> int
<a id="L998"></a><span class="ln"> 998</span>        <span class="hljs-comment">/// The ignored cases by full name, so the report can name what was skipped. Empty when none were, and absent</span>
<a id="L999"></a><span class="ln"> 999</span>        <span class="hljs-comment">/// from a row an older run wrote.</span>
<a id="L1000"></a><span class="ln">1000</span>        <span class="hljs-title">IgnoredNames</span><span class="hljs-symbol">:</span> string array
<a id="L1001"></a><span class="ln">1001</span>        <span class="hljs-title">Verdict</span><span class="hljs-symbol">:</span> string
<a id="L1002"></a><span class="ln">1002</span>        <span class="hljs-title">Detail</span><span class="hljs-symbol">:</span> string
<a id="L1003"></a><span class="ln">1003</span>        <span class="hljs-title">ExitCode</span><span class="hljs-symbol">:</span> int }
<a id="L1004"></a><span class="ln">1004</span>  
<a id="L1005"></a><span class="ln">1005</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">LedgerEnvironmentVariable</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_TRUST_LEDGER&quot;</span>
<a id="L1006"></a><span class="ln">1006</span>  
<a id="L1007"></a><span class="ln">1007</span>    <span class="hljs-comment">/// A file that gets EVERY case&#39;s seconds and full name, slowest first (tab separated), when this is set. The</span>
<a id="L1008"></a><span class="ln">1008</span>    <span class="hljs-comment">/// tier log prints only the slowest 15, which is not enough to choose what to speed up next.</span>
<a id="L1009"></a><span class="ln">1009</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">CaseTimingsEnvironmentVariable</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_CASE_TIMINGS_OUT&quot;</span>
<a id="L1010"></a><span class="ln">1010</span>  
<a id="L1011"></a><span class="ln">1011</span>    <span class="hljs-comment">/// Print the row and append it to the ledger (when one is configured).</span>
<a id="L1012"></a><span class="ln">1012</span>    <span class="hljs-keyword">let</span> record (row<span class="hljs-symbol">:</span> <span class="hljs-title">Row</span>) <span class="hljs-symbol">=</span>
<a id="L1013"></a><span class="ln">1013</span>      printfn <span class="hljs-string">&quot;TRUST tier=%s registered=%d ran=%d passed=%d failed=%d errored=%d ignored=%d verdict=%s (%s)&quot;</span>
<a id="L1014"></a><span class="ln">1014</span>        row.<span class="hljs-title">Tier</span> row.<span class="hljs-title">Registered</span> row.<span class="hljs-title">Ran</span> row.<span class="hljs-title">Passed</span> row.<span class="hljs-title">Failed</span> row.<span class="hljs-title">Errored</span> row.<span class="hljs-title">Ignored</span> row.<span class="hljs-title">Verdict</span> row.<span class="hljs-title">Detail</span>
<a id="L1015"></a><span class="ln">1015</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-title">LedgerEnvironmentVariable</span> <span class="hljs-keyword">with</span>
<a id="L1016"></a><span class="ln">1016</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1017"></a><span class="ln">1017</span>      <span class="hljs-symbol">|</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L1018"></a><span class="ln">1018</span>        <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonSerializer</span>.<span class="hljs-title">Serialize</span> row
<a id="L1019"></a><span class="ln">1019</span>        lock <span class="hljs-title">LedgerEnvironmentVariable</span> (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">AppendAllText</span>(path, line <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\n&quot;</span>))
<a id="L1020"></a><span class="ln">1020</span>  
<a id="L1021"></a><span class="ln">1021</span>    <span class="hljs-comment">/// The sentence in the ledger&#39;s Detail column. `Tally.Ran` counts an ignored case as having run, so a clean tier with</span>
<a id="L1022"></a><span class="ln">1022</span>    <span class="hljs-comment">/// ignored cases must not say &quot;every registered test ran and passed&quot;: it says how many were skipped.</span>
<a id="L1023"></a><span class="ln">1023</span>    <span class="hljs-keyword">let</span> detailOf (verdict<span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span>) (tally<span class="hljs-symbol">:</span> <span class="hljs-title">Tally</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1024"></a><span class="ln">1024</span>      <span class="hljs-keyword">match</span> verdict, tally.<span class="hljs-title">Ignored</span> <span class="hljs-keyword">with</span>
<a id="L1025"></a><span class="ln">1025</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Trusted</span>, ignored <span class="hljs-keyword">when</span> ignored <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1026"></a><span class="ln">1026</span>        sprintf <span class="hljs-string">&quot;every registered test ran: %d passed, %d ignored (skipped, so not passed; named in the ignored section)&quot;</span> tally.<span class="hljs-title">Passed</span> ignored
<a id="L1027"></a><span class="ln">1027</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.describe verdict
<a id="L1028"></a><span class="ln">1028</span>  
<a id="L1029"></a><span class="ln">1029</span>    <span class="hljs-comment">/// The full name of an ignored case, dot-joined the way Expecto prints a failure and `--filter` reads it.</span>
<a id="L1030"></a><span class="ln">1030</span>    <span class="hljs-keyword">let</span> ignoredName (hierarchy<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;.&quot;</span> hierarchy
<a id="L1031"></a><span class="ln">1031</span>  
<a id="L1032"></a><span class="ln">1032</span>    <span class="hljs-comment">/// Why an ignored case skipped itself, in its own words.</span>
<a id="L1033"></a><span class="ln">1033</span>    <span class="hljs-keyword">let</span> ignoredReason (summary<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Impl</span>.<span class="hljs-title">TestSummary</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1034"></a><span class="ln">1034</span>      <span class="hljs-keyword">match</span> summary.result <span class="hljs-keyword">with</span>
<a id="L1035"></a><span class="ln">1035</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Impl</span>.<span class="hljs-title">TestResult</span>.<span class="hljs-title">Ignored</span> reason <span class="hljs-symbol">-&gt;</span> reason
<a id="L1036"></a><span class="ln">1036</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%A&quot;</span> other
<a id="L1037"></a><span class="ln">1037</span>  
<a id="L1038"></a><span class="ln">1038</span>    <span class="hljs-keyword">let</span> rowOf (tier<span class="hljs-symbol">:</span> string) (registered<span class="hljs-symbol">:</span> int) (tally<span class="hljs-symbol">:</span> <span class="hljs-title">Tally</span>) (ignoredNames<span class="hljs-symbol">:</span> string list) (verdict<span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span>) (exitCode<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L1039"></a><span class="ln">1039</span>      { <span class="hljs-title">Tier</span> <span class="hljs-symbol">=</span> tier
<a id="L1040"></a><span class="ln">1040</span>        <span class="hljs-title">Registered</span> <span class="hljs-symbol">=</span> registered
<a id="L1041"></a><span class="ln">1041</span>        <span class="hljs-title">Ran</span> <span class="hljs-symbol">=</span> tally.<span class="hljs-title">Ran</span>
<a id="L1042"></a><span class="ln">1042</span>        <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> tally.<span class="hljs-title">Passed</span>
<a id="L1043"></a><span class="ln">1043</span>        <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> tally.<span class="hljs-title">Failed</span>
<a id="L1044"></a><span class="ln">1044</span>        <span class="hljs-title">Errored</span> <span class="hljs-symbol">=</span> tally.<span class="hljs-title">Errored</span>
<a id="L1045"></a><span class="ln">1045</span>        <span class="hljs-title">Ignored</span> <span class="hljs-symbol">=</span> tally.<span class="hljs-title">Ignored</span>
<a id="L1046"></a><span class="ln">1046</span>        <span class="hljs-title">IgnoredNames</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.ofList ignoredNames
<a id="L1047"></a><span class="ln">1047</span>        <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Verdict</span>.name verdict
<a id="L1048"></a><span class="ln">1048</span>        <span class="hljs-title">Detail</span> <span class="hljs-symbol">=</span> detailOf verdict tally
<a id="L1049"></a><span class="ln">1049</span>        <span class="hljs-title">ExitCode</span> <span class="hljs-symbol">=</span> exitCode }
<a id="L1050"></a><span class="ln">1050</span>  
<a id="L1051"></a><span class="ln">1051</span>    <span class="hljs-keyword">let</span> registeredCount (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">=</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>.toTestCodeList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L1052"></a><span class="ln">1052</span>  
<a id="L1053"></a><span class="ln">1053</span>    <span class="hljs-comment">/// Where a run&#39;s output goes.</span>
<a id="L1054"></a><span class="ln">1054</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ConsoleKind</span> <span class="hljs-symbol">=</span>
<a id="L1055"></a><span class="ln">1055</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Interactive</span>
<a id="L1056"></a><span class="ln">1056</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Redirected</span>
<a id="L1057"></a><span class="ln">1057</span>  
<a id="L1058"></a><span class="ln">1058</span>    <span class="hljs-keyword">let</span> consoleKind () <span class="hljs-symbol">=</span>
<a id="L1059"></a><span class="ln">1059</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Console</span>.<span class="hljs-title">IsOutputRedirected</span> <span class="hljs-keyword">with</span>
<a id="L1060"></a><span class="ln">1060</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Redirected</span>
<a id="L1061"></a><span class="ln">1061</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Interactive</span>
<a id="L1062"></a><span class="ln">1062</span>  
<a id="L1063"></a><span class="ln">1063</span>    <span class="hljs-comment">/// Expecto&#39;s spinner runs on a timer, holds its own lock and then writes to</span>
<a id="L1064"></a><span class="ln">1064</span>    <span class="hljs-comment">/// the console. Other threads hold the console writer and wait on the</span>
<a id="L1065"></a><span class="ln">1065</span>    <span class="hljs-comment">/// spinner&#39;s lock. That&#39;s a lock-order deadlock, and it hung the gate&#39;s</span>
<a id="L1066"></a><span class="ln">1066</span>    <span class="hljs-comment">/// default tier for an hour with zero output (2026-09-22; a dump showed</span>
<a id="L1067"></a><span class="ln">1067</span>    <span class="hljs-comment">/// ProgressIndicator.clear on one side, FSI warmup and a nested</span>
<a id="L1068"></a><span class="ln">1068</span>    <span class="hljs-comment">/// TrustSignalTests run on the other). Nobody reads a spinner in a log file,</span>
<a id="L1069"></a><span class="ln">1069</span>    <span class="hljs-comment">/// so a redirected run never starts one.</span>
<a id="L1070"></a><span class="ln">1070</span>    <span class="hljs-keyword">let</span> spinnerArgs (console<span class="hljs-symbol">:</span> <span class="hljs-title">ConsoleKind</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">CLIArguments</span> list <span class="hljs-symbol">=</span>
<a id="L1071"></a><span class="ln">1071</span>      <span class="hljs-keyword">match</span> console <span class="hljs-keyword">with</span>
<a id="L1072"></a><span class="ln">1072</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Redirected</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">CLIArguments</span>.<span class="hljs-title">No_Spinner</span> ]
<a id="L1073"></a><span class="ln">1073</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Interactive</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1074"></a><span class="ln">1074</span>  
<a id="L1075"></a><span class="ln">1075</span>    <span class="hljs-comment">/// The ledger name of `tier` for a process built for `targetFrameworkName`</span>
<a id="L1076"></a><span class="ln">1076</span>    <span class="hljs-comment">/// (what `AppContext.TargetFrameworkName` reports): the plain name on the</span>
<a id="L1077"></a><span class="ln">1077</span>    <span class="hljs-comment">/// primary framework, the name plus the framework&#39;s label on another. The</span>
<a id="L1078"></a><span class="ln">1078</span>    <span class="hljs-comment">/// pipeline computes the same name with `TierPlan.qualify` when it declares the</span>
<a id="L1079"></a><span class="ln">1079</span>    <span class="hljs-comment">/// tier, so a row the process writes joins the tier the pipeline invoked. A</span>
<a id="L1080"></a><span class="ln">1080</span>    <span class="hljs-comment">/// process that cannot name its framework writes a row under a name no tier</span>
<a id="L1081"></a><span class="ln">1081</span>    <span class="hljs-comment">/// has, which the trust report shows as a tier that never reported.</span>
<a id="L1082"></a><span class="ln">1082</span>    <span class="hljs-keyword">let</span> qualifiedTier (targetFrameworkName<span class="hljs-symbol">:</span> string <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>) (tier<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1083"></a><span class="ln">1083</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span>.ofTargetFrameworkName targetFrameworkName <span class="hljs-keyword">with</span>
<a id="L1084"></a><span class="ln">1084</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> framework <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.qualify framework tier
<a id="L1085"></a><span class="ln">1085</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s-unknown-framework(%s)&quot;</span> tier reason
<a id="L1086"></a><span class="ln">1086</span>  
<a id="L1087"></a><span class="ln">1087</span>    <span class="hljs-comment">/// Run `tests` as `tier` and return the exit code the verdict demands.</span>
<a id="L1088"></a><span class="ln">1088</span>    <span class="hljs-comment">/// `--list-tests` executes nothing by design, so it bypasses judgement.</span>
<a id="L1089"></a><span class="ln">1089</span>    <span class="hljs-keyword">let</span> runObserved
<a id="L1090"></a><span class="ln">1090</span>      (report<span class="hljs-symbol">:</span> <span class="hljs-title">Row</span> <span class="hljs-symbol">-&gt;</span> unit)
<a id="L1091"></a><span class="ln">1091</span>      (observe<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Impl</span>.<span class="hljs-title">TestRunSummary</span> <span class="hljs-symbol">-&gt;</span> unit)
<a id="L1092"></a><span class="ln">1092</span>      (tier<span class="hljs-symbol">:</span> string)
<a id="L1093"></a><span class="ln">1093</span>      (argv<span class="hljs-symbol">:</span> string array)
<a id="L1094"></a><span class="ln">1094</span>      (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>)
<a id="L1095"></a><span class="ln">1095</span>      <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L1096"></a><span class="ln">1096</span>      <span class="hljs-keyword">let</span> tier <span class="hljs-symbol">=</span> qualifiedTier <span class="hljs-title">System</span>.<span class="hljs-title">AppContext</span>.<span class="hljs-title">TargetFrameworkName</span> tier
<a id="L1097"></a><span class="ln">1097</span>      <span class="hljs-keyword">match</span> argv <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.contains <span class="hljs-string">&quot;--list-tests&quot;</span> <span class="hljs-keyword">with</span>
<a id="L1098"></a><span class="ln">1098</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1099"></a><span class="ln">1099</span>        <span class="hljs-comment">// The trust report&#39;s host-coverage row needs the number of cases the whole host tier registers.</span>
<a id="L1100"></a><span class="ln">1100</span>        <span class="hljs-comment">// It used to read it by counting the lines of this listing, and Expecto&#39;s output shape is not a</span>
<a id="L1101"></a><span class="ln">1101</span>        <span class="hljs-comment">// contract: it prints a per-test kind marker only when the tree carries a focus state, so the</span>
<a id="L1102"></a><span class="ln">1102</span>        <span class="hljs-comment">// count became 0 when the last pending test left the host suite, and the report read that as</span>
<a id="L1103"></a><span class="ln">1103</span>        <span class="hljs-comment">// &quot;the host suites register 0 cases&quot; and called it a coverage gap. The number is known here, so</span>
<a id="L1104"></a><span class="ln">1104</span>        <span class="hljs-comment">// it is printed here, and the pipeline reads that line (see build/HostListing.fs).</span>
<a id="L1105"></a><span class="ln">1105</span>        printfn <span class="hljs-string">&quot;%s %d&quot;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">HostListing</span>.marker (registeredCount tests)
<a id="L1106"></a><span class="ln">1106</span>        <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.runTestsWithCLIArgs (spinnerArgs (consoleKind ())) argv tests
<a id="L1107"></a><span class="ln">1107</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1108"></a><span class="ln">1108</span>        <span class="hljs-keyword">let</span> summary <span class="hljs-symbol">=</span> ref <span class="hljs-title">None</span>
<a id="L1109"></a><span class="ln">1109</span>        <span class="hljs-keyword">let</span> handler <span class="hljs-symbol">=</span>
<a id="L1110"></a><span class="ln">1110</span>          <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">CLIArguments</span>.<span class="hljs-title">Append_Summary_Handler</span>(
<a id="L1111"></a><span class="ln">1111</span>            <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">SummaryHandler</span>(<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1112"></a><span class="ln">1112</span>              summary.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> s
<a id="L1113"></a><span class="ln">1113</span>              observe s))
<a id="L1114"></a><span class="ln">1114</span>        <span class="hljs-keyword">let</span> expectoExit <span class="hljs-symbol">=</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.runTestsWithCLIArgs (handler <span class="hljs-symbol">::</span> spinnerArgs (consoleKind ())) argv tests
<a id="L1115"></a><span class="ln">1115</span>        <span class="hljs-keyword">let</span> tally <span class="hljs-symbol">=</span>
<a id="L1116"></a><span class="ln">1116</span>          <span class="hljs-keyword">match</span> summary.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L1117"></a><span class="ln">1117</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1118"></a><span class="ln">1118</span>            { <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> s.passed.<span class="hljs-title">Length</span>; <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> s.failed.<span class="hljs-title">Length</span>; <span class="hljs-title">Errored</span> <span class="hljs-symbol">=</span> s.errored.<span class="hljs-title">Length</span>; <span class="hljs-title">Ignored</span> <span class="hljs-symbol">=</span> s.ignored.<span class="hljs-title">Length</span> }
<a id="L1119"></a><span class="ln">1119</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Errored</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Ignored</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> }
<a id="L1120"></a><span class="ln">1120</span>        <span class="hljs-keyword">let</span> registered <span class="hljs-symbol">=</span> registeredCount tests
<a id="L1121"></a><span class="ln">1121</span>        <span class="hljs-keyword">let</span> verdict <span class="hljs-symbol">=</span> judge (scopeOf argv) registered tally
<a id="L1122"></a><span class="ln">1122</span>        <span class="hljs-keyword">let</span> exitCode <span class="hljs-symbol">=</span> <span class="hljs-title">Verdict</span>.exitCode expectoExit verdict
<a id="L1123"></a><span class="ln">1123</span>        <span class="hljs-keyword">let</span> ignoredNames <span class="hljs-symbol">=</span>
<a id="L1124"></a><span class="ln">1124</span>          <span class="hljs-keyword">match</span> summary.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L1125"></a><span class="ln">1125</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span> s.ignored <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (flat, _) <span class="hljs-symbol">-&gt;</span> ignoredName flat.name)
<a id="L1126"></a><span class="ln">1126</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1127"></a><span class="ln">1127</span>        report (rowOf tier registered tally ignoredNames verdict exitCode)
<a id="L1128"></a><span class="ln">1128</span>        <span class="hljs-comment">// Every skipped case, by name and with the reason it gave, in every log: a count says a test was skipped and</span>
<a id="L1129"></a><span class="ln">1129</span>        <span class="hljs-comment">// not which, and some of these skip themselves exactly when they would fail.</span>
<a id="L1130"></a><span class="ln">1130</span>        <span class="hljs-keyword">match</span> summary.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L1131"></a><span class="ln">1131</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> s.ignored.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1132"></a><span class="ln">1132</span>          printfn <span class="hljs-string">&quot;IGNORED in %s (%d):&quot;</span> tier s.ignored.<span class="hljs-title">Length</span>
<a id="L1133"></a><span class="ln">1133</span>          s.ignored <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (flat, summary) <span class="hljs-symbol">-&gt;</span> printfn <span class="hljs-string">&quot;  %s :: %s&quot;</span> (ignoredName flat.name) (ignoredReason summary))
<a id="L1134"></a><span class="ln">1134</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1135"></a><span class="ln">1135</span>        <span class="hljs-comment">// Where this tier&#39;s time went, in every log, so the next speed-up is</span>
<a id="L1136"></a><span class="ln">1136</span>        <span class="hljs-comment">// chosen from data: the slowest single tests, and the heaviest top-level</span>
<a id="L1137"></a><span class="ln">1137</span>        <span class="hljs-comment">// lists (the unit a shard or a split would move).</span>
<a id="L1138"></a><span class="ln">1138</span>        <span class="hljs-keyword">match</span> summary.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L1139"></a><span class="ln">1139</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1140"></a><span class="ln">1140</span>          <span class="hljs-keyword">let</span> timed <span class="hljs-symbol">=</span> s.passed <span class="hljs-symbol">@</span> s.failed <span class="hljs-symbol">@</span> s.errored
<a id="L1141"></a><span class="ln">1141</span>          printfn <span class="hljs-string">&quot;SLOWEST tests in %s:&quot;</span> tier
<a id="L1142"></a><span class="ln">1142</span>          timed
<a id="L1143"></a><span class="ln">1143</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> (_, t) <span class="hljs-symbol">-&gt;</span> t.duration)
<a id="L1144"></a><span class="ln">1144</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">15</span>
<a id="L1145"></a><span class="ln">1145</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (flat, t) <span class="hljs-symbol">-&gt;</span>
<a id="L1146"></a><span class="ln">1146</span>            printfn <span class="hljs-string">&quot;  %7.1fs  %s&quot;</span> t.duration.<span class="hljs-title">TotalSeconds</span> (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; / &quot;</span> flat.name))
<a id="L1147"></a><span class="ln">1147</span>          printfn <span class="hljs-string">&quot;HEAVIEST lists in %s:&quot;</span> tier
<a id="L1148"></a><span class="ln">1148</span>          timed
<a id="L1149"></a><span class="ln">1149</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.groupBy (<span class="hljs-keyword">fun</span> (flat, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> flat.name <span class="hljs-keyword">with</span> root <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span> root <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L1150"></a><span class="ln">1150</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (root, xs) <span class="hljs-symbol">-&gt;</span> root, xs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> (_, t) <span class="hljs-symbol">-&gt;</span> t.duration.<span class="hljs-title">TotalSeconds</span>), xs.<span class="hljs-title">Length</span>)
<a id="L1151"></a><span class="ln">1151</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> (_, seconds, _) <span class="hljs-symbol">-&gt;</span> seconds)
<a id="L1152"></a><span class="ln">1152</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">10</span>
<a id="L1153"></a><span class="ln">1153</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (root, seconds, n) <span class="hljs-symbol">-&gt;</span> printfn <span class="hljs-string">&quot;  %7.1fs  %4d tests  %s&quot;</span> seconds n root)
<a id="L1154"></a><span class="ln">1154</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-title">CaseTimingsEnvironmentVariable</span> <span class="hljs-keyword">with</span>
<a id="L1155"></a><span class="ln">1155</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1156"></a><span class="ln">1156</span>          <span class="hljs-symbol">|</span> timingsPath <span class="hljs-symbol">-&gt;</span>
<a id="L1157"></a><span class="ln">1157</span>            <span class="hljs-keyword">try</span>
<a id="L1158"></a><span class="ln">1158</span>              timed
<a id="L1159"></a><span class="ln">1159</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> (_, t) <span class="hljs-symbol">-&gt;</span> t.duration)
<a id="L1160"></a><span class="ln">1160</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (flat, t) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.3f\t%s&quot;</span> t.duration.<span class="hljs-title">TotalSeconds</span> (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; / &quot;</span> flat.name))
<a id="L1161"></a><span class="ln">1161</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> lines <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">WriteAllLines</span>(timingsPath, lines)
<a id="L1162"></a><span class="ln">1162</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1163"></a><span class="ln">1163</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1164"></a><span class="ln">1164</span>        exitCode
<a id="L1165"></a><span class="ln">1165</span>  
<a id="L1166"></a><span class="ln">1166</span>    <span class="hljs-comment">/// The argument strings of every `testTier &quot;&lt;args&gt;&quot;` / `testTierOn &lt;fw&gt; &quot;&lt;args&gt;&quot;` /</span>
<a id="L1167"></a><span class="ln">1167</span>    <span class="hljs-comment">/// `testTierExclusive &quot;&lt;args&gt;&quot; &lt;reason&gt;` / `testTierAfter [..] &quot;&lt;args&gt;&quot;` step in</span>
<a id="L1168"></a><span class="ln">1168</span>    <span class="hljs-comment">/// ci-pipeline.fsx text. ONE parser, shared by TrustSignalTests and the</span>
<a id="L1169"></a><span class="ln">1169</span>    <span class="hljs-comment">/// Definition-of-Done probe, so &quot;does CI invoke this runner&quot; cannot mean two</span>
<a id="L1170"></a><span class="ln">1170</span>    <span class="hljs-comment">/// different things in two places. Every step keeps its argv as the FIRST quoted</span>
<a id="L1171"></a><span class="ln">1171</span>    <span class="hljs-comment">/// string, which is what the pattern anchors on.</span>
<a id="L1172"></a><span class="ln">1172</span>    <span class="hljs-keyword">let</span> pipelineTierArgs (pipelineText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L1173"></a><span class="ln">1173</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(
<a id="L1174"></a><span class="ln">1174</span>        pipelineText, <span class="hljs-string">&quot;testTier(?:Exclusive|On\\s+\\S+|After\\s*\\[[^\\]]*\\])?\\s*\\$?\&quot;([^\&quot;]+)\&quot;&quot;</span>)
<a id="L1175"></a><span class="ln">1175</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L1176"></a><span class="ln">1176</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L1177"></a><span class="ln">1177</span>  
<a id="L1178"></a><span class="ln">1178</span>    <span class="hljs-comment">/// Every `testTier &quot;&lt;args&gt;&quot;` (primary framework), `testTierExclusive &quot;&lt;args&gt;&quot; &lt;reason&gt;`</span>
<a id="L1179"></a><span class="ln">1179</span>    <span class="hljs-comment">/// (also the primary framework — exclusivity is not a framework) and `testTierOn</span>
<a id="L1180"></a><span class="ln">1180</span>    <span class="hljs-comment">/// TierPlan.&lt;Case&gt; &quot;&lt;args&gt;&quot;` step in ci-pipeline.fsx text, with the framework</span>
<a id="L1181"></a><span class="ln">1181</span>    <span class="hljs-comment">/// it runs on. A `testTierOn` naming a case that does not exist is skipped</span>
<a id="L1182"></a><span class="ln">1182</span>    <span class="hljs-comment">/// here and fails the pipeline&#39;s own compile.</span>
<a id="L1183"></a><span class="ln">1183</span>    <span class="hljs-keyword">let</span> pipelineFrameworkTiers (pipelineText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span> <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L1184"></a><span class="ln">1184</span>      <span class="hljs-keyword">let</span> matches <span class="hljs-symbol">=</span>
<a id="L1185"></a><span class="ln">1185</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(
<a id="L1186"></a><span class="ln">1186</span>          pipelineText, <span class="hljs-string">&quot;testTier(?:Exclusive)?(On\\s+(?:TierPlan\\.)?(\\w+))?\\s*\\$?\&quot;([^\&quot;]+)\&quot;&quot;</span>)
<a id="L1187"></a><span class="ln">1187</span>      [ <span class="hljs-keyword">for</span> m <span class="hljs-keyword">in</span> matches <span class="hljs-keyword">do</span>
<a id="L1188"></a><span class="ln">1188</span>          <span class="hljs-keyword">match</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Success</span> <span class="hljs-keyword">with</span>
<a id="L1189"></a><span class="ln">1189</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span>.primary, m.<span class="hljs-title">Groups</span>[<span class="hljs-number">3</span>].<span class="hljs-title">Value</span>
<a id="L1190"></a><span class="ln">1190</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1191"></a><span class="ln">1191</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span>.all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> string f <span class="hljs-symbol">=</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Value</span>) <span class="hljs-keyword">with</span>
<a id="L1192"></a><span class="ln">1192</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> framework <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> framework, m.<span class="hljs-title">Groups</span>[<span class="hljs-number">3</span>].<span class="hljs-title">Value</span>
<a id="L1193"></a><span class="ln">1193</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> () ]
<a id="L1194"></a><span class="ln">1194</span>  
<a id="L1195"></a><span class="ln">1195</span>    <span class="hljs-comment">/// Tier name of an argument string: its first token, with the bare</span>
<a id="L1196"></a><span class="ln">1196</span>    <span class="hljs-comment">/// `--summary` default run named &quot;default&quot; (matches the ledger&#39;s Tier field).</span>
<a id="L1197"></a><span class="ln">1197</span>    <span class="hljs-keyword">let</span> tierOfArgs (args<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1198"></a><span class="ln">1198</span>      <span class="hljs-keyword">match</span> args.<span class="hljs-title">Split</span>(&#39; &#39;)[<span class="hljs-number">0</span>] <span class="hljs-keyword">with</span>
<a id="L1199"></a><span class="ln">1199</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--summary&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;default&quot;</span>
<a id="L1200"></a><span class="ln">1200</span>      <span class="hljs-symbol">|</span> flag <span class="hljs-symbol">-&gt;</span> flag
<a id="L1201"></a><span class="ln">1201</span>  
<a id="L1202"></a><span class="ln">1202</span>    <span class="hljs-keyword">let</span> runReporting (report<span class="hljs-symbol">:</span> <span class="hljs-title">Row</span> <span class="hljs-symbol">-&gt;</span> unit) (tier<span class="hljs-symbol">:</span> string) (argv<span class="hljs-symbol">:</span> string array) (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L1203"></a><span class="ln">1203</span>      runObserved report ignore tier argv tests
<a id="L1204"></a><span class="ln">1204</span>  
<a id="L1205"></a><span class="ln">1205</span>    <span class="hljs-comment">/// `runReporting` with the real sink: print the TRUST line and append to the ledger.</span>
<a id="L1206"></a><span class="ln">1206</span>    <span class="hljs-keyword">let</span> run (tier<span class="hljs-symbol">:</span> string) (argv<span class="hljs-symbol">:</span> string array) (tests<span class="hljs-symbol">:</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Test</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> runReporting record tier argv tests
<a id="L1207"></a><span class="ln">1207</span>  
<a id="L1208"></a><span class="ln">1208</span>  <span class="hljs-keyword">let</span> quietLogger <span class="hljs-symbol">=</span>
<a id="L1209"></a><span class="ln">1209</span>    { <span class="hljs-keyword">new</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">ILogger</span> <span class="hljs-keyword">with</span>
<a id="L1210"></a><span class="ln">1210</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogDebug</span> msg <span class="hljs-symbol">=</span> ()
<a id="L1211"></a><span class="ln">1211</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogInfo</span> msg <span class="hljs-symbol">=</span> ()
<a id="L1212"></a><span class="ln">1212</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogError</span> msg <span class="hljs-symbol">=</span> ()
<a id="L1213"></a><span class="ln">1213</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogWarning</span> msg <span class="hljs-symbol">=</span> ()
<a id="L1214"></a><span class="ln">1214</span>    }
<a id="L1215"></a><span class="ln">1215</span>  
<a id="L1216"></a><span class="ln">1216</span>  <span class="hljs-comment">/// A write-only stream that passes everything to `inner` and keeps a decoded copy</span>
<a id="L1217"></a><span class="ln">1217</span>  <span class="hljs-comment">/// in `capture`. It is how the test runner keeps a plain-text copy of its console</span>
<a id="L1218"></a><span class="ln">1218</span>  <span class="hljs-comment">/// output: ONE level down, on the byte stream under a single `Console.Out`,</span>
<a id="L1219"></a><span class="ln">1219</span>  <span class="hljs-comment">/// instead of a second `Console.Out` that forwards to the first. On Unix a console</span>
<a id="L1220"></a><span class="ln">1220</span>  <span class="hljs-comment">/// write takes `lock (Console.Out)`, so two writers nested one inside the other</span>
<a id="L1221"></a><span class="ln">1221</span>  <span class="hljs-comment">/// take their locks in opposite orders for different threads, and a release-gate</span>
<a id="L1222"></a><span class="ln">1222</span>  <span class="hljs-comment">/// run hung on exactly that. The decoder is stateful, so a character split across</span>
<a id="L1223"></a><span class="ln">1223</span>  <span class="hljs-comment">/// two writes is kept whole.</span>
<a id="L1224"></a><span class="ln">1224</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CaptureTeeStream</span>(inner<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Stream</span>, capture<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>, encoding<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>) <span class="hljs-symbol">=</span>
<a id="L1225"></a><span class="ln">1225</span>    <span class="hljs-keyword">inherit</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Stream</span>()
<a id="L1226"></a><span class="ln">1226</span>    <span class="hljs-keyword">let</span> decoder <span class="hljs-symbol">=</span> encoding.<span class="hljs-title">GetDecoder</span>()
<a id="L1227"></a><span class="ln">1227</span>    <span class="hljs-keyword">let</span> keep (bytes<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">ReadOnlySpan</span><span class="hljs-symbol">&lt;</span>byte<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L1228"></a><span class="ln">1228</span>      <span class="hljs-keyword">let</span> chars <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.zeroCreate<span class="hljs-symbol">&lt;</span>char<span class="hljs-symbol">&gt;</span> (encoding.<span class="hljs-title">GetMaxCharCount</span> bytes.<span class="hljs-title">Length</span>)
<a id="L1229"></a><span class="ln">1229</span>      <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> decoder.<span class="hljs-title">GetChars</span>(bytes, <span class="hljs-title">System</span>.<span class="hljs-title">Span</span><span class="hljs-symbol">&lt;</span>char<span class="hljs-symbol">&gt;</span>(chars), <span class="hljs-literal">false</span>)
<a id="L1230"></a><span class="ln">1230</span>      lock capture (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> capture.<span class="hljs-title">Append</span>(chars, <span class="hljs-number">0</span>, count) <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L1231"></a><span class="ln">1231</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">CanRead</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L1232"></a><span class="ln">1232</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">CanSeek</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L1233"></a><span class="ln">1233</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">CanWrite</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>
<a id="L1234"></a><span class="ln">1234</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">NotSupportedException</span>())
<a id="L1235"></a><span class="ln">1235</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Position</span>
<a id="L1236"></a><span class="ln">1236</span>      <span class="hljs-keyword">with</span> get () <span class="hljs-symbol">=</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">NotSupportedException</span>())
<a id="L1237"></a><span class="ln">1237</span>      <span class="hljs-keyword">and</span> set (_<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">=</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">NotSupportedException</span>())
<a id="L1238"></a><span class="ln">1238</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Flush</span>() <span class="hljs-symbol">=</span> inner.<span class="hljs-title">Flush</span>()
<a id="L1239"></a><span class="ln">1239</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Read</span>(_<span class="hljs-symbol">:</span> byte[], _<span class="hljs-symbol">:</span> int, _<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">NotSupportedException</span>())
<a id="L1240"></a><span class="ln">1240</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Seek</span>(_<span class="hljs-symbol">:</span> int64, _<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">SeekOrigin</span>) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">NotSupportedException</span>())
<a id="L1241"></a><span class="ln">1241</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">SetLength</span>(_<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">=</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">NotSupportedException</span>())
<a id="L1242"></a><span class="ln">1242</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Write</span>(buffer<span class="hljs-symbol">:</span> byte[], offset<span class="hljs-symbol">:</span> int, count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L1243"></a><span class="ln">1243</span>      inner.<span class="hljs-title">Write</span>(buffer, offset, count)
<a id="L1244"></a><span class="ln">1244</span>      keep (<span class="hljs-title">System</span>.<span class="hljs-title">ReadOnlySpan</span><span class="hljs-symbol">&lt;</span>byte<span class="hljs-symbol">&gt;</span>(buffer, offset, count))
<a id="L1245"></a><span class="ln">1245</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Write</span>(buffer<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">ReadOnlySpan</span><span class="hljs-symbol">&lt;</span>byte<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L1246"></a><span class="ln">1246</span>      inner.<span class="hljs-title">Write</span> buffer
<a id="L1247"></a><span class="ln">1247</span>      keep buffer
<a id="L1248"></a><span class="ln">1248</span>  
<a id="L1249"></a><span class="ln">1249</span>  <span class="hljs-keyword">let</span> withEnvVar (name<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> string option) (f<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">T</span>) <span class="hljs-symbol">:</span> &#39;<span class="hljs-title">T</span> <span class="hljs-symbol">=</span>
<a id="L1250"></a><span class="ln">1250</span>    lock envLock (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1251"></a><span class="ln">1251</span>      <span class="hljs-keyword">let</span> original <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span>(name)
<a id="L1252"></a><span class="ln">1252</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">SetEnvironmentVariable</span>(name, (<span class="hljs-keyword">match</span> value <span class="hljs-keyword">with</span> <span class="hljs-title">Some</span> v <span class="hljs-symbol">-&gt;</span> v <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">null</span>))
<a id="L1253"></a><span class="ln">1253</span>      <span class="hljs-keyword">try</span> f ()
<a id="L1254"></a><span class="ln">1254</span>      <span class="hljs-keyword">finally</span>
<a id="L1255"></a><span class="ln">1255</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">SetEnvironmentVariable</span>(name, original))
<a id="L1256"></a><span class="ln">1256</span>  
<a id="L1257"></a><span class="ln">1257</span>  <span class="hljs-comment">/// The one dir this test process keeps its throwaway databases in. It carries this process&#39;s marker and is removed when</span>
<a id="L1258"></a><span class="ln">1258</span>  <span class="hljs-comment">/// the process exits; a process that is killed leaves it for the next run&#39;s sweep. (4,400 loose `.db` files had piled up</span>
<a id="L1259"></a><span class="ln">1259</span>  <span class="hljs-comment">/// in /tmp, one per call.)</span>
<a id="L1260"></a><span class="ln">1260</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testDatabaseDir <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1261"></a><span class="ln">1261</span>    <span class="hljs-keyword">lazy</span>
<a id="L1262"></a><span class="ln">1262</span>      (<span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">RunnerDirs</span>.create <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">RunnerDirs</span>.<span class="hljs-title">Family</span>.<span class="hljs-title">TestDatabases</span>
<a id="L1263"></a><span class="ln">1263</span>       <span class="hljs-title">System</span>.<span class="hljs-title">AppDomain</span>.<span class="hljs-title">CurrentDomain</span>.<span class="hljs-title">ProcessExit</span>.<span class="hljs-title">Add</span>(<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">RunnerDirs</span>.remove dir)
<a id="L1264"></a><span class="ln">1264</span>       dir)
<a id="L1265"></a><span class="ln">1265</span>  
<a id="L1266"></a><span class="ln">1266</span>  <span class="hljs-comment">/// Create a temporary file-based SQLite friction store for tests.</span>
<a id="L1267"></a><span class="ln">1267</span>  <span class="hljs-comment">/// Each call creates a new database file in this process&#39;s throwaway database dir, which goes when the process exits.</span>
<a id="L1268"></a><span class="ln">1268</span>  <span class="hljs-keyword">let</span> tempFrictionStore () <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionSqlite</span>.<span class="hljs-title">FrictionStore</span> <span class="hljs-symbol">=</span>
<a id="L1269"></a><span class="ln">1269</span>    <span class="hljs-keyword">let</span> dbPath <span class="hljs-symbol">=</span>
<a id="L1270"></a><span class="ln">1270</span>      <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(
<a id="L1271"></a><span class="ln">1271</span>        testDatabaseDir.<span class="hljs-title">Value</span>,
<a id="L1272"></a><span class="ln">1272</span>        sprintf <span class="hljs-string">&quot;friction-%s.db&quot;</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>)))
<a id="L1273"></a><span class="ln">1273</span>    <span class="hljs-keyword">let</span> connStr <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Data Source=%s&quot;</span> dbPath
<a id="L1274"></a><span class="ln">1274</span>    <span class="hljs-keyword">let</span> store <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionSqlite</span>.<span class="hljs-title">Store</span>.create connStr
<a id="L1275"></a><span class="ln">1275</span>    <span class="hljs-keyword">match</span> store.<span class="hljs-title">Initialize</span>() <span class="hljs-keyword">with</span>
<a id="L1276"></a><span class="ln">1276</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span> store
<a id="L1277"></a><span class="ln">1277</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Failed to initialize test friction store: %s&quot;</span> err
<a id="L1278"></a><span class="ln">1278</span>  
<a id="L1279"></a><span class="ln">1279</span>  <span class="hljs-comment">/// Poll a condition with 10ms intervals until it returns true or timeout expires.</span>
<a id="L1280"></a><span class="ln">1280</span>  <span class="hljs-comment">/// Returns the final condition value.</span>
<a id="L1281"></a><span class="ln">1281</span>  <span class="hljs-keyword">let</span> waitFor (timeoutMs<span class="hljs-symbol">:</span> int) (condition<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> bool) <span class="hljs-symbol">=</span>
<a id="L1282"></a><span class="ln">1282</span>    <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L1283"></a><span class="ln">1283</span>    <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> (condition ()) <span class="hljs-symbol">&amp;&amp;</span> sw.<span class="hljs-title">ElapsedMilliseconds</span> <span class="hljs-symbol">&lt;</span> int64 timeoutMs <span class="hljs-keyword">do</span>
<a id="L1284"></a><span class="ln">1284</span>      <span class="hljs-title">Thread</span>.<span class="hljs-title">Sleep</span> <span class="hljs-title">TestTimeouts</span>.inProcessPoll
<a id="L1285"></a><span class="ln">1285</span>    condition ()
<a id="L1286"></a><span class="ln">1286</span>  
<a id="L1287"></a><span class="ln">1287</span>  <span class="hljs-comment">/// Async version of waitFor for task-based tests.</span>
<a id="L1288"></a><span class="ln">1288</span>  <span class="hljs-keyword">let</span> waitForAsync (timeoutMs<span class="hljs-symbol">:</span> int) (condition<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L1289"></a><span class="ln">1289</span>    task {
<a id="L1290"></a><span class="ln">1290</span>      <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L1291"></a><span class="ln">1291</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> result <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L1292"></a><span class="ln">1292</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> result <span class="hljs-symbol">&amp;&amp;</span> sw.<span class="hljs-title">ElapsedMilliseconds</span> <span class="hljs-symbol">&lt;</span> int64 timeoutMs <span class="hljs-keyword">do</span>
<a id="L1293"></a><span class="ln">1293</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> ok <span class="hljs-symbol">=</span> condition ()
<a id="L1294"></a><span class="ln">1294</span>        result <span class="hljs-symbol">&lt;-</span> ok
<a id="L1295"></a><span class="ln">1295</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> result <span class="hljs-keyword">then</span>
<a id="L1296"></a><span class="ln">1296</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> <span class="hljs-title">TestTimeouts</span>.asyncConditionPoll
<a id="L1297"></a><span class="ln">1297</span>      <span class="hljs-keyword">return</span> result
<a id="L1298"></a><span class="ln">1298</span>    }
<a id="L1299"></a><span class="ln">1299</span>  
<a id="L1300"></a><span class="ln">1300</span>  <span class="hljs-comment">/// Await a condition with a hard ceiling, without sleep-polling.</span>
<a id="L1301"></a><span class="ln">1301</span>  <span class="hljs-comment">/// Yields via Task.Delay so the thread pool is never hogged; returns true only</span>
<a id="L1302"></a><span class="ln">1302</span>  <span class="hljs-comment">/// when the condition was satisfied before the ceiling elapsed.</span>
<a id="L1303"></a><span class="ln">1303</span>  <span class="hljs-keyword">let</span> awaitCondition (timeoutMs<span class="hljs-symbol">:</span> int) (condition<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> bool) <span class="hljs-symbol">=</span>
<a id="L1304"></a><span class="ln">1304</span>    task {
<a id="L1305"></a><span class="ln">1305</span>      <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L1306"></a><span class="ln">1306</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> ok <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L1307"></a><span class="ln">1307</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> ok <span class="hljs-symbol">&amp;&amp;</span> sw.<span class="hljs-title">ElapsedMilliseconds</span> <span class="hljs-symbol">&lt;</span> int64 timeoutMs <span class="hljs-keyword">do</span>
<a id="L1308"></a><span class="ln">1308</span>        <span class="hljs-keyword">if</span> condition () <span class="hljs-keyword">then</span> ok <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L1309"></a><span class="ln">1309</span>        <span class="hljs-keyword">else</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> <span class="hljs-title">TestTimeouts</span>.inProcessPoll
<a id="L1310"></a><span class="ln">1310</span>      <span class="hljs-keyword">return</span> ok
<a id="L1311"></a><span class="ln">1311</span>    }
<a id="L1312"></a><span class="ln">1312</span>  
<a id="L1313"></a><span class="ln">1313</span>  <span class="hljs-comment">/// Await a TaskCompletionSource with a hard ceiling. Completes the TCS with</span>
<a id="L1314"></a><span class="ln">1314</span>  <span class="hljs-comment">/// false when the timeout elapses, so a timed-out wait fails the test with a</span>
<a id="L1315"></a><span class="ln">1315</span>  <span class="hljs-comment">/// clear signal instead of hanging.</span>
<a id="L1316"></a><span class="ln">1316</span>  <span class="hljs-keyword">let</span> awaitTcs (timeoutMs<span class="hljs-symbol">:</span> int) (tcs<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">TaskCompletionSource</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L1317"></a><span class="ln">1317</span>    task {
<a id="L1318"></a><span class="ln">1318</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> winner <span class="hljs-symbol">=</span>
<a id="L1319"></a><span class="ln">1319</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">WhenAny</span>(tcs.<span class="hljs-title">Task</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span>(timeoutMs))
<a id="L1320"></a><span class="ln">1320</span>      <span class="hljs-keyword">let</span> completed <span class="hljs-symbol">=</span> obj.<span class="hljs-title">ReferenceEquals</span>(winner, tcs.<span class="hljs-title">Task</span>)
<a id="L1321"></a><span class="ln">1321</span>      <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> completed <span class="hljs-keyword">then</span> tcs.<span class="hljs-title">TrySetResult</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L1322"></a><span class="ln">1322</span>      <span class="hljs-keyword">return</span> completed
<a id="L1323"></a><span class="ln">1323</span>    }
<a id="L1324"></a><span class="ln">1324</span>  
<a id="L1325"></a><span class="ln">1325</span>  <span class="hljs-comment">/// Single shared actor result for all read-only tests across the entire test suite.</span>
<a id="L1326"></a><span class="ln">1326</span>  <span class="hljs-comment">/// Created once on first access, reused everywhere.</span>
<a id="L1327"></a><span class="ln">1327</span>  <span class="hljs-keyword">let</span> globalActorResult <span class="hljs-symbol">=</span> <span class="hljs-keyword">lazy</span>(
<a id="L1328"></a><span class="ln">1328</span>    <span class="hljs-keyword">let</span> args <span class="hljs-symbol">=</span> mkCommonActorArgs quietLogger <span class="hljs-literal">false</span> ignore <span class="hljs-title">SageFs</span>.<span class="hljs-title">Args</span>.<span class="hljs-title">ProjectLoadConfig</span>.empty
<a id="L1329"></a><span class="ln">1329</span>    createActor args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span>
<a id="L1330"></a><span class="ln">1330</span>  )
<a id="L1331"></a><span class="ln">1331</span>  
<a id="L1332"></a><span class="ln">1332</span>  <span class="hljs-comment">/// Create a SessionProxy from a test actor result</span>
<a id="L1333"></a><span class="ln">1333</span>  <span class="hljs-keyword">let</span> mkProxy (result<span class="hljs-symbol">:</span> <span class="hljs-title">ActorResult</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionProxy</span> <span class="hljs-symbol">=</span>
<a id="L1334"></a><span class="ln">1334</span>    <span class="hljs-keyword">fun</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L1335"></a><span class="ln">1335</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">WorkerMain</span>.handleMessage result.<span class="hljs-title">Actor</span> result.<span class="hljs-title">GetSessionStatus</span> result.<span class="hljs-title">GetEvalStats</span> result.<span class="hljs-title">GetStatusMessage</span> result.<span class="hljs-title">ProjectRoles</span> (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestHookResult</span>.noOp) (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> ()) (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>], []) (<span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> async { <span class="hljs-keyword">return</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">EvalFailed</span> <span class="hljs-string">&quot;EvalLiveTestFile not available on this test proxy&quot;</span>) }) <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">WorkerMain</span>.noAppRuns <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">WorkerMain</span>.noDebugTests msg
<a id="L1336"></a><span class="ln">1336</span>  
<a id="L1337"></a><span class="ln">1337</span>  <span class="hljs-comment">/// Create a test SessionManagementOps that routes to the global actor</span>
<a id="L1338"></a><span class="ln">1338</span>  <span class="hljs-keyword">let</span> mkTestSessionOps (result<span class="hljs-symbol">:</span> <span class="hljs-title">ActorResult</span>) (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionManagementOps</span> <span class="hljs-symbol">=</span>
<a id="L1339"></a><span class="ln">1339</span>    <span class="hljs-keyword">let</span> proxy <span class="hljs-symbol">=</span> mkProxy result
<a id="L1340"></a><span class="ln">1340</span>    { <span class="hljs-title">CreateSession</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ _ _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Ok</span> <span class="hljs-string">&quot;test-session&quot;</span>)
<a id="L1341"></a><span class="ln">1341</span>      <span class="hljs-title">ListSessions</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-string">&quot;No sessions&quot;</span>)
<a id="L1342"></a><span class="ln">1342</span>      <span class="hljs-title">StopSession</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Ok</span> <span class="hljs-string">&quot;stopped&quot;</span>)
<a id="L1343"></a><span class="ln">1343</span>      <span class="hljs-title">PurgeSession</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Ok</span> <span class="hljs-string">&quot;purged&quot;</span>)
<a id="L1344"></a><span class="ln">1344</span>      <span class="hljs-title">RestartSession</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Ok</span> <span class="hljs-string">&quot;restarted&quot;</span>)
<a id="L1345"></a><span class="ln">1345</span>      <span class="hljs-title">GetProxy</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Some</span> proxy)
<a id="L1346"></a><span class="ln">1346</span>      <span class="hljs-title">GetSessionInfo</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1347"></a><span class="ln">1347</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(
<a id="L1348"></a><span class="ln">1348</span>          <span class="hljs-title">Some</span> {
<a id="L1349"></a><span class="ln">1349</span>            <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId
<a id="L1350"></a><span class="ln">1350</span>            <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1351"></a><span class="ln">1351</span>            <span class="hljs-title">Projects</span> <span class="hljs-symbol">=</span> []
<a id="L1352"></a><span class="ln">1352</span>            <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1353"></a><span class="ln">1353</span>            <span class="hljs-title">SolutionRoot</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1354"></a><span class="ln">1354</span>            <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> { <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span>; <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span> }
<a id="L1355"></a><span class="ln">1355</span>            <span class="hljs-title">Workflow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">Interactive</span>
<a id="L1356"></a><span class="ln">1356</span>            <span class="hljs-title">CreatedAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1357"></a><span class="ln">1357</span>            <span class="hljs-title">LastActivity</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1358"></a><span class="ln">1358</span>            <span class="hljs-title">ActiveProject</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1359"></a><span class="ln">1359</span>            <span class="hljs-title">ProjectRoles</span> <span class="hljs-symbol">=</span> []
<a id="L1360"></a><span class="ln">1360</span>            <span class="hljs-title">App</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">NotRunning</span>
<a id="L1361"></a><span class="ln">1361</span>            <span class="hljs-title">Rebuild</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">LastRebuild</span>.<span class="hljs-title">NeverRebuilt</span>
<a id="L1362"></a><span class="ln">1362</span>            <span class="hljs-title">Reload</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionReload</span>.<span class="hljs-title">NoReloadYet</span>; <span class="hljs-title">Freshness</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ReplFreshness</span>.<span class="hljs-title">InSync</span>
<a id="L1363"></a><span class="ln">1363</span>          })
<a id="L1364"></a><span class="ln">1364</span>      <span class="hljs-title">GetAllSessions</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>([])
<a id="L1365"></a><span class="ln">1365</span>      <span class="hljs-title">UpdateSessionStatus</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(())
<a id="L1366"></a><span class="ln">1366</span>      <span class="hljs-title">NotifyWorkerDied</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1367"></a><span class="ln">1367</span>      <span class="hljs-title">ClaimRun</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionManagementOps</span>.stub.<span class="hljs-title">ClaimRun</span>
<a id="L1368"></a><span class="ln">1368</span>      <span class="hljs-title">ClaimStop</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionManagementOps</span>.stub.<span class="hljs-title">ClaimStop</span>
<a id="L1369"></a><span class="ln">1369</span>      <span class="hljs-title">AdvanceRun</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionManagementOps</span>.stub.<span class="hljs-title">AdvanceRun</span>
<a id="L1370"></a><span class="ln">1370</span>      <span class="hljs-title">EndAppRun</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionManagementOps</span>.stub.<span class="hljs-title">EndAppRun</span>
<a id="L1371"></a><span class="ln">1371</span>      <span class="hljs-title">AwaitReady</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">HardResetFailed</span> <span class="hljs-string">&quot;Not available&quot;</span>))
<a id="L1372"></a><span class="ln">1372</span>      <span class="hljs-title">SwitchWorkflow</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">HardResetFailed</span> <span class="hljs-string">&quot;Not available&quot;</span>))
<a id="L1373"></a><span class="ln">1373</span>      <span class="hljs-title">GetAdoptedCore</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">None</span>)
<a id="L1374"></a><span class="ln">1374</span>      <span class="hljs-title">RefetchLiveTestingState</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(())
<a id="L1375"></a><span class="ln">1375</span>      <span class="hljs-title">GetWarmupProgress</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">None</span>) }
<a id="L1376"></a><span class="ln">1376</span>  
<a id="L1377"></a><span class="ln">1377</span>  <span class="hljs-comment">/// Create a McpContext backed by the global shared actor</span>
<a id="L1378"></a><span class="ln">1378</span>  <span class="hljs-keyword">let</span> sharedCtx () <span class="hljs-symbol">=</span>
<a id="L1379"></a><span class="ln">1379</span>    <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> globalActorResult.<span class="hljs-title">Value</span>
<a id="L1380"></a><span class="ln">1380</span>    <span class="hljs-keyword">let</span> sessionId <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.newId()
<a id="L1381"></a><span class="ln">1381</span>    <span class="hljs-keyword">let</span> sessionMap <span class="hljs-symbol">=</span> <span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>()
<a id="L1382"></a><span class="ln">1382</span>    sessionMap.[<span class="hljs-string">&quot;test&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId
<a id="L1383"></a><span class="ln">1383</span>    { <span class="hljs-title">FrictionStore</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (tempFrictionStore())
<a id="L1384"></a><span class="ln">1384</span>      <span class="hljs-title">DiagnosticsChanged</span> <span class="hljs-symbol">=</span> result.<span class="hljs-title">DiagnosticsChanged</span>
<a id="L1385"></a><span class="ln">1385</span>      <span class="hljs-title">StateChanged</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1386"></a><span class="ln">1386</span>      <span class="hljs-title">SessionOps</span> <span class="hljs-symbol">=</span> mkTestSessionOps result sessionId
<a id="L1387"></a><span class="ln">1387</span>      <span class="hljs-title">SessionMap</span> <span class="hljs-symbol">=</span> sessionMap
<a id="L1388"></a><span class="ln">1388</span>      <span class="hljs-title">McpPort</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L1389"></a><span class="ln">1389</span>      <span class="hljs-title">Dispatch</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1390"></a><span class="ln">1390</span>      <span class="hljs-title">GetElmModel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1391"></a><span class="ln">1391</span>      <span class="hljs-title">GetElmRegions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1392"></a><span class="ln">1392</span>      <span class="hljs-title">GetWarmupContext</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1393"></a><span class="ln">1393</span>      <span class="hljs-title">GetFeatureState</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">RecordEval</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1394"></a><span class="ln">1394</span>      <span class="hljs-title">ActivityTracker</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">AgentActivityTracker</span>.create()
<a id="L1395"></a><span class="ln">1395</span>      <span class="hljs-title">LiveBindings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1396"></a><span class="ln">1396</span>      <span class="hljs-title">CohortSupport</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">CohortOwners</span>.<span class="hljs-title">Wiring</span>.<span class="hljs-title">Unwired</span>
<a id="L1397"></a><span class="ln">1397</span>      <span class="hljs-title">GetDaemonHealth</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1398"></a><span class="ln">1398</span>      <span class="hljs-title">GetProcessTelemetry</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span> } <span class="hljs-symbol">:</span> <span class="hljs-title">McpContext</span>
<a id="L1399"></a><span class="ln">1399</span>  
<a id="L1400"></a><span class="ln">1400</span>  <span class="hljs-comment">/// Create a McpContext with a custom session ID backed by the global shared actor</span>
<a id="L1401"></a><span class="ln">1401</span>  <span class="hljs-keyword">let</span> sharedCtxWith (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">=</span>
<a id="L1402"></a><span class="ln">1402</span>    <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> globalActorResult.<span class="hljs-title">Value</span>
<a id="L1403"></a><span class="ln">1403</span>    <span class="hljs-keyword">let</span> sessionMap <span class="hljs-symbol">=</span> <span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>()
<a id="L1404"></a><span class="ln">1404</span>    sessionMap.[<span class="hljs-string">&quot;test&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId
<a id="L1405"></a><span class="ln">1405</span>    { <span class="hljs-title">FrictionStore</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (tempFrictionStore())
<a id="L1406"></a><span class="ln">1406</span>      <span class="hljs-title">DiagnosticsChanged</span> <span class="hljs-symbol">=</span> result.<span class="hljs-title">DiagnosticsChanged</span>
<a id="L1407"></a><span class="ln">1407</span>      <span class="hljs-title">StateChanged</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1408"></a><span class="ln">1408</span>      <span class="hljs-title">SessionOps</span> <span class="hljs-symbol">=</span> mkTestSessionOps result sessionId
<a id="L1409"></a><span class="ln">1409</span>      <span class="hljs-title">SessionMap</span> <span class="hljs-symbol">=</span> sessionMap
<a id="L1410"></a><span class="ln">1410</span>      <span class="hljs-title">McpPort</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L1411"></a><span class="ln">1411</span>      <span class="hljs-title">Dispatch</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1412"></a><span class="ln">1412</span>      <span class="hljs-title">GetElmModel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1413"></a><span class="ln">1413</span>      <span class="hljs-title">GetElmRegions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1414"></a><span class="ln">1414</span>      <span class="hljs-title">GetWarmupContext</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1415"></a><span class="ln">1415</span>      <span class="hljs-title">GetFeatureState</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">RecordEval</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1416"></a><span class="ln">1416</span>      <span class="hljs-title">ActivityTracker</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">AgentActivityTracker</span>.create()
<a id="L1417"></a><span class="ln">1417</span>      <span class="hljs-title">LiveBindings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1418"></a><span class="ln">1418</span>      <span class="hljs-title">CohortSupport</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">CohortOwners</span>.<span class="hljs-title">Wiring</span>.<span class="hljs-title">Unwired</span>
<a id="L1419"></a><span class="ln">1419</span>      <span class="hljs-title">GetDaemonHealth</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1420"></a><span class="ln">1420</span>      <span class="hljs-title">GetProcessTelemetry</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span> } <span class="hljs-symbol">:</span> <span class="hljs-title">McpContext</span>
<a id="L1421"></a><span class="ln">1421</span>  
</pre></body></html>