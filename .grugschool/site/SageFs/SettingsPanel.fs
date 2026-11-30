<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/SettingsPanel.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/SettingsPanel.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">StarFederation</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">FSharp</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardTypes</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardSinks</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// The dashboard Settings panel (unified-settings-design.md Phase B), rendered</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// server-authoritatively from the resolved config catalog — the Tao of</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// Datastar: the server owns the DOM, one render, no client second source.</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// Edit controls use the `Ds.*` builders (never hand-written data-* strings)</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// and POST back to handlers that re-render this panel and morph it in place.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// This module is pure render + naming; the IO (resolving each descriptor</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// across the layer files) lives in the route handler, which hands this module</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// already-resolved rows.</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SettingsPanel</span> <span class="hljs-symbol">=</span>
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">PanelDomId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;settings-panel&quot;</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// A descriptor paired with its resolution across the layers. A resolve</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// error (a corrupt persisted value) is a first-class row state, shown</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-comment">/// rather than hidden.</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SettingRow</span> <span class="hljs-symbol">=</span> {
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-title">Descriptor</span><span class="hljs-symbol">:</span> <span class="hljs-title">SettingDescriptor</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-title">Resolved</span><span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Provenance</span>, <span class="hljs-title">ConfigError</span><span class="hljs-symbol">&gt;</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-comment">/// What the subsystem is using now, read from the consumer, so the row can say when it differs from what is saved.</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-title">InUse</span><span class="hljs-symbol">:</span> <span class="hljs-title">InUse</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-comment">/// Whether an environment variable or a flag wins over what was saved, and which.</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">Override</span><span class="hljs-symbol">:</span> <span class="hljs-title">SettingsCatalog</span>.<span class="hljs-title">OverrideNote</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// Sentences about this row that the layers cannot say: what a file beside the project set, and what was refused</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-comment">/// when the last session started. Empty for most rows.</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">Notes</span><span class="hljs-symbol">:</span> string list
<a id="L37"></a><span class="ln">  37</span>    }
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// The row with sentences under its value.</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">let</span> withNotes (notes<span class="hljs-symbol">:</span> string list) (row<span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span> <span class="hljs-symbol">=</span> { row <span class="hljs-keyword">with</span> <span class="hljs-title">Notes</span> <span class="hljs-symbol">=</span> notes }
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// A row for one descriptor: resolved across the files, the environment and the flags, with the in-use value read</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// from its consumer. The IO is the layer file reads and the consumer read; the inputs are the caller&#39;s.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">let</span> rowFor (inputs<span class="hljs-symbol">:</span> <span class="hljs-title">ExternalInputs</span>) (paths<span class="hljs-symbol">:</span> <span class="hljs-title">ConfigPaths</span>) (d<span class="hljs-symbol">:</span> <span class="hljs-title">SettingDescriptor</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">let</span> resolved <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsCatalog</span>.resolveWith inputs paths d
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">match</span> resolved <span class="hljs-keyword">with</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> p <span class="hljs-symbol">-&gt;</span>
<a id="L48"></a><span class="ln">  48</span>        { <span class="hljs-title">Descriptor</span> <span class="hljs-symbol">=</span> d
<a id="L49"></a><span class="ln">  49</span>          <span class="hljs-title">Resolved</span> <span class="hljs-symbol">=</span> resolved
<a id="L50"></a><span class="ln">  50</span>          <span class="hljs-title">InUse</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsCatalog</span>.inUse d p
<a id="L51"></a><span class="ln">  51</span>          <span class="hljs-title">Override</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsCatalog</span>.overrideNote d p
<a id="L52"></a><span class="ln">  52</span>          <span class="hljs-title">Notes</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsCatalog</span>.repoLayerNote paths d <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.toList }
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>        { <span class="hljs-title">Descriptor</span> <span class="hljs-symbol">=</span> d; <span class="hljs-title">Resolved</span> <span class="hljs-symbol">=</span> resolved; <span class="hljs-title">InUse</span> <span class="hljs-symbol">=</span> <span class="hljs-title">InUseSameAsSaved</span>; <span class="hljs-title">Override</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SettingsCatalog</span>.<span class="hljs-title">NotOverridden</span>; <span class="hljs-title">Notes</span> <span class="hljs-symbol">=</span> [] }
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// The outcome of the last edit, shown as a banner after a morph. A DU (not a</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// bool/string option) so success and rejection each carry their own detail.</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">PanelNotice</span> <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Quiet</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Applied</span> <span class="hljs-keyword">of</span> name<span class="hljs-symbol">:</span> string
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Rejected</span> <span class="hljs-keyword">of</span> name<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> why<span class="hljs-symbol">:</span> string
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// A setting key sanitised into a valid Datastar signal name / URL segment</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// (no dots or dashes). Deterministic and reversible-by-lookup: the handler</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// finds the descriptor whose signalName matches the route segment.</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">let</span> signalName (key<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-string">&quot;set_&quot;</span> <span class="hljs-symbol">+</span> key.<span class="hljs-title">Replace</span>(&#39;.&#39;, &#39;_&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">-</span>&#39;, &#39;_&#39;)
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// The two edit-target scope values a client can hold in the scope signal.</span>
<a id="L70"></a><span class="ln">  70</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">ScopeGlobal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;global&quot;</span>
<a id="L72"></a><span class="ln">  72</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">ScopeRepo</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;repo&quot;</span>
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// Which layer an edit targets, given the client&#39;s scope choice and the</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">/// setting&#39;s own scope. A `Global`-only setting always edits the global</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// layer regardless of the toggle; only a `RepoOverridable` setting can be</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// written to the repo layer. (One place owns this mapping, used by both the</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// render and the handler.)</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> layerForScope (scope<span class="hljs-symbol">:</span> string) (d<span class="hljs-symbol">:</span> <span class="hljs-title">SettingDescriptor</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ConfigLayer</span> <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-keyword">match</span> d.<span class="hljs-title">Scope</span> <span class="hljs-keyword">with</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RepoOverridable</span> <span class="hljs-keyword">when</span> scope <span class="hljs-symbol">=</span> <span class="hljs-title">ScopeRepo</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LRepo</span>
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LGlobal</span>
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// The applicability chip — a DU-driven label+class+tooltip, so a new case</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// would not silently fall through.</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> applicabilityChip (a<span class="hljs-symbol">:</span> <span class="hljs-title">SettingApplicability</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-keyword">let</span> label, cls, tip <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>        <span class="hljs-keyword">match</span> a <span class="hljs-keyword">with</span>
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Live</span> <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Live</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;live&quot;</span>), <span class="hljs-string">&quot;settings-chip settings-chip-live&quot;</span>, <span class="hljs-string">&quot;Takes effect immediately.&quot;</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RestartRequired</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;restart&quot;</span>, <span class="hljs-string">&quot;settings-chip settings-chip-restart&quot;</span>, <span class="hljs-string">&quot;Saved now; applies on the next restart.&quot;</span>
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NextSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;next session&quot;</span>, <span class="hljs-string">&quot;settings-chip settings-chip-next-session&quot;</span>, <span class="hljs-string">&quot;Saved now; applies to the next session started in this directory. A session that is already running keeps what it started with.&quot;</span>
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ReadOnly</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;read-only&quot;</span>, <span class="hljs-string">&quot;settings-chip settings-chip-readonly&quot;</span>, <span class="hljs-title">ReadOnlyReason</span>.describe reason
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; cls; <span class="hljs-title">Attr</span>.title tip ] [ <span class="hljs-title">Text</span>.enc label ]
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-comment">/// What saving a value does, in a sentence, so a row never leaves the person guessing when it applies.</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> effectLine (a<span class="hljs-symbol">:</span> <span class="hljs-title">SettingApplicability</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">match</span> a <span class="hljs-keyword">with</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Live</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Saving applies it now.&quot;</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RestartRequired</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Saving keeps it. It applies after the daemon restarts.&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NextSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Saving keeps it. It applies to the next session you start in this directory; a running session keeps what it started with.&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadOnly</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ReadOnlyReason</span>.describe reason
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// A provenance badge naming the layer the effective value came from.</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> sourceBadge (source<span class="hljs-symbol">:</span> <span class="hljs-title">ConfigLayer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-keyword">let</span> cls <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-keyword">match</span> source <span class="hljs-keyword">with</span>
<a id="L108"></a><span class="ln"> 108</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LDefault</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settings-badge settings-badge-default&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LGlobal</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settings-badge settings-badge-global&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LRepo</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settings-badge settings-badge-repo&quot;</span>
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settings-badge settings-badge-session&quot;</span>
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LEnvironment</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settings-badge settings-badge-environment&quot;</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LCommandLine</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settings-badge settings-badge-flag&quot;</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; cls ] [ <span class="hljs-title">Text</span>.enc (<span class="hljs-title">ConfigLayer</span>.label source) ]
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// The sentence under a value when an environment variable or a flag wins over what was saved.</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> overrideLine (render<span class="hljs-symbol">:</span> <span class="hljs-title">SettingValue</span> <span class="hljs-symbol">-&gt;</span> string) (note<span class="hljs-symbol">:</span> <span class="hljs-title">SettingsCatalog</span>.<span class="hljs-title">OverrideNote</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-keyword">match</span> note <span class="hljs-keyword">with</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SettingsCatalog</span>.<span class="hljs-title">NotOverridden</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [] []
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SettingsCatalog</span>.<span class="hljs-title">OverriddenBy</span>(layer, name, saved) <span class="hljs-symbol">-&gt;</span>
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-keyword">let</span> how <span class="hljs-symbol">=</span>
<a id="L122"></a><span class="ln"> 122</span>          <span class="hljs-keyword">match</span> layer <span class="hljs-keyword">with</span>
<a id="L123"></a><span class="ln"> 123</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LCommandLine</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;while the daemon runs with %s&quot;</span> name
<a id="L124"></a><span class="ln"> 124</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LEnvironment</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LDefault</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LGlobal</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LRepo</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LSession</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;while %s is set&quot;</span> name
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-title">Elem</span>.div
<a id="L126"></a><span class="ln"> 126</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-override&quot;</span> ]
<a id="L127"></a><span class="ln"> 127</span>          [ <span class="hljs-title">Text</span>.enc (sprintf <span class="hljs-string">&quot;Saved %s. Ignored %s.&quot;</span> (render saved) how) ]
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// A sentence about a row from outside the layers, such as a refusal with its next step. It carries a warning mark and the</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// words, so it does not rest on colour.</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> noteLine (note<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-override settings-note&quot;</span> ] [ <span class="hljs-title">Text</span>.enc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span> <span class="hljs-symbol">+</span> note) ]
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// The sentence that says what the subsystem is using when that differs from what the layers resolve to.</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> inUseLine (d<span class="hljs-symbol">:</span> <span class="hljs-title">SettingDescriptor</span>) (p<span class="hljs-symbol">:</span> <span class="hljs-title">Provenance</span>) (inUse<span class="hljs-symbol">:</span> <span class="hljs-title">InUse</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-keyword">match</span> inUse <span class="hljs-keyword">with</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InUseSameAsSaved</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [] []
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InUseDiffers</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-keyword">let</span> text <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-keyword">match</span> p.<span class="hljs-title">Source</span>, d.<span class="hljs-title">Applicability</span> <span class="hljs-keyword">with</span>
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LDefault</span>, _ <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;In use now: %s.&quot;</span> (d.<span class="hljs-title">Render</span> value)
<a id="L142"></a><span class="ln"> 142</span>          <span class="hljs-symbol">|</span> _, <span class="hljs-title">Live</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;In use now: %s.&quot;</span> (d.<span class="hljs-title">Render</span> value)
<a id="L143"></a><span class="ln"> 143</span>          <span class="hljs-symbol">|</span> _, (<span class="hljs-title">RestartRequired</span> <span class="hljs-symbol">|</span> <span class="hljs-title">ReadOnly</span> _) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;In use now: %s. The saved value applies after a restart.&quot;</span> (d.<span class="hljs-title">Render</span> value)
<a id="L144"></a><span class="ln"> 144</span>          <span class="hljs-symbol">|</span> _, <span class="hljs-title">NextSession</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;In use now: %s. The saved value applies to the next session.&quot;</span> (d.<span class="hljs-title">Render</span> value)
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-inuse&quot;</span> ] [ <span class="hljs-title">Text</span>.enc text ]
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// The per-layer base-vs-override line: when more than one layer sets a</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// value, show each layer&#39;s value so the override is explicit (requirement</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// #2). `render` turns a typed value back into its display string.</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> perLayerLine (render<span class="hljs-symbol">:</span> <span class="hljs-title">SettingValue</span> <span class="hljs-symbol">-&gt;</span> string) (p<span class="hljs-symbol">:</span> <span class="hljs-title">Provenance</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-keyword">match</span> p.<span class="hljs-title">PerLayer</span> <span class="hljs-keyword">with</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">|</span> [ _ ] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [] []  <span class="hljs-comment">// only the default — nothing to compare</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-symbol">|</span> layers <span class="hljs-symbol">-&gt;</span>
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-keyword">let</span> parts <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>          layers
<a id="L156"></a><span class="ln"> 156</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (layer, v) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> (<span class="hljs-title">ConfigLayer</span>.label layer) (render v))
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-title">Elem</span>.span
<a id="L158"></a><span class="ln"> 158</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-perlayer&quot;</span> ]
<a id="L159"></a><span class="ln"> 159</span>          [ <span class="hljs-title">Text</span>.enc (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;  →  &quot;</span> parts) ]
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-comment">/// The edit control for a row (Phase B2). `Guarded` settings (the bind-host</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-comment">/// RCE guard) are intentionally not casually editable from the panel; `Live`</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-comment">/// and `RestartRequired` get a `Ds.bind` input + `Ds.post` Save, plus a Reset</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-comment">/// when a layer above default set the value. All interactivity is via the</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-comment">/// `Ds.*` builders — no hand-written data-* strings.</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> editControl (d<span class="hljs-symbol">:</span> <span class="hljs-title">SettingDescriptor</span>) (p<span class="hljs-symbol">:</span> <span class="hljs-title">Provenance</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-keyword">let</span> sigName <span class="hljs-symbol">=</span> signalName d.<span class="hljs-title">Key</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-comment">// What a file holds, highest layer last. The input starts from it, so an environment variable that wins does not</span>
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-comment">// overwrite the box with its own value; Reset is offered only when a file holds something to clear.</span>
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-keyword">let</span> savedInFiles <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>        p.<span class="hljs-title">PerLayer</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (layer, _) <span class="hljs-symbol">-&gt;</span>
<a id="L173"></a><span class="ln"> 173</span>          <span class="hljs-keyword">match</span> layer <span class="hljs-keyword">with</span>
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LGlobal</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LRepo</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L175"></a><span class="ln"> 175</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LDefault</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LSession</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LEnvironment</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LCommandLine</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryLast
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-keyword">let</span> current <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-keyword">match</span> savedInFiles <span class="hljs-keyword">with</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(_, saved) <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Render</span> saved
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Render</span> p.<span class="hljs-title">Effective</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-keyword">match</span> d.<span class="hljs-title">Applicability</span> <span class="hljs-keyword">with</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadOnly</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [] []
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Live</span> <span class="hljs-symbol">|</span> <span class="hljs-title">RestartRequired</span> <span class="hljs-symbol">|</span> <span class="hljs-title">NextSession</span> <span class="hljs-symbol">-&gt;</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-keyword">let</span> resetButton <span class="hljs-symbol">=</span>
<a id="L185"></a><span class="ln"> 185</span>          <span class="hljs-keyword">match</span> savedInFiles <span class="hljs-keyword">with</span>
<a id="L186"></a><span class="ln"> 186</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [] []
<a id="L187"></a><span class="ln"> 187</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L188"></a><span class="ln"> 188</span>            <span class="hljs-title">Elem</span>.button
<a id="L189"></a><span class="ln"> 189</span>              [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-btn settings-btn-clear&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>                <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/settings/clear/%s&quot;</span> sigName)) ]
<a id="L191"></a><span class="ln"> 191</span>              [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Reset&quot;</span> ]
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-edit&quot;</span> ] [
<a id="L193"></a><span class="ln"> 193</span>          <span class="hljs-title">Elem</span>.input [
<a id="L194"></a><span class="ln"> 194</span>            <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;text&quot;</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-input&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>            <span class="hljs-title">Sink</span>.signal sigName (<span class="hljs-title">UserText</span>.ofString current)
<a id="L196"></a><span class="ln"> 196</span>            <span class="hljs-title">Ds</span>.bind sigName ]
<a id="L197"></a><span class="ln"> 197</span>          <span class="hljs-title">Elem</span>.button
<a id="L198"></a><span class="ln"> 198</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-btn&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>              <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsSaving</span>
<a id="L200"></a><span class="ln"> 200</span>              <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, <span class="hljs-string">&quot;$settingsSaving&quot;</span>)
<a id="L201"></a><span class="ln"> 201</span>              <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/settings/edit/%s&quot;</span> sigName)) ]
<a id="L202"></a><span class="ln"> 202</span>            [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Save&quot;</span> ]
<a id="L203"></a><span class="ln"> 203</span>          resetButton
<a id="L204"></a><span class="ln"> 204</span>        ]
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// One setting row: label + chip, description, resolved value + provenance,</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-comment">/// and (for a resolvable row) the edit control.</span>
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderRow (row<span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L209"></a><span class="ln"> 209</span>      <span class="hljs-keyword">let</span> d <span class="hljs-symbol">=</span> row.<span class="hljs-title">Descriptor</span>
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-keyword">let</span> valueAndEdit <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-keyword">match</span> row.<span class="hljs-title">Resolved</span> <span class="hljs-keyword">with</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> p <span class="hljs-symbol">-&gt;</span>
<a id="L213"></a><span class="ln"> 213</span>          [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-value&quot;</span> ] [
<a id="L214"></a><span class="ln"> 214</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-effective&quot;</span> ] [ <span class="hljs-title">Text</span>.enc (d.<span class="hljs-title">Render</span> p.<span class="hljs-title">Effective</span>) ]
<a id="L215"></a><span class="ln"> 215</span>              sourceBadge p.<span class="hljs-title">Source</span>
<a id="L216"></a><span class="ln"> 216</span>              perLayerLine d.<span class="hljs-title">Render</span> p ]
<a id="L217"></a><span class="ln"> 217</span>            overrideLine d.<span class="hljs-title">Render</span> row.<span class="hljs-title">Override</span>
<a id="L218"></a><span class="ln"> 218</span>            inUseLine d p row.<span class="hljs-title">InUse</span>
<a id="L219"></a><span class="ln"> 219</span>            editControl d p ]
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L221"></a><span class="ln"> 221</span>          [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-value settings-value-error&quot;</span> ] [
<a id="L222"></a><span class="ln"> 222</span>              <span class="hljs-title">Text</span>.enc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span> <span class="hljs-symbol">+</span> <span class="hljs-title">ConfigError</span>.describe e) ] ]
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-keyword">let</span> head <span class="hljs-symbol">=</span>
<a id="L224"></a><span class="ln"> 224</span>        [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-row-head&quot;</span> ] [
<a id="L225"></a><span class="ln"> 225</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-name&quot;</span> ] [ <span class="hljs-title">Text</span>.enc d.<span class="hljs-title">Name</span> ]
<a id="L226"></a><span class="ln"> 226</span>            applicabilityChip d.<span class="hljs-title">Applicability</span> ]
<a id="L227"></a><span class="ln"> 227</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-desc&quot;</span> ] [ <span class="hljs-title">Text</span>.enc d.<span class="hljs-title">Description</span> ]
<a id="L228"></a><span class="ln"> 228</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-effect&quot;</span> ] [ <span class="hljs-title">Text</span>.enc (effectLine d.<span class="hljs-title">Applicability</span>) ] ]
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-title">Elem</span>.div
<a id="L230"></a><span class="ln"> 230</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-row&quot;</span>; <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-setting-key&quot;</span> (<span class="hljs-title">UserText</span>.ofString d.<span class="hljs-title">Key</span>) ]
<a id="L231"></a><span class="ln"> 231</span>        (head <span class="hljs-symbol">@</span> valueAndEdit <span class="hljs-symbol">@</span> (row.<span class="hljs-title">Notes</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map noteLine))
<a id="L232"></a><span class="ln"> 232</span>  
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">/// The last-edit banner. `Quiet` renders nothing.</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> noticeBanner (notice<span class="hljs-symbol">:</span> <span class="hljs-title">PanelNotice</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-keyword">match</span> notice <span class="hljs-keyword">with</span>
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Quiet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [] []
<a id="L237"></a><span class="ln"> 237</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Applied</span> name <span class="hljs-symbol">-&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-notice settings-notice-ok&quot;</span> ] [ <span class="hljs-title">Text</span>.enc (sprintf <span class="hljs-string">&quot;✓ %s saved&quot;</span> name) ]
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Rejected</span>(name, why) <span class="hljs-symbol">-&gt;</span>
<a id="L240"></a><span class="ln"> 240</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-notice settings-notice-err&quot;</span> ] [ <span class="hljs-title">Text</span>.enc (sprintf <span class="hljs-string">&quot;%s %s: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>) name why) ]
<a id="L241"></a><span class="ln"> 241</span>  
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-comment">/// The panel body: rows grouped by category, in the DU&#39;s display order.</span>
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-comment">/// Empty categories are omitted. Carries the `SettingsSaving` indicator signal</span>
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-comment">/// on the root so Save/Reset buttons get immediate in-flight feedback, and the</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// last-edit notice banner. Re-rendered whole and morphed by `PanelDomId`</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// after each edit (one authoritative render — the Tao of Datastar).</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderGroup (rows<span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span> list) (cat<span class="hljs-symbol">:</span> <span class="hljs-title">SettingCategory</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-keyword">match</span> rows <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Descriptor</span>.<span class="hljs-title">Category</span> <span class="hljs-symbol">=</span> cat) <span class="hljs-keyword">with</span>
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-symbol">|</span> catRows <span class="hljs-symbol">-&gt;</span>
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-keyword">let</span> title <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.h3 [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-group-title&quot;</span> ] [ <span class="hljs-title">Text</span>.enc (<span class="hljs-title">SettingCategory</span>.label cat) ]
<a id="L252"></a><span class="ln"> 252</span>        [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-group&quot;</span> ] (title <span class="hljs-symbol">::</span> <span class="hljs-title">List</span>.map renderRow catRows) ]
<a id="L253"></a><span class="ln"> 253</span>  
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-comment">/// The edit-target scope toggle. Writes land in the chosen layer (repo only</span>
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-comment">/// applies to RepoOverridable settings). Bound to the scope signal, sent with</span>
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-comment">/// every Save/Reset @post.</span>
<a id="L257"></a><span class="ln"> 257</span>    <span class="hljs-comment">/// The repo target names the directory it writes. A page opened with no session, or for a session with no</span>
<a id="L258"></a><span class="ln"> 258</span>    <span class="hljs-comment">/// directory, has no repo layer to write, so it offers only the global target and says why.</span>
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> scopeSelector (repo<span class="hljs-symbol">:</span> <span class="hljs-title">RepoLayerLocation</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-keyword">let</span> repoOption, repoNote <span class="hljs-symbol">=</span>
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-keyword">match</span> repo <span class="hljs-keyword">with</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RepoRootAt</span> root <span class="hljs-symbol">-&gt;</span>
<a id="L263"></a><span class="ln"> 263</span>          [ <span class="hljs-title">Elem</span>.option [ <span class="hljs-title">Attr</span>.value <span class="hljs-title">ScopeRepo</span> ] [ <span class="hljs-title">Text</span>.enc (sprintf <span class="hljs-string">&quot;This repo (%s)&quot;</span> root) ] ], <span class="hljs-title">Elem</span>.span [] []
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NoRepoCheckout</span> <span class="hljs-symbol">-&gt;</span>
<a id="L265"></a><span class="ln"> 265</span>          [], <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-effect&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Open Settings from a session to edit that repo&#39;s layer.&quot;</span> ]
<a id="L266"></a><span class="ln"> 266</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-scope&quot;</span> ] [
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-scope-label&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Edit target:&quot;</span> ]
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-title">Elem</span>.<span class="hljs-keyword">select</span> [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-scope-select&quot;</span>; <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsScope</span> ] (
<a id="L269"></a><span class="ln"> 269</span>          <span class="hljs-title">Elem</span>.option [ <span class="hljs-title">Attr</span>.value <span class="hljs-title">ScopeGlobal</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Global&quot;</span> ] <span class="hljs-symbol">::</span> repoOption)
<a id="L270"></a><span class="ln"> 270</span>        repoNote
<a id="L271"></a><span class="ln"> 271</span>      ]
<a id="L272"></a><span class="ln"> 272</span>  
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-keyword">let</span> renderPanel (notice<span class="hljs-symbol">:</span> <span class="hljs-title">PanelNotice</span>) (repo<span class="hljs-symbol">:</span> <span class="hljs-title">RepoLayerLocation</span>) (rows<span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L274"></a><span class="ln"> 274</span>      <span class="hljs-keyword">let</span> groups <span class="hljs-symbol">=</span> <span class="hljs-title">SettingCategory</span>.displayOrder <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (renderGroup rows)
<a id="L275"></a><span class="ln"> 275</span>      <span class="hljs-keyword">let</span> repoDir <span class="hljs-symbol">=</span>
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-keyword">match</span> repo <span class="hljs-keyword">with</span>
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RepoRootAt</span> root <span class="hljs-symbol">-&gt;</span> root
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NoRepoCheckout</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L279"></a><span class="ln"> 279</span>      <span class="hljs-title">Elem</span>.div
<a id="L280"></a><span class="ln"> 280</span>        [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">PanelDomId</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel settings-panel&quot;</span>
<a id="L281"></a><span class="ln"> 281</span>          <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsSaving</span>, <span class="hljs-literal">false</span>)
<a id="L282"></a><span class="ln"> 282</span>          <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsScope</span> (<span class="hljs-title">UserText</span>.ofString <span class="hljs-title">ScopeGlobal</span>)
<a id="L283"></a><span class="ln"> 283</span>          <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">SettingsRepoDir</span> (<span class="hljs-title">UserText</span>.ofString repoDir) ]
<a id="L284"></a><span class="ln"> 284</span>        [ <span class="hljs-title">Elem</span>.h2 [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Settings&quot;</span> ]
<a id="L285"></a><span class="ln"> 285</span>          scopeSelector repo
<a id="L286"></a><span class="ln"> 286</span>          noticeBanner notice
<a id="L287"></a><span class="ln"> 287</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-groups&quot;</span> ] groups ]
<a id="L288"></a><span class="ln"> 288</span>  
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-comment">/// The full standalone page `GET /dashboard/settings` serves. Includes the</span>
<a id="L290"></a><span class="ln"> 290</span>    <span class="hljs-comment">/// self-hosted, pinned Datastar bundle so the Phase-B2 edit controls work,</span>
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-comment">/// and the shared dashboard stylesheet.</span>
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-keyword">let</span> renderPage (repo<span class="hljs-symbol">:</span> <span class="hljs-title">RepoLayerLocation</span>) (rows<span class="hljs-symbol">:</span> <span class="hljs-title">SettingRow</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L293"></a><span class="ln"> 293</span>      <span class="hljs-title">Elem</span>.html [ <span class="hljs-title">Attr</span>.lang <span class="hljs-string">&quot;en&quot;</span> ] [
<a id="L294"></a><span class="ln"> 294</span>        <span class="hljs-title">Elem</span>.head [] [
<a id="L295"></a><span class="ln"> 295</span>          <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> <span class="hljs-title">DashboardFragments</span>.pageHeadMetas
<a id="L296"></a><span class="ln"> 296</span>          <span class="hljs-title">Elem</span>.title [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;SageFs Settings&quot;</span> ]
<a id="L297"></a><span class="ln"> 297</span>          <span class="hljs-title">Elem</span>.link [ <span class="hljs-title">Attr</span>.rel <span class="hljs-string">&quot;stylesheet&quot;</span>; <span class="hljs-title">Attr</span>.href <span class="hljs-string">&quot;/dashboard/dashboard.css&quot;</span> ]
<a id="L298"></a><span class="ln"> 298</span>          <span class="hljs-title">Elem</span>.script [ <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;module&quot;</span>; <span class="hljs-title">Attr</span>.src <span class="hljs-string">&quot;/dashboard/datastar.js&quot;</span> ] []
<a id="L299"></a><span class="ln"> 299</span>        ]
<a id="L300"></a><span class="ln"> 300</span>        <span class="hljs-title">Elem</span>.body [] [
<a id="L301"></a><span class="ln"> 301</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;settings-page&quot;</span> ] [
<a id="L302"></a><span class="ln"> 302</span>            <span class="hljs-title">Elem</span>.p [] [ <span class="hljs-title">Elem</span>.a [ <span class="hljs-title">Attr</span>.href <span class="hljs-string">&quot;/dashboard&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;← Dashboard&quot;</span> ] ]
<a id="L303"></a><span class="ln"> 303</span>            renderPanel <span class="hljs-title">Quiet</span> repo rows
<a id="L304"></a><span class="ln"> 304</span>          ]
<a id="L305"></a><span class="ln"> 305</span>        ]
<a id="L306"></a><span class="ln"> 306</span>      ]
<a id="L307"></a><span class="ln"> 307</span>  
</pre></body></html>