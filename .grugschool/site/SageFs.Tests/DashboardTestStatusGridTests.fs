<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/DashboardTestStatusGridTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/DashboardTestStatusGridTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The dashboard&#39;s live-testing panel: at 14k+ tests the old duration-proportional</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// squarified treemap packed ~14,360 cells into a fixed 320x180 box, giving every</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// test a ~2x2px rectangle — an unreadable micro-grid, and zero cells large enough</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// to carry a label. Worse, `TestTreemap.fromStatusEntries` writes Running/Skipped</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// as `Timeouts.notRun` (TimeSpan.Zero), so the untimed majority all had identical</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// area and encoded no information at all.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// These tests pin the replacement: a uniform status grid that keeps every test</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// visible at a legible size and still conveys per-test status.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">DashboardTestStatusGridTests</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// Mirrors the real screenshot: 76 passed, 14283 skipped, 1 failed, total 238ms</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// of real duration carried entirely by the passed tests.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> bigRunEntries <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> statuses <span class="hljs-symbol">=</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">Array</span>.append
<a id="L23"></a><span class="ln">  23</span>        (<span class="hljs-title">Array</span>.create <span class="hljs-number">76</span> <span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Passed</span>)
<a id="L24"></a><span class="ln">  24</span>        (<span class="hljs-title">Array</span>.append (<span class="hljs-title">Array</span>.create <span class="hljs-number">14283</span> <span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Skipped</span>) [<span class="hljs-symbol">|</span> <span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">|</span>])
<a id="L25"></a><span class="ln">  25</span>    statuses
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.mapi (<span class="hljs-keyword">fun</span> i st <span class="hljs-symbol">-&gt;</span>
<a id="L27"></a><span class="ln">  27</span>      { <span class="hljs-title">DisplayName</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;test %d&quot;</span> i
<a id="L28"></a><span class="ln">  28</span>        <span class="hljs-title">FullName</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Ns.test %d&quot;</span> i
<a id="L29"></a><span class="ln">  29</span>        <span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>          <span class="hljs-keyword">match</span> st <span class="hljs-keyword">with</span>
<a id="L31"></a><span class="ln">  31</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Passed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestMagnitudes</span>.treemapPanelTotalMs <span class="hljs-symbol">/</span> float <span class="hljs-title">TestMagnitudes</span>.treemapPanelPassedCount
<a id="L32"></a><span class="ln">  32</span>          <span class="hljs-comment">// Timeouts.notRun.TotalMilliseconds — an untimed test is written as zero.</span>
<a id="L33"></a><span class="ln">  33</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FixtureDurations</span>.notRunMs
<a id="L34"></a><span class="ln">  34</span>        <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> st })
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">let</span> allTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Dashboard test status grid&quot;</span> [
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>    test <span class="hljs-string">&quot;the old layout packed 14360 tests into ~2px cells and could label none of them&quot;</span> {
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-comment">// RED: this is the defect, stated as an executable measurement of the old</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-comment">// production call `TestTreemap.layout 320.0 180.0 entries`.</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-keyword">let</span> rects <span class="hljs-symbol">=</span> <span class="hljs-title">TestTreemap</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx <span class="hljs-title">TestMagnitudes</span>.treemapPanelHeightPx bigRunEntries
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-keyword">let</span> labelable <span class="hljs-symbol">=</span> rects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">W</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">TestMagnitudes</span>.treemapMinLabelWidthPx <span class="hljs-symbol">&amp;&amp;</span> r.<span class="hljs-title">H</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">TestMagnitudes</span>.treemapMinLabelHeightPx)
<a id="L44"></a><span class="ln">  44</span>      labelable.<span class="hljs-title">Length</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;old treemap could label none of 14360 cells&quot;</span> <span class="hljs-number">0</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-title">TestMagnitudes</span>.treemapPanelHeightPx <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;old panel was a fixed 180px tall&quot;</span> <span class="hljs-number">180.0</span>
<a id="L46"></a><span class="ln">  46</span>    }
<a id="L47"></a><span class="ln">  47</span>  
<a id="L48"></a><span class="ln">  48</span>    testList <span class="hljs-string">&quot;statusGrid&quot;</span> [
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>      test <span class="hljs-string">&quot;no entries produces no grid&quot;</span> {
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx [<span class="hljs-symbol">||</span>]
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;empty input renders no grid&quot;</span> <span class="hljs-title">None</span>
<a id="L53"></a><span class="ln">  53</span>      }
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>      test <span class="hljs-string">&quot;one cell per test: none are dropped or duplicated at 14k tests&quot;</span> {
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> <span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries
<a id="L57"></a><span class="ln">  57</span>        layout <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isSome <span class="hljs-string">&quot;should lay out&quot;</span>
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-keyword">let</span> cells <span class="hljs-symbol">=</span> layout.<span class="hljs-title">Value</span>.<span class="hljs-title">Cells</span>
<a id="L59"></a><span class="ln">  59</span>        cells.<span class="hljs-title">Length</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;every test keeps its own cell&quot;</span> bigRunEntries.<span class="hljs-title">Length</span>
<a id="L60"></a><span class="ln">  60</span>        <span class="hljs-keyword">let</span> slots <span class="hljs-symbol">=</span> cells <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Row</span>, c.<span class="hljs-title">Column</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L61"></a><span class="ln">  61</span>        slots.<span class="hljs-title">Count</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;cells never share a slot (no overlap)&quot;</span> bigRunEntries.<span class="hljs-title">Length</span>
<a id="L62"></a><span class="ln">  62</span>      }
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>      test <span class="hljs-string">&quot;every cell stays inside the grid bounds&quot;</span> {
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries).<span class="hljs-title">Value</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-keyword">let</span> strays <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>          layout.<span class="hljs-title">Cells</span>
<a id="L68"></a><span class="ln">  68</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>            c.<span class="hljs-title">Column</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> c.<span class="hljs-title">Column</span> <span class="hljs-symbol">&gt;=</span> layout.<span class="hljs-title">Columns</span> <span class="hljs-symbol">||</span> c.<span class="hljs-title">Row</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> c.<span class="hljs-title">Row</span> <span class="hljs-symbol">&gt;=</span> layout.<span class="hljs-title">Rows</span>)
<a id="L70"></a><span class="ln">  70</span>        strays.<span class="hljs-title">Length</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;no cell is laid out past the grid&quot;</span> <span class="hljs-number">0</span>
<a id="L71"></a><span class="ln">  71</span>      }
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>      test <span class="hljs-string">&quot;every cell is at least the legibility floor at 14k tests&quot;</span> {
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries).<span class="hljs-title">Value</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-comment">// The invariant is the floor, not a pixel-perfect match: a grid may leave</span>
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-comment">// slack, but it must never render a cell under it.</span>
<a id="L77"></a><span class="ln">  77</span>        (layout.<span class="hljs-title">CellPx</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">TestMagnitudes</span>.treemapMinCellPx)
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;cells never shrink below the legibility floor&quot;</span>
<a id="L79"></a><span class="ln">  79</span>      }
<a id="L80"></a><span class="ln">  80</span>  
<a id="L81"></a><span class="ln">  81</span>      test <span class="hljs-string">&quot;the grid stays within the panel width it is given&quot;</span> {
<a id="L82"></a><span class="ln">  82</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries).<span class="hljs-title">Value</span>
<a id="L83"></a><span class="ln">  83</span>        layout.<span class="hljs-title">Width</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;grid never overflows its panel&quot;</span> <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx
<a id="L85"></a><span class="ln">  85</span>      }
<a id="L86"></a><span class="ln">  86</span>  
<a id="L87"></a><span class="ln">  87</span>      test <span class="hljs-string">&quot;cells never grow beyond the size cap, so a small run is not one huge block&quot;</span> {
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-keyword">let</span> one <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries.[<span class="hljs-number">0..0</span>]).<span class="hljs-title">Value</span>
<a id="L89"></a><span class="ln">  89</span>        one.<span class="hljs-title">CellPx</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a single test renders as one capped cell&quot;</span> <span class="hljs-title">TestMagnitudes</span>.treemapMaxCellPx
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-keyword">let</span> five <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries.[<span class="hljs-number">0..4</span>]).<span class="hljs-title">Value</span>
<a id="L91"></a><span class="ln">  91</span>        five.<span class="hljs-title">CellPx</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;five tests render as capped cells, not a full-width bar&quot;</span> <span class="hljs-title">TestMagnitudes</span>.treemapMaxCellPx
<a id="L92"></a><span class="ln">  92</span>      }
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>      test <span class="hljs-string">&quot;failures sort to the front so a red test is never buried under 14k cells&quot;</span> {
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries).<span class="hljs-title">Value</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-keyword">let</span> failedIdx <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>          layout.<span class="hljs-title">Cells</span>
<a id="L98"></a><span class="ln">  98</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFindIndex (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Entry</span>.<span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Failed</span>)
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L100"></a><span class="ln"> 100</span>        failedIdx <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the failing test is the very first cell&quot;</span> <span class="hljs-number">0</span>
<a id="L101"></a><span class="ln"> 101</span>      }
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>      test <span class="hljs-string">&quot;every status is still conveyed per cell even when DurationMs is zero&quot;</span> {
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-comment">// The untimed majority all carry the not-run duration marker; the grid must not use</span>
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-comment">// duration as its layout basis, so they stay individually visible.</span>
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-keyword">let</span> untimed <span class="hljs-symbol">=</span> bigRunEntries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FixtureDurations</span>.notRunMs)
<a id="L107"></a><span class="ln"> 107</span>        untimed.<span class="hljs-title">Length</span>
<a id="L108"></a><span class="ln"> 108</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;most of the run is untimed&quot;</span> (bigRunEntries.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-title">TestMagnitudes</span>.treemapPanelPassedCount)
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries).<span class="hljs-title">Value</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-keyword">let</span> timed <span class="hljs-symbol">=</span> layout.<span class="hljs-title">Cells</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Entry</span>.<span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FixtureDurations</span>.notRunMs)
<a id="L111"></a><span class="ln"> 111</span>        timed.<span class="hljs-title">Length</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;every untimed test still gets its own cell&quot;</span> untimed.<span class="hljs-title">Length</span>
<a id="L112"></a><span class="ln"> 112</span>      }
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>      test <span class="hljs-string">&quot;rows are enough to hold every cell&quot;</span> {
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-keyword">let</span> layout <span class="hljs-symbol">=</span> (<span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx bigRunEntries).<span class="hljs-title">Value</span>
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-keyword">let</span> capacity <span class="hljs-symbol">=</span> layout.<span class="hljs-title">Columns</span> <span class="hljs-symbol">*</span> layout.<span class="hljs-title">Rows</span>
<a id="L117"></a><span class="ln"> 117</span>        (capacity <span class="hljs-symbol">&gt;=</span> bigRunEntries.<span class="hljs-title">Length</span>)
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the grid has room for every cell&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>      }
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>      test <span class="hljs-string">&quot;the layout is stable across a wide sweep of test counts&quot;</span> {
<a id="L122"></a><span class="ln"> 122</span>        [ <span class="hljs-number">0</span>; <span class="hljs-number">1</span>; <span class="hljs-number">2</span>; <span class="hljs-number">5</span>; <span class="hljs-number">17</span>; <span class="hljs-number">100</span>; <span class="hljs-number">500</span>; <span class="hljs-number">106</span>; <span class="hljs-number">2000</span>; <span class="hljs-number">14360</span> ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L123"></a><span class="ln"> 123</span>          <span class="hljs-keyword">let</span> slice <span class="hljs-symbol">=</span> bigRunEntries.[<span class="hljs-number">0</span> .. max <span class="hljs-number">0</span> (n <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>)]
<a id="L124"></a><span class="ln"> 124</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">TestStatusGrid</span>.layout <span class="hljs-title">TestMagnitudes</span>.treemapPanelWidthPx slice <span class="hljs-keyword">with</span>
<a id="L125"></a><span class="ln"> 125</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> n <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;only zero entries render no grid&quot;</span> <span class="hljs-number">0</span>
<a id="L126"></a><span class="ln"> 126</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> l <span class="hljs-symbol">-&gt;</span>
<a id="L127"></a><span class="ln"> 127</span>            <span class="hljs-comment">// The expectation is the LENGTH OF THE SLICE THAT WAS PASSED IN, not `n`: the slice is</span>
<a id="L128"></a><span class="ln"> 128</span>            <span class="hljs-comment">// `[0 .. max 0 (n-1)]`, so at n=0 it is one entry, not zero. Deriving the expectation from</span>
<a id="L129"></a><span class="ln"> 129</span>            <span class="hljs-comment">// `n` instead made this row assert 0 cells for a 1-entry input, which contradicted itself</span>
<a id="L130"></a><span class="ln"> 130</span>            <span class="hljs-comment">// and failed for a reason that had nothing to do with the layout.</span>
<a id="L131"></a><span class="ln"> 131</span>            l.<span class="hljs-title">Cells</span>.<span class="hljs-title">Length</span>
<a id="L132"></a><span class="ln"> 132</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;n=%d keeps one cell per test&quot;</span> n) slice.<span class="hljs-title">Length</span>
<a id="L133"></a><span class="ln"> 133</span>            l.<span class="hljs-title">CellPx</span>
<a id="L134"></a><span class="ln"> 134</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;n=%d keeps cells legible&quot;</span> n) (max <span class="hljs-title">TestMagnitudes</span>.treemapMinCellPx (min <span class="hljs-title">TestMagnitudes</span>.treemapMaxCellPx l.<span class="hljs-title">CellPx</span>)))
<a id="L135"></a><span class="ln"> 135</span>      }
<a id="L136"></a><span class="ln"> 136</span>    ]
<a id="L137"></a><span class="ln"> 137</span>  ]
<a id="L138"></a><span class="ln"> 138</span>  
<a id="L139"></a><span class="ln"> 139</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> quarantinedEntry <span class="hljs-symbol">:</span> <span class="hljs-title">TestStatusEntry</span> <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>    { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> <span class="hljs-string">&quot;flaky-1&quot;</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-title">DisplayName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;flaky one&quot;</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-title">FullName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Ns.flaky one&quot;</span>
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-title">Origin</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestOrigin</span>.<span class="hljs-title">ReflectionOnly</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-title">Framework</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-title">Category</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-title">CurrentPolicy</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnEveryChange</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestRunStatus</span>.<span class="hljs-title">Quarantined</span> <span class="hljs-string">&quot;flipped 3 times in 10 runs&quot;</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-title">PreviousStatus</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestRunStatus</span>.<span class="hljs-title">Detected</span>
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-title">Provenance</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ResultProvenance</span>.<span class="hljs-title">Compiled</span> }
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-keyword">let</span> quarantineTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Dashboard test status grid quarantine&quot;</span> [
<a id="L153"></a><span class="ln"> 153</span>    test <span class="hljs-string">&quot;WHY — a quarantined test keeps its own status in the grid, because it used to fold into Other with no word for it&quot;</span> {
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-title">TestTreemap</span>.fromStatusEntries [<span class="hljs-symbol">|</span> quarantinedEntry <span class="hljs-symbol">|</span>]
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Status</span>)
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;its own status&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Quarantined</span> <span class="hljs-symbol">|</span>]
<a id="L157"></a><span class="ln"> 157</span>    }
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>    test <span class="hljs-string">&quot;WHY — the grid cell and the filter legend say Quarantined in words, so the state does not rest on colour alone&quot;</span> {
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-keyword">let</span> entries <span class="hljs-symbol">=</span> <span class="hljs-title">TestTreemap</span>.fromStatusEntries [<span class="hljs-symbol">|</span> quarantinedEntry <span class="hljs-symbol">|</span>]
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-keyword">let</span> cell <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardFragments</span>.renderTestTreemap entries <span class="hljs-symbol">|&gt;</span> renderNode
<a id="L162"></a><span class="ln"> 162</span>      cell <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;the cell&#39;s label names the state&quot;</span> <span class="hljs-string">&quot;quarantined&quot;</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-keyword">let</span> legend <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardFragments</span>.renderTestFilterBar entries <span class="hljs-symbol">|&gt;</span> renderNode
<a id="L164"></a><span class="ln"> 164</span>      legend <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;the filter legend names the state&quot;</span> <span class="hljs-string">&quot;Quarantined 1&quot;</span>
<a id="L165"></a><span class="ln"> 165</span>    }
<a id="L166"></a><span class="ln"> 166</span>  ]
<a id="L167"></a><span class="ln"> 167</span>  
</pre></body></html>