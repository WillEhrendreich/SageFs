<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/FrictionSanitize.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/FrictionSanitize.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionSanitize</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Sanitization for friction reports before they leave the user&#39;s machine.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// This is the FIRST line of defense — the Cloudflare Worker re-applies</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// the same patterns as defense-in-depth, so a bug here can&#39;t leak raw</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// paths into R2. But if this module is correct, the user never even</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// sees &quot;what would be sent&quot; with sensitive data in it.</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// Max length of a free-text field after sanitization. Matches the</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// server-side cap so the user&#39;s preview and the actual payload agree.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">MaxTextLen</span> <span class="hljs-symbol">=</span> <span class="hljs-number">200</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">MaxAltLen</span> <span class="hljs-symbol">=</span> <span class="hljs-number">50</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">MaxToolNameLen</span> <span class="hljs-symbol">=</span> <span class="hljs-number">100</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">MaxBlockerLen</span> <span class="hljs-symbol">=</span> <span class="hljs-number">100</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">MaxKindLen</span> <span class="hljs-symbol">=</span> <span class="hljs-number">50</span>
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">// Paths — non-greedy, stop at whitespace or common delimiters so</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">// surrounding text survives. The client is on Windows; the worker</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">// covers both for defense.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">WindowsPathRegex</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;[A-Za-z]:[\\\/](?:[^\\\/*??&quot;</span><span class="hljs-string">&quot;&lt;&gt;|\s]*[\\\/])*[^\\\/*??&quot;</span><span class="hljs-string">&quot;&lt;&gt;|\s]*&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">UncPathRegex</span> <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\\\\[^\s\\/:*?&quot;</span><span class="hljs-string">&quot;&lt;&gt;|]+(?:\\[^\s\\/:*?&quot;</span><span class="hljs-string">&quot;&lt;&gt;|]+)+&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">// Any absolute path (or one under `~`), whatever its first directory: an allow list of top directories let `/work/...`,</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">// `/data/...` and `/src/...` through as written. A slash after a word, a dot, a colon or another slash is not the start of</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">// a path (`and/or`, `./rel`, a URL&#39;s `//host`), and neither is a slash followed by a space (`50 / 50`).</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">UnixPathRegex</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;(?&lt;![\w.:/\\])~?\/[^\s/&#39;&quot;</span><span class="hljs-string">&quot;,&lt;&gt;]+(?:\/[^\s&#39;&quot;</span><span class="hljs-string">&quot;,&lt;&gt;]*)*&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Ipv4Regex</span> <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\b(?:(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\.){3}(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\b&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">EmailRegex</span> <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}\b&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">// 8+ char hex. Shorter could be timestamps or other benign numbers.</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">SessionIdRegex</span> <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\b[a-f0-9]{8,40}\b&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">IgnoreCase</span>)
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> redactPaths (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-keyword">let</span> s1 <span class="hljs-symbol">=</span> <span class="hljs-title">WindowsPathRegex</span>.<span class="hljs-title">Replace</span>(s, <span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">$</span><span class="hljs-string">&quot;{m.Value.[0]}:\&lt;path&gt;&quot;</span>)
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">let</span> s2 <span class="hljs-symbol">=</span> <span class="hljs-title">UncPathRegex</span>.<span class="hljs-title">Replace</span>(s1, <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;\\\\&lt;path&gt;&quot;</span>)
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-title">UnixPathRegex</span>.<span class="hljs-title">Replace</span>(s2, <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;/&lt;path&gt;&quot;</span>)
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> redactIps (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Ipv4Regex</span>.<span class="hljs-title">Replace</span>(s, <span class="hljs-string">&quot;&lt;ip&gt;&quot;</span>)
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> redactEmails (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">EmailRegex</span>.<span class="hljs-title">Replace</span>(s, <span class="hljs-string">&quot;&lt;email&gt;&quot;</span>)
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> redactSessionIds (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">SessionIdRegex</span>.<span class="hljs-title">Replace</span>(s, <span class="hljs-string">&quot;&lt;session-id&gt;&quot;</span>)
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// What a log line says about a piece of submitted source: its length and the first 12 hex digits of its SHA-256,</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// enough to tell two submissions apart and match one to a transcript, and nothing of what it says. People paste</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// connection strings and keys into a REPL, and the daemon log at Debug wrote every eval&#39;s source.</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">let</span> codeSummary (code<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">match</span> code <span class="hljs-keyword">with</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;0 chars&quot;</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-symbol">|</span> text <span class="hljs-symbol">-&gt;</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span> text)
<a id="L58"></a><span class="ln">  58</span>      sprintf <span class="hljs-string">&quot;%d chars, sha256 %s&quot;</span> text.<span class="hljs-title">Length</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>(hash).<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-number">12</span>).<span class="hljs-title">ToLowerInvariant</span>())
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// Apply all redactions, trim, and cap to maxLen.</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-keyword">let</span> sanitizeText (s<span class="hljs-symbol">:</span> string) (maxLen<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-keyword">if</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> s <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-keyword">else</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-keyword">let</span> scrubbed <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>        s.<span class="hljs-title">Trim</span>()
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-symbol">|&gt;</span> redactPaths
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-symbol">|&gt;</span> redactIps
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-symbol">|&gt;</span> redactEmails
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-symbol">|&gt;</span> redactSessionIds
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">if</span> scrubbed.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;=</span> maxLen <span class="hljs-keyword">then</span> scrubbed
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-comment">// Truncate to exactly maxLen including the ellipsis: [..maxLen-4] yields</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-comment">// maxLen-3 chars (index maxLen-4 inclusive) + &quot;...&quot; = maxLen. Previously</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-comment">// [..maxLen-2] produced maxLen+2 — an off-by-two that let oversized text</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-comment">// past the documented cap (caught by the F# sanitizer property tests).</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-keyword">else</span> scrubbed.[..maxLen <span class="hljs-symbol">-</span> <span class="hljs-number">4</span>] <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;...&quot;</span>
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// Unwrap a private-case smart wrapper to its underlying string.</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> unwrap (tool<span class="hljs-symbol">:</span> <span class="hljs-title">ToolName</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">ToolName</span>.value tool
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// The shape we POST to the Worker. Lighter than the full FrictionReport</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// (no Session field, no internal counts, no raw reasons).</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OutgoingReport</span> <span class="hljs-symbol">=</span> {
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-title">SchemaVersion</span><span class="hljs-symbol">:</span> int
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-title">SageFsVersion</span><span class="hljs-symbol">:</span> string
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-title">SubmittedAtUtc</span><span class="hljs-symbol">:</span> string
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-title">TotalEvents</span><span class="hljs-symbol">:</span> int
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-title">TotalFeedbackItems</span><span class="hljs-symbol">:</span> int
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-title">ToolsWithFriction</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutgoingTool</span> list
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-title">TopBlockers</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutgoingBlocker</span> list
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-title">FrequentTransitions</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutgoingTransition</span> list
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-title">RecentFeedback</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutgoingFeedback</span> list
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-title">RecommendedWorkItems</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutgoingWorkItem</span> list
<a id="L93"></a><span class="ln">  93</span>  }
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-keyword">and</span> <span class="hljs-title">OutgoingTool</span> <span class="hljs-symbol">=</span> {
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-title">Tool</span><span class="hljs-symbol">:</span> string
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-title">Invocations</span><span class="hljs-symbol">:</span> int
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-title">Blocked</span><span class="hljs-symbol">:</span> int
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-title">Abandoned</span><span class="hljs-symbol">:</span> int
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-title">ExplicitFeedback</span><span class="hljs-symbol">:</span> int
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-title">SuggestedFix</span><span class="hljs-symbol">:</span> string
<a id="L101"></a><span class="ln"> 101</span>  }
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-keyword">and</span> <span class="hljs-title">OutgoingBlocker</span> <span class="hljs-symbol">=</span> {
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-title">Blocker</span><span class="hljs-symbol">:</span> string
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-title">Count</span><span class="hljs-symbol">:</span> int
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-title">AffectedTools</span><span class="hljs-symbol">:</span> string list
<a id="L106"></a><span class="ln"> 106</span>  }
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-keyword">and</span> <span class="hljs-title">OutgoingTransition</span> <span class="hljs-symbol">=</span> {
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-title">From</span><span class="hljs-symbol">:</span> string
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-title">To</span><span class="hljs-symbol">:</span> string
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-title">Count</span><span class="hljs-symbol">:</span> int
<a id="L111"></a><span class="ln"> 111</span>  }
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-keyword">and</span> <span class="hljs-title">OutgoingFeedback</span> <span class="hljs-symbol">=</span> {
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-title">Tool</span><span class="hljs-symbol">:</span> string
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-title">Kind</span><span class="hljs-symbol">:</span> string
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-title">Count</span><span class="hljs-symbol">:</span> int
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-title">Reason</span><span class="hljs-symbol">:</span> string
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-title">Alternative</span><span class="hljs-symbol">:</span> string option
<a id="L118"></a><span class="ln"> 118</span>  }
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-keyword">and</span> <span class="hljs-title">OutgoingWorkItem</span> <span class="hljs-symbol">=</span> {
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-title">Title</span><span class="hljs-symbol">:</span> string
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-title">TargetTool</span><span class="hljs-symbol">:</span> string option
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-title">Reason</span><span class="hljs-symbol">:</span> string
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-title">SuggestedAction</span><span class="hljs-symbol">:</span> string
<a id="L124"></a><span class="ln"> 124</span>  }
<a id="L125"></a><span class="ln"> 125</span>  
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">CurrentSchemaVersion</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">/// Build the outgoing report from the in-memory FrictionReport.</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">/// `reasons` is a map of (tool, kind) -&gt; user-edited reason text; if a</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">/// key is present, the user-edited text is used instead of the raw</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// `LatestReason` from the FrictionReport. This is the edit step in</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// the dashboard — the user can override each reason before sending.</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">let</span> toOutgoing
<a id="L134"></a><span class="ln"> 134</span>    (sageFsVersion<span class="hljs-symbol">:</span> string)
<a id="L135"></a><span class="ln"> 135</span>    (report<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetry</span>.<span class="hljs-title">FrictionReport</span>)
<a id="L136"></a><span class="ln"> 136</span>    (reasons<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string <span class="hljs-symbol">*</span> string, string<span class="hljs-symbol">&gt;</span>)
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">OutgoingReport</span> <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-keyword">let</span> pickReason (tool<span class="hljs-symbol">:</span> string) (kind<span class="hljs-symbol">:</span> string) (fallback<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind (tool, kind) reasons <span class="hljs-keyword">with</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> edited <span class="hljs-symbol">-&gt;</span> sanitizeText edited <span class="hljs-title">MaxTextLen</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> sanitizeText fallback <span class="hljs-title">MaxTextLen</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> pickAlt (fallback<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>      fallback <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> sanitizeText s <span class="hljs-title">MaxAltLen</span>)
<a id="L144"></a><span class="ln"> 144</span>    {
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-title">SchemaVersion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CurrentSchemaVersion</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-title">SageFsVersion</span> <span class="hljs-symbol">=</span> sanitizeText sageFsVersion <span class="hljs-number">50</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-title">SubmittedAtUtc</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;O&quot;</span>)
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-title">TotalEvents</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> report.<span class="hljs-title">TotalEvents</span>
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-title">TotalFeedbackItems</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> report.<span class="hljs-title">TotalFeedbackItems</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-title">ToolsWithFriction</span> <span class="hljs-symbol">=</span> report.<span class="hljs-title">HighestPriorityTools</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L151"></a><span class="ln"> 151</span>        {
<a id="L152"></a><span class="ln"> 152</span>          <span class="hljs-title">Tool</span> <span class="hljs-symbol">=</span> sanitizeText (unwrap t.<span class="hljs-title">Tool</span>) <span class="hljs-title">MaxToolNameLen</span>
<a id="L153"></a><span class="ln"> 153</span>          <span class="hljs-title">Invocations</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> t.<span class="hljs-title">TotalInvocations</span>
<a id="L154"></a><span class="ln"> 154</span>          <span class="hljs-title">Blocked</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> t.<span class="hljs-title">BlockedCount</span>
<a id="L155"></a><span class="ln"> 155</span>          <span class="hljs-title">Abandoned</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> t.<span class="hljs-title">AbandonedCount</span>
<a id="L156"></a><span class="ln"> 156</span>          <span class="hljs-title">ExplicitFeedback</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> t.<span class="hljs-title">ExplicitFeedbackCount</span>
<a id="L157"></a><span class="ln"> 157</span>          <span class="hljs-title">SuggestedFix</span> <span class="hljs-symbol">=</span> sanitizeText t.<span class="hljs-title">SuggestedFixTarget</span> <span class="hljs-title">MaxTextLen</span>
<a id="L158"></a><span class="ln"> 158</span>        })
<a id="L159"></a><span class="ln"> 159</span>      <span class="hljs-title">TopBlockers</span> <span class="hljs-symbol">=</span> report.<span class="hljs-title">TopBlockers</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span>
<a id="L160"></a><span class="ln"> 160</span>        {
<a id="L161"></a><span class="ln"> 161</span>          <span class="hljs-title">Blocker</span> <span class="hljs-symbol">=</span> sanitizeText (string b.<span class="hljs-title">Blocker</span>) <span class="hljs-title">MaxBlockerLen</span>
<a id="L162"></a><span class="ln"> 162</span>          <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> b.<span class="hljs-title">Count</span>
<a id="L163"></a><span class="ln"> 163</span>          <span class="hljs-title">AffectedTools</span> <span class="hljs-symbol">=</span> b.<span class="hljs-title">MostAffectedTools</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> sanitizeText (unwrap t) <span class="hljs-title">MaxToolNameLen</span>)
<a id="L164"></a><span class="ln"> 164</span>        })
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-title">FrequentTransitions</span> <span class="hljs-symbol">=</span> report.<span class="hljs-title">FrequentTransitions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L166"></a><span class="ln"> 166</span>        {
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-title">From</span> <span class="hljs-symbol">=</span> sanitizeText (unwrap t.<span class="hljs-title">FromTool</span>) <span class="hljs-title">MaxToolNameLen</span>
<a id="L168"></a><span class="ln"> 168</span>          <span class="hljs-title">To</span> <span class="hljs-symbol">=</span> sanitizeText (unwrap t.<span class="hljs-title">ToTool</span>) <span class="hljs-title">MaxToolNameLen</span>
<a id="L169"></a><span class="ln"> 169</span>          <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> t.<span class="hljs-title">Frequency</span>
<a id="L170"></a><span class="ln"> 170</span>        })
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-title">RecentFeedback</span> <span class="hljs-symbol">=</span> report.<span class="hljs-title">RecentFeedback</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span>
<a id="L172"></a><span class="ln"> 172</span>        {
<a id="L173"></a><span class="ln"> 173</span>          <span class="hljs-title">Tool</span> <span class="hljs-symbol">=</span> sanitizeText (unwrap f.<span class="hljs-title">Tool</span>) <span class="hljs-title">MaxToolNameLen</span>
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> sanitizeText (string f.<span class="hljs-title">Kind</span>) <span class="hljs-title">MaxKindLen</span>
<a id="L175"></a><span class="ln"> 175</span>          <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> max <span class="hljs-number">0</span> f.<span class="hljs-title">Count</span>
<a id="L176"></a><span class="ln"> 176</span>          <span class="hljs-title">Reason</span> <span class="hljs-symbol">=</span> pickReason (unwrap f.<span class="hljs-title">Tool</span>) (string f.<span class="hljs-title">Kind</span>) f.<span class="hljs-title">LatestReason</span>
<a id="L177"></a><span class="ln"> 177</span>          <span class="hljs-title">Alternative</span> <span class="hljs-symbol">=</span> pickAlt f.<span class="hljs-title">LatestAlternative</span>
<a id="L178"></a><span class="ln"> 178</span>        })
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-title">RecommendedWorkItems</span> <span class="hljs-symbol">=</span> report.<span class="hljs-title">RecommendedWorkItems</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> w <span class="hljs-symbol">-&gt;</span>
<a id="L180"></a><span class="ln"> 180</span>        {
<a id="L181"></a><span class="ln"> 181</span>          <span class="hljs-title">Title</span> <span class="hljs-symbol">=</span> sanitizeText w.<span class="hljs-title">Title</span> <span class="hljs-title">MaxTextLen</span>
<a id="L182"></a><span class="ln"> 182</span>          <span class="hljs-title">TargetTool</span> <span class="hljs-symbol">=</span> w.<span class="hljs-title">TargetTool</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> sanitizeText (unwrap t) <span class="hljs-title">MaxToolNameLen</span>)
<a id="L183"></a><span class="ln"> 183</span>          <span class="hljs-title">Reason</span> <span class="hljs-symbol">=</span> sanitizeText w.<span class="hljs-title">Reason</span> <span class="hljs-title">MaxTextLen</span>
<a id="L184"></a><span class="ln"> 184</span>          <span class="hljs-title">SuggestedAction</span> <span class="hljs-symbol">=</span> sanitizeText w.<span class="hljs-title">SuggestedAction</span> <span class="hljs-title">MaxTextLen</span>
<a id="L185"></a><span class="ln"> 185</span>        })
<a id="L186"></a><span class="ln"> 186</span>    }
<a id="L187"></a><span class="ln"> 187</span>  
</pre></body></html>