<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/TuiEvent.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/TuiEvent.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// The kind of output line in the REPL output area</span>
<a id="L6"></a><span class="ln">   6</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OutputKind</span> <span class="hljs-symbol">=</span>
<a id="L8"></a><span class="ln">   8</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>
<a id="L9"></a><span class="ln">   9</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Failure</span>
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Info</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">System</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// A single line of REPL output</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OutputLine</span> <span class="hljs-symbol">=</span> {
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-title">Kind</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutputKind</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-title">Text</span><span class="hljs-symbol">:</span> string
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-title">Timestamp</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> string
<a id="L19"></a><span class="ln">  19</span>  }
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// Fixed-capacity circular buffer for output lines.</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// O(1) add, cache-friendly iteration, zero GC pressure during steady state.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// Mutations and reads share one gate so every published buffer remains safe</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// after a reference is handed to readers outside the Elm writer.</span>
<a id="L25"></a><span class="ln">  25</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Sealed</span><span class="hljs-symbol">&gt;</span>]
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OutputRingBuffer</span>(capacity<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-keyword">let</span> items <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.zeroCreate<span class="hljs-symbol">&lt;</span><span class="hljs-title">OutputLine</span><span class="hljs-symbol">&gt;</span> capacity
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> obj ()
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> writeIdx <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> count <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> version <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> cachedRenderVersion <span class="hljs-symbol">=</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> cachedRenderContent <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Capacity</span> <span class="hljs-symbol">=</span> capacity
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> count)
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> count)
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> count <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>)
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// Monotonically increasing version — increments on every mutation.</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> version)
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// Add a single line. Overwrites oldest when full.</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Add</span>(line<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span>) <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L45"></a><span class="ln">  45</span>        items.[writeIdx] <span class="hljs-symbol">&lt;-</span> line
<a id="L46"></a><span class="ln">  46</span>        writeIdx <span class="hljs-symbol">&lt;-</span> (writeIdx <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) <span class="hljs-symbol">%</span> capacity
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&lt;</span> capacity <span class="hljs-keyword">with</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> count <span class="hljs-symbol">&lt;-</span> count <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L50"></a><span class="ln">  50</span>        version <span class="hljs-symbol">&lt;-</span> version <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// Add multiple lines in order. Overwrites oldest when full.</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-keyword">member</span> rb.<span class="hljs-title">AddRange</span>(lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> seq) <span class="hljs-symbol">=</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-keyword">for</span> line <span class="hljs-keyword">in</span> lines <span class="hljs-keyword">do</span> rb.<span class="hljs-title">Add</span>(line)
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// Clear all items.</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Clear</span>() <span class="hljs-symbol">=</span>
<a id="L58"></a><span class="ln">  58</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>        writeIdx <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0</span>
<a id="L60"></a><span class="ln">  60</span>        count <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0</span>
<a id="L61"></a><span class="ln">  61</span>        version <span class="hljs-symbol">&lt;-</span> version <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// Newest-first indexer: .[0] = most recently added (backward-compat with old list).</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">Item</span>(index<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-keyword">match</span> index <span class="hljs-symbol">&gt;=</span> count <span class="hljs-keyword">with</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">IndexOutOfRangeException</span>())
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>          <span class="hljs-keyword">let</span> i <span class="hljs-symbol">=</span> (writeIdx <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-</span> index <span class="hljs-symbol">+</span> capacity) <span class="hljs-symbol">%</span> capacity
<a id="L70"></a><span class="ln">  70</span>          items.[i])
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// Render filtered output directly into StringBuilder (oldest→newest).</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// Zero intermediate allocations — the hot path.</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">RenderFiltered</span>(sessionId<span class="hljs-symbol">:</span> string, sb<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>) <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&lt;</span> capacity <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> writeIdx
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> first <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">for</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">to</span> count <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> items.[(start <span class="hljs-symbol">+</span> i) <span class="hljs-symbol">%</span> capacity]
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> line.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">||</span> line.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-keyword">with</span>
<a id="L81"></a><span class="ln">  81</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L82"></a><span class="ln">  82</span>            <span class="hljs-keyword">match</span> first <span class="hljs-keyword">with</span>
<a id="L83"></a><span class="ln">  83</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> first <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L84"></a><span class="ln">  84</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(&#39;\n&#39;) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L85"></a><span class="ln">  85</span>            <span class="hljs-keyword">let</span> kindLabel <span class="hljs-symbol">=</span>
<a id="L86"></a><span class="ln">  86</span>              <span class="hljs-keyword">match</span> line.<span class="hljs-title">Kind</span> <span class="hljs-keyword">with</span>
<a id="L87"></a><span class="ln">  87</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Result</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;result&quot;</span>
<a id="L88"></a><span class="ln">  88</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;error&quot;</span>
<a id="L89"></a><span class="ln">  89</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;info&quot;</span>
<a id="L90"></a><span class="ln">  90</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;system&quot;</span>
<a id="L91"></a><span class="ln">  91</span>            sb.<span class="hljs-title">Append</span>(&#39;[&#39;).<span class="hljs-title">Append</span>(line.<span class="hljs-title">Timestamp</span>.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;HH:mm:ss&quot;</span>)).<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;] [&quot;</span>)
<a id="L92"></a><span class="ln">  92</span>              .<span class="hljs-title">Append</span>(kindLabel).<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;] &quot;</span>).<span class="hljs-title">Append</span>(line.<span class="hljs-title">Text</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L93"></a><span class="ln">  93</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// Render all output directly into StringBuilder (oldest→newest).</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-comment">/// No session filtering — use when buffer is already per-session.</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">RenderAll</span>(sb<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>) <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&lt;</span> capacity <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> writeIdx
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-keyword">for</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">to</span> count <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L101"></a><span class="ln"> 101</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> items.[(start <span class="hljs-symbol">+</span> i) <span class="hljs-symbol">%</span> capacity]
<a id="L102"></a><span class="ln"> 102</span>          <span class="hljs-keyword">match</span> i <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L103"></a><span class="ln"> 103</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(&#39;\n&#39;) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L104"></a><span class="ln"> 104</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-keyword">let</span> kindLabel <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>            <span class="hljs-keyword">match</span> line.<span class="hljs-title">Kind</span> <span class="hljs-keyword">with</span>
<a id="L107"></a><span class="ln"> 107</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Result</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;result&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;error&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;info&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;system&quot;</span>
<a id="L111"></a><span class="ln"> 111</span>          sb.<span class="hljs-title">Append</span>(&#39;[&#39;).<span class="hljs-title">Append</span>(line.<span class="hljs-title">Timestamp</span>.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;HH:mm:ss&quot;</span>)).<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;] [&quot;</span>)
<a id="L112"></a><span class="ln"> 112</span>            .<span class="hljs-title">Append</span>(kindLabel).<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;] &quot;</span>).<span class="hljs-title">Append</span>(line.<span class="hljs-title">Text</span>) <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">/// Cached render — returns cached string when buffer hasn&#39;t changed since last call.</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">RenderAllCached</span>() <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L117"></a><span class="ln"> 117</span>        <span class="hljs-keyword">match</span> version <span class="hljs-symbol">=</span> cachedRenderVersion <span class="hljs-keyword">with</span>
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> cachedRenderContent
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L120"></a><span class="ln"> 120</span>          <span class="hljs-keyword">let</span> sb <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>(count <span class="hljs-symbol">*</span> <span class="hljs-number">40</span>)
<a id="L121"></a><span class="ln"> 121</span>          this.<span class="hljs-title">RenderAll</span>(sb)
<a id="L122"></a><span class="ln"> 122</span>          <span class="hljs-keyword">let</span> s <span class="hljs-symbol">=</span> sb.<span class="hljs-title">ToString</span>()
<a id="L123"></a><span class="ln"> 123</span>          cachedRenderVersion <span class="hljs-symbol">&lt;-</span> version
<a id="L124"></a><span class="ln"> 124</span>          cachedRenderContent <span class="hljs-symbol">&lt;-</span> s
<a id="L125"></a><span class="ln"> 125</span>          s)
<a id="L126"></a><span class="ln"> 126</span>  
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-comment">/// Check if any line matches a predicate (newest-first search).</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Exists</span>(predicate<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> <span class="hljs-symbol">-&gt;</span> bool) <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> found <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> found <span class="hljs-symbol">&amp;&amp;</span> i <span class="hljs-symbol">&lt;</span> count <span class="hljs-keyword">do</span>
<a id="L133"></a><span class="ln"> 133</span>          <span class="hljs-keyword">let</span> idx <span class="hljs-symbol">=</span> (writeIdx <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-</span> i <span class="hljs-symbol">+</span> capacity) <span class="hljs-symbol">%</span> capacity
<a id="L134"></a><span class="ln"> 134</span>          <span class="hljs-keyword">match</span> predicate items.[idx] <span class="hljs-keyword">with</span>
<a id="L135"></a><span class="ln"> 135</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> found <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L136"></a><span class="ln"> 136</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L137"></a><span class="ln"> 137</span>          i <span class="hljs-symbol">&lt;-</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L138"></a><span class="ln"> 138</span>        found)
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">/// Filter to list (newest-first, for backward compat with old code).</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">FilterToList</span>(predicate<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> <span class="hljs-symbol">-&gt;</span> bool) <span class="hljs-symbol">=</span>
<a id="L142"></a><span class="ln"> 142</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L143"></a><span class="ln"> 143</span>        [ <span class="hljs-keyword">for</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">to</span> count <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L144"></a><span class="ln"> 144</span>            <span class="hljs-keyword">let</span> idx <span class="hljs-symbol">=</span> (writeIdx <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-</span> i <span class="hljs-symbol">+</span> capacity) <span class="hljs-symbol">%</span> capacity
<a id="L145"></a><span class="ln"> 145</span>            <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> items.[idx]
<a id="L146"></a><span class="ln"> 146</span>            <span class="hljs-keyword">match</span> predicate line <span class="hljs-keyword">with</span>
<a id="L147"></a><span class="ln"> 147</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> line
<a id="L148"></a><span class="ln"> 148</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> () ])
<a id="L149"></a><span class="ln"> 149</span>  
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// Create from list (list is newest-first, like old model convention).</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> ofList (lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list) <span class="hljs-symbol">=</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-keyword">let</span> rb <span class="hljs-symbol">=</span> <span class="hljs-title">OutputRingBuffer</span>(max (<span class="hljs-title">List</span>.length lines) <span class="hljs-number">500</span>)
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-keyword">for</span> line <span class="hljs-keyword">in</span> <span class="hljs-title">List</span>.rev lines <span class="hljs-keyword">do</span> rb.<span class="hljs-title">Add</span>(line)
<a id="L154"></a><span class="ln"> 154</span>      rb
<a id="L155"></a><span class="ln"> 155</span>  
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> empty <span class="hljs-keyword">with</span> get() <span class="hljs-symbol">=</span> <span class="hljs-title">OutputRingBuffer</span>(<span class="hljs-number">500</span>)
<a id="L157"></a><span class="ln"> 157</span>  
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">interface</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">IEnumerable</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">OutputLine</span><span class="hljs-symbol">&gt;</span> <span class="hljs-keyword">with</span>
<a id="L159"></a><span class="ln"> 159</span>      <span class="hljs-keyword">member</span> this.<span class="hljs-title">GetEnumerator</span>() <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>        (this.<span class="hljs-title">FilterToList</span> (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>) <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">IEnumerable</span><span class="hljs-symbol">&lt;</span>_<span class="hljs-symbol">&gt;</span>).<span class="hljs-title">GetEnumerator</span>()
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-keyword">interface</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">IEnumerable</span> <span class="hljs-keyword">with</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-keyword">member</span> this.<span class="hljs-title">GetEnumerator</span>() <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>        (this <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">IEnumerable</span><span class="hljs-symbol">&lt;</span>_<span class="hljs-symbol">&gt;</span>).<span class="hljs-title">GetEnumerator</span>() <span class="hljs-symbol">:&gt;</span> _
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-comment">/// Per-session output storage. Each session gets its own ring buffer.</span>
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-comment">/// Global lines (empty SessionId) broadcast to all existing session buffers.</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-comment">/// Pre-session globals are held in a staging buffer and merged into the first session.</span>
<a id="L169"></a><span class="ln"> 169</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Sealed</span><span class="hljs-symbol">&gt;</span>]
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionOutputStore</span>(bufferCapacity<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-keyword">let</span> buffers <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">OutputRingBuffer</span><span class="hljs-symbol">&gt;</span>()
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> obj ()
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-keyword">let</span> staging <span class="hljs-symbol">=</span> <span class="hljs-title">OutputRingBuffer</span>(bufferCapacity)
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> version <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">new</span>() <span class="hljs-symbol">=</span> <span class="hljs-title">SessionOutputStore</span>(<span class="hljs-number">500</span>)
<a id="L177"></a><span class="ln"> 177</span>  
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">GetOrCreate</span>(sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-keyword">match</span> buffers.<span class="hljs-title">TryGetValue</span> sessionId <span class="hljs-keyword">with</span>
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, buf <span class="hljs-symbol">-&gt;</span> buf
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>          <span class="hljs-keyword">let</span> buf <span class="hljs-symbol">=</span> <span class="hljs-title">OutputRingBuffer</span>(bufferCapacity)
<a id="L184"></a><span class="ln"> 184</span>          <span class="hljs-keyword">match</span> staging.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L185"></a><span class="ln"> 185</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L186"></a><span class="ln"> 186</span>            <span class="hljs-keyword">let</span> globals <span class="hljs-symbol">=</span> staging <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toArray <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.rev
<a id="L187"></a><span class="ln"> 187</span>            <span class="hljs-keyword">for</span> line <span class="hljs-keyword">in</span> globals <span class="hljs-keyword">do</span> buf.<span class="hljs-title">Add</span>(line)
<a id="L188"></a><span class="ln"> 188</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L189"></a><span class="ln"> 189</span>          buffers.[sessionId] <span class="hljs-symbol">&lt;-</span> buf
<a id="L190"></a><span class="ln"> 190</span>          buf)
<a id="L191"></a><span class="ln"> 191</span>  
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// Route a line to the correct session buffer. Global lines broadcast to all.</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">Add</span>(line<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span>) <span class="hljs-symbol">=</span>
<a id="L194"></a><span class="ln"> 194</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> line.<span class="hljs-title">SessionId</span> <span class="hljs-keyword">with</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L197"></a><span class="ln"> 197</span>          staging.<span class="hljs-title">Add</span>(line)
<a id="L198"></a><span class="ln"> 198</span>          <span class="hljs-keyword">for</span> kvp <span class="hljs-keyword">in</span> buffers <span class="hljs-keyword">do</span> kvp.<span class="hljs-title">Value</span>.<span class="hljs-title">Add</span>(line)
<a id="L199"></a><span class="ln"> 199</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-keyword">let</span> buf <span class="hljs-symbol">=</span> this.<span class="hljs-title">GetOrCreate</span>(line.<span class="hljs-title">SessionId</span>)
<a id="L201"></a><span class="ln"> 201</span>          buf.<span class="hljs-title">Add</span>(line)
<a id="L202"></a><span class="ln"> 202</span>        version <span class="hljs-symbol">&lt;-</span> version <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>)
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-comment">/// Add multiple lines, routing each to the correct session buffer.</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">AddRange</span>(lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> seq) <span class="hljs-symbol">=</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-keyword">for</span> line <span class="hljs-keyword">in</span> lines <span class="hljs-keyword">do</span> this.<span class="hljs-title">Add</span>(line)
<a id="L207"></a><span class="ln"> 207</span>  
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-comment">/// Get the buffer for a specific session. Returns empty for unknown sessions.</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">GetBuffer</span>(sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-keyword">match</span> buffers.<span class="hljs-title">TryGetValue</span>(sessionId) <span class="hljs-keyword">with</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, buf <span class="hljs-symbol">-&gt;</span> buf
<a id="L212"></a><span class="ln"> 212</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OutputRingBuffer</span>.empty
<a id="L213"></a><span class="ln"> 213</span>  
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">/// Get the buffer for the active session (resolves ActiveSession DU).</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">GetActiveBuffer</span>(active<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveSession</span>) <span class="hljs-symbol">=</span>
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-keyword">match</span> active <span class="hljs-keyword">with</span>
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> sid <span class="hljs-symbol">-&gt;</span> this.<span class="hljs-title">GetBuffer</span>(<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sid)
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span> <span class="hljs-symbol">-&gt;</span> staging
<a id="L219"></a><span class="ln"> 219</span>  
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// Clear a specific session&#39;s buffer.</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Clear</span>(sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L222"></a><span class="ln"> 222</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L223"></a><span class="ln"> 223</span>        <span class="hljs-keyword">match</span> buffers.<span class="hljs-title">TryGetValue</span> sessionId <span class="hljs-keyword">with</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, buf <span class="hljs-symbol">-&gt;</span>
<a id="L225"></a><span class="ln"> 225</span>          buf.<span class="hljs-title">Clear</span>()
<a id="L226"></a><span class="ln"> 226</span>          version <span class="hljs-symbol">&lt;-</span> version <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">/// Drop a session&#39;s ring buffer entirely (session stopped/purged) so the</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-comment">/// store does not retain memory per dead session (roast queue item 2).</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Remove</span>(sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> removed <span class="hljs-symbol">=</span> <span class="hljs-title">Unchecked</span>.defaultof<span class="hljs-symbol">&lt;</span><span class="hljs-title">OutputRingBuffer</span><span class="hljs-symbol">&gt;</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-keyword">if</span> buffers.<span class="hljs-title">TryRemove</span>(sessionId, <span class="hljs-symbol">&amp;</span>removed) <span class="hljs-keyword">then</span>
<a id="L235"></a><span class="ln"> 235</span>          version <span class="hljs-symbol">&lt;-</span> version <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>)
<a id="L236"></a><span class="ln"> 236</span>  
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-comment">/// Every session id this store currently holds a buffer for — the sweep</span>
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-comment">/// (`DaemonMode.sweepStaleSessionState`) reads this to find ids to</span>
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// `Remove` that no longer exist as a live session. A snapshot, not a</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-comment">/// live view: the caller filters it against its own current session set.</span>
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">LiveSessionIds</span> <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> buffers.<span class="hljs-title">Keys</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq)
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-comment">/// Clear all session buffers and staging.</span>
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">ClearAll</span>() <span class="hljs-symbol">=</span>
<a id="L245"></a><span class="ln"> 245</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L246"></a><span class="ln"> 246</span>        <span class="hljs-keyword">for</span> kvp <span class="hljs-keyword">in</span> buffers <span class="hljs-keyword">do</span> kvp.<span class="hljs-title">Value</span>.<span class="hljs-title">Clear</span>()
<a id="L247"></a><span class="ln"> 247</span>        staging.<span class="hljs-title">Clear</span>()
<a id="L248"></a><span class="ln"> 248</span>        version <span class="hljs-symbol">&lt;-</span> version <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>)
<a id="L249"></a><span class="ln"> 249</span>  
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">SessionCount</span> <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> buffers.<span class="hljs-title">Count</span>)
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-comment">/// Monotonic version for the entire output store. Any session mutation</span>
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// increments it so browser streams pinned to non-global sessions wake up.</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> version)
<a id="L255"></a><span class="ln"> 255</span>  
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-comment">/// True if the active session&#39;s buffer is empty.</span>
<a id="L257"></a><span class="ln"> 257</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">IsEmpty</span>(active<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveSession</span>) <span class="hljs-symbol">=</span> this.<span class="hljs-title">GetActiveBuffer</span>(active).<span class="hljs-title">IsEmpty</span>
<a id="L258"></a><span class="ln"> 258</span>  
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-comment">/// Count of lines in the active session&#39;s buffer.</span>
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">ActiveCount</span>(active<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveSession</span>) <span class="hljs-symbol">=</span> this.<span class="hljs-title">GetActiveBuffer</span>(active).<span class="hljs-title">Count</span>
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-comment">/// Monotonic version of the active session&#39;s buffer (changes on every Add/Clear).</span>
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">ActiveVersion</span>(active<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveSession</span>) <span class="hljs-symbol">=</span> this.<span class="hljs-title">GetActiveBuffer</span>(active).<span class="hljs-title">Version</span>
<a id="L264"></a><span class="ln"> 264</span>  
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-comment">/// Create from list of lines (newest-first convention). Routes each to its session.</span>
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> ofLines (lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list) <span class="hljs-symbol">=</span>
<a id="L267"></a><span class="ln"> 267</span>      <span class="hljs-keyword">let</span> store <span class="hljs-symbol">=</span> <span class="hljs-title">SessionOutputStore</span>(<span class="hljs-number">500</span>)
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-keyword">for</span> line <span class="hljs-keyword">in</span> <span class="hljs-title">List</span>.rev lines <span class="hljs-keyword">do</span> store.<span class="hljs-title">Add</span>(line)
<a id="L269"></a><span class="ln"> 269</span>      store
<a id="L270"></a><span class="ln"> 270</span>  
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> empty <span class="hljs-keyword">with</span> get() <span class="hljs-symbol">=</span> <span class="hljs-title">SessionOutputStore</span>(<span class="hljs-number">500</span>)
<a id="L272"></a><span class="ln"> 272</span>  
<a id="L273"></a><span class="ln"> 273</span>  <span class="hljs-comment">/// File change actions for the event system</span>
<a id="L274"></a><span class="ln"> 274</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L275"></a><span class="ln"> 275</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileWatchAction</span> <span class="hljs-symbol">=</span>
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Changed</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Created</span>
<a id="L278"></a><span class="ln"> 278</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Deleted</span>
<a id="L279"></a><span class="ln"> 279</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Renamed</span>
<a id="L280"></a><span class="ln"> 280</span>  
<a id="L281"></a><span class="ln"> 281</span>  <span class="hljs-comment">/// Events that flow through the Elm loop, driving all UI updates for the</span>
<a id="L282"></a><span class="ln"> 282</span>  <span class="hljs-comment">/// deprecated TUI frontend. Named `TuiEvent` (not `SageFsEvent`) because</span>
<a id="L283"></a><span class="ln"> 283</span>  <span class="hljs-comment">/// `SageFs.Features.Events.SageFsEvent` (Core) is the canonical F# domain</span>
<a id="L284"></a><span class="ln"> 284</span>  <span class="hljs-comment">/// event vocabulary — two distinct types sharing one name was a roast-5 &#167;1</span>
<a id="L285"></a><span class="ln"> 285</span>  <span class="hljs-comment">/// finding (SageFs.Core/Features/Events.fs:37 vs the pre-rename name here).</span>
<a id="L286"></a><span class="ln"> 286</span>  <span class="hljs-comment">/// Every state change in the deprecated TUI is expressed as one of these events.</span>
<a id="L287"></a><span class="ln"> 287</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L288"></a><span class="ln"> 288</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TuiEvent</span> <span class="hljs-symbol">=</span>
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-comment">// ── Eval lifecycle ──</span>
<a id="L290"></a><span class="ln"> 290</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EvalStarted</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> code<span class="hljs-symbol">:</span> string
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EvalCompleted</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> output<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> list
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EvalFailed</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> error<span class="hljs-symbol">:</span> string
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EvalCancelled</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OutputEmitted</span> <span class="hljs-keyword">of</span> <span class="hljs-title">OutputLine</span>
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-comment">// ── Session lifecycle ──</span>
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCreated</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SessionSnapshot</span>
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionsRefreshed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SessionSnapshot</span> list
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatusChanged</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> status<span class="hljs-symbol">:</span> <span class="hljs-title">SessionDisplayStatus</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionSwitched</span> <span class="hljs-keyword">of</span> fromId<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> toId<span class="hljs-symbol">:</span> string
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStopped</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStale</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> inactiveDuration<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-comment">// ── File watcher ──</span>
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FileChanged</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> action<span class="hljs-symbol">:</span> <span class="hljs-title">FileWatchAction</span>
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FileReloaded</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> duration<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>
<a id="L305"></a><span class="ln"> 305</span>    <span class="hljs-comment">// ── Editor state ──</span>
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CompletionReady</span> <span class="hljs-keyword">of</span> items<span class="hljs-symbol">:</span> <span class="hljs-title">CompletionItem</span> list
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DiagnosticsUpdated</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> list
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-comment">// ── Warmup ──</span>
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WarmupProgress</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">*</span> step<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> total<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> assemblyName<span class="hljs-symbol">:</span> string
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WarmupCompleted</span> <span class="hljs-keyword">of</span> duration<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> failures<span class="hljs-symbol">:</span> string list
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WarmupContextUpdated</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SessionContext</span>
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">// ── Live testing ──</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestLocationsDetected</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> locations<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SourceTestLocation</span> array <span class="hljs-symbol">*</span> cases<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SourceCase</span> array
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestsDiscovered</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> tests<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> array
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// Merges a fresh live-merged discovery report (Brief 3&#39;s</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-comment">/// `TestDiscoveryMerge.merge` — compiled ∪ FSI-eval&#39;d, dynamic wins by</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-comment">/// `TestId`) into `sessionId`&#39;s cycle state EXACTLY as `TestsDiscovered`</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-comment">/// does (source mapping, `DiscoveryGeneration` bump, zero-test</span>
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-comment">/// completion), but WITHOUT `TestsDiscovered`&#39;s one-time-activation</span>
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-comment">/// side effect of auto-running every discovered test. The</span>
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-comment">/// eval-then-affected loop (live-testing-asyoutype-plan.md &#167;2/Brief 4)</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-comment">/// already knows exactly which tests to re-run (the coverage/graph-</span>
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-comment">/// selected set `decideAfterTypeCheck` chose before the eval) and</span>
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-comment">/// dispatches `RunTestsRequested` for that set separately — merging</span>
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-comment">/// discovery must never ALSO re-run the whole suite on every keystroke.</span>
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveDiscoveryMerged</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> tests<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> array
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestDiscoveryFailed</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string
<a id="L328"></a><span class="ln"> 328</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestRunStarted</span> <span class="hljs-keyword">of</span> testIds<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span> array <span class="hljs-symbol">*</span> sessionId<span class="hljs-symbol">:</span> string option
<a id="L329"></a><span class="ln"> 329</span>    <span class="hljs-comment">/// The worker started an explicitly requested run whose generation was</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-comment">/// allocated when it was requested (`RequestedRuns.request`). Unlike</span>
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">/// `TestRunStarted`, this does NOT bump a new generation: the run keeps the</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-comment">/// identity its requester is waiting on.</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestRunStartedAt</span> <span class="hljs-keyword">of</span> testIds<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span> array <span class="hljs-symbol">*</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> generation<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunGeneration</span>
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestResultsBatch</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> results<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestRunCompleted</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string option
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-comment">/// A test the editor debugged finished with a verdict. It lands on the row without a normal run (`DebugRunRecord`).</span>
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugRunFinished</span> <span class="hljs-keyword">of</span> record<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DebugRunRecord</span>
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-comment">/// The session evaluated `content` (a buffer) and is about to run `testIds` against what it</span>
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">/// evaluated. Results that arrive until the run completes ran against evaluated code, not a build.</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EvaluatedRunBegan</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> content<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">AnalysisIdentity</span> <span class="hljs-symbol">*</span> testIds<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span> array
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-comment">/// A step of the confirmation of an evaluated run against a real build (see `BuildConfirmation`).</span>
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildConfirmation</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> event<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEvent</span>
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-comment">/// Pause or resume automatic test runs for a session (`None`: the one live testing is on for).</span>
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LivePauseChanged</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> pause<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LivePause</span>
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-comment">/// Set which tests automatic runs may touch for a session.</span>
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveScopeChanged</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestScope</span>
<a id="L347"></a><span class="ln"> 347</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingEnabled</span>
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingDisabled</span>
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AffectedTestsComputed</span> <span class="hljs-keyword">of</span> testIds<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span> array <span class="hljs-symbol">*</span> changedSymbolNames<span class="hljs-symbol">:</span> string list
<a id="L350"></a><span class="ln"> 350</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageUpdated</span> <span class="hljs-keyword">of</span> coverage<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageState</span>
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CoverageBitmapCollected</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> testIds<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span> array <span class="hljs-symbol">*</span> bitmap<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageBitmap</span>
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunPolicyChanged</span> <span class="hljs-keyword">of</span> category<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCategory</span> <span class="hljs-symbol">*</span> policy<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ProvidersDetected</span> <span class="hljs-keyword">of</span> providers<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ProviderDescription</span> list
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestCycleTimingRecorded</span> <span class="hljs-keyword">of</span> timing<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleTiming</span>
<a id="L355"></a><span class="ln"> 355</span>    <span class="hljs-comment">/// An explicit run. `requestId`, when given, lets the requester find ITS run</span>
<a id="L356"></a><span class="ln"> 356</span>    <span class="hljs-comment">/// (generation + status) in `LiveTestState.RunRequests` afterwards.</span>
<a id="L357"></a><span class="ln"> 357</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunTestsRequested</span> <span class="hljs-keyword">of</span> targetSession<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> tests<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> array <span class="hljs-symbol">*</span> requestId<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunRequestId</span> option
<a id="L358"></a><span class="ln"> 358</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AssemblyLoadFailed</span> <span class="hljs-keyword">of</span> errors<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">AssemblyLoadError</span> list
<a id="L359"></a><span class="ln"> 359</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">InstrumentationMapsReady</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> maps<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">InstrumentationMap</span> array
<a id="L360"></a><span class="ln"> 360</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestSourceLocations</span> <span class="hljs-keyword">of</span> locations<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestSourceLocation</span> list
<a id="L361"></a><span class="ln"> 361</span>  
<a id="L362"></a><span class="ln"> 362</span>  <span class="hljs-comment">/// The complete view state for any SageFs frontend.</span>
<a id="L363"></a><span class="ln"> 363</span>  <span class="hljs-comment">/// Pure data — renderers read this to produce UI.</span>
<a id="L364"></a><span class="ln"> 364</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SageFsView</span> <span class="hljs-symbol">=</span> {
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-title">Buffer</span><span class="hljs-symbol">:</span> <span class="hljs-title">ValidatedBuffer</span>
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-title">CompletionMenu</span><span class="hljs-symbol">:</span> <span class="hljs-title">CompletionMenu</span> option
<a id="L367"></a><span class="ln"> 367</span>    <span class="hljs-title">ActiveSession</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionSnapshot</span>
<a id="L368"></a><span class="ln"> 368</span>    <span class="hljs-title">RecentOutput</span><span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list
<a id="L369"></a><span class="ln"> 369</span>    <span class="hljs-title">Diagnostics</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> list
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-title">WatchStatus</span><span class="hljs-symbol">:</span> <span class="hljs-title">WatchStatus</span> option
<a id="L371"></a><span class="ln"> 371</span>  }
<a id="L372"></a><span class="ln"> 372</span>  
<a id="L373"></a><span class="ln"> 373</span>  <span class="hljs-comment">/// How many evals have finished in each session: completed, failed or</span>
<a id="L374"></a><span class="ln"> 374</span>  <span class="hljs-comment">/// cancelled, keyed by session id. It only goes up, and clearing the output</span>
<a id="L375"></a><span class="ln"> 375</span>  <span class="hljs-comment">/// doesn&#39;t touch it. The dashboard renders a session&#39;s count into the output</span>
<a id="L376"></a><span class="ln"> 376</span>  <span class="hljs-comment">/// panel, and the &quot;N new evals&quot; pill is that count minus the one you saw</span>
<a id="L377"></a><span class="ln"> 377</span>  <span class="hljs-comment">/// when you scrolled away. Private, so nothing can lower a count.</span>
<a id="L378"></a><span class="ln"> 378</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EvalTally</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">EvalTally</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, int<span class="hljs-symbol">&gt;</span>
<a id="L379"></a><span class="ln"> 379</span>  
<a id="L380"></a><span class="ln"> 380</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EvalTally</span> <span class="hljs-symbol">=</span>
<a id="L381"></a><span class="ln"> 381</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> <span class="hljs-title">EvalTally</span> <span class="hljs-title">Map</span>.empty
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-comment">/// One more finished eval in this session. An event with no session (a</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-comment">/// daemon-wide failure like a failed create) isn&#39;t anybody&#39;s eval.</span>
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-keyword">let</span> record (sessionId<span class="hljs-symbol">:</span> string) (<span class="hljs-title">EvalTally</span> counts <span class="hljs-keyword">as</span> tally) <span class="hljs-symbol">=</span>
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> sessionId <span class="hljs-keyword">with</span>
<a id="L387"></a><span class="ln"> 387</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> tally
<a id="L388"></a><span class="ln"> 388</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L389"></a><span class="ln"> 389</span>        <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> counts <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sessionId <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L390"></a><span class="ln"> 390</span>        <span class="hljs-title">EvalTally</span> (counts <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sessionId (n <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>))
<a id="L391"></a><span class="ln"> 391</span>  
<a id="L392"></a><span class="ln"> 392</span>    <span class="hljs-comment">/// How many evals have finished in this session so far.</span>
<a id="L393"></a><span class="ln"> 393</span>    <span class="hljs-keyword">let</span> count (sessionId<span class="hljs-symbol">:</span> string) (<span class="hljs-title">EvalTally</span> counts) <span class="hljs-symbol">=</span>
<a id="L394"></a><span class="ln"> 394</span>      counts <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sessionId <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L395"></a><span class="ln"> 395</span>  
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-comment">/// Every session that has finished at least one eval, with its count.</span>
<a id="L397"></a><span class="ln"> 397</span>    <span class="hljs-keyword">let</span> toList (<span class="hljs-title">EvalTally</span> counts) <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.toList counts
<a id="L398"></a><span class="ln"> 398</span>  
</pre></body></html>