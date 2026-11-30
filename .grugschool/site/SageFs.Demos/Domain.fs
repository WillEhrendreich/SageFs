<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Demos/Domain.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Demos/Domain.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The pure domain model for `sagefs-demos` (demo-gif-plan.md &#167;5, &#167;6.1).</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Everything here is data: no IO, no process/socket/file access. The only</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// impure edge in the whole tool is `DemoRuntime` at the bottom of this file</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// (a record of functions injected at the edge, mirroring the</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// `SessionManagerRuntime` pattern already used by the daemon). Every closed</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// vocabulary is a discriminated union with `[&lt;RequireQualifiedAccess&gt;]`</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// (matching &#167;3&#39;s &quot;no magic strings&quot; doctrine); a `bool` is never used to</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// carry domain state (see `Pressed` below instead of a raw flag).</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// This is the Wave-1 skeleton: types compile and the &#167;6.1 worked example</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// constructs correctly, but every *planner* that turns these types into a</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// plan is a `failwith &quot;TODO: ... — Wave 2&quot;` stub in its own file.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Domain</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">// Geometry, seeds and timing primitives — no dependencies on anything below.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// A point on the virtual screen, in pixels.</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Point</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">X</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Y</span><span class="hljs-symbol">:</span> int }
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// An axis-aligned rectangle on the virtual screen, in pixels.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Rect</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">X</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Y</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">W</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">H</span><span class="hljs-symbol">:</span> int }
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// A `Rect` that came from resolving a `Target` through a live actor (&#167;3:</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// &quot;a `ResolvedTarget` is a screen rect that came from a live actor, never a</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// guess&quot;). Kept as a distinct name — not a fresh `Rect` construction — so a</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// call site cannot silently substitute a made-up rectangle for one an actor</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// actually measured.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// TODO(shape): currently a type abbreviation; promote to a single-case</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// wrapper if Wave 2 needs the compiler to reject an unresolved `Rect` at a</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// `ScreenRect`-typed call site.</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ScreenRect</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Rect</span>
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// The virtual screen&#39;s resolution (&#167;4.5: `Xvfb :99 -screen 0 1280x720x24`).</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Screen</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Width</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Height</span><span class="hljs-symbol">:</span> int }
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// A target position expressed as a fraction (0.0–1.0) of an actor&#39;s own</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// window, used for `Target.AppWindowPoint` where no semantic DOM/API target</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// exists (e.g. a point inside the Raylib window).</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RelativePoint</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Fx</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">Fy</span><span class="hljs-symbol">:</span> float }
<a id="L43"></a><span class="ln">  43</span>  
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// A deterministic seed driving `Motion`/`Cadence`, always derived from a</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// scenario id (&#167;9 &quot;Seeds&quot;) so a run is identical every time and different</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// per scenario.</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Seed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Seed</span> <span class="hljs-keyword">of</span> uint64
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// A delay between two input events, in milliseconds.</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Delay</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Delay</span> <span class="hljs-keyword">of</span> int
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// A native X11 keycode (8–255), resolved from a `Key` via a live server&#39;s</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// `KeyboardMapping` (&#167;4.3) — never hard-coded, since keymaps are per-layout.</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">KeyCode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">KeyCode</span> <span class="hljs-keyword">of</span> int
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// A mouse button, delivered via XTEST (&#167;4.3).</span>
<a id="L57"></a><span class="ln">  57</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Button</span> <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Left</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Middle</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Right</span>
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// Whether a button or key is going down or coming back up. A DU instead of</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// a raw `bool` per doctrine: `true`/`false` at a call site reads as noise,</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// `Pressed.Down`/`Pressed.Up` reads as what actually happened on the wire.</span>
<a id="L66"></a><span class="ln">  66</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Pressed</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Down</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Up</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// A git-blob-style content hash, used by the fingerprint machinery (&#167;4.10).</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Digest</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Digest</span> <span class="hljs-keyword">of</span> string
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// The Xvfb display a cell&#39;s apps draw onto (e.g. &quot;:99&quot;). Every cell gets a</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// private `/tmp`, so every cell can reuse the same display name (&#167;4.1)</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// without colliding.</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Display</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Display</span> <span class="hljs-keyword">of</span> string
<a id="L78"></a><span class="ln">  78</span>  
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">// The closed vocabularies from &#167;5.</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Client</span> <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Dashboard</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">VsCode</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Neovim</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// The Agent/MCP actor&#39;s own on-screen viz page (demo-actors-plan.md</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// &#167;2.4) — added here (the plan&#39;s own &#167;0 overview text only lists three,</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// written before this island&#39;s analysis) because `Scenario.Client` is a</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// required field and `agent-mcp` is not filmed through any editor: it has</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// no ClickThenTypeThenClick, no DOM, only a real MCP transcript. Additive</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">/// only — no existing case changed.</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Agent</span>
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Client</span> <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-comment">/// Every editor client a HOT-RELOAD scenario can be filmed through (&#167;6&#39;s</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// &quot;3 clients &#215; 3 runnable samples = 9 hot-reload scenarios&quot; comprehension</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-comment">/// — `DomainTests.fs` pins this exact count). Deliberately excludes</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-comment">/// `Client.Agent`: the Agent/MCP actor authors no hot-reload scenarios at</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">/// all (demo-actors-plan.md &#167;2.4 lists exactly one scenario, `agent-mcp`,</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">/// outside the hot-reload matrix entirely) — including it here would</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// silently inflate that matrix to 12 pairs with 3 non-existent</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// &quot;hr-*-agent-*&quot; scenarios this actor never builds.</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">Client</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-title">Client</span>.<span class="hljs-title">Dashboard</span>; <span class="hljs-title">Client</span>.<span class="hljs-title">VsCode</span>; <span class="hljs-title">Client</span>.<span class="hljs-title">Neovim</span> ]
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">AppKind</span> <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Web</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Raylib</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Console</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoApp</span>
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Capability</span> <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HotReload</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTesting</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Repl</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Sessions</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Agent</span>
<a id="L121"></a><span class="ln"> 121</span>  
<a id="L122"></a><span class="ln"> 122</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Sample</span> <span class="hljs-symbol">=</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WebappDatastar</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RaylibGame</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ConsoleTicker</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FromCSharp</span>
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Sample</span> <span class="hljs-symbol">=</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// Samples a `HotReload` scenario can actually edit-and-rerun live (&#167;6:</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// &quot;9 hot-reload&quot; = 3 clients &#215; these 3 samples). `FromCSharp` is used only</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// by the live-testing scenarios, fixed per client, so it is excluded here.</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">let</span> runnable <span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-title">Sample</span>.<span class="hljs-title">WebappDatastar</span>; <span class="hljs-title">Sample</span>.<span class="hljs-title">RaylibGame</span>; <span class="hljs-title">Sample</span>.<span class="hljs-title">ConsoleTicker</span> ]
<a id="L134"></a><span class="ln"> 134</span>  
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// The sample&#39;s real project directory, relative to the repo root — a</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// scenario that wants to show SageFs opening a REAL project (&#167;10: not a</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// bare Quick Start temp session, which has nothing to auto-open and</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// nothing to eval against the project&#39;s own code) resolves this and</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">/// hands it to `Runtime.fs`, the one place with a `repoRoot` to make it</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">/// absolute. Exhaustive over every `Sample` case so a new sample can never</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// silently have no real directory to point a session at.</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> relativePath (sample<span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-keyword">match</span> sample <span class="hljs-keyword">with</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Sample</span>.<span class="hljs-title">WebappDatastar</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;samples/demos/SageFs.Samples.WebappDatastar&quot;</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Sample</span>.<span class="hljs-title">RaylibGame</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;samples/demos/SageFs.Samples.RaylibGame&quot;</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Sample</span>.<span class="hljs-title">ConsoleTicker</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;samples/demos/SageFs.Samples.ConsoleTicker&quot;</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Sample</span>.<span class="hljs-title">FromCSharp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;samples/from-csharp/SageFs.Samples.FromCSharp&quot;</span>
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// The sample project&#39;s own `.fsproj` file name — every real sample</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// directory names its lone `.fsproj` identically to its own containing</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// directory (confirmed directly: `find samples -name &#39;*.fsproj&#39;` — e.g.</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// `samples/demos/SageFs.Samples.WebappDatastar/</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// SageFs.Samples.WebappDatastar.fsproj`), so this is DERIVED from</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// `relativePath`&#39;s own last segment rather than a second literal per case</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// that could silently drift from the first. Used to build the argument</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// `sagefs.nvim`&#39;s non-interactive `:SageFsCreateSession &lt;project&gt;`</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// (commit 90bc3f41) wants — a path RELATIVE to nvim&#39;s own `getcwd()`,</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// which `Runtime.fs`&#39;s Neovim wiring sets to this exact sample directory</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// (`CellAgent.fs`&#39;s `Neovim.launch ... plan.WorkspaceDir`).</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-keyword">let</span> projectFileName (sample<span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L161"></a><span class="ln"> 161</span>      (relativePath sample).<span class="hljs-title">Split</span>(&#39;<span class="hljs-symbol">/</span>&#39;) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.last <span class="hljs-symbol">|&gt;</span> sprintf <span class="hljs-string">&quot;%s.fsproj&quot;</span>
<a id="L162"></a><span class="ln"> 162</span>  
<a id="L163"></a><span class="ln"> 163</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LayoutTemplate</span> <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EditorLeft</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EditorFull</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardOnly</span>
<a id="L168"></a><span class="ln"> 168</span>  
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-comment">/// An actor is one thing the runner controls inside a cell: an editor, the</span>
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-comment">/// dashboard, the app under test, or a scripted agent. Distinct from `Client`</span>
<a id="L171"></a><span class="ln"> 171</span>  <span class="hljs-comment">/// because a scenario always has exactly one `Client` (the editor &quot;on</span>
<a id="L172"></a><span class="ln"> 172</span>  <span class="hljs-comment">/// camera&quot;) but a `Layout`/`ScenarioPlan` places *every* actor in the cell.</span>
<a id="L173"></a><span class="ln"> 173</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L174"></a><span class="ln"> 174</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ActorId</span> <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Dashboard</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">VsCode</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Neovim</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">App</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Agent</span>
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-comment">/// A scenario&#39;s stable, derived identity — never typed by hand (&#167;5, &#167;6.1).</span>
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-comment">/// Private so the only way to get one is `ScenarioId.derive`.</span>
<a id="L183"></a><span class="ln"> 183</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ScenarioId</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">ScenarioId</span> <span class="hljs-keyword">of</span> string
<a id="L184"></a><span class="ln"> 184</span>  
<a id="L185"></a><span class="ln"> 185</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ScenarioId</span> <span class="hljs-symbol">=</span>
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> capabilityToken (capability<span class="hljs-symbol">:</span> <span class="hljs-title">Capability</span>) <span class="hljs-symbol">=</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-keyword">match</span> capability <span class="hljs-keyword">with</span>
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">HotReload</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hr&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;lt&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Repl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;repl&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Sessions</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;sessions&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Agent</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;agent&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> clientToken (client<span class="hljs-symbol">:</span> <span class="hljs-title">Client</span>) <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-keyword">match</span> client <span class="hljs-keyword">with</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Client</span>.<span class="hljs-title">Dashboard</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;dashboard&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Client</span>.<span class="hljs-title">VsCode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;vscode&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Client</span>.<span class="hljs-title">Neovim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;neovim&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Client</span>.<span class="hljs-title">Agent</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;agent&quot;</span>
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> appToken (appKind<span class="hljs-symbol">:</span> <span class="hljs-title">AppKind</span>) <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-keyword">match</span> appKind <span class="hljs-keyword">with</span>
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AppKind</span>.<span class="hljs-title">Web</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;web&quot;</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AppKind</span>.<span class="hljs-title">Raylib</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;raylib&quot;</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AppKind</span>.<span class="hljs-title">Console</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;console&quot;</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AppKind</span>.<span class="hljs-title">NoApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-comment">/// Derives the kebab-case scenario id from the three facets that define a</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// scenario. &#167;5 gives only the function&#39;s signature and &#167;6.1/&#167;6 give six</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// worked outputs, not the algorithm — this is the shape inferred to</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-comment">/// reproduce all six exactly:</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-comment">///   &quot;hr-dashboard-vscode-web&quot;    (HotReload, VsCode,  Web)</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">///   &quot;hr-neovim-neovim-raylib&quot;    (HotReload, Neovim,  Raylib)</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-comment">///   &quot;hr-dashboard-vscode-console&quot;(HotReload, VsCode,  Console)</span>
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-comment">///   &quot;lt-vscode&quot;                  (LiveTesting, VsCode, NoApp)</span>
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-comment">///   &quot;repl-neovim&quot;                (Repl, Neovim, NoApp)</span>
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">///   &quot;sessions-dashboard&quot;         (Sessions, Dashboard, NoApp)</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// TODO(shape): a `HotReload` scenario names both a &quot;narrator&quot; pane (the</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// SageFs dashboard, unless the client itself IS Neovim — its own</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// statusline narrates instead) and the app kind, because those demos show</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-comment">/// a separate app pane; every other capability has no app pane</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-comment">/// (`AppKind.NoApp`) and no narrator, so its id is just &quot;&lt;cap&gt;-&lt;client&gt;&quot;.</span>
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-keyword">let</span> derive (capability<span class="hljs-symbol">:</span> <span class="hljs-title">Capability</span>) (client<span class="hljs-symbol">:</span> <span class="hljs-title">Client</span>) (appKind<span class="hljs-symbol">:</span> <span class="hljs-title">AppKind</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ScenarioId</span> <span class="hljs-symbol">=</span>
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-keyword">let</span> cap <span class="hljs-symbol">=</span> capabilityToken capability
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">let</span> clientTok <span class="hljs-symbol">=</span> clientToken client
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-keyword">let</span> tokens <span class="hljs-symbol">=</span>
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-keyword">match</span> capability <span class="hljs-keyword">with</span>
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">HotReload</span> <span class="hljs-symbol">-&gt;</span>
<a id="L230"></a><span class="ln"> 230</span>          <span class="hljs-keyword">let</span> narrator <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> client <span class="hljs-keyword">with</span> <span class="hljs-title">Client</span>.<span class="hljs-title">Neovim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;neovim&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;dashboard&quot;</span>
<a id="L231"></a><span class="ln"> 231</span>          [ narrator; clientTok ] <span class="hljs-symbol">@</span> (appToken appKind <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.toList)
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">LiveTesting</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Repl</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Sessions</span>
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Agent</span> <span class="hljs-symbol">-&gt;</span> [ clientTok ]
<a id="L236"></a><span class="ln"> 236</span>      cap <span class="hljs-symbol">::</span> tokens <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;-&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">ScenarioId</span>
<a id="L237"></a><span class="ln"> 237</span>  
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-comment">/// An explicit escape hatch for scenario ids that do NOT compose from</span>
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// `Capability &#215; Client &#215; AppKind` — today only the Phase-0/1 throwaway</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-comment">/// smoke scenario (`hello-dashboard`, demo-gif-plan.md &#167;10 Phase 1), which</span>
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-comment">/// predates the matrix and is never one of the `matrix` values in &#167;6. Every</span>
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-comment">/// matrix-composed scenario must go through `derive`, never this.</span>
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-keyword">let</span> ofRaw (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ScenarioId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ScenarioId</span> text
<a id="L244"></a><span class="ln"> 244</span>  
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-keyword">let</span> value (<span class="hljs-title">ScenarioId</span> s) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> s
<a id="L246"></a><span class="ln"> 246</span>  
<a id="L247"></a><span class="ln"> 247</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L248"></a><span class="ln"> 248</span>  <span class="hljs-comment">// Leaf &quot;named value&quot; types — closed or validated data referenced by the</span>
<a id="L249"></a><span class="ln"> 249</span>  <span class="hljs-comment">// worked example in &#167;6.1 via a lowerCamelCase companion-module member</span>
<a id="L250"></a><span class="ln"> 250</span>  <span class="hljs-comment">// (`Dwell.short`, `Region.clock`, `SampleFile.homePage`, `DashboardId.runApp`,</span>
<a id="L251"></a><span class="ln"> 251</span>  <span class="hljs-comment">// `CostClass.web`, `Signal.appOutputChanged`), the way the plan&#39;s own code</span>
<a id="L252"></a><span class="ln"> 252</span>  <span class="hljs-comment">// reads. Each type keeps its DU cases (or validated constructor) PascalCase;</span>
<a id="L253"></a><span class="ln"> 253</span>  <span class="hljs-comment">// the module supplies the readable, doc-literal alias.</span>
<a id="L254"></a><span class="ln"> 254</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L255"></a><span class="ln"> 255</span>  
<a id="L256"></a><span class="ln"> 256</span>  <span class="hljs-comment">/// A caption band&#39;s text (&#167;9: &quot;≤ 70 characters, enforced by the `Caption`</span>
<a id="L257"></a><span class="ln"> 257</span>  <span class="hljs-comment">/// smart constructor&quot;). Truncating rather than failing: the smart constructor</span>
<a id="L258"></a><span class="ln"> 258</span>  <span class="hljs-comment">/// must be total (&#167;6.1 assigns `Caption.mk &quot;...&quot;` directly into a `Step`</span>
<a id="L259"></a><span class="ln"> 259</span>  <span class="hljs-comment">/// field with no error handling), so an over-long caption is fixed up rather</span>
<a id="L260"></a><span class="ln"> 260</span>  <span class="hljs-comment">/// than a hole in the domain model.</span>
<a id="L261"></a><span class="ln"> 261</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Caption</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Caption</span> <span class="hljs-keyword">of</span> string
<a id="L262"></a><span class="ln"> 262</span>  
<a id="L263"></a><span class="ln"> 263</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Caption</span> <span class="hljs-symbol">=</span>
<a id="L264"></a><span class="ln"> 264</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">MaxLength</span> <span class="hljs-symbol">=</span> <span class="hljs-number">70</span>
<a id="L266"></a><span class="ln"> 266</span>  
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-keyword">let</span> mk (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Caption</span> <span class="hljs-symbol">=</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-keyword">if</span> text.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;=</span> <span class="hljs-title">MaxLength</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Caption</span> text
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-keyword">else</span> <span class="hljs-title">Caption</span> (text.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-title">MaxLength</span>))
<a id="L270"></a><span class="ln"> 270</span>  
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-keyword">let</span> value (<span class="hljs-title">Caption</span> s) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> s
<a id="L272"></a><span class="ln"> 272</span>  
<a id="L273"></a><span class="ln"> 273</span>  <span class="hljs-comment">/// Text typed into an editor during a `Type`/`Typo` action.</span>
<a id="L274"></a><span class="ln"> 274</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Text</span> <span class="hljs-keyword">of</span> string
<a id="L275"></a><span class="ln"> 275</span>  
<a id="L276"></a><span class="ln"> 276</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-keyword">let</span> mk (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Text</span> text
<a id="L278"></a><span class="ln"> 278</span>    <span class="hljs-keyword">let</span> value (<span class="hljs-title">Text</span> s) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> s
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-comment">/// A scenario built as a pure, static `Scenario` value has no `repoRoot`</span>
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-comment">/// to make an absolute sample-project path with (only `Runtime.fs`, which</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// builds the `Wire.ScenarioPlan`, knows that) — a scenario that needs to</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">/// type one (&#167;10: driving the dashboard&#39;s real &quot;open a project&quot; flow</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-comment">/// against a sample under `samples/`, instead of the Quick Start temp</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-comment">/// session that has nothing to auto-open) embeds this token in the typed</span>
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-comment">/// `Text` instead of a literal path; `Runtime.fs`&#39;s `wireStepOf` is the</span>
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-comment">/// one place with a `repoRoot` to substitute it before the text ever</span>
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-comment">/// reaches a real keystroke, so nothing downstream ever sees or types the</span>
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-comment">/// literal token itself.</span>
<a id="L290"></a><span class="ln"> 290</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">RepoRootToken</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;{{REPO_ROOT}}&quot;</span>
<a id="L292"></a><span class="ln"> 292</span>  
<a id="L293"></a><span class="ln"> 293</span>  <span class="hljs-comment">/// The seed driving `Cadence.keys` for one `Type` action, derived from the</span>
<a id="L294"></a><span class="ln"> 294</span>  <span class="hljs-comment">/// scenario id so typing cadence is identical every run and different per</span>
<a id="L295"></a><span class="ln"> 295</span>  <span class="hljs-comment">/// scenario (&#167;9 &quot;Seeds&quot;).</span>
<a id="L296"></a><span class="ln"> 296</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CadenceSeed</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">CadenceSeed</span> <span class="hljs-keyword">of</span> string
<a id="L297"></a><span class="ln"> 297</span>  
<a id="L298"></a><span class="ln"> 298</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CadenceSeed</span> <span class="hljs-symbol">=</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-keyword">let</span> ofId (scenarioIdText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">CadenceSeed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CadenceSeed</span> scenarioIdText
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-keyword">let</span> value (<span class="hljs-title">CadenceSeed</span> s) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> s
<a id="L301"></a><span class="ln"> 301</span>  
<a id="L302"></a><span class="ln"> 302</span>  <span class="hljs-comment">/// How long to hold on a step after its expectation is observed (&#167;9: &quot;≥ 1.0 s</span>
<a id="L303"></a><span class="ln"> 303</span>  <span class="hljs-comment">/// dwell after every observed change&quot;).</span>
<a id="L304"></a><span class="ln"> 304</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Dwell</span> <span class="hljs-symbol">=</span>
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Short</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Medium</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Long</span>
<a id="L309"></a><span class="ln"> 309</span>  
<a id="L310"></a><span class="ln"> 310</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Dwell</span> <span class="hljs-symbol">=</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-keyword">let</span> short <span class="hljs-symbol">=</span> <span class="hljs-title">Dwell</span>.<span class="hljs-title">Short</span>
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-keyword">let</span> medium <span class="hljs-symbol">=</span> <span class="hljs-title">Dwell</span>.<span class="hljs-title">Medium</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-keyword">let</span> long <span class="hljs-symbol">=</span> <span class="hljs-title">Dwell</span>.<span class="hljs-title">Long</span>
<a id="L314"></a><span class="ln"> 314</span>  
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// TODO(shape): &#167;9 pins only the *floor* (≥ 1.0 s) and the first/last-frame</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-comment">/// holds (1.2 s / 2.0 s); these per-case defaults are a reasonable minimal</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-comment">/// reading of &quot;short/medium/long&quot;, not values pinned anywhere in the plan.</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-keyword">let</span> ms (dwell<span class="hljs-symbol">:</span> <span class="hljs-title">Dwell</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-keyword">match</span> dwell <span class="hljs-keyword">with</span>
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Dwell</span>.<span class="hljs-title">Short</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1000</span>
<a id="L321"></a><span class="ln"> 321</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Dwell</span>.<span class="hljs-title">Medium</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1500</span>
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Dwell</span>.<span class="hljs-title">Long</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2000</span>
<a id="L323"></a><span class="ln"> 323</span>  
<a id="L324"></a><span class="ln"> 324</span>  <span class="hljs-comment">/// A named rectangular mask, used both to ignore dynamic regions when diffing</span>
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-comment">/// golden stills (&#167;4.7 `Masks`) and as an `Expectation.AppOutputChanged`</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-comment">/// target (the region a step expects to visibly change).</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Region</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">X</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Y</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">W</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">H</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Label</span><span class="hljs-symbol">:</span> string }
<a id="L328"></a><span class="ln"> 328</span>  
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Region</span> <span class="hljs-symbol">=</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-comment">/// TODO(shape): the plan names these regions (&quot;ignore the app&#39;s clock&quot;,</span>
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">/// &quot;the app&#39;s own output changing&quot;) but not their pixel rects — actual</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-comment">/// coordinates are an actor/layout concern for Wave 2 (`Layout.rects`).</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-keyword">let</span> clock <span class="hljs-symbol">=</span> { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Label</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;clock&quot;</span> }
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-keyword">let</span> appHeading <span class="hljs-symbol">=</span> { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Label</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;app-heading&quot;</span> }
<a id="L335"></a><span class="ln"> 335</span>  
<a id="L336"></a><span class="ln"> 336</span>  <span class="hljs-comment">/// A file inside a `Sample` project that a scenario opens/edits.</span>
<a id="L337"></a><span class="ln"> 337</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SampleFile</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Sample</span><span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span>; <span class="hljs-title">RelativePath</span><span class="hljs-symbol">:</span> string }
<a id="L338"></a><span class="ln"> 338</span>  
<a id="L339"></a><span class="ln"> 339</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SampleFile</span> <span class="hljs-symbol">=</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-comment">/// TODO(shape): the actual relative path inside</span>
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-comment">/// `SageFs.Samples.WebappDatastar` is a Wave-2/G-gap concern; this names</span>
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-comment">/// the file the worked example (&#167;6.1) opens and edits.</span>
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-keyword">let</span> homePage <span class="hljs-symbol">=</span> { <span class="hljs-title">Sample</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Sample</span>.<span class="hljs-title">WebappDatastar</span>; <span class="hljs-title">RelativePath</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;wwwroot/index.html&quot;</span> }
<a id="L344"></a><span class="ln"> 344</span>  
<a id="L345"></a><span class="ln"> 345</span>  <span class="hljs-comment">/// The measured (never guessed, &#167;4.2) resource cost of recording one</span>
<a id="L346"></a><span class="ln"> 346</span>  <span class="hljs-comment">/// scenario, used by `Schedule.plan` to pack cells without exceeding the</span>
<a id="L347"></a><span class="ln"> 347</span>  <span class="hljs-comment">/// core/memory budget.</span>
<a id="L348"></a><span class="ln"> 348</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CostClass</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Cpu</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">MemoryGb</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">DurationSeconds</span><span class="hljs-symbol">:</span> float }
<a id="L349"></a><span class="ln"> 349</span>  
<a id="L350"></a><span class="ln"> 350</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CostClass</span> <span class="hljs-symbol">=</span>
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-comment">/// TODO(shape): placeholders until `sagefs-demos measure` (&#167;4.2) fills</span>
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-comment">/// `costclass.json` — the plan is explicit these numbers are calibrated,</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-comment">/// not guessed, so these are deliberately round starting points.</span>
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-keyword">let</span> web <span class="hljs-symbol">=</span> { <span class="hljs-title">Cpu</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>; <span class="hljs-title">MemoryGb</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2.5</span>; <span class="hljs-title">DurationSeconds</span> <span class="hljs-symbol">=</span> <span class="hljs-number">20.0</span> }
<a id="L355"></a><span class="ln"> 355</span>    <span class="hljs-keyword">let</span> raylib <span class="hljs-symbol">=</span> { <span class="hljs-title">Cpu</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>; <span class="hljs-title">MemoryGb</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1.5</span>; <span class="hljs-title">DurationSeconds</span> <span class="hljs-symbol">=</span> <span class="hljs-number">20.0</span> }
<a id="L356"></a><span class="ln"> 356</span>    <span class="hljs-keyword">let</span> console <span class="hljs-symbol">=</span> { <span class="hljs-title">Cpu</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span>; <span class="hljs-title">MemoryGb</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1.0</span>; <span class="hljs-title">DurationSeconds</span> <span class="hljs-symbol">=</span> <span class="hljs-number">15.0</span> }
<a id="L357"></a><span class="ln"> 357</span>  
<a id="L358"></a><span class="ln"> 358</span>  <span class="hljs-comment">/// Every dashboard element a demo can click, one DU mirroring the</span>
<a id="L359"></a><span class="ln"> 359</span>  <span class="hljs-comment">/// `data-testid`s the dashboard renders (&#167;4.3 Targets, gap G4) — contract-</span>
<a id="L360"></a><span class="ln"> 360</span>  <span class="hljs-comment">/// tested against `DashboardFragments.fs` in Wave 2 so a renamed button</span>
<a id="L361"></a><span class="ln"> 361</span>  <span class="hljs-comment">/// breaks a test, not a demo.</span>
<a id="L362"></a><span class="ln"> 362</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L363"></a><span class="ln"> 363</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DashboardId</span> <span class="hljs-symbol">=</span>
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunApp</span>
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StopApp</span>
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCard</span>
<a id="L367"></a><span class="ln"> 367</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">QuickStart</span>
<a id="L368"></a><span class="ln"> 368</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Eval</span>
<a id="L369"></a><span class="ln"> 369</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reset</span>
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HardReset</span>
<a id="L371"></a><span class="ln"> 371</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Clear</span>
<a id="L372"></a><span class="ln"> 372</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WatchAll</span>
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnwatchAll</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-comment">/// The live-testing panel&#39;s ON/OFF toggle button — a real `data-testid`</span>
<a id="L375"></a><span class="ln"> 375</span>    <span class="hljs-comment">/// already in the dashboard&#39;s markup (`DashboardFragments.fs`&#39;s</span>
<a id="L376"></a><span class="ln"> 376</span>    <span class="hljs-comment">/// `renderLiveTestingPanel`, `testid &quot;live-testing-toggle&quot;`), not one added</span>
<a id="L377"></a><span class="ln"> 377</span>    <span class="hljs-comment">/// for this tool.</span>
<a id="L378"></a><span class="ln"> 378</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingToggle</span>
<a id="L379"></a><span class="ln"> 379</span>  
<a id="L380"></a><span class="ln"> 380</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DashboardId</span> <span class="hljs-symbol">=</span>
<a id="L381"></a><span class="ln"> 381</span>    <span class="hljs-keyword">let</span> runApp <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">RunApp</span>
<a id="L382"></a><span class="ln"> 382</span>    <span class="hljs-keyword">let</span> stopApp <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">StopApp</span>
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-keyword">let</span> sessionCard <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">SessionCard</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-keyword">let</span> quickStart <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">QuickStart</span>
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-keyword">let</span> eval <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">Eval</span>
<a id="L386"></a><span class="ln"> 386</span>    <span class="hljs-keyword">let</span> reset <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">Reset</span>
<a id="L387"></a><span class="ln"> 387</span>    <span class="hljs-keyword">let</span> hardReset <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">HardReset</span>
<a id="L388"></a><span class="ln"> 388</span>    <span class="hljs-keyword">let</span> clear <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">Clear</span>
<a id="L389"></a><span class="ln"> 389</span>    <span class="hljs-keyword">let</span> watchAll <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">WatchAll</span>
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-keyword">let</span> unwatchAll <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">UnwatchAll</span>
<a id="L391"></a><span class="ln"> 391</span>    <span class="hljs-keyword">let</span> liveTestingToggle <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">LiveTestingToggle</span>
<a id="L392"></a><span class="ln"> 392</span>  
<a id="L393"></a><span class="ln"> 393</span>    <span class="hljs-comment">/// The exhaustive DU → `data-testid` mapping (&#167;4.3, G4) — the one place a</span>
<a id="L394"></a><span class="ln"> 394</span>    <span class="hljs-comment">/// dashboard button name and its DOM contract can drift apart.</span>
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-keyword">let</span> testId (id<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardId</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-keyword">match</span> id <span class="hljs-keyword">with</span>
<a id="L397"></a><span class="ln"> 397</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">RunApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;run-app&quot;</span>
<a id="L398"></a><span class="ln"> 398</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">StopApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;stop-app&quot;</span>
<a id="L399"></a><span class="ln"> 399</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">SessionCard</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;session-card&quot;</span>
<a id="L400"></a><span class="ln"> 400</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">QuickStart</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;quick-start&quot;</span>
<a id="L401"></a><span class="ln"> 401</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">Eval</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;eval&quot;</span>
<a id="L402"></a><span class="ln"> 402</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">Reset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;reset&quot;</span>
<a id="L403"></a><span class="ln"> 403</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">HardReset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hard-reset&quot;</span>
<a id="L404"></a><span class="ln"> 404</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">Clear</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;clear&quot;</span>
<a id="L405"></a><span class="ln"> 405</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">WatchAll</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;watch-all&quot;</span>
<a id="L406"></a><span class="ln"> 406</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">UnwatchAll</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unwatch-all&quot;</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardId</span>.<span class="hljs-title">LiveTestingToggle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;live-testing-toggle&quot;</span>
<a id="L408"></a><span class="ln"> 408</span>  
<a id="L409"></a><span class="ln"> 409</span>  <span class="hljs-comment">/// A VS Code command id a demo invokes via `executeCommand` (&#167;4.4) — never a</span>
<a id="L410"></a><span class="ln"> 410</span>  <span class="hljs-comment">/// bare string at a call site.</span>
<a id="L411"></a><span class="ln"> 411</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L412"></a><span class="ln"> 412</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">VsCodeCommand</span> <span class="hljs-symbol">=</span>
<a id="L413"></a><span class="ln"> 413</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsRunApp</span>
<a id="L414"></a><span class="ln"> 414</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsStopApp</span>
<a id="L415"></a><span class="ln"> 415</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsDebugRectFor</span>
<a id="L416"></a><span class="ln"> 416</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">QuickOpen</span>
<a id="L417"></a><span class="ln"> 417</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ShowCommands</span>
<a id="L418"></a><span class="ln"> 418</span>  
<a id="L419"></a><span class="ln"> 419</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">VsCodeCommand</span> <span class="hljs-symbol">=</span>
<a id="L420"></a><span class="ln"> 420</span>    <span class="hljs-keyword">let</span> commandId (cmd<span class="hljs-symbol">:</span> <span class="hljs-title">VsCodeCommand</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L421"></a><span class="ln"> 421</span>      <span class="hljs-keyword">match</span> cmd <span class="hljs-keyword">with</span>
<a id="L422"></a><span class="ln"> 422</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VsCodeCommand</span>.<span class="hljs-title">SageFsRunApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;sagefs.runApp&quot;</span>
<a id="L423"></a><span class="ln"> 423</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VsCodeCommand</span>.<span class="hljs-title">SageFsStopApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;sagefs.stopApp&quot;</span>
<a id="L424"></a><span class="ln"> 424</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VsCodeCommand</span>.<span class="hljs-title">SageFsDebugRectFor</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;sagefs.debug.rectFor&quot;</span>
<a id="L425"></a><span class="ln"> 425</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VsCodeCommand</span>.<span class="hljs-title">QuickOpen</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;workbench.action.quickOpen&quot;</span>
<a id="L426"></a><span class="ln"> 426</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VsCodeCommand</span>.<span class="hljs-title">ShowCommands</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;workbench.action.showCommands&quot;</span>
<a id="L427"></a><span class="ln"> 427</span>  
<a id="L428"></a><span class="ln"> 428</span>  <span class="hljs-comment">/// A live-testing test&#39;s identity (&#167;5 `Expectation.TestOutcome`).</span>
<a id="L429"></a><span class="ln"> 429</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span> <span class="hljs-keyword">of</span> string
<a id="L430"></a><span class="ln"> 430</span>  
<a id="L431"></a><span class="ln"> 431</span>  <span class="hljs-comment">/// The tri-state result of a live-tested test (mirrors the daemon&#39;s own</span>
<a id="L432"></a><span class="ln"> 432</span>  <span class="hljs-comment">/// outcome vocabulary, kept local so this tool never references</span>
<a id="L433"></a><span class="ln"> 433</span>  <span class="hljs-comment">/// SageFs.Core).</span>
<a id="L434"></a><span class="ln"> 434</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L435"></a><span class="ln"> 435</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L436"></a><span class="ln"> 436</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Passed</span>
<a id="L437"></a><span class="ln"> 437</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Failed</span>
<a id="L438"></a><span class="ln"> 438</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Skipped</span>
<a id="L439"></a><span class="ln"> 439</span>  
<a id="L440"></a><span class="ln"> 440</span>  <span class="hljs-comment">/// The daemon-observed app run state a step can assert on (mirrors G1&#39;s</span>
<a id="L441"></a><span class="ln"> 441</span>  <span class="hljs-comment">/// `AppStateView`: &quot;▶ Running &#183; ⏳ Starting &#183; ⚠ CouldNotStart: reason &#183;</span>
<a id="L442"></a><span class="ln"> 442</span>  <span class="hljs-comment">/// ↻ RestartRequired&quot;).</span>
<a id="L443"></a><span class="ln"> 443</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L444"></a><span class="ln"> 444</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">AppRunStateCase</span> <span class="hljs-symbol">=</span>
<a id="L445"></a><span class="ln"> 445</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Starting</span>
<a id="L446"></a><span class="ln"> 446</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Running</span>
<a id="L447"></a><span class="ln"> 447</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CouldNotStart</span>
<a id="L448"></a><span class="ln"> 448</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RestartRequired</span>
<a id="L449"></a><span class="ln"> 449</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stopped</span>
<a id="L450"></a><span class="ln"> 450</span>  
<a id="L451"></a><span class="ln"> 451</span>  <span class="hljs-comment">/// Something a step can wait for without an explicit click (`Action.Await`).</span>
<a id="L452"></a><span class="ln"> 452</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L453"></a><span class="ln"> 453</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Signal</span> <span class="hljs-symbol">=</span>
<a id="L454"></a><span class="ln"> 454</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppOutputChanged</span>
<a id="L455"></a><span class="ln"> 455</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HotReloadApplied</span>
<a id="L456"></a><span class="ln"> 456</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestRunCompleted</span>
<a id="L457"></a><span class="ln"> 457</span>    <span class="hljs-comment">/// The daemon&#39;s own session-status label (&#167;9 fix) has actually reached</span>
<a id="L458"></a><span class="ln"> 458</span>    <span class="hljs-comment">/// &quot;Ready&quot; — not just &quot;the session card appeared&quot;, which fires while the</span>
<a id="L459"></a><span class="ln"> 459</span>    <span class="hljs-comment">/// session is still `WarmingUp` and stops the recording before anything</span>
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-comment">/// interesting happens.</span>
<a id="L461"></a><span class="ln"> 461</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionReady</span>
<a id="L462"></a><span class="ln"> 462</span>  
<a id="L463"></a><span class="ln"> 463</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Signal</span> <span class="hljs-symbol">=</span>
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-keyword">let</span> appOutputChanged <span class="hljs-symbol">=</span> <span class="hljs-title">Signal</span>.<span class="hljs-title">AppOutputChanged</span>
<a id="L465"></a><span class="ln"> 465</span>    <span class="hljs-keyword">let</span> hotReloadApplied <span class="hljs-symbol">=</span> <span class="hljs-title">Signal</span>.<span class="hljs-title">HotReloadApplied</span>
<a id="L466"></a><span class="ln"> 466</span>    <span class="hljs-keyword">let</span> testRunCompleted <span class="hljs-symbol">=</span> <span class="hljs-title">Signal</span>.<span class="hljs-title">TestRunCompleted</span>
<a id="L467"></a><span class="ln"> 467</span>    <span class="hljs-keyword">let</span> sessionReady <span class="hljs-symbol">=</span> <span class="hljs-title">Signal</span>.<span class="hljs-title">SessionReady</span>
<a id="L468"></a><span class="ln"> 468</span>  
<a id="L469"></a><span class="ln"> 469</span>  <span class="hljs-comment">/// The live MCP tools a demo drives. Declared before `McpTool` because F#</span>
<a id="L470"></a><span class="ln"> 470</span>  <span class="hljs-comment">/// needs a case type before a union can carry it.</span>
<a id="L471"></a><span class="ln"> 471</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L472"></a><span class="ln"> 472</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CurrentMcpTool</span> <span class="hljs-symbol">=</span>
<a id="L473"></a><span class="ln"> 473</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CreateProjectSession</span>
<a id="L474"></a><span class="ln"> 474</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">GetSessionStatus</span>
<a id="L475"></a><span class="ln"> 475</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SendFsharpCode</span>
<a id="L476"></a><span class="ln"> 476</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">JoinCohort</span>
<a id="L477"></a><span class="ln"> 477</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AcquireClaim</span>
<a id="L478"></a><span class="ln"> 478</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ReleaseClaim</span>
<a id="L479"></a><span class="ln"> 479</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SetIntegrationRef</span>
<a id="L480"></a><span class="ln"> 480</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RequestLanding</span>
<a id="L481"></a><span class="ln"> 481</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">GetCohortStatus</span>
<a id="L482"></a><span class="ln"> 482</span>  
<a id="L483"></a><span class="ln"> 483</span>  <span class="hljs-comment">/// MCP tool names SageFs has retired. A demo may never call one, and — the</span>
<a id="L484"></a><span class="ln"> 484</span>  <span class="hljs-comment">/// reason the type exists — no live agent-facing string may tell an agent to.</span>
<a id="L485"></a><span class="ln"> 485</span>  <span class="hljs-comment">/// Modelled as a DU with one exhaustive to-string function so the forbidden</span>
<a id="L486"></a><span class="ln"> 486</span>  <span class="hljs-comment">/// set is DATA, not a string literal a future rename could quietly satisfy.</span>
<a id="L487"></a><span class="ln"> 487</span>  <span class="hljs-comment">///</span>
<a id="L488"></a><span class="ln"> 488</span>  <span class="hljs-comment">/// Self-contained on purpose: this project must NOT reference SageFs.Core</span>
<a id="L489"></a><span class="ln"> 489</span>  <span class="hljs-comment">/// (see `SageFs.Demos.fsproj`&#39;s own host-closure note), so it cannot reuse</span>
<a id="L490"></a><span class="ln"> 490</span>  <span class="hljs-comment">/// `SageFs.Affordances.RetiredTool`. `SageFs.Tests/RetiredToolNameTests.fs`</span>
<a id="L491"></a><span class="ln"> 491</span>  <span class="hljs-comment">/// asserts these names really are absent from the registered catalog, so the</span>
<a id="L492"></a><span class="ln"> 492</span>  <span class="hljs-comment">/// two lists cannot silently drift.</span>
<a id="L493"></a><span class="ln"> 493</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L494"></a><span class="ln"> 494</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RetiredMcpTool</span> <span class="hljs-symbol">=</span>
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CreateSession</span>
<a id="L496"></a><span class="ln"> 496</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">GetFsiStatus</span>
<a id="L497"></a><span class="ln"> 497</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">GetStartupInfo</span>
<a id="L498"></a><span class="ln"> 498</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LoadFsharpScript</span>
<a id="L499"></a><span class="ln"> 499</span>  
<a id="L500"></a><span class="ln"> 500</span>  <span class="hljs-comment">/// A SageFs MCP tool name, for demo scenarios and their actors. `Current` is</span>
<a id="L501"></a><span class="ln"> 501</span>  <span class="hljs-comment">/// the live catalog a demo may call; `Retired` is the forbidden vocabulary,</span>
<a id="L502"></a><span class="ln"> 502</span>  <span class="hljs-comment">/// kept so the &quot;no retired name reaches a wire&quot; contract is expressed as data.</span>
<a id="L503"></a><span class="ln"> 503</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L504"></a><span class="ln"> 504</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">McpTool</span> <span class="hljs-symbol">=</span>
<a id="L505"></a><span class="ln"> 505</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Current</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CurrentMcpTool</span>
<a id="L506"></a><span class="ln"> 506</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Retired</span> <span class="hljs-keyword">of</span> <span class="hljs-title">RetiredMcpTool</span>
<a id="L507"></a><span class="ln"> 507</span>  
<a id="L508"></a><span class="ln"> 508</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">McpTool</span> <span class="hljs-symbol">=</span>
<a id="L509"></a><span class="ln"> 509</span>  
<a id="L510"></a><span class="ln"> 510</span>    <span class="hljs-comment">/// The exact `tools/list` name, live or retired.</span>
<a id="L511"></a><span class="ln"> 511</span>    <span class="hljs-keyword">let</span> value (tool<span class="hljs-symbol">:</span> <span class="hljs-title">McpTool</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L512"></a><span class="ln"> 512</span>      <span class="hljs-keyword">match</span> tool <span class="hljs-keyword">with</span>
<a id="L513"></a><span class="ln"> 513</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">McpTool</span>.<span class="hljs-title">Current</span> current <span class="hljs-symbol">-&gt;</span>
<a id="L514"></a><span class="ln"> 514</span>        <span class="hljs-keyword">match</span> current <span class="hljs-keyword">with</span>
<a id="L515"></a><span class="ln"> 515</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">CreateProjectSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;create_project_session&quot;</span>
<a id="L516"></a><span class="ln"> 516</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">GetSessionStatus</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;get_session_status&quot;</span>
<a id="L517"></a><span class="ln"> 517</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">SendFsharpCode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>
<a id="L518"></a><span class="ln"> 518</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">JoinCohort</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;join_cohort&quot;</span>
<a id="L519"></a><span class="ln"> 519</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">AcquireClaim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;acquire_claim&quot;</span>
<a id="L520"></a><span class="ln"> 520</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">ReleaseClaim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;release_claim&quot;</span>
<a id="L521"></a><span class="ln"> 521</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">SetIntegrationRef</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;set_integration_ref&quot;</span>
<a id="L522"></a><span class="ln"> 522</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">RequestLanding</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;request_landing&quot;</span>
<a id="L523"></a><span class="ln"> 523</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">GetCohortStatus</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;get_cohort_status&quot;</span>
<a id="L524"></a><span class="ln"> 524</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">McpTool</span>.<span class="hljs-title">Retired</span> retired <span class="hljs-symbol">-&gt;</span>
<a id="L525"></a><span class="ln"> 525</span>        <span class="hljs-keyword">match</span> retired <span class="hljs-keyword">with</span>
<a id="L526"></a><span class="ln"> 526</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">CreateSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;create_session&quot;</span>
<a id="L527"></a><span class="ln"> 527</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">GetFsiStatus</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;get_fsi_status&quot;</span>
<a id="L528"></a><span class="ln"> 528</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">GetStartupInfo</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;get_startup_info&quot;</span>
<a id="L529"></a><span class="ln"> 529</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">LoadFsharpScript</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;load_fsharp_script&quot;</span>
<a id="L530"></a><span class="ln"> 530</span>  
<a id="L531"></a><span class="ln"> 531</span>    <span class="hljs-keyword">let</span> current (tool<span class="hljs-symbol">:</span> <span class="hljs-title">CurrentMcpTool</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">McpTool</span>.<span class="hljs-title">Current</span> tool
<a id="L532"></a><span class="ln"> 532</span>  
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-keyword">let</span> allCurrent <span class="hljs-symbol">:</span> <span class="hljs-title">CurrentMcpTool</span> list <span class="hljs-symbol">=</span>
<a id="L534"></a><span class="ln"> 534</span>      [ <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">CreateProjectSession</span>
<a id="L535"></a><span class="ln"> 535</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">GetSessionStatus</span>
<a id="L536"></a><span class="ln"> 536</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">SendFsharpCode</span>
<a id="L537"></a><span class="ln"> 537</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">JoinCohort</span>
<a id="L538"></a><span class="ln"> 538</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">AcquireClaim</span>
<a id="L539"></a><span class="ln"> 539</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">ReleaseClaim</span>
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">SetIntegrationRef</span>
<a id="L541"></a><span class="ln"> 541</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">RequestLanding</span>
<a id="L542"></a><span class="ln"> 542</span>        <span class="hljs-title">CurrentMcpTool</span>.<span class="hljs-title">GetCohortStatus</span> ]
<a id="L543"></a><span class="ln"> 543</span>  
<a id="L544"></a><span class="ln"> 544</span>    <span class="hljs-keyword">let</span> retiredValues <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L545"></a><span class="ln"> 545</span>      [ <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">CreateSession</span>
<a id="L546"></a><span class="ln"> 546</span>        <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">GetFsiStatus</span>
<a id="L547"></a><span class="ln"> 547</span>        <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">GetStartupInfo</span>
<a id="L548"></a><span class="ln"> 548</span>        <span class="hljs-title">RetiredMcpTool</span>.<span class="hljs-title">LoadFsharpScript</span> ]
<a id="L549"></a><span class="ln"> 549</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> tool <span class="hljs-symbol">-&gt;</span> value (<span class="hljs-title">McpTool</span>.<span class="hljs-title">Retired</span> tool))
<a id="L550"></a><span class="ln"> 550</span>  
<a id="L551"></a><span class="ln"> 551</span>    <span class="hljs-comment">/// Parse a wire name back to a live tool, or `None` when it is retired or</span>
<a id="L552"></a><span class="ln"> 552</span>    <span class="hljs-comment">/// misspelled. Closed on purpose: an unknown name must never be guessed into</span>
<a id="L553"></a><span class="ln"> 553</span>    <span class="hljs-comment">/// a working call.</span>
<a id="L554"></a><span class="ln"> 554</span>    <span class="hljs-keyword">let</span> tryParseCurrent (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">CurrentMcpTool</span> option <span class="hljs-symbol">=</span>
<a id="L555"></a><span class="ln"> 555</span>      allCurrent
<a id="L556"></a><span class="ln"> 556</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> tool <span class="hljs-symbol">-&gt;</span> value (<span class="hljs-title">McpTool</span>.<span class="hljs-title">Current</span> tool) <span class="hljs-symbol">=</span> name)
<a id="L557"></a><span class="ln"> 557</span>  
<a id="L558"></a><span class="ln"> 558</span>  <span class="hljs-comment">/// An API-level setup action (`Action.Setup`) — not filmed, used to get a</span>
<a id="L559"></a><span class="ln"> 559</span>  <span class="hljs-comment">/// scenario into its starting state (e.g. opening a file before the story</span>
<a id="L560"></a><span class="ln"> 560</span>  <span class="hljs-comment">/// begins).</span>
<a id="L561"></a><span class="ln"> 561</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L562"></a><span class="ln"> 562</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ClientCommand</span> <span class="hljs-symbol">=</span>
<a id="L563"></a><span class="ln"> 563</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OpenFile</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SampleFile</span>
<a id="L564"></a><span class="ln"> 564</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunApp</span>
<a id="L565"></a><span class="ln"> 565</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StopApp</span>
<a id="L566"></a><span class="ln"> 566</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SaveAll</span>
<a id="L567"></a><span class="ln"> 567</span>    <span class="hljs-comment">/// Creates a real session for `sample`, non-interactively — no editor</span>
<a id="L568"></a><span class="ln"> 568</span>    <span class="hljs-comment">/// picker/confirm-dialog synthetic input has to answer. `Runtime.fs`</span>
<a id="L569"></a><span class="ln"> 569</span>    <span class="hljs-comment">/// resolves this differently per client: Neovim&#39;s own pinned plugin</span>
<a id="L570"></a><span class="ln"> 570</span>    <span class="hljs-comment">/// (commit 90bc3f41) gained `:SageFsCreateSession &lt;project&gt;` for exactly</span>
<a id="L571"></a><span class="ln"> 571</span>    <span class="hljs-comment">/// this; VS Code&#39;s extension has no equivalent non-interactive command</span>
<a id="L572"></a><span class="ln"> 572</span>    <span class="hljs-comment">/// (its own auto-discover flow pops an interactive</span>
<a id="L573"></a><span class="ln"> 573</span>    <span class="hljs-comment">/// `showInformationMessage` confirm dialog), so that arm goes straight to</span>
<a id="L574"></a><span class="ln"> 574</span>    <span class="hljs-comment">/// the cell daemon&#39;s own `/api/sessions/create` HTTP API instead.</span>
<a id="L575"></a><span class="ln"> 575</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CreateSession</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Sample</span>
<a id="L576"></a><span class="ln"> 576</span>  
<a id="L577"></a><span class="ln"> 577</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L578"></a><span class="ln"> 578</span>  <span class="hljs-comment">// Targets, actions, expectations, steps, scenarios (&#167;5, &#167;6.1).</span>
<a id="L579"></a><span class="ln"> 579</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L580"></a><span class="ln"> 580</span>  
<a id="L581"></a><span class="ln"> 581</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L582"></a><span class="ln"> 582</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">=</span>
<a id="L583"></a><span class="ln"> 583</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardElement</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DashboardId</span>
<a id="L584"></a><span class="ln"> 584</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EditorPosition</span> <span class="hljs-keyword">of</span> file<span class="hljs-symbol">:</span> <span class="hljs-title">SampleFile</span> <span class="hljs-symbol">*</span> line<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> column<span class="hljs-symbol">:</span> int
<a id="L585"></a><span class="ln"> 585</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PaletteItem</span> <span class="hljs-keyword">of</span> <span class="hljs-title">VsCodeCommand</span>
<a id="L586"></a><span class="ln"> 586</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NvimCommandLine</span>
<a id="L587"></a><span class="ln"> 587</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppWindowPoint</span> <span class="hljs-keyword">of</span> <span class="hljs-title">RelativePoint</span>
<a id="L588"></a><span class="ln"> 588</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WindowCenter</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ActorId</span>
<a id="L589"></a><span class="ln"> 589</span>    <span class="hljs-comment">/// An explicit escape hatch for a dashboard element that is not in the</span>
<a id="L590"></a><span class="ln"> 590</span>    <span class="hljs-comment">/// `DashboardId` vocabulary because it carries no `data-testid` (e.g. the</span>
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-comment">/// eval code textarea, which has only a plain `id`) — a raw CSS/Playwright</span>
<a id="L592"></a><span class="ln"> 592</span>    <span class="hljs-comment">/// selector, used ONLY when adding a real `data-testid` to the dashboard</span>
<a id="L593"></a><span class="ln"> 593</span>    <span class="hljs-comment">/// is not warranted for one demo-only target. Every other target stays a</span>
<a id="L594"></a><span class="ln"> 594</span>    <span class="hljs-comment">/// closed, typed vocabulary; this is the deliberate, documented exception.</span>
<a id="L595"></a><span class="ln"> 595</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DashboardCssSelector</span> <span class="hljs-keyword">of</span> selector<span class="hljs-symbol">:</span> string
<a id="L596"></a><span class="ln"> 596</span>  
<a id="L597"></a><span class="ln"> 597</span>  <span class="hljs-comment">/// A key on the chord/shortcut vocabulary (&#167;4.3 `Keymap`). `Char` covers</span>
<a id="L598"></a><span class="ln"> 598</span>  <span class="hljs-comment">/// arbitrary typed text (fed by `Cadence.keys`); the named letters below are</span>
<a id="L599"></a><span class="ln"> 599</span>  <span class="hljs-comment">/// convenience aliases for the shortcut letters scenarios reference directly</span>
<a id="L600"></a><span class="ln"> 600</span>  <span class="hljs-comment">/// (`Action.Chord [ Key.Ctrl; Key.S ]`, &#167;6.1) so a chord reads as named keys</span>
<a id="L601"></a><span class="ln"> 601</span>  <span class="hljs-comment">/// rather than `Key.Char &#39;S&#39;`.</span>
<a id="L602"></a><span class="ln"> 602</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L603"></a><span class="ln"> 603</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Key</span> <span class="hljs-symbol">=</span>
<a id="L604"></a><span class="ln"> 604</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ctrl</span>
<a id="L605"></a><span class="ln"> 605</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Shift</span>
<a id="L606"></a><span class="ln"> 606</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Alt</span>
<a id="L607"></a><span class="ln"> 607</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Return</span>
<a id="L608"></a><span class="ln"> 608</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Escape</span>
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Tab</span>
<a id="L610"></a><span class="ln"> 610</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Left</span>
<a id="L611"></a><span class="ln"> 611</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Right</span>
<a id="L612"></a><span class="ln"> 612</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Up</span>
<a id="L613"></a><span class="ln"> 613</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Down</span>
<a id="L614"></a><span class="ln"> 614</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">F</span> <span class="hljs-keyword">of</span> int
<a id="L615"></a><span class="ln"> 615</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Char</span> <span class="hljs-keyword">of</span> char
<a id="L616"></a><span class="ln"> 616</span>    <span class="hljs-comment">// &#167;4.3: backspace-and-retype of one character is the mechanism behind an</span>
<a id="L617"></a><span class="ln"> 617</span>    <span class="hljs-comment">// explicit `Typo` step; the Wave-1 `Key` DU had no way to express it.</span>
<a id="L618"></a><span class="ln"> 618</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Backspace</span>
<a id="L619"></a><span class="ln"> 619</span>  
<a id="L620"></a><span class="ln"> 620</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Key</span> <span class="hljs-symbol">=</span>
<a id="L621"></a><span class="ln"> 621</span>    <span class="hljs-comment">// TODO(shape): the plan is silent on whether shortcut letters get their</span>
<a id="L622"></a><span class="ln"> 622</span>    <span class="hljs-comment">// own cases; these aliases keep `Key.Char` total for arbitrary typed text</span>
<a id="L623"></a><span class="ln"> 623</span>    <span class="hljs-comment">// while giving the letters used in chords (&#167;6.1: Ctrl+S; &#167;4.3: Ctrl+Shift+P)</span>
<a id="L624"></a><span class="ln"> 624</span>    <span class="hljs-comment">// a readable name at the call site.</span>
<a id="L625"></a><span class="ln"> 625</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">S</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Char</span> &#39;<span class="hljs-title">S&#39;</span>
<a id="L626"></a><span class="ln"> 626</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">P</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Char</span> &#39;<span class="hljs-title">P&#39;</span>
<a id="L627"></a><span class="ln"> 627</span>  
<a id="L628"></a><span class="ln"> 628</span>    <span class="hljs-comment">/// The wire token for a `Key` (seam-integration threading, demo-actors-</span>
<a id="L629"></a><span class="ln"> 629</span>    <span class="hljs-comment">/// plan.md &#167;3: `Action.Chord` needs to cross the `Wire.WireStep` boundary</span>
<a id="L630"></a><span class="ln"> 630</span>    <span class="hljs-comment">/// the same way every other `Action` case already does). Exhaustive and</span>
<a id="L631"></a><span class="ln"> 631</span>    <span class="hljs-comment">/// round-trippable through `ofToken` — a closed vocabulary, never a raw</span>
<a id="L632"></a><span class="ln"> 632</span>    <span class="hljs-comment">/// stringly-typed literal at a call site.</span>
<a id="L633"></a><span class="ln"> 633</span>    <span class="hljs-keyword">let</span> toToken (key<span class="hljs-symbol">:</span> <span class="hljs-title">Key</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L634"></a><span class="ln"> 634</span>      <span class="hljs-keyword">match</span> key <span class="hljs-keyword">with</span>
<a id="L635"></a><span class="ln"> 635</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Ctrl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Ctrl&quot;</span>
<a id="L636"></a><span class="ln"> 636</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Shift</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Shift&quot;</span>
<a id="L637"></a><span class="ln"> 637</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Alt</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Alt&quot;</span>
<a id="L638"></a><span class="ln"> 638</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Return</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Return&quot;</span>
<a id="L639"></a><span class="ln"> 639</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Escape</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Escape&quot;</span>
<a id="L640"></a><span class="ln"> 640</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Tab</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Tab&quot;</span>
<a id="L641"></a><span class="ln"> 641</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Left</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Left&quot;</span>
<a id="L642"></a><span class="ln"> 642</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Right</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Right&quot;</span>
<a id="L643"></a><span class="ln"> 643</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Up</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Up&quot;</span>
<a id="L644"></a><span class="ln"> 644</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Down</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Down&quot;</span>
<a id="L645"></a><span class="ln"> 645</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Backspace</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Backspace&quot;</span>
<a id="L646"></a><span class="ln"> 646</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">F</span> n <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;F%d&quot;</span> n
<a id="L647"></a><span class="ln"> 647</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Char</span> c <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Char:%c&quot;</span> c
<a id="L648"></a><span class="ln"> 648</span>  
<a id="L649"></a><span class="ln"> 649</span>    <span class="hljs-comment">/// The inverse of `toToken` — `None` for anything not actually produced by</span>
<a id="L650"></a><span class="ln"> 650</span>    <span class="hljs-comment">/// `toToken`, never a guessed key (mirrors `Keymap.resolve`&#39;s own &quot;drop</span>
<a id="L651"></a><span class="ln"> 651</span>    <span class="hljs-comment">/// rather than silently produce the wrong thing&quot; doctrine).</span>
<a id="L652"></a><span class="ln"> 652</span>    <span class="hljs-keyword">let</span> ofToken (token<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Key</span> option <span class="hljs-symbol">=</span>
<a id="L653"></a><span class="ln"> 653</span>      <span class="hljs-keyword">match</span> token <span class="hljs-keyword">with</span>
<a id="L654"></a><span class="ln"> 654</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Ctrl&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Ctrl</span>
<a id="L655"></a><span class="ln"> 655</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Shift&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Shift</span>
<a id="L656"></a><span class="ln"> 656</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Alt&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Alt</span>
<a id="L657"></a><span class="ln"> 657</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Return&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Return</span>
<a id="L658"></a><span class="ln"> 658</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Escape&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Escape</span>
<a id="L659"></a><span class="ln"> 659</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Tab&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Tab</span>
<a id="L660"></a><span class="ln"> 660</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Left&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Left</span>
<a id="L661"></a><span class="ln"> 661</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Right&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Right</span>
<a id="L662"></a><span class="ln"> 662</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Up&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Up</span>
<a id="L663"></a><span class="ln"> 663</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Down&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Down</span>
<a id="L664"></a><span class="ln"> 664</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Backspace&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Key</span>.<span class="hljs-title">Backspace</span>
<a id="L665"></a><span class="ln"> 665</span>      <span class="hljs-symbol">|</span> t <span class="hljs-keyword">when</span> t.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&amp;&amp;</span> t.[<span class="hljs-number">0</span>] <span class="hljs-symbol">=</span> &#39;<span class="hljs-title">F&#39;</span> <span class="hljs-symbol">&amp;&amp;</span> t.<span class="hljs-title">Substring</span>(<span class="hljs-number">1</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.forall <span class="hljs-title">System</span>.<span class="hljs-title">Char</span>.<span class="hljs-title">IsDigit</span> <span class="hljs-symbol">-&gt;</span>
<a id="L666"></a><span class="ln"> 666</span>        <span class="hljs-title">Some</span>(<span class="hljs-title">Key</span>.<span class="hljs-title">F</span>(int (t.<span class="hljs-title">Substring</span> <span class="hljs-number">1</span>)))
<a id="L667"></a><span class="ln"> 667</span>      <span class="hljs-symbol">|</span> t <span class="hljs-keyword">when</span> t.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;Char:&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> t.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">6</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Key</span>.<span class="hljs-title">Char</span> t.[<span class="hljs-number">5</span>])
<a id="L668"></a><span class="ln"> 668</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L669"></a><span class="ln"> 669</span>  
<a id="L670"></a><span class="ln"> 670</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L671"></a><span class="ln"> 671</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Action</span> <span class="hljs-symbol">=</span>
<a id="L672"></a><span class="ln"> 672</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Click</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Target</span>
<a id="L673"></a><span class="ln"> 673</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Type</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CadenceSeed</span>
<a id="L674"></a><span class="ln"> 674</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Chord</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Key</span> list
<a id="L675"></a><span class="ln"> 675</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Typo</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">*</span> wrong<span class="hljs-symbol">:</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">*</span> right<span class="hljs-symbol">:</span> <span class="hljs-title">Text</span>
<a id="L676"></a><span class="ln"> 676</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Setup</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClientCommand</span>
<a id="L677"></a><span class="ln"> 677</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Await</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Signal</span>
<a id="L678"></a><span class="ln"> 678</span>    <span class="hljs-comment">/// Type `text` at `typeTarget` (clicking it first, exactly like `Type`),</span>
<a id="L679"></a><span class="ln"> 679</span>    <span class="hljs-comment">/// THEN click `submitTarget` — e.g. type an F# expression into the eval</span>
<a id="L680"></a><span class="ln"> 680</span>    <span class="hljs-comment">/// box, then click the `[EVAL]` button — as one filmed step, with the</span>
<a id="L681"></a><span class="ln"> 681</span>    <span class="hljs-comment">/// cursor moving continuously from the type target to the submit target</span>
<a id="L682"></a><span class="ln"> 682</span>    <span class="hljs-comment">/// rather than resetting. Distinct from two separate `Step`s so the</span>
<a id="L683"></a><span class="ln"> 683</span>    <span class="hljs-comment">/// caption (&quot;3/3 &#183; Evaluate F#&quot;) narrates it as the one beat it visually</span>
<a id="L684"></a><span class="ln"> 684</span>    <span class="hljs-comment">/// is; &#167;9&#39;s &quot;watch SageFs evaluate F# live&quot; demo needs exactly this.</span>
<a id="L685"></a><span class="ln"> 685</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TypeThenClick</span> <span class="hljs-keyword">of</span> typeTarget<span class="hljs-symbol">:</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">*</span> text<span class="hljs-symbol">:</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">*</span> seed<span class="hljs-symbol">:</span> <span class="hljs-title">CadenceSeed</span> <span class="hljs-symbol">*</span> submitTarget<span class="hljs-symbol">:</span> <span class="hljs-title">Target</span>
<a id="L686"></a><span class="ln"> 686</span>    <span class="hljs-comment">/// Click `preClickTarget` (e.g. expand a collapsed panel), THEN type</span>
<a id="L687"></a><span class="ln"> 687</span>    <span class="hljs-comment">/// `text` at `typeTarget`, THEN click `submitTarget` — all as one</span>
<a id="L688"></a><span class="ln"> 688</span>    <span class="hljs-comment">/// uninterrupted step. Distinct from chaining a separate pre-click step</span>
<a id="L689"></a><span class="ln"> 689</span>    <span class="hljs-comment">/// before a `TypeThenClick` one: measured directly against real</span>
<a id="L690"></a><span class="ln"> 690</span>    <span class="hljs-comment">/// recordings, a dashboard whose collapsed-panel state does not survive</span>
<a id="L691"></a><span class="ln"> 691</span>    <span class="hljs-comment">/// its own server-driven re-render (a genuine upstream defect, out of</span>
<a id="L692"></a><span class="ln"> 692</span>    <span class="hljs-comment">/// scope here) can re-collapse the panel in the gap BETWEEN two steps —</span>
<a id="L693"></a><span class="ln"> 693</span>    <span class="hljs-comment">/// even a short one — so the expand click and the typing that depends on</span>
<a id="L694"></a><span class="ln"> 694</span>    <span class="hljs-comment">/// it must land inside the SAME step, with no step boundary between them.</span>
<a id="L695"></a><span class="ln"> 695</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ClickThenTypeThenClick</span> <span class="hljs-keyword">of</span> preClickTarget<span class="hljs-symbol">:</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">*</span> typeTarget<span class="hljs-symbol">:</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">*</span> text<span class="hljs-symbol">:</span> <span class="hljs-title">Text</span> <span class="hljs-symbol">*</span> seed<span class="hljs-symbol">:</span> <span class="hljs-title">CadenceSeed</span> <span class="hljs-symbol">*</span> submitTarget<span class="hljs-symbol">:</span> <span class="hljs-title">Target</span>
<a id="L696"></a><span class="ln"> 696</span>  
<a id="L697"></a><span class="ln"> 697</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L698"></a><span class="ln"> 698</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Expectation</span> <span class="hljs-symbol">=</span>
<a id="L699"></a><span class="ln"> 699</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PageShows</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DashboardId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Text</span>
<a id="L700"></a><span class="ln"> 700</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppState</span> <span class="hljs-keyword">of</span> <span class="hljs-title">AppRunStateCase</span>
<a id="L701"></a><span class="ln"> 701</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EditorSaved</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SampleFile</span>
<a id="L702"></a><span class="ln"> 702</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TestId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Outcome</span>
<a id="L703"></a><span class="ln"> 703</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NvimBufferContains</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Text</span>
<a id="L704"></a><span class="ln"> 704</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppOutputChanged</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Region</span>
<a id="L705"></a><span class="ln"> 705</span>    <span class="hljs-comment">/// A raw selector&#39;s text content contains `text` — the general-purpose</span>
<a id="L706"></a><span class="ln"> 706</span>    <span class="hljs-comment">/// observation `PageShows` cannot express (it only checks a `DashboardId`</span>
<a id="L707"></a><span class="ln"> 707</span>    <span class="hljs-comment">/// selector&#39;s PRESENCE, never its text — &#167;9&#39;s &quot;session reached Ready&quot;, not</span>
<a id="L708"></a><span class="ln"> 708</span>    <span class="hljs-comment">/// just &quot;the card exists&quot;, and &quot;the eval result value appeared&quot; both need</span>
<a id="L709"></a><span class="ln"> 709</span>    <span class="hljs-comment">/// a text-content check on an arbitrary selector, not just a data-testid</span>
<a id="L710"></a><span class="ln"> 710</span>    <span class="hljs-comment">/// existence check).</span>
<a id="L711"></a><span class="ln"> 711</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PageTextContains</span> <span class="hljs-keyword">of</span> selector<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> text<span class="hljs-symbol">:</span> string
<a id="L712"></a><span class="ln"> 712</span>  
<a id="L713"></a><span class="ln"> 713</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Step</span> <span class="hljs-symbol">=</span>
<a id="L714"></a><span class="ln"> 714</span>    { <span class="hljs-title">Caption</span><span class="hljs-symbol">:</span> <span class="hljs-title">Caption</span>
<a id="L715"></a><span class="ln"> 715</span>      <span class="hljs-title">Action</span><span class="hljs-symbol">:</span> <span class="hljs-title">Action</span>
<a id="L716"></a><span class="ln"> 716</span>      <span class="hljs-title">Expect</span><span class="hljs-symbol">:</span> <span class="hljs-title">Expectation</span>
<a id="L717"></a><span class="ln"> 717</span>      <span class="hljs-title">Dwell</span><span class="hljs-symbol">:</span> <span class="hljs-title">Dwell</span> }
<a id="L718"></a><span class="ln"> 718</span>  
<a id="L719"></a><span class="ln"> 719</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Scenario</span> <span class="hljs-symbol">=</span>
<a id="L720"></a><span class="ln"> 720</span>    { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">ScenarioId</span>
<a id="L721"></a><span class="ln"> 721</span>      <span class="hljs-title">Capability</span><span class="hljs-symbol">:</span> <span class="hljs-title">Capability</span>
<a id="L722"></a><span class="ln"> 722</span>      <span class="hljs-title">Client</span><span class="hljs-symbol">:</span> <span class="hljs-title">Client</span>
<a id="L723"></a><span class="ln"> 723</span>      <span class="hljs-title">App</span><span class="hljs-symbol">:</span> <span class="hljs-title">AppKind</span>
<a id="L724"></a><span class="ln"> 724</span>      <span class="hljs-title">Sample</span><span class="hljs-symbol">:</span> <span class="hljs-title">Sample</span>
<a id="L725"></a><span class="ln"> 725</span>      <span class="hljs-title">Layout</span><span class="hljs-symbol">:</span> <span class="hljs-title">LayoutTemplate</span>
<a id="L726"></a><span class="ln"> 726</span>      <span class="hljs-title">Steps</span><span class="hljs-symbol">:</span> <span class="hljs-title">Step</span> list
<a id="L727"></a><span class="ln"> 727</span>      <span class="hljs-title">Cost</span><span class="hljs-symbol">:</span> <span class="hljs-title">CostClass</span>
<a id="L728"></a><span class="ln"> 728</span>      <span class="hljs-title">Masks</span><span class="hljs-symbol">:</span> <span class="hljs-title">Region</span> list }
<a id="L729"></a><span class="ln"> 729</span>  
<a id="L730"></a><span class="ln"> 730</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L731"></a><span class="ln"> 731</span>  <span class="hljs-comment">// Isolation, resources, scheduling (&#167;4.1, &#167;4.2).</span>
<a id="L732"></a><span class="ln"> 732</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L733"></a><span class="ln"> 733</span>  
<a id="L734"></a><span class="ln"> 734</span>  <span class="hljs-comment">/// A bwrap sandbox description — the paths bound into a cell (&#167;4.1&#39;s fixed</span>
<a id="L735"></a><span class="ln"> 735</span>  <span class="hljs-comment">/// filesystem layout).</span>
<a id="L736"></a><span class="ln"> 736</span>  <span class="hljs-comment">/// TODO(shape): minimal placeholder; Wave 2 (Phase 0/4) fills in the real</span>
<a id="L737"></a><span class="ln"> 737</span>  <span class="hljs-comment">/// bind-mount table.</span>
<a id="L738"></a><span class="ln"> 738</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Sandbox</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">RootDir</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">ToolchainDir</span><span class="hljs-symbol">:</span> string }
<a id="L739"></a><span class="ln"> 739</span>  
<a id="L740"></a><span class="ln"> 740</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">UserName</span> <span class="hljs-symbol">=</span> <span class="hljs-title">UserName</span> <span class="hljs-keyword">of</span> string
<a id="L741"></a><span class="ln"> 741</span>  
<a id="L742"></a><span class="ln"> 742</span>  <span class="hljs-comment">/// The `env -i` allowlist for the last-resort `ScratchEnv` isolation</span>
<a id="L743"></a><span class="ln"> 743</span>  <span class="hljs-comment">/// strategy (&#167;4.1).</span>
<a id="L744"></a><span class="ln"> 744</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Allowlist</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">EnvVars</span><span class="hljs-symbol">:</span> string list }
<a id="L745"></a><span class="ln"> 745</span>  
<a id="L746"></a><span class="ln"> 746</span>  <span class="hljs-comment">/// The isolation strategy the doctor resolved for this run, strongest first</span>
<a id="L747"></a><span class="ln"> 747</span>  <span class="hljs-comment">/// (&#167;4.1). Chosen once by the doctor, never assumed by a cell.</span>
<a id="L748"></a><span class="ln"> 748</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L749"></a><span class="ln"> 749</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Isolation</span> <span class="hljs-symbol">=</span>
<a id="L750"></a><span class="ln"> 750</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Bubblewrap</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Sandbox</span>
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TempUser</span> <span class="hljs-keyword">of</span> <span class="hljs-title">UserName</span>
<a id="L752"></a><span class="ln"> 752</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ScratchEnv</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Allowlist</span>
<a id="L753"></a><span class="ln"> 753</span>  
<a id="L754"></a><span class="ln"> 754</span>  <span class="hljs-comment">/// Whether a cell&#39;s Raylib/Chromium rendering is software or hardware GL</span>
<a id="L755"></a><span class="ln"> 755</span>  <span class="hljs-comment">/// (&#167;4.2, &#167;5&#39;s `Resources.Gl`).</span>
<a id="L756"></a><span class="ln"> 756</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L757"></a><span class="ln"> 757</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Gl</span> <span class="hljs-symbol">=</span>
<a id="L758"></a><span class="ln"> 758</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SoftwareGl</span>
<a id="L759"></a><span class="ln"> 759</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Hardware</span>
<a id="L760"></a><span class="ln"> 760</span>  
<a id="L761"></a><span class="ln"> 761</span>  <span class="hljs-comment">/// The machine&#39;s measured resources (&#167;4.2), used by `Schedule.plan`.</span>
<a id="L762"></a><span class="ln"> 762</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Resources</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Cores</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">MemoryGb</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">Gl</span><span class="hljs-symbol">:</span> <span class="hljs-title">Gl</span> }
<a id="L763"></a><span class="ln"> 763</span>  
<a id="L764"></a><span class="ln"> 764</span>  <span class="hljs-comment">/// One scenario&#39;s whole world: sandbox, display, and (in Wave 2) the daemon</span>
<a id="L765"></a><span class="ln"> 765</span>  <span class="hljs-comment">/// and actors running inside it (&#167;4.1). A `Cell` cannot exist without its</span>
<a id="L766"></a><span class="ln"> 766</span>  <span class="hljs-comment">/// `Display` — the illegal state &#167;5 calls out (&quot;a `Cell` cannot exist without</span>
<a id="L767"></a><span class="ln"> 767</span>  <span class="hljs-comment">/// its `Display`&quot;) is unrepresentable because the field is required, not</span>
<a id="L768"></a><span class="ln"> 768</span>  <span class="hljs-comment">/// optional.</span>
<a id="L769"></a><span class="ln"> 769</span>  <span class="hljs-comment">/// TODO(shape): minimal placeholder — the daemon/actor handles a live cell</span>
<a id="L770"></a><span class="ln"> 770</span>  <span class="hljs-comment">/// owns are a Wave-2/cell-agent concern (&#167;4.1).</span>
<a id="L771"></a><span class="ln"> 771</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Cell</span> <span class="hljs-symbol">=</span>
<a id="L772"></a><span class="ln"> 772</span>    { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">ScenarioId</span>
<a id="L773"></a><span class="ln"> 773</span>      <span class="hljs-title">Isolation</span><span class="hljs-symbol">:</span> <span class="hljs-title">Isolation</span>
<a id="L774"></a><span class="ln"> 774</span>      <span class="hljs-title">Display</span><span class="hljs-symbol">:</span> <span class="hljs-title">Display</span> }
<a id="L775"></a><span class="ln"> 775</span>  
<a id="L776"></a><span class="ln"> 776</span>  <span class="hljs-comment">/// A batch of cells the scheduler runs together without exceeding the</span>
<a id="L777"></a><span class="ln"> 777</span>  <span class="hljs-comment">/// resource budget (&#167;4.2).</span>
<a id="L778"></a><span class="ln"> 778</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Wave</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Cell</span> list
<a id="L779"></a><span class="ln"> 779</span>  
<a id="L780"></a><span class="ln"> 780</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L781"></a><span class="ln"> 781</span>  <span class="hljs-comment">// Input engine (&#167;4.3).</span>
<a id="L782"></a><span class="ln"> 782</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L783"></a><span class="ln"> 783</span>  
<a id="L784"></a><span class="ln"> 784</span>  <span class="hljs-comment">/// The live X11 server&#39;s keysym → keycode table, fetched once per cell</span>
<a id="L785"></a><span class="ln"> 785</span>  <span class="hljs-comment">/// (`XTest.keyboardMapping`, via `XGetKeyboardMapping`) so `Keymap.resolve`</span>
<a id="L786"></a><span class="ln"> 786</span>  <span class="hljs-comment">/// never hard-codes a layout. `ShiftedKeysyms` names every keysym in</span>
<a id="L787"></a><span class="ln"> 787</span>  <span class="hljs-comment">/// `KeysymToKeycode` that is reachable ONLY by holding Shift while pressing</span>
<a id="L788"></a><span class="ln"> 788</span>  <span class="hljs-comment">/// its keycode — an uppercase letter&#39;s keysym shares a keycode with its</span>
<a id="L789"></a><span class="ln"> 789</span>  <span class="hljs-comment">/// lowercase sibling (`A`/`a` both live on one physical key), and a shifted</span>
<a id="L790"></a><span class="ln"> 790</span>  <span class="hljs-comment">/// punctuation symbol shares a keycode with its unshifted sibling (`|`/`\`,</span>
<a id="L791"></a><span class="ln"> 791</span>  <span class="hljs-comment">/// `&gt;`/`.`) — exactly how a real X11 keyboard mapping is shaped: one keysym</span>
<a id="L792"></a><span class="ln"> 792</span>  <span class="hljs-comment">/// per shift level per keycode, never one keycode per printable character.</span>
<a id="L793"></a><span class="ln"> 793</span>  <span class="hljs-comment">/// A prior placeholder (`identity mapping: keysym == keycode`, never</span>
<a id="L794"></a><span class="ln"> 794</span>  <span class="hljs-comment">/// replaced with a real live fetch) sent raw ASCII codepoints as literal</span>
<a id="L795"></a><span class="ln"> 795</span>  <span class="hljs-comment">/// X11 keycodes to a real display — every punctuation/digit character</span>
<a id="L796"></a><span class="ln"> 796</span>  <span class="hljs-comment">/// landed on whatever unrelated physical key happened to share that keycode</span>
<a id="L797"></a><span class="ln"> 797</span>  <span class="hljs-comment">/// number, corrupting typed text end to end (confirmed against a real</span>
<a id="L798"></a><span class="ln"> 798</span>  <span class="hljs-comment">/// recording: `[1..10] |&gt; List.sum` rendered as `` `ll`&#39;ool ``). This type</span>
<a id="L799"></a><span class="ln"> 799</span>  <span class="hljs-comment">/// exists so that corruption is structurally impossible once the mapping is</span>
<a id="L800"></a><span class="ln"> 800</span>  <span class="hljs-comment">/// actually fetched live: `Keymap.resolve` decides &quot;does this need Shift&quot;</span>
<a id="L801"></a><span class="ln"> 801</span>  <span class="hljs-comment">/// from `ShiftedKeysyms`, never from `Char.IsUpper` alone (which cannot see</span>
<a id="L802"></a><span class="ln"> 802</span>  <span class="hljs-comment">/// shifted punctuation at all).</span>
<a id="L803"></a><span class="ln"> 803</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">KeyboardMapping</span> <span class="hljs-symbol">=</span>
<a id="L804"></a><span class="ln"> 804</span>    { <span class="hljs-title">KeysymToKeycode</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>int, int<span class="hljs-symbol">&gt;</span>
<a id="L805"></a><span class="ln"> 805</span>      <span class="hljs-title">ShiftedKeysyms</span><span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> }
<a id="L806"></a><span class="ln"> 806</span>  
<a id="L807"></a><span class="ln"> 807</span>  <span class="hljs-comment">/// One XTEST wire event, delivered by the bundled `libXtst` P/Invoke edge —</span>
<a id="L808"></a><span class="ln"> 808</span>  <span class="hljs-comment">/// never a hand-rolled X11 wire codec (&#167;4.3).</span>
<a id="L809"></a><span class="ln"> 809</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L810"></a><span class="ln"> 810</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">X11Request</span> <span class="hljs-symbol">=</span>
<a id="L811"></a><span class="ln"> 811</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FakeMotion</span> <span class="hljs-keyword">of</span> x<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> y<span class="hljs-symbol">:</span> int
<a id="L812"></a><span class="ln"> 812</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FakeButton</span> <span class="hljs-keyword">of</span> button<span class="hljs-symbol">:</span> <span class="hljs-title">Button</span> <span class="hljs-symbol">*</span> pressed<span class="hljs-symbol">:</span> <span class="hljs-title">Pressed</span>
<a id="L813"></a><span class="ln"> 813</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FakeKey</span> <span class="hljs-keyword">of</span> keyCode<span class="hljs-symbol">:</span> <span class="hljs-title">KeyCode</span> <span class="hljs-symbol">*</span> pressed<span class="hljs-symbol">:</span> <span class="hljs-title">Pressed</span>
<a id="L814"></a><span class="ln"> 814</span>  
<a id="L815"></a><span class="ln"> 815</span>  <span class="hljs-comment">/// One frame of the synthetic cursor&#39;s path, used both to deliver</span>
<a id="L816"></a><span class="ln"> 816</span>  <span class="hljs-comment">/// `FakeMotion` events and to draw the visible cursor overlay in the</span>
<a id="L817"></a><span class="ln"> 817</span>  <span class="hljs-comment">/// composer (&#167;4.3, &#167;4.6).</span>
<a id="L818"></a><span class="ln"> 818</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PointerFrame</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">At</span><span class="hljs-symbol">:</span> <span class="hljs-title">Point</span>; <span class="hljs-title">TMs</span><span class="hljs-symbol">:</span> int }
<a id="L819"></a><span class="ln"> 819</span>  
<a id="L820"></a><span class="ln"> 820</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L821"></a><span class="ln"> 821</span>  <span class="hljs-comment">// Style, composition, ffmpeg (&#167;4.6, &#167;9).</span>
<a id="L822"></a><span class="ln"> 822</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L823"></a><span class="ln"> 823</span>  
<a id="L824"></a><span class="ln"> 824</span>  <span class="hljs-comment">/// The one place colours live (&#167;9) — every pane in every GIF reads this</span>
<a id="L825"></a><span class="ln"> 825</span>  <span class="hljs-comment">/// record, never a literal hex string at a call site.</span>
<a id="L826"></a><span class="ln"> 826</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Style</span> <span class="hljs-symbol">=</span>
<a id="L827"></a><span class="ln"> 827</span>    { <span class="hljs-title">Ink</span><span class="hljs-symbol">:</span> string
<a id="L828"></a><span class="ln"> 828</span>      <span class="hljs-title">Ground</span><span class="hljs-symbol">:</span> string
<a id="L829"></a><span class="ln"> 829</span>      <span class="hljs-title">Panel</span><span class="hljs-symbol">:</span> string
<a id="L830"></a><span class="ln"> 830</span>      <span class="hljs-title">Rule</span><span class="hljs-symbol">:</span> string
<a id="L831"></a><span class="ln"> 831</span>      <span class="hljs-title">Accent</span><span class="hljs-symbol">:</span> string
<a id="L832"></a><span class="ln"> 832</span>      <span class="hljs-title">Good</span><span class="hljs-symbol">:</span> string
<a id="L833"></a><span class="ln"> 833</span>      <span class="hljs-title">Warn</span><span class="hljs-symbol">:</span> string
<a id="L834"></a><span class="ln"> 834</span>      <span class="hljs-title">Bad</span><span class="hljs-symbol">:</span> string }
<a id="L835"></a><span class="ln"> 835</span>  
<a id="L836"></a><span class="ln"> 836</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Style</span> <span class="hljs-symbol">=</span>
<a id="L837"></a><span class="ln"> 837</span>    <span class="hljs-comment">/// The Kanagawa Wave palette already used by `SageFs/dashboard.css` (&#167;9).</span>
<a id="L838"></a><span class="ln"> 838</span>    <span class="hljs-keyword">let</span> kanagawa <span class="hljs-symbol">=</span>
<a id="L839"></a><span class="ln"> 839</span>      { <span class="hljs-title">Ink</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#dcd7ba&quot;</span>
<a id="L840"></a><span class="ln"> 840</span>        <span class="hljs-title">Ground</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#1f1f28&quot;</span>
<a id="L841"></a><span class="ln"> 841</span>        <span class="hljs-title">Panel</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#2a2a37&quot;</span>
<a id="L842"></a><span class="ln"> 842</span>        <span class="hljs-title">Rule</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#54546d&quot;</span>
<a id="L843"></a><span class="ln"> 843</span>        <span class="hljs-title">Accent</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#7e9cd8&quot;</span>
<a id="L844"></a><span class="ln"> 844</span>        <span class="hljs-title">Good</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#98bb6c&quot;</span>
<a id="L845"></a><span class="ln"> 845</span>        <span class="hljs-title">Warn</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#e6c384&quot;</span>
<a id="L846"></a><span class="ln"> 846</span>        <span class="hljs-title">Bad</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;#ff5d62&quot;</span> }
<a id="L847"></a><span class="ln"> 847</span>  
<a id="L848"></a><span class="ln"> 848</span>  <span class="hljs-comment">/// One step&#39;s own timing, in the runner&#39;s stopwatch-relative milliseconds</span>
<a id="L849"></a><span class="ln"> 849</span>  <span class="hljs-comment">/// (&#167;4.1&#39;s `StepLog`: `StartedMs`/`EndedMs`/`ObservedAtMs`) — needed by the</span>
<a id="L850"></a><span class="ln"> 850</span>  <span class="hljs-comment">/// composer to place the click ripple at the moment its expectation was</span>
<a id="L851"></a><span class="ln"> 851</span>  <span class="hljs-comment">/// actually observed, and to spread the synthetic-cursor holds across the</span>
<a id="L852"></a><span class="ln"> 852</span>  <span class="hljs-comment">/// step&#39;s own recorded duration (&#167;4.6, &#167;9).</span>
<a id="L853"></a><span class="ln"> 853</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StepTiming</span> <span class="hljs-symbol">=</span>
<a id="L854"></a><span class="ln"> 854</span>    { <span class="hljs-title">StartedMs</span><span class="hljs-symbol">:</span> int
<a id="L855"></a><span class="ln"> 855</span>      <span class="hljs-title">EndedMs</span><span class="hljs-symbol">:</span> int
<a id="L856"></a><span class="ln"> 856</span>      <span class="hljs-title">ObservedAtMs</span><span class="hljs-symbol">:</span> int }
<a id="L857"></a><span class="ln"> 857</span>  
<a id="L858"></a><span class="ln"> 858</span>  <span class="hljs-comment">/// The pure plan `Compose.plan` produces from a `StepLog` — everything</span>
<a id="L859"></a><span class="ln"> 859</span>  <span class="hljs-comment">/// `Ffmpeg.render` needs to build the one filtergraph, with no ffmpeg-string</span>
<a id="L860"></a><span class="ln"> 860</span>  <span class="hljs-comment">/// concerns leaking into it.</span>
<a id="L861"></a><span class="ln"> 861</span>  <span class="hljs-comment">/// TODO(shape): minimal placeholder; the exact fields (segment ordering,</span>
<a id="L862"></a><span class="ln"> 862</span>  <span class="hljs-comment">/// per-step caption/magnifier data) are a Wave-2 `Compose.fs` concern.</span>
<a id="L863"></a><span class="ln"> 863</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ComposePlan</span> <span class="hljs-symbol">=</span>
<a id="L864"></a><span class="ln"> 864</span>    { <span class="hljs-title">Segments</span><span class="hljs-symbol">:</span> string list
<a id="L865"></a><span class="ln"> 865</span>      <span class="hljs-title">Layout</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ActorId</span>, <span class="hljs-title">Rect</span><span class="hljs-symbol">&gt;</span>
<a id="L866"></a><span class="ln"> 866</span>      <span class="hljs-title">Style</span><span class="hljs-symbol">:</span> <span class="hljs-title">Style</span>
<a id="L867"></a><span class="ln"> 867</span>      <span class="hljs-title">Captions</span><span class="hljs-symbol">:</span> <span class="hljs-title">Caption</span> list
<a id="L868"></a><span class="ln"> 868</span>      <span class="hljs-comment">// Same length as Segments/Captions — one per step, in step order; `[]` for</span>
<a id="L869"></a><span class="ln"> 869</span>      <span class="hljs-comment">// a step with no pointer motion. Magnifier is the editor pane&#39;s rect when</span>
<a id="L870"></a><span class="ln"> 870</span>      <span class="hljs-comment">// the layout has one (None for DashboardOnly). (&#167;4.6)</span>
<a id="L871"></a><span class="ln"> 871</span>      <span class="hljs-title">PointerPaths</span><span class="hljs-symbol">:</span> <span class="hljs-title">Point</span> list list
<a id="L872"></a><span class="ln"> 872</span>      <span class="hljs-comment">// Same length as Segments — each segment&#39;s own local timing, used to</span>
<a id="L873"></a><span class="ln"> 873</span>      <span class="hljs-comment">// place the cursor holds and the click ripple within THAT segment&#39;s own</span>
<a id="L874"></a><span class="ln"> 874</span>      <span class="hljs-comment">// timeline (every `-i` input to a multi-input `-filter_complex` has its</span>
<a id="L875"></a><span class="ln"> 875</span>      <span class="hljs-comment">// own PTS starting near zero, so ripple/cursor timing is always relative</span>
<a id="L876"></a><span class="ln"> 876</span>      <span class="hljs-comment">// to the owning step, never the whole concatenated run). (&#167;4.6)</span>
<a id="L877"></a><span class="ln"> 877</span>      <span class="hljs-title">Timings</span><span class="hljs-symbol">:</span> <span class="hljs-title">StepTiming</span> list
<a id="L878"></a><span class="ln"> 878</span>      <span class="hljs-title">Magnifier</span><span class="hljs-symbol">:</span> <span class="hljs-title">Rect</span> option }
<a id="L879"></a><span class="ln"> 879</span>  
<a id="L880"></a><span class="ln"> 880</span>  <span class="hljs-comment">/// A pad name in a `-filter_complex` graph (&#167;4.6): `Input i` is ffmpeg&#39;s own</span>
<a id="L881"></a><span class="ln"> 881</span>  <span class="hljs-comment">/// `-i` stream (rendered `i:v`), `Named s` is a label produced by an earlier</span>
<a id="L882"></a><span class="ln"> 882</span>  <span class="hljs-comment">/// node in the same graph (rendered `s`). Modeling pads as data means a</span>
<a id="L883"></a><span class="ln"> 883</span>  <span class="hljs-comment">/// `[0:v]`/`[s3]`-style bracket never has to be hand-formatted more than once</span>
<a id="L884"></a><span class="ln"> 884</span>  <span class="hljs-comment">/// (`Ffmpeg.toCommandString` is the one place that happens).</span>
<a id="L885"></a><span class="ln"> 885</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L886"></a><span class="ln"> 886</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Pad</span> <span class="hljs-symbol">=</span>
<a id="L887"></a><span class="ln"> 887</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Input</span> <span class="hljs-keyword">of</span> index<span class="hljs-symbol">:</span> int
<a id="L888"></a><span class="ln"> 888</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Named</span> <span class="hljs-keyword">of</span> label<span class="hljs-symbol">:</span> string
<a id="L889"></a><span class="ln"> 889</span>  
<a id="L890"></a><span class="ln"> 890</span>  <span class="hljs-comment">/// One dimension of a `drawbox` rectangle: either a fixed pixel value or a</span>
<a id="L891"></a><span class="ln"> 891</span>  <span class="hljs-comment">/// raw ffmpeg filter EXPRESSION string (ffmpeg&#39;s own `t`-in-seconds</span>
<a id="L892"></a><span class="ln"> 892</span>  <span class="hljs-comment">/// expression language, e.g. `&quot;min(8+80*t,28)&quot;`) — needed for the click</span>
<a id="L893"></a><span class="ln"> 893</span>  <span class="hljs-comment">/// ripple&#39;s 8px→28px growth over 250ms (&#167;9), which a fixed `Rect` cannot</span>
<a id="L894"></a><span class="ln"> 894</span>  <span class="hljs-comment">/// express. `Expr` is deliberately just a `string`: ffmpeg&#39;s expression</span>
<a id="L895"></a><span class="ln"> 895</span>  <span class="hljs-comment">/// grammar is its own closed language already validated by ffmpeg itself at</span>
<a id="L896"></a><span class="ln"> 896</span>  <span class="hljs-comment">/// run time, and re-typing it as an F# AST here would just be a second,</span>
<a id="L897"></a><span class="ln"> 897</span>  <span class="hljs-comment">/// out-of-sync parser for the same thing `toCommandString` already treats as</span>
<a id="L898"></a><span class="ln"> 898</span>  <span class="hljs-comment">/// a single opaque, hand-verified literal (mirrors `toCommandString`&#39;s own</span>
<a id="L899"></a><span class="ln"> 899</span>  <span class="hljs-comment">/// &quot;every case below is a fixed, hand-verified ffmpeg filter syntax&quot; doctrine</span>
<a id="L900"></a><span class="ln"> 900</span>  <span class="hljs-comment">/// applied at the sub-argument level).</span>
<a id="L901"></a><span class="ln"> 901</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L902"></a><span class="ln"> 902</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Extent</span> <span class="hljs-symbol">=</span>
<a id="L903"></a><span class="ln"> 903</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fixed</span> <span class="hljs-keyword">of</span> pixels<span class="hljs-symbol">:</span> int
<a id="L904"></a><span class="ln"> 904</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Expr</span> <span class="hljs-keyword">of</span> expression<span class="hljs-symbol">:</span> string
<a id="L905"></a><span class="ln"> 905</span>  
<a id="L906"></a><span class="ln"> 906</span>  <span class="hljs-comment">/// A `drawbox` rectangle whose edges may vary over time (&#167;9&#39;s growing click</span>
<a id="L907"></a><span class="ln"> 907</span>  <span class="hljs-comment">/// ripple) or stay fixed (every other box this tool draws). Field names</span>
<a id="L908"></a><span class="ln"> 908</span>  <span class="hljs-comment">/// deliberately differ from `Rect`&#39;s `X`/`Y`/`W`/`H` (`Left`/`Top`/</span>
<a id="L909"></a><span class="ln"> 909</span>  <span class="hljs-comment">/// `BoxWidth`/`BoxHeight`) — F# resolves an ambiguous `{ X = ...; Y = ... }`</span>
<a id="L910"></a><span class="ln"> 910</span>  <span class="hljs-comment">/// record literal to whichever same-named-field record was declared LAST, so</span>
<a id="L911"></a><span class="ln"> 911</span>  <span class="hljs-comment">/// reusing `Rect`&#39;s field names here would silently repoint every existing</span>
<a id="L912"></a><span class="ln"> 912</span>  <span class="hljs-comment">/// `Rect` literal in `Layout.fs`/`CellAgent.fs` at this new type instead.</span>
<a id="L913"></a><span class="ln"> 913</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TimedRect</span> <span class="hljs-symbol">=</span>
<a id="L914"></a><span class="ln"> 914</span>    { <span class="hljs-title">Left</span><span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span>
<a id="L915"></a><span class="ln"> 915</span>      <span class="hljs-title">Top</span><span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span>
<a id="L916"></a><span class="ln"> 916</span>      <span class="hljs-title">BoxWidth</span><span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span>
<a id="L917"></a><span class="ln"> 917</span>      <span class="hljs-title">BoxHeight</span><span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span> }
<a id="L918"></a><span class="ln"> 918</span>  
<a id="L919"></a><span class="ln"> 919</span>  <span class="hljs-comment">/// Whether a `drawbox` is solid or a hollow ring of the given pixel width —</span>
<a id="L920"></a><span class="ln"> 920</span>  <span class="hljs-comment">/// the click ripple (&#167;9: &quot;Accent ring&quot;) is a hollow, growing box; the caption</span>
<a id="L921"></a><span class="ln"> 921</span>  <span class="hljs-comment">/// band and progress dots are solid fills.</span>
<a id="L922"></a><span class="ln"> 922</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L923"></a><span class="ln"> 923</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Thickness</span> <span class="hljs-symbol">=</span>
<a id="L924"></a><span class="ln"> 924</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fill</span>
<a id="L925"></a><span class="ln"> 925</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Outline</span> <span class="hljs-keyword">of</span> pixels<span class="hljs-symbol">:</span> int
<a id="L926"></a><span class="ln"> 926</span>  
<a id="L927"></a><span class="ln"> 927</span>  <span class="hljs-comment">/// One ffmpeg filtergraph operation, modeled as data so a filter chain is</span>
<a id="L928"></a><span class="ln"> 928</span>  <span class="hljs-comment">/// testable and can never drift into a broken hand-written command string</span>
<a id="L929"></a><span class="ln"> 929</span>  <span class="hljs-comment">/// (&#167;4.6). `MpDecimate`/`SetPts` are applied together, deliberately never</span>
<a id="L930"></a><span class="ln"> 930</span>  <span class="hljs-comment">/// alongside `Fps` (&#167;4.6: the dedup/fps ordering bug this avoids).</span>
<a id="L931"></a><span class="ln"> 931</span>  <span class="hljs-comment">///</span>
<a id="L932"></a><span class="ln"> 932</span>  <span class="hljs-comment">/// `Labeled`/`Complex` are what let this DU express a REAL multi-input</span>
<a id="L933"></a><span class="ln"> 933</span>  <span class="hljs-comment">/// `-filter_complex` (&#167;4.6 Wave-3 gap this module closes): `Labeled(ins,</span>
<a id="L934"></a><span class="ln"> 934</span>  <span class="hljs-comment">/// filter, outs)` renders as ffmpeg&#39;s own `[in1][in2]...filterchain[out1]`</span>
<a id="L935"></a><span class="ln"> 935</span>  <span class="hljs-comment">/// node syntax, and `Complex` joins an ordered list of such nodes with `;` —</span>
<a id="L936"></a><span class="ln"> 936</span>  <span class="hljs-comment">/// ffmpeg&#39;s own node separator — so a `Concat`/`Overlay`/`PaletteUse` node</span>
<a id="L937"></a><span class="ln"> 937</span>  <span class="hljs-comment">/// can finally carry the pad labels its multi-input ffmpeg filter actually</span>
<a id="L938"></a><span class="ln"> 938</span>  <span class="hljs-comment">/// requires, entirely as typed data.</span>
<a id="L939"></a><span class="ln"> 939</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L940"></a><span class="ln"> 940</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FilterGraph</span> <span class="hljs-symbol">=</span>
<a id="L941"></a><span class="ln"> 941</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Scale</span> <span class="hljs-keyword">of</span> width<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> height<span class="hljs-symbol">:</span> int
<a id="L942"></a><span class="ln"> 942</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fps</span> <span class="hljs-keyword">of</span> int
<a id="L943"></a><span class="ln"> 943</span>    <span class="hljs-comment">/// A two-input filter: overlays a second video/image pad onto the first at</span>
<a id="L944"></a><span class="ln"> 944</span>    <span class="hljs-comment">/// (`x`,`y`), optionally gated to a time window. `x`/`y` are `Extent` (not</span>
<a id="L945"></a><span class="ln"> 945</span>    <span class="hljs-comment">/// bare ints) so a position can reference ffmpeg&#39;s own `overlay_w`/</span>
<a id="L946"></a><span class="ln"> 946</span>    <span class="hljs-comment">/// `overlay_h` runtime variables (e.g. `&quot;620-overlay_w/2&quot;` to keep a</span>
<a id="L947"></a><span class="ln"> 947</span>    <span class="hljs-comment">/// time-varying-sized overlay centered) without the composer having to</span>
<a id="L948"></a><span class="ln"> 948</span>    <span class="hljs-comment">/// duplicate whatever sizing formula scaled that overlay in the first</span>
<a id="L949"></a><span class="ln"> 949</span>    <span class="hljs-comment">/// place (&#167;4.6, &#167;9&#39;s click ripple).</span>
<a id="L950"></a><span class="ln"> 950</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Overlay</span> <span class="hljs-keyword">of</span> x<span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span> <span class="hljs-symbol">*</span> y<span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span> <span class="hljs-symbol">*</span> enable<span class="hljs-symbol">:</span> string option
<a id="L951"></a><span class="ln"> 951</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DrawBox</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Rect</span> <span class="hljs-symbol">*</span> color<span class="hljs-symbol">:</span> string
<a id="L952"></a><span class="ln"> 952</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DrawText</span> <span class="hljs-keyword">of</span> text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> x<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> y<span class="hljs-symbol">:</span> int
<a id="L953"></a><span class="ln"> 953</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Crop</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Rect</span>
<a id="L954"></a><span class="ln"> 954</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Concat</span> <span class="hljs-keyword">of</span> inputs<span class="hljs-symbol">:</span> int
<a id="L955"></a><span class="ln"> 955</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MpDecimate</span>
<a id="L956"></a><span class="ln"> 956</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SetPts</span> <span class="hljs-keyword">of</span> factor<span class="hljs-symbol">:</span> float
<a id="L957"></a><span class="ln"> 957</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PaletteGen</span> <span class="hljs-keyword">of</span> statsMode<span class="hljs-symbol">:</span> string
<a id="L958"></a><span class="ln"> 958</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PaletteUse</span> <span class="hljs-keyword">of</span> dither<span class="hljs-symbol">:</span> string
<a id="L959"></a><span class="ln"> 959</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Chain</span> <span class="hljs-keyword">of</span> <span class="hljs-title">FilterGraph</span> list
<a id="L960"></a><span class="ln"> 960</span>    <span class="hljs-comment">/// A `drawbox` that may be translucent (`alpha`), time-varying</span>
<a id="L961"></a><span class="ln"> 961</span>    <span class="hljs-comment">/// (`TimedRect`&#39;s `Extent.Expr` edges), a hollow ring (`Thickness.Outline`),</span>
<a id="L962"></a><span class="ln"> 962</span>    <span class="hljs-comment">/// and/or gated to a time window (`enable`, ffmpeg&#39;s own `between(t,a,b)`</span>
<a id="L963"></a><span class="ln"> 963</span>    <span class="hljs-comment">/// idiom) — the synthetic cursor hold, the click ripple, and the</span>
<a id="L964"></a><span class="ln"> 964</span>    <span class="hljs-comment">/// translucent caption band (&#167;9) are all this one case.</span>
<a id="L965"></a><span class="ln"> 965</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DrawBoxTimed</span> <span class="hljs-keyword">of</span> rect<span class="hljs-symbol">:</span> <span class="hljs-title">TimedRect</span> <span class="hljs-symbol">*</span> color<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> alpha<span class="hljs-symbol">:</span> float option <span class="hljs-symbol">*</span> thickness<span class="hljs-symbol">:</span> <span class="hljs-title">Thickness</span> <span class="hljs-symbol">*</span> enable<span class="hljs-symbol">:</span> string option
<a id="L966"></a><span class="ln"> 966</span>    <span class="hljs-comment">/// A `drawtext` with the color/size/optional time-gating `DrawText` does</span>
<a id="L967"></a><span class="ln"> 967</span>    <span class="hljs-comment">/// not carry — the caption text, the tabular step counter, and (were it</span>
<a id="L968"></a><span class="ln"> 968</span>    <span class="hljs-comment">/// ever gated to one step) any other styled overlay text (&#167;9).</span>
<a id="L969"></a><span class="ln"> 969</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DrawTextStyled</span> <span class="hljs-keyword">of</span> text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> x<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> y<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> color<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> fontSize<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> enable<span class="hljs-symbol">:</span> string option
<a id="L970"></a><span class="ln"> 970</span>    <span class="hljs-comment">/// ffmpeg&#39;s `split` filter: one input pad fanning out to N identical output</span>
<a id="L971"></a><span class="ln"> 971</span>    <span class="hljs-comment">/// pads — the mechanism a self-referential picture-in-picture (the</span>
<a id="L972"></a><span class="ln"> 972</span>    <span class="hljs-comment">/// magnifier) or a two-pass palette needs, since neither can be expressed</span>
<a id="L973"></a><span class="ln"> 973</span>    <span class="hljs-comment">/// as a single-input `Chain` (&#167;4.6).</span>
<a id="L974"></a><span class="ln"> 974</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Split</span> <span class="hljs-keyword">of</span> outputs<span class="hljs-symbol">:</span> int
<a id="L975"></a><span class="ln"> 975</span>    <span class="hljs-comment">/// `scale` with `Extent` width/height and `eval=frame` always on — needed</span>
<a id="L976"></a><span class="ln"> 976</span>    <span class="hljs-comment">/// when a dimension is a `t`-varying expression (ffmpeg&#39;s `scale` only</span>
<a id="L977"></a><span class="ln"> 977</span>    <span class="hljs-comment">/// re-evaluates expression options once at init unless told otherwise),</span>
<a id="L978"></a><span class="ln"> 978</span>    <span class="hljs-comment">/// which is how the click ripple&#39;s PNG grows 8→28px over 250ms (&#167;9)</span>
<a id="L979"></a><span class="ln"> 979</span>    <span class="hljs-comment">/// without the composer hand-computing per-frame sizes itself.</span>
<a id="L980"></a><span class="ln"> 980</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ScaleTimed</span> <span class="hljs-keyword">of</span> width<span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span> <span class="hljs-symbol">*</span> height<span class="hljs-symbol">:</span> <span class="hljs-title">Extent</span>
<a id="L981"></a><span class="ln"> 981</span>    <span class="hljs-comment">/// `tpad=stop_mode=clone:stop_duration=&lt;seconds&gt;` — clones the LAST frame</span>
<a id="L982"></a><span class="ln"> 982</span>    <span class="hljs-comment">/// for `stopDurationSec` more seconds before the stream ends (&#167;9: &quot;final</span>
<a id="L983"></a><span class="ln"> 983</span>    <span class="hljs-comment">/// frame held 2.0s before the loop restarts&quot;). Without this the GIF&#39;s own</span>
<a id="L984"></a><span class="ln"> 984</span>    <span class="hljs-comment">/// infinite loop snaps straight back to frame 0 the instant the last real</span>
<a id="L985"></a><span class="ln"> 985</span>    <span class="hljs-comment">/// frame&#39;s own short per-frame delay elapses.</span>
<a id="L986"></a><span class="ln"> 986</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Tpad</span> <span class="hljs-keyword">of</span> stopDurationSec<span class="hljs-symbol">:</span> float
<a id="L987"></a><span class="ln"> 987</span>    <span class="hljs-comment">/// One `-filter_complex` node: `inputs` feed `filter` (itself often a</span>
<a id="L988"></a><span class="ln"> 988</span>    <span class="hljs-comment">/// `Chain`), producing `outputs`. The ONLY place a bracketed pad name is</span>
<a id="L989"></a><span class="ln"> 989</span>    <span class="hljs-comment">/// attached to a filter.</span>
<a id="L990"></a><span class="ln"> 990</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Labeled</span> <span class="hljs-keyword">of</span> inputs<span class="hljs-symbol">:</span> <span class="hljs-title">Pad</span> list <span class="hljs-symbol">*</span> filter<span class="hljs-symbol">:</span> <span class="hljs-title">FilterGraph</span> <span class="hljs-symbol">*</span> outputs<span class="hljs-symbol">:</span> <span class="hljs-title">Pad</span> list
<a id="L991"></a><span class="ln"> 991</span>    <span class="hljs-comment">/// An ordered list of `Labeled` (or other) nodes forming one full</span>
<a id="L992"></a><span class="ln"> 992</span>    <span class="hljs-comment">/// `-filter_complex` graph, `;`-joined by `toCommandString`.</span>
<a id="L993"></a><span class="ln"> 993</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Complex</span> <span class="hljs-keyword">of</span> nodes<span class="hljs-symbol">:</span> <span class="hljs-title">FilterGraph</span> list
<a id="L994"></a><span class="ln"> 994</span>  
<a id="L995"></a><span class="ln"> 995</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L996"></a><span class="ln"> 996</span>  <span class="hljs-comment">// The runner ⇄ cell-agent wire shapes (&#167;4.1) and freshness (&#167;4.10).</span>
<a id="L997"></a><span class="ln"> 997</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L998"></a><span class="ln"> 998</span>  
<a id="L999"></a><span class="ln"> 999</span>  <span class="hljs-comment">/// The JSON the runner sends a cell-agent over the one stdio pipe (&#167;4.1).</span>
<a id="L1000"></a><span class="ln">1000</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ScenarioPlan</span> <span class="hljs-symbol">=</span>
<a id="L1001"></a><span class="ln">1001</span>    { <span class="hljs-title">ScenarioId</span><span class="hljs-symbol">:</span> <span class="hljs-title">ScenarioId</span>
<a id="L1002"></a><span class="ln">1002</span>      <span class="hljs-title">Layout</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ActorId</span>, <span class="hljs-title">Rect</span><span class="hljs-symbol">&gt;</span>
<a id="L1003"></a><span class="ln">1003</span>      <span class="hljs-title">Seed</span><span class="hljs-symbol">:</span> <span class="hljs-title">Seed</span>
<a id="L1004"></a><span class="ln">1004</span>      <span class="hljs-title">Steps</span><span class="hljs-symbol">:</span> <span class="hljs-title">Step</span> list }
<a id="L1005"></a><span class="ln">1005</span>  
<a id="L1006"></a><span class="ln">1006</span>  <span class="hljs-comment">/// One step&#39;s result, as the cell-agent streams it back (&#167;4.1).</span>
<a id="L1007"></a><span class="ln">1007</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StepRecord</span> <span class="hljs-symbol">=</span>
<a id="L1008"></a><span class="ln">1008</span>    { <span class="hljs-title">Index</span><span class="hljs-symbol">:</span> int
<a id="L1009"></a><span class="ln">1009</span>      <span class="hljs-title">Caption</span><span class="hljs-symbol">:</span> <span class="hljs-title">Caption</span>
<a id="L1010"></a><span class="ln">1010</span>      <span class="hljs-title">Segment</span><span class="hljs-symbol">:</span> string
<a id="L1011"></a><span class="ln">1011</span>      <span class="hljs-title">StartedMs</span><span class="hljs-symbol">:</span> int
<a id="L1012"></a><span class="ln">1012</span>      <span class="hljs-title">EndedMs</span><span class="hljs-symbol">:</span> int
<a id="L1013"></a><span class="ln">1013</span>      <span class="hljs-title">PointerPath</span><span class="hljs-symbol">:</span> <span class="hljs-title">Point</span> list
<a id="L1014"></a><span class="ln">1014</span>      <span class="hljs-title">ObservedAtMs</span><span class="hljs-symbol">:</span> int
<a id="L1015"></a><span class="ln">1015</span>      <span class="hljs-title">Outcome</span><span class="hljs-symbol">:</span> <span class="hljs-title">Outcome</span> }
<a id="L1016"></a><span class="ln">1016</span>  
<a id="L1017"></a><span class="ln">1017</span>  <span class="hljs-comment">/// What a cell returns for a whole scenario (&#167;4.1, &#167;4.5).</span>
<a id="L1018"></a><span class="ln">1018</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StepLog</span> <span class="hljs-symbol">=</span>
<a id="L1019"></a><span class="ln">1019</span>    { <span class="hljs-title">ScenarioId</span><span class="hljs-symbol">:</span> <span class="hljs-title">ScenarioId</span>
<a id="L1020"></a><span class="ln">1020</span>      <span class="hljs-title">Steps</span><span class="hljs-symbol">:</span> <span class="hljs-title">StepRecord</span> list }
<a id="L1021"></a><span class="ln">1021</span>  
<a id="L1022"></a><span class="ln">1022</span>  <span class="hljs-comment">/// One fingerprint category a scenario&#39;s content depends on (&#167;4.10). A DU,</span>
<a id="L1023"></a><span class="ln">1023</span>  <span class="hljs-comment">/// not a string, so `check`&#39;s &quot;changed: Input list&quot; names *what kind* of</span>
<a id="L1024"></a><span class="ln">1024</span>  <span class="hljs-comment">/// thing changed without parsing prose.</span>
<a id="L1025"></a><span class="ln">1025</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1026"></a><span class="ln">1026</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Input</span> <span class="hljs-symbol">=</span>
<a id="L1027"></a><span class="ln">1027</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SampleTree</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Sample</span>
<a id="L1028"></a><span class="ln">1028</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ClientSurface</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Client</span>
<a id="L1029"></a><span class="ln">1029</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonRoutes</span>
<a id="L1030"></a><span class="ln">1030</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ScenarioDefinition</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ScenarioId</span>
<a id="L1031"></a><span class="ln">1031</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StyleAndProfiles</span>
<a id="L1032"></a><span class="ln">1032</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ToolVersions</span>
<a id="L1033"></a><span class="ln">1033</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NvimPluginCommit</span> <span class="hljs-keyword">of</span> string
<a id="L1034"></a><span class="ln">1034</span>  
<a id="L1035"></a><span class="ln">1035</span>  <span class="hljs-comment">/// One fingerprint category already resolved to its current content hash</span>
<a id="L1036"></a><span class="ln">1036</span>  <span class="hljs-comment">/// (&#167;4.10). A category alone can&#39;t be hashed or diffed against a prior</span>
<a id="L1037"></a><span class="ln">1037</span>  <span class="hljs-comment">/// recording, so this is what `Fingerprint.ofInputs`/`check` actually take:</span>
<a id="L1038"></a><span class="ln">1038</span>  <span class="hljs-comment">/// pre-hashed data (a git blob hash, computed by the edge in Wave 3), never</span>
<a id="L1039"></a><span class="ln">1039</span>  <span class="hljs-comment">/// a filesystem/git lookup of their own.</span>
<a id="L1040"></a><span class="ln">1040</span>  <span class="hljs-comment">/// TODO(shape): additive for the Schedule/Fingerprint planners (Wave 2).</span>
<a id="L1041"></a><span class="ln">1041</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ResolvedInput</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Category</span><span class="hljs-symbol">:</span> <span class="hljs-title">Input</span>; <span class="hljs-title">Hash</span><span class="hljs-symbol">:</span> <span class="hljs-title">Digest</span> }
<a id="L1042"></a><span class="ln">1042</span>  
<a id="L1043"></a><span class="ln">1043</span>  <span class="hljs-comment">/// The full set of fingerprint categories one scenario declares, each</span>
<a id="L1044"></a><span class="ln">1044</span>  <span class="hljs-comment">/// already resolved to its current content hash (&#167;4.10) — coarse-but-safe</span>
<a id="L1045"></a><span class="ln">1045</span>  <span class="hljs-comment">/// whole trees, composed by `Client &#215; Sample &#215; Capability`.</span>
<a id="L1046"></a><span class="ln">1046</span>  <span class="hljs-comment">/// TODO(shape): the Wave-1 skeleton had this as bare `Input list`; a bare</span>
<a id="L1047"></a><span class="ln">1047</span>  <span class="hljs-comment">/// category can&#39;t be hashed, so Wave 2 pairs each with its resolved digest.</span>
<a id="L1048"></a><span class="ln">1048</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Inputs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ResolvedInput</span> list
<a id="L1049"></a><span class="ln">1049</span>  
<a id="L1050"></a><span class="ln">1050</span>  <span class="hljs-comment">/// Whether a manifest already recorded input digests for a scenario. A DU</span>
<a id="L1051"></a><span class="ln">1051</span>  <span class="hljs-comment">/// instead of `Inputs option`, so &quot;never recorded&quot; is a first-class reason</span>
<a id="L1052"></a><span class="ln">1052</span>  <span class="hljs-comment">/// rather than an absent value a caller must remember to interpret.</span>
<a id="L1053"></a><span class="ln">1053</span>  <span class="hljs-comment">/// TODO(shape): `At` carries the previously-resolved per-input digests</span>
<a id="L1054"></a><span class="ln">1054</span>  <span class="hljs-comment">/// (not one combined blob) because `Fingerprint.check` must report EXACTLY</span>
<a id="L1055"></a><span class="ln">1055</span>  <span class="hljs-comment">/// which `Input` categories changed (&#167;4.10&#39;s &quot;sagefs.nvim @ 3f2a…→ce2f…,</span>
<a id="L1056"></a><span class="ln">1056</span>  <span class="hljs-comment">/// SageFs.Samples.RaylibGame/RaylibGame.fs&quot; example) — one aggregate digest</span>
<a id="L1057"></a><span class="ln">1057</span>  <span class="hljs-comment">/// can prove *that* something changed but never *what*. `manifest.json`</span>
<a id="L1058"></a><span class="ln">1058</span>  <span class="hljs-comment">/// persisting this same per-input list (rather than a lone hash) is Wave 3&#39;s</span>
<a id="L1059"></a><span class="ln">1059</span>  <span class="hljs-comment">/// concern, not this pure module&#39;s.</span>
<a id="L1060"></a><span class="ln">1060</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1061"></a><span class="ln">1061</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RecordedDigest</span> <span class="hljs-symbol">=</span>
<a id="L1062"></a><span class="ln">1062</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Never</span>
<a id="L1063"></a><span class="ln">1063</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">At</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Inputs</span>
<a id="L1064"></a><span class="ln">1064</span>  
<a id="L1065"></a><span class="ln">1065</span>  <span class="hljs-comment">/// `sagefs-demos check`&#39;s result for one scenario (&#167;4.10, &#167;1).</span>
<a id="L1066"></a><span class="ln">1066</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1067"></a><span class="ln">1067</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Freshness</span> <span class="hljs-symbol">=</span>
<a id="L1068"></a><span class="ln">1068</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fresh</span>
<a id="L1069"></a><span class="ln">1069</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stale</span> <span class="hljs-keyword">of</span> changed<span class="hljs-symbol">:</span> <span class="hljs-title">Input</span> list
<a id="L1070"></a><span class="ln">1070</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Missing</span>
<a id="L1071"></a><span class="ln">1071</span>  
<a id="L1072"></a><span class="ln">1072</span>  <span class="hljs-comment">/// A rendered storyboard strip (&#167;4.8) — an SVG document, kept as a distinct</span>
<a id="L1073"></a><span class="ln">1073</span>  <span class="hljs-comment">/// type rather than a bare `string` so a call site can&#39;t confuse it with any</span>
<a id="L1074"></a><span class="ln">1074</span>  <span class="hljs-comment">/// other text.</span>
<a id="L1075"></a><span class="ln">1075</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Svg</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Svg</span> <span class="hljs-keyword">of</span> string
<a id="L1076"></a><span class="ln">1076</span>  
<a id="L1077"></a><span class="ln">1077</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L1078"></a><span class="ln">1078</span>  <span class="hljs-comment">// The impure edge (&#167;5) — injected, never called from a pure planner.</span>
<a id="L1079"></a><span class="ln">1079</span>  <span class="hljs-comment">// ---------------------------------------------------------------------------</span>
<a id="L1080"></a><span class="ln">1080</span>  
<a id="L1081"></a><span class="ln">1081</span>  <span class="hljs-comment">/// The one place side effects live: spawning processes, building/tearing</span>
<a id="L1082"></a><span class="ln">1082</span>  <span class="hljs-comment">/// down a sandbox, delivering XTEST input, driving Playwright, calling the</span>
<a id="L1083"></a><span class="ln">1083</span>  <span class="hljs-comment">/// VS Code extension host, talking to nvim&#39;s RPC socket, invoking ffmpeg,</span>
<a id="L1084"></a><span class="ln">1084</span>  <span class="hljs-comment">/// reading the clock, and touching the filesystem. Every planner in this</span>
<a id="L1085"></a><span class="ln">1085</span>  <span class="hljs-comment">/// project takes data in and returns data out; only code holding a</span>
<a id="L1086"></a><span class="ln">1086</span>  <span class="hljs-comment">/// `DemoRuntime` may touch the world (mirrors `SessionManagerRuntime`).</span>
<a id="L1087"></a><span class="ln">1087</span>  <span class="hljs-comment">/// TODO(shape): field shapes are a minimal, sensible reading of &#167;4.1–&#167;4.4;</span>
<a id="L1088"></a><span class="ln">1088</span>  <span class="hljs-comment">/// Wave 2 will refine each as its actor/edge is built.</span>
<a id="L1089"></a><span class="ln">1089</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DemoRuntime</span> <span class="hljs-symbol">=</span>
<a id="L1090"></a><span class="ln">1090</span>    { <span class="hljs-title">Spawn</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string list <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>
<a id="L1091"></a><span class="ln">1091</span>      <span class="hljs-title">Sandbox</span><span class="hljs-symbol">:</span> <span class="hljs-title">Isolation</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Cell</span><span class="hljs-symbol">&gt;</span>
<a id="L1092"></a><span class="ln">1092</span>      <span class="hljs-title">XTest</span><span class="hljs-symbol">:</span> <span class="hljs-title">Cell</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">X11Request</span> list <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>
<a id="L1093"></a><span class="ln">1093</span>      <span class="hljs-title">Playwright</span><span class="hljs-symbol">:</span> <span class="hljs-title">Cell</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Target</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ScreenRect</span><span class="hljs-symbol">&gt;</span>
<a id="L1094"></a><span class="ln">1094</span>      <span class="hljs-title">ExtHostCmd</span><span class="hljs-symbol">:</span> <span class="hljs-title">Cell</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">VsCodeCommand</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ScreenRect</span><span class="hljs-symbol">&gt;</span>
<a id="L1095"></a><span class="ln">1095</span>      <span class="hljs-title">NvimRpc</span><span class="hljs-symbol">:</span> <span class="hljs-title">Cell</span> <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>
<a id="L1096"></a><span class="ln">1096</span>      <span class="hljs-title">Ffmpeg</span><span class="hljs-symbol">:</span> <span class="hljs-title">FilterGraph</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>
<a id="L1097"></a><span class="ln">1097</span>      <span class="hljs-title">Clock</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>
<a id="L1098"></a><span class="ln">1098</span>      <span class="hljs-title">Fs</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>byte[]<span class="hljs-symbol">&gt;</span> }
<a id="L1099"></a><span class="ln">1099</span>  
</pre></body></html>