<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/ProcessEnvironment.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/ProcessEnvironment.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The one place that knows which environment variables poison a spawned process.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Loading a project in THIS process (Ionide.ProjInfo, used to classify a session&#39;s</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// projects) sets MSBuild&#39;s own resolution variables on the process itself —</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// `MSBUILD_EXE_PATH`, `MSBuildSDKsPath`, `MSBuildExtensionsPath*`,</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// `DOTNET_MSBUILD_SDK_RESOLVER_CLI_DIR`, `DOTNET_HOST_PATH`, `DOTNET_ROOT`,</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// `DOTNET_ROOT(x86)`. Every child process inherits them by default, and a child</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// `dotnet` then loads THAT MSBuild and THOSE targets no matter which `dotnet` it</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// was told to run — a repo-local SDK silently loses to whichever one loaded a</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// project first. Two real failures from this: a user&#39;s own `dotnet build` of a</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// small fixture, run from inside a session, failed with MSB4242 (SDK 11&#39;s</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// MSBuild loaded on a net10 runtime); and SageFs&#39;s own FSI host build ignored a</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// repo-local SDK pin for the same reason.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// `FsiHostBuild.fs` carried its own private copy of this list before this module</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// existed. Every process SageFs spawns — the worker, the isolated FSI host the</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// user&#39;s own code runs in, a session&#39;s `dotnet build` — uses this one instead.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProcessEnvironment</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// The variable the daemon hands a worker its per-spawn secret in (`WorkerAuth`). Named here because this module</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// compiles before `WorkerAuth` and must strip it.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">let</span> workerSecretEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_WORKER_SECRET&quot;</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// The credentials SageFs reads from an environment. `sagefs mcp` reads the operator and member tokens from its own</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// environment and sends them as headers; a worker reads its secret. Nothing else SageFs spawns needs them, and the FSI</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// host is where the model&#39;s own code runs, so a child that inherited one would let an eval print it into a tool</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// result. The worker gets its own secret back as an explicit override, which wins over this list.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">let</span> credentialVariables <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    [ <span class="hljs-title">Capability</span>.<span class="hljs-title">CapabilityTransport</span>.operatorEnvVar
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-title">Capability</span>.<span class="hljs-title">CapabilityTransport</span>.bridgeEnvVar
<a id="L35"></a><span class="ln">  35</span>      workerSecretEnvVar ]
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// Remove the credentials, and only them, from a spawn that must otherwise inherit everything: the daemon `sagefs mcp`</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// starts needs the person&#39;s `DOTNET_ROOT` to find its runtime, so it cannot take the whole poison list.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> removeCredentials (psi<span class="hljs-symbol">:</span> <span class="hljs-title">ProcessStartInfo</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">for</span> key <span class="hljs-keyword">in</span> credentialVariables <span class="hljs-keyword">do</span>
<a id="L41"></a><span class="ln">  41</span>      psi.<span class="hljs-title">Environment</span>.<span class="hljs-title">Remove</span> key <span class="hljs-symbol">|&gt;</span> ignore
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// The variable names to strip from every spawned process&#39;s environment, unless</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// the caller deliberately wants one back (an explicit override wins — see</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// `sanitize`). Add a newly-discovered poisoner here, not at a call site.</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">let</span> poisonedVariables <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>    [ <span class="hljs-string">&quot;MSBUILD_EXE_PATH&quot;</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-string">&quot;MSBuildSDKsPath&quot;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-string">&quot;MSBuildExtensionsPath&quot;</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-string">&quot;MSBuildExtensionsPath32&quot;</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-string">&quot;MSBuildExtensionsPath64&quot;</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-string">&quot;DOTNET_MSBUILD_SDK_RESOLVER_CLI_DIR&quot;</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-string">&quot;DOTNET_HOST_PATH&quot;</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-string">&quot;DOTNET_ROOT&quot;</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-string">&quot;DOTNET_ROOT(x86)&quot;</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-comment">// Only the worker of an app patched by metadata delta carries it (`Args.buildWorkerSpawnConfigWith` names it as</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-comment">// an override). Every process the worker spawns would inherit it: the MSBuild and compiler nodes of the save&#39;s</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-comment">// own build, and the FSI host, where it costs speed and means nothing.</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-string">&quot;DOTNET_MODIFIABLE_ASSEMBLIES&quot;</span> ]
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">@</span> credentialVariables
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// Pure: what a child process&#39;s environment should be, given the parent&#39;s own</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// environment and whatever explicit overrides this particular child needs.</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// Poisoned keys are dropped first, then overrides are applied on top — so a</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// caller that genuinely wants one of them back for this one child (the FSI</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// host build pointing `DOTNET_ROOT` at a repo-local SDK) still can.</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">let</span> sanitize (parentEnvironment<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>) (overrides<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">let</span> cleaned <span class="hljs-symbol">=</span> poisonedVariables <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> env key <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.remove key env) parentEnvironment
<a id="L69"></a><span class="ln">  69</span>    overrides <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> env (key, value) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add key value env) cleaned
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// What every `dotnet build` SageFs starts adds to its environment, for the build itself (`poisonedVariables`</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">/// are removed, these are added). SageFs starts each build once and never comes back to its MSBuild nodes, so a</span>
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// node left running only waits to be picked up by the next build, and under load that pickup died with</span>
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// MSB4223 three times in one session. A caller composes this with whatever else its build needs.</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-keyword">let</span> buildEnvironment <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;MSBUILDDISABLENODEREUSE&quot;</span>, <span class="hljs-string">&quot;1&quot;</span> ]
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// Apply `sanitize` to a real `ProcessStartInfo`: remove every poisoned key the</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// process would otherwise inherit, then set `overrides`. Every spawn site</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// should call this instead of writing straight to `psi.Environment`.</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-keyword">let</span> applyTo (psi<span class="hljs-symbol">:</span> <span class="hljs-title">ProcessStartInfo</span>) (overrides<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) seq) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">for</span> key <span class="hljs-keyword">in</span> poisonedVariables <span class="hljs-keyword">do</span>
<a id="L82"></a><span class="ln">  82</span>      psi.<span class="hljs-title">Environment</span>.<span class="hljs-title">Remove</span> key <span class="hljs-symbol">|&gt;</span> ignore
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">for</span> key, value <span class="hljs-keyword">in</span> overrides <span class="hljs-keyword">do</span>
<a id="L84"></a><span class="ln">  84</span>      psi.<span class="hljs-title">Environment</span>[key] <span class="hljs-symbol">&lt;-</span> value
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// The environment variables an external tool has asked to have forwarded into</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// every process SageFs spawns.</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">///</span>
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// A tool that needs to affect a worker it does not launch — a profiler, a</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// tracer, a deterministic execution or fault-injection agent — has no seam</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// today: it cannot reach `psi.Environment`, and the worker&#39;s variables are a</span>
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// closed, hand-maintained list in `Args.buildWorkerSpawnConfig`. This is that</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-comment">/// seam, and it is deliberately the smallest thing that can work: forward the</span>
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-comment">/// variables whose name starts with a prefix a tool declares, and nothing else.</span>
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">///</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// The prefixes are read from the SageFs process&#39;s own environment, so a tool</span>
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-comment">/// opts in by being on the machine when the daemon starts, and opts out by not</span>
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// being there. SageFs does not interpret, validate, or own any of it: the</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// variables are opaque strings, and a tool that wants its own is the only</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// thing that can add one.</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-comment">///</span>
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-comment">/// Declared as `SAGEFS_FORWARD_PREFIXES`, a `;`-separated (Windows) or `:`</span>
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-comment">/// -separated (POSIX) list. Both separators are always accepted so a single</span>
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// declaration works on either platform.</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-keyword">let</span> forwardPrefixesEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_FORWARD_PREFIXES&quot;</span>
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-keyword">let</span> splitPrefixes (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> raw <span class="hljs-keyword">then</span>
<a id="L109"></a><span class="ln"> 109</span>      []
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">else</span>
<a id="L111"></a><span class="ln"> 111</span>    raw
<a id="L112"></a><span class="ln"> 112</span>      .<span class="hljs-title">Split</span>([<span class="hljs-symbol">|</span> &#39;;&#39;; &#39;<span class="hljs-symbol">:</span>&#39; <span class="hljs-symbol">|</span>], <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>)
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Trim</span>())
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>)
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// The prefixes the current process was asked to forward.</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-keyword">let</span> forwardPrefixes () <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> forwardPrefixesEnvVar <span class="hljs-symbol">|&gt;</span> splitPrefixes
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// From a parent environment, the variables a tool asked to forward. A variable</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// is forwarded only if its name starts with one of `prefixes` AND it is not a</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// poisoned key — the poison list stays authoritative, because a forwarded</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// `DOTNET_ROOT` would reintroduce exactly the SDK-pinning bug above.</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">///</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">/// Pure, so a caller can reason about the result without spawning anything.</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-keyword">let</span> forwarded
<a id="L128"></a><span class="ln"> 128</span>    (parentEnvironment<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>)
<a id="L129"></a><span class="ln"> 129</span>    (overrides<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list)
<a id="L130"></a><span class="ln"> 130</span>    (prefixes<span class="hljs-symbol">:</span> string list)
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-keyword">if</span> <span class="hljs-title">List</span>.isEmpty prefixes <span class="hljs-keyword">then</span>
<a id="L133"></a><span class="ln"> 133</span>      []
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">else</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">let</span> poisoned <span class="hljs-symbol">=</span> poisonedVariables <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>      parentEnvironment
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (key, _) <span class="hljs-symbol">-&gt;</span>
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-keyword">not</span> (<span class="hljs-title">Set</span>.contains key poisoned)
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-symbol">&amp;&amp;</span> prefixes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> key.<span class="hljs-title">StartsWith</span>(p, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)))
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">// An explicit override wins over an inherited value, exactly as in `sanitize`.</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> explicitKeys <span class="hljs-symbol">=</span> overrides <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map fst <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-keyword">let</span> inherited <span class="hljs-symbol">=</span> wanted <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (key, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Set</span>.contains key explicitKeys))
<a id="L146"></a><span class="ln"> 146</span>    inherited <span class="hljs-symbol">@</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (k, _) <span class="hljs-symbol">-&gt;</span> prefixes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> k.<span class="hljs-title">StartsWith</span>(p, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>))) overrides
<a id="L147"></a><span class="ln"> 147</span>  
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">/// Read the forwarding prefixes from the environment and return the variables to</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// add to a spawn. Kept separate from `forwarded` so the pure part stays pure.</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-keyword">let</span> forwardingFor (parentEnvironment<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>) (overrides<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L151"></a><span class="ln"> 151</span>    forwarded parentEnvironment overrides (forwardPrefixes ())
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">/// `applyTo`, plus anything a tool asked to forward. The environment a child</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// already inherits is not read back out of `psi` (which would be lossy on some</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// platforms); the caller&#39;s own process environment is the parent of record.</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-keyword">let</span> applyToWithForwarding
<a id="L157"></a><span class="ln"> 157</span>    (psi<span class="hljs-symbol">:</span> <span class="hljs-title">ProcessStartInfo</span>)
<a id="L158"></a><span class="ln"> 158</span>    (overrides<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) seq)
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>    applyTo psi overrides
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> parent <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariables</span>()
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">DictionaryEntry</span><span class="hljs-symbol">&gt;</span>
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> (e<span class="hljs-symbol">:</span> <span class="hljs-title">DictionaryEntry</span>) <span class="hljs-symbol">-&gt;</span> string e.<span class="hljs-title">Key</span>, string e.<span class="hljs-title">Value</span>)
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofSeq
<a id="L166"></a><span class="ln"> 166</span>    forwardingFor parent (<span class="hljs-title">List</span>.ofSeq overrides)
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (key, value) <span class="hljs-symbol">-&gt;</span> psi.<span class="hljs-title">Environment</span>[key] <span class="hljs-symbol">&lt;-</span> value)
<a id="L168"></a><span class="ln"> 168</span>  
</pre></body></html>