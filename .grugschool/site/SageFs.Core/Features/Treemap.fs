<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/Treemap.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/Treemap.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Pure squarified treemap layout (Bruls, Huizing, van Wijk 2000) plus the</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// coverage hierarchy (solution -&gt; project -&gt; file -&gt; symbol) the dashboard&#39;s</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// coverage treemap panel packs into it.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// No IO, no Falco, no daemon state: callers (the dashboard&#39;s read model)</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// supply already-computed facts and this module only arranges/aggregates</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// them. `squarify` is a direct generic port of the algorithm already proven</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// in production at `Features.LiveTesting.TestTreemap.layout` (per-test</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// duration treemap) — the same shape, generalized over any weighted id.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// A positioned rectangle in layout space; callers scale X/Y/W/H to pixels.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Rect</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">X</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">Y</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">W</span><span class="hljs-symbol">:</span> float; <span class="hljs-title">H</span><span class="hljs-symbol">:</span> float }
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Rect</span> <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">let</span> area (r<span class="hljs-symbol">:</span> <span class="hljs-title">Rect</span>) <span class="hljs-symbol">=</span> r.<span class="hljs-title">W</span> <span class="hljs-symbol">*</span> r.<span class="hljs-title">H</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// Whether adding the next item to the current strip keeps the worst aspect</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// ratio no worse than before (squarified treemap&#39;s greedy strip rule).</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rowKeep (bestWorst<span class="hljs-symbol">:</span> float) (candidateWorst<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>    bestWorst <span class="hljs-symbol">=</span> <span class="hljs-title">Double</span>.<span class="hljs-title">MaxValue</span> <span class="hljs-symbol">||</span> candidateWorst <span class="hljs-symbol">&lt;=</span> bestWorst
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// Squarified treemap layout: packs weighted items into `bounds` with</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// near-square aspect ratios. A non-positive weight is floored to a small</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// epsilon so every item still gets a (tiny) rectangle instead of</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// disappearing. Pure: no shared mutable state escapes the function.</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">let</span> squarify (items<span class="hljs-symbol">:</span> (&#39;id <span class="hljs-symbol">*</span> float) list) (bounds<span class="hljs-symbol">:</span> <span class="hljs-title">Rect</span>) <span class="hljs-symbol">:</span> (&#39;id <span class="hljs-symbol">*</span> <span class="hljs-title">Rect</span>) list <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-keyword">match</span> items, bounds.<span class="hljs-title">W</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">&amp;&amp;</span> bounds.<span class="hljs-title">H</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-keyword">with</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> [], _ <span class="hljs-symbol">|</span> _, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> _, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">let</span> epsilon <span class="hljs-symbol">=</span> <span class="hljs-number">0.001</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-keyword">let</span> entries <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>        items
<a id="L36"></a><span class="ln">  36</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (id, w) <span class="hljs-symbol">-&gt;</span> id, max w epsilon)
<a id="L37"></a><span class="ln">  37</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending snd
<a id="L38"></a><span class="ln">  38</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.toArray
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-keyword">let</span> totalWeight <span class="hljs-symbol">=</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sumBy snd
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-keyword">let</span> totalArea <span class="hljs-symbol">=</span> bounds.<span class="hljs-title">W</span> <span class="hljs-symbol">*</span> bounds.<span class="hljs-title">H</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-keyword">let</span> areas <span class="hljs-symbol">=</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (id, w) <span class="hljs-symbol">-&gt;</span> id, w <span class="hljs-symbol">/</span> totalWeight <span class="hljs-symbol">*</span> totalArea)
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>&#39;id <span class="hljs-symbol">*</span> <span class="hljs-title">Rect</span><span class="hljs-symbol">&gt;</span>()
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> x0 <span class="hljs-symbol">=</span> bounds.<span class="hljs-title">X</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> y0 <span class="hljs-symbol">=</span> bounds.<span class="hljs-title">Y</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> w0 <span class="hljs-symbol">=</span> bounds.<span class="hljs-title">W</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> h0 <span class="hljs-symbol">=</span> bounds.<span class="hljs-title">H</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> idx <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">while</span> idx <span class="hljs-symbol">&lt;</span> areas.<span class="hljs-title">Length</span> <span class="hljs-keyword">do</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-keyword">let</span> isVertical <span class="hljs-symbol">=</span> w0 <span class="hljs-symbol">&gt;=</span> h0
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-keyword">let</span> side <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> isVertical <span class="hljs-keyword">then</span> h0 <span class="hljs-keyword">else</span> w0
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> stripArea <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> bestWorst <span class="hljs-symbol">=</span> <span class="hljs-title">Double</span>.<span class="hljs-title">MaxValue</span>
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> stripEnd <span class="hljs-symbol">=</span> idx
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> improving <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-keyword">while</span> stripEnd <span class="hljs-symbol">&lt;</span> areas.<span class="hljs-title">Length</span> <span class="hljs-symbol">&amp;&amp;</span> improving <span class="hljs-keyword">do</span>
<a id="L56"></a><span class="ln">  56</span>          stripArea <span class="hljs-symbol">&lt;-</span> stripArea <span class="hljs-symbol">+</span> snd areas.[stripEnd]
<a id="L57"></a><span class="ln">  57</span>          <span class="hljs-keyword">let</span> stripLen <span class="hljs-symbol">=</span> stripArea <span class="hljs-symbol">/</span> side
<a id="L58"></a><span class="ln">  58</span>          <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> worst <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span>
<a id="L59"></a><span class="ln">  59</span>          <span class="hljs-keyword">for</span> j <span class="hljs-keyword">in</span> idx .. stripEnd <span class="hljs-keyword">do</span>
<a id="L60"></a><span class="ln">  60</span>            <span class="hljs-keyword">let</span> cellLen <span class="hljs-symbol">=</span> snd areas.[j] <span class="hljs-symbol">/</span> stripLen
<a id="L61"></a><span class="ln">  61</span>            <span class="hljs-keyword">let</span> aspect <span class="hljs-symbol">=</span> max (cellLen <span class="hljs-symbol">/</span> stripLen) (stripLen <span class="hljs-symbol">/</span> cellLen)
<a id="L62"></a><span class="ln">  62</span>            worst <span class="hljs-symbol">&lt;-</span> max worst aspect
<a id="L63"></a><span class="ln">  63</span>          <span class="hljs-keyword">match</span> rowKeep bestWorst worst <span class="hljs-keyword">with</span>
<a id="L64"></a><span class="ln">  64</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L65"></a><span class="ln">  65</span>            bestWorst <span class="hljs-symbol">&lt;-</span> worst
<a id="L66"></a><span class="ln">  66</span>            stripEnd <span class="hljs-symbol">&lt;-</span> stripEnd <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L67"></a><span class="ln">  67</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L68"></a><span class="ln">  68</span>            stripArea <span class="hljs-symbol">&lt;-</span> stripArea <span class="hljs-symbol">-</span> snd areas.[stripEnd]
<a id="L69"></a><span class="ln">  69</span>            improving <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-keyword">let</span> stripEnd <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> stripEnd <span class="hljs-symbol">=</span> idx <span class="hljs-keyword">then</span> idx <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-keyword">else</span> stripEnd
<a id="L71"></a><span class="ln">  71</span>        <span class="hljs-keyword">let</span> stripLen <span class="hljs-symbol">=</span> stripArea <span class="hljs-symbol">/</span> side
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> offset <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-keyword">for</span> j <span class="hljs-keyword">in</span> idx .. stripEnd <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L74"></a><span class="ln">  74</span>          <span class="hljs-keyword">let</span> (id, a) <span class="hljs-symbol">=</span> areas.[j]
<a id="L75"></a><span class="ln">  75</span>          <span class="hljs-keyword">let</span> cellLen <span class="hljs-symbol">=</span> a <span class="hljs-symbol">/</span> stripLen
<a id="L76"></a><span class="ln">  76</span>          <span class="hljs-keyword">match</span> isVertical <span class="hljs-keyword">with</span>
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> result.<span class="hljs-title">Add</span>(id, { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> x0; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> y0 <span class="hljs-symbol">+</span> offset; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> stripLen; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> cellLen })
<a id="L78"></a><span class="ln">  78</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> result.<span class="hljs-title">Add</span>(id, { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> x0 <span class="hljs-symbol">+</span> offset; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> y0; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> cellLen; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> stripLen })
<a id="L79"></a><span class="ln">  79</span>          offset <span class="hljs-symbol">&lt;-</span> offset <span class="hljs-symbol">+</span> cellLen
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-keyword">match</span> isVertical <span class="hljs-keyword">with</span>
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> x0 <span class="hljs-symbol">&lt;-</span> x0 <span class="hljs-symbol">+</span> stripLen; w0 <span class="hljs-symbol">&lt;-</span> w0 <span class="hljs-symbol">-</span> stripLen
<a id="L82"></a><span class="ln">  82</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> y0 <span class="hljs-symbol">&lt;-</span> y0 <span class="hljs-symbol">+</span> stripLen; h0 <span class="hljs-symbol">&lt;-</span> h0 <span class="hljs-symbol">-</span> stripLen
<a id="L83"></a><span class="ln">  83</span>        idx <span class="hljs-symbol">&lt;-</span> stripEnd
<a id="L84"></a><span class="ln">  84</span>      result <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">// --- Coverage hierarchy (solution -&gt; project -&gt; file -&gt; symbol) ---</span>
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">/// Color-legend status for one treemap region.</span>
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// Covered = green (a passing test proves this), Failed = red (a failing</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// test touches it), Uncovered = grey (the gap — nothing exercises it),</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// Running = amber (in flight, no verdict yet).</span>
<a id="L92"></a><span class="ln">  92</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CoverageStatus</span> <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Covered</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Failed</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Uncovered</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Running</span>
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CoverageNodeKind</span> <span class="hljs-symbol">=</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Solution</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Project</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">File</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Symbol</span>
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-comment">/// One node in the coverage hierarchy. `Id` is globally unique within the</span>
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// tree and doubles as the drill-down key the dashboard&#39;s signal stores.</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">=</span> {
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> string
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-title">Name</span><span class="hljs-symbol">:</span> string
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-title">Kind</span><span class="hljs-symbol">:</span> <span class="hljs-title">CoverageNodeKind</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-comment">/// Layout weight (area basis) — probe count for files/projects/solution,</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-comment">/// a flat 1.0 per symbol so symbols pack evenly within their file.</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-title">Weight</span><span class="hljs-symbol">:</span> float
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-title">ProbeCount</span><span class="hljs-symbol">:</span> int
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-title">CoveredCount</span><span class="hljs-symbol">:</span> int
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-title">Status</span><span class="hljs-symbol">:</span> <span class="hljs-title">CoverageStatus</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-title">Children</span><span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> list
<a id="L119"></a><span class="ln"> 119</span>  }
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// Raw per-symbol facts the caller (dashboard read model) has already</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// computed from the session&#39;s test dependency graph.</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SymbolCoverageFact</span> <span class="hljs-symbol">=</span> {
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-title">SymbolName</span><span class="hljs-symbol">:</span> string
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-title">Line</span><span class="hljs-symbol">:</span> int
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-title">TestCount</span><span class="hljs-symbol">:</span> int
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-title">PassingCount</span><span class="hljs-symbol">:</span> int
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-title">FailingCount</span><span class="hljs-symbol">:</span> int
<a id="L129"></a><span class="ln"> 129</span>  }
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// Raw per-file facts the caller has already computed from the session&#39;s</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// merged instrumentation map + coverage bitmaps.</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileCoverageFact</span> <span class="hljs-symbol">=</span> {
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-title">FilePath</span><span class="hljs-symbol">:</span> string
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-title">ProjectName</span><span class="hljs-symbol">:</span> string
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-title">ProbeCount</span><span class="hljs-symbol">:</span> int
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-title">CoveredCount</span><span class="hljs-symbol">:</span> int
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-title">HasFailingTest</span><span class="hljs-symbol">:</span> bool
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-title">Symbols</span><span class="hljs-symbol">:</span> <span class="hljs-title">SymbolCoverageFact</span> list
<a id="L140"></a><span class="ln"> 140</span>  }
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> statusFromCounts (probeCount<span class="hljs-symbol">:</span> int) (coveredCount<span class="hljs-symbol">:</span> int) (hasFailing<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageStatus</span> <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">match</span> hasFailing <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Failed</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-keyword">match</span> probeCount, coveredCount <span class="hljs-keyword">with</span>
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-symbol">|</span> _, c <span class="hljs-keyword">when</span> c <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span>
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> statusRank <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">3</span>
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// Aggregate a parent&#39;s status from its children: red if any child failed,</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-comment">/// amber if any (non-failed) child is still running, grey only if every</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-comment">/// child is uncovered, green otherwise (real, passing coverage exists</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-comment">/// somewhere under this node).</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-keyword">let</span> rollupStatus (children<span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageStatus</span> <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-keyword">match</span> children <span class="hljs-keyword">with</span>
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L167"></a><span class="ln"> 167</span>        children
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Status</span>)
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.minBy statusRank
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">function</span>
<a id="L171"></a><span class="ln"> 171</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span> <span class="hljs-keyword">when</span> children <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L172"></a><span class="ln"> 172</span>            <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>
<a id="L173"></a><span class="ln"> 173</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span>
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-symbol">|</span> worst <span class="hljs-symbol">-&gt;</span> worst
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> symbolNode (filePath<span class="hljs-symbol">:</span> string) (f<span class="hljs-symbol">:</span> <span class="hljs-title">SymbolCoverageFact</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">=</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-keyword">let</span> status <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-keyword">match</span> f.<span class="hljs-title">FailingCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>, f.<span class="hljs-title">PassingCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>, f.<span class="hljs-title">TestCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Failed</span>
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-symbol">|</span> _, <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span>
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|</span> _, _, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Running</span>
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>
<a id="L183"></a><span class="ln"> 183</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s::%s&quot;</span> filePath f.<span class="hljs-title">SymbolName</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> f.<span class="hljs-title">SymbolName</span>
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CoverageNodeKind</span>.<span class="hljs-title">Symbol</span>
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-title">Weight</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1.0</span>
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-title">ProbeCount</span> <span class="hljs-symbol">=</span> f.<span class="hljs-title">TestCount</span>
<a id="L188"></a><span class="ln"> 188</span>        <span class="hljs-title">CoveredCount</span> <span class="hljs-symbol">=</span> f.<span class="hljs-title">PassingCount</span>
<a id="L189"></a><span class="ln"> 189</span>        <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> status
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-title">Children</span> <span class="hljs-symbol">=</span> [] }
<a id="L191"></a><span class="ln"> 191</span>  
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fileNode (f<span class="hljs-symbol">:</span> <span class="hljs-title">FileCoverageFact</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">=</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-keyword">let</span> symbolChildren <span class="hljs-symbol">=</span> f.<span class="hljs-title">Symbols</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (symbolNode f.<span class="hljs-title">FilePath</span>)
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-keyword">let</span> ownStatus <span class="hljs-symbol">=</span> statusFromCounts f.<span class="hljs-title">ProbeCount</span> f.<span class="hljs-title">CoveredCount</span> f.<span class="hljs-title">HasFailingTest</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-keyword">let</span> status <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-keyword">match</span> symbolChildren <span class="hljs-keyword">with</span>
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ownStatus
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L199"></a><span class="ln"> 199</span>          [ ownStatus; rollupStatus symbolChildren ]
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.minBy statusRank
<a id="L201"></a><span class="ln"> 201</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> f.<span class="hljs-title">FilePath</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> f.<span class="hljs-title">FilePath</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CoverageNodeKind</span>.<span class="hljs-title">File</span>
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-title">Weight</span> <span class="hljs-symbol">=</span> float (max f.<span class="hljs-title">ProbeCount</span> <span class="hljs-number">1</span>)
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-title">ProbeCount</span> <span class="hljs-symbol">=</span> f.<span class="hljs-title">ProbeCount</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-title">CoveredCount</span> <span class="hljs-symbol">=</span> f.<span class="hljs-title">CoveredCount</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> status
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-title">Children</span> <span class="hljs-symbol">=</span> symbolChildren }
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> projectNode (projectName<span class="hljs-symbol">:</span> string) (files<span class="hljs-symbol">:</span> <span class="hljs-title">FileCoverageFact</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-keyword">let</span> fileChildren <span class="hljs-symbol">=</span>
<a id="L212"></a><span class="ln"> 212</span>        files <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map fileNode <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span> n.<span class="hljs-title">Weight</span>)
<a id="L213"></a><span class="ln"> 213</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> projectName
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> projectName
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CoverageNodeKind</span>.<span class="hljs-title">Project</span>
<a id="L216"></a><span class="ln"> 216</span>        <span class="hljs-title">Weight</span> <span class="hljs-symbol">=</span> fileChildren <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span> n.<span class="hljs-title">Weight</span>)
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-title">ProbeCount</span> <span class="hljs-symbol">=</span> files <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.<span class="hljs-title">ProbeCount</span>)
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-title">CoveredCount</span> <span class="hljs-symbol">=</span> files <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.<span class="hljs-title">CoveredCount</span>)
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> rollupStatus fileChildren
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-title">Children</span> <span class="hljs-symbol">=</span> fileChildren }
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-comment">/// Build the whole solution -&gt; project -&gt; file -&gt; symbol tree from flat</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-comment">/// per-file facts. Pure — the caller does all the IO/state lookups.</span>
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-keyword">let</span> build (solutionName<span class="hljs-symbol">:</span> string) (facts<span class="hljs-symbol">:</span> <span class="hljs-title">FileCoverageFact</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">=</span>
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-keyword">let</span> projectChildren <span class="hljs-symbol">=</span>
<a id="L226"></a><span class="ln"> 226</span>        facts
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.groupBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.<span class="hljs-title">ProjectName</span>)
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (name, files) <span class="hljs-symbol">-&gt;</span> projectNode name files)
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span> n.<span class="hljs-title">Weight</span>)
<a id="L230"></a><span class="ln"> 230</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> solutionName
<a id="L231"></a><span class="ln"> 231</span>        <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> solutionName
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CoverageNodeKind</span>.<span class="hljs-title">Solution</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-title">Weight</span> <span class="hljs-symbol">=</span> projectChildren <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span> n.<span class="hljs-title">Weight</span>)
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-title">ProbeCount</span> <span class="hljs-symbol">=</span> facts <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.<span class="hljs-title">ProbeCount</span>)
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-title">CoveredCount</span> <span class="hljs-symbol">=</span> facts <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.<span class="hljs-title">CoveredCount</span>)
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> rollupStatus projectChildren
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-title">Children</span> <span class="hljs-symbol">=</span> projectChildren }
<a id="L238"></a><span class="ln"> 238</span>  
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// Find a node anywhere in the tree by its unique `Id` (drill-down lookup).</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> tryFind (id<span class="hljs-symbol">:</span> string) (node<span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span> option <span class="hljs-symbol">=</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-keyword">match</span> node.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id <span class="hljs-keyword">with</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> node
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> node.<span class="hljs-title">Children</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick (tryFind id)
<a id="L244"></a><span class="ln"> 244</span>  
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// Squarify one node&#39;s immediate children into `bounds` — the drill-down</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// UI only ever lays out the level currently being viewed.</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> layoutChildren (bounds<span class="hljs-symbol">:</span> <span class="hljs-title">Rect</span>) (node<span class="hljs-symbol">:</span> <span class="hljs-title">CoverageTreemapNode</span>) <span class="hljs-symbol">:</span> (<span class="hljs-title">CoverageTreemapNode</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Rect</span>) list <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-keyword">match</span> node.<span class="hljs-title">Children</span> <span class="hljs-keyword">with</span>
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-symbol">|</span> children <span class="hljs-symbol">-&gt;</span> squarify (children <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c, c.<span class="hljs-title">Weight</span>)) bounds
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-comment">/// Resolve a project name for a file path from the session&#39;s known</span>
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// project directories (longest-prefix match), falling back to &quot;External&quot;</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-comment">/// for files outside every known project (e.g. generated/obj sources).</span>
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-keyword">let</span> projectNameForFile (projectDirs<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) (filePath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-keyword">let</span> norm (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> p.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;).<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> norm filePath
<a id="L258"></a><span class="ln"> 258</span>      projectDirs
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (name, dir) <span class="hljs-symbol">-&gt;</span> name, norm dir)
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, dir) <span class="hljs-symbol">-&gt;</span> dir.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> target.<span class="hljs-title">StartsWith</span>(dir, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L261"></a><span class="ln"> 261</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> (_, dir) <span class="hljs-symbol">-&gt;</span> dir.<span class="hljs-title">Length</span>)
<a id="L262"></a><span class="ln"> 262</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L263"></a><span class="ln"> 263</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map fst
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;External&quot;</span>
<a id="L265"></a><span class="ln"> 265</span>  
</pre></body></html>