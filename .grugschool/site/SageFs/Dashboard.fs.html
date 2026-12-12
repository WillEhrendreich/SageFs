<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/Dashboard.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/Dashboard.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// ═══════════════════════════════════════════════════════════════════════════════</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// IMMEDIATE-MODE HTML — THE TAO OF DATASTAR</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// ═══════════════════════════════════════════════════════════════════════════════</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// This dashboard follows the &quot;Tao of Datastar&quot; philosophy:</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">///   https://data-star.dev/essays/tao_of_datastar</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// CORE PRINCIPLE: The server renders the ENTIRE page from state on every push.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// One morph. One &lt;div id=&quot;main&quot;&gt;. Datastar diffs the DOM.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// Think of it as &quot;immediate mode&quot; rendering for HTML — just like a game engine</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// redraws every frame from state, we re-render every dashboard element from the</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// current Elm model on every state change. The server is the source of truth.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// The client is a thin display layer.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// WHY THIS MATTERS:</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// - No stale fragments: every push is the complete, consistent view</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// - No element-targeting bugs: we don&#39;t guess which elements changed</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// - No Datastar PatchElementsNoTargetsFound errors (we bypass element patches)</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// - Trivially correct: if the render function is right, the UI is right</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// - Version, theme, session status, output — ALL update in one atomic morph</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// WHAT THIS MEANS IN PRACTICE:</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// - renderMainContent: composes ALL dynamic content into &lt;div id=&quot;main&quot;&gt;</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// - pushState: calls renderMainContent once, sends one SSE morph</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// - renderShell: provides only the static HTML skeleton (head, scripts, CSS)</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///   plus an empty &lt;div id=&quot;main&quot;&gt;&lt;/div&gt; placeholder and the SSE data-init</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// - ALL state flows through the single SSE morph — never add per-element patches</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// DO NOT DIVERGE FROM THIS PATTERN. There is no reason to. If you think you</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// need per-element patches, you are wrong. Re-read the Tao of Datastar essay.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// ═══════════════════════════════════════════════════════════════════════════════</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">Dashboard</span>
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Routing</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">StarFederation</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">FSharp</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">AspNetCore</span>.<span class="hljs-title">Http</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Affordances</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardPanelContext</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardTypes</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardFragments</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardRequests</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">CohortInspector</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionSqlite</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardSinks</span>
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">FalcoResponse</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Response</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// p50/p99 of the eval-to-pixel latency chain (vision &#167;3.4, &#167;7.4), read from</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// the shared tracker for every snapshot build — cheap (a lock + a sort of</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// at most 256 floats) and rendered in the statusline.</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-keyword">let</span> evalToPixelPercentiles () <span class="hljs-symbol">:</span> float option <span class="hljs-symbol">*</span> float option <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-title">EvalLatencyTrace</span>.percentiles (<span class="hljs-title">EvalLatencyTrace</span>.shared.<span class="hljs-title">Snapshot</span>())
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// Dashboard CSS — loaded from embedded resource at startup.</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// Served via GET /dashboard/dashboard.css with proper caching.</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">let</span> dashboardCss <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">let</span> asm <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>()
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> asm.<span class="hljs-title">GetManifestResourceStream</span>(<span class="hljs-string">&quot;SageFs.dashboard.css&quot;</span>)
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(stream)
<a id="L71"></a><span class="ln">  71</span>    reader.<span class="hljs-title">ReadToEnd</span>()
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// The SHA-256 (uppercase hex) of the pinned Datastar bundle bytes below. This</span>
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// is the ENFORCED pin: DatastarBundleIntegrityTests hashes the embedded</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// resource and fails the build if it drifts from this value, so the served</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// bytes can never silently diverge from the reviewed bundle. Upgrading</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// Datastar means replacing datastar.js AND updating this constant in one</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// reviewed change — exactly &quot;a separate, testable change.&quot;</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-keyword">let</span> datastarBundleSha256 <span class="hljs-symbol">=</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-string">&quot;5D6B7794A50A83D82DA962AEC5E382F5AE83AC7AFBC751F903F7A9C6BD433C65&quot;</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// Pinned Datastar client bundle — loaded from the embedded resource and</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// served by the daemon at /dashboard/datastar.js. WHY pinned + self-hosted:</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// the dashboard previously fetched starfederation/datastar@develop from a</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// CDN at runtime — a moving, unversioned branch (supply-chain + XSS</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// surface, and a version skew breaks every open dashboard tab). The bytes</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// below are the exact @develop bundle the dashboard was built against,</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">/// frozen in-repo; its integrity is pinned by `datastarBundleSha256` above.</span>
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-keyword">let</span> datastarBundle <span class="hljs-symbol">=</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> asm <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>()
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> asm.<span class="hljs-title">GetManifestResourceStream</span>(<span class="hljs-string">&quot;SageFs.datastar.js&quot;</span>)
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(stream)
<a id="L93"></a><span class="ln">  93</span>    reader.<span class="hljs-title">ReadToEnd</span>()
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// JetBrains Mono (SIL OFL 1.1 — the license text ships alongside and is</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// served at /dashboard/fonts/JetBrainsMono-OFL.txt), self-hosted from</span>
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-comment">/// embedded resources and served by the daemon at /dashboard/fonts/&lt;file&gt;.</span>
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// WHY: the shell loaded the face from fonts.googleapis.com — the last external</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// request a localhost tool made (offline it degraded silently, and every</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// dashboard open leaked a request to a third party). Only the weights the</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-comment">/// dashboard CSS uses (400/500/600/700) ship, taken from the official</span>
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-comment">/// JetBrains/JetBrainsMono v2.304 release.</span>
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-keyword">let</span> dashboardFonts <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, byte array<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> asm <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>()
<a id="L105"></a><span class="ln"> 105</span>    [ <span class="hljs-string">&quot;JetBrainsMono-Regular.woff2&quot;</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-string">&quot;JetBrainsMono-Medium.woff2&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-string">&quot;JetBrainsMono-SemiBold.woff2&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-string">&quot;JetBrainsMono-Bold.woff2&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-string">&quot;JetBrainsMono-OFL.txt&quot;</span> ]
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> file <span class="hljs-symbol">-&gt;</span>
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-keyword">match</span> asm.<span class="hljs-title">GetManifestResourceStream</span>(<span class="hljs-string">&quot;SageFs.fonts.&quot;</span> <span class="hljs-symbol">+</span> file) <span class="hljs-keyword">with</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Embedded dashboard font resource missing: %s&quot;</span> file
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> stream <span class="hljs-symbol">-&gt;</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> stream
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-keyword">use</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L116"></a><span class="ln"> 116</span>        stream.<span class="hljs-title">CopyTo</span> bytes
<a id="L117"></a><span class="ln"> 117</span>        file, bytes.<span class="hljs-title">ToArray</span>())
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// @font-face for every embedded weight — font-display: swap, so text renders</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// immediately in a fallback face and never blocks on the font — plus the full</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// system monospace fallback stack.</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-keyword">let</span> fontFaceCss <span class="hljs-symbol">=</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-keyword">let</span> faces <span class="hljs-symbol">=</span>
<a id="L125"></a><span class="ln"> 125</span>      [ <span class="hljs-number">400</span>, <span class="hljs-string">&quot;Regular&quot;</span>; <span class="hljs-number">500</span>, <span class="hljs-string">&quot;Medium&quot;</span>; <span class="hljs-number">600</span>, <span class="hljs-string">&quot;SemiBold&quot;</span>; <span class="hljs-number">700</span>, <span class="hljs-string">&quot;Bold&quot;</span> ]
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (weight, style) <span class="hljs-symbol">-&gt;</span>
<a id="L127"></a><span class="ln"> 127</span>        sprintf <span class="hljs-string">&quot;@font-face{font-family:&#39;JetBrains Mono&#39;;font-style:normal;font-weight:%d;font-display:swap;src:url(&#39;/dashboard/fonts/JetBrainsMono-%s.woff2&#39;) format(&#39;woff2&#39;)}&quot;</span> weight style)
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>    faces <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;body{font-family:&#39;JetBrains Mono&#39;,&#39;Fira Code&#39;,&#39;Cascadia Code&#39;,&#39;Cascadia Mono&#39;,&#39;SF Mono&#39;,Menlo,Monaco,Consolas,&#39;Liberation Mono&#39;,&#39;DejaVu Sans Mono&#39;,ui-monospace,monospace}&quot;</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> bindingSnapshotFromEntries
<a id="L132"></a><span class="ln"> 132</span>    (bindings<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingInfo</span> array)
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingScopeSnapshot</span> option <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">match</span> bindings.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-keyword">let</span> bindingList <span class="hljs-symbol">=</span> bindings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-title">Some</span>
<a id="L139"></a><span class="ln"> 139</span>        { <span class="hljs-title">Bindings</span> <span class="hljs-symbol">=</span> bindingList
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-title">ActiveBindings</span> <span class="hljs-symbol">=</span> bindingList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> binding <span class="hljs-symbol">-&gt;</span> binding.<span class="hljs-title">Name</span>, binding) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-title">ShadowedBindings</span> <span class="hljs-symbol">=</span> [] }
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-keyword">let</span> resolveBindingsPanelSnapshot
<a id="L144"></a><span class="ln"> 144</span>    (sharedSnapshot<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingScopeSnapshot</span> option)
<a id="L145"></a><span class="ln"> 145</span>    (sessionBindings<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingInfo</span> array)
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingScopeSnapshot</span> option <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-keyword">let</span> sessionSnapshot <span class="hljs-symbol">=</span> bindingSnapshotFromEntries sessionBindings
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-keyword">match</span> sharedSnapshot, sessionSnapshot <span class="hljs-keyword">with</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> scope, <span class="hljs-title">Some</span> fallback <span class="hljs-keyword">when</span> scope.<span class="hljs-title">ActiveBindings</span>.<span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> fallback
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> scope, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> scope
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, fallback <span class="hljs-symbol">-&gt;</span> fallback
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// Render keyboard shortcut help as an HTML fragment.</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">// Inline script blocks — named functions for testability and readability.</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">// Each returns an XmlNode (Elem.script) for embedding in the shell &lt;head&gt;/&lt;body&gt;.</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L159"></a><span class="ln"> 159</span>  
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// Completion insertion utility — called from server-rendered dropdown items.</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// Inserts text at cursor position, replacing the partial word being typed.</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-keyword">let</span> completionInsertScript () <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-title">Elem</span>.script [] [ <span class="hljs-title">Text</span>.raw (sprintf <span class="hljs-string">&quot;&quot;&quot;</span>
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-string">    window._insertComp = function(text, reqPos) {</span>
<a id="L165"></a><span class="ln"> 165</span>  <span class="hljs-string">      var ta = document.getElementById(&#39;%s&#39;);</span>
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-string">      if (!ta) return;</span>
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-string">      var pos = ta.selectionStart;</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-string">      var before = ta.value.substring(0, pos);</span>
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-string">      var wordStart = before.search(/[a-zA-Z0-9_]*$/);</span>
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-string">      ta.value = ta.value.substring(0, wordStart) + text + ta.value.substring(pos);</span>
<a id="L171"></a><span class="ln"> 171</span>  <span class="hljs-string">      ta.selectionStart = ta.selectionEnd = wordStart + text.length;</span>
<a id="L172"></a><span class="ln"> 172</span>  <span class="hljs-string">      ta.dispatchEvent(new Event(&#39;input&#39;));</span>
<a id="L173"></a><span class="ln"> 173</span>  <span class="hljs-string">      document.getElementById(&#39;%s&#39;).style.display = &#39;none&#39;;</span>
<a id="L174"></a><span class="ln"> 174</span>  <span class="hljs-string">      ta.focus();</span>
<a id="L175"></a><span class="ln"> 175</span>  <span class="hljs-string">    };</span>
<a id="L176"></a><span class="ln"> 176</span>  <span class="hljs-string">  &quot;&quot;&quot;</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalTextarea</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">CompletionDropdown</span>) ]
<a id="L177"></a><span class="ln"> 177</span>  
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-comment">/// The Evaluate popover takes focus when it opens, so a keystroke after the button (or key `e`) is already in the box.</span>
<a id="L179"></a><span class="ln"> 179</span>  <span class="hljs-keyword">let</span> evaluatePopoverFocusScript () <span class="hljs-symbol">=</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-title">Elem</span>.script [] [ <span class="hljs-title">Text</span>.raw (sprintf <span class="hljs-string">&quot;&quot;&quot;</span>
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-string">    document.addEventListener(&#39;toggle&#39;, function(e) {</span>
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-string">      if (e.target.id !== &#39;%s&#39; || !e.target.open) return;</span>
<a id="L183"></a><span class="ln"> 183</span>  <span class="hljs-string">      var box = document.getElementById(&#39;%s&#39;);</span>
<a id="L184"></a><span class="ln"> 184</span>  <span class="hljs-string">      if (box) box.focus();</span>
<a id="L185"></a><span class="ln"> 185</span>  <span class="hljs-string">    }, true);</span>
<a id="L186"></a><span class="ln"> 186</span>  <span class="hljs-string">  &quot;&quot;&quot;</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvaluateSection</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalTextarea</span>) ]
<a id="L187"></a><span class="ln"> 187</span>  
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-comment">/// Every key the dashboard binds, as data: the script below is built from it</span>
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-comment">/// and the help table is meant to be read from it.</span>
<a id="L190"></a><span class="ln"> 190</span>  <span class="hljs-comment">///</span>
<a id="L191"></a><span class="ln"> 191</span>  <span class="hljs-comment">/// `x`, `Delete` and `X` used to stop sessions with no confirmation, on a</span>
<a id="L192"></a><span class="ln"> 192</span>  <span class="hljs-comment">/// daemon-wide selection the page never draws, and they fired from a</span>
<a id="L193"></a><span class="ln"> 193</span>  <span class="hljs-comment">/// `&lt;select&gt;`&#39;s type-ahead as well. They now act on the session THIS tab</span>
<a id="L194"></a><span class="ln"> 194</span>  <span class="hljs-comment">/// views, ask first, and are ignored in anything the viewer types or chooses in.</span>
<a id="L195"></a><span class="ln"> 195</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">KeyBindings</span> <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Confirmation</span> <span class="hljs-symbol">=</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoPrompt</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-comment">/// Asked with the browser&#39;s confirm(); `{sid}` is the session in view.</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AskFirst</span> <span class="hljs-keyword">of</span> prompt<span class="hljs-symbol">:</span> string
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Effect</span> <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-comment">/// Moves the daemon-wide session cursor (every client shares it).</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MoveSelection</span> <span class="hljs-keyword">of</span> editorAction<span class="hljs-symbol">:</span> string
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SelectCurrent</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SelectIndex</span>
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NewSession</span>
<a id="L209"></a><span class="ln"> 209</span>      <span class="hljs-comment">/// Stops the session this tab is viewing, through that card&#39;s own Stop button.</span>
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopViewing</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-comment">/// Stops every session but the one this tab is viewing.</span>
<a id="L212"></a><span class="ln"> 212</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopOthers</span>
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-comment">/// Handled by another script on the page; listed so the help is complete.</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClientOnly</span>
<a id="L215"></a><span class="ln"> 215</span>  
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Binding</span> <span class="hljs-symbol">=</span>
<a id="L217"></a><span class="ln"> 217</span>      { <span class="hljs-comment">/// The `KeyboardEvent.key` values (or, for ClientOnly, the chord) it answers to.</span>
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-title">Keys</span><span class="hljs-symbol">:</span> string list
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-comment">/// How it is written in the help table.</span>
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-title">Shown</span><span class="hljs-symbol">:</span> string
<a id="L221"></a><span class="ln"> 221</span>        <span class="hljs-title">Help</span><span class="hljs-symbol">:</span> string
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-title">Effect</span><span class="hljs-symbol">:</span> <span class="hljs-title">Effect</span>
<a id="L223"></a><span class="ln"> 223</span>        <span class="hljs-title">Confirm</span><span class="hljs-symbol">:</span> <span class="hljs-title">Confirmation</span> }
<a id="L224"></a><span class="ln"> 224</span>  
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-comment">/// A keystroke aimed at one of these is the viewer typing or choosing, never a command.</span>
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-keyword">let</span> textEntryTags <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;input&quot;</span>; <span class="hljs-string">&quot;textarea&quot;</span>; <span class="hljs-string">&quot;select&quot;</span> ]
<a id="L227"></a><span class="ln"> 227</span>  
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> binding keys shown help effect confirm <span class="hljs-symbol">=</span>
<a id="L229"></a><span class="ln"> 229</span>      { <span class="hljs-title">Keys</span> <span class="hljs-symbol">=</span> keys; <span class="hljs-title">Shown</span> <span class="hljs-symbol">=</span> shown; <span class="hljs-title">Help</span> <span class="hljs-symbol">=</span> help; <span class="hljs-title">Effect</span> <span class="hljs-symbol">=</span> effect; <span class="hljs-title">Confirm</span> <span class="hljs-symbol">=</span> confirm }
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">Binding</span> list <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>      [ binding [ <span class="hljs-string">&quot;j&quot;</span>; <span class="hljs-string">&quot;ArrowDown&quot;</span> ] <span class="hljs-string">&quot;j / Down&quot;</span> <span class="hljs-string">&quot;Move the session cursor down (shared by every client)&quot;</span> (<span class="hljs-title">Effect</span>.<span class="hljs-title">MoveSelection</span> <span class="hljs-string">&quot;sessionNavDown&quot;</span>) <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L233"></a><span class="ln"> 233</span>        binding [ <span class="hljs-string">&quot;k&quot;</span>; <span class="hljs-string">&quot;ArrowUp&quot;</span> ] <span class="hljs-string">&quot;k / Up&quot;</span> <span class="hljs-string">&quot;Move the session cursor up (shared by every client)&quot;</span> (<span class="hljs-title">Effect</span>.<span class="hljs-title">MoveSelection</span> <span class="hljs-string">&quot;sessionNavUp&quot;</span>) <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L234"></a><span class="ln"> 234</span>        binding [ <span class="hljs-string">&quot;Enter&quot;</span> ] <span class="hljs-string">&quot;Enter&quot;</span> <span class="hljs-string">&quot;Select the session under the cursor&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">SelectCurrent</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L235"></a><span class="ln"> 235</span>        binding [ <span class="hljs-string">&quot;1&quot;</span>; <span class="hljs-string">&quot;2&quot;</span>; <span class="hljs-string">&quot;3&quot;</span>; <span class="hljs-string">&quot;4&quot;</span>; <span class="hljs-string">&quot;5&quot;</span>; <span class="hljs-string">&quot;6&quot;</span>; <span class="hljs-string">&quot;7&quot;</span>; <span class="hljs-string">&quot;8&quot;</span>; <span class="hljs-string">&quot;9&quot;</span> ] <span class="hljs-string">&quot;1 to 9&quot;</span> <span class="hljs-string">&quot;Put the session cursor on that session&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">SelectIndex</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L236"></a><span class="ln"> 236</span>        binding [ <span class="hljs-string">&quot;n&quot;</span> ] <span class="hljs-string">&quot;n&quot;</span> <span class="hljs-string">&quot;Create a session&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">NewSession</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L237"></a><span class="ln"> 237</span>        binding [ <span class="hljs-string">&quot;x&quot;</span>; <span class="hljs-string">&quot;Delete&quot;</span> ] <span class="hljs-string">&quot;x / Delete&quot;</span> <span class="hljs-string">&quot;Stop the session this tab is viewing (asks first)&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">StopViewing</span>
<a id="L238"></a><span class="ln"> 238</span>          (<span class="hljs-title">Confirmation</span>.<span class="hljs-title">AskFirst</span> <span class="hljs-string">&quot;Stop session {sid}? Its REPL bindings are lost.&quot;</span>)
<a id="L239"></a><span class="ln"> 239</span>        binding [ <span class="hljs-string">&quot;X&quot;</span> ] <span class="hljs-string">&quot;X&quot;</span> <span class="hljs-string">&quot;Stop every session except the one this tab is viewing (asks first)&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">StopOthers</span>
<a id="L240"></a><span class="ln"> 240</span>          (<span class="hljs-title">Confirmation</span>.<span class="hljs-title">AskFirst</span> <span class="hljs-string">&quot;Stop every session except {sid}? Their REPL bindings are lost.&quot;</span>)
<a id="L241"></a><span class="ln"> 241</span>        binding [ <span class="hljs-title">EvaluatePopover</span>.<span class="hljs-title">OpenKey</span> ] <span class="hljs-title">EvaluatePopover</span>.<span class="hljs-title">OpenKey</span> <span class="hljs-string">&quot;Open Evaluate (a quick check; Esc closes it)&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L242"></a><span class="ln"> 242</span>        binding [ <span class="hljs-string">&quot;Escape&quot;</span> ] <span class="hljs-string">&quot;Esc&quot;</span> <span class="hljs-string">&quot;Close the Evaluate popover&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L243"></a><span class="ln"> 243</span>        binding [ <span class="hljs-string">&quot;Alt+Enter&quot;</span> ] <span class="hljs-string">&quot;Alt+Enter&quot;</span> <span class="hljs-string">&quot;Evaluate code&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L244"></a><span class="ln"> 244</span>        binding [ <span class="hljs-string">&quot;Tab&quot;</span> ] <span class="hljs-string">&quot;Tab&quot;</span> <span class="hljs-string">&quot;Insert 2 spaces (in the editor)&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L245"></a><span class="ln"> 245</span>        binding [ <span class="hljs-string">&quot;Ctrl+L&quot;</span> ] <span class="hljs-string">&quot;Ctrl+L&quot;</span> <span class="hljs-string">&quot;Clear output&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L246"></a><span class="ln"> 246</span>        binding [ <span class="hljs-string">&quot;Ctrl+Tab&quot;</span> ] <span class="hljs-string">&quot;Ctrl+Tab&quot;</span> <span class="hljs-string">&quot;Cycle to the next session (Shift reverses)&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span>
<a id="L247"></a><span class="ln"> 247</span>        binding [ <span class="hljs-string">&quot;Ctrl+=&quot;</span>; <span class="hljs-string">&quot;Ctrl+-&quot;</span> ] <span class="hljs-string">&quot;Ctrl+= / Ctrl+-&quot;</span> <span class="hljs-string">&quot;Larger / smaller text&quot;</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span> ]
<a id="L248"></a><span class="ln"> 248</span>  
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-comment">/// The card of the session this tab is viewing, and the buttons on the page</span>
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-comment">/// that stop sessions (the page&#39;s own, so the click takes the same path).</span>
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-keyword">let</span> viewingCardSelector <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;[data-testid=\&quot;session-card\&quot;][aria-current=\&quot;true\&quot;]&quot;</span>
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-keyword">let</span> stopButtonSelector <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;button[aria-label^=\&quot;Stop —\&quot;]&quot;</span>
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-keyword">let</span> stopOthersButtonSelector <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;button[aria-label^=\&quot;Stop Others\&quot;]&quot;</span>
<a id="L254"></a><span class="ln"> 254</span>  
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-keyword">let</span> jsString (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-string">&quot;\&quot;&quot;</span> <span class="hljs-symbol">+</span> s.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\\&quot;</span>, <span class="hljs-string">&quot;\\\\&quot;</span>).<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\&quot;&quot;</span>, <span class="hljs-string">&quot;\\\&quot;&quot;</span>) <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\&quot;&quot;</span>
<a id="L257"></a><span class="ln"> 257</span>  
<a id="L258"></a><span class="ln"> 258</span>    <span class="hljs-keyword">let</span> textEntryTagsJson <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L259"></a><span class="ln"> 259</span>      textEntryTags <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map jsString <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;,&quot;</span> <span class="hljs-symbol">|&gt;</span> sprintf <span class="hljs-string">&quot;[%s]&quot;</span>
<a id="L260"></a><span class="ln"> 260</span>  
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-comment">/// `{&quot;j&quot;:[&quot;m&quot;,&quot;sessionNavDown&quot;,&quot;&quot;], ...}`: key to (kind, argument, prompt).</span>
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-keyword">let</span> tableJson <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L263"></a><span class="ln"> 263</span>      all
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-keyword">let</span> prompt <span class="hljs-symbol">=</span>
<a id="L266"></a><span class="ln"> 266</span>          <span class="hljs-keyword">match</span> b.<span class="hljs-title">Confirm</span> <span class="hljs-keyword">with</span>
<a id="L267"></a><span class="ln"> 267</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">NoPrompt</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L268"></a><span class="ln"> 268</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Confirmation</span>.<span class="hljs-title">AskFirst</span> p <span class="hljs-symbol">-&gt;</span> p
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-keyword">let</span> kind, arg <span class="hljs-symbol">=</span>
<a id="L270"></a><span class="ln"> 270</span>          <span class="hljs-keyword">match</span> b.<span class="hljs-title">Effect</span> <span class="hljs-keyword">with</span>
<a id="L271"></a><span class="ln"> 271</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">MoveSelection</span> action <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;m&quot;</span>, action
<a id="L272"></a><span class="ln"> 272</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">SelectCurrent</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L273"></a><span class="ln"> 273</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">SelectIndex</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;i&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L274"></a><span class="ln"> 274</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">NewSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;n&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L275"></a><span class="ln"> 275</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">StopViewing</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;x&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L276"></a><span class="ln"> 276</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">StopOthers</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;o&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L277"></a><span class="ln"> 277</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ClientOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-keyword">match</span> kind <span class="hljs-keyword">with</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> b.<span class="hljs-title">Keys</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> key <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s:[%s,%s,%s]&quot;</span> (jsString key) (jsString kind) (jsString arg) (jsString prompt)))
<a id="L281"></a><span class="ln"> 281</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;,&quot;</span>
<a id="L282"></a><span class="ln"> 282</span>      <span class="hljs-symbol">|&gt;</span> sprintf <span class="hljs-string">&quot;{%s}&quot;</span>
<a id="L283"></a><span class="ln"> 283</span>  
<a id="L284"></a><span class="ln"> 284</span>  <span class="hljs-comment">/// Keyboard shortcuts, font-size adjustment, session navigation, sidebar resize.</span>
<a id="L285"></a><span class="ln"> 285</span>  <span class="hljs-comment">///</span>
<a id="L286"></a><span class="ln"> 286</span>  <span class="hljs-comment">/// How the handler reads (the script carries no comments: every inline byte</span>
<a id="L287"></a><span class="ln"> 287</span>  <span class="hljs-comment">/// is counted against the shell&#39;s JS budget):</span>
<a id="L288"></a><span class="ln"> 288</span>  <span class="hljs-comment">/// - `typing` is the viewer typing or choosing in an element (see</span>
<a id="L289"></a><span class="ln"> 289</span>  <span class="hljs-comment">///   `KeyBindings.textEntryTags`), so the keystroke is theirs, not a command.</span>
<a id="L290"></a><span class="ln"> 290</span>  <span class="hljs-comment">///   Keys with Ctrl, Alt or Meta held are never session commands either.</span>
<a id="L291"></a><span class="ln"> 291</span>  <span class="hljs-comment">/// - Escape closes the Evaluate popover; the box&#39;s own handler claims an</span>
<a id="L292"></a><span class="ln"> 292</span>  <span class="hljs-comment">///   Escape that only dismisses its completion list.</span>
<a id="L293"></a><span class="ln"> 293</span>  <span class="hljs-comment">/// - Key `e` opens the Evaluate popover, which takes focus when it opens.</span>
<a id="L294"></a><span class="ln"> 294</span>  <span class="hljs-comment">/// - Enter on a focused button, link or summary is that control&#39;s own</span>
<a id="L295"></a><span class="ln"> 295</span>  <span class="hljs-comment">///   activation (the unseen-eval pill, every panel button), never session select.</span>
<a id="L296"></a><span class="ln"> 296</span>  <span class="hljs-comment">/// - Stopping acts on the session THIS tab views and asks first; it clicks that</span>
<a id="L297"></a><span class="ln"> 297</span>  <span class="hljs-comment">///   card&#39;s own Stop button (or the Stop Others button), so it takes the same</span>
<a id="L298"></a><span class="ln"> 298</span>  <span class="hljs-comment">///   path as a click.</span>
<a id="L299"></a><span class="ln"> 299</span>  <span class="hljs-keyword">let</span> keyboardHandlerScript () <span class="hljs-symbol">=</span>
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-title">Elem</span>.script [] [ <span class="hljs-title">Text</span>.raw (sprintf <span class="hljs-string">&quot;&quot;&quot;</span>
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-string">    (function() {</span>
<a id="L302"></a><span class="ln"> 302</span>  <span class="hljs-string">      function d(a,v){var b=v?{action:a,value:v}:{action:a};fetch(&#39;/api/dispatch&#39;,{method:&#39;POST&#39;,headers:{&#39;Content-Type&#39;:&#39;application/json&#39;},body:JSON.stringify(b)});}</span>
<a id="L303"></a><span class="ln"> 303</span>  <span class="hljs-string">      var BINDINGS=%s,TEXT=%s,CARD=%s,STOP=%s,OTHERS=%s;</span>
<a id="L304"></a><span class="ln"> 304</span>  <span class="hljs-string">      function typing(t){return !!t&amp;&amp;(TEXT.indexOf((t.tagName||&#39;&#39;).toLowerCase())&gt;=0||t.isContentEditable===true);}</span>
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-string">      var sizes=[62.5,75,87.5,93.75,100,112.5,125,150],idx=3;</span>
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-string">      document.addEventListener(&#39;keydown&#39;,function(e){</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-string">        if(e.ctrlKey&amp;&amp;(e.key===&#39;=&#39;||e.key===&#39;+&#39;)){e.preventDefault();idx=Math.min(sizes.length-1,idx+1);document.documentElement.style.setProperty(&#39;--font-size&#39;,sizes[idx]+&#39;%%&#39;);}</span>
<a id="L308"></a><span class="ln"> 308</span>  <span class="hljs-string">        if(e.ctrlKey&amp;&amp;e.key===&#39;-&#39;){e.preventDefault();idx=Math.max(0,idx-1);document.documentElement.style.setProperty(&#39;--font-size&#39;,sizes[idx]+&#39;%%&#39;);}</span>
<a id="L309"></a><span class="ln"> 309</span>  <span class="hljs-string">        if(e.ctrlKey&amp;&amp;e.key===&#39;Tab&#39;){e.preventDefault();d(e.shiftKey?&#39;sessionCyclePrev&#39;:&#39;sessionCycleNext&#39;);return;}</span>
<a id="L310"></a><span class="ln"> 310</span>  <span class="hljs-string">        if(e.key===&#39;Escape&#39;){var pop=document.getElementById(&#39;%s&#39;);if(pop&amp;&amp;pop.open){pop.open=false;return;}}</span>
<a id="L311"></a><span class="ln"> 311</span>  <span class="hljs-string">        if(typing(e.target)||e.ctrlKey||e.metaKey||e.altKey)return;</span>
<a id="L312"></a><span class="ln"> 312</span>  <span class="hljs-string">        var tag=(e.target.tagName||&#39;&#39;).toLowerCase();</span>
<a id="L313"></a><span class="ln"> 313</span>  <span class="hljs-string">        if(e.key===&#39;%s&#39;){var ev=document.getElementById(&#39;%s&#39;);if(ev){e.preventDefault();ev.open=true;return;}}</span>
<a id="L314"></a><span class="ln"> 314</span>  <span class="hljs-string">        var b=Object.prototype.hasOwnProperty.call(BINDINGS,e.key)?BINDINGS[e.key]:null;</span>
<a id="L315"></a><span class="ln"> 315</span>  <span class="hljs-string">        if(!b)return;</span>
<a id="L316"></a><span class="ln"> 316</span>  <span class="hljs-string">        var k=b[0];</span>
<a id="L317"></a><span class="ln"> 317</span>  <span class="hljs-string">        if(k===&#39;s&#39;&amp;&amp;(tag===&#39;button&#39;||tag===&#39;a&#39;||tag===&#39;summary&#39;))return;</span>
<a id="L318"></a><span class="ln"> 318</span>  <span class="hljs-string">        e.preventDefault();</span>
<a id="L319"></a><span class="ln"> 319</span>  <span class="hljs-string">        if(k===&#39;m&#39;){d(b[1]);return;}</span>
<a id="L320"></a><span class="ln"> 320</span>  <span class="hljs-string">        if(k===&#39;s&#39;){d(&#39;sessionSelect&#39;);return;}</span>
<a id="L321"></a><span class="ln"> 321</span>  <span class="hljs-string">        if(k===&#39;i&#39;){d(&#39;sessionSetIndex&#39;,String(parseInt(e.key)-1));return;}</span>
<a id="L322"></a><span class="ln"> 322</span>  <span class="hljs-string">        if(k===&#39;n&#39;){fetch(&#39;/dashboard/session/create&#39;,{method:&#39;POST&#39;});return;}</span>
<a id="L323"></a><span class="ln"> 323</span>  <span class="hljs-string">        var card=document.querySelector(CARD),sid=card?card.getAttribute(&#39;data-session-id&#39;):&#39;&#39;;</span>
<a id="L324"></a><span class="ln"> 324</span>  <span class="hljs-string">        if(!sid)return;</span>
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-string">        if(!confirm(b[2].replace(&#39;{sid}&#39;,sid)))return;</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-string">        var btn=k===&#39;x&#39;?card.querySelector(STOP):document.querySelector(OTHERS);</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-string">        if(btn)btn.click();</span>
<a id="L328"></a><span class="ln"> 328</span>  <span class="hljs-string">      });</span>
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-string">      var h=document.getElementById(&#39;%s&#39;),s=document.getElementById(&#39;%s&#39;);</span>
<a id="L330"></a><span class="ln"> 330</span>  <span class="hljs-string">      if(h&amp;&amp;s){</span>
<a id="L331"></a><span class="ln"> 331</span>  <span class="hljs-string">        var K=&#39;sagefs.sidebarWidth&#39;;</span>
<a id="L332"></a><span class="ln"> 332</span>  <span class="hljs-string">        function setW(w){document.documentElement.style.setProperty(&#39;--sidebar-width&#39;,w+&#39;px&#39;);}</span>
<a id="L333"></a><span class="ln"> 333</span>  <span class="hljs-string">        try{var v=localStorage.getItem(K);if(v){var n=parseInt(v,10);if(n&gt;=200&amp;&amp;n&lt;=600)setW(n);}}catch(e){}</span>
<a id="L334"></a><span class="ln"> 334</span>  <span class="hljs-string">        var dragging=false,raf=null,pending=0;</span>
<a id="L335"></a><span class="ln"> 335</span>  <span class="hljs-string">        h.addEventListener(&#39;mousedown&#39;,function(e){dragging=true;e.preventDefault();});</span>
<a id="L336"></a><span class="ln"> 336</span>  <span class="hljs-string">        document.addEventListener(&#39;mousemove&#39;,function(e){</span>
<a id="L337"></a><span class="ln"> 337</span>  <span class="hljs-string">          if(!dragging)return;</span>
<a id="L338"></a><span class="ln"> 338</span>  <span class="hljs-string">          pending=Math.max(200,Math.min(600,window.innerWidth-e.clientX));</span>
<a id="L339"></a><span class="ln"> 339</span>  <span class="hljs-string">          if(!raf)raf=requestAnimationFrame(function(){setW(pending);raf=null;});</span>
<a id="L340"></a><span class="ln"> 340</span>  <span class="hljs-string">        });</span>
<a id="L341"></a><span class="ln"> 341</span>  <span class="hljs-string">        document.addEventListener(&#39;mouseup&#39;,function(){</span>
<a id="L342"></a><span class="ln"> 342</span>  <span class="hljs-string">          if(dragging){dragging=false;</span>
<a id="L343"></a><span class="ln"> 343</span>  <span class="hljs-string">            try{localStorage.setItem(K,document.documentElement.style.getPropertyValue(&#39;--sidebar-width&#39;).replace(&#39;px&#39;,&#39;&#39;).trim());}catch(e){}</span>
<a id="L344"></a><span class="ln"> 344</span>  <span class="hljs-string">          }</span>
<a id="L345"></a><span class="ln"> 345</span>  <span class="hljs-string">        });</span>
<a id="L346"></a><span class="ln"> 346</span>  <span class="hljs-string">      }</span>
<a id="L347"></a><span class="ln"> 347</span>  <span class="hljs-string">    })();</span>
<a id="L348"></a><span class="ln"> 348</span>  <span class="hljs-string">  &quot;&quot;&quot;</span> <span class="hljs-title">KeyBindings</span>.tableJson <span class="hljs-title">KeyBindings</span>.textEntryTagsJson (<span class="hljs-title">KeyBindings</span>.jsString <span class="hljs-title">KeyBindings</span>.viewingCardSelector) (<span class="hljs-title">KeyBindings</span>.jsString <span class="hljs-title">KeyBindings</span>.stopButtonSelector) (<span class="hljs-title">KeyBindings</span>.jsString <span class="hljs-title">KeyBindings</span>.stopOthersButtonSelector) <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvaluateSection</span> <span class="hljs-title">EvaluatePopover</span>.<span class="hljs-title">OpenKey</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvaluateSection</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">SidebarResize</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">Sidebar</span>) ]
<a id="L349"></a><span class="ln"> 349</span>  
<a id="L350"></a><span class="ln"> 350</span>  <span class="hljs-comment">/// Render the dashboard HTML shell with pre-rendered initial content.</span>
<a id="L351"></a><span class="ln"> 351</span>  <span class="hljs-comment">/// Providing initialContent eliminates the loading-screen flash — the browser</span>
<a id="L352"></a><span class="ln"> 352</span>  <span class="hljs-comment">/// receives a complete first paint without needing an SSE round-trip first.</span>
<a id="L353"></a><span class="ln"> 353</span>  <span class="hljs-comment">/// `clientId` identifies THIS page&#39;s SSE stream so the backend can retarget</span>
<a id="L354"></a><span class="ln"> 354</span>  <span class="hljs-comment">/// it when the viewing-session signal changes; `initialSessionId` is the</span>
<a id="L355"></a><span class="ln"> 355</span>  <span class="hljs-comment">/// server-side default for the signal (first available session, or empty for</span>
<a id="L356"></a><span class="ln"> 356</span>  <span class="hljs-comment">/// the picker). There is NO session query parameter anywhere — the dashboard</span>
<a id="L357"></a><span class="ln"> 357</span>  <span class="hljs-comment">/// is driven entirely by the `viewingSessionId` signal synced with the backend.</span>
<a id="L358"></a><span class="ln"> 358</span>  <span class="hljs-keyword">let</span> renderShellOf (shell<span class="hljs-symbol">:</span> <span class="hljs-title">ShellInputs</span>) <span class="hljs-symbol">=</span>
<a id="L359"></a><span class="ln"> 359</span>    <span class="hljs-keyword">let</span> version, clientId, initialSessionId, defaultWorkingDir, initialContent, notice <span class="hljs-symbol">=</span>
<a id="L360"></a><span class="ln"> 360</span>      shell.<span class="hljs-title">ShellVersion</span>, shell.<span class="hljs-title">ShellClientId</span>, shell.<span class="hljs-title">ShellInitialSessionId</span>, shell.<span class="hljs-title">ShellDefaultWorkingDir</span>, shell.<span class="hljs-title">ShellContent</span>, shell.<span class="hljs-title">ShellNotice</span>
<a id="L361"></a><span class="ln"> 361</span>    <span class="hljs-title">Elem</span>.html [ <span class="hljs-title">Attr</span>.lang <span class="hljs-string">&quot;en&quot;</span> ] [
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-title">Elem</span>.head [] [
<a id="L363"></a><span class="ln"> 363</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> pageHeadMetas
<a id="L364"></a><span class="ln"> 364</span>        <span class="hljs-title">Elem</span>.title [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;SageFs Dashboard&quot;</span> ]
<a id="L365"></a><span class="ln"> 365</span>        <span class="hljs-comment">// Inline λ favicon (base64 SVG data URI), the header&#39;s own mark, and</span>
<a id="L366"></a><span class="ln"> 366</span>        <span class="hljs-comment">// makes no external request, so the browser tab stops 404-ing on</span>
<a id="L367"></a><span class="ln"> 367</span>        <span class="hljs-comment">// /favicon.ico (roast UX-8). base64 (not raw SVG) so attribute encoding</span>
<a id="L368"></a><span class="ln"> 368</span>        <span class="hljs-comment">// can&#39;t mangle the data URI.</span>
<a id="L369"></a><span class="ln"> 369</span>        <span class="hljs-title">Elem</span>.link [ <span class="hljs-title">Attr</span>.rel <span class="hljs-string">&quot;icon&quot;</span>; <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;image/svg+xml&quot;</span>; <span class="hljs-title">Attr</span>.href <span class="hljs-string">&quot;data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAxMDAgMTAwIj48dGV4dCB5PSIuODVlbSIgZm9udC1zaXplPSI5MCIgZm9udC1mYW1pbHk9InNhbnMtc2VyaWYiIGZpbGw9IiM3YWEyZjciPs67PC90ZXh0Pjwvc3ZnPg==&quot;</span> ]
<a id="L370"></a><span class="ln"> 370</span>        <span class="hljs-comment">// Self-hosted pinned Datastar bundle (see `datastarBundle`) — never</span>
<a id="L371"></a><span class="ln"> 371</span>        <span class="hljs-comment">// fetch a moving CDN branch at runtime.</span>
<a id="L372"></a><span class="ln"> 372</span>        <span class="hljs-title">Elem</span>.script [ <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;module&quot;</span>; <span class="hljs-title">Attr</span>.src <span class="hljs-string">&quot;/dashboard/datastar.js&quot;</span> ] []
<a id="L373"></a><span class="ln"> 373</span>        <span class="hljs-title">Elem</span>.link [ <span class="hljs-title">Attr</span>.rel <span class="hljs-string">&quot;stylesheet&quot;</span>; <span class="hljs-title">Attr</span>.href <span class="hljs-string">&quot;/dashboard/dashboard.css&quot;</span> ]
<a id="L374"></a><span class="ln"> 374</span>        <span class="hljs-comment">// Self-hosted JetBrains Mono (see `dashboardFonts`) — after the</span>
<a id="L375"></a><span class="ln"> 375</span>        <span class="hljs-comment">// stylesheet so its full fallback stack wins; the dashboard makes no</span>
<a id="L376"></a><span class="ln"> 376</span>        <span class="hljs-comment">// external network requests.</span>
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-title">Elem</span>.style [] [ <span class="hljs-title">Text</span>.raw fontFaceCss ]
<a id="L378"></a><span class="ln"> 378</span>      ]
<a id="L379"></a><span class="ln"> 379</span>      <span class="hljs-comment">// The ceiling goes on BODY, not on the signals div beside it: that div and #main are siblings,</span>
<a id="L380"></a><span class="ln"> 380</span>      <span class="hljs-comment">// so a custom property set there never reaches .live-dock and the drag would silently do nothing</span>
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-comment">// (measured: rootDiv read 198px while the dock still resolved min(30vh, 18rem)). Body is the</span>
<a id="L382"></a><span class="ln"> 382</span>      <span class="hljs-comment">// common ancestor of both.</span>
<a id="L383"></a><span class="ln"> 383</span>      <span class="hljs-title">Elem</span>.body [ <span class="hljs-title">Ds</span>.safariStreamingFix; <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;data-connected&quot;</span> <span class="hljs-string">&quot;true&quot;</span>; <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;style&quot;</span>, sprintf <span class="hljs-string">&quot;&#39;--dock-max-height:&#39; + $%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeight</span>) ] [
<a id="L384"></a><span class="ln"> 384</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Ds</span>.onInit (<span class="hljs-title">DashboardConnection</span>.streamGet (sprintf <span class="hljs-string">&quot;/dashboard/stream/%s&quot;</span> (<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> clientId))); <span class="hljs-title">Ds</span>.onInit (sprintf <span class="hljs-string">&quot;try{var v=localStorage.getItem(&#39;sagefs.dockHeight&#39;);if(v)$%s=v}catch(e){}&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeight</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeight</span> (<span class="hljs-title">UserText</span>.ofString <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeightDefault</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">DockResizing</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.onInit (sprintf <span class="hljs-string">&quot;try{var v=localStorage.getItem(&#39;sagefs.paneLayout&#39;);if(v)$%s=v}catch(e){}&quot;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneLayoutSignal</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneLayoutSignal</span> (<span class="hljs-title">UserText</span>.ofString <span class="hljs-string">&quot;stacked&quot;</span>); <span class="hljs-title">Ds</span>.onInit (sprintf <span class="hljs-string">&quot;try{var v=localStorage.getItem(&#39;sagefs.paneSplit&#39;);if(v)$%s=v}catch(e){}&quot;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneSplit</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneSplit</span> (<span class="hljs-title">UserText</span>.ofString <span class="hljs-string">&quot;13rem&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneResizing</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">HelpVisible</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SidebarOpen</span>, <span class="hljs-literal">true</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">Connected</span>, <span class="hljs-literal">true</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span> (<span class="hljs-title">UserText</span>.ofString initialSessionId); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">ClientId</span> (<span class="hljs-title">UserText</span>.ofString clientId); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">Code</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">NewSessionDir</span> (<span class="hljs-title">UserText</span>.ofString defaultWorkingDir); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">ManualProjects</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">Theme</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">CursorPos</span>, <span class="hljs-string">&quot;0&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">TestFilter</span>, <span class="hljs-string">&quot;all&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">BindingsPanelOpen</span>, <span class="hljs-literal">true</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionEndpoint</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionToken</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionEdits</span>, <span class="hljs-string">&quot;{}&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionSending</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">AlarmBannerOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FailureNarrativesOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FilmstripOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">DiagnosticsOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">EvaluateSectionOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">PerfStatsOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">NewSessionOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">NewSessionNames</span>.<span class="hljs-title">TargetSignal</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">TargetKind</span>.key <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">TargetKind</span>.<span class="hljs-title">LoadProjects</span>)); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">NewSessionNames</span>.<span class="hljs-title">ProjectsSignal</span>, <span class="hljs-title">Array</span>.empty<span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>); <span class="hljs-title">Sink</span>.signal <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">NewSessionNames</span>.<span class="hljs-title">WorkflowSignal</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">WorkflowChoice</span>.key <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">WorkflowChoice</span>.defaultChoice));<span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">HotReloadFilesOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionPanelOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionHistoryOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextAssembliesOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextNamespacesOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextFailedOpensOpen</span>, <span class="hljs-literal">true</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextTimingOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextFilesOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">ShadowedBindingsOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">CohortPanelOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">HygienePanelOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">CohortMatrixTextOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">CohortTerritoryTextOpen</span>, <span class="hljs-literal">false</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">CohortViewingSeq</span>, <span class="hljs-string">&quot;&quot;</span>);
<a id="L385"></a><span class="ln"> 385</span>                  <span class="hljs-comment">// Chat-style output following (see `OutputFollow`). The browser&#39;s</span>
<a id="L386"></a><span class="ln"> 386</span>                  <span class="hljs-comment">// own state lives here, outside #main, so no morph resets it;</span>
<a id="L387"></a><span class="ln"> 387</span>                  <span class="hljs-comment">// the server&#39;s feed signals are seeded here too and then</span>
<a id="L388"></a><span class="ln"> 388</span>                  <span class="hljs-comment">// re-rendered onto #output-panel by every push.</span>
<a id="L389"></a><span class="ln"> 389</span>                  <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputPinned</span>, <span class="hljs-literal">true</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputSeenEvals</span>, <span class="hljs-number">0</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFollowSession</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputScrollTop</span>, <span class="hljs-number">0</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputScrollHeight</span>, <span class="hljs-number">0</span>);
<a id="L390"></a><span class="ln"> 390</span>                  <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFeedSession</span>, <span class="hljs-string">&quot;&quot;</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFeedEvals</span>, <span class="hljs-number">0</span>); <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFeedRev</span>, <span class="hljs-number">0</span>) ] []
<a id="L391"></a><span class="ln"> 391</span>        <span class="hljs-comment">// What the page believes about the daemon, and the two banners that say it. See `DashboardConnection`.</span>
<a id="L392"></a><span class="ln"> 392</span>        <span class="hljs-title">Elem</span>.div (<span class="hljs-title">DashboardConnection</span>.monitorAttributes version) []
<a id="L393"></a><span class="ln"> 393</span>        <span class="hljs-comment">// The browser&#39;s own clock, which every &quot;up 5m&quot; / &quot;last: 3m ago&quot; label counts against. Out here</span>
<a id="L394"></a><span class="ln"> 394</span>        <span class="hljs-comment">// so no morph of #main can reset it; the server renders only the moments (see `ElapsedClock`).</span>
<a id="L395"></a><span class="ln"> 395</span>        <span class="hljs-title">Elem</span>.div <span class="hljs-title">ElapsedClock</span>.attributes []
<a id="L396"></a><span class="ln"> 396</span>        <span class="hljs-title">DashboardConnection</span>.hardBanner ()
<a id="L397"></a><span class="ln"> 397</span>        <span class="hljs-title">DashboardConnection</span>.softBanner ()
<a id="L398"></a><span class="ln"> 398</span>        <span class="hljs-comment">// The dock&#39;s own signals (filter, pins, the pane pin), declared once out here so no morph can reset them.</span>
<a id="L399"></a><span class="ln"> 399</span>        <span class="hljs-title">Elem</span>.div <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">DockSignals</span>.initial []
<a id="L400"></a><span class="ln"> 400</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">Main</span> ] [ initialContent ]
<a id="L401"></a><span class="ln"> 401</span>        <span class="hljs-comment">// A notice for the first paint (`renderLanding` says why it fell back). Out here beside #main, so the stream&#39;s morph of</span>
<a id="L402"></a><span class="ln"> 402</span>        <span class="hljs-comment">// #main does not wipe it and the person can read it and dismiss it.</span>
<a id="L403"></a><span class="ln"> 403</span>        notice
<a id="L404"></a><span class="ln"> 404</span>        <span class="hljs-comment">// Polite announcement of unseen evals. Out here in the shell rather than</span>
<a id="L405"></a><span class="ln"> 405</span>        <span class="hljs-comment">// next to the pill, because a morph rewrites text inside #main and a</span>
<a id="L406"></a><span class="ln"> 406</span>        <span class="hljs-comment">// live region would re-announce on every push.</span>
<a id="L407"></a><span class="ln"> 407</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sr-only&quot;</span>; <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span>; <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-live&quot;</span> <span class="hljs-string">&quot;polite&quot;</span>; <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-atomic&quot;</span> <span class="hljs-string">&quot;true&quot;</span>; <span class="hljs-title">Ds</span>.text <span class="hljs-title">OutputFollow</span>.announceExpr ] []
<a id="L408"></a><span class="ln"> 408</span>        completionInsertScript ()
<a id="L409"></a><span class="ln"> 409</span>        evaluatePopoverFocusScript ()
<a id="L410"></a><span class="ln"> 410</span>        <span class="hljs-title">LiveBindingsDock</span>.flashScript ()
<a id="L411"></a><span class="ln"> 411</span>        keyboardHandlerScript ()
<a id="L412"></a><span class="ln"> 412</span>      ]
<a id="L413"></a><span class="ln"> 413</span>    ]
<a id="L414"></a><span class="ln"> 414</span>  
<a id="L415"></a><span class="ln"> 415</span>  <span class="hljs-comment">/// The shell with no notice.</span>
<a id="L416"></a><span class="ln"> 416</span>  <span class="hljs-keyword">let</span> renderShell (version<span class="hljs-symbol">:</span> string) (clientId<span class="hljs-symbol">:</span> string) (initialSessionId<span class="hljs-symbol">:</span> string) (defaultWorkingDir<span class="hljs-symbol">:</span> string) (initialContent<span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span>) <span class="hljs-symbol">=</span>
<a id="L417"></a><span class="ln"> 417</span>    renderShellOf
<a id="L418"></a><span class="ln"> 418</span>      { <span class="hljs-title">ShellVersion</span> <span class="hljs-symbol">=</span> version
<a id="L419"></a><span class="ln"> 419</span>        <span class="hljs-title">ShellClientId</span> <span class="hljs-symbol">=</span> clientId
<a id="L420"></a><span class="ln"> 420</span>        <span class="hljs-title">ShellInitialSessionId</span> <span class="hljs-symbol">=</span> initialSessionId
<a id="L421"></a><span class="ln"> 421</span>        <span class="hljs-title">ShellDefaultWorkingDir</span> <span class="hljs-symbol">=</span> defaultWorkingDir
<a id="L422"></a><span class="ln"> 422</span>        <span class="hljs-title">ShellContent</span> <span class="hljs-symbol">=</span> initialContent
<a id="L423"></a><span class="ln"> 423</span>        <span class="hljs-title">ShellNotice</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&quot;</span> }
<a id="L424"></a><span class="ln"> 424</span>  
<a id="L425"></a><span class="ln"> 425</span>  <span class="hljs-comment">/// Every session the sidebar lists, in registry order, as typed cards (never</span>
<a id="L426"></a><span class="ln"> 426</span>  <span class="hljs-comment">/// re-parsed from the TUI&#39;s text) with the per-session enrichments each card</span>
<a id="L427"></a><span class="ln"> 427</span>  <span class="hljs-comment">/// renders: tests, coverage, bindings, agent presence.</span>
<a id="L428"></a><span class="ln"> 428</span>  <span class="hljs-comment">///</span>
<a id="L429"></a><span class="ln"> 429</span>  <span class="hljs-comment">/// Takes the session list as a parameter (rather than fetching it) so a</span>
<a id="L430"></a><span class="ln"> 430</span>  <span class="hljs-comment">/// caller that already has a fresh list — the SSE push loop fetches one</span>
<a id="L431"></a><span class="ln"> 431</span>  <span class="hljs-comment">/// every tick to reconcile the viewed session — never pays for a second,</span>
<a id="L432"></a><span class="ln"> 432</span>  <span class="hljs-comment">/// redundant `GetAllSessions` read building the sidebar cards.</span>
<a id="L433"></a><span class="ln"> 433</span>  <span class="hljs-comment">///</span>
<a id="L434"></a><span class="ln"> 434</span>  <span class="hljs-comment">/// `viewedContext` carries the currently-viewed session&#39;s id and its</span>
<a id="L435"></a><span class="ln"> 435</span>  <span class="hljs-comment">/// already-fetched `WarmupContext` (when the caller has one in hand), reused</span>
<a id="L436"></a><span class="ln"> 436</span>  <span class="hljs-comment">/// to compute that ONE card&#39;s real `SessionHealth` verdict for free. Every</span>
<a id="L437"></a><span class="ln"> 437</span>  <span class="hljs-comment">/// other card classifies with `warmup = None` rather than pay a worker HTTP</span>
<a id="L438"></a><span class="ln"> 438</span>  <span class="hljs-comment">/// round trip per session per push — see `liveSessionCards`&#39;s doc comment.</span>
<a id="L439"></a><span class="ln"> 439</span>  <span class="hljs-comment">///</span>
<a id="L440"></a><span class="ln"> 440</span>  <span class="hljs-comment">/// `teardowns` is what the daemon is taking down at this moment (`TeardownRegistry`). Each listed session in it</span>
<a id="L441"></a><span class="ln"> 441</span>  <span class="hljs-comment">/// gets a card that says so, so the POST that asked for a stop and every stream push after it draw the same card.</span>
<a id="L442"></a><span class="ln"> 442</span>  <span class="hljs-comment">/// A session in `teardowns` that the list no longer carries has nothing to draw and is left out.</span>
<a id="L443"></a><span class="ln"> 443</span>  <span class="hljs-comment">/// Per-session workflow labels, built from the same SessionInfos as the cards.</span>
<a id="L444"></a><span class="ln"> 444</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> workflowLabelsOf (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L445"></a><span class="ln"> 445</span>    sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>, s.<span class="hljs-title">Workflow</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.label) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L446"></a><span class="ln"> 446</span>  
<a id="L447"></a><span class="ln"> 447</span>  <span class="hljs-keyword">let</span> buildSessionCardsFrom
<a id="L448"></a><span class="ln"> 448</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L449"></a><span class="ln"> 449</span>    (teardowns<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>, <span class="hljs-title">TeardownRegistry</span>.<span class="hljs-title">Teardown</span><span class="hljs-symbol">&gt;</span>)
<a id="L450"></a><span class="ln"> 450</span>    (viewedContext<span class="hljs-symbol">:</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">WarmupContext</span> option) option)
<a id="L451"></a><span class="ln"> 451</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L452"></a><span class="ln"> 452</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span> list <span class="hljs-symbol">=</span>
<a id="L453"></a><span class="ln"> 453</span>    <span class="hljs-keyword">let</span> warmupContextFor sid <span class="hljs-symbol">=</span>
<a id="L454"></a><span class="ln"> 454</span>      <span class="hljs-keyword">match</span> viewedContext <span class="hljs-keyword">with</span>
<a id="L455"></a><span class="ln"> 455</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (viewedId, ctx) <span class="hljs-keyword">when</span> viewedId <span class="hljs-symbol">=</span> sid <span class="hljs-symbol">-&gt;</span> ctx
<a id="L456"></a><span class="ln"> 456</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L457"></a><span class="ln"> 457</span>    <span class="hljs-comment">// The source is read for the viewed session (its warmup report is in hand) and for a session mid-rebuild (which answers</span>
<a id="L458"></a><span class="ln"> 458</span>    <span class="hljs-comment">// without reading the disk). Any other card says it was not read, rather than reading a worker per card per push.</span>
<a id="L459"></a><span class="ln"> 459</span>    <span class="hljs-keyword">let</span> sourceFor (card<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CardSource</span> <span class="hljs-symbol">=</span>
<a id="L460"></a><span class="ln"> 460</span>      <span class="hljs-keyword">match</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> card.<span class="hljs-title">Id</span>) <span class="hljs-keyword">with</span>
<a id="L461"></a><span class="ln"> 461</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">NotReadOnThisCard</span>
<a id="L462"></a><span class="ln"> 462</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> info <span class="hljs-symbol">-&gt;</span>
<a id="L463"></a><span class="ln"> 463</span>        <span class="hljs-keyword">match</span> viewedContext, info.<span class="hljs-title">Rebuild</span> <span class="hljs-keyword">with</span>
<a id="L464"></a><span class="ln"> 464</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (viewedId, _), _ <span class="hljs-keyword">when</span> viewedId <span class="hljs-symbol">=</span> card.<span class="hljs-title">Id</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">Read</span> (<span class="hljs-title">SourceStateProbe</span>.ofSession info (<span class="hljs-title">SourceStateProbe</span>.<span class="hljs-title">WarmupReading</span>.ofFetch (warmupContextFor card.<span class="hljs-title">Id</span>)))
<a id="L465"></a><span class="ln"> 465</span>        <span class="hljs-symbol">|</span> _, <span class="hljs-title">LastRebuild</span>.<span class="hljs-title">Latest</span> (<span class="hljs-title">RebuildOutcome</span>.<span class="hljs-title">InProgress</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">Read</span> (<span class="hljs-title">SourceStateProbe</span>.ofSession info <span class="hljs-title">SourceStateProbe</span>.<span class="hljs-title">WarmupReading</span>.<span class="hljs-title">NotReported</span>)
<a id="L466"></a><span class="ln"> 466</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">NotReadOnThisCard</span>
<a id="L467"></a><span class="ln"> 467</span>    liveSessionCards <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> q.<span class="hljs-title">GetStatusMsg</span> (q.<span class="hljs-title">GetSessionEvalCounts</span> ()) warmupContextFor sessions
<a id="L468"></a><span class="ln"> 468</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> card <span class="hljs-symbol">-&gt;</span>
<a id="L469"></a><span class="ln"> 469</span>      { card <span class="hljs-keyword">with</span>
<a id="L470"></a><span class="ln"> 470</span>          <span class="hljs-title">Teardown</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TeardownRegistry</span>.<span class="hljs-title">TeardownState</span>.ofLookup teardowns card.<span class="hljs-title">Id</span>
<a id="L471"></a><span class="ln"> 471</span>          <span class="hljs-title">Source</span> <span class="hljs-symbol">=</span> sourceFor card
<a id="L472"></a><span class="ln"> 472</span>          <span class="hljs-title">TestSummary</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionTestSummary</span> card.<span class="hljs-title">Id</span>
<a id="L473"></a><span class="ln"> 473</span>          <span class="hljs-title">CoverageSummary</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionCoverageSummary</span> card.<span class="hljs-title">Id</span>
<a id="L474"></a><span class="ln"> 474</span>          <span class="hljs-title">TestTreemapEntries</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionTestTreemap</span> card.<span class="hljs-title">Id</span>
<a id="L475"></a><span class="ln"> 475</span>          <span class="hljs-title">CoverageTreemap</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionCoverageTreemap</span> card.<span class="hljs-title">Id</span>
<a id="L476"></a><span class="ln"> 476</span>          <span class="hljs-title">BindingEntries</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionBindings</span> card.<span class="hljs-title">Id</span>
<a id="L477"></a><span class="ln"> 477</span>          <span class="hljs-title">AgentBadges</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionAgentBadges</span> card.<span class="hljs-title">Id</span>
<a id="L478"></a><span class="ln"> 478</span>          <span class="hljs-title">GuidanceCssClass</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionGuidanceCss</span> card.<span class="hljs-title">Id</span>
<a id="L479"></a><span class="ln"> 479</span>          <span class="hljs-title">SelfHostStaleness</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionSelfHostStaleness</span> card.<span class="hljs-title">Id</span> })
<a id="L480"></a><span class="ln"> 480</span>  
<a id="L481"></a><span class="ln"> 481</span>  <span class="hljs-comment">/// Standalone entry point for callers that do not already have a fresh</span>
<a id="L482"></a><span class="ln"> 482</span>  <span class="hljs-comment">/// session list in hand — fetches once, then delegates to `buildSessionCardsFrom`.</span>
<a id="L483"></a><span class="ln"> 483</span>  <span class="hljs-comment">/// No viewed session is known here, so every card classifies conservatively</span>
<a id="L484"></a><span class="ln"> 484</span>  <span class="hljs-comment">/// (`warmup = None`).</span>
<a id="L485"></a><span class="ln"> 485</span>  <span class="hljs-keyword">let</span> buildSessionCards (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ParsedSession</span> list<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L486"></a><span class="ln"> 486</span>    task {
<a id="L487"></a><span class="ln"> 487</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L488"></a><span class="ln"> 488</span>      <span class="hljs-keyword">return</span> buildSessionCardsFrom q (infra.<span class="hljs-title">Teardowns</span>.<span class="hljs-title">Current</span> ()) <span class="hljs-title">None</span> sessions
<a id="L489"></a><span class="ln"> 489</span>    }
<a id="L490"></a><span class="ln"> 490</span>  
<a id="L491"></a><span class="ln"> 491</span>  <span class="hljs-comment">/// What the viewed session&#39;s Ready is worth, from the viewed card: its own source reading (the push loop reads the viewed</span>
<a id="L492"></a><span class="ln"> 492</span>  <span class="hljs-comment">/// session&#39;s source, and a card whose source was not read says so) and the freshness the registry holds. A session that has</span>
<a id="L493"></a><span class="ln"> 493</span>  <span class="hljs-comment">/// no card (the registry no longer lists it) is judged by its state alone, which never reads as a plain Ready.</span>
<a id="L494"></a><span class="ln"> 494</span>  <span class="hljs-keyword">let</span> viewedReadiness (state<span class="hljs-symbol">:</span> <span class="hljs-title">SessionState</span>) (viewed<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) (cards<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Readiness</span> <span class="hljs-symbol">=</span>
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-keyword">match</span> cards <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> card <span class="hljs-symbol">-&gt;</span> card.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> viewed) <span class="hljs-keyword">with</span>
<a id="L496"></a><span class="ln"> 496</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> card <span class="hljs-symbol">-&gt;</span>
<a id="L497"></a><span class="ln"> 497</span>      <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span>
<a id="L498"></a><span class="ln"> 498</span>        <span class="hljs-keyword">match</span> card.<span class="hljs-title">Source</span> <span class="hljs-keyword">with</span>
<a id="L499"></a><span class="ln"> 499</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">Read</span> read <span class="hljs-symbol">-&gt;</span> read
<a id="L500"></a><span class="ln"> 500</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">NotReadOnThisCard</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">Unknown</span> <span class="hljs-title">UnknownReason</span>.<span class="hljs-title">NotAssessed</span>
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-title">Readiness</span>.decide state source card.<span class="hljs-title">Freshness</span>
<a id="L502"></a><span class="ln"> 502</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Readiness</span>.ofStateAlone state
<a id="L503"></a><span class="ln"> 503</span>  
<a id="L504"></a><span class="ln"> 504</span>  <span class="hljs-comment">/// What can be done about the viewed session&#39;s build, from the viewed card&#39;s own source reading: the same decision</span>
<a id="L505"></a><span class="ln"> 505</span>  <span class="hljs-comment">/// (`CardSource.remedy`) the card&#39;s button reads, so the live bindings pane&#39;s note and the card&#39;s button appear together. A session</span>
<a id="L506"></a><span class="ln"> 506</span>  <span class="hljs-comment">/// with no card has nothing to offer.</span>
<a id="L507"></a><span class="ln"> 507</span>  <span class="hljs-keyword">let</span> viewedRemedy (viewed<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) (cards<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Remedy</span> <span class="hljs-symbol">=</span>
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-keyword">match</span> cards <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> card <span class="hljs-symbol">-&gt;</span> card.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> viewed) <span class="hljs-keyword">with</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> card <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CardSource</span>.remedy card.<span class="hljs-title">Source</span>
<a id="L510"></a><span class="ln"> 510</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Remedy</span>.<span class="hljs-title">NothingToDo</span>
<a id="L511"></a><span class="ln"> 511</span>  
<a id="L512"></a><span class="ln"> 512</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> buildOutputPanelsFrom
<a id="L513"></a><span class="ln"> 513</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L514"></a><span class="ln"> 514</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L515"></a><span class="ln"> 515</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L516"></a><span class="ln"> 516</span>    (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>)
<a id="L517"></a><span class="ln"> 517</span>    (sessionState<span class="hljs-symbol">:</span> <span class="hljs-title">SessionState</span>)
<a id="L518"></a><span class="ln"> 518</span>    (warmupProgress<span class="hljs-symbol">:</span> string)
<a id="L519"></a><span class="ln"> 519</span>    (wCtx<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupContext</span> option)
<a id="L520"></a><span class="ln"> 520</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">XmlNode</span> <span class="hljs-symbol">*</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">*</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ParsedSession</span> list<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L521"></a><span class="ln"> 521</span>    task {
<a id="L522"></a><span class="ln"> 522</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> previous <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetPreviousSessions</span> ()
<a id="L523"></a><span class="ln"> 523</span>      <span class="hljs-comment">// Cards and header are one reading of the viewed session.</span>
<a id="L524"></a><span class="ln"> 524</span>      <span class="hljs-keyword">let</span> cards, creating <span class="hljs-symbol">=</span> buildSessionCardsFrom q (infra.<span class="hljs-title">Teardowns</span>.<span class="hljs-title">Current</span> ()) (<span class="hljs-title">Some</span> (sessionId, wCtx)) sessions, q.<span class="hljs-title">IsCreatingSession</span> ()
<a id="L525"></a><span class="ln"> 525</span>      <span class="hljs-keyword">let</span> sessionsPanel <span class="hljs-symbol">=</span> renderSessionsForSessionWithLabels (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) cards creating (workflowLabelsOf sessions)
<a id="L526"></a><span class="ln"> 526</span>      <span class="hljs-keyword">let</span> sessionPicker <span class="hljs-symbol">=</span>
<a id="L527"></a><span class="ln"> 527</span>        <span class="hljs-keyword">match</span> cards.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> creating <span class="hljs-keyword">with</span>
<a id="L528"></a><span class="ln"> 528</span>        <span class="hljs-comment">// This is a rare defensive fallback (a specific session was requested</span>
<a id="L529"></a><span class="ln"> 529</span>        <span class="hljs-comment">// but zero live sessions exist), not the primary &quot;no session&quot; landing</span>
<a id="L530"></a><span class="ln"> 530</span>        <span class="hljs-comment">// — that&#39;s buildNoSessionSnapshotWithSessions below, which threads the</span>
<a id="L531"></a><span class="ln"> 531</span>        <span class="hljs-comment">// real per-connection sort choice. No clientId is available here, so</span>
<a id="L532"></a><span class="ln"> 532</span>        <span class="hljs-comment">// this path always renders the default order.</span>
<a id="L533"></a><span class="ln"> 533</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> renderSessionPicker previous
<a id="L534"></a><span class="ln"> 534</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> renderSessionPickerEmpty
<a id="L535"></a><span class="ln"> 535</span>      <span class="hljs-comment">// Build a meaningful placeholder so the output panel always shows SOMETHING</span>
<a id="L536"></a><span class="ln"> 536</span>      <span class="hljs-comment">// when the session exists but hasn&#39;t produced eval output yet.</span>
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-keyword">let</span> emptyPlaceholder <span class="hljs-symbol">=</span>
<a id="L538"></a><span class="ln"> 538</span>        <span class="hljs-keyword">match</span> warmupProgress.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L539"></a><span class="ln"> 539</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) warmupProgress
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L541"></a><span class="ln"> 541</span>          <span class="hljs-keyword">match</span> sessionState <span class="hljs-keyword">with</span>
<a id="L542"></a><span class="ln"> 542</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Ready</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Ready — type code in the evaluator below, or use the MCP tools&quot;</span>
<a id="L543"></a><span class="ln"> 543</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Uninitialized</span>
<a id="L544"></a><span class="ln"> 544</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">WarmingUp</span>
<a id="L545"></a><span class="ln"> 545</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Evaluating</span>
<a id="L546"></a><span class="ln"> 546</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.label sessionState
<a id="L547"></a><span class="ln"> 547</span>      <span class="hljs-keyword">let</span> evalsFinished <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionEvalCounts</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sessionId <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L548"></a><span class="ln"> 548</span>      <span class="hljs-keyword">let</span> computeResult () <span class="hljs-symbol">=</span>
<a id="L549"></a><span class="ln"> 549</span>        <span class="hljs-comment">// Per-session regions use the caller&#39;s immutable viewing session,</span>
<a id="L550"></a><span class="ln"> 550</span>        <span class="hljs-comment">// never the Elm runtime&#39;s global active session.</span>
<a id="L551"></a><span class="ln"> 551</span>        <span class="hljs-keyword">match</span> q.<span class="hljs-title">GetElmRegionsForSession</span> sessionId <span class="hljs-keyword">with</span>
<a id="L552"></a><span class="ln"> 552</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> regions <span class="hljs-symbol">-&gt;</span>
<a id="L553"></a><span class="ln"> 553</span>          <span class="hljs-keyword">let</span> outputRegion <span class="hljs-symbol">=</span> regions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;output&quot;</span>)
<a id="L554"></a><span class="ln"> 554</span>          <span class="hljs-comment">// DIAGNOSTIC: log output region content length</span>
<a id="L555"></a><span class="ln"> 555</span>          outputRegion <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span>
<a id="L556"></a><span class="ln"> 556</span>            <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[buildOutputPanels] outputRegion.Content.Length=%d sessionId=%s&quot;</span> r.<span class="hljs-title">Content</span>.<span class="hljs-title">Length</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId))
<a id="L557"></a><span class="ln"> 557</span>          <span class="hljs-keyword">let</span> outNode <span class="hljs-symbol">=</span>
<a id="L558"></a><span class="ln"> 558</span>            <span class="hljs-keyword">match</span> outputRegion <span class="hljs-keyword">with</span>
<a id="L559"></a><span class="ln"> 559</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-symbol">-&gt;</span>
<a id="L560"></a><span class="ln"> 560</span>              <span class="hljs-keyword">let</span> lines <span class="hljs-symbol">=</span> parseOutputLines r.<span class="hljs-title">Content</span>
<a id="L561"></a><span class="ln"> 561</span>              <span class="hljs-keyword">match</span> lines.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L562"></a><span class="ln"> 562</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> renderOutputForSession (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) evalsFinished lines emptyPlaceholder
<a id="L563"></a><span class="ln"> 563</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> renderOutputForSession (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) evalsFinished lines <span class="hljs-string">&quot;No output yet&quot;</span>
<a id="L564"></a><span class="ln"> 564</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> renderOutputForSession (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) evalsFinished [] emptyPlaceholder
<a id="L565"></a><span class="ln"> 565</span>          (outNode, sessionsPanel, sessionPicker, cards)
<a id="L566"></a><span class="ln"> 566</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L567"></a><span class="ln"> 567</span>          (renderOutputForSession (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) evalsFinished [] emptyPlaceholder, sessionsPanel, sessionPicker, cards)
<a id="L568"></a><span class="ln"> 568</span>      <span class="hljs-keyword">return</span> computeResult ()
<a id="L569"></a><span class="ln"> 569</span>    }
<a id="L570"></a><span class="ln"> 570</span>  
<a id="L571"></a><span class="ln"> 571</span>  <span class="hljs-keyword">let</span> resolveViewingSession
<a id="L572"></a><span class="ln"> 572</span>    (requestedSession<span class="hljs-symbol">:</span> string option)
<a id="L573"></a><span class="ln"> 573</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L574"></a><span class="ln"> 574</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option <span class="hljs-symbol">=</span>
<a id="L575"></a><span class="ln"> 575</span>    <span class="hljs-keyword">let</span> requested <span class="hljs-symbol">=</span>
<a id="L576"></a><span class="ln"> 576</span>      requestedSession
<a id="L577"></a><span class="ln"> 577</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-title">Result</span>.toOption)
<a id="L578"></a><span class="ln"> 578</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> sessionId <span class="hljs-symbol">-&gt;</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span> session.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId))
<a id="L579"></a><span class="ln"> 579</span>    requested
<a id="L580"></a><span class="ln"> 580</span>  
<a id="L581"></a><span class="ln"> 581</span>  <span class="hljs-comment">/// How a dashboard action went, in the three tones the viewer is told in.</span>
<a id="L582"></a><span class="ln"> 582</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L583"></a><span class="ln"> 583</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ActionOutcome</span> <span class="hljs-symbol">=</span>
<a id="L584"></a><span class="ln"> 584</span>    <span class="hljs-comment">/// Under way, or nothing to do.</span>
<a id="L585"></a><span class="ln"> 585</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Info</span> <span class="hljs-keyword">of</span> string
<a id="L586"></a><span class="ln"> 586</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Success</span> <span class="hljs-keyword">of</span> string
<a id="L587"></a><span class="ln"> 587</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Failure</span> <span class="hljs-keyword">of</span> string
<a id="L588"></a><span class="ln"> 588</span>  
<a id="L589"></a><span class="ln"> 589</span>  <span class="hljs-comment">/// Where a session action says how it went.</span>
<a id="L590"></a><span class="ln"> 590</span>  <span class="hljs-comment">///</span>
<a id="L591"></a><span class="ln"> 591</span>  <span class="hljs-comment">/// Those actions used to write to `#eval-result`, which sits inside the</span>
<a id="L592"></a><span class="ln"> 592</span>  <span class="hljs-comment">/// Evaluate popover, a `&lt;details&gt;` that is closed until the viewer presses λ or</span>
<a id="L593"></a><span class="ln"> 593</span>  <span class="hljs-comment">/// `e`. A Run App that failed to build, a Purge that errored, a project switch</span>
<a id="L594"></a><span class="ln"> 594</span>  <span class="hljs-comment">/// that could not load: nothing on screen changed and nothing was said.</span>
<a id="L595"></a><span class="ln"> 595</span>  <span class="hljs-comment">///</span>
<a id="L596"></a><span class="ln"> 596</span>  <span class="hljs-comment">/// The notice is appended to `&lt;body&gt;`. That is outside every `&lt;details&gt;`, and</span>
<a id="L597"></a><span class="ln"> 597</span>  <span class="hljs-comment">/// outside `#main`, which the stream re-renders and would wipe it. Each new</span>
<a id="L598"></a><span class="ln"> 598</span>  <span class="hljs-comment">/// notice removes the one before it, and it has a dismiss button.</span>
<a id="L599"></a><span class="ln"> 599</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ActionResult</span> <span class="hljs-symbol">=</span>
<a id="L600"></a><span class="ln"> 600</span>    <span class="hljs-comment">/// Where the notice is attached. A Datastar selector, not an id.</span>
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">Selector</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;body&quot;</span>
<a id="L602"></a><span class="ln"> 602</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">CssClass</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;action-result&quot;</span>
<a id="L603"></a><span class="ln"> 603</span>  
<a id="L604"></a><span class="ln"> 604</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> replacePrevious <span class="hljs-symbol">=</span>
<a id="L605"></a><span class="ln"> 605</span>      sprintf <span class="hljs-string">&quot;document.querySelectorAll(&#39;.%s&#39;).forEach(function(n){if(n!==el)n.remove()})&quot;</span> <span class="hljs-title">CssClass</span>
<a id="L606"></a><span class="ln"> 606</span>  
<a id="L607"></a><span class="ln"> 607</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> dismiss <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;el.closest(&#39;.%s&#39;).remove()&quot;</span> <span class="hljs-title">CssClass</span>
<a id="L608"></a><span class="ln"> 608</span>  
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-comment">// Clear a toast after a few seconds; the dismiss button still works sooner.</span>
<a id="L610"></a><span class="ln"> 610</span>    <span class="hljs-comment">// It is feedback, not a fixture — it must not cover the card or its buttons.</span>
<a id="L611"></a><span class="ln"> 611</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> autoDismiss <span class="hljs-symbol">=</span>
<a id="L612"></a><span class="ln"> 612</span>      <span class="hljs-string">&quot;setTimeout(function(){var n=el.closest(&#39;.&quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">CssClass</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;&#39;);if(n)n.remove()},4000)&quot;</span>
<a id="L613"></a><span class="ln"> 613</span>  
<a id="L614"></a><span class="ln"> 614</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> placement <span class="hljs-symbol">=</span>
<a id="L615"></a><span class="ln"> 615</span>      <span class="hljs-string">&quot;position:fixed;bottom:2.25rem;right:1rem;max-width:min(42rem,calc(100vw - 2rem));z-index:200;&quot;</span>
<a id="L616"></a><span class="ln"> 616</span>      <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;display:flex;gap:0.5rem;align-items:flex-start;padding:0.4rem 0.6rem;&quot;</span>
<a id="L617"></a><span class="ln"> 617</span>      <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;background:var(--bg-default);border:1px solid var(--border-normal);box-shadow:0 2px 8px rgba(0,0,0,0.35);&quot;</span>
<a id="L618"></a><span class="ln"> 618</span>  
<a id="L619"></a><span class="ln"> 619</span>    <span class="hljs-keyword">let</span> render (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">ActionOutcome</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L620"></a><span class="ln"> 620</span>      <span class="hljs-keyword">let</span> role, tone, text <span class="hljs-symbol">=</span>
<a id="L621"></a><span class="ln"> 621</span>        <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L622"></a><span class="ln"> 622</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Info</span> t <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;status&quot;</span>, <span class="hljs-string">&quot;output-info&quot;</span>, t
<a id="L623"></a><span class="ln"> 623</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> t <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;status&quot;</span>, <span class="hljs-string">&quot;output-result&quot;</span>, t
<a id="L624"></a><span class="ln"> 624</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> t <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;alert&quot;</span>, <span class="hljs-string">&quot;output-error&quot;</span>, t
<a id="L625"></a><span class="ln"> 625</span>      <span class="hljs-title">Elem</span>.div
<a id="L626"></a><span class="ln"> 626</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-title">CssClass</span>
<a id="L627"></a><span class="ln"> 627</span>          <span class="hljs-title">Attr</span>.style placement
<a id="L628"></a><span class="ln"> 628</span>          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;role&quot;</span> (<span class="hljs-title">UserText</span>.ofString role)
<a id="L629"></a><span class="ln"> 629</span>          testid <span class="hljs-string">&quot;action-result&quot;</span>
<a id="L630"></a><span class="ln"> 630</span>          <span class="hljs-title">Ds</span>.onInit replacePrevious
<a id="L631"></a><span class="ln"> 631</span>          <span class="hljs-title">Ds</span>.onInit autoDismiss ]
<a id="L632"></a><span class="ln"> 632</span>        [ <span class="hljs-title">Elem</span>.pre
<a id="L633"></a><span class="ln"> 633</span>            [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;output-line %s&quot;</span> tone)
<a id="L634"></a><span class="ln"> 634</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin:0;white-space:pre-wrap;flex:1;&quot;</span> ]
<a id="L635"></a><span class="ln"> 635</span>            [ textEnc text ]
<a id="L636"></a><span class="ln"> 636</span>          <span class="hljs-title">Elem</span>.button
<a id="L637"></a><span class="ln"> 637</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn&quot;</span>
<a id="L638"></a><span class="ln"> 638</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;width:auto;padding:0 6px;&quot;</span>
<a id="L639"></a><span class="ln"> 639</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Dismiss this message&quot;</span>
<a id="L640"></a><span class="ln"> 640</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Dismiss&quot;</span>
<a id="L641"></a><span class="ln"> 641</span>              <span class="hljs-title">Sink</span>.onClick dismiss ]
<a id="L642"></a><span class="ln"> 642</span>            [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&#215;&quot;</span> ] ]
<a id="L643"></a><span class="ln"> 643</span>  
<a id="L644"></a><span class="ln"> 644</span>    <span class="hljs-comment">/// Say how an action went, in a place the viewer can see.</span>
<a id="L645"></a><span class="ln"> 645</span>    <span class="hljs-keyword">let</span> patch (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span>) (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">ActionOutcome</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span> <span class="hljs-symbol">=</span>
<a id="L646"></a><span class="ln"> 646</span>      <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">Response</span>.sseStringElementsOptions
<a id="L647"></a><span class="ln"> 647</span>        ctx
<a id="L648"></a><span class="ln"> 648</span>        { <span class="hljs-title">StarFederation</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">PatchElementsOptions</span>.<span class="hljs-title">Defaults</span> <span class="hljs-keyword">with</span>
<a id="L649"></a><span class="ln"> 649</span>            <span class="hljs-title">Selector</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ValueSome</span> <span class="hljs-title">Selector</span>
<a id="L650"></a><span class="ln"> 650</span>            <span class="hljs-title">PatchMode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">StarFederation</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">ElementPatchMode</span>.<span class="hljs-title">Append</span> }
<a id="L651"></a><span class="ln"> 651</span>        (renderNode (render outcome))
<a id="L652"></a><span class="ln"> 652</span>  
<a id="L653"></a><span class="ln"> 653</span>  <span class="hljs-comment">/// How many render pushes in a row have failed on one dashboard connection.</span>
<a id="L654"></a><span class="ln"> 654</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L655"></a><span class="ln"> 655</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">=</span>
<a id="L656"></a><span class="ln"> 656</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Healthy</span>
<a id="L657"></a><span class="ln"> 657</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Failing</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> lastReason<span class="hljs-symbol">:</span> string
<a id="L658"></a><span class="ln"> 658</span>  
<a id="L659"></a><span class="ln"> 659</span>  <span class="hljs-comment">/// What a push result asks the stream to do about it.</span>
<a id="L660"></a><span class="ln"> 660</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L661"></a><span class="ln"> 661</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PushEffect</span> <span class="hljs-symbol">=</span>
<a id="L662"></a><span class="ln"> 662</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoEffect</span>
<a id="L663"></a><span class="ln"> 663</span>    <span class="hljs-comment">/// The first failure of a streak: log it at Warn, once.</span>
<a id="L664"></a><span class="ln"> 664</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LogStreakStart</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L665"></a><span class="ln"> 665</span>    <span class="hljs-comment">/// The second in a row: the page says it failed to render.</span>
<a id="L666"></a><span class="ln"> 666</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowNotice</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L667"></a><span class="ln"> 667</span>    <span class="hljs-comment">/// The first push that worked after a notice was shown: say it is back.</span>
<a id="L668"></a><span class="ln"> 668</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ClearNotice</span>
<a id="L669"></a><span class="ln"> 669</span>  
<a id="L670"></a><span class="ln"> 670</span>  <span class="hljs-comment">/// A failing `pushState` used to be logged at Debug and dropped while the</span>
<a id="L671"></a><span class="ln"> 671</span>  <span class="hljs-comment">/// heartbeat kept the page &quot;connected&quot;: the content froze with no banner and</span>
<a id="L672"></a><span class="ln"> 672</span>  <span class="hljs-comment">/// nothing in a default log. One failure is a blip and is only logged; the</span>
<a id="L673"></a><span class="ln"> 673</span>  <span class="hljs-comment">/// second in a row means the page is stale, and says so.</span>
<a id="L674"></a><span class="ln"> 674</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">=</span>
<a id="L675"></a><span class="ln"> 675</span>    <span class="hljs-comment">/// Failures in a row before the page is told.</span>
<a id="L676"></a><span class="ln"> 676</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">NoticeAfter</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L677"></a><span class="ln"> 677</span>  
<a id="L678"></a><span class="ln"> 678</span>    <span class="hljs-keyword">let</span> healthy <span class="hljs-symbol">:</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Healthy</span>
<a id="L679"></a><span class="ln"> 679</span>  
<a id="L680"></a><span class="ln"> 680</span>    <span class="hljs-keyword">let</span> failed (streak<span class="hljs-symbol">:</span> <span class="hljs-title">PushStreak</span>) (reason<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">*</span> <span class="hljs-title">PushEffect</span> <span class="hljs-symbol">=</span>
<a id="L681"></a><span class="ln"> 681</span>      <span class="hljs-keyword">match</span> streak <span class="hljs-keyword">with</span>
<a id="L682"></a><span class="ln"> 682</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Failing</span> (<span class="hljs-number">1</span>, reason), <span class="hljs-title">PushEffect</span>.<span class="hljs-title">LogStreakStart</span> reason
<a id="L683"></a><span class="ln"> 683</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Failing</span> (count, _) <span class="hljs-symbol">-&gt;</span>
<a id="L684"></a><span class="ln"> 684</span>        <span class="hljs-keyword">let</span> next <span class="hljs-symbol">=</span> count <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L685"></a><span class="ln"> 685</span>        <span class="hljs-keyword">match</span> next <span class="hljs-keyword">with</span>
<a id="L686"></a><span class="ln"> 686</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NoticeAfter</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Failing</span> (next, reason), <span class="hljs-title">PushEffect</span>.<span class="hljs-title">ShowNotice</span> reason
<a id="L687"></a><span class="ln"> 687</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Failing</span> (next, reason), <span class="hljs-title">PushEffect</span>.<span class="hljs-title">NoEffect</span>
<a id="L688"></a><span class="ln"> 688</span>  
<a id="L689"></a><span class="ln"> 689</span>    <span class="hljs-keyword">let</span> succeeded (streak<span class="hljs-symbol">:</span> <span class="hljs-title">PushStreak</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">*</span> <span class="hljs-title">PushEffect</span> <span class="hljs-symbol">=</span>
<a id="L690"></a><span class="ln"> 690</span>      <span class="hljs-keyword">match</span> streak <span class="hljs-keyword">with</span>
<a id="L691"></a><span class="ln"> 691</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Healthy</span>, <span class="hljs-title">PushEffect</span>.<span class="hljs-title">NoEffect</span>
<a id="L692"></a><span class="ln"> 692</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Failing</span> (count, _) <span class="hljs-keyword">when</span> count <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">NoticeAfter</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Healthy</span>, <span class="hljs-title">PushEffect</span>.<span class="hljs-title">ClearNotice</span>
<a id="L693"></a><span class="ln"> 693</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Failing</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.<span class="hljs-title">Healthy</span>, <span class="hljs-title">PushEffect</span>.<span class="hljs-title">NoEffect</span>
<a id="L694"></a><span class="ln"> 694</span>  
<a id="L695"></a><span class="ln"> 695</span>    <span class="hljs-keyword">let</span> noticeText (reason<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;dashboard failed to render: %s&quot;</span> reason
<a id="L696"></a><span class="ln"> 696</span>  
<a id="L697"></a><span class="ln"> 697</span>  <span class="hljs-comment">/// What a dashboard stream should view on its next push. A session can die</span>
<a id="L698"></a><span class="ln"> 698</span>  <span class="hljs-comment">/// outside this page&#39;s own teardown path — an MCP stop, a worker crash,</span>
<a id="L699"></a><span class="ln"> 699</span>  <span class="hljs-comment">/// another client — so every push reconciles against the sessions that exist.</span>
<a id="L700"></a><span class="ln"> 700</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L701"></a><span class="ln"> 701</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ViewingDecision</span> <span class="hljs-symbol">=</span>
<a id="L702"></a><span class="ln"> 702</span>    <span class="hljs-comment">/// The viewed session is still live.</span>
<a id="L703"></a><span class="ln"> 703</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Keep</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L704"></a><span class="ln"> 704</span>    <span class="hljs-comment">/// The viewed session is gone; view the first live session instead.</span>
<a id="L705"></a><span class="ln"> 705</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SwitchTo</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L706"></a><span class="ln"> 706</span>    <span class="hljs-comment">/// Nothing is selected, or nothing is left to view.</span>
<a id="L707"></a><span class="ln"> 707</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowPicker</span>
<a id="L708"></a><span class="ln"> 708</span>  
<a id="L709"></a><span class="ln"> 709</span>  <span class="hljs-comment">/// A live session is any that is not Stopped (a Stopped worker is gone). The</span>
<a id="L710"></a><span class="ln"> 710</span>  <span class="hljs-comment">/// first live session is the default the dashboard shows when nothing specific</span>
<a id="L711"></a><span class="ln"> 711</span>  <span class="hljs-comment">/// is selected — the picker is for &quot;no sessions to show&quot;, never a landing</span>
<a id="L712"></a><span class="ln"> 712</span>  <span class="hljs-comment">/// state to sit on while a live session exists.</span>
<a id="L713"></a><span class="ln"> 713</span>  <span class="hljs-keyword">let</span> firstLiveSession (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option <span class="hljs-symbol">=</span>
<a id="L714"></a><span class="ln"> 714</span>    sessions
<a id="L715"></a><span class="ln"> 715</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Status</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span>)
<a id="L716"></a><span class="ln"> 716</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L717"></a><span class="ln"> 717</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span>)
<a id="L718"></a><span class="ln"> 718</span>  
<a id="L719"></a><span class="ln"> 719</span>  <span class="hljs-comment">/// Pure viewing reconciliation: keep a live viewed session; otherwise — whether</span>
<a id="L720"></a><span class="ln"> 720</span>  <span class="hljs-comment">/// nothing is selected or the selected session has died — default to the first</span>
<a id="L721"></a><span class="ln"> 721</span>  <span class="hljs-comment">/// live session, and show the picker ONLY when there are zero live sessions.</span>
<a id="L722"></a><span class="ln"> 722</span>  <span class="hljs-comment">/// A newly-created session must therefore appear in the output panel on the</span>
<a id="L723"></a><span class="ln"> 723</span>  <span class="hljs-comment">/// next push, not leave the tab sitting on the picker (the picker exists for</span>
<a id="L724"></a><span class="ln"> 724</span>  <span class="hljs-comment">/// the empty-daemon case alone).</span>
<a id="L725"></a><span class="ln"> 725</span>  <span class="hljs-keyword">let</span> reconcileViewing
<a id="L726"></a><span class="ln"> 726</span>    (current<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option)
<a id="L727"></a><span class="ln"> 727</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L728"></a><span class="ln"> 728</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">ViewingDecision</span> <span class="hljs-symbol">=</span>
<a id="L729"></a><span class="ln"> 729</span>    <span class="hljs-keyword">let</span> live <span class="hljs-symbol">=</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Status</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span>)
<a id="L730"></a><span class="ln"> 730</span>    <span class="hljs-keyword">match</span> current <span class="hljs-keyword">with</span>
<a id="L731"></a><span class="ln"> 731</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-keyword">when</span> live <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sid) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewingDecision</span>.<span class="hljs-title">Keep</span> sid
<a id="L732"></a><span class="ln"> 732</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L733"></a><span class="ln"> 733</span>      <span class="hljs-keyword">match</span> live <span class="hljs-keyword">with</span>
<a id="L734"></a><span class="ln"> 734</span>      <span class="hljs-symbol">|</span> first <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewingDecision</span>.<span class="hljs-title">SwitchTo</span> first.<span class="hljs-title">Id</span>
<a id="L735"></a><span class="ln"> 735</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewingDecision</span>.<span class="hljs-title">ShowPicker</span>
<a id="L736"></a><span class="ln"> 736</span>  
<a id="L737"></a><span class="ln"> 737</span>  <span class="hljs-comment">/// Whether a daemon state change can alter the worker-fetched panels (eval</span>
<a id="L738"></a><span class="ln"> 738</span>  <span class="hljs-comment">/// stats, hot-reload state, warmup context), so the push must re-fetch them</span>
<a id="L739"></a><span class="ln"> 739</span>  <span class="hljs-comment">/// instead of reusing the TTL cache — reusing it across a real change would</span>
<a id="L740"></a><span class="ln"> 740</span>  <span class="hljs-comment">/// render identical HTML and wrongly suppress the morph.</span>
<a id="L741"></a><span class="ln"> 741</span>  <span class="hljs-keyword">let</span> invalidatesWorkerData (change<span class="hljs-symbol">:</span> <span class="hljs-title">SseEvent</span>) <span class="hljs-symbol">=</span>
<a id="L742"></a><span class="ln"> 742</span>    <span class="hljs-keyword">match</span> change <span class="hljs-keyword">with</span>
<a id="L743"></a><span class="ln"> 743</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">ModelChanged</span> _
<a id="L744"></a><span class="ln"> 744</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">HotReloadChanged</span> _
<a id="L745"></a><span class="ln"> 745</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">ReloadReported</span> _
<a id="L746"></a><span class="ln"> 746</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">FileReloaded</span> _
<a id="L747"></a><span class="ln"> 747</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">WarmupProgress</span> _
<a id="L748"></a><span class="ln"> 748</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionReady</span> _
<a id="L749"></a><span class="ln"> 749</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionSwitched</span> _
<a id="L750"></a><span class="ln"> 750</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionFaulted</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionProgress</span>
<a id="L752"></a><span class="ln"> 752</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SystemAlarm</span> _
<a id="L753"></a><span class="ln"> 753</span>    <span class="hljs-comment">// The cohort panel reads the owner&#39;s published frame on every push; no</span>
<a id="L754"></a><span class="ln"> 754</span>    <span class="hljs-comment">// worker data is involved.</span>
<a id="L755"></a><span class="ln"> 755</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">CohortChanged</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L756"></a><span class="ln"> 756</span>    <span class="hljs-comment">// The dashboard&#39;s own stateChangedEvent stream only ever carries &quot;state&quot;</span>
<a id="L757"></a><span class="ln"> 757</span>    <span class="hljs-comment">// channel cases (DaemonMode.fs triggers exactly the nine cases above) —</span>
<a id="L758"></a><span class="ln"> 758</span>    <span class="hljs-comment">// the &quot;session&quot; channel cases below are pushed on a separate broadcast</span>
<a id="L759"></a><span class="ln"> 759</span>    <span class="hljs-comment">// (McpServer&#39;s SessionEventBroadcast) and never reach this match today.</span>
<a id="L760"></a><span class="ln"> 760</span>    <span class="hljs-comment">// Kept exhaustive rather than a wildcard so a future rewire that DID</span>
<a id="L761"></a><span class="ln"> 761</span>    <span class="hljs-comment">// route one of these through this stream is forced to decide, here,</span>
<a id="L762"></a><span class="ln"> 762</span>    <span class="hljs-comment">// whether it invalidates the worker-fetched panels.</span>
<a id="L763"></a><span class="ln"> 763</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">WarmupContextSnapshot</span> _
<a id="L764"></a><span class="ln"> 764</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">HotReloadSnapshot</span> _
<a id="L765"></a><span class="ln"> 765</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">HotReloadFileToggled</span> _
<a id="L766"></a><span class="ln"> 766</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionActivated</span> _
<a id="L767"></a><span class="ln"> 767</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionCreated</span> _
<a id="L768"></a><span class="ln"> 768</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionStopped</span> _
<a id="L769"></a><span class="ln"> 769</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">WorkflowSwitching</span> _
<a id="L770"></a><span class="ln"> 770</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">WorkflowSwitched</span> _
<a id="L771"></a><span class="ln"> 771</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SseEvent</span>.<span class="hljs-title">SessionHealthChanged</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L772"></a><span class="ln"> 772</span>  
<a id="L773"></a><span class="ln"> 773</span>  <span class="hljs-comment">/// Whether a coalesced burst of stream commands asked this connection to view</span>
<a id="L774"></a><span class="ln"> 774</span>  <span class="hljs-comment">/// another session.</span>
<a id="L775"></a><span class="ln"> 775</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L776"></a><span class="ln"> 776</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">BurstRetarget</span> <span class="hljs-symbol">=</span>
<a id="L777"></a><span class="ln"> 777</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoRetarget</span>
<a id="L778"></a><span class="ln"> 778</span>    <span class="hljs-comment">/// View this session (None = the picker) — the last retarget in the burst.</span>
<a id="L779"></a><span class="ln"> 779</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RetargetTo</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option
<a id="L780"></a><span class="ln"> 780</span>  
<a id="L781"></a><span class="ln"> 781</span>  <span class="hljs-comment">/// Whether a coalesced burst of stream commands asked this connection to</span>
<a id="L782"></a><span class="ln"> 782</span>  <span class="hljs-comment">/// change its cohort time-scrubber target (&#167;6.5, Phase 2 item 16) — the</span>
<a id="L783"></a><span class="ln"> 783</span>  <span class="hljs-comment">/// `BurstRetarget` pattern applied to `SetCohortViewingSeq`.</span>
<a id="L784"></a><span class="ln"> 784</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L785"></a><span class="ln"> 785</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">BurstCohortViewingSeq</span> <span class="hljs-symbol">=</span>
<a id="L786"></a><span class="ln"> 786</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoChange</span>
<a id="L787"></a><span class="ln"> 787</span>    <span class="hljs-comment">/// Set the viewed seq to this (the last such command in the burst) —</span>
<a id="L788"></a><span class="ln"> 788</span>    <span class="hljs-comment">/// `None` moves this tab back to live.</span>
<a id="L789"></a><span class="ln"> 789</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SetTo</span> <span class="hljs-keyword">of</span> int64<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>.ledgerSeq<span class="hljs-symbol">&gt;</span> option
<a id="L790"></a><span class="ln"> 790</span>  
<a id="L791"></a><span class="ln"> 791</span>  <span class="hljs-comment">/// One push&#39;s worth of coalesced stream commands. A burst of state changes is</span>
<a id="L792"></a><span class="ln"> 792</span>  <span class="hljs-comment">/// rendered once, but a retarget arriving inside the burst is never dropped:</span>
<a id="L793"></a><span class="ln"> 793</span>  <span class="hljs-comment">/// the browser has already moved its viewing-session signal, and a lost</span>
<a id="L794"></a><span class="ln"> 794</span>  <span class="hljs-comment">/// retarget leaves the stream re-rendering the old session over the switch.</span>
<a id="L795"></a><span class="ln"> 795</span>  <span class="hljs-comment">/// Same reasoning applies to a cohort-scrub retarget arriving mid-burst.</span>
<a id="L796"></a><span class="ln"> 796</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StreamBurst</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Retarget</span><span class="hljs-symbol">:</span> <span class="hljs-title">BurstRetarget</span>; <span class="hljs-title">WorkerInvalidated</span><span class="hljs-symbol">:</span> bool; <span class="hljs-title">CohortViewingSeq</span><span class="hljs-symbol">:</span> <span class="hljs-title">BurstCohortViewingSeq</span> }
<a id="L797"></a><span class="ln"> 797</span>  
<a id="L798"></a><span class="ln"> 798</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">StreamBurst</span> <span class="hljs-symbol">=</span>
<a id="L799"></a><span class="ln"> 799</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> { <span class="hljs-title">Retarget</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BurstRetarget</span>.<span class="hljs-title">NoRetarget</span>; <span class="hljs-title">WorkerInvalidated</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>; <span class="hljs-title">CohortViewingSeq</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BurstCohortViewingSeq</span>.<span class="hljs-title">NoChange</span> }
<a id="L800"></a><span class="ln"> 800</span>  
<a id="L801"></a><span class="ln"> 801</span>    <span class="hljs-keyword">let</span> add (burst<span class="hljs-symbol">:</span> <span class="hljs-title">StreamBurst</span>) (command<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardStreamCommand</span>) <span class="hljs-symbol">=</span>
<a id="L802"></a><span class="ln"> 802</span>      <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L803"></a><span class="ln"> 803</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">RetargetView</span> target <span class="hljs-symbol">-&gt;</span>
<a id="L804"></a><span class="ln"> 804</span>        { burst <span class="hljs-keyword">with</span> <span class="hljs-title">Retarget</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BurstRetarget</span>.<span class="hljs-title">RetargetTo</span> target }
<a id="L805"></a><span class="ln"> 805</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">StateChange</span> change <span class="hljs-symbol">-&gt;</span>
<a id="L806"></a><span class="ln"> 806</span>        { burst <span class="hljs-keyword">with</span> <span class="hljs-title">WorkerInvalidated</span> <span class="hljs-symbol">=</span> burst.<span class="hljs-title">WorkerInvalidated</span> <span class="hljs-symbol">||</span> invalidatesWorkerData change }
<a id="L807"></a><span class="ln"> 807</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">SetCohortViewingSeq</span> seqOpt <span class="hljs-symbol">-&gt;</span>
<a id="L808"></a><span class="ln"> 808</span>        { burst <span class="hljs-keyword">with</span> <span class="hljs-title">CohortViewingSeq</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BurstCohortViewingSeq</span>.<span class="hljs-title">SetTo</span> seqOpt }
<a id="L809"></a><span class="ln"> 809</span>  
<a id="L810"></a><span class="ln"> 810</span>    <span class="hljs-keyword">let</span> ofCommands (commands<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardStreamCommand</span> list) <span class="hljs-symbol">=</span>
<a id="L811"></a><span class="ln"> 811</span>      commands <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold add empty
<a id="L812"></a><span class="ln"> 812</span>  
<a id="L813"></a><span class="ln"> 813</span>  <span class="hljs-comment">/// Per-connection render-skip guard (roast-6 Finding #10). The no-change</span>
<a id="L814"></a><span class="ln"> 814</span>  <span class="hljs-comment">/// suppression above (`lastPushedMain`) already stops an unchanged tick from</span>
<a id="L815"></a><span class="ln"> 815</span>  <span class="hljs-comment">/// SENDING a morph, but it decides that only AFTER paying for the expensive</span>
<a id="L816"></a><span class="ln"> 816</span>  <span class="hljs-comment">/// part: `renderMainContent snap |&gt; renderNode` composes the whole page&#39;s</span>
<a id="L817"></a><span class="ln"> 817</span>  <span class="hljs-comment">/// XmlNode tree and serializes it to an HTML string on every single tick,</span>
<a id="L818"></a><span class="ln"> 818</span>  <span class="hljs-comment">/// even when nothing this connection would show actually changed. Building</span>
<a id="L819"></a><span class="ln"> 819</span>  <span class="hljs-comment">/// the DashboardSnapshot itself is comparatively cheap (the worker-fetched</span>
<a id="L820"></a><span class="ln"> 820</span>  <span class="hljs-comment">/// panels are already TTL-cached above) — the render+string-materialization</span>
<a id="L821"></a><span class="ln"> 821</span>  <span class="hljs-comment">/// step is the cost this guard exists to skip.</span>
<a id="L822"></a><span class="ln"> 822</span>  <span class="hljs-comment">///</span>
<a id="L823"></a><span class="ln"> 823</span>  <span class="hljs-comment">/// A monotonic version tracks the content this connection last rendered.</span>
<a id="L824"></a><span class="ln"> 824</span>  <span class="hljs-comment">/// Equal `&#39;Snapshot` values — literally the same data `renderMainContent`</span>
<a id="L825"></a><span class="ln"> 825</span>  <span class="hljs-comment">/// would otherwise re-walk — are Skip: `renderMainContent`/`renderNode`</span>
<a id="L826"></a><span class="ln"> 826</span>  <span class="hljs-comment">/// never run for that tick, and no HTML string is ever materialized. Any</span>
<a id="L827"></a><span class="ln"> 827</span>  <span class="hljs-comment">/// genuine difference (including the very first tick, which has nothing to</span>
<a id="L828"></a><span class="ln"> 828</span>  <span class="hljs-comment">/// compare against) is Render, with the version bumped by exactly one.</span>
<a id="L829"></a><span class="ln"> 829</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L830"></a><span class="ln"> 830</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SnapshotRenderGuard</span> <span class="hljs-symbol">=</span>
<a id="L831"></a><span class="ln"> 831</span>    <span class="hljs-comment">/// Monotonic version tag for the content a connection last rendered.</span>
<a id="L832"></a><span class="ln"> 832</span>    <span class="hljs-comment">/// Starts at 0 and only ever increases — bumped exactly once per tick</span>
<a id="L833"></a><span class="ln"> 833</span>    <span class="hljs-comment">/// whose snapshot content actually differs from what was last rendered.</span>
<a id="L834"></a><span class="ln"> 834</span>    <span class="hljs-comment">/// The case is private (mirroring WorkerProtocol.SessionId): a case named</span>
<a id="L835"></a><span class="ln"> 835</span>    <span class="hljs-comment">/// the same as its type is ambiguous to qualify from outside this module</span>
<a id="L836"></a><span class="ln"> 836</span>    <span class="hljs-comment">/// (`X.SnapshotVersion.next` can resolve to the constructor, not the</span>
<a id="L837"></a><span class="ln"> 837</span>    <span class="hljs-comment">/// companion module), so callers go through `initial`/`next` and compare</span>
<a id="L838"></a><span class="ln"> 838</span>    <span class="hljs-comment">/// versions with plain `=`/`&gt;=` — never by unwrapping the int64.</span>
<a id="L839"></a><span class="ln"> 839</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SnapshotVersion</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">SnapshotVersion</span> <span class="hljs-keyword">of</span> int64
<a id="L840"></a><span class="ln"> 840</span>  
<a id="L841"></a><span class="ln"> 841</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">SnapshotVersion</span> <span class="hljs-symbol">=</span>
<a id="L842"></a><span class="ln"> 842</span>      <span class="hljs-keyword">let</span> initial <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotVersion</span> <span class="hljs-number">0L</span>
<a id="L843"></a><span class="ln"> 843</span>      <span class="hljs-keyword">let</span> next (<span class="hljs-title">SnapshotVersion</span> v) <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotVersion</span> (v <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>)
<a id="L844"></a><span class="ln"> 844</span>  
<a id="L845"></a><span class="ln"> 845</span>    <span class="hljs-comment">/// One connection&#39;s render memory: the last snapshot it actually rendered,</span>
<a id="L846"></a><span class="ln"> 846</span>    <span class="hljs-comment">/// and the version that content was assigned. `LastRendered = None` means</span>
<a id="L847"></a><span class="ln"> 847</span>    <span class="hljs-comment">/// this connection has never rendered — so the first tick always renders.</span>
<a id="L848"></a><span class="ln"> 848</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RenderMemory</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L849"></a><span class="ln"> 849</span>      <span class="hljs-title">LastRendered</span><span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Snapshot</span> option
<a id="L850"></a><span class="ln"> 850</span>      <span class="hljs-title">Version</span><span class="hljs-symbol">:</span> <span class="hljs-title">SnapshotVersion</span>
<a id="L851"></a><span class="ln"> 851</span>    }
<a id="L852"></a><span class="ln"> 852</span>  
<a id="L853"></a><span class="ln"> 853</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">RenderMemory</span> <span class="hljs-symbol">=</span>
<a id="L854"></a><span class="ln"> 854</span>      <span class="hljs-keyword">let</span> initial<span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">:</span> <span class="hljs-title">RenderMemory</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L855"></a><span class="ln"> 855</span>        { <span class="hljs-title">LastRendered</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotVersion</span>.initial }
<a id="L856"></a><span class="ln"> 856</span>  
<a id="L857"></a><span class="ln"> 857</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L858"></a><span class="ln"> 858</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Decision</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L859"></a><span class="ln"> 859</span>      <span class="hljs-comment">/// Content changed (or this is the first tick) — render, send, and</span>
<a id="L860"></a><span class="ln"> 860</span>      <span class="hljs-comment">/// remember this as the connection&#39;s new RenderMemory.</span>
<a id="L861"></a><span class="ln"> 861</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Render</span> <span class="hljs-keyword">of</span> <span class="hljs-title">RenderMemory</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span>
<a id="L862"></a><span class="ln"> 862</span>      <span class="hljs-comment">/// Content is identical to what this connection already rendered —</span>
<a id="L863"></a><span class="ln"> 863</span>      <span class="hljs-comment">/// skip renderMainContent/renderNode/send entirely for this tick.</span>
<a id="L864"></a><span class="ln"> 864</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Skip</span>
<a id="L865"></a><span class="ln"> 865</span>  
<a id="L866"></a><span class="ln"> 866</span>    <span class="hljs-comment">/// Pure decision — never touches renderMainContent/renderNode/IO. Equal</span>
<a id="L867"></a><span class="ln"> 867</span>    <span class="hljs-comment">/// `&#39;Snapshot` values (F#&#39;s structural equality, over the exact data the</span>
<a id="L868"></a><span class="ln"> 868</span>    <span class="hljs-comment">/// renderer would otherwise walk) are Skip; anything else is Render with</span>
<a id="L869"></a><span class="ln"> 869</span>    <span class="hljs-comment">/// the version bumped by exactly one past what this connection last saw.</span>
<a id="L870"></a><span class="ln"> 870</span>    <span class="hljs-keyword">let</span> decide (memory<span class="hljs-symbol">:</span> <span class="hljs-title">RenderMemory</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span>) (candidate<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Snapshot</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Snapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L871"></a><span class="ln"> 871</span>      <span class="hljs-keyword">match</span> memory.<span class="hljs-title">LastRendered</span> <span class="hljs-keyword">with</span>
<a id="L872"></a><span class="ln"> 872</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> last <span class="hljs-keyword">when</span> last <span class="hljs-symbol">=</span> candidate <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span>
<a id="L873"></a><span class="ln"> 873</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L874"></a><span class="ln"> 874</span>        <span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> { <span class="hljs-title">LastRendered</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> candidate; <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotVersion</span>.next memory.<span class="hljs-title">Version</span> }
<a id="L875"></a><span class="ln"> 875</span>  
<a id="L876"></a><span class="ln"> 876</span>  <span class="hljs-comment">/// How a batch of telemetry writes ended, with the value each signal last LANDED at on this connection.</span>
<a id="L877"></a><span class="ln"> 877</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L878"></a><span class="ln"> 878</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TelemetrySendResult</span> <span class="hljs-symbol">=</span>
<a id="L879"></a><span class="ln"> 879</span>    <span class="hljs-comment">/// Every due sample was written.</span>
<a id="L880"></a><span class="ln"> 880</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Sent</span> <span class="hljs-keyword">of</span> lastSent<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span>
<a id="L881"></a><span class="ln"> 881</span>    <span class="hljs-comment">/// A write threw. The samples before it landed and are recorded; it and the ones after it are not, so the next</span>
<a id="L882"></a><span class="ln"> 882</span>    <span class="hljs-comment">/// heartbeat tries them again.</span>
<a id="L883"></a><span class="ln"> 883</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WriteFailed</span> <span class="hljs-keyword">of</span> lastSent<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> error<span class="hljs-symbol">:</span> exn
<a id="L884"></a><span class="ln"> 884</span>  
<a id="L885"></a><span class="ln"> 885</span>  <span class="hljs-comment">/// Whether this connection has already said that its telemetry is failing. A failing patch repeats on every</span>
<a id="L886"></a><span class="ln"> 886</span>  <span class="hljs-comment">/// heartbeat, so it is said once per connection.</span>
<a id="L887"></a><span class="ln"> 887</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L888"></a><span class="ln"> 888</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TelemetryFailureLog</span> <span class="hljs-symbol">=</span>
<a id="L889"></a><span class="ln"> 889</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotYetSaid</span>
<a id="L890"></a><span class="ln"> 890</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AlreadySaid</span>
<a id="L891"></a><span class="ln"> 891</span>  
<a id="L892"></a><span class="ln"> 892</span>  <span class="hljs-comment">/// Which telemetry samples a connection still has to send, and the order that keeps its record honest: a value is</span>
<a id="L893"></a><span class="ln"> 893</span>  <span class="hljs-comment">/// remembered only after the write that carried it returned.</span>
<a id="L894"></a><span class="ln"> 894</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TelemetrySend</span> <span class="hljs-symbol">=</span>
<a id="L895"></a><span class="ln"> 895</span>    <span class="hljs-comment">/// The samples whose value differs from what this connection last landed (or that it never sent).</span>
<a id="L896"></a><span class="ln"> 896</span>    <span class="hljs-keyword">let</span> unsent (lastSent<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span>) (samples<span class="hljs-symbol">:</span> <span class="hljs-title">TelemetrySample</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">TelemetrySample</span> list <span class="hljs-symbol">=</span>
<a id="L897"></a><span class="ln"> 897</span>      samples
<a id="L898"></a><span class="ln"> 898</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> sample <span class="hljs-symbol">-&gt;</span>
<a id="L899"></a><span class="ln"> 899</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind sample.<span class="hljs-title">Signal</span> lastSent <span class="hljs-keyword">with</span>
<a id="L900"></a><span class="ln"> 900</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sent <span class="hljs-symbol">-&gt;</span> sent <span class="hljs-symbol">&lt;&gt;</span> sample.<span class="hljs-title">Megabytes</span>
<a id="L901"></a><span class="ln"> 901</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>)
<a id="L902"></a><span class="ln"> 902</span>  
<a id="L903"></a><span class="ln"> 903</span>    <span class="hljs-comment">/// Writes each due sample in turn and records it only once its write returned. The first write that throws ends</span>
<a id="L904"></a><span class="ln"> 904</span>    <span class="hljs-comment">/// the batch and is handed back, so the caller can report it; nothing after it is marked sent.</span>
<a id="L905"></a><span class="ln"> 905</span>    <span class="hljs-keyword">let</span> sendUnsent
<a id="L906"></a><span class="ln"> 906</span>      (write<span class="hljs-symbol">:</span> <span class="hljs-title">TelemetrySample</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>)
<a id="L907"></a><span class="ln"> 907</span>      (lastSent<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span>)
<a id="L908"></a><span class="ln"> 908</span>      (samples<span class="hljs-symbol">:</span> <span class="hljs-title">TelemetrySample</span> list)
<a id="L909"></a><span class="ln"> 909</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TelemetrySendResult</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L910"></a><span class="ln"> 910</span>      task {
<a id="L911"></a><span class="ln"> 911</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> landed <span class="hljs-symbol">=</span> lastSent
<a id="L912"></a><span class="ln"> 912</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> failure <span class="hljs-symbol">:</span> exn voption <span class="hljs-symbol">=</span> <span class="hljs-title">ValueNone</span>
<a id="L913"></a><span class="ln"> 913</span>        <span class="hljs-keyword">for</span> sample <span class="hljs-keyword">in</span> unsent lastSent samples <span class="hljs-keyword">do</span>
<a id="L914"></a><span class="ln"> 914</span>          <span class="hljs-keyword">match</span> failure <span class="hljs-keyword">with</span>
<a id="L915"></a><span class="ln"> 915</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ValueSome</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L916"></a><span class="ln"> 916</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ValueNone</span> <span class="hljs-symbol">-&gt;</span>
<a id="L917"></a><span class="ln"> 917</span>            <span class="hljs-keyword">try</span>
<a id="L918"></a><span class="ln"> 918</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> write sample
<a id="L919"></a><span class="ln"> 919</span>              landed <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Map</span>.add sample.<span class="hljs-title">Signal</span> sample.<span class="hljs-title">Megabytes</span> landed
<a id="L920"></a><span class="ln"> 920</span>            <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> failure <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">ValueSome</span> ex
<a id="L921"></a><span class="ln"> 921</span>        <span class="hljs-keyword">return</span>
<a id="L922"></a><span class="ln"> 922</span>          <span class="hljs-keyword">match</span> failure <span class="hljs-keyword">with</span>
<a id="L923"></a><span class="ln"> 923</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ValueSome</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TelemetrySendResult</span>.<span class="hljs-title">WriteFailed</span> (landed, error)
<a id="L924"></a><span class="ln"> 924</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ValueNone</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TelemetrySendResult</span>.<span class="hljs-title">Sent</span> landed
<a id="L925"></a><span class="ln"> 925</span>      }
<a id="L926"></a><span class="ln"> 926</span>  
<a id="L927"></a><span class="ln"> 927</span>  <span class="hljs-comment">/// Read the page client id from a signals JSON body; empty when absent.</span>
<a id="L928"></a><span class="ln"> 928</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> clientIdFromSignals (doc<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>) <span class="hljs-symbol">=</span>
<a id="L929"></a><span class="ln"> 929</span>    <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ClientId</span>) <span class="hljs-keyword">with</span>
<a id="L930"></a><span class="ln"> 930</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">GetString</span>()
<a id="L931"></a><span class="ln"> 931</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L932"></a><span class="ln"> 932</span>  
<a id="L933"></a><span class="ln"> 933</span>  <span class="hljs-comment">/// Retarget a specific browser&#39;s SSE stream to a viewing session — the</span>
<a id="L934"></a><span class="ln"> 934</span>  <span class="hljs-comment">/// signal-driven counterpart of session selection (there is no URL query</span>
<a id="L935"></a><span class="ln"> 935</span>  <span class="hljs-comment">/// parameter). The stream re-renders the appropriate output pane and confirms</span>
<a id="L936"></a><span class="ln"> 936</span>  <span class="hljs-comment">/// the signal; if the stream has not connected yet the POST&#39;s own patch still</span>
<a id="L937"></a><span class="ln"> 937</span>  <span class="hljs-comment">/// applies and the stream picks the target up on connect via its default.</span>
<a id="L938"></a><span class="ln"> 938</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> retargetStream
<a id="L939"></a><span class="ln"> 939</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L940"></a><span class="ln"> 940</span>    (clientId<span class="hljs-symbol">:</span> string)
<a id="L941"></a><span class="ln"> 941</span>    (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option)
<a id="L942"></a><span class="ln"> 942</span>    <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L943"></a><span class="ln"> 943</span>    <span class="hljs-keyword">match</span> clientId <span class="hljs-keyword">with</span>
<a id="L944"></a><span class="ln"> 944</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L945"></a><span class="ln"> 945</span>    <span class="hljs-symbol">|</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L946"></a><span class="ln"> 946</span>      <span class="hljs-keyword">match</span> infra.<span class="hljs-title">ConnectionChannels</span>.<span class="hljs-title">TryGetValue</span> id <span class="hljs-keyword">with</span>
<a id="L947"></a><span class="ln"> 947</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, ch <span class="hljs-symbol">-&gt;</span>
<a id="L948"></a><span class="ln"> 948</span>        <span class="hljs-keyword">try</span> ch.<span class="hljs-title">Post</span>(<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">RetargetView</span> sessionId)
<a id="L949"></a><span class="ln"> 949</span>        <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L950"></a><span class="ln"> 950</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L951"></a><span class="ln"> 951</span>  
<a id="L952"></a><span class="ln"> 952</span>  <span class="hljs-comment">/// Adaptive live-bindings subscription for one browser connection. The</span>
<a id="L953"></a><span class="ln"> 953</span>  <span class="hljs-comment">/// callback never writes to the SSE response directly — it posts a</span>
<a id="L954"></a><span class="ln"> 954</span>  <span class="hljs-comment">/// ModelChanged state-change through the connection&#39;s channel so a full</span>
<a id="L955"></a><span class="ln"> 955</span>  <span class="hljs-comment">/// #main morph is serialized and cannot interleave with other writes.</span>
<a id="L956"></a><span class="ln"> 956</span>  <span class="hljs-comment">/// Module-scope (not nested in the stream handler) so the mailbox loop and</span>
<a id="L957"></a><span class="ln"> 957</span>  <span class="hljs-comment">/// the initial/RetargetView paths share the same logic without forward-</span>
<a id="L958"></a><span class="ln"> 958</span>  <span class="hljs-comment">/// reference ordering problems.</span>
<a id="L959"></a><span class="ln"> 959</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> subscribeLiveBindings
<a id="L960"></a><span class="ln"> 960</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L961"></a><span class="ln"> 961</span>    (clientId<span class="hljs-symbol">:</span> string)
<a id="L962"></a><span class="ln"> 962</span>    (liveBindingsSub<span class="hljs-symbol">:</span> (<span class="hljs-title">IDisposable</span> option) ref)
<a id="L963"></a><span class="ln"> 963</span>    (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>)
<a id="L964"></a><span class="ln"> 964</span>    <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L965"></a><span class="ln"> 965</span>    liveBindingsSub.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Dispose</span>())
<a id="L966"></a><span class="ln"> 966</span>    <span class="hljs-keyword">let</span> sidStr <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId
<a id="L967"></a><span class="ln"> 967</span>    liveBindingsSub.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span>
<a id="L968"></a><span class="ln"> 968</span>      infra.<span class="hljs-title">LiveBindingsAdaptive</span>
<a id="L969"></a><span class="ln"> 969</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-keyword">fun</span> store <span class="hljs-symbol">-&gt;</span>
<a id="L970"></a><span class="ln"> 970</span>          <span class="hljs-title">Some</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveBindingsAdaptive</span>.subscribe store sidStr (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L971"></a><span class="ln"> 971</span>            <span class="hljs-keyword">match</span> infra.<span class="hljs-title">ConnectionChannels</span>.<span class="hljs-title">TryGetValue</span> clientId <span class="hljs-keyword">with</span>
<a id="L972"></a><span class="ln"> 972</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, ch <span class="hljs-symbol">-&gt;</span>
<a id="L973"></a><span class="ln"> 973</span>              <span class="hljs-keyword">try</span> ch.<span class="hljs-title">Post</span>(<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">StateChange</span> (<span class="hljs-title">ModelChanged</span> (<span class="hljs-number">0</span>, <span class="hljs-number">0</span>)))
<a id="L974"></a><span class="ln"> 974</span>              <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L975"></a><span class="ln"> 975</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ())))
<a id="L976"></a><span class="ln"> 976</span>  
<a id="L977"></a><span class="ln"> 977</span>  <span class="hljs-comment">/// The time-scrubber&#39;s push-gate wiring (&#167;6.5, Phase 2 item 16): overrides</span>
<a id="L978"></a><span class="ln"> 978</span>  <span class="hljs-comment">/// an already-built `DashboardSnapshot`&#39;s `CohortPanel` with the scrubbed</span>
<a id="L979"></a><span class="ln"> 979</span>  <span class="hljs-comment">/// view when THIS connection is not live, using</span>
<a id="L980"></a><span class="ln"> 980</span>  <span class="hljs-comment">/// `Features.CohortScrubber.resolveViewedFrame` (the pure gate — see its</span>
<a id="L981"></a><span class="ln"> 981</span>  <span class="hljs-comment">/// own doc comment for why a set viewing seq can never resolve back to the</span>
<a id="L982"></a><span class="ln"> 982</span>  <span class="hljs-comment">/// live frame). Applied post-hoc to the snapshot rather than by widening</span>
<a id="L983"></a><span class="ln"> 983</span>  <span class="hljs-comment">/// `buildDashboardSnapshotWithSessions`/`buildNoSessionSnapshotWithSessions`&#39;s</span>
<a id="L984"></a><span class="ln"> 984</span>  <span class="hljs-comment">/// signatures: those functions build the daemon&#39;s SHARED state and have no</span>
<a id="L985"></a><span class="ln"> 985</span>  <span class="hljs-comment">/// notion of &quot;this one connection&quot; — only the SSE stream loop does.</span>
<a id="L986"></a><span class="ln"> 986</span>  <span class="hljs-comment">///</span>
<a id="L987"></a><span class="ln"> 987</span>  <span class="hljs-comment">/// Composing this BEFORE `SnapshotRenderGuard.decide` (both call sites, in</span>
<a id="L988"></a><span class="ln"> 988</span>  <span class="hljs-comment">/// `pushState`) is what makes scrubbing pin the view: `frameAtSeq` replays</span>
<a id="L989"></a><span class="ln"> 989</span>  <span class="hljs-comment">/// a FIXED prefix of an append-only ledger, so its output — and therefore</span>
<a id="L990"></a><span class="ln"> 990</span>  <span class="hljs-comment">/// this override&#39;s output — never changes from tick to tick while the</span>
<a id="L991"></a><span class="ln"> 991</span>  <span class="hljs-comment">/// viewed seq stays the same, even though `pushState` reruns every push.</span>
<a id="L992"></a><span class="ln"> 992</span>  <span class="hljs-comment">/// The rest of the page (output, sessions, friction, …) still updates live</span>
<a id="L993"></a><span class="ln"> 993</span>  <span class="hljs-comment">/// for this tab; only the cohort section is pinned, in keeping with the</span>
<a id="L994"></a><span class="ln"> 994</span>  <span class="hljs-comment">/// single-fat-morph doctrine (`Dashboard.fs`&#39;s header comment) — no new SSE</span>
<a id="L995"></a><span class="ln"> 995</span>  <span class="hljs-comment">/// channel, no per-panel fragment renderer.</span>
<a id="L996"></a><span class="ln"> 996</span>  <span class="hljs-comment">///</span>
<a id="L997"></a><span class="ln"> 997</span>  <span class="hljs-comment">/// The lanes panel is truncated with the SAME `ledgerThroughSeq` clamp</span>
<a id="L998"></a><span class="ln"> 998</span>  <span class="hljs-comment">/// `frameAtSeq` uses internally, so the lane view (which reads the ledger</span>
<a id="L999"></a><span class="ln"> 999</span>  <span class="hljs-comment">/// directly, not the frame — see `renderCohortLanesPanel`&#39;s doc comment)</span>
<a id="L1000"></a><span class="ln">1000</span>  <span class="hljs-comment">/// agrees with the matrix/territory view about what &quot;as of this seq&quot; means.</span>
<a id="L1001"></a><span class="ln">1001</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> applyCohortViewing
<a id="L1002"></a><span class="ln">1002</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L1003"></a><span class="ln">1003</span>    (viewingSeq<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>.ledgerSeq<span class="hljs-symbol">&gt;</span> option)
<a id="L1004"></a><span class="ln">1004</span>    (snap<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span>)
<a id="L1005"></a><span class="ln">1005</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span> <span class="hljs-symbol">=</span>
<a id="L1006"></a><span class="ln">1006</span>    <span class="hljs-keyword">let</span> ledger <span class="hljs-symbol">=</span> infra.<span class="hljs-title">ReadCohortLedger</span> ()
<a id="L1007"></a><span class="ln">1007</span>    <span class="hljs-keyword">let</span> latest <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortScrubber</span>.latestSeq ledger
<a id="L1008"></a><span class="ln">1008</span>    <span class="hljs-keyword">let</span> scrubControl <span class="hljs-symbol">=</span> renderCohortScrubControl viewingSeq latest
<a id="L1009"></a><span class="ln">1009</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortScrubber</span>.resolveViewedFrame ledger [<span class="hljs-symbol">||</span>] (infra.<span class="hljs-title">ReadCohortFrame</span> ()) viewingSeq <span class="hljs-keyword">with</span>
<a id="L1010"></a><span class="ln">1010</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortScrubber</span>.<span class="hljs-title">ViewedFrame</span>.<span class="hljs-title">Live</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1011"></a><span class="ln">1011</span>      <span class="hljs-keyword">if</span> snap.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">then</span> snap
<a id="L1012"></a><span class="ln">1012</span>      <span class="hljs-keyword">else</span> { snap <span class="hljs-keyword">with</span> <span class="hljs-title">CohortPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [] [ scrubControl; snap.<span class="hljs-title">CohortPanel</span> ] }
<a id="L1013"></a><span class="ln">1013</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortScrubber</span>.<span class="hljs-title">ViewedFrame</span>.<span class="hljs-title">Scrubbed</span>(frame, seq) <span class="hljs-symbol">-&gt;</span>
<a id="L1014"></a><span class="ln">1014</span>      <span class="hljs-keyword">let</span> prefixLedger <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortScrubber</span>.ledgerThroughSeq ledger seq
<a id="L1015"></a><span class="ln">1015</span>      { snap <span class="hljs-keyword">with</span>
<a id="L1016"></a><span class="ln">1016</span>          <span class="hljs-title">CohortPanel</span> <span class="hljs-symbol">=</span>
<a id="L1017"></a><span class="ln">1017</span>            <span class="hljs-title">Elem</span>.div [] [
<a id="L1018"></a><span class="ln">1018</span>              scrubControl
<a id="L1019"></a><span class="ln">1019</span>              renderCohortPanel frame
<a id="L1020"></a><span class="ln">1020</span>              renderCohortLanesPanel prefixLedger
<a id="L1021"></a><span class="ln">1021</span>            ] }
<a id="L1022"></a><span class="ln">1022</span>  
<a id="L1023"></a><span class="ln">1023</span>  <span class="hljs-comment">/// How many pages&#39; choices are held before the oldest is evicted. A daemon that</span>
<a id="L1024"></a><span class="ln">1024</span>  <span class="hljs-comment">/// runs for weeks sees far more page loads than that, and only recent pages can</span>
<a id="L1025"></a><span class="ln">1025</span>  <span class="hljs-comment">/// still be connected.</span>
<a id="L1026"></a><span class="ln">1026</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L1027"></a><span class="ln">1027</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pageChoiceCapacity <span class="hljs-symbol">=</span> <span class="hljs-number">4096</span>
<a id="L1028"></a><span class="ln">1028</span>  
<a id="L1029"></a><span class="ln">1029</span>  <span class="hljs-comment">/// This page&#39;s &quot;Resume Previous&quot; sort choice, keyed by page client id</span>
<a id="L1030"></a><span class="ln">1030</span>  <span class="hljs-comment">/// — the same per-tab convention as `currentSessionOpt`/`ConnectionChannels`</span>
<a id="L1031"></a><span class="ln">1031</span>  <span class="hljs-comment">/// (a sort choice belongs to one browser tab, never a daemon global). Unlike</span>
<a id="L1032"></a><span class="ln">1032</span>  <span class="hljs-comment">/// the cohort scrubber&#39;s per-tab state, this needs no push-loop command: the</span>
<a id="L1033"></a><span class="ln">1033</span>  <span class="hljs-comment">/// stream loop already knows its own `clientId` and can read this shared</span>
<a id="L1034"></a><span class="ln">1034</span>  <span class="hljs-comment">/// dictionary directly on its next tick, so a change made by the POST</span>
<a id="L1035"></a><span class="ln">1035</span>  <span class="hljs-comment">/// handler below is picked up naturally without a forced re-render — the</span>
<a id="L1036"></a><span class="ln">1036</span>  <span class="hljs-comment">/// POST&#39;s own response morph already shows it immediately.</span>
<a id="L1037"></a><span class="ln">1037</span>  <span class="hljs-comment">///</span>
<a id="L1038"></a><span class="ln">1038</span>  <span class="hljs-comment">/// NOT removed when the connection closes. Datastar reconnects to the same URL</span>
<a id="L1039"></a><span class="ln">1039</span>  <span class="hljs-comment">/// after any drop, and the new connection can start before the old one&#39;s cleanup</span>
<a id="L1040"></a><span class="ln">1040</span>  <span class="hljs-comment">/// runs, so a cleanup that removed it deleted the choice the reconnect needed.</span>
<a id="L1041"></a><span class="ln">1041</span>  <span class="hljs-comment">/// It belongs to the page, so `PageChoices` has no remove and is bounded instead.</span>
<a id="L1042"></a><span class="ln">1042</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> previousSessionSortByClient <span class="hljs-symbol">=</span> <span class="hljs-title">PageChoices</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">PreviousSessionSort</span><span class="hljs-symbol">&gt;</span>(pageChoiceCapacity)
<a id="L1043"></a><span class="ln">1043</span>  
<a id="L1044"></a><span class="ln">1044</span>  <span class="hljs-comment">/// This tab&#39;s friction opt-in (`/dashboard?panels=friction`), keyed by page</span>
<a id="L1045"></a><span class="ln">1045</span>  <span class="hljs-comment">/// client id like the sort choice above: the GET records it and the stream reads</span>
<a id="L1046"></a><span class="ln">1046</span>  <span class="hljs-comment">/// it on every push, for as long as the page lives (see the note above on why a</span>
<a id="L1047"></a><span class="ln">1047</span>  <span class="hljs-comment">/// closing connection must not clear it). A tab that never asked gets the</span>
<a id="L1048"></a><span class="ln">1048</span>  <span class="hljs-comment">/// default layout, which has no friction panel.</span>
<a id="L1049"></a><span class="ln">1049</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> frictionOptInByClient <span class="hljs-symbol">=</span> <span class="hljs-title">PageChoices</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">FrictionPanelOptIn</span><span class="hljs-symbol">&gt;</span>(pageChoiceCapacity)
<a id="L1050"></a><span class="ln">1050</span>  
<a id="L1051"></a><span class="ln">1051</span>  <span class="hljs-comment">/// Whether this tab asked for the friction panel. Read before the snapshot is built, so a tab that did not ask</span>
<a id="L1052"></a><span class="ln">1052</span>  <span class="hljs-comment">/// never pays for the panel&#39;s SQLite read and signal pass.</span>
<a id="L1053"></a><span class="ln">1053</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> frictionOptInFor (clientId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">FrictionPanelOptIn</span> <span class="hljs-symbol">=</span>
<a id="L1054"></a><span class="ln">1054</span>    <span class="hljs-keyword">match</span> clientId <span class="hljs-keyword">with</span>
<a id="L1055"></a><span class="ln">1055</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FrictionPanelOptIn</span>.<span class="hljs-title">NotOptedIn</span>
<a id="L1056"></a><span class="ln">1056</span>    <span class="hljs-symbol">|</span> id <span class="hljs-symbol">-&gt;</span> frictionOptInByClient.<span class="hljs-title">Find</span>(id, <span class="hljs-title">FrictionPanelOptIn</span>.<span class="hljs-title">NotOptedIn</span>)
<a id="L1057"></a><span class="ln">1057</span>  
<a id="L1058"></a><span class="ln">1058</span>  <span class="hljs-comment">/// Everything panel visibility needs, read fresh on every push, so the</span>
<a id="L1059"></a><span class="ln">1059</span>  <span class="hljs-comment">/// panels follow the session: switch to Hot Reload and its panel appears on</span>
<a id="L1060"></a><span class="ln">1060</span>  <span class="hljs-comment">/// the next morph, a cohort&#39;s last member leaves and the cohort panel goes.</span>
<a id="L1061"></a><span class="ln">1061</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> panelFactsFor
<a id="L1062"></a><span class="ln">1062</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L1063"></a><span class="ln">1063</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L1064"></a><span class="ln">1064</span>    (viewed<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option)
<a id="L1065"></a><span class="ln">1065</span>    (clientId<span class="hljs-symbol">:</span> string)
<a id="L1066"></a><span class="ln">1066</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">PanelFacts</span> <span class="hljs-symbol">=</span>
<a id="L1067"></a><span class="ln">1067</span>    { <span class="hljs-title">Viewed</span> <span class="hljs-symbol">=</span>
<a id="L1068"></a><span class="ln">1068</span>        <span class="hljs-keyword">match</span> viewed <span class="hljs-keyword">with</span>
<a id="L1069"></a><span class="ln">1069</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">NoSession</span>
<a id="L1070"></a><span class="ln">1070</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">Viewing</span>(q.<span class="hljs-title">GetSessionWorkflow</span> sid, q.<span class="hljs-title">GetLiveTestActivity</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sid))
<a id="L1071"></a><span class="ln">1071</span>      <span class="hljs-title">Cohort</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PanelFacts</span>.cohortPresence (infra.<span class="hljs-title">ReadCohortFrame</span> ())
<a id="L1072"></a><span class="ln">1072</span>      <span class="hljs-title">Friction</span> <span class="hljs-symbol">=</span> frictionOptInFor clientId
<a id="L1073"></a><span class="ln">1073</span>      <span class="hljs-comment">// Code is checked once a session is in view; with none in view there is nothing that could have been checked.</span>
<a id="L1074"></a><span class="ln">1074</span>      <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span>
<a id="L1075"></a><span class="ln">1075</span>        <span class="hljs-keyword">match</span> viewed <span class="hljs-keyword">with</span>
<a id="L1076"></a><span class="ln">1076</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DiagnosticsCheck</span>.<span class="hljs-title">NotChecked</span>
<a id="L1077"></a><span class="ln">1077</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DiagnosticsCheck</span>.<span class="hljs-title">Checked</span> (q.<span class="hljs-title">GetCurrentDiagnostics</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length)
<a id="L1078"></a><span class="ln">1078</span>      <span class="hljs-title">Alarms</span> <span class="hljs-symbol">=</span> infra.<span class="hljs-title">SystemAlarmBuffer</span>.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L1079"></a><span class="ln">1079</span>      <span class="hljs-title">FailingTests</span> <span class="hljs-symbol">=</span>
<a id="L1080"></a><span class="ln">1080</span>        <span class="hljs-keyword">match</span> viewed <span class="hljs-keyword">with</span>
<a id="L1081"></a><span class="ln">1081</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L1082"></a><span class="ln">1082</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">FailureNarrativesPanelView</span>.fromNarratives (q.<span class="hljs-title">GetFailureNarratives</span> sid)).<span class="hljs-title">TotalFailureCount</span> }
<a id="L1083"></a><span class="ln">1083</span>  
<a id="L1084"></a><span class="ln">1084</span>  <span class="hljs-comment">/// Where the movable panels sit, for every page of this daemon: the saved layouts of its data directory (`PaneLayoutStore`). Read on</span>
<a id="L1085"></a><span class="ln">1085</span>  <span class="hljs-comment">/// every push (one stat while the file is unchanged), edited by the Panels menu&#39;s route, which then pushes every open page.</span>
<a id="L1086"></a><span class="ln">1086</span>  <span class="hljs-keyword">let</span> paneLayouts <span class="hljs-symbol">=</span> <span class="hljs-keyword">lazy</span> (<span class="hljs-title">PaneLayoutStore</span>.<span class="hljs-title">Store</span> <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span>)
<a id="L1087"></a><span class="ln">1087</span>  
<a id="L1088"></a><span class="ln">1088</span>  <span class="hljs-comment">/// The layout a page is drawn with: the viewed session&#39;s workflow picks it, and the same facts that decided each panel&#39;s presence</span>
<a id="L1089"></a><span class="ln">1089</span>  <span class="hljs-comment">/// say what each placed panel has to say on the menu.</span>
<a id="L1090"></a><span class="ln">1090</span>  <span class="hljs-keyword">let</span> paneLayoutViewFor
<a id="L1091"></a><span class="ln">1091</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L1092"></a><span class="ln">1092</span>    (viewed<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option)
<a id="L1093"></a><span class="ln">1093</span>    (facts<span class="hljs-symbol">:</span> <span class="hljs-title">PanelFacts</span>)
<a id="L1094"></a><span class="ln">1094</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">PaneMenuView</span>.<span class="hljs-title">PaneLayoutView</span> <span class="hljs-symbol">=</span>
<a id="L1095"></a><span class="ln">1095</span>    <span class="hljs-keyword">let</span> workflow <span class="hljs-symbol">=</span>
<a id="L1096"></a><span class="ln">1096</span>      <span class="hljs-keyword">match</span> viewed <span class="hljs-keyword">with</span>
<a id="L1097"></a><span class="ln">1097</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LayoutWorkflow</span>.<span class="hljs-title">NoSession</span>
<a id="L1098"></a><span class="ln">1098</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneLayoutStore</span>.ofSessionWorkflow (q.<span class="hljs-title">GetSessionWorkflow</span> sid)
<a id="L1099"></a><span class="ln">1099</span>    <span class="hljs-title">PaneMenuView</span>.<span class="hljs-title">PaneLayoutView</span>.ofRead workflow (paneLayouts.<span class="hljs-title">Value</span>.<span class="hljs-title">Read</span>()) facts
<a id="L1100"></a><span class="ln">1100</span>  
<a id="L1101"></a><span class="ln">1101</span>  <span class="hljs-comment">/// The Live Bindings view this session shows: its workflow&#39;s axes, resolved across the global settings and the app&#39;s own</span>
<a id="L1102"></a><span class="ln">1102</span>  <span class="hljs-comment">/// `.SageFs/settings.json` (the session&#39;s working directory is &quot;this app&quot;). A session with no working directory has only the</span>
<a id="L1103"></a><span class="ln">1103</span>  <span class="hljs-comment">/// global layer.</span>
<a id="L1104"></a><span class="ln">1104</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> liveBindingsViewPaths (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigPaths</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveBindingsWatch</span>.pathsFor workingDir
<a id="L1105"></a><span class="ln">1105</span>  
<a id="L1106"></a><span class="ln">1106</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> liveBindingsResolved (workflow<span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>) (workingDir<span class="hljs-symbol">:</span> string) (tab<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WatchTab</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ResolvedView</span> <span class="hljs-symbol">=</span>
<a id="L1107"></a><span class="ln">1107</span>    <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.viewForTab (liveBindingsViewPaths workingDir) (<span class="hljs-title">SageFs</span>.<span class="hljs-title">ViewWorkflow</span>.ofSessionWorkflow workflow) tab
<a id="L1108"></a><span class="ln">1108</span>  
<a id="L1109"></a><span class="ln">1109</span>  <span class="hljs-comment">/// What each page chose for the Live Bindings pane, keyed by page client id: the tab it has open (the tab-bar click posts it) and how it</span>
<a id="L1110"></a><span class="ln">1110</span>  <span class="hljs-comment">/// shows each row (the picker posts it), read on every push for as long as the page lives. One owner with one lock, and an absent page reads</span>
<a id="L1111"></a><span class="ln">1111</span>  <span class="hljs-comment">/// the default: a page that reloads has a new client id and starts on All with every row as it is. The page&#39;s `liveTab` signal says the same</span>
<a id="L1112"></a><span class="ln">1112</span>  <span class="hljs-comment">/// tab, so what the page hides at once and what the server draws for it agree.</span>
<a id="L1113"></a><span class="ln">1113</span>  <span class="hljs-keyword">let</span> pages <span class="hljs-symbol">=</span> <span class="hljs-title">PageState</span>.<span class="hljs-title">PageStore</span>(<span class="hljs-title">PageState</span>.<span class="hljs-title">PageCapacity</span>)
<a id="L1114"></a><span class="ln">1114</span>  
<a id="L1115"></a><span class="ln">1115</span>  <span class="hljs-comment">/// What a page chose for how the Live Bindings pane looks.</span>
<a id="L1116"></a><span class="ln">1116</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pageLookOf (clientId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">PageState</span>.<span class="hljs-title">PageLook</span> <span class="hljs-symbol">=</span> pages.<span class="hljs-title">Look</span> clientId
<a id="L1117"></a><span class="ln">1117</span>  
<a id="L1118"></a><span class="ln">1118</span>  <span class="hljs-comment">/// Whether a build reads the worker or reuses what a stream kept of its last answers (`DashboardWorkerCache`).</span>
<a id="L1119"></a><span class="ln">1119</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1120"></a><span class="ln">1120</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerAnswers</span> <span class="hljs-symbol">=</span>
<a id="L1121"></a><span class="ln">1121</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fetch</span>
<a id="L1122"></a><span class="ln">1122</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reuse</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DashboardWorkerCache</span>
<a id="L1123"></a><span class="ln">1123</span>  
<a id="L1124"></a><span class="ln">1124</span>  <span class="hljs-comment">/// What `buildDashboardSnapshotWithSessions` needs, by name: the queries and infrastructure it reads through, the session in view and the</span>
<a id="L1125"></a><span class="ln">1125</span>  <span class="hljs-comment">/// one before it (to tell a switch), the working directory and theme the stream last saw, what the stream kept of the worker&#39;s answers, the</span>
<a id="L1126"></a><span class="ln">1126</span>  <span class="hljs-comment">/// session list the caller already fetched, the friction panel&#39;s opt-in, and what the page chose for the Live Bindings pane.</span>
<a id="L1127"></a><span class="ln">1127</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SnapshotInput</span> <span class="hljs-symbol">=</span>
<a id="L1128"></a><span class="ln">1128</span>    { <span class="hljs-title">Queries</span><span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>
<a id="L1129"></a><span class="ln">1129</span>      <span class="hljs-title">Infra</span><span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>
<a id="L1130"></a><span class="ln">1130</span>      <span class="hljs-title">CurrentSessionId</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L1131"></a><span class="ln">1131</span>      <span class="hljs-title">LastSessionId</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L1132"></a><span class="ln">1132</span>      <span class="hljs-title">LastWorkingDir</span><span class="hljs-symbol">:</span> string
<a id="L1133"></a><span class="ln">1133</span>      <span class="hljs-title">LastThemeName</span><span class="hljs-symbol">:</span> string
<a id="L1134"></a><span class="ln">1134</span>      <span class="hljs-title">Answers</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkerAnswers</span>
<a id="L1135"></a><span class="ln">1135</span>      <span class="hljs-title">Sessions</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list
<a id="L1136"></a><span class="ln">1136</span>      <span class="hljs-title">FrictionOptIn</span><span class="hljs-symbol">:</span> <span class="hljs-title">FrictionPanelOptIn</span>
<a id="L1137"></a><span class="ln">1137</span>      <span class="hljs-title">Look</span><span class="hljs-symbol">:</span> <span class="hljs-title">PageState</span>.<span class="hljs-title">PageLook</span> }
<a id="L1138"></a><span class="ln">1138</span>  
<a id="L1139"></a><span class="ln">1139</span>  <span class="hljs-comment">/// What a build made: the snapshot, the session it ended up viewing, the theme it resolved, and what it read from the worker.</span>
<a id="L1140"></a><span class="ln">1140</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SnapshotBuilt</span> <span class="hljs-symbol">=</span>
<a id="L1141"></a><span class="ln">1141</span>    { <span class="hljs-title">Snapshot</span><span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span>
<a id="L1142"></a><span class="ln">1142</span>      <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L1143"></a><span class="ln">1143</span>      <span class="hljs-title">ThemeName</span><span class="hljs-symbol">:</span> string
<a id="L1144"></a><span class="ln">1144</span>      <span class="hljs-comment">/// What the build read from the worker, for a stream to keep between ticks.</span>
<a id="L1145"></a><span class="ln">1145</span>      <span class="hljs-title">Worker</span><span class="hljs-symbol">:</span> <span class="hljs-title">DashboardWorkerCache</span> }
<a id="L1146"></a><span class="ln">1146</span>  
<a id="L1147"></a><span class="ln">1147</span>  <span class="hljs-comment">/// Build a complete DashboardSnapshot from the current daemon state.</span>
<a id="L1148"></a><span class="ln">1148</span>  <span class="hljs-comment">/// Independent of any HTTP/SSE context — called from both the initial GET render</span>
<a id="L1149"></a><span class="ln">1149</span>  <span class="hljs-comment">/// and each SSE push. Returns the snapshot, the resolved session ID, and the</span>
<a id="L1150"></a><span class="ln">1150</span>  <span class="hljs-comment">/// resolved theme name so the caller can update its tracking state.</span>
<a id="L1151"></a><span class="ln">1151</span>  <span class="hljs-comment">///</span>
<a id="L1152"></a><span class="ln">1152</span>  <span class="hljs-comment">/// `cachedWorkerData` lets an SSE stream reuse recent worker-fetched values</span>
<a id="L1153"></a><span class="ln">1153</span>  <span class="hljs-comment">/// (eval stats / hot-reload state / warmup context) across high-frequency</span>
<a id="L1154"></a><span class="ln">1154</span>  <span class="hljs-comment">/// ticks: the three fetches are the expensive per-push cost (worker HTTP</span>
<a id="L1155"></a><span class="ln">1155</span>  <span class="hljs-comment">/// round-trips), and the render-diff guard means reusing a cache can never</span>
<a id="L1156"></a><span class="ln">1156</span>  <span class="hljs-comment">/// SEND stale HTML — it only makes unchanged ticks cheaper. When None, all</span>
<a id="L1157"></a><span class="ln">1157</span>  <span class="hljs-comment">/// three are fetched fresh (the initial GET render and cold pushes).</span>
<a id="L1158"></a><span class="ln">1158</span>  <span class="hljs-comment">///</span>
<a id="L1159"></a><span class="ln">1159</span>  <span class="hljs-comment">/// `sessions` is likewise a parameter rather than an internal fetch: the SSE</span>
<a id="L1160"></a><span class="ln">1160</span>  <span class="hljs-comment">/// push loop already fetches the session list once per tick (to reconcile</span>
<a id="L1161"></a><span class="ln">1161</span>  <span class="hljs-comment">/// the viewed session before rendering) and must not pay for a second</span>
<a id="L1162"></a><span class="ln">1162</span>  <span class="hljs-comment">/// `GetAllSessions` read just to build the sidebar cards.</span>
<a id="L1163"></a><span class="ln">1163</span>  <span class="hljs-keyword">let</span> buildDashboardSnapshotWithSessions (input<span class="hljs-symbol">:</span> <span class="hljs-title">SnapshotInput</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SnapshotBuilt</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1164"></a><span class="ln">1164</span>    task {
<a id="L1165"></a><span class="ln">1165</span>      <span class="hljs-keyword">let</span> q <span class="hljs-symbol">=</span> input.<span class="hljs-title">Queries</span>
<a id="L1166"></a><span class="ln">1166</span>      <span class="hljs-keyword">let</span> infra <span class="hljs-symbol">=</span> input.<span class="hljs-title">Infra</span>
<a id="L1167"></a><span class="ln">1167</span>      <span class="hljs-keyword">let</span> currentSessionId <span class="hljs-symbol">=</span> input.<span class="hljs-title">CurrentSessionId</span>
<a id="L1168"></a><span class="ln">1168</span>      <span class="hljs-keyword">let</span> lastSessionId <span class="hljs-symbol">=</span> input.<span class="hljs-title">LastSessionId</span>
<a id="L1169"></a><span class="ln">1169</span>      <span class="hljs-keyword">let</span> lastWorkingDir <span class="hljs-symbol">=</span> input.<span class="hljs-title">LastWorkingDir</span>
<a id="L1170"></a><span class="ln">1170</span>      <span class="hljs-keyword">let</span> lastThemeName <span class="hljs-symbol">=</span> input.<span class="hljs-title">LastThemeName</span>
<a id="L1171"></a><span class="ln">1171</span>      <span class="hljs-keyword">let</span> cachedWorkerData <span class="hljs-symbol">=</span>
<a id="L1172"></a><span class="ln">1172</span>        <span class="hljs-keyword">match</span> input.<span class="hljs-title">Answers</span> <span class="hljs-keyword">with</span>
<a id="L1173"></a><span class="ln">1173</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerAnswers</span>.<span class="hljs-title">Reuse</span> cache <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> cache
<a id="L1174"></a><span class="ln">1174</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerAnswers</span>.<span class="hljs-title">Fetch</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1175"></a><span class="ln">1175</span>      <span class="hljs-keyword">let</span> sessions <span class="hljs-symbol">=</span> input.<span class="hljs-title">Sessions</span>
<a id="L1176"></a><span class="ln">1176</span>      <span class="hljs-keyword">let</span> frictionOptIn <span class="hljs-symbol">=</span> input.<span class="hljs-title">FrictionOptIn</span>
<a id="L1177"></a><span class="ln">1177</span>      <span class="hljs-keyword">let</span> look <span class="hljs-symbol">=</span> input.<span class="hljs-title">Look</span>
<a id="L1178"></a><span class="ln">1178</span>      <span class="hljs-keyword">let</span> tab <span class="hljs-symbol">=</span> look.<span class="hljs-title">Tab</span>
<a id="L1179"></a><span class="ln">1179</span>      <span class="hljs-keyword">let</span> sessionId <span class="hljs-symbol">=</span> currentSessionId
<a id="L1180"></a><span class="ln">1180</span>      <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId
<a id="L1181"></a><span class="ln">1181</span>      <span class="hljs-keyword">let</span> lastSid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value lastSessionId
<a id="L1182"></a><span class="ln">1182</span>      <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionState</span> sessionId
<a id="L1183"></a><span class="ln">1183</span>      <span class="hljs-keyword">let</span> workingDir <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sessionId
<a id="L1184"></a><span class="ln">1184</span>      <span class="hljs-keyword">let</span> statsTask <span class="hljs-symbol">=</span>
<a id="L1185"></a><span class="ln">1185</span>        <span class="hljs-keyword">match</span> cachedWorkerData <span class="hljs-keyword">with</span>
<a id="L1186"></a><span class="ln">1186</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> cache <span class="hljs-keyword">when</span> cache.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> cache.<span class="hljs-title">EvalStats</span>
<a id="L1187"></a><span class="ln">1187</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetEvalStats</span> sessionId
<a id="L1188"></a><span class="ln">1188</span>      <span class="hljs-keyword">let</span> hrTask <span class="hljs-symbol">=</span>
<a id="L1189"></a><span class="ln">1189</span>        <span class="hljs-keyword">match</span> cachedWorkerData <span class="hljs-keyword">with</span>
<a id="L1190"></a><span class="ln">1190</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> cache <span class="hljs-keyword">when</span> cache.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> cache.<span class="hljs-title">HotReloadState</span>
<a id="L1191"></a><span class="ln">1191</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetHotReloadState</span> sessionId
<a id="L1192"></a><span class="ln">1192</span>      <span class="hljs-keyword">let</span> wCtxTask <span class="hljs-symbol">=</span>
<a id="L1193"></a><span class="ln">1193</span>        <span class="hljs-keyword">match</span> cachedWorkerData <span class="hljs-keyword">with</span>
<a id="L1194"></a><span class="ln">1194</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> cache <span class="hljs-keyword">when</span> cache.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> cache.<span class="hljs-title">WarmupContext</span>
<a id="L1195"></a><span class="ln">1195</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetWarmupContext</span> sessionId
<a id="L1196"></a><span class="ln">1196</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> stats <span class="hljs-symbol">=</span> statsTask
<a id="L1197"></a><span class="ln">1197</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> hrState <span class="hljs-symbol">=</span> hrTask
<a id="L1198"></a><span class="ln">1198</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> wCtx <span class="hljs-symbol">=</span> wCtxTask
<a id="L1199"></a><span class="ln">1199</span>      <span class="hljs-keyword">let</span> timelineStats <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetEvalTimeline</span>()
<a id="L1200"></a><span class="ln">1200</span>      <span class="hljs-keyword">let</span> evalStatsView <span class="hljs-symbol">=</span> <span class="hljs-title">EvalStatsView</span>.fromStats stats timelineStats
<a id="L1201"></a><span class="ln">1201</span>      <span class="hljs-keyword">let</span> daemonHealth <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetDaemonHealth</span>()
<a id="L1202"></a><span class="ln">1202</span>      <span class="hljs-comment">// The one true, user-meaningful usability verdict for the VIEWED session</span>
<a id="L1203"></a><span class="ln">1203</span>      <span class="hljs-comment">// (SessionHealth.classify) — computed from the same facts get_fsi_status</span>
<a id="L1204"></a><span class="ln">1204</span>      <span class="hljs-comment">// and /api/sessions use, reusing the wCtx already fetched above for the</span>
<a id="L1205"></a><span class="ln">1205</span>      <span class="hljs-comment">// session-context panel so this costs no extra worker round trip. Never</span>
<a id="L1206"></a><span class="ln">1206</span>      <span class="hljs-comment">// hidden behind the ⊕ disclosure: Degraded/Failed render inline, right</span>
<a id="L1207"></a><span class="ln">1207</span>      <span class="hljs-comment">// under the process-liveness health bar (sagefs-ux-roast.md &#167;1, &#167;1.4 —</span>
<a id="L1208"></a><span class="ln">1208</span>      <span class="hljs-comment">// &quot;the fix that reached no human&quot;).</span>
<a id="L1209"></a><span class="ln">1209</span>      <span class="hljs-keyword">let</span> viewedHealth <span class="hljs-symbol">=</span>
<a id="L1210"></a><span class="ln">1210</span>        <span class="hljs-keyword">match</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId) <span class="hljs-keyword">with</span>
<a id="L1211"></a><span class="ln">1211</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> info <span class="hljs-symbol">-&gt;</span>
<a id="L1212"></a><span class="ln">1212</span>          <span class="hljs-title">SessionHealth</span>.ofSession info wCtx
<a id="L1213"></a><span class="ln">1213</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SilentHost</span>.healthOf (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value info.<span class="hljs-title">Id</span>) info.<span class="hljs-title">Status</span>
<a id="L1214"></a><span class="ln">1214</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Starting</span>
<a id="L1215"></a><span class="ln">1215</span>      <span class="hljs-keyword">let</span> failureNarrativesPanel <span class="hljs-symbol">=</span>
<a id="L1216"></a><span class="ln">1216</span>        <span class="hljs-keyword">let</span> pairs <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetFailureNarratives</span> sessionId
<a id="L1217"></a><span class="ln">1217</span>        renderFailureNarratives (<span class="hljs-title">FailureNarrativesPanelView</span>.fromNarratives pairs)
<a id="L1218"></a><span class="ln">1218</span>      <span class="hljs-keyword">let</span> diagnosticsPanel <span class="hljs-symbol">=</span> renderCurrentDiagnostics (q.<span class="hljs-title">GetCurrentDiagnostics</span>())
<a id="L1219"></a><span class="ln">1219</span>      <span class="hljs-comment">// Filmstrip panel removed from the UI (pushed the UI down for low-value</span>
<a id="L1220"></a><span class="ln">1220</span>      <span class="hljs-comment">// per-eval history); don&#39;t spend the per-push GetFilmstripEntries work.</span>
<a id="L1221"></a><span class="ln">1221</span>      <span class="hljs-keyword">let</span> themeName <span class="hljs-symbol">=</span>
<a id="L1222"></a><span class="ln">1222</span>        <span class="hljs-keyword">match</span> resolveThemePush infra.<span class="hljs-title">SessionThemes</span> sid workingDir lastSid lastWorkingDir lastThemeName <span class="hljs-keyword">with</span>
<a id="L1223"></a><span class="ln">1223</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> name <span class="hljs-symbol">-&gt;</span> name
<a id="L1224"></a><span class="ln">1224</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> lastThemeName
<a id="L1225"></a><span class="ln">1225</span>      <span class="hljs-keyword">let</span> connectionLabel <span class="hljs-symbol">=</span>
<a id="L1226"></a><span class="ln">1226</span>        <span class="hljs-keyword">match</span> infra.<span class="hljs-title">ConnectionTracker</span> <span class="hljs-keyword">with</span>
<a id="L1227"></a><span class="ln">1227</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> tracker <span class="hljs-symbol">-&gt;</span>
<a id="L1228"></a><span class="ln">1228</span>          <span class="hljs-keyword">let</span> counts <span class="hljs-symbol">=</span> tracker.<span class="hljs-title">GetAllCounts</span>()
<a id="L1229"></a><span class="ln">1229</span>          <span class="hljs-keyword">let</span> parts <span class="hljs-symbol">=</span>
<a id="L1230"></a><span class="ln">1230</span>            [ <span class="hljs-keyword">match</span> counts.<span class="hljs-title">Browsers</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d browser%s&quot;</span> counts.<span class="hljs-title">Browsers</span> (<span class="hljs-keyword">match</span> counts.<span class="hljs-title">Browsers</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1231"></a><span class="ln">1231</span>              <span class="hljs-keyword">match</span> counts.<span class="hljs-title">McpAgents</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d agent%s&quot;</span> counts.<span class="hljs-title">McpAgents</span> (<span class="hljs-keyword">match</span> counts.<span class="hljs-title">McpAgents</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1232"></a><span class="ln">1232</span>              <span class="hljs-keyword">match</span> counts.<span class="hljs-title">Terminals</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d terminal%s&quot;</span> counts.<span class="hljs-title">Terminals</span> (<span class="hljs-keyword">match</span> counts.<span class="hljs-title">Terminals</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> () ]
<a id="L1233"></a><span class="ln">1233</span>          <span class="hljs-keyword">match</span> parts.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1234"></a><span class="ln">1234</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;%d connected&quot;</span> tracker.<span class="hljs-title">TotalCount</span>)
<a id="L1235"></a><span class="ln">1235</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot; &#183; &quot;</span>, parts))
<a id="L1236"></a><span class="ln">1236</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1237"></a><span class="ln">1237</span>      <span class="hljs-keyword">let</span> hrPanel <span class="hljs-symbol">=</span>
<a id="L1238"></a><span class="ln">1238</span>        <span class="hljs-keyword">match</span> sid.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1239"></a><span class="ln">1239</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1240"></a><span class="ln">1240</span>          <span class="hljs-keyword">match</span> hrState <span class="hljs-keyword">with</span>
<a id="L1241"></a><span class="ln">1241</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hr <span class="hljs-symbol">-&gt;</span> renderHotReloadPanelFull sid hr.files hr.watchedCount hr.kept hr.reflection
<a id="L1242"></a><span class="ln">1242</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> renderHotReloadEmpty <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">HotReloadStateUnanswered</span>
<a id="L1243"></a><span class="ln">1243</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> renderHotReloadEmpty <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">NoSessionInView</span>
<a id="L1244"></a><span class="ln">1244</span>      <span class="hljs-keyword">let</span> scPanel <span class="hljs-symbol">=</span>
<a id="L1245"></a><span class="ln">1245</span>        <span class="hljs-keyword">match</span> sid.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1246"></a><span class="ln">1246</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1247"></a><span class="ln">1247</span>          <span class="hljs-keyword">match</span> wCtx <span class="hljs-keyword">with</span>
<a id="L1248"></a><span class="ln">1248</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ctx&#39; <span class="hljs-symbol">-&gt;</span>
<a id="L1249"></a><span class="ln">1249</span>            <span class="hljs-keyword">let</span> fileStatuses <span class="hljs-symbol">=</span>
<a id="L1250"></a><span class="ln">1250</span>              <span class="hljs-keyword">match</span> hrState <span class="hljs-keyword">with</span>
<a id="L1251"></a><span class="ln">1251</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hr <span class="hljs-symbol">-&gt;</span>
<a id="L1252"></a><span class="ln">1252</span>                hr.files <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span>
<a id="L1253"></a><span class="ln">1253</span>                  <span class="hljs-keyword">let</span> readiness <span class="hljs-symbol">=</span>
<a id="L1254"></a><span class="ln">1254</span>                    ctx&#39;.<span class="hljs-title">NamespacesOpened</span>
<a id="L1255"></a><span class="ln">1255</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span> f.path.<span class="hljs-title">EndsWith</span>(b.<span class="hljs-title">Name</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L1256"></a><span class="ln">1256</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> loaded <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> loaded <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileReadiness</span>.<span class="hljs-title">Loaded</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileReadiness</span>.<span class="hljs-title">NotLoaded</span>
<a id="L1257"></a><span class="ln">1257</span>                  { <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> f.path; <span class="hljs-title">Readiness</span> <span class="hljs-symbol">=</span> readiness; <span class="hljs-title">LastLoadedAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">IsWatched</span> <span class="hljs-symbol">=</span> f.watched })
<a id="L1258"></a><span class="ln">1258</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1259"></a><span class="ln">1259</span>            renderSessionContextPanel
<a id="L1260"></a><span class="ln">1260</span>              { <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L1261"></a><span class="ln">1261</span>                <span class="hljs-title">ProjectNames</span> <span class="hljs-symbol">=</span> []
<a id="L1262"></a><span class="ln">1262</span>                <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sessionId
<a id="L1263"></a><span class="ln">1263</span>                <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionState</span>.label (q.<span class="hljs-title">GetSessionState</span> sessionId)
<a id="L1264"></a><span class="ln">1264</span>                <span class="hljs-title">Warmup</span> <span class="hljs-symbol">=</span> ctx&#39;
<a id="L1265"></a><span class="ln">1265</span>                <span class="hljs-title">FileStatuses</span> <span class="hljs-symbol">=</span> fileStatuses
<a id="L1266"></a><span class="ln">1266</span>                <span class="hljs-title">Workflow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">Interactive</span>
<a id="L1267"></a><span class="ln">1267</span>                <span class="hljs-title">AutoOpenNamespaces</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DirectoryConfig</span>.autoOpenNamespacesForDirectory (q.<span class="hljs-title">GetSessionWorkingDir</span> sessionId) }
<a id="L1268"></a><span class="ln">1268</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> renderSessionContextEmpty <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">WarmupNotReported</span>
<a id="L1269"></a><span class="ln">1269</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> renderSessionContextEmpty <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">NoSessionInView</span>
<a id="L1270"></a><span class="ln">1270</span>      <span class="hljs-comment">// The cards come first: the header badge, the daemon health bar, the card and the live bindings pane&#39;s note all read the</span>
<a id="L1271"></a><span class="ln">1271</span>      <span class="hljs-comment">// viewed card&#39;s own reading, so they are built from it and cannot differ by a poll.</span>
<a id="L1272"></a><span class="ln">1272</span>      <span class="hljs-keyword">let</span> warmupProgress <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetWarmupProgress</span> sessionId
<a id="L1273"></a><span class="ln">1273</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> outputPanel, sessionsPanel, sessionPicker, cards <span class="hljs-symbol">=</span> buildOutputPanelsFrom q infra sessions sessionId state warmupProgress wCtx
<a id="L1274"></a><span class="ln">1274</span>      <span class="hljs-comment">// What the viewed session&#39;s Ready is worth, read from the viewed card&#39;s own source reading and the registry&#39;s freshness:</span>
<a id="L1275"></a><span class="ln">1275</span>      <span class="hljs-comment">// the header badge, the daemon health bar and the card all say this one thing.</span>
<a id="L1276"></a><span class="ln">1276</span>      <span class="hljs-keyword">let</span> readiness <span class="hljs-symbol">=</span> viewedReadiness state sessionId cards
<a id="L1277"></a><span class="ln">1277</span>      <span class="hljs-comment">// The one decision about what can be done: the card&#39;s button and the live bindings pane&#39;s note read it.</span>
<a id="L1278"></a><span class="ln">1278</span>      <span class="hljs-keyword">let</span> remedy <span class="hljs-symbol">=</span> viewedRemedy sessionId cards
<a id="L1279"></a><span class="ln">1279</span>      <span class="hljs-comment">// The header counts finished evals the way the viewed card does. The worker&#39;s own tally and the Elm model&#39;s differ by an</span>
<a id="L1280"></a><span class="ln">1280</span>      <span class="hljs-comment">// eval in flight, and two surfaces reading two tallies printed &quot;13 evals&quot; beside &quot;evals: 12&quot; for one session.</span>
<a id="L1281"></a><span class="ln">1281</span>      <span class="hljs-keyword">let</span> evalStatsView <span class="hljs-symbol">=</span> <span class="hljs-title">HeaderEvals</span>.agreeWithCard sessionId cards evalStatsView
<a id="L1282"></a><span class="ln">1282</span>      <span class="hljs-comment">// The bottom dock. The live watch window takes priority; the text-parsed panel stands in for a session that has</span>
<a id="L1283"></a><span class="ln">1283</span>      <span class="hljs-comment">// not produced a live snapshot yet. DockPanes decides which of the two (or the reason line) is drawn.</span>
<a id="L1284"></a><span class="ln">1284</span>      <span class="hljs-keyword">let</span> bindingsSource <span class="hljs-symbol">=</span>
<a id="L1285"></a><span class="ln">1285</span>        <span class="hljs-keyword">match</span> q.<span class="hljs-title">GetLiveBindings</span> sessionId <span class="hljs-keyword">with</span>
<a id="L1286"></a><span class="ln">1286</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> view <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">BindingsSource</span>.ofWalked view
<a id="L1287"></a><span class="ln">1287</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1288"></a><span class="ln">1288</span>          <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">BindingsSource</span>.ofPrinted (
<a id="L1289"></a><span class="ln">1289</span>            resolveBindingsPanelSnapshot (q.<span class="hljs-title">GetBindingScopeSnapshot</span> ()) (q.<span class="hljs-title">GetSessionBindings</span> sessionId))
<a id="L1290"></a><span class="ln">1290</span>      <span class="hljs-comment">// What the session&#39;s files say about each walked row: its persistence state and the knob it allows.</span>
<a id="L1291"></a><span class="ln">1291</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> tweakView <span class="hljs-symbol">=</span>
<a id="L1292"></a><span class="ln">1292</span>        <span class="hljs-keyword">match</span> bindingsSource <span class="hljs-keyword">with</span>
<a id="L1293"></a><span class="ln">1293</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">WalkedBindings</span> walked <span class="hljs-symbol">-&gt;</span>
<a id="L1294"></a><span class="ln">1294</span>          <span class="hljs-keyword">let</span> files <span class="hljs-symbol">=</span>
<a id="L1295"></a><span class="ln">1295</span>            <span class="hljs-keyword">match</span> hrState <span class="hljs-keyword">with</span>
<a id="L1296"></a><span class="ln">1296</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hr <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(hr.files <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.path, f.watched))
<a id="L1297"></a><span class="ln">1297</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;the session&#39;s worker did not list its project files&quot;</span>
<a id="L1298"></a><span class="ln">1298</span>          <span class="hljs-keyword">let</span> reload <span class="hljs-symbol">=</span>
<a id="L1299"></a><span class="ln">1299</span>            sessions
<a id="L1300"></a><span class="ln">1300</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L1301"></a><span class="ln">1301</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Reload</span>)
<a id="L1302"></a><span class="ln">1302</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">SessionReload</span>.<span class="hljs-title">NoReloadYet</span>
<a id="L1303"></a><span class="ln">1303</span>          q.<span class="hljs-title">GetTweakView</span> sessionId workingDir files walked.<span class="hljs-title">Snapshot</span> reload
<a id="L1304"></a><span class="ln">1304</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">PrintedBindings</span> _
<a id="L1305"></a><span class="ln">1305</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">NothingBound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Tweak</span>.<span class="hljs-title">BindingTweak</span>.<span class="hljs-title">TweakView</span>.none
<a id="L1306"></a><span class="ln">1306</span>      <span class="hljs-keyword">let</span> bindingsPanel <span class="hljs-symbol">=</span>
<a id="L1307"></a><span class="ln">1307</span>        <span class="hljs-keyword">let</span> session <span class="hljs-symbol">=</span>
<a id="L1308"></a><span class="ln">1308</span>          <span class="hljs-keyword">match</span> sid.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1309"></a><span class="ln">1309</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DockPanes</span>.<span class="hljs-title">SessionInView</span>
<a id="L1310"></a><span class="ln">1310</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DockPanes</span>.<span class="hljs-title">NoSessionInView</span>
<a id="L1311"></a><span class="ln">1311</span>        <span class="hljs-keyword">let</span> sessionWorkflow <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkflow</span> sessionId
<a id="L1312"></a><span class="ln">1312</span>        <span class="hljs-keyword">let</span> resolved <span class="hljs-symbol">=</span> liveBindingsResolved sessionWorkflow workingDir tab
<a id="L1313"></a><span class="ln">1313</span>        <span class="hljs-comment">// The view button and panel exist for a session whose view they would change.</span>
<a id="L1314"></a><span class="ln">1314</span>        <span class="hljs-keyword">let</span> controls <span class="hljs-symbol">=</span>
<a id="L1315"></a><span class="ln">1315</span>          <span class="hljs-keyword">match</span> session <span class="hljs-keyword">with</span>
<a id="L1316"></a><span class="ln">1316</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">DockPanes</span>.<span class="hljs-title">SessionInView</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1317"></a><span class="ln">1317</span>            <span class="hljs-keyword">let</span> viewControls <span class="hljs-symbol">=</span> <span class="hljs-title">LiveBindingsViewPanel</span>.renderFor (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) (<span class="hljs-title">SageFs</span>.<span class="hljs-title">ViewWorkflow</span>.ofSessionWorkflow sessionWorkflow) tab resolved
<a id="L1318"></a><span class="ln">1318</span>            <span class="hljs-comment">// The Watch tab&#39;s list is read from the same layers as the view, and answered from the values this push already holds.</span>
<a id="L1319"></a><span class="ln">1319</span>            <span class="hljs-keyword">let</span> mode, walk <span class="hljs-symbol">=</span>
<a id="L1320"></a><span class="ln">1320</span>              <span class="hljs-keyword">match</span> bindingsSource <span class="hljs-keyword">with</span>
<a id="L1321"></a><span class="ln">1321</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">WalkedBindings</span> walked <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ValueWalk</span>.toWalkMode walked.<span class="hljs-title">Notes</span>.<span class="hljs-title">Mode</span>, <span class="hljs-title">Some</span> walked.<span class="hljs-title">Snapshot</span>
<a id="L1322"></a><span class="ln">1322</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">PrintedBindings</span> _
<a id="L1323"></a><span class="ln">1323</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">NothingBound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveValueTree</span>.<span class="hljs-title">WalkMode</span>.<span class="hljs-title">Safe</span>, <span class="hljs-title">None</span>
<a id="L1324"></a><span class="ln">1324</span>            <span class="hljs-comment">// What moved since the comparison point the loop took when it last settled green. Drawing only reads it.</span>
<a id="L1325"></a><span class="ln">1325</span>            <span class="hljs-keyword">let</span> sinceGreen <span class="hljs-symbol">=</span>
<a id="L1326"></a><span class="ln">1326</span>              <span class="hljs-keyword">match</span> walk <span class="hljs-keyword">with</span>
<a id="L1327"></a><span class="ln">1327</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> snapshot <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveBindingsSinceGreen</span>.said (q.<span class="hljs-title">GetSinceGreen</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)) snapshot
<a id="L1328"></a><span class="ln">1328</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveBindingsViewPanel</span>.<span class="hljs-title">GreenSaid</span>.<span class="hljs-title">NoGreenSettleYet</span>
<a id="L1329"></a><span class="ln">1329</span>            <span class="hljs-title">Some</span> { viewControls <span class="hljs-keyword">with</span> <span class="hljs-title">Watch</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveBindingsWatch</span>.partsFor (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) (liveBindingsViewPaths workingDir) mode walk; <span class="hljs-title">Formats</span> <span class="hljs-symbol">=</span> look.<span class="hljs-title">Formats</span>; <span class="hljs-title">Freshness</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveBindingsViewPanel</span>.<span class="hljs-title">LoopSaid</span>.ofActivity (q.<span class="hljs-title">GetLiveTestActivity</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)) (q.<span class="hljs-title">GetBufferStanding</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)); <span class="hljs-title">SinceGreen</span> <span class="hljs-symbol">=</span> sinceGreen }
<a id="L1330"></a><span class="ln">1330</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">DockPanes</span>.<span class="hljs-title">NoSessionInView</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1331"></a><span class="ln">1331</span>        <span class="hljs-title">LiveBindingsDock</span>.renderDockWithRemedy
<a id="L1332"></a><span class="ln">1332</span>          (<span class="hljs-title">RebuildRemedy</span>.paneNote remedy)
<a id="L1333"></a><span class="ln">1333</span>          resolved.<span class="hljs-title">View</span>
<a id="L1334"></a><span class="ln">1334</span>          controls
<a id="L1335"></a><span class="ln">1335</span>          tweakView
<a id="L1336"></a><span class="ln">1336</span>          session
<a id="L1337"></a><span class="ln">1337</span>          (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)
<a id="L1338"></a><span class="ln">1338</span>          bindingsSource
<a id="L1339"></a><span class="ln">1339</span>          (q.<span class="hljs-title">GetAppOutput</span> sessionId)
<a id="L1340"></a><span class="ln">1340</span>      <span class="hljs-keyword">let</span> liveTestingPanel <span class="hljs-symbol">=</span> renderLiveTestingPanel (q.<span class="hljs-title">GetLiveTestActivity</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId))
<a id="L1341"></a><span class="ln">1341</span>      <span class="hljs-keyword">let</span> alarmPanel <span class="hljs-symbol">=</span> renderAlarmBanner (infra.<span class="hljs-title">SystemAlarmBuffer</span>.<span class="hljs-title">Value</span>)
<a id="L1342"></a><span class="ln">1342</span>      <span class="hljs-comment">// The viewed session&#39;s verdict used to be computed and discarded; render it under the tabline.</span>
<a id="L1343"></a><span class="ln">1343</span>      <span class="hljs-keyword">let</span> daemonHealthPanel <span class="hljs-symbol">=</span> renderSessionHealthLine viewedHealth
<a id="L1344"></a><span class="ln">1344</span>      <span class="hljs-comment">// Friction review panel — local store only. Built server-side so the</span>
<a id="L1345"></a><span class="ln">1345</span>      <span class="hljs-comment">// client never assembles raw telemetry. The read is synchronous SQLite;</span>
<a id="L1346"></a><span class="ln">1346</span>      <span class="hljs-comment">// an SSE stream reuses its last-built panel within the worker-data TTL</span>
<a id="L1347"></a><span class="ln">1347</span>      <span class="hljs-comment">// (the view only changes via friction-tool events that arrive through</span>
<a id="L1348"></a><span class="ln">1348</span>      <span class="hljs-comment">// their own push path, and the render-diff guard prevents stale sends).</span>
<a id="L1349"></a><span class="ln">1349</span>      <span class="hljs-comment">// The decision comes first: a tab that did not ask for the panel gets no read at all. Measured on a store at its</span>
<a id="L1350"></a><span class="ln">1350</span>      <span class="hljs-comment">// 5000-row cap, the build took about 35 to 55 ms per snapshot, and `PanelVisibility.apply` threw it away.</span>
<a id="L1351"></a><span class="ln">1351</span>      <span class="hljs-keyword">let</span> frictionPanelTask <span class="hljs-symbol">=</span>
<a id="L1352"></a><span class="ln">1352</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">PanelContext</span>.frictionPresence frictionOptIn, cachedWorkerData <span class="hljs-keyword">with</span>
<a id="L1353"></a><span class="ln">1353</span>        <span class="hljs-symbol">|</span> (<span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> _), _ <span class="hljs-symbol">-&gt;</span>
<a id="L1354"></a><span class="ln">1354</span>          <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> (<span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionPanel</span> ] [])
<a id="L1355"></a><span class="ln">1355</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>, <span class="hljs-title">Some</span> cache <span class="hljs-symbol">-&gt;</span>
<a id="L1356"></a><span class="ln">1356</span>          <span class="hljs-keyword">match</span> cache.<span class="hljs-title">FrictionPanel</span> <span class="hljs-keyword">with</span>
<a id="L1357"></a><span class="ln">1357</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> panel <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> panel
<a id="L1358"></a><span class="ln">1358</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span> (<span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionPanel</span> ] [])
<a id="L1359"></a><span class="ln">1359</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1360"></a><span class="ln">1360</span>          task {
<a id="L1361"></a><span class="ln">1361</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> frictionStore <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetFrictionStore</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L1362"></a><span class="ln">1362</span>            <span class="hljs-keyword">match</span> frictionStore <span class="hljs-keyword">with</span>
<a id="L1363"></a><span class="ln">1363</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionPanel</span> ] []
<a id="L1364"></a><span class="ln">1364</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> store <span class="hljs-symbol">-&gt;</span>
<a id="L1365"></a><span class="ln">1365</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> reportResult <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">McpFrictionRecorder</span>.<span class="hljs-title">Recorder</span>.reportDirect store <span class="hljs-title">None</span>
<a id="L1366"></a><span class="ln">1366</span>              <span class="hljs-keyword">let</span> historyResult <span class="hljs-symbol">=</span> store.<span class="hljs-title">ListSentReports</span> ()
<a id="L1367"></a><span class="ln">1367</span>              <span class="hljs-keyword">match</span> reportResult, historyResult <span class="hljs-keyword">with</span>
<a id="L1368"></a><span class="ln">1368</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> bundle, <span class="hljs-title">Ok</span> history <span class="hljs-symbol">-&gt;</span>
<a id="L1369"></a><span class="ln">1369</span>                <span class="hljs-comment">// Brief B8: thread the ObservedSignals bundle B7 already</span>
<a id="L1370"></a><span class="ln">1370</span>                <span class="hljs-comment">// computed (reportDirect ran ObservedFriction.detectAll once)</span>
<a id="L1371"></a><span class="ln">1371</span>                <span class="hljs-comment">// straight into the view — this is the single required</span>
<a id="L1372"></a><span class="ln">1372</span>                <span class="hljs-comment">// one-argument addition at this call site; no other logic</span>
<a id="L1373"></a><span class="ln">1373</span>                <span class="hljs-comment">// here changes.</span>
<a id="L1374"></a><span class="ln">1374</span>                <span class="hljs-keyword">let</span> view <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionReviewView</span>.build bundle.<span class="hljs-title">Report</span> bundle.<span class="hljs-title">ObservedSignals</span> history
<a id="L1375"></a><span class="ln">1375</span>                <span class="hljs-keyword">return</span> renderFrictionPanel view
<a id="L1376"></a><span class="ln">1376</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionPanel</span> ] []
<a id="L1377"></a><span class="ln">1377</span>          }
<a id="L1378"></a><span class="ln">1378</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> frictionPanel <span class="hljs-symbol">=</span> frictionPanelTask
<a id="L1379"></a><span class="ln">1379</span>      <span class="hljs-keyword">let</span> evalToPixelP50Ms, evalToPixelP99Ms <span class="hljs-symbol">=</span> evalToPixelPercentiles ()
<a id="L1380"></a><span class="ln">1380</span>      <span class="hljs-comment">// Wait-free (D4): dereferences the published frame pointer, no IO, no</span>
<a id="L1381"></a><span class="ln">1381</span>      <span class="hljs-comment">// mailbox round-trip — cheap enough to call on every push. The lane</span>
<a id="L1382"></a><span class="ln">1382</span>      <span class="hljs-comment">// view (&#167;6.5) is rendered as a sibling, not folded into</span>
<a id="L1383"></a><span class="ln">1383</span>      <span class="hljs-comment">// renderCohortPanel itself — see renderCohortLanesPanel&#39;s doc comment.</span>
<a id="L1384"></a><span class="ln">1384</span>      <span class="hljs-keyword">let</span> cohortPanel <span class="hljs-symbol">=</span>
<a id="L1385"></a><span class="ln">1385</span>        <span class="hljs-title">Elem</span>.div [] [
<a id="L1386"></a><span class="ln">1386</span>          renderCohortPanelFor (infra.<span class="hljs-title">ReadHolderSilence</span> ()) <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> (infra.<span class="hljs-title">ReadCohortFrame</span> ())
<a id="L1387"></a><span class="ln">1387</span>          renderCohortLanesPanel (infra.<span class="hljs-title">ReadCohortLedger</span> ())
<a id="L1388"></a><span class="ln">1388</span>          renderTrunkPanel (infra.<span class="hljs-title">ReadTrunk</span> ())
<a id="L1389"></a><span class="ln">1389</span>        ]
<a id="L1390"></a><span class="ln">1390</span>      <span class="hljs-comment">// What the header says about the viewed session: the card&#39;s own display status (its colour, and the reason when it</span>
<a id="L1391"></a><span class="ln">1391</span>      <span class="hljs-comment">// faulted) beside the daemon&#39;s coarse state words. A session the list does not hold falls back to the state alone.</span>
<a id="L1392"></a><span class="ln">1392</span>      <span class="hljs-keyword">let</span> inView <span class="hljs-symbol">=</span>
<a id="L1393"></a><span class="ln">1393</span>        <span class="hljs-keyword">let</span> display <span class="hljs-symbol">=</span>
<a id="L1394"></a><span class="ln">1394</span>          sessions
<a id="L1395"></a><span class="ln">1395</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L1396"></a><span class="ln">1396</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-title">SessionDisplay</span>.displayStatus <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>)
<a id="L1397"></a><span class="ln">1397</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">SessionDisplayStatus</span>.ofSessionState state)
<a id="L1398"></a><span class="ln">1398</span>        <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(state, display, readiness)
<a id="L1399"></a><span class="ln">1399</span>      <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span> <span class="hljs-symbol">=</span> {
<a id="L1400"></a><span class="ln">1400</span>                <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> infra.<span class="hljs-title">Version</span>
<a id="L1401"></a><span class="ln">1401</span>                <span class="hljs-title">InView</span> <span class="hljs-symbol">=</span> inView
<a id="L1402"></a><span class="ln">1402</span>                <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L1403"></a><span class="ln">1403</span>                <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> workingDir
<a id="L1404"></a><span class="ln">1404</span>                <span class="hljs-title">WarmupProgress</span> <span class="hljs-symbol">=</span> warmupProgress
<a id="L1405"></a><span class="ln">1405</span>                <span class="hljs-title">WorkflowLabel</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkflow</span> sessionId <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.label
<a id="L1406"></a><span class="ln">1406</span>                <span class="hljs-title">EvalStats</span> <span class="hljs-symbol">=</span> evalStatsView
<a id="L1407"></a><span class="ln">1407</span>                <span class="hljs-title">AlarmPanel</span> <span class="hljs-symbol">=</span> alarmPanel
<a id="L1408"></a><span class="ln">1408</span>                <span class="hljs-title">DaemonHealth</span> <span class="hljs-symbol">=</span> daemonHealthPanel
<a id="L1409"></a><span class="ln">1409</span>                <span class="hljs-title">FailureNarrativesPanel</span> <span class="hljs-symbol">=</span> failureNarrativesPanel
<a id="L1410"></a><span class="ln">1410</span>                <span class="hljs-title">DiagnosticsPanel</span> <span class="hljs-symbol">=</span> diagnosticsPanel
<a id="L1411"></a><span class="ln">1411</span>                <span class="hljs-title">FilmstripPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1412"></a><span class="ln">1412</span>                <span class="hljs-title">ThemeName</span> <span class="hljs-symbol">=</span> themeName
<a id="L1413"></a><span class="ln">1413</span>                <span class="hljs-title">ConnectionLabel</span> <span class="hljs-symbol">=</span> connectionLabel
<a id="L1414"></a><span class="ln">1414</span>                <span class="hljs-title">HotReloadPanel</span> <span class="hljs-symbol">=</span> hrPanel
<a id="L1415"></a><span class="ln">1415</span>                <span class="hljs-title">LiveTestingPanel</span> <span class="hljs-symbol">=</span> liveTestingPanel
<a id="L1416"></a><span class="ln">1416</span>                <span class="hljs-title">SessionContextPanel</span> <span class="hljs-symbol">=</span> scPanel
<a id="L1417"></a><span class="ln">1417</span>                <span class="hljs-title">OutputPanel</span> <span class="hljs-symbol">=</span> outputPanel
<a id="L1418"></a><span class="ln">1418</span>                <span class="hljs-title">SessionsPanel</span> <span class="hljs-symbol">=</span> sessionsPanel
<a id="L1419"></a><span class="ln">1419</span>                <span class="hljs-title">SessionPicker</span> <span class="hljs-symbol">=</span> sessionPicker
<a id="L1420"></a><span class="ln">1420</span>                <span class="hljs-title">ThemePicker</span> <span class="hljs-symbol">=</span> renderThemePicker themeName
<a id="L1421"></a><span class="ln">1421</span>                <span class="hljs-title">ThemeVars</span> <span class="hljs-symbol">=</span> renderThemeVars themeName
<a id="L1422"></a><span class="ln">1422</span>                <span class="hljs-title">BindingsPanel</span> <span class="hljs-symbol">=</span> bindingsPanel
<a id="L1423"></a><span class="ln">1423</span>                <span class="hljs-title">FrictionPanel</span> <span class="hljs-symbol">=</span> frictionPanel
<a id="L1424"></a><span class="ln">1424</span>                <span class="hljs-title">CohortPanel</span> <span class="hljs-symbol">=</span> cohortPanel
<a id="L1425"></a><span class="ln">1425</span>                <span class="hljs-title">HygienePanel</span> <span class="hljs-symbol">=</span> renderHygienePanel (<span class="hljs-title">HygieneService</span>.viewFor workingDir)
<a id="L1426"></a><span class="ln">1426</span>                <span class="hljs-title">ActiveProject</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionActiveProject</span> sessionId
<a id="L1427"></a><span class="ln">1427</span>                <span class="hljs-title">ProjectRoles</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionProjectRoles</span> sessionId
<a id="L1428"></a><span class="ln">1428</span>                <span class="hljs-title">App</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionApp</span> sessionId
<a id="L1429"></a><span class="ln">1429</span>                <span class="hljs-title">EvalToPixelP50Ms</span> <span class="hljs-symbol">=</span> evalToPixelP50Ms
<a id="L1430"></a><span class="ln">1430</span>                <span class="hljs-title">EvalToPixelP99Ms</span> <span class="hljs-symbol">=</span> evalToPixelP99Ms
<a id="L1431"></a><span class="ln">1431</span>              }
<a id="L1432"></a><span class="ln">1432</span>      <span class="hljs-keyword">return</span> { <span class="hljs-title">Snapshot</span> <span class="hljs-symbol">=</span> snap; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId; <span class="hljs-title">ThemeName</span> <span class="hljs-symbol">=</span> themeName; <span class="hljs-title">Worker</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId; <span class="hljs-title">EvalStats</span> <span class="hljs-symbol">=</span> stats; <span class="hljs-title">HotReloadState</span> <span class="hljs-symbol">=</span> hrState; <span class="hljs-title">WarmupContext</span> <span class="hljs-symbol">=</span> wCtx; <span class="hljs-title">FrictionPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> frictionPanel } }
<a id="L1433"></a><span class="ln">1433</span>    }
<a id="L1434"></a><span class="ln">1434</span>  
<a id="L1435"></a><span class="ln">1435</span>  <span class="hljs-comment">/// Standalone entry point for callers that do not already have a fresh session list in hand (tests, one-off callers): it fetches the</span>
<a id="L1436"></a><span class="ln">1436</span>  <span class="hljs-comment">/// list once, whatever `input.Sessions` holds, and builds with it.</span>
<a id="L1437"></a><span class="ln">1437</span>  <span class="hljs-keyword">let</span> buildDashboardSnapshot (input<span class="hljs-symbol">:</span> <span class="hljs-title">SnapshotInput</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SnapshotBuilt</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1438"></a><span class="ln">1438</span>    task {
<a id="L1439"></a><span class="ln">1439</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> input.<span class="hljs-title">Queries</span>.<span class="hljs-title">GetAllSessions</span> ()
<a id="L1440"></a><span class="ln">1440</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> buildDashboardSnapshotWithSessions { input <span class="hljs-keyword">with</span> <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> sessions }
<a id="L1441"></a><span class="ln">1441</span>    }
<a id="L1442"></a><span class="ln">1442</span>  
<a id="L1443"></a><span class="ln">1443</span>  <span class="hljs-comment">/// Build the full-shell dashboard snapshot for the &quot;no session in play&quot; state:</span>
<a id="L1444"></a><span class="ln">1444</span>  <span class="hljs-comment">/// the complete dashboard chrome (header, daemon health, sidebar Sessions panel,</span>
<a id="L1445"></a><span class="ln">1445</span>  <span class="hljs-comment">/// New Session panel, statusline) renders ALWAYS — only the main-area content</span>
<a id="L1446"></a><span class="ln">1446</span>  <span class="hljs-comment">/// differs. With no session to view, the main area shows the session picker</span>
<a id="L1447"></a><span class="ln">1447</span>  <span class="hljs-comment">/// (with Resume Previous) instead of a session&#39;s output.</span>
<a id="L1448"></a><span class="ln">1448</span>  <span class="hljs-comment">///</span>
<a id="L1449"></a><span class="ln">1449</span>  <span class="hljs-comment">/// This is the same full shell `buildDashboardSnapshot` produces for a session;</span>
<a id="L1450"></a><span class="ln">1450</span>  <span class="hljs-comment">/// session-dependent panels use their empty variants. It must NEVER render a</span>
<a id="L1451"></a><span class="ln">1451</span>  <span class="hljs-comment">/// bare picker fragment — an empty #main outside this shell is what caused the</span>
<a id="L1452"></a><span class="ln">1452</span>  <span class="hljs-comment">/// 0.6.460 blank screen (PatchElementsNoTargetsFound), and a bare-picker page</span>
<a id="L1453"></a><span class="ln">1453</span>  <span class="hljs-comment">/// is what hid the Sessions sidebar in 0.6.470.</span>
<a id="L1454"></a><span class="ln">1454</span>  <span class="hljs-comment">///</span>
<a id="L1455"></a><span class="ln">1455</span>  <span class="hljs-comment">/// `sessions` is a parameter rather than an internal fetch for the same</span>
<a id="L1456"></a><span class="ln">1456</span>  <span class="hljs-comment">/// reason as `buildDashboardSnapshotWithSessions`: the SSE push loop already</span>
<a id="L1457"></a><span class="ln">1457</span>  <span class="hljs-comment">/// fetched a fresh list this tick to reconcile the viewed session, and must</span>
<a id="L1458"></a><span class="ln">1458</span>  <span class="hljs-comment">/// not pay for a second `GetAllSessions` read to build the sidebar cards.</span>
<a id="L1459"></a><span class="ln">1459</span>  <span class="hljs-comment">///</span>
<a id="L1460"></a><span class="ln">1460</span>  <span class="hljs-comment">/// `previousSort` is this CONNECTION&#39;s chosen &quot;Resume Previous&quot; order —</span>
<a id="L1461"></a><span class="ln">1461</span>  <span class="hljs-comment">/// read by the caller from `previousSessionSortByClient` (keyed by page</span>
<a id="L1462"></a><span class="ln">1462</span>  <span class="hljs-comment">/// client id, same convention as `currentSessionOpt`/`ConnectionChannels`),</span>
<a id="L1463"></a><span class="ln">1463</span>  <span class="hljs-comment">/// never a daemon global, so one tab&#39;s sort choice can never leak into</span>
<a id="L1464"></a><span class="ln">1464</span>  <span class="hljs-comment">/// another tab&#39;s picker. `buildNoSessionSnapshotWithSessions` below is the</span>
<a id="L1465"></a><span class="ln">1465</span>  <span class="hljs-comment">/// Recent-default compat entry point for callers with no such choice.</span>
<a id="L1466"></a><span class="ln">1466</span>  <span class="hljs-keyword">let</span> buildNoSessionSnapshotWithSessionsSorted
<a id="L1467"></a><span class="ln">1467</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L1468"></a><span class="ln">1468</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L1469"></a><span class="ln">1469</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L1470"></a><span class="ln">1470</span>    (previousSort<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>)
<a id="L1471"></a><span class="ln">1471</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DashboardSnapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1472"></a><span class="ln">1472</span>    task {
<a id="L1473"></a><span class="ln">1473</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> previous <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetPreviousSessions</span> ()
<a id="L1474"></a><span class="ln">1474</span>      <span class="hljs-comment">// The sidebar MUST list the live sessions (so a session created while</span>
<a id="L1475"></a><span class="ln">1475</span>      <span class="hljs-comment">// viewing the picker is clickable without a page reload), mirroring the</span>
<a id="L1476"></a><span class="ln">1476</span>      <span class="hljs-comment">// enrichment buildOutputPanelsFrom applies to the session view&#39;s sidebar.</span>
<a id="L1477"></a><span class="ln">1477</span>      <span class="hljs-comment">// The same typed cards the session view lists (Stopped filtered out).</span>
<a id="L1478"></a><span class="ln">1478</span>      <span class="hljs-comment">// No session is in play here, so there is nothing to classify — every</span>
<a id="L1479"></a><span class="ln">1479</span>      <span class="hljs-comment">// card is best-effort (warmup = None), same as buildSessionCards.</span>
<a id="L1480"></a><span class="ln">1480</span>      <span class="hljs-keyword">let</span> liveRows <span class="hljs-symbol">=</span> buildSessionCardsFrom q (infra.<span class="hljs-title">Teardowns</span>.<span class="hljs-title">Current</span> ()) <span class="hljs-title">None</span> sessions
<a id="L1481"></a><span class="ln">1481</span>      <span class="hljs-keyword">let</span> daemonHealth <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetDaemonHealth</span>()
<a id="L1482"></a><span class="ln">1482</span>      <span class="hljs-comment">// The daemon-health bar is gone from the dashboard — the Settings page keeps its own view.</span>
<a id="L1483"></a><span class="ln">1483</span>      <span class="hljs-keyword">let</span> daemonHealthPanel <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1484"></a><span class="ln">1484</span>      <span class="hljs-comment">// No session in view, so no session&#39;s failures to show.</span>
<a id="L1485"></a><span class="ln">1485</span>      <span class="hljs-keyword">let</span> failureNarrativesPanel <span class="hljs-symbol">=</span>
<a id="L1486"></a><span class="ln">1486</span>        renderFailureNarratives (<span class="hljs-title">FailureNarrativesPanelView</span>.fromNarratives [])
<a id="L1487"></a><span class="ln">1487</span>      <span class="hljs-keyword">let</span> diagnosticsPanel <span class="hljs-symbol">=</span> renderCurrentDiagnostics (q.<span class="hljs-title">GetCurrentDiagnostics</span>())
<a id="L1488"></a><span class="ln">1488</span>      <span class="hljs-comment">// Filmstrip panel removed from the UI (pushed the UI down for low-value</span>
<a id="L1489"></a><span class="ln">1489</span>      <span class="hljs-comment">// per-eval history); don&#39;t spend the per-push GetFilmstripEntries work.</span>
<a id="L1490"></a><span class="ln">1490</span>      <span class="hljs-keyword">let</span> connectionLabel <span class="hljs-symbol">=</span>
<a id="L1491"></a><span class="ln">1491</span>        <span class="hljs-keyword">match</span> infra.<span class="hljs-title">ConnectionTracker</span> <span class="hljs-keyword">with</span>
<a id="L1492"></a><span class="ln">1492</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> tracker <span class="hljs-symbol">-&gt;</span>
<a id="L1493"></a><span class="ln">1493</span>          <span class="hljs-keyword">let</span> counts <span class="hljs-symbol">=</span> tracker.<span class="hljs-title">GetAllCounts</span>()
<a id="L1494"></a><span class="ln">1494</span>          <span class="hljs-keyword">let</span> parts <span class="hljs-symbol">=</span>
<a id="L1495"></a><span class="ln">1495</span>            [ <span class="hljs-keyword">match</span> counts.<span class="hljs-title">Browsers</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d browser%s&quot;</span> counts.<span class="hljs-title">Browsers</span> (<span class="hljs-keyword">match</span> counts.<span class="hljs-title">Browsers</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1496"></a><span class="ln">1496</span>              <span class="hljs-keyword">match</span> counts.<span class="hljs-title">McpAgents</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d agent%s&quot;</span> counts.<span class="hljs-title">McpAgents</span> (<span class="hljs-keyword">match</span> counts.<span class="hljs-title">McpAgents</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1497"></a><span class="ln">1497</span>              <span class="hljs-keyword">match</span> counts.<span class="hljs-title">Terminals</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d terminal%s&quot;</span> counts.<span class="hljs-title">Terminals</span> (<span class="hljs-keyword">match</span> counts.<span class="hljs-title">Terminals</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> () ]
<a id="L1498"></a><span class="ln">1498</span>          <span class="hljs-keyword">match</span> parts.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1499"></a><span class="ln">1499</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;%d connected&quot;</span> tracker.<span class="hljs-title">TotalCount</span>)
<a id="L1500"></a><span class="ln">1500</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot; &#183; &quot;</span>, parts))
<a id="L1501"></a><span class="ln">1501</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1502"></a><span class="ln">1502</span>      <span class="hljs-comment">// No session in view: the activity across every live session&#39;s tests. An empty id names the</span>
<a id="L1503"></a><span class="ln">1503</span>      <span class="hljs-comment">// primary session&#39;s cycle alone, which reads off while another session is running tests, so</span>
<a id="L1504"></a><span class="ln">1504</span>      <span class="hljs-comment">// each live session is asked by its own id and the answers are rolled up.</span>
<a id="L1505"></a><span class="ln">1505</span>      <span class="hljs-keyword">let</span> liveTestingPanel <span class="hljs-symbol">=</span>
<a id="L1506"></a><span class="ln">1506</span>        liveRows
<a id="L1507"></a><span class="ln">1507</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> card <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetLiveTestActivity</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value card.<span class="hljs-title">Id</span>))
<a id="L1508"></a><span class="ln">1508</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestViewReads</span>.rollUpActivity
<a id="L1509"></a><span class="ln">1509</span>        <span class="hljs-symbol">|&gt;</span> renderLiveTestingPanel
<a id="L1510"></a><span class="ln">1510</span>      <span class="hljs-keyword">let</span> evalToPixelP50Ms, evalToPixelP99Ms <span class="hljs-symbol">=</span> evalToPixelPercentiles ()
<a id="L1511"></a><span class="ln">1511</span>      <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span> <span class="hljs-symbol">=</span> {
<a id="L1512"></a><span class="ln">1512</span>        <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> infra.<span class="hljs-title">Version</span>
<a id="L1513"></a><span class="ln">1513</span>        <span class="hljs-title">InView</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">NoSessionInPlay</span>
<a id="L1514"></a><span class="ln">1514</span>        <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1515"></a><span class="ln">1515</span>        <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1516"></a><span class="ln">1516</span>        <span class="hljs-title">WarmupProgress</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1517"></a><span class="ln">1517</span>        <span class="hljs-title">WorkflowLabel</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Interactive&quot;</span>
<a id="L1518"></a><span class="ln">1518</span>        <span class="hljs-title">EvalStats</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">AvgMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.notRun.<span class="hljs-title">TotalMilliseconds</span>; <span class="hljs-title">MinMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.notRun.<span class="hljs-title">TotalMilliseconds</span>; <span class="hljs-title">MaxMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.notRun.<span class="hljs-title">TotalMilliseconds</span>; <span class="hljs-title">Sparkline</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>; <span class="hljs-title">P50Ms</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">P95Ms</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span> }
<a id="L1519"></a><span class="ln">1519</span>        <span class="hljs-title">AlarmPanel</span> <span class="hljs-symbol">=</span> renderAlarmBanner (infra.<span class="hljs-title">SystemAlarmBuffer</span>.<span class="hljs-title">Value</span>)
<a id="L1520"></a><span class="ln">1520</span>        <span class="hljs-title">DaemonHealth</span> <span class="hljs-symbol">=</span> daemonHealthPanel
<a id="L1521"></a><span class="ln">1521</span>        <span class="hljs-title">FailureNarrativesPanel</span> <span class="hljs-symbol">=</span> failureNarrativesPanel
<a id="L1522"></a><span class="ln">1522</span>        <span class="hljs-title">DiagnosticsPanel</span> <span class="hljs-symbol">=</span> diagnosticsPanel
<a id="L1523"></a><span class="ln">1523</span>        <span class="hljs-title">FilmstripPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1524"></a><span class="ln">1524</span>        <span class="hljs-title">ThemeName</span> <span class="hljs-symbol">=</span> defaultThemeName
<a id="L1525"></a><span class="ln">1525</span>        <span class="hljs-title">ConnectionLabel</span> <span class="hljs-symbol">=</span> connectionLabel
<a id="L1526"></a><span class="ln">1526</span>        <span class="hljs-title">HotReloadPanel</span> <span class="hljs-symbol">=</span> renderHotReloadEmpty <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">NoSessionInView</span>
<a id="L1527"></a><span class="ln">1527</span>        <span class="hljs-title">LiveTestingPanel</span> <span class="hljs-symbol">=</span> liveTestingPanel
<a id="L1528"></a><span class="ln">1528</span>        <span class="hljs-title">SessionContextPanel</span> <span class="hljs-symbol">=</span> renderSessionContextEmpty <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">NoSessionInView</span>
<a id="L1529"></a><span class="ln">1529</span>        <span class="hljs-title">OutputPanel</span> <span class="hljs-symbol">=</span> renderOutputForSession <span class="hljs-string">&quot;&quot;</span> <span class="hljs-number">0</span> [] <span class="hljs-string">&quot;No session in play — create or resume one to start.&quot;</span>
<a id="L1530"></a><span class="ln">1530</span>        <span class="hljs-title">SessionsPanel</span> <span class="hljs-symbol">=</span> renderSessionsForSession <span class="hljs-string">&quot;&quot;</span> liveRows <span class="hljs-literal">false</span>
<a id="L1531"></a><span class="ln">1531</span>        <span class="hljs-comment">// The picker always shows in the no-session state (it is the &quot;no session</span>
<a id="L1532"></a><span class="ln">1532</span>        <span class="hljs-comment">// in play&quot; landing — Quick Start / Open Directory / Resume Previous),</span>
<a id="L1533"></a><span class="ln">1533</span>        <span class="hljs-comment">// while the sidebar lists the live sessions so any of them is one click</span>
<a id="L1534"></a><span class="ln">1534</span>        <span class="hljs-comment">// away. It stays visible even when sessions exist but none is selected.</span>
<a id="L1535"></a><span class="ln">1535</span>        <span class="hljs-title">SessionPicker</span> <span class="hljs-symbol">=</span> renderSessionPickerSorted previousSort previous
<a id="L1536"></a><span class="ln">1536</span>        <span class="hljs-title">ThemePicker</span> <span class="hljs-symbol">=</span> renderThemePicker defaultThemeName
<a id="L1537"></a><span class="ln">1537</span>        <span class="hljs-title">ThemeVars</span> <span class="hljs-symbol">=</span> renderThemeVars defaultThemeName
<a id="L1538"></a><span class="ln">1538</span>        <span class="hljs-title">BindingsPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveBindingsDock</span>.renderDock <span class="hljs-title">DockPanes</span>.<span class="hljs-title">NoSessionInView</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-title">LiveBindingsDock</span>.<span class="hljs-title">NothingBound</span>
<a id="L1539"></a><span class="ln">1539</span>        <span class="hljs-title">FrictionPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionPanel</span> ] []
<a id="L1540"></a><span class="ln">1540</span>        <span class="hljs-comment">// Cohort panel: only rendered when a session is selected (cohort data is</span>
<a id="L1541"></a><span class="ln">1541</span>        <span class="hljs-comment">// daemon-scoped and irrelevant without a session to scope it against).</span>
<a id="L1542"></a><span class="ln">1542</span>        <span class="hljs-title">CohortPanel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1543"></a><span class="ln">1543</span>        <span class="hljs-comment">// No session in view: the repository of the first live session, so the panel is there from the landing too.</span>
<a id="L1544"></a><span class="ln">1544</span>        <span class="hljs-title">HygienePanel</span> <span class="hljs-symbol">=</span>
<a id="L1545"></a><span class="ln">1545</span>          renderHygienePanel (
<a id="L1546"></a><span class="ln">1546</span>            <span class="hljs-title">HygieneService</span>.viewFor (
<a id="L1547"></a><span class="ln">1547</span>              <span class="hljs-keyword">match</span> firstLiveSession sessions <span class="hljs-keyword">with</span>
<a id="L1548"></a><span class="ln">1548</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sid
<a id="L1549"></a><span class="ln">1549</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>))
<a id="L1550"></a><span class="ln">1550</span>        <span class="hljs-title">ActiveProject</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1551"></a><span class="ln">1551</span>        <span class="hljs-title">ProjectRoles</span> <span class="hljs-symbol">=</span> []
<a id="L1552"></a><span class="ln">1552</span>        <span class="hljs-title">App</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">NotRunning</span>
<a id="L1553"></a><span class="ln">1553</span>        <span class="hljs-title">EvalToPixelP50Ms</span> <span class="hljs-symbol">=</span> evalToPixelP50Ms
<a id="L1554"></a><span class="ln">1554</span>        <span class="hljs-title">EvalToPixelP99Ms</span> <span class="hljs-symbol">=</span> evalToPixelP99Ms
<a id="L1555"></a><span class="ln">1555</span>      }
<a id="L1556"></a><span class="ln">1556</span>      <span class="hljs-keyword">return</span> snap
<a id="L1557"></a><span class="ln">1557</span>    }
<a id="L1558"></a><span class="ln">1558</span>  
<a id="L1559"></a><span class="ln">1559</span>  <span class="hljs-comment">/// Compat entry point for callers with no per-connection &quot;Resume Previous&quot;</span>
<a id="L1560"></a><span class="ln">1560</span>  <span class="hljs-comment">/// sort choice to thread through — defaults to `Recent`. The live push loop</span>
<a id="L1561"></a><span class="ln">1561</span>  <span class="hljs-comment">/// and teardown-to-picker path, which DO have a connection&#39;s remembered</span>
<a id="L1562"></a><span class="ln">1562</span>  <span class="hljs-comment">/// choice, call `buildNoSessionSnapshotWithSessionsSorted` directly.</span>
<a id="L1563"></a><span class="ln">1563</span>  <span class="hljs-keyword">let</span> buildNoSessionSnapshotWithSessions
<a id="L1564"></a><span class="ln">1564</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L1565"></a><span class="ln">1565</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L1566"></a><span class="ln">1566</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L1567"></a><span class="ln">1567</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DashboardSnapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1568"></a><span class="ln">1568</span>    buildNoSessionSnapshotWithSessionsSorted q infra sessions <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span>
<a id="L1569"></a><span class="ln">1569</span>  
<a id="L1570"></a><span class="ln">1570</span>  <span class="hljs-comment">/// Standalone entry point for callers that do not already have a fresh</span>
<a id="L1571"></a><span class="ln">1571</span>  <span class="hljs-comment">/// session list in hand — fetches once, then delegates to</span>
<a id="L1572"></a><span class="ln">1572</span>  <span class="hljs-comment">/// `buildNoSessionSnapshotWithSessions`. Only called from the initial GET</span>
<a id="L1573"></a><span class="ln">1573</span>  <span class="hljs-comment">/// render, which always mints a brand-new client id (no prior sort choice</span>
<a id="L1574"></a><span class="ln">1574</span>  <span class="hljs-comment">/// can exist for it yet), so it always renders the default order.</span>
<a id="L1575"></a><span class="ln">1575</span>  <span class="hljs-keyword">let</span> buildNoSessionSnapshot
<a id="L1576"></a><span class="ln">1576</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L1577"></a><span class="ln">1577</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L1578"></a><span class="ln">1578</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DashboardSnapshot</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1579"></a><span class="ln">1579</span>    task {
<a id="L1580"></a><span class="ln">1580</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L1581"></a><span class="ln">1581</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> buildNoSessionSnapshotWithSessions q infra sessions
<a id="L1582"></a><span class="ln">1582</span>    }
<a id="L1583"></a><span class="ln">1583</span>  
<a id="L1584"></a><span class="ln">1584</span>  <span class="hljs-comment">/// Create the SSE stream handler that pushes Elm state to the browser.</span>
<a id="L1585"></a><span class="ln">1585</span>  <span class="hljs-keyword">let</span> createStreamHandler
<a id="L1586"></a><span class="ln">1586</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L1587"></a><span class="ln">1587</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L1588"></a><span class="ln">1588</span>    (clientId<span class="hljs-symbol">:</span> string)
<a id="L1589"></a><span class="ln">1589</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L1590"></a><span class="ln">1590</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L1591"></a><span class="ln">1591</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Instrumentation</span>.sseConnectionsActive.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L1592"></a><span class="ln">1592</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L1593"></a><span class="ln">1593</span>  
<a id="L1594"></a><span class="ln">1594</span>      <span class="hljs-comment">// The viewing session for this connection is driven by the browser&#39;s</span>
<a id="L1595"></a><span class="ln">1595</span>      <span class="hljs-comment">// `viewingSessionId` signal, NOT a URL query parameter. It starts at the</span>
<a id="L1596"></a><span class="ln">1596</span>      <span class="hljs-comment">// same server-side default as the initial render (first available session,</span>
<a id="L1597"></a><span class="ln">1597</span>      <span class="hljs-comment">// or the picker when none exist) and is re-targeted whenever the signal</span>
<a id="L1598"></a><span class="ln">1598</span>      <span class="hljs-comment">// changes via dashboard POST handlers (RetargetView on this channel).</span>
<a id="L1599"></a><span class="ln">1599</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L1600"></a><span class="ln">1600</span>      <span class="hljs-comment">// Default to the first LIVE session (mirrors the initial GET); reconcileViewing</span>
<a id="L1601"></a><span class="ln">1601</span>      <span class="hljs-comment">// re-checks on every push, so a session created later still gets picked up.</span>
<a id="L1602"></a><span class="ln">1602</span>      <span class="hljs-keyword">let</span> defaultViewingSession <span class="hljs-symbol">=</span> firstLiveSession sessions
<a id="L1603"></a><span class="ln">1603</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> currentSessionOpt <span class="hljs-symbol">=</span> defaultViewingSession
<a id="L1604"></a><span class="ln">1604</span>      <span class="hljs-comment">// The time-scrubber&#39;s per-tab `Viewing` (&#167;6.5, Phase 2 item 16): `None`</span>
<a id="L1605"></a><span class="ln">1605</span>      <span class="hljs-comment">// (the default) means this tab renders the live cohort frame; `Some seq`</span>
<a id="L1606"></a><span class="ln">1606</span>      <span class="hljs-comment">// means it has scrubbed to that past ledger seq. Independent of session</span>
<a id="L1607"></a><span class="ln">1607</span>      <span class="hljs-comment">// retargeting — the cohort is daemon-scoped, not session-scoped (D4), so</span>
<a id="L1608"></a><span class="ln">1608</span>      <span class="hljs-comment">// switching the viewed SESSION never resets a scrub, and scrubbing never</span>
<a id="L1609"></a><span class="ln">1609</span>      <span class="hljs-comment">// affects any other connection&#39;s `currentCohortViewingSeq`.</span>
<a id="L1610"></a><span class="ln">1610</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> currentCohortViewingSeq <span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>.ledgerSeq<span class="hljs-symbol">&gt;</span> option <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1611"></a><span class="ln">1611</span>      <span class="hljs-keyword">let</span> currentSessionStr <span class="hljs-symbol">=</span> currentSessionOpt <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L1612"></a><span class="ln">1612</span>      infra.<span class="hljs-title">ConnectionTracker</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Register</span>(clientId, <span class="hljs-title">Browser</span>, currentSessionStr))
<a id="L1613"></a><span class="ln">1613</span>      <span class="hljs-comment">// A dashboard tab is a member too (sagefs-multiagent-vision.md &#167;4.1):</span>
<a id="L1614"></a><span class="ln">1614</span>      <span class="hljs-comment">// record it in the SAME ActivityTracker instance MCP occupancy reads</span>
<a id="L1615"></a><span class="ln">1615</span>      <span class="hljs-comment">// (DaemonMode.fs threads one shared Tracker into both McpContext and</span>
<a id="L1616"></a><span class="ln">1616</span>      <span class="hljs-comment">// DashboardInfra), keyed by MemberId.Browser so it can never collide</span>
<a id="L1617"></a><span class="ln">1617</span>      <span class="hljs-comment">// with — or be evicted by — an MCP connection&#39;s identity.</span>
<a id="L1618"></a><span class="ln">1618</span>      infra.<span class="hljs-title">ActivityTracker</span>
<a id="L1619"></a><span class="ln">1619</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> tracker <span class="hljs-symbol">-&gt;</span>
<a id="L1620"></a><span class="ln">1620</span>        <span class="hljs-title">AgentActivityTracker</span>.recordToolCall
<a id="L1621"></a><span class="ln">1621</span>          tracker (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.<span class="hljs-title">Browser</span> clientId))
<a id="L1622"></a><span class="ln">1622</span>          currentSessionStr <span class="hljs-title">None</span> <span class="hljs-title">None</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>)
<a id="L1623"></a><span class="ln">1623</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastSessionId <span class="hljs-symbol">=</span> currentSessionOpt <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.newId ())
<a id="L1624"></a><span class="ln">1624</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastWorkingDir <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1625"></a><span class="ln">1625</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastThemeName <span class="hljs-symbol">=</span> defaultThemeName
<a id="L1626"></a><span class="ln">1626</span>      <span class="hljs-comment">// No-change suppression: the last #main HTML actually sent on this stream.</span>
<a id="L1627"></a><span class="ln">1627</span>      <span class="hljs-comment">// pushState renders the full snapshot on every tick (state reads are cheap),</span>
<a id="L1628"></a><span class="ln">1628</span>      <span class="hljs-comment">// but the SSE morph only fires when the rendered HTML differs — a poll tick</span>
<a id="L1629"></a><span class="ln">1629</span>      <span class="hljs-comment">// with nothing changed sends zero payload bytes instead of a full fat morph.</span>
<a id="L1630"></a><span class="ln">1630</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastPushedMain <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1631"></a><span class="ln">1631</span>      <span class="hljs-comment">// Disconnect-indicator heartbeat (todo-dashboard-disconnect-indicator.md):</span>
<a id="L1632"></a><span class="ln">1632</span>      <span class="hljs-comment">// the last time this connection patched `DashboardConnection.HeartbeatSignal`.</span>
<a id="L1633"></a><span class="ln">1633</span>      <span class="hljs-comment">// Gates `sendHeartbeatIfDue` below to the named `Timeouts.dashboardHeartbeat`</span>
<a id="L1634"></a><span class="ln">1634</span>      <span class="hljs-comment">// cadence, independent of render/state-change traffic — the whole point is</span>
<a id="L1635"></a><span class="ln">1635</span>      <span class="hljs-comment">// that it fires even on a tick the no-change guard suppresses.</span>
<a id="L1636"></a><span class="ln">1636</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastHeartbeatAt <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">MinValue</span>
<a id="L1637"></a><span class="ln">1637</span>      <span class="hljs-comment">// The telemetry value (MB) this connection last patched, by signal name: a value that has not moved</span>
<a id="L1638"></a><span class="ln">1638</span>      <span class="hljs-comment">// is not sent again. See `sendTelemetryIfChanged`.</span>
<a id="L1639"></a><span class="ln">1639</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastTelemetry <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L1640"></a><span class="ln">1640</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> telemetryFailureLog <span class="hljs-symbol">=</span> <span class="hljs-title">TelemetryFailureLog</span>.<span class="hljs-title">NotYetSaid</span>
<a id="L1641"></a><span class="ln">1641</span>      <span class="hljs-comment">// Render-skip guard (roast-6 Finding #10): renderMainContent/renderNode</span>
<a id="L1642"></a><span class="ln">1642</span>      <span class="hljs-comment">// are the expensive part of a tick — a snapshot structurally identical</span>
<a id="L1643"></a><span class="ln">1643</span>      <span class="hljs-comment">// to the one this connection last rendered never reaches them at all.</span>
<a id="L1644"></a><span class="ln">1644</span>      <span class="hljs-comment">// See SnapshotRenderGuard above for why this is safe alongside the</span>
<a id="L1645"></a><span class="ln">1645</span>      <span class="hljs-comment">// byte-compare (`lastPushedMain`) guard, which stays as a cheap,</span>
<a id="L1646"></a><span class="ln">1646</span>      <span class="hljs-comment">// independent safety net right before the send.</span>
<a id="L1647"></a><span class="ln">1647</span>      <span class="hljs-comment">// The panel layout is part of what a tick draws, so it is part of what the guard compares: a layout edit with an unchanged</span>
<a id="L1648"></a><span class="ln">1648</span>      <span class="hljs-comment">// snapshot must still render.</span>
<a id="L1649"></a><span class="ln">1649</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> renderMemory <span class="hljs-symbol">:</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DashboardSnapshot</span> <span class="hljs-symbol">*</span> <span class="hljs-title">PaneMenuView</span>.<span class="hljs-title">PaneLayoutView</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial
<a id="L1650"></a><span class="ln">1650</span>      <span class="hljs-comment">// Worker-data cache: the three worker HTTP fetches (eval stats, hot-reload</span>
<a id="L1651"></a><span class="ln">1651</span>      <span class="hljs-comment">// state, warmup context) are the dominant per-push cost. In poll mode</span>
<a id="L1652"></a><span class="ln">1652</span>      <span class="hljs-comment">// (StateChanged = None) pushState fires every second; reusing the last</span>
<a id="L1653"></a><span class="ln">1653</span>      <span class="hljs-comment">// fetch for up to `workerDataTtlMs` keeps unchanged ticks cheap. The</span>
<a id="L1654"></a><span class="ln">1654</span>      <span class="hljs-comment">// render-diff guard below means a reused cache can never SEND stale HTML —</span>
<a id="L1655"></a><span class="ln">1655</span>      <span class="hljs-comment">// a tick whose rendered output differs still morphs. Real worker changes</span>
<a id="L1656"></a><span class="ln">1656</span>      <span class="hljs-comment">// also arrive as state events in the wired (event) mode; there the push is</span>
<a id="L1657"></a><span class="ln">1657</span>      <span class="hljs-comment">// event-driven and the TTL is short enough that the change is reflected on</span>
<a id="L1658"></a><span class="ln">1658</span>      <span class="hljs-comment">// the next push after the event.</span>
<a id="L1659"></a><span class="ln">1659</span>      <span class="hljs-keyword">let</span> workerDataTtlMs <span class="hljs-symbol">=</span> int <span class="hljs-title">Timeouts</span>.dashboardWorkerDataTtl.<span class="hljs-title">TotalMilliseconds</span>
<a id="L1660"></a><span class="ln">1660</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> lastWorkerFetch <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">MinValue</span>
<a id="L1661"></a><span class="ln">1661</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> workerCache <span class="hljs-symbol">:</span> <span class="hljs-title">DashboardWorkerCache</span> option <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1662"></a><span class="ln">1662</span>      <span class="hljs-keyword">let</span> tryGetFreshWorkerCache (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">=</span>
<a id="L1663"></a><span class="ln">1663</span>        <span class="hljs-keyword">match</span> workerCache <span class="hljs-keyword">with</span>
<a id="L1664"></a><span class="ln">1664</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> cache <span class="hljs-keyword">when</span> cache.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L1665"></a><span class="ln">1665</span>          <span class="hljs-keyword">match</span> (<span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> <span class="hljs-symbol">-</span> lastWorkerFetch).<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">&lt;</span> float workerDataTtlMs <span class="hljs-keyword">with</span>
<a id="L1666"></a><span class="ln">1666</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> cache
<a id="L1667"></a><span class="ln">1667</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1668"></a><span class="ln">1668</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1669"></a><span class="ln">1669</span>  
<a id="L1670"></a><span class="ln">1670</span>      <span class="hljs-comment">// Adaptive live-bindings subscription for the viewed session. Never write</span>
<a id="L1671"></a><span class="ln">1671</span>      <span class="hljs-comment">// directly to the SSE response from its callback: eval completion can fire</span>
<a id="L1672"></a><span class="ln">1672</span>      <span class="hljs-comment">// it concurrently with the Elm ModelChanged event, so all writes go</span>
<a id="L1673"></a><span class="ln">1673</span>      <span class="hljs-comment">// through pushAgent and a full #main morph is never interleaved.</span>
<a id="L1674"></a><span class="ln">1674</span>      <span class="hljs-keyword">let</span> liveBindingsSub <span class="hljs-symbol">:</span> (<span class="hljs-title">IDisposable</span> option) ref <span class="hljs-symbol">=</span> ref <span class="hljs-title">None</span>
<a id="L1675"></a><span class="ln">1675</span>  
<a id="L1676"></a><span class="ln">1676</span>      <span class="hljs-comment">/// Point this connection at another session (or the picker when None):</span>
<a id="L1677"></a><span class="ln">1677</span>      <span class="hljs-comment">/// every cached artifact is stale and the live-bindings watch follows.</span>
<a id="L1678"></a><span class="ln">1678</span>      <span class="hljs-keyword">let</span> retargetTo (sidOpt<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> option) <span class="hljs-symbol">=</span>
<a id="L1679"></a><span class="ln">1679</span>        currentSessionOpt <span class="hljs-symbol">&lt;-</span> sidOpt
<a id="L1680"></a><span class="ln">1680</span>        workerCache <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">None</span>
<a id="L1681"></a><span class="ln">1681</span>        lastWorkerFetch <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">MinValue</span>
<a id="L1682"></a><span class="ln">1682</span>        lastSessionId <span class="hljs-symbol">&lt;-</span> currentSessionOpt <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.newId ())
<a id="L1683"></a><span class="ln">1683</span>        lastWorkingDir <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1684"></a><span class="ln">1684</span>        liveBindingsSub.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Dispose</span>())
<a id="L1685"></a><span class="ln">1685</span>        liveBindingsSub.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">None</span>
<a id="L1686"></a><span class="ln">1686</span>        currentSessionOpt <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (subscribeLiveBindings infra clientId liveBindingsSub)
<a id="L1687"></a><span class="ln">1687</span>  
<a id="L1688"></a><span class="ln">1688</span>      <span class="hljs-comment">/// Patches `DashboardConnection.HeartbeatSignal` to &quot;now&quot; when at least</span>
<a id="L1689"></a><span class="ln">1689</span>      <span class="hljs-comment">/// `Timeouts.dashboardHeartbeat` has elapsed since the last patch — the</span>
<a id="L1690"></a><span class="ln">1690</span>      <span class="hljs-comment">/// server half of the disconnect-indicator mechanism</span>
<a id="L1691"></a><span class="ln">1691</span>      <span class="hljs-comment">/// (todo-dashboard-disconnect-indicator.md). Called from every mailbox</span>
<a id="L1692"></a><span class="ln">1692</span>      <span class="hljs-comment">/// loop iteration (busy or idle) so the cadence holds regardless of</span>
<a id="L1693"></a><span class="ln">1693</span>      <span class="hljs-comment">/// state-change traffic or the no-change render guard: a tick that</span>
<a id="L1694"></a><span class="ln">1694</span>      <span class="hljs-comment">/// renders nothing still proves the daemon is alive on the wire.</span>
<a id="L1695"></a><span class="ln">1695</span>      <span class="hljs-comment">/// Patches the telemetry signals (`TelemetrySignals`: the daemon&#39;s and each worker&#39;s memory) whose value</span>
<a id="L1696"></a><span class="ln">1696</span>      <span class="hljs-comment">/// moved since this connection last sent them. These numbers change with no change of state, so they</span>
<a id="L1697"></a><span class="ln">1697</span>      <span class="hljs-comment">/// ride the heartbeat as signal patches instead of going into the HTML, where each one made the whole</span>
<a id="L1698"></a><span class="ln">1698</span>      <span class="hljs-comment">/// `#main` push. The first call sends every value; a quiet one sends nothing.</span>
<a id="L1699"></a><span class="ln">1699</span>      <span class="hljs-keyword">let</span> sendTelemetryIfChanged () <span class="hljs-symbol">=</span> task {
<a id="L1700"></a><span class="ln">1700</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L1701"></a><span class="ln">1701</span>        <span class="hljs-keyword">let</span> daemonRssBytes <span class="hljs-symbol">=</span>
<a id="L1702"></a><span class="ln">1702</span>          <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">GetCurrentProcess</span>()
<a id="L1703"></a><span class="ln">1703</span>          proc.<span class="hljs-title">WorkingSet64</span>
<a id="L1704"></a><span class="ln">1704</span>        <span class="hljs-keyword">let</span> write (sample<span class="hljs-symbol">:</span> <span class="hljs-title">TelemetrySample</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span> <span class="hljs-symbol">=</span>
<a id="L1705"></a><span class="ln">1705</span>          <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp sample.<span class="hljs-title">Signal</span>) sample.<span class="hljs-title">Megabytes</span>
<a id="L1706"></a><span class="ln">1706</span>        <span class="hljs-comment">// A value is remembered only after its patch was written, so a patch that failed is tried again.</span>
<a id="L1707"></a><span class="ln">1707</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">TelemetrySend</span>.sendUnsent write lastTelemetry (telemetryOf daemonRssBytes tryGetWorkerRssBytes sessions)
<a id="L1708"></a><span class="ln">1708</span>        <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L1709"></a><span class="ln">1709</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TelemetrySendResult</span>.<span class="hljs-title">Sent</span> landed <span class="hljs-symbol">-&gt;</span> lastTelemetry <span class="hljs-symbol">&lt;-</span> landed
<a id="L1710"></a><span class="ln">1710</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TelemetrySendResult</span>.<span class="hljs-title">WriteFailed</span> (landed, error) <span class="hljs-symbol">-&gt;</span>
<a id="L1711"></a><span class="ln">1711</span>          lastTelemetry <span class="hljs-symbol">&lt;-</span> landed
<a id="L1712"></a><span class="ln">1712</span>          <span class="hljs-comment">// Hand the failure to the heartbeat&#39;s handler, which knows a closed connection from a real fault.</span>
<a id="L1713"></a><span class="ln">1713</span>          <span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">ExceptionServices</span>.<span class="hljs-title">ExceptionDispatchInfo</span>.<span class="hljs-title">Capture</span>(error).<span class="hljs-title">Throw</span>()
<a id="L1714"></a><span class="ln">1714</span>      }
<a id="L1715"></a><span class="ln">1715</span>  
<a id="L1716"></a><span class="ln">1716</span>      <span class="hljs-keyword">let</span> sendHeartbeatIfDue () <span class="hljs-symbol">=</span> task {
<a id="L1717"></a><span class="ln">1717</span>        <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1718"></a><span class="ln">1718</span>        <span class="hljs-keyword">match</span> now <span class="hljs-symbol">-</span> lastHeartbeatAt <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">Timeouts</span>.dashboardHeartbeat <span class="hljs-keyword">with</span>
<a id="L1719"></a><span class="ln">1719</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1720"></a><span class="ln">1720</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1721"></a><span class="ln">1721</span>          lastHeartbeatAt <span class="hljs-symbol">&lt;-</span> now
<a id="L1722"></a><span class="ln">1722</span>          <span class="hljs-keyword">try</span>
<a id="L1723"></a><span class="ln">1723</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">DashboardConnection</span>.<span class="hljs-title">HeartbeatSignal</span>) (<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>())
<a id="L1724"></a><span class="ln">1724</span>            <span class="hljs-comment">// Which build is talking: a tab served by another build reloads onto this one (`DashboardConnection.versionChangeEffectExpr`).</span>
<a id="L1725"></a><span class="ln">1725</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">DashboardConnection</span>.<span class="hljs-title">DaemonVersionSignal</span>) infra.<span class="hljs-title">Version</span>
<a id="L1726"></a><span class="ln">1726</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> sendTelemetryIfChanged ()
<a id="L1727"></a><span class="ln">1727</span>          <span class="hljs-keyword">with</span>
<a id="L1728"></a><span class="ln">1728</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1729"></a><span class="ln">1729</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1730"></a><span class="ln">1730</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1731"></a><span class="ln">1731</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1732"></a><span class="ln">1732</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1733"></a><span class="ln">1733</span>          <span class="hljs-comment">// Telemetry is best-effort: a failed read of the session list must not end the stream&#39;s loop.</span>
<a id="L1734"></a><span class="ln">1734</span>          <span class="hljs-comment">// A fault that is not a closed connection leaves the memory readout blank, so it is said at Warn, once per</span>
<a id="L1735"></a><span class="ln">1735</span>          <span class="hljs-comment">// connection: it would repeat on every heartbeat.</span>
<a id="L1736"></a><span class="ln">1736</span>          <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L1737"></a><span class="ln">1737</span>            <span class="hljs-keyword">match</span> telemetryFailureLog <span class="hljs-keyword">with</span>
<a id="L1738"></a><span class="ln">1738</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TelemetryFailureLog</span>.<span class="hljs-title">AlreadySaid</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1739"></a><span class="ln">1739</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TelemetryFailureLog</span>.<span class="hljs-title">NotYetSaid</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1740"></a><span class="ln">1740</span>              telemetryFailureLog <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">TelemetryFailureLog</span>.<span class="hljs-title">AlreadySaid</span>
<a id="L1741"></a><span class="ln">1741</span>              <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[Dashboard SSE] heartbeat telemetry failed, the memory readout may be blank on this connection: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L1742"></a><span class="ln">1742</span>      }
<a id="L1743"></a><span class="ln">1743</span>  
<a id="L1744"></a><span class="ln">1744</span>      <span class="hljs-keyword">let</span> pushState () <span class="hljs-symbol">=</span> task {
<a id="L1745"></a><span class="ln">1745</span>        <span class="hljs-comment">// A viewed session that died outside this page&#39;s teardown path must not</span>
<a id="L1746"></a><span class="ln">1746</span>        <span class="hljs-comment">// keep rendering as a dead &quot;Uninitialized&quot; header: reconcile first.</span>
<a id="L1747"></a><span class="ln">1747</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> liveSessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L1748"></a><span class="ln">1748</span>        <span class="hljs-keyword">match</span> reconcileViewing currentSessionOpt liveSessions <span class="hljs-keyword">with</span>
<a id="L1749"></a><span class="ln">1749</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewingDecision</span>.<span class="hljs-title">Keep</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1750"></a><span class="ln">1750</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewingDecision</span>.<span class="hljs-title">SwitchTo</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L1751"></a><span class="ln">1751</span>          retargetTo (<span class="hljs-title">Some</span> sid)
<a id="L1752"></a><span class="ln">1752</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sid)
<a id="L1753"></a><span class="ln">1753</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewingDecision</span>.<span class="hljs-title">ShowPicker</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1754"></a><span class="ln">1754</span>          <span class="hljs-keyword">match</span> currentSessionOpt <span class="hljs-keyword">with</span>
<a id="L1755"></a><span class="ln">1755</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> retargetTo <span class="hljs-title">None</span>
<a id="L1756"></a><span class="ln">1756</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1757"></a><span class="ln">1757</span>        <span class="hljs-keyword">match</span> currentSessionOpt <span class="hljs-keyword">with</span>
<a id="L1758"></a><span class="ln">1758</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1759"></a><span class="ln">1759</span>          <span class="hljs-comment">// No session in play — push the FULL shell with the picker in the</span>
<a id="L1760"></a><span class="ln">1760</span>          <span class="hljs-comment">// main area (only when it actually changed). This mirrors the initial</span>
<a id="L1761"></a><span class="ln">1761</span>          <span class="hljs-comment">// GET render: the sidebar Sessions panel and chrome stay visible, and</span>
<a id="L1762"></a><span class="ln">1762</span>          <span class="hljs-comment">// the no-change guard compares like-for-like full-shell HTML.</span>
<a id="L1763"></a><span class="ln">1763</span>          <span class="hljs-comment">// liveSessions was already fetched above for reconciliation — reuse</span>
<a id="L1764"></a><span class="ln">1764</span>          <span class="hljs-comment">// it here instead of paying for a second GetAllSessions read.</span>
<a id="L1765"></a><span class="ln">1765</span>          <span class="hljs-comment">// This connection&#39;s own &quot;Resume Previous&quot; sort choice, if it has</span>
<a id="L1766"></a><span class="ln">1766</span>          <span class="hljs-comment">// ever made one — defaults to Recent for a tab that hasn&#39;t.</span>
<a id="L1767"></a><span class="ln">1767</span>          <span class="hljs-keyword">let</span> previousSort <span class="hljs-symbol">=</span> previousSessionSortByClient.<span class="hljs-title">Find</span>(clientId, <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span>)
<a id="L1768"></a><span class="ln">1768</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> snapRaw <span class="hljs-symbol">=</span> buildNoSessionSnapshotWithSessionsSorted q infra liveSessions previousSort
<a id="L1769"></a><span class="ln">1769</span>          <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">=</span> panelFactsFor q infra <span class="hljs-title">None</span> clientId
<a id="L1770"></a><span class="ln">1770</span>          <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">=</span>
<a id="L1771"></a><span class="ln">1771</span>            applyCohortViewing infra currentCohortViewingSeq snapRaw
<a id="L1772"></a><span class="ln">1772</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PanelVisibility</span>.apply facts
<a id="L1773"></a><span class="ln">1773</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">DashboardNewSession</span>.apply clientId
<a id="L1774"></a><span class="ln">1774</span>          <span class="hljs-keyword">let</span> layoutView <span class="hljs-symbol">=</span> paneLayoutViewFor q <span class="hljs-title">None</span> facts
<a id="L1775"></a><span class="ln">1775</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide renderMemory (snap, layoutView) <span class="hljs-keyword">with</span>
<a id="L1776"></a><span class="ln">1776</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// unchanged tick — renderMainContent/renderNode never run</span>
<a id="L1777"></a><span class="ln">1777</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> newMemory <span class="hljs-symbol">-&gt;</span>
<a id="L1778"></a><span class="ln">1778</span>            renderMemory <span class="hljs-symbol">&lt;-</span> newMemory
<a id="L1779"></a><span class="ln">1779</span>            <span class="hljs-comment">// Render once: the node built here is reused for the patch below</span>
<a id="L1780"></a><span class="ln">1780</span>            <span class="hljs-comment">// instead of calling renderMainContent a second time.</span>
<a id="L1781"></a><span class="ln">1781</span>            <span class="hljs-keyword">let</span> mainNode <span class="hljs-symbol">=</span> renderMainContentIn layoutView snap
<a id="L1782"></a><span class="ln">1782</span>            <span class="hljs-keyword">let</span> mainHtml <span class="hljs-symbol">=</span> renderNode mainNode
<a id="L1783"></a><span class="ln">1783</span>            <span class="hljs-keyword">match</span> mainHtml <span class="hljs-symbol">=</span> lastPushedMain <span class="hljs-keyword">with</span>
<a id="L1784"></a><span class="ln">1784</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// no-change tick — nothing to send</span>
<a id="L1785"></a><span class="ln">1785</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1786"></a><span class="ln">1786</span>              lastPushedMain <span class="hljs-symbol">&lt;-</span> mainHtml
<a id="L1787"></a><span class="ln">1787</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx mainNode
<a id="L1788"></a><span class="ln">1788</span>              <span class="hljs-comment">// Eval-to-pixel latency chain, stage 5/5: the morph reached the wire.</span>
<a id="L1789"></a><span class="ln">1789</span>              <span class="hljs-title">EvalLatencyTrace</span>.shared.<span class="hljs-title">StampMorphWritten</span>()
<a id="L1790"></a><span class="ln">1790</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-string">&quot;&quot;</span>
<a id="L1791"></a><span class="ln">1791</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L1792"></a><span class="ln">1792</span>        <span class="hljs-keyword">let</span> cached <span class="hljs-symbol">=</span> tryGetFreshWorkerCache sessionId
<a id="L1793"></a><span class="ln">1793</span>        <span class="hljs-comment">// liveSessions was already fetched above for reconciliation — reuse it</span>
<a id="L1794"></a><span class="ln">1794</span>        <span class="hljs-comment">// here instead of paying for a second GetAllSessions read.</span>
<a id="L1795"></a><span class="ln">1795</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> built <span class="hljs-symbol">=</span>
<a id="L1796"></a><span class="ln">1796</span>          buildDashboardSnapshotWithSessions
<a id="L1797"></a><span class="ln">1797</span>            { <span class="hljs-title">Queries</span> <span class="hljs-symbol">=</span> q
<a id="L1798"></a><span class="ln">1798</span>              <span class="hljs-title">Infra</span> <span class="hljs-symbol">=</span> infra
<a id="L1799"></a><span class="ln">1799</span>              <span class="hljs-title">CurrentSessionId</span> <span class="hljs-symbol">=</span> sessionId
<a id="L1800"></a><span class="ln">1800</span>              <span class="hljs-title">LastSessionId</span> <span class="hljs-symbol">=</span> lastSessionId
<a id="L1801"></a><span class="ln">1801</span>              <span class="hljs-title">LastWorkingDir</span> <span class="hljs-symbol">=</span> lastWorkingDir
<a id="L1802"></a><span class="ln">1802</span>              <span class="hljs-title">LastThemeName</span> <span class="hljs-symbol">=</span> lastThemeName
<a id="L1803"></a><span class="ln">1803</span>              <span class="hljs-title">Answers</span> <span class="hljs-symbol">=</span> (<span class="hljs-keyword">match</span> cached <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> cache <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerAnswers</span>.<span class="hljs-title">Reuse</span> cache <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerAnswers</span>.<span class="hljs-title">Fetch</span>)
<a id="L1804"></a><span class="ln">1804</span>              <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> liveSessions
<a id="L1805"></a><span class="ln">1805</span>              <span class="hljs-title">FrictionOptIn</span> <span class="hljs-symbol">=</span> frictionOptInFor clientId
<a id="L1806"></a><span class="ln">1806</span>              <span class="hljs-title">Look</span> <span class="hljs-symbol">=</span> pageLookOf clientId }
<a id="L1807"></a><span class="ln">1807</span>        <span class="hljs-keyword">let</span> snapRaw, newSessionId, newThemeName <span class="hljs-symbol">=</span> built.<span class="hljs-title">Snapshot</span>, built.<span class="hljs-title">SessionId</span>, built.<span class="hljs-title">ThemeName</span>
<a id="L1808"></a><span class="ln">1808</span>        <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">=</span> panelFactsFor q infra (<span class="hljs-title">Some</span> newSessionId) clientId
<a id="L1809"></a><span class="ln">1809</span>        <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">=</span>
<a id="L1810"></a><span class="ln">1810</span>          applyCohortViewing infra currentCohortViewingSeq snapRaw
<a id="L1811"></a><span class="ln">1811</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PanelVisibility</span>.apply facts
<a id="L1812"></a><span class="ln">1812</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">DashboardNewSession</span>.apply clientId
<a id="L1813"></a><span class="ln">1813</span>        <span class="hljs-keyword">let</span> layoutView <span class="hljs-symbol">=</span> paneLayoutViewFor q (<span class="hljs-title">Some</span> newSessionId) facts
<a id="L1814"></a><span class="ln">1814</span>        <span class="hljs-keyword">match</span> cached <span class="hljs-keyword">with</span>
<a id="L1815"></a><span class="ln">1815</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1816"></a><span class="ln">1816</span>          <span class="hljs-comment">// This push performed the expensive fetches — record them so the next</span>
<a id="L1817"></a><span class="ln">1817</span>          <span class="hljs-comment">// ticks within the TTL window reuse them.</span>
<a id="L1818"></a><span class="ln">1818</span>          workerCache <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> built.<span class="hljs-title">Worker</span>
<a id="L1819"></a><span class="ln">1819</span>          lastWorkerFetch <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1820"></a><span class="ln">1820</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1821"></a><span class="ln">1821</span>        <span class="hljs-keyword">let</span> sessionChanged <span class="hljs-symbol">=</span> newSessionId <span class="hljs-symbol">&lt;&gt;</span> lastSessionId
<a id="L1822"></a><span class="ln">1822</span>        <span class="hljs-comment">// Patch the theme signal on session switch (always), or when the</span>
<a id="L1823"></a><span class="ln">1823</span>        <span class="hljs-comment">// resolved theme name changed. This keeps the picker in sync with</span>
<a id="L1824"></a><span class="ln">1824</span>        <span class="hljs-comment">// the server&#39;s source of truth.</span>
<a id="L1825"></a><span class="ln">1825</span>        <span class="hljs-keyword">let</span> themeChanged <span class="hljs-symbol">=</span> newThemeName <span class="hljs-symbol">&lt;&gt;</span> lastThemeName
<a id="L1826"></a><span class="ln">1826</span>        <span class="hljs-keyword">let</span> shouldPatchTheme <span class="hljs-symbol">=</span> sessionChanged <span class="hljs-symbol">||</span> themeChanged
<a id="L1827"></a><span class="ln">1827</span>        <span class="hljs-comment">// Only log when something actually changed. Without this guard the log</span>
<a id="L1828"></a><span class="ln">1828</span>        <span class="hljs-comment">// floods with one entry per SSE poll (each poll pushes a snapshot even</span>
<a id="L1829"></a><span class="ln">1829</span>        <span class="hljs-comment">// when nothing changed), drowning out the signal.</span>
<a id="L1830"></a><span class="ln">1830</span>        <span class="hljs-keyword">match</span> shouldPatchTheme <span class="hljs-keyword">with</span>
<a id="L1831"></a><span class="ln">1831</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1832"></a><span class="ln">1832</span>          <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[pushState] cur=%s last=%s newTheme=%s lastTheme=%s sessionChanged=%b themeChanged=%b&quot;</span>
<a id="L1833"></a><span class="ln">1833</span>            (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value lastSessionId) newThemeName lastThemeName sessionChanged themeChanged
<a id="L1834"></a><span class="ln">1834</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1835"></a><span class="ln">1835</span>        lastSessionId <span class="hljs-symbol">&lt;-</span> newSessionId
<a id="L1836"></a><span class="ln">1836</span>        lastWorkingDir <span class="hljs-symbol">&lt;-</span> q.<span class="hljs-title">GetSessionWorkingDir</span> newSessionId
<a id="L1837"></a><span class="ln">1837</span>        lastThemeName <span class="hljs-symbol">&lt;-</span> newThemeName
<a id="L1838"></a><span class="ln">1838</span>        <span class="hljs-comment">// When the active session changes OR the resolved theme name differs</span>
<a id="L1839"></a><span class="ln">1839</span>        <span class="hljs-comment">// from the last theme the server pushed, patch the theme signal so</span>
<a id="L1840"></a><span class="ln">1840</span>        <span class="hljs-comment">// Datastar&#39;s data-bind-theme on the &lt;select&gt; stays in sync with the</span>
<a id="L1841"></a><span class="ln">1841</span>        <span class="hljs-comment">// server-rendered &lt;option selected&gt;.</span>
<a id="L1842"></a><span class="ln">1842</span>        <span class="hljs-keyword">match</span> shouldPatchTheme <span class="hljs-keyword">with</span>
<a id="L1843"></a><span class="ln">1843</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">Theme</span>) newThemeName
<a id="L1844"></a><span class="ln">1844</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1845"></a><span class="ln">1845</span>        <span class="hljs-comment">// Keep the browser&#39;s viewing-session signal synced with the backend:</span>
<a id="L1846"></a><span class="ln">1846</span>        <span class="hljs-comment">// if the server resolved this connection to a different session than the</span>
<a id="L1847"></a><span class="ln">1847</span>        <span class="hljs-comment">// one that was requested (e.g. the requested session vanished), echo the</span>
<a id="L1848"></a><span class="ln">1848</span>        <span class="hljs-comment">// canonical id back so the picker/sidebar highlight never disagrees.</span>
<a id="L1849"></a><span class="ln">1849</span>        <span class="hljs-keyword">if</span> sessionChanged <span class="hljs-keyword">then</span>
<a id="L1850"></a><span class="ln">1850</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newSessionId)
<a id="L1851"></a><span class="ln">1851</span>        <span class="hljs-comment">// Render only when the snapshot actually changed for THIS connection</span>
<a id="L1852"></a><span class="ln">1852</span>        <span class="hljs-comment">// (SnapshotRenderGuard): renderMainContent/renderNode never run for a</span>
<a id="L1853"></a><span class="ln">1853</span>        <span class="hljs-comment">// tick whose content is identical to what was last rendered here.</span>
<a id="L1854"></a><span class="ln">1854</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide renderMemory (snap, layoutView) <span class="hljs-keyword">with</span>
<a id="L1855"></a><span class="ln">1855</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// unchanged tick — renderMainContent/renderNode never run</span>
<a id="L1856"></a><span class="ln">1856</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> newMemory <span class="hljs-symbol">-&gt;</span>
<a id="L1857"></a><span class="ln">1857</span>          renderMemory <span class="hljs-symbol">&lt;-</span> newMemory
<a id="L1858"></a><span class="ln">1858</span>          <span class="hljs-comment">// Render once, morph only on change: identical snapshots (timer poll</span>
<a id="L1859"></a><span class="ln">1859</span>          <span class="hljs-comment">// ticks with no state movement) send zero payload bytes. The node</span>
<a id="L1860"></a><span class="ln">1860</span>          <span class="hljs-comment">// built here is reused for the patch below instead of calling</span>
<a id="L1861"></a><span class="ln">1861</span>          <span class="hljs-comment">// renderMainContent a second time.</span>
<a id="L1862"></a><span class="ln">1862</span>          <span class="hljs-keyword">let</span> mainNode <span class="hljs-symbol">=</span> renderMainContentIn layoutView snap
<a id="L1863"></a><span class="ln">1863</span>          <span class="hljs-keyword">let</span> mainHtml <span class="hljs-symbol">=</span> renderNode mainNode
<a id="L1864"></a><span class="ln">1864</span>          <span class="hljs-keyword">match</span> mainHtml <span class="hljs-symbol">=</span> lastPushedMain <span class="hljs-keyword">with</span>
<a id="L1865"></a><span class="ln">1865</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// no-change tick — nothing to send</span>
<a id="L1866"></a><span class="ln">1866</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1867"></a><span class="ln">1867</span>            <span class="hljs-comment">// DIAGNOSTIC: log when SSE stream sends a changed snapshot</span>
<a id="L1868"></a><span class="ln">1868</span>            <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[pushState] sending changed mainHtml.Length=%d sessionId=%s&quot;</span> mainHtml.<span class="hljs-title">Length</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)
<a id="L1869"></a><span class="ln">1869</span>            lastPushedMain <span class="hljs-symbol">&lt;-</span> mainHtml
<a id="L1870"></a><span class="ln">1870</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx mainNode
<a id="L1871"></a><span class="ln">1871</span>            <span class="hljs-comment">// Eval-to-pixel latency chain, stage 5/5: the morph reached the wire.</span>
<a id="L1872"></a><span class="ln">1872</span>            <span class="hljs-title">EvalLatencyTrace</span>.shared.<span class="hljs-title">StampMorphWritten</span>()
<a id="L1873"></a><span class="ln">1873</span>      }
<a id="L1874"></a><span class="ln">1874</span>  
<a id="L1875"></a><span class="ln">1875</span>      <span class="hljs-comment">// The push channel THIS connection registered, so its cleanup removes only</span>
<a id="L1876"></a><span class="ln">1876</span>      <span class="hljs-comment">// that one. A reconnect registers a new channel under the same client id, and</span>
<a id="L1877"></a><span class="ln">1877</span>      <span class="hljs-comment">// the old connection&#39;s cleanup can run after it: removing by id alone would</span>
<a id="L1878"></a><span class="ln">1878</span>      <span class="hljs-comment">// delete the newer connection&#39;s channel and leave it unable to receive pushes.</span>
<a id="L1879"></a><span class="ln">1879</span>      <span class="hljs-keyword">let</span> ownChannel <span class="hljs-symbol">=</span> ref (<span class="hljs-title">Unchecked</span>.defaultof<span class="hljs-symbol">&lt;</span><span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DashboardStreamCommand</span><span class="hljs-symbol">&gt;&gt;</span>)
<a id="L1880"></a><span class="ln">1880</span>      <span class="hljs-comment">// Consecutive failing pushes on THIS connection (see `PushStreak`).</span>
<a id="L1881"></a><span class="ln">1881</span>      <span class="hljs-keyword">let</span> pushStreak <span class="hljs-symbol">=</span> ref <span class="hljs-title">PushStreak</span>.healthy
<a id="L1882"></a><span class="ln">1882</span>      <span class="hljs-keyword">try</span>
<a id="L1883"></a><span class="ln">1883</span>        <span class="hljs-comment">// Push initial state (catch all exceptions — don&#39;t let a transient failure kill the stream)</span>
<a id="L1884"></a><span class="ln">1884</span>        <span class="hljs-keyword">try</span>
<a id="L1885"></a><span class="ln">1885</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushState ()
<a id="L1886"></a><span class="ln">1886</span>        <span class="hljs-keyword">with</span>
<a id="L1887"></a><span class="ln">1887</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1888"></a><span class="ln">1888</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1889"></a><span class="ln">1889</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1890"></a><span class="ln">1890</span>        <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L1891"></a><span class="ln">1891</span>          <span class="hljs-title">Log</span>.error <span class="hljs-string">&quot;[Dashboard SSE] Initial pushState failed: %s\n%s&quot;</span> ex.<span class="hljs-title">Message</span> (ex.<span class="hljs-title">StackTrace</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>)
<a id="L1892"></a><span class="ln">1892</span>  
<a id="L1893"></a><span class="ln">1893</span>        <span class="hljs-keyword">let</span> tcs <span class="hljs-symbol">=</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">TaskCompletionSource</span>()
<a id="L1894"></a><span class="ln">1894</span>        <span class="hljs-keyword">use</span> _ct <span class="hljs-symbol">=</span> ctx.<span class="hljs-title">RequestAborted</span>.<span class="hljs-title">Register</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> tcs.<span class="hljs-title">TrySetResult</span>() <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L1895"></a><span class="ln">1895</span>        <span class="hljs-comment">// Serialize SSE writes via MailboxProcessor — no locks, no mutable state.</span>
<a id="L1896"></a><span class="ln">1896</span>        <span class="hljs-comment">// Render-on-first-change with natural back-pressure (roast-6 Phase 0</span>
<a id="L1897"></a><span class="ln">1897</span>        <span class="hljs-comment">// item 1 / vision &#167;3.4, &#167;7.4): NO fixed coalesce delay. A lone state</span>
<a id="L1898"></a><span class="ln">1898</span>        <span class="hljs-comment">// change is rendered the moment it&#39;s dequeued; a burst that arrived</span>
<a id="L1899"></a><span class="ln">1899</span>        <span class="hljs-comment">// before dequeue is drained and folded into that one render. If MORE</span>
<a id="L1900"></a><span class="ln">1900</span>        <span class="hljs-comment">// changes queued up while the render was running, the queue is</span>
<a id="L1901"></a><span class="ln">1901</span>        <span class="hljs-comment">// non-empty the instant pushState returns — drain and render again</span>
<a id="L1902"></a><span class="ln">1902</span>        <span class="hljs-comment">// immediately instead of waiting for the next mailbox receive. This</span>
<a id="L1903"></a><span class="ln">1903</span>        <span class="hljs-comment">// still collapses a steady burst into one render per render-duration</span>
<a id="L1904"></a><span class="ln">1904</span>        <span class="hljs-comment">// (never one render per message), while a single isolated change pays</span>
<a id="L1905"></a><span class="ln">1905</span>        <span class="hljs-comment">// zero added latency (the old code always slept 100ms first).</span>
<a id="L1906"></a><span class="ln">1906</span>        <span class="hljs-comment">// Heartbeat: when idle &gt;15s, sends `: keepalive\n\n` SSE comment to prevent</span>
<a id="L1907"></a><span class="ln">1907</span>        <span class="hljs-comment">// proxy/browser timeouts. Integrated into the actor loop to avoid concurrent writes.</span>
<a id="L1908"></a><span class="ln">1908</span>        <span class="hljs-keyword">let</span> pushAgent <span class="hljs-symbol">=</span> <span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DashboardStreamCommand</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">Start</span>((<span class="hljs-keyword">fun</span> inbox <span class="hljs-symbol">-&gt;</span>
<a id="L1909"></a><span class="ln">1909</span>          <span class="hljs-keyword">let</span> renderBurst (seed<span class="hljs-symbol">:</span> <span class="hljs-title">StreamBurst</span>) <span class="hljs-symbol">=</span> async {
<a id="L1910"></a><span class="ln">1910</span>            <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> burst <span class="hljs-symbol">=</span> seed
<a id="L1911"></a><span class="ln">1911</span>            <span class="hljs-keyword">while</span> inbox.<span class="hljs-title">CurrentQueueLength</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">do</span>
<a id="L1912"></a><span class="ln">1912</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> drained <span class="hljs-symbol">=</span> inbox.<span class="hljs-title">Receive</span>()
<a id="L1913"></a><span class="ln">1913</span>              burst <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">StreamBurst</span>.add burst drained
<a id="L1914"></a><span class="ln">1914</span>            <span class="hljs-keyword">match</span> burst.<span class="hljs-title">Retarget</span> <span class="hljs-keyword">with</span>
<a id="L1915"></a><span class="ln">1915</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">BurstRetarget</span>.<span class="hljs-title">RetargetTo</span> target <span class="hljs-symbol">-&gt;</span> retargetTo target
<a id="L1916"></a><span class="ln">1916</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">BurstRetarget</span>.<span class="hljs-title">NoRetarget</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1917"></a><span class="ln">1917</span>            <span class="hljs-keyword">match</span> burst.<span class="hljs-title">CohortViewingSeq</span> <span class="hljs-keyword">with</span>
<a id="L1918"></a><span class="ln">1918</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">BurstCohortViewingSeq</span>.<span class="hljs-title">SetTo</span> seqOpt <span class="hljs-symbol">-&gt;</span> currentCohortViewingSeq <span class="hljs-symbol">&lt;-</span> seqOpt
<a id="L1919"></a><span class="ln">1919</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">BurstCohortViewingSeq</span>.<span class="hljs-title">NoChange</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1920"></a><span class="ln">1920</span>            <span class="hljs-keyword">if</span> burst.<span class="hljs-title">WorkerInvalidated</span> <span class="hljs-keyword">then</span>
<a id="L1921"></a><span class="ln">1921</span>              lastWorkerFetch <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">MinValue</span>
<a id="L1922"></a><span class="ln">1922</span>            <span class="hljs-comment">// The page says so when it keeps failing to render: the heartbeat</span>
<a id="L1923"></a><span class="ln">1923</span>            <span class="hljs-comment">// below keeps it &quot;connected&quot; whatever the pushes do.</span>
<a id="L1924"></a><span class="ln">1924</span>            <span class="hljs-keyword">let</span> say (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">ActionOutcome</span>) <span class="hljs-symbol">=</span> async {
<a id="L1925"></a><span class="ln">1925</span>              <span class="hljs-keyword">try</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx outcome <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L1926"></a><span class="ln">1926</span>              <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1927"></a><span class="ln">1927</span>            }
<a id="L1928"></a><span class="ln">1928</span>            <span class="hljs-keyword">let</span> record (apply<span class="hljs-symbol">:</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span> <span class="hljs-symbol">*</span> <span class="hljs-title">PushEffect</span>) <span class="hljs-symbol">=</span> async {
<a id="L1929"></a><span class="ln">1929</span>              <span class="hljs-keyword">let</span> next, effect <span class="hljs-symbol">=</span> apply pushStreak.<span class="hljs-title">Value</span>
<a id="L1930"></a><span class="ln">1930</span>              pushStreak.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> next
<a id="L1931"></a><span class="ln">1931</span>              <span class="hljs-keyword">match</span> effect <span class="hljs-keyword">with</span>
<a id="L1932"></a><span class="ln">1932</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PushEffect</span>.<span class="hljs-title">NoEffect</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1933"></a><span class="ln">1933</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PushEffect</span>.<span class="hljs-title">LogStreakStart</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L1934"></a><span class="ln">1934</span>                <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[Dashboard SSE] pushState failed (later failures in this streak are not logged): %s&quot;</span> reason
<a id="L1935"></a><span class="ln">1935</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PushEffect</span>.<span class="hljs-title">ShowNotice</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (<span class="hljs-title">PushStreak</span>.noticeText reason))
<a id="L1936"></a><span class="ln">1936</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PushEffect</span>.<span class="hljs-title">ClearNotice</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> <span class="hljs-string">&quot;Dashboard rendering recovered.&quot;</span>)
<a id="L1937"></a><span class="ln">1937</span>            }
<a id="L1938"></a><span class="ln">1938</span>            <span class="hljs-keyword">try</span>
<a id="L1939"></a><span class="ln">1939</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushState () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L1940"></a><span class="ln">1940</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> record <span class="hljs-title">PushStreak</span>.succeeded
<a id="L1941"></a><span class="ln">1941</span>            <span class="hljs-keyword">with</span>
<a id="L1942"></a><span class="ln">1942</span>            <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1943"></a><span class="ln">1943</span>            <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1944"></a><span class="ln">1944</span>            <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1945"></a><span class="ln">1945</span>            <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1946"></a><span class="ln">1946</span>            <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1947"></a><span class="ln">1947</span>            <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> record (<span class="hljs-keyword">fun</span> streak <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PushStreak</span>.failed streak ex.<span class="hljs-title">Message</span>)
<a id="L1948"></a><span class="ln">1948</span>          }
<a id="L1949"></a><span class="ln">1949</span>          <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> loop () <span class="hljs-symbol">=</span> async {
<a id="L1950"></a><span class="ln">1950</span>            <span class="hljs-comment">// Disconnect-indicator heartbeat: checked on every iteration</span>
<a id="L1951"></a><span class="ln">1951</span>            <span class="hljs-comment">// (busy or idle) so it fires on the named `dashboardHeartbeat`</span>
<a id="L1952"></a><span class="ln">1952</span>            <span class="hljs-comment">// cadence regardless of how much other mailbox traffic there is —</span>
<a id="L1953"></a><span class="ln">1953</span>            <span class="hljs-comment">// a burst of state-change ticks that all render nothing (no-change</span>
<a id="L1954"></a><span class="ln">1954</span>            <span class="hljs-comment">// guard) must not starve it. The idle-timeout below is bounded by</span>
<a id="L1955"></a><span class="ln">1955</span>            <span class="hljs-comment">// the same constant, so a fully quiet connection re-enters this</span>
<a id="L1956"></a><span class="ln">1956</span>            <span class="hljs-comment">// loop often enough to keep the cadence during idle periods too.</span>
<a id="L1957"></a><span class="ln">1957</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> sendHeartbeatIfDue () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L1958"></a><span class="ln">1958</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> msg <span class="hljs-symbol">=</span> inbox.<span class="hljs-title">TryReceive</span>(int <span class="hljs-title">Timeouts</span>.dashboardHeartbeat.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L1959"></a><span class="ln">1959</span>            <span class="hljs-keyword">match</span> msg <span class="hljs-keyword">with</span>
<a id="L1960"></a><span class="ln">1960</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1961"></a><span class="ln">1961</span>              <span class="hljs-comment">// Idle timeout — send SSE keepalive comment. Bounded by</span>
<a id="L1962"></a><span class="ln">1962</span>              <span class="hljs-comment">// `Timeouts.dashboardHeartbeat` (stays well under Kestrel&#39;s</span>
<a id="L1963"></a><span class="ln">1963</span>              <span class="hljs-comment">// default keep-alive timeout regardless of its configured</span>
<a id="L1964"></a><span class="ln">1964</span>              <span class="hljs-comment">// value). The write is wrapped to swallow connection-closed</span>
<a id="L1965"></a><span class="ln">1965</span>              <span class="hljs-comment">// exceptions so the loop survives transient client disconnects</span>
<a id="L1966"></a><span class="ln">1966</span>              <span class="hljs-comment">// (Datastar will reconnect via its own retry).</span>
<a id="L1967"></a><span class="ln">1967</span>              <span class="hljs-keyword">try</span>
<a id="L1968"></a><span class="ln">1968</span>                <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> ctx.<span class="hljs-title">RequestAborted</span>.<span class="hljs-title">IsCancellationRequested</span> <span class="hljs-keyword">then</span>
<a id="L1969"></a><span class="ln">1969</span>                  <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span>(<span class="hljs-string">&quot;: keepalive\n\n&quot;</span>)
<a id="L1970"></a><span class="ln">1970</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Body</span>.<span class="hljs-title">AsyncWrite</span>(bytes, <span class="hljs-number">0</span>, bytes.<span class="hljs-title">Length</span>)
<a id="L1971"></a><span class="ln">1971</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Body</span>.<span class="hljs-title">FlushAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L1972"></a><span class="ln">1972</span>              <span class="hljs-keyword">with</span>
<a id="L1973"></a><span class="ln">1973</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1974"></a><span class="ln">1974</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1975"></a><span class="ln">1975</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1976"></a><span class="ln">1976</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1977"></a><span class="ln">1977</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1978"></a><span class="ln">1978</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1979"></a><span class="ln">1979</span>              <span class="hljs-comment">// If the client cancelled, exit the loop. The MailboxProcessor</span>
<a id="L1980"></a><span class="ln">1980</span>              <span class="hljs-comment">// was started with ctx.RequestAborted so it&#39;s also being torn</span>
<a id="L1981"></a><span class="ln">1981</span>              <span class="hljs-comment">// down, but exiting explicitly lets the handler return cleanly.</span>
<a id="L1982"></a><span class="ln">1982</span>              <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">RequestAborted</span>.<span class="hljs-title">IsCancellationRequested</span> <span class="hljs-keyword">with</span>
<a id="L1983"></a><span class="ln">1983</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1984"></a><span class="ln">1984</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop ()
<a id="L1985"></a><span class="ln">1985</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">RetargetView</span> sidOpt) <span class="hljs-symbol">-&gt;</span>
<a id="L1986"></a><span class="ln">1986</span>              <span class="hljs-comment">// Signal-driven session retarget: a dashboard POST changed the</span>
<a id="L1987"></a><span class="ln">1987</span>              <span class="hljs-comment">// browser&#39;s viewing-session signal, so this connection must now</span>
<a id="L1988"></a><span class="ln">1988</span>              <span class="hljs-comment">// push the newly-selected session (or the picker when None).</span>
<a id="L1989"></a><span class="ln">1989</span>              retargetTo sidOpt
<a id="L1990"></a><span class="ln">1990</span>              <span class="hljs-keyword">try</span>
<a id="L1991"></a><span class="ln">1991</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushState () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L1992"></a><span class="ln">1992</span>              <span class="hljs-keyword">with</span>
<a id="L1993"></a><span class="ln">1993</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1994"></a><span class="ln">1994</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1995"></a><span class="ln">1995</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1996"></a><span class="ln">1996</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1997"></a><span class="ln">1997</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1998"></a><span class="ln">1998</span>              <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.debug <span class="hljs-string">&quot;[Dashboard SSE] pushState after retarget failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L1999"></a><span class="ln">1999</span>              <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop ()
<a id="L2000"></a><span class="ln">2000</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">SetCohortViewingSeq</span> seqOpt) <span class="hljs-symbol">-&gt;</span>
<a id="L2001"></a><span class="ln">2001</span>              <span class="hljs-comment">// Signal-driven cohort scrub retarget (&#167;6.5, Phase 2 item 16):</span>
<a id="L2002"></a><span class="ln">2002</span>              <span class="hljs-comment">// this connection&#39;s OWN viewed seq changed. Only this</span>
<a id="L2003"></a><span class="ln">2003</span>              <span class="hljs-comment">// connection&#39;s next `pushState` is affected — every other tab&#39;s</span>
<a id="L2004"></a><span class="ln">2004</span>              <span class="hljs-comment">// mailbox never sees this message at all.</span>
<a id="L2005"></a><span class="ln">2005</span>              currentCohortViewingSeq <span class="hljs-symbol">&lt;-</span> seqOpt
<a id="L2006"></a><span class="ln">2006</span>              <span class="hljs-keyword">try</span>
<a id="L2007"></a><span class="ln">2007</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushState () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L2008"></a><span class="ln">2008</span>              <span class="hljs-keyword">with</span>
<a id="L2009"></a><span class="ln">2009</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2010"></a><span class="ln">2010</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2011"></a><span class="ln">2011</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2012"></a><span class="ln">2012</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2013"></a><span class="ln">2013</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2014"></a><span class="ln">2014</span>              <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.debug <span class="hljs-string">&quot;[Dashboard SSE] pushState after cohort scrub failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L2015"></a><span class="ln">2015</span>              <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop ()
<a id="L2016"></a><span class="ln">2016</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">StateChange</span> change) <span class="hljs-symbol">-&gt;</span>
<a id="L2017"></a><span class="ln">2017</span>              <span class="hljs-comment">// Eval-to-pixel latency chain, stage 4/5 (vision &#167;3.4, &#167;7.4):</span>
<a id="L2018"></a><span class="ln">2018</span>              <span class="hljs-comment">// the push agent dequeued a state-change notification.</span>
<a id="L2019"></a><span class="ln">2019</span>              <span class="hljs-title">EvalLatencyTrace</span>.shared.<span class="hljs-title">StampPushReceived</span>()
<a id="L2020"></a><span class="ln">2020</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> renderBurst (<span class="hljs-title">StreamBurst</span>.add <span class="hljs-title">StreamBurst</span>.empty (<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">StateChange</span> change))
<a id="L2021"></a><span class="ln">2021</span>              <span class="hljs-comment">// Back-pressure: a burst that queued up WHILE the render above</span>
<a id="L2022"></a><span class="ln">2022</span>              <span class="hljs-comment">// was running must not wait for the next TryReceive — render it</span>
<a id="L2023"></a><span class="ln">2023</span>              <span class="hljs-comment">// now. Repeats until a render leaves the queue empty.</span>
<a id="L2024"></a><span class="ln">2024</span>              <span class="hljs-keyword">while</span> inbox.<span class="hljs-title">CurrentQueueLength</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">do</span>
<a id="L2025"></a><span class="ln">2025</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> renderBurst <span class="hljs-title">StreamBurst</span>.empty
<a id="L2026"></a><span class="ln">2026</span>              <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop ()
<a id="L2027"></a><span class="ln">2027</span>          }
<a id="L2028"></a><span class="ln">2028</span>          loop ()), ctx.<span class="hljs-title">RequestAborted</span>)
<a id="L2029"></a><span class="ln">2029</span>        infra.<span class="hljs-title">ConnectionChannels</span>.[clientId] <span class="hljs-symbol">&lt;-</span> pushAgent
<a id="L2030"></a><span class="ln">2030</span>        ownChannel.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> pushAgent
<a id="L2031"></a><span class="ln">2031</span>        <span class="hljs-keyword">use</span> _sub <span class="hljs-symbol">=</span> infra.<span class="hljs-title">StateChanged</span>.<span class="hljs-title">Subscribe</span>(<span class="hljs-keyword">fun</span> change <span class="hljs-symbol">-&gt;</span>
<a id="L2032"></a><span class="ln">2032</span>          <span class="hljs-keyword">try</span> pushAgent.<span class="hljs-title">Post</span>(<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">StateChange</span> change)
<a id="L2033"></a><span class="ln">2033</span>          <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L2034"></a><span class="ln">2034</span>        <span class="hljs-comment">// Initial live-bindings subscription — unless the first push already</span>
<a id="L2035"></a><span class="ln">2035</span>        <span class="hljs-comment">// retargeted (and so subscribed) while reconciling a dead session.</span>
<a id="L2036"></a><span class="ln">2036</span>        <span class="hljs-keyword">match</span> liveBindingsSub.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L2037"></a><span class="ln">2037</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> currentSessionOpt <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (subscribeLiveBindings infra clientId liveBindingsSub)
<a id="L2038"></a><span class="ln">2038</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2039"></a><span class="ln">2039</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> tcs.<span class="hljs-title">Task</span>
<a id="L2040"></a><span class="ln">2040</span>      <span class="hljs-keyword">finally</span>
<a id="L2041"></a><span class="ln">2041</span>        <span class="hljs-comment">// Whichever mode the stream ran in, its live-bindings watch ends with it.</span>
<a id="L2042"></a><span class="ln">2042</span>        liveBindingsSub.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Dispose</span>())
<a id="L2043"></a><span class="ln">2043</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Instrumentation</span>.sseConnectionsActive.<span class="hljs-title">Add</span>(<span class="hljs-symbol">-</span><span class="hljs-number">1L</span>)
<a id="L2044"></a><span class="ln">2044</span>        infra.<span class="hljs-title">ConnectionTracker</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Unregister</span>(clientId))
<a id="L2045"></a><span class="ln">2045</span>        infra.<span class="hljs-title">ActivityTracker</span>
<a id="L2046"></a><span class="ln">2046</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> tracker <span class="hljs-symbol">-&gt;</span>
<a id="L2047"></a><span class="ln">2047</span>          <span class="hljs-title">AgentActivityTracker</span>.forget tracker (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.<span class="hljs-title">Browser</span> clientId)))
<a id="L2048"></a><span class="ln">2048</span>        <span class="hljs-keyword">match</span> isNull (box ownChannel.<span class="hljs-title">Value</span>) <span class="hljs-keyword">with</span>
<a id="L2049"></a><span class="ln">2049</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2050"></a><span class="ln">2050</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> infra.<span class="hljs-title">ConnectionChannels</span>.<span class="hljs-title">TryRemove</span>(<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(clientId, ownChannel.<span class="hljs-title">Value</span>)) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2051"></a><span class="ln">2051</span>    }
<a id="L2052"></a><span class="ln">2052</span>  
<a id="L2053"></a><span class="ln">2053</span>  <span class="hljs-comment">/// Create the eval POST handler.</span>
<a id="L2054"></a><span class="ln">2054</span>  <span class="hljs-keyword">let</span> createEvalHandler
<a id="L2055"></a><span class="ln">2055</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L2056"></a><span class="ln">2056</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L2057"></a><span class="ln">2057</span>    (evalCode<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L2058"></a><span class="ln">2058</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2059"></a><span class="ln">2059</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2060"></a><span class="ln">2060</span>      <span class="hljs-keyword">try</span>
<a id="L2061"></a><span class="ln">2061</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2062"></a><span class="ln">2062</span>        <span class="hljs-keyword">let</span> code <span class="hljs-symbol">=</span>
<a id="L2063"></a><span class="ln">2063</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;code&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L2064"></a><span class="ln">2064</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2065"></a><span class="ln">2065</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2066"></a><span class="ln">2066</span>        <span class="hljs-keyword">let</span> sessionIdStr <span class="hljs-symbol">=</span>
<a id="L2067"></a><span class="ln">2067</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L2068"></a><span class="ln">2068</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2069"></a><span class="ln">2069</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2070"></a><span class="ln">2070</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">EvalRequest</span>.decide { <span class="hljs-title">Code</span> <span class="hljs-symbol">=</span> code; <span class="hljs-title">ViewingSessionId</span> <span class="hljs-symbol">=</span> sessionIdStr } <span class="hljs-keyword">with</span>
<a id="L2071"></a><span class="ln">2071</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L2072"></a><span class="ln">2072</span>          <span class="hljs-comment">// The code signal is left alone: the box keeps what the person typed, and the page says why nothing ran.</span>
<a id="L2073"></a><span class="ln">2073</span>          <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2074"></a><span class="ln">2074</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span>(<span class="hljs-title">EvalRefusal</span>.describe refusal))
<a id="L2075"></a><span class="ln">2075</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(sessionId, codeWithTerminator) <span class="hljs-symbol">-&gt;</span>
<a id="L2076"></a><span class="ln">2076</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> evalCode sessionId codeWithTerminator
<a id="L2077"></a><span class="ln">2077</span>          <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2078"></a><span class="ln">2078</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-string">&quot;code&quot;</span>) <span class="hljs-string">&quot;&quot;</span>
<a id="L2079"></a><span class="ln">2079</span>          <span class="hljs-comment">// The action response owns this interaction. Render the freshly</span>
<a id="L2080"></a><span class="ln">2080</span>          <span class="hljs-comment">// committed snapshot here so Datastar cannot drop an overlapping</span>
<a id="L2081"></a><span class="ln">2081</span>          <span class="hljs-comment">// long-lived stream morph while this POST is still resolving.</span>
<a id="L2082"></a><span class="ln">2082</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> built <span class="hljs-symbol">=</span>
<a id="L2083"></a><span class="ln">2083</span>            buildDashboardSnapshot
<a id="L2084"></a><span class="ln">2084</span>              { <span class="hljs-title">Queries</span> <span class="hljs-symbol">=</span> q
<a id="L2085"></a><span class="ln">2085</span>                <span class="hljs-title">Infra</span> <span class="hljs-symbol">=</span> infra
<a id="L2086"></a><span class="ln">2086</span>                <span class="hljs-title">CurrentSessionId</span> <span class="hljs-symbol">=</span> sessionId
<a id="L2087"></a><span class="ln">2087</span>                <span class="hljs-title">LastSessionId</span> <span class="hljs-symbol">=</span> sessionId
<a id="L2088"></a><span class="ln">2088</span>                <span class="hljs-title">LastWorkingDir</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sessionId
<a id="L2089"></a><span class="ln">2089</span>                <span class="hljs-title">LastThemeName</span> <span class="hljs-symbol">=</span> defaultThemeName
<a id="L2090"></a><span class="ln">2090</span>                <span class="hljs-title">Answers</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerAnswers</span>.<span class="hljs-title">Fetch</span>
<a id="L2091"></a><span class="ln">2091</span>                <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> []
<a id="L2092"></a><span class="ln">2092</span>                <span class="hljs-title">FrictionOptIn</span> <span class="hljs-symbol">=</span> frictionOptInFor (clientIdFromSignals doc)
<a id="L2093"></a><span class="ln">2093</span>                <span class="hljs-title">Look</span> <span class="hljs-symbol">=</span> pageLookOf (clientIdFromSignals doc) }
<a id="L2094"></a><span class="ln">2094</span>          <span class="hljs-keyword">let</span> snapRaw <span class="hljs-symbol">=</span> built.<span class="hljs-title">Snapshot</span>
<a id="L2095"></a><span class="ln">2095</span>          <span class="hljs-comment">// Same panel visibility the stream uses, so this morph and the next</span>
<a id="L2096"></a><span class="ln">2096</span>          <span class="hljs-comment">// stream push agree on which panels exist.</span>
<a id="L2097"></a><span class="ln">2097</span>          <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">=</span> panelFactsFor q infra (<span class="hljs-title">Some</span> sessionId) (clientIdFromSignals doc)
<a id="L2098"></a><span class="ln">2098</span>          <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">=</span>
<a id="L2099"></a><span class="ln">2099</span>            <span class="hljs-title">PanelVisibility</span>.apply facts snapRaw
<a id="L2100"></a><span class="ln">2100</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">DashboardNewSession</span>.apply (clientIdFromSignals doc)
<a id="L2101"></a><span class="ln">2101</span>          <span class="hljs-comment">// DIAGNOSTIC: log output panel HTML to verify content is present.</span>
<a id="L2102"></a><span class="ln">2102</span>          <span class="hljs-comment">// Render once — the node built here is reused for the patch below.</span>
<a id="L2103"></a><span class="ln">2103</span>          <span class="hljs-keyword">let</span> mainNode <span class="hljs-symbol">=</span> renderMainContentIn (paneLayoutViewFor q (<span class="hljs-title">Some</span> sessionId) facts) snap
<a id="L2104"></a><span class="ln">2104</span>          <span class="hljs-keyword">let</span> mainHtml <span class="hljs-symbol">=</span> renderNode mainNode
<a id="L2105"></a><span class="ln">2105</span>          <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[eval-POST] mainHtml.Length=%d sessionId=%s&quot;</span> mainHtml.<span class="hljs-title">Length</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)
<a id="L2106"></a><span class="ln">2106</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx mainNode
<a id="L2107"></a><span class="ln">2107</span>          <span class="hljs-keyword">let</span> displayResult, cssClass <span class="hljs-symbol">=</span>
<a id="L2108"></a><span class="ln">2108</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2109"></a><span class="ln">2109</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> msg <span class="hljs-symbol">-&gt;</span> msg, <span class="hljs-string">&quot;output-line output-result&quot;</span>
<a id="L2110"></a><span class="ln">2110</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L2111"></a><span class="ln">2111</span>              err
<a id="L2112"></a><span class="ln">2112</span>                .<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;FSharp.Compiler.Interactive.Shell+FsiCompilationException: &quot;</span>, <span class="hljs-string">&quot;&quot;</span>)
<a id="L2113"></a><span class="ln">2113</span>                .<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;Evaluation failed: &quot;</span>, <span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>),
<a id="L2114"></a><span class="ln">2114</span>              <span class="hljs-string">&quot;output-line output-error&quot;</span>
<a id="L2115"></a><span class="ln">2115</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultShown cssClass displayResult)
<a id="L2116"></a><span class="ln">2116</span>      <span class="hljs-keyword">with</span>
<a id="L2117"></a><span class="ln">2117</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()  <span class="hljs-comment">// 413 already written by readSignalsJsonSized</span>
<a id="L2118"></a><span class="ln">2118</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2119"></a><span class="ln">2119</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2120"></a><span class="ln">2120</span>    }
<a id="L2121"></a><span class="ln">2121</span>  <span class="hljs-keyword">let</span> createEvalFileHandler
<a id="L2122"></a><span class="ln">2122</span>    (getSessionWorkingDir<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> string)
<a id="L2123"></a><span class="ln">2123</span>    (evalCode<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L2124"></a><span class="ln">2124</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2125"></a><span class="ln">2125</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2126"></a><span class="ln">2126</span>      <span class="hljs-keyword">try</span>
<a id="L2127"></a><span class="ln">2127</span>        <span class="hljs-comment">// W5(R7): 1 MB size cap — eval-file was sending full file content without limit.</span>
<a id="L2128"></a><span class="ln">2128</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> checkBodySize ctx
<a id="L2129"></a><span class="ln">2129</span>        <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Body</span>)
<a id="L2130"></a><span class="ln">2130</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> reader.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L2131"></a><span class="ln">2131</span>        <span class="hljs-keyword">use</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(body)
<a id="L2132"></a><span class="ln">2132</span>        <span class="hljs-keyword">let</span> filePath <span class="hljs-symbol">=</span>
<a id="L2133"></a><span class="ln">2133</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;path&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L2134"></a><span class="ln">2134</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2135"></a><span class="ln">2135</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2136"></a><span class="ln">2136</span>        <span class="hljs-keyword">let</span> sessionIdStr <span class="hljs-symbol">=</span>
<a id="L2137"></a><span class="ln">2137</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L2138"></a><span class="ln">2138</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2139"></a><span class="ln">2139</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2140"></a><span class="ln">2140</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate sessionIdStr <span class="hljs-keyword">with</span>
<a id="L2141"></a><span class="ln">2141</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2142"></a><span class="ln">2142</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L2143"></a><span class="ln">2143</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Invalid session ID&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L2144"></a><span class="ln">2144</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L2145"></a><span class="ln">2145</span>          <span class="hljs-comment">// W1: Canonicalize and confirm the requested file is inside the session&#39;s working directory.</span>
<a id="L2146"></a><span class="ln">2146</span>          <span class="hljs-comment">// This prevents path traversal attacks like {&quot;path&quot;:&quot;C:/Users/.ssh/id_rsa&quot;}.</span>
<a id="L2147"></a><span class="ln">2147</span>          <span class="hljs-comment">// W1(R7): Use ResolveLinkTarget(returnFinalTarget=true) to handle directory symlinks too.</span>
<a id="L2148"></a><span class="ln">2148</span>          <span class="hljs-comment">// W1(R8): Hoist canonical before isContained check so the SAME value is used for both</span>
<a id="L2149"></a><span class="ln">2149</span>          <span class="hljs-comment">//         the containment check and the actual read (eliminates TOCTOU/invariant violation).</span>
<a id="L2150"></a><span class="ln">2150</span>          <span class="hljs-keyword">let</span> workingDir <span class="hljs-symbol">=</span> getSessionWorkingDir sessionId
<a id="L2151"></a><span class="ln">2151</span>          <span class="hljs-keyword">let</span> resolveRealPath (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2152"></a><span class="ln">2152</span>            <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> p
<a id="L2153"></a><span class="ln">2153</span>            <span class="hljs-keyword">let</span> fsi <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">FileSystemInfo</span> <span class="hljs-symbol">=</span>
<a id="L2154"></a><span class="ln">2154</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>(full) <span class="hljs-keyword">with</span>
<a id="L2155"></a><span class="ln">2155</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DirectoryInfo</span>(full) <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">FileSystemInfo</span>
<a id="L2156"></a><span class="ln">2156</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileInfo</span>(full) <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">FileSystemInfo</span>
<a id="L2157"></a><span class="ln">2157</span>            <span class="hljs-keyword">match</span> fsi.<span class="hljs-title">ResolveLinkTarget</span>(returnFinalTarget <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>) <span class="hljs-keyword">with</span>
<a id="L2158"></a><span class="ln">2158</span>            <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> full
<a id="L2159"></a><span class="ln">2159</span>            <span class="hljs-symbol">|</span> resolved <span class="hljs-symbol">-&gt;</span> resolved.<span class="hljs-title">FullName</span>
<a id="L2160"></a><span class="ln">2160</span>          <span class="hljs-keyword">let</span> canonical <span class="hljs-symbol">=</span> resolveRealPath filePath
<a id="L2161"></a><span class="ln">2161</span>          <span class="hljs-keyword">let</span> canonicalDir <span class="hljs-symbol">=</span> resolveRealPath workingDir
<a id="L2162"></a><span class="ln">2162</span>          <span class="hljs-keyword">let</span> isContained <span class="hljs-symbol">=</span>
<a id="L2163"></a><span class="ln">2163</span>            <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> filePath <span class="hljs-symbol">||</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> workingDir)
<a id="L2164"></a><span class="ln">2164</span>            <span class="hljs-symbol">&amp;&amp;</span> (canonical.<span class="hljs-title">StartsWith</span>(
<a id="L2165"></a><span class="ln">2165</span>                  canonicalDir <span class="hljs-symbol">+</span> string <span class="hljs-title">Path</span>.<span class="hljs-title">DirectorySeparatorChar</span>,
<a id="L2166"></a><span class="ln">2166</span>                  <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L2167"></a><span class="ln">2167</span>                <span class="hljs-symbol">||</span> canonical.<span class="hljs-title">Equals</span>(canonicalDir, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L2168"></a><span class="ln">2168</span>          <span class="hljs-keyword">match</span> isContained <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> canonical <span class="hljs-keyword">with</span>
<a id="L2169"></a><span class="ln">2169</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2170"></a><span class="ln">2170</span>            ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">403</span>
<a id="L2171"></a><span class="ln">2171</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> success <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>; error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;File not found or outside session working directory&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L2172"></a><span class="ln">2172</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2173"></a><span class="ln">2173</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> code <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllTextAsync</span>(canonical)
<a id="L2174"></a><span class="ln">2174</span>            <span class="hljs-keyword">let</span> codeWithTerminator <span class="hljs-symbol">=</span>
<a id="L2175"></a><span class="ln">2175</span>              <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> code.<span class="hljs-title">TrimEnd</span>()
<a id="L2176"></a><span class="ln">2176</span>              <span class="hljs-keyword">match</span> trimmed.<span class="hljs-title">EndsWith</span>(<span class="hljs-string">&quot;;;&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L2177"></a><span class="ln">2177</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> code
<a id="L2178"></a><span class="ln">2178</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s;;&quot;</span> trimmed
<a id="L2179"></a><span class="ln">2179</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> evalCode sessionId codeWithTerminator
<a id="L2180"></a><span class="ln">2180</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2181"></a><span class="ln">2181</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> success <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>; result <span class="hljs-symbol">=</span> msg <span class="hljs-symbol">|</span>})
<a id="L2182"></a><span class="ln">2182</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L2183"></a><span class="ln">2183</span>              ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">422</span>
<a id="L2184"></a><span class="ln">2184</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> success <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>; error <span class="hljs-symbol">=</span> err <span class="hljs-symbol">|</span>})
<a id="L2185"></a><span class="ln">2185</span>      <span class="hljs-keyword">with</span>
<a id="L2186"></a><span class="ln">2186</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()  <span class="hljs-comment">// 413 already written</span>
<a id="L2187"></a><span class="ln">2187</span>      <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L2188"></a><span class="ln">2188</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">500</span>
<a id="L2189"></a><span class="ln">2189</span>        <span class="hljs-keyword">let</span> details <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.toJson (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">Unexpected</span> ex)
<a id="L2190"></a><span class="ln">2190</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>(
<a id="L2191"></a><span class="ln">2191</span>              {<span class="hljs-symbol">|</span> success <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L2192"></a><span class="ln">2192</span>                 error <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.describe (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">Unexpected</span> ex)
<a id="L2193"></a><span class="ln">2193</span>                 errorDetails <span class="hljs-symbol">=</span> details <span class="hljs-symbol">|</span>})
<a id="L2194"></a><span class="ln">2194</span>    }
<a id="L2195"></a><span class="ln">2195</span>  <span class="hljs-keyword">let</span> createCompletionsHandler
<a id="L2196"></a><span class="ln">2196</span>    (getCompletions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Features</span>.<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionItem</span> list<span class="hljs-symbol">&gt;</span>)
<a id="L2197"></a><span class="ln">2197</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2198"></a><span class="ln">2198</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2199"></a><span class="ln">2199</span>      <span class="hljs-keyword">try</span>
<a id="L2200"></a><span class="ln">2200</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2201"></a><span class="ln">2201</span>        <span class="hljs-keyword">let</span> code <span class="hljs-symbol">=</span>
<a id="L2202"></a><span class="ln">2202</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">Code</span>) <span class="hljs-keyword">with</span>
<a id="L2203"></a><span class="ln">2203</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2204"></a><span class="ln">2204</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2205"></a><span class="ln">2205</span>        <span class="hljs-keyword">let</span> cursorPos <span class="hljs-symbol">=</span>
<a id="L2206"></a><span class="ln">2206</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">CursorPos</span>) <span class="hljs-keyword">with</span>
<a id="L2207"></a><span class="ln">2207</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span>
<a id="L2208"></a><span class="ln">2208</span>            <span class="hljs-keyword">match</span> prop.<span class="hljs-title">ValueKind</span> <span class="hljs-keyword">with</span>
<a id="L2209"></a><span class="ln">2209</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">Number</span> <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetInt32</span>()
<a id="L2210"></a><span class="ln">2210</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2211"></a><span class="ln">2211</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span>(prop.<span class="hljs-title">GetString</span>()) <span class="hljs-keyword">with</span>
<a id="L2212"></a><span class="ln">2212</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-symbol">-&gt;</span> v
<a id="L2213"></a><span class="ln">2213</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L2214"></a><span class="ln">2214</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L2215"></a><span class="ln">2215</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L2216"></a><span class="ln">2216</span>        <span class="hljs-keyword">let</span> sessionIdStr <span class="hljs-symbol">=</span>
<a id="L2217"></a><span class="ln">2217</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L2218"></a><span class="ln">2218</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2219"></a><span class="ln">2219</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2220"></a><span class="ln">2220</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2221"></a><span class="ln">2221</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> code <span class="hljs-symbol">||</span> cursorPos <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2222"></a><span class="ln">2222</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2223"></a><span class="ln">2223</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderCompletionDropdown [] <span class="hljs-number">0</span>)
<a id="L2224"></a><span class="ln">2224</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2225"></a><span class="ln">2225</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate sessionIdStr <span class="hljs-keyword">with</span>
<a id="L2226"></a><span class="ln">2226</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2227"></a><span class="ln">2227</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderCompletionDropdown [] <span class="hljs-number">0</span>)
<a id="L2228"></a><span class="ln">2228</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L2229"></a><span class="ln">2229</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> items <span class="hljs-symbol">=</span> getCompletions sessionId code cursorPos
<a id="L2230"></a><span class="ln">2230</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderCompletionDropdown items cursorPos)
<a id="L2231"></a><span class="ln">2231</span>      <span class="hljs-keyword">with</span>
<a id="L2232"></a><span class="ln">2232</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2233"></a><span class="ln">2233</span>      <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L2234"></a><span class="ln">2234</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">500</span>
<a id="L2235"></a><span class="ln">2235</span>        <span class="hljs-keyword">let</span> details <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.toJson (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">Unexpected</span> ex)
<a id="L2236"></a><span class="ln">2236</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>(
<a id="L2237"></a><span class="ln">2237</span>              {<span class="hljs-symbol">|</span> success <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L2238"></a><span class="ln">2238</span>                 error <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.describe (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.<span class="hljs-title">Unexpected</span> ex)
<a id="L2239"></a><span class="ln">2239</span>                 errorDetails <span class="hljs-symbol">=</span> details <span class="hljs-symbol">|</span>})
<a id="L2240"></a><span class="ln">2240</span>    }
<a id="L2241"></a><span class="ln">2241</span>  
<a id="L2242"></a><span class="ln">2242</span>  <span class="hljs-comment">/// Create the reset POST handler. `label` names the action in every message</span>
<a id="L2243"></a><span class="ln">2243</span>  <span class="hljs-comment">/// (&quot;Reset&quot; / &quot;Hard Reset&quot;) so one handler serves both routes.</span>
<a id="L2244"></a><span class="ln">2244</span>  <span class="hljs-keyword">let</span> createResetHandler
<a id="L2245"></a><span class="ln">2245</span>    (label<span class="hljs-symbol">:</span> string)
<a id="L2246"></a><span class="ln">2246</span>    (resetSession<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L2247"></a><span class="ln">2247</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2248"></a><span class="ln">2248</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2249"></a><span class="ln">2249</span>      <span class="hljs-keyword">try</span>
<a id="L2250"></a><span class="ln">2250</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionIdResult <span class="hljs-symbol">=</span> task {
<a id="L2251"></a><span class="ln">2251</span>          <span class="hljs-keyword">try</span>
<a id="L2252"></a><span class="ln">2252</span>            <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2253"></a><span class="ln">2253</span>            <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L2254"></a><span class="ln">2254</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate (prop.<span class="hljs-title">GetString</span>())
<a id="L2255"></a><span class="ln">2255</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;Missing viewingSessionId&quot;</span>
<a id="L2256"></a><span class="ln">2256</span>          <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L2257"></a><span class="ln">2257</span>            <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[Dashboard] Session ID extraction from JSON failed: %s\n%s&quot;</span> ex.<span class="hljs-title">Message</span> (ex.<span class="hljs-title">StackTrace</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>)
<a id="L2258"></a><span class="ln">2258</span>            <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;Failed to parse request&quot;</span>
<a id="L2259"></a><span class="ln">2259</span>        }
<a id="L2260"></a><span class="ln">2260</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2261"></a><span class="ln">2261</span>        <span class="hljs-keyword">match</span> sessionIdResult <span class="hljs-keyword">with</span>
<a id="L2262"></a><span class="ln">2262</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> errMsg <span class="hljs-symbol">-&gt;</span>
<a id="L2263"></a><span class="ln">2263</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> label errMsg))
<a id="L2264"></a><span class="ln">2264</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L2265"></a><span class="ln">2265</span>          <span class="hljs-comment">// Immediate feedback: show the in-flight state before the reset</span>
<a id="L2266"></a><span class="ln">2266</span>          <span class="hljs-comment">// itself (which can take seconds — minutes for a hard-reset</span>
<a id="L2267"></a><span class="ln">2267</span>          <span class="hljs-comment">// rebuild) resolves. Mirrors the teardown path&#39;s immediate</span>
<a id="L2268"></a><span class="ln">2268</span>          <span class="hljs-comment">// &quot;◐ Stopping…&quot; card swap (roast UX-8: RESET/HARD_RESET showed</span>
<a id="L2269"></a><span class="ln">2269</span>          <span class="hljs-comment">// nothing until the action itself finished).</span>
<a id="L2270"></a><span class="ln">2270</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultInfo (sprintf <span class="hljs-string">&quot;%s: in progress…&quot;</span> label))
<a id="L2271"></a><span class="ln">2271</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> resetSession sessionId
<a id="L2272"></a><span class="ln">2272</span>          <span class="hljs-keyword">let</span> msg <span class="hljs-symbol">=</span>
<a id="L2273"></a><span class="ln">2273</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2274"></a><span class="ln">2274</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> m <span class="hljs-symbol">-&gt;</span> m
<a id="L2275"></a><span class="ln">2275</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Failed: %s&quot;</span> e
<a id="L2276"></a><span class="ln">2276</span>          <span class="hljs-keyword">let</span> resultHtml <span class="hljs-symbol">=</span>
<a id="L2277"></a><span class="ln">2277</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalResult</span> ] [
<a id="L2278"></a><span class="ln">2278</span>              <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; white-space: pre-wrap;&quot;</span> ] [
<a id="L2279"></a><span class="ln">2279</span>                textEnc (sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> label msg)
<a id="L2280"></a><span class="ln">2280</span>              ]
<a id="L2281"></a><span class="ln">2281</span>            ]
<a id="L2282"></a><span class="ln">2282</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx resultHtml
<a id="L2283"></a><span class="ln">2283</span>          <span class="hljs-comment">// Clear stale output after reset (Bug #5)</span>
<a id="L2284"></a><span class="ln">2284</span>          <span class="hljs-keyword">let</span> clearedOutput <span class="hljs-symbol">=</span>
<a id="L2285"></a><span class="ln">2285</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">OutputPanel</span> ] [
<a id="L2286"></a><span class="ln">2286</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 0.5rem;&quot;</span> ] [
<a id="L2287"></a><span class="ln">2287</span>                textEnc (sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> label msg)
<a id="L2288"></a><span class="ln">2288</span>              ]
<a id="L2289"></a><span class="ln">2289</span>            ]
<a id="L2290"></a><span class="ln">2290</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx clearedOutput
<a id="L2291"></a><span class="ln">2291</span>      <span class="hljs-keyword">with</span>
<a id="L2292"></a><span class="ln">2292</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2293"></a><span class="ln">2293</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2294"></a><span class="ln">2294</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2295"></a><span class="ln">2295</span>    }
<a id="L2296"></a><span class="ln">2296</span>  
<a id="L2297"></a><span class="ln">2297</span>  <span class="hljs-comment">/// The ONLY place `/dashboard/switch-workflow` makes a real network call:</span>
<a id="L2298"></a><span class="ln">2298</span>  <span class="hljs-comment">/// the SAME REST route VS Code already uses (`POST</span>
<a id="L2299"></a><span class="ln">2299</span>  <span class="hljs-comment">/// /api/sessions/{sid}/workflow`, `McpServer.fs`), reached over loopback on</span>
<a id="L2300"></a><span class="ln">2300</span>  <span class="hljs-comment">/// the daemon&#39;s own MCP/API port (`infra.McpPort`) instead of a second,</span>
<a id="L2301"></a><span class="ln">2301</span>  <span class="hljs-comment">/// independent switch implementation — one route, one implementation, for</span>
<a id="L2302"></a><span class="ln">2302</span>  <span class="hljs-comment">/// every client that wants to switch a session&#39;s workflow.</span>
<a id="L2303"></a><span class="ln">2303</span>  <span class="hljs-keyword">let</span> switchWorkflowViaApi
<a id="L2304"></a><span class="ln">2304</span>    (mcpPort<span class="hljs-symbol">:</span> int)
<a id="L2305"></a><span class="ln">2305</span>    (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>)
<a id="L2306"></a><span class="ln">2306</span>    (target<span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>)
<a id="L2307"></a><span class="ln">2307</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2308"></a><span class="ln">2308</span>    task {
<a id="L2309"></a><span class="ln">2309</span>      <span class="hljs-keyword">try</span>
<a id="L2310"></a><span class="ln">2310</span>        <span class="hljs-keyword">use</span> http <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpClient</span>()
<a id="L2311"></a><span class="ln">2311</span>        <span class="hljs-comment">// A HotReload switch can rebuild the target project before the new</span>
<a id="L2312"></a><span class="ln">2312</span>        <span class="hljs-comment">// worker is ready — generous, matching Hard Reset&#39;s own expectations</span>
<a id="L2313"></a><span class="ln">2313</span>        <span class="hljs-comment">// (SessionBuild&#39;s kill timer) rather than a short eval-style timeout.</span>
<a id="L2314"></a><span class="ln">2314</span>        http.<span class="hljs-title">Timeout</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Timeouts</span>.workflowSwitchRequest
<a id="L2315"></a><span class="ln">2315</span>        <span class="hljs-keyword">let</span> url <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;http://127.0.0.1:%d/api/sessions/%s/workflow&quot;</span> mcpPort (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)
<a id="L2316"></a><span class="ln">2316</span>        <span class="hljs-keyword">let</span> bodyJson <span class="hljs-symbol">=</span> <span class="hljs-title">Json</span>.serialize <span class="hljs-title">Json</span>.standard {<span class="hljs-symbol">|</span> workflow <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowSwitch</span>.requestValue target <span class="hljs-symbol">|</span>}
<a id="L2317"></a><span class="ln">2317</span>        <span class="hljs-keyword">use</span> req <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpRequestMessage</span>(<span class="hljs-title">HttpMethod</span>.<span class="hljs-title">Post</span>, url)
<a id="L2318"></a><span class="ln">2318</span>        req.<span class="hljs-title">Content</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StringContent</span>(bodyJson, <span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>, <span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L2319"></a><span class="ln">2319</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> http.<span class="hljs-title">SendAsync</span>(req)
<a id="L2320"></a><span class="ln">2320</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L2321"></a><span class="ln">2321</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">WorkflowSwitch</span>.parseResponse (int resp.<span class="hljs-title">StatusCode</span>) body
<a id="L2322"></a><span class="ln">2322</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L2323"></a><span class="ln">2323</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Could not reach the session API: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L2324"></a><span class="ln">2324</span>    }
<a id="L2325"></a><span class="ln">2325</span>  
<a id="L2326"></a><span class="ln">2326</span>  <span class="hljs-comment">/// Create the workflow-switch POST handler. Parametrized over `getCurrentLabel`</span>
<a id="L2327"></a><span class="ln">2327</span>  <span class="hljs-comment">/// and `switchWorkflow` (mirroring `createResetHandler`&#39;s injection of</span>
<a id="L2328"></a><span class="ln">2328</span>  <span class="hljs-comment">/// `resetSession`) purely for testability — a fake of each lets tests drive</span>
<a id="L2329"></a><span class="ln">2329</span>  <span class="hljs-comment">/// every branch (unknown session, bad target, API success, API failure)</span>
<a id="L2330"></a><span class="ln">2330</span>  <span class="hljs-comment">/// with no network and no daemon. Production wiring (`createEndpoints`)</span>
<a id="L2331"></a><span class="ln">2331</span>  <span class="hljs-comment">/// supplies `switchWorkflowViaApi infra.McpPort`, the only place a real HTTP</span>
<a id="L2332"></a><span class="ln">2332</span>  <span class="hljs-comment">/// call happens.</span>
<a id="L2333"></a><span class="ln">2333</span>  <span class="hljs-keyword">let</span> createWorkflowSwitchHandler
<a id="L2334"></a><span class="ln">2334</span>    (getCurrentLabel<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> string)
<a id="L2335"></a><span class="ln">2335</span>    (switchWorkflow<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L2336"></a><span class="ln">2336</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2337"></a><span class="ln">2337</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2338"></a><span class="ln">2338</span>      <span class="hljs-keyword">try</span>
<a id="L2339"></a><span class="ln">2339</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionIdResult, targetRaw <span class="hljs-symbol">=</span> task {
<a id="L2340"></a><span class="ln">2340</span>          <span class="hljs-keyword">try</span>
<a id="L2341"></a><span class="ln">2341</span>            <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2342"></a><span class="ln">2342</span>            <span class="hljs-keyword">let</span> sidResult <span class="hljs-symbol">=</span>
<a id="L2343"></a><span class="ln">2343</span>              <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L2344"></a><span class="ln">2344</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate (prop.<span class="hljs-title">GetString</span>())
<a id="L2345"></a><span class="ln">2345</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;Missing viewingSessionId&quot;</span>
<a id="L2346"></a><span class="ln">2346</span>            <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span>
<a id="L2347"></a><span class="ln">2347</span>              <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">WorkflowTarget</span>) <span class="hljs-keyword">with</span>
<a id="L2348"></a><span class="ln">2348</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-keyword">when</span> prop.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2349"></a><span class="ln">2349</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2350"></a><span class="ln">2350</span>            <span class="hljs-keyword">return</span> sidResult, target
<a id="L2351"></a><span class="ln">2351</span>          <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L2352"></a><span class="ln">2352</span>            <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[Dashboard] workflow-switch request parse failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L2353"></a><span class="ln">2353</span>            <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;Failed to parse request&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L2354"></a><span class="ln">2354</span>        }
<a id="L2355"></a><span class="ln">2355</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2356"></a><span class="ln">2356</span>        <span class="hljs-keyword">match</span> sessionIdResult, <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.tryOfString targetRaw <span class="hljs-keyword">with</span>
<a id="L2357"></a><span class="ln">2357</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> errMsg, _ <span class="hljs-symbol">-&gt;</span>
<a id="L2358"></a><span class="ln">2358</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Workflow switch: %s&quot;</span> errMsg))
<a id="L2359"></a><span class="ln">2359</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2360"></a><span class="ln">2360</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Workflow switch: unrecognized workflow &#39;%s&#39;&quot;</span> targetRaw))
<a id="L2361"></a><span class="ln">2361</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId, <span class="hljs-title">Some</span> target <span class="hljs-symbol">-&gt;</span>
<a id="L2362"></a><span class="ln">2362</span>          <span class="hljs-keyword">let</span> currentLabel <span class="hljs-symbol">=</span> getCurrentLabel sessionId
<a id="L2363"></a><span class="ln">2363</span>          <span class="hljs-keyword">let</span> targetLabel <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.label target
<a id="L2364"></a><span class="ln">2364</span>          <span class="hljs-comment">// Immediate feedback: swap the picker for a &quot;switching…&quot; status</span>
<a id="L2365"></a><span class="ln">2365</span>          <span class="hljs-comment">// BEFORE awaiting the restart (which can take seconds — a rebuild if</span>
<a id="L2366"></a><span class="ln">2366</span>          <span class="hljs-comment">// the worker needs one) — the teardown path&#39;s own best pattern</span>
<a id="L2367"></a><span class="ln">2367</span>          <span class="hljs-comment">// (renderTeardownCard, roast UX-8), applied here.</span>
<a id="L2368"></a><span class="ln">2368</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderWorkflowSwitcherPending targetLabel sessionId)
<a id="L2369"></a><span class="ln">2369</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> switchWorkflow sessionId target
<a id="L2370"></a><span class="ln">2370</span>          <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2371"></a><span class="ln">2371</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L2372"></a><span class="ln">2372</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderWorkflowSwitcher targetLabel (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId))
<a id="L2373"></a><span class="ln">2373</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultInfo message)
<a id="L2374"></a><span class="ln">2374</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L2375"></a><span class="ln">2375</span>            <span class="hljs-comment">// Revert to the workflow the session is ACTUALLY still running —</span>
<a id="L2376"></a><span class="ln">2376</span>            <span class="hljs-comment">// never leave the control stuck showing the failed target.</span>
<a id="L2377"></a><span class="ln">2377</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderWorkflowSwitcher currentLabel (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId))
<a id="L2378"></a><span class="ln">2378</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Workflow switch failed: %s&quot;</span> err))
<a id="L2379"></a><span class="ln">2379</span>      <span class="hljs-keyword">with</span>
<a id="L2380"></a><span class="ln">2380</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2381"></a><span class="ln">2381</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2382"></a><span class="ln">2382</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2383"></a><span class="ln">2383</span>    }
<a id="L2384"></a><span class="ln">2384</span>  
<a id="L2385"></a><span class="ln">2385</span>  <span class="hljs-comment">/// Cancel the session&#39;s in-flight eval. Cooperative on the worker side (CTS</span>
<a id="L2386"></a><span class="ln">2386</span>  <span class="hljs-comment">/// cancel + thread interrupt — see `DashboardActions.CancelEval`&#39;s doc): this</span>
<a id="L2387"></a><span class="ln">2387</span>  <span class="hljs-comment">/// genuinely stops an eval blocked on I/O or one that checks a cancellation</span>
<a id="L2388"></a><span class="ln">2388</span>  <span class="hljs-comment">/// token, but it CANNOT preempt a tight synchronous CPU loop with no yield</span>
<a id="L2389"></a><span class="ln">2389</span>  <span class="hljs-comment">/// point (e.g. `while true do ()`) — .NET has no safe way to abort a running</span>
<a id="L2390"></a><span class="ln">2390</span>  <span class="hljs-comment">/// thread, so that case is left running until a Hard Reset kills the worker.</span>
<a id="L2391"></a><span class="ln">2391</span>  <span class="hljs-comment">/// Only the eval-result slot is patched here with an immediate acknowledgement;</span>
<a id="L2392"></a><span class="ln">2392</span>  <span class="hljs-comment">/// the still-pending `/dashboard/eval` request (if cancellation actually takes)</span>
<a id="L2393"></a><span class="ln">2393</span>  <span class="hljs-comment">/// resolves on its own and re-renders the full snapshot, clearing $actionLoading.</span>
<a id="L2394"></a><span class="ln">2394</span>  <span class="hljs-keyword">let</span> createCancelEvalHandler
<a id="L2395"></a><span class="ln">2395</span>    (cancelEval<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L2396"></a><span class="ln">2396</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2397"></a><span class="ln">2397</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2398"></a><span class="ln">2398</span>      <span class="hljs-keyword">try</span>
<a id="L2399"></a><span class="ln">2399</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionIdResult <span class="hljs-symbol">=</span> task {
<a id="L2400"></a><span class="ln">2400</span>          <span class="hljs-keyword">try</span>
<a id="L2401"></a><span class="ln">2401</span>            <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2402"></a><span class="ln">2402</span>            <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L2403"></a><span class="ln">2403</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate (prop.<span class="hljs-title">GetString</span>())
<a id="L2404"></a><span class="ln">2404</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;Missing viewingSessionId&quot;</span>
<a id="L2405"></a><span class="ln">2405</span>          <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L2406"></a><span class="ln">2406</span>            <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[Dashboard] Session ID extraction from JSON failed: %s\n%s&quot;</span> ex.<span class="hljs-title">Message</span> (ex.<span class="hljs-title">StackTrace</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>)
<a id="L2407"></a><span class="ln">2407</span>            <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;Failed to parse request&quot;</span>
<a id="L2408"></a><span class="ln">2408</span>        }
<a id="L2409"></a><span class="ln">2409</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2410"></a><span class="ln">2410</span>        <span class="hljs-keyword">match</span> sessionIdResult <span class="hljs-keyword">with</span>
<a id="L2411"></a><span class="ln">2411</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> errMsg <span class="hljs-symbol">-&gt;</span>
<a id="L2412"></a><span class="ln">2412</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Cancel: %s&quot;</span> errMsg))
<a id="L2413"></a><span class="ln">2413</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L2414"></a><span class="ln">2414</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> cancelEval sessionId
<a id="L2415"></a><span class="ln">2415</span>          <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2416"></a><span class="ln">2416</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultInfo (sprintf <span class="hljs-string">&quot;Cancel: %s&quot;</span> msg))
<a id="L2417"></a><span class="ln">2417</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Cancel failed: %s&quot;</span> err))
<a id="L2418"></a><span class="ln">2418</span>      <span class="hljs-keyword">with</span>
<a id="L2419"></a><span class="ln">2419</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2420"></a><span class="ln">2420</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2421"></a><span class="ln">2421</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2422"></a><span class="ln">2422</span>    }
<a id="L2423"></a><span class="ln">2423</span>  
<a id="L2424"></a><span class="ln">2424</span>  <span class="hljs-comment">/// Create the session action handler (switch/stop).</span>
<a id="L2425"></a><span class="ln">2425</span>  <span class="hljs-comment">/// If `teardown` is true (stop/dispose/purge), it:</span>
<a id="L2426"></a><span class="ln">2426</span>  <span class="hljs-comment">///   - immediately replaces the session&#39;s card with &quot;◐ Stopping session id:[id]...&quot;</span>
<a id="L2427"></a><span class="ln">2427</span>  <span class="hljs-comment">///   - clears the output + eval-result if that session is the one being viewed</span>
<a id="L2428"></a><span class="ln">2428</span>  <span class="hljs-comment">///   - after the action resolves, auto-switches to the next session in the list</span>
<a id="L2429"></a><span class="ln">2429</span>  <span class="hljs-comment">///     (or shows the session picker if none remain)</span>
<a id="L2430"></a><span class="ln">2430</span>  <span class="hljs-comment">/// Falco&#39;s route data parses values that look numeric, so the session id</span>
<a id="L2431"></a><span class="ln">2431</span>  <span class="hljs-comment">/// &quot;8e940641&quot; reads back as &quot;Infinity&quot;; session routes read the raw value.</span>
<a id="L2432"></a><span class="ln">2432</span>  <span class="hljs-keyword">let</span> routeValue (key<span class="hljs-symbol">:</span> string) (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2433"></a><span class="ln">2433</span>    <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">RouteValues</span>.<span class="hljs-title">TryGetValue</span> key <span class="hljs-keyword">with</span>
<a id="L2434"></a><span class="ln">2434</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, (<span class="hljs-symbol">:?</span> string <span class="hljs-keyword">as</span> value) <span class="hljs-symbol">-&gt;</span> value
<a id="L2435"></a><span class="ln">2435</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2436"></a><span class="ln">2436</span>  
<a id="L2437"></a><span class="ln">2437</span>  <span class="hljs-comment">/// What &quot;stop all the others&quot; has to tell the viewer: how many stopped, and</span>
<a id="L2438"></a><span class="ln">2438</span>  <span class="hljs-comment">/// for each that did not, which and why. It used to count the others it</span>
<a id="L2439"></a><span class="ln">2439</span>  <span class="hljs-comment">/// ASKED to stop, whether or not the stop worked.</span>
<a id="L2440"></a><span class="ln">2440</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">StopOthersReport</span> <span class="hljs-symbol">=</span>
<a id="L2441"></a><span class="ln">2441</span>    <span class="hljs-keyword">let</span> summarize (results<span class="hljs-symbol">:</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>) list) <span class="hljs-symbol">:</span> <span class="hljs-title">ActionOutcome</span> <span class="hljs-symbol">=</span>
<a id="L2442"></a><span class="ln">2442</span>      <span class="hljs-keyword">let</span> failed <span class="hljs-symbol">=</span>
<a id="L2443"></a><span class="ln">2443</span>        results
<a id="L2444"></a><span class="ln">2444</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (id, outcome) <span class="hljs-symbol">-&gt;</span>
<a id="L2445"></a><span class="ln">2445</span>          <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L2446"></a><span class="ln">2446</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;%s (%s)&quot;</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value id) reason)
<a id="L2447"></a><span class="ln">2447</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L2448"></a><span class="ln">2448</span>      <span class="hljs-keyword">let</span> total <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length results
<a id="L2449"></a><span class="ln">2449</span>      <span class="hljs-keyword">let</span> stopped <span class="hljs-symbol">=</span> total <span class="hljs-symbol">-</span> <span class="hljs-title">List</span>.length failed
<a id="L2450"></a><span class="ln">2450</span>      <span class="hljs-keyword">match</span> total, failed <span class="hljs-keyword">with</span>
<a id="L2451"></a><span class="ln">2451</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Info</span> <span class="hljs-string">&quot;No other sessions to stop.&quot;</span>
<a id="L2452"></a><span class="ln">2452</span>      <span class="hljs-symbol">|</span> _, [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> (sprintf <span class="hljs-string">&quot;Stopped %d other session(s).&quot;</span> stopped)
<a id="L2453"></a><span class="ln">2453</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (sprintf <span class="hljs-string">&quot;Stopped %d of %d other session(s). Could not stop: %s&quot;</span> stopped total (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;; &quot;</span> failed))
<a id="L2454"></a><span class="ln">2454</span>  
<a id="L2455"></a><span class="ln">2455</span>  <span class="hljs-comment">/// A route&#39;s `{id}` that is not a session id: which parameter, what arrived,</span>
<a id="L2456"></a><span class="ln">2456</span>  <span class="hljs-comment">/// and what would have been accepted.</span>
<a id="L2457"></a><span class="ln">2457</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">MalformedSessionId</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Field</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Received</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Expected</span><span class="hljs-symbol">:</span> string }
<a id="L2458"></a><span class="ln">2458</span>  
<a id="L2459"></a><span class="ln">2459</span>  <span class="hljs-comment">/// The `{id}` of a mutating session route. A malformed one is a 400 that names</span>
<a id="L2460"></a><span class="ln">2460</span>  <span class="hljs-comment">/// the field. It used to be swapped for a fresh random id, so the action ran</span>
<a id="L2461"></a><span class="ln">2461</span>  <span class="hljs-comment">/// against a session that cannot exist and the caller was never told.</span>
<a id="L2462"></a><span class="ln">2462</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SessionIdRoute</span> <span class="hljs-symbol">=</span>
<a id="L2463"></a><span class="ln">2463</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">Field</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;id&quot;</span>
<a id="L2464"></a><span class="ln">2464</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">Expected</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;8 lowercase hex digits, for example 0a1b2c3d&quot;</span>
<a id="L2465"></a><span class="ln">2465</span>  
<a id="L2466"></a><span class="ln">2466</span>    <span class="hljs-keyword">let</span> parse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>, <span class="hljs-title">MalformedSessionId</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2467"></a><span class="ln">2467</span>      <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate raw
<a id="L2468"></a><span class="ln">2468</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">Field</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Field</span>; <span class="hljs-title">Received</span> <span class="hljs-symbol">=</span> raw; <span class="hljs-title">Expected</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Expected</span> })
<a id="L2469"></a><span class="ln">2469</span>  
<a id="L2470"></a><span class="ln">2470</span>    <span class="hljs-keyword">let</span> describe (malformed<span class="hljs-symbol">:</span> <span class="hljs-title">MalformedSessionId</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2471"></a><span class="ln">2471</span>      sprintf <span class="hljs-string">&quot;Bad request: route parameter &#39;%s&#39; must be %s; received &#39;%s&#39;.&quot;</span> malformed.<span class="hljs-title">Field</span> malformed.<span class="hljs-title">Expected</span> malformed.<span class="hljs-title">Received</span>
<a id="L2472"></a><span class="ln">2472</span>  
<a id="L2473"></a><span class="ln">2473</span>    <span class="hljs-keyword">let</span> refuse (malformed<span class="hljs-symbol">:</span> <span class="hljs-title">MalformedSessionId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2474"></a><span class="ln">2474</span>      <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2475"></a><span class="ln">2475</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">StatusCodes</span>.<span class="hljs-title">Status400BadRequest</span>
<a id="L2476"></a><span class="ln">2476</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;text/plain; charset=utf-8&quot;</span>
<a id="L2477"></a><span class="ln">2477</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(describe malformed)
<a id="L2478"></a><span class="ln">2478</span>      }
<a id="L2479"></a><span class="ln">2479</span>  
<a id="L2480"></a><span class="ln">2480</span>    <span class="hljs-comment">/// Run `onValid` for a well-formed id, refuse everything else.</span>
<a id="L2481"></a><span class="ln">2481</span>    <span class="hljs-keyword">let</span> handle (onValid<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2482"></a><span class="ln">2482</span>      <span class="hljs-keyword">fun</span> raw <span class="hljs-symbol">-&gt;</span>
<a id="L2483"></a><span class="ln">2483</span>        <span class="hljs-keyword">match</span> parse raw <span class="hljs-keyword">with</span>
<a id="L2484"></a><span class="ln">2484</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span> onValid sessionId
<a id="L2485"></a><span class="ln">2485</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> malformed <span class="hljs-symbol">-&gt;</span> refuse malformed
<a id="L2486"></a><span class="ln">2486</span>  
<a id="L2487"></a><span class="ln">2487</span>  <span class="hljs-comment">/// A page&#39;s client id: 8 hex digits, minted once when the page is served.</span>
<a id="L2488"></a><span class="ln">2488</span>  <span class="hljs-comment">///</span>
<a id="L2489"></a><span class="ln">2489</span>  <span class="hljs-comment">/// It is a hex string, so about 1.3% of them are digits around a single `e`</span>
<a id="L2490"></a><span class="ln">2490</span>  <span class="hljs-comment">/// (&quot;2352e570&quot;) and Falco&#39;s typed route parser reads those as a float. Anything</span>
<a id="L2491"></a><span class="ln">2491</span>  <span class="hljs-comment">/// that takes one from a route must use `routeValue`, never `RequestData`.</span>
<a id="L2492"></a><span class="ln">2492</span>  <span class="hljs-keyword">let</span> mintClientId () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).[..<span class="hljs-number">7</span>]
<a id="L2493"></a><span class="ln">2493</span>  
<a id="L2494"></a><span class="ln">2494</span>  <span class="hljs-comment">/// The client id in `/dashboard/stream/{clientId}`, exactly as the page sent it.</span>
<a id="L2495"></a><span class="ln">2495</span>  <span class="hljs-comment">///</span>
<a id="L2496"></a><span class="ln">2496</span>  <span class="hljs-comment">/// This route used Falco&#39;s `RequestData.GetString`, which turned &quot;2352e570&quot; into</span>
<a id="L2497"></a><span class="ln">2497</span>  <span class="hljs-comment">/// &quot;Infinity&quot; and &quot;78768e24&quot; into &quot;7.8768E+28&quot;. The stream then ran under an id the</span>
<a id="L2498"></a><span class="ln">2498</span>  <span class="hljs-comment">/// page never had: its friction opt-in (`?panels=friction`) and sort choice were</span>
<a id="L2499"></a><span class="ln">2499</span>  <span class="hljs-comment">/// looked up under the wrong name and the panel it asked for vanished, and the</span>
<a id="L2500"></a><span class="ln">2500</span>  <span class="hljs-comment">/// connection registered under a name no POST from that page carries, so</span>
<a id="L2501"></a><span class="ln">2501</span>  <span class="hljs-comment">/// signal-driven retargets found no channel. It showed up as a browser test that</span>
<a id="L2502"></a><span class="ln">2502</span>  <span class="hljs-comment">/// failed about once in four gate runs, always on a page with an unlucky id.</span>
<a id="L2503"></a><span class="ln">2503</span>  <span class="hljs-keyword">let</span> streamClientId (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> routeValue <span class="hljs-string">&quot;clientId&quot;</span> ctx
<a id="L2504"></a><span class="ln">2504</span>  
<a id="L2505"></a><span class="ln">2505</span>  <span class="hljs-keyword">let</span> mapPostRaw (route<span class="hljs-symbol">:</span> string) (read<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">T</span>) (handler<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">T</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpEndpoint</span> <span class="hljs-symbol">=</span>
<a id="L2506"></a><span class="ln">2506</span>    post route (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> handler (read ctx) ctx)
<a id="L2507"></a><span class="ln">2507</span>  
<a id="L2508"></a><span class="ln">2508</span>  <span class="hljs-keyword">let</span> mapGetRaw (route<span class="hljs-symbol">:</span> string) (read<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">T</span>) (handler<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">T</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpEndpoint</span> <span class="hljs-symbol">=</span>
<a id="L2509"></a><span class="ln">2509</span>    get route (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> handler (read ctx) ctx)
<a id="L2510"></a><span class="ln">2510</span>  
<a id="L2511"></a><span class="ln">2511</span>  <span class="hljs-comment">// ── Phase B2: Settings panel edit/clear (server-authoritative, Ds.post + morph) ──</span>
<a id="L2512"></a><span class="ln">2512</span>  
<a id="L2513"></a><span class="ln">2513</span>  <span class="hljs-comment">/// Config paths for the settings page: the global store, plus the directory of the session the page was opened for</span>
<a id="L2514"></a><span class="ln">2514</span>  <span class="hljs-comment">/// as the repo layer (its `.SageFs/settings.json`). A page opened for no session has no repo layer, and the page</span>
<a id="L2515"></a><span class="ln">2515</span>  <span class="hljs-comment">/// says so instead of writing into the daemon&#39;s own working directory.</span>
<a id="L2516"></a><span class="ln">2516</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> settingsPaths (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigPaths</span> <span class="hljs-symbol">=</span>
<a id="L2517"></a><span class="ln">2517</span>    <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.pathsFor <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span> workingDir
<a id="L2518"></a><span class="ln">2518</span>  
<a id="L2519"></a><span class="ln">2519</span>  <span class="hljs-comment">/// Every setting with a row: the catalog&#39;s own, the two the session agent declares, and the three session options.</span>
<a id="L2520"></a><span class="ln">2520</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> settingsCatalog () <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingDescriptor</span> list <span class="hljs-symbol">=</span>
<a id="L2521"></a><span class="ln">2521</span>    <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.all
<a id="L2522"></a><span class="ln">2522</span>    <span class="hljs-symbol">@</span> [ <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionAgent</span>.reflectionReadModeSetting; <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionAgent</span>.tieredCompilationSetting ]
<a id="L2523"></a><span class="ln">2523</span>    <span class="hljs-symbol">@</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionOptionSettings</span>.all
<a id="L2524"></a><span class="ln">2524</span>  
<a id="L2525"></a><span class="ln">2525</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> settingsRows (paths<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigPaths</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">SettingRow</span> list <span class="hljs-symbol">=</span>
<a id="L2526"></a><span class="ln">2526</span>    <span class="hljs-keyword">let</span> inputs <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsBootstrap</span>.processInputs ()
<a id="L2527"></a><span class="ln">2527</span>    <span class="hljs-comment">// What the last session started in this directory resolved (a `config.fsx` that won, a refused entry), said under the</span>
<a id="L2528"></a><span class="ln">2528</span>    <span class="hljs-comment">// rows it is about. A page with no directory has no session options to say anything about.</span>
<a id="L2529"></a><span class="ln">2529</span>    <span class="hljs-keyword">let</span> resolution <span class="hljs-symbol">=</span>
<a id="L2530"></a><span class="ln">2530</span>      <span class="hljs-keyword">match</span> paths.<span class="hljs-title">Repo</span> <span class="hljs-keyword">with</span>
<a id="L2531"></a><span class="ln">2531</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">RepoRootAt</span> directory <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionOptionsRegistry</span>.resolutionFor directory
<a id="L2532"></a><span class="ln">2532</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">NoRepoCheckout</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L2533"></a><span class="ln">2533</span>    settingsCatalog ()
<a id="L2534"></a><span class="ln">2534</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> descriptor <span class="hljs-symbol">-&gt;</span>
<a id="L2535"></a><span class="ln">2535</span>      <span class="hljs-title">SettingsPanel</span>.rowFor inputs paths descriptor
<a id="L2536"></a><span class="ln">2536</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SettingsPanel</span>.withNotes (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SessionOptionSettings</span>.notesFor resolution descriptor.<span class="hljs-title">Key</span>))
<a id="L2537"></a><span class="ln">2537</span>  
<a id="L2538"></a><span class="ln">2538</span>  <span class="hljs-comment">/// The persisted default working directory (session.defaultWorkingDirectory),</span>
<a id="L2539"></a><span class="ln">2539</span>  <span class="hljs-comment">/// resolved across the config layers, used to pre-fill the New Session form.</span>
<a id="L2540"></a><span class="ln">2540</span>  <span class="hljs-comment">/// Fail-safe: any resolution error yields &quot;&quot; (no default).</span>
<a id="L2541"></a><span class="ln">2541</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> resolveDefaultWorkingDir () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2542"></a><span class="ln">2542</span>    <span class="hljs-keyword">let</span> d <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.sessionDefaultWorkingDir
<a id="L2543"></a><span class="ln">2543</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.resolve (settingsPaths <span class="hljs-string">&quot;&quot;</span>) d <span class="hljs-keyword">with</span>
<a id="L2544"></a><span class="ln">2544</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> p <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Render</span> p.<span class="hljs-title">Effective</span>
<a id="L2545"></a><span class="ln">2545</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2546"></a><span class="ln">2546</span>  
<a id="L2547"></a><span class="ln">2547</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> descriptorForSignal (sigName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingDescriptor</span> option <span class="hljs-symbol">=</span>
<a id="L2548"></a><span class="ln">2548</span>    settingsCatalog () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsPanel</span>.signalName d.<span class="hljs-title">Key</span> <span class="hljs-symbol">=</span> sigName)
<a id="L2549"></a><span class="ln">2549</span>  
<a id="L2550"></a><span class="ln">2550</span>  <span class="hljs-comment">/// Morph the whole panel back with the given notice — the one authoritative</span>
<a id="L2551"></a><span class="ln">2551</span>  <span class="hljs-comment">/// re-render after an edit (Tao of Datastar).</span>
<a id="L2552"></a><span class="ln">2552</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> morphSettingsPanel (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span>) (notice<span class="hljs-symbol">:</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">PanelNotice</span>) (paths<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigPaths</span>) <span class="hljs-symbol">=</span>
<a id="L2553"></a><span class="ln">2553</span>    task {
<a id="L2554"></a><span class="ln">2554</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2555"></a><span class="ln">2555</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (<span class="hljs-title">SettingsPanel</span>.renderPanel notice paths.<span class="hljs-title">Repo</span> (settingsRows paths))
<a id="L2556"></a><span class="ln">2556</span>    }
<a id="L2557"></a><span class="ln">2557</span>  
<a id="L2558"></a><span class="ln">2558</span>  <span class="hljs-comment">/// The string a signal holds in a posted signals document, or &quot;&quot; when it is absent.</span>
<a id="L2559"></a><span class="ln">2559</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> settingsSignal (doc<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>) (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2560"></a><span class="ln">2560</span>    <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(name) <span class="hljs-keyword">with</span>
<a id="L2561"></a><span class="ln">2561</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span>
<a id="L2562"></a><span class="ln">2562</span>      <span class="hljs-keyword">match</span> prop.<span class="hljs-title">ValueKind</span> <span class="hljs-keyword">with</span>
<a id="L2563"></a><span class="ln">2563</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L2564"></a><span class="ln">2564</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetRawText</span>()
<a id="L2565"></a><span class="ln">2565</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2566"></a><span class="ln">2566</span>  
<a id="L2567"></a><span class="ln">2567</span>  <span class="hljs-keyword">let</span> createSettingsEditHandler <span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2568"></a><span class="ln">2568</span>    <span class="hljs-keyword">fun</span> sigName ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2569"></a><span class="ln">2569</span>      <span class="hljs-keyword">try</span>
<a id="L2570"></a><span class="ln">2570</span>        <span class="hljs-keyword">match</span> descriptorForSignal sigName <span class="hljs-keyword">with</span>
<a id="L2571"></a><span class="ln">2571</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> morphSettingsPanel ctx (<span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">Rejected</span>(<span class="hljs-string">&quot;Unknown setting&quot;</span>, sigName)) (settingsPaths <span class="hljs-string">&quot;&quot;</span>)
<a id="L2572"></a><span class="ln">2572</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> d <span class="hljs-symbol">-&gt;</span>
<a id="L2573"></a><span class="ln">2573</span>          <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2574"></a><span class="ln">2574</span>          <span class="hljs-keyword">let</span> readSignal <span class="hljs-symbol">=</span> settingsSignal doc
<a id="L2575"></a><span class="ln">2575</span>          <span class="hljs-keyword">let</span> paths <span class="hljs-symbol">=</span> settingsPaths (readSignal <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsRepoDir</span>)
<a id="L2576"></a><span class="ln">2576</span>          <span class="hljs-keyword">let</span> rawValue <span class="hljs-symbol">=</span> readSignal sigName
<a id="L2577"></a><span class="ln">2577</span>          <span class="hljs-keyword">let</span> layer <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsPanel</span>.layerForScope (readSignal <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsScope</span>) d
<a id="L2578"></a><span class="ln">2578</span>          <span class="hljs-keyword">let</span> notice <span class="hljs-symbol">=</span>
<a id="L2579"></a><span class="ln">2579</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.edit paths layer rawValue d <span class="hljs-keyword">with</span>
<a id="L2580"></a><span class="ln">2580</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">Applied</span> d.<span class="hljs-title">Name</span>
<a id="L2581"></a><span class="ln">2581</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">Rejected</span>(d.<span class="hljs-title">Name</span>, <span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigError</span>.describe e)
<a id="L2582"></a><span class="ln">2582</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> morphSettingsPanel ctx notice paths
<a id="L2583"></a><span class="ln">2583</span>      <span class="hljs-keyword">with</span>
<a id="L2584"></a><span class="ln">2584</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2585"></a><span class="ln">2585</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2586"></a><span class="ln">2586</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2587"></a><span class="ln">2587</span>    }
<a id="L2588"></a><span class="ln">2588</span>  
<a id="L2589"></a><span class="ln">2589</span>  <span class="hljs-keyword">let</span> createSettingsClearHandler <span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2590"></a><span class="ln">2590</span>    <span class="hljs-keyword">fun</span> sigName ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2591"></a><span class="ln">2591</span>      <span class="hljs-keyword">try</span>
<a id="L2592"></a><span class="ln">2592</span>        <span class="hljs-keyword">match</span> descriptorForSignal sigName <span class="hljs-keyword">with</span>
<a id="L2593"></a><span class="ln">2593</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> morphSettingsPanel ctx (<span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">Rejected</span>(<span class="hljs-string">&quot;Unknown setting&quot;</span>, sigName)) (settingsPaths <span class="hljs-string">&quot;&quot;</span>)
<a id="L2594"></a><span class="ln">2594</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> d <span class="hljs-symbol">-&gt;</span>
<a id="L2595"></a><span class="ln">2595</span>          <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2596"></a><span class="ln">2596</span>          <span class="hljs-keyword">let</span> paths <span class="hljs-symbol">=</span> settingsPaths (settingsSignal doc <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsRepoDir</span>)
<a id="L2597"></a><span class="ln">2597</span>          <span class="hljs-keyword">let</span> scope <span class="hljs-symbol">=</span>
<a id="L2598"></a><span class="ln">2598</span>            <span class="hljs-keyword">match</span> settingsSignal doc <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsScope</span> <span class="hljs-keyword">with</span>
<a id="L2599"></a><span class="ln">2599</span>            <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">ScopeGlobal</span>
<a id="L2600"></a><span class="ln">2600</span>            <span class="hljs-symbol">|</span> chosen <span class="hljs-symbol">-&gt;</span> chosen
<a id="L2601"></a><span class="ln">2601</span>          <span class="hljs-keyword">let</span> layer <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsPanel</span>.layerForScope scope d
<a id="L2602"></a><span class="ln">2602</span>          <span class="hljs-keyword">let</span> notice <span class="hljs-symbol">=</span>
<a id="L2603"></a><span class="ln">2603</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.clear paths layer d <span class="hljs-keyword">with</span>
<a id="L2604"></a><span class="ln">2604</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">Applied</span> (sprintf <span class="hljs-string">&quot;%s (reset)&quot;</span> d.<span class="hljs-title">Name</span>)
<a id="L2605"></a><span class="ln">2605</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SettingsPanel</span>.<span class="hljs-title">Rejected</span>(d.<span class="hljs-title">Name</span>, <span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigError</span>.describe e)
<a id="L2606"></a><span class="ln">2606</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> morphSettingsPanel ctx notice paths
<a id="L2607"></a><span class="ln">2607</span>      <span class="hljs-keyword">with</span>
<a id="L2608"></a><span class="ln">2608</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2609"></a><span class="ln">2609</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2610"></a><span class="ln">2610</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2611"></a><span class="ln">2611</span>    }
<a id="L2612"></a><span class="ln">2612</span>  
<a id="L2613"></a><span class="ln">2613</span>  <span class="hljs-comment">/// The Live Bindings view panel&#39;s one route (`LiveBindingsViewPanel`): a click stages its verb, axis, value and scope in signals and</span>
<a id="L2614"></a><span class="ln">2614</span>  <span class="hljs-comment">/// posts them here. The edit is parsed into closed types before anything is written, `SettingsCatalog.applyViewEdit` does the writing,</span>
<a id="L2615"></a><span class="ln">2615</span>  <span class="hljs-comment">/// and one state change makes every open page redraw with the new view. A request the panel could not have sent is refused with the</span>
<a id="L2616"></a><span class="ln">2616</span>  <span class="hljs-comment">/// set it should have been, never written.</span>
<a id="L2617"></a><span class="ln">2617</span>  <span class="hljs-keyword">let</span> createBindingsViewHandler (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2618"></a><span class="ln">2618</span>    <span class="hljs-keyword">fun</span> sessionId ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2619"></a><span class="ln">2619</span>      <span class="hljs-keyword">try</span>
<a id="L2620"></a><span class="ln">2620</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2621"></a><span class="ln">2621</span>        <span class="hljs-keyword">let</span> signal (name<span class="hljs-symbol">:</span> string) (kebab<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getSignalString doc name kebab
<a id="L2622"></a><span class="ln">2622</span>        <span class="hljs-keyword">let</span> workflow <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ViewWorkflow</span>.ofSessionWorkflow (q.<span class="hljs-title">GetSessionWorkflow</span> sessionId)
<a id="L2623"></a><span class="ln">2623</span>        <span class="hljs-keyword">let</span> paths <span class="hljs-symbol">=</span> liveBindingsViewPaths (q.<span class="hljs-title">GetSessionWorkingDir</span> sessionId)
<a id="L2624"></a><span class="ln">2624</span>        <span class="hljs-comment">// The choice is the open tab&#39;s: the page&#39;s own tab, as the server recorded it when the tab bar was clicked.</span>
<a id="L2625"></a><span class="ln">2625</span>        <span class="hljs-keyword">let</span> tab <span class="hljs-symbol">=</span> (pages.<span class="hljs-title">Look</span> (clientIdFromSignals doc)).<span class="hljs-title">Tab</span>
<a id="L2626"></a><span class="ln">2626</span>        <span class="hljs-keyword">let</span> outcome <span class="hljs-symbol">=</span>
<a id="L2627"></a><span class="ln">2627</span>          <span class="hljs-title">SageFs</span>.<span class="hljs-title">ViewScope</span>.parse (signal <span class="hljs-title">LiveBindingsViewPanel</span>.<span class="hljs-title">ViewSignals</span>.<span class="hljs-title">Scope</span> <span class="hljs-string">&quot;bv-scope&quot;</span>)
<a id="L2628"></a><span class="ln">2628</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> scope <span class="hljs-symbol">-&gt;</span>
<a id="L2629"></a><span class="ln">2629</span>            <span class="hljs-title">SageFs</span>.<span class="hljs-title">ViewEdit</span>.parseIn
<a id="L2630"></a><span class="ln">2630</span>              workflow
<a id="L2631"></a><span class="ln">2631</span>              tab
<a id="L2632"></a><span class="ln">2632</span>              { <span class="hljs-title">Verb</span> <span class="hljs-symbol">=</span> signal <span class="hljs-title">LiveBindingsViewPanel</span>.<span class="hljs-title">ViewSignals</span>.<span class="hljs-title">Action</span> <span class="hljs-string">&quot;bv-action&quot;</span>
<a id="L2633"></a><span class="ln">2633</span>                <span class="hljs-title">Setting</span> <span class="hljs-symbol">=</span> signal <span class="hljs-title">LiveBindingsViewPanel</span>.<span class="hljs-title">ViewSignals</span>.<span class="hljs-title">Axis</span> <span class="hljs-string">&quot;bv-axis&quot;</span>
<a id="L2634"></a><span class="ln">2634</span>                <span class="hljs-title">Choice</span> <span class="hljs-symbol">=</span> signal <span class="hljs-title">LiveBindingsViewPanel</span>.<span class="hljs-title">ViewSignals</span>.<span class="hljs-title">Value</span> <span class="hljs-string">&quot;bv-value&quot;</span> }
<a id="L2635"></a><span class="ln">2635</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsCatalog</span>.applyViewEditIn paths workflow tab scope))
<a id="L2636"></a><span class="ln">2636</span>        <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L2637"></a><span class="ln">2637</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span>
<a id="L2638"></a><span class="ln">2638</span>          <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2639"></a><span class="ln">2639</span>          infra.<span class="hljs-title">TriggerStateChange</span> ()
<a id="L2640"></a><span class="ln">2640</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L2641"></a><span class="ln">2641</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">StatusCodes</span>.<span class="hljs-title">Status400BadRequest</span>
<a id="L2642"></a><span class="ln">2642</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;text/plain; charset=utf-8&quot;</span>
<a id="L2643"></a><span class="ln">2643</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(sprintf <span class="hljs-string">&quot;The view was not changed: %s&quot;</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigError</span>.describe why))
<a id="L2644"></a><span class="ln">2644</span>      <span class="hljs-keyword">with</span>
<a id="L2645"></a><span class="ln">2645</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2646"></a><span class="ln">2646</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2647"></a><span class="ln">2647</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2648"></a><span class="ln">2648</span>    }
<a id="L2649"></a><span class="ln">2649</span>  
<a id="L2650"></a><span class="ln">2650</span>  <span class="hljs-comment">/// The tab bar&#39;s one route: a click sets the page&#39;s `liveTab` signal and posts it here, and the server records it for that page&#39;s stream</span>
<a id="L2651"></a><span class="ln">2651</span>  <span class="hljs-comment">/// (keyed by the page&#39;s client id, as the stream is) and draws the pane again, so the open tab has the view the server resolves for it.</span>
<a id="L2652"></a><span class="ln">2652</span>  <span class="hljs-comment">/// A token that is not a tab is refused with the set it should have been.</span>
<a id="L2653"></a><span class="ln">2653</span>  <span class="hljs-keyword">let</span> createLiveTabHandler (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2654"></a><span class="ln">2654</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2655"></a><span class="ln">2655</span>      <span class="hljs-keyword">try</span>
<a id="L2656"></a><span class="ln">2656</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2657"></a><span class="ln">2657</span>        <span class="hljs-keyword">let</span> clientId <span class="hljs-symbol">=</span> clientIdFromSignals doc
<a id="L2658"></a><span class="ln">2658</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WatchTab</span>.ofToken (getSignalString doc <span class="hljs-string">&quot;liveTab&quot;</span> <span class="hljs-string">&quot;live-tab&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L2659"></a><span class="ln">2659</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> tab <span class="hljs-symbol">-&gt;</span>
<a id="L2660"></a><span class="ln">2660</span>          <span class="hljs-keyword">match</span> clientId <span class="hljs-keyword">with</span>
<a id="L2661"></a><span class="ln">2661</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2662"></a><span class="ln">2662</span>          <span class="hljs-symbol">|</span> id <span class="hljs-symbol">-&gt;</span> pages.<span class="hljs-title">SetTab</span>(id, tab)
<a id="L2663"></a><span class="ln">2663</span>          <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2664"></a><span class="ln">2664</span>          infra.<span class="hljs-title">TriggerStateChange</span> ()
<a id="L2665"></a><span class="ln">2665</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L2666"></a><span class="ln">2666</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">StatusCodes</span>.<span class="hljs-title">Status400BadRequest</span>
<a id="L2667"></a><span class="ln">2667</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;text/plain; charset=utf-8&quot;</span>
<a id="L2668"></a><span class="ln">2668</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(sprintf <span class="hljs-string">&quot;The tab was not changed: %s&quot;</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">ConfigError</span>.describe why))
<a id="L2669"></a><span class="ln">2669</span>      <span class="hljs-keyword">with</span>
<a id="L2670"></a><span class="ln">2670</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2671"></a><span class="ln">2671</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2672"></a><span class="ln">2672</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2673"></a><span class="ln">2673</span>    }
<a id="L2674"></a><span class="ln">2674</span>  
<a id="L2675"></a><span class="ln">2675</span>  <span class="hljs-comment">/// Whether the stop / dispose / purge the handler asked for took effect.</span>
<a id="L2676"></a><span class="ln">2676</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L2677"></a><span class="ln">2677</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TeardownOutcome</span> <span class="hljs-symbol">=</span>
<a id="L2678"></a><span class="ln">2678</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TornDown</span>
<a id="L2679"></a><span class="ln">2679</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownFailed</span>
<a id="L2680"></a><span class="ln">2680</span>  
<a id="L2681"></a><span class="ln">2681</span>  <span class="hljs-comment">/// Where a tab&#39;s view goes once a teardown has run. The view only ever moves</span>
<a id="L2682"></a><span class="ln">2682</span>  <span class="hljs-comment">/// when the session being viewed is the one torn down: closing a background</span>
<a id="L2683"></a><span class="ln">2683</span>  <span class="hljs-comment">/// card must not change what the viewer is reading.</span>
<a id="L2684"></a><span class="ln">2684</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L2685"></a><span class="ln">2685</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ViewAfterTeardown</span> <span class="hljs-symbol">=</span>
<a id="L2686"></a><span class="ln">2686</span>    <span class="hljs-comment">/// Keep viewing this session; the teardown was about another one (or failed).</span>
<a id="L2687"></a><span class="ln">2687</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StayOn</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L2688"></a><span class="ln">2688</span>    <span class="hljs-comment">/// The tab was on the session picker (no session in play) and stays there.</span>
<a id="L2689"></a><span class="ln">2689</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StayOnPicker</span>
<a id="L2690"></a><span class="ln">2690</span>    <span class="hljs-comment">/// The viewed session was torn down; view this one instead.</span>
<a id="L2691"></a><span class="ln">2691</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MoveTo</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>
<a id="L2692"></a><span class="ln">2692</span>    <span class="hljs-comment">/// The viewed session was torn down and nothing else is left.</span>
<a id="L2693"></a><span class="ln">2693</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionLeft</span>
<a id="L2694"></a><span class="ln">2694</span>  
<a id="L2695"></a><span class="ln">2695</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ViewAfterTeardown</span> <span class="hljs-symbol">=</span>
<a id="L2696"></a><span class="ln">2696</span>    <span class="hljs-comment">/// The session after the torn-down one in the sidebar&#39;s order, wrapping to</span>
<a id="L2697"></a><span class="ln">2697</span>    <span class="hljs-comment">/// the first when it was the last. The order is read from `before` (the</span>
<a id="L2698"></a><span class="ln">2698</span>    <span class="hljs-comment">/// registry as it stood when the stop was asked for), because `after` may</span>
<a id="L2699"></a><span class="ln">2699</span>    <span class="hljs-comment">/// already have dropped the torn-down session and with it its position.</span>
<a id="L2700"></a><span class="ln">2700</span>    <span class="hljs-keyword">let</span> nextAfter
<a id="L2701"></a><span class="ln">2701</span>      (torn<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>)
<a id="L2702"></a><span class="ln">2702</span>      (before<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> list)
<a id="L2703"></a><span class="ln">2703</span>      (after<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> list)
<a id="L2704"></a><span class="ln">2704</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">ViewAfterTeardown</span> <span class="hljs-symbol">=</span>
<a id="L2705"></a><span class="ln">2705</span>      <span class="hljs-keyword">match</span> after <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> id <span class="hljs-symbol">-&gt;</span> id <span class="hljs-symbol">&lt;&gt;</span> torn) <span class="hljs-keyword">with</span>
<a id="L2706"></a><span class="ln">2706</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">NoSessionLeft</span>
<a id="L2707"></a><span class="ln">2707</span>      <span class="hljs-symbol">|</span> remaining <span class="hljs-symbol">-&gt;</span>
<a id="L2708"></a><span class="ln">2708</span>        <span class="hljs-keyword">let</span> following <span class="hljs-symbol">=</span>
<a id="L2709"></a><span class="ln">2709</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.tryFindIndex ((<span class="hljs-symbol">=</span>) torn) before <span class="hljs-keyword">with</span>
<a id="L2710"></a><span class="ln">2710</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> idx <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.skip (idx <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) before <span class="hljs-symbol">@</span> <span class="hljs-title">List</span>.take idx before
<a id="L2711"></a><span class="ln">2711</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> before
<a id="L2712"></a><span class="ln">2712</span>        <span class="hljs-keyword">match</span> following <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> id <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.contains id remaining) <span class="hljs-keyword">with</span>
<a id="L2713"></a><span class="ln">2713</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> next <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">MoveTo</span> next
<a id="L2714"></a><span class="ln">2714</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">MoveTo</span> (<span class="hljs-title">List</span>.head remaining)
<a id="L2715"></a><span class="ln">2715</span>  
<a id="L2716"></a><span class="ln">2716</span>    <span class="hljs-comment">/// `viewing` is this tab&#39;s viewingSessionId signal as sent (&quot;&quot; on the picker);</span>
<a id="L2717"></a><span class="ln">2717</span>    <span class="hljs-comment">/// `before` and `after` are the registry in sidebar order when the stop was</span>
<a id="L2718"></a><span class="ln">2718</span>    <span class="hljs-comment">/// asked for and when it finished.</span>
<a id="L2719"></a><span class="ln">2719</span>    <span class="hljs-keyword">let</span> decide
<a id="L2720"></a><span class="ln">2720</span>      (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">TeardownOutcome</span>)
<a id="L2721"></a><span class="ln">2721</span>      (torn<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>)
<a id="L2722"></a><span class="ln">2722</span>      (viewing<span class="hljs-symbol">:</span> string)
<a id="L2723"></a><span class="ln">2723</span>      (before<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> list)
<a id="L2724"></a><span class="ln">2724</span>      (after<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> list)
<a id="L2725"></a><span class="ln">2725</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">ViewAfterTeardown</span> <span class="hljs-symbol">=</span>
<a id="L2726"></a><span class="ln">2726</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate viewing <span class="hljs-keyword">with</span>
<a id="L2727"></a><span class="ln">2727</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">StayOnPicker</span>
<a id="L2728"></a><span class="ln">2728</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> viewed <span class="hljs-keyword">when</span> viewed <span class="hljs-symbol">&lt;&gt;</span> torn <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">StayOn</span> viewed
<a id="L2729"></a><span class="ln">2729</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> viewed <span class="hljs-symbol">-&gt;</span>
<a id="L2730"></a><span class="ln">2730</span>        <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L2731"></a><span class="ln">2731</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownOutcome</span>.<span class="hljs-title">TeardownFailed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">StayOn</span> viewed
<a id="L2732"></a><span class="ln">2732</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownOutcome</span>.<span class="hljs-title">TornDown</span> <span class="hljs-symbol">-&gt;</span> nextAfter torn before after
<a id="L2733"></a><span class="ln">2733</span>  
<a id="L2734"></a><span class="ln">2734</span>  <span class="hljs-comment">/// What a session action does to the session it names.</span>
<a id="L2735"></a><span class="ln">2735</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L2736"></a><span class="ln">2736</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionActionKind</span> <span class="hljs-symbol">=</span>
<a id="L2737"></a><span class="ln">2737</span>    <span class="hljs-comment">/// Switch, run-app, stop-app: the session stays, and the eval form targets it afterwards.</span>
<a id="L2738"></a><span class="ln">2738</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Show</span>
<a id="L2739"></a><span class="ln">2739</span>    <span class="hljs-comment">/// Stop, dispose or purge: the session goes away, and says which way while it does.</span>
<a id="L2740"></a><span class="ln">2740</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TearDown</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TeardownRegistry</span>.<span class="hljs-title">Teardown</span>
<a id="L2741"></a><span class="ln">2741</span>  
<a id="L2742"></a><span class="ln">2742</span>  <span class="hljs-keyword">let</span> createSessionActionHandler
<a id="L2743"></a><span class="ln">2743</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L2744"></a><span class="ln">2744</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L2745"></a><span class="ln">2745</span>    (action<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L2746"></a><span class="ln">2746</span>    (kind<span class="hljs-symbol">:</span> <span class="hljs-title">SessionActionKind</span>)
<a id="L2747"></a><span class="ln">2747</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2748"></a><span class="ln">2748</span>    <span class="hljs-keyword">fun</span> sessionId ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2749"></a><span class="ln">2749</span>      <span class="hljs-keyword">try</span>
<a id="L2750"></a><span class="ln">2750</span>        <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId
<a id="L2751"></a><span class="ln">2751</span>        <span class="hljs-comment">// Read the signals so we know which session is currently being viewed</span>
<a id="L2752"></a><span class="ln">2752</span>        <span class="hljs-comment">// and which page (client id) owns this browser tab&#39;s SSE stream.</span>
<a id="L2753"></a><span class="ln">2753</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> viewingId, channelClientId <span class="hljs-symbol">=</span>
<a id="L2754"></a><span class="ln">2754</span>          task {
<a id="L2755"></a><span class="ln">2755</span>            <span class="hljs-keyword">try</span>
<a id="L2756"></a><span class="ln">2756</span>              <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2757"></a><span class="ln">2757</span>              <span class="hljs-keyword">return</span>
<a id="L2758"></a><span class="ln">2758</span>                getSignalString doc <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span> <span class="hljs-string">&quot;viewing-session-id&quot;</span>,
<a id="L2759"></a><span class="ln">2759</span>                clientIdFromSignals doc
<a id="L2760"></a><span class="ln">2760</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-string">&quot;&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L2761"></a><span class="ln">2761</span>          }
<a id="L2762"></a><span class="ln">2762</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2763"></a><span class="ln">2763</span>        <span class="hljs-keyword">let</span> isViewingStopped <span class="hljs-symbol">=</span> viewingId <span class="hljs-symbol">=</span> sid
<a id="L2764"></a><span class="ln">2764</span>        <span class="hljs-comment">// The sidebar&#39;s order as it stands before the stop: where the next</span>
<a id="L2765"></a><span class="ln">2765</span>        <span class="hljs-comment">// session is found if the viewed one goes.</span>
<a id="L2766"></a><span class="ln">2766</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionsBefore <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L2767"></a><span class="ln">2767</span>        <span class="hljs-keyword">let</span> listedBefore <span class="hljs-symbol">=</span> sessionsBefore <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span>)
<a id="L2768"></a><span class="ln">2768</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span>
<a id="L2769"></a><span class="ln">2769</span>          <span class="hljs-keyword">match</span> kind <span class="hljs-keyword">with</span>
<a id="L2770"></a><span class="ln">2770</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">Show</span> <span class="hljs-symbol">-&gt;</span> action sessionId
<a id="L2771"></a><span class="ln">2771</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">TearDown</span> teardown <span class="hljs-symbol">-&gt;</span>
<a id="L2772"></a><span class="ln">2772</span>            <span class="hljs-comment">// The teardown is registered BEFORE anything is written and cleared after the action is done, however it</span>
<a id="L2773"></a><span class="ln">2773</span>            <span class="hljs-comment">// ends, so every stream push in between draws the same Stopping card this POST is about to patch.</span>
<a id="L2774"></a><span class="ln">2774</span>            <span class="hljs-title">TeardownRegistry</span>.during infra.<span class="hljs-title">Teardowns</span> infra.<span class="hljs-title">TriggerStateChange</span> sessionId teardown (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L2775"></a><span class="ln">2775</span>              task {
<a id="L2776"></a><span class="ln">2776</span>                <span class="hljs-comment">// Immediate feedback: swap the card for the &quot;Stopping…&quot; message.</span>
<a id="L2777"></a><span class="ln">2777</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderTeardownCard teardown sessionId)
<a id="L2778"></a><span class="ln">2778</span>                <span class="hljs-keyword">if</span> isViewingStopped <span class="hljs-keyword">then</span>
<a id="L2779"></a><span class="ln">2779</span>                  <span class="hljs-comment">// Clear the output display + eval result of the session being unloaded.</span>
<a id="L2780"></a><span class="ln">2780</span>                  <span class="hljs-keyword">let</span> clearedOutput <span class="hljs-symbol">=</span>
<a id="L2781"></a><span class="ln">2781</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">OutputPanel</span> ] [
<a id="L2782"></a><span class="ln">2782</span>                      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 0.5rem;&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No output yet&quot;</span> ]
<a id="L2783"></a><span class="ln">2783</span>                    ]
<a id="L2784"></a><span class="ln">2784</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx clearedOutput
<a id="L2785"></a><span class="ln">2785</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (<span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalResult</span> ] [])
<a id="L2786"></a><span class="ln">2786</span>                <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> action sessionId
<a id="L2787"></a><span class="ln">2787</span>              })
<a id="L2788"></a><span class="ln">2788</span>        <span class="hljs-comment">// Make this tab view `target`: retarget its stream, carry the new viewing</span>
<a id="L2789"></a><span class="ln">2789</span>        <span class="hljs-comment">// id, and sync the output, sessions panel and status badge to it.</span>
<a id="L2790"></a><span class="ln">2790</span>        <span class="hljs-keyword">let</span> showSession (target<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">=</span> task {
<a id="L2791"></a><span class="ln">2791</span>          retargetStream infra channelClientId (<span class="hljs-title">Some</span> target)
<a id="L2792"></a><span class="ln">2792</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value target)
<a id="L2793"></a><span class="ln">2793</span>          <span class="hljs-keyword">match</span> q.<span class="hljs-title">GetElmRegionsForSession</span> target <span class="hljs-keyword">with</span>
<a id="L2794"></a><span class="ln">2794</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> regions <span class="hljs-symbol">-&gt;</span>
<a id="L2795"></a><span class="ln">2795</span>            <span class="hljs-keyword">match</span> regions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;output&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L2796"></a><span class="ln">2796</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> outputRegion <span class="hljs-symbol">-&gt;</span>
<a id="L2797"></a><span class="ln">2797</span>              <span class="hljs-comment">// The panel names the session it now shows. Without the id it would be the &quot;no session&quot; panel until a</span>
<a id="L2798"></a><span class="ln">2798</span>              <span class="hljs-comment">// stream push replaced it, and the follow logic keys on that id and on the finished-eval count.</span>
<a id="L2799"></a><span class="ln">2799</span>              <span class="hljs-keyword">let</span> evalsFinished <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionEvalCounts</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind target <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L2800"></a><span class="ln">2800</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderOutputForSession (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value target) evalsFinished (parseOutputLines outputRegion.<span class="hljs-title">Content</span>) <span class="hljs-string">&quot;No output yet&quot;</span>)
<a id="L2801"></a><span class="ln">2801</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2802"></a><span class="ln">2802</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2803"></a><span class="ln">2803</span>          <span class="hljs-comment">// The target is the session in view from here on, so its card reads its source (the push loop does the same for the</span>
<a id="L2804"></a><span class="ln">2804</span>          <span class="hljs-comment">// viewed session) and the header badge says what that reading says, never a plain green Ready of its own.</span>
<a id="L2805"></a><span class="ln">2805</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionsNow <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L2806"></a><span class="ln">2806</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> warmupOfTarget <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetWarmupContext</span> target
<a id="L2807"></a><span class="ln">2807</span>          <span class="hljs-keyword">let</span> cards <span class="hljs-symbol">=</span> buildSessionCardsFrom q (infra.<span class="hljs-title">Teardowns</span>.<span class="hljs-title">Current</span> ()) (<span class="hljs-title">Some</span> (target, warmupOfTarget)) sessionsNow
<a id="L2808"></a><span class="ln">2808</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderSessionsForSessionWithLabels (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value target) cards (q.<span class="hljs-title">IsCreatingSession</span> ()) (workflowLabelsOf sessionsNow))
<a id="L2809"></a><span class="ln">2809</span>          <span class="hljs-keyword">let</span> targetState <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionState</span> target
<a id="L2810"></a><span class="ln">2810</span>          <span class="hljs-keyword">let</span> readiness <span class="hljs-symbol">=</span> viewedReadiness targetState target cards
<a id="L2811"></a><span class="ln">2811</span>          <span class="hljs-keyword">let</span> display <span class="hljs-symbol">=</span>
<a id="L2812"></a><span class="ln">2812</span>            sessionsNow
<a id="L2813"></a><span class="ln">2813</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> target)
<a id="L2814"></a><span class="ln">2814</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-title">SessionDisplay</span>.displayStatus <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>)
<a id="L2815"></a><span class="ln">2815</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">SessionDisplayStatus</span>.ofSessionState targetState)
<a id="L2816"></a><span class="ln">2816</span>          <span class="hljs-keyword">let</span> inView <span class="hljs-symbol">=</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(targetState, display, readiness)
<a id="L2817"></a><span class="ln">2817</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (
<a id="L2818"></a><span class="ln">2818</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionStatus</span> ] [
<a id="L2819"></a><span class="ln">2819</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;status %s&quot;</span> (<span class="hljs-title">SessionInView</span>.badgeCssClass inView)); <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;border-radius:0;&quot;</span> ] [ textEnc (<span class="hljs-title">SessionInView</span>.badgeLabel inView) ]
<a id="L2820"></a><span class="ln">2820</span>            ])
<a id="L2821"></a><span class="ln">2821</span>          <span class="hljs-comment">// No statusline patch: the page has no `#statusline-left` since the Ready note moved into the header, and a patch to an</span>
<a id="L2822"></a><span class="ln">2822</span>          <span class="hljs-comment">// element the page does not hold logs PatchElementsNoTargetsFound on every switch (seen in headless Chromium).</span>
<a id="L2823"></a><span class="ln">2823</span>        }
<a id="L2824"></a><span class="ln">2824</span>        <span class="hljs-comment">// The viewer&#39;s view is left alone: only the sessions panel needs to</span>
<a id="L2825"></a><span class="ln">2825</span>        <span class="hljs-comment">// stop listing (or start flagging) the card the action touched.</span>
<a id="L2826"></a><span class="ln">2826</span>        <span class="hljs-keyword">let</span> refreshSessionsPanel (viewing<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> task {
<a id="L2827"></a><span class="ln">2827</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> cards <span class="hljs-symbol">=</span> buildSessionCards q infra
<a id="L2828"></a><span class="ln">2828</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderSessionsForSession viewing cards (q.<span class="hljs-title">IsCreatingSession</span> ()))
<a id="L2829"></a><span class="ln">2829</span>        }
<a id="L2830"></a><span class="ln">2830</span>        <span class="hljs-keyword">match</span> kind <span class="hljs-keyword">with</span>
<a id="L2831"></a><span class="ln">2831</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">Show</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2832"></a><span class="ln">2832</span>          <span class="hljs-comment">// Switch / run-app / stop-app: the eval form targets the requested session.</span>
<a id="L2833"></a><span class="ln">2833</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> showSession sessionId
<a id="L2834"></a><span class="ln">2834</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">TearDown</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2835"></a><span class="ln">2835</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> after <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L2836"></a><span class="ln">2836</span>          <span class="hljs-keyword">let</span> outcome <span class="hljs-symbol">=</span>
<a id="L2837"></a><span class="ln">2837</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Result</span>.isOk result <span class="hljs-keyword">with</span>
<a id="L2838"></a><span class="ln">2838</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TeardownOutcome</span>.<span class="hljs-title">TornDown</span>
<a id="L2839"></a><span class="ln">2839</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TeardownOutcome</span>.<span class="hljs-title">TeardownFailed</span>
<a id="L2840"></a><span class="ln">2840</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">ViewAfterTeardown</span>.decide outcome sessionId viewingId listedBefore (after <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span>)) <span class="hljs-keyword">with</span>
<a id="L2841"></a><span class="ln">2841</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">MoveTo</span> next <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> showSession next
<a id="L2842"></a><span class="ln">2842</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">NoSessionLeft</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2843"></a><span class="ln">2843</span>            <span class="hljs-comment">// No sessions remain — show the session picker (with Resume Previous),</span>
<a id="L2844"></a><span class="ln">2844</span>            <span class="hljs-comment">// honoring this same connection&#39;s earlier sort choice if it made one.</span>
<a id="L2845"></a><span class="ln">2845</span>            retargetStream infra channelClientId <span class="hljs-title">None</span>
<a id="L2846"></a><span class="ln">2846</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> previous <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetPreviousSessions</span> ()
<a id="L2847"></a><span class="ln">2847</span>            <span class="hljs-keyword">let</span> previousSort <span class="hljs-symbol">=</span> previousSessionSortByClient.<span class="hljs-title">Find</span>(channelClientId, <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span>)
<a id="L2848"></a><span class="ln">2848</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderSessionPickerSorted previousSort previous)
<a id="L2849"></a><span class="ln">2849</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-string">&quot;&quot;</span>
<a id="L2850"></a><span class="ln">2850</span>            <span class="hljs-comment">// The sidebar too: the stopped session&#39;s card used to stay until the next stream push removed it.</span>
<a id="L2851"></a><span class="ln">2851</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> refreshSessionsPanel <span class="hljs-string">&quot;&quot;</span>
<a id="L2852"></a><span class="ln">2852</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">StayOn</span> kept <span class="hljs-keyword">when</span> kept <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L2853"></a><span class="ln">2853</span>            <span class="hljs-comment">// The viewed session&#39;s own teardown failed: its output was cleared</span>
<a id="L2854"></a><span class="ln">2854</span>            <span class="hljs-comment">// above, so bring it back.</span>
<a id="L2855"></a><span class="ln">2855</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> showSession kept
<a id="L2856"></a><span class="ln">2856</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">StayOn</span> kept <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> refreshSessionsPanel (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value kept)
<a id="L2857"></a><span class="ln">2857</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ViewAfterTeardown</span>.<span class="hljs-title">StayOnPicker</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> refreshSessionsPanel <span class="hljs-string">&quot;&quot;</span>
<a id="L2858"></a><span class="ln">2858</span>        <span class="hljs-comment">// Said where the viewer can see it: the Evaluate popover that</span>
<a id="L2859"></a><span class="ln">2859</span>        <span class="hljs-comment">// `#eval-result` lives in is closed unless they opened it.</span>
<a id="L2860"></a><span class="ln">2860</span>        <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2861"></a><span class="ln">2861</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> message <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> message)
<a id="L2862"></a><span class="ln">2862</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> reason)
<a id="L2863"></a><span class="ln">2863</span>      <span class="hljs-keyword">with</span>
<a id="L2864"></a><span class="ln">2864</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2865"></a><span class="ln">2865</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2866"></a><span class="ln">2866</span>    }
<a id="L2867"></a><span class="ln">2867</span>  
<a id="L2868"></a><span class="ln">2868</span>  <span class="hljs-comment">/// Create clear-output handler.</span>
<a id="L2869"></a><span class="ln">2869</span>  <span class="hljs-comment">// ─── Workspace hygiene ─────────────────────────────────────────────────────</span>
<a id="L2870"></a><span class="ln">2870</span>  
<a id="L2871"></a><span class="ln">2871</span>  <span class="hljs-comment">/// The working directory the hygiene panel is about: the one the browser is viewing, else the first live session&#39;s.</span>
<a id="L2872"></a><span class="ln">2872</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneDirectoryFor (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (doc<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2873"></a><span class="ln">2873</span>    task {
<a id="L2874"></a><span class="ln">2874</span>      <span class="hljs-keyword">let</span> viewing <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span> <span class="hljs-string">&quot;viewing-session-id&quot;</span>
<a id="L2875"></a><span class="ln">2875</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate viewing <span class="hljs-keyword">with</span>
<a id="L2876"></a><span class="ln">2876</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sid
<a id="L2877"></a><span class="ln">2877</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2878"></a><span class="ln">2878</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L2879"></a><span class="ln">2879</span>        <span class="hljs-keyword">match</span> firstLiveSession sessions <span class="hljs-keyword">with</span>
<a id="L2880"></a><span class="ln">2880</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sid
<a id="L2881"></a><span class="ln">2881</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2882"></a><span class="ln">2882</span>    }
<a id="L2883"></a><span class="ln">2883</span>  
<a id="L2884"></a><span class="ln">2884</span>  <span class="hljs-comment">/// What the daemon knows that a scan of the disk cannot: its sessions, who made them.</span>
<a id="L2885"></a><span class="ln">2885</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneLiveFacts (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">HygieneGather</span>.<span class="hljs-title">LiveFacts</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2886"></a><span class="ln">2886</span>    task {
<a id="L2887"></a><span class="ln">2887</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L2888"></a><span class="ln">2888</span>      <span class="hljs-keyword">let</span> pairs <span class="hljs-symbol">=</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>, s.<span class="hljs-title">WorkingDirectory</span>)
<a id="L2889"></a><span class="ln">2889</span>      <span class="hljs-keyword">return</span> <span class="hljs-title">HygieneService</span>.liveFactsWith pairs infra.<span class="hljs-title">ActivityTracker</span>
<a id="L2890"></a><span class="ln">2890</span>    }
<a id="L2891"></a><span class="ln">2891</span>  
<a id="L2892"></a><span class="ln">2892</span>  <span class="hljs-comment">/// `POST /dashboard/hygiene/scan`: say &quot;scanning&quot; at once, scan (nothing is changed), then replace the panel with</span>
<a id="L2893"></a><span class="ln">2893</span>  <span class="hljs-comment">/// the dry-run plan. The panel is one node, patched in place; the next whole-page morph carries the same markup.</span>
<a id="L2894"></a><span class="ln">2894</span>  <span class="hljs-keyword">let</span> createHygieneScanHandler (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2895"></a><span class="ln">2895</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2896"></a><span class="ln">2896</span>      <span class="hljs-keyword">try</span>
<a id="L2897"></a><span class="ln">2897</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2898"></a><span class="ln">2898</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> directory <span class="hljs-symbol">=</span> hygieneDirectoryFor q doc
<a id="L2899"></a><span class="ln">2899</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2900"></a><span class="ln">2900</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">HygieneService</span>.mainRepoOf directory <span class="hljs-keyword">with</span>
<a id="L2901"></a><span class="ln">2901</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderHygienePanel <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">NoRepository</span>)
<a id="L2902"></a><span class="ln">2902</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> repo <span class="hljs-symbol">-&gt;</span>
<a id="L2903"></a><span class="ln">2903</span>          <span class="hljs-title">HygieneService</span>.<span class="hljs-title">Cache</span>.clearTidied repo
<a id="L2904"></a><span class="ln">2904</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> live <span class="hljs-symbol">=</span> hygieneLiveFacts q infra
<a id="L2905"></a><span class="ln">2905</span>          <span class="hljs-keyword">let</span> scan <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">Cache</span>.refresh (<span class="hljs-title">HygieneService</span>.locationsFor repo) (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> live)
<a id="L2906"></a><span class="ln">2906</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderHygienePanel (<span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">Scanning</span> repo))
<a id="L2907"></a><span class="ln">2907</span>          <span class="hljs-keyword">try</span>
<a id="L2908"></a><span class="ln">2908</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> scan
<a id="L2909"></a><span class="ln">2909</span>            ()
<a id="L2910"></a><span class="ln">2910</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2911"></a><span class="ln">2911</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderHygienePanel (<span class="hljs-title">HygieneService</span>.viewFor directory))
<a id="L2912"></a><span class="ln">2912</span>      <span class="hljs-keyword">with</span>
<a id="L2913"></a><span class="ln">2913</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2914"></a><span class="ln">2914</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2915"></a><span class="ln">2915</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2916"></a><span class="ln">2916</span>    }
<a id="L2917"></a><span class="ln">2917</span>  
<a id="L2918"></a><span class="ln">2918</span>  <span class="hljs-comment">/// `POST /dashboard/hygiene/tidy/{plan}`: run the safe part of the plan the panel was showing. A plan that changed</span>
<a id="L2919"></a><span class="ln">2919</span>  <span class="hljs-comment">/// since is refused and the panel shows the new one. Each step looks at its target again before it acts.</span>
<a id="L2920"></a><span class="ln">2920</span>  <span class="hljs-keyword">let</span> createHygieneTidyHandler (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) (planId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2921"></a><span class="ln">2921</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2922"></a><span class="ln">2922</span>      <span class="hljs-keyword">try</span>
<a id="L2923"></a><span class="ln">2923</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L2924"></a><span class="ln">2924</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> directory <span class="hljs-symbol">=</span> hygieneDirectoryFor q doc
<a id="L2925"></a><span class="ln">2925</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2926"></a><span class="ln">2926</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">HygieneService</span>.mainRepoOf directory <span class="hljs-keyword">with</span>
<a id="L2927"></a><span class="ln">2927</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderHygienePanel <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">NoRepository</span>)
<a id="L2928"></a><span class="ln">2928</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> repo <span class="hljs-symbol">-&gt;</span>
<a id="L2929"></a><span class="ln">2929</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> live <span class="hljs-symbol">=</span> hygieneLiveFacts q infra
<a id="L2930"></a><span class="ln">2930</span>          <span class="hljs-keyword">let</span> loc <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.locationsFor repo
<a id="L2931"></a><span class="ln">2931</span>          <span class="hljs-title">HygieneService</span>.<span class="hljs-title">Cache</span>.beginTidy repo
<a id="L2932"></a><span class="ln">2932</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderHygienePanel (<span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">Tidying</span> repo))
<a id="L2933"></a><span class="ln">2933</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> outcome <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.tidy loc (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> live) (<span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">PlanId</span> planId)
<a id="L2934"></a><span class="ln">2934</span>          <span class="hljs-title">HygieneService</span>.<span class="hljs-title">Cache</span>.endTidy repo
<a id="L2935"></a><span class="ln">2935</span>          <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L2936"></a><span class="ln">2936</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidyOutcome</span>.<span class="hljs-title">Tidied</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2937"></a><span class="ln">2937</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidyOutcome</span>.<span class="hljs-title">NotConfirmed</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2938"></a><span class="ln">2938</span>            <span class="hljs-comment">// The plan the panel showed is not the plan that exists: show the one that does.</span>
<a id="L2939"></a><span class="ln">2939</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">Cache</span>.refresh loc (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> live)
<a id="L2940"></a><span class="ln">2940</span>            ()
<a id="L2941"></a><span class="ln">2941</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderHygienePanel (<span class="hljs-title">HygieneService</span>.viewFor directory))
<a id="L2942"></a><span class="ln">2942</span>      <span class="hljs-keyword">with</span>
<a id="L2943"></a><span class="ln">2943</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2944"></a><span class="ln">2944</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2945"></a><span class="ln">2945</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2946"></a><span class="ln">2946</span>    }
<a id="L2947"></a><span class="ln">2947</span>  
<a id="L2948"></a><span class="ln">2948</span>  <span class="hljs-keyword">let</span> createClearOutputHandler <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L2949"></a><span class="ln">2949</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L2950"></a><span class="ln">2950</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L2951"></a><span class="ln">2951</span>      <span class="hljs-comment">// A bare div would drop the follow attributes and signals.</span>
<a id="L2952"></a><span class="ln">2952</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderOutputForSession <span class="hljs-string">&quot;&quot;</span> <span class="hljs-number">0</span> [] <span class="hljs-string">&quot;No output yet&quot;</span>)
<a id="L2953"></a><span class="ln">2953</span>    }
<a id="L2954"></a><span class="ln">2954</span>  
<a id="L2955"></a><span class="ln">2955</span>  <span class="hljs-comment">/// Result of a friction send attempt. Rendered into the dashboard so</span>
<a id="L2956"></a><span class="ln">2956</span>  <span class="hljs-comment">/// the user sees success/failure inline in the friction panel.</span>
<a id="L2957"></a><span class="ln">2957</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> frictionSendResultDom (ok<span class="hljs-symbol">:</span> bool) (error<span class="hljs-symbol">:</span> string) (reportId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L2958"></a><span class="ln">2958</span>    <span class="hljs-keyword">let</span> statusClass <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> ok <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;friction-send-ok&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;friction-send-err&quot;</span>
<a id="L2959"></a><span class="ln">2959</span>    <span class="hljs-keyword">let</span> statusText <span class="hljs-symbol">=</span>
<a id="L2960"></a><span class="ln">2960</span>      <span class="hljs-keyword">if</span> ok
<a id="L2961"></a><span class="ln">2961</span>      <span class="hljs-keyword">then</span> sprintf <span class="hljs-string">&quot;Sent (report id: %s)&quot;</span> (<span class="hljs-keyword">if</span> reportId.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> reportId <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;?&quot;</span>)
<a id="L2962"></a><span class="ln">2962</span>      <span class="hljs-keyword">else</span> sprintf <span class="hljs-string">&quot;Failed: %s&quot;</span> (<span class="hljs-keyword">if</span> error.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> error <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;unknown error&quot;</span>)
<a id="L2963"></a><span class="ln">2963</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;friction-send-status %s&quot;</span> statusClass); <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionSendStatus</span> ] [
<a id="L2964"></a><span class="ln">2964</span>      <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 0; white-space: pre-wrap; font-size: 0.857rem;&quot;</span> ] [ textEnc statusText ]
<a id="L2965"></a><span class="ln">2965</span>    ]
<a id="L2966"></a><span class="ln">2966</span>  
<a id="L2967"></a><span class="ln">2967</span>  <span class="hljs-comment">/// SHA-256 of the endpoint URL, hex-encoded. We hash rather than store</span>
<a id="L2968"></a><span class="ln">2968</span>  <span class="hljs-comment">/// the URL so the local SQLite friction store doesn&#39;t accumulate secrets</span>
<a id="L2969"></a><span class="ln">2969</span>  <span class="hljs-comment">/// the user might rotate (e.g. rotate a Discord webhook URL).</span>
<a id="L2970"></a><span class="ln">2970</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> frictionEndpointHash (url<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2971"></a><span class="ln">2971</span>    <span class="hljs-keyword">use</span> sha <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">SHA256</span>.<span class="hljs-title">Create</span>()
<a id="L2972"></a><span class="ln">2972</span>    <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span>(url)
<a id="L2973"></a><span class="ln">2973</span>    <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> sha.<span class="hljs-title">ComputeHash</span>(bytes)
<a id="L2974"></a><span class="ln">2974</span>    <span class="hljs-title">System</span>.<span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>(hash).<span class="hljs-title">ToLowerInvariant</span>()
<a id="L2975"></a><span class="ln">2975</span>  
<a id="L2976"></a><span class="ln">2976</span>  <span class="hljs-comment">/// P0 safety: validate a friction-report destination before any network I/O.</span>
<a id="L2977"></a><span class="ln">2977</span>  <span class="hljs-comment">/// Absolute https only; http permitted solely to loopback (local receiver</span>
<a id="L2978"></a><span class="ln">2978</span>  <span class="hljs-comment">/// development). Rejects file://, non-loopback plaintext http (the ingest</span>
<a id="L2979"></a><span class="ln">2979</span>  <span class="hljs-comment">/// token would cross the wire unencrypted), and malformed URLs — so the</span>
<a id="L2980"></a><span class="ln">2980</span>  <span class="hljs-comment">/// client-supplied endpoint cannot be abused as an SSRF/proxy primitive.</span>
<a id="L2981"></a><span class="ln">2981</span>  <span class="hljs-keyword">let</span> isAllowedFrictionEndpoint (endpoint<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L2982"></a><span class="ln">2982</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">TryCreate</span>(endpoint, <span class="hljs-title">System</span>.<span class="hljs-title">UriKind</span>.<span class="hljs-title">Absolute</span>) <span class="hljs-keyword">with</span>
<a id="L2983"></a><span class="ln">2983</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, uri <span class="hljs-symbol">-&gt;</span>
<a id="L2984"></a><span class="ln">2984</span>      <span class="hljs-keyword">match</span> uri.<span class="hljs-title">Scheme</span>.<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L2985"></a><span class="ln">2985</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;https&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L2986"></a><span class="ln">2986</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;http&quot;</span> <span class="hljs-symbol">-&gt;</span> uri.<span class="hljs-title">IsLoopback</span>
<a id="L2987"></a><span class="ln">2987</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L2988"></a><span class="ln">2988</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L2989"></a><span class="ln">2989</span>  
<a id="L2990"></a><span class="ln">2990</span>  <span class="hljs-comment">/// The body the friction receiver (`friction-receiver/src/index.ts`) reads: camelCase keys,</span>
<a id="L2991"></a><span class="ln">2991</span>  <span class="hljs-comment">/// `schemaVersion` first checked. The receiver rejects a body without `schemaVersion`, so</span>
<a id="L2992"></a><span class="ln">2992</span>  <span class="hljs-comment">/// the keys are not a matter of taste.</span>
<a id="L2993"></a><span class="ln">2993</span>  <span class="hljs-keyword">let</span> frictionPayloadJson (outgoing<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionSanitize</span>.<span class="hljs-title">OutgoingReport</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L2994"></a><span class="ln">2994</span>    <span class="hljs-title">Json</span>.serialize <span class="hljs-title">Json</span>.camelCase outgoing
<a id="L2995"></a><span class="ln">2995</span>  
<a id="L2996"></a><span class="ln">2996</span>  <span class="hljs-comment">/// POST /dashboard/friction/send — server-authoritative friction send.</span>
<a id="L2997"></a><span class="ln">2997</span>  <span class="hljs-comment">///</span>
<a id="L2998"></a><span class="ln">2998</span>  <span class="hljs-comment">/// Privacy + integrity model:</span>
<a id="L2999"></a><span class="ln">2999</span>  <span class="hljs-comment">/// - The client supplies ONLY the destination (frictionEndpoint + optional</span>
<a id="L3000"></a><span class="ln">3000</span>  <span class="hljs-comment">///   frictionToken) and optional per-feedback reason edits (frictionEdits).</span>
<a id="L3001"></a><span class="ln">3001</span>  <span class="hljs-comment">///   It NEVER supplies the report payload — the server builds the outgoing</span>
<a id="L3002"></a><span class="ln">3002</span>  <span class="hljs-comment">///   report from the LOCAL SQLite store and sanitizes it (FrictionSanitize)</span>
<a id="L3003"></a><span class="ln">3003</span>  <span class="hljs-comment">///   immediately before serialization. A buggy or malicious client cannot</span>
<a id="L3004"></a><span class="ln">3004</span>  <span class="hljs-comment">///   push raw local data out; the server is the only assembly point.</span>
<a id="L3005"></a><span class="ln">3005</span>  <span class="hljs-comment">/// - The destination is validated strictly (https, or http to loopback)</span>
<a id="L3006"></a><span class="ln">3006</span>  <span class="hljs-comment">///   before any network I/O.</span>
<a id="L3007"></a><span class="ln">3007</span>  <span class="hljs-comment">/// - The receipt is recorded only after remote acceptance AND local</span>
<a id="L3008"></a><span class="ln">3008</span>  <span class="hljs-comment">///   receipt-write success.</span>
<a id="L3009"></a><span class="ln">3009</span>  <span class="hljs-keyword">let</span> createFrictionSendHandler
<a id="L3010"></a><span class="ln">3010</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L3011"></a><span class="ln">3011</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3012"></a><span class="ln">3012</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3013"></a><span class="ln">3013</span>      <span class="hljs-keyword">try</span>
<a id="L3014"></a><span class="ln">3014</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3015"></a><span class="ln">3015</span>        <span class="hljs-keyword">let</span> endpoint <span class="hljs-symbol">=</span>
<a id="L3016"></a><span class="ln">3016</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;frictionEndpoint&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L3017"></a><span class="ln">3017</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L3018"></a><span class="ln">3018</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3019"></a><span class="ln">3019</span>        <span class="hljs-keyword">let</span> token <span class="hljs-symbol">=</span>
<a id="L3020"></a><span class="ln">3020</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;frictionToken&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L3021"></a><span class="ln">3021</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L3022"></a><span class="ln">3022</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3023"></a><span class="ln">3023</span>        <span class="hljs-keyword">let</span> editsJson <span class="hljs-symbol">=</span>
<a id="L3024"></a><span class="ln">3024</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;frictionEdits&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L3025"></a><span class="ln">3025</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-keyword">when</span> prop.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L3026"></a><span class="ln">3026</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetRawText</span>()
<a id="L3027"></a><span class="ln">3027</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3028"></a><span class="ln">3028</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3029"></a><span class="ln">3029</span>        <span class="hljs-keyword">match</span> endpoint.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L3030"></a><span class="ln">3030</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3031"></a><span class="ln">3031</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (frictionSendResultDom <span class="hljs-literal">false</span> <span class="hljs-string">&quot;missing endpoint&quot;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L3032"></a><span class="ln">3032</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3033"></a><span class="ln">3033</span>          <span class="hljs-comment">// P0 safety: validate the destination strictly before any network I/O.</span>
<a id="L3034"></a><span class="ln">3034</span>          <span class="hljs-keyword">match</span> isAllowedFrictionEndpoint endpoint <span class="hljs-keyword">with</span>
<a id="L3035"></a><span class="ln">3035</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3036"></a><span class="ln">3036</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (frictionSendResultDom <span class="hljs-literal">false</span> <span class="hljs-string">&quot;endpoint must be an absolute https URL (http allowed only to loopback)&quot;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L3037"></a><span class="ln">3037</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3038"></a><span class="ln">3038</span>            <span class="hljs-comment">// Server-authoritative: build the report from the local store.</span>
<a id="L3039"></a><span class="ln">3039</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> store <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetFrictionStore</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L3040"></a><span class="ln">3040</span>            <span class="hljs-keyword">match</span> store <span class="hljs-keyword">with</span>
<a id="L3041"></a><span class="ln">3041</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3042"></a><span class="ln">3042</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (frictionSendResultDom <span class="hljs-literal">false</span> <span class="hljs-string">&quot;no local friction store is available to build the report&quot;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L3043"></a><span class="ln">3043</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L3044"></a><span class="ln">3044</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> reportResult <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">McpFrictionRecorder</span>.<span class="hljs-title">Recorder</span>.reportDirect s <span class="hljs-title">None</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L3045"></a><span class="ln">3045</span>              <span class="hljs-keyword">match</span> reportResult <span class="hljs-keyword">with</span>
<a id="L3046"></a><span class="ln">3046</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L3047"></a><span class="ln">3047</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (frictionSendResultDom <span class="hljs-literal">false</span> err <span class="hljs-string">&quot;&quot;</span>)
<a id="L3048"></a><span class="ln">3048</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> bundle <span class="hljs-symbol">-&gt;</span>
<a id="L3049"></a><span class="ln">3049</span>                <span class="hljs-keyword">let</span> outgoing <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionReviewView</span>.buildOutgoingForSend bundle.<span class="hljs-title">Report</span> editsJson
<a id="L3050"></a><span class="ln">3050</span>                <span class="hljs-keyword">let</span> payloadJson <span class="hljs-symbol">=</span> frictionPayloadJson outgoing
<a id="L3051"></a><span class="ln">3051</span>                <span class="hljs-keyword">let</span> urlHash <span class="hljs-symbol">=</span> frictionEndpointHash endpoint
<a id="L3052"></a><span class="ln">3052</span>                <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> attemptError <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L3053"></a><span class="ln">3053</span>                <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> reportId <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3054"></a><span class="ln">3054</span>                <span class="hljs-keyword">try</span>
<a id="L3055"></a><span class="ln">3055</span>                  <span class="hljs-keyword">use</span> http <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpClient</span>()
<a id="L3056"></a><span class="ln">3056</span>                  http.<span class="hljs-title">Timeout</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Timeouts</span>.frictionReportPost
<a id="L3057"></a><span class="ln">3057</span>                  <span class="hljs-keyword">try</span>
<a id="L3058"></a><span class="ln">3058</span>                    <span class="hljs-keyword">let</span> req <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpRequestMessage</span>(<span class="hljs-title">HttpMethod</span>.<span class="hljs-title">Post</span>, endpoint)
<a id="L3059"></a><span class="ln">3059</span>                    req.<span class="hljs-title">Content</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StringContent</span>(payloadJson, <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>, <span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L3060"></a><span class="ln">3060</span>                    <span class="hljs-keyword">if</span> token.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span>
<a id="L3061"></a><span class="ln">3061</span>                      req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Add</span>(<span class="hljs-string">&quot;X-SageFs-Token&quot;</span>, token)
<a id="L3062"></a><span class="ln">3062</span>                    <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> http.<span class="hljs-title">SendAsync</span>(req) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L3063"></a><span class="ln">3063</span>                    <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L3064"></a><span class="ln">3064</span>                    <span class="hljs-keyword">if</span> resp.<span class="hljs-title">IsSuccessStatusCode</span> <span class="hljs-keyword">then</span>
<a id="L3065"></a><span class="ln">3065</span>                      <span class="hljs-keyword">try</span>
<a id="L3066"></a><span class="ln">3066</span>                        <span class="hljs-keyword">use</span> respDoc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(body)
<a id="L3067"></a><span class="ln">3067</span>                        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> respDoc.<span class="hljs-title">RootElement</span>
<a id="L3068"></a><span class="ln">3068</span>                        reportId <span class="hljs-symbol">&lt;-</span>
<a id="L3069"></a><span class="ln">3069</span>                          <span class="hljs-keyword">match</span> root.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;reportId&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L3070"></a><span class="ln">3070</span>                          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">GetString</span>()
<a id="L3071"></a><span class="ln">3071</span>                          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3072"></a><span class="ln">3072</span>                      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L3073"></a><span class="ln">3073</span>                      <span class="hljs-keyword">let</span> sentAt <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L3074"></a><span class="ln">3074</span>                      <span class="hljs-keyword">let</span> sent <span class="hljs-symbol">=</span>
<a id="L3075"></a><span class="ln">3075</span>                        { <span class="hljs-title">ReportId</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> reportId.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> reportId <span class="hljs-keyword">else</span> <span class="hljs-title">System</span>.<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).[..<span class="hljs-number">12</span>]
<a id="L3076"></a><span class="ln">3076</span>                          <span class="hljs-title">SentAtUtc</span> <span class="hljs-symbol">=</span> sentAt
<a id="L3077"></a><span class="ln">3077</span>                          <span class="hljs-title">SageFsVersion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">SageFsVersion</span>.current ()
<a id="L3078"></a><span class="ln">3078</span>                          <span class="hljs-title">TotalEvents</span> <span class="hljs-symbol">=</span> outgoing.<span class="hljs-title">TotalEvents</span>
<a id="L3079"></a><span class="ln">3079</span>                          <span class="hljs-title">TotalFeedbackItems</span> <span class="hljs-symbol">=</span> outgoing.<span class="hljs-title">TotalFeedbackItems</span>
<a id="L3080"></a><span class="ln">3080</span>                          <span class="hljs-title">DestinationKind</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;cloudflare-worker&quot;</span>
<a id="L3081"></a><span class="ln">3081</span>                          <span class="hljs-title">DestinationUrlHash</span> <span class="hljs-symbol">=</span> urlHash }
<a id="L3082"></a><span class="ln">3082</span>                      <span class="hljs-comment">// P0 safety: the receipt is only &quot;sent&quot; after BOTH remote</span>
<a id="L3083"></a><span class="ln">3083</span>                      <span class="hljs-comment">// acceptance AND local receipt-write success.</span>
<a id="L3084"></a><span class="ln">3084</span>                      <span class="hljs-keyword">match</span> s.<span class="hljs-title">RecordSentReport</span> sent <span class="hljs-keyword">with</span>
<a id="L3085"></a><span class="ln">3085</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L3086"></a><span class="ln">3086</span>                        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (frictionSendResultDom <span class="hljs-literal">true</span> <span class="hljs-string">&quot;&quot;</span> reportId)
<a id="L3087"></a><span class="ln">3087</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L3088"></a><span class="ln">3088</span>                        <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[friction] failed to record sent report locally: %s&quot;</span> e
<a id="L3089"></a><span class="ln">3089</span>                        attemptError <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;worker accepted the report but recording the local receipt failed: %s&quot;</span> e)
<a id="L3090"></a><span class="ln">3090</span>                    <span class="hljs-keyword">else</span>
<a id="L3091"></a><span class="ln">3091</span>                      attemptError <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;worker returned %d: %s&quot;</span> (int resp.<span class="hljs-title">StatusCode</span>) (<span class="hljs-keyword">if</span> body.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">200</span> <span class="hljs-keyword">then</span> body.[..<span class="hljs-number">200</span>] <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;...&quot;</span> <span class="hljs-keyword">else</span> body))
<a id="L3092"></a><span class="ln">3092</span>                  <span class="hljs-keyword">finally</span>
<a id="L3093"></a><span class="ln">3093</span>                    http.<span class="hljs-title">Dispose</span>()
<a id="L3094"></a><span class="ln">3094</span>                <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L3095"></a><span class="ln">3095</span>                  attemptError <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> ex.<span class="hljs-title">Message</span>
<a id="L3096"></a><span class="ln">3096</span>                <span class="hljs-keyword">match</span> attemptError <span class="hljs-keyword">with</span>
<a id="L3097"></a><span class="ln">3097</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (frictionSendResultDom <span class="hljs-literal">false</span> err <span class="hljs-string">&quot;&quot;</span>)
<a id="L3098"></a><span class="ln">3098</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3099"></a><span class="ln">3099</span>      <span class="hljs-keyword">with</span>
<a id="L3100"></a><span class="ln">3100</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3101"></a><span class="ln">3101</span>      <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[friction] send failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L3102"></a><span class="ln">3102</span>    }
<a id="L3103"></a><span class="ln">3103</span>  
<a id="L3104"></a><span class="ln">3104</span>  <span class="hljs-comment">/// Create the discover-projects POST handler.</span>
<a id="L3105"></a><span class="ln">3105</span>  <span class="hljs-keyword">let</span> createDiscoverHandler <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3106"></a><span class="ln">3106</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3107"></a><span class="ln">3107</span>      <span class="hljs-keyword">try</span>
<a id="L3108"></a><span class="ln">3108</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3109"></a><span class="ln">3109</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;newSessionDir&quot;</span> <span class="hljs-string">&quot;new-session-dir&quot;</span>
<a id="L3110"></a><span class="ln">3110</span>        <span class="hljs-comment">// The Projects field&#39;s current value — the preview must reflect what</span>
<a id="L3111"></a><span class="ln">3111</span>        <span class="hljs-comment">// Create will ACTUALLY do for what the user has typed right now, not</span>
<a id="L3112"></a><span class="ln">3112</span>        <span class="hljs-comment">// just the untouched auto-detect case (roast-9 #2).</span>
<a id="L3113"></a><span class="ln">3113</span>        <span class="hljs-keyword">let</span> manualProjects <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;manualProjects&quot;</span> <span class="hljs-string">&quot;manual-projects&quot;</span>
<a id="L3114"></a><span class="ln">3114</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3115"></a><span class="ln">3115</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> dir, <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-keyword">with</span>
<a id="L3116"></a><span class="ln">3116</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L3117"></a><span class="ln">3117</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (
<a id="L3118"></a><span class="ln">3118</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span> ] [
<a id="L3119"></a><span class="ln">3119</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-error&quot;</span> ] [
<a id="L3120"></a><span class="ln">3120</span>                <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Enter a working directory first&quot;</span>
<a id="L3121"></a><span class="ln">3121</span>              ]])
<a id="L3122"></a><span class="ln">3122</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3123"></a><span class="ln">3123</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (
<a id="L3124"></a><span class="ln">3124</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span> ] [
<a id="L3125"></a><span class="ln">3125</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-error&quot;</span> ] [
<a id="L3126"></a><span class="ln">3126</span>                textEnc (sprintf <span class="hljs-string">&quot;Directory not found: %s — check the path for typos, or create the directory first.&quot;</span> dir)
<a id="L3127"></a><span class="ln">3127</span>              ]])
<a id="L3128"></a><span class="ln">3128</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3129"></a><span class="ln">3129</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushDiscoverResults ctx dir manualProjects
<a id="L3130"></a><span class="ln">3130</span>      <span class="hljs-keyword">with</span>
<a id="L3131"></a><span class="ln">3131</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3132"></a><span class="ln">3132</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3133"></a><span class="ln">3133</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3134"></a><span class="ln">3134</span>    }
<a id="L3135"></a><span class="ln">3135</span>  
<a id="L3136"></a><span class="ln">3136</span>  <span class="hljs-comment">/// Toggle a discovered project/solution path into (or out of) the New</span>
<a id="L3137"></a><span class="ln">3137</span>  <span class="hljs-comment">/// Session form&#39;s Projects field — clicking a Discover result selects it</span>
<a id="L3138"></a><span class="ln">3138</span>  <span class="hljs-comment">/// instead of making the user read it off the screen and retype it</span>
<a id="L3139"></a><span class="ln">3139</span>  <span class="hljs-comment">/// (roast-9 #4). The path rides the query string (not a route segment): a</span>
<a id="L3140"></a><span class="ln">3140</span>  <span class="hljs-comment">/// relative project path contains &#39;/&#39;, and an encoded %2F does not round-trip</span>
<a id="L3141"></a><span class="ln">3141</span>  <span class="hljs-comment">/// through ASP.NET route matching (see the set-project handler below for the</span>
<a id="L3142"></a><span class="ln">3142</span>  <span class="hljs-comment">/// same lesson).</span>
<a id="L3143"></a><span class="ln">3143</span>  <span class="hljs-keyword">let</span> createToggleProjectHandler <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3144"></a><span class="ln">3144</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3145"></a><span class="ln">3145</span>      <span class="hljs-keyword">try</span>
<a id="L3146"></a><span class="ln">3146</span>        <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span>
<a id="L3147"></a><span class="ln">3147</span>          <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;path&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3148"></a><span class="ln">3148</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-symbol">-&gt;</span> string v
<a id="L3149"></a><span class="ln">3149</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3150"></a><span class="ln">3150</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3151"></a><span class="ln">3151</span>        <span class="hljs-keyword">let</span> current <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;manualProjects&quot;</span> <span class="hljs-string">&quot;manual-projects&quot;</span>
<a id="L3152"></a><span class="ln">3152</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;newSessionDir&quot;</span> <span class="hljs-string">&quot;new-session-dir&quot;</span>
<a id="L3153"></a><span class="ln">3153</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3154"></a><span class="ln">3154</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> path <span class="hljs-keyword">with</span>
<a id="L3155"></a><span class="ln">3155</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3156"></a><span class="ln">3156</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3157"></a><span class="ln">3157</span>          <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span> toggleManualProject current path
<a id="L3158"></a><span class="ln">3158</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ManualProjects</span>) updated
<a id="L3159"></a><span class="ln">3159</span>          <span class="hljs-comment">// Re-state the load plan for the NEW selection. Without this the preview</span>
<a id="L3160"></a><span class="ln">3160</span>          <span class="hljs-comment">// keeps describing the auto-detect result — measured: after clicking</span>
<a id="L3161"></a><span class="ln">3161</span>          <span class="hljs-comment">// SageFs.Demos the field said &quot;SageFs.Demos/SageFs.Demos.fsproj&quot; while the</span>
<a id="L3162"></a><span class="ln">3162</span>          <span class="hljs-comment">// preview still read &quot;Will load SageFs.slnx (the whole solution)&quot;, i.e. the</span>
<a id="L3163"></a><span class="ln">3163</span>          <span class="hljs-comment">// preview contradicted what Create would do, which is the exact defect the</span>
<a id="L3164"></a><span class="ln">3164</span>          <span class="hljs-comment">// plan text was added to fix.</span>
<a id="L3165"></a><span class="ln">3165</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> dir <span class="hljs-keyword">with</span>
<a id="L3166"></a><span class="ln">3166</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3167"></a><span class="ln">3167</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushDiscoverResults ctx dir updated
<a id="L3168"></a><span class="ln">3168</span>      <span class="hljs-keyword">with</span>
<a id="L3169"></a><span class="ln">3169</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3170"></a><span class="ln">3170</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3171"></a><span class="ln">3171</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3172"></a><span class="ln">3172</span>    }
<a id="L3173"></a><span class="ln">3173</span>  
<a id="L3174"></a><span class="ln">3174</span>  <span class="hljs-comment">/// Create the directory-autocomplete POST handler — morphs the datalist with</span>
<a id="L3175"></a><span class="ln">3175</span>  <span class="hljs-comment">/// subdirectories matching the partial path as the user types.</span>
<a id="L3176"></a><span class="ln">3176</span>  <span class="hljs-keyword">let</span> createDirSuggestHandler <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3177"></a><span class="ln">3177</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3178"></a><span class="ln">3178</span>      <span class="hljs-keyword">try</span>
<a id="L3179"></a><span class="ln">3179</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3180"></a><span class="ln">3180</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;newSessionDir&quot;</span> <span class="hljs-string">&quot;new-session-dir&quot;</span>
<a id="L3181"></a><span class="ln">3181</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3182"></a><span class="ln">3182</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderDirSuggestions (<span class="hljs-title">DirSuggest</span>.suggest dir))
<a id="L3183"></a><span class="ln">3183</span>      <span class="hljs-keyword">with</span>
<a id="L3184"></a><span class="ln">3184</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3185"></a><span class="ln">3185</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3186"></a><span class="ln">3186</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3187"></a><span class="ln">3187</span>    }
<a id="L3188"></a><span class="ln">3188</span>  
<a id="L3189"></a><span class="ln">3189</span>  <span class="hljs-comment">/// Create the create-session POST handler.</span>
<a id="L3190"></a><span class="ln">3190</span>  <span class="hljs-keyword">let</span> createCreateSessionHandler
<a id="L3191"></a><span class="ln">3191</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L3192"></a><span class="ln">3192</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L3193"></a><span class="ln">3193</span>    (createSession<span class="hljs-symbol">:</span> <span class="hljs-title">SessionProjectTarget</span> list <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L3194"></a><span class="ln">3194</span>    (switchSession<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>)
<a id="L3195"></a><span class="ln">3195</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3196"></a><span class="ln">3196</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3197"></a><span class="ln">3197</span>      <span class="hljs-keyword">try</span>
<a id="L3198"></a><span class="ln">3198</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3199"></a><span class="ln">3199</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;newSessionDir&quot;</span> <span class="hljs-string">&quot;new-session-dir&quot;</span>
<a id="L3200"></a><span class="ln">3200</span>        <span class="hljs-keyword">let</span> manualProjects <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;manualProjects&quot;</span> <span class="hljs-string">&quot;manual-projects&quot;</span>
<a id="L3201"></a><span class="ln">3201</span>        <span class="hljs-keyword">let</span> channelClientId <span class="hljs-symbol">=</span> clientIdFromSignals doc
<a id="L3202"></a><span class="ln">3202</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3203"></a><span class="ln">3203</span>        <span class="hljs-comment">// Feedback patches into #discovered-projects, NOT #eval-result: that</span>
<a id="L3204"></a><span class="ln">3204</span>        <span class="hljs-comment">// node lives inside the Evaluate accordion (closed by default), so a</span>
<a id="L3205"></a><span class="ln">3205</span>        <span class="hljs-comment">// validation error patched there is real DOM the user never sees — a</span>
<a id="L3206"></a><span class="ln">3206</span>        <span class="hljs-comment">// click on Create with a blank directory used to measure as a</span>
<a id="L3207"></a><span class="ln">3207</span>        <span class="hljs-comment">// byte-identical #main, i.e. a dead button (roast-9 #1). The reactive</span>
<a id="L3208"></a><span class="ln">3208</span>        <span class="hljs-comment">// `disabled` on the button (DashboardFragments) covers the common</span>
<a id="L3209"></a><span class="ln">3209</span>        <span class="hljs-comment">// case; this is the backstop for every other rejection.</span>
<a id="L3210"></a><span class="ln">3210</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> dir, <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-keyword">with</span>
<a id="L3211"></a><span class="ln">3211</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L3212"></a><span class="ln">3212</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (sessionCreateResultError <span class="hljs-string">&quot;Working directory is required&quot;</span>)
<a id="L3213"></a><span class="ln">3213</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3214"></a><span class="ln">3214</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (sessionCreateResultError (sprintf <span class="hljs-string">&quot;Directory not found: %s — check the path for typos, or create the directory first.&quot;</span> dir))
<a id="L3215"></a><span class="ln">3215</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3216"></a><span class="ln">3216</span>          <span class="hljs-keyword">match</span> resolveSessionProjects dir manualProjects <span class="hljs-keyword">with</span>
<a id="L3217"></a><span class="ln">3217</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L3218"></a><span class="ln">3218</span>            <span class="hljs-comment">// A named project escaped the working directory — refuse loudly</span>
<a id="L3219"></a><span class="ln">3219</span>            <span class="hljs-comment">// instead of quietly creating a session missing a project.</span>
<a id="L3220"></a><span class="ln">3220</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (sessionCreateResultError (<span class="hljs-title">SageFs</span>.<span class="hljs-title">SageFsError</span>.describe err))
<a id="L3221"></a><span class="ln">3221</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> projects <span class="hljs-symbol">-&gt;</span>
<a id="L3222"></a><span class="ln">3222</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">SessionProjectTarget</span>.tryCreateMany projects <span class="hljs-keyword">with</span>
<a id="L3223"></a><span class="ln">3223</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L3224"></a><span class="ln">3224</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (sessionCreateResultError (sprintf <span class="hljs-string">&quot;Invalid session target: %s&quot;</span> reason))
<a id="L3225"></a><span class="ln">3225</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> targets <span class="hljs-symbol">-&gt;</span>
<a id="L3226"></a><span class="ln">3226</span>              <span class="hljs-comment">// Immediate feedback: show the in-flight state before the</span>
<a id="L3227"></a><span class="ln">3227</span>              <span class="hljs-comment">// 15-30s warmup resolves — mirrors the teardown path&#39;s</span>
<a id="L3228"></a><span class="ln">3228</span>              <span class="hljs-comment">// immediate &quot;◐ Stopping…&quot; card swap (roast UX-8: session</span>
<a id="L3229"></a><span class="ln">3229</span>              <span class="hljs-comment">// create showed nothing until warmup finished).</span>
<a id="L3230"></a><span class="ln">3230</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> preCards <span class="hljs-symbol">=</span> buildSessionCards q infra
<a id="L3231"></a><span class="ln">3231</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderSessionsForSession <span class="hljs-string">&quot;&quot;</span> preCards <span class="hljs-literal">true</span>)
<a id="L3232"></a><span class="ln">3232</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (sessionCreateResultInfo (sprintf <span class="hljs-string">&quot;Creating session in %s… (warmup can take up to 30s)&quot;</span> dir))
<a id="L3233"></a><span class="ln">3233</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> createSession targets dir
<a id="L3234"></a><span class="ln">3234</span>              <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L3235"></a><span class="ln">3235</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> newSessionId <span class="hljs-symbol">-&gt;</span>
<a id="L3236"></a><span class="ln">3236</span>                <span class="hljs-comment">// Switch to the new session so the SSE stream picks it up.</span>
<a id="L3237"></a><span class="ln">3237</span>                <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> switchSession newSessionId
<a id="L3238"></a><span class="ln">3238</span>                <span class="hljs-comment">// Push the new viewing identity so every dashboard action targets it,</span>
<a id="L3239"></a><span class="ln">3239</span>                <span class="hljs-comment">// and retarget this page&#39;s SSE stream to the new session (signal-driven</span>
<a id="L3240"></a><span class="ln">3240</span>                <span class="hljs-comment">// session selection — no URL query parameter).</span>
<a id="L3241"></a><span class="ln">3241</span>                retargetStream infra channelClientId (<span class="hljs-title">Some</span> newSessionId)
<a id="L3242"></a><span class="ln">3242</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newSessionId)
<a id="L3243"></a><span class="ln">3243</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> (sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; created. Switched to it.&quot;</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newSessionId)))
<a id="L3244"></a><span class="ln">3244</span>                <span class="hljs-comment">// Clear the Discover slot only on SUCCESS — clearing it</span>
<a id="L3245"></a><span class="ln">3245</span>                <span class="hljs-comment">// unconditionally used to wipe out the Error branch&#39;s own</span>
<a id="L3246"></a><span class="ln">3246</span>                <span class="hljs-comment">// message the instant it was patched into the same slot.</span>
<a id="L3247"></a><span class="ln">3247</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (<span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span> ] [])
<a id="L3248"></a><span class="ln">3248</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L3249"></a><span class="ln">3249</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (sessionCreateResultError (sprintf <span class="hljs-string">&quot;Failed: %s&quot;</span> msg))
<a id="L3250"></a><span class="ln">3250</span>      <span class="hljs-keyword">with</span>
<a id="L3251"></a><span class="ln">3251</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3252"></a><span class="ln">3252</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3253"></a><span class="ln">3253</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3254"></a><span class="ln">3254</span>    }
<a id="L3255"></a><span class="ln">3255</span>  
<a id="L3256"></a><span class="ln">3256</span>  <span class="hljs-comment">/// Toggle warmup auto-open for the session&#39;s working directory and re-init the</span>
<a id="L3257"></a><span class="ln">3257</span>  <span class="hljs-comment">/// session so the new setting takes effect immediately.</span>
<a id="L3258"></a><span class="ln">3258</span>  <span class="hljs-comment">///</span>
<a id="L3259"></a><span class="ln">3259</span>  <span class="hljs-comment">/// Disable: writes the .SageFs/config.fsx opt-out, stops the current session,</span>
<a id="L3260"></a><span class="ln">3260</span>  <span class="hljs-comment">/// and re-opens a BARE session (no projects, nothing auto-loaded). No warmup</span>
<a id="L3261"></a><span class="ln">3261</span>  <span class="hljs-comment">/// status is reported — the response is just &quot;auto open disabled&quot;.</span>
<a id="L3262"></a><span class="ln">3262</span>  <span class="hljs-comment">///</span>
<a id="L3263"></a><span class="ln">3263</span>  <span class="hljs-comment">/// Enable: rewrites the config back to default, stops the current session, and</span>
<a id="L3264"></a><span class="ln">3264</span>  <span class="hljs-comment">/// re-creates it (warmup runs with auto-open again).</span>
<a id="L3265"></a><span class="ln">3265</span>  <span class="hljs-keyword">let</span> createToggleWarmupAutoOpenHandler
<a id="L3266"></a><span class="ln">3266</span>    (a<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardActions</span>)
<a id="L3267"></a><span class="ln">3267</span>    (enable<span class="hljs-symbol">:</span> bool)
<a id="L3268"></a><span class="ln">3268</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3269"></a><span class="ln">3269</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3270"></a><span class="ln">3270</span>      <span class="hljs-keyword">try</span>
<a id="L3271"></a><span class="ln">3271</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3272"></a><span class="ln">3272</span>        <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-string">&quot;newSessionDir&quot;</span> <span class="hljs-string">&quot;new-session-dir&quot;</span>
<a id="L3273"></a><span class="ln">3273</span>        <span class="hljs-keyword">let</span> sessionId <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span> <span class="hljs-string">&quot;viewing-session-id&quot;</span>
<a id="L3274"></a><span class="ln">3274</span>        <span class="hljs-keyword">let</span> configResultNode message cssClass <span class="hljs-symbol">=</span>
<a id="L3275"></a><span class="ln">3275</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalResult</span> ] [
<a id="L3276"></a><span class="ln">3276</span>            <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;output-line %s&quot;</span> cssClass); <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; white-space: pre-wrap;&quot;</span> ] [
<a id="L3277"></a><span class="ln">3277</span>              textEnc message
<a id="L3278"></a><span class="ln">3278</span>            ]
<a id="L3279"></a><span class="ln">3279</span>          ]
<a id="L3280"></a><span class="ln">3280</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3281"></a><span class="ln">3281</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> dir, <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-keyword">with</span>
<a id="L3282"></a><span class="ln">3282</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L3283"></a><span class="ln">3283</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError <span class="hljs-string">&quot;Working directory is required&quot;</span>)
<a id="L3284"></a><span class="ln">3284</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3285"></a><span class="ln">3285</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Directory not found: %s — check the path for typos, or create the directory first.&quot;</span> dir))
<a id="L3286"></a><span class="ln">3286</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3287"></a><span class="ln">3287</span>          <span class="hljs-comment">// 1) Write the config so FUTURE sessions pick up the setting.</span>
<a id="L3288"></a><span class="ln">3288</span>          <span class="hljs-keyword">let</span> configWrite <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L3289"></a><span class="ln">3289</span>            <span class="hljs-keyword">match</span> enable <span class="hljs-keyword">with</span>
<a id="L3290"></a><span class="ln">3290</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3291"></a><span class="ln">3291</span>              <span class="hljs-title">DirectoryConfig</span>.ensureAutoOpenNamespacesOptOut dir
<a id="L3292"></a><span class="ln">3292</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L3293"></a><span class="ln">3293</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3294"></a><span class="ln">3294</span>              <span class="hljs-title">DirectoryConfig</span>.ensureAutoOpenNamespacesOptIn dir
<a id="L3295"></a><span class="ln">3295</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L3296"></a><span class="ln">3296</span>          <span class="hljs-keyword">match</span> configWrite <span class="hljs-keyword">with</span>
<a id="L3297"></a><span class="ln">3297</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L3298"></a><span class="ln">3298</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError msg)
<a id="L3299"></a><span class="ln">3299</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3300"></a><span class="ln">3300</span>            <span class="hljs-comment">// 2) Stop the current session for this directory (if any) so the</span>
<a id="L3301"></a><span class="ln">3301</span>            <span class="hljs-comment">//    re-created session starts clean with the new setting.</span>
<a id="L3302"></a><span class="ln">3302</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate sessionId <span class="hljs-keyword">with</span>
<a id="L3303"></a><span class="ln">3303</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> a.<span class="hljs-title">StopSession</span> sid <span class="hljs-keyword">in</span> ()
<a id="L3304"></a><span class="ln">3304</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L3305"></a><span class="ln">3305</span>            <span class="hljs-comment">// 3) Re-create: bare (no projects) when disabled — nothing loads and</span>
<a id="L3306"></a><span class="ln">3306</span>            <span class="hljs-comment">//    no warmup happens. With projects (auto-detected) when enabled.</span>
<a id="L3307"></a><span class="ln">3307</span>            <span class="hljs-keyword">let</span> targets <span class="hljs-symbol">=</span>
<a id="L3308"></a><span class="ln">3308</span>              <span class="hljs-keyword">match</span> enable <span class="hljs-keyword">with</span>
<a id="L3309"></a><span class="ln">3309</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">SessionProjectTarget</span>.<span class="hljs-title">Bare</span> ]
<a id="L3310"></a><span class="ln">3310</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3311"></a><span class="ln">3311</span>                <span class="hljs-keyword">match</span> resolveSessionProjects dir <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3312"></a><span class="ln">3312</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> ps <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionProjectTarget</span>.tryCreateMany (ps <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">1</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.defaultValue [ <span class="hljs-title">SessionProjectTarget</span>.<span class="hljs-title">Bare</span> ]
<a id="L3313"></a><span class="ln">3313</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">SessionProjectTarget</span>.<span class="hljs-title">Bare</span> ]
<a id="L3314"></a><span class="ln">3314</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardActions</span>.createInteractive a targets dir
<a id="L3315"></a><span class="ln">3315</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L3316"></a><span class="ln">3316</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> newSessionId <span class="hljs-symbol">-&gt;</span>
<a id="L3317"></a><span class="ln">3317</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> a.<span class="hljs-title">SwitchSession</span> newSessionId <span class="hljs-keyword">in</span> ()
<a id="L3318"></a><span class="ln">3318</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newSessionId)
<a id="L3319"></a><span class="ln">3319</span>              <span class="hljs-comment">// 4) Concise confirmation — no warmup status spam.</span>
<a id="L3320"></a><span class="ln">3320</span>              <span class="hljs-keyword">let</span> message <span class="hljs-symbol">=</span>
<a id="L3321"></a><span class="ln">3321</span>                <span class="hljs-keyword">match</span> enable <span class="hljs-keyword">with</span>
<a id="L3322"></a><span class="ln">3322</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;auto open disabled&quot;</span>
<a id="L3323"></a><span class="ln">3323</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;auto open enabled&quot;</span>
<a id="L3324"></a><span class="ln">3324</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (configResultNode message <span class="hljs-string">&quot;output-result&quot;</span>)
<a id="L3325"></a><span class="ln">3325</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L3326"></a><span class="ln">3326</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (evalResultError (sprintf <span class="hljs-string">&quot;Failed to re-init session: %s&quot;</span> msg))
<a id="L3327"></a><span class="ln">3327</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushDiscoverResults ctx dir <span class="hljs-string">&quot;&quot;</span>
<a id="L3328"></a><span class="ln">3328</span>      <span class="hljs-keyword">with</span>
<a id="L3329"></a><span class="ln">3329</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3330"></a><span class="ln">3330</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3331"></a><span class="ln">3331</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3332"></a><span class="ln">3332</span>    }
<a id="L3333"></a><span class="ln">3333</span>  
<a id="L3334"></a><span class="ln">3334</span>  <span class="hljs-comment">/// JSON SSE stream for TUI clients — pushes regions + model summary as JSON.</span>
<a id="L3335"></a><span class="ln">3335</span>  <span class="hljs-keyword">let</span> createApiStateStream
<a id="L3336"></a><span class="ln">3336</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L3337"></a><span class="ln">3337</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L3338"></a><span class="ln">3338</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3339"></a><span class="ln">3339</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3340"></a><span class="ln">3340</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Instrumentation</span>.sseConnectionsActive.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L3341"></a><span class="ln">3341</span>      ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;text/event-stream&quot;</span>
<a id="L3342"></a><span class="ln">3342</span>      ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Headers</span>.[<span class="hljs-string">&quot;Cache-Control&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Primitives</span>.<span class="hljs-title">StringValues</span> <span class="hljs-string">&quot;no-cache&quot;</span>
<a id="L3343"></a><span class="ln">3343</span>      ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Headers</span>.[<span class="hljs-string">&quot;Connection&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Primitives</span>.<span class="hljs-title">StringValues</span> <span class="hljs-string">&quot;keep-alive&quot;</span>
<a id="L3344"></a><span class="ln">3344</span>  
<a id="L3345"></a><span class="ln">3345</span>      <span class="hljs-comment">// Each SSE connection tracks its own session via query param</span>
<a id="L3346"></a><span class="ln">3346</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L3347"></a><span class="ln">3347</span>      <span class="hljs-keyword">let</span> defaultSid <span class="hljs-symbol">=</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L3348"></a><span class="ln">3348</span>      <span class="hljs-keyword">let</span> connSessionId <span class="hljs-symbol">=</span>
<a id="L3349"></a><span class="ln">3349</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span>(<span class="hljs-string">&quot;sessionId&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L3350"></a><span class="ln">3350</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span>(v.[<span class="hljs-number">0</span>])) <span class="hljs-symbol">-&gt;</span> v.[<span class="hljs-number">0</span>]
<a id="L3351"></a><span class="ln">3351</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> defaultSid
<a id="L3352"></a><span class="ln">3352</span>      <span class="hljs-keyword">let</span> clientId <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;tui-%s&quot;</span> (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).[..<span class="hljs-number">7</span>])
<a id="L3353"></a><span class="ln">3353</span>      infra.<span class="hljs-title">ConnectionTracker</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Register</span>(clientId, <span class="hljs-title">Terminal</span>, connSessionId))
<a id="L3354"></a><span class="ln">3354</span>  
<a id="L3355"></a><span class="ln">3355</span>      <span class="hljs-keyword">let</span> pushJson () <span class="hljs-symbol">=</span> task {
<a id="L3356"></a><span class="ln">3356</span>        <span class="hljs-comment">// Legacy TUI JSON stream (deprecated client). Unlike the dashboard, this</span>
<a id="L3357"></a><span class="ln">3357</span>        <span class="hljs-comment">// endpoint keys off a `?sessionId=` query param — the dashboard itself is</span>
<a id="L3358"></a><span class="ln">3358</span>        <span class="hljs-comment">// signal-driven and carries no session in its URL.</span>
<a id="L3359"></a><span class="ln">3359</span>        <span class="hljs-comment">// Use THIS connection&#39;s session (set via ?sessionId= query param),</span>
<a id="L3360"></a><span class="ln">3360</span>        <span class="hljs-comment">// not a daemon global. Each TUI/dashboard SSE connection has its own</span>
<a id="L3361"></a><span class="ln">3361</span>        <span class="hljs-comment">// sessionId, so the push reflects what THAT client is viewing.</span>
<a id="L3362"></a><span class="ln">3362</span>        <span class="hljs-keyword">let</span> activeSidStr <span class="hljs-symbol">=</span> connSessionId
<a id="L3363"></a><span class="ln">3363</span>        <span class="hljs-keyword">let</span> activeSid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate activeSidStr <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.defaultValue (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.newId ())
<a id="L3364"></a><span class="ln">3364</span>        <span class="hljs-keyword">let</span> activeDir <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkingDir</span> activeSid
<a id="L3365"></a><span class="ln">3365</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionState</span> activeSid
<a id="L3366"></a><span class="ln">3366</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (stats <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Affordances</span>.<span class="hljs-title">EvalStats</span>) <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetEvalStats</span> activeSid
<a id="L3367"></a><span class="ln">3367</span>        <span class="hljs-keyword">let</span> regions <span class="hljs-symbol">=</span>
<a id="L3368"></a><span class="ln">3368</span>          <span class="hljs-keyword">match</span> q.<span class="hljs-title">GetElmRegionsForSession</span> activeSid <span class="hljs-keyword">with</span>
<a id="L3369"></a><span class="ln">3369</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-symbol">-&gt;</span>
<a id="L3370"></a><span class="ln">3370</span>            r <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> region <span class="hljs-symbol">-&gt;</span>
<a id="L3371"></a><span class="ln">3371</span>              {<span class="hljs-symbol">|</span> id <span class="hljs-symbol">=</span> region.<span class="hljs-title">Id</span>
<a id="L3372"></a><span class="ln">3372</span>                 content <span class="hljs-symbol">=</span> region.<span class="hljs-title">Content</span>
<a id="L3373"></a><span class="ln">3373</span>                 cursor <span class="hljs-symbol">=</span> region.<span class="hljs-title">Cursor</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> {<span class="hljs-symbol">|</span> line <span class="hljs-symbol">=</span> c.<span class="hljs-title">Line</span>; col <span class="hljs-symbol">=</span> c.<span class="hljs-title">Col</span> <span class="hljs-symbol">|</span>})
<a id="L3374"></a><span class="ln">3374</span>                 completions <span class="hljs-symbol">=</span> region.<span class="hljs-title">Completions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> co <span class="hljs-symbol">-&gt;</span>
<a id="L3375"></a><span class="ln">3375</span>                   {<span class="hljs-symbol">|</span> items <span class="hljs-symbol">=</span> co.<span class="hljs-title">Items</span>; selectedIndex <span class="hljs-symbol">=</span> co.<span class="hljs-title">SelectedIndex</span> <span class="hljs-symbol">|</span>})
<a id="L3376"></a><span class="ln">3376</span>                 lineAnnotations <span class="hljs-symbol">=</span>
<a id="L3377"></a><span class="ln">3377</span>                   region.<span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span>
<a id="L3378"></a><span class="ln">3378</span>                     {<span class="hljs-symbol">|</span> line <span class="hljs-symbol">=</span> a.<span class="hljs-title">Line</span>
<a id="L3379"></a><span class="ln">3379</span>                        icon <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">GutterIcon</span>.toLabel a.<span class="hljs-title">Icon</span>
<a id="L3380"></a><span class="ln">3380</span>                        tooltip <span class="hljs-symbol">=</span> a.<span class="hljs-title">Tooltip</span> <span class="hljs-symbol">|</span>}) <span class="hljs-symbol">|</span>})
<a id="L3381"></a><span class="ln">3381</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L3382"></a><span class="ln">3382</span>        <span class="hljs-keyword">let</span> liveTestingStatus <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetLiveTestingStatus</span> activeSid
<a id="L3383"></a><span class="ln">3383</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> hrState <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetHotReloadState</span> activeSid
<a id="L3384"></a><span class="ln">3384</span>        <span class="hljs-keyword">let</span> watchedCount <span class="hljs-symbol">=</span> hrState <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> hr <span class="hljs-symbol">-&gt;</span> hr.watchedCount) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L3385"></a><span class="ln">3385</span>        <span class="hljs-keyword">let</span> testSourceLocations <span class="hljs-symbol">=</span>
<a id="L3386"></a><span class="ln">3386</span>          q.<span class="hljs-title">GetTestSourceLocations</span>()
<a id="L3387"></a><span class="ln">3387</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span>
<a id="L3388"></a><span class="ln">3388</span>            {<span class="hljs-symbol">|</span> testName <span class="hljs-symbol">=</span> l.<span class="hljs-title">TestName</span>; filePath <span class="hljs-symbol">=</span> l.<span class="hljs-title">FilePath</span>; startLine <span class="hljs-symbol">=</span> l.<span class="hljs-title">StartLine</span> <span class="hljs-symbol">|</span>})
<a id="L3389"></a><span class="ln">3389</span>        <span class="hljs-keyword">let</span> workflow <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetSessionWorkflow</span> activeSid
<a id="L3390"></a><span class="ln">3390</span>        <span class="hljs-keyword">let</span> payload <span class="hljs-symbol">=</span>
<a id="L3391"></a><span class="ln">3391</span>          <span class="hljs-title">Json</span>.serialize <span class="hljs-title">Json</span>.standard
<a id="L3392"></a><span class="ln">3392</span>            {<span class="hljs-symbol">|</span> sessionId <span class="hljs-symbol">=</span> activeSidStr
<a id="L3393"></a><span class="ln">3393</span>               sessionState <span class="hljs-symbol">=</span> <span class="hljs-title">SessionState</span>.label state
<a id="L3394"></a><span class="ln">3394</span>               evalCount <span class="hljs-symbol">=</span> stats.<span class="hljs-title">EvalCount</span>
<a id="L3395"></a><span class="ln">3395</span>               avgMs <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> stats.<span class="hljs-title">EvalCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> stats.<span class="hljs-title">TotalDuration</span>.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">/</span> float stats.<span class="hljs-title">EvalCount</span> <span class="hljs-keyword">else</span> <span class="hljs-number">0.0</span>
<a id="L3396"></a><span class="ln">3396</span>               activeWorkingDir <span class="hljs-symbol">=</span> activeDir
<a id="L3397"></a><span class="ln">3397</span>               liveTestingStatus <span class="hljs-symbol">=</span> liveTestingStatus
<a id="L3398"></a><span class="ln">3398</span>               watchedCount <span class="hljs-symbol">=</span> watchedCount
<a id="L3399"></a><span class="ln">3399</span>               regions <span class="hljs-symbol">=</span> regions
<a id="L3400"></a><span class="ln">3400</span>               testSourceLocations <span class="hljs-symbol">=</span> testSourceLocations
<a id="L3401"></a><span class="ln">3401</span>               workflowLabel <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.label workflow
<a id="L3402"></a><span class="ln">3402</span>               replCapability <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">ReplCapability</span>.label (<span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.replCapability workflow)
<a id="L3403"></a><span class="ln">3403</span>               hotReloadActive <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.isHotReloadActive workflow <span class="hljs-symbol">|</span>}
<a id="L3404"></a><span class="ln">3404</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(sprintf <span class="hljs-string">&quot;data: %s\n\n&quot;</span> payload)
<a id="L3405"></a><span class="ln">3405</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Body</span>.<span class="hljs-title">FlushAsync</span>()
<a id="L3406"></a><span class="ln">3406</span>      }
<a id="L3407"></a><span class="ln">3407</span>  
<a id="L3408"></a><span class="ln">3408</span>      <span class="hljs-keyword">try</span>
<a id="L3409"></a><span class="ln">3409</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushJson ()
<a id="L3410"></a><span class="ln">3410</span>        <span class="hljs-comment">// Legacy TUI JSON stream (deprecated client, AGENTS.md) — not a Phase 0</span>
<a id="L3411"></a><span class="ln">3411</span>        <span class="hljs-comment">// target (roast-6 item 1 scopes the Datastar dashboard&#39;s push agent</span>
<a id="L3412"></a><span class="ln">3412</span>        <span class="hljs-comment">// and its fixed-delay/polling deletion). Kept minimally in sync with</span>
<a id="L3413"></a><span class="ln">3413</span>        <span class="hljs-comment">// `DashboardInfra.StateChanged` becoming non-optional.</span>
<a id="L3414"></a><span class="ln">3414</span>        <span class="hljs-keyword">let</span> tcs <span class="hljs-symbol">=</span> <span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">TaskCompletionSource</span>()
<a id="L3415"></a><span class="ln">3415</span>        <span class="hljs-keyword">use</span> _ct <span class="hljs-symbol">=</span> ctx.<span class="hljs-title">RequestAborted</span>.<span class="hljs-title">Register</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> tcs.<span class="hljs-title">TrySetResult</span>() <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L3416"></a><span class="ln">3416</span>        <span class="hljs-comment">// Serialize SSE writes via MailboxProcessor — matches Datastar handler pattern.</span>
<a id="L3417"></a><span class="ln">3417</span>        <span class="hljs-comment">// Coalesces rapid state changes: drain queued, throttle 100ms, drain again, push once.</span>
<a id="L3418"></a><span class="ln">3418</span>        <span class="hljs-comment">// Heartbeat: when idle &gt;15s, sends `: keepalive\n\n` SSE comment.</span>
<a id="L3419"></a><span class="ln">3419</span>        <span class="hljs-keyword">let</span> pushAgent <span class="hljs-symbol">=</span> <span class="hljs-title">MailboxProcessor</span>.<span class="hljs-title">Start</span>((<span class="hljs-keyword">fun</span> inbox <span class="hljs-symbol">-&gt;</span>
<a id="L3420"></a><span class="ln">3420</span>          <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> loop () <span class="hljs-symbol">=</span> async {
<a id="L3421"></a><span class="ln">3421</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> msg <span class="hljs-symbol">=</span> inbox.<span class="hljs-title">TryReceive</span>(int <span class="hljs-title">Timeouts</span>.legacyStateStreamKeepAlive.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L3422"></a><span class="ln">3422</span>            <span class="hljs-keyword">match</span> msg <span class="hljs-keyword">with</span>
<a id="L3423"></a><span class="ln">3423</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3424"></a><span class="ln">3424</span>              <span class="hljs-keyword">try</span>
<a id="L3425"></a><span class="ln">3425</span>                <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span>(<span class="hljs-string">&quot;: keepalive\n\n&quot;</span>)
<a id="L3426"></a><span class="ln">3426</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Body</span>.<span class="hljs-title">AsyncWrite</span>(bytes, <span class="hljs-number">0</span>, bytes.<span class="hljs-title">Length</span>)
<a id="L3427"></a><span class="ln">3427</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Body</span>.<span class="hljs-title">FlushAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L3428"></a><span class="ln">3428</span>              <span class="hljs-keyword">with</span>
<a id="L3429"></a><span class="ln">3429</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3430"></a><span class="ln">3430</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3431"></a><span class="ln">3431</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3432"></a><span class="ln">3432</span>              <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop ()
<a id="L3433"></a><span class="ln">3433</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L3434"></a><span class="ln">3434</span>              <span class="hljs-keyword">while</span> inbox.<span class="hljs-title">CurrentQueueLength</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">do</span>
<a id="L3435"></a><span class="ln">3435</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> inbox.<span class="hljs-title">Receive</span>()
<a id="L3436"></a><span class="ln">3436</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Async</span>.<span class="hljs-title">Sleep</span> (int <span class="hljs-title">Timeouts</span>.legacyStateStreamCoalesce.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L3437"></a><span class="ln">3437</span>              <span class="hljs-keyword">while</span> inbox.<span class="hljs-title">CurrentQueueLength</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">do</span>
<a id="L3438"></a><span class="ln">3438</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> inbox.<span class="hljs-title">Receive</span>()
<a id="L3439"></a><span class="ln">3439</span>              <span class="hljs-keyword">try</span>
<a id="L3440"></a><span class="ln">3440</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> pushJson () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L3441"></a><span class="ln">3441</span>              <span class="hljs-keyword">with</span>
<a id="L3442"></a><span class="ln">3442</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3443"></a><span class="ln">3443</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3444"></a><span class="ln">3444</span>              <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ArgumentOutOfRangeException</span> <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3445"></a><span class="ln">3445</span>              <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.debug <span class="hljs-string">&quot;[dashboard] Push error: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L3446"></a><span class="ln">3446</span>              <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop ()
<a id="L3447"></a><span class="ln">3447</span>          }
<a id="L3448"></a><span class="ln">3448</span>          loop ()), ctx.<span class="hljs-title">RequestAborted</span>)
<a id="L3449"></a><span class="ln">3449</span>        <span class="hljs-keyword">use</span> _sub <span class="hljs-symbol">=</span> infra.<span class="hljs-title">StateChanged</span>.<span class="hljs-title">Subscribe</span>(<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3450"></a><span class="ln">3450</span>          <span class="hljs-keyword">try</span> pushAgent.<span class="hljs-title">Post</span>(())
<a id="L3451"></a><span class="ln">3451</span>          <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L3452"></a><span class="ln">3452</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> tcs.<span class="hljs-title">Task</span>
<a id="L3453"></a><span class="ln">3453</span>      <span class="hljs-keyword">finally</span>
<a id="L3454"></a><span class="ln">3454</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Instrumentation</span>.sseConnectionsActive.<span class="hljs-title">Add</span>(<span class="hljs-symbol">-</span><span class="hljs-number">1L</span>)
<a id="L3455"></a><span class="ln">3455</span>        infra.<span class="hljs-title">ConnectionTracker</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Unregister</span>(clientId))
<a id="L3456"></a><span class="ln">3456</span>    }
<a id="L3457"></a><span class="ln">3457</span>  
<a id="L3458"></a><span class="ln">3458</span>  
<a id="L3459"></a><span class="ln">3459</span>  <span class="hljs-comment">/// The TUI stream, with an explicit `?sessionId=` that is not a session id</span>
<a id="L3460"></a><span class="ln">3460</span>  <span class="hljs-comment">/// refused as a 400 before the stream opens (it used to be read as a random id,</span>
<a id="L3461"></a><span class="ln">3461</span>  <span class="hljs-comment">/// so the client got a stream of an empty session).</span>
<a id="L3462"></a><span class="ln">3462</span>  <span class="hljs-keyword">let</span> createApiStateHandler
<a id="L3463"></a><span class="ln">3463</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L3464"></a><span class="ln">3464</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L3465"></a><span class="ln">3465</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3466"></a><span class="ln">3466</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span>
<a id="L3467"></a><span class="ln">3467</span>      <span class="hljs-keyword">let</span> explicitSid <span class="hljs-symbol">=</span>
<a id="L3468"></a><span class="ln">3468</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span>(<span class="hljs-string">&quot;sessionId&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L3469"></a><span class="ln">3469</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> v.[<span class="hljs-number">0</span>]
<a id="L3470"></a><span class="ln">3470</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3471"></a><span class="ln">3471</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> explicitSid <span class="hljs-keyword">with</span>
<a id="L3472"></a><span class="ln">3472</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> createApiStateStream q infra ctx
<a id="L3473"></a><span class="ln">3473</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3474"></a><span class="ln">3474</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">SessionIdRoute</span>.parse explicitSid <span class="hljs-keyword">with</span>
<a id="L3475"></a><span class="ln">3475</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> createApiStateStream q infra ctx
<a id="L3476"></a><span class="ln">3476</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> malformed <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionIdRoute</span>.refuse { malformed <span class="hljs-keyword">with</span> <span class="hljs-title">Field</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sessionId&quot;</span> } ctx
<a id="L3477"></a><span class="ln">3477</span>  
<a id="L3478"></a><span class="ln">3478</span>  <span class="hljs-comment">/// POST /api/dispatch — accept EditorAction JSON and dispatch to Elm runtime.</span>
<a id="L3479"></a><span class="ln">3479</span>  <span class="hljs-keyword">let</span> createApiDispatchHandler
<a id="L3480"></a><span class="ln">3480</span>    (dispatch<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span> <span class="hljs-symbol">-&gt;</span> unit)
<a id="L3481"></a><span class="ln">3481</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3482"></a><span class="ln">3482</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3483"></a><span class="ln">3483</span>      <span class="hljs-comment">// W5: 1 MB body cap — /api/dispatch was the last POST endpoint without a size limit.</span>
<a id="L3484"></a><span class="ln">3484</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> checkBodySize ctx
<a id="L3485"></a><span class="ln">3485</span>      <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Body</span>)
<a id="L3486"></a><span class="ln">3486</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> reader.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L3487"></a><span class="ln">3487</span>      <span class="hljs-keyword">try</span>
<a id="L3488"></a><span class="ln">3488</span>        <span class="hljs-comment">// The body is a flat object of strings: `action`, and `value` when the action carries one</span>
<a id="L3489"></a><span class="ln">3489</span>        <span class="hljs-comment">// (`DaemonClient.dispatchAction` leaves it out otherwise). Read as a map, so a missing</span>
<a id="L3490"></a><span class="ln">3490</span>        <span class="hljs-comment">// `value` is simply absent.</span>
<a id="L3491"></a><span class="ln">3491</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Json</span>.deserialize<span class="hljs-symbol">&lt;</span><span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-title">Json</span>.standard body <span class="hljs-keyword">with</span>
<a id="L3492"></a><span class="ln">3492</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span>
<a id="L3493"></a><span class="ln">3493</span>          <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[dashboard] /api/dispatch body is not a dispatch request: %s&quot;</span> (<span class="hljs-title">JsonError</span>.describe error)
<a id="L3494"></a><span class="ln">3494</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3495"></a><span class="ln">3495</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Request failed&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L3496"></a><span class="ln">3496</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> fields <span class="hljs-symbol">-&gt;</span>
<a id="L3497"></a><span class="ln">3497</span>          <span class="hljs-keyword">match</span> fields.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;action&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3498"></a><span class="ln">3498</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L3499"></a><span class="ln">3499</span>            ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3500"></a><span class="ln">3500</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Missing action&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L3501"></a><span class="ln">3501</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, actionName <span class="hljs-symbol">-&gt;</span>
<a id="L3502"></a><span class="ln">3502</span>            <span class="hljs-keyword">let</span> value <span class="hljs-symbol">=</span>
<a id="L3503"></a><span class="ln">3503</span>              <span class="hljs-keyword">match</span> fields.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;value&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3504"></a><span class="ln">3504</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (isNull v) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> v
<a id="L3505"></a><span class="ln">3505</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L3506"></a><span class="ln">3506</span>            <span class="hljs-keyword">let</span> editorAction <span class="hljs-symbol">=</span> parseEditorAction actionName value
<a id="L3507"></a><span class="ln">3507</span>            <span class="hljs-keyword">let</span> appMsg <span class="hljs-symbol">=</span> parseAppMsg actionName editorAction
<a id="L3508"></a><span class="ln">3508</span>            <span class="hljs-keyword">match</span> appMsg <span class="hljs-keyword">with</span>
<a id="L3509"></a><span class="ln">3509</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L3510"></a><span class="ln">3510</span>              dispatch msg
<a id="L3511"></a><span class="ln">3511</span>              ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">200</span>
<a id="L3512"></a><span class="ln">3512</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> ok <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">|</span>})
<a id="L3513"></a><span class="ln">3513</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3514"></a><span class="ln">3514</span>              ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3515"></a><span class="ln">3515</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Unknown action: %s&quot;</span> actionName <span class="hljs-symbol">|</span>})
<a id="L3516"></a><span class="ln">3516</span>      <span class="hljs-keyword">with</span>
<a id="L3517"></a><span class="ln">3517</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()  <span class="hljs-comment">// 413 already written</span>
<a id="L3518"></a><span class="ln">3518</span>      <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L3519"></a><span class="ln">3519</span>        <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[dashboard] /api/dispatch failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L3520"></a><span class="ln">3520</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3521"></a><span class="ln">3521</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Request failed&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L3522"></a><span class="ln">3522</span>    }
<a id="L3523"></a><span class="ln">3523</span>  
<a id="L3524"></a><span class="ln">3524</span>  <span class="hljs-comment">/// Live-testing toggle route: dispatch the change, then push so the panel shows the</span>
<a id="L3525"></a><span class="ln">3525</span>  <span class="hljs-comment">/// result. The button&#39;s in-flight indicator covers the round trip.</span>
<a id="L3526"></a><span class="ln">3526</span>  <span class="hljs-keyword">let</span> createLiveTestingToggleHandler
<a id="L3527"></a><span class="ln">3527</span>    (dispatch<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span> <span class="hljs-symbol">-&gt;</span> unit)
<a id="L3528"></a><span class="ln">3528</span>    (triggerStateChange<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit)
<a id="L3529"></a><span class="ln">3529</span>    (msg<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span>)
<a id="L3530"></a><span class="ln">3530</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3531"></a><span class="ln">3531</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3532"></a><span class="ln">3532</span>      dispatch msg
<a id="L3533"></a><span class="ln">3533</span>      triggerStateChange ()
<a id="L3534"></a><span class="ln">3534</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3535"></a><span class="ln">3535</span>    }
<a id="L3536"></a><span class="ln">3536</span>  
<a id="L3537"></a><span class="ln">3537</span>  <span class="hljs-comment">/// One control on the app-output pane: follow, pause, search or the stream filter.</span>
<a id="L3538"></a><span class="ln">3538</span>  <span class="hljs-comment">///</span>
<a id="L3539"></a><span class="ln">3539</span>  <span class="hljs-comment">/// WHY A POST AND NOT A CLIENT SIGNAL. `AppOutputPane.visible` is the decision and the renderer draws it,</span>
<a id="L3540"></a><span class="ln">3540</span>  <span class="hljs-comment">/// so the setting has to reach the buffer the decision reads. A signal would change what the browser shows</span>
<a id="L3541"></a><span class="ln">3541</span>  <span class="hljs-comment">/// while the server went on rendering something else, and the two would disagree the moment the SSE morph</span>
<a id="L3542"></a><span class="ln">3542</span>  <span class="hljs-comment">/// arrived. So the control writes the setting, then triggers a state change: the next render is the one</span>
<a id="L3543"></a><span class="ln">3543</span>  <span class="hljs-comment">/// that shows it, from one source.</span>
<a id="L3544"></a><span class="ln">3544</span>  <span class="hljs-comment">///</span>
<a id="L3545"></a><span class="ln">3545</span>  <span class="hljs-comment">/// The session comes from `Signals.ViewingSessionId`, read exactly as `set-theme` reads it, so a control</span>
<a id="L3546"></a><span class="ln">3546</span>  <span class="hljs-comment">/// always acts on the session this tab is looking at and never on a daemon global. With no viewing session</span>
<a id="L3547"></a><span class="ln">3547</span>  <span class="hljs-comment">/// there is nothing to act on, and the request is refused rather than silently doing nothing.</span>
<a id="L3548"></a><span class="ln">3548</span>  <span class="hljs-keyword">let</span> createAppOutputControlHandler
<a id="L3549"></a><span class="ln">3549</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L3550"></a><span class="ln">3550</span>    (triggerStateChange<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit)
<a id="L3551"></a><span class="ln">3551</span>    (apply<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">AppOutputPane</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">AppOutputPane</span>)
<a id="L3552"></a><span class="ln">3552</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3553"></a><span class="ln">3553</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3554"></a><span class="ln">3554</span>      <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3555"></a><span class="ln">3555</span>      <span class="hljs-keyword">let</span> viewingId <span class="hljs-symbol">=</span>
<a id="L3556"></a><span class="ln">3556</span>        <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L3557"></a><span class="ln">3557</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L3558"></a><span class="ln">3558</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3559"></a><span class="ln">3559</span>  
<a id="L3560"></a><span class="ln">3560</span>      <span class="hljs-keyword">let</span> value <span class="hljs-symbol">=</span>
<a id="L3561"></a><span class="ln">3561</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">ContainsKey</span> <span class="hljs-string">&quot;value&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3562"></a><span class="ln">3562</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.[<span class="hljs-string">&quot;value&quot;</span>].<span class="hljs-title">ToString</span>()
<a id="L3563"></a><span class="ln">3563</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3564"></a><span class="ln">3564</span>  
<a id="L3565"></a><span class="ln">3565</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> viewingId, <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate viewingId <span class="hljs-keyword">with</span>
<a id="L3566"></a><span class="ln">3566</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3567"></a><span class="ln">3567</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3568"></a><span class="ln">3568</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">Ok</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L3569"></a><span class="ln">3569</span>        q.<span class="hljs-title">SetAppOutput</span> sid (apply value)
<a id="L3570"></a><span class="ln">3570</span>        triggerStateChange ()
<a id="L3571"></a><span class="ln">3571</span>  
<a id="L3572"></a><span class="ln">3572</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3573"></a><span class="ln">3573</span>    }
<a id="L3574"></a><span class="ln">3574</span>  
<a id="L3575"></a><span class="ln">3575</span>  <span class="hljs-comment">/// Phase 2 item 16 of sagefs-multiagent-vision.md (&#167;6.5 &quot;the inspector&quot;) —</span>
<a id="L3576"></a><span class="ln">3576</span>  <span class="hljs-comment">/// `GET /dashboard/inspect/&lt;kind&gt;/&lt;id&gt;`. A standalone request/response page</span>
<a id="L3577"></a><span class="ln">3577</span>  <span class="hljs-comment">/// (never a fragment on the dashboard&#39;s SSE stream, see `CohortInspector`&#39;s</span>
<a id="L3578"></a><span class="ln">3578</span>  <span class="hljs-comment">/// module doc): fetches the same three read models `renderCohortLanesPanel`/</span>
<a id="L3579"></a><span class="ln">3579</span>  <span class="hljs-comment">/// `renderCohortTerritory` already read (`infra.ReadCohortFrame`,</span>
<a id="L3580"></a><span class="ln">3580</span>  <span class="hljs-comment">/// `infra.ReadCohortLedger`, `q.GetAllSessions`), then hands them to the</span>
<a id="L3581"></a><span class="ln">3581</span>  <span class="hljs-comment">/// pure `CohortInspector.inspectRaw` projection. An unrecognized kind or a</span>
<a id="L3582"></a><span class="ln">3582</span>  <span class="hljs-comment">/// missing id is a clean 404 page, never a 500.</span>
<a id="L3583"></a><span class="ln">3583</span>  <span class="hljs-keyword">let</span> createInspectHandler (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) (segments<span class="hljs-symbol">:</span> <span class="hljs-title">InspectSegments</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3584"></a><span class="ln">3584</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3585"></a><span class="ln">3585</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L3586"></a><span class="ln">3586</span>      <span class="hljs-keyword">let</span> frame <span class="hljs-symbol">=</span> infra.<span class="hljs-title">ReadCohortFrame</span> ()
<a id="L3587"></a><span class="ln">3587</span>      <span class="hljs-keyword">let</span> ledger <span class="hljs-symbol">=</span> infra.<span class="hljs-title">ReadCohortLedger</span> ()
<a id="L3588"></a><span class="ln">3588</span>      <span class="hljs-keyword">let</span> model <span class="hljs-symbol">=</span> inspectRaw segments frame ledger sessions
<a id="L3589"></a><span class="ln">3589</span>      <span class="hljs-keyword">match</span> model <span class="hljs-keyword">with</span>
<a id="L3590"></a><span class="ln">3590</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InspectorModel</span>.<span class="hljs-title">NotFound</span> _ <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">404</span>
<a id="L3591"></a><span class="ln">3591</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InspectorModel</span>.<span class="hljs-title">Found</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L3592"></a><span class="ln">3592</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> <span class="hljs-title">FalcoResponse</span>.ofHtml (renderInspectorPage model) ctx
<a id="L3593"></a><span class="ln">3593</span>    }
<a id="L3594"></a><span class="ln">3594</span>  
<a id="L3595"></a><span class="ln">3595</span>  <span class="hljs-comment">/// `GET /dashboard/inspect` — the inspector&#39;s entity search (&#167;6.5&#39;s &quot;`/`</span>
<a id="L3596"></a><span class="ln">3596</span>  <span class="hljs-comment">/// opens an entity search&quot;). `?q=` is optional; an absent/blank query</span>
<a id="L3597"></a><span class="ln">3597</span>  <span class="hljs-comment">/// renders the search box with no results rather than the whole cohort.</span>
<a id="L3598"></a><span class="ln">3598</span>  <span class="hljs-keyword">let</span> createInspectSearchHandler (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3599"></a><span class="ln">3599</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3600"></a><span class="ln">3600</span>      <span class="hljs-keyword">let</span> query <span class="hljs-symbol">=</span>
<a id="L3601"></a><span class="ln">3601</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;q&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3602"></a><span class="ln">3602</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-symbol">-&gt;</span> v.<span class="hljs-title">ToString</span>()
<a id="L3603"></a><span class="ln">3603</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3604"></a><span class="ln">3604</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L3605"></a><span class="ln">3605</span>      <span class="hljs-keyword">let</span> frame <span class="hljs-symbol">=</span> infra.<span class="hljs-title">ReadCohortFrame</span> ()
<a id="L3606"></a><span class="ln">3606</span>      <span class="hljs-keyword">let</span> ledger <span class="hljs-symbol">=</span> infra.<span class="hljs-title">ReadCohortLedger</span> ()
<a id="L3607"></a><span class="ln">3607</span>      <span class="hljs-keyword">let</span> results <span class="hljs-symbol">=</span> search query frame ledger sessions
<a id="L3608"></a><span class="ln">3608</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> <span class="hljs-title">FalcoResponse</span>.ofHtml (renderSearchPage query results) ctx
<a id="L3609"></a><span class="ln">3609</span>    }
<a id="L3610"></a><span class="ln">3610</span>  
<a id="L3611"></a><span class="ln">3611</span>  <span class="hljs-comment">/// The time-scrubber&#39;s POST (&#167;6.5, Phase 2 item 16): move THIS tab&#39;s cohort</span>
<a id="L3612"></a><span class="ln">3612</span>  <span class="hljs-comment">/// view to a past ledger seq, or back to live. Per-connection, the same</span>
<a id="L3613"></a><span class="ln">3613</span>  <span class="hljs-comment">/// signal-driven retarget `retargetStream`/`RetargetView` use for session</span>
<a id="L3614"></a><span class="ln">3614</span>  <span class="hljs-comment">/// selection — posts `SetCohortViewingSeq` onto the client&#39;s OWN SSE</span>
<a id="L3615"></a><span class="ln">3615</span>  <span class="hljs-comment">/// channel (`infra.ConnectionChannels`), so scrubbing one tab can only ever</span>
<a id="L3616"></a><span class="ln">3616</span>  <span class="hljs-comment">/// reach that tab&#39;s `currentCohortViewingSeq` (see</span>
<a id="L3617"></a><span class="ln">3617</span>  <span class="hljs-comment">/// `DashboardStreamCommand.SetCohortViewingSeq`&#39;s doc comment). The actual</span>
<a id="L3618"></a><span class="ln">3618</span>  <span class="hljs-comment">/// re-render happens on the persistent stream connection (the mailbox</span>
<a id="L3619"></a><span class="ln">3619</span>  <span class="hljs-comment">/// loop&#39;s `SetCohortViewingSeq` arm), not on this POST&#39;s own response —</span>
<a id="L3620"></a><span class="ln">3620</span>  <span class="hljs-comment">/// same division of labor as every other retarget handler in this file.</span>
<a id="L3621"></a><span class="ln">3621</span>  <span class="hljs-keyword">let</span> createCohortScrubHandler (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3622"></a><span class="ln">3622</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3623"></a><span class="ln">3623</span>      <span class="hljs-keyword">try</span>
<a id="L3624"></a><span class="ln">3624</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3625"></a><span class="ln">3625</span>        <span class="hljs-keyword">let</span> channelClientId <span class="hljs-symbol">=</span> clientIdFromSignals doc
<a id="L3626"></a><span class="ln">3626</span>        <span class="hljs-keyword">let</span> raw <span class="hljs-symbol">=</span> getSignalString doc <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortViewingSeq</span> <span class="hljs-string">&quot;cohort-viewing-seq&quot;</span>
<a id="L3627"></a><span class="ln">3627</span>        <span class="hljs-keyword">let</span> seqOpt <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortScrubber</span>.tryParseSeq raw
<a id="L3628"></a><span class="ln">3628</span>        <span class="hljs-keyword">match</span> channelClientId <span class="hljs-keyword">with</span>
<a id="L3629"></a><span class="ln">3629</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3630"></a><span class="ln">3630</span>        <span class="hljs-symbol">|</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L3631"></a><span class="ln">3631</span>          <span class="hljs-keyword">match</span> infra.<span class="hljs-title">ConnectionChannels</span>.<span class="hljs-title">TryGetValue</span> id <span class="hljs-keyword">with</span>
<a id="L3632"></a><span class="ln">3632</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, ch <span class="hljs-symbol">-&gt;</span>
<a id="L3633"></a><span class="ln">3633</span>            <span class="hljs-keyword">try</span> ch.<span class="hljs-title">Post</span>(<span class="hljs-title">DashboardStreamCommand</span>.<span class="hljs-title">SetCohortViewingSeq</span> seqOpt)
<a id="L3634"></a><span class="ln">3634</span>            <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3635"></a><span class="ln">3635</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L3636"></a><span class="ln">3636</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3637"></a><span class="ln">3637</span>      <span class="hljs-keyword">with</span>
<a id="L3638"></a><span class="ln">3638</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3639"></a><span class="ln">3639</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3640"></a><span class="ln">3640</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3641"></a><span class="ln">3641</span>    }
<a id="L3642"></a><span class="ln">3642</span>  
<a id="L3643"></a><span class="ln">3643</span>  <span class="hljs-comment">/// What a request&#39;s `Sec-Fetch-Site` header says, as a closed set. A browser sets it on every request and a page&#39;s script</span>
<a id="L3644"></a><span class="ln">3644</span>  <span class="hljs-comment">/// cannot change it; a shell sends none unless its caller writes one. An extra check on the Seat route and never proof:</span>
<a id="L3645"></a><span class="ln">3645</span>  <span class="hljs-comment">/// any process can send `same-origin`, so the route&#39;s proof is the one-use ticket (`SeatNonces`).</span>
<a id="L3646"></a><span class="ln">3646</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L3647"></a><span class="ln">3647</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FetchSite</span> <span class="hljs-symbol">=</span>
<a id="L3648"></a><span class="ln">3648</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SameOrigin</span>
<a id="L3649"></a><span class="ln">3649</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SameSite</span>
<a id="L3650"></a><span class="ln">3650</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CrossSite</span>
<a id="L3651"></a><span class="ln">3651</span>    <span class="hljs-comment">/// A navigation the person made themselves (typing the address, a bookmark).</span>
<a id="L3652"></a><span class="ln">3652</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UserInitiated</span>
<a id="L3653"></a><span class="ln">3653</span>    <span class="hljs-comment">/// A value the header may not have.</span>
<a id="L3654"></a><span class="ln">3654</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unrecognized</span> <span class="hljs-keyword">of</span> value<span class="hljs-symbol">:</span> string
<a id="L3655"></a><span class="ln">3655</span>    <span class="hljs-comment">/// The header was not sent.</span>
<a id="L3656"></a><span class="ln">3656</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotSent</span>
<a id="L3657"></a><span class="ln">3657</span>  
<a id="L3658"></a><span class="ln">3658</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">FetchSite</span> <span class="hljs-symbol">=</span>
<a id="L3659"></a><span class="ln">3659</span>    <span class="hljs-keyword">let</span> ofHeader (value<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">FetchSite</span> <span class="hljs-symbol">=</span>
<a id="L3660"></a><span class="ln">3660</span>      <span class="hljs-keyword">match</span> value <span class="hljs-keyword">with</span>
<a id="L3661"></a><span class="ln">3661</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">NotSent</span>
<a id="L3662"></a><span class="ln">3662</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;same-origin&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameOrigin</span>
<a id="L3663"></a><span class="ln">3663</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;same-site&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameSite</span>
<a id="L3664"></a><span class="ln">3664</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;cross-site&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">CrossSite</span>
<a id="L3665"></a><span class="ln">3665</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;none&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">UserInitiated</span>
<a id="L3666"></a><span class="ln">3666</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">Unrecognized</span> other
<a id="L3667"></a><span class="ln">3667</span>  
<a id="L3668"></a><span class="ln">3668</span>  <span class="hljs-comment">/// Why the dashboard&#39;s Seat route did nothing.</span>
<a id="L3669"></a><span class="ln">3669</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L3670"></a><span class="ln">3670</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SeatRequestRefusal</span> <span class="hljs-symbol">=</span>
<a id="L3671"></a><span class="ln">3671</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoMemberNamed</span>
<a id="L3672"></a><span class="ln">3672</span>    <span class="hljs-comment">/// A replacement named no holder.</span>
<a id="L3673"></a><span class="ln">3673</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoHolderNamed</span>
<a id="L3674"></a><span class="ln">3674</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotFromABrowser</span>
<a id="L3675"></a><span class="ln">3675</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ticket</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SeatNonces</span>.<span class="hljs-title">NonceRefusal</span>
<a id="L3676"></a><span class="ln">3676</span>  
<a id="L3677"></a><span class="ln">3677</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SeatRequestRefusal</span> <span class="hljs-symbol">=</span>
<a id="L3678"></a><span class="ln">3678</span>    <span class="hljs-comment">/// The sentence the page shows. Says that nothing was done and what to do instead.</span>
<a id="L3679"></a><span class="ln">3679</span>    <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">SeatRequestRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3680"></a><span class="ln">3680</span>      <span class="hljs-keyword">let</span> tail <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Reload the page and click Seat again, or run &#39;sagefs cohort seat&#39; from a shell.&quot;</span>
<a id="L3681"></a><span class="ln">3681</span>      <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L3682"></a><span class="ln">3682</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NoMemberNamed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Nothing was done: no member was named.&quot;</span>
<a id="L3683"></a><span class="ln">3683</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NoHolderNamed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Nothing was done: no holder was named, so there is nobody to replace.&quot;</span>
<a id="L3684"></a><span class="ln">3684</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NotFromABrowser</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3685"></a><span class="ln">3685</span>        sprintf <span class="hljs-string">&quot;Nothing was done: the conductor seat is filled by clicking Seat on this page. %s&quot;</span> tail
<a id="L3686"></a><span class="ln">3686</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">Ticket</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L3687"></a><span class="ln">3687</span>        sprintf <span class="hljs-string">&quot;Nothing was done: %s %s&quot;</span> (<span class="hljs-title">SeatNonces</span>.<span class="hljs-title">NonceRefusal</span>.describe why) tail
<a id="L3688"></a><span class="ln">3688</span>  
<a id="L3689"></a><span class="ln">3689</span>  <span class="hljs-comment">/// What the Seat route lets through: a member named, the browser&#39;s header (an extra check), and a ticket this daemon issued for</span>
<a id="L3690"></a><span class="ln">3690</span>  <span class="hljs-comment">/// that member&#39;s button, unused and unexpired. The ticket is spent by the presenting, right or wrong. The header alone is</span>
<a id="L3691"></a><span class="ln">3691</span>  <span class="hljs-comment">/// never enough.</span>
<a id="L3692"></a><span class="ln">3692</span>  <span class="hljs-keyword">let</span> seatRequestVerdict
<a id="L3693"></a><span class="ln">3693</span>    (tickets<span class="hljs-symbol">:</span> <span class="hljs-title">SeatNonces</span>.<span class="hljs-title">Store</span>)
<a id="L3694"></a><span class="ln">3694</span>    (site<span class="hljs-symbol">:</span> <span class="hljs-title">FetchSite</span>)
<a id="L3695"></a><span class="ln">3695</span>    (memberName<span class="hljs-symbol">:</span> string)
<a id="L3696"></a><span class="ln">3696</span>    (nonce<span class="hljs-symbol">:</span> string)
<a id="L3697"></a><span class="ln">3697</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">SeatRequestRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L3698"></a><span class="ln">3698</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> memberName, site <span class="hljs-keyword">with</span>
<a id="L3699"></a><span class="ln">3699</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NoMemberNamed</span>
<a id="L3700"></a><span class="ln">3700</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameOrigin</span> <span class="hljs-symbol">-&gt;</span> tickets.<span class="hljs-title">Redeem</span>(nonce, memberName) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">Ticket</span>
<a id="L3701"></a><span class="ln">3701</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameSite</span>
<a id="L3702"></a><span class="ln">3702</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">CrossSite</span>
<a id="L3703"></a><span class="ln">3703</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">UserInitiated</span>
<a id="L3704"></a><span class="ln">3704</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">Unrecognized</span> _
<a id="L3705"></a><span class="ln">3705</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">NotSent</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NotFromABrowser</span>
<a id="L3706"></a><span class="ln">3706</span>  
<a id="L3707"></a><span class="ln">3707</span>  <span class="hljs-comment">/// What the Seat route lets through for a REPLACEMENT: a member and a holder named, the browser&#39;s header, and a ticket this</span>
<a id="L3708"></a><span class="ln">3708</span>  <span class="hljs-comment">/// daemon issued for that pair&#39;s Replace button, unused and unexpired. A ticket for another pair, or for a Seat button, is</span>
<a id="L3709"></a><span class="ln">3709</span>  <span class="hljs-comment">/// refused.</span>
<a id="L3710"></a><span class="ln">3710</span>  <span class="hljs-keyword">let</span> replaceRequestVerdict
<a id="L3711"></a><span class="ln">3711</span>    (tickets<span class="hljs-symbol">:</span> <span class="hljs-title">SeatNonces</span>.<span class="hljs-title">Store</span>)
<a id="L3712"></a><span class="ln">3712</span>    (site<span class="hljs-symbol">:</span> <span class="hljs-title">FetchSite</span>)
<a id="L3713"></a><span class="ln">3713</span>    (pair<span class="hljs-symbol">:</span> <span class="hljs-title">SeatNonces</span>.<span class="hljs-title">ReplacePair</span>)
<a id="L3714"></a><span class="ln">3714</span>    (nonce<span class="hljs-symbol">:</span> string)
<a id="L3715"></a><span class="ln">3715</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">SeatRequestRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L3716"></a><span class="ln">3716</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> pair.<span class="hljs-title">TargetName</span>, <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> pair.<span class="hljs-title">HolderName</span> <span class="hljs-keyword">with</span>
<a id="L3717"></a><span class="ln">3717</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NoMemberNamed</span>
<a id="L3718"></a><span class="ln">3718</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">SeatRequestRefusal</span>.<span class="hljs-title">NoHolderNamed</span>
<a id="L3719"></a><span class="ln">3719</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> seatRequestVerdict tickets site (<span class="hljs-title">SeatNonces</span>.replaceSubject pair) nonce
<a id="L3720"></a><span class="ln">3720</span>  
<a id="L3721"></a><span class="ln">3721</span>  <span class="hljs-comment">/// `POST /dashboard/cohort/seat?member=&lt;id&gt;&amp;nonce=&lt;ticket&gt;`: the cohort panel&#39;s Seat button. Runs for a request that passes</span>
<a id="L3722"></a><span class="ln">3722</span>  <span class="hljs-comment">/// `seatRequestVerdict`: the ticket the page was rendered with, spent once. The origin guard in front of every route already</span>
<a id="L3723"></a><span class="ln">3723</span>  <span class="hljs-comment">/// refuses another site, and the click that sent the request asked the person first. A process that can read the dashboard can</span>
<a id="L3724"></a><span class="ln">3724</span>  <span class="hljs-comment">/// read a ticket out of it, so this route is no stronger than the dashboard&#39;s other open routes; what it refuses is a blind,</span>
<a id="L3725"></a><span class="ln">3725</span>  <span class="hljs-comment">/// replayed or stale request. What happened, and why not when it did not, is said on the page.</span>
<a id="L3726"></a><span class="ln">3726</span>  <span class="hljs-comment">/// The Panels menu&#39;s route: one edit of the saved panel layouts (`?e=&lt;workflow&gt;/&lt;edit&gt;`, `BookEdit.token`). The edit is decided by</span>
<a id="L3727"></a><span class="ln">3727</span>  <span class="hljs-comment">/// `LayoutBook.writesFor` against the file as it is now, saved through the settings layer store, and then every open page is pushed,</span>
<a id="L3728"></a><span class="ln">3728</span>  <span class="hljs-comment">/// so each one draws the new layout in the same morph that carries everything else. The route draws nothing of its own. A request</span>
<a id="L3729"></a><span class="ln">3729</span>  <span class="hljs-comment">/// that is not an edit, or a save that fails, is said to the person who clicked.</span>
<a id="L3730"></a><span class="ln">3730</span>  <span class="hljs-keyword">let</span> createPaneLayoutEditHandler (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3731"></a><span class="ln">3731</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3732"></a><span class="ln">3732</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3733"></a><span class="ln">3733</span>      <span class="hljs-keyword">let</span> text <span class="hljs-symbol">=</span>
<a id="L3734"></a><span class="ln">3734</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;e&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3735"></a><span class="ln">3735</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, values <span class="hljs-keyword">when</span> values.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> string values.[<span class="hljs-number">0</span>]
<a id="L3736"></a><span class="ln">3736</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3737"></a><span class="ln">3737</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">BookEdit</span>.parse text <span class="hljs-keyword">with</span>
<a id="L3738"></a><span class="ln">3738</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L3739"></a><span class="ln">3739</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span>(sprintf <span class="hljs-string">&quot;Panels: %s.&quot;</span> (<span class="hljs-title">LayoutRefusal</span>.describe refusal)))
<a id="L3740"></a><span class="ln">3740</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> edit <span class="hljs-symbol">-&gt;</span>
<a id="L3741"></a><span class="ln">3741</span>        <span class="hljs-keyword">match</span> paneLayouts.<span class="hljs-title">Value</span>.<span class="hljs-title">Edit</span> edit <span class="hljs-keyword">with</span>
<a id="L3742"></a><span class="ln">3742</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> infra.<span class="hljs-title">TriggerStateChange</span>()
<a id="L3743"></a><span class="ln">3743</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L3744"></a><span class="ln">3744</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span>(sprintf <span class="hljs-string">&quot;The panel layout could not be saved: %s&quot;</span> (<span class="hljs-title">ConfigError</span>.describe why)))
<a id="L3745"></a><span class="ln">3745</span>    }
<a id="L3746"></a><span class="ln">3746</span>  
<a id="L3747"></a><span class="ln">3747</span>  <span class="hljs-keyword">let</span> createCohortSeatHandler (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HttpHandler</span> <span class="hljs-symbol">=</span>
<a id="L3748"></a><span class="ln">3748</span>    <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3749"></a><span class="ln">3749</span>      <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3750"></a><span class="ln">3750</span>      <span class="hljs-keyword">let</span> secFetchSite <span class="hljs-symbol">=</span>
<a id="L3751"></a><span class="ln">3751</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Headers</span>.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;Sec-Fetch-Site&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3752"></a><span class="ln">3752</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, values <span class="hljs-keyword">when</span> values.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(string values.[<span class="hljs-number">0</span>])
<a id="L3753"></a><span class="ln">3753</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L3754"></a><span class="ln">3754</span>      <span class="hljs-keyword">let</span> queryValue (key<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L3755"></a><span class="ln">3755</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span> key <span class="hljs-keyword">with</span>
<a id="L3756"></a><span class="ln">3756</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, values <span class="hljs-keyword">when</span> values.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> (string values.[<span class="hljs-number">0</span>]).<span class="hljs-title">Trim</span>()
<a id="L3757"></a><span class="ln">3757</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3758"></a><span class="ln">3758</span>      <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> queryValue <span class="hljs-string">&quot;member&quot;</span>
<a id="L3759"></a><span class="ln">3759</span>      <span class="hljs-keyword">let</span> site <span class="hljs-symbol">=</span> <span class="hljs-title">FetchSite</span>.ofHeader secFetchSite
<a id="L3760"></a><span class="ln">3760</span>      <span class="hljs-comment">// `replace=&lt;holder&gt;` makes the click a REPLACEMENT: its ticket was issued for the pair, and the seat must still be</span>
<a id="L3761"></a><span class="ln">3761</span>      <span class="hljs-comment">// that holder&#39;s when the command commits. Without it the click fills an empty seat.</span>
<a id="L3762"></a><span class="ln">3762</span>      <span class="hljs-keyword">let</span> verdict, act <span class="hljs-symbol">=</span>
<a id="L3763"></a><span class="ln">3763</span>        <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">ContainsKey</span> <span class="hljs-string">&quot;replace&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3764"></a><span class="ln">3764</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3765"></a><span class="ln">3765</span>          <span class="hljs-keyword">let</span> pair <span class="hljs-symbol">:</span> <span class="hljs-title">SeatNonces</span>.<span class="hljs-title">ReplacePair</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">HolderName</span> <span class="hljs-symbol">=</span> queryValue <span class="hljs-string">&quot;replace&quot;</span>; <span class="hljs-title">TargetName</span> <span class="hljs-symbol">=</span> name }
<a id="L3766"></a><span class="ln">3766</span>          replaceRequestVerdict <span class="hljs-title">SeatNonces</span>.shared site pair (queryValue <span class="hljs-string">&quot;nonce&quot;</span>), (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> infra.<span class="hljs-title">ReplaceConductor</span> pair)
<a id="L3767"></a><span class="ln">3767</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> seatRequestVerdict <span class="hljs-title">SeatNonces</span>.shared site name (queryValue <span class="hljs-string">&quot;nonce&quot;</span>), (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> infra.<span class="hljs-title">SeatConductor</span> name)
<a id="L3768"></a><span class="ln">3768</span>      <span class="hljs-keyword">match</span> verdict <span class="hljs-keyword">with</span>
<a id="L3769"></a><span class="ln">3769</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span>(<span class="hljs-title">SeatRequestRefusal</span>.describe refusal))
<a id="L3770"></a><span class="ln">3770</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span>
<a id="L3771"></a><span class="ln">3771</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> outcome <span class="hljs-symbol">=</span> act ()
<a id="L3772"></a><span class="ln">3772</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span> <span class="hljs-title">Ok</span> text <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> text <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> text <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> text)
<a id="L3773"></a><span class="ln">3773</span>    }
<a id="L3774"></a><span class="ln">3774</span>  
<a id="L3775"></a><span class="ln">3775</span>  <span class="hljs-comment">/// Create all dashboard routes.</span>
<a id="L3776"></a><span class="ln">3776</span>  <span class="hljs-comment">/// The page `/dashboard` serves. The page&#39;s client id, and what it asked for</span>
<a id="L3777"></a><span class="ln">3777</span>  <span class="hljs-comment">/// (`?panels=friction`, the deliberate way into the friction panel the default</span>
<a id="L3778"></a><span class="ln">3778</span>  <span class="hljs-comment">/// layout leaves out), are settled ONCE, before anything that can throw. The</span>
<a id="L3779"></a><span class="ln">3779</span>  <span class="hljs-comment">/// stream that connects next reads that choice back under this id, so the</span>
<a id="L3780"></a><span class="ln">3780</span>  <span class="hljs-comment">/// fallback below has to be the same page with the same id: it used to mint a</span>
<a id="L3781"></a><span class="ln">3781</span>  <span class="hljs-comment">/// new one and record nothing, and a page that had asked for the panel lost it</span>
<a id="L3782"></a><span class="ln">3782</span>  <span class="hljs-comment">/// for good whenever a worker read threw while the snapshot was built.</span>
<a id="L3783"></a><span class="ln">3783</span>  <span class="hljs-comment">///</span>
<a id="L3784"></a><span class="ln">3784</span>  <span class="hljs-comment">/// The viewing session is chosen by the browser&#39;s `viewingSessionId` signal,</span>
<a id="L3785"></a><span class="ln">3785</span>  <span class="hljs-comment">/// which starts at a server-side default: the first LIVE session when any exist</span>
<a id="L3786"></a><span class="ln">3786</span>  <span class="hljs-comment">/// (never a Stopped/dead one), otherwise empty so the picker shows. There is NO</span>
<a id="L3787"></a><span class="ln">3787</span>  <span class="hljs-comment">/// session query parameter — the signal drives everything thereafter.</span>
<a id="L3788"></a><span class="ln">3788</span>  <span class="hljs-keyword">let</span> renderLanding (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>) (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>) (panelsQuery<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">XmlNode</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L3789"></a><span class="ln">3789</span>    task {
<a id="L3790"></a><span class="ln">3790</span>      <span class="hljs-keyword">let</span> clientId <span class="hljs-symbol">=</span> mintClientId ()
<a id="L3791"></a><span class="ln">3791</span>      frictionOptInByClient.<span class="hljs-title">Set</span>(clientId, <span class="hljs-title">PanelFacts</span>.frictionOptInOfQuery panelsQuery)
<a id="L3792"></a><span class="ln">3792</span>      <span class="hljs-comment">// No session in play: the FULL shell with the session picker in the main</span>
<a id="L3793"></a><span class="ln">3793</span>      <span class="hljs-comment">// area (never a bare picker page: the sidebar and chrome must stay visible</span>
<a id="L3794"></a><span class="ln">3794</span>      <span class="hljs-comment">// so the user can resume/create a session). The stream&#39;s no-session push</span>
<a id="L3795"></a><span class="ln">3795</span>      <span class="hljs-comment">// morphs the same state, so this page must contain #session-picker or</span>
<a id="L3796"></a><span class="ln">3796</span>      <span class="hljs-comment">// Datastar fails it with PatchElementsNoTargetsFound.</span>
<a id="L3797"></a><span class="ln">3797</span>      <span class="hljs-comment">//</span>
<a id="L3798"></a><span class="ln">3798</span>      <span class="hljs-comment">// `notice` is empty for a page that simply has no session and says why for one that fell back: the session list read or</span>
<a id="L3799"></a><span class="ln">3799</span>      <span class="hljs-comment">// the snapshot threw, so the page opened on the picker beside a sidebar that may list the very session it failed to show.</span>
<a id="L3800"></a><span class="ln">3800</span>      <span class="hljs-comment">// Every state of this page applies the cohort view the stream applies (`applyCohortViewing`, live, since a new page is</span>
<a id="L3801"></a><span class="ln">3801</span>      <span class="hljs-comment">// never scrubbed), so the first paint and the first push agree on the cohort panel.</span>
<a id="L3802"></a><span class="ln">3802</span>      <span class="hljs-keyword">let</span> noSessionPage (notice<span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span>) <span class="hljs-symbol">=</span>
<a id="L3803"></a><span class="ln">3803</span>        task {
<a id="L3804"></a><span class="ln">3804</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> snapRaw <span class="hljs-symbol">=</span> buildNoSessionSnapshot q infra
<a id="L3805"></a><span class="ln">3805</span>          <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">=</span> panelFactsFor q infra <span class="hljs-title">None</span> clientId
<a id="L3806"></a><span class="ln">3806</span>          <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">=</span>
<a id="L3807"></a><span class="ln">3807</span>            applyCohortViewing infra <span class="hljs-title">None</span> snapRaw
<a id="L3808"></a><span class="ln">3808</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PanelVisibility</span>.apply facts
<a id="L3809"></a><span class="ln">3809</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">DashboardNewSession</span>.apply clientId
<a id="L3810"></a><span class="ln">3810</span>          <span class="hljs-keyword">return</span>
<a id="L3811"></a><span class="ln">3811</span>            renderShellOf
<a id="L3812"></a><span class="ln">3812</span>              { <span class="hljs-title">ShellVersion</span> <span class="hljs-symbol">=</span> infra.<span class="hljs-title">Version</span>
<a id="L3813"></a><span class="ln">3813</span>                <span class="hljs-title">ShellClientId</span> <span class="hljs-symbol">=</span> clientId
<a id="L3814"></a><span class="ln">3814</span>                <span class="hljs-title">ShellInitialSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3815"></a><span class="ln">3815</span>                <span class="hljs-title">ShellDefaultWorkingDir</span> <span class="hljs-symbol">=</span> resolveDefaultWorkingDir ()
<a id="L3816"></a><span class="ln">3816</span>                <span class="hljs-title">ShellContent</span> <span class="hljs-symbol">=</span> renderMainContentIn (paneLayoutViewFor q <span class="hljs-title">None</span> facts) snap
<a id="L3817"></a><span class="ln">3817</span>                <span class="hljs-title">ShellNotice</span> <span class="hljs-symbol">=</span> notice }
<a id="L3818"></a><span class="ln">3818</span>        }
<a id="L3819"></a><span class="ln">3819</span>      <span class="hljs-keyword">try</span>
<a id="L3820"></a><span class="ln">3820</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L3821"></a><span class="ln">3821</span>        <span class="hljs-keyword">match</span> firstLiveSession sessions <span class="hljs-keyword">with</span>
<a id="L3822"></a><span class="ln">3822</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> firstId <span class="hljs-symbol">-&gt;</span>
<a id="L3823"></a><span class="ln">3823</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> built <span class="hljs-symbol">=</span>
<a id="L3824"></a><span class="ln">3824</span>            buildDashboardSnapshot
<a id="L3825"></a><span class="ln">3825</span>              { <span class="hljs-title">Queries</span> <span class="hljs-symbol">=</span> q
<a id="L3826"></a><span class="ln">3826</span>                <span class="hljs-title">Infra</span> <span class="hljs-symbol">=</span> infra
<a id="L3827"></a><span class="ln">3827</span>                <span class="hljs-title">CurrentSessionId</span> <span class="hljs-symbol">=</span> firstId
<a id="L3828"></a><span class="ln">3828</span>                <span class="hljs-title">LastSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.newId ()
<a id="L3829"></a><span class="ln">3829</span>                <span class="hljs-title">LastWorkingDir</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3830"></a><span class="ln">3830</span>                <span class="hljs-title">LastThemeName</span> <span class="hljs-symbol">=</span> defaultThemeName
<a id="L3831"></a><span class="ln">3831</span>                <span class="hljs-title">Answers</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerAnswers</span>.<span class="hljs-title">Fetch</span>
<a id="L3832"></a><span class="ln">3832</span>                <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> sessions
<a id="L3833"></a><span class="ln">3833</span>                <span class="hljs-title">FrictionOptIn</span> <span class="hljs-symbol">=</span> frictionOptInFor clientId
<a id="L3834"></a><span class="ln">3834</span>                <span class="hljs-title">Look</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PageState</span>.<span class="hljs-title">PageLook</span>.onAll }
<a id="L3835"></a><span class="ln">3835</span>          <span class="hljs-keyword">let</span> snapRaw, resolvedId <span class="hljs-symbol">=</span> built.<span class="hljs-title">Snapshot</span>, built.<span class="hljs-title">SessionId</span>
<a id="L3836"></a><span class="ln">3836</span>          <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">=</span> panelFactsFor q infra (<span class="hljs-title">Some</span> resolvedId) clientId
<a id="L3837"></a><span class="ln">3837</span>          <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">=</span>
<a id="L3838"></a><span class="ln">3838</span>            applyCohortViewing infra <span class="hljs-title">None</span> snapRaw
<a id="L3839"></a><span class="ln">3839</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PanelVisibility</span>.apply facts
<a id="L3840"></a><span class="ln">3840</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">DashboardNewSession</span>.apply clientId
<a id="L3841"></a><span class="ln">3841</span>          <span class="hljs-keyword">return</span> renderShell infra.<span class="hljs-title">Version</span> clientId (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value resolvedId) (resolveDefaultWorkingDir ()) (renderMainContentIn (paneLayoutViewFor q (<span class="hljs-title">Some</span> resolvedId) facts) snap)
<a id="L3842"></a><span class="ln">3842</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3843"></a><span class="ln">3843</span>          <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> noSessionPage (<span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&quot;</span>)
<a id="L3844"></a><span class="ln">3844</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L3845"></a><span class="ln">3845</span>        <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[dashboard] the landing page could not read the session and fell back to the picker: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L3846"></a><span class="ln">3846</span>        <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> noSessionPage (<span class="hljs-title">ActionResult</span>.render (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span>(<span class="hljs-title">LandingFailure</span>.sentence ex.<span class="hljs-title">Message</span>)))
<a id="L3847"></a><span class="ln">3847</span>    }
<a id="L3848"></a><span class="ln">3848</span>  
<a id="L3849"></a><span class="ln">3849</span>  <span class="hljs-keyword">let</span> createEndpoints
<a id="L3850"></a><span class="ln">3850</span>    (q<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardQueries</span>)
<a id="L3851"></a><span class="ln">3851</span>    (a<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardActions</span>)
<a id="L3852"></a><span class="ln">3852</span>    (infra<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardInfra</span>)
<a id="L3853"></a><span class="ln">3853</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">HttpEndpoint</span> list <span class="hljs-symbol">=</span>
<a id="L3854"></a><span class="ln">3854</span>    [
<a id="L3855"></a><span class="ln">3855</span>      <span class="hljs-comment">// The `&lt;link rel=&quot;icon&quot;&gt;` data URI in renderShell stops most browsers</span>
<a id="L3856"></a><span class="ln">3856</span>      <span class="hljs-comment">// from ever asking, but Chromium (and others) still probe /favicon.ico</span>
<a id="L3857"></a><span class="ln">3857</span>      <span class="hljs-comment">// unconditionally as a legacy fallback — the roast measured this exact</span>
<a id="L3858"></a><span class="ln">3858</span>      <span class="hljs-comment">// 404 console error on every page load in headless Chromium despite the</span>
<a id="L3859"></a><span class="ln">3859</span>      <span class="hljs-comment">// inline icon already being in place. Serve the SAME icon bytes here</span>
<a id="L3860"></a><span class="ln">3860</span>      <span class="hljs-comment">// so that fallback probe gets a real 200 instead of a console error.</span>
<a id="L3861"></a><span class="ln">3861</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/favicon.ico&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3862"></a><span class="ln">3862</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;image/svg+xml&quot;</span>
<a id="L3863"></a><span class="ln">3863</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Headers</span>.[<span class="hljs-string">&quot;Cache-Control&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Primitives</span>.<span class="hljs-title">StringValues</span> <span class="hljs-string">&quot;public, max-age=86400&quot;</span>
<a id="L3864"></a><span class="ln">3864</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(<span class="hljs-string">&quot;&quot;&quot;&lt;svg xmlns=&quot;http://www.w3.org/2000/svg&quot; viewBox=&quot;0 0 100 100&quot;&gt;&lt;text y=&quot;.85em&quot; font-size=&quot;90&quot; font-family=&quot;sans-serif&quot; fill=&quot;#7aa2f7&quot;&gt;λ&lt;/text&gt;&lt;/svg&gt;&quot;&quot;&quot;</span>)
<a id="L3865"></a><span class="ln">3865</span>      })
<a id="L3866"></a><span class="ln">3866</span>      <span class="hljs-comment">// Static CSS — served from embedded resource. No immutable caching so</span>
<a id="L3867"></a><span class="ln">3867</span>      <span class="hljs-comment">// dashboard.css changes propagate without requiring a browser hard-refresh.</span>
<a id="L3868"></a><span class="ln">3868</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/dashboard/dashboard.css&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3869"></a><span class="ln">3869</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;text/css; charset=utf-8&quot;</span>
<a id="L3870"></a><span class="ln">3870</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Headers</span>.[<span class="hljs-string">&quot;Cache-Control&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Primitives</span>.<span class="hljs-title">StringValues</span> <span class="hljs-string">&quot;no-cache, must-revalidate&quot;</span>
<a id="L3871"></a><span class="ln">3871</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(dashboardCss)
<a id="L3872"></a><span class="ln">3872</span>      })
<a id="L3873"></a><span class="ln">3873</span>      <span class="hljs-comment">// Pinned self-hosted Datastar bundle — see `datastarBundle`.</span>
<a id="L3874"></a><span class="ln">3874</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/dashboard/datastar.js&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3875"></a><span class="ln">3875</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;application/javascript; charset=utf-8&quot;</span>
<a id="L3876"></a><span class="ln">3876</span>        ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Headers</span>.[<span class="hljs-string">&quot;Cache-Control&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Primitives</span>.<span class="hljs-title">StringValues</span> <span class="hljs-string">&quot;no-cache, must-revalidate&quot;</span>
<a id="L3877"></a><span class="ln">3877</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsync</span>(datastarBundle)
<a id="L3878"></a><span class="ln">3878</span>      })
<a id="L3879"></a><span class="ln">3879</span>      <span class="hljs-comment">// Self-hosted JetBrains Mono + its OFL license — see `dashboardFonts`.</span>
<a id="L3880"></a><span class="ln">3880</span>      <span class="hljs-comment">// The bytes are frozen in the assembly, so they are cacheable forever.</span>
<a id="L3881"></a><span class="ln">3881</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span>
<a id="L3882"></a><span class="ln">3882</span>        dashboardFonts
<a id="L3883"></a><span class="ln">3883</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L3884"></a><span class="ln">3884</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (file, bytes) <span class="hljs-symbol">-&gt;</span>
<a id="L3885"></a><span class="ln">3885</span>          get (<span class="hljs-string">&quot;/dashboard/fonts/&quot;</span> <span class="hljs-symbol">+</span> file) (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3886"></a><span class="ln">3886</span>            ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">&lt;-</span>
<a id="L3887"></a><span class="ln">3887</span>              <span class="hljs-keyword">match</span> file.<span class="hljs-title">EndsWith</span>(<span class="hljs-string">&quot;.woff2&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">with</span>
<a id="L3888"></a><span class="ln">3888</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;font/woff2&quot;</span>
<a id="L3889"></a><span class="ln">3889</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;text/plain; charset=utf-8&quot;</span>
<a id="L3890"></a><span class="ln">3890</span>            ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Headers</span>.[<span class="hljs-string">&quot;Cache-Control&quot;</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Primitives</span>.<span class="hljs-title">StringValues</span> <span class="hljs-string">&quot;public, max-age=31536000, immutable&quot;</span>
<a id="L3891"></a><span class="ln">3891</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">Body</span>.<span class="hljs-title">WriteAsync</span>(bytes, <span class="hljs-number">0</span>, bytes.<span class="hljs-title">Length</span>)
<a id="L3892"></a><span class="ln">3892</span>          }))
<a id="L3893"></a><span class="ln">3893</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/dashboard&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3894"></a><span class="ln">3894</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> page <span class="hljs-symbol">=</span> renderLanding q infra (string ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.[<span class="hljs-title">PanelFacts</span>.panelsQueryKey])
<a id="L3895"></a><span class="ln">3895</span>        <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> <span class="hljs-title">FalcoResponse</span>.ofHtml page ctx
<a id="L3896"></a><span class="ln">3896</span>      })
<a id="L3897"></a><span class="ln">3897</span>      <span class="hljs-comment">// Stream endpoint for a specific page — the client id is a PATH segment</span>
<a id="L3898"></a><span class="ln">3898</span>      <span class="hljs-comment">// (no session query parameter): this both keys the per-connection channel</span>
<a id="L3899"></a><span class="ln">3899</span>      <span class="hljs-comment">// registry for signal-driven retargets and keeps the URL free of ?session=.</span>
<a id="L3900"></a><span class="ln">3900</span>      <span class="hljs-keyword">yield</span> mapGetRaw <span class="hljs-string">&quot;/dashboard/stream/{clientId}&quot;</span>
<a id="L3901"></a><span class="ln">3901</span>        streamClientId
<a id="L3902"></a><span class="ln">3902</span>        (<span class="hljs-keyword">fun</span> clientId <span class="hljs-symbol">-&gt;</span> createStreamHandler q infra clientId)
<a id="L3903"></a><span class="ln">3903</span>      <span class="hljs-comment">// The cockpit inspector (&#167;6.5) — a standalone GET detail page + search,</span>
<a id="L3904"></a><span class="ln">3904</span>      <span class="hljs-comment">// not a fragment on the SSE stream. Two-segment route reads via</span>
<a id="L3905"></a><span class="ln">3905</span>      <span class="hljs-comment">// `routeValue` (not Falco&#39;s numeric-sniffing route-value parser — see</span>
<a id="L3906"></a><span class="ln">3906</span>      <span class="hljs-comment">// `routeValue`&#39;s own doc comment) so an id that looks numeric (a test</span>
<a id="L3907"></a><span class="ln">3907</span>      <span class="hljs-comment">// named &quot;1&quot;, say) round-trips as the literal string it is.</span>
<a id="L3908"></a><span class="ln">3908</span>      <span class="hljs-keyword">yield</span> mapGetRaw <span class="hljs-string">&quot;/dashboard/inspect/{kind}/{id}&quot;</span>
<a id="L3909"></a><span class="ln">3909</span>        (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">KindSegment</span> <span class="hljs-symbol">=</span> routeValue <span class="hljs-string">&quot;kind&quot;</span> ctx; <span class="hljs-title">IdSegment</span> <span class="hljs-symbol">=</span> routeValue <span class="hljs-string">&quot;id&quot;</span> ctx })
<a id="L3910"></a><span class="ln">3910</span>        (createInspectHandler q infra)
<a id="L3911"></a><span class="ln">3911</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/dashboard/inspect&quot;</span> (createInspectSearchHandler q infra)
<a id="L3912"></a><span class="ln">3912</span>      <span class="hljs-comment">// Phase B: the runtime Settings panel, server-rendered from the resolved</span>
<a id="L3913"></a><span class="ln">3913</span>      <span class="hljs-comment">// config catalog. Global-scoped for this standalone page (the repo-override</span>
<a id="L3914"></a><span class="ln">3914</span>      <span class="hljs-comment">// layer is surfaced per-session; the resolver + store already support it).</span>
<a id="L3915"></a><span class="ln">3915</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/dashboard/settings&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3916"></a><span class="ln">3916</span>        <span class="hljs-comment">// `?session=` names the session the page was opened for; its directory is the repo layer.</span>
<a id="L3917"></a><span class="ln">3917</span>        <span class="hljs-keyword">let</span> workingDir <span class="hljs-symbol">=</span>
<a id="L3918"></a><span class="ln">3918</span>          <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;session&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3919"></a><span class="ln">3919</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, values <span class="hljs-keyword">when</span> values.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3920"></a><span class="ln">3920</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate values.[<span class="hljs-number">0</span>] <span class="hljs-keyword">with</span>
<a id="L3921"></a><span class="ln">3921</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sessionId
<a id="L3922"></a><span class="ln">3922</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3923"></a><span class="ln">3923</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3924"></a><span class="ln">3924</span>        <span class="hljs-keyword">let</span> paths <span class="hljs-symbol">=</span> settingsPaths workingDir
<a id="L3925"></a><span class="ln">3925</span>        <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> <span class="hljs-title">FalcoResponse</span>.ofHtml (<span class="hljs-title">SettingsPanel</span>.renderPage paths.<span class="hljs-title">Repo</span> (settingsRows paths)) ctx
<a id="L3926"></a><span class="ln">3926</span>      })
<a id="L3927"></a><span class="ln">3927</span>      <span class="hljs-comment">// Edit/clear a setting: Ds.post from the panel -&gt; SettingsCatalog -&gt; morph</span>
<a id="L3928"></a><span class="ln">3928</span>      <span class="hljs-comment">// the whole panel back with a notice. Route param is the sanitised signal</span>
<a id="L3929"></a><span class="ln">3929</span>      <span class="hljs-comment">// name (no dots), mapped back to the descriptor.</span>
<a id="L3930"></a><span class="ln">3930</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/settings/edit/{sig}&quot;</span> (routeValue <span class="hljs-string">&quot;sig&quot;</span>) createSettingsEditHandler
<a id="L3931"></a><span class="ln">3931</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/settings/clear/{sig}&quot;</span> (routeValue <span class="hljs-string">&quot;sig&quot;</span>) createSettingsClearHandler
<a id="L3932"></a><span class="ln">3932</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/bindings-view/{id}&quot;</span> (routeValue <span class="hljs-string">&quot;id&quot;</span>) (<span class="hljs-title">SessionIdRoute</span>.handle (createBindingsViewHandler q infra))
<a id="L3933"></a><span class="ln">3933</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/live-tab&quot;</span> (createLiveTabHandler infra)
<a id="L3934"></a><span class="ln">3934</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/eval&quot;</span> (createEvalHandler q infra a.<span class="hljs-title">EvalCode</span>)
<a id="L3935"></a><span class="ln">3935</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/eval-file&quot;</span> (createEvalFileHandler q.<span class="hljs-title">GetSessionWorkingDir</span> a.<span class="hljs-title">EvalCode</span>)
<a id="L3936"></a><span class="ln">3936</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/completions&quot;</span> (createCompletionsHandler infra.<span class="hljs-title">GetCompletions</span>)
<a id="L3937"></a><span class="ln">3937</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/reset&quot;</span> (createResetHandler <span class="hljs-string">&quot;Reset&quot;</span> a.<span class="hljs-title">ResetSession</span>)
<a id="L3938"></a><span class="ln">3938</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/hard-reset&quot;</span> (createResetHandler <span class="hljs-string">&quot;Hard Reset&quot;</span> a.<span class="hljs-title">HardResetSession</span>)
<a id="L3939"></a><span class="ln">3939</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/cancel-eval&quot;</span> (createCancelEvalHandler a.<span class="hljs-title">CancelEval</span>)
<a id="L3940"></a><span class="ln">3940</span>      <span class="hljs-comment">// The real workflow switcher (sagefs-ux-roast.md &#167;4.1/&#167;4.2/&#167;11 Island B</span>
<a id="L3941"></a><span class="ln">3941</span>      <span class="hljs-comment">// item 4): reuses the already-shipped `POST /api/sessions/{sid}/workflow`</span>
<a id="L3942"></a><span class="ln">3942</span>      <span class="hljs-comment">// over loopback rather than adding a second switch implementation.</span>
<a id="L3943"></a><span class="ln">3943</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/switch-workflow&quot;</span>
<a id="L3944"></a><span class="ln">3944</span>        (createWorkflowSwitchHandler
<a id="L3945"></a><span class="ln">3945</span>          (q.<span class="hljs-title">GetSessionWorkflow</span> <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.label)
<a id="L3946"></a><span class="ln">3946</span>          (switchWorkflowViaApi infra.<span class="hljs-title">McpPort</span>))
<a id="L3947"></a><span class="ln">3947</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/clear-output&quot;</span> createClearOutputHandler
<a id="L3948"></a><span class="ln">3948</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/hygiene/scan&quot;</span> (createHygieneScanHandler q infra)
<a id="L3949"></a><span class="ln">3949</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/hygiene/tidy/{plan}&quot;</span> (routeValue <span class="hljs-string">&quot;plan&quot;</span>) (createHygieneTidyHandler q infra)
<a id="L3950"></a><span class="ln">3950</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/discover-projects&quot;</span> createDiscoverHandler
<a id="L3951"></a><span class="ln">3951</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/toggle-project&quot;</span> createToggleProjectHandler
<a id="L3952"></a><span class="ln">3952</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/dir-suggest&quot;</span> createDirSuggestHandler
<a id="L3953"></a><span class="ln">3953</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/friction/send&quot;</span> (createFrictionSendHandler q)
<a id="L3954"></a><span class="ln">3954</span>      <span class="hljs-comment">// Dismiss all system alarms — clears the shared buffer and re-triggers SSE push.</span>
<a id="L3955"></a><span class="ln">3955</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/dismiss-alarm&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3956"></a><span class="ln">3956</span>        infra.<span class="hljs-title">SystemAlarmBuffer</span>.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> []
<a id="L3957"></a><span class="ln">3957</span>        infra.<span class="hljs-title">TriggerStateChange</span> ()
<a id="L3958"></a><span class="ln">3958</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L3959"></a><span class="ln">3959</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderAlarmBanner [])
<a id="L3960"></a><span class="ln">3960</span>      })
<a id="L3961"></a><span class="ln">3961</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/set-theme&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L3962"></a><span class="ln">3962</span>        <span class="hljs-keyword">try</span>
<a id="L3963"></a><span class="ln">3963</span>          <span class="hljs-comment">// Theme is passed in the POST body by the select&#39;s onchange handler</span>
<a id="L3964"></a><span class="ln">3964</span>          <span class="hljs-comment">// (see renderThemePicker). We also read it from the signals JSON as</span>
<a id="L3965"></a><span class="ln">3965</span>          <span class="hljs-comment">// a fallback for legacy clients that only had data-bind.</span>
<a id="L3966"></a><span class="ln">3966</span>          <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L3967"></a><span class="ln">3967</span>          <span class="hljs-keyword">let</span> requested <span class="hljs-symbol">=</span>
<a id="L3968"></a><span class="ln">3968</span>            <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">ContainsKey</span> <span class="hljs-string">&quot;theme&quot;</span> <span class="hljs-keyword">with</span>
<a id="L3969"></a><span class="ln">3969</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.[<span class="hljs-string">&quot;theme&quot;</span>].<span class="hljs-title">ToString</span>()
<a id="L3970"></a><span class="ln">3970</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3971"></a><span class="ln">3971</span>              <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">Theme</span>) <span class="hljs-keyword">with</span>
<a id="L3972"></a><span class="ln">3972</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L3973"></a><span class="ln">3973</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3974"></a><span class="ln">3974</span>          <span class="hljs-comment">// Per-client viewing session: the session the user is looking at in</span>
<a id="L3975"></a><span class="ln">3975</span>          <span class="hljs-comment">// THIS browser tab. There is NO global fallback — if the client</span>
<a id="L3976"></a><span class="ln">3976</span>          <span class="hljs-comment">// didn&#39;t send a viewing-session signal, we don&#39;t know which session</span>
<a id="L3977"></a><span class="ln">3977</span>          <span class="hljs-comment">// the picker belongs to, and we must NOT silently route to a</span>
<a id="L3978"></a><span class="ln">3978</span>          <span class="hljs-comment">// daemon global (that would let one client&#39;s choice overwrite</span>
<a id="L3979"></a><span class="ln">3979</span>          <span class="hljs-comment">// another client&#39;s project theme).</span>
<a id="L3980"></a><span class="ln">3980</span>          <span class="hljs-keyword">let</span> viewingId <span class="hljs-symbol">=</span>
<a id="L3981"></a><span class="ln">3981</span>            <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L3982"></a><span class="ln">3982</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L3983"></a><span class="ln">3983</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3984"></a><span class="ln">3984</span>          <span class="hljs-keyword">let</span> rawDir <span class="hljs-symbol">=</span>
<a id="L3985"></a><span class="ln">3985</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> viewingId <span class="hljs-keyword">with</span>
<a id="L3986"></a><span class="ln">3986</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3987"></a><span class="ln">3987</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate viewingId <span class="hljs-keyword">with</span>
<a id="L3988"></a><span class="ln">3988</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sid <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">GetSessionWorkingDir</span> sid
<a id="L3989"></a><span class="ln">3989</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3990"></a><span class="ln">3990</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3991"></a><span class="ln">3991</span>          <span class="hljs-keyword">let</span> workingDir <span class="hljs-symbol">=</span> canonicalizeThemeKey rawDir
<a id="L3992"></a><span class="ln">3992</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">ThemePresets</span>.known requested <span class="hljs-keyword">with</span>
<a id="L3993"></a><span class="ln">3993</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> unknown <span class="hljs-symbol">-&gt;</span>
<a id="L3994"></a><span class="ln">3994</span>            ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L3995"></a><span class="ln">3995</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-title">ThemePresets</span>.describeUnknown unknown <span class="hljs-symbol">|</span>})
<a id="L3996"></a><span class="ln">3996</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> theme <span class="hljs-symbol">-&gt;</span>
<a id="L3997"></a><span class="ln">3997</span>            <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[set-theme] theme=%s viewingId=%s rawDir=%s key=%s&quot;</span> theme viewingId rawDir workingDir
<a id="L3998"></a><span class="ln">3998</span>            <span class="hljs-keyword">match</span> workingDir.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L3999"></a><span class="ln">3999</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4000"></a><span class="ln">4000</span>              infra.<span class="hljs-title">SessionThemes</span>.[workingDir] <span class="hljs-symbol">&lt;-</span> theme
<a id="L4001"></a><span class="ln">4001</span>              saveThemes <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span> infra.<span class="hljs-title">SessionThemes</span>
<a id="L4002"></a><span class="ln">4002</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4003"></a><span class="ln">4003</span>            <span class="hljs-comment">// Respond with an SSE morph (Datastar @post expects SSE) so the page re-styles immediately.</span>
<a id="L4004"></a><span class="ln">4004</span>            <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4005"></a><span class="ln">4005</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderThemeVars theme)
<a id="L4006"></a><span class="ln">4006</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderThemePicker theme)
<a id="L4007"></a><span class="ln">4007</span>            <span class="hljs-comment">// The theme signal follows, so data-bind does not put a stale client value back over &lt;option selected&gt;.</span>
<a id="L4008"></a><span class="ln">4008</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">Theme</span>) theme
<a id="L4009"></a><span class="ln">4009</span>        <span class="hljs-keyword">with</span>
<a id="L4010"></a><span class="ln">4010</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4011"></a><span class="ln">4011</span>        <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L4012"></a><span class="ln">4012</span>          <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[dashboard] /dashboard/set-theme failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L4013"></a><span class="ln">4013</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L4014"></a><span class="ln">4014</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Request failed&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L4015"></a><span class="ln">4015</span>      })
<a id="L4016"></a><span class="ln">4016</span>      <span class="hljs-comment">// Change the &quot;Resume Previous&quot; list&#39;s sort order — server-authoritative,</span>
<a id="L4017"></a><span class="ln">4017</span>      <span class="hljs-comment">// same shape as /dashboard/set-theme: read the chosen key, remember it</span>
<a id="L4018"></a><span class="ln">4018</span>      <span class="hljs-comment">// for THIS connection (previousSessionSortByClient, keyed by client id —</span>
<a id="L4019"></a><span class="ln">4019</span>      <span class="hljs-comment">// never a daemon global), and morph the picker back with the new order</span>
<a id="L4020"></a><span class="ln">4020</span>      <span class="hljs-comment">// already applied and its &lt;option selected&gt; reflecting it. The</span>
<a id="L4021"></a><span class="ln">4021</span>      <span class="hljs-comment">// persistent SSE stream picks the same choice up on its own next tick</span>
<a id="L4022"></a><span class="ln">4022</span>      <span class="hljs-comment">// (it reads the same dictionary by its own clientId), so the order</span>
<a id="L4023"></a><span class="ln">4023</span>      <span class="hljs-comment">// survives subsequent pushes instead of resetting on the next unrelated</span>
<a id="L4024"></a><span class="ln">4024</span>      <span class="hljs-comment">// state change.</span>
<a id="L4025"></a><span class="ln">4025</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/session-picker/sort&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4026"></a><span class="ln">4026</span>        <span class="hljs-keyword">try</span>
<a id="L4027"></a><span class="ln">4027</span>          <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L4028"></a><span class="ln">4028</span>          <span class="hljs-keyword">let</span> sortKey <span class="hljs-symbol">=</span>
<a id="L4029"></a><span class="ln">4029</span>            <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">ContainsKey</span> <span class="hljs-string">&quot;sort&quot;</span> <span class="hljs-keyword">with</span>
<a id="L4030"></a><span class="ln">4030</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.[<span class="hljs-string">&quot;sort&quot;</span>].<span class="hljs-title">ToString</span>()
<a id="L4031"></a><span class="ln">4031</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4032"></a><span class="ln">4032</span>              <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-string">&quot;sort&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L4033"></a><span class="ln">4033</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L4034"></a><span class="ln">4034</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L4035"></a><span class="ln">4035</span>          <span class="hljs-keyword">let</span> order <span class="hljs-symbol">=</span> <span class="hljs-title">PreviousSessionSort</span>.ofKey sortKey
<a id="L4036"></a><span class="ln">4036</span>          <span class="hljs-keyword">let</span> clientId <span class="hljs-symbol">=</span> clientIdFromSignals doc
<a id="L4037"></a><span class="ln">4037</span>          <span class="hljs-keyword">match</span> clientId <span class="hljs-keyword">with</span>
<a id="L4038"></a><span class="ln">4038</span>          <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4039"></a><span class="ln">4039</span>          <span class="hljs-symbol">|</span> id <span class="hljs-symbol">-&gt;</span> previousSessionSortByClient.<span class="hljs-title">Set</span>(id, order)
<a id="L4040"></a><span class="ln">4040</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> previous <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetPreviousSessions</span> ()
<a id="L4041"></a><span class="ln">4041</span>          <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4042"></a><span class="ln">4042</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderSessionPickerSorted order previous)
<a id="L4043"></a><span class="ln">4043</span>          <span class="hljs-comment">// Patch the signal so data-bind matches the server-rendered</span>
<a id="L4044"></a><span class="ln">4044</span>          <span class="hljs-comment">// &lt;option selected&gt;, same reasoning as set-theme.</span>
<a id="L4045"></a><span class="ln">4045</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">PreviousSort</span>) (<span class="hljs-title">PreviousSessionSort</span>.toKey order)
<a id="L4046"></a><span class="ln">4046</span>        <span class="hljs-keyword">with</span>
<a id="L4047"></a><span class="ln">4047</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">RequestTooLargeException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4048"></a><span class="ln">4048</span>        <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L4049"></a><span class="ln">4049</span>          <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[dashboard] /dashboard/session-picker/sort failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L4050"></a><span class="ln">4050</span>          ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">StatusCode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">400</span>
<a id="L4051"></a><span class="ln">4051</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> error <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Request failed&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L4052"></a><span class="ln">4052</span>      })
<a id="L4053"></a><span class="ln">4053</span>      <span class="hljs-comment">// Create session in temp directory</span>
<a id="L4054"></a><span class="ln">4054</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/session/create-temp&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4055"></a><span class="ln">4055</span>        <span class="hljs-keyword">let</span> tempDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>(), sprintf <span class="hljs-string">&quot;sagefs-%s&quot;</span> (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).[..<span class="hljs-number">7</span>]))
<a id="L4056"></a><span class="ln">4056</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(tempDir) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4057"></a><span class="ln">4057</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4058"></a><span class="ln">4058</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardActions</span>.createInteractive a [ <span class="hljs-title">SessionProjectTarget</span>.<span class="hljs-title">Bare</span> ] tempDir
<a id="L4059"></a><span class="ln">4059</span>        <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L4060"></a><span class="ln">4060</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L4061"></a><span class="ln">4061</span>          a.<span class="hljs-title">Dispatch</span> (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ListSessions</span>)
<a id="L4062"></a><span class="ln">4062</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> (sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; created.&quot;</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId)))
<a id="L4063"></a><span class="ln">4063</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L4064"></a><span class="ln">4064</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> err)
<a id="L4065"></a><span class="ln">4065</span>      })
<a id="L4066"></a><span class="ln">4066</span>      <span class="hljs-comment">// Resume previous session (re-creates in same working dir)</span>
<a id="L4067"></a><span class="ln">4067</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/session/resume/{id}&quot;</span>
<a id="L4068"></a><span class="ln">4068</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4069"></a><span class="ln">4069</span>        (<span class="hljs-keyword">fun</span> sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4070"></a><span class="ln">4070</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> previous <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetPreviousSessions</span> ()
<a id="L4071"></a><span class="ln">4071</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> channelClientId <span class="hljs-symbol">=</span>
<a id="L4072"></a><span class="ln">4072</span>            task {
<a id="L4073"></a><span class="ln">4073</span>              <span class="hljs-keyword">try</span>
<a id="L4074"></a><span class="ln">4074</span>                <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L4075"></a><span class="ln">4075</span>                <span class="hljs-keyword">return</span> clientIdFromSignals doc
<a id="L4076"></a><span class="ln">4076</span>              <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L4077"></a><span class="ln">4077</span>            }
<a id="L4078"></a><span class="ln">4078</span>          <span class="hljs-keyword">match</span> previous <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId) <span class="hljs-keyword">with</span>
<a id="L4079"></a><span class="ln">4079</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> prev <span class="hljs-symbol">-&gt;</span>
<a id="L4080"></a><span class="ln">4080</span>            <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4081"></a><span class="ln">4081</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">SessionProjectTarget</span>.tryCreateMany prev.<span class="hljs-title">Projects</span> <span class="hljs-keyword">with</span>
<a id="L4082"></a><span class="ln">4082</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L4083"></a><span class="ln">4083</span>              <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[Dashboard] Could not reopen previous session for %s: %s&quot;</span> prev.<span class="hljs-title">WorkingDir</span> reason
<a id="L4084"></a><span class="ln">4084</span>              <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (sprintf <span class="hljs-string">&quot;Could not reopen previous session: %s&quot;</span> reason))
<a id="L4085"></a><span class="ln">4085</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> targets <span class="hljs-symbol">-&gt;</span>
<a id="L4086"></a><span class="ln">4086</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardActions</span>.createInteractive a targets prev.<span class="hljs-title">WorkingDir</span>
<a id="L4087"></a><span class="ln">4087</span>              <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L4088"></a><span class="ln">4088</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> newSessionId <span class="hljs-symbol">-&gt;</span>
<a id="L4089"></a><span class="ln">4089</span>                a.<span class="hljs-title">Dispatch</span> (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ListSessions</span>)
<a id="L4090"></a><span class="ln">4090</span>                <span class="hljs-comment">// Show and select the resumed session — patch the signal AND retarget</span>
<a id="L4091"></a><span class="ln">4091</span>                <span class="hljs-comment">// this page&#39;s SSE stream to it (signal-driven; no URL query param).</span>
<a id="L4092"></a><span class="ln">4092</span>                retargetStream infra channelClientId (<span class="hljs-title">Some</span> newSessionId)
<a id="L4093"></a><span class="ln">4093</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Response</span>.ssePatchSignal ctx (<span class="hljs-title">SignalPath</span>.sp <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newSessionId)
<a id="L4094"></a><span class="ln">4094</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> (sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; created.&quot;</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newSessionId)))
<a id="L4095"></a><span class="ln">4095</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L4096"></a><span class="ln">4096</span>                <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> err)
<a id="L4097"></a><span class="ln">4097</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4098"></a><span class="ln">4098</span>            <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4099"></a><span class="ln">4099</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (sprintf <span class="hljs-string">&quot;Previous session &#39;%s&#39; not found&quot;</span> sessionId))
<a id="L4100"></a><span class="ln">4100</span>        })
<a id="L4101"></a><span class="ln">4101</span>      <span class="hljs-comment">// TUI client API</span>
<a id="L4102"></a><span class="ln">4102</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/api/state&quot;</span> (createApiStateHandler q infra)
<a id="L4103"></a><span class="ln">4103</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/api/dispatch&quot;</span> (createApiDispatchHandler a.<span class="hljs-title">Dispatch</span>)
<a id="L4104"></a><span class="ln">4104</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/cohort/scrub&quot;</span> (createCohortScrubHandler infra)
<a id="L4105"></a><span class="ln">4105</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/cohort/seat&quot;</span> (createCohortSeatHandler infra)
<a id="L4106"></a><span class="ln">4106</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/layout&quot;</span> (createPaneLayoutEditHandler infra)
<a id="L4107"></a><span class="ln">4107</span>      <span class="hljs-comment">// The route scan reads these as literals; `DashboardRoutes` holds the same strings for the buttons that post to them, and a</span>
<a id="L4108"></a><span class="ln">4108</span>      <span class="hljs-comment">// test (`DashboardPanelVisibilityTests`) fails when the two disagree.</span>
<a id="L4109"></a><span class="ln">4109</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/live-testing/enable&quot;</span> (createLiveTestingToggleHandler a.<span class="hljs-title">Dispatch</span> infra.<span class="hljs-title">TriggerStateChange</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">EnableLiveTesting</span>)
<a id="L4110"></a><span class="ln">4110</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/live-testing/disable&quot;</span> (createLiveTestingToggleHandler a.<span class="hljs-title">Dispatch</span> infra.<span class="hljs-title">TriggerStateChange</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">DisableLiveTesting</span>)
<a id="L4111"></a><span class="ln">4111</span>      <span class="hljs-comment">// The app-output pane&#39;s four controls. Each writes one setting and lets the state change re-render,</span>
<a id="L4112"></a><span class="ln">4112</span>      <span class="hljs-comment">// so what is on screen is always the decision over the real buffer and never the browser&#39;s idea of it.</span>
<a id="L4113"></a><span class="ln">4113</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/app-output/follow&quot;</span>
<a id="L4114"></a><span class="ln">4114</span>        (createAppOutputControlHandler q infra.<span class="hljs-title">TriggerStateChange</span> (<span class="hljs-keyword">fun</span> v pane <span class="hljs-symbol">-&gt;</span>
<a id="L4115"></a><span class="ln">4115</span>          <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">AppOutputPane</span>.setFollowing (v <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;true&quot;</span>) pane))
<a id="L4116"></a><span class="ln">4116</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/app-output/pause&quot;</span>
<a id="L4117"></a><span class="ln">4117</span>        (createAppOutputControlHandler q infra.<span class="hljs-title">TriggerStateChange</span> (<span class="hljs-keyword">fun</span> v pane <span class="hljs-symbol">-&gt;</span>
<a id="L4118"></a><span class="ln">4118</span>          <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">AppOutputPane</span>.setPaused (v <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;true&quot;</span>) pane))
<a id="L4119"></a><span class="ln">4119</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/app-output/search&quot;</span>
<a id="L4120"></a><span class="ln">4120</span>        (createAppOutputControlHandler q infra.<span class="hljs-title">TriggerStateChange</span> (<span class="hljs-keyword">fun</span> v pane <span class="hljs-symbol">-&gt;</span>
<a id="L4121"></a><span class="ln">4121</span>          <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">AppOutputPane</span>.setSearch v pane))
<a id="L4122"></a><span class="ln">4122</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/app-output/stream&quot;</span>
<a id="L4123"></a><span class="ln">4123</span>        (createAppOutputControlHandler q infra.<span class="hljs-title">TriggerStateChange</span> (<span class="hljs-keyword">fun</span> v pane <span class="hljs-symbol">-&gt;</span>
<a id="L4124"></a><span class="ln">4124</span>          <span class="hljs-keyword">let</span> filter <span class="hljs-symbol">=</span>
<a id="L4125"></a><span class="ln">4125</span>            <span class="hljs-keyword">match</span> v <span class="hljs-keyword">with</span>
<a id="L4126"></a><span class="ln">4126</span>            <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;errors&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">ErrorsOnly</span>
<a id="L4127"></a><span class="ln">4127</span>            <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;output&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">OutputOnly</span>
<a id="L4128"></a><span class="ln">4128</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">BothStreams</span>
<a id="L4129"></a><span class="ln">4129</span>          <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">AppOutputPane</span>.<span class="hljs-title">AppOutputPane</span>.setStreamFilter filter pane))
<a id="L4130"></a><span class="ln">4130</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/session/create&quot;</span> (createCreateSessionHandler q infra (<span class="hljs-title">DashboardActions</span>.createInteractive a) a.<span class="hljs-title">SwitchSession</span>)
<a id="L4131"></a><span class="ln">4131</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> <span class="hljs-title">DashboardNewSession</span>.routes q infra a
<a id="L4132"></a><span class="ln">4132</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/config/disable-auto-open&quot;</span> (createToggleWarmupAutoOpenHandler a <span class="hljs-literal">false</span>)
<a id="L4133"></a><span class="ln">4133</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/config/enable-auto-open&quot;</span> (createToggleWarmupAutoOpenHandler a <span class="hljs-literal">true</span>)
<a id="L4134"></a><span class="ln">4134</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/session/switch/{id}&quot;</span>
<a id="L4135"></a><span class="ln">4135</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4136"></a><span class="ln">4136</span>        (<span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra a.<span class="hljs-title">SwitchSession</span> <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">Show</span>))
<a id="L4137"></a><span class="ln">4137</span>      <span class="hljs-comment">// Load a different project into a session. There is no in-place &quot;swap the</span>
<a id="L4138"></a><span class="ln">4138</span>      <span class="hljs-comment">// project&quot; in the worker — the project set is fixed when FSI starts — so this</span>
<a id="L4139"></a><span class="ln">4139</span>      <span class="hljs-comment">// is honestly a recreate: new session on the chosen project, then stop the old</span>
<a id="L4140"></a><span class="ln">4140</span>      <span class="hljs-comment">// one. The button that posts here says so (the REPL&#39;s bindings go with the old</span>
<a id="L4141"></a><span class="ln">4141</span>      <span class="hljs-comment">// worker). Project comes from the route, so it is never interpolated into markup.</span>
<a id="L4142"></a><span class="ln">4142</span>      <span class="hljs-comment">// The project rides the QUERY STRING, not a path segment: a project path</span>
<a id="L4143"></a><span class="ln">4143</span>      <span class="hljs-comment">// contains &#39;/&#39;, and an encoded %2F inside a route parameter does not round-trip</span>
<a id="L4144"></a><span class="ln">4144</span>      <span class="hljs-comment">// through ASP.NET&#39;s route matching (observed: the request never reached the</span>
<a id="L4145"></a><span class="ln">4145</span>      <span class="hljs-comment">// handler and the SSE response died as ERR_INCOMPLETE_CHUNKED_ENCODING).</span>
<a id="L4146"></a><span class="ln">4146</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/session/set-project/{id}&quot;</span>
<a id="L4147"></a><span class="ln">4147</span>        (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span>
<a id="L4148"></a><span class="ln">4148</span>          <span class="hljs-keyword">let</span> project <span class="hljs-symbol">=</span>
<a id="L4149"></a><span class="ln">4149</span>            <span class="hljs-keyword">match</span> ctx.<span class="hljs-title">Request</span>.<span class="hljs-title">Query</span>.<span class="hljs-title">TryGetValue</span> <span class="hljs-string">&quot;project&quot;</span> <span class="hljs-keyword">with</span>
<a id="L4150"></a><span class="ln">4150</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-symbol">-&gt;</span> string v
<a id="L4151"></a><span class="ln">4151</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L4152"></a><span class="ln">4152</span>          routeValue <span class="hljs-string">&quot;id&quot;</span> ctx, project)
<a id="L4153"></a><span class="ln">4153</span>        (<span class="hljs-keyword">fun</span> (sid, project) <span class="hljs-symbol">-&gt;</span>
<a id="L4154"></a><span class="ln">4154</span>          <span class="hljs-title">SessionIdRoute</span>.handle (<span class="hljs-keyword">fun</span> sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4155"></a><span class="ln">4155</span>            <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4156"></a><span class="ln">4156</span>            <span class="hljs-keyword">let</span> say (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">ActionOutcome</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">ActionResult</span>.patch ctx outcome
<a id="L4157"></a><span class="ln">4157</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L4158"></a><span class="ln">4158</span>            <span class="hljs-keyword">match</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId) <span class="hljs-keyword">with</span>
<a id="L4159"></a><span class="ln">4159</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; is no longer running.&quot;</span> sid))
<a id="L4160"></a><span class="ln">4160</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> existing <span class="hljs-symbol">-&gt;</span>
<a id="L4161"></a><span class="ln">4161</span>              <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> existing.<span class="hljs-title">WorkingDirectory</span>
<a id="L4162"></a><span class="ln">4162</span>              <span class="hljs-comment">// Same containment discipline as every other session-create path: a</span>
<a id="L4163"></a><span class="ln">4163</span>              <span class="hljs-comment">// project must resolve inside the session&#39;s own directory.</span>
<a id="L4164"></a><span class="ln">4164</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">DashboardTypes</span>.resolveSessionProjects dir project <span class="hljs-keyword">with</span>
<a id="L4165"></a><span class="ln">4165</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (<span class="hljs-title">SageFsError</span>.describe err))
<a id="L4166"></a><span class="ln">4166</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> resolved <span class="hljs-symbol">-&gt;</span>
<a id="L4167"></a><span class="ln">4167</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">SessionProjectTarget</span>.tryCreateMany resolved <span class="hljs-keyword">with</span>
<a id="L4168"></a><span class="ln">4168</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L4169"></a><span class="ln">4169</span>                  <span class="hljs-comment">// Never load a bare REPL in place of the project that was asked for.</span>
<a id="L4170"></a><span class="ln">4170</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (sprintf <span class="hljs-string">&quot;Could not load %s: %s&quot;</span> project reason))
<a id="L4171"></a><span class="ln">4171</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> targets <span class="hljs-symbol">-&gt;</span>
<a id="L4172"></a><span class="ln">4172</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Info</span> (sprintf <span class="hljs-string">&quot;Loading %s… (the previous session&#39;s REPL bindings are discarded)&quot;</span> project))
<a id="L4173"></a><span class="ln">4173</span>                  <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> created <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardActions</span>.createInteractive a targets dir
<a id="L4174"></a><span class="ln">4174</span>                  <span class="hljs-keyword">match</span> created <span class="hljs-keyword">with</span>
<a id="L4175"></a><span class="ln">4175</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> (sprintf <span class="hljs-string">&quot;Could not load %s: %s&quot;</span> project err))
<a id="L4176"></a><span class="ln">4176</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> newId <span class="hljs-symbol">-&gt;</span>
<a id="L4177"></a><span class="ln">4177</span>                    <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> a.<span class="hljs-title">StopSession</span> sessionId
<a id="L4178"></a><span class="ln">4178</span>                    <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> a.<span class="hljs-title">SwitchSession</span> newId
<a id="L4179"></a><span class="ln">4179</span>                    a.<span class="hljs-title">Dispatch</span> (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ListSessions</span>)
<a id="L4180"></a><span class="ln">4180</span>                    <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> say (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Success</span> (sprintf <span class="hljs-string">&quot;Session &#39;%s&#39; loaded %s.&quot;</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value newId) project))
<a id="L4181"></a><span class="ln">4181</span>          }) sid)
<a id="L4182"></a><span class="ln">4182</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/session/stop/{id}&quot;</span>
<a id="L4183"></a><span class="ln">4183</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4184"></a><span class="ln">4184</span>        (<span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra a.<span class="hljs-title">StopSession</span> (<span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">TearDown</span> <span class="hljs-title">TeardownRegistry</span>.<span class="hljs-title">Teardown</span>.<span class="hljs-title">Stopping</span>)))
<a id="L4185"></a><span class="ln">4185</span>      <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/dashboard/session/stop-others&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4186"></a><span class="ln">4186</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">=</span> q.<span class="hljs-title">GetAllSessions</span> ()
<a id="L4187"></a><span class="ln">4187</span>        <span class="hljs-comment">// &quot;Others&quot; = everyone except the session THIS client is viewing.</span>
<a id="L4188"></a><span class="ln">4188</span>        <span class="hljs-comment">// Read from the per-client viewing-session signal, not a global,</span>
<a id="L4189"></a><span class="ln">4189</span>        <span class="hljs-comment">// so two tabs with different viewing sessions can independently</span>
<a id="L4190"></a><span class="ln">4190</span>        <span class="hljs-comment">// click &quot;stop others&quot; without interfering.</span>
<a id="L4191"></a><span class="ln">4191</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> doc <span class="hljs-symbol">=</span> readSignalsJsonSized ctx
<a id="L4192"></a><span class="ln">4192</span>        <span class="hljs-keyword">let</span> viewingId <span class="hljs-symbol">=</span>
<a id="L4193"></a><span class="ln">4193</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span>(<span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span>) <span class="hljs-keyword">with</span>
<a id="L4194"></a><span class="ln">4194</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, prop <span class="hljs-symbol">-&gt;</span> prop.<span class="hljs-title">GetString</span>()
<a id="L4195"></a><span class="ln">4195</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L4196"></a><span class="ln">4196</span>        <span class="hljs-title">Response</span>.sseStartResponse ctx <span class="hljs-symbol">|&gt;</span> ignore
<a id="L4197"></a><span class="ln">4197</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate viewingId <span class="hljs-keyword">with</span>
<a id="L4198"></a><span class="ln">4198</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4199"></a><span class="ln">4199</span>          <span class="hljs-comment">// Without a session in view there is nothing to keep, and guessing one</span>
<a id="L4200"></a><span class="ln">4200</span>          <span class="hljs-comment">// (the first in the list) would stop the session the viewer wanted.</span>
<a id="L4201"></a><span class="ln">4201</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">ActionOutcome</span>.<span class="hljs-title">Failure</span> <span class="hljs-string">&quot;Stop others needs a session in view to keep. Open one first; nothing was stopped.&quot;</span>)
<a id="L4202"></a><span class="ln">4202</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> keepId <span class="hljs-symbol">-&gt;</span>
<a id="L4203"></a><span class="ln">4203</span>          <span class="hljs-keyword">let</span> others <span class="hljs-symbol">=</span>
<a id="L4204"></a><span class="ln">4204</span>            sessions
<a id="L4205"></a><span class="ln">4205</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (s<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span>) <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">&lt;&gt;</span> keepId)
<a id="L4206"></a><span class="ln">4206</span>          <span class="hljs-keyword">let</span> results <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;&gt;</span>()
<a id="L4207"></a><span class="ln">4207</span>          <span class="hljs-keyword">for</span> s <span class="hljs-keyword">in</span> others <span class="hljs-keyword">do</span>
<a id="L4208"></a><span class="ln">4208</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> stopped <span class="hljs-symbol">=</span> a.<span class="hljs-title">StopSession</span> s.<span class="hljs-title">Id</span>
<a id="L4209"></a><span class="ln">4209</span>            results.<span class="hljs-title">Add</span>((s.<span class="hljs-title">Id</span>, stopped))
<a id="L4210"></a><span class="ln">4210</span>          a.<span class="hljs-title">Dispatch</span> (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ListSessions</span>)
<a id="L4211"></a><span class="ln">4211</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">ActionResult</span>.patch ctx (<span class="hljs-title">StopOthersReport</span>.summarize (<span class="hljs-title">List</span>.ofSeq results))
<a id="L4212"></a><span class="ln">4212</span>      })
<a id="L4213"></a><span class="ln">4213</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/session/dispose/{id}&quot;</span>
<a id="L4214"></a><span class="ln">4214</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4215"></a><span class="ln">4215</span>        <span class="hljs-comment">// Dispose == stop: the per-session .sagefs replay binary is gone, so</span>
<a id="L4216"></a><span class="ln">4216</span>        <span class="hljs-comment">// there is no separate &quot;clear saved memory&quot; step anymore (see the</span>
<a id="L4217"></a><span class="ln">4217</span>        <span class="hljs-comment">// event-sourcing story — the .sagefm manifest is the only durable state).</span>
<a id="L4218"></a><span class="ln">4218</span>        (<span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra a.<span class="hljs-title">StopSession</span> (<span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">TearDown</span> <span class="hljs-title">TeardownRegistry</span>.<span class="hljs-title">Teardown</span>.<span class="hljs-title">Stopping</span>)))
<a id="L4219"></a><span class="ln">4219</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/session/purge/{id}&quot;</span>
<a id="L4220"></a><span class="ln">4220</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4221"></a><span class="ln">4221</span>        (<span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra a.<span class="hljs-title">PurgeSession</span> (<span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">TearDown</span> <span class="hljs-title">TeardownRegistry</span>.<span class="hljs-title">Teardown</span>.<span class="hljs-title">Purging</span>)))
<a id="L4222"></a><span class="ln">4222</span>      <span class="hljs-comment">// Run App / Stop App: the session&#39;s executable project — the only one (or</span>
<a id="L4223"></a><span class="ln">4223</span>      <span class="hljs-comment">// the active one), or a named one when the session has several.</span>
<a id="L4224"></a><span class="ln">4224</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/run-app/{id}&quot;</span>
<a id="L4225"></a><span class="ln">4225</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4226"></a><span class="ln">4226</span>        (<span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> a.<span class="hljs-title">RunApp</span> s <span class="hljs-title">AppRun</span>.<span class="hljs-title">RunRequest</span>.<span class="hljs-title">DefaultTarget</span>) <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">Show</span>))
<a id="L4227"></a><span class="ln">4227</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/run-app/{id}/{project}&quot;</span>
<a id="L4228"></a><span class="ln">4228</span>        (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> routeValue <span class="hljs-string">&quot;id&quot;</span> ctx, routeValue <span class="hljs-string">&quot;project&quot;</span> ctx)
<a id="L4229"></a><span class="ln">4229</span>        (<span class="hljs-keyword">fun</span> (sid, project) <span class="hljs-symbol">-&gt;</span>
<a id="L4230"></a><span class="ln">4230</span>          <span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> a.<span class="hljs-title">RunApp</span> s (<span class="hljs-title">AppRun</span>.<span class="hljs-title">RunRequest</span>.<span class="hljs-title">Named</span> project)) <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">Show</span>) sid)
<a id="L4231"></a><span class="ln">4231</span>      <span class="hljs-keyword">yield</span> mapPostRaw <span class="hljs-string">&quot;/dashboard/stop-app/{id}&quot;</span>
<a id="L4232"></a><span class="ln">4232</span>        (routeValue <span class="hljs-string">&quot;id&quot;</span>)
<a id="L4233"></a><span class="ln">4233</span>        (<span class="hljs-title">SessionIdRoute</span>.handle (createSessionActionHandler q infra a.<span class="hljs-title">StopApp</span> <span class="hljs-title">SessionActionKind</span>.<span class="hljs-title">Show</span>))
<a id="L4234"></a><span class="ln">4234</span>      <span class="hljs-comment">// Daemon info endpoint for client discovery (replaces daemon.json)</span>
<a id="L4235"></a><span class="ln">4235</span>      <span class="hljs-keyword">yield</span> get <span class="hljs-string">&quot;/api/daemon-info&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4236"></a><span class="ln">4236</span>        <span class="hljs-keyword">let</span> startedAt <span class="hljs-symbol">=</span>
<a id="L4237"></a><span class="ln">4237</span>          <span class="hljs-keyword">let</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">GetCurrentProcess</span>()
<a id="L4238"></a><span class="ln">4238</span>          proc.<span class="hljs-title">StartTime</span>.<span class="hljs-title">ToUniversalTime</span>()
<a id="L4239"></a><span class="ln">4239</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionCount <span class="hljs-symbol">=</span> infra.<span class="hljs-title">GetSessionCount</span>()
<a id="L4240"></a><span class="ln">4240</span>        <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span>
<a id="L4241"></a><span class="ln">4241</span>          <span class="hljs-title">DaemonInfoContract</span>.create
<a id="L4242"></a><span class="ln">4242</span>            <span class="hljs-title">Environment</span>.<span class="hljs-title">ProcessId</span>
<a id="L4243"></a><span class="ln">4243</span>            infra.<span class="hljs-title">Version</span>
<a id="L4244"></a><span class="ln">4244</span>            (startedAt.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;o&quot;</span>))
<a id="L4245"></a><span class="ln">4245</span>            <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L4246"></a><span class="ln">4246</span>            infra.<span class="hljs-title">McpPort</span>
<a id="L4247"></a><span class="ln">4247</span>            sessionCount
<a id="L4248"></a><span class="ln">4248</span>            (<span class="hljs-title">DaemonLog</span>.currentFile ())
<a id="L4249"></a><span class="ln">4249</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>(data)
<a id="L4250"></a><span class="ln">4250</span>      })
<a id="L4251"></a><span class="ln">4251</span>      <span class="hljs-comment">// Graceful shutdown endpoint</span>
<a id="L4252"></a><span class="ln">4252</span>      <span class="hljs-keyword">match</span> a.<span class="hljs-title">ShutdownCallback</span> <span class="hljs-keyword">with</span>
<a id="L4253"></a><span class="ln">4253</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> shutdown <span class="hljs-symbol">-&gt;</span>
<a id="L4254"></a><span class="ln">4254</span>        <span class="hljs-keyword">yield</span> post <span class="hljs-string">&quot;/api/shutdown&quot;</span> (<span class="hljs-keyword">fun</span> ctx <span class="hljs-symbol">-&gt;</span> task {
<a id="L4255"></a><span class="ln">4255</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ctx.<span class="hljs-title">Response</span>.<span class="hljs-title">WriteAsJsonAsync</span>({<span class="hljs-symbol">|</span> status <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;shutting_down&quot;</span> <span class="hljs-symbol">|</span>})
<a id="L4256"></a><span class="ln">4256</span>          shutdown ()
<a id="L4257"></a><span class="ln">4257</span>        })
<a id="L4258"></a><span class="ln">4258</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4259"></a><span class="ln">4259</span>    ]
<a id="L4260"></a><span class="ln">4260</span>  
</pre></body></html>