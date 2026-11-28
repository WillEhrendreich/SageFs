<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/SseParityTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/SseParityTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">SseParityTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Living contract test: every daemon SSE event type MUST be explicitly handled</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// in the VS Code extension, and SHOULD be handled in the Neovim plugin.</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">///</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Outcome-gate-sweep.md Gap C / &#167;2.4: this file used to claim to be &quot;the</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// single source of parity truth&quot; while keeping the VS Code handled set as a</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// hand-copied literal that nothing checked against</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// `sagefs-vscode/src/LiveTestingListener.fs`&#39;s actual `processEvent` match</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// arms. It drifted silently: the literal claimed `cohort_matrix`,</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// `claim_changed`, `landing_changed`, and `save_observed` were handled</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// (with a comment promising a &quot;follow-up item&quot;), but `processEvent`&#39;s real</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// match arms fall through to `| _ -&gt; ()` for all four — a fact this test</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// never noticed because it never read the source it claimed to police.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// The VS Code half below is now DERIVED — parsed out of the real</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// `processEvent` source, not typed by hand — so that gap is now visible</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// (`vscodeKnownGaps`, pinned explicitly) instead of silently claimed away,</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// and a genuinely new unhandled event (not just these four) fails the</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// per-event test below.</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">///</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// The Neovim half is NOW DERIVED, the same way the VS Code half is, and for</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// the same reason. `sagefs.nvim` IS a sibling checkout on this machine</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// (`../sagefs.nvim`, the one `scripts/sync-nvim-version.fsx` already reads),</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// so the claim that &quot;there is no source here to parse&quot; was only true while</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// nobody wrote the parser. A hand-kept mirror cannot catch its own rot, and</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// this one had already rotted: it listed 23 event names NO F# source emits —</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// most starkly `test_run_started` / `test_run_completed`, which</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// `grep -rn &quot;test_run_completed&quot; --include=*.fs` resolves to this very file</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// and nothing else. The per-event test below only walked</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// `allDaemonSseEvents` (daemon -&gt; mirror), so those 23 phantoms were</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// invisible: the mirror could claim to handle events that do not exist and</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// the gate stayed green. Reading the real `EVENT_CATALOG` table makes that</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// impossible to assert — a phantom has to be deleted, not defended.</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">///</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// The derivation is deliberately narrower than the VS Code one. A name in</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// `EVENT_CATALOG` only means the plugin can FIRE a User autocmd with that</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// name; whether it also DISPATCHES the daemon&#39;s `event:` is a separate</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// question (`sse.lua`&#39;s `type_to_action`, wired in `init.lua`). So this</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// checks the catalogue, and `neovimDispatchDerived` below checks the</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// dispatch table, rather than pretending one number means both.</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">///</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// Adding a new event to SseWriter.fs:</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">///   1. Add a match arm in sagefs-vscode/src/LiveTestingListener.fs processEvent</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">///      (or add it to `vscodeKnownGaps` below with a reason, if deliberately deferred)</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">///   2. Add an entry in sagefs.nvim/lua/sagefs/events.lua EVENT_CATALOG, and a</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">///      dispatch entry in its sse.lua `type_to_action` if it is a daemon event</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">///   3. Nothing here to update by hand — both halves are derived. The counts</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">///      below are the only thing that must move, and they are self-describing.</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">// ── Authoritative daemon event list ─────────────────────────────────────────</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// All SSE events the daemon can emit on /events.</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// Composed from SseWriter.allSseEventTypes (22 formatters — item 15a added</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// cohort_matrix/claim_changed/landing_changed; the cohort claim</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// early-warning item added save_observed; roast-8 &#167;2 deleted domain_model,</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// which had zero production callers for the emitter OR its data source)</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// + the unified SseEvent vocabulary&#39;s two channel names (roast-5 &#167;1</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// merged the former SessionEvents.sessionEventType and</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// DaemonStateChange.sseEventType into one classifier).</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">let</span> allDaemonSseEvents <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-title">SseWriter</span>.allSseEventTypes
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">@</span> [ <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">SseEvent</span>.sseEventTypeSession
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">SseEvent</span>.sseEventTypeState ]
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">// ── VS Code handled set — DERIVED from the real source, not hand-typed ──────</span>
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> repoRoot <span class="hljs-symbol">=</span> <span class="hljs-title">RepoPaths</span>.repoPathFull [<span class="hljs-symbol">||</span>]
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> vscodeListenerSourcePath <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;sagefs-vscode&quot;</span>, <span class="hljs-string">&quot;src&quot;</span>, <span class="hljs-string">&quot;LiveTestingListener.fs&quot;</span>)
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// Parse the real `processEvent` function&#39;s match arms out of</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// `LiveTestingListener.fs` source text. Every quoted lowercase_snake string</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// literal appearing right after a `|` inside that function&#39;s body counts as</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// &quot;handled&quot; — including ones inside a nested match on a different</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// discriminant (e.g. the `&quot;session&quot;` case&#39;s inner match on `subtype`);</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// that only widens the derived set with names the daemon never emits as a</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// top-level `eventType`, which is harmless for this check (it only needs</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// every REAL daemon event type to be found in the set, not the reverse).</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-keyword">let</span> extractVscodeProcessEventHandledTypes (source<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-keyword">let</span> startMarker <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;let processEvent (eventType: string) (data: obj) =&quot;</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> endMarker <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;let disconnectFn =&quot;</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">let</span> startIdx <span class="hljs-symbol">=</span> source.<span class="hljs-title">IndexOf</span>(startMarker)
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">let</span> endIdx <span class="hljs-symbol">=</span> source.<span class="hljs-title">IndexOf</span>(endMarker)
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-keyword">match</span> startIdx <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> endIdx <span class="hljs-symbol">&gt;</span> startIdx <span class="hljs-keyword">with</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>      failwithf
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-string">&quot;Could not locate processEvent&#39;s match block in %s (expected to find %s ... %s). \</span>
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-string">       LiveTestingListener.fs&#39;s structure changed — update this extractor to match it.&quot;</span>
<a id="L98"></a><span class="ln">  98</span>        vscodeListenerSourcePath startMarker endMarker
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">let</span> block <span class="hljs-symbol">=</span> source.<span class="hljs-title">Substring</span>(startIdx, endIdx <span class="hljs-symbol">-</span> startIdx)
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(block, <span class="hljs-string">&quot;(?m)^\\s*\\|\\s*\&quot;([a-z][a-z0-9_]*)\&quot;&quot;</span>)
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-comment">/// What `processEvent` ACTUALLY handles today, read straight from source.</span>
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-keyword">let</span> vscodeHandledEventsDerived <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>    vscodeListenerSourcePath
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-symbol">|&gt;</span> extractVscodeProcessEventHandledTypes
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-comment">/// Item 15a shipped the cohort SSE events on the daemon side</span>
<a id="L113"></a><span class="ln"> 113</span>  <span class="hljs-comment">/// (`cohort_matrix` / `claim_changed` / `landing_changed`), and the claim</span>
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// early-warning item shipped `save_observed` — but the VS Code UI for all</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">/// four is a separate, not-yet-landed follow-up (15b/15c). This names that</span>
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// gap explicitly instead of a hand-typed set silently claiming it closed:</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// when a handler lands, remove its name here (the pinning test below will</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-comment">/// force that edit); if a genuinely new daemon event goes unhandled for any</span>
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-comment">/// other reason, it must NOT be added here without a matching comment</span>
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// explaining why — that is exactly the drift this test exists to catch.</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-keyword">let</span> vscodeKnownGaps <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-title">Set</span>.ofList [ <span class="hljs-string">&quot;cohort_matrix&quot;</span>; <span class="hljs-string">&quot;claim_changed&quot;</span>; <span class="hljs-string">&quot;landing_changed&quot;</span>; <span class="hljs-string">&quot;save_observed&quot;</span> ]
<a id="L123"></a><span class="ln"> 123</span>  
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">// ── Neovim half — DERIVED from the real sibling checkout, not hand-typed ─────</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">// sagefs.nvim is a SEPARATE repository that lives as a sibling of this one, so its</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">// files are not under the repo root. It is located at RUNTIME: `SAGEFS_NVIM_DIR` if</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">// set, else `RepoPaths.siblingCheckoutDir`, which looks next to the MAIN checkout —</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">// the repo root&#39;s own parent is not that inside a git worktree. Never a build-time</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">// constant. Both sets below are parsed out of that repo&#39;s Lua source, so a phantom</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">// cannot be asserted here: to claim the plugin handles an event, this file has to</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">// point at a line of real Lua.</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> nvimRepoDir <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_NVIM_DIR&quot;</span> <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RepoPaths</span>.siblingCheckoutDir repoRoot <span class="hljs-string">&quot;sagefs.nvim&quot;</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-symbol">|</span> dir <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> dir
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> nvimEventsPath <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nvimRepoDir, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>, <span class="hljs-string">&quot;events.lua&quot;</span>)
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> nvimSsePath <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nvimRepoDir, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>, <span class="hljs-string">&quot;sse.lua&quot;</span>)
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-comment">/// Every `{ &quot;&lt;event_name&gt;&quot;, &quot;SageFsUserEvent&quot; }` row in events.lua&#39;s</span>
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">/// `EVENT_CATALOG` table. Both strings are captured; only the first is the</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// daemon-facing `event:` name, which is what the parity check needs.</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-keyword">let</span> extractNvimEventCatalogNames (source<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(source, <span class="hljs-string">&quot;\{\\s*\&quot;([a-z][a-z0-9_]*)\&quot;\\s*,\\s*\&quot;SageFs[A-Za-z]+\&quot;&quot;</span>)
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L151"></a><span class="ln"> 151</span>  
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">/// Every `type_to_action` ENTRY as a (wire name -&gt; action) pair. The KEYS are</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">/// what the daemon may put in `event:` — that is the side the parity check</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// needs. The values are the action names init.lua registers handlers under,</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// so a wire name only counts as handled when its action is registered too.</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-keyword">let</span> extractNvimDispatchMap (source<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-keyword">let</span> startMarker <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;local type_to_action = {&quot;</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">let</span> startIdx <span class="hljs-symbol">=</span> source.<span class="hljs-title">IndexOf</span>(startMarker)
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">if</span> startIdx <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span>
<a id="L160"></a><span class="ln"> 160</span>      failwithf
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-string">&quot;Could not locate type_to_action in %s (expected to find %s). sse.lua&#39;s shape \</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-string">       changed — update this extractor to match it.&quot;</span>
<a id="L163"></a><span class="ln"> 163</span>        nvimSsePath startMarker
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">let</span> rest <span class="hljs-symbol">=</span> source.<span class="hljs-title">Substring</span>(startIdx <span class="hljs-symbol">+</span> startMarker.<span class="hljs-title">Length</span>)
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-keyword">let</span> closeIdx <span class="hljs-symbol">=</span> rest.<span class="hljs-title">IndexOf</span>(<span class="hljs-string">&quot;\n  }&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-keyword">let</span> block <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> closeIdx <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> rest.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, closeIdx) <span class="hljs-keyword">else</span> rest
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(block, <span class="hljs-string">&quot;(?m)^\\s*([A-Za-z_][A-Za-z0-9_]*)\\s*=\\s*\&quot;([a-z][a-z0-9_]*)\&quot;&quot;</span>)
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span>
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> (m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>, m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">2</span>].<span class="hljs-title">Value</span>))
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofSeq
<a id="L171"></a><span class="ln"> 171</span>  
<a id="L172"></a><span class="ln"> 172</span>  <span class="hljs-comment">/// Every `{ action = &quot;&lt;x&gt;&quot;` in init.lua&#39;s SSE_HANDLER_DEFS, plus every</span>
<a id="L173"></a><span class="ln"> 173</span>  <span class="hljs-comment">/// `handlers.&lt;name&gt; =` custom handler. Together: the actions the plugin</span>
<a id="L174"></a><span class="ln"> 174</span>  <span class="hljs-comment">/// actually has code for.</span>
<a id="L175"></a><span class="ln"> 175</span>  <span class="hljs-keyword">let</span> extractNvimHandledActions (source<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">let</span> defs <span class="hljs-symbol">=</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(source, <span class="hljs-string">&quot;\\{\\s*action\\s*=\\s*\&quot;([a-z][a-z0-9_]*)\&quot;&quot;</span>)
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-keyword">let</span> custom <span class="hljs-symbol">=</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(source, <span class="hljs-string">&quot;handlers\\.([a-z][a-z0-9_]*)\\s*=\\s*function&quot;</span>)
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-title">Seq</span>.append defs custom <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L185"></a><span class="ln"> 185</span>  
<a id="L186"></a><span class="ln"> 186</span>  <span class="hljs-comment">/// A file of the sagefs.nvim checkout. Read only when a test asks for it, so a missing checkout fails the tests that</span>
<a id="L187"></a><span class="ln"> 187</span>  <span class="hljs-comment">/// need it, saying how to fix it, and does not stop the whole assembly from being discovered. Read at module</span>
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-comment">/// initialisation it did the second: a fresh clone with no plugin next to it ran no test at all, and nothing said why.</span>
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readPluginFile (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> path <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L193"></a><span class="ln"> 193</span>      failwithf
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-string">&quot;sagefs.nvim is not checked out where these tests look (%s is missing). Clone WillEhrendreich/sagefs.nvim next to this repo, or set SAGEFS_NVIM_DIR to its folder.&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>        path
<a id="L196"></a><span class="ln"> 196</span>  
<a id="L197"></a><span class="ln"> 197</span>  <span class="hljs-comment">/// What the plugin&#39;s EVENT_CATALOG really contains, read from its own source.</span>
<a id="L198"></a><span class="ln"> 198</span>  <span class="hljs-keyword">let</span> neovimCatalogDerived <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-keyword">lazy</span> (nvimEventsPath <span class="hljs-symbol">|&gt;</span> readPluginFile <span class="hljs-symbol">|&gt;</span> extractNvimEventCatalogNames)
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> neovimSseSource <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">lazy</span> (readPluginFile nvimSsePath)
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> neovimInitSource <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">lazy</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nvimRepoDir, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>, <span class="hljs-string">&quot;init.lua&quot;</span>) <span class="hljs-symbol">|&gt;</span> readPluginFile)
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// The daemon `event:` names the plugin actually ROUTES to a handler. The</span>
<a id="L207"></a><span class="ln"> 207</span>  <span class="hljs-comment">/// honest &quot;handled&quot; set: a wire name counts only when sse.lua maps it onto an</span>
<a id="L208"></a><span class="ln"> 208</span>  <span class="hljs-comment">/// action AND init.lua registers a handler under that action.</span>
<a id="L209"></a><span class="ln"> 209</span>  <span class="hljs-keyword">let</span> neovimDispatchDerived <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-keyword">lazy</span>
<a id="L211"></a><span class="ln"> 211</span>      (<span class="hljs-keyword">let</span> registered <span class="hljs-symbol">=</span> neovimInitSource.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> extractNvimHandledActions
<a id="L212"></a><span class="ln"> 212</span>       neovimSseSource.<span class="hljs-title">Value</span>
<a id="L213"></a><span class="ln"> 213</span>       <span class="hljs-symbol">|&gt;</span> extractNvimDispatchMap
<a id="L214"></a><span class="ln"> 214</span>       <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L215"></a><span class="ln"> 215</span>       <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (wire, action) <span class="hljs-symbol">-&gt;</span>
<a id="L216"></a><span class="ln"> 216</span>         <span class="hljs-keyword">if</span> registered.<span class="hljs-title">Contains</span> action <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">IsMatch</span>(wire, <span class="hljs-string">&quot;^[a-z][a-z0-9_]*$&quot;</span>) <span class="hljs-keyword">then</span>
<a id="L217"></a><span class="ln"> 217</span>           <span class="hljs-title">Some</span> wire
<a id="L218"></a><span class="ln"> 218</span>         <span class="hljs-keyword">else</span>
<a id="L219"></a><span class="ln"> 219</span>           <span class="hljs-title">None</span>)
<a id="L220"></a><span class="ln"> 220</span>       <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList)
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>  <span class="hljs-comment">/// The daemon&#39;s SSE events that sagefs.nvim does NOT route to a handler — a</span>
<a id="L223"></a><span class="ln"> 223</span>  <span class="hljs-comment">/// real gap in the plugin, named with a reason each. Measured, not asserted:</span>
<a id="L224"></a><span class="ln"> 224</span>  <span class="hljs-comment">/// `neovimDispatchDerived` is read out of the plugin&#39;s own dispatch table, so</span>
<a id="L225"></a><span class="ln"> 225</span>  <span class="hljs-comment">/// an entry here is either true or the set does not match. The pin test</span>
<a id="L226"></a><span class="ln"> 226</span>  <span class="hljs-comment">/// below is what keeps it from growing by accident.</span>
<a id="L227"></a><span class="ln"> 227</span>  <span class="hljs-keyword">let</span> neovimKnownGaps <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">// `eval_started`: a push-only eval decoration. The plugin drives its own</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">// eval lifecycle from the /exec response, so this costs nothing to ignore</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-comment">// — but the daemon does send it, so it is declared rather than assumed away.</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-comment">// `eval_heartbeat` sat beside it until the plugin routed it and rendered the</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-comment">// elapsed time under the output header; a handler landing is what shrinks</span>
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">// this set, which is what the pin below is for.</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-comment">// `diagnosis_ready`: the diagnose() agent&#39;s report. The plugin surfaces</span>
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">// diagnosis through the /diagnostics HTTP route, not the push row.</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-comment">// `live_bindings`: the reflection-walked watch window. The plugin has no</span>
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-comment">// bindings-view UI bound to it yet; it reads bindings from the</span>
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-comment">// bindings_snapshot row instead.</span>
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-title">Set</span>.ofList [ <span class="hljs-string">&quot;eval_started&quot;</span>; <span class="hljs-string">&quot;diagnosis_ready&quot;</span>; <span class="hljs-string">&quot;live_bindings&quot;</span> ]
<a id="L240"></a><span class="ln"> 240</span>  
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-comment">// ── Tests ────────────────────────────────────────────────────────────────────</span>
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L244"></a><span class="ln"> 244</span>  <span class="hljs-keyword">let</span> sseParityTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;SSE Parity&quot;</span> [
<a id="L245"></a><span class="ln"> 245</span>  
<a id="L246"></a><span class="ln"> 246</span>    test <span class="hljs-string">&quot;allDaemonSseEvents contains 26 entries (24 SseWriter + session + state)&quot;</span> {
<a id="L247"></a><span class="ln"> 247</span>      allDaemonSseEvents
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.hasLength <span class="hljs-string">&quot;should have 26 daemon SSE event types&quot;</span> <span class="hljs-number">26</span>
<a id="L249"></a><span class="ln"> 249</span>    }
<a id="L250"></a><span class="ln"> 250</span>  
<a id="L251"></a><span class="ln"> 251</span>    test <span class="hljs-string">&quot;SseWriter.allSseEventTypes contains exactly 24 formatter event types&quot;</span> {
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-title">SseWriter</span>.allSseEventTypes
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.hasLength <span class="hljs-string">&quot;SseWriter exposes 24 event type names&quot;</span> <span class="hljs-number">24</span>
<a id="L254"></a><span class="ln"> 254</span>    }
<a id="L255"></a><span class="ln"> 255</span>  
<a id="L256"></a><span class="ln"> 256</span>    test <span class="hljs-string">&quot;no duplicate entries in allDaemonSseEvents&quot;</span> {
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-keyword">let</span> distinct <span class="hljs-symbol">=</span> allDaemonSseEvents <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct
<a id="L258"></a><span class="ln"> 258</span>      distinct
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.hasLength <span class="hljs-string">&quot;daemon event list has no duplicates&quot;</span> allDaemonSseEvents.<span class="hljs-title">Length</span>
<a id="L260"></a><span class="ln"> 260</span>    }
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>    test <span class="hljs-string">&quot;the extractor actually parsed real match arms out of LiveTestingListener.fs (sanity: a broken extractor must not silently pass)&quot;</span> {
<a id="L263"></a><span class="ln"> 263</span>      (vscodeHandledEventsDerived.<span class="hljs-title">Count</span>, <span class="hljs-number">15</span>)
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThan
<a id="L265"></a><span class="ln"> 265</span>           <span class="hljs-string">&quot;extractVscodeProcessEventHandledTypes found suspiciously few event names — \</span>
<a id="L266"></a><span class="ln"> 266</span>  <span class="hljs-string">          either processEvent&#39;s shape changed (update the start/end markers) or the \</span>
<a id="L267"></a><span class="ln"> 267</span>  <span class="hljs-string">          regex stopped matching; either way this must be investigated, not ignored.&quot;</span>
<a id="L268"></a><span class="ln"> 268</span>    }
<a id="L269"></a><span class="ln"> 269</span>  
<a id="L270"></a><span class="ln"> 270</span>    testList <span class="hljs-string">&quot;VS Code handles every daemon SSE event (derived from real processEvent source), or the gap is explicitly tracked&quot;</span> [
<a id="L271"></a><span class="ln"> 271</span>      <span class="hljs-keyword">for</span> eventType <span class="hljs-keyword">in</span> allDaemonSseEvents <span class="hljs-keyword">do</span>
<a id="L272"></a><span class="ln"> 272</span>        test (sprintf <span class="hljs-string">&quot;VS Code handles &#39;%s&#39;, or it is a named gap in vscodeKnownGaps&quot;</span> eventType) {
<a id="L273"></a><span class="ln"> 273</span>          (vscodeHandledEventsDerived.<span class="hljs-title">Contains</span>(eventType) <span class="hljs-symbol">||</span> vscodeKnownGaps.<span class="hljs-title">Contains</span>(eventType))
<a id="L274"></a><span class="ln"> 274</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue
<a id="L275"></a><span class="ln"> 275</span>               (sprintf
<a id="L276"></a><span class="ln"> 276</span>                 <span class="hljs-string">&quot;Event &#39;%s&#39; is emitted by the daemon but has no handler in LiveTestingListener.fs processEvent \</span>
<a id="L277"></a><span class="ln"> 277</span>  <span class="hljs-string">                (parsed from source), and it is not listed in vscodeKnownGaps either. Add a match arm \</span>
<a id="L278"></a><span class="ln"> 278</span>  <span class="hljs-string">                (even a no-op, to signal conscious handling), or add it to vscodeKnownGaps with a reason.&quot;</span>
<a id="L279"></a><span class="ln"> 279</span>                 eventType)
<a id="L280"></a><span class="ln"> 280</span>        }
<a id="L281"></a><span class="ln"> 281</span>    ]
<a id="L282"></a><span class="ln"> 282</span>  
<a id="L283"></a><span class="ln"> 283</span>    test <span class="hljs-string">&quot;vscodeKnownGaps names exactly the cohort rows still awaiting a VS Code handler (item 15b/15c) — no more, no less&quot;</span> {
<a id="L284"></a><span class="ln"> 284</span>      vscodeKnownGaps
<a id="L285"></a><span class="ln"> 285</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L286"></a><span class="ln"> 286</span>           <span class="hljs-string">&quot;if this fails because the set shrank, a handler landed — great, but also update the comment \</span>
<a id="L287"></a><span class="ln"> 287</span>  <span class="hljs-string">          above vscodeKnownGaps. If it fails because the set grew, a NEW daemon event went unhandled \</span>
<a id="L288"></a><span class="ln"> 288</span>  <span class="hljs-string">          without anyone deciding that was OK — that is a real regression, not a test to relax.&quot;</span>
<a id="L289"></a><span class="ln"> 289</span>           (<span class="hljs-title">Set</span>.ofList [ <span class="hljs-string">&quot;cohort_matrix&quot;</span>; <span class="hljs-string">&quot;claim_changed&quot;</span>; <span class="hljs-string">&quot;landing_changed&quot;</span>; <span class="hljs-string">&quot;save_observed&quot;</span> ])
<a id="L290"></a><span class="ln"> 290</span>    }
<a id="L291"></a><span class="ln"> 291</span>  
<a id="L292"></a><span class="ln"> 292</span>    test <span class="hljs-string">&quot;the Neovim extractors actually parsed real rows out of the plugin (sanity: a broken extractor must not silently pass)&quot;</span> {
<a id="L293"></a><span class="ln"> 293</span>      (neovimCatalogDerived.<span class="hljs-title">Value</span>.<span class="hljs-title">Count</span>, <span class="hljs-number">20</span>)
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThan
<a id="L295"></a><span class="ln"> 295</span>           <span class="hljs-string">&quot;extractNvimEventCatalogNames found suspiciously few event names — either events.lua&#39;s \</span>
<a id="L296"></a><span class="ln"> 296</span>  <span class="hljs-string">          EVENT_CATALOG shape changed (update the regex) or the sibling checkout moved; either way \</span>
<a id="L297"></a><span class="ln"> 297</span>  <span class="hljs-string">          this must be investigated, not ignored.&quot;</span>
<a id="L298"></a><span class="ln"> 298</span>      (neovimDispatchDerived.<span class="hljs-title">Value</span>.<span class="hljs-title">Count</span>, <span class="hljs-number">10</span>)
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThan
<a id="L300"></a><span class="ln"> 300</span>           <span class="hljs-string">&quot;extractNvimDispatchActions ∩ extractNvimHandledActions found suspiciously few names — \</span>
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-string">          sse.lua&#39;s type_to_action or init.lua&#39;s SSE_HANDLER_DEFS shape changed.&quot;</span>
<a id="L302"></a><span class="ln"> 302</span>    }
<a id="L303"></a><span class="ln"> 303</span>  
<a id="L304"></a><span class="ln"> 304</span>    testList <span class="hljs-string">&quot;Neovim handles every daemon SSE event (derived from the real sagefs.nvim source), or the gap is explicitly tracked&quot;</span> [
<a id="L305"></a><span class="ln"> 305</span>      <span class="hljs-keyword">for</span> eventType <span class="hljs-keyword">in</span> allDaemonSseEvents <span class="hljs-keyword">do</span>
<a id="L306"></a><span class="ln"> 306</span>        test (sprintf <span class="hljs-string">&quot;Neovim handles &#39;%s&#39;, or it is a named gap in neovimKnownGaps&quot;</span> eventType) {
<a id="L307"></a><span class="ln"> 307</span>          (neovimDispatchDerived.<span class="hljs-title">Value</span>.<span class="hljs-title">Contains</span>(eventType) <span class="hljs-symbol">||</span> neovimKnownGaps.<span class="hljs-title">Contains</span>(eventType))
<a id="L308"></a><span class="ln"> 308</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue
<a id="L309"></a><span class="ln"> 309</span>               (sprintf
<a id="L310"></a><span class="ln"> 310</span>                 <span class="hljs-string">&quot;Event &#39;%s&#39; is emitted by the daemon but sagefs.nvim routes it nowhere: sse.lua&#39;s \</span>
<a id="L311"></a><span class="ln"> 311</span>  <span class="hljs-string">                type_to_action maps no wire name onto it, or init.lua registers no handler for the \</span>
<a id="L312"></a><span class="ln"> 312</span>  <span class="hljs-string">                action it maps to. Add the dispatch entry (and the handler) in that repo, or add \</span>
<a id="L313"></a><span class="ln"> 313</span>  <span class="hljs-string">                &#39;%s&#39; to neovimKnownGaps with a reason.&quot;</span>
<a id="L314"></a><span class="ln"> 314</span>                 eventType eventType)
<a id="L315"></a><span class="ln"> 315</span>        }
<a id="L316"></a><span class="ln"> 316</span>    ]
<a id="L317"></a><span class="ln"> 317</span>  
<a id="L318"></a><span class="ln"> 318</span>    test <span class="hljs-string">&quot;the hand-kept Neovim mirror&#39;s retired names are gone: nothing asserts daemon coverage for an event no emitter produces&quot;</span> {
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-comment">// The old hand-kept `neovimHandledEvents` listed 23 event names that NO</span>
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-comment">// F# source emits — a graveyard of retired daemon events kept as if it</span>
<a id="L321"></a><span class="ln"> 321</span>      <span class="hljs-comment">// were live coverage. The per-event test only ever walked</span>
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-comment">// `allDaemonSseEvents` (daemon -&gt; mirror), so every one of those phantoms</span>
<a id="L323"></a><span class="ln"> 323</span>      <span class="hljs-comment">// was invisible: the mirror could claim to handle events that do not</span>
<a id="L324"></a><span class="ln"> 324</span>      <span class="hljs-comment">// exist and the gate stayed green.</span>
<a id="L325"></a><span class="ln"> 325</span>      <span class="hljs-comment">//</span>
<a id="L326"></a><span class="ln"> 326</span>      <span class="hljs-comment">// `test_run_completed` was the sharpest case, and this list is why: the</span>
<a id="L327"></a><span class="ln"> 327</span>      <span class="hljs-comment">// formatter existed, the registry entry existed, and NO emitter produced the</span>
<a id="L328"></a><span class="ln"> 328</span>      <span class="hljs-comment">// event — `grep -rn &quot;test_run_completed&quot; --include=*.fs` resolved to this</span>
<a id="L329"></a><span class="ln"> 329</span>      <span class="hljs-comment">// file alone. Registering the name therefore demanded handler coverage for</span>
<a id="L330"></a><span class="ln"> 330</span>      <span class="hljs-comment">// an event no client could ever receive. It is now genuinely emitted (the</span>
<a id="L331"></a><span class="ln"> 331</span>      <span class="hljs-comment">// daemon publishes it once per finished run, gated on a real transition), so</span>
<a id="L332"></a><span class="ln"> 332</span>      <span class="hljs-comment">// it has left this list for the same reason it was on it: an event the</span>
<a id="L333"></a><span class="ln"> 333</span>      <span class="hljs-comment">// daemon does not emit must never be claimed as coverage.</span>
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-comment">//</span>
<a id="L335"></a><span class="ln"> 335</span>      <span class="hljs-comment">// The rot is now impossible to reintroduce by hand (both halves are</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-comment">// derived), so this pins the DIRECTION that matters: an event the daemon</span>
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-comment">// does not emit must never enter `allDaemonSseEvents`, because every</span>
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-comment">// coverage test here is walked FROM that list. A phantom there would</span>
<a id="L339"></a><span class="ln"> 339</span>      <span class="hljs-comment">// demand handler coverage nobody can provide.</span>
<a id="L340"></a><span class="ln"> 340</span>      <span class="hljs-keyword">let</span> emitted <span class="hljs-symbol">=</span> allDaemonSseEvents <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L341"></a><span class="ln"> 341</span>      <span class="hljs-keyword">let</span> retired <span class="hljs-symbol">=</span>
<a id="L342"></a><span class="ln"> 342</span>        [ <span class="hljs-string">&quot;test_run_started&quot;</span>
<a id="L343"></a><span class="ln"> 343</span>          <span class="hljs-string">&quot;test_passed&quot;</span>
<a id="L344"></a><span class="ln"> 344</span>          <span class="hljs-string">&quot;test_failed&quot;</span>
<a id="L345"></a><span class="ln"> 345</span>          <span class="hljs-string">&quot;test_state&quot;</span>
<a id="L346"></a><span class="ln"> 346</span>          <span class="hljs-string">&quot;connected&quot;</span>
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-string">&quot;disconnected&quot;</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-string">&quot;warmup_context&quot;</span>
<a id="L349"></a><span class="ln"> 349</span>          <span class="hljs-string">&quot;warmup_completed&quot;</span>
<a id="L350"></a><span class="ln"> 350</span>          <span class="hljs-string">&quot;hotreload_snapshot&quot;</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-string">&quot;hot_reload_triggered&quot;</span>
<a id="L352"></a><span class="ln"> 352</span>          <span class="hljs-string">&quot;providers_detected&quot;</span>
<a id="L353"></a><span class="ln"> 353</span>          <span class="hljs-string">&quot;test_recovery_needed&quot;</span>
<a id="L354"></a><span class="ln"> 354</span>          <span class="hljs-string">&quot;coverage_updated&quot;</span>
<a id="L355"></a><span class="ln"> 355</span>          <span class="hljs-string">&quot;reconnecting&quot;</span>
<a id="L356"></a><span class="ln"> 356</span>          <span class="hljs-string">&quot;run_tests_requested&quot;</span> ]
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-keyword">let</span> leaked <span class="hljs-symbol">=</span> retired <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.contains e emitted)
<a id="L358"></a><span class="ln"> 358</span>      leaked
<a id="L359"></a><span class="ln"> 359</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L360"></a><span class="ln"> 360</span>           (sprintf
<a id="L361"></a><span class="ln"> 361</span>             <span class="hljs-string">&quot;These retired daemon events must NOT be in allDaemonSseEvents — no emitter produces \</span>
<a id="L362"></a><span class="ln"> 362</span>  <span class="hljs-string">            them, so they are not daemon coverage. Leaked: %s&quot;</span>
<a id="L363"></a><span class="ln"> 363</span>             (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span> leaked))
<a id="L364"></a><span class="ln"> 364</span>           ([]<span class="hljs-symbol">:</span> string list)
<a id="L365"></a><span class="ln"> 365</span>    }
<a id="L366"></a><span class="ln"> 366</span>  
<a id="L367"></a><span class="ln"> 367</span>    test <span class="hljs-string">&quot;every daemon event the plugin does not route is a NAMED gap, and the set is pinned&quot;</span> {
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-comment">// `neovimKnownGaps` is the plugin&#39;s honest, hand-written list of daemon</span>
<a id="L369"></a><span class="ln"> 369</span>      <span class="hljs-comment">// events it does not route. Each entry is a real gap, so the pin is</span>
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-comment">// &quot;exactly these three&quot;: shrink it when a handler lands, and never grow it</span>
<a id="L371"></a><span class="ln"> 371</span>      <span class="hljs-comment">// silently — a new unrouted daemon event must be a decision, not an</span>
<a id="L372"></a><span class="ln"> 372</span>      <span class="hljs-comment">// accident. (`eval_heartbeat` left this list when the plugin started</span>
<a id="L373"></a><span class="ln"> 373</span>      <span class="hljs-comment">// routing it; that shrink is the pin doing its job.)</span>
<a id="L374"></a><span class="ln"> 374</span>      neovimKnownGaps
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L376"></a><span class="ln"> 376</span>           <span class="hljs-string">&quot;a handler landed (delete it here) or a NEW daemon event went unrouted without anyone \</span>
<a id="L377"></a><span class="ln"> 377</span>  <span class="hljs-string">          deciding that was OK (a real gap, not a test to relax)&quot;</span>
<a id="L378"></a><span class="ln"> 378</span>           (<span class="hljs-title">Set</span>.ofList [ <span class="hljs-string">&quot;eval_started&quot;</span>; <span class="hljs-string">&quot;diagnosis_ready&quot;</span>; <span class="hljs-string">&quot;live_bindings&quot;</span> ])
<a id="L379"></a><span class="ln"> 379</span>    }
<a id="L380"></a><span class="ln"> 380</span>  
<a id="L381"></a><span class="ln"> 381</span>    test <span class="hljs-string">&quot;the derived Neovim dispatch set covers every daemon event except the three named gaps&quot;</span> {
<a id="L382"></a><span class="ln"> 382</span>      allDaemonSseEvents
<a id="L383"></a><span class="ln"> 383</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (neovimDispatchDerived.<span class="hljs-title">Value</span>.<span class="hljs-title">Contains</span> <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-keyword">not</span>)
<a id="L384"></a><span class="ln"> 384</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L385"></a><span class="ln"> 385</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L386"></a><span class="ln"> 386</span>           <span class="hljs-string">&quot;these daemon events are emitted but the plugin routes none of them&quot;</span>
<a id="L387"></a><span class="ln"> 387</span>           neovimKnownGaps
<a id="L388"></a><span class="ln"> 388</span>    }
<a id="L389"></a><span class="ln"> 389</span>  
<a id="L390"></a><span class="ln"> 390</span>    test <span class="hljs-string">&quot;vscodeHandledEventsDerived superset check — no typos in the derived set&quot;</span> {
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-comment">// Ensure every entry the extractor found is a valid lowercase_snake_case string —</span>
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-comment">// guards against the regex accidentally matching a non-event string literal.</span>
<a id="L393"></a><span class="ln"> 393</span>      vscodeHandledEventsDerived
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.iter (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L395"></a><span class="ln"> 395</span>        <span class="hljs-keyword">let</span> valid <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">IsMatch</span>(e, <span class="hljs-string">&quot;^[a-z][a-z0-9_]*$&quot;</span>)
<a id="L396"></a><span class="ln"> 396</span>        valid <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue (sprintf <span class="hljs-string">&quot;VS Code derived event &#39;%s&#39; should be lowercase_snake_case&quot;</span> e))
<a id="L397"></a><span class="ln"> 397</span>    }
<a id="L398"></a><span class="ln"> 398</span>  
<a id="L399"></a><span class="ln"> 399</span>    test <span class="hljs-string">&quot;neovim derived sets superset check — no typos in the derived sets&quot;</span> {
<a id="L400"></a><span class="ln"> 400</span>      <span class="hljs-title">Set</span>.iter
<a id="L401"></a><span class="ln"> 401</span>        (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L402"></a><span class="ln"> 402</span>          <span class="hljs-keyword">let</span> valid <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">IsMatch</span>(e, <span class="hljs-string">&quot;^[a-z][a-z0-9_]*$&quot;</span>)
<a id="L403"></a><span class="ln"> 403</span>          valid <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue (sprintf <span class="hljs-string">&quot;Neovim event &#39;%s&#39; should be lowercase_snake_case&quot;</span> e))
<a id="L404"></a><span class="ln"> 404</span>        (<span class="hljs-title">Set</span>.union neovimCatalogDerived.<span class="hljs-title">Value</span> neovimDispatchDerived.<span class="hljs-title">Value</span>)
<a id="L405"></a><span class="ln"> 405</span>    }
<a id="L406"></a><span class="ln"> 406</span>  
<a id="L407"></a><span class="ln"> 407</span>    test <span class="hljs-string">&quot;adding new daemon event requires updating this test (self-documenting)&quot;</span> {
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-comment">// If this count changes, a developer added a new SSE event. The two</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-comment">// handler sets are derived, so nothing hand-kept needs editing — but the</span>
<a id="L410"></a><span class="ln"> 410</span>      <span class="hljs-comment">// vscode/neovim gap tests will fail if neither extension handles it, and</span>
<a id="L411"></a><span class="ln"> 411</span>      <span class="hljs-comment">// that failure is the point.</span>
<a id="L412"></a><span class="ln"> 412</span>      allDaemonSseEvents.<span class="hljs-title">Length</span>
<a id="L413"></a><span class="ln"> 413</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L414"></a><span class="ln"> 414</span>           <span class="hljs-string">&quot;if this fails, you added a daemon SSE event - the VS Code and Neovim coverage tests above \</span>
<a id="L415"></a><span class="ln"> 415</span>  <span class="hljs-string">           will tell you whether either extension handles it&quot;</span>
<a id="L416"></a><span class="ln"> 416</span>           <span class="hljs-number">26</span>
<a id="L417"></a><span class="ln"> 417</span>    }
<a id="L418"></a><span class="ln"> 418</span>  ]
<a id="L419"></a><span class="ln"> 419</span>  
<a id="L420"></a><span class="ln"> 420</span>  <span class="hljs-keyword">do</span> <span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">Ratchet</span>.register <span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">Ratchet</span>.<span class="hljs-title">Invariant</span> sseParityTests <span class="hljs-symbol">|&gt;</span> ignore
<a id="L421"></a><span class="ln"> 421</span>  
<a id="L422"></a><span class="ln"> 422</span>  <span class="hljs-comment">// ── Live-testing wire values: every value the daemon can send, each client can read ─────────────────────────</span>
<a id="L423"></a><span class="ln"> 423</span>  <span class="hljs-comment">// A row status the editor cannot parse falls through to its catch-all, and a quarantined row read as &quot;unknown</span>
<a id="L424"></a><span class="ln"> 424</span>  <span class="hljs-comment">// status&quot; says less than the daemon did. The cases are read from the server&#39;s own union, never typed here.</span>
<a id="L425"></a><span class="ln"> 425</span>  
<a id="L426"></a><span class="ln"> 426</span>  <span class="hljs-comment">/// The quoted literals matched at the start of a match arm inside one function&#39;s body.</span>
<a id="L427"></a><span class="ln"> 427</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> matchArmLiterals (source<span class="hljs-symbol">:</span> string) (startMarker<span class="hljs-symbol">:</span> string) (endMarker<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L428"></a><span class="ln"> 428</span>    <span class="hljs-keyword">let</span> startIdx <span class="hljs-symbol">=</span> source.<span class="hljs-title">IndexOf</span>(startMarker<span class="hljs-symbol">:</span> string)
<a id="L429"></a><span class="ln"> 429</span>    <span class="hljs-keyword">let</span> endIdx <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> startIdx <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> source.<span class="hljs-title">IndexOf</span>(endMarker, startIdx) <span class="hljs-keyword">else</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L430"></a><span class="ln"> 430</span>    <span class="hljs-keyword">match</span> startIdx <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> endIdx <span class="hljs-symbol">&gt;</span> startIdx <span class="hljs-keyword">with</span>
<a id="L431"></a><span class="ln"> 431</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Could not find %s ... %s; the client&#39;s source changed shape, so update the markers&quot;</span> startMarker endMarker
<a id="L432"></a><span class="ln"> 432</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L433"></a><span class="ln"> 433</span>      <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(source.<span class="hljs-title">Substring</span>(startIdx, endIdx <span class="hljs-symbol">-</span> startIdx), <span class="hljs-string">&quot;(?m)^\\s*\\|\\s*\&quot;([A-Za-z_]+)\&quot;&quot;</span>)
<a id="L434"></a><span class="ln"> 434</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span>
<a id="L435"></a><span class="ln"> 435</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L436"></a><span class="ln"> 436</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L437"></a><span class="ln"> 437</span>  
<a id="L438"></a><span class="ln"> 438</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rowStatusCases <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L439"></a><span class="ln"> 439</span>    <span class="hljs-title">Microsoft</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">FSharpType</span>.<span class="hljs-title">GetUnionCases</span>(typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunStatus</span><span class="hljs-symbol">&gt;</span>)
<a id="L440"></a><span class="ln"> 440</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Name</span>)
<a id="L441"></a><span class="ln"> 441</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L442"></a><span class="ln"> 442</span>  
<a id="L443"></a><span class="ln"> 443</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L444"></a><span class="ln"> 444</span>  <span class="hljs-keyword">let</span> liveTestingWireValueParity <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Live-testing wire values reach both editors&quot;</span> [
<a id="L445"></a><span class="ln"> 445</span>    test <span class="hljs-string">&quot;VS Code parses every row status the daemon can send&quot;</span> {
<a id="L446"></a><span class="ln"> 446</span>      <span class="hljs-keyword">let</span> parsed <span class="hljs-symbol">=</span> matchArmLiterals (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> vscodeListenerSourcePath) <span class="hljs-string">&quot;let parseTestResult&quot;</span> <span class="hljs-string">&quot;let durationMs&quot;</span>
<a id="L447"></a><span class="ln"> 447</span>      <span class="hljs-title">Set</span>.difference rowStatusCases parsed
<a id="L448"></a><span class="ln"> 448</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;these TestRunStatus cases fall through to the listener&#39;s catch-all&quot;</span>
<a id="L449"></a><span class="ln"> 449</span>    }
<a id="L450"></a><span class="ln"> 450</span>  
<a id="L451"></a><span class="ln"> 451</span>    test <span class="hljs-string">&quot;Neovim accepts every row status the daemon can send&quot;</span> {
<a id="L452"></a><span class="ln"> 452</span>      <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span> readPluginFile (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nvimRepoDir, <span class="hljs-string">&quot;lua&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>, <span class="hljs-string">&quot;testing.lua&quot;</span>))
<a id="L453"></a><span class="ln"> 453</span>      <span class="hljs-keyword">let</span> startIdx <span class="hljs-symbol">=</span> source.<span class="hljs-title">IndexOf</span> <span class="hljs-string">&quot;M.VALID_TEST_STATUSES = {&quot;</span>
<a id="L454"></a><span class="ln"> 454</span>      <span class="hljs-keyword">let</span> block <span class="hljs-symbol">=</span> source.<span class="hljs-title">Substring</span>(startIdx, source.<span class="hljs-title">IndexOf</span>(<span class="hljs-string">&quot;}&quot;</span>, startIdx) <span class="hljs-symbol">-</span> startIdx)
<a id="L455"></a><span class="ln"> 455</span>      <span class="hljs-keyword">let</span> accepted <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(block, <span class="hljs-string">&quot;(?m)^\\s*([A-Za-z]+)\\s*=\\s*true&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L456"></a><span class="ln"> 456</span>      <span class="hljs-title">Set</span>.difference rowStatusCases accepted
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;these TestRunStatus cases are invalid statuses to the plugin&quot;</span>
<a id="L458"></a><span class="ln"> 458</span>    }
<a id="L459"></a><span class="ln"> 459</span>  ]
<a id="L460"></a><span class="ln"> 460</span>  
<a id="L461"></a><span class="ln"> 461</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L462"></a><span class="ln"> 462</span>  <span class="hljs-keyword">let</span> selectionPrecisionParity <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Every selection precision the daemon can send reaches VS Code&quot;</span> [
<a id="L463"></a><span class="ln"> 463</span>    test <span class="hljs-string">&quot;VS Code parses every SelectionPrecision wire value the daemon writes&quot;</span> {
<a id="L464"></a><span class="ln"> 464</span>      <span class="hljs-keyword">let</span> sent <span class="hljs-symbol">=</span>
<a id="L465"></a><span class="ln"> 465</span>        <span class="hljs-title">Microsoft</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">FSharpType</span>.<span class="hljs-title">GetUnionCases</span>(typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SelectionPrecision</span><span class="hljs-symbol">&gt;</span>)
<a id="L466"></a><span class="ln"> 466</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L467"></a><span class="ln"> 467</span>          <span class="hljs-title">Microsoft</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">Reflection</span>.<span class="hljs-title">FSharpValue</span>.<span class="hljs-title">MakeUnion</span>(c, [<span class="hljs-symbol">||</span>]) <span class="hljs-symbol">:?&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SelectionPrecision</span>
<a id="L468"></a><span class="ln"> 468</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingDecision</span>.precisionToWireValue)
<a id="L469"></a><span class="ln"> 469</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L470"></a><span class="ln"> 470</span>      <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> vscodeListenerSourcePath
<a id="L471"></a><span class="ln"> 471</span>      <span class="hljs-keyword">let</span> startIdx <span class="hljs-symbol">=</span> source.<span class="hljs-title">IndexOf</span> <span class="hljs-string">&quot;let parseSelectionPrecision&quot;</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-keyword">let</span> block <span class="hljs-symbol">=</span> source.<span class="hljs-title">Substring</span>(startIdx, source.<span class="hljs-title">IndexOf</span>(<span class="hljs-string">&quot;let parseFreshnessTrust&quot;</span>, startIdx) <span class="hljs-symbol">-</span> startIdx)
<a id="L473"></a><span class="ln"> 473</span>      <span class="hljs-keyword">let</span> parsed <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(block, <span class="hljs-string">&quot;(?m)^\\s*\\|\\s*\&quot;([a-z_]+)\&quot;&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.cast<span class="hljs-symbol">&lt;</span><span class="hljs-title">Match</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L474"></a><span class="ln"> 474</span>      <span class="hljs-title">Set</span>.difference sent parsed
<a id="L475"></a><span class="ln"> 475</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;a precision VS Code cannot parse makes the whole decision None, and the tooltip says nothing&quot;</span>
<a id="L476"></a><span class="ln"> 476</span>    }
<a id="L477"></a><span class="ln"> 477</span>  ]
<a id="L478"></a><span class="ln"> 478</span>  
</pre></body></html>