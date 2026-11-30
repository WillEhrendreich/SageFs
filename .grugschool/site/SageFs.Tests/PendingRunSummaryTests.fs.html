<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/PendingRunSummaryTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/PendingRunSummaryTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// ## PendingRunSummary Tests</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// PendingRunSummary is the O(1) running aggregate that replaced the unbounded</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// `TestRunResult array list` live-test accumulator (the one that grew until the</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// daemon reached ~16 GB when a run&#39;s completion event never fired). These tests</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// prove it produces the exact same run-complete summary the old array-based</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// `summaryLine` did — computed from constant-size counts, retaining zero result</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// payloads — and that its only variable-length field (distinct never-reported</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// reasons) is capped so memory stays bounded no matter what streams in.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PendingRunSummaryTests</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> ts (ms<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span> ms
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> mkResult (name<span class="hljs-symbol">:</span> string) (result<span class="hljs-symbol">:</span> <span class="hljs-title">TestResult</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TestRunResult</span> <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>    { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span>.create name <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">TestName</span> <span class="hljs-symbol">=</span> name
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-title">Result</span> <span class="hljs-symbol">=</span> result
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-title">Output</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span> }
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> passed name ms <span class="hljs-symbol">=</span> mkResult name (<span class="hljs-title">TestResult</span>.<span class="hljs-title">Passed</span>(ts ms))
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> failed name ms <span class="hljs-symbol">=</span> mkResult name (<span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span>(<span class="hljs-title">TestFailure</span>.<span class="hljs-title">AssertionFailed</span> <span class="hljs-string">&quot;boom&quot;</span>, ts ms))
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> skipped name <span class="hljs-symbol">=</span> mkResult name (<span class="hljs-title">TestResult</span>.<span class="hljs-title">Skipped</span> <span class="hljs-string">&quot;quarantined&quot;</span>)
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> noResult name reason <span class="hljs-symbol">=</span> mkResult name (<span class="hljs-title">TestResult</span>.<span class="hljs-title">NoResult</span> reason)
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>    testList <span class="hljs-string">&quot;PendingRunSummary&quot;</span> [
<a id="L35"></a><span class="ln">  35</span>      testCase <span class="hljs-string">&quot;empty has zero counts and a clean summary line&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L36"></a><span class="ln">  36</span>        <span class="hljs-keyword">let</span> agg <span class="hljs-symbol">=</span> <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L37"></a><span class="ln">  37</span>        agg <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.count <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;empty count is zero&quot;</span> <span class="hljs-number">0</span>
<a id="L38"></a><span class="ln">  38</span>        (<span class="hljs-title">PendingRunSummary</span>.toOutputLine agg).<span class="hljs-title">Text</span>.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;0 passed, 0 failed, 0 skipped&quot;</span>
<a id="L39"></a><span class="ln">  39</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;empty summary shows all-zero counts&quot;</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>      testCase <span class="hljs-string">&quot;addBatch accumulates passed/failed/skipped counts and duration&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-keyword">let</span> agg <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>          <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L44"></a><span class="ln">  44</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatch [<span class="hljs-symbol">|</span> passed <span class="hljs-string">&quot;a&quot;</span> <span class="hljs-number">10.0</span>; failed <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-number">5.0</span>; skipped <span class="hljs-string">&quot;c&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L45"></a><span class="ln">  45</span>        agg.<span class="hljs-title">Passed</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;one passed&quot;</span> <span class="hljs-number">1</span>
<a id="L46"></a><span class="ln">  46</span>        agg.<span class="hljs-title">Failed</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;one failed&quot;</span> <span class="hljs-number">1</span>
<a id="L47"></a><span class="ln">  47</span>        agg.<span class="hljs-title">Skipped</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;one skipped&quot;</span> <span class="hljs-number">1</span>
<a id="L48"></a><span class="ln">  48</span>        agg.<span class="hljs-title">Total</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;three total&quot;</span> <span class="hljs-number">3</span>
<a id="L49"></a><span class="ln">  49</span>        agg.<span class="hljs-title">TotalDurationMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;duration sums passed + failed&quot;</span> <span class="hljs-number">15.0</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>      testCase <span class="hljs-string">&quot;a failed run renders an Error line with exact counts across batches&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>          <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L54"></a><span class="ln">  54</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatches [ [<span class="hljs-symbol">|</span> passed <span class="hljs-string">&quot;a&quot;</span> <span class="hljs-number">10.0</span>; failed <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-number">5.0</span> <span class="hljs-symbol">|</span>]; [<span class="hljs-symbol">|</span> skipped <span class="hljs-string">&quot;c&quot;</span> <span class="hljs-symbol">|</span>] ]
<a id="L55"></a><span class="ln">  55</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.toOutputLine
<a id="L56"></a><span class="ln">  56</span>        line.<span class="hljs-title">Kind</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a failed run is surfaced as an error&quot;</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L57"></a><span class="ln">  57</span>        line.<span class="hljs-title">Text</span>
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;summary reflects every batch&quot;</span>
<a id="L59"></a><span class="ln">  59</span>             (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">SageFs</span>.<span class="hljs-title">Glyphs</span>.<span class="hljs-title">Glyph</span>.<span class="hljs-title">Test</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Test run complete: 1 passed, 1 failed, 1 skipped (15ms)&quot;</span>)
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>      testCase <span class="hljs-string">&quot;an all-pass run renders an Info line&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>          <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L64"></a><span class="ln">  64</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatch [<span class="hljs-symbol">|</span> passed <span class="hljs-string">&quot;a&quot;</span> <span class="hljs-number">1.0</span>; passed <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-number">2.0</span> <span class="hljs-symbol">|</span>]
<a id="L65"></a><span class="ln">  65</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.toOutputLine
<a id="L66"></a><span class="ln">  66</span>        line.<span class="hljs-title">Kind</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;an all-pass run is informational&quot;</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>      testCase <span class="hljs-string">&quot;never-reported results add the incomplete suffix and flip to Error&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span>
<a id="L70"></a><span class="ln">  70</span>          <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L71"></a><span class="ln">  71</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatch [<span class="hljs-symbol">|</span> passed <span class="hljs-string">&quot;a&quot;</span> <span class="hljs-number">1.0</span>; noResult <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-title">NoResultReason</span>.<span class="hljs-title">StreamEnded</span> <span class="hljs-symbol">|</span>]
<a id="L72"></a><span class="ln">  72</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.toOutputLine
<a id="L73"></a><span class="ln">  73</span>        line.<span class="hljs-title">Kind</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a never-reported result flips the run to error&quot;</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L74"></a><span class="ln">  74</span>        line.<span class="hljs-title">Text</span>.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;1 of 2 never reported&quot;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;summary names how many of how many never reported&quot;</span>
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>      testCase <span class="hljs-string">&quot;empty batches are skipped, matching the old buffer&#39;s filter&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">let</span> agg <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatches [ [<span class="hljs-symbol">||</span>]; [<span class="hljs-symbol">|</span> passed <span class="hljs-string">&quot;a&quot;</span> <span class="hljs-number">1.0</span> <span class="hljs-symbol">|</span>]; [<span class="hljs-symbol">||</span>] ]
<a id="L81"></a><span class="ln">  81</span>        agg.<span class="hljs-title">Total</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;empty batches contribute nothing&quot;</span> <span class="hljs-number">1</span>
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>      testProperty <span class="hljs-string">&quot;count equals the number of results folded, independent of how they were batched&quot;</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> (raw<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">-&gt;</span>
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> (abs raw) <span class="hljs-symbol">%</span> <span class="hljs-number">5000</span>
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-keyword">let</span> all <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.init n (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> passed (sprintf <span class="hljs-string">&quot;t%d&quot;</span> i) <span class="hljs-number">1.0</span>)
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-comment">// Splitting the same results into many small batches must not change the aggregate.</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-keyword">let</span> batches <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.chunkBySize <span class="hljs-number">7</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L89"></a><span class="ln">  89</span>        <span class="hljs-keyword">let</span> agg <span class="hljs-symbol">=</span> <span class="hljs-title">PendingRunSummary</span>.empty <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatches batches
<a id="L90"></a><span class="ln">  90</span>        agg.<span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> n <span class="hljs-symbol">&amp;&amp;</span> agg.<span class="hljs-title">Total</span> <span class="hljs-symbol">=</span> n <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">PendingRunSummary</span>.count agg <span class="hljs-symbol">=</span> n
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>      testCase <span class="hljs-string">&quot;distinct never-reported reasons are capped so they cannot grow unbounded&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-comment">// 1000 DISTINCT TransportFailed messages: the COUNT must be exact, but the</span>
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-comment">// retained distinct-reason list must stay bounded (this is the memory guard).</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">let</span> batch <span class="hljs-symbol">=</span>
<a id="L96"></a><span class="ln">  96</span>          <span class="hljs-title">Array</span>.init <span class="hljs-number">1000</span> (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span>
<a id="L97"></a><span class="ln">  97</span>            noResult (sprintf <span class="hljs-string">&quot;t%d&quot;</span> i) (<span class="hljs-title">NoResultReason</span>.<span class="hljs-title">TransportFailed</span>(sprintf <span class="hljs-string">&quot;err-%d&quot;</span> i)))
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-keyword">let</span> agg <span class="hljs-symbol">=</span> <span class="hljs-title">PendingRunSummary</span>.empty <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.addBatch batch
<a id="L99"></a><span class="ln">  99</span>        agg.<span class="hljs-title">NeverReportedCount</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;every never-reported result is counted&quot;</span> <span class="hljs-number">1000</span>
<a id="L100"></a><span class="ln"> 100</span>        (<span class="hljs-title">List</span>.length agg.<span class="hljs-title">NeverReportedReasons</span> <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">16</span>)
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;retained distinct reasons are capped (bounded memory)&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>    ]
<a id="L103"></a><span class="ln"> 103</span>  
</pre></body></html>