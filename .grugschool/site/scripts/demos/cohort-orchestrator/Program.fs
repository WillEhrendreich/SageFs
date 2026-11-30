<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/demos/cohort-orchestrator/Program.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/demos/cohort-orchestrator/Program.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Orchestrator for the COHORT landing-gate demo recording.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Two subcommands, run by `drive-cohort.fsx`:</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">///   setup-fixture --dir DIR</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">///     Creates the throwaway temp git repo + real, tiny, PREBUILT Expecto</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///     fixture project the beats below drive, exactly the discipline</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///     `CohortLandingGateIntegrationTests.fs` documents in its own header</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">///     (&quot;WHY THE FIXTURE COMMITS bin/obj&quot;, &quot;WHY THE FIXTURE PINS AN SDK&quot;)</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///     — a fresh git WORKTREE never inherits the previous checkout&#39;s</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///     untracked bin/obj, and SageFs never runs `dotnet build` itself at</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">///     session-create time, so an unbuilt fixture would race warmup.</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">///</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///   run-beats --mcp-port N --main-repo DIR</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///     Connects TWO real MCP client connections (&quot;alice&quot;, &quot;bob&quot;) to the</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">///     already-running isolated daemon rooted at DIR, and drives the five</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">///     demo beats end to end:</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///       1. join_cohort x2 — alice first, becomes Conductor.</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">///       2. Disjoint acquire_claim x2, then bob&#39;s claim on alice&#39;s file is</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///          rejected as a CONFLICT.</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">///       3. alice (conductor) set_integration_ref HEAD; enable live testing</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///          on the real integration session; wait for a real green</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///          baseline.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///       4. alice lands a GOOD change (a second passing test) through the</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///          real `cohortLandingPerformer` pipeline — Queued -&gt; Rebasing -&gt;</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///          Verifying -&gt; Landed.</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///       5. bob re-acquires the now-released claim and lands a BREAKING</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///          change (`add` -&gt; `-`) that fails both discovered tests — the</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///          money shot: the git ref never advances, the landing shows</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///          Blocked/FailingTests, and the claim stays Held. No human in</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///          the loop rejected it; the real, discovered, failing test did.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">///</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// Every helper here mirrors (not imports — this is standalone demo</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// tooling, not test code) `SageFs.Tests/CohortLandingGateIntegrationTests.fs`</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// and `SageFs.Tests/CohortDogfoodIntegrationTests.fs`, which are the</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// proven, CI-passing shape of this exact flow. Camera pauses</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// (`--pause-seconds`) are inserted between beats purely for the</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// recording — they play no role in correctness.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CohortOrchestrator</span>.<span class="hljs-title">Program</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">ModelContextProtocol</span>.<span class="hljs-title">Client</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">ModelContextProtocol</span>.<span class="hljs-title">Protocol</span>
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">// ───────────────────────── git + fixture plumbing ─────────────────────────</span>
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> git (dir<span class="hljs-symbol">:</span> string) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>    task {
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-title">ProcessStartInfo</span>(
<a id="L58"></a><span class="ln">  58</span>          <span class="hljs-string">&quot;git&quot;</span>,
<a id="L59"></a><span class="ln">  59</span>          <span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L60"></a><span class="ln">  60</span>          <span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L61"></a><span class="ln">  61</span>          <span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>,
<a id="L62"></a><span class="ln">  62</span>          <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> dir)
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-keyword">for</span> a <span class="hljs-keyword">in</span> args <span class="hljs-keyword">do</span> psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span> a
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Process</span>(<span class="hljs-title">StartInfo</span> <span class="hljs-symbol">=</span> psi)
<a id="L65"></a><span class="ln">  65</span>      proc.<span class="hljs-title">Start</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> stdout <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> stderr <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> proc.<span class="hljs-title">WaitForExitAsync</span>()
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-keyword">match</span> proc.<span class="hljs-title">ExitCode</span> <span class="hljs-keyword">with</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> stdout.<span class="hljs-title">Trim</span>()
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> failwithf <span class="hljs-string">&quot;git %s failed (%d) in %s: %s&quot;</span> (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &quot;</span> args) code dir stderr
<a id="L72"></a><span class="ln">  72</span>    }
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeAndCommit (dir<span class="hljs-symbol">:</span> string) (relPath<span class="hljs-symbol">:</span> string) (content<span class="hljs-symbol">:</span> string) (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>    task {
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, relPath)
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-keyword">let</span> parent <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> full
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> parent) <span class="hljs-keyword">then</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> parent <span class="hljs-symbol">|&gt;</span> ignore
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(full, content)
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;add&quot;</span>; relPath ]
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;commit&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; <span class="hljs-string">&quot;-m&quot;</span>; message ]
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> git dir [ <span class="hljs-string">&quot;rev-parse&quot;</span>; <span class="hljs-string">&quot;HEAD&quot;</span> ]
<a id="L83"></a><span class="ln">  83</span>    }
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> commitStaged (dir<span class="hljs-symbol">:</span> string) (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L86"></a><span class="ln">  86</span>    task {
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;commit&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; <span class="hljs-string">&quot;-m&quot;</span>; message ]
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> git dir [ <span class="hljs-string">&quot;rev-parse&quot;</span>; <span class="hljs-string">&quot;HEAD&quot;</span> ]
<a id="L89"></a><span class="ln">  89</span>    }
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> dotnetBuildQuiet (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L92"></a><span class="ln">  92</span>    task {
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-title">ProcessStartInfo</span>(
<a id="L95"></a><span class="ln">  95</span>          <span class="hljs-string">&quot;dotnet&quot;</span>,
<a id="L96"></a><span class="ln">  96</span>          <span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L97"></a><span class="ln">  97</span>          <span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L98"></a><span class="ln">  98</span>          <span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>,
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> dir)
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">for</span> a <span class="hljs-keyword">in</span> [ <span class="hljs-string">&quot;build&quot;</span>; <span class="hljs-string">&quot;-v:q&quot;</span>; <span class="hljs-string">&quot;--nologo&quot;</span> ] <span class="hljs-keyword">do</span> psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span> a
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Process</span>(<span class="hljs-title">StartInfo</span> <span class="hljs-symbol">=</span> psi)
<a id="L102"></a><span class="ln"> 102</span>      proc.<span class="hljs-title">Start</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> stdout <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> stderr <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> proc.<span class="hljs-title">WaitForExitAsync</span>()
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-keyword">match</span> proc.<span class="hljs-title">ExitCode</span> <span class="hljs-keyword">with</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> ()
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> failwithf <span class="hljs-string">&quot;dotnet build failed (%d) in %s:\n%s\n%s&quot;</span> code dir stdout stderr
<a id="L109"></a><span class="ln"> 109</span>    }
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-comment">/// Same fixture shape as CohortLandingGateIntegrationTests.fs&#39;s</span>
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-comment">/// writeFixtureSources: `add a b = a + b` + one seeded passing test. See</span>
<a id="L113"></a><span class="ln"> 113</span>  <span class="hljs-comment">/// that file&#39;s header for why bin/obj get committed and why an SDK is</span>
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// pinned via global.json.</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeFixtureSources (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> fsproj <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-string">&quot;&lt;Project Sdk=\&quot;Microsoft.NET.Sdk\&quot;&gt;\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-string">&quot;  &lt;PropertyGroup&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-string">&quot;    &lt;OutputType&gt;Exe&lt;/OutputType&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-string">&quot;    &lt;TargetFramework&gt;net10.0&lt;/TargetFramework&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-string">&quot;    &lt;GenerateProgramFile&gt;false&lt;/GenerateProgramFile&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-string">&quot;  &lt;/PropertyGroup&gt;\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-string">&quot;  &lt;ItemGroup&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-string">&quot;    &lt;Compile Include=\&quot;UtilTests.fs\&quot; /&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-string">&quot;    &lt;Compile Include=\&quot;Program.fs\&quot; /&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-string">&quot;  &lt;/ItemGroup&gt;\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-string">&quot;  &lt;ItemGroup&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-string">&quot;    &lt;PackageReference Include=\&quot;Expecto\&quot; Version=\&quot;11.0.0-alpha8\&quot; /&gt;\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-string">&quot;  &lt;/ItemGroup&gt;\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-string">&quot;&lt;/Project&gt;\n&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-keyword">let</span> utilTests <span class="hljs-symbol">=</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-string">&quot;module Fixture.UtilTests\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-string">&quot;open Expecto\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-string">&quot;open Expecto.Flip\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-string">&quot;let add a b = a + b\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-string">&quot;[&lt;Tests&gt;]\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-string">&quot;let tests =\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-string">&quot;  testList \&quot;Fixture.Util\&quot; [\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-string">&quot;    test \&quot;add 2 2 = 4\&quot; {\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-string">&quot;      add 2 2 |&gt; Expect.equal \&quot;2+2=4\&quot; 4\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-string">&quot;    }\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-string">&quot;  ]\n&quot;</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-keyword">let</span> program <span class="hljs-symbol">=</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-string">&quot;module Fixture.Program\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-string">&quot;open Expecto\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-string">&quot;[&lt;EntryPoint&gt;]\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-string">&quot;let main argv =\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-string">&quot;  Tests.runTestsWithCLIArgs [] argv UtilTests.tests\n&quot;</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">let</span> globalJson <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-string">&quot;{\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-string">&quot;  \&quot;sdk\&quot;: {\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-string">&quot;    \&quot;version\&quot;: \&quot;10.0.100\&quot;,\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-string">&quot;    \&quot;rollForward\&quot;: \&quot;latestFeature\&quot;,\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-string">&quot;    \&quot;allowPrerelease\&quot;: false\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-string">&quot;  }\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-string">&quot;}\n&quot;</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;global.json&quot;</span>), globalJson)
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;Fixture.fsproj&quot;</span>), fsproj)
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;UtilTests.fs&quot;</span>), utilTests)
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;Program.fs&quot;</span>), program)
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> setupFixture (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>    task {
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> dir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;init&quot;</span>; <span class="hljs-string">&quot;--quiet&quot;</span>; <span class="hljs-string">&quot;-b&quot;</span>; <span class="hljs-string">&quot;main&quot;</span> ]
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;config&quot;</span>; <span class="hljs-string">&quot;user.email&quot;</span>; <span class="hljs-string">&quot;sagefs-cohort-demo@example.com&quot;</span> ]
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;config&quot;</span>; <span class="hljs-string">&quot;user.name&quot;</span>; <span class="hljs-string">&quot;SageFs Cohort Demo&quot;</span> ]
<a id="L168"></a><span class="ln"> 168</span>      writeFixtureSources dir
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> dotnetBuildQuiet dir
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git dir [ <span class="hljs-string">&quot;add&quot;</span>; <span class="hljs-string">&quot;-A&quot;</span> ]
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> commitStaged dir <span class="hljs-string">&quot;base: real Expecto test project, prebuilt (see CohortLandingGateIntegrationTests.fs header)&quot;</span>
<a id="L172"></a><span class="ln"> 172</span>      ()
<a id="L173"></a><span class="ln"> 173</span>    }
<a id="L174"></a><span class="ln"> 174</span>  
<a id="L175"></a><span class="ln"> 175</span>  <span class="hljs-comment">// ───────────────────────────── MCP plumbing ────────────────────────────────</span>
<a id="L176"></a><span class="ln"> 176</span>  
<a id="L177"></a><span class="ln"> 177</span>  <span class="hljs-comment">/// The tool&#39;s own answer: the first text block. The daemon&#39;s event echo is a later block of its own.</span>
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> textOf (result<span class="hljs-symbol">:</span> <span class="hljs-title">CallToolResult</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>    result.<span class="hljs-title">Content</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose (<span class="hljs-keyword">function</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">TextContentBlock</span> <span class="hljs-keyword">as</span> t <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> t.<span class="hljs-title">Text</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryHead
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> connect (port<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">McpClient</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-keyword">let</span> opts <span class="hljs-symbol">=</span> <span class="hljs-title">HttpClientTransportOptions</span>(<span class="hljs-title">Endpoint</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Uri</span>(sprintf <span class="hljs-string">&quot;http://localhost:%d/&quot;</span> port))
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-keyword">let</span> transport <span class="hljs-symbol">=</span> <span class="hljs-title">HttpClientTransport</span>(opts, (<span class="hljs-keyword">null</span><span class="hljs-symbol">:</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Logging</span>.<span class="hljs-title">ILoggerFactory</span>))
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-title">McpClient</span>.<span class="hljs-title">CreateAsync</span>(transport, <span class="hljs-keyword">null</span>, <span class="hljs-keyword">null</span>, <span class="hljs-title">CancellationToken</span>.<span class="hljs-title">None</span>)
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> callTool (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) (name<span class="hljs-symbol">:</span> string) (args<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>    task {
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> client.<span class="hljs-title">CallToolAsync</span>(name, readOnlyDict args, <span class="hljs-keyword">null</span>, <span class="hljs-keyword">null</span>, <span class="hljs-title">CancellationToken</span>.<span class="hljs-title">None</span>)
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-keyword">return</span> textOf result
<a id="L193"></a><span class="ln"> 193</span>    }
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> joinCohort (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) (agentName<span class="hljs-symbol">:</span> string) (role<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>    callTool client <span class="hljs-string">&quot;join_cohort&quot;</span> [ <span class="hljs-string">&quot;agentName&quot;</span>, box agentName; <span class="hljs-string">&quot;role&quot;</span>, box role ]
<a id="L197"></a><span class="ln"> 197</span>  
<a id="L198"></a><span class="ln"> 198</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> getCohortStatus (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) <span class="hljs-symbol">=</span> callTool client <span class="hljs-string">&quot;get_cohort_status&quot;</span> []
<a id="L199"></a><span class="ln"> 199</span>  
<a id="L200"></a><span class="ln"> 200</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> acquireClaim (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) (agentName<span class="hljs-symbol">:</span> string) (scope<span class="hljs-symbol">:</span> string) (purpose<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L201"></a><span class="ln"> 201</span>    callTool client <span class="hljs-string">&quot;acquire_claim&quot;</span> [ <span class="hljs-string">&quot;agentName&quot;</span>, box agentName; <span class="hljs-string">&quot;scope&quot;</span>, box scope; <span class="hljs-string">&quot;purpose&quot;</span>, box purpose ]
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> setIntegrationRef (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) (agentName<span class="hljs-symbol">:</span> string) (integrationRef<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>    callTool client <span class="hljs-string">&quot;set_integration_ref&quot;</span> [ <span class="hljs-string">&quot;agentName&quot;</span>, box agentName; <span class="hljs-string">&quot;integrationRef&quot;</span>, box integrationRef ]
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> requestLanding (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) (agentName<span class="hljs-symbol">:</span> string) (claims<span class="hljs-symbol">:</span> string) (commits<span class="hljs-symbol">:</span> string) (statement<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L207"></a><span class="ln"> 207</span>    callTool client <span class="hljs-string">&quot;request_landing&quot;</span> [ <span class="hljs-string">&quot;agentName&quot;</span>, box agentName; <span class="hljs-string">&quot;claims&quot;</span>, box claims; <span class="hljs-string">&quot;commits&quot;</span>, box commits; <span class="hljs-string">&quot;statement&quot;</span>, box statement ]
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> listSessions (client<span class="hljs-symbol">:</span> <span class="hljs-title">McpClient</span>) <span class="hljs-symbol">=</span> callTool client <span class="hljs-string">&quot;list_sessions&quot;</span> []
<a id="L210"></a><span class="ln"> 210</span>  
<a id="L211"></a><span class="ln"> 211</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> claimIdAndFenceFromAcquireResult (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> int64 <span class="hljs-symbol">=</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-keyword">let</span> idMarker <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Acquired claim &quot;</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-keyword">let</span> idStart <span class="hljs-symbol">=</span> text.<span class="hljs-title">IndexOf</span> idMarker
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-keyword">if</span> idStart <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> failwithf <span class="hljs-string">&quot;acquire_claim did not report success: %s&quot;</span> text
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-keyword">let</span> afterId <span class="hljs-symbol">=</span> idStart <span class="hljs-symbol">+</span> idMarker.<span class="hljs-title">Length</span>
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-keyword">let</span> idStop <span class="hljs-symbol">=</span> text.<span class="hljs-title">IndexOf</span>(&#39; &#39;, afterId)
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-keyword">let</span> claimId <span class="hljs-symbol">=</span> text.<span class="hljs-title">Substring</span>(afterId, idStop <span class="hljs-symbol">-</span> afterId)
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-keyword">let</span> fenceMarker <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;fence=&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-keyword">let</span> fenceStart <span class="hljs-symbol">=</span> text.<span class="hljs-title">IndexOf</span>(fenceMarker, idStop)
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-keyword">if</span> fenceStart <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> failwithf <span class="hljs-string">&quot;acquire_claim result carried no fence: %s&quot;</span> text
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-keyword">let</span> afterFence <span class="hljs-symbol">=</span> fenceStart <span class="hljs-symbol">+</span> fenceMarker.<span class="hljs-title">Length</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-keyword">let</span> fenceStop <span class="hljs-symbol">=</span> text.<span class="hljs-title">IndexOf</span>(&#39;)&#39;, afterFence)
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">let</span> fence <span class="hljs-symbol">=</span> <span class="hljs-title">Int64</span>.<span class="hljs-title">Parse</span>(text.<span class="hljs-title">Substring</span>(afterFence, fenceStop <span class="hljs-symbol">-</span> afterFence))
<a id="L224"></a><span class="ln"> 224</span>    claimId, fence
<a id="L225"></a><span class="ln"> 225</span>  
<a id="L226"></a><span class="ln"> 226</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> worktreeBranchAndSessionFromSetIntegrationRefResult (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-keyword">let</span> extract (marker<span class="hljs-symbol">:</span> string) (stopAtSpace<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L228"></a><span class="ln"> 228</span>      <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> text.<span class="hljs-title">IndexOf</span> marker
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-keyword">if</span> start <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> failwithf <span class="hljs-string">&quot;set_integration_ref result missing &#39;%s&#39;: %s&quot;</span> marker text
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">let</span> afterMarker <span class="hljs-symbol">=</span> start <span class="hljs-symbol">+</span> marker.<span class="hljs-title">Length</span>
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-keyword">let</span> stop <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-keyword">match</span> stopAtSpace <span class="hljs-keyword">with</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> text.<span class="hljs-title">Length</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L235"></a><span class="ln"> 235</span>          <span class="hljs-keyword">let</span> space <span class="hljs-symbol">=</span> text.<span class="hljs-title">IndexOf</span>(&#39; &#39;, afterMarker)
<a id="L236"></a><span class="ln"> 236</span>          <span class="hljs-keyword">if</span> space <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> text.<span class="hljs-title">Length</span> <span class="hljs-keyword">else</span> space
<a id="L237"></a><span class="ln"> 237</span>      text.<span class="hljs-title">Substring</span>(afterMarker, stop <span class="hljs-symbol">-</span> afterMarker)
<a id="L238"></a><span class="ln"> 238</span>    extract <span class="hljs-string">&quot;worktree=&quot;</span> <span class="hljs-literal">true</span>, extract <span class="hljs-string">&quot;branch=&quot;</span> <span class="hljs-literal">true</span>, extract <span class="hljs-string">&quot;session=&quot;</span> <span class="hljs-literal">false</span>
<a id="L239"></a><span class="ln"> 239</span>  
<a id="L240"></a><span class="ln"> 240</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isSessionReady (sessionId<span class="hljs-symbol">:</span> string) (listSessionsText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L241"></a><span class="ln"> 241</span>    listSessionsText.<span class="hljs-title">Contains</span> sessionId <span class="hljs-symbol">&amp;&amp;</span> listSessionsText.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot; Ready &quot;</span>
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>  <span class="hljs-comment">// Iterative — not `let rec ... return! self` — a stack-safety lesson this</span>
<a id="L244"></a><span class="ln"> 244</span>  <span class="hljs-comment">// repo already paid for (the Gap 3 flake: a recursive task-CE poll unwinds</span>
<a id="L245"></a><span class="ln"> 245</span>  <span class="hljs-comment">// completion through every frame, and F# task does not trampoline return!,</span>
<a id="L246"></a><span class="ln"> 246</span>  <span class="hljs-comment">// so a slow run needing many iterations can overflow the stack).</span>
<a id="L247"></a><span class="ln"> 247</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> waitUntil (deadline<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (describe<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> string) (check<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>    task {
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> satisfied <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> satisfied <span class="hljs-keyword">do</span>
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> ok <span class="hljs-symbol">=</span> check ()
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-keyword">if</span> ok <span class="hljs-keyword">then</span> satisfied <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-keyword">elif</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> <span class="hljs-symbol">&gt;</span> deadline <span class="hljs-keyword">then</span> failwithf <span class="hljs-string">&quot;condition not met within timeout: %s&quot;</span> (describe ())
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-keyword">else</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> <span class="hljs-number">250</span>
<a id="L255"></a><span class="ln"> 255</span>    }
<a id="L256"></a><span class="ln"> 256</span>  
<a id="L257"></a><span class="ln"> 257</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pollForUpTo (deadline<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (probe<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;a option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;a option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L258"></a><span class="ln"> 258</span>    task {
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> finished <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L261"></a><span class="ln"> 261</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> finished <span class="hljs-keyword">do</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> r <span class="hljs-symbol">=</span> probe ()
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-keyword">match</span> r <span class="hljs-keyword">with</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> result <span class="hljs-symbol">&lt;-</span> r; finished <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L266"></a><span class="ln"> 266</span>          <span class="hljs-keyword">if</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> <span class="hljs-symbol">&gt;</span> deadline <span class="hljs-keyword">then</span> finished <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L267"></a><span class="ln"> 267</span>          <span class="hljs-keyword">else</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> <span class="hljs-number">500</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-keyword">return</span> result
<a id="L269"></a><span class="ln"> 269</span>    }
<a id="L270"></a><span class="ln"> 270</span>  
<a id="L271"></a><span class="ln"> 271</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> seconds (n<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">AddSeconds</span> n
<a id="L272"></a><span class="ln"> 272</span>  
<a id="L273"></a><span class="ln"> 273</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> lineFor (status<span class="hljs-symbol">:</span> string) (id<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L274"></a><span class="ln"> 274</span>    status.<span class="hljs-title">Split</span>(&#39;\n&#39;)
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFind (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> line.<span class="hljs-title">Contains</span> id)
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultWith (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;no line in get_cohort_status mentions &#39;%s&#39;. Status:\n%s&quot;</span> id status)
<a id="L277"></a><span class="ln"> 277</span>  
<a id="L278"></a><span class="ln"> 278</span>  <span class="hljs-comment">// ── Raw HTTP against the live-testing routes (no MCP tool for these in v1</span>
<a id="L279"></a><span class="ln"> 279</span>  <span class="hljs-comment">//    — see CohortLandingGateIntegrationTests.fs) ──</span>
<a id="L280"></a><span class="ln"> 280</span>  
<a id="L281"></a><span class="ln"> 281</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">LiveSnapshot</span> <span class="hljs-symbol">=</span> {
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-title">DiscoveryState</span><span class="hljs-symbol">:</span> string
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-title">Total</span><span class="hljs-symbol">:</span> int
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-title">Passed</span><span class="hljs-symbol">:</span> int
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-title">Failed</span><span class="hljs-symbol">:</span> int
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-title">Running</span><span class="hljs-symbol">:</span> int
<a id="L287"></a><span class="ln"> 287</span>  }
<a id="L288"></a><span class="ln"> 288</span>  
<a id="L289"></a><span class="ln"> 289</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> postJson (http<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>) (path<span class="hljs-symbol">:</span> string) (payload<span class="hljs-symbol">:</span> obj) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>int <span class="hljs-symbol">*</span> string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L290"></a><span class="ln"> 290</span>    task {
<a id="L291"></a><span class="ln"> 291</span>      <span class="hljs-keyword">let</span> json <span class="hljs-symbol">=</span> <span class="hljs-title">JsonSerializer</span>.<span class="hljs-title">Serialize</span> payload
<a id="L292"></a><span class="ln"> 292</span>      <span class="hljs-keyword">use</span> content <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StringContent</span>(json, <span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>, <span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L293"></a><span class="ln"> 293</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> http.<span class="hljs-title">PostAsync</span>(path, content)
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-keyword">return</span> int resp.<span class="hljs-title">StatusCode</span>, body
<a id="L296"></a><span class="ln"> 296</span>    }
<a id="L297"></a><span class="ln"> 297</span>  
<a id="L298"></a><span class="ln"> 298</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> getLiveSnapshot (http<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LiveSnapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L299"></a><span class="ln"> 299</span>    task {
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> http.<span class="hljs-title">GetAsync</span> <span class="hljs-string">&quot;/api/live-testing/status&quot;</span>
<a id="L301"></a><span class="ln"> 301</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L302"></a><span class="ln"> 302</span>      <span class="hljs-keyword">if</span> int resp.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">200</span> <span class="hljs-keyword">then</span>
<a id="L303"></a><span class="ln"> 303</span>        failwithf <span class="hljs-string">&quot;GET /api/live-testing/status returned %d: %s&quot;</span> (int resp.<span class="hljs-title">StatusCode</span>) body
<a id="L304"></a><span class="ln"> 304</span>      <span class="hljs-keyword">use</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(body<span class="hljs-symbol">:</span> string)
<a id="L305"></a><span class="ln"> 305</span>      <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L306"></a><span class="ln"> 306</span>      <span class="hljs-keyword">let</span> summary <span class="hljs-symbol">=</span> root.<span class="hljs-title">GetProperty</span> <span class="hljs-string">&quot;Summary&quot;</span>
<a id="L307"></a><span class="ln"> 307</span>      <span class="hljs-keyword">return</span> {
<a id="L308"></a><span class="ln"> 308</span>        <span class="hljs-title">DiscoveryState</span> <span class="hljs-symbol">=</span> root.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;DiscoveryState&quot;</span>).<span class="hljs-title">GetString</span>()
<a id="L309"></a><span class="ln"> 309</span>        <span class="hljs-title">Total</span> <span class="hljs-symbol">=</span> summary.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;Total&quot;</span>).<span class="hljs-title">GetInt32</span>()
<a id="L310"></a><span class="ln"> 310</span>        <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> summary.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;Passed&quot;</span>).<span class="hljs-title">GetInt32</span>()
<a id="L311"></a><span class="ln"> 311</span>        <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> summary.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;Failed&quot;</span>).<span class="hljs-title">GetInt32</span>()
<a id="L312"></a><span class="ln"> 312</span>        <span class="hljs-title">Running</span> <span class="hljs-symbol">=</span> summary.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;Running&quot;</span>).<span class="hljs-title">GetInt32</span>()
<a id="L313"></a><span class="ln"> 313</span>      }
<a id="L314"></a><span class="ln"> 314</span>    }
<a id="L315"></a><span class="ln"> 315</span>  
<a id="L316"></a><span class="ln"> 316</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> waitForLiveSnapshot
<a id="L317"></a><span class="ln"> 317</span>    (http<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>)
<a id="L318"></a><span class="ln"> 318</span>    (deadline<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L319"></a><span class="ln"> 319</span>    (describe<span class="hljs-symbol">:</span> string)
<a id="L320"></a><span class="ln"> 320</span>    (predicate<span class="hljs-symbol">:</span> <span class="hljs-title">LiveSnapshot</span> <span class="hljs-symbol">-&gt;</span> bool)
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LiveSnapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L322"></a><span class="ln"> 322</span>    task {
<a id="L323"></a><span class="ln"> 323</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> found <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L324"></a><span class="ln"> 324</span>      <span class="hljs-keyword">while</span> <span class="hljs-title">Option</span>.isNone found <span class="hljs-keyword">do</span>
<a id="L325"></a><span class="ln"> 325</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> snap <span class="hljs-symbol">=</span> getLiveSnapshot http
<a id="L326"></a><span class="ln"> 326</span>        <span class="hljs-keyword">if</span> predicate snap <span class="hljs-keyword">then</span> found <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> snap
<a id="L327"></a><span class="ln"> 327</span>        <span class="hljs-keyword">elif</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> <span class="hljs-symbol">&gt;</span> deadline <span class="hljs-keyword">then</span> failwithf <span class="hljs-string">&quot;live-testing status never satisfied &#39;%s&#39; within timeout. Last snapshot: %A&quot;</span> describe snap
<a id="L328"></a><span class="ln"> 328</span>        <span class="hljs-keyword">else</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> <span class="hljs-number">500</span>
<a id="L329"></a><span class="ln"> 329</span>      <span class="hljs-keyword">return</span> found.<span class="hljs-title">Value</span>
<a id="L330"></a><span class="ln"> 330</span>    }
<a id="L331"></a><span class="ln"> 331</span>  
<a id="L332"></a><span class="ln"> 332</span>  <span class="hljs-comment">// ───────────────────────── console/camera plumbing ─────────────────────────</span>
<a id="L333"></a><span class="ln"> 333</span>  
<a id="L334"></a><span class="ln"> 334</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> <span class="hljs-keyword">private</span> pauseSeconds <span class="hljs-symbol">=</span> <span class="hljs-number">3.0</span>
<a id="L335"></a><span class="ln"> 335</span>  
<a id="L336"></a><span class="ln"> 336</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> beat (n<span class="hljs-symbol">:</span> int) (title<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L337"></a><span class="ln"> 337</span>    task {
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>()
<a id="L339"></a><span class="ln"> 339</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;══════════════════════════════════════════════════════════════&quot;</span>)
<a id="L340"></a><span class="ln"> 340</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;BEAT %d — %s&quot;</span> n title)
<a id="L341"></a><span class="ln"> 341</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;══════════════════════════════════════════════════════════════&quot;</span>)
<a id="L342"></a><span class="ln"> 342</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">Flush</span>()
<a id="L343"></a><span class="ln"> 343</span>    }
<a id="L344"></a><span class="ln"> 344</span>  
<a id="L345"></a><span class="ln"> 345</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> show (label<span class="hljs-symbol">:</span> string) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L346"></a><span class="ln"> 346</span>    task {
<a id="L347"></a><span class="ln"> 347</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;--- %s ---&quot;</span> label)
<a id="L348"></a><span class="ln"> 348</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(text)
<a id="L349"></a><span class="ln"> 349</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">Flush</span>()
<a id="L350"></a><span class="ln"> 350</span>    }
<a id="L351"></a><span class="ln"> 351</span>  
<a id="L352"></a><span class="ln"> 352</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> camera (secs<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L353"></a><span class="ln"> 353</span>    task {
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;[camera pause %.1fs]&quot;</span> secs)
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">Flush</span>()
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span>(<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> secs)
<a id="L357"></a><span class="ln"> 357</span>    }
<a id="L358"></a><span class="ln"> 358</span>  
<a id="L359"></a><span class="ln"> 359</span>  <span class="hljs-comment">// ─────────────────────────────── beats ──────────────────────────────────</span>
<a id="L360"></a><span class="ln"> 360</span>  
<a id="L361"></a><span class="ln"> 361</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runBeats (mcpPort<span class="hljs-symbol">:</span> int) (mainRepo<span class="hljs-symbol">:</span> string) (gateTimeoutSeconds<span class="hljs-symbol">:</span> float) (sessionFile<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L362"></a><span class="ln"> 362</span>    task {
<a id="L363"></a><span class="ln"> 363</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> failures <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L364"></a><span class="ln"> 364</span>      <span class="hljs-keyword">let</span> assertTrue (msg<span class="hljs-symbol">:</span> string) (cond<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L365"></a><span class="ln"> 365</span>        <span class="hljs-keyword">if</span> cond <span class="hljs-keyword">then</span> <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;  [OK] %s&quot;</span> msg)
<a id="L366"></a><span class="ln"> 366</span>        <span class="hljs-keyword">else</span>
<a id="L367"></a><span class="ln"> 367</span>          failures <span class="hljs-symbol">&lt;-</span> failures <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L368"></a><span class="ln"> 368</span>          <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;  [FAIL] %s&quot;</span> msg)
<a id="L369"></a><span class="ln"> 369</span>  
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> alice <span class="hljs-symbol">=</span> connect mcpPort
<a id="L371"></a><span class="ln"> 371</span>      <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> bob <span class="hljs-symbol">=</span> connect mcpPort
<a id="L372"></a><span class="ln"> 372</span>      <span class="hljs-keyword">let</span> http <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpClient</span>()
<a id="L373"></a><span class="ln"> 373</span>      http.<span class="hljs-title">BaseAddress</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Uri</span>(sprintf <span class="hljs-string">&quot;http://localhost:%d&quot;</span> mcpPort)
<a id="L374"></a><span class="ln"> 374</span>  
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-comment">// ── Beat 1: join_cohort x2, alice becomes conductor ──</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> beat <span class="hljs-number">1</span> <span class="hljs-string">&quot;alice and bob join the cohort — alice becomes Conductor&quot;</span>
<a id="L377"></a><span class="ln"> 377</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> aliceJoin <span class="hljs-symbol">=</span> joinCohort alice <span class="hljs-string">&quot;alice&quot;</span> <span class="hljs-string">&quot;Implementer&quot;</span>
<a id="L378"></a><span class="ln"> 378</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;join_cohort(alice)&quot;</span> aliceJoin
<a id="L379"></a><span class="ln"> 379</span>      assertTrue <span class="hljs-string">&quot;alice becomes conductor as the sole first joiner&quot;</span> (aliceJoin.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;You are the conductor&quot;</span>)
<a id="L380"></a><span class="ln"> 380</span>  
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> bobJoin <span class="hljs-symbol">=</span> joinCohort bob <span class="hljs-string">&quot;bob&quot;</span> <span class="hljs-string">&quot;Implementer&quot;</span>
<a id="L382"></a><span class="ln"> 382</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;join_cohort(bob)&quot;</span> bobJoin
<a id="L383"></a><span class="ln"> 383</span>      assertTrue <span class="hljs-string">&quot;bob does not become conductor&quot;</span> (<span class="hljs-keyword">not</span> (bobJoin.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;You are the conductor&quot;</span>))
<a id="L384"></a><span class="ln"> 384</span>  
<a id="L385"></a><span class="ln"> 385</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> statusAfterJoin <span class="hljs-symbol">=</span> getCohortStatus alice
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;get_cohort_status&quot;</span> statusAfterJoin
<a id="L387"></a><span class="ln"> 387</span>      assertTrue <span class="hljs-string">&quot;status lists both members&quot;</span> (statusAfterJoin.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;Members (2):&quot;</span>)
<a id="L388"></a><span class="ln"> 388</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> camera pauseSeconds
<a id="L389"></a><span class="ln"> 389</span>  
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-comment">// ── Beat 2: disjoint claims, then a real conflict ──</span>
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> beat <span class="hljs-number">2</span> <span class="hljs-string">&quot;disjoint claims light up the territory map, then bob&#39;s claim on alice&#39;s file is REJECTED&quot;</span>
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> aliceAcquire <span class="hljs-symbol">=</span> acquireClaim alice <span class="hljs-string">&quot;alice&quot;</span> <span class="hljs-string">&quot;file:UtilTests.fs&quot;</span> <span class="hljs-string">&quot;extend Util.fs test coverage&quot;</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;acquire_claim(alice, file:UtilTests.fs)&quot;</span> aliceAcquire
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-keyword">let</span> claim1Id, claim1Fence <span class="hljs-symbol">=</span> claimIdAndFenceFromAcquireResult aliceAcquire
<a id="L395"></a><span class="ln"> 395</span>  
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> bobAcquire <span class="hljs-symbol">=</span> acquireClaim bob <span class="hljs-string">&quot;bob&quot;</span> <span class="hljs-string">&quot;file:member-b.fs&quot;</span> <span class="hljs-string">&quot;stake out a disjoint file&quot;</span>
<a id="L397"></a><span class="ln"> 397</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;acquire_claim(bob, file:member-b.fs)&quot;</span> bobAcquire
<a id="L398"></a><span class="ln"> 398</span>      <span class="hljs-keyword">let</span> bobTerritoryClaimId, _ <span class="hljs-symbol">=</span> claimIdAndFenceFromAcquireResult bobAcquire
<a id="L399"></a><span class="ln"> 399</span>      assertTrue <span class="hljs-string">&quot;disjoint claims mint distinct ids&quot;</span> (claim1Id <span class="hljs-symbol">&lt;&gt;</span> bobTerritoryClaimId)
<a id="L400"></a><span class="ln"> 400</span>  
<a id="L401"></a><span class="ln"> 401</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> conflict <span class="hljs-symbol">=</span> acquireClaim bob <span class="hljs-string">&quot;bob&quot;</span> <span class="hljs-string">&quot;file:UtilTests.fs&quot;</span> <span class="hljs-string">&quot;try to steal alice&#39;s file&quot;</span>
<a id="L402"></a><span class="ln"> 402</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;acquire_claim(bob, file:UtilTests.fs) — CONFLICT&quot;</span> conflict
<a id="L403"></a><span class="ln"> 403</span>      assertTrue <span class="hljs-string">&quot;a claim over an already-held scope is refused, naming the holder&quot;</span> (conflict.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;is already claimed by&quot;</span>)
<a id="L404"></a><span class="ln"> 404</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> camera pauseSeconds
<a id="L405"></a><span class="ln"> 405</span>  
<a id="L406"></a><span class="ln"> 406</span>      <span class="hljs-comment">// ── Beat 3: conductor sets the integration ref; enable live testing; green baseline ──</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> beat <span class="hljs-number">3</span> <span class="hljs-string">&quot;alice (conductor) wires up the real integration worktree + session; live testing goes green&quot;</span>
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> setRefResult <span class="hljs-symbol">=</span> setIntegrationRef alice <span class="hljs-string">&quot;alice&quot;</span> <span class="hljs-string">&quot;HEAD&quot;</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;set_integration_ref(alice, HEAD)&quot;</span> setRefResult
<a id="L410"></a><span class="ln"> 410</span>      assertTrue <span class="hljs-string">&quot;set_integration_ref reports success&quot;</span> (setRefResult.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;Integration configured: head=&quot;</span>)
<a id="L411"></a><span class="ln"> 411</span>      <span class="hljs-keyword">let</span> worktree, branch, sessionId <span class="hljs-symbol">=</span> worktreeBranchAndSessionFromSetIntegrationRefResult setRefResult
<a id="L412"></a><span class="ln"> 412</span>      assertTrue <span class="hljs-string">&quot;the integration worktree really exists on disk&quot;</span> (<span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> worktree)
<a id="L413"></a><span class="ln"> 413</span>      assertTrue <span class="hljs-string">&quot;a real integration session was created&quot;</span> (<span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> sessionId))
<a id="L414"></a><span class="ln"> 414</span>      <span class="hljs-comment">// Hand the session id back to the driver script so it can navigate the</span>
<a id="L415"></a><span class="ln"> 415</span>      <span class="hljs-comment">// recorded chromium window to /dashboard?session=&lt;id&gt; — the cohort</span>
<a id="L416"></a><span class="ln"> 416</span>      <span class="hljs-comment">// panels only render inside a session view, not on the bare no-session</span>
<a id="L417"></a><span class="ln"> 417</span>      <span class="hljs-comment">// picker page (empirically confirmed via a screenshot probe).</span>
<a id="L418"></a><span class="ln"> 418</span>      sessionFile <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(p, sessionId))
<a id="L419"></a><span class="ln"> 419</span>  
<a id="L420"></a><span class="ln"> 420</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span>
<a id="L421"></a><span class="ln"> 421</span>        waitUntil (seconds <span class="hljs-number">180.0</span>)
<a id="L422"></a><span class="ln"> 422</span>          (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;session %s to reach Ready&quot;</span> sessionId)
<a id="L423"></a><span class="ln"> 423</span>          (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> task {
<a id="L424"></a><span class="ln"> 424</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> text <span class="hljs-symbol">=</span> listSessions alice
<a id="L425"></a><span class="ln"> 425</span>            <span class="hljs-keyword">return</span> isSessionReady sessionId text
<a id="L426"></a><span class="ln"> 426</span>          })
<a id="L427"></a><span class="ln"> 427</span>  
<a id="L428"></a><span class="ln"> 428</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> enableStatus, enableBody <span class="hljs-symbol">=</span> postJson http <span class="hljs-string">&quot;/api/live-testing/enable&quot;</span> {<span class="hljs-symbol">||</span>}
<a id="L429"></a><span class="ln"> 429</span>      assertTrue <span class="hljs-string">&quot;live testing enable succeeded&quot;</span> (enableStatus <span class="hljs-symbol">=</span> <span class="hljs-number">200</span>)
<a id="L430"></a><span class="ln"> 430</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> postJson http <span class="hljs-string">&quot;/api/live-testing/policy&quot;</span> {<span class="hljs-symbol">|</span> category <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;unit&quot;</span>; policy <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;every&quot;</span> <span class="hljs-symbol">|</span>}
<a id="L431"></a><span class="ln"> 431</span>  
<a id="L432"></a><span class="ln"> 432</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> discovered <span class="hljs-symbol">=</span>
<a id="L433"></a><span class="ln"> 433</span>        waitForLiveSnapshot http (seconds <span class="hljs-number">120.0</span>) <span class="hljs-string">&quot;baseline discovery finds the seeded test&quot;</span>
<a id="L434"></a><span class="ln"> 434</span>          (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">DiscoveryState</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ready_with_tests&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Total</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1</span>)
<a id="L435"></a><span class="ln"> 435</span>      assertTrue <span class="hljs-string">&quot;baseline discovers at least the one seeded test&quot;</span> (discovered.<span class="hljs-title">Total</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1</span>)
<a id="L436"></a><span class="ln"> 436</span>  
<a id="L437"></a><span class="ln"> 437</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> baseline <span class="hljs-symbol">=</span> getLiveSnapshot http
<a id="L438"></a><span class="ln"> 438</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> baselineSettled <span class="hljs-symbol">=</span>
<a id="L439"></a><span class="ln"> 439</span>        <span class="hljs-keyword">match</span> baseline.<span class="hljs-title">Running</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> baseline.<span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> baseline.<span class="hljs-title">Passed</span> <span class="hljs-symbol">&gt;=</span> baseline.<span class="hljs-title">Total</span> <span class="hljs-keyword">with</span>
<a id="L440"></a><span class="ln"> 440</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> task { <span class="hljs-keyword">return</span> baseline }
<a id="L441"></a><span class="ln"> 441</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L442"></a><span class="ln"> 442</span>          task {
<a id="L443"></a><span class="ln"> 443</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> postJson http <span class="hljs-string">&quot;/api/live-testing/run&quot;</span> {<span class="hljs-symbol">|</span> pattern <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>; category <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span>}
<a id="L444"></a><span class="ln"> 444</span>            <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> waitForLiveSnapshot http (seconds <span class="hljs-number">120.0</span>) <span class="hljs-string">&quot;baseline settles green after an explicit run&quot;</span>
<a id="L445"></a><span class="ln"> 445</span>                      (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Running</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Passed</span> <span class="hljs-symbol">&gt;=</span> s.<span class="hljs-title">Total</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Total</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1</span>)
<a id="L446"></a><span class="ln"> 446</span>          }
<a id="L447"></a><span class="ln"> 447</span>      assertTrue <span class="hljs-string">&quot;baseline is genuinely green before either landing&quot;</span> (baselineSettled.<span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>)
<a id="L448"></a><span class="ln"> 448</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;live-testing baseline&quot;</span> (sprintf <span class="hljs-string">&quot;Total=%d Passed=%d Failed=%d&quot;</span> baselineSettled.<span class="hljs-title">Total</span> baselineSettled.<span class="hljs-title">Passed</span> baselineSettled.<span class="hljs-title">Failed</span>)
<a id="L449"></a><span class="ln"> 449</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> camera pauseSeconds
<a id="L450"></a><span class="ln"> 450</span>  
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-comment">// ── Beat 4: GOOD landing — alice adds a passing test; it lands ──</span>
<a id="L452"></a><span class="ln"> 452</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> beat <span class="hljs-number">4</span> <span class="hljs-string">&quot;alice requests a GOOD landing (adds a passing test) — Queued -&gt; Rebasing -&gt; Verifying -&gt; Landed&quot;</span>
<a id="L453"></a><span class="ln"> 453</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git worktree [ <span class="hljs-string">&quot;checkout&quot;</span>; <span class="hljs-string">&quot;-b&quot;</span>; <span class="hljs-string">&quot;work-good&quot;</span> ]
<a id="L454"></a><span class="ln"> 454</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git worktree [ <span class="hljs-string">&quot;rm&quot;</span>; <span class="hljs-string">&quot;-r&quot;</span>; <span class="hljs-string">&quot;--cached&quot;</span>; <span class="hljs-string">&quot;bin&quot;</span>; <span class="hljs-string">&quot;obj&quot;</span> ]
<a id="L455"></a><span class="ln"> 455</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> commitStaged worktree <span class="hljs-string">&quot;chore: untrack build output for this worktree checkout&quot;</span>
<a id="L456"></a><span class="ln"> 456</span>  
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-keyword">let</span> goodUtilTests <span class="hljs-symbol">=</span>
<a id="L458"></a><span class="ln"> 458</span>        <span class="hljs-string">&quot;module Fixture.UtilTests\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L459"></a><span class="ln"> 459</span>        <span class="hljs-string">&quot;open Expecto\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L460"></a><span class="ln"> 460</span>        <span class="hljs-string">&quot;open Expecto.Flip\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L461"></a><span class="ln"> 461</span>        <span class="hljs-string">&quot;let add a b = a + b\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L462"></a><span class="ln"> 462</span>        <span class="hljs-string">&quot;[&lt;Tests&gt;]\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L463"></a><span class="ln"> 463</span>        <span class="hljs-string">&quot;let tests =\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L464"></a><span class="ln"> 464</span>        <span class="hljs-string">&quot;  testList \&quot;Fixture.Util\&quot; [\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L465"></a><span class="ln"> 465</span>        <span class="hljs-string">&quot;    test \&quot;add 2 2 = 4\&quot; {\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L466"></a><span class="ln"> 466</span>        <span class="hljs-string">&quot;      add 2 2 |&gt; Expect.equal \&quot;2+2=4\&quot; 4\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L467"></a><span class="ln"> 467</span>        <span class="hljs-string">&quot;    }\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L468"></a><span class="ln"> 468</span>        <span class="hljs-string">&quot;    test \&quot;add 5 5 = 10\&quot; {\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L469"></a><span class="ln"> 469</span>        <span class="hljs-string">&quot;      add 5 5 |&gt; Expect.equal \&quot;5+5=10\&quot; 10\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L470"></a><span class="ln"> 470</span>        <span class="hljs-string">&quot;    }\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L471"></a><span class="ln"> 471</span>        <span class="hljs-string">&quot;  ]\n&quot;</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> goodSha <span class="hljs-symbol">=</span> writeAndCommit worktree <span class="hljs-string">&quot;UtilTests.fs&quot;</span> goodUtilTests <span class="hljs-string">&quot;good: extend Util test coverage (keeps the suite green)&quot;</span>
<a id="L473"></a><span class="ln"> 473</span>  
<a id="L474"></a><span class="ln"> 474</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span>
<a id="L475"></a><span class="ln"> 475</span>        waitForLiveSnapshot http (seconds <span class="hljs-number">120.0</span>) <span class="hljs-string">&quot;the second test is discovered and the suite stays green&quot;</span>
<a id="L476"></a><span class="ln"> 476</span>          (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Total</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">2</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Running</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>)
<a id="L477"></a><span class="ln"> 477</span>  
<a id="L478"></a><span class="ln"> 478</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> goodLandingResult <span class="hljs-symbol">=</span> requestLanding alice <span class="hljs-string">&quot;alice&quot;</span> (sprintf <span class="hljs-string">&quot;%s:%d&quot;</span> claim1Id claim1Fence) goodSha <span class="hljs-string">&quot;land a real, test-verified, passing change&quot;</span>
<a id="L479"></a><span class="ln"> 479</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;request_landing(alice, GOOD)&quot;</span> goodLandingResult
<a id="L480"></a><span class="ln"> 480</span>      assertTrue <span class="hljs-string">&quot;request_landing queues the good landing&quot;</span> (goodLandingResult.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;queued&quot;</span>)
<a id="L481"></a><span class="ln"> 481</span>  
<a id="L482"></a><span class="ln"> 482</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span>
<a id="L483"></a><span class="ln"> 483</span>        waitUntil (seconds <span class="hljs-number">120.0</span>)
<a id="L484"></a><span class="ln"> 484</span>          (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;integration branch %s to reach the good landing %s&quot;</span> branch goodSha)
<a id="L485"></a><span class="ln"> 485</span>          (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> task {
<a id="L486"></a><span class="ln"> 486</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> branchSha <span class="hljs-symbol">=</span> git mainRepo [ <span class="hljs-string">&quot;rev-parse&quot;</span>; sprintf <span class="hljs-string">&quot;refs/heads/%s&quot;</span> branch ]
<a id="L487"></a><span class="ln"> 487</span>            <span class="hljs-keyword">return</span> branchSha <span class="hljs-symbol">=</span> goodSha
<a id="L488"></a><span class="ln"> 488</span>          })
<a id="L489"></a><span class="ln"> 489</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> branchAfterGood <span class="hljs-symbol">=</span> git mainRepo [ <span class="hljs-string">&quot;rev-parse&quot;</span>; sprintf <span class="hljs-string">&quot;refs/heads/%s&quot;</span> branch ]
<a id="L490"></a><span class="ln"> 490</span>      assertTrue <span class="hljs-string">&quot;THE GOOD LANDING REALLY LANDED — the integration branch fast-forwarded to it&quot;</span> (branchAfterGood <span class="hljs-symbol">=</span> goodSha)
<a id="L491"></a><span class="ln"> 491</span>  
<a id="L492"></a><span class="ln"> 492</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span>
<a id="L493"></a><span class="ln"> 493</span>        waitUntil (seconds <span class="hljs-number">60.0</span>)
<a id="L494"></a><span class="ln"> 494</span>          (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;claim %s to show Released&quot;</span> claim1Id)
<a id="L495"></a><span class="ln"> 495</span>          (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> task {
<a id="L496"></a><span class="ln"> 496</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> status <span class="hljs-symbol">=</span> getCohortStatus alice
<a id="L497"></a><span class="ln"> 497</span>            <span class="hljs-keyword">return</span> status.<span class="hljs-title">Split</span>(&#39;\n&#39;) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Contains</span> claim1Id <span class="hljs-symbol">&amp;&amp;</span> l.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;state=Released&quot;</span>)
<a id="L498"></a><span class="ln"> 498</span>          })
<a id="L499"></a><span class="ln"> 499</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> statusAfterGood <span class="hljs-symbol">=</span> getCohortStatus alice
<a id="L500"></a><span class="ln"> 500</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;get_cohort_status after GOOD landing&quot;</span> statusAfterGood
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> camera pauseSeconds
<a id="L502"></a><span class="ln"> 502</span>  
<a id="L503"></a><span class="ln"> 503</span>      <span class="hljs-comment">// ── Beat 5: BREAKING landing — bob re-claims Util.fs and lands a regression ──</span>
<a id="L504"></a><span class="ln"> 504</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> beat <span class="hljs-number">5</span> <span class="hljs-string">&quot;bob requests a BREAKING landing (add -&gt; subtract) — THE GATE PROOF: automatically BLOCKED, no human in the loop&quot;</span>
<a id="L505"></a><span class="ln"> 505</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> bobAcquire2 <span class="hljs-symbol">=</span> acquireClaim bob <span class="hljs-string">&quot;bob&quot;</span> <span class="hljs-string">&quot;file:UtilTests.fs&quot;</span> <span class="hljs-string">&quot;introduce and land a regression (expected to block)&quot;</span>
<a id="L506"></a><span class="ln"> 506</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;acquire_claim(bob, file:UtilTests.fs) — now free after alice&#39;s release&quot;</span> bobAcquire2
<a id="L507"></a><span class="ln"> 507</span>      <span class="hljs-keyword">let</span> claim2Id, claim2Fence <span class="hljs-symbol">=</span> claimIdAndFenceFromAcquireResult bobAcquire2
<a id="L508"></a><span class="ln"> 508</span>  
<a id="L509"></a><span class="ln"> 509</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> git worktree [ <span class="hljs-string">&quot;checkout&quot;</span>; <span class="hljs-string">&quot;-b&quot;</span>; <span class="hljs-string">&quot;work-break&quot;</span> ]
<a id="L510"></a><span class="ln"> 510</span>      <span class="hljs-keyword">let</span> breakingUtilTests <span class="hljs-symbol">=</span>
<a id="L511"></a><span class="ln"> 511</span>        <span class="hljs-string">&quot;module Fixture.UtilTests\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L512"></a><span class="ln"> 512</span>        <span class="hljs-string">&quot;open Expecto\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L513"></a><span class="ln"> 513</span>        <span class="hljs-string">&quot;open Expecto.Flip\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L514"></a><span class="ln"> 514</span>        <span class="hljs-string">&quot;let add a b = a - b\n\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L515"></a><span class="ln"> 515</span>        <span class="hljs-string">&quot;[&lt;Tests&gt;]\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L516"></a><span class="ln"> 516</span>        <span class="hljs-string">&quot;let tests =\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L517"></a><span class="ln"> 517</span>        <span class="hljs-string">&quot;  testList \&quot;Fixture.Util\&quot; [\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L518"></a><span class="ln"> 518</span>        <span class="hljs-string">&quot;    test \&quot;add 2 2 = 4\&quot; {\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L519"></a><span class="ln"> 519</span>        <span class="hljs-string">&quot;      add 2 2 |&gt; Expect.equal \&quot;2+2=4\&quot; 4\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L520"></a><span class="ln"> 520</span>        <span class="hljs-string">&quot;    }\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L521"></a><span class="ln"> 521</span>        <span class="hljs-string">&quot;    test \&quot;add 5 5 = 10\&quot; {\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L522"></a><span class="ln"> 522</span>        <span class="hljs-string">&quot;      add 5 5 |&gt; Expect.equal \&quot;5+5=10\&quot; 10\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L523"></a><span class="ln"> 523</span>        <span class="hljs-string">&quot;    }\n&quot;</span> <span class="hljs-symbol">+</span>
<a id="L524"></a><span class="ln"> 524</span>        <span class="hljs-string">&quot;  ]\n&quot;</span>
<a id="L525"></a><span class="ln"> 525</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> breakSha <span class="hljs-symbol">=</span> writeAndCommit worktree <span class="hljs-string">&quot;UtilTests.fs&quot;</span> breakingUtilTests <span class="hljs-string">&quot;break: introduce a regression in add (expected to block landing)&quot;</span>
<a id="L526"></a><span class="ln"> 526</span>  
<a id="L527"></a><span class="ln"> 527</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> failedSnapshot <span class="hljs-symbol">=</span>
<a id="L528"></a><span class="ln"> 528</span>        waitForLiveSnapshot http (seconds <span class="hljs-number">120.0</span>) <span class="hljs-string">&quot;the regression is discovered as a real failure before landing is requested&quot;</span>
<a id="L529"></a><span class="ln"> 529</span>          (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Running</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> s.<span class="hljs-title">Failed</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1</span>)
<a id="L530"></a><span class="ln"> 530</span>      assertTrue <span class="hljs-string">&quot;the regression genuinely fails at least one live-tested test&quot;</span> (failedSnapshot.<span class="hljs-title">Failed</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1</span>)
<a id="L531"></a><span class="ln"> 531</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;live-testing after the breaking edit&quot;</span> (sprintf <span class="hljs-string">&quot;Total=%d Passed=%d Failed=%d&quot;</span> failedSnapshot.<span class="hljs-title">Total</span> failedSnapshot.<span class="hljs-title">Passed</span> failedSnapshot.<span class="hljs-title">Failed</span>)
<a id="L532"></a><span class="ln"> 532</span>  
<a id="L533"></a><span class="ln"> 533</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> breakLandingResult <span class="hljs-symbol">=</span> requestLanding bob <span class="hljs-string">&quot;bob&quot;</span> (sprintf <span class="hljs-string">&quot;%s:%d&quot;</span> claim2Id claim2Fence) breakSha <span class="hljs-string">&quot;land a regression (expected to block on the real failing test)&quot;</span>
<a id="L534"></a><span class="ln"> 534</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;request_landing(bob, BREAKING)&quot;</span> breakLandingResult
<a id="L535"></a><span class="ln"> 535</span>      assertTrue <span class="hljs-string">&quot;request_landing still queues the breaking landing (queueing always succeeds; verification is what blocks it)&quot;</span> (breakLandingResult.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;queued&quot;</span>)
<a id="L536"></a><span class="ln"> 536</span>  
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> wronglyLanded <span class="hljs-symbol">=</span>
<a id="L538"></a><span class="ln"> 538</span>        pollForUpTo (seconds gateTimeoutSeconds) (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> task {
<a id="L539"></a><span class="ln"> 539</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> branchSha <span class="hljs-symbol">=</span> git mainRepo [ <span class="hljs-string">&quot;rev-parse&quot;</span>; sprintf <span class="hljs-string">&quot;refs/heads/%s&quot;</span> branch ]
<a id="L540"></a><span class="ln"> 540</span>          <span class="hljs-keyword">return</span> <span class="hljs-keyword">if</span> branchSha <span class="hljs-symbol">=</span> breakSha <span class="hljs-keyword">then</span> <span class="hljs-title">Some</span> branchSha <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>
<a id="L541"></a><span class="ln"> 541</span>        })
<a id="L542"></a><span class="ln"> 542</span>      assertTrue (sprintf <span class="hljs-string">&quot;THE GATE PROOF (polled %.0fs): a landing carrying a commit that fails a real, discovered live test never fast-forwards the integration branch&quot;</span> gateTimeoutSeconds) (<span class="hljs-title">Option</span>.isNone wronglyLanded)
<a id="L543"></a><span class="ln"> 543</span>  
<a id="L544"></a><span class="ln"> 544</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> finalBranchSha <span class="hljs-symbol">=</span> git mainRepo [ <span class="hljs-string">&quot;rev-parse&quot;</span>; sprintf <span class="hljs-string">&quot;refs/heads/%s&quot;</span> branch ]
<a id="L545"></a><span class="ln"> 545</span>      assertTrue <span class="hljs-string">&quot;the integration branch still sits exactly where the GOOD landing left it&quot;</span> (finalBranchSha <span class="hljs-symbol">=</span> goodSha)
<a id="L546"></a><span class="ln"> 546</span>  
<a id="L547"></a><span class="ln"> 547</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> statusAfterBlock <span class="hljs-symbol">=</span> getCohortStatus bob
<a id="L548"></a><span class="ln"> 548</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> show <span class="hljs-string">&quot;get_cohort_status — THE MONEY SHOT&quot;</span> statusAfterBlock
<a id="L549"></a><span class="ln"> 549</span>      <span class="hljs-keyword">let</span> claim2Line <span class="hljs-symbol">=</span> lineFor statusAfterBlock claim2Id
<a id="L550"></a><span class="ln"> 550</span>      assertTrue <span class="hljs-string">&quot;the blocked landing&#39;s claim is still Held on its own line&quot;</span> (claim2Line.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;state=Held&quot;</span>)
<a id="L551"></a><span class="ln"> 551</span>      assertTrue <span class="hljs-string">&quot;the blocked landing&#39;s claim is NOT Released&quot;</span> (<span class="hljs-keyword">not</span> (claim2Line.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;state=Released&quot;</span>))
<a id="L552"></a><span class="ln"> 552</span>      assertTrue <span class="hljs-string">&quot;the read model surfaces landings directly&quot;</span> (statusAfterBlock.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;Landings (&quot;</span>)
<a id="L553"></a><span class="ln"> 553</span>      assertTrue <span class="hljs-string">&quot;the breaking landing is Blocked on the REAL failing test&quot;</span> (statusAfterBlock.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;FailingTests&quot;</span>)
<a id="L554"></a><span class="ln"> 554</span>  
<a id="L555"></a><span class="ln"> 555</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> camera (pauseSeconds <span class="hljs-symbol">*</span> <span class="hljs-number">2.0</span>)
<a id="L556"></a><span class="ln"> 556</span>  
<a id="L557"></a><span class="ln"> 557</span>      http.<span class="hljs-title">Dispose</span>()
<a id="L558"></a><span class="ln"> 558</span>      <span class="hljs-keyword">return</span> failures
<a id="L559"></a><span class="ln"> 559</span>    }
<a id="L560"></a><span class="ln"> 560</span>  
<a id="L561"></a><span class="ln"> 561</span>  <span class="hljs-comment">// ──────────────────────────────── entry point ───────────────────────────────</span>
<a id="L562"></a><span class="ln"> 562</span>  
<a id="L563"></a><span class="ln"> 563</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> argValue (argv<span class="hljs-symbol">:</span> string[]) (flag<span class="hljs-symbol">:</span> string) (fallback<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L564"></a><span class="ln"> 564</span>    <span class="hljs-keyword">let</span> idx <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.tryFindIndex ((<span class="hljs-symbol">=</span>) flag) argv
<a id="L565"></a><span class="ln"> 565</span>    <span class="hljs-keyword">match</span> idx <span class="hljs-keyword">with</span>
<a id="L566"></a><span class="ln"> 566</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">when</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> argv.<span class="hljs-title">Length</span> <span class="hljs-symbol">-&gt;</span> argv.[i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>]
<a id="L567"></a><span class="ln"> 567</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L568"></a><span class="ln"> 568</span>      <span class="hljs-keyword">match</span> fallback <span class="hljs-keyword">with</span>
<a id="L569"></a><span class="ln"> 569</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> v <span class="hljs-symbol">-&gt;</span> v
<a id="L570"></a><span class="ln"> 570</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;missing required argument %s&quot;</span> flag
<a id="L571"></a><span class="ln"> 571</span>  
<a id="L572"></a><span class="ln"> 572</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">EntryPoint</span><span class="hljs-symbol">&gt;</span>]
<a id="L573"></a><span class="ln"> 573</span>  <span class="hljs-keyword">let</span> main argv <span class="hljs-symbol">=</span>
<a id="L574"></a><span class="ln"> 574</span>    <span class="hljs-keyword">try</span>
<a id="L575"></a><span class="ln"> 575</span>      <span class="hljs-keyword">match</span> argv <span class="hljs-keyword">with</span>
<a id="L576"></a><span class="ln"> 576</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> argv.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> argv.[<span class="hljs-number">0</span>] <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;setup-fixture&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L577"></a><span class="ln"> 577</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> argValue argv <span class="hljs-string">&quot;--dir&quot;</span> <span class="hljs-title">None</span>
<a id="L578"></a><span class="ln"> 578</span>        setupFixture(dir).<span class="hljs-title">GetAwaiter</span>().<span class="hljs-title">GetResult</span>()
<a id="L579"></a><span class="ln"> 579</span>        printfn <span class="hljs-string">&quot;fixture ready at %s&quot;</span> dir
<a id="L580"></a><span class="ln"> 580</span>        <span class="hljs-number">0</span>
<a id="L581"></a><span class="ln"> 581</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> argv.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> argv.[<span class="hljs-number">0</span>] <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;run-beats&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L582"></a><span class="ln"> 582</span>        <span class="hljs-keyword">let</span> port <span class="hljs-symbol">=</span> argValue argv <span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-title">None</span> <span class="hljs-symbol">|&gt;</span> int
<a id="L583"></a><span class="ln"> 583</span>        <span class="hljs-keyword">let</span> mainRepo <span class="hljs-symbol">=</span> argValue argv <span class="hljs-string">&quot;--main-repo&quot;</span> <span class="hljs-title">None</span>
<a id="L584"></a><span class="ln"> 584</span>        pauseSeconds <span class="hljs-symbol">&lt;-</span> argValue argv <span class="hljs-string">&quot;--pause-seconds&quot;</span> (<span class="hljs-title">Some</span> <span class="hljs-string">&quot;3&quot;</span>) <span class="hljs-symbol">|&gt;</span> float
<a id="L585"></a><span class="ln"> 585</span>        <span class="hljs-keyword">let</span> gateTimeout <span class="hljs-symbol">=</span> argValue argv <span class="hljs-string">&quot;--gate-timeout-seconds&quot;</span> (<span class="hljs-title">Some</span> <span class="hljs-string">&quot;40&quot;</span>) <span class="hljs-symbol">|&gt;</span> float
<a id="L586"></a><span class="ln"> 586</span>        <span class="hljs-keyword">let</span> sessionFile <span class="hljs-symbol">=</span>
<a id="L587"></a><span class="ln"> 587</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.tryFindIndex ((<span class="hljs-symbol">=</span>) <span class="hljs-string">&quot;--session-file&quot;</span>) argv <span class="hljs-keyword">with</span>
<a id="L588"></a><span class="ln"> 588</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">when</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> argv.<span class="hljs-title">Length</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> argv.[i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>]
<a id="L589"></a><span class="ln"> 589</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L590"></a><span class="ln"> 590</span>        <span class="hljs-keyword">let</span> failures <span class="hljs-symbol">=</span> (runBeats port mainRepo gateTimeout sessionFile).<span class="hljs-title">GetAwaiter</span>().<span class="hljs-title">GetResult</span>()
<a id="L591"></a><span class="ln"> 591</span>        <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>()
<a id="L592"></a><span class="ln"> 592</span>        <span class="hljs-keyword">if</span> failures <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span>
<a id="L593"></a><span class="ln"> 593</span>          <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span> <span class="hljs-string">&quot;ALL BEATS PASSED — cohort landing gate proven: good change landed, breaking change automatically blocked.&quot;</span>
<a id="L594"></a><span class="ln"> 594</span>          <span class="hljs-number">0</span>
<a id="L595"></a><span class="ln"> 595</span>        <span class="hljs-keyword">else</span>
<a id="L596"></a><span class="ln"> 596</span>          <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;%d ASSERTION(S) FAILED — see [FAIL] lines above.&quot;</span> failures)
<a id="L597"></a><span class="ln"> 597</span>          <span class="hljs-number">1</span>
<a id="L598"></a><span class="ln"> 598</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L599"></a><span class="ln"> 599</span>        eprintfn <span class="hljs-string">&quot;usage: CohortOrchestrator (setup-fixture --dir DIR) | (run-beats --mcp-port N --main-repo DIR [--pause-seconds N] [--gate-timeout-seconds N])&quot;</span>
<a id="L600"></a><span class="ln"> 600</span>        <span class="hljs-number">2</span>
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L602"></a><span class="ln"> 602</span>      eprintfn <span class="hljs-string">&quot;FATAL: %s&quot;</span> (ex.<span class="hljs-title">ToString</span>())
<a id="L603"></a><span class="ln"> 603</span>      <span class="hljs-number">1</span>
<a id="L604"></a><span class="ln"> 604</span>  
</pre></body></html>