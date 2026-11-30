<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/SnapshotRenderGuardTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/SnapshotRenderGuardTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">SnapshotRenderGuardTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FsCheck</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FsCheck</span>.<span class="hljs-title">FSharp</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">Dashboard</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// Roast-6 Finding #10: `renderMainContent snap |&gt; renderNode` used to run on</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// every SSE tick, per connection, before the byte-compare against the last</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// sent HTML ever ran — an unchanged tick still paid for the full whole-page</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// render and HTML-string materialization. `SnapshotRenderGuard.decide` is</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// the pure short-circuit: it decides render-vs-skip from the built</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// `DashboardSnapshot` alone, with no server, no HTTP context, and no call</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// into renderMainContent/renderNode — so it is testable in complete</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// isolation from the live SSE stream.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">///</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// `SnapshotVersion` construction is private outside SnapshotRenderGuard</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// (mirroring WorkerProtocol.SessionId), so these tests build expected</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// versions via `SnapshotVersion.initial`/`.next` — &quot;one bump&quot;, &quot;two bumps&quot;</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// — rather than any int literal.</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> oneBump <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">SnapshotVersion</span>.next <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">SnapshotVersion</span>.initial
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> twoBumps <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">SnapshotVersion</span>.next oneBump
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;SnapshotRenderGuard — render only when the snapshot actually changed&quot;</span> [
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    test <span class="hljs-string">&quot;WHY — the first tick has nothing to compare against, so it always renders&quot;</span> {
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-title">SnapshotRenderGuard</span>.decide <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial <span class="hljs-string">&quot;content-a&quot;</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;first tick renders&quot;</span>
<a id="L31"></a><span class="ln">  31</span>        (<span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> { <span class="hljs-title">LastRendered</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;content-a&quot;</span>; <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> oneBump })
<a id="L32"></a><span class="ln">  32</span>    }
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>    test <span class="hljs-string">&quot;WHY — an identical snapshot on the next tick is Skip, so renderMainContent/renderNode never run for it&quot;</span> {
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">let</span> firstDecision <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial <span class="hljs-string">&quot;content-a&quot;</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-keyword">match</span> firstDecision <span class="hljs-keyword">with</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> memoryAfterFirst <span class="hljs-symbol">-&gt;</span>
<a id="L38"></a><span class="ln">  38</span>        <span class="hljs-title">SnapshotRenderGuard</span>.decide memoryAfterFirst <span class="hljs-string">&quot;content-a&quot;</span>
<a id="L39"></a><span class="ln">  39</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;unchanged content is Skip&quot;</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span>
<a id="L41"></a><span class="ln">  41</span>        failtest <span class="hljs-string">&quot;the first tick must always render&quot;</span>
<a id="L42"></a><span class="ln">  42</span>    }
<a id="L43"></a><span class="ln">  43</span>  
<a id="L44"></a><span class="ln">  44</span>    test <span class="hljs-string">&quot;WHY — a genuinely different snapshot renders and bumps the version by exactly one&quot;</span> {
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">let</span> firstDecision <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial <span class="hljs-string">&quot;content-a&quot;</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">match</span> firstDecision <span class="hljs-keyword">with</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> memoryAfterFirst <span class="hljs-symbol">-&gt;</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-title">SnapshotRenderGuard</span>.decide memoryAfterFirst <span class="hljs-string">&quot;content-b&quot;</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;changed content renders with version + 1&quot;</span>
<a id="L50"></a><span class="ln">  50</span>          (<span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> { <span class="hljs-title">LastRendered</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;content-b&quot;</span>; <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> twoBumps })
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span>
<a id="L52"></a><span class="ln">  52</span>        failtest <span class="hljs-string">&quot;the first tick must always render&quot;</span>
<a id="L53"></a><span class="ln">  53</span>    }
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>    test <span class="hljs-string">&quot;WHY — a Skip never advances the version, because nothing was rendered&quot;</span> {
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">let</span> firstDecision <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial <span class="hljs-string">&quot;content-a&quot;</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-keyword">match</span> firstDecision <span class="hljs-keyword">with</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> memoryAfterFirst <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide memoryAfterFirst <span class="hljs-string">&quot;content-a&quot;</span> <span class="hljs-keyword">with</span>
<a id="L60"></a><span class="ln">  60</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> _ <span class="hljs-symbol">-&gt;</span> failtest <span class="hljs-string">&quot;unchanged content must not render&quot;</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-comment">// The version this connection remembers is still the one from the</span>
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-comment">// render that actually happened — a Skip carries no new version.</span>
<a id="L64"></a><span class="ln">  64</span>        memoryAfterFirst.<span class="hljs-title">Version</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;version unchanged by a Skip&quot;</span> oneBump
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span>
<a id="L67"></a><span class="ln">  67</span>        failtest <span class="hljs-string">&quot;the first tick must always render&quot;</span>
<a id="L68"></a><span class="ln">  68</span>    }
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>    testProperty <span class="hljs-string">&quot;WHY — a bumped version triggers exactly one render: a repeated candidate right after a render is always Skip&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">fun</span> (a<span class="hljs-symbol">:</span> int) (b<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">-&gt;</span>
<a id="L72"></a><span class="ln">  72</span>        (a <span class="hljs-symbol">&lt;&gt;</span> b) <span class="hljs-symbol">==&gt;</span>
<a id="L73"></a><span class="ln">  73</span>          <span class="hljs-keyword">lazy</span> (
<a id="L74"></a><span class="ln">  74</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial a <span class="hljs-keyword">with</span>
<a id="L75"></a><span class="ln">  75</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span> <span class="hljs-comment">// the first tick must always render</span>
<a id="L76"></a><span class="ln">  76</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> memoryAfterA <span class="hljs-symbol">-&gt;</span>
<a id="L77"></a><span class="ln">  77</span>              <span class="hljs-keyword">let</span> repeatIsSkip <span class="hljs-symbol">=</span>
<a id="L78"></a><span class="ln">  78</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide memoryAfterA a <span class="hljs-keyword">with</span>
<a id="L79"></a><span class="ln">  79</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L80"></a><span class="ln">  80</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L81"></a><span class="ln">  81</span>              <span class="hljs-keyword">let</span> changeRendersOnce <span class="hljs-symbol">=</span>
<a id="L82"></a><span class="ln">  82</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide memoryAfterA b <span class="hljs-keyword">with</span>
<a id="L83"></a><span class="ln">  83</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> memoryAfterB <span class="hljs-symbol">-&gt;</span>
<a id="L84"></a><span class="ln">  84</span>                  memoryAfterB.<span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">SnapshotVersion</span>.next memoryAfterA.<span class="hljs-title">Version</span>
<a id="L85"></a><span class="ln">  85</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L86"></a><span class="ln">  86</span>              repeatIsSkip <span class="hljs-symbol">&amp;&amp;</span> changeRendersOnce
<a id="L87"></a><span class="ln">  87</span>          )
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>    testProperty <span class="hljs-string">&quot;WHY — replaying any sequence of ticks always ends remembering the last value in the sequence, whether that tick rendered or was skipped&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-keyword">fun</span> (values<span class="hljs-symbol">:</span> int list) <span class="hljs-symbol">-&gt;</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-keyword">not</span> (<span class="hljs-title">List</span>.isEmpty values) <span class="hljs-symbol">==&gt;</span>
<a id="L92"></a><span class="ln">  92</span>          <span class="hljs-keyword">lazy</span> (
<a id="L93"></a><span class="ln">  93</span>            <span class="hljs-keyword">let</span> finalMemory <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>              values
<a id="L95"></a><span class="ln">  95</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L96"></a><span class="ln">  96</span>                (<span class="hljs-keyword">fun</span> memory candidate <span class="hljs-symbol">-&gt;</span>
<a id="L97"></a><span class="ln">  97</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide memory candidate <span class="hljs-keyword">with</span>
<a id="L98"></a><span class="ln">  98</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> newMemory <span class="hljs-symbol">-&gt;</span> newMemory
<a id="L99"></a><span class="ln">  99</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> memory)
<a id="L100"></a><span class="ln"> 100</span>                <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial
<a id="L101"></a><span class="ln"> 101</span>            finalMemory.<span class="hljs-title">LastRendered</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (<span class="hljs-title">List</span>.last values)
<a id="L102"></a><span class="ln"> 102</span>          )
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>    testProperty <span class="hljs-string">&quot;WHY — the version never decreases across any sequence of ticks, rendered or skipped&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">fun</span> (values<span class="hljs-symbol">:</span> int list) <span class="hljs-symbol">-&gt;</span>
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-keyword">let</span> memories <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>          values
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.scan
<a id="L109"></a><span class="ln"> 109</span>            (<span class="hljs-keyword">fun</span> memory candidate <span class="hljs-symbol">-&gt;</span>
<a id="L110"></a><span class="ln"> 110</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">SnapshotRenderGuard</span>.decide memory candidate <span class="hljs-keyword">with</span>
<a id="L111"></a><span class="ln"> 111</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Render</span> newMemory <span class="hljs-symbol">-&gt;</span> newMemory
<a id="L112"></a><span class="ln"> 112</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span> memory)
<a id="L113"></a><span class="ln"> 113</span>            <span class="hljs-title">SnapshotRenderGuard</span>.<span class="hljs-title">RenderMemory</span>.initial
<a id="L114"></a><span class="ln"> 114</span>        memories
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.pairwise
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> (before, after) <span class="hljs-symbol">-&gt;</span> after.<span class="hljs-title">Version</span> <span class="hljs-symbol">&gt;=</span> before.<span class="hljs-title">Version</span>)
<a id="L117"></a><span class="ln"> 117</span>  ]
<a id="L118"></a><span class="ln"> 118</span>  
</pre></body></html>