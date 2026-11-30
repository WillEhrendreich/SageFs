<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/LemScore/Summary.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/LemScore/Summary.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// summary.json: what one lemming run did, measured by the harness, never self-reported.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Summary</span>
<a id="L3"></a><span class="ln">   3</span>  
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Types</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">CmdcStream</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Classify</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Provenance</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">SharedDaemon</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// A daemon reading taken by the harness (start of run, end of run).</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonSnapshot</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    { <span class="hljs-title">Pressure</span><span class="hljs-symbol">:</span> string
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-title">AvailableBytes</span><span class="hljs-symbol">:</span> int64
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-title">ActiveLeases</span><span class="hljs-symbol">:</span> int }
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SummaryInput</span> <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>    { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> string
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">Model</span><span class="hljs-symbol">:</span> string
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-title">Harness</span><span class="hljs-symbol">:</span> <span class="hljs-title">Harness</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-title">SagefsVersion</span><span class="hljs-symbol">:</span> string
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-comment">/// The shared daemon&#39;s version and the lemming&#39;s bridge version, as the harness read them.</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-comment">/// A different commit on each side is reported as `versionSkew`.</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-title">DaemonVersion</span><span class="hljs-symbol">:</span> string
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-title">BridgeVersion</span><span class="hljs-symbol">:</span> string
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-comment">/// The run directory, so a session or code that named a path outside it is noticed.</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-title">RunDir</span><span class="hljs-symbol">:</span> string
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-title">Task</span><span class="hljs-symbol">:</span> string
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-title">Seconds</span><span class="hljs-symbol">:</span> int
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">Facts</span><span class="hljs-symbol">:</span> <span class="hljs-title">RunFacts</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-title">Teardown</span><span class="hljs-symbol">:</span> <span class="hljs-title">CmdcTeardown</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-title">DaemonStart</span><span class="hljs-symbol">:</span> <span class="hljs-title">DaemonSnapshot</span> option
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">DaemonEnd</span><span class="hljs-symbol">:</span> <span class="hljs-title">DaemonSnapshot</span> option
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-title">DashboardUrl</span><span class="hljs-symbol">:</span> string
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-comment">/// Sessions under the run directory that the dashboard API showed while the lemming ran,</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-comment">/// as (id, every status seen in order). Empty when the watcher did not run or nothing appeared.</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-title">SessionsSeen</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string list) list
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-comment">/// Processes still alive in the sandbox when cmdc exited (they die with the sandbox).</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-title">SandboxProcessesLeft</span><span class="hljs-symbol">:</span> string list
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-title">ChangedFiles</span><span class="hljs-symbol">:</span> string list
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-title">Extra</span><span class="hljs-symbol">:</span> <span class="hljs-title">FellOver</span> list }
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// How many characters of a SageFs error and of the lemming&#39;s final words are kept.</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">let</span> errorTextLimit <span class="hljs-symbol">=</span> <span class="hljs-number">600</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">let</span> finalTextLimit <span class="hljs-symbol">=</span> <span class="hljs-number">900</span>
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> clip (limit<span class="hljs-symbol">:</span> int) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">match</span> text.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> limit <span class="hljs-keyword">with</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> text.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, limit) <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;...&quot;</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> text
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> snapshotJson (w<span class="hljs-symbol">:</span> <span class="hljs-title">Utf8JsonWriter</span>) (name<span class="hljs-symbol">:</span> string) (s<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonSnapshot</span> option) <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-keyword">match</span> s <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteNull</span> name
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> snap <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>      w.<span class="hljs-title">WriteStartObject</span> name
<a id="L60"></a><span class="ln">  60</span>      w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;memoryPressure&quot;</span>, snap.<span class="hljs-title">Pressure</span>)
<a id="L61"></a><span class="ln">  61</span>      w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;availableBytes&quot;</span>, snap.<span class="hljs-title">AvailableBytes</span>)
<a id="L62"></a><span class="ln">  62</span>      w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;activeLeases&quot;</span>, snap.<span class="hljs-title">ActiveLeases</span>)
<a id="L63"></a><span class="ln">  63</span>      w.<span class="hljs-title">WriteEndObject</span>()
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> oracleName (o<span class="hljs-symbol">:</span> <span class="hljs-title">OracleVerdict</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">match</span> o <span class="hljs-keyword">with</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OracleNotRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;not-run&quot;</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OraclePassed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;passed&quot;</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OracleFailed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;failed&quot;</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> leaseTools <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>    set [ <span class="hljs-string">&quot;acquire_full_build_lease&quot;</span>; <span class="hljs-string">&quot;acquire_test_suite_lease&quot;</span>; <span class="hljs-string">&quot;acquire_run_app_lease&quot;</span>; <span class="hljs-string">&quot;release_work_lease&quot;</span>; <span class="hljs-string">&quot;acquire_claim&quot;</span>; <span class="hljs-string">&quot;release_claim&quot;</span> ]
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> createTools <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>    set [ <span class="hljs-string">&quot;create_project_session&quot;</span>; <span class="hljs-string">&quot;create_solution_session&quot;</span>; <span class="hljs-string">&quot;create_bare_session&quot;</span> ]
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-keyword">let</span> render (input<span class="hljs-symbol">:</span> <span class="hljs-title">SummaryInput</span>) (assessment<span class="hljs-symbol">:</span> <span class="hljs-title">Assessment</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-keyword">let</span> options <span class="hljs-symbol">=</span> <span class="hljs-title">JsonWriterOptions</span>(<span class="hljs-title">Indented</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Encoder</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encodings</span>.<span class="hljs-title">Web</span>.<span class="hljs-title">JavaScriptEncoder</span>.<span class="hljs-title">UnsafeRelaxedJsonEscaping</span>)
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">use</span> w <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Utf8JsonWriter</span>(stream, options)
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">=</span> input.<span class="hljs-title">Facts</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-keyword">let</span> calls <span class="hljs-symbol">=</span> facts.<span class="hljs-title">Stream</span>.<span class="hljs-title">Calls</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">let</span> sage <span class="hljs-symbol">=</span> sagefsCalls facts.<span class="hljs-title">Stream</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> sageErrors <span class="hljs-symbol">=</span> sage <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter isSagefsError
<a id="L85"></a><span class="ln">  85</span>    w.<span class="hljs-title">WriteStartObject</span>()
<a id="L86"></a><span class="ln">  86</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;id&quot;</span>, input.<span class="hljs-title">Id</span>)
<a id="L87"></a><span class="ln">  87</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;model&quot;</span>, input.<span class="hljs-title">Model</span>)
<a id="L88"></a><span class="ln">  88</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;harness&quot;</span>, <span class="hljs-title">Harness</span>.toString input.<span class="hljs-title">Harness</span>)
<a id="L89"></a><span class="ln">  89</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;sagefsVersion&quot;</span>, input.<span class="hljs-title">SagefsVersion</span>)
<a id="L90"></a><span class="ln">  90</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;daemonVersion&quot;</span>, input.<span class="hljs-title">DaemonVersion</span>)
<a id="L91"></a><span class="ln">  91</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;bridgeVersion&quot;</span>, input.<span class="hljs-title">BridgeVersion</span>)
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">match</span> compareBuilds input.<span class="hljs-title">DaemonVersion</span> input.<span class="hljs-title">BridgeVersion</span> <span class="hljs-keyword">with</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SkewedBuild</span> <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteBoolean</span>(<span class="hljs-string">&quot;versionSkew&quot;</span>, <span class="hljs-literal">true</span>)
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SameBuild</span> <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteBoolean</span>(<span class="hljs-string">&quot;versionSkew&quot;</span>, <span class="hljs-literal">false</span>)
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownBuild</span> <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteNull</span> <span class="hljs-string">&quot;versionSkew&quot;</span>
<a id="L96"></a><span class="ln">  96</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;task&quot;</span>, input.<span class="hljs-title">Task</span>)
<a id="L97"></a><span class="ln">  97</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;outcome&quot;</span>, <span class="hljs-title">Outcome</span>.toString assessment.<span class="hljs-title">Outcome</span>)
<a id="L98"></a><span class="ln">  98</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;outcomeReason&quot;</span>, assessment.<span class="hljs-title">Reason</span>)
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">match</span> assessment.<span class="hljs-title">Provider</span> <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> kind <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;providerError&quot;</span>, <span class="hljs-title">ProviderKind</span>.toString kind)
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteNull</span> <span class="hljs-string">&quot;providerError&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;seconds&quot;</span>, input.<span class="hljs-title">Seconds</span>)
<a id="L103"></a><span class="ln"> 103</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;turns&quot;</span>, facts.<span class="hljs-title">Stream</span>.<span class="hljs-title">Turns</span>)
<a id="L104"></a><span class="ln"> 104</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;cmdcExit&quot;</span>, facts.<span class="hljs-title">CmdcExit</span>)
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-comment">// tool calls by name</span>
<a id="L106"></a><span class="ln"> 106</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;toolCalls&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>    calls
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.countBy _.<span class="hljs-title">Name</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending snd
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (name, n) <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteNumber</span>(name, n))
<a id="L111"></a><span class="ln"> 111</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-comment">// SageFs MCP</span>
<a id="L113"></a><span class="ln"> 113</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;sagefsMcp&quot;</span>
<a id="L114"></a><span class="ln"> 114</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;calls&quot;</span>, sage.<span class="hljs-title">Length</span>)
<a id="L115"></a><span class="ln"> 115</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;errorCount&quot;</span>, sageErrors.<span class="hljs-title">Length</span>)
<a id="L116"></a><span class="ln"> 116</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;evalFailures&quot;</span>, evalFailures facts.<span class="hljs-title">Stream</span>)
<a id="L117"></a><span class="ln"> 117</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;inputRepairs&quot;</span>, facts.<span class="hljs-title">Stream</span>.<span class="hljs-title">Repairs</span>.<span class="hljs-title">Length</span>)
<a id="L118"></a><span class="ln"> 118</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;callSequence&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>    sage <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteStringValue</span>(sprintf <span class="hljs-string">&quot;%d:%s%s&quot;</span> c.<span class="hljs-title">Turn</span> (sagefsToolName c) (<span class="hljs-keyword">if</span> isSagefsError c <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;!&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;&quot;</span>)))
<a id="L120"></a><span class="ln"> 120</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L121"></a><span class="ln"> 121</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;errors&quot;</span>
<a id="L122"></a><span class="ln"> 122</span>    sageErrors
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L124"></a><span class="ln"> 124</span>      w.<span class="hljs-title">WriteStartObject</span>()
<a id="L125"></a><span class="ln"> 125</span>      w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;tool&quot;</span>, sagefsToolName c)
<a id="L126"></a><span class="ln"> 126</span>      w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;turn&quot;</span>, c.<span class="hljs-title">Turn</span>)
<a id="L127"></a><span class="ln"> 127</span>      w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;text&quot;</span>, clip errorTextLimit c.<span class="hljs-title">Text</span>)
<a id="L128"></a><span class="ln"> 128</span>      w.<span class="hljs-title">WriteEndObject</span>())
<a id="L129"></a><span class="ln"> 129</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L130"></a><span class="ln"> 130</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">// oracle</span>
<a id="L132"></a><span class="ln"> 132</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;oracle&quot;</span>
<a id="L133"></a><span class="ln"> 133</span>    w.<span class="hljs-title">WriteBoolean</span>(<span class="hljs-string">&quot;ran&quot;</span>, facts.<span class="hljs-title">Oracle</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">OracleNotRun</span>)
<a id="L134"></a><span class="ln"> 134</span>    w.<span class="hljs-title">WriteBoolean</span>(<span class="hljs-string">&quot;passed&quot;</span>, facts.<span class="hljs-title">Oracle</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OraclePassed</span>)
<a id="L135"></a><span class="ln"> 135</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;verdict&quot;</span>, oracleName facts.<span class="hljs-title">Oracle</span>)
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Oracle</span> <span class="hljs-keyword">with</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OracleFailed</span> code <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;exit&quot;</span>, code)
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OraclePassed</span> <span class="hljs-symbol">|</span> <span class="hljs-title">OracleNotRun</span> <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteNull</span> <span class="hljs-string">&quot;exit&quot;</span>
<a id="L139"></a><span class="ln"> 139</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">// sessions, leases, residue</span>
<a id="L141"></a><span class="ln"> 141</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;residue&quot;</span>
<a id="L142"></a><span class="ln"> 142</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;sessionsCreatedByCalls&quot;</span>, sage <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> createTools.<span class="hljs-title">Contains</span>(sagefsToolName c) <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (isSagefsError c)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length)
<a id="L143"></a><span class="ln"> 143</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;sessionsLeftBehind&quot;</span>
<a id="L144"></a><span class="ln"> 144</span>    facts.<span class="hljs-title">ResidueSessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter w.<span class="hljs-title">WriteStringValue</span>
<a id="L145"></a><span class="ln"> 145</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L146"></a><span class="ln"> 146</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;sessionsSeenInDashboard&quot;</span>
<a id="L147"></a><span class="ln"> 147</span>    input.<span class="hljs-title">SessionsSeen</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (id, statuses) <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteStringValue</span>(sprintf <span class="hljs-string">&quot;%s (%s)&quot;</span> id (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &gt; &quot;</span> statuses)))
<a id="L148"></a><span class="ln"> 148</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L149"></a><span class="ln"> 149</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;sandboxProcessesLeft&quot;</span>
<a id="L150"></a><span class="ln"> 150</span>    input.<span class="hljs-title">SandboxProcessesLeft</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteStringValue</span>(clip <span class="hljs-number">160</span> p))
<a id="L151"></a><span class="ln"> 151</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L152"></a><span class="ln"> 152</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;leaseCalls&quot;</span>
<a id="L153"></a><span class="ln"> 153</span>    sage
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> leaseTools.<span class="hljs-title">Contains</span>(sagefsToolName c))
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">WriteStringValue</span>(sprintf <span class="hljs-string">&quot;%d:%s%s&quot;</span> c.<span class="hljs-title">Turn</span> (sagefsToolName c) (<span class="hljs-keyword">if</span> isSagefsError c <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;!&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;&quot;</span>)))
<a id="L156"></a><span class="ln"> 156</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L157"></a><span class="ln"> 157</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L158"></a><span class="ln"> 158</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;teardown&quot;</span>
<a id="L159"></a><span class="ln"> 159</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;cmdc&quot;</span>, <span class="hljs-title">CmdcTeardown</span>.toString input.<span class="hljs-title">Teardown</span>)
<a id="L160"></a><span class="ln"> 160</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;sessionCleanup&quot;</span>, <span class="hljs-title">Cleanup</span>.toString facts.<span class="hljs-title">Cleanup</span>)
<a id="L161"></a><span class="ln"> 161</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L162"></a><span class="ln"> 162</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;dashboardUrl&quot;</span>, input.<span class="hljs-title">DashboardUrl</span>)
<a id="L163"></a><span class="ln"> 163</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;daemon&quot;</span>
<a id="L164"></a><span class="ln"> 164</span>    snapshotJson w <span class="hljs-string">&quot;start&quot;</span> input.<span class="hljs-title">DaemonStart</span>
<a id="L165"></a><span class="ln"> 165</span>    snapshotJson w <span class="hljs-string">&quot;end&quot;</span> input.<span class="hljs-title">DaemonEnd</span>
<a id="L166"></a><span class="ln"> 166</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L167"></a><span class="ln"> 167</span>    w.<span class="hljs-title">WriteStartObject</span> <span class="hljs-string">&quot;verification&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;changedFiles&quot;</span>
<a id="L169"></a><span class="ln"> 169</span>    input.<span class="hljs-title">ChangedFiles</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter w.<span class="hljs-title">WriteStringValue</span>
<a id="L170"></a><span class="ln"> 170</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L171"></a><span class="ln"> 171</span>    w.<span class="hljs-title">WriteNumber</span>(<span class="hljs-string">&quot;unreadableStreamLines&quot;</span>, facts.<span class="hljs-title">Stream</span>.<span class="hljs-title">Unreadable</span>.<span class="hljs-title">Length</span>)
<a id="L172"></a><span class="ln"> 172</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L173"></a><span class="ln"> 173</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;knownLimits&quot;</span>
<a id="L174"></a><span class="ln"> 174</span>    knownLimits input.<span class="hljs-title">Harness</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter w.<span class="hljs-title">WriteStringValue</span>
<a id="L175"></a><span class="ln"> 175</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L176"></a><span class="ln"> 176</span>    w.<span class="hljs-title">WriteStartArray</span> <span class="hljs-string">&quot;fellOver&quot;</span>
<a id="L177"></a><span class="ln"> 177</span>    (skewFellOver input.<span class="hljs-title">DaemonVersion</span> input.<span class="hljs-title">BridgeVersion</span> <span class="hljs-symbol">@</span> assessment.<span class="hljs-title">FellOver</span> <span class="hljs-symbol">@</span> outsideRunDir input.<span class="hljs-title">RunDir</span> calls <span class="hljs-symbol">@</span> input.<span class="hljs-title">Extra</span>)
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>      w.<span class="hljs-title">WriteStartObject</span>()
<a id="L180"></a><span class="ln"> 180</span>      w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;stage&quot;</span>, <span class="hljs-title">Stage</span>.toString f.<span class="hljs-title">Stage</span>)
<a id="L181"></a><span class="ln"> 181</span>      w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;symptom&quot;</span>, f.<span class="hljs-title">Symptom</span>)
<a id="L182"></a><span class="ln"> 182</span>      w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;evidence&quot;</span>, f.<span class="hljs-title">Evidence</span>)
<a id="L183"></a><span class="ln"> 183</span>      w.<span class="hljs-title">WriteEndObject</span>())
<a id="L184"></a><span class="ln"> 184</span>    w.<span class="hljs-title">WriteEndArray</span>()
<a id="L185"></a><span class="ln"> 185</span>    w.<span class="hljs-title">WriteString</span>(<span class="hljs-string">&quot;finalText&quot;</span>, clip finalTextLimit (facts.<span class="hljs-title">Stream</span>.<span class="hljs-title">Result</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map _.<span class="hljs-title">FinalText</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>))
<a id="L186"></a><span class="ln"> 186</span>    w.<span class="hljs-title">WriteEndObject</span>()
<a id="L187"></a><span class="ln"> 187</span>    w.<span class="hljs-title">Flush</span>()
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetString</span>(stream.<span class="hljs-title">ToArray</span>())
<a id="L189"></a><span class="ln"> 189</span>  
<a id="L190"></a><span class="ln"> 190</span>  <span class="hljs-comment">/// `[ {&quot;stage&quot;:&quot;Editor&quot;,&quot;symptom&quot;:&quot;...&quot;,&quot;evidence&quot;:&quot;...&quot;} ]`, written by an editor driver</span>
<a id="L191"></a><span class="ln"> 191</span>  <span class="hljs-comment">/// that saw something the cmdc stream cannot show. Unknown stages are refused by name.</span>
<a id="L192"></a><span class="ln"> 192</span>  <span class="hljs-keyword">let</span> parseExtraFellOver (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">FellOver</span> list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-keyword">try</span>
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-keyword">use</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span> json
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">ValueKind</span> <span class="hljs-keyword">with</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">Array</span> <span class="hljs-symbol">-&gt;</span>
<a id="L197"></a><span class="ln"> 197</span>        doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">EnumerateArray</span>()
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> el <span class="hljs-symbol">-&gt;</span>
<a id="L199"></a><span class="ln"> 199</span>          <span class="hljs-keyword">let</span> get (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L200"></a><span class="ln"> 200</span>            <span class="hljs-keyword">match</span> el.<span class="hljs-title">TryGetProperty</span> name <span class="hljs-keyword">with</span>
<a id="L201"></a><span class="ln"> 201</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (v.<span class="hljs-title">GetString</span>())
<a id="L202"></a><span class="ln"> 202</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;extra fellOver entry has no string &#39;%s&#39;&quot;</span> name)
<a id="L203"></a><span class="ln"> 203</span>          <span class="hljs-keyword">match</span> get <span class="hljs-string">&quot;stage&quot;</span>, get <span class="hljs-string">&quot;symptom&quot;</span>, get <span class="hljs-string">&quot;evidence&quot;</span> <span class="hljs-keyword">with</span>
<a id="L204"></a><span class="ln"> 204</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> s, <span class="hljs-title">Ok</span> sym, <span class="hljs-title">Ok</span> ev <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Stage</span>.tryParse s <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> stage <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">Stage</span> <span class="hljs-symbol">=</span> stage; <span class="hljs-title">Symptom</span> <span class="hljs-symbol">=</span> sym; <span class="hljs-title">Evidence</span> <span class="hljs-symbol">=</span> ev })
<a id="L205"></a><span class="ln"> 205</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e, _, _ <span class="hljs-symbol">|</span> _, <span class="hljs-title">Error</span> e, _ <span class="hljs-symbol">|</span> _, _, <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e)
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> acc r <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> acc, r <span class="hljs-keyword">with</span>
<a id="L208"></a><span class="ln"> 208</span>                                   <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> xs, <span class="hljs-title">Ok</span> x <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (xs <span class="hljs-symbol">@</span> [ x ])
<a id="L209"></a><span class="ln"> 209</span>                                   <span class="hljs-symbol">|</span> (<span class="hljs-title">Error</span> _ <span class="hljs-keyword">as</span> e), _ <span class="hljs-symbol">-&gt;</span> e
<a id="L210"></a><span class="ln"> 210</span>                                   <span class="hljs-symbol">|</span> _, <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e) (<span class="hljs-title">Ok</span> [])
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;extra fellOver file must be a JSON array&quot;</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">JsonException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;extra fellOver file is not JSON: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L213"></a><span class="ln"> 213</span>  
</pre></body></html>