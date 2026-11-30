<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/McpSessionRouting.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/McpSessionRouting.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Pure session working-directory routing/matching helpers, extracted from the</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Mcp.fs accretion hub (roast-8 &#167;2/&#167;14 item 2). No `McpContext`, no IO — these</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// operate on a `SessionInfo list` plus path strings, so they are trivially</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// testable (see SessionIsolationTests) and shrink the MCP tool file. McpTools</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// re-exposes them by `open`ing this module, so its call sites are unchanged.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">McpSessionRouting</span> <span class="hljs-symbol">=</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// Normalize a path for comparison: trim trailing separators, lowercase on Windows.</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-keyword">let</span> normalizePath (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> p.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;)
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">OSVersion</span>.<span class="hljs-title">Platform</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PlatformID</span>.<span class="hljs-title">Win32NT</span> <span class="hljs-keyword">with</span>
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> trimmed.<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;).<span class="hljs-title">ToLowerInvariant</span>()
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> trimmed
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-comment">/// Where a call that names no session id looks for its session: the caller&#39;s active one, or the one session that works in</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// a directory. It replaces a `string option` whose `None` meant &quot;the active session&quot; only by habit, so a reader of a</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-comment">/// signature sees the two ways to route, and a blank directory argument cannot be taken for a directory.</span>
<a id="L22"></a><span class="ln">  22</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteTarget</span> <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InDirectory</span> <span class="hljs-keyword">of</span> workingDirectory<span class="hljs-symbol">:</span> string
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">RouteTarget</span> <span class="hljs-symbol">=</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-comment">/// A tool&#39;s `working_directory` argument: blank names no directory.</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-keyword">let</span> ofArgument (workingDirectory<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">RouteTarget</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> workingDirectory <span class="hljs-keyword">with</span>
<a id="L31"></a><span class="ln">  31</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteTarget</span>.<span class="hljs-title">ActiveSession</span>
<a id="L32"></a><span class="ln">  32</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteTarget</span>.<span class="hljs-title">InDirectory</span> workingDirectory
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// For the callers that still carry the optional directory (`resolveSessionId` takes one).</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">let</span> ofOption (workingDirectory<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">RouteTarget</span> <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>        <span class="hljs-keyword">match</span> workingDirectory <span class="hljs-keyword">with</span>
<a id="L37"></a><span class="ln">  37</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> directory <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteTarget</span>.<span class="hljs-title">InDirectory</span> directory
<a id="L38"></a><span class="ln">  38</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteTarget</span>.<span class="hljs-title">ActiveSession</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-keyword">let</span> toOption (target<span class="hljs-symbol">:</span> <span class="hljs-title">RouteTarget</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>        <span class="hljs-keyword">match</span> target <span class="hljs-keyword">with</span>
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteTarget</span>.<span class="hljs-title">InDirectory</span> directory <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> directory
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteTarget</span>.<span class="hljs-title">ActiveSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-comment">/// Sessions whose registered WorkingDirectory matches `workingDir` exactly.</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// Public because a McpTools caller outside the deep-match helpers uses it.</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">let</span> sessionsMatchingWorkingDir (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> normalizePath workingDir
<a id="L49"></a><span class="ln">  49</span>      sessions
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> normalizePath s.<span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> target)
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// Parent segment of a path, tolerant of either separator style (tests and</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// some callers use Windows-style paths regardless of host OS).</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parentSegment (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-keyword">match</span> path.<span class="hljs-title">LastIndexOfAny</span>([<span class="hljs-symbol">|</span> &#39;\\&#39;; &#39;<span class="hljs-symbol">/</span>&#39; <span class="hljs-symbol">|</span>]) <span class="hljs-keyword">with</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|</span> i <span class="hljs-keyword">when</span> i <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(path.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, i))
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// Pure: true when some directory between `root` (exclusive) and `target`</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">/// (inclusive) carries its OWN checkout marker — `target` sits inside a</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">/// NESTED checkout (a git worktree under `root`, e.g.</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// `.claude/worktrees/agent-x`), so it is a routing boundary, not part of</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// `root`&#39;s session even though the path is textually nested under it.</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// `hasCheckoutMarker` is injected so this stays pure/testable without disk</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// I/O — mirrors SageFs.FileWatcher.isInNestedCheckout&#39;s semantics</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// (root&#39;s own marker never counts) but is kept independent since Mcp.fs</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// does not depend on FileWatcher.</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">let</span> crossesCheckoutBoundaryWith (hasCheckoutMarker<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (<span class="hljs-title">DirPath</span> root) (<span class="hljs-title">DirPath</span> target) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-keyword">let</span> rootNorm <span class="hljs-symbol">=</span> normalizePath root
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> walk (dirOpt<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">=</span>
<a id="L71"></a><span class="ln">  71</span>        <span class="hljs-keyword">match</span> dirOpt <span class="hljs-keyword">with</span>
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L74"></a><span class="ln">  74</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(normalizePath dir, rootNorm, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L75"></a><span class="ln">  75</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L76"></a><span class="ln">  76</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L77"></a><span class="ln">  77</span>            <span class="hljs-keyword">match</span> hasCheckoutMarker dir <span class="hljs-keyword">with</span>
<a id="L78"></a><span class="ln">  78</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L79"></a><span class="ln">  79</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> walk (parentSegment dir)
<a id="L80"></a><span class="ln">  80</span>      walk (<span class="hljs-title">Some</span> target)
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// WHY — agents call tools with the directory they are WORKING IN, which is</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// often a subdirectory of the registered session root (e.g. repo\tests while</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// the session is rooted at repo). Exact-only matching turned that into</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// &quot;No sessions match&quot; while list_sessions showed the session plainly present;</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// status and list disagreed and only an explicit switch_session recovered</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// (friction report 2026-08). Because — matching falls back to sessions whose</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// registered directory is a path-boundary ancestor of the requested one, so a</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// request from inside a session&#39;s tree routes to that session instead of vanishing.</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// EXCEPT across a checkout boundary (sagefs-multiagent-vision.md &#167;3.2,</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// Phase 0 item 3): a request from `.claude/worktrees/x` under a session</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// rooted at the main checkout must NOT silently route to that session —</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">/// the worktree is a DIFFERENT checkout even though the path is nested.</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-keyword">let</span> sessionsMatchingWorkingDirDeepWith
<a id="L95"></a><span class="ln">  95</span>      (hasCheckoutMarker<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool)
<a id="L96"></a><span class="ln">  96</span>      (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L97"></a><span class="ln">  97</span>      (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> normalizePath workingDir
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-keyword">match</span> sessionsMatchingWorkingDir sessions workingDir <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-keyword">let</span> isPathAncestorOf (ancestor<span class="hljs-symbol">:</span> string) (candidate<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L102"></a><span class="ln"> 102</span>          candidate.<span class="hljs-title">StartsWith</span>(ancestor <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\\&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L103"></a><span class="ln"> 103</span>          <span class="hljs-symbol">||</span> candidate.<span class="hljs-title">StartsWith</span>(ancestor <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;/&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L104"></a><span class="ln"> 104</span>        sessions
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L106"></a><span class="ln"> 106</span>          <span class="hljs-keyword">let</span> baseDir <span class="hljs-symbol">=</span> normalizePath s.<span class="hljs-title">WorkingDirectory</span>
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> baseDir)
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-symbol">&amp;&amp;</span> isPathAncestorOf baseDir target
<a id="L109"></a><span class="ln"> 109</span>          <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (crossesCheckoutBoundaryWith hasCheckoutMarker (<span class="hljs-title">DirPath</span> baseDir) (<span class="hljs-title">DirPath</span> target)))
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-symbol">|</span> matched <span class="hljs-symbol">-&gt;</span> matched
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-keyword">let</span> sessionsMatchingWorkingDirDeep (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L113"></a><span class="ln"> 113</span>      sessionsMatchingWorkingDirDeepWith <span class="hljs-title">Checkout</span>.hasCheckoutMarker sessions workingDir
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// Honest failure: when working-directory routing finds nothing, say what DOES</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// exist so the agent can reconcile the disagreement without a second tool call.</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-keyword">let</span> formatExistingSessionsHint (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-keyword">match</span> sessions <span class="hljs-keyword">with</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;(none running)&quot;</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L121"></a><span class="ln"> 121</span>        sessions
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L123"></a><span class="ln"> 123</span>          sprintf <span class="hljs-string">&quot;%s (%s, dir: %s)&quot;</span>
<a id="L124"></a><span class="ln"> 124</span>            (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>)
<a id="L125"></a><span class="ln"> 125</span>            (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label s.<span class="hljs-title">Status</span>)
<a id="L126"></a><span class="ln"> 126</span>            s.<span class="hljs-title">WorkingDirectory</span>)
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;; &quot;</span>
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// The OPENING words of the two reasons that mean &quot;no session exists for</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// this request&quot; — as opposed to a session that exists but cannot take</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// work yet (warming up, faulted, ambiguous).</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">///</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-comment">/// WHY the openers and not the whole sentence: the tail of these messages</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// names the tools that can create a session, and that tail has already</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// changed once (2026-10-06: &quot;Use create_session&quot; became &quot;Use</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// get_available_projects, then create_project_session, ...&quot;). A client that</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// matched the old tail silently stopped recognising &quot;no session&quot; — the</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// Jupyter kernel could no longer create one, and every test that fed the</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">/// OLD wording still passed. The opener states the situation; the tail only</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">/// suggests a fix.</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">///</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// The openers live here, next to the messages they belong to, so the</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// daemon&#39;s wording and the clients that read it cannot drift apart.</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> noSessionAnywhereOpener <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;No active session.&quot;</span>
<a id="L145"></a><span class="ln"> 145</span>  
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-keyword">let</span> noSessionMatchesWorkingDirectoryOpener <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;No sessions match workingDirectory&quot;</span>
<a id="L147"></a><span class="ln"> 147</span>  
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// Does this reason mean &quot;there is no session to route this to&quot;, so a</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// client MAY create one? A reason about a session that EXISTS but is</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// warming up, faulted or ambiguous says so with its own explicit &quot;Do NOT</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// create&quot; guidance, and that exclusion wins: a warming-up session must</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// never be mistaken for &quot;create a new one&quot;.</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">///</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// WHY the opener is MATCHED rather than required at the start: the same</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// reason reaches a client in two shapes — the RAW one</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// (`errorDetails.fields.reason`, which is the DU&#39;s own field) and the</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// DESCRIBED one (the flat `error` field, which `SageFsError.describe`</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// has already prefixed with &quot;Session not reachable: &quot;). A client that</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// reads only the described shape would see the opener in the middle of</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-comment">/// the string, so the opener is looked for anywhere in it.</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> reasonMeansNoSessionExists (reason<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">let</span> saysNoSession <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>        reason.<span class="hljs-title">Contains</span>(noSessionAnywhereOpener, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">||</span> reason.<span class="hljs-title">Contains</span>(noSessionMatchesWorkingDirectoryOpener, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L165"></a><span class="ln"> 165</span>      saysNoSession <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (reason.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;Do NOT create&quot;</span>))
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-comment">/// Find a session whose WorkingDirectory matches the given path.</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-comment">/// Convenience helper only — authoritative callers must detect ambiguity</span>
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-comment">/// before selecting a single session.</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-keyword">let</span> resolveSessionByWorkingDir (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> option <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>      sessionsMatchingWorkingDir sessions workingDir
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> formatSessionRoutingChoice (session<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span>) <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>      sprintf <span class="hljs-string">&quot;  %s  %s  %s&quot;</span>
<a id="L176"></a><span class="ln"> 176</span>        (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value session.<span class="hljs-title">Id</span>)
<a id="L177"></a><span class="ln"> 177</span>        (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label session.<span class="hljs-title">Status</span>)
<a id="L178"></a><span class="ln"> 178</span>        session.<span class="hljs-title">WorkingDirectory</span>
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-comment">/// Public because McpTools&#39; resolveSessionId formats this ambiguity error.</span>
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-keyword">let</span> formatWorkingDirectoryAmbiguity (prefix<span class="hljs-symbol">:</span> string) (<span class="hljs-title">DirPath</span> workingDir) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) <span class="hljs-symbol">=</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-keyword">let</span> matches <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>        sessions
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map formatSessionRoutingChoice
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>      sprintf <span class="hljs-string">&quot;%s &#39;%s&#39;.\n\nUse switch_session to select one before calling other tools, or pass sessionId explicitly on every call.\n\nMatching sessions:\n%s&quot;</span>
<a id="L187"></a><span class="ln"> 187</span>        prefix workingDir matches
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// Why a session can&#39;t take work. Carried on FaultedSession so every tool</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// that refuses a faulted session can say WHY. Before this, get_fsi_status</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// and every other tool said &quot;Session is faulted. Run reset...&quot; and the real</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// reason (&quot;Not all DLLs are found ...&quot;) only showed up in /api/sessions.</span>
<a id="L193"></a><span class="ln"> 193</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">FaultCause</span> <span class="hljs-symbol">=</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-comment">/// What the daemon recorded when the session faulted.</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Recorded</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-comment">/// Faulted, but whatever faulted it didn&#39;t say why.</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoReasonRecorded</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Stopped</span>
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">FaultCause</span> <span class="hljs-symbol">=</span>
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-keyword">let</span> ofStatus (status<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">FaultCause</span> <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">FaultReason</span>.<span class="hljs-title">Reported</span> reason) <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> reason) <span class="hljs-symbol">-&gt;</span>
<a id="L205"></a><span class="ln"> 205</span>          <span class="hljs-title">FaultCause</span>.<span class="hljs-title">Recorded</span> reason
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-comment">// A start that ran out of patience on every attempt: the whole explanation, not &quot;no reason recorded&quot;.</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">FaultReason</span>.<span class="hljs-title">StartTimedOut</span> failure) <span class="hljs-symbol">-&gt;</span>
<a id="L208"></a><span class="ln"> 208</span>          <span class="hljs-title">FaultCause</span>.<span class="hljs-title">Recorded</span> (<span class="hljs-title">StartEscalation</span>.describe failure)
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FaultCause</span>.<span class="hljs-title">Stopped</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-comment">// default policy: this is only called for a status that&#39;s already been</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-comment">// classified as faulted-or-stopped; anything else has no reason to give.</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FaultCause</span>.<span class="hljs-title">NoReasonRecorded</span>
<a id="L213"></a><span class="ln"> 213</span>  
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-comment">/// The reason, in words an agent can act on.</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-keyword">let</span> describe <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L216"></a><span class="ln"> 216</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultCause</span>.<span class="hljs-title">Recorded</span> reason <span class="hljs-symbol">-&gt;</span> reason
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultCause</span>.<span class="hljs-title">NoReasonRecorded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;No reason was recorded for this fault. The daemon log has the details.&quot;</span>
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultCause</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The session was stopped.&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>  
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// Convert a resolved session ID string to SessionId for SessionOps calls.</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// Pre-condition: sid came from resolveSessionId or session lookup (already valid format).</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-comment">/// Moved here from Mcp.fs to keep that file under its line budget.</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">let</span> toSessionId (sid<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate sid <span class="hljs-keyword">with</span>
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> id <span class="hljs-symbol">-&gt;</span> id
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Invalid resolved session ID &#39;%s&#39;: %s&quot;</span> sid e
<a id="L227"></a><span class="ln"> 227</span>  
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// Typed outcome of resolving which session a tool call should target.</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">/// Guidance text is a pure function of this union: a session that exists in</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-comment">/// the registry is never reported as gone. `Gone` is produced only when the</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-comment">/// session is genuinely absent (never created, or explicitly stopped).</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-comment">///</span>
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">/// Moved here from Mcp.fs, with its two pure companions below, for the reason</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-comment">/// this file&#39;s own header gives: no `McpContext`, no IO, and Mcp.fs sits at</span>
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">/// its line budget where every line it does not carry is headroom for a fix.</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionResolution</span> <span class="hljs-symbol">=</span>
<a id="L237"></a><span class="ln"> 237</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Routable</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L238"></a><span class="ln"> 238</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WarmingUp</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> status<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unroutable</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> status<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FaultedSession</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> cause<span class="hljs-symbol">:</span> <span class="hljs-title">FaultCause</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-comment">/// The caller supplied an explicit `sessionId` that is not one. `given` is</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-comment">/// the argument as it arrived: the shape this refusal exists for is an</span>
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-comment">/// error message copied back into the argument, and quoting it is the only</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-comment">/// way the caller can see what was actually sent. `reason` is</span>
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-comment">/// `SessionId.validate`&#39;s own words.</span>
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidSessionId</span> <span class="hljs-keyword">of</span> given<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string
<a id="L247"></a><span class="ln"> 247</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gone</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L248"></a><span class="ln"> 248</span>  
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-comment">/// The session id an explicit `sessionId` argument names, or the refusal to</span>
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-comment">/// send back. `SessionId.validate` is the only judge of the format; this</span>
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-comment">/// keeps its Error from being thrown away at the routing boundary, where an</span>
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-comment">/// argument that was not an id used to reach `toSessionId` and become an</span>
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// exception the MCP layer could only render as &quot;tool call threw&quot;.</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-keyword">let</span> classifyExplicitSessionId (given<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>, <span class="hljs-title">SessionResolution</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate given <span class="hljs-keyword">with</span>
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> id <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> id
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">InvalidSessionId</span> (given, reason))
<a id="L258"></a><span class="ln"> 258</span>  
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-comment">/// Pure classification: decide the resolution from registry knowledge.</span>
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-comment">/// INVARIANT: `Gone` is produced only when the session is absent from the</span>
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-comment">/// registry; an existing session is always Routable, WarmingUp, Unroutable,</span>
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-comment">/// or FaultedSession — never Gone.</span>
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-keyword">let</span> classifySessionAvailability
<a id="L264"></a><span class="ln"> 264</span>      (info<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> option)
<a id="L265"></a><span class="ln"> 265</span>      (proxyAvailable<span class="hljs-symbol">:</span> bool)
<a id="L266"></a><span class="ln"> 266</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">SessionResolution</span> <span class="hljs-symbol">=</span>
<a id="L267"></a><span class="ln"> 267</span>      <span class="hljs-keyword">match</span> info <span class="hljs-keyword">with</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">when</span> proxyAvailable <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Routable</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value i.<span class="hljs-title">Id</span>)
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-symbol">-&gt;</span>
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-keyword">match</span> i.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L271"></a><span class="ln"> 271</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> _
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L273"></a><span class="ln"> 273</span>          <span class="hljs-title">WarmingUp</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value i.<span class="hljs-title">Id</span>, i.<span class="hljs-title">Status</span>)
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span>
<a id="L276"></a><span class="ln"> 276</span>          <span class="hljs-title">FaultedSession</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value i.<span class="hljs-title">Id</span>, <span class="hljs-title">FaultCause</span>.ofStatus i.<span class="hljs-title">Status</span>)
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L278"></a><span class="ln"> 278</span>          <span class="hljs-title">Unroutable</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value i.<span class="hljs-title">Id</span>, i.<span class="hljs-title">Status</span>)
<a id="L279"></a><span class="ln"> 279</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-title">Gone</span> <span class="hljs-string">&quot;Session is no longer running. Use get_available_projects, then create_project_session, create_solution_session, or create_bare_session to start a new one.&quot;</span>
<a id="L281"></a><span class="ln"> 281</span>  
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// Pure guidance: the agent-facing message for a resolution.</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">/// INVARIANT: &quot;create_session&quot; and &quot;no longer running&quot; appear only in the</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-comment">/// Gone case — an existing session is never presented as missing.</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-keyword">let</span> formatSessionResolution <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L286"></a><span class="ln"> 286</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Routable</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L287"></a><span class="ln"> 287</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WarmingUp</span> (sid, status) <span class="hljs-symbol">-&gt;</span>
<a id="L288"></a><span class="ln"> 288</span>        sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; is still warming up (%s). Warmup takes seconds on a small project and minutes on a large repo, and get_session_status reports its progress. Call get_session_status with wait_seconds=60 to wait for readiness; do not sleep or poll. Do NOT create a new session — it will compete for resources and make warmup slower.&quot;</span> sid (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label status)
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unroutable</span> (sid, <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span> (_, crash)) <span class="hljs-symbol">-&gt;</span>
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-comment">// The worker is alive; its FSI host is gone. &quot;May be mid-restart&quot; would have the agent</span>
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-comment">// wait on a session that will never come back, while health already carries the real</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-comment">// recovery. Use the crash record&#39;s own words so the two surfaces cannot disagree.</span>
<a id="L293"></a><span class="ln"> 293</span>        sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; exists but its FSI host died. %s %s&quot;</span> sid (<span class="hljs-title">HostCrash</span>.describe crash) <span class="hljs-title">HostCrash</span>.recovery
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unroutable</span> (sid, status) <span class="hljs-symbol">-&gt;</span>
<a id="L295"></a><span class="ln"> 295</span>        sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; exists (status: %s) but its worker is not routable yet — it may be mid-restart. Check get_session_status or list_sessions and re-check shortly. Do NOT create a duplicate session.&quot;</span> sid (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label status)
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FaultedSession</span> (sid, cause) <span class="hljs-symbol">-&gt;</span>
<a id="L297"></a><span class="ln"> 297</span>        sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; is faulted. Why: %s\nRun reset_fsi_session or hard_reset_fsi_session to recover.&quot;</span> sid (<span class="hljs-title">FaultCause</span>.describe cause)
<a id="L298"></a><span class="ln"> 298</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidSessionId</span> (_, reason) <span class="hljs-symbol">-&gt;</span>
<a id="L299"></a><span class="ln"> 299</span>        sprintf <span class="hljs-string">&quot;The sessionId argument is not a session ID (%s). A session ID is 8 lowercase hex characters, for example &#39;03b4e1a2&#39;; call list_sessions to get one, or leave sessionId out to use the session bound to this connection.&quot;</span> reason
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gone</span> msg <span class="hljs-symbol">-&gt;</span> msg
<a id="L301"></a><span class="ln"> 301</span>  
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-comment">/// The session a tool call may use, or the typed refusal it answers with. The reason says what the session</span>
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-comment">/// is doing; the next step comes from `SageFsError.suggestedAction`, so it is said once. A warming session is `SessionRestarting` (its next step is to wait), a faulted one is a</span>
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-comment">/// worker the agent has to reset, and a session that is gone keeps the routing text, which already</span>
<a id="L305"></a><span class="ln"> 305</span>    <span class="hljs-comment">/// names the tools that create one.</span>
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-keyword">let</span> routed (resolution<span class="hljs-symbol">:</span> <span class="hljs-title">SessionResolution</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L307"></a><span class="ln"> 307</span>      <span class="hljs-keyword">match</span> resolution <span class="hljs-keyword">with</span>
<a id="L308"></a><span class="ln"> 308</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Routable</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> sid
<a id="L309"></a><span class="ln"> 309</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WarmingUp</span> (sid, status) <span class="hljs-symbol">-&gt;</span>
<a id="L310"></a><span class="ln"> 310</span>        <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionRestarting</span>(sid, sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; is still warming up (%s).&quot;</span> sid (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label status)))
<a id="L311"></a><span class="ln"> 311</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unroutable</span> (sid, status) <span class="hljs-symbol">-&gt;</span>
<a id="L312"></a><span class="ln"> 312</span>        <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionNotRoutable</span> (sprintf <span class="hljs-string">&quot;session &#39;%s&#39; exists (status: %s) but its worker is not routable yet, which usually means it is mid-restart.&quot;</span> sid (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label status)))
<a id="L313"></a><span class="ln"> 313</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FaultedSession</span> (sid, cause) <span class="hljs-symbol">-&gt;</span>
<a id="L314"></a><span class="ln"> 314</span>        <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">WorkerCommunicationFailed</span>(sid, sprintf <span class="hljs-string">&quot;the session is faulted. Why: %s&quot;</span> (<span class="hljs-title">FaultCause</span>.describe cause)))
<a id="L315"></a><span class="ln"> 315</span>      <span class="hljs-comment">// A caller-side argument error, not a session state: the resolution&#39;s own</span>
<a id="L316"></a><span class="ln"> 316</span>      <span class="hljs-comment">// guidance is the whole answer (&quot;not a session ID, here is the shape&quot;).</span>
<a id="L317"></a><span class="ln"> 317</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidSessionId</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L318"></a><span class="ln"> 318</span>        <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionNotRoutable</span> (formatSessionResolution resolution))
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gone</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionNotRoutable</span> msg)
<a id="L320"></a><span class="ln"> 320</span>  
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-comment">/// The typed refusal a routing outcome stands for, for callers that record friction</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-comment">/// rather than render guidance. `Gone` answers `None`: only the caller knows how many</span>
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-comment">/// sessions match its working directory, and that lookup is the IO the missing-session</span>
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-comment">/// split needs.</span>
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-keyword">let</span> routingErrorOf (resolution<span class="hljs-symbol">:</span> <span class="hljs-title">SessionResolution</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsError</span> option <span class="hljs-symbol">=</span>
<a id="L326"></a><span class="ln"> 326</span>      <span class="hljs-keyword">match</span> resolution <span class="hljs-keyword">with</span>
<a id="L327"></a><span class="ln"> 327</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Routable</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L328"></a><span class="ln"> 328</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WarmingUp</span> (sid, status) <span class="hljs-symbol">-&gt;</span>
<a id="L329"></a><span class="ln"> 329</span>        <span class="hljs-title">Some</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionNotRoutable</span> (sprintf <span class="hljs-string">&quot;session &#39;%s&#39; is warming up (%s)&quot;</span> sid (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label status)))
<a id="L330"></a><span class="ln"> 330</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unroutable</span> (sid, status) <span class="hljs-symbol">-&gt;</span>
<a id="L331"></a><span class="ln"> 331</span>        <span class="hljs-title">Some</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionNotRoutable</span> (sprintf <span class="hljs-string">&quot;session &#39;%s&#39; is not yet routable (%s)&quot;</span> sid (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.label status)))
<a id="L332"></a><span class="ln"> 332</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FaultedSession</span> (sid, cause) <span class="hljs-symbol">-&gt;</span>
<a id="L333"></a><span class="ln"> 333</span>        <span class="hljs-title">Some</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">WorkerCommunicationFailed</span> (sid, sprintf <span class="hljs-string">&quot;session is faulted: %s&quot;</span> (<span class="hljs-title">FaultCause</span>.describe cause)))
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-comment">// The caller&#39;s argument is wrong, not the registry, and the resolution already</span>
<a id="L335"></a><span class="ln"> 335</span>      <span class="hljs-comment">// carries the whole answer: what was sent, and what an id looks like.</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidSessionId</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">SessionNotRoutable</span> (formatSessionResolution resolution))
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gone</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L338"></a><span class="ln"> 338</span>  
</pre></body></html>