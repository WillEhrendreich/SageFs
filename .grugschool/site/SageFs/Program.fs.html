<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/Program.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/Program.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">// For more information see https://aka.ms/fsharp-console-apps</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">// The first thing this executable does: work out which saved settings apply and what machine it is on, and put both</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">// in the process&#39;s settings snapshot BEFORE anything reads `Timeouts`, which fixes every scaled wait the moment it is</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">// first read. Nothing is written to the environment: workers get the snapshot as an argument, and a daemon this</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">// process starts inherits only what a person set. A</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">// top-level `do` in the last file runs at entry, in order, ahead of every binding below it and ahead of `main`.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">// (A first version did this inside `main`, and the daemon&#39;s own log said so: &quot;Timeouts were read before the</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">// machine tier was established&quot;. A top-level `do` in an EARLIER file did not run at all: those files initialise</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">// when something in them is first used. And asking `DaemonState.SageFsDir` for the directory to read the profile</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">// from fixed the waits at Fast on a slow machine, because DaemonState&#39;s static values build an HttpClient from</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">// `Timeouts`: hence `DataDirChoice.dataDirectory`, a function that touches neither.) Help and version read nothing and wait for nothing, so they skip it,</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">// and its probe.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">do</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> asksForNothing <span class="hljs-symbol">=</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">Environment</span>.<span class="hljs-title">GetCommandLineArgs</span>()
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.skip <span class="hljs-number">1</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--help&quot;</span> <span class="hljs-symbol">||</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;-h&quot;</span> <span class="hljs-symbol">||</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--version&quot;</span> <span class="hljs-symbol">||</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;-v&quot;</span>)
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">match</span> asksForNothing <span class="hljs-keyword">with</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-comment">// What the Settings page saved is resolved against the environment (a person&#39;s variable wins), before the tier</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-comment">// is worked out (a saved tier is a person&#39;s choice, like the variable) and before `Timeouts` is first read.</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-comment">// It reads the layer file and nothing else: `SettingsBootstrap` and `EnvBackedSettings` do not touch `Timeouts`.</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-keyword">let</span> dataDir <span class="hljs-symbol">=</span> <span class="hljs-title">DataDirChoice</span>.dataDirectory ()
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-keyword">let</span> saved <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsBootstrap</span>.resolveSaved dataDir
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">let</span> forcedTier <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsInForce</span>.lookup <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> saved.<span class="hljs-title">Snapshot</span> <span class="hljs-title">MachineTier</span>.envVar
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-keyword">let</span> resolution <span class="hljs-symbol">=</span> <span class="hljs-title">MachineStartup</span>.establish dataDir forcedTier
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">let</span> tierName, tierText <span class="hljs-symbol">=</span> <span class="hljs-title">MachineStartup</span>.tierEntry resolution
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsSnapshot</span>.add tierName tierText saved.<span class="hljs-title">Snapshot</span> <span class="hljs-keyword">with</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> snapshot <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsInForce</span>.establish snapshot <span class="hljs-symbol">|&gt;</span> ignore
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> why <span class="hljs-symbol">-&gt;</span> eprintfn <span class="hljs-string">&quot;sagefs: the machine tier could not be added to the settings snapshot: %A&quot;</span> why
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// Wraps a TextWriter to normalize lone LF to CRLF.</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// Some console modes on Windows cause \n alone to not carriage-return.</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// This wrapper ensures all output uses \r\n.</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">NewlineNormalizingWriter</span>(inner<span class="hljs-symbol">:</span> <span class="hljs-title">TextWriter</span>) <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">inherit</span> <span class="hljs-title">TextWriter</span>()
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastCharWasCR <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Encoding</span> <span class="hljs-symbol">=</span> inner.<span class="hljs-title">Encoding</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">FormatProvider</span> <span class="hljs-symbol">=</span> inner.<span class="hljs-title">FormatProvider</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">NewLine</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">with</span> get () <span class="hljs-symbol">=</span> inner.<span class="hljs-title">NewLine</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-keyword">and</span> set v <span class="hljs-symbol">=</span> inner.<span class="hljs-title">NewLine</span> <span class="hljs-symbol">&lt;-</span> v
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Write</span>(value<span class="hljs-symbol">:</span> char) <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">match</span> value <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> &#39;\n&#39; <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-keyword">match</span> lastCharWasCR <span class="hljs-keyword">with</span>
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> inner.<span class="hljs-title">Write</span> &#39;\r&#39;
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L57"></a><span class="ln">  57</span>        inner.<span class="hljs-title">Write</span> &#39;\n&#39;
<a id="L58"></a><span class="ln">  58</span>        lastCharWasCR <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-symbol">|</span> &#39;\r&#39; <span class="hljs-symbol">-&gt;</span>
<a id="L60"></a><span class="ln">  60</span>        lastCharWasCR <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L61"></a><span class="ln">  61</span>        inner.<span class="hljs-title">Write</span> value
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L63"></a><span class="ln">  63</span>        lastCharWasCR <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L64"></a><span class="ln">  64</span>        inner.<span class="hljs-title">Write</span> value
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Write</span>(value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-keyword">match</span> isNull value <span class="hljs-keyword">with</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span> value.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>).<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\n&quot;</span>, <span class="hljs-string">&quot;\r\n&quot;</span>)
<a id="L70"></a><span class="ln">  70</span>        inner.<span class="hljs-title">Write</span> normalized
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Write</span>(buffer<span class="hljs-symbol">:</span> char[], index<span class="hljs-symbol">:</span> int, count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">let</span> s <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> string(buffer, index, count)
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span> s.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>).<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\n&quot;</span>, <span class="hljs-string">&quot;\r\n&quot;</span>)
<a id="L74"></a><span class="ln">  74</span>      inner.<span class="hljs-title">Write</span> normalized
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">Flush</span>() <span class="hljs-symbol">=</span> inner.<span class="hljs-title">Flush</span>()
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">override</span> _.<span class="hljs-title">FlushAsync</span>() <span class="hljs-symbol">=</span> inner.<span class="hljs-title">FlushAsync</span>()
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// The port the daemon and its clients talk to: the command line first, then the</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// environment, then the port the Settings panel persisted, then the default. The</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// panel&#39;s row says it applies on the next daemon restart, and this is where that</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// promise is kept — the persisted value was written and then read by nobody.</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// `DaemonPort` owns the order because the watchdog and the stdio bridge have to</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// reach the same answer, and three places deciding it is three answers.</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-keyword">let</span> resolveMcpPort (args<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonPort</span>.resolve (<span class="hljs-title">Array</span>.toList args)
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// True when the command line asks for a port that is NOT the configured one, which is</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// what makes an invocation &quot;a port of one&#39;s own&quot;. A plain `sagefs`, and `sagefs</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">/// --mcp-port` naming exactly what is configured, both mean the daemon everybody shares;</span>
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// only a flag that names something else starts a daemon of the caller&#39;s own. The</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// configured port — environment, panel, default — is the baseline, not the hard default:</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// a `SAGEFS_MCP_PORT` set for the whole machine used to read as &quot;a port of one&#39;s own&quot;</span>
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// and made every plain `sagefs` spawn a second daemon beside the running one.</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">let</span> explicitDaemonInvocationUsesAlternatePort (args<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-title">DaemonPort</span>.hasOwnPort (<span class="hljs-title">Array</span>.toList args)
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-keyword">let</span> deprecatedClientMessage name <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>    sprintf <span class="hljs-string">&quot;The &#39;%s&#39; client is deprecated and no longer shipped. Use http://localhost:37750/dashboard.&quot;</span> name
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-keyword">let</span> waitForDaemonReady
<a id="L100"></a><span class="ln"> 100</span>    (sleep<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> unit)
<a id="L101"></a><span class="ln"> 101</span>    (readOnPort<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonInfo</span> option)
<a id="L102"></a><span class="ln"> 102</span>    (mcpPort<span class="hljs-symbol">:</span> int)
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-symbol">=</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> attempts <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> info <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">let</span> probeMs <span class="hljs-symbol">=</span> int <span class="hljs-title">Timeouts</span>.stdioBridgeProbeInterval.<span class="hljs-title">TotalMilliseconds</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-keyword">let</span> maxAttempts <span class="hljs-symbol">=</span> int (<span class="hljs-title">Math</span>.<span class="hljs-title">Ceiling</span>(<span class="hljs-title">Timeouts</span>.daemonStartWait <span class="hljs-symbol">/</span> <span class="hljs-title">Timeouts</span>.stdioBridgeProbeInterval))
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-keyword">while</span> attempts <span class="hljs-symbol">&lt;</span> maxAttempts <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Option</span>.isNone info <span class="hljs-keyword">do</span>
<a id="L109"></a><span class="ln"> 109</span>      sleep probeMs
<a id="L110"></a><span class="ln"> 110</span>      info <span class="hljs-symbol">&lt;-</span> readOnPort mcpPort
<a id="L111"></a><span class="ln"> 111</span>      attempts <span class="hljs-symbol">&lt;-</span> attempts <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-keyword">match</span> info <span class="hljs-keyword">with</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> daemon <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> daemon
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">DaemonStartFailed</span> (sprintf <span class="hljs-string">&quot;Daemon started but did not become ready in %.0fs&quot;</span> <span class="hljs-title">Timeouts</span>.daemonStartWait.<span class="hljs-title">TotalSeconds</span>))
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// What `sagefs hygiene` was asked to do: show the plan, run its safe part, or put a worktree&#39;s work on a branch.</span>
<a id="L118"></a><span class="ln"> 118</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HygieneAction</span> <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowPlan</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TidySafe</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Rescue</span> <span class="hljs-keyword">of</span> worktreeName<span class="hljs-symbol">:</span> string
<a id="L123"></a><span class="ln"> 123</span>  
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// CLI command parsed from arguments — replaces if/elif chain with pattern matching.</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CliCommand</span> <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowHelp</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowVersion</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Status</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">InstallSkill</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// `sagefs setup ...`: the arguments after `setup`.</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Setup</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// `sagefs member ...`: the arguments after `member`, with `--mcp-port` still among them.</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// `sagefs cohort seat ...`: the arguments after `cohort`, with `--mcp-port` still among them.</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// `sagefs data clear ...`: the arguments after `data`, with `--mcp-port` still among them.</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Data</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">/// `sagefs call ...`: the words after `call`, with every flag still among them. A tool&#39;s own flags are read against</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// the tool&#39;s input schema, so none of them may be taken for the CLI&#39;s here (`-v` is a value as often as a flag).</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Call</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Sweep</span> <span class="hljs-keyword">of</span> kill<span class="hljs-symbol">:</span> bool
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Hygiene</span> <span class="hljs-keyword">of</span> <span class="hljs-title">HygieneAction</span> <span class="hljs-symbol">*</span> repo<span class="hljs-symbol">:</span> string
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DeprecatedClient</span> <span class="hljs-keyword">of</span> name<span class="hljs-symbol">:</span> string
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Daemon</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string array
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Jupyter</span> <span class="hljs-keyword">of</span> connectionFile<span class="hljs-symbol">:</span> string
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Play</span> <span class="hljs-keyword">of</span> ledgerPath<span class="hljs-symbol">:</span> string
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CohortExport</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Mcp</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string array
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// `sagefs uninstall ...`: the arguments after `uninstall`.</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Uninstall</span> <span class="hljs-keyword">of</span> args<span class="hljs-symbol">:</span> string list
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// A first word that is not a flag and not a verb `sagefs` knows. It is refused: starting a daemon for a typo leaves a</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// terminal hanging on a process that never returns.</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownCommand</span> <span class="hljs-keyword">of</span> word<span class="hljs-symbol">:</span> string
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// A verb given without an argument it cannot do without (`sagefs play` with no ledger).</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MissingArgument</span> <span class="hljs-keyword">of</span> usage<span class="hljs-symbol">:</span> string
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// The first words `sagefs` knows. Anything else that is not a flag is refused.</span>
<a id="L160"></a><span class="ln"> 160</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Verb</span> <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Call</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Status</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">InstallSkill</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Setup</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span>
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Data</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Sweep</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Hygiene</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Play</span>
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CohortExport</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Mcp</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Help</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Tui</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Gui</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Uninstall</span>
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Verb</span> <span class="hljs-symbol">=</span>
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-keyword">let</span> text (verb<span class="hljs-symbol">:</span> <span class="hljs-title">Verb</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-keyword">match</span> verb <span class="hljs-keyword">with</span>
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Call</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;call&quot;</span>
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;stop&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Status</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;status&quot;</span>
<a id="L187"></a><span class="ln"> 187</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Check</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;check&quot;</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">InstallSkill</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;install-skill&quot;</span>
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Setup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;setup&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Member</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;member&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Cohort</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;cohort&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Data</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;data&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Sweep</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;sweep&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Hygiene</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hygiene&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Play</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;play&quot;</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">CohortExport</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortExportCommand</span>.commandName
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Mcp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;mcp&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Help</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;help&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Tui</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;tui&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Gui</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;gui&quot;</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Uninstall</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;uninstall&quot;</span>
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-comment">/// Every case, read off the union so a new verb cannot be left out of the refusal&#39;s list.</span>
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">Verb</span> list <span class="hljs-symbol">=</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-title">Microsoft</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">FSharpType</span>.<span class="hljs-title">GetUnionCases</span> typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">Verb</span><span class="hljs-symbol">&gt;</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> case <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">FSharpValue</span>.<span class="hljs-title">MakeUnion</span>(case, [<span class="hljs-symbol">||</span>]) <span class="hljs-symbol">:?&gt;</span> <span class="hljs-title">Verb</span>)
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofArray
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-keyword">let</span> tryParse (word<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Verb</span> option <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> verb <span class="hljs-symbol">-&gt;</span> text verb <span class="hljs-symbol">=</span> word)
<a id="L210"></a><span class="ln"> 210</span>  
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// The verbs a person can still use: the deprecated clients are refused with their own message.</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-keyword">let</span> current <span class="hljs-symbol">:</span> <span class="hljs-title">Verb</span> list <span class="hljs-symbol">=</span>
<a id="L213"></a><span class="ln"> 213</span>      all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> verb <span class="hljs-symbol">-&gt;</span> verb <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Tui</span> <span class="hljs-symbol">&amp;&amp;</span> verb <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Gui</span>)
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-comment">/// How many single-character edits a typo may be from a verb and still be offered as it.</span>
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-keyword">let</span> nearestRadius <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// The verb a mistyped word most likely meant: one it starts (`install` for `install-skill`), or one at most</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// `nearestRadius` edits away. Nothing near gets nothing, since a guess would only mislead.</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-keyword">let</span> nearest (word<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Verb</span> option <span class="hljs-symbol">=</span>
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span> word.<span class="hljs-title">ToLowerInvariant</span>()
<a id="L222"></a><span class="ln"> 222</span>      current
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> verb <span class="hljs-symbol">-&gt;</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-keyword">let</span> known <span class="hljs-symbol">=</span> text verb
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-keyword">let</span> distance <span class="hljs-symbol">=</span>
<a id="L226"></a><span class="ln"> 226</span>          <span class="hljs-keyword">match</span> wanted.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">3</span> <span class="hljs-symbol">&amp;&amp;</span> known.<span class="hljs-title">StartsWith</span> wanted <span class="hljs-keyword">with</span>
<a id="L227"></a><span class="ln"> 227</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L228"></a><span class="ln"> 228</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">McpCall</span>.<span class="hljs-title">ToolSpec</span>.editDistance { <span class="hljs-title">From</span> <span class="hljs-symbol">=</span> wanted; <span class="hljs-title">To</span> <span class="hljs-symbol">=</span> known }
<a id="L229"></a><span class="ln"> 229</span>        verb, distance)
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, distance) <span class="hljs-symbol">-&gt;</span> distance <span class="hljs-symbol">&lt;=</span> nearestRadius)
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy snd
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map fst
<a id="L234"></a><span class="ln"> 234</span>  
<a id="L235"></a><span class="ln"> 235</span>  <span class="hljs-comment">/// The exit code for a command line `sagefs` cannot act on: an unknown word or a missing argument.</span>
<a id="L236"></a><span class="ln"> 236</span>  <span class="hljs-keyword">let</span> unknownCommandExitCode <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L237"></a><span class="ln"> 237</span>  
<a id="L238"></a><span class="ln"> 238</span>  <span class="hljs-comment">/// What `sagefs &lt;word&gt;` says when it does not know the word.</span>
<a id="L239"></a><span class="ln"> 239</span>  <span class="hljs-keyword">let</span> describeUnknownCommand (word<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-keyword">let</span> suggestion <span class="hljs-symbol">=</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Verb</span>.nearest word <span class="hljs-keyword">with</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> verb <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; Did you mean `sagefs %s`?&quot;</span> (<span class="hljs-title">Verb</span>.text verb)
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-keyword">let</span> verbs <span class="hljs-symbol">=</span> <span class="hljs-title">Verb</span>.current <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">Verb</span>.text <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L245"></a><span class="ln"> 245</span>    sprintf
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-string">&quot;sagefs: `%s` is not a command.%s\nCommands: %s.\n`sagefs` with no command (or with only flags) starts the daemon. `sagefs --help` shows what each command does.&quot;</span>
<a id="L247"></a><span class="ln"> 247</span>      word suggestion verbs
<a id="L248"></a><span class="ln"> 248</span>  
<a id="L249"></a><span class="ln"> 249</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CliCommand</span> <span class="hljs-symbol">=</span>
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-keyword">let</span> parse (args<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">=</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-keyword">let</span> hasFlag flag <span class="hljs-symbol">=</span> args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> flag)
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-keyword">let</span> rest () <span class="hljs-symbol">=</span> args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.skip <span class="hljs-number">1</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofArray
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-keyword">let</span> first <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.tryHead args
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-keyword">match</span> first <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind <span class="hljs-title">Verb</span>.tryParse <span class="hljs-keyword">with</span>
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Call</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Call</span>(rest ())
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> hasFlag <span class="hljs-string">&quot;--help&quot;</span> <span class="hljs-symbol">||</span> hasFlag <span class="hljs-string">&quot;-h&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShowHelp</span>
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> hasFlag <span class="hljs-string">&quot;--version&quot;</span> <span class="hljs-symbol">||</span> hasFlag <span class="hljs-string">&quot;-v&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShowVersion</span>
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> verb <span class="hljs-symbol">-&gt;</span>
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-keyword">match</span> verb <span class="hljs-keyword">with</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Call</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Call</span>(rest ())
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Help</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShowHelp</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Stop</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Status</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Status</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Check</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Check</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">InstallSkill</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">InstallSkill</span>(rest ())
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Setup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Setup</span>(rest ())
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Member</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Member</span>(rest ())
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Cohort</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>(rest ())
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Data</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Data</span>(rest ())
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Sweep</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Sweep</span> (hasFlag <span class="hljs-string">&quot;--kill&quot;</span>)
<a id="L271"></a><span class="ln"> 271</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Hygiene</span> <span class="hljs-symbol">-&gt;</span>
<a id="L272"></a><span class="ln"> 272</span>          <span class="hljs-keyword">let</span> repo <span class="hljs-symbol">=</span>
<a id="L273"></a><span class="ln"> 273</span>            <span class="hljs-keyword">match</span> args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFindIndex (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--repo&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L274"></a><span class="ln"> 274</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">when</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> args.<span class="hljs-title">Length</span> <span class="hljs-symbol">-&gt;</span> args.[i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>]
<a id="L275"></a><span class="ln"> 275</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L276"></a><span class="ln"> 276</span>          <span class="hljs-keyword">let</span> action <span class="hljs-symbol">=</span>
<a id="L277"></a><span class="ln"> 277</span>            <span class="hljs-keyword">match</span> args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFindIndex (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--rescue&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L278"></a><span class="ln"> 278</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">when</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> args.<span class="hljs-title">Length</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">Rescue</span> args.[i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>]
<a id="L279"></a><span class="ln"> 279</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _
<a id="L280"></a><span class="ln"> 280</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L281"></a><span class="ln"> 281</span>              <span class="hljs-keyword">match</span> hasFlag <span class="hljs-string">&quot;--tidy&quot;</span> <span class="hljs-keyword">with</span>
<a id="L282"></a><span class="ln"> 282</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">TidySafe</span>
<a id="L283"></a><span class="ln"> 283</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">ShowPlan</span>
<a id="L284"></a><span class="ln"> 284</span>          <span class="hljs-title">Hygiene</span> (action, repo)
<a id="L285"></a><span class="ln"> 285</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Play</span> <span class="hljs-symbol">-&gt;</span>
<a id="L286"></a><span class="ln"> 286</span>          (<span class="hljs-keyword">match</span> args.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">1</span> <span class="hljs-keyword">with</span>
<a id="L287"></a><span class="ln"> 287</span>           <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Play</span> args.[<span class="hljs-number">1</span>]
<a id="L288"></a><span class="ln"> 288</span>           <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MissingArgument</span> <span class="hljs-string">&quot;sagefs play &lt;ledger.jsonl&gt;: name the ledger file to replay.&quot;</span>)
<a id="L289"></a><span class="ln"> 289</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">CohortExport</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortExport</span> (<span class="hljs-title">List</span>.ofArray args.[<span class="hljs-number">1..</span>])
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Mcp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Mcp</span> args
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Tui</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DeprecatedClient</span> <span class="hljs-string">&quot;tui&quot;</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Gui</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DeprecatedClient</span> <span class="hljs-string">&quot;gui&quot;</span>
<a id="L293"></a><span class="ln"> 293</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Uninstall</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Uninstall</span>(rest ())
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L295"></a><span class="ln"> 295</span>        <span class="hljs-keyword">match</span> first <span class="hljs-keyword">with</span>
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> word <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (word.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;-&quot;</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UnknownCommand</span> word
<a id="L297"></a><span class="ln"> 297</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> hasFlag <span class="hljs-string">&quot;--jupyter&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L298"></a><span class="ln"> 298</span>          <span class="hljs-keyword">let</span> idx <span class="hljs-symbol">=</span> args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.findIndex (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--jupyter&quot;</span>)
<a id="L299"></a><span class="ln"> 299</span>          <span class="hljs-keyword">match</span> idx <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> args.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L300"></a><span class="ln"> 300</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Jupyter</span> args.[idx <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>]
<a id="L301"></a><span class="ln"> 301</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShowHelp</span>
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Daemon</span> args
<a id="L303"></a><span class="ln"> 303</span>  
<a id="L304"></a><span class="ln"> 304</span>  <span class="hljs-comment">/// Human guidance for why an unimplemented daemon-startup flag was refused,</span>
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-comment">/// and what to do instead. This is CLI presentation text, kept separate from</span>
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-comment">/// `Args.UnimplementedFlag` (SageFs.Core), which only carries the closed set</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-comment">/// of flags and detects their presence.</span>
<a id="L308"></a><span class="ln"> 308</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> unimplementedFlagGuidance <span class="hljs-symbol">=</span>
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-keyword">function</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Args</span>.<span class="hljs-title">UnimplementedFlag</span>.<span class="hljs-title">Proj</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Args</span>.<span class="hljs-title">UnimplementedFlag</span>.<span class="hljs-title">Sln</span> <span class="hljs-symbol">-&gt;</span>
<a id="L312"></a><span class="ln"> 312</span>      <span class="hljs-string">&quot;The daemon no longer loads a project at startup — it always starts bare. Start `sagefs`, then create a session for your project from your editor, an MCP client, or the dashboard (http://localhost:37750/dashboard).&quot;</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Args</span>.<span class="hljs-title">UnimplementedFlag</span>.<span class="hljs-title">NoWatch</span> <span class="hljs-symbol">-&gt;</span>
<a id="L314"></a><span class="ln"> 314</span>      <span class="hljs-string">&quot;File watching has no daemon-startup or session-creation control today — every worker is spawned with watching on, and no client (MCP, dashboard, editors) can request otherwise yet. This flag is accepted for recognition but does nothing.&quot;</span>
<a id="L315"></a><span class="ln"> 315</span>  
<a id="L316"></a><span class="ln"> 316</span>  <span class="hljs-comment">/// `sagefs &lt;unimplemented flags&gt;` must refuse rather than silently start a</span>
<a id="L317"></a><span class="ln"> 317</span>  <span class="hljs-comment">/// daemon that ignored what was asked of it. Pure decision over the raw args:</span>
<a id="L318"></a><span class="ln"> 318</span>  <span class="hljs-comment">/// which unimplemented flags (if any) block startup, paired with the message</span>
<a id="L319"></a><span class="ln"> 319</span>  <span class="hljs-comment">/// to show for each.</span>
<a id="L320"></a><span class="ln"> 320</span>  <span class="hljs-keyword">let</span> unimplementedFlagRejection (args<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> (<span class="hljs-title">Args</span>.<span class="hljs-title">UnimplementedFlag</span> <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-title">Args</span>.<span class="hljs-title">UnimplementedFlag</span>.detectAll (<span class="hljs-title">Array</span>.toList args)
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f, unimplementedFlagGuidance f)
<a id="L323"></a><span class="ln"> 323</span>  
<a id="L324"></a><span class="ln"> 324</span>  <span class="hljs-comment">/// Ownership rule 2 (multi-agent vision &#167;3.1/&#167;10 item 2): resolve</span>
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-comment">/// `--owner-pid`/`--owner-start`/`--ttl` off the raw args, applying the</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-comment">/// nested-checkout default (a daemon started inside another checkout, with</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-comment">/// neither flag, defaults to a 30-minute TTL rather than running forever</span>
<a id="L328"></a><span class="ln"> 328</span>  <span class="hljs-comment">/// unowned) and logging loudly when that default kicks in. A flag that is</span>
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-comment">/// present and wrong is an `Error`, so the daemon is refused at start rather</span>
<a id="L330"></a><span class="ln"> 330</span>  <span class="hljs-comment">/// than running unowned.</span>
<a id="L331"></a><span class="ln"> 331</span>  <span class="hljs-keyword">let</span> resolveOwnership
<a id="L332"></a><span class="ln"> 332</span>    (args<span class="hljs-symbol">:</span> string array)
<a id="L333"></a><span class="ln"> 333</span>    (cwd<span class="hljs-symbol">:</span> string)
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">OwnershipArgError</span> list<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.parse (<span class="hljs-title">Array</span>.toList args)
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> parsed <span class="hljs-symbol">-&gt;</span>
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-keyword">let</span> nested <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonOwnership</span>.isNestedCheckout <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.hasCheckoutMarker cwd
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-keyword">let</span> effective <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonOwnership</span>.applyNestedCheckoutDefault nested parsed
<a id="L339"></a><span class="ln"> 339</span>      <span class="hljs-keyword">match</span> effective <span class="hljs-keyword">with</span>
<a id="L340"></a><span class="ln"> 340</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> (ttl, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">TtlSource</span>.<span class="hljs-title">NestedCheckoutDefault</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L341"></a><span class="ln"> 341</span>        eprintfn <span class="hljs-string">&quot;sagefs: started inside a nested checkout (%s) with no --owner-pid or --ttl — defaulting to --ttl %s so it self-terminates if abandoned&quot;</span>
<a id="L342"></a><span class="ln"> 342</span>          cwd (string ttl)
<a id="L343"></a><span class="ln"> 343</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">Unowned</span>
<a id="L344"></a><span class="ln"> 344</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedByPid</span> _
<a id="L345"></a><span class="ln"> 345</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> (_, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">TtlSource</span>.<span class="hljs-title">Explicit</span>)
<a id="L346"></a><span class="ln"> 346</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedAndExpiring</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L347"></a><span class="ln"> 347</span>      effective)
<a id="L348"></a><span class="ln"> 348</span>  
<a id="L349"></a><span class="ln"> 349</span>  <span class="hljs-comment">/// What `sagefs` says when an ownership flag is wrong, one line per problem. The daemon is not</span>
<a id="L350"></a><span class="ln"> 350</span>  <span class="hljs-comment">/// started: these flags exist to stop leaked daemons.</span>
<a id="L351"></a><span class="ln"> 351</span>  <span class="hljs-keyword">let</span> describeOwnershipRefusal (errors<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">OwnershipArgError</span> list) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L352"></a><span class="ln"> 352</span>    errors
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;sagefs: &quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">OwnershipArgError</span>.describe error)
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-title">Environment</span>.<span class="hljs-title">NewLine</span>
<a id="L355"></a><span class="ln"> 355</span>  
<a id="L356"></a><span class="ln"> 356</span>  <span class="hljs-comment">/// The exit code for a daemon that was refused at start, before it bound anything.</span>
<a id="L357"></a><span class="ln"> 357</span>  <span class="hljs-keyword">let</span> startupRefusedExitCode <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L358"></a><span class="ln"> 358</span>  
<a id="L359"></a><span class="ln"> 359</span>  <span class="hljs-comment">/// Whether starting a daemon on `mcpPort` is allowed given the ownership</span>
<a id="L360"></a><span class="ln"> 360</span>  <span class="hljs-comment">/// flags it was given. Refused, not allowed.</span>
<a id="L361"></a><span class="ln"> 361</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L362"></a><span class="ln"> 362</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CustomPortOwnershipDecision</span> <span class="hljs-symbol">=</span>
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Allowed</span>
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L365"></a><span class="ln"> 365</span>  
<a id="L366"></a><span class="ln"> 366</span>  <span class="hljs-comment">/// A daemon on a port other than the default is, by construction, somebody&#39;s</span>
<a id="L367"></a><span class="ln"> 367</span>  <span class="hljs-comment">/// temporary daemon: a test harness, an agent&#39;s throwaway session, a demo</span>
<a id="L368"></a><span class="ln"> 368</span>  <span class="hljs-comment">/// runner. The user&#39;s own long-lived daemon always runs on the default</span>
<a id="L369"></a><span class="ln"> 369</span>  <span class="hljs-comment">/// port — that one is never gated, no matter what. Everything else has to</span>
<a id="L370"></a><span class="ln"> 370</span>  <span class="hljs-comment">/// say who owns it (`--owner-pid`, so it dies with its spawner) or when it</span>
<a id="L371"></a><span class="ln"> 371</span>  <span class="hljs-comment">/// should give up (`--ttl`, so an abandoned one self-terminates); this</span>
<a id="L372"></a><span class="ln"> 372</span>  <span class="hljs-comment">/// closes the incident where a custom-port test daemon outlived the agent</span>
<a id="L373"></a><span class="ln"> 373</span>  <span class="hljs-comment">/// that started it and nobody noticed until it had eaten hours of memory.</span>
<a id="L374"></a><span class="ln"> 374</span>  <span class="hljs-keyword">let</span> decideCustomPortOwnership
<a id="L375"></a><span class="ln"> 375</span>    (defaultMcpPort<span class="hljs-symbol">:</span> int)
<a id="L376"></a><span class="ln"> 376</span>    (mcpPort<span class="hljs-symbol">:</span> int)
<a id="L377"></a><span class="ln"> 377</span>    (ownership<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>)
<a id="L378"></a><span class="ln"> 378</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">CustomPortOwnershipDecision</span> <span class="hljs-symbol">=</span>
<a id="L379"></a><span class="ln"> 379</span>    <span class="hljs-keyword">match</span> mcpPort <span class="hljs-symbol">=</span> defaultMcpPort, ownership <span class="hljs-keyword">with</span>
<a id="L380"></a><span class="ln"> 380</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CustomPortOwnershipDecision</span>.<span class="hljs-title">Allowed</span>
<a id="L381"></a><span class="ln"> 381</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">Unowned</span> <span class="hljs-symbol">-&gt;</span>
<a id="L382"></a><span class="ln"> 382</span>      <span class="hljs-title">CustomPortOwnershipDecision</span>.<span class="hljs-title">Refused</span>
<a id="L383"></a><span class="ln"> 383</span>        (sprintf <span class="hljs-string">&quot;sagefs: --mcp-port %d needs --owner-pid &lt;pid&gt; or --ttl &lt;duration&gt; — a daemon on a non-default port is somebody&#39;s temporary daemon, and it has to say who owns it or when to give up.&quot;</span> mcpPort)
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedByPid</span> _
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> _
<a id="L386"></a><span class="ln"> 386</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedAndExpiring</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CustomPortOwnershipDecision</span>.<span class="hljs-title">Allowed</span>
<a id="L387"></a><span class="ln"> 387</span>  
<a id="L388"></a><span class="ln"> 388</span>  <span class="hljs-comment">/// The one place the process entry point waits for the work its command started to end. `main` has nothing else to</span>
<a id="L389"></a><span class="ln"> 389</span>  <span class="hljs-comment">/// do, and nothing else waits on the pool, so holding its thread cannot starve a handler.</span>
<a id="L390"></a><span class="ln"> 390</span>  <span class="hljs-keyword">let</span> awaitAtEntryPoint (work<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> &#39;a <span class="hljs-symbol">=</span>
<a id="L391"></a><span class="ln"> 391</span>    work.<span class="hljs-title">GetAwaiter</span>().<span class="hljs-title">GetResult</span>()
<a id="L392"></a><span class="ln"> 392</span>  
<a id="L393"></a><span class="ln"> 393</span>  <span class="hljs-comment">/// Run daemon mode (default behavior).</span>
<a id="L394"></a><span class="ln"> 394</span>  <span class="hljs-keyword">let</span> runDaemon (args<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">=</span>
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-comment">// Fail fast on a non-loopback SAGEFS_BIND_HOST before anything binds. The</span>
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-comment">// supervised watchdog&#39;s child daemon runs this check again.</span>
<a id="L397"></a><span class="ln"> 397</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SageFsConfig</span>.<span class="hljs-title">BindHost</span> <span class="hljs-keyword">with</span>
<a id="L398"></a><span class="ln"> 398</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L399"></a><span class="ln"> 399</span>      eprintfn <span class="hljs-string">&quot;%s&quot;</span> message
<a id="L400"></a><span class="ln"> 400</span>      startupRefusedExitCode
<a id="L401"></a><span class="ln"> 401</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> bindHost <span class="hljs-symbol">-&gt;</span>
<a id="L402"></a><span class="ln"> 402</span>    <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span> resolveMcpPort args
<a id="L403"></a><span class="ln"> 403</span>    <span class="hljs-keyword">let</span> flags <span class="hljs-symbol">=</span> <span class="hljs-title">Args</span>.<span class="hljs-title">DaemonFlags</span>.parse (<span class="hljs-title">Array</span>.toList args)
<a id="L404"></a><span class="ln"> 404</span>    <span class="hljs-comment">// What this daemon was started with, so the Settings page can show the port it bound and the flags in force.</span>
<a id="L405"></a><span class="ln"> 405</span>    <span class="hljs-title">SettingsBootstrap</span>.recordLaunch mcpPort (<span class="hljs-title">Array</span>.toList args)
<a id="L406"></a><span class="ln"> 406</span>    <span class="hljs-keyword">match</span> resolveOwnership args <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span> <span class="hljs-keyword">with</span>
<a id="L407"></a><span class="ln"> 407</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> errors <span class="hljs-symbol">-&gt;</span>
<a id="L408"></a><span class="ln"> 408</span>      eprintfn <span class="hljs-string">&quot;%s&quot;</span> (describeOwnershipRefusal errors)
<a id="L409"></a><span class="ln"> 409</span>      startupRefusedExitCode
<a id="L410"></a><span class="ln"> 410</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> ownership <span class="hljs-symbol">-&gt;</span>
<a id="L411"></a><span class="ln"> 411</span>    <span class="hljs-keyword">match</span> decideCustomPortOwnership (<span class="hljs-title">DaemonPort</span>.configured ()) mcpPort ownership <span class="hljs-keyword">with</span>
<a id="L412"></a><span class="ln"> 412</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CustomPortOwnershipDecision</span>.<span class="hljs-title">Refused</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L413"></a><span class="ln"> 413</span>      eprintfn <span class="hljs-string">&quot;%s&quot;</span> message
<a id="L414"></a><span class="ln"> 414</span>      startupRefusedExitCode
<a id="L415"></a><span class="ln"> 415</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CustomPortOwnershipDecision</span>.<span class="hljs-title">Allowed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L416"></a><span class="ln"> 416</span>    <span class="hljs-keyword">let</span> isSupervised <span class="hljs-symbol">=</span> args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--supervised&quot;</span>)
<a id="L417"></a><span class="ln"> 417</span>    <span class="hljs-keyword">match</span> isSupervised <span class="hljs-keyword">with</span>
<a id="L418"></a><span class="ln"> 418</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L419"></a><span class="ln"> 419</span>      <span class="hljs-keyword">let</span> daemonArgs <span class="hljs-symbol">=</span>
<a id="L420"></a><span class="ln"> 420</span>        args
<a id="L421"></a><span class="ln"> 421</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;--supervised&quot;</span>)
<a id="L422"></a><span class="ln"> 422</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L423"></a><span class="ln"> 423</span>      <span class="hljs-keyword">use</span> cts <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">CancellationTokenSource</span>()
<a id="L424"></a><span class="ln"> 424</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">CancelKeyPress</span>.<span class="hljs-title">Add</span>(<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L425"></a><span class="ln"> 425</span>        e.<span class="hljs-title">Cancel</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L426"></a><span class="ln"> 426</span>        cts.<span class="hljs-title">Cancel</span>())
<a id="L427"></a><span class="ln"> 427</span>      <span class="hljs-comment">// The daemon below the watchdog has the same owner and exits when it dies. The watchdog has to end with it: left</span>
<a id="L428"></a><span class="ln"> 428</span>      <span class="hljs-comment">// running it sees a daemon that &quot;crashed&quot; and starts another for an owner that is gone, again and again (seven</span>
<a id="L429"></a><span class="ln"> 429</span>      <span class="hljs-comment">// restarts in seven minutes when measured), and nothing on the machine says whose they are.</span>
<a id="L430"></a><span class="ln"> 430</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">Ownership</span>.monitoredOwner ownership <span class="hljs-keyword">with</span>
<a id="L431"></a><span class="ln"> 431</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> owner <span class="hljs-symbol">-&gt;</span>
<a id="L432"></a><span class="ln"> 432</span>        <span class="hljs-title">Async</span>.<span class="hljs-title">Start</span>(
<a id="L433"></a><span class="ln"> 433</span>          <span class="hljs-title">OwnerMonitor</span>.run <span class="hljs-title">OwnerMonitor</span>.getProcessById owner cts (<span class="hljs-keyword">fun</span> message <span class="hljs-symbol">-&gt;</span> eprintfn <span class="hljs-string">&quot;[watchdog] %s&quot;</span> message),
<a id="L434"></a><span class="ln"> 434</span>          cts.<span class="hljs-title">Token</span>)
<a id="L435"></a><span class="ln"> 435</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L436"></a><span class="ln"> 436</span>      <span class="hljs-comment">// `main` is the process entry point: it has to wait for the daemon to end, and nothing else is waiting on the pool.</span>
<a id="L437"></a><span class="ln"> 437</span>      <span class="hljs-title">WatchdogRunner</span>.run
<a id="L438"></a><span class="ln"> 438</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Watchdog</span>.defaultConfig
<a id="L439"></a><span class="ln"> 439</span>        daemonArgs
<a id="L440"></a><span class="ln"> 440</span>        <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L441"></a><span class="ln"> 441</span>        cts.<span class="hljs-title">Token</span>
<a id="L442"></a><span class="ln"> 442</span>      <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L443"></a><span class="ln"> 443</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">WatchdogEnd</span>.exitCode
<a id="L444"></a><span class="ln"> 444</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L445"></a><span class="ln"> 445</span>      <span class="hljs-comment">// The same entry-point wait, for the daemon itself.</span>
<a id="L446"></a><span class="ln"> 446</span>      <span class="hljs-title">DaemonMode</span>.run bindHost mcpPort flags ownership
<a id="L447"></a><span class="ln"> 447</span>      <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L448"></a><span class="ln"> 448</span>      <span class="hljs-number">0</span>
<a id="L449"></a><span class="ln"> 449</span>  
<a id="L450"></a><span class="ln"> 450</span>  <span class="hljs-comment">/// `sagefs sweep [--kill]` — reap daemons whose recorded owner is gone.</span>
<a id="L451"></a><span class="ln"> 451</span>  <span class="hljs-comment">/// Read-only by default (report only); `--kill` also terminates the</span>
<a id="L452"></a><span class="ln"> 452</span>  <span class="hljs-comment">/// process and removes its stale daemon-info/registry entry. Never matches</span>
<a id="L453"></a><span class="ln"> 453</span>  <span class="hljs-comment">/// by process name or PPID — only by the owner (pid, startTime) recorded</span>
<a id="L454"></a><span class="ln"> 454</span>  <span class="hljs-comment">/// in the daemon&#39;s own info file.</span>
<a id="L455"></a><span class="ln"> 455</span>  <span class="hljs-keyword">let</span> sweepCommand (kill<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L456"></a><span class="ln"> 456</span>    <span class="hljs-keyword">let</span> isOwnerAlive (pid<span class="hljs-symbol">:</span> int) (startTicks<span class="hljs-symbol">:</span> int64 option) <span class="hljs-symbol">=</span>
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-title">OwnerMonitor</span>.isAlive <span class="hljs-title">OwnerMonitor</span>.getProcessById { <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> pid; <span class="hljs-title">StartTimeTicks</span> <span class="hljs-symbol">=</span> startTicks }
<a id="L458"></a><span class="ln"> 458</span>    <span class="hljs-keyword">let</span> realDir <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonOwnership</span>.realHomeSageFsDir ()
<a id="L459"></a><span class="ln"> 459</span>    <span class="hljs-keyword">let</span> results <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonOwnership</span>.sweep isOwnerAlive realDir
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-keyword">match</span> results <span class="hljs-keyword">with</span>
<a id="L461"></a><span class="ln"> 461</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L462"></a><span class="ln"> 462</span>      printfn <span class="hljs-string">&quot;sweep: no known daemons under %s&quot;</span> realDir
<a id="L463"></a><span class="ln"> 463</span>      <span class="hljs-number">0</span>
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L465"></a><span class="ln"> 465</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> reaped <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L466"></a><span class="ln"> 466</span>      <span class="hljs-keyword">for</span> (registryPath, info, verdict) <span class="hljs-keyword">in</span> results <span class="hljs-keyword">do</span>
<a id="L467"></a><span class="ln"> 467</span>        <span class="hljs-keyword">match</span> verdict <span class="hljs-keyword">with</span>
<a id="L468"></a><span class="ln"> 468</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">SweepVerdict</span>.<span class="hljs-title">Leave</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L469"></a><span class="ln"> 469</span>          printfn <span class="hljs-string">&quot;sweep: leave  pid=%d (%s)&quot;</span> info.<span class="hljs-title">Pid</span> reason
<a id="L470"></a><span class="ln"> 470</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">SweepVerdict</span>.<span class="hljs-title">Reap</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L471"></a><span class="ln"> 471</span>          reaped <span class="hljs-symbol">&lt;-</span> reaped <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L472"></a><span class="ln"> 472</span>          <span class="hljs-keyword">match</span> kill <span class="hljs-keyword">with</span>
<a id="L473"></a><span class="ln"> 473</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L474"></a><span class="ln"> 474</span>            printfn <span class="hljs-string">&quot;sweep: reapable pid=%d (%s) — re-run with --kill to reap it&quot;</span> info.<span class="hljs-title">Pid</span> reason
<a id="L475"></a><span class="ln"> 475</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L476"></a><span class="ln"> 476</span>            <span class="hljs-keyword">let</span> killOutcome <span class="hljs-symbol">=</span>
<a id="L477"></a><span class="ln"> 477</span>              <span class="hljs-keyword">try</span>
<a id="L478"></a><span class="ln"> 478</span>                <span class="hljs-keyword">let</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">GetProcessById</span>(info.<span class="hljs-title">Pid</span>)
<a id="L479"></a><span class="ln"> 479</span>                <span class="hljs-keyword">match</span> proc.<span class="hljs-title">HasExited</span> <span class="hljs-keyword">with</span>
<a id="L480"></a><span class="ln"> 480</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;already exited&quot;</span>
<a id="L481"></a><span class="ln"> 481</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L482"></a><span class="ln"> 482</span>                  <span class="hljs-comment">// The whole tree: the daemon&#39;s FSI host workers are its children, and a daemon-only kill orphans them.</span>
<a id="L483"></a><span class="ln"> 483</span>                  proc.<span class="hljs-title">Kill</span>(entireProcessTree <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L484"></a><span class="ln"> 484</span>                  <span class="hljs-string">&quot;killed&quot;</span>
<a id="L485"></a><span class="ln"> 485</span>              <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;could not kill: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L486"></a><span class="ln"> 486</span>            <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">DaemonInfoFile</span>.delete info.<span class="hljs-title">DataDir</span>
<a id="L487"></a><span class="ln"> 487</span>            <span class="hljs-keyword">try</span>
<a id="L488"></a><span class="ln"> 488</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> info.<span class="hljs-title">DataDir</span>, <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> realDir, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L489"></a><span class="ln"> 489</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L490"></a><span class="ln"> 490</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonOwnership</span>.unregisterSpawned realDir info.<span class="hljs-title">Pid</span>
<a id="L491"></a><span class="ln"> 491</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L492"></a><span class="ln"> 492</span>            <span class="hljs-comment">// The registry entry might be the primary daemon-info.json itself</span>
<a id="L493"></a><span class="ln"> 493</span>            <span class="hljs-comment">// (already handled by `delete info.DataDir` above) or a spawned</span>
<a id="L494"></a><span class="ln"> 494</span>            <span class="hljs-comment">// registration file — remove whichever path this verdict came from.</span>
<a id="L495"></a><span class="ln"> 495</span>            <span class="hljs-keyword">try</span>
<a id="L496"></a><span class="ln"> 496</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> registryPath <span class="hljs-keyword">with</span>
<a id="L497"></a><span class="ln"> 497</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> registryPath
<a id="L498"></a><span class="ln"> 498</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L499"></a><span class="ln"> 499</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L500"></a><span class="ln"> 500</span>            printfn <span class="hljs-string">&quot;sweep: reaped pid=%d (%s, %s)&quot;</span> info.<span class="hljs-title">Pid</span> reason killOutcome
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-keyword">match</span> kill, reaped <span class="hljs-keyword">with</span>
<a id="L502"></a><span class="ln"> 502</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> printfn <span class="hljs-string">&quot;sweep: nothing reapable&quot;</span>
<a id="L503"></a><span class="ln"> 503</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L504"></a><span class="ln"> 504</span>      <span class="hljs-number">0</span>
<a id="L505"></a><span class="ln"> 505</span>  
<a id="L506"></a><span class="ln"> 506</span>  <span class="hljs-comment">/// What the running daemon knows that hygiene cannot read off the disk: its sessions as (id, working directory), and the</span>
<a id="L507"></a><span class="ln"> 507</span>  <span class="hljs-comment">/// checkouts a cohort holds as (path, who). A daemon that did not answer is `DidNotAnswer`, which is not &quot;holds nothing&quot;: a tidy</span>
<a id="L508"></a><span class="ln"> 508</span>  <span class="hljs-comment">/// run on it could remove a checkout the cohort holds.</span>
<a id="L509"></a><span class="ln"> 509</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fetchDaemonFacts (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L510"></a><span class="ln"> 510</span>    task {
<a id="L511"></a><span class="ln"> 511</span>      <span class="hljs-keyword">try</span>
<a id="L512"></a><span class="ln"> 512</span>        <span class="hljs-keyword">use</span> client <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">HttpClient</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.daemonSessionsProbe)
<a id="L513"></a><span class="ln"> 513</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> client.<span class="hljs-title">GetAsync</span>(sprintf <span class="hljs-string">&quot;http://localhost:%d/api/sessions&quot;</span> info.<span class="hljs-title">Port</span>)
<a id="L514"></a><span class="ln"> 514</span>        <span class="hljs-keyword">match</span> resp.<span class="hljs-title">IsSuccessStatusCode</span> <span class="hljs-keyword">with</span>
<a id="L515"></a><span class="ln"> 515</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">DidNotAnswer</span>(sprintf <span class="hljs-string">&quot;it answered HTTP %d&quot;</span> (int resp.<span class="hljs-title">StatusCode</span>))
<a id="L516"></a><span class="ln"> 516</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L517"></a><span class="ln"> 517</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L518"></a><span class="ln"> 518</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">HygieneService</span>.parseSessionsReply body
<a id="L519"></a><span class="ln"> 519</span>      <span class="hljs-keyword">with</span>
<a id="L520"></a><span class="ln"> 520</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">HttpRequestException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">DidNotAnswer</span> ex.<span class="hljs-title">Message</span>
<a id="L521"></a><span class="ln"> 521</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">TaskCanceledException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">DidNotAnswer</span> <span class="hljs-string">&quot;it did not answer in time&quot;</span>
<a id="L522"></a><span class="ln"> 522</span>    }
<a id="L523"></a><span class="ln"> 523</span>  
<a id="L524"></a><span class="ln"> 524</span>  <span class="hljs-comment">/// `sagefs hygiene --rescue &lt;name&gt;`: the work of one worktree on `rescue/&lt;name&gt;`, rebased on the base, and what the base</span>
<a id="L525"></a><span class="ln"> 525</span>  <span class="hljs-comment">/// already has of it.</span>
<a id="L526"></a><span class="ln"> 526</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rescueCommand (repo<span class="hljs-symbol">:</span> string) (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L527"></a><span class="ln"> 527</span>    task {
<a id="L528"></a><span class="ln"> 528</span>      <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">:</span> <span class="hljs-title">HygieneRescue</span>.<span class="hljs-title">RescueContext</span> <span class="hljs-symbol">=</span>
<a id="L529"></a><span class="ln"> 529</span>        { <span class="hljs-title">Git</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneGather</span>.runGit
<a id="L530"></a><span class="ln"> 530</span>          <span class="hljs-title">GitEnv</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneGather</span>.runGitEnv
<a id="L531"></a><span class="ln"> 531</span>          <span class="hljs-title">Repo</span> <span class="hljs-symbol">=</span> repo
<a id="L532"></a><span class="ln"> 532</span>          <span class="hljs-title">ScratchDir</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>() }
<a id="L533"></a><span class="ln"> 533</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneRescue</span>.rescue ctx name
<a id="L534"></a><span class="ln"> 534</span>      printfn <span class="hljs-string">&quot;%s&quot;</span> (<span class="hljs-title">HygieneRescue</span>.describe result)
<a id="L535"></a><span class="ln"> 535</span>      <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L536"></a><span class="ln"> 536</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneRescue</span>.<span class="hljs-title">RescueResult</span>.<span class="hljs-title">Rescued</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-number">0</span>
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneRescue</span>.<span class="hljs-title">RescueResult</span>.<span class="hljs-title">NoSuchWorktree</span> _
<a id="L538"></a><span class="ln"> 538</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneRescue</span>.<span class="hljs-title">RescueResult</span>.<span class="hljs-title">CouldNotRescue</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-number">1</span>
<a id="L539"></a><span class="ln"> 539</span>    }
<a id="L540"></a><span class="ln"> 540</span>  
<a id="L541"></a><span class="ln"> 541</span>  <span class="hljs-comment">/// `sagefs hygiene [--tidy | --rescue NAME] [--repo PATH]` — what agents left behind, as a dry-run plan. `--tidy` runs only the</span>
<a id="L542"></a><span class="ln"> 542</span>  <span class="hljs-comment">/// safe part, for the plan it just printed, and every step looks at its target again before it acts. `--rescue` makes a branch</span>
<a id="L543"></a><span class="ln"> 543</span>  <span class="hljs-comment">/// of one worktree&#39;s work.</span>
<a id="L544"></a><span class="ln"> 544</span>  <span class="hljs-keyword">let</span> hygieneCommand (action<span class="hljs-symbol">:</span> <span class="hljs-title">HygieneAction</span>) (repoArg<span class="hljs-symbol">:</span> string) (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L545"></a><span class="ln"> 545</span>    task {
<a id="L546"></a><span class="ln"> 546</span>      <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> repoArg <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span> <span class="hljs-symbol">|</span> given <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> given
<a id="L547"></a><span class="ln"> 547</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">HygieneService</span>.mainRepoOf start <span class="hljs-keyword">with</span>
<a id="L548"></a><span class="ln"> 548</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L549"></a><span class="ln"> 549</span>        eprintfn <span class="hljs-string">&quot;hygiene: %s is not inside a git checkout. Run it from the repository, or pass --repo PATH.&quot;</span> start
<a id="L550"></a><span class="ln"> 550</span>        <span class="hljs-keyword">return</span> <span class="hljs-number">1</span>
<a id="L551"></a><span class="ln"> 551</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> repo <span class="hljs-symbol">-&gt;</span>
<a id="L552"></a><span class="ln"> 552</span>        <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L553"></a><span class="ln"> 553</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">Rescue</span> name <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> rescueCommand repo name
<a id="L554"></a><span class="ln"> 554</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">ShowPlan</span>
<a id="L555"></a><span class="ln"> 555</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">TidySafe</span> <span class="hljs-symbol">-&gt;</span>
<a id="L556"></a><span class="ln"> 556</span>          <span class="hljs-keyword">let</span> loc <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.locationsFor repo
<a id="L557"></a><span class="ln"> 557</span>          <span class="hljs-keyword">let</span> daemon <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonState</span>.readOnPort mcpPort
<a id="L558"></a><span class="ln"> 558</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> facts <span class="hljs-symbol">=</span>
<a id="L559"></a><span class="ln"> 559</span>            <span class="hljs-keyword">match</span> daemon <span class="hljs-keyword">with</span>
<a id="L560"></a><span class="ln"> 560</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> info <span class="hljs-symbol">-&gt;</span> fetchDaemonFacts info
<a id="L561"></a><span class="ln"> 561</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">NoDaemon</span>
<a id="L562"></a><span class="ln"> 562</span>          <span class="hljs-keyword">let</span> sessions, cohortHeld <span class="hljs-symbol">=</span>
<a id="L563"></a><span class="ln"> 563</span>            <span class="hljs-keyword">match</span> facts <span class="hljs-keyword">with</span>
<a id="L564"></a><span class="ln"> 564</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">Answered</span>(sessions, held) <span class="hljs-symbol">-&gt;</span> sessions, held
<a id="L565"></a><span class="ln"> 565</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">NoDaemon</span>
<a id="L566"></a><span class="ln"> 566</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">DidNotAnswer</span> _ <span class="hljs-symbol">-&gt;</span> [], []
<a id="L567"></a><span class="ln"> 567</span>          <span class="hljs-keyword">let</span> owners <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">OwnerLedger</span>.read loc.<span class="hljs-title">DataDir</span>
<a id="L568"></a><span class="ln"> 568</span>          <span class="hljs-keyword">let</span> connection <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> daemon <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> (<span class="hljs-keyword">fun</span> (_<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>) <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> (<span class="hljs-keyword">fun</span> (_<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L569"></a><span class="ln"> 569</span>          <span class="hljs-comment">// This process has no capability table: what the daemon says a cohort holds is what counts here.</span>
<a id="L570"></a><span class="ln"> 570</span>          <span class="hljs-keyword">let</span> live () <span class="hljs-symbol">=</span> { <span class="hljs-title">HygieneService</span>.liveFactsOf sessions owners connection <span class="hljs-keyword">with</span> <span class="hljs-title">CohortHeld</span> <span class="hljs-symbol">=</span> cohortHeld }
<a id="L571"></a><span class="ln"> 571</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> snapshot <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.take loc (live ())
<a id="L572"></a><span class="ln"> 572</span>          printfn <span class="hljs-string">&quot;%s&quot;</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.renderPlan snapshot.<span class="hljs-title">Leftovers</span> snapshot.<span class="hljs-title">Plan</span>)
<a id="L573"></a><span class="ln"> 573</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">SalvageRefs</span>.describe <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> snapshot.<span class="hljs-title">Salvage</span> <span class="hljs-keyword">with</span>
<a id="L574"></a><span class="ln"> 574</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> line <span class="hljs-symbol">-&gt;</span> printfn <span class="hljs-string">&quot;\n%s&quot;</span> line
<a id="L575"></a><span class="ln"> 575</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L576"></a><span class="ln"> 576</span>          <span class="hljs-keyword">match</span> facts <span class="hljs-keyword">with</span>
<a id="L577"></a><span class="ln"> 577</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">DidNotAnswer</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L578"></a><span class="ln"> 578</span>            eprintfn <span class="hljs-string">&quot;hygiene: the daemon on port %d did not answer (%s), so what it holds is unknown. The plan above does not know the cohort&#39;s checkouts.&quot;</span> mcpPort why
<a id="L579"></a><span class="ln"> 579</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">Answered</span> _
<a id="L580"></a><span class="ln"> 580</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">NoDaemon</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L581"></a><span class="ln"> 581</span>          <span class="hljs-keyword">match</span> action, facts <span class="hljs-keyword">with</span>
<a id="L582"></a><span class="ln"> 582</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">ShowPlan</span>, _
<a id="L583"></a><span class="ln"> 583</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">Rescue</span> _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-number">0</span>
<a id="L584"></a><span class="ln"> 584</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">TidySafe</span>, <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">DidNotAnswer</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L585"></a><span class="ln"> 585</span>            eprintfn <span class="hljs-string">&quot;hygiene: nothing was tidied. Run it again once the daemon answers (`sagefs status`), or stop it first.&quot;</span>
<a id="L586"></a><span class="ln"> 586</span>            <span class="hljs-keyword">return</span> <span class="hljs-number">1</span>
<a id="L587"></a><span class="ln"> 587</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneAction</span>.<span class="hljs-title">TidySafe</span>, (<span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">Answered</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">DaemonFacts</span>.<span class="hljs-title">NoDaemon</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L588"></a><span class="ln"> 588</span>            printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L589"></a><span class="ln"> 589</span>            <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> <span class="hljs-title">HygieneService</span>.tidy loc live snapshot.<span class="hljs-title">Plan</span>.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span>
<a id="L590"></a><span class="ln"> 590</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidyOutcome</span>.<span class="hljs-title">Tidied</span>(report, _) <span class="hljs-symbol">-&gt;</span>
<a id="L591"></a><span class="ln"> 591</span>              printfn <span class="hljs-string">&quot;%s&quot;</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.renderReport report)
<a id="L592"></a><span class="ln"> 592</span>              <span class="hljs-keyword">return</span> <span class="hljs-number">0</span>
<a id="L593"></a><span class="ln"> 593</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidyOutcome</span>.<span class="hljs-title">NotConfirmed</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L594"></a><span class="ln"> 594</span>              eprintfn <span class="hljs-string">&quot;hygiene: the workspace changed while it was being looked at; run it again to see the new plan.&quot;</span>
<a id="L595"></a><span class="ln"> 595</span>              <span class="hljs-keyword">return</span> <span class="hljs-number">1</span>
<a id="L596"></a><span class="ln"> 596</span>    }
<a id="L597"></a><span class="ln"> 597</span>  
<a id="L598"></a><span class="ln"> 598</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonLaunchDecision</span> <span class="hljs-symbol">=</span>
<a id="L599"></a><span class="ln"> 599</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AttachToExistingDaemon</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DaemonInfo</span>
<a id="L600"></a><span class="ln"> 600</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StartNewDaemon</span>
<a id="L601"></a><span class="ln"> 601</span>  
<a id="L602"></a><span class="ln"> 602</span>  <span class="hljs-keyword">let</span> decideDaemonLaunch
<a id="L603"></a><span class="ln"> 603</span>    (readOnPort<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonInfo</span> option)
<a id="L604"></a><span class="ln"> 604</span>    (mcpPort<span class="hljs-symbol">:</span> int)
<a id="L605"></a><span class="ln"> 605</span>    <span class="hljs-symbol">=</span>
<a id="L606"></a><span class="ln"> 606</span>    <span class="hljs-keyword">match</span> readOnPort mcpPort <span class="hljs-keyword">with</span>
<a id="L607"></a><span class="ln"> 607</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> info <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AttachToExistingDaemon</span> info
<a id="L608"></a><span class="ln"> 608</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StartNewDaemon</span>
<a id="L609"></a><span class="ln"> 609</span>  
<a id="L610"></a><span class="ln"> 610</span>  <span class="hljs-comment">/// Result of the fallback force-kill performed when graceful shutdown fails.</span>
<a id="L611"></a><span class="ln"> 611</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StopKillResult</span> <span class="hljs-symbol">=</span>
<a id="L612"></a><span class="ln"> 612</span>    <span class="hljs-comment">/// Process was found and terminated.</span>
<a id="L613"></a><span class="ln"> 613</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StopKilled</span>
<a id="L614"></a><span class="ln"> 614</span>    <span class="hljs-comment">/// Process is gone (stale PID from a dead daemon&#39;s state file).</span>
<a id="L615"></a><span class="ln"> 615</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StopProcessGone</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L616"></a><span class="ln"> 616</span>    <span class="hljs-comment">/// Process exists but could not be killed for another reason.</span>
<a id="L617"></a><span class="ln"> 617</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StopKillFailed</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L618"></a><span class="ln"> 618</span>  
<a id="L619"></a><span class="ln"> 619</span>  <span class="hljs-comment">/// The `sagefs stop` command with every daemon interaction injected so exit</span>
<a id="L620"></a><span class="ln"> 620</span>  <span class="hljs-comment">/// codes are testable without touching a real daemon:</span>
<a id="L621"></a><span class="ln"> 621</span>  <span class="hljs-comment">///   readOnPort     - the HTTP probe (stale-pid / no-daemon / running cases)</span>
<a id="L622"></a><span class="ln"> 622</span>  <span class="hljs-comment">///   wedgedPid      - a locally-recorded pid for this port, valid only while</span>
<a id="L623"></a><span class="ln"> 623</span>  <span class="hljs-comment">///                    that process is still alive (see DaemonPresence) — the</span>
<a id="L624"></a><span class="ln"> 624</span>  <span class="hljs-comment">///                    third state readOnPort alone cannot see: a daemon that</span>
<a id="L625"></a><span class="ln"> 625</span>  <span class="hljs-comment">///                    is holding the port but never answers HTTP</span>
<a id="L626"></a><span class="ln"> 626</span>  <span class="hljs-comment">///   requestShutdown - graceful HTTP shutdown request</span>
<a id="L627"></a><span class="ln"> 627</span>  <span class="hljs-comment">///   killProcess    - fallback force-kill of the recorded PID</span>
<a id="L628"></a><span class="ln"> 628</span>  <span class="hljs-comment">///   waitForExit    - whether the daemon&#39;s process actually exited after the request</span>
<a id="L629"></a><span class="ln"> 629</span>  <span class="hljs-comment">/// A stop that did nothing is NOT success: &quot;No daemon running&quot; and</span>
<a id="L630"></a><span class="ln"> 630</span>  <span class="hljs-comment">/// &quot;Daemon was not running (stale PID N)&quot; both exit NON-zero so automation can</span>
<a id="L631"></a><span class="ln"> 631</span>  <span class="hljs-comment">/// tell a successful stop from a no-op.</span>
<a id="L632"></a><span class="ln"> 632</span>  <span class="hljs-comment">/// Whether the daemon&#39;s process exited after a graceful shutdown request.</span>
<a id="L633"></a><span class="ln"> 633</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L634"></a><span class="ln"> 634</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StopWait</span> <span class="hljs-symbol">=</span>
<a id="L635"></a><span class="ln"> 635</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Exited</span>
<a id="L636"></a><span class="ln"> 636</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StillRunning</span>
<a id="L637"></a><span class="ln"> 637</span>  
<a id="L638"></a><span class="ln"> 638</span>  <span class="hljs-comment">/// The exit code for a stop that ended the daemon while something will start a new one: a service unit, a watchdog,</span>
<a id="L639"></a><span class="ln"> 639</span>  <span class="hljs-comment">/// or an agent&#39;s bridge. Exit 0 would tell a script there is no daemon, and five seconds later there is one.</span>
<a id="L640"></a><span class="ln"> 640</span>  <span class="hljs-keyword">let</span> stopWillRestartExitCode <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>
<a id="L641"></a><span class="ln"> 641</span>  
<a id="L642"></a><span class="ln"> 642</span>  <span class="hljs-keyword">let</span> stopCommand
<a id="L643"></a><span class="ln"> 643</span>    (readOnPort<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonInfo</span> option)
<a id="L644"></a><span class="ln"> 644</span>    (wedgedPid<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> int option)
<a id="L645"></a><span class="ln"> 645</span>    (requestShutdown<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> bool)
<a id="L646"></a><span class="ln"> 646</span>    (killProcess<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopKillResult</span>)
<a id="L647"></a><span class="ln"> 647</span>    (waitForExit<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopWait</span>)
<a id="L648"></a><span class="ln"> 648</span>    (restartersOf<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span> list)
<a id="L649"></a><span class="ln"> 649</span>    (mcpPort<span class="hljs-symbol">:</span> int)
<a id="L650"></a><span class="ln"> 650</span>    <span class="hljs-symbol">=</span>
<a id="L651"></a><span class="ln"> 651</span>    <span class="hljs-comment">// `restarters` is read before the stop: what restarts a daemon is read off its process, which is gone afterwards.</span>
<a id="L652"></a><span class="ln"> 652</span>    <span class="hljs-keyword">let</span> stopped (restarters<span class="hljs-symbol">:</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span> list) (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L653"></a><span class="ln"> 653</span>      printfn <span class="hljs-string">&quot;Daemon stopped (PID %d)&quot;</span> pid
<a id="L654"></a><span class="ln"> 654</span>      <span class="hljs-keyword">match</span> restarters <span class="hljs-keyword">with</span>
<a id="L655"></a><span class="ln"> 655</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L656"></a><span class="ln"> 656</span>      <span class="hljs-symbol">|</span> found <span class="hljs-symbol">-&gt;</span>
<a id="L657"></a><span class="ln"> 657</span>        printfn <span class="hljs-string">&quot;It will come back:&quot;</span>
<a id="L658"></a><span class="ln"> 658</span>        <span class="hljs-keyword">for</span> restarter <span class="hljs-keyword">in</span> found <span class="hljs-keyword">do</span>
<a id="L659"></a><span class="ln"> 659</span>          printfn <span class="hljs-string">&quot;  - %s&quot;</span> (<span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span>.describe restarter)
<a id="L660"></a><span class="ln"> 660</span>        stopWillRestartExitCode
<a id="L661"></a><span class="ln"> 661</span>    <span class="hljs-keyword">let</span> reportKill (restarters<span class="hljs-symbol">:</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span> list) (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L662"></a><span class="ln"> 662</span>      <span class="hljs-keyword">match</span> killProcess pid <span class="hljs-keyword">with</span>
<a id="L663"></a><span class="ln"> 663</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopKilled</span> <span class="hljs-symbol">-&gt;</span> stopped restarters pid
<a id="L664"></a><span class="ln"> 664</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopProcessGone</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L665"></a><span class="ln"> 665</span>        eprintfn <span class="hljs-string">&quot;Stop daemon error for PID %d: %s&quot;</span> pid message
<a id="L666"></a><span class="ln"> 666</span>        printfn <span class="hljs-string">&quot;Daemon was not running (stale PID %d)&quot;</span> pid
<a id="L667"></a><span class="ln"> 667</span>        <span class="hljs-number">1</span>
<a id="L668"></a><span class="ln"> 668</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopKillFailed</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L669"></a><span class="ln"> 669</span>        eprintfn <span class="hljs-string">&quot;Stop daemon error for PID %d: %s&quot;</span> pid message
<a id="L670"></a><span class="ln"> 670</span>        printfn <span class="hljs-string">&quot;Daemon was not running (stale PID %d)&quot;</span> pid
<a id="L671"></a><span class="ln"> 671</span>        <span class="hljs-number">1</span>
<a id="L672"></a><span class="ln"> 672</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonPresence</span>.classify (readOnPort mcpPort) (wedgedPid mcpPort) <span class="hljs-keyword">with</span>
<a id="L673"></a><span class="ln"> 673</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Running</span> info <span class="hljs-symbol">-&gt;</span>
<a id="L674"></a><span class="ln"> 674</span>      <span class="hljs-keyword">let</span> restarters <span class="hljs-symbol">=</span> restartersOf info.<span class="hljs-title">Pid</span>
<a id="L675"></a><span class="ln"> 675</span>      <span class="hljs-keyword">match</span> requestShutdown mcpPort <span class="hljs-keyword">with</span>
<a id="L676"></a><span class="ln"> 676</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L677"></a><span class="ln"> 677</span>        <span class="hljs-comment">// Accepting the request is not stopping: report success once the process is gone.</span>
<a id="L678"></a><span class="ln"> 678</span>        <span class="hljs-keyword">match</span> waitForExit info.<span class="hljs-title">Pid</span> <span class="hljs-keyword">with</span>
<a id="L679"></a><span class="ln"> 679</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">StopWait</span>.<span class="hljs-title">Exited</span> <span class="hljs-symbol">-&gt;</span> stopped restarters info.<span class="hljs-title">Pid</span>
<a id="L680"></a><span class="ln"> 680</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">StopWait</span>.<span class="hljs-title">StillRunning</span> <span class="hljs-symbol">-&gt;</span>
<a id="L681"></a><span class="ln"> 681</span>          eprintfn <span class="hljs-string">&quot;Daemon PID %d did not exit after the shutdown request; killing it&quot;</span> info.<span class="hljs-title">Pid</span>
<a id="L682"></a><span class="ln"> 682</span>          reportKill restarters info.<span class="hljs-title">Pid</span>
<a id="L683"></a><span class="ln"> 683</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> reportKill restarters info.<span class="hljs-title">Pid</span>
<a id="L684"></a><span class="ln"> 684</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Wedged</span> pid <span class="hljs-symbol">-&gt;</span>
<a id="L685"></a><span class="ln"> 685</span>      <span class="hljs-comment">// It never answered HTTP, so a graceful shutdown request would just time</span>
<a id="L686"></a><span class="ln"> 686</span>      <span class="hljs-comment">// out — go straight to the kill this state exists to enable.</span>
<a id="L687"></a><span class="ln"> 687</span>      eprintfn <span class="hljs-string">&quot;Daemon on port %d is wedged: process %d is holding the port but never answered. Killing it directly.&quot;</span> mcpPort pid
<a id="L688"></a><span class="ln"> 688</span>      reportKill (restartersOf pid) pid
<a id="L689"></a><span class="ln"> 689</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-symbol">-&gt;</span>
<a id="L690"></a><span class="ln"> 690</span>      printfn <span class="hljs-string">&quot;No daemon running&quot;</span>
<a id="L691"></a><span class="ln"> 691</span>      <span class="hljs-number">1</span>
<a id="L692"></a><span class="ln"> 692</span>  
<a id="L693"></a><span class="ln"> 693</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stopKillProcess (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L694"></a><span class="ln"> 694</span>    <span class="hljs-keyword">try</span>
<a id="L695"></a><span class="ln"> 695</span>      <span class="hljs-keyword">let</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">GetProcessById</span>(pid)
<a id="L696"></a><span class="ln"> 696</span>      <span class="hljs-keyword">if</span> proc.<span class="hljs-title">HasExited</span> <span class="hljs-keyword">then</span>
<a id="L697"></a><span class="ln"> 697</span>        <span class="hljs-title">StopProcessGone</span> (sprintf <span class="hljs-string">&quot;process %d has already exited&quot;</span> pid)
<a id="L698"></a><span class="ln"> 698</span>      <span class="hljs-keyword">else</span>
<a id="L699"></a><span class="ln"> 699</span>        <span class="hljs-comment">// The whole tree: the daemon&#39;s FSI host workers are its children, and a daemon-only kill orphans them.</span>
<a id="L700"></a><span class="ln"> 700</span>        proc.<span class="hljs-title">Kill</span>(entireProcessTree <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L701"></a><span class="ln"> 701</span>        proc.<span class="hljs-title">WaitForExit</span>(int <span class="hljs-title">Timeouts</span>.stopKillExit.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L702"></a><span class="ln"> 702</span>        <span class="hljs-title">StopKilled</span>
<a id="L703"></a><span class="ln"> 703</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L704"></a><span class="ln"> 704</span>      <span class="hljs-title">StopProcessGone</span> ex.<span class="hljs-title">Message</span>
<a id="L705"></a><span class="ln"> 705</span>  
<a id="L706"></a><span class="ln"> 706</span>  <span class="hljs-comment">/// Waits for the daemon&#39;s process to exit after a shutdown request.</span>
<a id="L707"></a><span class="ln"> 707</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stopWaitForExit (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">StopWait</span> <span class="hljs-symbol">=</span>
<a id="L708"></a><span class="ln"> 708</span>    <span class="hljs-keyword">try</span>
<a id="L709"></a><span class="ln"> 709</span>      <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">GetProcessById</span>(pid)
<a id="L710"></a><span class="ln"> 710</span>      <span class="hljs-comment">// Room for a normal graceful shutdown (manifest save, stopping workers) before the fallback kill.</span>
<a id="L711"></a><span class="ln"> 711</span>      <span class="hljs-keyword">match</span> proc.<span class="hljs-title">WaitForExit</span>(int <span class="hljs-title">Timeouts</span>.stopGracefulExit.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-keyword">with</span>
<a id="L712"></a><span class="ln"> 712</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopWait</span>.<span class="hljs-title">Exited</span>
<a id="L713"></a><span class="ln"> 713</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopWait</span>.<span class="hljs-title">StillRunning</span>
<a id="L714"></a><span class="ln"> 714</span>    <span class="hljs-keyword">with</span>
<a id="L715"></a><span class="ln"> 715</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ArgumentException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopWait</span>.<span class="hljs-title">Exited</span>
<a id="L716"></a><span class="ln"> 716</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopWait</span>.<span class="hljs-title">Exited</span>
<a id="L717"></a><span class="ln"> 717</span>  
<a id="L718"></a><span class="ln"> 718</span>  <span class="hljs-comment">/// `sagefs uninstall`: what SageFs left on this machine, and how each piece goes. The plan is pure over what was</span>
<a id="L719"></a><span class="ln"> 719</span>  <span class="hljs-comment">/// found; the edge (`uninstallCommand`) finds the pieces and carries out only what a flag asked for. By default it</span>
<a id="L720"></a><span class="ln"> 720</span>  <span class="hljs-comment">/// prints, and user data goes only with both `--purge-data` and `--yes`.</span>
<a id="L721"></a><span class="ln"> 721</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">UninstallPlan</span> <span class="hljs-symbol">=</span>
<a id="L722"></a><span class="ln"> 722</span>    <span class="hljs-comment">/// The data folders SageFs writes outside a project.</span>
<a id="L723"></a><span class="ln"> 723</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L724"></a><span class="ln"> 724</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">DataKind</span> <span class="hljs-symbol">=</span>
<a id="L725"></a><span class="ln"> 725</span>      <span class="hljs-comment">/// `~/.SageFs`: manifests, worker logs, daemon-info, settings, operator.token, the friction and cohort stores.</span>
<a id="L726"></a><span class="ln"> 726</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">State</span>
<a id="L727"></a><span class="ln"> 727</span>      <span class="hljs-comment">/// The daemon&#39;s own log folder.</span>
<a id="L728"></a><span class="ln"> 728</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Logs</span>
<a id="L729"></a><span class="ln"> 729</span>      <span class="hljs-comment">/// The config folder (`ApplicationData/SageFs`).</span>
<a id="L730"></a><span class="ln"> 730</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Config</span>
<a id="L731"></a><span class="ln"> 731</span>      <span class="hljs-comment">/// The working directory a service runs the daemon in.</span>
<a id="L732"></a><span class="ln"> 732</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ServiceWorkingDirectory</span>
<a id="L733"></a><span class="ln"> 733</span>      <span class="hljs-comment">/// The macOS service&#39;s console logs.</span>
<a id="L734"></a><span class="ln"> 734</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ServiceLogs</span>
<a id="L735"></a><span class="ln"> 735</span>      <span class="hljs-comment">/// `scripts/install-local.fsx`&#39;s state, on a machine that builds SageFs from source.</span>
<a id="L736"></a><span class="ln"> 736</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DeveloperInstallState</span>
<a id="L737"></a><span class="ln"> 737</span>      <span class="hljs-comment">/// The release gate&#39;s checkouts and records, on a machine that builds SageFs from source.</span>
<a id="L738"></a><span class="ln"> 738</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GateState</span>
<a id="L739"></a><span class="ln"> 739</span>  
<a id="L740"></a><span class="ln"> 740</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">DataKind</span> <span class="hljs-symbol">=</span>
<a id="L741"></a><span class="ln"> 741</span>      <span class="hljs-keyword">let</span> describe (kind<span class="hljs-symbol">:</span> <span class="hljs-title">DataKind</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L742"></a><span class="ln"> 742</span>        <span class="hljs-keyword">match</span> kind <span class="hljs-keyword">with</span>
<a id="L743"></a><span class="ln"> 743</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">State</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SageFs state (sessions, settings, tokens, stores)&quot;</span>
<a id="L744"></a><span class="ln"> 744</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">Logs</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Daemon logs&quot;</span>
<a id="L745"></a><span class="ln"> 745</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">Config</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SageFs config&quot;</span>
<a id="L746"></a><span class="ln"> 746</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">ServiceWorkingDirectory</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The service&#39;s working directory&quot;</span>
<a id="L747"></a><span class="ln"> 747</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">ServiceLogs</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The service&#39;s console logs&quot;</span>
<a id="L748"></a><span class="ln"> 748</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">DeveloperInstallState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;install-local.fsx state&quot;</span>
<a id="L749"></a><span class="ln"> 749</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DataKind</span>.<span class="hljs-title">GateState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Release gate state&quot;</span>
<a id="L750"></a><span class="ln"> 750</span>  
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-comment">/// One thing SageFs left behind.</span>
<a id="L752"></a><span class="ln"> 752</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L753"></a><span class="ln"> 753</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Leftover</span> <span class="hljs-symbol">=</span>
<a id="L754"></a><span class="ln"> 754</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Daemon</span> <span class="hljs-keyword">of</span> pid<span class="hljs-symbol">:</span> int
<a id="L755"></a><span class="ln"> 755</span>      <span class="hljs-comment">/// The unit file, then its drop-in folder when it has one.</span>
<a id="L756"></a><span class="ln"> 756</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SystemdUnit</span> <span class="hljs-keyword">of</span> paths<span class="hljs-symbol">:</span> string list
<a id="L757"></a><span class="ln"> 757</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LaunchdAgent</span> <span class="hljs-keyword">of</span> plist<span class="hljs-symbol">:</span> string
<a id="L758"></a><span class="ln"> 758</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AgentSkill</span> <span class="hljs-keyword">of</span> directory<span class="hljs-symbol">:</span> string
<a id="L759"></a><span class="ln"> 759</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Data</span> <span class="hljs-keyword">of</span> kind<span class="hljs-symbol">:</span> <span class="hljs-title">DataKind</span> <span class="hljs-symbol">*</span> path<span class="hljs-symbol">:</span> string
<a id="L760"></a><span class="ln"> 760</span>  
<a id="L761"></a><span class="ln"> 761</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Options</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Stop</span><span class="hljs-symbol">:</span> bool; <span class="hljs-title">RemoveService</span><span class="hljs-symbol">:</span> bool; <span class="hljs-title">PurgeData</span><span class="hljs-symbol">:</span> bool; <span class="hljs-title">Yes</span><span class="hljs-symbol">:</span> bool }
<a id="L762"></a><span class="ln"> 762</span>  
<a id="L763"></a><span class="ln"> 763</span>    <span class="hljs-comment">/// What the edge does for a step a flag asked for.</span>
<a id="L764"></a><span class="ln"> 764</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L765"></a><span class="ln"> 765</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Effect</span> <span class="hljs-symbol">=</span>
<a id="L766"></a><span class="ln"> 766</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopDaemon</span> <span class="hljs-keyword">of</span> pid<span class="hljs-symbol">:</span> int
<a id="L767"></a><span class="ln"> 767</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RemoveSystemdUnit</span> <span class="hljs-keyword">of</span> paths<span class="hljs-symbol">:</span> string list
<a id="L768"></a><span class="ln"> 768</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RemoveLaunchdAgent</span> <span class="hljs-keyword">of</span> plist<span class="hljs-symbol">:</span> string
<a id="L769"></a><span class="ln"> 769</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DeletePath</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L770"></a><span class="ln"> 770</span>  
<a id="L771"></a><span class="ln"> 771</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L772"></a><span class="ln"> 772</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span>
<a id="L773"></a><span class="ln"> 773</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Perform</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Effect</span>
<a id="L774"></a><span class="ln"> 774</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PrintOnly</span>
<a id="L775"></a><span class="ln"> 775</span>  
<a id="L776"></a><span class="ln"> 776</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Step</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">What</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Command</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Run</span><span class="hljs-symbol">:</span> <span class="hljs-title">Run</span> }
<a id="L777"></a><span class="ln"> 777</span>  
<a id="L778"></a><span class="ln"> 778</span>    <span class="hljs-comment">/// The shell the printed commands are written for.</span>
<a id="L779"></a><span class="ln"> 779</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L780"></a><span class="ln"> 780</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Shell</span> <span class="hljs-symbol">=</span>
<a id="L781"></a><span class="ln"> 781</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Posix</span>
<a id="L782"></a><span class="ln"> 782</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PowerShell</span>
<a id="L783"></a><span class="ln"> 783</span>  
<a id="L784"></a><span class="ln"> 784</span>    <span class="hljs-keyword">let</span> toolCommand <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dotnet tool uninstall --global SageFs&quot;</span>
<a id="L785"></a><span class="ln"> 785</span>  
<a id="L786"></a><span class="ln"> 786</span>    <span class="hljs-keyword">let</span> parseArgs (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Options</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L787"></a><span class="ln"> 787</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> go (options<span class="hljs-symbol">:</span> <span class="hljs-title">Options</span>) (rest<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L788"></a><span class="ln"> 788</span>        <span class="hljs-keyword">match</span> rest <span class="hljs-keyword">with</span>
<a id="L789"></a><span class="ln"> 789</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> options
<a id="L790"></a><span class="ln"> 790</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--stop&quot;</span> <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span> go { options <span class="hljs-keyword">with</span> <span class="hljs-title">Stop</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span> } tail
<a id="L791"></a><span class="ln"> 791</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--remove-service&quot;</span> <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span> go { options <span class="hljs-keyword">with</span> <span class="hljs-title">RemoveService</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span> } tail
<a id="L792"></a><span class="ln"> 792</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--purge-data&quot;</span> <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span> go { options <span class="hljs-keyword">with</span> <span class="hljs-title">PurgeData</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span> } tail
<a id="L793"></a><span class="ln"> 793</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--yes&quot;</span> <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span> go { options <span class="hljs-keyword">with</span> <span class="hljs-title">Yes</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span> } tail
<a id="L794"></a><span class="ln"> 794</span>        <span class="hljs-comment">// The daemon to look for is read by the caller.</span>
<a id="L795"></a><span class="ln"> 795</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span> go options tail
<a id="L796"></a><span class="ln"> 796</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L797"></a><span class="ln"> 797</span>          <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;`%s` is not an uninstall flag. The flags are --stop, --remove-service, --purge-data, --yes and --mcp-port.&quot;</span> other)
<a id="L798"></a><span class="ln"> 798</span>      go { <span class="hljs-title">Stop</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>; <span class="hljs-title">RemoveService</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>; <span class="hljs-title">PurgeData</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>; <span class="hljs-title">Yes</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span> } args
<a id="L799"></a><span class="ln"> 799</span>  
<a id="L800"></a><span class="ln"> 800</span>    <span class="hljs-comment">/// The service goes first (it would start the daemon again), then the daemon, the skill and the data. The tool</span>
<a id="L801"></a><span class="ln"> 801</span>    <span class="hljs-comment">/// itself is last.</span>
<a id="L802"></a><span class="ln"> 802</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rank (leftover<span class="hljs-symbol">:</span> <span class="hljs-title">Leftover</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L803"></a><span class="ln"> 803</span>      <span class="hljs-keyword">match</span> leftover <span class="hljs-keyword">with</span>
<a id="L804"></a><span class="ln"> 804</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">SystemdUnit</span> _
<a id="L805"></a><span class="ln"> 805</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">LaunchdAgent</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L806"></a><span class="ln"> 806</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">Daemon</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L807"></a><span class="ln"> 807</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">AgentSkill</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2</span>
<a id="L808"></a><span class="ln"> 808</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">Data</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">3</span>
<a id="L809"></a><span class="ln"> 809</span>  
<a id="L810"></a><span class="ln"> 810</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> removeCommand (shell<span class="hljs-symbol">:</span> <span class="hljs-title">Shell</span>) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L811"></a><span class="ln"> 811</span>      <span class="hljs-keyword">match</span> shell <span class="hljs-keyword">with</span>
<a id="L812"></a><span class="ln"> 812</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Shell</span>.<span class="hljs-title">Posix</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;rm -rf &#39;%s&#39;&quot;</span> path
<a id="L813"></a><span class="ln"> 813</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Shell</span>.<span class="hljs-title">PowerShell</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Remove-Item -LiteralPath &#39;%s&#39; -Recurse -Force&quot;</span> path
<a id="L814"></a><span class="ln"> 814</span>  
<a id="L815"></a><span class="ln"> 815</span>    <span class="hljs-keyword">let</span> plan (options<span class="hljs-symbol">:</span> <span class="hljs-title">Options</span>) (shell<span class="hljs-symbol">:</span> <span class="hljs-title">Shell</span>) (found<span class="hljs-symbol">:</span> <span class="hljs-title">Leftover</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Step</span> list <span class="hljs-symbol">=</span>
<a id="L816"></a><span class="ln"> 816</span>      <span class="hljs-keyword">let</span> purge <span class="hljs-symbol">=</span> options.<span class="hljs-title">PurgeData</span> <span class="hljs-symbol">&amp;&amp;</span> options.<span class="hljs-title">Yes</span>
<a id="L817"></a><span class="ln"> 817</span>      <span class="hljs-keyword">let</span> performIf flag effect <span class="hljs-symbol">=</span>
<a id="L818"></a><span class="ln"> 818</span>        <span class="hljs-keyword">match</span> flag <span class="hljs-keyword">with</span>
<a id="L819"></a><span class="ln"> 819</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Run</span>.<span class="hljs-title">Perform</span> effect
<a id="L820"></a><span class="ln"> 820</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Run</span>.<span class="hljs-title">PrintOnly</span>
<a id="L821"></a><span class="ln"> 821</span>      <span class="hljs-keyword">let</span> stepOf leftover <span class="hljs-symbol">=</span>
<a id="L822"></a><span class="ln"> 822</span>        <span class="hljs-keyword">match</span> leftover <span class="hljs-keyword">with</span>
<a id="L823"></a><span class="ln"> 823</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">SystemdUnit</span> paths <span class="hljs-symbol">-&gt;</span>
<a id="L824"></a><span class="ln"> 824</span>          <span class="hljs-keyword">let</span> quoted <span class="hljs-symbol">=</span> paths <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (sprintf <span class="hljs-string">&quot;&#39;%s&#39;&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &quot;</span>
<a id="L825"></a><span class="ln"> 825</span>          { <span class="hljs-title">What</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;The systemd user unit %s (it restarts the daemon)&quot;</span> (<span class="hljs-title">List</span>.head paths)
<a id="L826"></a><span class="ln"> 826</span>            <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;systemctl --user disable --now sagefs &amp;&amp; rm -rf %s &amp;&amp; systemctl --user daemon-reload&quot;</span> quoted
<a id="L827"></a><span class="ln"> 827</span>            <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span> performIf options.<span class="hljs-title">RemoveService</span> (<span class="hljs-title">Effect</span>.<span class="hljs-title">RemoveSystemdUnit</span> paths) }
<a id="L828"></a><span class="ln"> 828</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">LaunchdAgent</span> plist <span class="hljs-symbol">-&gt;</span>
<a id="L829"></a><span class="ln"> 829</span>          { <span class="hljs-title">What</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;The launchd agent %s (it restarts the daemon)&quot;</span> plist
<a id="L830"></a><span class="ln"> 830</span>            <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;launchctl bootout gui/$(id -u)/%s; rm -f &#39;%s&#39;&quot;</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span>.launchdLabel plist
<a id="L831"></a><span class="ln"> 831</span>            <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span> performIf options.<span class="hljs-title">RemoveService</span> (<span class="hljs-title">Effect</span>.<span class="hljs-title">RemoveLaunchdAgent</span> plist) }
<a id="L832"></a><span class="ln"> 832</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">Daemon</span> pid <span class="hljs-symbol">-&gt;</span>
<a id="L833"></a><span class="ln"> 833</span>          { <span class="hljs-title">What</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;The running daemon (PID %d) and its FSI host workers&quot;</span> pid
<a id="L834"></a><span class="ln"> 834</span>            <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sagefs stop&quot;</span>
<a id="L835"></a><span class="ln"> 835</span>            <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span> performIf options.<span class="hljs-title">Stop</span> (<span class="hljs-title">Effect</span>.<span class="hljs-title">StopDaemon</span> pid) }
<a id="L836"></a><span class="ln"> 836</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">AgentSkill</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L837"></a><span class="ln"> 837</span>          { <span class="hljs-title">What</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;The sagefs agent skill in %s&quot;</span> dir
<a id="L838"></a><span class="ln"> 838</span>            <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> removeCommand shell dir
<a id="L839"></a><span class="ln"> 839</span>            <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span> performIf purge (<span class="hljs-title">Effect</span>.<span class="hljs-title">DeletePath</span> dir) }
<a id="L840"></a><span class="ln"> 840</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Leftover</span>.<span class="hljs-title">Data</span> (kind, path) <span class="hljs-symbol">-&gt;</span>
<a id="L841"></a><span class="ln"> 841</span>          { <span class="hljs-title">What</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> (<span class="hljs-title">DataKind</span>.describe kind) path
<a id="L842"></a><span class="ln"> 842</span>            <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> removeCommand shell path
<a id="L843"></a><span class="ln"> 843</span>            <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span> performIf purge (<span class="hljs-title">Effect</span>.<span class="hljs-title">DeletePath</span> path) }
<a id="L844"></a><span class="ln"> 844</span>      <span class="hljs-keyword">let</span> tool <span class="hljs-symbol">=</span> { <span class="hljs-title">What</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;The SageFs tool itself (run this last, from outside any SageFs process)&quot;</span>; <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> toolCommand; <span class="hljs-title">Run</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Run</span>.<span class="hljs-title">PrintOnly</span> }
<a id="L845"></a><span class="ln"> 845</span>      (found <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy rank <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map stepOf) <span class="hljs-symbol">@</span> [ tool ]
<a id="L846"></a><span class="ln"> 846</span>  
<a id="L847"></a><span class="ln"> 847</span>    <span class="hljs-comment">/// The plan as text: each step, and whether it was done here or is the person&#39;s to run.</span>
<a id="L848"></a><span class="ln"> 848</span>    <span class="hljs-keyword">let</span> render (options<span class="hljs-symbol">:</span> <span class="hljs-title">Options</span>) (steps<span class="hljs-symbol">:</span> <span class="hljs-title">Step</span> list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L849"></a><span class="ln"> 849</span>      <span class="hljs-keyword">let</span> lines <span class="hljs-symbol">=</span>
<a id="L850"></a><span class="ln"> 850</span>        steps
<a id="L851"></a><span class="ln"> 851</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> step <span class="hljs-symbol">-&gt;</span>
<a id="L852"></a><span class="ln"> 852</span>          <span class="hljs-keyword">let</span> mark <span class="hljs-symbol">=</span>
<a id="L853"></a><span class="ln"> 853</span>            <span class="hljs-keyword">match</span> step.<span class="hljs-title">Run</span> <span class="hljs-keyword">with</span>
<a id="L854"></a><span class="ln"> 854</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Run</span>.<span class="hljs-title">Perform</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;doing&quot;</span>
<a id="L855"></a><span class="ln"> 855</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Run</span>.<span class="hljs-title">PrintOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;run&quot;</span>
<a id="L856"></a><span class="ln"> 856</span>          [ sprintf <span class="hljs-string">&quot;- %s&quot;</span> step.<span class="hljs-title">What</span>; sprintf <span class="hljs-string">&quot;    %s: %s&quot;</span> mark step.<span class="hljs-title">Command</span> ])
<a id="L857"></a><span class="ln"> 857</span>      <span class="hljs-keyword">let</span> refusedPurge <span class="hljs-symbol">=</span>
<a id="L858"></a><span class="ln"> 858</span>        <span class="hljs-keyword">match</span> options.<span class="hljs-title">PurgeData</span>, options.<span class="hljs-title">Yes</span> <span class="hljs-keyword">with</span>
<a id="L859"></a><span class="ln"> 859</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;--purge-data deletes your SageFs data only together with --yes, so nothing was deleted.&quot;</span> ]
<a id="L860"></a><span class="ln"> 860</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L861"></a><span class="ln"> 861</span>      <span class="hljs-keyword">let</span> notes <span class="hljs-symbol">=</span>
<a id="L862"></a><span class="ln"> 862</span>        refusedPurge
<a id="L863"></a><span class="ln"> 863</span>        <span class="hljs-symbol">@</span> [ <span class="hljs-string">&quot;Projects you opened keep a .SageFs folder (a warmup cache and its .gitignore). Delete those by hand if you want them gone.&quot;</span> ]
<a id="L864"></a><span class="ln"> 864</span>      [ <span class="hljs-string">&quot;SageFs on this machine:&quot;</span> ] <span class="hljs-symbol">@</span> lines <span class="hljs-symbol">@</span> [ <span class="hljs-string">&quot;&quot;</span> ] <span class="hljs-symbol">@</span> notes
<a id="L865"></a><span class="ln"> 865</span>  
<a id="L866"></a><span class="ln"> 866</span>  <span class="hljs-comment">/// The `sagefs status` command with the daemon lookup and the optional live</span>
<a id="L867"></a><span class="ln"> 867</span>  <span class="hljs-comment">/// session count injected — mirrors `stopCommand`&#39;s shape so the &quot;no daemon</span>
<a id="L868"></a><span class="ln"> 868</span>  <span class="hljs-comment">/// running&quot; exit code/message is testable without touching a real daemon or</span>
<a id="L869"></a><span class="ln"> 869</span>  <span class="hljs-comment">/// a real HTTP call. `fetchSessionCount` returns `None` on any failure to</span>
<a id="L870"></a><span class="ln"> 870</span>  <span class="hljs-comment">/// reach the daemon&#39;s own `/api/sessions` (matching the original inline</span>
<a id="L871"></a><span class="ln"> 871</span>  <span class="hljs-comment">/// try/with, which silently omitted the line rather than failing `status`).</span>
<a id="L872"></a><span class="ln"> 872</span>  <span class="hljs-comment">/// What `sagefs status` found, one exit code each, so a script can tell a daemon that is down from one that is up with</span>
<a id="L873"></a><span class="ln"> 873</span>  <span class="hljs-comment">/// a failed component or one that holds the port and never answers.</span>
<a id="L874"></a><span class="ln"> 874</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L875"></a><span class="ln"> 875</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StatusOutcome</span> <span class="hljs-symbol">=</span>
<a id="L876"></a><span class="ln"> 876</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Healthy</span>
<a id="L877"></a><span class="ln"> 877</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotRunning</span>
<a id="L878"></a><span class="ln"> 878</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Degraded</span>
<a id="L879"></a><span class="ln"> 879</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Wedged</span>
<a id="L880"></a><span class="ln"> 880</span>  
<a id="L881"></a><span class="ln"> 881</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">StatusOutcome</span> <span class="hljs-symbol">=</span>
<a id="L882"></a><span class="ln"> 882</span>    <span class="hljs-keyword">let</span> exitCode (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">StatusOutcome</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L883"></a><span class="ln"> 883</span>      <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L884"></a><span class="ln"> 884</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L885"></a><span class="ln"> 885</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L886"></a><span class="ln"> 886</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">Degraded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">3</span>
<a id="L887"></a><span class="ln"> 887</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">Wedged</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">4</span>
<a id="L888"></a><span class="ln"> 888</span>  
<a id="L889"></a><span class="ln"> 889</span>  <span class="hljs-keyword">let</span> statusCommand
<a id="L890"></a><span class="ln"> 890</span>    (readOnPort<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonInfo</span> option)
<a id="L891"></a><span class="ln"> 891</span>    (wedgedPid<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> int option)
<a id="L892"></a><span class="ln"> 892</span>    (fetchSessionCount<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span> <span class="hljs-symbol">-&gt;</span> int option)
<a id="L893"></a><span class="ln"> 893</span>    (mcpPort<span class="hljs-symbol">:</span> int)
<a id="L894"></a><span class="ln"> 894</span>    <span class="hljs-symbol">=</span>
<a id="L895"></a><span class="ln"> 895</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonPresence</span>.classify (readOnPort mcpPort) (wedgedPid mcpPort) <span class="hljs-keyword">with</span>
<a id="L896"></a><span class="ln"> 896</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Running</span> info <span class="hljs-symbol">-&gt;</span>
<a id="L897"></a><span class="ln"> 897</span>      printfn <span class="hljs-string">&quot;SageFs daemon running&quot;</span>
<a id="L898"></a><span class="ln"> 898</span>      printfn <span class="hljs-string">&quot;  PID:        %d&quot;</span> info.<span class="hljs-title">Pid</span>
<a id="L899"></a><span class="ln"> 899</span>      printfn <span class="hljs-string">&quot;  Port:       %d&quot;</span> info.<span class="hljs-title">Port</span>
<a id="L900"></a><span class="ln"> 900</span>      printfn <span class="hljs-string">&quot;  Started:    %s&quot;</span> (<span class="hljs-title">DaemonStart</span>.describe info.<span class="hljs-title">StartedAt</span>)
<a id="L901"></a><span class="ln"> 901</span>      printfn <span class="hljs-string">&quot;  Directory:  %s&quot;</span> info.<span class="hljs-title">WorkingDirectory</span>
<a id="L902"></a><span class="ln"> 902</span>      printfn <span class="hljs-string">&quot;  Version:    %s&quot;</span> info.<span class="hljs-title">Version</span>
<a id="L903"></a><span class="ln"> 903</span>      printfn <span class="hljs-string">&quot;  Dashboard:  http://localhost:%d/dashboard&quot;</span> info.<span class="hljs-title">DashboardPort</span>
<a id="L904"></a><span class="ln"> 904</span>      printfn <span class="hljs-string">&quot;  MCP (SSE):  http://localhost:%d/sse&quot;</span> info.<span class="hljs-title">Port</span>
<a id="L905"></a><span class="ln"> 905</span>      <span class="hljs-keyword">match</span> fetchSessionCount info <span class="hljs-keyword">with</span>
<a id="L906"></a><span class="ln"> 906</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> count <span class="hljs-symbol">-&gt;</span> printfn <span class="hljs-string">&quot;  Sessions:   %d active&quot;</span> count
<a id="L907"></a><span class="ln"> 907</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L908"></a><span class="ln"> 908</span>      <span class="hljs-comment">// Issue #136: read the daemon&#39;s own periodic NuGet check (cached under</span>
<a id="L909"></a><span class="ln"> 909</span>      <span class="hljs-comment">// its data dir — no network call from this one-shot CLI invocation) and</span>
<a id="L910"></a><span class="ln"> 910</span>      <span class="hljs-comment">// say so if it&#39;s genuinely behind. Silent for current/unknown/opted-out</span>
<a id="L911"></a><span class="ln"> 911</span>      <span class="hljs-comment">// — see UpdateCheck.describe&#39;s own doc comment on why.</span>
<a id="L912"></a><span class="ln"> 912</span>      <span class="hljs-title">UpdateCheckService</span>.evaluateForCli <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span> info.<span class="hljs-title">Version</span>
<a id="L913"></a><span class="ln"> 913</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">UpdateCheck</span>.describe
<a id="L914"></a><span class="ln"> 914</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (printfn <span class="hljs-string">&quot;\n%s&quot;</span>)
<a id="L915"></a><span class="ln"> 915</span>      <span class="hljs-comment">// The daemon process answering this probe is not the same thing as</span>
<a id="L916"></a><span class="ln"> 916</span>      <span class="hljs-comment">// every component it depends on actually working — a dead MCP server</span>
<a id="L917"></a><span class="ln"> 917</span>      <span class="hljs-comment">// or a file watcher that gave up on a session&#39;s directory both show up</span>
<a id="L918"></a><span class="ln"> 918</span>      <span class="hljs-comment">// here (see DaemonInfoContract.ComponentFailures), so &quot;running&quot; alone</span>
<a id="L919"></a><span class="ln"> 919</span>      <span class="hljs-comment">// never gets the last word.</span>
<a id="L920"></a><span class="ln"> 920</span>      <span class="hljs-keyword">match</span> info.<span class="hljs-title">ComponentFailures</span> <span class="hljs-keyword">with</span>
<a id="L921"></a><span class="ln"> 921</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StatusOutcome</span>.exitCode <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">Healthy</span>
<a id="L922"></a><span class="ln"> 922</span>      <span class="hljs-symbol">|</span> failures <span class="hljs-symbol">-&gt;</span>
<a id="L923"></a><span class="ln"> 923</span>        printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L924"></a><span class="ln"> 924</span>        printfn <span class="hljs-string">&quot;  DEGRADED — %d component(s) reporting a failure:&quot;</span> failures.<span class="hljs-title">Length</span>
<a id="L925"></a><span class="ln"> 925</span>        <span class="hljs-keyword">for</span> f <span class="hljs-keyword">in</span> failures <span class="hljs-keyword">do</span>
<a id="L926"></a><span class="ln"> 926</span>          printfn <span class="hljs-string">&quot;    - %s&quot;</span> f
<a id="L927"></a><span class="ln"> 927</span>        <span class="hljs-title">StatusOutcome</span>.exitCode <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">Degraded</span>
<a id="L928"></a><span class="ln"> 928</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Wedged</span> _ <span class="hljs-keyword">as</span> presence <span class="hljs-symbol">-&gt;</span>
<a id="L929"></a><span class="ln"> 929</span>      <span class="hljs-title">DaemonPresence</span>.unreachableLines mcpPort presence <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (printfn <span class="hljs-string">&quot;%s&quot;</span>)
<a id="L930"></a><span class="ln"> 930</span>      <span class="hljs-title">StatusOutcome</span>.exitCode <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">Wedged</span>
<a id="L931"></a><span class="ln"> 931</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-keyword">as</span> presence <span class="hljs-symbol">-&gt;</span>
<a id="L932"></a><span class="ln"> 932</span>      <span class="hljs-title">DaemonPresence</span>.unreachableLines mcpPort presence <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (printfn <span class="hljs-string">&quot;%s&quot;</span>)
<a id="L933"></a><span class="ln"> 933</span>      <span class="hljs-title">StatusOutcome</span>.exitCode <span class="hljs-title">StatusOutcome</span>.<span class="hljs-title">NotRunning</span>
<a id="L934"></a><span class="ln"> 934</span>  
<a id="L935"></a><span class="ln"> 935</span>  <span class="hljs-comment">/// The pid a wedged-daemon recovery targets: a daemon-info file recorded</span>
<a id="L936"></a><span class="ln"> 936</span>  <span class="hljs-comment">/// locally (written at daemon startup — see `DaemonOwnership.DaemonInfoFile`)</span>
<a id="L937"></a><span class="ln"> 937</span>  <span class="hljs-comment">/// that names this exact port, whose process is still alive right now. Read</span>
<a id="L938"></a><span class="ln"> 938</span>  <span class="hljs-comment">/// failures and stale records (process already gone) fall back to `None` —</span>
<a id="L939"></a><span class="ln"> 939</span>  <span class="hljs-comment">/// a wedged-daemon report is a recovery hint on top of the HTTP probe,</span>
<a id="L940"></a><span class="ln"> 940</span>  <span class="hljs-comment">/// never a reason to fail `stop`/`status` outright.</span>
<a id="L941"></a><span class="ln"> 941</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> wedgedPidFor (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L942"></a><span class="ln"> 942</span>    <span class="hljs-title">DaemonOwnership</span>.<span class="hljs-title">DaemonInfoFile</span>.tryRead <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span>
<a id="L943"></a><span class="ln"> 943</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> info <span class="hljs-symbol">-&gt;</span> info.<span class="hljs-title">McpPort</span> <span class="hljs-symbol">=</span> mcpPort <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">DaemonState</span>.isProcessAlive info.<span class="hljs-title">Pid</span>)
<a id="L944"></a><span class="ln"> 944</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> info <span class="hljs-symbol">-&gt;</span> info.<span class="hljs-title">Pid</span>)
<a id="L945"></a><span class="ln"> 945</span>  
<a id="L946"></a><span class="ln"> 946</span>  <span class="hljs-comment">/// The real session-count fetch: a real HTTP GET against the daemon&#39;s own</span>
<a id="L947"></a><span class="ln"> 947</span>  <span class="hljs-comment">/// `/api/sessions`, exactly as the original inline `Status` branch did.</span>
<a id="L948"></a><span class="ln"> 948</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fetchSessionCountHttp (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span>) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L949"></a><span class="ln"> 949</span>    <span class="hljs-keyword">try</span>
<a id="L950"></a><span class="ln"> 950</span>      <span class="hljs-keyword">use</span> client <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">HttpClient</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.daemonSessionsProbe)
<a id="L951"></a><span class="ln"> 951</span>      <span class="hljs-keyword">let</span> resp <span class="hljs-symbol">=</span> client.<span class="hljs-title">GetAsync</span>(sprintf <span class="hljs-string">&quot;http://localhost:%d/api/sessions&quot;</span> info.<span class="hljs-title">Port</span>).<span class="hljs-title">Result</span>
<a id="L952"></a><span class="ln"> 952</span>      <span class="hljs-keyword">match</span> resp.<span class="hljs-title">IsSuccessStatusCode</span> <span class="hljs-keyword">with</span>
<a id="L953"></a><span class="ln"> 953</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L954"></a><span class="ln"> 954</span>        <span class="hljs-keyword">let</span> json <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>().<span class="hljs-title">Result</span>
<a id="L955"></a><span class="ln"> 955</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L956"></a><span class="ln"> 956</span>        <span class="hljs-keyword">let</span> sessions <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;sessions&quot;</span>)
<a id="L957"></a><span class="ln"> 957</span>        <span class="hljs-title">Some</span> (sessions.<span class="hljs-title">GetArrayLength</span>())
<a id="L958"></a><span class="ln"> 958</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L959"></a><span class="ln"> 959</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L960"></a><span class="ln"> 960</span>  
<a id="L961"></a><span class="ln"> 961</span>  <span class="hljs-comment">/// `sagefs --version`: the version, the payload the tool was installed as (the package carries a net10.0 and a net11.0</span>
<a id="L962"></a><span class="ln"> 962</span>  <span class="hljs-comment">/// build, and `dotnet tool install` picks one by the SDK it runs under) and the runtime running it. A net10.0 payload</span>
<a id="L963"></a><span class="ln"> 963</span>  <span class="hljs-comment">/// cannot load a net11.0 project, and this line is how a person finds out which one they have.</span>
<a id="L964"></a><span class="ln"> 964</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">VersionFacts</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Tool</span><span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>; <span class="hljs-title">TargetFrameworkName</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Runtime</span><span class="hljs-symbol">:</span> <span class="hljs-title">Version</span> }
<a id="L965"></a><span class="ln"> 965</span>  
<a id="L966"></a><span class="ln"> 966</span>  <span class="hljs-keyword">let</span> versionLine (facts<span class="hljs-symbol">:</span> <span class="hljs-title">VersionFacts</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L967"></a><span class="ln"> 967</span>    <span class="hljs-comment">// &quot;.NETCoreApp,Version=v11.0&quot; is how the runtime names net11.0.</span>
<a id="L968"></a><span class="ln"> 968</span>    <span class="hljs-keyword">let</span> payload <span class="hljs-symbol">=</span>
<a id="L969"></a><span class="ln"> 969</span>      <span class="hljs-keyword">match</span> facts.<span class="hljs-title">TargetFrameworkName</span> <span class="hljs-keyword">with</span>
<a id="L970"></a><span class="ln"> 970</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unknown payload&quot;</span>
<a id="L971"></a><span class="ln"> 971</span>      <span class="hljs-symbol">|</span> name <span class="hljs-symbol">-&gt;</span>
<a id="L972"></a><span class="ln"> 972</span>        <span class="hljs-keyword">match</span> name.<span class="hljs-title">Split</span>(<span class="hljs-string">&quot;Version=v&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L973"></a><span class="ln"> 973</span>        <span class="hljs-symbol">|</span> [<span class="hljs-symbol">|</span> _; number <span class="hljs-symbol">|</span>] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;net&quot;</span> <span class="hljs-symbol">+</span> number
<a id="L974"></a><span class="ln"> 974</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> name
<a id="L975"></a><span class="ln"> 975</span>    sprintf <span class="hljs-string">&quot;SageFs version %O (%s, .NET %O)&quot;</span> facts.<span class="hljs-title">Tool</span> payload facts.<span class="hljs-title">Runtime</span>
<a id="L976"></a><span class="ln"> 976</span>  
<a id="L977"></a><span class="ln"> 977</span>  <span class="hljs-comment">/// The help&#39;s Examples section, as the words after `sagefs` and what they do. Kept as data so a test can run each one</span>
<a id="L978"></a><span class="ln"> 978</span>  <span class="hljs-comment">/// through the parser and the ownership gate: the help once advertised `--mcp-port 47700`, which the gate refuses.</span>
<a id="L979"></a><span class="ln"> 979</span>  <span class="hljs-keyword">let</span> helpExamples <span class="hljs-symbol">:</span> (string list <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L980"></a><span class="ln"> 980</span>    [ [], <span class="hljs-string">&quot;Start the bare daemon&quot;</span>
<a id="L981"></a><span class="ln"> 981</span>      [ <span class="hljs-string">&quot;--mcp-port&quot;</span>; <span class="hljs-string">&quot;47700&quot;</span>; <span class="hljs-string">&quot;--ttl&quot;</span>; <span class="hljs-string">&quot;8h&quot;</span> ], <span class="hljs-string">&quot;Start a throwaway daemon on another port (it stops after 8h idle)&quot;</span>
<a id="L982"></a><span class="ln"> 982</span>      [ <span class="hljs-string">&quot;--supervised&quot;</span> ], <span class="hljs-string">&quot;Start with auto-restart&quot;</span>
<a id="L983"></a><span class="ln"> 983</span>      [ <span class="hljs-string">&quot;--jupyter&quot;</span>; <span class="hljs-string">&quot;conn.json&quot;</span> ], <span class="hljs-string">&quot;Run as Jupyter kernel&quot;</span>
<a id="L984"></a><span class="ln"> 984</span>      [ <span class="hljs-string">&quot;status&quot;</span> ], <span class="hljs-string">&quot;Show daemon status&quot;</span>
<a id="L985"></a><span class="ln"> 985</span>      [ <span class="hljs-string">&quot;check&quot;</span> ], <span class="hljs-string">&quot;Check environment before first run&quot;</span>
<a id="L986"></a><span class="ln"> 986</span>      [ <span class="hljs-string">&quot;install-skill&quot;</span>; <span class="hljs-string">&quot;[--force]&quot;</span> ], <span class="hljs-string">&quot;Install the sagefs agent skill (--dir &lt;folder&gt; for another skills folder)&quot;</span> ]
<a id="L987"></a><span class="ln"> 987</span>  
<a id="L988"></a><span class="ln"> 988</span>  <span class="hljs-comment">/// Who will start a new daemon on `mcpPort` once the daemon at a pid is stopped.</span>
<a id="L989"></a><span class="ln"> 989</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> restartersOn (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span> list <span class="hljs-symbol">=</span>
<a id="L990"></a><span class="ln"> 990</span>    <span class="hljs-keyword">fun</span> pid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Supervision</span>.restartersOf ({ <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> mcpPort; <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> pid } <span class="hljs-symbol">:</span> <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Supervision</span>.<span class="hljs-title">Stopping</span>)
<a id="L991"></a><span class="ln"> 991</span>  
<a id="L992"></a><span class="ln"> 992</span>  <span class="hljs-comment">/// Runs a program to its end and says whether it succeeded, with its error output when it did not.</span>
<a id="L993"></a><span class="ln"> 993</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runToEnd (program<span class="hljs-symbol">:</span> string) (arguments<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L994"></a><span class="ln"> 994</span>    <span class="hljs-keyword">try</span>
<a id="L995"></a><span class="ln"> 995</span>      <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">ProcessStartInfo</span>(program, <span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>, <span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>, <span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L996"></a><span class="ln"> 996</span>      arguments <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L997"></a><span class="ln"> 997</span>      <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psi
<a id="L998"></a><span class="ln"> 998</span>      <span class="hljs-keyword">let</span> errors <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L999"></a><span class="ln"> 999</span>      proc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEnd</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L1000"></a><span class="ln">1000</span>      proc.<span class="hljs-title">WaitForExit</span>()
<a id="L1001"></a><span class="ln">1001</span>      <span class="hljs-keyword">match</span> proc.<span class="hljs-title">ExitCode</span> <span class="hljs-keyword">with</span>
<a id="L1002"></a><span class="ln">1002</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> ()
<a id="L1003"></a><span class="ln">1003</span>      <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;%s %s exited %d: %s&quot;</span> program (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &quot;</span> arguments) code (errors.<span class="hljs-title">Result</span>.<span class="hljs-title">Trim</span>()))
<a id="L1004"></a><span class="ln">1004</span>    <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ComponentModel</span>.<span class="hljs-title">Win32Exception</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;%s could not run: %s&quot;</span> program ex.<span class="hljs-title">Message</span>)
<a id="L1005"></a><span class="ln">1005</span>  
<a id="L1006"></a><span class="ln">1006</span>  <span class="hljs-comment">/// Deletes files and folders, saying which one could not go and why.</span>
<a id="L1007"></a><span class="ln">1007</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> deletePaths (paths<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1008"></a><span class="ln">1008</span>    <span class="hljs-keyword">try</span>
<a id="L1009"></a><span class="ln">1009</span>      <span class="hljs-keyword">for</span> path <span class="hljs-keyword">in</span> paths <span class="hljs-keyword">do</span>
<a id="L1010"></a><span class="ln">1010</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> path <span class="hljs-keyword">with</span>
<a id="L1011"></a><span class="ln">1011</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Delete</span>(path, <span class="hljs-literal">true</span>)
<a id="L1012"></a><span class="ln">1012</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> path
<a id="L1013"></a><span class="ln">1013</span>      <span class="hljs-title">Ok</span> ()
<a id="L1014"></a><span class="ln">1014</span>    <span class="hljs-keyword">with</span>
<a id="L1015"></a><span class="ln">1015</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> ex.<span class="hljs-title">Message</span>
<a id="L1016"></a><span class="ln">1016</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> ex.<span class="hljs-title">Message</span>
<a id="L1017"></a><span class="ln">1017</span>  
<a id="L1018"></a><span class="ln">1018</span>  <span class="hljs-comment">/// What SageFs left on this machine, found on disk and in the daemon&#39;s port.</span>
<a id="L1019"></a><span class="ln">1019</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> findLeftovers (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span> list <span class="hljs-symbol">=</span>
<a id="L1020"></a><span class="ln">1020</span>    <span class="hljs-keyword">let</span> home <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>
<a id="L1021"></a><span class="ln">1021</span>    <span class="hljs-keyword">let</span> under (parts<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Array</span>.ofList (home <span class="hljs-symbol">::</span> parts))
<a id="L1022"></a><span class="ln">1022</span>    <span class="hljs-keyword">let</span> daemon <span class="hljs-symbol">=</span>
<a id="L1023"></a><span class="ln">1023</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonPresence</span>.classify (<span class="hljs-title">DaemonState</span>.readOnPort mcpPort) (wedgedPidFor mcpPort) <span class="hljs-keyword">with</span>
<a id="L1024"></a><span class="ln">1024</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Running</span> info <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span>.<span class="hljs-title">Daemon</span> info.<span class="hljs-title">Pid</span> ]
<a id="L1025"></a><span class="ln">1025</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Wedged</span> pid <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span>.<span class="hljs-title">Daemon</span> pid ]
<a id="L1026"></a><span class="ln">1026</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1027"></a><span class="ln">1027</span>    <span class="hljs-keyword">let</span> configHome <span class="hljs-symbol">=</span>
<a id="L1028"></a><span class="ln">1028</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;XDG_CONFIG_HOME&quot;</span> <span class="hljs-keyword">with</span>
<a id="L1029"></a><span class="ln">1029</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>
<a id="L1030"></a><span class="ln">1030</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> under [ <span class="hljs-string">&quot;.config&quot;</span> ]
<a id="L1031"></a><span class="ln">1031</span>      <span class="hljs-symbol">|</span> set <span class="hljs-symbol">-&gt;</span> set
<a id="L1032"></a><span class="ln">1032</span>    <span class="hljs-keyword">let</span> unitFile <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(configHome, <span class="hljs-string">&quot;systemd&quot;</span>, <span class="hljs-string">&quot;user&quot;</span>, <span class="hljs-string">&quot;sagefs.service&quot;</span>)
<a id="L1033"></a><span class="ln">1033</span>    <span class="hljs-keyword">let</span> systemd <span class="hljs-symbol">=</span>
<a id="L1034"></a><span class="ln">1034</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> unitFile <span class="hljs-keyword">with</span>
<a id="L1035"></a><span class="ln">1035</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span>.<span class="hljs-title">SystemdUnit</span>(unitFile <span class="hljs-symbol">::</span> ([ unitFile <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.d&quot;</span> ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>)) ]
<a id="L1036"></a><span class="ln">1036</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1037"></a><span class="ln">1037</span>    <span class="hljs-keyword">let</span> plist <span class="hljs-symbol">=</span> under [ <span class="hljs-string">&quot;Library&quot;</span>; <span class="hljs-string">&quot;LaunchAgents&quot;</span>; <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span>.launchdLabel <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.plist&quot;</span> ]
<a id="L1038"></a><span class="ln">1038</span>    <span class="hljs-keyword">let</span> launchd <span class="hljs-symbol">=</span>
<a id="L1039"></a><span class="ln">1039</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> plist <span class="hljs-keyword">with</span>
<a id="L1040"></a><span class="ln">1040</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span>.<span class="hljs-title">LaunchdAgent</span> plist ]
<a id="L1041"></a><span class="ln">1041</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1042"></a><span class="ln">1042</span>    <span class="hljs-keyword">let</span> skillDir <span class="hljs-symbol">=</span> <span class="hljs-title">SkillFiles</span>.skillDirectory (<span class="hljs-title">SkillFiles</span>.defaultRoot ())
<a id="L1043"></a><span class="ln">1043</span>    <span class="hljs-keyword">let</span> skill <span class="hljs-symbol">=</span>
<a id="L1044"></a><span class="ln">1044</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> skillDir <span class="hljs-keyword">with</span>
<a id="L1045"></a><span class="ln">1045</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span>.<span class="hljs-title">AgentSkill</span> skillDir ]
<a id="L1046"></a><span class="ln">1046</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1047"></a><span class="ln">1047</span>    <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span>
<a id="L1048"></a><span class="ln">1048</span>      [ <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">State</span>, <span class="hljs-title">DataDirChoice</span>.dataDirectory ()
<a id="L1049"></a><span class="ln">1049</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">Logs</span>, <span class="hljs-title">DaemonLog</span>.userLogDirectory ()
<a id="L1050"></a><span class="ln">1050</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">Config</span>, <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">ApplicationData</span>, <span class="hljs-string">&quot;SageFs&quot;</span>)
<a id="L1051"></a><span class="ln">1051</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">ServiceWorkingDirectory</span>, under [ <span class="hljs-string">&quot;.local&quot;</span>; <span class="hljs-string">&quot;state&quot;</span>; <span class="hljs-string">&quot;sagefs&quot;</span> ]
<a id="L1052"></a><span class="ln">1052</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">ServiceWorkingDirectory</span>, under [ <span class="hljs-string">&quot;Library&quot;</span>; <span class="hljs-string">&quot;Application Support&quot;</span>; <span class="hljs-string">&quot;sagefs-daemon&quot;</span> ]
<a id="L1053"></a><span class="ln">1053</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">ServiceLogs</span>, under [ <span class="hljs-string">&quot;Library&quot;</span>; <span class="hljs-string">&quot;Logs&quot;</span>; <span class="hljs-string">&quot;sagefs&quot;</span> ]
<a id="L1054"></a><span class="ln">1054</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">DeveloperInstallState</span>, under [ <span class="hljs-string">&quot;.local&quot;</span>; <span class="hljs-string">&quot;state&quot;</span>; <span class="hljs-string">&quot;sagefs-install&quot;</span> ]
<a id="L1055"></a><span class="ln">1055</span>        <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">DataKind</span>.<span class="hljs-title">GateState</span>, under [ <span class="hljs-string">&quot;.local&quot;</span>; <span class="hljs-string">&quot;share&quot;</span>; <span class="hljs-string">&quot;sagefs-gate&quot;</span> ] ]
<a id="L1056"></a><span class="ln">1056</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinctBy (<span class="hljs-keyword">fun</span> (_, path) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> path)
<a id="L1057"></a><span class="ln">1057</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, path) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> path)
<a id="L1058"></a><span class="ln">1058</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Leftover</span>.<span class="hljs-title">Data</span>
<a id="L1059"></a><span class="ln">1059</span>    systemd <span class="hljs-symbol">@</span> launchd <span class="hljs-symbol">@</span> daemon <span class="hljs-symbol">@</span> skill <span class="hljs-symbol">@</span> data
<a id="L1060"></a><span class="ln">1060</span>  
<a id="L1061"></a><span class="ln">1061</span>  <span class="hljs-comment">/// Carries out one step a flag asked for.</span>
<a id="L1062"></a><span class="ln">1062</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> performUninstallEffect (mcpPort<span class="hljs-symbol">:</span> int) (effect<span class="hljs-symbol">:</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Effect</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1063"></a><span class="ln">1063</span>    <span class="hljs-keyword">match</span> effect <span class="hljs-keyword">with</span>
<a id="L1064"></a><span class="ln">1064</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Effect</span>.<span class="hljs-title">StopDaemon</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1065"></a><span class="ln">1065</span>      <span class="hljs-comment">// The same stop as `sagefs stop`: the graceful request first, then the tree kill.</span>
<a id="L1066"></a><span class="ln">1066</span>      <span class="hljs-keyword">match</span>
<a id="L1067"></a><span class="ln">1067</span>        stopCommand
<a id="L1068"></a><span class="ln">1068</span>          <span class="hljs-title">DaemonState</span>.readOnPort wedgedPidFor <span class="hljs-title">DaemonState</span>.requestShutdown stopKillProcess stopWaitForExit
<a id="L1069"></a><span class="ln">1069</span>          (restartersOn mcpPort) mcpPort
<a id="L1070"></a><span class="ln">1070</span>        <span class="hljs-keyword">with</span>
<a id="L1071"></a><span class="ln">1071</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> ()
<a id="L1072"></a><span class="ln">1072</span>      <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;sagefs stop exited %d&quot;</span> code)
<a id="L1073"></a><span class="ln">1073</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Effect</span>.<span class="hljs-title">RemoveSystemdUnit</span> paths <span class="hljs-symbol">-&gt;</span>
<a id="L1074"></a><span class="ln">1074</span>      runToEnd <span class="hljs-string">&quot;systemctl&quot;</span> [ <span class="hljs-string">&quot;--user&quot;</span>; <span class="hljs-string">&quot;disable&quot;</span>; <span class="hljs-string">&quot;--now&quot;</span>; <span class="hljs-string">&quot;sagefs&quot;</span> ]
<a id="L1075"></a><span class="ln">1075</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> deletePaths paths)
<a id="L1076"></a><span class="ln">1076</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> runToEnd <span class="hljs-string">&quot;systemctl&quot;</span> [ <span class="hljs-string">&quot;--user&quot;</span>; <span class="hljs-string">&quot;daemon-reload&quot;</span> ])
<a id="L1077"></a><span class="ln">1077</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Effect</span>.<span class="hljs-title">RemoveLaunchdAgent</span> plist <span class="hljs-symbol">-&gt;</span>
<a id="L1078"></a><span class="ln">1078</span>      <span class="hljs-comment">// `launchctl remove` unloads the agent by label in this user&#39;s domain. It fails when the agent is not loaded,</span>
<a id="L1079"></a><span class="ln">1079</span>      <span class="hljs-comment">// which is the state it is meant to reach, so only the plist&#39;s removal decides the step.</span>
<a id="L1080"></a><span class="ln">1080</span>      <span class="hljs-keyword">match</span> runToEnd <span class="hljs-string">&quot;launchctl&quot;</span> [ <span class="hljs-string">&quot;remove&quot;</span>; <span class="hljs-title">WatchdogRunner</span>.<span class="hljs-title">Restarter</span>.launchdLabel ] <span class="hljs-keyword">with</span>
<a id="L1081"></a><span class="ln">1081</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> ()
<a id="L1082"></a><span class="ln">1082</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> deletePaths [ plist ]
<a id="L1083"></a><span class="ln">1083</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Effect</span>.<span class="hljs-title">DeletePath</span> path <span class="hljs-symbol">-&gt;</span> deletePaths [ path ]
<a id="L1084"></a><span class="ln">1084</span>  
<a id="L1085"></a><span class="ln">1085</span>  <span class="hljs-comment">/// `sagefs uninstall [--stop] [--remove-service] [--purge-data --yes]`.</span>
<a id="L1086"></a><span class="ln">1086</span>  <span class="hljs-keyword">let</span> uninstallCommand (mcpPort<span class="hljs-symbol">:</span> int) (options<span class="hljs-symbol">:</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Options</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L1087"></a><span class="ln">1087</span>    <span class="hljs-keyword">let</span> shell <span class="hljs-symbol">=</span>
<a id="L1088"></a><span class="ln">1088</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L1089"></a><span class="ln">1089</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Shell</span>.<span class="hljs-title">PowerShell</span>
<a id="L1090"></a><span class="ln">1090</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Shell</span>.<span class="hljs-title">Posix</span>
<a id="L1091"></a><span class="ln">1091</span>    <span class="hljs-keyword">let</span> steps <span class="hljs-symbol">=</span> <span class="hljs-title">UninstallPlan</span>.plan options shell (findLeftovers mcpPort)
<a id="L1092"></a><span class="ln">1092</span>    <span class="hljs-title">UninstallPlan</span>.render options steps <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (printfn <span class="hljs-string">&quot;%s&quot;</span>)
<a id="L1093"></a><span class="ln">1093</span>    <span class="hljs-keyword">let</span> failures <span class="hljs-symbol">=</span>
<a id="L1094"></a><span class="ln">1094</span>      steps
<a id="L1095"></a><span class="ln">1095</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> step <span class="hljs-symbol">-&gt;</span>
<a id="L1096"></a><span class="ln">1096</span>        <span class="hljs-keyword">match</span> step.<span class="hljs-title">Run</span> <span class="hljs-keyword">with</span>
<a id="L1097"></a><span class="ln">1097</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Run</span>.<span class="hljs-title">Perform</span> effect <span class="hljs-symbol">-&gt;</span>
<a id="L1098"></a><span class="ln">1098</span>          <span class="hljs-keyword">match</span> performUninstallEffect mcpPort effect <span class="hljs-keyword">with</span>
<a id="L1099"></a><span class="ln">1099</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1100"></a><span class="ln">1100</span>            printfn <span class="hljs-string">&quot;done: %s&quot;</span> step.<span class="hljs-title">What</span>
<a id="L1101"></a><span class="ln">1101</span>            <span class="hljs-title">None</span>
<a id="L1102"></a><span class="ln">1102</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L1103"></a><span class="ln">1103</span>            eprintfn <span class="hljs-string">&quot;failed: %s: %s&quot;</span> step.<span class="hljs-title">What</span> why
<a id="L1104"></a><span class="ln">1104</span>            <span class="hljs-title">Some</span> why
<a id="L1105"></a><span class="ln">1105</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">UninstallPlan</span>.<span class="hljs-title">Run</span>.<span class="hljs-title">PrintOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1106"></a><span class="ln">1106</span>    <span class="hljs-keyword">match</span> failures <span class="hljs-keyword">with</span>
<a id="L1107"></a><span class="ln">1107</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L1108"></a><span class="ln">1108</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L1109"></a><span class="ln">1109</span>  
<a id="L1110"></a><span class="ln">1110</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">EntryPoint</span><span class="hljs-symbol">&gt;</span>]
<a id="L1111"></a><span class="ln">1111</span>  <span class="hljs-keyword">let</span> main args <span class="hljs-symbol">=</span>
<a id="L1112"></a><span class="ln">1112</span>    <span class="hljs-keyword">let</span> command <span class="hljs-symbol">=</span> <span class="hljs-title">CliCommand</span>.parse args
<a id="L1113"></a><span class="ln">1113</span>    <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L1114"></a><span class="ln">1114</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Mcp</span> _ <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// stdout IS the JSON-RPC protocol stream: no CRLF-normalizing wrapper, ever.</span>
<a id="L1115"></a><span class="ln">1115</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1116"></a><span class="ln">1116</span>      <span class="hljs-comment">// Wrap Console.Out to normalize \n to \r\n on Windows console.</span>
<a id="L1117"></a><span class="ln">1117</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">SetOut</span>(<span class="hljs-keyword">new</span> <span class="hljs-title">NewlineNormalizingWriter</span>(<span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>))
<a id="L1118"></a><span class="ln">1118</span>  
<a id="L1119"></a><span class="ln">1119</span>    <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L1120"></a><span class="ln">1120</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowHelp</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1121"></a><span class="ln">1121</span>      printfn <span class="hljs-string">&quot;SageFs - F# Interactive daemon with MCP, hot reloading, and live dashboard&quot;</span>
<a id="L1122"></a><span class="ln">1122</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1123"></a><span class="ln">1123</span>      printfn <span class="hljs-string">&quot;Usage: sagefs [options]                Start daemon (default mode)&quot;</span>
<a id="L1124"></a><span class="ln">1124</span>      printfn <span class="hljs-string">&quot;       sagefs help                     Show this help (also --help, -h)&quot;</span>
<a id="L1125"></a><span class="ln">1125</span>      printfn <span class="hljs-string">&quot;       sagefs check                    Check environment before first run&quot;</span>
<a id="L1126"></a><span class="ln">1126</span>      printfn <span class="hljs-string">&quot;       sagefs install-skill [--force]  Install the sagefs agent skill (~/.claude/skills; --dir &lt;folder&gt;)&quot;</span>
<a id="L1127"></a><span class="ln">1127</span>      printfn <span class="hljs-string">&quot;       sagefs setup [--client C] [--dir D] [--write]&quot;</span>
<a id="L1128"></a><span class="ln">1128</span>      printfn <span class="hljs-string">&quot;                                       Register SageFs as a stdio server in Claude Code, VS Code, Cursor and Claude Desktop (C is claude-code, vscode,&quot;</span>
<a id="L1129"></a><span class="ln">1129</span>      printfn <span class="hljs-string">&quot;                                       cursor or claude-desktop). Prints what it would do; --write merges the entry into the client&#39;s config and installs the skill&quot;</span>
<a id="L1130"></a><span class="ln">1130</span>      printfn <span class="hljs-string">&quot;       sagefs member mint --role R (--dir D | --session ID) [--scope S] [--ttl MINUTES] [--print-env VAR]&quot;</span>
<a id="L1131"></a><span class="ln">1131</span>      printfn <span class="hljs-string">&quot;                                       Mint a member token with the operator credential (operator.token); --print-env prints an export line&quot;</span>
<a id="L1132"></a><span class="ln">1132</span>      printfn <span class="hljs-string">&quot;       sagefs cohort seat [&lt;member id&gt; [--replace &lt;holder id&gt;]] [--dir D]&quot;</span>
<a id="L1133"></a><span class="ln">1133</span>      printfn <span class="hljs-string">&quot;                                       Fill an empty conductor seat with a present member (operator.token); with --replace, take the seat from a holder whose connection is gone;&quot;</span>
<a id="L1134"></a><span class="ln">1134</span>      printfn <span class="hljs-string">&quot;                                       with no member id, list who is present and where the seat stands (and whether the holder is silent)&quot;</span>
<a id="L1135"></a><span class="ln">1135</span>      printfn <span class="hljs-string">&quot;       sagefs data clear [--store friction|cohort|all]&quot;</span>
<a id="L1136"></a><span class="ln">1136</span>      printfn <span class="hljs-string">&quot;                                       Clear the local stores SageFs keeps (operator.token); a running cohort&#39;s ledger is left alone&quot;</span>
<a id="L1137"></a><span class="ln">1137</span>      printfn <span class="hljs-string">&quot;       sagefs call --list              List the daemon&#39;s tools (name and first line of the description)&quot;</span>
<a id="L1138"></a><span class="ln">1138</span>      printfn <span class="hljs-string">&quot;       sagefs call &lt;tool&gt; [--&lt;parameter&gt; &lt;value&gt; ...] | --json &#39;{...}&#39;&quot;</span>
<a id="L1139"></a><span class="ln">1139</span>      printfn <span class="hljs-string">&quot;                                       Call one tool and print its answer. Values are typed from the tool&#39;s own input schema;&quot;</span>
<a id="L1140"></a><span class="ln">1140</span>      printfn <span class="hljs-string">&quot;                                       a tool error goes to stderr with exit code 1. --token T or SAGEFS_MEMBER_TOKEN is the member&quot;</span>
<a id="L1141"></a><span class="ln">1141</span>      printfn <span class="hljs-string">&quot;                                       it calls as (none is anonymous); --port P picks the daemon. Reaches the tools when the client has none.&quot;</span>
<a id="L1142"></a><span class="ln">1142</span>      printfn <span class="hljs-string">&quot;       sagefs --supervised [options]   Start with watchdog auto-restart&quot;</span>
<a id="L1143"></a><span class="ln">1143</span>      printfn <span class="hljs-string">&quot;       sagefs --jupyter &lt;conn.json&gt;    Run as Jupyter kernel&quot;</span>
<a id="L1144"></a><span class="ln">1144</span>      printfn <span class="hljs-string">&quot;       sagefs mcp                      Speak MCP over stdio (spawns the daemon if needed)&quot;</span>
<a id="L1145"></a><span class="ln">1145</span>      printfn <span class="hljs-string">&quot;       sagefs stop                     Stop running daemon (and its FSI host workers)&quot;</span>
<a id="L1146"></a><span class="ln">1146</span>      printfn <span class="hljs-string">&quot;       sagefs uninstall [--stop] [--remove-service] [--purge-data --yes]&quot;</span>
<a id="L1147"></a><span class="ln">1147</span>      printfn <span class="hljs-string">&quot;                                       List what SageFs left on this machine and the command that removes each; the flags do&quot;</span>
<a id="L1148"></a><span class="ln">1148</span>      printfn <span class="hljs-string">&quot;                                       those steps here. Your data goes only with both --purge-data and --yes&quot;</span>
<a id="L1149"></a><span class="ln">1149</span>      printfn <span class="hljs-string">&quot;       sagefs status                   Show daemon info&quot;</span>
<a id="L1150"></a><span class="ln">1150</span>      printfn <span class="hljs-string">&quot;       sagefs sweep [--kill]           Reap daemons whose owner process is gone&quot;</span>
<a id="L1151"></a><span class="ln">1151</span>      printfn <span class="hljs-string">&quot;       sagefs hygiene [--tidy]         Show what agents left behind (worktrees, gate checkouts, caches, temp dirs) as a dry-run plan; --tidy runs only the safe part&quot;</span>
<a id="L1152"></a><span class="ln">1152</span>      printfn <span class="hljs-string">&quot;       sagefs hygiene --rescue &lt;name&gt;  Put the work of worktree &lt;name&gt; (commits and uncommitted files) on branch rescue/&lt;name&gt;, rebased on the base, and say whether the base already has it&quot;</span>
<a id="L1153"></a><span class="ln">1153</span>      printfn <span class="hljs-string">&quot;       sagefs play &lt;ledger.jsonl&gt;      Replay a portable cohort ledger file offline&quot;</span>
<a id="L1154"></a><span class="ln">1154</span>      printfn <span class="hljs-string">&quot;       sagefs %s &lt;out.jsonl&gt;   Write the cohort ledger to a file play can replay (%s &lt;path&gt;, %s &lt;dir&gt;)&quot;</span> <span class="hljs-title">CohortExportCommand</span>.commandName (<span class="hljs-title">CohortExportCommand</span>.<span class="hljs-title">Flag</span>.text <span class="hljs-title">CohortExportCommand</span>.<span class="hljs-title">Flag</span>.<span class="hljs-title">Scope</span>) (<span class="hljs-title">CohortExportCommand</span>.<span class="hljs-title">Flag</span>.text <span class="hljs-title">CohortExportCommand</span>.<span class="hljs-title">Flag</span>.<span class="hljs-title">DataDir</span>)
<a id="L1155"></a><span class="ln">1155</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1156"></a><span class="ln">1156</span>      printfn <span class="hljs-string">&quot;Options:&quot;</span>
<a id="L1157"></a><span class="ln">1157</span>      printfn <span class="hljs-string">&quot;  --version, -v          Show version information&quot;</span>
<a id="L1158"></a><span class="ln">1158</span>      printfn <span class="hljs-string">&quot;  --help, -h             Show this help message&quot;</span>
<a id="L1159"></a><span class="ln">1159</span>      printfn <span class="hljs-string">&quot;  --mcp-port PORT        Run on PORT for this run only (default: 37749). A port other than the configured&quot;</span>
<a id="L1160"></a><span class="ln">1160</span>      printfn <span class="hljs-string">&quot;                         one needs --ttl or --owner-pid; to move your daemon for good, set SAGEFS_MCP_PORT.&quot;</span>
<a id="L1161"></a><span class="ln">1161</span>      printfn <span class="hljs-string">&quot;  --jupyter FILE         Run as Jupyter kernel with given connection file&quot;</span>
<a id="L1162"></a><span class="ln">1162</span>      printfn <span class="hljs-string">&quot;  --supervised           Run under watchdog supervisor (auto-restart on crash)&quot;</span>
<a id="L1163"></a><span class="ln">1163</span>      printfn <span class="hljs-string">&quot;  --no-resume            Skip restoring previous sessions on daemon startup&quot;</span>
<a id="L1164"></a><span class="ln">1164</span>      printfn <span class="hljs-string">&quot;  --prune                Mark all stale sessions as stopped and exit&quot;</span>
<a id="L1165"></a><span class="ln">1165</span>      printfn <span class="hljs-string">&quot;  --owner-pid PID        Exit when the process at PID exits (fenced by --owner-start&quot;</span>
<a id="L1166"></a><span class="ln">1166</span>      printfn <span class="hljs-string">&quot;                         when given). For daemons an agent, test, or demo spawns.&quot;</span>
<a id="L1167"></a><span class="ln">1167</span>      printfn <span class="hljs-string">&quot;  --owner-start TICKS    UTC ticks of the owner&#39;s own start time, pairs with&quot;</span>
<a id="L1168"></a><span class="ln">1168</span>      printfn <span class="hljs-string">&quot;                         --owner-pid to close the pid-reuse race.&quot;</span>
<a id="L1169"></a><span class="ln">1169</span>      printfn <span class="hljs-string">&quot;  --ttl DURATION         Self-terminate after DURATION (e.g. 30m, 1h, 90s) with no&quot;</span>
<a id="L1170"></a><span class="ln">1170</span>      printfn <span class="hljs-string">&quot;                         live sessions and no MCP/SSE clients.&quot;</span>
<a id="L1171"></a><span class="ln">1171</span>      printfn <span class="hljs-string">&quot;                         A value that is not valid (--ttl 30min) stops the daemon at&quot;</span>
<a id="L1172"></a><span class="ln">1172</span>      printfn <span class="hljs-string">&quot;                         start with exit code 2; it never starts unowned.&quot;</span>
<a id="L1173"></a><span class="ln">1173</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1174"></a><span class="ln">1174</span>      printfn <span class="hljs-string">&quot;  A small number of legacy or not-yet-wired flags are still recognized but&quot;</span>
<a id="L1175"></a><span class="ln">1175</span>      printfn <span class="hljs-string">&quot;  are refused with an explanation instead of being silently accepted — pass&quot;</span>
<a id="L1176"></a><span class="ln">1176</span>      printfn <span class="hljs-string">&quot;  one and read the error for what to do instead.&quot;</span>
<a id="L1177"></a><span class="ln">1177</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1178"></a><span class="ln">1178</span>      printfn <span class="hljs-string">&quot;Exit codes:&quot;</span>
<a id="L1179"></a><span class="ln">1179</span>      printfn <span class="hljs-string">&quot;  sagefs check     0 = no check failed (warnings and notes are listed)   1 = at least one check failed&quot;</span>
<a id="L1180"></a><span class="ln">1180</span>      printfn <span class="hljs-string">&quot;  sagefs stop      0 = stopped   1 = there was nothing to stop   3 = stopped, but a service, watchdog&quot;</span>
<a id="L1181"></a><span class="ln">1181</span>      printfn <span class="hljs-string">&quot;                   or agent bridge will start a new one (the output names it and the command that stops it)&quot;</span>
<a id="L1182"></a><span class="ln">1182</span>      printfn <span class="hljs-string">&quot;  sagefs status    0 = running and healthy   1 = not running   3 = running, a component failed&quot;</span>
<a id="L1183"></a><span class="ln">1183</span>      printfn <span class="hljs-string">&quot;                   4 = wedged (a process holds the port and never answers)&quot;</span>
<a id="L1184"></a><span class="ln">1184</span>      printfn <span class="hljs-string">&quot;  a word sagefs does not know, or a missing argument: 2&quot;</span>
<a id="L1185"></a><span class="ln">1185</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1186"></a><span class="ln">1186</span>      printfn <span class="hljs-string">&quot;Environment Variables:&quot;</span>
<a id="L1187"></a><span class="ln">1187</span>      printfn <span class="hljs-string">&quot;  SAGEFS_MCP_PORT           The MCP port your daemon and its clients use (the dashboard takes the port after it)&quot;</span>
<a id="L1188"></a><span class="ln">1188</span>      printfn <span class="hljs-string">&quot;  SAGEFS_BIND_HOST          Loopback bind address: localhost (default), 127.0.0.1 or ::1.&quot;</span>
<a id="L1189"></a><span class="ln">1189</span>      printfn <span class="hljs-string">&quot;                            Non-loopback addresses are refused — SageFs has no authentication.&quot;</span>
<a id="L1190"></a><span class="ln">1190</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1191"></a><span class="ln">1191</span>      printfn <span class="hljs-string">&quot;Daemon:&quot;</span>
<a id="L1192"></a><span class="ln">1192</span>      printfn <span class="hljs-string">&quot;  SageFs runs as a daemon by default. The daemon provides:&quot;</span>
<a id="L1193"></a><span class="ln">1193</span>      printfn <span class="hljs-string">&quot;    MCP server      http://localhost:37749/     (Streamable HTTP)&quot;</span>
<a id="L1194"></a><span class="ln">1194</span>      printfn <span class="hljs-string">&quot;                    http://localhost:37749/sse (SSE for older clients)&quot;</span>
<a id="L1195"></a><span class="ln">1195</span>      printfn <span class="hljs-string">&quot;    Dashboard       http://localhost:37750/dashboard  (live web UI)&quot;</span>
<a id="L1196"></a><span class="ln">1196</span>      printfn <span class="hljs-string">&quot;    File watcher    Auto-reload .fs/.fsx changes via #load&quot;</span>
<a id="L1197"></a><span class="ln">1197</span>      printfn <span class="hljs-string">&quot;    Hot reload      Runtime function redefinition&quot;</span>
<a id="L1198"></a><span class="ln">1198</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1199"></a><span class="ln">1199</span>      printfn <span class="hljs-string">&quot;  The dashboard, MCP agents, and editor integrations are clients of the daemon.&quot;</span>
<a id="L1200"></a><span class="ln">1200</span>      printfn <span class="hljs-string">&quot;  If a daemon is already running, `sagefs` reports its dashboard URL.&quot;</span>
<a id="L1201"></a><span class="ln">1201</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1202"></a><span class="ln">1202</span>      printfn <span class="hljs-string">&quot;Quick Start:&quot;</span>
<a id="L1203"></a><span class="ln">1203</span>      printfn <span class="hljs-string">&quot;  1. sagefs check                      Verify your environment (SDK, ports, fsi)&quot;</span>
<a id="L1204"></a><span class="ln">1204</span>      printfn <span class="hljs-string">&quot;  2. sagefs                            Start the daemon — it starts BARE, with no&quot;</span>
<a id="L1205"></a><span class="ln">1205</span>      printfn <span class="hljs-string">&quot;                                        project loaded and no session created yet&quot;</span>
<a id="L1206"></a><span class="ln">1206</span>      printfn <span class="hljs-string">&quot;  3. Open your editor (VS Code or Neovim), or visit the dashboard&quot;</span>
<a id="L1207"></a><span class="ln">1207</span>      printfn <span class="hljs-string">&quot;  4. Create a session for your project — this is the concrete next step; the&quot;</span>
<a id="L1208"></a><span class="ln">1208</span>      printfn <span class="hljs-string">&quot;                                        daemon does not do it for you&quot;</span>
<a id="L1209"></a><span class="ln">1209</span>      printfn <span class="hljs-string">&quot;  5. Edit an F# file and save — live test results appear automatically&quot;</span>
<a id="L1210"></a><span class="ln">1210</span>      printfn <span class="hljs-string">&quot;  Or visit http://localhost:37750/dashboard in your browser.&quot;</span>
<a id="L1211"></a><span class="ln">1211</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1212"></a><span class="ln">1212</span>      printfn <span class="hljs-string">&quot;Examples:&quot;</span>
<a id="L1213"></a><span class="ln">1213</span>      <span class="hljs-keyword">for</span> (words, what) <span class="hljs-keyword">in</span> helpExamples <span class="hljs-keyword">do</span>
<a id="L1214"></a><span class="ln">1214</span>        printfn <span class="hljs-string">&quot;  %-36s%s&quot;</span> (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &quot;</span> (<span class="hljs-string">&quot;sagefs&quot;</span> <span class="hljs-symbol">::</span> words)) what
<a id="L1215"></a><span class="ln">1215</span>      printfn <span class="hljs-string">&quot;&quot;</span>
<a id="L1216"></a><span class="ln">1216</span>      <span class="hljs-number">0</span>
<a id="L1217"></a><span class="ln">1217</span>  
<a id="L1218"></a><span class="ln">1218</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowVersion</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1219"></a><span class="ln">1219</span>      <span class="hljs-keyword">let</span> assembly <span class="hljs-symbol">=</span> <span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>()
<a id="L1220"></a><span class="ln">1220</span>      printfn <span class="hljs-string">&quot;%s&quot;</span> (versionLine { <span class="hljs-title">Tool</span> <span class="hljs-symbol">=</span> assembly.<span class="hljs-title">GetName</span>().<span class="hljs-title">Version</span>; <span class="hljs-title">TargetFrameworkName</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AppContext</span>.<span class="hljs-title">TargetFrameworkName</span>; <span class="hljs-title">Runtime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">Version</span> })
<a id="L1221"></a><span class="ln">1221</span>      <span class="hljs-number">0</span>
<a id="L1222"></a><span class="ln">1222</span>  
<a id="L1223"></a><span class="ln">1223</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1224"></a><span class="ln">1224</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonPort</span>.argumentProblem <span class="hljs-string">&quot;stop&quot;</span> [ <span class="hljs-string">&quot;--mcp-port&quot;</span>; <span class="hljs-string">&quot;--port&quot;</span>; <span class="hljs-string">&quot;--help&quot;</span> ] (args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.skip <span class="hljs-number">1</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList) <span class="hljs-keyword">with</span>
<a id="L1225"></a><span class="ln">1225</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L1226"></a><span class="ln">1226</span>        eprintfn <span class="hljs-string">&quot;%s Nothing was stopped.&quot;</span> message
<a id="L1227"></a><span class="ln">1227</span>        <span class="hljs-number">2</span>
<a id="L1228"></a><span class="ln">1228</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1229"></a><span class="ln">1229</span>        <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span> resolveMcpPort args
<a id="L1230"></a><span class="ln">1230</span>        stopCommand
<a id="L1231"></a><span class="ln">1231</span>          <span class="hljs-title">DaemonState</span>.readOnPort wedgedPidFor <span class="hljs-title">DaemonState</span>.requestShutdown stopKillProcess stopWaitForExit
<a id="L1232"></a><span class="ln">1232</span>          (restartersOn mcpPort) mcpPort
<a id="L1233"></a><span class="ln">1233</span>  
<a id="L1234"></a><span class="ln">1234</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Status</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1235"></a><span class="ln">1235</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonPort</span>.argumentProblem <span class="hljs-string">&quot;status&quot;</span> [ <span class="hljs-string">&quot;--mcp-port&quot;</span>; <span class="hljs-string">&quot;--port&quot;</span>; <span class="hljs-string">&quot;--help&quot;</span> ] (args <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.skip <span class="hljs-number">1</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList) <span class="hljs-keyword">with</span>
<a id="L1236"></a><span class="ln">1236</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L1237"></a><span class="ln">1237</span>        eprintfn <span class="hljs-string">&quot;%s&quot;</span> message
<a id="L1238"></a><span class="ln">1238</span>        <span class="hljs-number">2</span>
<a id="L1239"></a><span class="ln">1239</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1240"></a><span class="ln">1240</span>        <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span> resolveMcpPort args
<a id="L1241"></a><span class="ln">1241</span>        statusCommand <span class="hljs-title">DaemonState</span>.readOnPort wedgedPidFor fetchSessionCountHttp mcpPort
<a id="L1242"></a><span class="ln">1242</span>  
<a id="L1243"></a><span class="ln">1243</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1244"></a><span class="ln">1244</span>      <span class="hljs-keyword">let</span> mcpPort  <span class="hljs-symbol">=</span> resolveMcpPort args
<a id="L1245"></a><span class="ln">1245</span>      <span class="hljs-keyword">let</span> dashPort <span class="hljs-symbol">=</span> mcpPort <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L1246"></a><span class="ln">1246</span>      <span class="hljs-keyword">let</span> dir      <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L1247"></a><span class="ln">1247</span>      <span class="hljs-keyword">let</span> results  <span class="hljs-symbol">=</span> <span class="hljs-title">EnvCheck</span>.runAll dir mcpPort dashPort
<a id="L1248"></a><span class="ln">1248</span>      <span class="hljs-keyword">let</span> failures <span class="hljs-symbol">=</span> <span class="hljs-title">EnvCheck</span>.print results
<a id="L1249"></a><span class="ln">1249</span>      <span class="hljs-keyword">match</span> failures <span class="hljs-keyword">with</span>
<a id="L1250"></a><span class="ln">1250</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L1251"></a><span class="ln">1251</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L1252"></a><span class="ln">1252</span>  
<a id="L1253"></a><span class="ln">1253</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">InstallSkill</span> skillArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1254"></a><span class="ln">1254</span>      <span class="hljs-title">SkillInstallCommand</span>.run (<span class="hljs-title">SkillInstallCommand</span>.parseArgs skillArgs)
<a id="L1255"></a><span class="ln">1255</span>  
<a id="L1256"></a><span class="ln">1256</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Setup</span> setupArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1257"></a><span class="ln">1257</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SetupCommand</span>.parseArgs setupArgs <span class="hljs-keyword">with</span>
<a id="L1258"></a><span class="ln">1258</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> parsed <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SetupCommand</span>.run parsed
<a id="L1259"></a><span class="ln">1259</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span>
<a id="L1260"></a><span class="ln">1260</span>        eprintfn <span class="hljs-string">&quot;sagefs setup: %s&quot;</span> (<span class="hljs-title">SetupCommand</span>.describeArgError error)
<a id="L1261"></a><span class="ln">1261</span>        <span class="hljs-number">1</span>
<a id="L1262"></a><span class="ln">1262</span>  
<a id="L1263"></a><span class="ln">1263</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> memberArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1264"></a><span class="ln">1264</span>      <span class="hljs-comment">// `--mcp-port` names the daemon to ask; the verb&#39;s own parser takes only the verb&#39;s flags.</span>
<a id="L1265"></a><span class="ln">1265</span>      <span class="hljs-keyword">let</span> port <span class="hljs-symbol">=</span> resolveMcpPort (<span class="hljs-title">Array</span>.ofList memberArgs)
<a id="L1266"></a><span class="ln">1266</span>      <span class="hljs-keyword">let</span> verbArgs <span class="hljs-symbol">=</span>
<a id="L1267"></a><span class="ln">1267</span>        memberArgs
<a id="L1268"></a><span class="ln">1268</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L1269"></a><span class="ln">1269</span>          (<span class="hljs-keyword">fun</span> (kept, skipNext) arg <span class="hljs-symbol">-&gt;</span>
<a id="L1270"></a><span class="ln">1270</span>            <span class="hljs-keyword">match</span> skipNext, arg <span class="hljs-keyword">with</span>
<a id="L1271"></a><span class="ln">1271</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> kept, <span class="hljs-literal">false</span>
<a id="L1272"></a><span class="ln">1272</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-symbol">-&gt;</span> kept, <span class="hljs-literal">true</span>
<a id="L1273"></a><span class="ln">1273</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> arg <span class="hljs-symbol">::</span> kept, <span class="hljs-literal">false</span>)
<a id="L1274"></a><span class="ln">1274</span>          ([], <span class="hljs-literal">false</span>)
<a id="L1275"></a><span class="ln">1275</span>        <span class="hljs-symbol">|&gt;</span> fst
<a id="L1276"></a><span class="ln">1276</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L1277"></a><span class="ln">1277</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">MemberMintCommand</span>.parseArgs verbArgs <span class="hljs-keyword">with</span>
<a id="L1278"></a><span class="ln">1278</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> mintArgs <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberMintCommand</span>.run port (<span class="hljs-title">DataDirChoice</span>.dataDirectory ()) mintArgs <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L1279"></a><span class="ln">1279</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L1280"></a><span class="ln">1280</span>        eprintfn <span class="hljs-string">&quot;sagefs member: %s&quot;</span> (<span class="hljs-title">MemberMintCommand</span>.<span class="hljs-title">UsageRefusal</span>.describe refusal)
<a id="L1281"></a><span class="ln">1281</span>        eprintfn <span class="hljs-string">&quot;%s&quot;</span> <span class="hljs-title">MemberMintCommand</span>.usage
<a id="L1282"></a><span class="ln">1282</span>        <span class="hljs-number">2</span>
<a id="L1283"></a><span class="ln">1283</span>  
<a id="L1284"></a><span class="ln">1284</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span> cohortArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1285"></a><span class="ln">1285</span>      <span class="hljs-keyword">let</span> port <span class="hljs-symbol">=</span> resolveMcpPort (<span class="hljs-title">Array</span>.ofList cohortArgs)
<a id="L1286"></a><span class="ln">1286</span>      <span class="hljs-keyword">let</span> verbArgs <span class="hljs-symbol">=</span>
<a id="L1287"></a><span class="ln">1287</span>        cohortArgs
<a id="L1288"></a><span class="ln">1288</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L1289"></a><span class="ln">1289</span>          (<span class="hljs-keyword">fun</span> (kept, skipNext) arg <span class="hljs-symbol">-&gt;</span>
<a id="L1290"></a><span class="ln">1290</span>            <span class="hljs-keyword">match</span> skipNext, arg <span class="hljs-keyword">with</span>
<a id="L1291"></a><span class="ln">1291</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> kept, <span class="hljs-literal">false</span>
<a id="L1292"></a><span class="ln">1292</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-symbol">-&gt;</span> kept, <span class="hljs-literal">true</span>
<a id="L1293"></a><span class="ln">1293</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> arg <span class="hljs-symbol">::</span> kept, <span class="hljs-literal">false</span>)
<a id="L1294"></a><span class="ln">1294</span>          ([], <span class="hljs-literal">false</span>)
<a id="L1295"></a><span class="ln">1295</span>        <span class="hljs-symbol">|&gt;</span> fst
<a id="L1296"></a><span class="ln">1296</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L1297"></a><span class="ln">1297</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">CohortSeatCommand</span>.parseArgs <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span> verbArgs <span class="hljs-keyword">with</span>
<a id="L1298"></a><span class="ln">1298</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> ask <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortSeatCommand</span>.run port (<span class="hljs-title">DataDirChoice</span>.dataDirectory ()) ask <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L1299"></a><span class="ln">1299</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L1300"></a><span class="ln">1300</span>        eprintfn <span class="hljs-string">&quot;sagefs cohort: %s&quot;</span> (<span class="hljs-title">CohortSeatCommand</span>.<span class="hljs-title">UsageRefusal</span>.describe refusal)
<a id="L1301"></a><span class="ln">1301</span>        eprintfn <span class="hljs-string">&quot;%s&quot;</span> <span class="hljs-title">CohortSeatCommand</span>.usage
<a id="L1302"></a><span class="ln">1302</span>        <span class="hljs-number">2</span>
<a id="L1303"></a><span class="ln">1303</span>  
<a id="L1304"></a><span class="ln">1304</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Data</span> dataArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1305"></a><span class="ln">1305</span>      <span class="hljs-keyword">let</span> port <span class="hljs-symbol">=</span> resolveMcpPort (<span class="hljs-title">Array</span>.ofList dataArgs)
<a id="L1306"></a><span class="ln">1306</span>      <span class="hljs-keyword">let</span> verbArgs <span class="hljs-symbol">=</span>
<a id="L1307"></a><span class="ln">1307</span>        dataArgs
<a id="L1308"></a><span class="ln">1308</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L1309"></a><span class="ln">1309</span>          (<span class="hljs-keyword">fun</span> (kept, skipNext) arg <span class="hljs-symbol">-&gt;</span>
<a id="L1310"></a><span class="ln">1310</span>            <span class="hljs-keyword">match</span> skipNext, arg <span class="hljs-keyword">with</span>
<a id="L1311"></a><span class="ln">1311</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> kept, <span class="hljs-literal">false</span>
<a id="L1312"></a><span class="ln">1312</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-symbol">-&gt;</span> kept, <span class="hljs-literal">true</span>
<a id="L1313"></a><span class="ln">1313</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> arg <span class="hljs-symbol">::</span> kept, <span class="hljs-literal">false</span>)
<a id="L1314"></a><span class="ln">1314</span>          ([], <span class="hljs-literal">false</span>)
<a id="L1315"></a><span class="ln">1315</span>        <span class="hljs-symbol">|&gt;</span> fst
<a id="L1316"></a><span class="ln">1316</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L1317"></a><span class="ln">1317</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">LocalDataCommand</span>.parseArgs verbArgs <span class="hljs-keyword">with</span>
<a id="L1318"></a><span class="ln">1318</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> ask <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LocalDataCommand</span>.run port (<span class="hljs-title">DataDirChoice</span>.dataDirectory ()) ask <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L1319"></a><span class="ln">1319</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L1320"></a><span class="ln">1320</span>        eprintfn <span class="hljs-string">&quot;sagefs data: %s&quot;</span> (<span class="hljs-title">LocalDataCommand</span>.<span class="hljs-title">UsageRefusal</span>.describe refusal)
<a id="L1321"></a><span class="ln">1321</span>        eprintfn <span class="hljs-string">&quot;%s&quot;</span> <span class="hljs-title">LocalDataCommand</span>.usage
<a id="L1322"></a><span class="ln">1322</span>        <span class="hljs-number">2</span>
<a id="L1323"></a><span class="ln">1323</span>  
<a id="L1324"></a><span class="ln">1324</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Call</span> callArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1325"></a><span class="ln">1325</span>      <span class="hljs-comment">// A port named by `--port`/`--mcp-port` is read by the command itself; with none, the configured one answers.</span>
<a id="L1326"></a><span class="ln">1326</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">McpCallCommand</span>.execute
<a id="L1327"></a><span class="ln">1327</span>        (<span class="hljs-keyword">fun</span> port <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonPresence</span>.classify (<span class="hljs-title">DaemonState</span>.readOnPort port) (wedgedPidFor port))
<a id="L1328"></a><span class="ln">1328</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> resolveMcpPort [<span class="hljs-symbol">||</span>])
<a id="L1329"></a><span class="ln">1329</span>        <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span>
<a id="L1330"></a><span class="ln">1330</span>        callArgs
<a id="L1331"></a><span class="ln">1331</span>        <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>
<a id="L1332"></a><span class="ln">1332</span>        <span class="hljs-title">Console</span>.<span class="hljs-title">Error</span>
<a id="L1333"></a><span class="ln">1333</span>      <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L1334"></a><span class="ln">1334</span>  
<a id="L1335"></a><span class="ln">1335</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Sweep</span> kill <span class="hljs-symbol">-&gt;</span>
<a id="L1336"></a><span class="ln">1336</span>      sweepCommand kill
<a id="L1337"></a><span class="ln">1337</span>  
<a id="L1338"></a><span class="ln">1338</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Hygiene</span>(action, repo) <span class="hljs-symbol">-&gt;</span>
<a id="L1339"></a><span class="ln">1339</span>      hygieneCommand action repo (resolveMcpPort args) <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L1340"></a><span class="ln">1340</span>  
<a id="L1341"></a><span class="ln">1341</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Mcp</span> mcpArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1342"></a><span class="ln">1342</span>      <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span> resolveMcpPort mcpArgs
<a id="L1343"></a><span class="ln">1343</span>      <span class="hljs-comment">// The process entry point waiting for the bridge to end; the bridge is the whole process.</span>
<a id="L1344"></a><span class="ln">1344</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">McpStdioBridge</span>.runMcpStdio mcpPort
<a id="L1345"></a><span class="ln">1345</span>      <span class="hljs-symbol">|&gt;</span> awaitAtEntryPoint
<a id="L1346"></a><span class="ln">1346</span>  
<a id="L1347"></a><span class="ln">1347</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Play</span> ledgerPath <span class="hljs-symbol">-&gt;</span>
<a id="L1348"></a><span class="ln">1348</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">CohortPlay</span>.runPlay ledgerPath <span class="hljs-keyword">with</span>
<a id="L1349"></a><span class="ln">1349</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> summary <span class="hljs-symbol">-&gt;</span>
<a id="L1350"></a><span class="ln">1350</span>        printfn <span class="hljs-string">&quot;%s&quot;</span> summary
<a id="L1351"></a><span class="ln">1351</span>        <span class="hljs-number">0</span>
<a id="L1352"></a><span class="ln">1352</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L1353"></a><span class="ln">1353</span>        eprintfn <span class="hljs-string">&quot;sagefs play: %s&quot;</span> message
<a id="L1354"></a><span class="ln">1354</span>        <span class="hljs-number">1</span>
<a id="L1355"></a><span class="ln">1355</span>  
<a id="L1356"></a><span class="ln">1356</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CohortExport</span> exportArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1357"></a><span class="ln">1357</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">CohortExportCommand</span>.run exportArgs <span class="hljs-keyword">with</span>
<a id="L1358"></a><span class="ln">1358</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> summary <span class="hljs-symbol">-&gt;</span>
<a id="L1359"></a><span class="ln">1359</span>        printfn <span class="hljs-string">&quot;%s&quot;</span> summary
<a id="L1360"></a><span class="ln">1360</span>        <span class="hljs-number">0</span>
<a id="L1361"></a><span class="ln">1361</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span>
<a id="L1362"></a><span class="ln">1362</span>        eprintfn <span class="hljs-string">&quot;sagefs %s: %s&quot;</span> <span class="hljs-title">CohortExportCommand</span>.commandName (<span class="hljs-title">CohortExportCommand</span>.describe error)
<a id="L1363"></a><span class="ln">1363</span>        <span class="hljs-number">1</span>
<a id="L1364"></a><span class="ln">1364</span>  
<a id="L1365"></a><span class="ln">1365</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DeprecatedClient</span> name <span class="hljs-symbol">-&gt;</span>
<a id="L1366"></a><span class="ln">1366</span>      eprintfn <span class="hljs-string">&quot;%s&quot;</span> (deprecatedClientMessage name)
<a id="L1367"></a><span class="ln">1367</span>      <span class="hljs-number">2</span>
<a id="L1368"></a><span class="ln">1368</span>  
<a id="L1369"></a><span class="ln">1369</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownCommand</span> word <span class="hljs-symbol">-&gt;</span>
<a id="L1370"></a><span class="ln">1370</span>      eprintfn <span class="hljs-string">&quot;%s&quot;</span> (describeUnknownCommand word)
<a id="L1371"></a><span class="ln">1371</span>      unknownCommandExitCode
<a id="L1372"></a><span class="ln">1372</span>  
<a id="L1373"></a><span class="ln">1373</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Uninstall</span> uninstallArgs <span class="hljs-symbol">-&gt;</span>
<a id="L1374"></a><span class="ln">1374</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">UninstallPlan</span>.parseArgs uninstallArgs <span class="hljs-keyword">with</span>
<a id="L1375"></a><span class="ln">1375</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> options <span class="hljs-symbol">-&gt;</span> uninstallCommand (resolveMcpPort args) options
<a id="L1376"></a><span class="ln">1376</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L1377"></a><span class="ln">1377</span>        eprintfn <span class="hljs-string">&quot;sagefs uninstall: %s&quot;</span> why
<a id="L1378"></a><span class="ln">1378</span>        unknownCommandExitCode
<a id="L1379"></a><span class="ln">1379</span>  
<a id="L1380"></a><span class="ln">1380</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MissingArgument</span> usage <span class="hljs-symbol">-&gt;</span>
<a id="L1381"></a><span class="ln">1381</span>      eprintfn <span class="hljs-string">&quot;sagefs: %s&quot;</span> usage
<a id="L1382"></a><span class="ln">1382</span>      unknownCommandExitCode
<a id="L1383"></a><span class="ln">1383</span>  
<a id="L1384"></a><span class="ln">1384</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Jupyter</span> connectionFile <span class="hljs-symbol">-&gt;</span>
<a id="L1385"></a><span class="ln">1385</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> connectionFile <span class="hljs-keyword">with</span>
<a id="L1386"></a><span class="ln">1386</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1387"></a><span class="ln">1387</span>        eprintfn <span class="hljs-string">&quot;Connection file not found: %s&quot;</span> connectionFile
<a id="L1388"></a><span class="ln">1388</span>        <span class="hljs-number">1</span>
<a id="L1389"></a><span class="ln">1389</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1390"></a><span class="ln">1390</span>        <span class="hljs-keyword">let</span> json <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> connectionFile
<a id="L1391"></a><span class="ln">1391</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">JupyterKernel</span>.<span class="hljs-title">ConnectionInfo</span>.parse json <span class="hljs-keyword">with</span>
<a id="L1392"></a><span class="ln">1392</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L1393"></a><span class="ln">1393</span>          eprintfn <span class="hljs-string">&quot;Invalid connection file: %s&quot;</span> msg
<a id="L1394"></a><span class="ln">1394</span>          <span class="hljs-number">1</span>
<a id="L1395"></a><span class="ln">1395</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> connInfo <span class="hljs-symbol">-&gt;</span>
<a id="L1396"></a><span class="ln">1396</span>          <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span> resolveMcpPort args
<a id="L1397"></a><span class="ln">1397</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">DaemonState</span>.readOnPort mcpPort <span class="hljs-keyword">with</span>
<a id="L1398"></a><span class="ln">1398</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1399"></a><span class="ln">1399</span>            eprintfn <span class="hljs-string">&quot;SageFs daemon is not running on port %d.&quot;</span> mcpPort
<a id="L1400"></a><span class="ln">1400</span>            eprintfn <span class="hljs-string">&quot;Start it first with &#39;sagefs&#39; (or &#39;sagefs --mcp-port %d&#39; if you passed a custom port), then reconnect the Jupyter kernel.&quot;</span> mcpPort
<a id="L1401"></a><span class="ln">1401</span>            <span class="hljs-number">1</span>
<a id="L1402"></a><span class="ln">1402</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1403"></a><span class="ln">1403</span>            printfn <span class="hljs-string">&quot;SageFs Jupyter kernel starting (transport=%s, ip=%s)&quot;</span> connInfo.<span class="hljs-title">Transport</span> connInfo.<span class="hljs-title">Ip</span>
<a id="L1404"></a><span class="ln">1404</span>            printfn <span class="hljs-string">&quot;  Shell:   %d&quot;</span> connInfo.<span class="hljs-title">ShellPort</span>
<a id="L1405"></a><span class="ln">1405</span>            printfn <span class="hljs-string">&quot;  IOPub:   %d&quot;</span> connInfo.<span class="hljs-title">IoPubPort</span>
<a id="L1406"></a><span class="ln">1406</span>            printfn <span class="hljs-string">&quot;  Stdin:   %d&quot;</span> connInfo.<span class="hljs-title">StdinPort</span>
<a id="L1407"></a><span class="ln">1407</span>            printfn <span class="hljs-string">&quot;  Control: %d&quot;</span> connInfo.<span class="hljs-title">ControlPort</span>
<a id="L1408"></a><span class="ln">1408</span>            printfn <span class="hljs-string">&quot;  HB:      %d&quot;</span> connInfo.<span class="hljs-title">HbPort</span>
<a id="L1409"></a><span class="ln">1409</span>            printfn <span class="hljs-string">&quot;  Daemon:  http://localhost:%d (working directory %s)&quot;</span> mcpPort <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L1410"></a><span class="ln">1410</span>  
<a id="L1411"></a><span class="ln">1411</span>            <span class="hljs-comment">// Route EvalCode to the running daemon over the same /exec</span>
<a id="L1412"></a><span class="ln">1412</span>            <span class="hljs-comment">// contract every editor integration already uses</span>
<a id="L1413"></a><span class="ln">1413</span>            <span class="hljs-comment">// (McpServer.fs&#39;s mapExecutionRoutes). See JupyterDaemonBridge</span>
<a id="L1414"></a><span class="ln">1414</span>            <span class="hljs-comment">// for session selection and the no-daemon/no-session error paths.</span>
<a id="L1415"></a><span class="ln">1415</span>            <span class="hljs-keyword">let</span> httpClient <span class="hljs-symbol">=</span>
<a id="L1416"></a><span class="ln">1416</span>              <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">HttpClient</span>(
<a id="L1417"></a><span class="ln">1417</span>                <span class="hljs-title">BaseAddress</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Uri</span>(sprintf <span class="hljs-string">&quot;http://localhost:%d&quot;</span> mcpPort),
<a id="L1418"></a><span class="ln">1418</span>                <span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.workerHttpRequest)
<a id="L1419"></a><span class="ln">1419</span>            <span class="hljs-keyword">let</span> proxy <span class="hljs-symbol">=</span>
<a id="L1420"></a><span class="ln">1420</span>              <span class="hljs-title">JupyterDaemonBridge</span>.makeSessionProxy
<a id="L1421"></a><span class="ln">1421</span>                (<span class="hljs-title">JupyterDaemonBridge</span>.httpPostJson httpClient (<span class="hljs-title">ApiPath</span> <span class="hljs-string">&quot;/exec&quot;</span>))
<a id="L1422"></a><span class="ln">1422</span>                (<span class="hljs-title">JupyterDaemonBridge</span>.httpPostJson httpClient (<span class="hljs-title">ApiPath</span> <span class="hljs-string">&quot;/api/sessions/create&quot;</span>))
<a id="L1423"></a><span class="ln">1423</span>                (<span class="hljs-title">JupyterDaemonBridge</span>.httpGetJson httpClient (<span class="hljs-title">ApiPath</span> <span class="hljs-string">&quot;/api/sessions&quot;</span>))
<a id="L1424"></a><span class="ln">1424</span>                <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L1425"></a><span class="ln">1425</span>                <span class="hljs-title">Timeouts</span>.jupyterSessionWarmup
<a id="L1426"></a><span class="ln">1426</span>            <span class="hljs-keyword">let</span> exec, complete, isComplete <span class="hljs-symbol">=</span> <span class="hljs-title">JupyterKernel</span>.<span class="hljs-title">FsiBridge</span>.fromProxy proxy
<a id="L1427"></a><span class="ln">1427</span>  
<a id="L1428"></a><span class="ln">1428</span>            <span class="hljs-keyword">use</span> cts <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">CancellationTokenSource</span>()
<a id="L1429"></a><span class="ln">1429</span>            <span class="hljs-title">Console</span>.<span class="hljs-title">CancelKeyPress</span>.<span class="hljs-title">Add</span>(<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L1430"></a><span class="ln">1430</span>              e.<span class="hljs-title">Cancel</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L1431"></a><span class="ln">1431</span>              cts.<span class="hljs-title">Cancel</span>())
<a id="L1432"></a><span class="ln">1432</span>            printfn <span class="hljs-string">&quot;Kernel running. Press Ctrl+C to stop.&quot;</span>
<a id="L1433"></a><span class="ln">1433</span>            <span class="hljs-title">JupyterTransport</span>.run connInfo exec complete isComplete cts.<span class="hljs-title">Token</span>
<a id="L1434"></a><span class="ln">1434</span>            <span class="hljs-number">0</span>
<a id="L1435"></a><span class="ln">1435</span>  
<a id="L1436"></a><span class="ln">1436</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Daemon</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1437"></a><span class="ln">1437</span>      <span class="hljs-keyword">match</span> unimplementedFlagRejection args <span class="hljs-keyword">with</span>
<a id="L1438"></a><span class="ln">1438</span>      <span class="hljs-symbol">|</span> (_ <span class="hljs-symbol">::</span> _) <span class="hljs-keyword">as</span> rejected <span class="hljs-symbol">-&gt;</span>
<a id="L1439"></a><span class="ln">1439</span>        <span class="hljs-keyword">for</span> (flag, guidance) <span class="hljs-keyword">in</span> rejected <span class="hljs-keyword">do</span>
<a id="L1440"></a><span class="ln">1440</span>          eprintfn <span class="hljs-string">&quot;sagefs: %s is accepted for recognition but not implemented — refusing to start.&quot;</span> (<span class="hljs-title">Args</span>.<span class="hljs-title">UnimplementedFlag</span>.text flag)
<a id="L1441"></a><span class="ln">1441</span>          eprintfn <span class="hljs-string">&quot;  -&gt; %s&quot;</span> guidance
<a id="L1442"></a><span class="ln">1442</span>        <span class="hljs-number">2</span>
<a id="L1443"></a><span class="ln">1443</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L1444"></a><span class="ln">1444</span>      <span class="hljs-keyword">let</span> mcpPort <span class="hljs-symbol">=</span> resolveMcpPort args
<a id="L1445"></a><span class="ln">1445</span>      <span class="hljs-keyword">let</span> forceDedicatedDaemon <span class="hljs-symbol">=</span> explicitDaemonInvocationUsesAlternatePort args
<a id="L1446"></a><span class="ln">1446</span>      <span class="hljs-keyword">match</span> forceDedicatedDaemon, decideDaemonLaunch <span class="hljs-title">DaemonState</span>.readOnPort mcpPort <span class="hljs-keyword">with</span>
<a id="L1447"></a><span class="ln">1447</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L1448"></a><span class="ln">1448</span>        runDaemon args
<a id="L1449"></a><span class="ln">1449</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">AttachToExistingDaemon</span> info <span class="hljs-symbol">-&gt;</span>
<a id="L1450"></a><span class="ln">1450</span>        printfn <span class="hljs-string">&quot;SageFs daemon already running (PID %d, port %d).&quot;</span> info.<span class="hljs-title">Pid</span> info.<span class="hljs-title">Port</span>
<a id="L1451"></a><span class="ln">1451</span>        printfn <span class="hljs-string">&quot;Dashboard: http://localhost:%d/dashboard&quot;</span> info.<span class="hljs-title">DashboardPort</span>
<a id="L1452"></a><span class="ln">1452</span>        <span class="hljs-number">0</span>
<a id="L1453"></a><span class="ln">1453</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">StartNewDaemon</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1454"></a><span class="ln">1454</span>        runDaemon args
<a id="L1455"></a><span class="ln">1455</span>  
</pre></body></html>