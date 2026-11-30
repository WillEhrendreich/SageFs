<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/EvalCost.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/EvalCost.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">// What an eval cost, and the one line that says so (docs/plans/eval-cost-line.md).</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">//</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">// BCL and `Timeouts` only. This file is compiled into SageFs.Core and into the isolated FSI host: the host measures</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">// the figures around its eval, the wire carries them, and the daemon writes the line, all from this one definition.</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">//</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">// An agent trying two versions of a function reads the line and sees which one did less. Allocation volume is a far</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">// steadier signal than time on a busy machine, so the line carries both. A fast, light eval carries no line, so the</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">// common reply is no longer.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Globalization</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// What one eval cost, measured in the process that ran it.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EvalCost</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    { <span class="hljs-comment">/// Wall time around the eval itself, without the queue wait or the wire.</span>
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-title">Elapsed</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-comment">/// Bytes the process allocated while the eval ran.</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-title">Allocated</span><span class="hljs-symbol">:</span> int64
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-comment">/// Collections that ran in each generation while the eval ran.</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-title">Gen0</span><span class="hljs-symbol">:</span> int
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">Gen1</span><span class="hljs-symbol">:</span> int
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-title">Gen2</span><span class="hljs-symbol">:</span> int }
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// The two sizes past which an eval earns a line.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CostThresholds</span> <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>    { <span class="hljs-title">Slow</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-title">HeavyAllocation</span><span class="hljs-symbol">:</span> int64 }
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EvalCost</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// How many bytes make one kilobyte, megabyte and gigabyte in the line (decimal, so &quot;100 MB&quot; is 100,000,000 bytes).</span>
<a id="L34"></a><span class="ln">  34</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">BytesPerKilobyte</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1000L</span>
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// The key an eval&#39;s cost travels under in its reply metadata, from the eval actor through the worker to the daemon.</span>
<a id="L38"></a><span class="ln">  38</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">MetadataKey</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;evalCost&quot;</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">/// An eval that allocated this much is annotated even when it was quick: allocation volume is what an agent</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// comparing two versions of a function wants to see. FsiMcp 0.3.0 uses the same 100 MB.</span>
<a id="L43"></a><span class="ln">  43</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">HeavyAllocationBytes</span> <span class="hljs-symbol">=</span> <span class="hljs-number">100L</span> <span class="hljs-symbol">*</span> <span class="hljs-title">BytesPerKilobyte</span> <span class="hljs-symbol">*</span> <span class="hljs-title">BytesPerKilobyte</span>
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// The thresholds the product uses.</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">let</span> productThresholds <span class="hljs-symbol">:</span> <span class="hljs-title">CostThresholds</span> <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>      { <span class="hljs-title">Slow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.evalCostSlow
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-title">HeavyAllocation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HeavyAllocationBytes</span> }
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// A cost of nothing: what an eval that was not measured carries.</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">let</span> unmeasured <span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span> <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>      { <span class="hljs-title">Elapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-title">Allocated</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-title">Gen0</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-title">Gen1</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-title">Gen2</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> }
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// Two costs added: what a send of several statements cost altogether.</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-keyword">let</span> sum (a<span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span> <span class="hljs-symbol">=</span>
<a id="L61"></a><span class="ln">  61</span>      { <span class="hljs-title">Elapsed</span> <span class="hljs-symbol">=</span> a.<span class="hljs-title">Elapsed</span> <span class="hljs-symbol">+</span> b.<span class="hljs-title">Elapsed</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-title">Allocated</span> <span class="hljs-symbol">=</span> a.<span class="hljs-title">Allocated</span> <span class="hljs-symbol">+</span> b.<span class="hljs-title">Allocated</span>
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-title">Gen0</span> <span class="hljs-symbol">=</span> a.<span class="hljs-title">Gen0</span> <span class="hljs-symbol">+</span> b.<span class="hljs-title">Gen0</span>
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-title">Gen1</span> <span class="hljs-symbol">=</span> a.<span class="hljs-title">Gen1</span> <span class="hljs-symbol">+</span> b.<span class="hljs-title">Gen1</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-title">Gen2</span> <span class="hljs-symbol">=</span> a.<span class="hljs-title">Gen2</span> <span class="hljs-symbol">+</span> b.<span class="hljs-title">Gen2</span> }
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// The cost of an eval from the readings taken before and after it. A reading that went backwards (a counter that</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// restarted, a clock that was stepped) is a zero, never a negative figure.</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">let</span> measured (elapsed<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) (allocatedBefore<span class="hljs-symbol">:</span> int64, allocatedAfter<span class="hljs-symbol">:</span> int64) (gen0<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> int) (gen1<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> int) (gen2<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span> <span class="hljs-symbol">=</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">let</span> rise (before<span class="hljs-symbol">:</span> int64) (after<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (after <span class="hljs-symbol">-</span> before)
<a id="L71"></a><span class="ln">  71</span>      { <span class="hljs-title">Elapsed</span> <span class="hljs-symbol">=</span> max <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span> elapsed
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-title">Allocated</span> <span class="hljs-symbol">=</span> rise allocatedBefore allocatedAfter
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-title">Gen0</span> <span class="hljs-symbol">=</span> int (rise (int64 (fst gen0)) (int64 (snd gen0)))
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-title">Gen1</span> <span class="hljs-symbol">=</span> int (rise (int64 (fst gen1)) (int64 (snd gen1)))
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-title">Gen2</span> <span class="hljs-symbol">=</span> int (rise (int64 (fst gen2)) (int64 (snd gen2))) }
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// The counters of this process, read at one moment. The eval host and the in-process session read them before an eval and</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// after it, and `between` turns the two readings into a cost.</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">///</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// Bytes are the whole process&#39;s (`GC.GetTotalAllocatedBytes`), so an eval that starts its own tasks or threads is charged</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// for them. The thread-local counter misses those: 100 MB allocated by a `Parallel.For` read 2 KB there. The price is that a</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// background thread&#39;s allocation during the eval is counted too (12 MB of 72 MB in a measured string-builder loop).</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Readings</span> <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>      { <span class="hljs-title">Timestamp</span><span class="hljs-symbol">:</span> int64
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-title">Allocated</span><span class="hljs-symbol">:</span> int64
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-title">Gen0</span><span class="hljs-symbol">:</span> int
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-title">Gen1</span><span class="hljs-symbol">:</span> int
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-title">Gen2</span><span class="hljs-symbol">:</span> int }
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// Read the counters now.</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">let</span> take () <span class="hljs-symbol">:</span> <span class="hljs-title">Readings</span> <span class="hljs-symbol">=</span>
<a id="L92"></a><span class="ln">  92</span>      { <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">GetTimestamp</span>()
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-title">Allocated</span> <span class="hljs-symbol">=</span> <span class="hljs-title">GC</span>.<span class="hljs-title">GetTotalAllocatedBytes</span> <span class="hljs-literal">false</span>
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-title">Gen0</span> <span class="hljs-symbol">=</span> <span class="hljs-title">GC</span>.<span class="hljs-title">CollectionCount</span> <span class="hljs-number">0</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-title">Gen1</span> <span class="hljs-symbol">=</span> <span class="hljs-title">GC</span>.<span class="hljs-title">CollectionCount</span> <span class="hljs-number">1</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-title">Gen2</span> <span class="hljs-symbol">=</span> <span class="hljs-title">GC</span>.<span class="hljs-title">CollectionCount</span> <span class="hljs-number">2</span> }
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// What happened between two readings.</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">let</span> between (before<span class="hljs-symbol">:</span> <span class="hljs-title">Readings</span>) (after<span class="hljs-symbol">:</span> <span class="hljs-title">Readings</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span> <span class="hljs-symbol">=</span>
<a id="L100"></a><span class="ln"> 100</span>      measured
<a id="L101"></a><span class="ln"> 101</span>        (<span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">GetElapsedTime</span>(before.<span class="hljs-title">Timestamp</span>, after.<span class="hljs-title">Timestamp</span>))
<a id="L102"></a><span class="ln"> 102</span>        (before.<span class="hljs-title">Allocated</span>, after.<span class="hljs-title">Allocated</span>)
<a id="L103"></a><span class="ln"> 103</span>        (before.<span class="hljs-title">Gen0</span>, after.<span class="hljs-title">Gen0</span>)
<a id="L104"></a><span class="ln"> 104</span>        (before.<span class="hljs-title">Gen1</span>, after.<span class="hljs-title">Gen1</span>)
<a id="L105"></a><span class="ln"> 105</span>        (before.<span class="hljs-title">Gen2</span>, after.<span class="hljs-title">Gen2</span>)
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-comment">/// Whether this cost is past either threshold. At the threshold counts as past it.</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-keyword">let</span> isNotable (thresholds<span class="hljs-symbol">:</span> <span class="hljs-title">CostThresholds</span>) (cost<span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>      cost.<span class="hljs-title">Elapsed</span> <span class="hljs-symbol">&gt;=</span> thresholds.<span class="hljs-title">Slow</span> <span class="hljs-symbol">||</span> cost.<span class="hljs-title">Allocated</span> <span class="hljs-symbol">&gt;=</span> thresholds.<span class="hljs-title">HeavyAllocation</span>
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-keyword">let</span> inv <span class="hljs-symbol">=</span> <span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-comment">/// The units a byte count is written in.</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ByteUnit</span> <span class="hljs-symbol">=</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Bytes</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Kilobytes</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Megabytes</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gigabytes</span>
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// The unit&#39;s label in the line. The one place that spells it.</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-keyword">let</span> unitLabel (unit<span class="hljs-symbol">:</span> <span class="hljs-title">ByteUnit</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-keyword">match</span> unit <span class="hljs-keyword">with</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Bytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;B&quot;</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Kilobytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;KB&quot;</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Megabytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;MB&quot;</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gigabytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;GB&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-keyword">let</span> allUnits <span class="hljs-symbol">=</span>[ <span class="hljs-title">Bytes</span>; <span class="hljs-title">Kilobytes</span>; <span class="hljs-title">Megabytes</span>; <span class="hljs-title">Gigabytes</span> ]
<a id="L129"></a><span class="ln"> 129</span>  
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// How many bytes one of the unit is.</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-keyword">let</span> bytesIn (unit<span class="hljs-symbol">:</span> <span class="hljs-title">ByteUnit</span>) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-keyword">match</span> unit <span class="hljs-keyword">with</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Bytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1L</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Kilobytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BytesPerKilobyte</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Megabytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BytesPerKilobyte</span> <span class="hljs-symbol">*</span> <span class="hljs-title">BytesPerKilobyte</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Gigabytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BytesPerKilobyte</span> <span class="hljs-symbol">*</span> <span class="hljs-title">BytesPerKilobyte</span> <span class="hljs-symbol">*</span> <span class="hljs-title">BytesPerKilobyte</span>
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// The label read back: `None` for a word that is not a unit.</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">let</span> tryUnitOfLabel (label<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ByteUnit</span> option <span class="hljs-symbol">=</span> allUnits <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> u <span class="hljs-symbol">-&gt;</span> unitLabel u <span class="hljs-symbol">=</span> label)
<a id="L140"></a><span class="ln"> 140</span>  
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// The largest unit the count reaches one of, so the figure has one digit or more before the point.</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> unitFor (bytes<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> <span class="hljs-title">ByteUnit</span> <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>      allUnits <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> u <span class="hljs-symbol">-&gt;</span> bytes <span class="hljs-symbol">&gt;=</span> bytesIn u) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Bytes</span>
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// Bytes as a short figure: `812 B`, `4.2 KB`, `312.4 MB`, `1.5 GB`.</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-keyword">let</span> describeBytes (bytes<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> bytes
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-keyword">match</span> unitFor bytes <span class="hljs-keyword">with</span>
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Bytes</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Format</span>(inv, <span class="hljs-string">&quot;{0} {1}&quot;</span>, bytes, unitLabel <span class="hljs-title">Bytes</span>)
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-symbol">|</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Format</span>(inv, <span class="hljs-string">&quot;{0:F1} {1}&quot;</span>, float bytes <span class="hljs-symbol">/</span> float (bytesIn unit), unitLabel unit)
<a id="L151"></a><span class="ln"> 151</span>  
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// The one line: `[0.84 s &#183; 312.4 MB allocated &#183; GCs gen0 14 / gen1 3 / gen2 1]`. Nothing when the eval was under both thresholds.</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-keyword">let</span> line (thresholds<span class="hljs-symbol">:</span> <span class="hljs-title">CostThresholds</span>) (cost<span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-keyword">match</span> isNotable thresholds cost <span class="hljs-keyword">with</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-title">String</span>.<span class="hljs-title">Format</span>(
<a id="L158"></a><span class="ln"> 158</span>          inv,
<a id="L159"></a><span class="ln"> 159</span>          <span class="hljs-string">&quot;[{0:F2} s &#183; {1} allocated &#183; GCs gen0 {2} / gen1 {3} / gen2 {4}]&quot;</span>,
<a id="L160"></a><span class="ln"> 160</span>          cost.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalSeconds</span>,
<a id="L161"></a><span class="ln"> 161</span>          describeBytes cost.<span class="hljs-title">Allocated</span>,
<a id="L162"></a><span class="ln"> 162</span>          cost.<span class="hljs-title">Gen0</span>,
<a id="L163"></a><span class="ln"> 163</span>          cost.<span class="hljs-title">Gen1</span>,
<a id="L164"></a><span class="ln"> 164</span>          cost.<span class="hljs-title">Gen2</span>
<a id="L165"></a><span class="ln"> 165</span>        )
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Some</span>
<a id="L167"></a><span class="ln"> 167</span>  
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> linePattern <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>(
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-string">@&quot;^\[(?&lt;s&gt;\d+\.\d{2}) s &#183; (?&lt;n&gt;\d+(?:\.\d+)?) (?&lt;u&gt;[A-Z]+) allocated &#183; GCs gen0 (?&lt;g0&gt;\d+) / gen1 (?&lt;g1&gt;\d+) / gen2 (?&lt;g2&gt;\d+)\]$&quot;</span>,
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>
<a id="L172"></a><span class="ln"> 172</span>      )
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-comment">/// The figures a line carries, read back. Time is to the hundredth of a second and bytes to the precision the line</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// printed, so a line read and written again is the same line. The reader exists for the tests and for a client that wants the numbers.</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">let</span> tryParseLine (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span> option <span class="hljs-symbol">=</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-keyword">let</span> m <span class="hljs-symbol">=</span> linePattern.<span class="hljs-title">Match</span>(text.<span class="hljs-title">Trim</span>())
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-keyword">match</span> m.<span class="hljs-title">Success</span>, tryUnitOfLabel m.<span class="hljs-title">Groups</span>[<span class="hljs-string">&quot;u&quot;</span>].<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Some</span> unit <span class="hljs-symbol">-&gt;</span>
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-keyword">let</span> number <span class="hljs-symbol">=</span> <span class="hljs-title">Double</span>.<span class="hljs-title">Parse</span>(m.<span class="hljs-title">Groups</span>[<span class="hljs-string">&quot;n&quot;</span>].<span class="hljs-title">Value</span>, inv)
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-title">Some</span>
<a id="L182"></a><span class="ln"> 182</span>          <span class="hljs-comment">// Through ticks and a rounding: converting 0.57 with FromSeconds gives 5,699,999 ticks, a tick short of the 0.57 s the line printed.</span>
<a id="L183"></a><span class="ln"> 183</span>          { <span class="hljs-title">Elapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromTicks</span>(int64 (<span class="hljs-title">Math</span>.<span class="hljs-title">Round</span>(<span class="hljs-title">Double</span>.<span class="hljs-title">Parse</span>(m.<span class="hljs-title">Groups</span>[<span class="hljs-string">&quot;s&quot;</span>].<span class="hljs-title">Value</span>, inv) <span class="hljs-symbol">*</span> float <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">TicksPerSecond</span>)))
<a id="L184"></a><span class="ln"> 184</span>            <span class="hljs-title">Allocated</span> <span class="hljs-symbol">=</span> int64 (<span class="hljs-title">Math</span>.<span class="hljs-title">Round</span>(number <span class="hljs-symbol">*</span> float (bytesIn unit)))
<a id="L185"></a><span class="ln"> 185</span>            <span class="hljs-title">Gen0</span> <span class="hljs-symbol">=</span> int m.<span class="hljs-title">Groups</span>[<span class="hljs-string">&quot;g0&quot;</span>].<span class="hljs-title">Value</span>
<a id="L186"></a><span class="ln"> 186</span>            <span class="hljs-title">Gen1</span> <span class="hljs-symbol">=</span> int m.<span class="hljs-title">Groups</span>[<span class="hljs-string">&quot;g1&quot;</span>].<span class="hljs-title">Value</span>
<a id="L187"></a><span class="ln"> 187</span>            <span class="hljs-title">Gen2</span> <span class="hljs-symbol">=</span> int m.<span class="hljs-title">Groups</span>[<span class="hljs-string">&quot;g2&quot;</span>].<span class="hljs-title">Value</span> }
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L189"></a><span class="ln"> 189</span>  
</pre></body></html>