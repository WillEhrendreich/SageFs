<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/SageFsConfig.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/SageFsConfig.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Centralised runtime configuration for SageFs.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// The variables of the settings rows are read here through `SettingsInForce.read`: the daemon&#39;s snapshot first,</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// then the environment. No other module reads one of them with `Environment.GetEnvironmentVariable`</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// (except OTEL SDK integration points).</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">///</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Rule: [&lt;Literal&gt;] for compile-time constants (usable in patterns/attributes/sprintf).</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///       Plain let for runtime values (env-var derived, evaluated once at module init).</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsConfig</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">// Private helpers — parse env vars with logged fallback, never throw.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">// Using eprintfn instead of a logger: config is read before LoggerFactory exists.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envInt (name<span class="hljs-symbol">:</span> string) (defaultValue<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read name <span class="hljs-keyword">with</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> defaultValue
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span>(s) <span class="hljs-keyword">with</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-symbol">-&gt;</span> v
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L24"></a><span class="ln">  24</span>        eprintfn
<a id="L25"></a><span class="ln">  25</span>          <span class="hljs-string">&quot;[SageFsConfig] WARNING: env var %s=%s is not a valid integer; using default %d&quot;</span>
<a id="L26"></a><span class="ln">  26</span>          name s defaultValue
<a id="L27"></a><span class="ln">  27</span>        defaultValue
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envBool (name<span class="hljs-symbol">:</span> string) (defaultValue<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read name <span class="hljs-keyword">with</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> defaultValue
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">match</span> s.<span class="hljs-title">Trim</span>().<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;1&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;true&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;yes&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;0&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;false&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;no&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L37"></a><span class="ln">  37</span>        eprintfn
<a id="L38"></a><span class="ln">  38</span>          <span class="hljs-string">&quot;[SageFsConfig] WARNING: env var %s=%s is not a valid bool; using default %b&quot;</span>
<a id="L39"></a><span class="ln">  39</span>          name s defaultValue
<a id="L40"></a><span class="ln">  40</span>        defaultValue
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envString (name<span class="hljs-symbol">:</span> string) (defaultValue<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read name <span class="hljs-keyword">with</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> defaultValue
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-symbol">|</span> s <span class="hljs-symbol">-&gt;</span> s
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">// Compile-time constants — use [&lt;Literal&gt;] so they&#39;re usable in patterns.</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// Default MCP server port. Used in help text, match arms, and as base for DashboardPort.</span>
<a id="L52"></a><span class="ln">  52</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">DefaultMcpPort</span> <span class="hljs-symbol">=</span> <span class="hljs-number">37749</span>
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// Default Dashboard port (MCP + 1). Named here so the &quot;+1&quot; relationship is documented once.</span>
<a id="L56"></a><span class="ln">  56</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">DefaultDashboardPort</span> <span class="hljs-symbol">=</span> <span class="hljs-number">37750</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">// Runtime-derived configuration — evaluated once at module initialisation.</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// Superseded by Timeouts.warmupInactivityLimit / Timeouts.warmupAbsoluteMax,</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// which awaitWorkerPort now actually reads: a flat &quot;no port within N ms&quot;</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// bound couldn&#39;t tell a stuck worker from a large repo genuinely still</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// discovering projects (fcs-trial-a/b/c, 2026-09-22). Kept as a constant, not read</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// from the environment: the variable is retired (`RetiredSettings`), and a daemon</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">/// that finds it set says so at start. Do not repurpose this name.</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">WorkerStartupTimeoutMs</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> int <span class="hljs-title">Timeouts</span>.legacyWorkerStartup.<span class="hljs-title">TotalMilliseconds</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// Admission ceiling for the SessionManager mailbox&#39;s queue</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">/// (`MailboxProcessor&lt;SessionCommand&gt;.CurrentQueueLength`), mirroring</span>
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// ElmLoop&#39;s own 256-message high-watermark alarm (`ElmLoop.fs:104-131`) —</span>
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// the mailbox that didn&#39;t have an equivalent bound. Caller-facing ops</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// (create/stop/restart session) check this BEFORE posting and refuse with</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// `SageFsError.SupervisorBusy` instead of queueing indefinitely behind</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// whatever is already backed up. Sized generously so it never engages</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// under real usage — only under genuine overload, so it has no override.</span>
<a id="L79"></a><span class="ln">  79</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">SessionManagerQueueCapacity</span> <span class="hljs-symbol">=</span> <span class="hljs-number">256</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// Members any one `list_members` reply carries (the rung cap of the progressive map,</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// docs/progressive-map-research-2026-10-24.md). The reply always states the total and names the</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// offset for the rest, so the cap bounds the message without hiding the size of the set. Sized</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// around the house reply ceiling; measure a real namespace before raising it, and lower it if</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// measured replies run long.</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ListMembersMax</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>    envInt <span class="hljs-string">&quot;SAGEFS_LIST_MEMBERS_MAX&quot;</span> <span class="hljs-number">100</span>
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// Names a &quot;does not resolve&quot; reply offers as the nearest candidates, best first. Five is a line an agent reads at a</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// glance; the reply is a hint toward the spelling, and a longer list is the member list the agent can ask for.</span>
<a id="L92"></a><span class="ln">  92</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">NearestNamesMax</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-number">5</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// The FuzzySharp ratio (0 to 100) under which a name is not offered as near the one asked for. Below it the</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// candidates resemble the typo only by sharing a few letters, and naming them would send the agent after noise.</span>
<a id="L97"></a><span class="ln">  97</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">NearestNameFloor</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-number">50</span>
<a id="L99"></a><span class="ln">  99</span>  
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// Projects the compiler keeps checked for `list_references`, so a second ask after a run that ran out of budget goes</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-comment">/// further instead of starting over. Sized above the project count of the largest session measured (eight, the test</span>
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-comment">/// project&#39;s session); each cached project holds its typed trees, so raise it only with memory to spare.</span>
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ReferencesProjectCacheSize</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L104"></a><span class="ln"> 104</span>    envInt <span class="hljs-string">&quot;SAGEFS_REFERENCES_PROJECT_CACHE&quot;</span> <span class="hljs-number">12</span>
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-comment">/// What an operator said about the megabytes the worker may hold before `list_references` drops the compiler&#39;s cache,</span>
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// as a closed set. A value that is not a positive integer is kept with its text, so the warning can quote it and the</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// default for the machine applies; it is never read as zero, which would drop the cache on every ask.</span>
<a id="L109"></a><span class="ln"> 109</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ResidentCeilingSetting</span> <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// Nothing set: the ceiling is a share of the machine&#39;s memory (`ResidentCeiling.ceilingOf`).</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unset</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Megabytes</span> <span class="hljs-keyword">of</span> megabytes<span class="hljs-symbol">:</span> int
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Rejected</span> <span class="hljs-keyword">of</span> text<span class="hljs-symbol">:</span> string
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ResidentCeilingSetting</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>  
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">/// A positive integer is a setting; empty or absent is unset; anything else is rejected with its text.</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-keyword">let</span> parse (text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ResidentCeilingSetting</span> <span class="hljs-symbol">=</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-keyword">match</span> text <span class="hljs-keyword">with</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Unset</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Unset</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> s <span class="hljs-keyword">with</span>
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, megabytes <span class="hljs-keyword">when</span> megabytes <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Megabytes</span> megabytes
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Rejected</span> s
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">/// SAGEFS_REFERENCES_RESIDENT_CEILING_MB, read once. The ceiling&#39;s default is not a number here: it is a share of the</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">/// machine&#39;s memory, worked out where the machine can be read (`ResidentCeiling.resolve`, which compiles after this</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// file). A flat default could not fit both a 4 GB laptop and the 64 GB workstation where the eight-project</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// SageFs.Tests session needs 4.0 to 4.3 GB to be answered project-wide.</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ReferencesResidentCeilingSetting</span> <span class="hljs-symbol">:</span> <span class="hljs-title">ResidentCeilingSetting</span> <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> setting <span class="hljs-symbol">=</span> <span class="hljs-title">ResidentCeilingSetting</span>.parse (<span class="hljs-title">SettingsInForce</span>.read <span class="hljs-string">&quot;SAGEFS_REFERENCES_RESIDENT_CEILING_MB&quot;</span>)
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">match</span> setting <span class="hljs-keyword">with</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Rejected</span> text <span class="hljs-symbol">-&gt;</span>
<a id="L137"></a><span class="ln"> 137</span>      eprintfn
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-string">&quot;[SageFsConfig] WARNING: env var SAGEFS_REFERENCES_RESIDENT_CEILING_MB=%s is not a positive integer; using the default for this machine&quot;</span>
<a id="L139"></a><span class="ln"> 139</span>        text
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Unset</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ResidentCeilingSetting</span>.<span class="hljs-title">Megabytes</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L142"></a><span class="ln"> 142</span>    setting
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">/// References any one `list_references` reply carries. A line is a file position and a kind, shorter than a member</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// name, so the cap matches `ListMembersMax`. The reply states the total and names the offset for the rest.</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ListReferencesMax</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>    envInt <span class="hljs-string">&quot;SAGEFS_LIST_REFERENCES_MAX&quot;</span> <span class="hljs-number">100</span>
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// The loopback interface the daemon&#39;s HTTP listeners (MCP, dashboard) bind.</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">/// There is deliberately no non-loopback case: SageFs evaluates arbitrary F#</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// for whoever reaches those ports and has no authentication, so a LAN bind</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">/// would be remote code execution. See LoopbackHost.parse.</span>
<a id="L153"></a><span class="ln"> 153</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LoopbackHost</span> <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// &quot;localhost&quot; — Kestrel listens on both 127.0.0.1 and [::1].</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Localhost</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ipv4</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ipv6</span>
<a id="L159"></a><span class="ln"> 159</span>  
<a id="L160"></a><span class="ln"> 160</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LoopbackHost</span> <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>  
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-comment">/// The host as it appears in a URL.</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">let</span> urlHost (host<span class="hljs-symbol">:</span> <span class="hljs-title">LoopbackHost</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-keyword">match</span> host <span class="hljs-keyword">with</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LoopbackHost</span>.<span class="hljs-title">Localhost</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;localhost&quot;</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LoopbackHost</span>.<span class="hljs-title">Ipv4</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;127.0.0.1&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LoopbackHost</span>.<span class="hljs-title">Ipv6</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;[::1]&quot;</span>
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-comment">/// The Kestrel listen URL for a port on this host.</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-keyword">let</span> listenUrl (host<span class="hljs-symbol">:</span> <span class="hljs-title">LoopbackHost</span>) (port<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L172"></a><span class="ln"> 172</span>      sprintf <span class="hljs-string">&quot;http://%s:%d&quot;</span> (urlHost host) port
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-comment">/// Parse a SAGEFS_BIND_HOST value. Empty means the default (localhost);</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// anything that is not a loopback form is an error that says why and what</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-comment">/// to do instead.</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-keyword">let</span> parse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LoopbackHost</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-keyword">match</span> raw.<span class="hljs-title">Trim</span>().<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;localhost&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">LoopbackHost</span>.<span class="hljs-title">Localhost</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;127.0.0.1&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">LoopbackHost</span>.<span class="hljs-title">Ipv4</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;::1&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;[::1]&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">LoopbackHost</span>.<span class="hljs-title">Ipv6</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-title">Error</span> (
<a id="L184"></a><span class="ln"> 184</span>          sprintf
<a id="L185"></a><span class="ln"> 185</span>            <span class="hljs-string">&quot;SAGEFS_BIND_HOST=%s is not supported. SageFs runs F# for anyone who can reach its HTTP ports and has no authentication, so it only listens on loopback. Unset SAGEFS_BIND_HOST, or set it to localhost, 127.0.0.1 or ::1. To use SageFs inside a container, forward ports 37749 and 37750 to the container&#39;s loopback instead of binding all interfaces: VS Code Dev Containers \&quot;forwardPorts\&quot;, `docker run --network host` (Linux), or `ssh -L 37749:localhost:37749 -L 37750:localhost:37750`.&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>            (raw.<span class="hljs-title">Trim</span>()))
<a id="L187"></a><span class="ln"> 187</span>  
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-comment">/// Bind host for HTTP servers (MCP and Dashboard).</span>
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-comment">/// SAGEFS_BIND_HOST is read here only — all other modules use this value.</span>
<a id="L190"></a><span class="ln"> 190</span>  <span class="hljs-comment">/// An Error here stops the daemon at startup (Program.runDaemon) and fails</span>
<a id="L191"></a><span class="ln"> 191</span>  <span class="hljs-comment">/// `sagefs check`.</span>
<a id="L192"></a><span class="ln"> 192</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">BindHost</span> <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LoopbackHost</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-title">LoopbackHost</span>.parse (envString <span class="hljs-string">&quot;SAGEFS_BIND_HOST&quot;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>  <span class="hljs-comment">/// Whether this process is running under external supervision (auto-restart on crash).</span>
<a id="L196"></a><span class="ln"> 196</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">IsSupervised</span> <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L197"></a><span class="ln"> 197</span>    envBool <span class="hljs-string">&quot;SAGEFS_SUPERVISED&quot;</span> <span class="hljs-literal">false</span>
<a id="L198"></a><span class="ln"> 198</span>  
<a id="L199"></a><span class="ln"> 199</span>  <span class="hljs-comment">/// Worker restart count injected by the supervisor. 0 = first launch.</span>
<a id="L200"></a><span class="ln"> 200</span>  <span class="hljs-comment">/// Guards against restart storms — see RestartPolicy.</span>
<a id="L201"></a><span class="ln"> 201</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">RestartCount</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L202"></a><span class="ln"> 202</span>    envInt <span class="hljs-string">&quot;SAGEFS_RESTART_COUNT&quot;</span> <span class="hljs-number">0</span>
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>  <span class="hljs-comment">/// The browser dev-reload switch (`SAGEFS_DEVRELOAD`) is `DevReloadMode`, in its own file.</span>
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// OTLP exporter endpoint. Empty string means OTEL is not configured.</span>
<a id="L207"></a><span class="ln"> 207</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">OtelEndpoint</span> <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L208"></a><span class="ln"> 208</span>    envString <span class="hljs-string">&quot;OTEL_EXPORTER_OTLP_ENDPOINT&quot;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-comment">/// OTLP protocol (grpc or http/protobuf).</span>
<a id="L211"></a><span class="ln"> 211</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">OtelProtocol</span> <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L212"></a><span class="ln"> 212</span>    envString <span class="hljs-string">&quot;OTEL_EXPORTER_OTLP_PROTOCOL&quot;</span> <span class="hljs-string">&quot;grpc&quot;</span>
<a id="L213"></a><span class="ln"> 213</span>  
<a id="L214"></a><span class="ln"> 214</span>  <span class="hljs-comment">/// OTEL service name for this process.</span>
<a id="L215"></a><span class="ln"> 215</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">OtelServiceName</span> <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L216"></a><span class="ln"> 216</span>    envString <span class="hljs-string">&quot;OTEL_SERVICE_NAME&quot;</span> <span class="hljs-string">&quot;sagefs&quot;</span>
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>  <span class="hljs-comment">/// Whether OpenTelemetry is configured (endpoint is non-empty).</span>
<a id="L219"></a><span class="ln"> 219</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">OtelConfigured</span> <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-title">OtelEndpoint</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>  <span class="hljs-comment">/// MCP port parsed from the env var only (CLI arg takes precedence — see Program.parseMcpPort).</span>
<a id="L223"></a><span class="ln"> 223</span>  <span class="hljs-comment">/// Most code should use the resolved port from Program.parseMcpPort, not this value directly.</span>
<a id="L224"></a><span class="ln"> 224</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">McpPortFromEnv</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L225"></a><span class="ln"> 225</span>    envInt <span class="hljs-string">&quot;SAGEFS_MCP_PORT&quot;</span> <span class="hljs-title">DefaultMcpPort</span>
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>  <span class="hljs-comment">/// The MCP port the environment names, when it names one. `McpPortFromEnv` cannot</span>
<a id="L228"></a><span class="ln"> 228</span>  <span class="hljs-comment">/// tell &quot;unset&quot; from &quot;set to the default&quot;, and the port the Settings panel persists</span>
<a id="L229"></a><span class="ln"> 229</span>  <span class="hljs-comment">/// has to be able to win over the default without losing to an env var that was</span>
<a id="L230"></a><span class="ln"> 230</span>  <span class="hljs-comment">/// actually set.</span>
<a id="L231"></a><span class="ln"> 231</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">McpPortFromEnvOpt</span> <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_MCP_PORT&quot;</span> <span class="hljs-keyword">with</span>
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-symbol">|</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> s <span class="hljs-keyword">with</span>
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> v
<a id="L237"></a><span class="ln"> 237</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L238"></a><span class="ln"> 238</span>  
<a id="L239"></a><span class="ln"> 239</span>  <span class="hljs-comment">/// What to do when the daemon&#39;s port is taken, said once for every surface that meets it: the daemon&#39;s own</span>
<a id="L240"></a><span class="ln"> 240</span>  <span class="hljs-comment">/// port-in-use log, `sagefs check`, and the CLI help. A bare `--mcp-port N` is refused unless it names an owner</span>
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-comment">/// or a TTL (`Program.decideCustomPortOwnership`), so the throwaway form here carries `--ttl`, and a daemon to</span>
<a id="L242"></a><span class="ln"> 242</span>  <span class="hljs-comment">/// keep moves with `SAGEFS_MCP_PORT`, which becomes the configured port and is never gated.</span>
<a id="L243"></a><span class="ln"> 243</span>  <span class="hljs-keyword">let</span> portInUseAdvice (port<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L244"></a><span class="ln"> 244</span>    sprintf
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-string">&quot;Port %d is already in use. If a SageFs daemon holds it, `sagefs status` shows it and `sagefs stop` stops it. To keep your daemon on another port, set SAGEFS_MCP_PORT=&lt;port&gt; before you start it (the dashboard takes the port after it); for a throwaway daemon, run `sagefs --mcp-port &lt;port&gt; --ttl 8h`.&quot;</span>
<a id="L246"></a><span class="ln"> 246</span>      port
<a id="L247"></a><span class="ln"> 247</span>  
<a id="L248"></a><span class="ln"> 248</span>  <span class="hljs-comment">/// The MCP port, in the order the sources get to speak: the command line, then the</span>
<a id="L249"></a><span class="ln"> 249</span>  <span class="hljs-comment">/// environment, then the port the Settings panel persisted, then the default. The</span>
<a id="L250"></a><span class="ln"> 250</span>  <span class="hljs-comment">/// order is one pure function so the daemon and its clients cannot disagree about</span>
<a id="L251"></a><span class="ln"> 251</span>  <span class="hljs-comment">/// which port they are talking to.</span>
<a id="L252"></a><span class="ln"> 252</span>  <span class="hljs-keyword">let</span> chooseMcpPort (fromArgs<span class="hljs-symbol">:</span> int option) (fromEnv<span class="hljs-symbol">:</span> int option) (fromSettings<span class="hljs-symbol">:</span> int option) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L253"></a><span class="ln"> 253</span>    fromArgs
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse fromEnv
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse fromSettings
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">DefaultMcpPort</span>
<a id="L257"></a><span class="ln"> 257</span>  
</pre></body></html>