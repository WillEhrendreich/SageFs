<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/SageFsApp.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/SageFsApp.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WarmUp</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// Converts TestRunResult[] into OutputLine list for the session output pane.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// Shows per-test name, pass/fail status, duration, and failure messages.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestOutputFormatter</span> <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-keyword">let</span> formatDuration (ts<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">=</span>
<a id="L13"></a><span class="ln">  13</span>      <span class="hljs-keyword">match</span> ts.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">1000.0</span> <span class="hljs-keyword">with</span>
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%dms&quot;</span> (int ts.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.1fs&quot;</span> ts.<span class="hljs-title">TotalSeconds</span>
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> resultLine (r<span class="hljs-symbol">:</span> <span class="hljs-title">TestRunResult</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-keyword">match</span> r.<span class="hljs-title">Result</span> <span class="hljs-keyword">with</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Passed</span> duration <span class="hljs-symbol">-&gt;</span>
<a id="L21"></a><span class="ln">  21</span>        { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L22"></a><span class="ln">  22</span>          <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;  %s %s (%s)&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Pass</span>) r.<span class="hljs-title">TestName</span> (formatDuration duration)
<a id="L23"></a><span class="ln">  23</span>          <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (failure, duration) <span class="hljs-symbol">-&gt;</span>
<a id="L25"></a><span class="ln">  25</span>        <span class="hljs-keyword">let</span> failMsg <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>          <span class="hljs-keyword">match</span> failure <span class="hljs-keyword">with</span>
<a id="L27"></a><span class="ln">  27</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">AssertionFailed</span> msg <span class="hljs-symbol">-&gt;</span> msg
<a id="L28"></a><span class="ln">  28</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">ExceptionThrown</span> (msg, _) <span class="hljs-symbol">-&gt;</span> msg
<a id="L29"></a><span class="ln">  29</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">TimedOut</span> after <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Timed out after %s&quot;</span> (formatDuration after)
<a id="L30"></a><span class="ln">  30</span>        { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L31"></a><span class="ln">  31</span>          <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;  %s %s (%s)\n     %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>) r.<span class="hljs-title">TestName</span> (formatDuration duration) failMsg
<a id="L32"></a><span class="ln">  32</span>          <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Skipped</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L34"></a><span class="ln">  34</span>        { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span>
<a id="L35"></a><span class="ln">  35</span>          <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;  %s %s — %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Skip</span>) r.<span class="hljs-title">TestName</span> reason
<a id="L36"></a><span class="ln">  36</span>          <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span> <span class="hljs-symbol">-&gt;</span>
<a id="L38"></a><span class="ln">  38</span>        { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span>
<a id="L39"></a><span class="ln">  39</span>          <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;  ⊘ %s (not run)&quot;</span> r.<span class="hljs-title">TestName</span>
<a id="L40"></a><span class="ln">  40</span>          <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NoResult</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>        { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span>
<a id="L43"></a><span class="ln">  43</span>          <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;  %s %s — never reported: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">NotRun</span>) r.<span class="hljs-title">TestName</span> (<span class="hljs-title">NoResultReason</span>.describe reason)
<a id="L44"></a><span class="ln">  44</span>          <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> resultLines (r<span class="hljs-symbol">:</span> <span class="hljs-title">TestRunResult</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">let</span> main <span class="hljs-symbol">=</span> resultLine r
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">match</span> r.<span class="hljs-title">Output</span> <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> output <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> output) <span class="hljs-symbol">-&gt;</span>
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-keyword">let</span> outputLine <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>          { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span>
<a id="L53"></a><span class="ln">  53</span>            <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;     │ %s&quot;</span> (output.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\n&quot;</span>, <span class="hljs-string">&quot;\n     │ &quot;</span>))
<a id="L54"></a><span class="ln">  54</span>            <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L55"></a><span class="ln">  55</span>        [main; outputLine]
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> [main]
<a id="L57"></a><span class="ln">  57</span>  
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-keyword">let</span> toOutputLines (results<span class="hljs-symbol">:</span> <span class="hljs-title">TestRunResult</span> array) <span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>      results <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect resultLines
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// Running aggregate of a live-test run&#39;s outcomes. Its ONLY consumer is the</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// run-complete summary line, so it keeps O(1) counts instead of retaining every</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// TestRunResult (each carrying a potentially large Output string). Memory use is</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// therefore constant regardless of how many results stream in OR whether the</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// run&#39;s completion event ever fires — the old `TestRunResult array list` grew</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// without bound whenever completion never drained it (the live-testing</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">/// discovery-completion gap), which is how the daemon reached ~16 GB. The</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// authoritative per-test results already live in LiveTesting.TestState (keyed by</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// TestId, bounded by test count); this aggregate never needed to double-store</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// them — it only ever counted them.</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span> {
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-title">Passed</span><span class="hljs-symbol">:</span> int
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-title">Failed</span><span class="hljs-symbol">:</span> int
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-title">Skipped</span><span class="hljs-symbol">:</span> int
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">/// Total results observed this run — the &quot;N of M never reported&quot; denominator.</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-title">Total</span><span class="hljs-symbol">:</span> int
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-title">TotalDurationMs</span><span class="hljs-symbol">:</span> float
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// Count of results that ended without reporting (NoResult).</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-title">NeverReportedCount</span><span class="hljs-symbol">:</span> int
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// Distinct never-reported reasons for the summary text, capped so a run that</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// produces many distinct TransportFailed messages cannot grow this unbounded.</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-title">NeverReportedReasons</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">NoResultReason</span> list
<a id="L84"></a><span class="ln">  84</span>  }
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// Max distinct never-reported reasons retained for the summary display.</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> maxReasons <span class="hljs-symbol">=</span> <span class="hljs-number">16</span>
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span>
<a id="L91"></a><span class="ln">  91</span>      { <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Skipped</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Total</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-title">TotalDurationMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.notRun.<span class="hljs-title">TotalMilliseconds</span>; <span class="hljs-title">NeverReportedCount</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">NeverReportedReasons</span> <span class="hljs-symbol">=</span> [] }
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> addResult (agg<span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span>) (r<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-keyword">let</span> agg <span class="hljs-symbol">=</span> { agg <span class="hljs-keyword">with</span> <span class="hljs-title">Total</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">Total</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> }
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-keyword">match</span> r.<span class="hljs-title">Result</span> <span class="hljs-keyword">with</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestResult</span>.<span class="hljs-title">Passed</span> d <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>        { agg <span class="hljs-keyword">with</span> <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">Passed</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>; <span class="hljs-title">TotalDurationMs</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">TotalDurationMs</span> <span class="hljs-symbol">+</span> d.<span class="hljs-title">TotalMilliseconds</span> }
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (_, d) <span class="hljs-symbol">-&gt;</span>
<a id="L100"></a><span class="ln"> 100</span>        { agg <span class="hljs-keyword">with</span> <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">Failed</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>; <span class="hljs-title">TotalDurationMs</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">TotalDurationMs</span> <span class="hljs-symbol">+</span> d.<span class="hljs-title">TotalMilliseconds</span> }
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestResult</span>.<span class="hljs-title">Skipped</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L102"></a><span class="ln"> 102</span>        { agg <span class="hljs-keyword">with</span> <span class="hljs-title">Skipped</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">Skipped</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> }
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestResult</span>.<span class="hljs-title">NoResult</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-keyword">let</span> reasons <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.contains reason agg.<span class="hljs-title">NeverReportedReasons</span>
<a id="L106"></a><span class="ln"> 106</span>                <span class="hljs-symbol">||</span> <span class="hljs-title">List</span>.length agg.<span class="hljs-title">NeverReportedReasons</span> <span class="hljs-symbol">&gt;=</span> maxReasons <span class="hljs-keyword">with</span>
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> agg.<span class="hljs-title">NeverReportedReasons</span>
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> agg.<span class="hljs-title">NeverReportedReasons</span> <span class="hljs-symbol">@</span> [ reason ]
<a id="L109"></a><span class="ln"> 109</span>        { agg <span class="hljs-keyword">with</span>
<a id="L110"></a><span class="ln"> 110</span>            <span class="hljs-title">NeverReportedCount</span> <span class="hljs-symbol">=</span> agg.<span class="hljs-title">NeverReportedCount</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L111"></a><span class="ln"> 111</span>            <span class="hljs-title">NeverReportedReasons</span> <span class="hljs-symbol">=</span> reasons }
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span> <span class="hljs-symbol">-&gt;</span> agg
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">/// Fold one streamed batch of results into the aggregate — O(batch), no retention.</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-keyword">let</span> addBatch (batch<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array) (agg<span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-title">Array</span>.fold addResult agg batch
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// Fold several streamed batches, skipping empties (matches the old buffer&#39;s filter).</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-keyword">let</span> addBatches (batches<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array list) (agg<span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>      batches
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L122"></a><span class="ln"> 122</span>        (<span class="hljs-keyword">fun</span> acc batch <span class="hljs-symbol">-&gt;</span>
<a id="L123"></a><span class="ln"> 123</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty batch <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> acc
<a id="L125"></a><span class="ln"> 125</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> addBatch batch acc)
<a id="L126"></a><span class="ln"> 126</span>        agg
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// Total results observed this run (the count the old buffer&#39;s `count` returned).</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">let</span> count (agg<span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> agg.<span class="hljs-title">Total</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// Render the run-complete summary line from the aggregate — byte-identical text</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// to the old array-based summaryLine, computed from O(1) counts.</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">let</span> toOutputLine (agg<span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-keyword">let</span> incomplete <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-keyword">match</span> agg.<span class="hljs-title">NeverReportedCount</span> <span class="hljs-keyword">with</span>
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L138"></a><span class="ln"> 138</span>          sprintf <span class="hljs-string">&quot;, %d of %d never reported — %s&quot;</span>
<a id="L139"></a><span class="ln"> 139</span>            n
<a id="L140"></a><span class="ln"> 140</span>            agg.<span class="hljs-title">Total</span>
<a id="L141"></a><span class="ln"> 141</span>            (agg.<span class="hljs-title">NeverReportedReasons</span>
<a id="L142"></a><span class="ln"> 142</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">NoResultReason</span>.describe
<a id="L143"></a><span class="ln"> 143</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;; &quot;</span>)
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-keyword">let</span> kind <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-keyword">match</span> agg.<span class="hljs-title">Failed</span>, agg.<span class="hljs-title">NeverReportedCount</span> <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L148"></a><span class="ln"> 148</span>      { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>          sprintf <span class="hljs-string">&quot;%s Test run complete: %d passed, %d failed, %d skipped%s (%s)&quot;</span>
<a id="L151"></a><span class="ln"> 151</span>            (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Test</span>) agg.<span class="hljs-title">Passed</span> agg.<span class="hljs-title">Failed</span> agg.<span class="hljs-title">Skipped</span> incomplete
<a id="L152"></a><span class="ln"> 152</span>            (<span class="hljs-title">TestOutputFormatter</span>.formatDuration (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span> agg.<span class="hljs-title">TotalDurationMs</span>))
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> }
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// The unified message type for the SageFs Elm loop.</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">/// All state changes flow through here — user actions and system events.</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">BufferedTestResultsPayload</span> <span class="hljs-symbol">=</span> {
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// The session every batch below belongs to — batches from a different</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// session are never absorbed into the same payload (see</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-comment">/// `SageFsMsgQueueCoalescing`/`SageFsDispatchReduction`), so this is a</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-comment">/// single value, not a per-batch one.</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> string option
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-title">TotalResultCount</span><span class="hljs-symbol">:</span> int
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-title">Batches</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array list
<a id="L165"></a><span class="ln"> 165</span>  }
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SageFsMsg</span> <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Editor</span> <span class="hljs-keyword">of</span> <span class="hljs-title">EditorAction</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Event</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TuiEvent</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-comment">/// Internal only: queue buffering for several streamed TestResultsBatch payloads.</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-comment">/// Lets one Elm drain pay one derived-state refresh while preserving every raw result.</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BufferedTestResults</span> <span class="hljs-keyword">of</span> <span class="hljs-title">BufferedTestResultsPayload</span>
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CycleTheme</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EnableLiveTesting</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DisableLiveTesting</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-comment">/// Session-scoped enable/disable (roast UX-6 keystone): targets exactly</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-comment">/// this session&#39;s own cycle (auto-vivifying `PerSessionLiveTesting` when</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-comment">/// it&#39;s not Primary), so a background session runs its own independent</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-comment">/// live-testing loop without ever being switched to. `EnableLiveTesting`/</span>
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-comment">/// `DisableLiveTesting` stay Primary-only for call sites with no session.</span>
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EnableLiveTestingForSession</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DisableLiveTestingForSession</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// The cohort made this session to verify landings. From now on its worktree&#39;s saves and its buffers&#39; keystrokes do not drive</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// its live loop: the landing gate evaluates files into it and runs its tests itself (`LiveTestFileRouting.SessionPurpose`).</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionVerifiesLandings</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CycleRunPolicy</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ToggleCoverage</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestCycleTick</span> <span class="hljs-keyword">of</span> now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// Reaches the named session&#39;s live testing when it has it on, whichever session is primary. `None` is the primary.</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BufferContentChanged</span> <span class="hljs-keyword">of</span> targetSession<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> content<span class="hljs-symbol">:</span> string
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// Reaches each session owning the file that has live testing on (`LiveTestFileRouting.route`).</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FileContentChanged</span> <span class="hljs-keyword">of</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> content<span class="hljs-symbol">:</span> string
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-comment">/// A build input changed under a watched directory (a project file, props, targets, a lock file, a data file):</span>
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-comment">/// each session owning it that has live testing on rebuilds and runs the selection (`LiveTestBuildInput.decide`).</span>
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildInputChanged</span> <span class="hljs-keyword">of</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> selection<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Selection</span>
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FcsTypeCheckCompleted</span> <span class="hljs-keyword">of</span> string option <span class="hljs-symbol">*</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">AnalysisIdentity</span> option <span class="hljs-symbol">*</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">FcsTypeCheckResult</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RestoreTestCache</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MarkAllTestsStale</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkflowSuggestionReceived</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">WorkflowSuggestion</span>
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkflowSuggestionDismissed</span>
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkflowSuggestionAccepted</span>
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RebuildCompleted</span> <span class="hljs-keyword">of</span> string option <span class="hljs-symbol">*</span> int64 <span class="hljs-symbol">*</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;</span>
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>  <span class="hljs-comment">/// Side effects the Elm loop can request.</span>
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// Wraps EditorEffect and TestCycleEffect for async execution.</span>
<a id="L207"></a><span class="ln"> 207</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L208"></a><span class="ln"> 208</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SageFsEffect</span> <span class="hljs-symbol">=</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Editor</span> <span class="hljs-keyword">of</span> <span class="hljs-title">EditorEffect</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestCycle</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SwitchWorkflow</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-comment">/// What the confirmation of an evaluated run against a real build asks the world to do.</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Confirm</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEffect</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">/// Run a confirmation&#39;s tests in the throwaway worker built for this generation, and report them as an ordinary run.</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RunInThrowaway</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> generation<span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">*</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunRequest</span>
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>  <span class="hljs-comment">/// The complete application state managed by the Elm loop.</span>
<a id="L218"></a><span class="ln"> 218</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">=</span> {
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-title">Editor</span><span class="hljs-symbol">:</span> <span class="hljs-title">EditorState</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-title">Sessions</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionRegistryView</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-title">RecentOutput</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionOutputStore</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-title">Diagnostics</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> list<span class="hljs-symbol">&gt;</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-title">CreatingSession</span><span class="hljs-symbol">:</span> bool
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-title">Theme</span><span class="hljs-symbol">:</span> <span class="hljs-title">ThemeConfig</span>
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-title">ThemeName</span><span class="hljs-symbol">:</span> string
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-title">SessionContext</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionContext</span> option
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-title">LiveTesting</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// Accumulates streamed result batches for the summary on TestRunCompleted</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">/// without flattening every batch on the hot path.</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-title">PendingRunSummary</span><span class="hljs-symbol">:</span> <span class="hljs-title">PendingRunSummary</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-comment">/// Latest resolved test source locations — populated after each discovery pass.</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-title">ResolvedSourceLocations</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestSourceLocation</span> list
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">/// Pending workflow suggestion from project detection — cleared on dismiss or accept.</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-title">PendingSuggestion</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">WorkflowSuggestion</span> option
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">/// Per-session live test cycle state for non-active sessions.</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-comment">/// The active session&#39;s state lives in LiveTesting; background sessions are tracked here.</span>
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-title">PerSessionLiveTesting</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span><span class="hljs-symbol">&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-comment">/// The sessions the cohort made to verify landings. The landing gate drives them; a save or a keystroke does not</span>
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// (`LiveTestFileRouting.SessionPurpose.Verifying`).</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-title">VerifyingSessions</span><span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-title">EvalsFinished</span><span class="hljs-symbol">:</span> <span class="hljs-title">EvalTally</span>
<a id="L242"></a><span class="ln"> 242</span>  }
<a id="L243"></a><span class="ln"> 243</span>  
<a id="L244"></a><span class="ln"> 244</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">=</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// Whether the live-testing test-cycle tick has anything to fire: a pending</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// tree-sitter or FCS debounce in the primary or any background session. The</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-comment">/// tick only fires debounces, so without one the daemon&#39;s timer idles — it</span>
<a id="L248"></a><span class="ln"> 248</span>    <span class="hljs-comment">/// used to run at 40 Hz for as long as any test had ever been discovered.</span>
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-keyword">let</span> needsLiveTestTick (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">=</span>
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleDebounce</span>.hasPending model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">Debounce</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-symbol">||</span> (model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L252"></a><span class="ln"> 252</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.exists (<span class="hljs-keyword">fun</span> _ cycle <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleDebounce</span>.hasPending cycle.<span class="hljs-title">Debounce</span>))
<a id="L253"></a><span class="ln"> 253</span>  
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-keyword">let</span> initial () <span class="hljs-symbol">=</span> {
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EditorState</span>.initial
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> []
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span>
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-title">TotalEvals</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-title">WatchStatus</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L261"></a><span class="ln"> 261</span>      }
<a id="L262"></a><span class="ln"> 262</span>      <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionOutputStore</span>.empty
<a id="L263"></a><span class="ln"> 263</span>      <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-title">CreatingSession</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L265"></a><span class="ln"> 265</span>      <span class="hljs-title">Theme</span> <span class="hljs-symbol">=</span>
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ThemePresets</span>.tryFind <span class="hljs-string">&quot;Kanagawa&quot;</span> <span class="hljs-keyword">with</span>
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> t <span class="hljs-symbol">-&gt;</span> t
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Theme</span>.defaults
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-title">ThemeName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Kanagawa&quot;</span>
<a id="L270"></a><span class="ln"> 270</span>      <span class="hljs-title">SessionContext</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L271"></a><span class="ln"> 271</span>      <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.empty
<a id="L272"></a><span class="ln"> 272</span>      <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L273"></a><span class="ln"> 273</span>      <span class="hljs-title">ResolvedSourceLocations</span> <span class="hljs-symbol">=</span> []
<a id="L274"></a><span class="ln"> 274</span>      <span class="hljs-title">PendingSuggestion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L275"></a><span class="ln"> 275</span>      <span class="hljs-title">PerSessionLiveTesting</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L276"></a><span class="ln"> 276</span>      <span class="hljs-title">VerifyingSessions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.empty
<a id="L277"></a><span class="ln"> 277</span>      <span class="hljs-title">EvalsFinished</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EvalTally</span>.empty
<a id="L278"></a><span class="ln"> 278</span>    }
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-comment">/// Where a given session&#39;s live-testing cycle lives: `Primary` (`LiveTesting`)</span>
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-comment">/// when it&#39;s the currently-active session, its own slot in</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// `PerSessionLiveTesting` (`Background`) otherwise. The single source of</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">/// truth for this resolution — both the write side (`SageFsUpdate`&#39;s</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-comment">/// `tryUpdateLiveTestingState`) and every read side (dashboard/cohort</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-comment">/// per-session queries) go through it, so a session&#39;s tests/discovery/results</span>
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-comment">/// always land in, and are always read from, the same cycle.</span>
<a id="L287"></a><span class="ln"> 287</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LiveTestingTarget</span> <span class="hljs-symbol">=</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Primary</span>
<a id="L290"></a><span class="ln"> 290</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Background</span> <span class="hljs-keyword">of</span> string
<a id="L291"></a><span class="ln"> 291</span>  
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-keyword">let</span> tryResolveLiveTestingTarget
<a id="L293"></a><span class="ln"> 293</span>      (targetSession<span class="hljs-symbol">:</span> string option)
<a id="L294"></a><span class="ln"> 294</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestingTarget</span> option <span class="hljs-symbol">=</span>
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-comment">// An empty id names no session: it is the &quot;no particular session&quot; query</span>
<a id="L297"></a><span class="ln"> 297</span>      <span class="hljs-comment">// (e.g. MCP status with nothing active), which has always meant Primary.</span>
<a id="L298"></a><span class="ln"> 298</span>      <span class="hljs-keyword">let</span> targetSession <span class="hljs-symbol">=</span> targetSession <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> sid <span class="hljs-symbol">-&gt;</span> sid <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-keyword">let</span> activeSessionId <span class="hljs-symbol">=</span>
<a id="L300"></a><span class="ln"> 300</span>        <span class="hljs-title">ActiveSession</span>.sessionId model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">SessionId</span>.value
<a id="L301"></a><span class="ln"> 301</span>      <span class="hljs-keyword">let</span> primaryCycleOwnsSession sid <span class="hljs-symbol">=</span>
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-keyword">let</span> cycle <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L303"></a><span class="ln"> 303</span>        cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">RunPhases</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.containsKey sid
<a id="L304"></a><span class="ln"> 304</span>        <span class="hljs-symbol">||</span> (cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.containsKey sid)
<a id="L305"></a><span class="ln"> 305</span>        <span class="hljs-symbol">||</span> (cycle.<span class="hljs-title">PendingRebuild</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.exists (<span class="hljs-keyword">fun</span> pending <span class="hljs-symbol">-&gt;</span> pending.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> sid))
<a id="L306"></a><span class="ln"> 306</span>        <span class="hljs-symbol">||</span> (cycle.<span class="hljs-title">QueuedRebuild</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.exists (<span class="hljs-keyword">fun</span> queued <span class="hljs-symbol">-&gt;</span> queued.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> sid))
<a id="L307"></a><span class="ln"> 307</span>      <span class="hljs-comment">// Primary holds NO session&#39;s data yet. With no active pointer, Primary is</span>
<a id="L308"></a><span class="ln"> 308</span>      <span class="hljs-comment">// only ever given to a session it already owns or to the FIRST session into</span>
<a id="L309"></a><span class="ln"> 309</span>      <span class="hljs-comment">// an unowned Primary, so it has at most one owner by construction. The old</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-comment">// rule (`PerSessionLiveTesting.IsEmpty`) let a SECOND session write into a</span>
<a id="L311"></a><span class="ln"> 311</span>      <span class="hljs-comment">// Primary that already belonged to another, where TestsDiscovered&#39;s</span>
<a id="L312"></a><span class="ln"> 312</span>      <span class="hljs-comment">// wholesale replace erased the first session&#39;s tests (found by</span>
<a id="L313"></a><span class="ln"> 313</span>      <span class="hljs-comment">// CohortLandingVerifyDstTests: a daemon-owned integration session plus an</span>
<a id="L314"></a><span class="ln"> 314</span>      <span class="hljs-comment">// agent session with no dashboard viewer).</span>
<a id="L315"></a><span class="ln"> 315</span>      <span class="hljs-keyword">let</span> primaryUnowned <span class="hljs-symbol">=</span>
<a id="L316"></a><span class="ln"> 316</span>        <span class="hljs-keyword">let</span> cycle <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L317"></a><span class="ln"> 317</span>        cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">SessionDiscovery</span>.<span class="hljs-title">IsEmpty</span>
<a id="L318"></a><span class="ln"> 318</span>        <span class="hljs-symbol">&amp;&amp;</span> cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">RunPhases</span>.<span class="hljs-title">IsEmpty</span>
<a id="L319"></a><span class="ln"> 319</span>        <span class="hljs-symbol">&amp;&amp;</span> cycle.<span class="hljs-title">PendingRebuild</span>.<span class="hljs-title">IsNone</span>
<a id="L320"></a><span class="ln"> 320</span>        <span class="hljs-symbol">&amp;&amp;</span> cycle.<span class="hljs-title">QueuedRebuild</span>.<span class="hljs-title">IsNone</span>
<a id="L321"></a><span class="ln"> 321</span>      <span class="hljs-keyword">match</span> targetSession <span class="hljs-keyword">with</span>
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-keyword">when</span> activeSessionId <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L323"></a><span class="ln"> 323</span>        <span class="hljs-title">Some</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span>
<a id="L324"></a><span class="ln"> 324</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L325"></a><span class="ln"> 325</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">PerSessionLiveTesting</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.containsKey sid <span class="hljs-keyword">with</span>
<a id="L326"></a><span class="ln"> 326</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Background</span> sid)
<a id="L327"></a><span class="ln"> 327</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L328"></a><span class="ln"> 328</span>            <span class="hljs-keyword">match</span> activeSessionId <span class="hljs-keyword">with</span>
<a id="L329"></a><span class="ln"> 329</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-keyword">when</span> primaryCycleOwnsSession sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span>
<a id="L330"></a><span class="ln"> 330</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-keyword">when</span> primaryUnowned <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span>
<a id="L331"></a><span class="ln"> 331</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L332"></a><span class="ln"> 332</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L333"></a><span class="ln"> 333</span>        <span class="hljs-title">Some</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span>
<a id="L334"></a><span class="ln"> 334</span>  
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-keyword">let</span> cycleFor (target<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestingTarget</span>) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span> <span class="hljs-symbol">=</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-keyword">match</span> target <span class="hljs-keyword">with</span>
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Background</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L339"></a><span class="ln"> 339</span>        <span class="hljs-comment">// Total, not `Map.find`: a write to a freshly-resolved `Background sid`</span>
<a id="L340"></a><span class="ln"> 340</span>        <span class="hljs-comment">// (see `resolveOrCreateLiveTestingTarget`) has no map entry yet.</span>
<a id="L341"></a><span class="ln"> 341</span>        model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L342"></a><span class="ln"> 342</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sid
<a id="L343"></a><span class="ln"> 343</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.empty
<a id="L344"></a><span class="ln"> 344</span>  
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-comment">/// WRITE-path resolution (roast UX-6 keystone): an explicit, daemon-verified</span>
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-comment">/// sessionId always lands somewhere, unlike `tryResolveLiveTestingTarget`</span>
<a id="L347"></a><span class="ln"> 347</span>    <span class="hljs-comment">/// (used for reads), which returns `None` for a background session with no</span>
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-comment">/// `PerSessionLiveTesting` entry yet — silently dropping its own</span>
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-comment">/// warmup-discovered tests/results. Reads never auto-vivify; only writes do.</span>
<a id="L350"></a><span class="ln"> 350</span>    <span class="hljs-keyword">let</span> resolveOrCreateLiveTestingTarget
<a id="L351"></a><span class="ln"> 351</span>      (targetSession<span class="hljs-symbol">:</span> string option)
<a id="L352"></a><span class="ln"> 352</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L353"></a><span class="ln"> 353</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestingTarget</span> <span class="hljs-symbol">=</span>
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-keyword">match</span> tryResolveLiveTestingTarget targetSession model <span class="hljs-keyword">with</span>
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> target <span class="hljs-symbol">-&gt;</span> target
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L357"></a><span class="ln"> 357</span>        <span class="hljs-keyword">match</span> targetSession <span class="hljs-keyword">with</span>
<a id="L358"></a><span class="ln"> 358</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Background</span> sid
<a id="L359"></a><span class="ln"> 359</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span>
<a id="L360"></a><span class="ln"> 360</span>  
<a id="L361"></a><span class="ln"> 361</span>    <span class="hljs-comment">/// The `LiveTestCycleState` that belongs to `sessionId`, for reads (dashboard</span>
<a id="L362"></a><span class="ln"> 362</span>    <span class="hljs-comment">/// per-session summaries, cohort outcome queries, SSE activity). Falls back to</span>
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-comment">/// an EMPTY cycle — never Primary — when the session can&#39;t be resolved, so</span>
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-comment">/// querying an unrelated/unknown session can never leak another session&#39;s data.</span>
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-keyword">let</span> cycleForSession (sessionId<span class="hljs-symbol">:</span> string) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span> <span class="hljs-symbol">=</span>
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-keyword">match</span> tryResolveLiveTestingTarget (<span class="hljs-title">Some</span> sessionId) model <span class="hljs-keyword">with</span>
<a id="L367"></a><span class="ln"> 367</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> target <span class="hljs-symbol">-&gt;</span> cycleFor target model
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.empty
<a id="L369"></a><span class="ln"> 369</span>  
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-comment">/// The cycle that OWNS `sessionId`&#39;s data, resolved INDEPENDENTLY of the active</span>
<a id="L371"></a><span class="ln"> 371</span>    <span class="hljs-comment">/// pointer (so a cohort-landing verdict survives a pointer diverge): Primary</span>
<a id="L372"></a><span class="ln"> 372</span>    <span class="hljs-comment">/// when it CARRIES this session&#39;s discovery (containsKey, NOT the tryHead</span>
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-comment">/// `ownerSessionId`), else the session&#39;s own background slot.</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-keyword">let</span> cycleOwnedBySession (sessionId<span class="hljs-symbol">:</span> string) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span> <span class="hljs-symbol">=</span>
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-keyword">match</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.containsKey sessionId <span class="hljs-keyword">with</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L377"></a><span class="ln"> 377</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L378"></a><span class="ln"> 378</span>        model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L379"></a><span class="ln"> 379</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sessionId
<a id="L380"></a><span class="ln"> 380</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.empty
<a id="L381"></a><span class="ln"> 381</span>  
<a id="L382"></a><span class="ln"> 382</span>    <span class="hljs-comment">/// The one live-testing state for a session, as every surface shows it —</span>
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-comment">/// tests, discovery, activation, compile block and pending rebuild all come</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-comment">/// from that session&#39;s own cycle now (see `cycleForSession`).</span>
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-keyword">let</span> liveTestActivityFor (sessionId<span class="hljs-symbol">:</span> string) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span> <span class="hljs-symbol">=</span>
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-keyword">let</span> cycle <span class="hljs-symbol">=</span> cycleForSession sessionId model
<a id="L387"></a><span class="ln"> 387</span>      <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>.activityInput sessionId cycle
<a id="L388"></a><span class="ln"> 388</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>.decide
<a id="L389"></a><span class="ln"> 389</span>  
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-comment">/// Project the current workflow from the session context.</span>
<a id="L391"></a><span class="ln"> 391</span>    <span class="hljs-comment">/// Defaults to Interactive when no session is active.</span>
<a id="L392"></a><span class="ln"> 392</span>    <span class="hljs-keyword">let</span> currentWorkflow (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span> <span class="hljs-symbol">=</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-keyword">match</span> model.<span class="hljs-title">SessionContext</span> <span class="hljs-keyword">with</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ctx <span class="hljs-symbol">-&gt;</span> ctx.<span class="hljs-title">Workflow</span>
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">Interactive</span>
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-keyword">let</span> addOutputLine (line<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span>) (store<span class="hljs-symbol">:</span> <span class="hljs-title">SessionOutputStore</span>) <span class="hljs-symbol">=</span> store.<span class="hljs-title">Add</span>(line); store
<a id="L397"></a><span class="ln"> 397</span>  
<a id="L398"></a><span class="ln"> 398</span>    <span class="hljs-comment">/// Add multiple output lines, routing each to the correct session buffer.</span>
<a id="L399"></a><span class="ln"> 399</span>    <span class="hljs-keyword">let</span> addOutput (lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list) (store<span class="hljs-symbol">:</span> <span class="hljs-title">SessionOutputStore</span>) <span class="hljs-symbol">=</span>
<a id="L400"></a><span class="ln"> 400</span>      store.<span class="hljs-title">AddRange</span>(lines)
<a id="L401"></a><span class="ln"> 401</span>      store
<a id="L402"></a><span class="ln"> 402</span>  
<a id="L403"></a><span class="ln"> 403</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFsMsgQueueCoalescing</span> <span class="hljs-symbol">=</span>
<a id="L404"></a><span class="ln"> 404</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-keyword">private</span> <span class="hljs-title">MaxBufferedTestResultCount</span> <span class="hljs-symbol">=</span> <span class="hljs-number">400</span>
<a id="L405"></a><span class="ln"> 405</span>  
<a id="L406"></a><span class="ln"> 406</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">PendingSearch</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Msg</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Replace</span> <span class="hljs-keyword">of</span> &#39;<span class="hljs-title">Msg</span>
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Continue</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span>
<a id="L410"></a><span class="ln"> 410</span>  
<a id="L411"></a><span class="ln"> 411</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryReplaceLast
<a id="L412"></a><span class="ln"> 412</span>      (pending<span class="hljs-symbol">:</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsMsg</span><span class="hljs-symbol">&gt;</span>)
<a id="L413"></a><span class="ln"> 413</span>      (chooseReplacement<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PendingSearch</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsMsg</span><span class="hljs-symbol">&gt;</span>)
<a id="L414"></a><span class="ln"> 414</span>      <span class="hljs-symbol">=</span>
<a id="L415"></a><span class="ln"> 415</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> loop index <span class="hljs-symbol">=</span>
<a id="L416"></a><span class="ln"> 416</span>        <span class="hljs-keyword">match</span> index <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L417"></a><span class="ln"> 417</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L418"></a><span class="ln"> 418</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L419"></a><span class="ln"> 419</span>          <span class="hljs-keyword">match</span> chooseReplacement pending[index] <span class="hljs-keyword">with</span>
<a id="L420"></a><span class="ln"> 420</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Replace</span> replacement <span class="hljs-symbol">-&gt;</span>
<a id="L421"></a><span class="ln"> 421</span>            pending[index] <span class="hljs-symbol">&lt;-</span> replacement
<a id="L422"></a><span class="ln"> 422</span>            <span class="hljs-literal">true</span>
<a id="L423"></a><span class="ln"> 423</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Continue</span> <span class="hljs-symbol">-&gt;</span>
<a id="L424"></a><span class="ln"> 424</span>            loop (index <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>)
<a id="L425"></a><span class="ln"> 425</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span>
<a id="L426"></a><span class="ln"> 426</span>            <span class="hljs-literal">false</span>
<a id="L427"></a><span class="ln"> 427</span>      loop (pending.<span class="hljs-title">Count</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>)
<a id="L428"></a><span class="ln"> 428</span>  
<a id="L429"></a><span class="ln"> 429</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryCreateBufferedTestResults
<a id="L430"></a><span class="ln"> 430</span>      (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L431"></a><span class="ln"> 431</span>      (existing<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array)
<a id="L432"></a><span class="ln"> 432</span>      (incoming<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array)
<a id="L433"></a><span class="ln"> 433</span>      <span class="hljs-symbol">=</span>
<a id="L434"></a><span class="ln"> 434</span>      <span class="hljs-keyword">let</span> total <span class="hljs-symbol">=</span> existing.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> incoming.<span class="hljs-title">Length</span>
<a id="L435"></a><span class="ln"> 435</span>      <span class="hljs-keyword">match</span> total <span class="hljs-symbol">&lt;=</span> <span class="hljs-title">MaxBufferedTestResultCount</span> <span class="hljs-keyword">with</span>
<a id="L436"></a><span class="ln"> 436</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L437"></a><span class="ln"> 437</span>        <span class="hljs-title">Some</span> {
<a id="L438"></a><span class="ln"> 438</span>          <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId
<a id="L439"></a><span class="ln"> 439</span>          <span class="hljs-title">TotalResultCount</span> <span class="hljs-symbol">=</span> total
<a id="L440"></a><span class="ln"> 440</span>          <span class="hljs-title">Batches</span> <span class="hljs-symbol">=</span> [ existing; incoming ]
<a id="L441"></a><span class="ln"> 441</span>        }
<a id="L442"></a><span class="ln"> 442</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L443"></a><span class="ln"> 443</span>        <span class="hljs-title">None</span>
<a id="L444"></a><span class="ln"> 444</span>  
<a id="L445"></a><span class="ln"> 445</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryAppendBufferedTestResults
<a id="L446"></a><span class="ln"> 446</span>      (buffered<span class="hljs-symbol">:</span> <span class="hljs-title">BufferedTestResultsPayload</span>)
<a id="L447"></a><span class="ln"> 447</span>      (incoming<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array)
<a id="L448"></a><span class="ln"> 448</span>      <span class="hljs-symbol">=</span>
<a id="L449"></a><span class="ln"> 449</span>      <span class="hljs-keyword">let</span> total <span class="hljs-symbol">=</span> buffered.<span class="hljs-title">TotalResultCount</span> <span class="hljs-symbol">+</span> incoming.<span class="hljs-title">Length</span>
<a id="L450"></a><span class="ln"> 450</span>      <span class="hljs-keyword">match</span> total <span class="hljs-symbol">&lt;=</span> <span class="hljs-title">MaxBufferedTestResultCount</span> <span class="hljs-keyword">with</span>
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L452"></a><span class="ln"> 452</span>        <span class="hljs-title">Some</span> {
<a id="L453"></a><span class="ln"> 453</span>          buffered <span class="hljs-keyword">with</span>
<a id="L454"></a><span class="ln"> 454</span>            <span class="hljs-title">TotalResultCount</span> <span class="hljs-symbol">=</span> total
<a id="L455"></a><span class="ln"> 455</span>            <span class="hljs-title">Batches</span> <span class="hljs-symbol">=</span> buffered.<span class="hljs-title">Batches</span> <span class="hljs-symbol">@</span> [ incoming ]
<a id="L456"></a><span class="ln"> 456</span>        }
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L458"></a><span class="ln"> 458</span>        <span class="hljs-title">None</span>
<a id="L459"></a><span class="ln"> 459</span>  
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-keyword">let</span> tryAbsorbPending
<a id="L461"></a><span class="ln"> 461</span>      (pending<span class="hljs-symbol">:</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsMsg</span><span class="hljs-symbol">&gt;</span>)
<a id="L462"></a><span class="ln"> 462</span>      (incoming<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span>)
<a id="L463"></a><span class="ln"> 463</span>      <span class="hljs-symbol">=</span>
<a id="L464"></a><span class="ln"> 464</span>      <span class="hljs-keyword">match</span> incoming <span class="hljs-keyword">with</span>
<a id="L465"></a><span class="ln"> 465</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">TestCycleTick</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L466"></a><span class="ln"> 466</span>        tryReplaceLast pending (<span class="hljs-keyword">function</span>
<a id="L467"></a><span class="ln"> 467</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">TestCycleTick</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> incoming
<a id="L468"></a><span class="ln"> 468</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Continue</span>)
<a id="L469"></a><span class="ln"> 469</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ListSessions</span> <span class="hljs-symbol">-&gt;</span>
<a id="L470"></a><span class="ln"> 470</span>        tryReplaceLast pending (<span class="hljs-keyword">function</span>
<a id="L471"></a><span class="ln"> 471</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ListSessions</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> incoming
<a id="L472"></a><span class="ln"> 472</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Continue</span>)
<a id="L473"></a><span class="ln"> 473</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionsRefreshed</span> _) <span class="hljs-symbol">-&gt;</span>
<a id="L474"></a><span class="ln"> 474</span>        tryReplaceLast pending (<span class="hljs-keyword">function</span>
<a id="L475"></a><span class="ln"> 475</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionsRefreshed</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> incoming
<a id="L476"></a><span class="ln"> 476</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Continue</span>)
<a id="L477"></a><span class="ln"> 477</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupContextUpdated</span> _) <span class="hljs-symbol">-&gt;</span>
<a id="L478"></a><span class="ln"> 478</span>        tryReplaceLast pending (<span class="hljs-keyword">function</span>
<a id="L479"></a><span class="ln"> 479</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupContextUpdated</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> incoming
<a id="L480"></a><span class="ln"> 480</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Continue</span>)
<a id="L481"></a><span class="ln"> 481</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupProgress</span> (sessionId, _, _, _)) <span class="hljs-symbol">-&gt;</span>
<a id="L482"></a><span class="ln"> 482</span>        tryReplaceLast pending (<span class="hljs-keyword">function</span>
<a id="L483"></a><span class="ln"> 483</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupProgress</span> (existingSid, _, _, _)) <span class="hljs-keyword">when</span> existingSid <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> incoming
<a id="L484"></a><span class="ln"> 484</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupCompleted</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Stop</span>
<a id="L485"></a><span class="ln"> 485</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Continue</span>)
<a id="L486"></a><span class="ln"> 486</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestResultsBatch</span> (sessionId, results)) <span class="hljs-symbol">-&gt;</span>
<a id="L487"></a><span class="ln"> 487</span>        tryReplaceLast pending (<span class="hljs-keyword">function</span>
<a id="L488"></a><span class="ln"> 488</span>          <span class="hljs-comment">// Never absorb across sessions — each session&#39;s results merge into</span>
<a id="L489"></a><span class="ln"> 489</span>          <span class="hljs-comment">// its own cycle (SageFsUpdate), so a batch belonging to a different</span>
<a id="L490"></a><span class="ln"> 490</span>          <span class="hljs-comment">// session must stay a separate message.</span>
<a id="L491"></a><span class="ln"> 491</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestResultsBatch</span> (existingSid, existing)) <span class="hljs-keyword">when</span> existingSid <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L492"></a><span class="ln"> 492</span>            <span class="hljs-keyword">match</span> tryCreateBufferedTestResults sessionId existing results <span class="hljs-keyword">with</span>
<a id="L493"></a><span class="ln"> 493</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> buffered <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BufferedTestResults</span> buffered)
<a id="L494"></a><span class="ln"> 494</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Stop</span>
<a id="L495"></a><span class="ln"> 495</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BufferedTestResults</span> buffered <span class="hljs-keyword">when</span> buffered.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L496"></a><span class="ln"> 496</span>            <span class="hljs-keyword">match</span> tryAppendBufferedTestResults buffered results <span class="hljs-keyword">with</span>
<a id="L497"></a><span class="ln"> 497</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> updated <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Replace</span> (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BufferedTestResults</span> updated)
<a id="L498"></a><span class="ln"> 498</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Stop</span>
<a id="L499"></a><span class="ln"> 499</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestResultsBatch</span> _)
<a id="L500"></a><span class="ln"> 500</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BufferedTestResults</span> _
<a id="L501"></a><span class="ln"> 501</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestRunCompleted</span> _)
<a id="L502"></a><span class="ln"> 502</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestRunStarted</span> _)
<a id="L503"></a><span class="ln"> 503</span>          <span class="hljs-comment">// A requested run&#39;s start is a run boundary too: results must never</span>
<a id="L504"></a><span class="ln"> 504</span>          <span class="hljs-comment">// merge across it, or they are stamped with the wrong run&#39;s generation.</span>
<a id="L505"></a><span class="ln"> 505</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestRunStartedAt</span> _) <span class="hljs-symbol">-&gt;</span>
<a id="L506"></a><span class="ln"> 506</span>            <span class="hljs-title">Stop</span>
<a id="L507"></a><span class="ln"> 507</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L508"></a><span class="ln"> 508</span>            <span class="hljs-title">Continue</span>)
<a id="L509"></a><span class="ln"> 509</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L510"></a><span class="ln"> 510</span>        <span class="hljs-literal">false</span>
<a id="L511"></a><span class="ln"> 511</span>  
<a id="L512"></a><span class="ln"> 512</span>  <span class="hljs-comment">/// Pure update function: routes SageFsMsg through the right handler.</span>
<a id="L513"></a><span class="ln"> 513</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFsUpdate</span> <span class="hljs-symbol">=</span>
<a id="L514"></a><span class="ln"> 514</span>    <span class="hljs-keyword">let</span> resolveSessionId (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L515"></a><span class="ln"> 515</span>      <span class="hljs-keyword">match</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-keyword">with</span>
<a id="L516"></a><span class="ln"> 516</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L517"></a><span class="ln"> 517</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> idx <span class="hljs-symbol">-&gt;</span>
<a id="L518"></a><span class="ln"> 518</span>        <span class="hljs-keyword">let</span> sessions <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L519"></a><span class="ln"> 519</span>        <span class="hljs-keyword">match</span> idx <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> idx <span class="hljs-symbol">&lt;</span> sessions.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L520"></a><span class="ln"> 520</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">SessionId</span>.value sessions.[idx].<span class="hljs-title">Id</span>)
<a id="L521"></a><span class="ln"> 521</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L522"></a><span class="ln"> 522</span>  
<a id="L523"></a><span class="ln"> 523</span>    <span class="hljs-keyword">let</span> resolveConfigWorkingDirectory (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">=</span>
<a id="L524"></a><span class="ln"> 524</span>      <span class="hljs-keyword">let</span> tryPromptDir <span class="hljs-symbol">=</span>
<a id="L525"></a><span class="ln"> 525</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">Prompt</span> <span class="hljs-keyword">with</span>
<a id="L526"></a><span class="ln"> 526</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> prompt <span class="hljs-keyword">when</span> prompt.<span class="hljs-title">Purpose</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PromptPurpose</span>.<span class="hljs-title">CreateSessionDir</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> prompt.<span class="hljs-title">Input</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L527"></a><span class="ln"> 527</span>          <span class="hljs-title">Some</span> prompt.<span class="hljs-title">Input</span>
<a id="L528"></a><span class="ln"> 528</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L529"></a><span class="ln"> 529</span>  
<a id="L530"></a><span class="ln"> 530</span>      <span class="hljs-keyword">let</span> trySelectedSessionDir <span class="hljs-symbol">=</span>
<a id="L531"></a><span class="ln"> 531</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-keyword">with</span>
<a id="L532"></a><span class="ln"> 532</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> idx <span class="hljs-keyword">when</span> idx <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> idx <span class="hljs-symbol">&lt;</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">-&gt;</span>
<a id="L533"></a><span class="ln"> 533</span>          <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.[idx].<span class="hljs-title">WorkingDirectory</span>
<a id="L534"></a><span class="ln"> 534</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> dir <span class="hljs-keyword">with</span>
<a id="L535"></a><span class="ln"> 535</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L536"></a><span class="ln"> 536</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> dir
<a id="L537"></a><span class="ln"> 537</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L538"></a><span class="ln"> 538</span>  
<a id="L539"></a><span class="ln"> 539</span>      <span class="hljs-keyword">let</span> tryActiveSessionDir <span class="hljs-symbol">=</span>
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-keyword">with</span>
<a id="L541"></a><span class="ln"> 541</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L542"></a><span class="ln"> 542</span>          model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L543"></a><span class="ln"> 543</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span> session.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L544"></a><span class="ln"> 544</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L545"></a><span class="ln"> 545</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> session.<span class="hljs-title">WorkingDirectory</span> <span class="hljs-keyword">with</span>
<a id="L546"></a><span class="ln"> 546</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L547"></a><span class="ln"> 547</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> session.<span class="hljs-title">WorkingDirectory</span>)
<a id="L548"></a><span class="ln"> 548</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L549"></a><span class="ln"> 549</span>  
<a id="L550"></a><span class="ln"> 550</span>      [ tryPromptDir; trySelectedSessionDir; tryActiveSessionDir; <span class="hljs-title">Some</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span> ]
<a id="L551"></a><span class="ln"> 551</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick id
<a id="L552"></a><span class="ln"> 552</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L553"></a><span class="ln"> 553</span>  
<a id="L554"></a><span class="ln"> 554</span>    <span class="hljs-comment">/// When a prompt is active, remap editor input actions to prompt actions.</span>
<a id="L555"></a><span class="ln"> 555</span>    <span class="hljs-keyword">let</span> remapForPrompt (action<span class="hljs-symbol">:</span> <span class="hljs-title">EditorAction</span>) (prompt<span class="hljs-symbol">:</span> <span class="hljs-title">PromptState</span> option) <span class="hljs-symbol">:</span> <span class="hljs-title">EditorAction</span> <span class="hljs-symbol">=</span>
<a id="L556"></a><span class="ln"> 556</span>      <span class="hljs-keyword">match</span> prompt <span class="hljs-keyword">with</span>
<a id="L557"></a><span class="ln"> 557</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> action
<a id="L558"></a><span class="ln"> 558</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L559"></a><span class="ln"> 559</span>        <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L560"></a><span class="ln"> 560</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">InsertChar</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">PromptChar</span> c
<a id="L561"></a><span class="ln"> 561</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">DeleteBackward</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">PromptBackspace</span>
<a id="L562"></a><span class="ln"> 562</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">NewLine</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">PromptConfirm</span>
<a id="L563"></a><span class="ln"> 563</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">Submit</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">PromptConfirm</span>
<a id="L564"></a><span class="ln"> 564</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">Cancel</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">PromptCancel</span>
<a id="L565"></a><span class="ln"> 565</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">DismissCompletion</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">PromptCancel</span>
<a id="L566"></a><span class="ln"> 566</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> other
<a id="L567"></a><span class="ln"> 567</span>  
<a id="L568"></a><span class="ln"> 568</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L569"></a><span class="ln"> 569</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">LiveTestingStatusRefresh</span> <span class="hljs-symbol">=</span>
<a id="L570"></a><span class="ln"> 570</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Recompute</span>
<a id="L571"></a><span class="ln"> 571</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">KeepExisting</span>
<a id="L572"></a><span class="ln"> 572</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PatchChangedEntries</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestStatusEntry</span> array
<a id="L573"></a><span class="ln"> 573</span>  
<a id="L574"></a><span class="ln"> 574</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">BufferedRefreshTimings</span> <span class="hljs-symbol">=</span> {
<a id="L575"></a><span class="ln"> 575</span>      <span class="hljs-title">SummaryMs</span><span class="hljs-symbol">:</span> float
<a id="L576"></a><span class="ln"> 576</span>      <span class="hljs-title">NarrativesMs</span><span class="hljs-symbol">:</span> float
<a id="L577"></a><span class="ln"> 577</span>      <span class="hljs-title">AnnotationsMs</span><span class="hljs-symbol">:</span> float
<a id="L578"></a><span class="ln"> 578</span>    }
<a id="L579"></a><span class="ln"> 579</span>  
<a id="L580"></a><span class="ln"> 580</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> finalizeLiveTestingState
<a id="L581"></a><span class="ln"> 581</span>      (refresh<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestingStatusRefresh</span>)
<a id="L582"></a><span class="ln"> 582</span>      (lt<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L583"></a><span class="ln"> 583</span>      (updated<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>)
<a id="L584"></a><span class="ln"> 584</span>      <span class="hljs-symbol">=</span>
<a id="L585"></a><span class="ln"> 585</span>      <span class="hljs-keyword">let</span> isBufferedRefresh <span class="hljs-symbol">=</span>
<a id="L586"></a><span class="ln"> 586</span>        <span class="hljs-keyword">match</span> refresh <span class="hljs-keyword">with</span>
<a id="L587"></a><span class="ln"> 587</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L589"></a><span class="ln"> 589</span>      <span class="hljs-keyword">let</span> recordBufferedPhase (histogram<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Metrics</span>.<span class="hljs-title">Histogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>) (sw<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>) <span class="hljs-symbol">=</span>
<a id="L590"></a><span class="ln"> 590</span>        <span class="hljs-keyword">match</span> isBufferedRefresh <span class="hljs-keyword">with</span>
<a id="L591"></a><span class="ln"> 591</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L592"></a><span class="ln"> 592</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L593"></a><span class="ln"> 593</span>          histogram.<span class="hljs-title">Record</span>(sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L594"></a><span class="ln"> 594</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L595"></a><span class="ln"> 595</span>      <span class="hljs-keyword">let</span> withStatuses <span class="hljs-symbol">=</span>
<a id="L596"></a><span class="ln"> 596</span>        <span class="hljs-keyword">match</span> refresh <span class="hljs-keyword">with</span>
<a id="L597"></a><span class="ln"> 597</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">Recompute</span> <span class="hljs-symbol">-&gt;</span>
<a id="L598"></a><span class="ln"> 598</span>          <span class="hljs-keyword">let</span> previous <span class="hljs-symbol">=</span>
<a id="L599"></a><span class="ln"> 599</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.orderedStatusEntries lt.<span class="hljs-title">TestState</span>
<a id="L600"></a><span class="ln"> 600</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">TestId</span>, e.<span class="hljs-title">Status</span>)
<a id="L601"></a><span class="ln"> 601</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofArray
<a id="L602"></a><span class="ln"> 602</span>          <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.withStatusEntries
<a id="L603"></a><span class="ln"> 603</span>            (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.computeStatusEntriesWithHistory previous updated)
<a id="L604"></a><span class="ln"> 604</span>            updated
<a id="L605"></a><span class="ln"> 605</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">KeepExisting</span> <span class="hljs-symbol">-&gt;</span>
<a id="L606"></a><span class="ln"> 606</span>          updated
<a id="L607"></a><span class="ln"> 607</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L608"></a><span class="ln"> 608</span>          updated
<a id="L609"></a><span class="ln"> 609</span>      <span class="hljs-keyword">let</span> summarySw <span class="hljs-symbol">=</span>
<a id="L610"></a><span class="ln"> 610</span>        <span class="hljs-keyword">match</span> isBufferedRefresh <span class="hljs-keyword">with</span>
<a id="L611"></a><span class="ln"> 611</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>())
<a id="L612"></a><span class="ln"> 612</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L613"></a><span class="ln"> 613</span>      <span class="hljs-keyword">let</span> summary <span class="hljs-symbol">=</span>
<a id="L614"></a><span class="ln"> 614</span>        <span class="hljs-keyword">match</span> refresh <span class="hljs-keyword">with</span>
<a id="L615"></a><span class="ln"> 615</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> changedEntries <span class="hljs-symbol">-&gt;</span>
<a id="L616"></a><span class="ln"> 616</span>          <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestSummary</span>.applyStatusEntryChanges
<a id="L617"></a><span class="ln"> 617</span>            withStatuses.<span class="hljs-title">Activation</span>
<a id="L618"></a><span class="ln"> 618</span>             lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">Cached</span>.<span class="hljs-title">TestSummary</span>
<a id="L619"></a><span class="ln"> 619</span>            changedEntries
<a id="L620"></a><span class="ln"> 620</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L621"></a><span class="ln"> 621</span>          <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestSummary</span>.fromStatuses withStatuses.<span class="hljs-title">Activation</span> (withStatuses.<span class="hljs-title">StatusIndex</span>.<span class="hljs-title">Entries</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Status</span>))
<a id="L622"></a><span class="ln"> 622</span>      <span class="hljs-keyword">let</span> summaryMs <span class="hljs-symbol">=</span>
<a id="L623"></a><span class="ln"> 623</span>        <span class="hljs-keyword">match</span> summarySw <span class="hljs-keyword">with</span>
<a id="L624"></a><span class="ln"> 624</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sw <span class="hljs-symbol">-&gt;</span>
<a id="L625"></a><span class="ln"> 625</span>          recordBufferedPhase <span class="hljs-title">Instrumentation</span>.liveTestingBufferedSummaryMs sw
<a id="L626"></a><span class="ln"> 626</span>          sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>
<a id="L627"></a><span class="ln"> 627</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0.0</span>
<a id="L628"></a><span class="ln"> 628</span>      <span class="hljs-keyword">let</span> withCache <span class="hljs-symbol">=</span> { withStatuses <span class="hljs-keyword">with</span> <span class="hljs-title">Cached</span> <span class="hljs-symbol">=</span> { withStatuses.<span class="hljs-title">Cached</span> <span class="hljs-keyword">with</span> <span class="hljs-title">StateVersion</span> <span class="hljs-symbol">=</span> lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">Cached</span>.<span class="hljs-title">StateVersion</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>; <span class="hljs-title">TestSummary</span> <span class="hljs-symbol">=</span> summary } }
<a id="L629"></a><span class="ln"> 629</span>      <span class="hljs-keyword">let</span> narrativesSw <span class="hljs-symbol">=</span>
<a id="L630"></a><span class="ln"> 630</span>        <span class="hljs-keyword">match</span> isBufferedRefresh <span class="hljs-keyword">with</span>
<a id="L631"></a><span class="ln"> 631</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>())
<a id="L632"></a><span class="ln"> 632</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L633"></a><span class="ln"> 633</span>      <span class="hljs-keyword">let</span> withNarratives <span class="hljs-symbol">=</span>
<a id="L634"></a><span class="ln"> 634</span>        <span class="hljs-keyword">let</span> narratives <span class="hljs-symbol">=</span>
<a id="L635"></a><span class="ln"> 635</span>          <span class="hljs-keyword">match</span> refresh <span class="hljs-keyword">with</span>
<a id="L636"></a><span class="ln"> 636</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> changedEntries <span class="hljs-symbol">-&gt;</span>
<a id="L637"></a><span class="ln"> 637</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.applyFailureNarrativeChanges
<a id="L638"></a><span class="ln"> 638</span>              <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L639"></a><span class="ln"> 639</span>              lt.<span class="hljs-title">ChangedSymbols</span>
<a id="L640"></a><span class="ln"> 640</span>              []
<a id="L641"></a><span class="ln"> 641</span>              lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">Cached</span>.<span class="hljs-title">FailureNarratives</span>
<a id="L642"></a><span class="ln"> 642</span>              changedEntries
<a id="L643"></a><span class="ln"> 643</span>              withCache
<a id="L644"></a><span class="ln"> 644</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L645"></a><span class="ln"> 645</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.computeFailureNarratives
<a id="L646"></a><span class="ln"> 646</span>              <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span> lt.<span class="hljs-title">ChangedSymbols</span> [] lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">Cached</span>.<span class="hljs-title">FailureNarratives</span> withCache
<a id="L647"></a><span class="ln"> 647</span>        { withCache <span class="hljs-keyword">with</span> <span class="hljs-title">Cached</span> <span class="hljs-symbol">=</span> { withCache.<span class="hljs-title">Cached</span> <span class="hljs-keyword">with</span> <span class="hljs-title">FailureNarratives</span> <span class="hljs-symbol">=</span> narratives } }
<a id="L648"></a><span class="ln"> 648</span>      <span class="hljs-keyword">let</span> narrativesMs <span class="hljs-symbol">=</span>
<a id="L649"></a><span class="ln"> 649</span>        <span class="hljs-keyword">match</span> narrativesSw <span class="hljs-keyword">with</span>
<a id="L650"></a><span class="ln"> 650</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sw <span class="hljs-symbol">-&gt;</span>
<a id="L651"></a><span class="ln"> 651</span>          recordBufferedPhase <span class="hljs-title">Instrumentation</span>.liveTestingBufferedNarrativesMs sw
<a id="L652"></a><span class="ln"> 652</span>          sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>
<a id="L653"></a><span class="ln"> 653</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0.0</span>
<a id="L654"></a><span class="ln"> 654</span>      <span class="hljs-keyword">let</span> annotationsSw <span class="hljs-symbol">=</span>
<a id="L655"></a><span class="ln"> 655</span>        <span class="hljs-keyword">match</span> isBufferedRefresh <span class="hljs-keyword">with</span>
<a id="L656"></a><span class="ln"> 656</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>())
<a id="L657"></a><span class="ln"> 657</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L658"></a><span class="ln"> 658</span>      <span class="hljs-keyword">let</span> withAnnotations <span class="hljs-symbol">=</span> { withNarratives <span class="hljs-keyword">with</span> <span class="hljs-title">Cached</span> <span class="hljs-symbol">=</span> { withNarratives.<span class="hljs-title">Cached</span> <span class="hljs-keyword">with</span> <span class="hljs-title">EditorAnnotations</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.recomputeEditorAnnotations lt.<span class="hljs-title">ActiveFile</span> withNarratives } }
<a id="L659"></a><span class="ln"> 659</span>      <span class="hljs-keyword">let</span> annotationsMs <span class="hljs-symbol">=</span>
<a id="L660"></a><span class="ln"> 660</span>        <span class="hljs-keyword">match</span> annotationsSw <span class="hljs-keyword">with</span>
<a id="L661"></a><span class="ln"> 661</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sw <span class="hljs-symbol">-&gt;</span>
<a id="L662"></a><span class="ln"> 662</span>          recordBufferedPhase <span class="hljs-title">Instrumentation</span>.liveTestingBufferedAnnotationsMs sw
<a id="L663"></a><span class="ln"> 663</span>          sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>
<a id="L664"></a><span class="ln"> 664</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0.0</span>
<a id="L665"></a><span class="ln"> 665</span>      <span class="hljs-keyword">let</span> timings <span class="hljs-symbol">=</span>
<a id="L666"></a><span class="ln"> 666</span>        <span class="hljs-keyword">match</span> isBufferedRefresh <span class="hljs-keyword">with</span>
<a id="L667"></a><span class="ln"> 667</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L668"></a><span class="ln"> 668</span>          <span class="hljs-title">Some</span> {
<a id="L669"></a><span class="ln"> 669</span>            <span class="hljs-title">SummaryMs</span> <span class="hljs-symbol">=</span> summaryMs
<a id="L670"></a><span class="ln"> 670</span>            <span class="hljs-title">NarrativesMs</span> <span class="hljs-symbol">=</span> narrativesMs
<a id="L671"></a><span class="ln"> 671</span>            <span class="hljs-title">AnnotationsMs</span> <span class="hljs-symbol">=</span> annotationsMs
<a id="L672"></a><span class="ln"> 672</span>          }
<a id="L673"></a><span class="ln"> 673</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L674"></a><span class="ln"> 674</span>      { lt <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> withAnnotations }, timings
<a id="L675"></a><span class="ln"> 675</span>  
<a id="L676"></a><span class="ln"> 676</span>    <span class="hljs-comment">/// Every LiveTestState mutation that affects test lifecycle MUST finalize cached</span>
<a id="L677"></a><span class="ln"> 677</span>    <span class="hljs-comment">/// live-testing views. Most mutations need a full status recompute; a few hot paths</span>
<a id="L678"></a><span class="ln"> 678</span>    <span class="hljs-comment">/// can reuse incrementally prepared StatusEntries and only refresh the cached views.</span>
<a id="L679"></a><span class="ln"> 679</span>    <span class="hljs-keyword">let</span> recomputeStatuses (lt<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>) (updateState<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>) <span class="hljs-symbol">=</span>
<a id="L680"></a><span class="ln"> 680</span>      updateState lt.<span class="hljs-title">TestState</span>
<a id="L681"></a><span class="ln"> 681</span>      <span class="hljs-symbol">|&gt;</span> finalizeLiveTestingState <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">Recompute</span> lt
<a id="L682"></a><span class="ln"> 682</span>      <span class="hljs-symbol">|&gt;</span> fst
<a id="L683"></a><span class="ln"> 683</span>  
<a id="L684"></a><span class="ln"> 684</span>    <span class="hljs-keyword">let</span> refreshStatusesKeepingEntries
<a id="L685"></a><span class="ln"> 685</span>      (lt<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L686"></a><span class="ln"> 686</span>      (updateState<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>)
<a id="L687"></a><span class="ln"> 687</span>      <span class="hljs-symbol">=</span>
<a id="L688"></a><span class="ln"> 688</span>      updateState lt.<span class="hljs-title">TestState</span>
<a id="L689"></a><span class="ln"> 689</span>      <span class="hljs-symbol">|&gt;</span> finalizeLiveTestingState <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">KeepExisting</span> lt
<a id="L690"></a><span class="ln"> 690</span>      <span class="hljs-symbol">|&gt;</span> fst
<a id="L691"></a><span class="ln"> 691</span>  
<a id="L692"></a><span class="ln"> 692</span>    <span class="hljs-keyword">let</span> refreshStatusesForChangedIds
<a id="L693"></a><span class="ln"> 693</span>      (lt<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L694"></a><span class="ln"> 694</span>      (changedIds<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span><span class="hljs-symbol">&gt;</span>)
<a id="L695"></a><span class="ln"> 695</span>      (updateState<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>)
<a id="L696"></a><span class="ln"> 696</span>      <span class="hljs-symbol">=</span>
<a id="L697"></a><span class="ln"> 697</span>      <span class="hljs-keyword">let</span> priorState <span class="hljs-symbol">=</span> lt.<span class="hljs-title">TestState</span>
<a id="L698"></a><span class="ln"> 698</span>      <span class="hljs-keyword">let</span> updatedState <span class="hljs-symbol">=</span> updateState priorState
<a id="L699"></a><span class="ln"> 699</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Set</span>.isEmpty changedIds, <span class="hljs-title">Array</span>.isEmpty priorState.<span class="hljs-title">StatusIndex</span>.<span class="hljs-title">Entries</span> <span class="hljs-keyword">with</span>
<a id="L700"></a><span class="ln"> 700</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L701"></a><span class="ln"> 701</span>        finalizeLiveTestingState
<a id="L702"></a><span class="ln"> 702</span>          <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">KeepExisting</span>
<a id="L703"></a><span class="ln"> 703</span>          lt
<a id="L704"></a><span class="ln"> 704</span>          updatedState
<a id="L705"></a><span class="ln"> 705</span>        <span class="hljs-symbol">|&gt;</span> fst
<a id="L706"></a><span class="ln"> 706</span>      <span class="hljs-symbol">|</span> _, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L707"></a><span class="ln"> 707</span>        finalizeLiveTestingState
<a id="L708"></a><span class="ln"> 708</span>          <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">Recompute</span>
<a id="L709"></a><span class="ln"> 709</span>          lt
<a id="L710"></a><span class="ln"> 710</span>          updatedState
<a id="L711"></a><span class="ln"> 711</span>        <span class="hljs-symbol">|&gt;</span> fst
<a id="L712"></a><span class="ln"> 712</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L713"></a><span class="ln"> 713</span>        <span class="hljs-keyword">let</span> patchedState, changedEntries <span class="hljs-symbol">=</span>
<a id="L714"></a><span class="ln"> 714</span>          <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.patchStatusEntriesForChangedIds
<a id="L715"></a><span class="ln"> 715</span>            priorState
<a id="L716"></a><span class="ln"> 716</span>            updatedState
<a id="L717"></a><span class="ln"> 717</span>            changedIds
<a id="L718"></a><span class="ln"> 718</span>        finalizeLiveTestingState
<a id="L719"></a><span class="ln"> 719</span>          (<span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> changedEntries)
<a id="L720"></a><span class="ln"> 720</span>          lt
<a id="L721"></a><span class="ln"> 721</span>          patchedState
<a id="L722"></a><span class="ln"> 722</span>        <span class="hljs-symbol">|&gt;</span> fst
<a id="L723"></a><span class="ln"> 723</span>  
<a id="L724"></a><span class="ln"> 724</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> activeLiveTestingSessionId (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">=</span>
<a id="L725"></a><span class="ln"> 725</span>      <span class="hljs-title">ActiveSession</span>.sessionId model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>
<a id="L726"></a><span class="ln"> 726</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">SessionId</span>.value
<a id="L727"></a><span class="ln"> 727</span>  
<a id="L728"></a><span class="ln"> 728</span>    <span class="hljs-comment">// Resolution of &quot;which cycle does this session own&quot; is shared with the read</span>
<a id="L729"></a><span class="ln"> 729</span>    <span class="hljs-comment">// side (`SageFsModel.tryResolveLiveTestingTarget`/`cycleForSession`) — one</span>
<a id="L730"></a><span class="ln"> 730</span>    <span class="hljs-comment">// source of truth for where a session&#39;s live-testing state lives.</span>
<a id="L731"></a><span class="ln"> 731</span>  
<a id="L732"></a><span class="ln"> 732</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> setLiveTestingState
<a id="L733"></a><span class="ln"> 733</span>      (target<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>)
<a id="L734"></a><span class="ln"> 734</span>      (cycle<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L735"></a><span class="ln"> 735</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L736"></a><span class="ln"> 736</span>      <span class="hljs-symbol">=</span>
<a id="L737"></a><span class="ln"> 737</span>      <span class="hljs-keyword">match</span> target <span class="hljs-keyword">with</span>
<a id="L738"></a><span class="ln"> 738</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span> <span class="hljs-symbol">-&gt;</span>
<a id="L739"></a><span class="ln"> 739</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> cycle }
<a id="L740"></a><span class="ln"> 740</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Background</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L741"></a><span class="ln"> 741</span>        { model <span class="hljs-keyword">with</span>
<a id="L742"></a><span class="ln"> 742</span>            <span class="hljs-title">PerSessionLiveTesting</span> <span class="hljs-symbol">=</span>
<a id="L743"></a><span class="ln"> 743</span>              model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L744"></a><span class="ln"> 744</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sid cycle }
<a id="L745"></a><span class="ln"> 745</span>  
<a id="L746"></a><span class="ln"> 746</span>    <span class="hljs-comment">/// Whether live testing is on for a session, read from that session&#39;s OWN cycle wherever it</span>
<a id="L747"></a><span class="ln"> 747</span>    <span class="hljs-comment">/// lives (Primary or its background slot). Never from the primary cycle on its behalf.</span>
<a id="L748"></a><span class="ln"> 748</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> sessionActivation (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>) <span class="hljs-symbol">=</span>
<a id="L749"></a><span class="ln"> 749</span>      (<span class="hljs-title">SageFsModel</span>.cycleForSession (<span class="hljs-title">SessionId</span>.value sessionId) model).<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span>
<a id="L750"></a><span class="ln"> 750</span>  
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-comment">/// The sessions as the live-testing router sees them: where each lives, and whether the cohort made it to verify landings.</span>
<a id="L752"></a><span class="ln"> 752</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> liveTestRoots (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">SessionRoot</span> list <span class="hljs-symbol">=</span>
<a id="L753"></a><span class="ln"> 753</span>      model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L754"></a><span class="ln"> 754</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L755"></a><span class="ln"> 755</span>        { <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">Id</span>
<a id="L756"></a><span class="ln"> 756</span>          <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">WorkingDirectory</span>
<a id="L757"></a><span class="ln"> 757</span>          <span class="hljs-title">Purpose</span> <span class="hljs-symbol">=</span>
<a id="L758"></a><span class="ln"> 758</span>            (<span class="hljs-keyword">match</span> <span class="hljs-title">Set</span>.contains (<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>) model.<span class="hljs-title">VerifyingSessions</span> <span class="hljs-keyword">with</span>
<a id="L759"></a><span class="ln"> 759</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">SessionPurpose</span>.<span class="hljs-title">Verifying</span>
<a id="L760"></a><span class="ln"> 760</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">SessionPurpose</span>.<span class="hljs-title">Working</span>) })
<a id="L761"></a><span class="ln"> 761</span>  
<a id="L762"></a><span class="ln"> 762</span>    <span class="hljs-comment">/// Whether a session&#39;s file watcher should exist: the primary cycle is on (the global enable) or the session&#39;s own is.</span>
<a id="L763"></a><span class="ln"> 763</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> watchingActivation (sessionId<span class="hljs-symbol">:</span> string) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">=</span>
<a id="L764"></a><span class="ln"> 764</span>      <span class="hljs-title">LiveTestFileRouting</span>.eitherOn
<a id="L765"></a><span class="ln"> 765</span>        model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span>
<a id="L766"></a><span class="ln"> 766</span>        (<span class="hljs-title">SageFsModel</span>.cycleForSession sessionId model).<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span>
<a id="L767"></a><span class="ln"> 767</span>  
<a id="L768"></a><span class="ln"> 768</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryUpdateLiveTestingState
<a id="L769"></a><span class="ln"> 769</span>      (targetSession<span class="hljs-symbol">:</span> string option)
<a id="L770"></a><span class="ln"> 770</span>      (updateCycle<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span> <span class="hljs-symbol">*</span> &#39;result)
<a id="L771"></a><span class="ln"> 771</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L772"></a><span class="ln"> 772</span>      <span class="hljs-symbol">=</span>
<a id="L773"></a><span class="ln"> 773</span>      <span class="hljs-comment">// Auto-vivifies (roast UX-6 keystone) — see resolveOrCreateLiveTestingTarget.</span>
<a id="L774"></a><span class="ln"> 774</span>      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.resolveOrCreateLiveTestingTarget targetSession model
<a id="L775"></a><span class="ln"> 775</span>      <span class="hljs-keyword">let</span> current <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.cycleFor target model
<a id="L776"></a><span class="ln"> 776</span>      <span class="hljs-keyword">let</span> cycle&#39;, result <span class="hljs-symbol">=</span> updateCycle current
<a id="L777"></a><span class="ln"> 777</span>      setLiveTestingState target cycle&#39; model, <span class="hljs-title">Some</span> result
<a id="L778"></a><span class="ln"> 778</span>  
<a id="L779"></a><span class="ln"> 779</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> retagRequestFcsTypeCheck
<a id="L780"></a><span class="ln"> 780</span>      (targetSession<span class="hljs-symbol">:</span> string option)
<a id="L781"></a><span class="ln"> 781</span>      (effect<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>)
<a id="L782"></a><span class="ln"> 782</span>      <span class="hljs-symbol">=</span>
<a id="L783"></a><span class="ln"> 783</span>      <span class="hljs-keyword">match</span> effect <span class="hljs-keyword">with</span>
<a id="L784"></a><span class="ln"> 784</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RequestFcsTypeCheck</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L785"></a><span class="ln"> 785</span>        <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RequestFcsTypeCheck</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> targetSession }
<a id="L786"></a><span class="ln"> 786</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L787"></a><span class="ln"> 787</span>        effect
<a id="L788"></a><span class="ln"> 788</span>  
<a id="L789"></a><span class="ln"> 789</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cycleTickChanged
<a id="L790"></a><span class="ln"> 790</span>      (original<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L791"></a><span class="ln"> 791</span>      (updated<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L792"></a><span class="ln"> 792</span>      (effects<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span> list)
<a id="L793"></a><span class="ln"> 793</span>      <span class="hljs-symbol">=</span>
<a id="L794"></a><span class="ln"> 794</span>      <span class="hljs-keyword">not</span> effects.<span class="hljs-title">IsEmpty</span>
<a id="L795"></a><span class="ln"> 795</span>      <span class="hljs-symbol">||</span> <span class="hljs-keyword">not</span> (obj.<span class="hljs-title">ReferenceEquals</span>(updated, original))
<a id="L796"></a><span class="ln"> 796</span>  
<a id="L797"></a><span class="ln"> 797</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pendingRebuildCancellationEffects
<a id="L798"></a><span class="ln"> 798</span>      (cycle<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L799"></a><span class="ln"> 799</span>      <span class="hljs-symbol">=</span>
<a id="L800"></a><span class="ln"> 800</span>      cycle
<a id="L801"></a><span class="ln"> 801</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.pendingRebuildCancellationEffect
<a id="L802"></a><span class="ln"> 802</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.toList
<a id="L803"></a><span class="ln"> 803</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L804"></a><span class="ln"> 804</span>  
<a id="L805"></a><span class="ln"> 805</span>    <span class="hljs-comment">/// Run `edit` on the cycle at `target`. Returns the same model when the edit changed nothing.</span>
<a id="L806"></a><span class="ln"> 806</span>    <span class="hljs-comment">/// A real change cancels the rebuild that cycle had pending, because it was about older text.</span>
<a id="L807"></a><span class="ln"> 807</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> editCycleAt
<a id="L808"></a><span class="ln"> 808</span>      (target<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>)
<a id="L809"></a><span class="ln"> 809</span>      (edit<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>)
<a id="L810"></a><span class="ln"> 810</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L811"></a><span class="ln"> 811</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L812"></a><span class="ln"> 812</span>      <span class="hljs-keyword">let</span> current <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.cycleFor target model
<a id="L813"></a><span class="ln"> 813</span>      <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span> edit current
<a id="L814"></a><span class="ln"> 814</span>      <span class="hljs-keyword">match</span> obj.<span class="hljs-title">ReferenceEquals</span>(cycle&#39;, current) <span class="hljs-keyword">with</span>
<a id="L815"></a><span class="ln"> 815</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L816"></a><span class="ln"> 816</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> setLiveTestingState target cycle&#39; model, pendingRebuildCancellationEffects current
<a id="L817"></a><span class="ln"> 817</span>  
<a id="L818"></a><span class="ln"> 818</span>    <span class="hljs-comment">/// Drop a gone or stopped session&#39;s live-testing state (see `SessionTestAttribution.retire`).</span>
<a id="L819"></a><span class="ln"> 819</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> retireSessionLiveTesting (sessionId<span class="hljs-symbol">:</span> string) (newActive<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveSession</span>) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">=</span>
<a id="L820"></a><span class="ln"> 820</span>      <span class="hljs-title">SessionTestAttribution</span>.retire sessionId (<span class="hljs-title">ActiveSession</span>.sessionId newActive <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">SessionId</span>.value) model.<span class="hljs-title">LiveTesting</span> model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L821"></a><span class="ln"> 821</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> (primary, background) <span class="hljs-symbol">-&gt;</span> { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> primary; <span class="hljs-title">PerSessionLiveTesting</span> <span class="hljs-symbol">=</span> background })
<a id="L822"></a><span class="ln"> 822</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue model
<a id="L823"></a><span class="ln"> 823</span>  
<a id="L824"></a><span class="ln"> 824</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> switchActiveLiveTestingState
<a id="L825"></a><span class="ln"> 825</span>      (fromId<span class="hljs-symbol">:</span> string option)
<a id="L826"></a><span class="ln"> 826</span>      (toId<span class="hljs-symbol">:</span> string)
<a id="L827"></a><span class="ln"> 827</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L828"></a><span class="ln"> 828</span>      <span class="hljs-symbol">=</span>
<a id="L829"></a><span class="ln"> 829</span>      <span class="hljs-comment">// With no active pointer, Primary may still hold a session&#39;s data (the</span>
<a id="L830"></a><span class="ln"> 830</span>      <span class="hljs-comment">// first session to write with nobody viewing); its single owner (see</span>
<a id="L831"></a><span class="ln"> 831</span>      <span class="hljs-comment">// `tryResolveLiveTestingTarget`) is the session to PARK. Without this a</span>
<a id="L832"></a><span class="ln"> 832</span>      <span class="hljs-comment">// switch made while nothing was active dropped that session&#39;s discovery,</span>
<a id="L833"></a><span class="ln"> 833</span>      <span class="hljs-comment">// which is the same wipe the pre-9a73197a landing performer triggered.</span>
<a id="L834"></a><span class="ln"> 834</span>      <span class="hljs-keyword">let</span> currentActiveId <span class="hljs-symbol">=</span>
<a id="L835"></a><span class="ln"> 835</span>        activeLiveTestingSessionId model
<a id="L836"></a><span class="ln"> 836</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse fromId
<a id="L837"></a><span class="ln"> 837</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>)
<a id="L838"></a><span class="ln"> 838</span>  
<a id="L839"></a><span class="ln"> 839</span>      <span class="hljs-keyword">match</span> currentActiveId <span class="hljs-keyword">with</span>
<a id="L840"></a><span class="ln"> 840</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> current <span class="hljs-keyword">when</span> current <span class="hljs-symbol">=</span> toId <span class="hljs-symbol">-&gt;</span>
<a id="L841"></a><span class="ln"> 841</span>        model
<a id="L842"></a><span class="ln"> 842</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L843"></a><span class="ln"> 843</span>        <span class="hljs-keyword">let</span> promotedState <span class="hljs-symbol">=</span>
<a id="L844"></a><span class="ln"> 844</span>          model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L845"></a><span class="ln"> 845</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind toId
<a id="L846"></a><span class="ln"> 846</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.empty
<a id="L847"></a><span class="ln"> 847</span>  
<a id="L848"></a><span class="ln"> 848</span>        <span class="hljs-keyword">let</span> parkedBackground <span class="hljs-symbol">=</span>
<a id="L849"></a><span class="ln"> 849</span>          model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L850"></a><span class="ln"> 850</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.remove toId
<a id="L851"></a><span class="ln"> 851</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> background <span class="hljs-symbol">-&gt;</span>
<a id="L852"></a><span class="ln"> 852</span>            <span class="hljs-keyword">match</span> currentActiveId <span class="hljs-keyword">with</span>
<a id="L853"></a><span class="ln"> 853</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> current <span class="hljs-keyword">when</span> current <span class="hljs-symbol">&lt;&gt;</span> toId <span class="hljs-symbol">-&gt;</span>
<a id="L854"></a><span class="ln"> 854</span>              background <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add current model.<span class="hljs-title">LiveTesting</span>
<a id="L855"></a><span class="ln"> 855</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L856"></a><span class="ln"> 856</span>              background
<a id="L857"></a><span class="ln"> 857</span>  
<a id="L858"></a><span class="ln"> 858</span>        { model <span class="hljs-keyword">with</span>
<a id="L859"></a><span class="ln"> 859</span>            <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> promotedState
<a id="L860"></a><span class="ln"> 860</span>            <span class="hljs-title">PerSessionLiveTesting</span> <span class="hljs-symbol">=</span> parkedBackground }
<a id="L861"></a><span class="ln"> 861</span>  
<a id="L862"></a><span class="ln"> 862</span>    <span class="hljs-comment">// ── Confirming an evaluated run against a real build ────────────────────────────────────────────────</span>
<a id="L863"></a><span class="ln"> 863</span>    <span class="hljs-comment">// A keystroke&#39;s tests run against code the live session EVALUATED. Every row says which kind of code</span>
<a id="L864"></a><span class="ln"> 864</span>    <span class="hljs-comment">// produced its verdict, and an evaluated verdict is confirmed (or contradicted) by a real build once the</span>
<a id="L865"></a><span class="ln"> 865</span>    <span class="hljs-comment">// editing has gone quiet. The decision is the pure `BuildConfirmation.step`; this is only the wiring.</span>
<a id="L866"></a><span class="ln"> 866</span>  
<a id="L867"></a><span class="ln"> 867</span>    <span class="hljs-comment">/// Carry out what a confirmation step asked for: mark the rows it names, and hand the world the effects it</span>
<a id="L868"></a><span class="ln"> 868</span>    <span class="hljs-comment">/// cannot do itself. The run against a finished build is an ordinary run effect, with the basis recorded first.</span>
<a id="L869"></a><span class="ln"> 869</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> applyConfirmation
<a id="L870"></a><span class="ln"> 870</span>      (sessionId<span class="hljs-symbol">:</span> string)
<a id="L871"></a><span class="ln"> 871</span>      (effects<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEffect</span> list)
<a id="L872"></a><span class="ln"> 872</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L873"></a><span class="ln"> 873</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L874"></a><span class="ln"> 874</span>      effects
<a id="L875"></a><span class="ln"> 875</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L876"></a><span class="ln"> 876</span>        (<span class="hljs-keyword">fun</span> (current<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>, emitted<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsEffect</span> list) effect <span class="hljs-symbol">-&gt;</span>
<a id="L877"></a><span class="ln"> 877</span>          <span class="hljs-keyword">match</span> effect <span class="hljs-keyword">with</span>
<a id="L878"></a><span class="ln"> 878</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEffect</span>.<span class="hljs-title">Mark</span> (_, marks) <span class="hljs-symbol">-&gt;</span>
<a id="L879"></a><span class="ln"> 879</span>            <span class="hljs-keyword">let</span> changed <span class="hljs-symbol">=</span> marks <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.keys <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L880"></a><span class="ln"> 880</span>            <span class="hljs-keyword">let</span> marked, _ <span class="hljs-symbol">=</span>
<a id="L881"></a><span class="ln"> 881</span>              tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L882"></a><span class="ln"> 882</span>                refreshStatusesForChangedIds cycle changed (<span class="hljs-keyword">fun</span> state <span class="hljs-symbol">-&gt;</span>
<a id="L883"></a><span class="ln"> 883</span>                  { state <span class="hljs-keyword">with</span>
<a id="L884"></a><span class="ln"> 884</span>                      <span class="hljs-title">Provenances</span> <span class="hljs-symbol">=</span> marks <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.fold (<span class="hljs-keyword">fun</span> all id mark <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add id mark all) state.<span class="hljs-title">Provenances</span> }),
<a id="L885"></a><span class="ln"> 885</span>                ()) current
<a id="L886"></a><span class="ln"> 886</span>            marked, emitted
<a id="L887"></a><span class="ln"> 887</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEffect</span>.<span class="hljs-title">RunAgainstBuild</span> (generation, tests, target) <span class="hljs-symbol">-&gt;</span>
<a id="L888"></a><span class="ln"> 888</span>            <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofList tests
<a id="L889"></a><span class="ln"> 889</span>            <span class="hljs-keyword">let</span> running, planned <span class="hljs-symbol">=</span>
<a id="L890"></a><span class="ln"> 890</span>              tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L891"></a><span class="ln"> 891</span>                <span class="hljs-keyword">let</span> toRun <span class="hljs-symbol">=</span> cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> tc <span class="hljs-symbol">-&gt;</span> wanted.<span class="hljs-title">Contains</span> tc.<span class="hljs-title">Id</span>)
<a id="L892"></a><span class="ln"> 892</span>                <span class="hljs-keyword">let</span> sessionMaps <span class="hljs-symbol">=</span>
<a id="L893"></a><span class="ln"> 893</span>                  cycle.<span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sessionId <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue [<span class="hljs-symbol">||</span>]
<a id="L894"></a><span class="ln"> 894</span>                { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">RunBasis</span> <span class="hljs-symbol">=</span> (<span class="hljs-keyword">match</span> cycle.<span class="hljs-title">Confirmation</span>.<span class="hljs-title">Phase</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationPhase</span>.<span class="hljs-title">RunningBuilt</span>(confirmation, runningGeneration) <span class="hljs-keyword">when</span> runningGeneration <span class="hljs-symbol">=</span> generation <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">ConfirmingBuild</span>(generation, confirmation.<span class="hljs-title">Content</span>) <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationPhase</span>.<span class="hljs-title">Idle</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationPhase</span>.<span class="hljs-title">Quiet</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationPhase</span>.<span class="hljs-title">Building</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationPhase</span>.<span class="hljs-title">RunningBuilt</span> _ <span class="hljs-symbol">-&gt;</span> cycle.<span class="hljs-title">RunBasis</span>) },
<a id="L895"></a><span class="ln"> 895</span>                (toRun, sessionMaps)) current
<a id="L896"></a><span class="ln"> 896</span>            <span class="hljs-keyword">let</span> toRun, sessionMaps <span class="hljs-symbol">=</span> planned <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue ([<span class="hljs-symbol">||</span>], [<span class="hljs-symbol">||</span>])
<a id="L897"></a><span class="ln"> 897</span>            <span class="hljs-comment">// A throwaway worker instrumented its own copy, so its run carries no maps and reports no coverage.</span>
<a id="L898"></a><span class="ln"> 898</span>            <span class="hljs-keyword">let</span> request <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunRequest</span> <span class="hljs-symbol">=</span>
<a id="L899"></a><span class="ln"> 899</span>              { <span class="hljs-title">Tests</span> <span class="hljs-symbol">=</span> toRun; <span class="hljs-title">Trigger</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">ExplicitRun</span>; <span class="hljs-title">TreeSitterElapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>; <span class="hljs-title">FcsElapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> sessionId
<a id="L900"></a><span class="ln"> 900</span>                <span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">=</span> (<span class="hljs-keyword">match</span> target <span class="hljs-keyword">with</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTarget</span>.<span class="hljs-title">Throwaway</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>] <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTarget</span>.<span class="hljs-title">SessionWorker</span> <span class="hljs-symbol">-&gt;</span> sessionMaps) }
<a id="L901"></a><span class="ln"> 901</span>            <span class="hljs-keyword">let</span> run <span class="hljs-symbol">=</span>
<a id="L902"></a><span class="ln"> 902</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty toRun <span class="hljs-keyword">with</span>
<a id="L903"></a><span class="ln"> 903</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L904"></a><span class="ln"> 904</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L905"></a><span class="ln"> 905</span>                <span class="hljs-keyword">match</span> target <span class="hljs-keyword">with</span>
<a id="L906"></a><span class="ln"> 906</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTarget</span>.<span class="hljs-title">Throwaway</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">RunInThrowaway</span> (sessionId, generation, request) ]
<a id="L907"></a><span class="ln"> 907</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTarget</span>.<span class="hljs-title">SessionWorker</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunAffectedTests</span> request) ]
<a id="L908"></a><span class="ln"> 908</span>            running, emitted <span class="hljs-symbol">@</span> [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Confirm</span> (sessionId, effect) ] <span class="hljs-symbol">@</span> run
<a id="L909"></a><span class="ln"> 909</span>          <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> current, emitted <span class="hljs-symbol">@</span> [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Confirm</span> (sessionId, other) ])
<a id="L910"></a><span class="ln"> 910</span>        (model, [])
<a id="L911"></a><span class="ln"> 911</span>  
<a id="L912"></a><span class="ln"> 912</span>    <span class="hljs-comment">/// A run just finished. If it ran against evaluated code, the evaluated verdicts are what a real build is</span>
<a id="L913"></a><span class="ln"> 913</span>    <span class="hljs-comment">/// asked to confirm; if it ran against a confirming build, the build has now answered.</span>
<a id="L914"></a><span class="ln"> 914</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> confirmFinishedRun (sessionId<span class="hljs-symbol">:</span> string option) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L915"></a><span class="ln"> 915</span>      <span class="hljs-keyword">let</span> stepped, outcome <span class="hljs-symbol">=</span>
<a id="L916"></a><span class="ln"> 916</span>        tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L917"></a><span class="ln"> 917</span>          <span class="hljs-keyword">let</span> owner <span class="hljs-symbol">=</span>
<a id="L918"></a><span class="ln"> 918</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId cycle.<span class="hljs-title">TestState</span>
<a id="L919"></a><span class="ln"> 919</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse sessionId
<a id="L920"></a><span class="ln"> 920</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L921"></a><span class="ln"> 921</span>          <span class="hljs-keyword">let</span> event <span class="hljs-symbol">=</span>
<a id="L922"></a><span class="ln"> 922</span>            <span class="hljs-keyword">match</span> cycle.<span class="hljs-title">RunBasis</span> <span class="hljs-keyword">with</span>
<a id="L923"></a><span class="ln"> 923</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">Compiled</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">FinishedEvaluated</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ValueNone</span>
<a id="L924"></a><span class="ln"> 924</span>            <span class="hljs-comment">// A session the landing gate drives is never confirmed by a build of its own: the gate runs its files itself.</span>
<a id="L925"></a><span class="ln"> 925</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">Evaluated</span> _ <span class="hljs-keyword">when</span> <span class="hljs-title">Set</span>.contains owner model.<span class="hljs-title">VerifyingSessions</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ValueNone</span>
<a id="L926"></a><span class="ln"> 926</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">Evaluated</span> (content, tests) <span class="hljs-symbol">-&gt;</span>
<a id="L927"></a><span class="ln"> 927</span>              <span class="hljs-title">ValueSome</span> (
<a id="L928"></a><span class="ln"> 928</span>                <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEvent</span>.<span class="hljs-title">EvaluatedRunFinished</span>
<a id="L929"></a><span class="ln"> 929</span>                  { <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span> content
<a id="L930"></a><span class="ln"> 930</span>                    <span class="hljs-title">File</span> <span class="hljs-symbol">=</span> cycle.<span class="hljs-title">ActiveFile</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L931"></a><span class="ln"> 931</span>                    <span class="hljs-title">Evaluated</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunVerdict</span>.ofTests tests cycle.<span class="hljs-title">TestState</span> })
<a id="L932"></a><span class="ln"> 932</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">ConfirmingBuild</span>(generation, _) <span class="hljs-symbol">-&gt;</span>
<a id="L933"></a><span class="ln"> 933</span>              <span class="hljs-keyword">match</span> cycle.<span class="hljs-title">Confirmation</span>.<span class="hljs-title">Phase</span> <span class="hljs-keyword">with</span>
<a id="L934"></a><span class="ln"> 934</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationPhase</span>.<span class="hljs-title">RunningBuilt</span> (confirmation, running) <span class="hljs-keyword">when</span> running <span class="hljs-symbol">=</span> generation <span class="hljs-symbol">-&gt;</span>
<a id="L935"></a><span class="ln"> 935</span>                <span class="hljs-title">ValueSome</span> (
<a id="L936"></a><span class="ln"> 936</span>                  <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEvent</span>.<span class="hljs-title">BuiltRunFinished</span>
<a id="L937"></a><span class="ln"> 937</span>                    (generation, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunVerdict</span>.ofTests (<span class="hljs-title">Map</span>.keys confirmation.<span class="hljs-title">Evaluated</span>) cycle.<span class="hljs-title">TestState</span>))
<a id="L938"></a><span class="ln"> 938</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ValueNone</span>
<a id="L939"></a><span class="ln"> 939</span>          <span class="hljs-keyword">match</span> event <span class="hljs-keyword">with</span>
<a id="L940"></a><span class="ln"> 940</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ValueNone</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.finishRun cycle, ([], owner)
<a id="L941"></a><span class="ln"> 941</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ValueSome</span> event <span class="hljs-symbol">-&gt;</span>
<a id="L942"></a><span class="ln"> 942</span>            <span class="hljs-keyword">let</span> machine, effects <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">BuildConfirmation</span>.step cycle.<span class="hljs-title">Confirmation</span> event
<a id="L943"></a><span class="ln"> 943</span>            { <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.finishRun cycle <span class="hljs-keyword">with</span> <span class="hljs-title">Confirmation</span> <span class="hljs-symbol">=</span> machine }, (effects, owner)) model
<a id="L944"></a><span class="ln"> 944</span>      <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L945"></a><span class="ln"> 945</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (effects, owner) <span class="hljs-symbol">-&gt;</span> applyConfirmation owner effects stepped
<a id="L946"></a><span class="ln"> 946</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L947"></a><span class="ln"> 947</span>  
<a id="L948"></a><span class="ln"> 948</span>    <span class="hljs-comment">/// A run just finished: when it ran against anything but compiled binaries, there is something to confirm</span>
<a id="L949"></a><span class="ln"> 949</span>    <span class="hljs-comment">/// or to judge. Every ordinary run is Compiled and returns the model as it came.</span>
<a id="L950"></a><span class="ln"> 950</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> completeRunBasis (sessionId<span class="hljs-symbol">:</span> string option) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L951"></a><span class="ln"> 951</span>      <span class="hljs-keyword">let</span> basisBefore <span class="hljs-symbol">=</span>
<a id="L952"></a><span class="ln"> 952</span>        <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L953"></a><span class="ln"> 953</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">SageFsModel</span>.cycleForSession sid model).<span class="hljs-title">RunBasis</span>
<a id="L954"></a><span class="ln"> 954</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>
<a id="L955"></a><span class="ln"> 955</span>      <span class="hljs-keyword">match</span> basisBefore <span class="hljs-keyword">with</span>
<a id="L956"></a><span class="ln"> 956</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">Compiled</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L957"></a><span class="ln"> 957</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> confirmFinishedRun sessionId model
<a id="L958"></a><span class="ln"> 958</span>  
<a id="L959"></a><span class="ln"> 959</span>    <span class="hljs-comment">/// One step of the confirmation machine of a session, from outside the run (the quiet window ending, a build</span>
<a id="L960"></a><span class="ln"> 960</span>    <span class="hljs-comment">/// answering, a deadline passing, a newer buffer arriving).</span>
<a id="L961"></a><span class="ln"> 961</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stepConfirmation
<a id="L962"></a><span class="ln"> 962</span>      (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L963"></a><span class="ln"> 963</span>      (event<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEvent</span>)
<a id="L964"></a><span class="ln"> 964</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L965"></a><span class="ln"> 965</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L966"></a><span class="ln"> 966</span>      <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span>
<a id="L967"></a><span class="ln"> 967</span>        <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L968"></a><span class="ln"> 968</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">SageFsModel</span>.cycleForSession sid model).<span class="hljs-title">Confirmation</span>
<a id="L969"></a><span class="ln"> 969</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">Confirmation</span>
<a id="L970"></a><span class="ln"> 970</span>      <span class="hljs-keyword">let</span> machine, effects <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">BuildConfirmation</span>.step before event
<a id="L971"></a><span class="ln"> 971</span>      <span class="hljs-comment">// Nothing to do is the common case (every keystroke asks): the model is returned as it came.</span>
<a id="L972"></a><span class="ln"> 972</span>      <span class="hljs-keyword">match</span> obj.<span class="hljs-title">ReferenceEquals</span>(machine, before) <span class="hljs-keyword">with</span>
<a id="L973"></a><span class="ln"> 973</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L974"></a><span class="ln"> 974</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L975"></a><span class="ln"> 975</span>        <span class="hljs-keyword">let</span> stepped, owner <span class="hljs-symbol">=</span>
<a id="L976"></a><span class="ln"> 976</span>          tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L977"></a><span class="ln"> 977</span>            { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">Confirmation</span> <span class="hljs-symbol">=</span> machine },
<a id="L978"></a><span class="ln"> 978</span>            (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId cycle.<span class="hljs-title">TestState</span>
<a id="L979"></a><span class="ln"> 979</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse sessionId
<a id="L980"></a><span class="ln"> 980</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>)) model
<a id="L981"></a><span class="ln"> 981</span>        applyConfirmation (owner <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>) effects stepped
<a id="L982"></a><span class="ln"> 982</span>  
<a id="L983"></a><span class="ln"> 983</span>    <span class="hljs-comment">/// A buffer arrived: a build of any other text is not worth finishing. Quiet when there is nothing to stop.</span>
<a id="L984"></a><span class="ln"> 984</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> confirmContentEdited
<a id="L985"></a><span class="ln"> 985</span>      (targetSession<span class="hljs-symbol">:</span> string option)
<a id="L986"></a><span class="ln"> 986</span>      (content<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">AnalysisIdentity</span>)
<a id="L987"></a><span class="ln"> 987</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L988"></a><span class="ln"> 988</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">=</span>
<a id="L989"></a><span class="ln"> 989</span>      <span class="hljs-keyword">let</span> stepped, effects <span class="hljs-symbol">=</span> stepConfirmation targetSession (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ConfirmationEvent</span>.<span class="hljs-title">ContentEdited</span> content) model
<a id="L990"></a><span class="ln"> 990</span>      effects, stepped
<a id="L991"></a><span class="ln"> 991</span>  
<a id="L992"></a><span class="ln"> 992</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> applyBufferedTestResults
<a id="L993"></a><span class="ln"> 993</span>      (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L994"></a><span class="ln"> 994</span>      (batches<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array list)
<a id="L995"></a><span class="ln"> 995</span>      (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>)
<a id="L996"></a><span class="ln"> 996</span>      <span class="hljs-symbol">=</span>
<a id="L997"></a><span class="ln"> 997</span>      <span class="hljs-keyword">let</span> nonEmptyBatches <span class="hljs-symbol">=</span>
<a id="L998"></a><span class="ln"> 998</span>        batches <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> batch <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Array</span>.isEmpty batch))
<a id="L999"></a><span class="ln"> 999</span>      <span class="hljs-keyword">match</span> nonEmptyBatches <span class="hljs-keyword">with</span>
<a id="L1000"></a><span class="ln">1000</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L1001"></a><span class="ln">1001</span>        model, []
<a id="L1002"></a><span class="ln">1002</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1003"></a><span class="ln">1003</span>        <span class="hljs-keyword">let</span> applySw <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L1004"></a><span class="ln">1004</span>        <span class="hljs-keyword">let</span> mergeSw <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L1005"></a><span class="ln">1005</span>        <span class="hljs-comment">// Merge into the TARGET session&#39;s own cycle — never the shared primary</span>
<a id="L1006"></a><span class="ln">1006</span>        <span class="hljs-comment">// unconditionally — so two sessions&#39; results (even for colliding TestIds</span>
<a id="L1007"></a><span class="ln">1007</span>        <span class="hljs-comment">// across two checkouts of one repo) can never clobber each other.</span>
<a id="L1008"></a><span class="ln">1008</span>        <span class="hljs-keyword">let</span> model&#39;, outcome <span class="hljs-symbol">=</span>
<a id="L1009"></a><span class="ln">1009</span>          tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1010"></a><span class="ln">1010</span>            <span class="hljs-comment">// A run the code was edited under judged older code: its verdicts never become the rows.</span>
<a id="L1011"></a><span class="ln">1011</span>            <span class="hljs-keyword">let</span> batches <span class="hljs-symbol">=</span> nonEmptyBatches <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SupersededResults</span>.mark cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">RunPhases</span>)
<a id="L1012"></a><span class="ln">1012</span>            <span class="hljs-keyword">let</span> allResults <span class="hljs-symbol">=</span> batches <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect <span class="hljs-title">Array</span>.toList
<a id="L1013"></a><span class="ln">1013</span>            <span class="hljs-comment">// Each result is marked with what the run it belongs to ran against, BEFORE the rows are</span>
<a id="L1014"></a><span class="ln">1014</span>            <span class="hljs-comment">// computed from it, so a row never shows a verdict with the wrong provenance.</span>
<a id="L1015"></a><span class="ln">1015</span>            <span class="hljs-keyword">let</span> provenance <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.provenanceOf cycle.<span class="hljs-title">RunBasis</span>
<a id="L1016"></a><span class="ln">1016</span>            <span class="hljs-comment">// Each sample carries the input epoch it ran under, and the quarantine is decided before the rows are</span>
<a id="L1017"></a><span class="ln">1017</span>            <span class="hljs-comment">// computed, so a quarantined row never shows its last verdict.</span>
<a id="L1018"></a><span class="ln">1018</span>            <span class="hljs-keyword">let</span> history <span class="hljs-symbol">=</span>
<a id="L1019"></a><span class="ln">1019</span>              allResults
<a id="L1020"></a><span class="ln">1020</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> h r <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">FlakyDetection</span>.recordResult cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">InputEpoch</span> r.<span class="hljs-title">TestId</span> r.<span class="hljs-title">Result</span> h) cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">FlakyHistory</span>
<a id="L1021"></a><span class="ln">1021</span>            <span class="hljs-keyword">let</span> latest <span class="hljs-symbol">=</span> allResults <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> m r <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add r.<span class="hljs-title">TestId</span> r m) cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">LastResults</span>
<a id="L1022"></a><span class="ln">1022</span>            <span class="hljs-keyword">let</span> stamped <span class="hljs-symbol">=</span>
<a id="L1023"></a><span class="ln">1023</span>              { cycle.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span>
<a id="L1024"></a><span class="ln">1024</span>                  <span class="hljs-title">FlakyHistory</span> <span class="hljs-symbol">=</span> history
<a id="L1025"></a><span class="ln">1025</span>                  <span class="hljs-title">Quarantined</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">QuarantineLogic</span>.evaluateBatch allResults history latest <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span> cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">Quarantined</span>
<a id="L1026"></a><span class="ln">1026</span>                  <span class="hljs-title">Provenances</span> <span class="hljs-symbol">=</span>
<a id="L1027"></a><span class="ln">1027</span>                    allResults
<a id="L1028"></a><span class="ln">1028</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> all result <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add result.<span class="hljs-title">TestId</span> provenance all) cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">Provenances</span> }
<a id="L1029"></a><span class="ln">1029</span>            <span class="hljs-keyword">let</span> merged, changedEntries <span class="hljs-symbol">=</span>
<a id="L1030"></a><span class="ln">1030</span>              <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.mergeBufferedResultsWithUpdatedStatusEntriesAndChangedEntries
<a id="L1031"></a><span class="ln">1031</span>                stamped
<a id="L1032"></a><span class="ln">1032</span>                batches
<a id="L1033"></a><span class="ln">1033</span>            <span class="hljs-keyword">let</span> mergedWithHistory <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RequestedRuns</span>.stampResults sessionId allResults merged
<a id="L1034"></a><span class="ln">1034</span>            <span class="hljs-keyword">let</span> refresh <span class="hljs-symbol">=</span>
<a id="L1035"></a><span class="ln">1035</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty changedEntries <span class="hljs-keyword">with</span>
<a id="L1036"></a><span class="ln">1036</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">KeepExisting</span>
<a id="L1037"></a><span class="ln">1037</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> changedEntries
<a id="L1038"></a><span class="ln">1038</span>            <span class="hljs-keyword">let</span> cycle&#39;, timings <span class="hljs-symbol">=</span> finalizeLiveTestingState refresh cycle mergedWithHistory
<a id="L1039"></a><span class="ln">1039</span>            cycle&#39;, (timings, changedEntries, batches)) model
<a id="L1040"></a><span class="ln">1040</span>        mergeSw.<span class="hljs-title">Stop</span>()
<a id="L1041"></a><span class="ln">1041</span>        <span class="hljs-title">Instrumentation</span>.liveTestingBufferedMergeMs.<span class="hljs-title">Record</span>(mergeSw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L1042"></a><span class="ln">1042</span>        <span class="hljs-keyword">let</span> pendingResults <span class="hljs-symbol">=</span>
<a id="L1043"></a><span class="ln">1043</span>          <span class="hljs-title">PendingRunSummary</span>.addBatches (outcome <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> (_, _, batches) <span class="hljs-symbol">-&gt;</span> batches) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue nonEmptyBatches) model.<span class="hljs-title">PendingRunSummary</span>
<a id="L1044"></a><span class="ln">1044</span>        applySw.<span class="hljs-title">Stop</span>()
<a id="L1045"></a><span class="ln">1045</span>        <span class="hljs-title">Instrumentation</span>.liveTestingBufferedApplyMs.<span class="hljs-title">Record</span>(applySw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L1046"></a><span class="ln">1046</span>        <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L1047"></a><span class="ln">1047</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1048"></a><span class="ln">1048</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (timings, changedEntries, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1049"></a><span class="ln">1049</span>          <span class="hljs-keyword">match</span> timings <span class="hljs-keyword">with</span>
<a id="L1050"></a><span class="ln">1050</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> phaseTimings <span class="hljs-keyword">when</span> applySw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">100.0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1051"></a><span class="ln">1051</span>            <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn
<a id="L1052"></a><span class="ln">1052</span>              <span class="hljs-string">&quot;[LiveTesting] Slow buffered apply: total=%.1fms merge=%.1fms summary=%.1fms narratives=%.1fms annotations=%.1fms batches=%d changed=%d&quot;</span>
<a id="L1053"></a><span class="ln">1053</span>              applySw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>
<a id="L1054"></a><span class="ln">1054</span>              mergeSw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>
<a id="L1055"></a><span class="ln">1055</span>              phaseTimings.<span class="hljs-title">SummaryMs</span>
<a id="L1056"></a><span class="ln">1056</span>              phaseTimings.<span class="hljs-title">NarrativesMs</span>
<a id="L1057"></a><span class="ln">1057</span>              phaseTimings.<span class="hljs-title">AnnotationsMs</span>
<a id="L1058"></a><span class="ln">1058</span>              nonEmptyBatches.<span class="hljs-title">Length</span>
<a id="L1059"></a><span class="ln">1059</span>              changedEntries.<span class="hljs-title">Length</span>
<a id="L1060"></a><span class="ln">1060</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1061"></a><span class="ln">1061</span>          { model&#39; <span class="hljs-keyword">with</span> <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span> pendingResults }, []
<a id="L1062"></a><span class="ln">1062</span>  
<a id="L1063"></a><span class="ln">1063</span>    <span class="hljs-keyword">let</span> update (msg<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span>) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L1064"></a><span class="ln">1064</span>      <span class="hljs-keyword">match</span> msg <span class="hljs-keyword">with</span>
<a id="L1065"></a><span class="ln">1065</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Editor</span> action <span class="hljs-symbol">-&gt;</span>
<a id="L1066"></a><span class="ln">1066</span>        <span class="hljs-keyword">let</span> action <span class="hljs-symbol">=</span> remapForPrompt action model.<span class="hljs-title">Editor</span>.<span class="hljs-title">Prompt</span>
<a id="L1067"></a><span class="ln">1067</span>        <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L1068"></a><span class="ln">1068</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionSelect</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1069"></a><span class="ln">1069</span>          <span class="hljs-keyword">match</span> resolveSessionId model <span class="hljs-keyword">with</span>
<a id="L1070"></a><span class="ln">1070</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L1071"></a><span class="ln">1071</span>            <span class="hljs-keyword">let</span> newEditor, _ <span class="hljs-symbol">=</span> <span class="hljs-title">EditorUpdate</span>.update action model.<span class="hljs-title">Editor</span>
<a id="L1072"></a><span class="ln">1072</span>            { model <span class="hljs-keyword">with</span> <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> newEditor },
<a id="L1073"></a><span class="ln">1073</span>            [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span> (<span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestSessionSwitch</span> sid)]
<a id="L1074"></a><span class="ln">1074</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1075"></a><span class="ln">1075</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionDelete</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1076"></a><span class="ln">1076</span>          <span class="hljs-keyword">match</span> resolveSessionId model <span class="hljs-keyword">with</span>
<a id="L1077"></a><span class="ln">1077</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L1078"></a><span class="ln">1078</span>            <span class="hljs-keyword">let</span> newEditor, _ <span class="hljs-symbol">=</span> <span class="hljs-title">EditorUpdate</span>.update action model.<span class="hljs-title">Editor</span>
<a id="L1079"></a><span class="ln">1079</span>            { model <span class="hljs-keyword">with</span> <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> newEditor },
<a id="L1080"></a><span class="ln">1080</span>            [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span> (<span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestSessionStop</span> sid)]
<a id="L1081"></a><span class="ln">1081</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1082"></a><span class="ln">1082</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionStopOthers</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1083"></a><span class="ln">1083</span>          <span class="hljs-keyword">let</span> activeId <span class="hljs-symbol">=</span> <span class="hljs-title">ActiveSession</span>.sessionId model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>
<a id="L1084"></a><span class="ln">1084</span>          <span class="hljs-keyword">let</span> others <span class="hljs-symbol">=</span>
<a id="L1085"></a><span class="ln">1085</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1086"></a><span class="ln">1086</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">&lt;&gt;</span> activeId)
<a id="L1087"></a><span class="ln">1087</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span> (<span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestSessionStop</span> (<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>)))
<a id="L1088"></a><span class="ln">1088</span>          model, others
<a id="L1089"></a><span class="ln">1089</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionCycleNext</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1090"></a><span class="ln">1090</span>          <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Length</span>
<a id="L1091"></a><span class="ln">1091</span>          <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">with</span>
<a id="L1092"></a><span class="ln">1092</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1093"></a><span class="ln">1093</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1094"></a><span class="ln">1094</span>            <span class="hljs-keyword">let</span> currentIdx <span class="hljs-symbol">=</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L1095"></a><span class="ln">1095</span>            <span class="hljs-keyword">let</span> nextIdx <span class="hljs-symbol">=</span> (currentIdx <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) <span class="hljs-symbol">%</span> count
<a id="L1096"></a><span class="ln">1096</span>            <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.[nextIdx].<span class="hljs-title">Id</span>
<a id="L1097"></a><span class="ln">1097</span>            <span class="hljs-keyword">let</span> newEditor <span class="hljs-symbol">=</span> { model.<span class="hljs-title">Editor</span> <span class="hljs-keyword">with</span> <span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> nextIdx }
<a id="L1098"></a><span class="ln">1098</span>            { model <span class="hljs-keyword">with</span> <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> newEditor },
<a id="L1099"></a><span class="ln">1099</span>            [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span> (<span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestSessionSwitch</span> (<span class="hljs-title">SessionId</span>.value sid))]
<a id="L1100"></a><span class="ln">1100</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionCyclePrev</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1101"></a><span class="ln">1101</span>          <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Length</span>
<a id="L1102"></a><span class="ln">1102</span>          <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">with</span>
<a id="L1103"></a><span class="ln">1103</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1104"></a><span class="ln">1104</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1105"></a><span class="ln">1105</span>            <span class="hljs-keyword">let</span> currentIdx <span class="hljs-symbol">=</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L1106"></a><span class="ln">1106</span>            <span class="hljs-keyword">let</span> prevIdx <span class="hljs-symbol">=</span> (currentIdx <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">+</span> count) <span class="hljs-symbol">%</span> count
<a id="L1107"></a><span class="ln">1107</span>            <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.[prevIdx].<span class="hljs-title">Id</span>
<a id="L1108"></a><span class="ln">1108</span>            <span class="hljs-keyword">let</span> newEditor <span class="hljs-symbol">=</span> { model.<span class="hljs-title">Editor</span> <span class="hljs-keyword">with</span> <span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> prevIdx }
<a id="L1109"></a><span class="ln">1109</span>            { model <span class="hljs-keyword">with</span> <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> newEditor },
<a id="L1110"></a><span class="ln">1110</span>            [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span> (<span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestSessionSwitch</span> (<span class="hljs-title">SessionId</span>.value sid))]
<a id="L1111"></a><span class="ln">1111</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ClearOutput</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1112"></a><span class="ln">1112</span>          <span class="hljs-comment">// Clear active session&#39;s buffer; new store instance for ref inequality (triggers render)</span>
<a id="L1113"></a><span class="ln">1113</span>          <span class="hljs-keyword">let</span> activeId <span class="hljs-symbol">=</span>
<a id="L1114"></a><span class="ln">1114</span>            <span class="hljs-keyword">match</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-keyword">with</span>
<a id="L1115"></a><span class="ln">1115</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value sid
<a id="L1116"></a><span class="ln">1116</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1117"></a><span class="ln">1117</span>          model.<span class="hljs-title">RecentOutput</span>.<span class="hljs-title">Clear</span>(activeId)
<a id="L1118"></a><span class="ln">1118</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionOutputStore</span>.empty },
<a id="L1119"></a><span class="ln">1119</span>          []
<a id="L1120"></a><span class="ln">1120</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">ConfigureWarmupAutoOpen</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1121"></a><span class="ln">1121</span>          <span class="hljs-keyword">let</span> workingDir <span class="hljs-symbol">=</span> resolveConfigWorkingDirectory model
<a id="L1122"></a><span class="ln">1122</span>          model,
<a id="L1123"></a><span class="ln">1123</span>          [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span> (<span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestConfigureWarmupAutoOpen</span> workingDir)]
<a id="L1124"></a><span class="ln">1124</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionNavDown</span> <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">SessionSetIndex</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1125"></a><span class="ln">1125</span>          <span class="hljs-keyword">let</span> newEditor, effects <span class="hljs-symbol">=</span> <span class="hljs-title">EditorUpdate</span>.update action model.<span class="hljs-title">Editor</span>
<a id="L1126"></a><span class="ln">1126</span>          <span class="hljs-comment">// Clamp index to session count</span>
<a id="L1127"></a><span class="ln">1127</span>          <span class="hljs-keyword">let</span> clamped <span class="hljs-symbol">=</span>
<a id="L1128"></a><span class="ln">1128</span>            <span class="hljs-keyword">match</span> newEditor.<span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-keyword">with</span>
<a id="L1129"></a><span class="ln">1129</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> idx <span class="hljs-symbol">-&gt;</span> { newEditor <span class="hljs-keyword">with</span> <span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (min idx (max <span class="hljs-number">0</span> (model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>))) }
<a id="L1130"></a><span class="ln">1130</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> newEditor
<a id="L1131"></a><span class="ln">1131</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> clamped },
<a id="L1132"></a><span class="ln">1132</span>          effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span>
<a id="L1133"></a><span class="ln">1133</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EditorAction</span>.<span class="hljs-title">CreateSession</span> _ <span class="hljs-keyword">when</span> model.<span class="hljs-title">CreatingSession</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1134"></a><span class="ln">1134</span>          <span class="hljs-comment">// Prevent duplicate session creation while one is in progress</span>
<a id="L1135"></a><span class="ln">1135</span>          model, []
<a id="L1136"></a><span class="ln">1136</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1137"></a><span class="ln">1137</span>          <span class="hljs-keyword">let</span> newEditor, effects <span class="hljs-symbol">=</span> <span class="hljs-title">EditorUpdate</span>.update action model.<span class="hljs-title">Editor</span>
<a id="L1138"></a><span class="ln">1138</span>          <span class="hljs-keyword">let</span> isCreating <span class="hljs-symbol">=</span>
<a id="L1139"></a><span class="ln">1139</span>            effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">function</span> <span class="hljs-title">EditorEffect</span>.<span class="hljs-title">RequestSessionCreate</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L1140"></a><span class="ln">1140</span>          <span class="hljs-keyword">let</span> creatingSession <span class="hljs-symbol">=</span> model.<span class="hljs-title">CreatingSession</span> <span class="hljs-symbol">||</span> isCreating
<a id="L1141"></a><span class="ln">1141</span>          <span class="hljs-keyword">let</span> updatedModel <span class="hljs-symbol">=</span>
<a id="L1142"></a><span class="ln">1142</span>            <span class="hljs-keyword">match</span> obj.<span class="hljs-title">ReferenceEquals</span>(newEditor, model.<span class="hljs-title">Editor</span>) <span class="hljs-symbol">&amp;&amp;</span> creatingSession <span class="hljs-symbol">=</span> model.<span class="hljs-title">CreatingSession</span> <span class="hljs-keyword">with</span>
<a id="L1143"></a><span class="ln">1143</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model
<a id="L1144"></a><span class="ln">1144</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1145"></a><span class="ln">1145</span>              { model <span class="hljs-keyword">with</span>
<a id="L1146"></a><span class="ln">1146</span>                  <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> newEditor
<a id="L1147"></a><span class="ln">1147</span>                  <span class="hljs-title">CreatingSession</span> <span class="hljs-symbol">=</span> creatingSession }
<a id="L1148"></a><span class="ln">1148</span>          updatedModel,
<a id="L1149"></a><span class="ln">1149</span>          effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">Editor</span>
<a id="L1150"></a><span class="ln">1150</span>  
<a id="L1151"></a><span class="ln">1151</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BufferedTestResults</span> buffered <span class="hljs-symbol">-&gt;</span>
<a id="L1152"></a><span class="ln">1152</span>        applyBufferedTestResults buffered.<span class="hljs-title">SessionId</span> buffered.<span class="hljs-title">Batches</span> model
<a id="L1153"></a><span class="ln">1153</span>  
<a id="L1154"></a><span class="ln">1154</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> event <span class="hljs-symbol">-&gt;</span>
<a id="L1155"></a><span class="ln">1155</span>        <span class="hljs-keyword">match</span> event <span class="hljs-keyword">with</span>
<a id="L1156"></a><span class="ln">1156</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">EvalCompleted</span> (sid, output, diags) <span class="hljs-symbol">-&gt;</span>
<a id="L1157"></a><span class="ln">1157</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> {
<a id="L1158"></a><span class="ln">1158</span>            <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Result</span>
<a id="L1159"></a><span class="ln">1159</span>            <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> output
<a id="L1160"></a><span class="ln">1160</span>            <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1161"></a><span class="ln">1161</span>            <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L1162"></a><span class="ln">1162</span>          }
<a id="L1163"></a><span class="ln">1163</span>          { model <span class="hljs-keyword">with</span>
<a id="L1164"></a><span class="ln">1164</span>              <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span>
<a id="L1165"></a><span class="ln">1165</span>              <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> model.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sid diags; <span class="hljs-title">EvalsFinished</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EvalTally</span>.record sid model.<span class="hljs-title">EvalsFinished</span> }, []
<a id="L1166"></a><span class="ln">1166</span>  
<a id="L1167"></a><span class="ln">1167</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">EvalFailed</span> (sid, error) <span class="hljs-symbol">-&gt;</span>
<a id="L1168"></a><span class="ln">1168</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> {
<a id="L1169"></a><span class="ln">1169</span>            <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L1170"></a><span class="ln">1170</span>            <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> error
<a id="L1171"></a><span class="ln">1171</span>            <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1172"></a><span class="ln">1172</span>            <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L1173"></a><span class="ln">1173</span>          }
<a id="L1174"></a><span class="ln">1174</span>          <span class="hljs-keyword">let</span> clearCreating <span class="hljs-symbol">=</span> error.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;Create failed:&quot;</span>
<a id="L1175"></a><span class="ln">1175</span>          { model <span class="hljs-keyword">with</span>
<a id="L1176"></a><span class="ln">1176</span>              <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span>
<a id="L1177"></a><span class="ln">1177</span>              <span class="hljs-title">CreatingSession</span> <span class="hljs-symbol">=</span> (<span class="hljs-keyword">match</span> clearCreating <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">CreatingSession</span>); <span class="hljs-title">EvalsFinished</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EvalTally</span>.record sid model.<span class="hljs-title">EvalsFinished</span> }, []
<a id="L1178"></a><span class="ln">1178</span>  
<a id="L1179"></a><span class="ln">1179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">EvalStarted</span> (sid, code) <span class="hljs-symbol">-&gt;</span>
<a id="L1180"></a><span class="ln">1180</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> {
<a id="L1181"></a><span class="ln">1181</span>            <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L1182"></a><span class="ln">1182</span>            <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> code
<a id="L1183"></a><span class="ln">1183</span>            <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1184"></a><span class="ln">1184</span>            <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L1185"></a><span class="ln">1185</span>          }
<a id="L1186"></a><span class="ln">1186</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span> }, []
<a id="L1187"></a><span class="ln">1187</span>  
<a id="L1188"></a><span class="ln">1188</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">EvalCancelled</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L1189"></a><span class="ln">1189</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> {
<a id="L1190"></a><span class="ln">1190</span>            <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L1191"></a><span class="ln">1191</span>            <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Eval cancelled&quot;</span>
<a id="L1192"></a><span class="ln">1192</span>            <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1193"></a><span class="ln">1193</span>            <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L1194"></a><span class="ln">1194</span>          }
<a id="L1195"></a><span class="ln">1195</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span>; <span class="hljs-title">EvalsFinished</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EvalTally</span>.record sid model.<span class="hljs-title">EvalsFinished</span> }, []
<a id="L1196"></a><span class="ln">1196</span>  
<a id="L1197"></a><span class="ln">1197</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">OutputEmitted</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L1198"></a><span class="ln">1198</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span> }, []
<a id="L1199"></a><span class="ln">1199</span>  
<a id="L1200"></a><span class="ln">1200</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">CompletionReady</span> items <span class="hljs-symbol">-&gt;</span>
<a id="L1201"></a><span class="ln">1201</span>          <span class="hljs-keyword">let</span> menu <span class="hljs-symbol">=</span> {
<a id="L1202"></a><span class="ln">1202</span>            <span class="hljs-title">Items</span> <span class="hljs-symbol">=</span> items
<a id="L1203"></a><span class="ln">1203</span>            <span class="hljs-title">SelectedIndex</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L1204"></a><span class="ln">1204</span>            <span class="hljs-title">FilterText</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1205"></a><span class="ln">1205</span>          }
<a id="L1206"></a><span class="ln">1206</span>          { model <span class="hljs-keyword">with</span>
<a id="L1207"></a><span class="ln">1207</span>              <span class="hljs-title">Editor</span> <span class="hljs-symbol">=</span> { model.<span class="hljs-title">Editor</span> <span class="hljs-keyword">with</span> <span class="hljs-title">CompletionMenu</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> menu } }, []
<a id="L1208"></a><span class="ln">1208</span>  
<a id="L1209"></a><span class="ln">1209</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">DiagnosticsUpdated</span> (sid, diags) <span class="hljs-symbol">-&gt;</span>
<a id="L1210"></a><span class="ln">1210</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> model.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sid diags }, []
<a id="L1211"></a><span class="ln">1211</span>  
<a id="L1212"></a><span class="ln">1212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionCreated</span> snap <span class="hljs-symbol">-&gt;</span>
<a id="L1213"></a><span class="ln">1213</span>          <span class="hljs-keyword">let</span> isFirst <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span>
<a id="L1214"></a><span class="ln">1214</span>          <span class="hljs-keyword">let</span> existing <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> snap.<span class="hljs-title">Id</span>)
<a id="L1215"></a><span class="ln">1215</span>          <span class="hljs-keyword">let</span> sessions <span class="hljs-symbol">=</span>
<a id="L1216"></a><span class="ln">1216</span>            <span class="hljs-keyword">match</span> existing <span class="hljs-keyword">with</span>
<a id="L1217"></a><span class="ln">1217</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1218"></a><span class="ln">1218</span>              model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> snap.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> snap <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> s)
<a id="L1219"></a><span class="ln">1219</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1220"></a><span class="ln">1220</span>              snap <span class="hljs-symbol">::</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1221"></a><span class="ln">1221</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L1222"></a><span class="ln">1222</span>            <span class="hljs-keyword">match</span> watchingActivation (<span class="hljs-title">SessionId</span>.value snap.<span class="hljs-title">Id</span>) model <span class="hljs-keyword">with</span>
<a id="L1223"></a><span class="ln">1223</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1224"></a><span class="ln">1224</span>              [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RegisterFileWatcher</span>
<a id="L1225"></a><span class="ln">1225</span>                  (<span class="hljs-title">SessionId</span>.value snap.<span class="hljs-title">Id</span>, snap.<span class="hljs-title">WorkingDirectory</span>)) ]
<a id="L1226"></a><span class="ln">1226</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1227"></a><span class="ln">1227</span>          { model <span class="hljs-keyword">with</span>
<a id="L1228"></a><span class="ln">1228</span>              <span class="hljs-title">CreatingSession</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L1229"></a><span class="ln">1229</span>              <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L1230"></a><span class="ln">1230</span>                model.<span class="hljs-title">Sessions</span> <span class="hljs-keyword">with</span>
<a id="L1231"></a><span class="ln">1231</span>                  <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> sessions
<a id="L1232"></a><span class="ln">1232</span>                  <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span>
<a id="L1233"></a><span class="ln">1233</span>                    <span class="hljs-keyword">match</span> isFirst <span class="hljs-keyword">with</span>
<a id="L1234"></a><span class="ln">1234</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> snap.<span class="hljs-title">Id</span>
<a id="L1235"></a><span class="ln">1235</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> } }, watcherEffects
<a id="L1236"></a><span class="ln">1236</span>  
<a id="L1237"></a><span class="ln">1237</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionsRefreshed</span> snaps <span class="hljs-symbol">-&gt;</span>
<a id="L1238"></a><span class="ln">1238</span>          <span class="hljs-keyword">let</span> activeId <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>
<a id="L1239"></a><span class="ln">1239</span>          <span class="hljs-keyword">let</span> merged <span class="hljs-symbol">=</span> snaps
<a id="L1240"></a><span class="ln">1240</span>          <span class="hljs-keyword">let</span> activeVanished <span class="hljs-symbol">=</span>
<a id="L1241"></a><span class="ln">1241</span>            <span class="hljs-title">ActiveSession</span>.sessionId activeId
<a id="L1242"></a><span class="ln">1242</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.exists (<span class="hljs-keyword">fun</span> id <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> (s<span class="hljs-symbol">:</span> <span class="hljs-title">SessionSnapshot</span>) <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id) merged))
<a id="L1243"></a><span class="ln">1243</span>          <span class="hljs-keyword">let</span> activeId&#39; <span class="hljs-symbol">=</span>
<a id="L1244"></a><span class="ln">1244</span>            <span class="hljs-keyword">match</span> activeId, merged <span class="hljs-keyword">with</span>
<a id="L1245"></a><span class="ln">1245</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span>, head <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> head.<span class="hljs-title">Id</span>
<a id="L1246"></a><span class="ln">1246</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> _, head <span class="hljs-symbol">::</span> _ <span class="hljs-keyword">when</span> activeVanished <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> head.<span class="hljs-title">Id</span>
<a id="L1247"></a><span class="ln">1247</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> _, [] <span class="hljs-keyword">when</span> activeVanished <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span>
<a id="L1248"></a><span class="ln">1248</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> activeId
<a id="L1249"></a><span class="ln">1249</span>          <span class="hljs-keyword">let</span> retired <span class="hljs-symbol">=</span>
<a id="L1250"></a><span class="ln">1250</span>            <span class="hljs-title">SessionTestAttribution</span>.retiring model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> merged
<a id="L1251"></a><span class="ln">1251</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> m sid <span class="hljs-symbol">-&gt;</span> retireSessionLiveTesting sid activeId&#39; m) model
<a id="L1252"></a><span class="ln">1252</span>          <span class="hljs-comment">// Short-circuit: if sessions and active ID are unchanged, return same model (no render)</span>
<a id="L1253"></a><span class="ln">1253</span>          <span class="hljs-keyword">match</span> merged <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> <span class="hljs-symbol">&amp;&amp;</span> activeId&#39; <span class="hljs-symbol">=</span> activeId <span class="hljs-symbol">&amp;&amp;</span> obj.<span class="hljs-title">ReferenceEquals</span>(retired, model) <span class="hljs-keyword">with</span>
<a id="L1254"></a><span class="ln">1254</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1255"></a><span class="ln">1255</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1256"></a><span class="ln">1256</span>            { retired <span class="hljs-keyword">with</span>
<a id="L1257"></a><span class="ln">1257</span>                <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L1258"></a><span class="ln">1258</span>                  retired.<span class="hljs-title">Sessions</span> <span class="hljs-keyword">with</span>
<a id="L1259"></a><span class="ln">1259</span>                    <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> merged
<a id="L1260"></a><span class="ln">1260</span>                    <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> activeId&#39; } }, []
<a id="L1261"></a><span class="ln">1261</span>  
<a id="L1262"></a><span class="ln">1262</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionStatusChanged</span> (sessionId, status) <span class="hljs-symbol">-&gt;</span>
<a id="L1263"></a><span class="ln">1263</span>          <span class="hljs-keyword">let</span> priorSession <span class="hljs-symbol">=</span>
<a id="L1264"></a><span class="ln">1264</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1265"></a><span class="ln">1265</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L1266"></a><span class="ln">1266</span>  
<a id="L1267"></a><span class="ln">1267</span>          <span class="hljs-keyword">let</span> isWatcherEligible sessionStatus <span class="hljs-symbol">=</span>
<a id="L1268"></a><span class="ln">1268</span>            <span class="hljs-keyword">match</span> sessionStatus <span class="hljs-keyword">with</span>
<a id="L1269"></a><span class="ln">1269</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span>
<a id="L1270"></a><span class="ln">1270</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L1271"></a><span class="ln">1271</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1272"></a><span class="ln">1272</span>  
<a id="L1273"></a><span class="ln">1273</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L1274"></a><span class="ln">1274</span>            <span class="hljs-keyword">match</span> watchingActivation sessionId model, priorSession <span class="hljs-keyword">with</span>
<a id="L1275"></a><span class="ln">1275</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>, <span class="hljs-title">Some</span> session <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (isWatcherEligible session.<span class="hljs-title">Status</span>) <span class="hljs-symbol">&amp;&amp;</span> isWatcherEligible status <span class="hljs-symbol">-&gt;</span>
<a id="L1276"></a><span class="ln">1276</span>                [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (
<a id="L1277"></a><span class="ln">1277</span>                    <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RegisterFileWatcher</span> (
<a id="L1278"></a><span class="ln">1278</span>                      sessionId,
<a id="L1279"></a><span class="ln">1279</span>                      session.<span class="hljs-title">WorkingDirectory</span>)) ]
<a id="L1280"></a><span class="ln">1280</span>            <span class="hljs-comment">// Phase 3.6 dispose/recreate lifecycle: a hard reset emits</span>
<a id="L1281"></a><span class="ln">1281</span>            <span class="hljs-comment">// SessionStatusChanged(Running -&gt; Restarting); the worker is being</span>
<a id="L1282"></a><span class="ln">1282</span>            <span class="hljs-comment">// torn down, so the watcher claim must be released or the fresh</span>
<a id="L1283"></a><span class="ln">1283</span>            <span class="hljs-comment">// worker&#39;s registration doubles up on a stale FileSystemWatcher.</span>
<a id="L1284"></a><span class="ln">1284</span>            <span class="hljs-comment">// Register-on-Running (above) recreates the claim after restart.</span>
<a id="L1285"></a><span class="ln">1285</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>, <span class="hljs-title">Some</span> session <span class="hljs-keyword">when</span> isWatcherEligible session.<span class="hljs-title">Status</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (isWatcherEligible status) <span class="hljs-symbol">-&gt;</span>
<a id="L1286"></a><span class="ln">1286</span>                [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (
<a id="L1287"></a><span class="ln">1287</span>                    <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">DisposeFileWatcher</span> (
<a id="L1288"></a><span class="ln">1288</span>                      sessionId,
<a id="L1289"></a><span class="ln">1289</span>                      session.<span class="hljs-title">WorkingDirectory</span>)) ]
<a id="L1290"></a><span class="ln">1290</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L1291"></a><span class="ln">1291</span>  
<a id="L1292"></a><span class="ln">1292</span>          { model <span class="hljs-keyword">with</span>
<a id="L1293"></a><span class="ln">1293</span>              <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L1294"></a><span class="ln">1294</span>                model.<span class="hljs-title">Sessions</span> <span class="hljs-keyword">with</span>
<a id="L1295"></a><span class="ln">1295</span>                  <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span>
<a id="L1296"></a><span class="ln">1296</span>                    model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1297"></a><span class="ln">1297</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1298"></a><span class="ln">1298</span>                      <span class="hljs-keyword">match</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-keyword">with</span>
<a id="L1299"></a><span class="ln">1299</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> { s <span class="hljs-keyword">with</span> <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> status }
<a id="L1300"></a><span class="ln">1300</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> s) } }, watcherEffects
<a id="L1301"></a><span class="ln">1301</span>  
<a id="L1302"></a><span class="ln">1302</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionSwitched</span> (fromIdStr, toIdStr) <span class="hljs-symbol">-&gt;</span>
<a id="L1303"></a><span class="ln">1303</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">SessionId</span>.validate toIdStr <span class="hljs-keyword">with</span>
<a id="L1304"></a><span class="ln">1304</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1305"></a><span class="ln">1305</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> toId <span class="hljs-symbol">-&gt;</span>
<a id="L1306"></a><span class="ln">1306</span>          <span class="hljs-keyword">let</span> liveTestingSwapped <span class="hljs-symbol">=</span>
<a id="L1307"></a><span class="ln">1307</span>            switchActiveLiveTestingState fromIdStr toIdStr model
<a id="L1308"></a><span class="ln">1308</span>  
<a id="L1309"></a><span class="ln">1309</span>          { liveTestingSwapped <span class="hljs-keyword">with</span>
<a id="L1310"></a><span class="ln">1310</span>              <span class="hljs-title">SessionContext</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L1311"></a><span class="ln">1311</span>              <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L1312"></a><span class="ln">1312</span>                liveTestingSwapped.<span class="hljs-title">Sessions</span> <span class="hljs-keyword">with</span>
<a id="L1313"></a><span class="ln">1313</span>                  <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> toId } }, []
<a id="L1314"></a><span class="ln">1314</span>  
<a id="L1315"></a><span class="ln">1315</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionStopped</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L1316"></a><span class="ln">1316</span>          model.<span class="hljs-title">RecentOutput</span>.<span class="hljs-title">Remove</span>(sessionId)
<a id="L1317"></a><span class="ln">1317</span>          <span class="hljs-keyword">let</span> stoppedSession <span class="hljs-symbol">=</span>
<a id="L1318"></a><span class="ln">1318</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L1319"></a><span class="ln">1319</span>          <span class="hljs-keyword">let</span> remaining <span class="hljs-symbol">=</span>
<a id="L1320"></a><span class="ln">1320</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1321"></a><span class="ln">1321</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">&lt;&gt;</span> sessionId)
<a id="L1322"></a><span class="ln">1322</span>          <span class="hljs-keyword">let</span> wasActive <span class="hljs-symbol">=</span>
<a id="L1323"></a><span class="ln">1323</span>            <span class="hljs-keyword">match</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-keyword">with</span>
<a id="L1324"></a><span class="ln">1324</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> id <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value id <span class="hljs-symbol">=</span> sessionId
<a id="L1325"></a><span class="ln">1325</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1326"></a><span class="ln">1326</span>          <span class="hljs-keyword">let</span> newActive <span class="hljs-symbol">=</span>
<a id="L1327"></a><span class="ln">1327</span>            <span class="hljs-keyword">match</span> wasActive <span class="hljs-keyword">with</span>
<a id="L1328"></a><span class="ln">1328</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1329"></a><span class="ln">1329</span>              remaining
<a id="L1330"></a><span class="ln">1330</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L1331"></a><span class="ln">1331</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> s.<span class="hljs-title">Id</span>)
<a id="L1332"></a><span class="ln">1332</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span>
<a id="L1333"></a><span class="ln">1333</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>
<a id="L1334"></a><span class="ln">1334</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L1335"></a><span class="ln">1335</span>            <span class="hljs-keyword">match</span> stoppedSession <span class="hljs-keyword">with</span>
<a id="L1336"></a><span class="ln">1336</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1337"></a><span class="ln">1337</span>              [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">DisposeFileWatcher</span>
<a id="L1338"></a><span class="ln">1338</span>                  (sessionId, s.<span class="hljs-title">WorkingDirectory</span>)) ]
<a id="L1339"></a><span class="ln">1339</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1340"></a><span class="ln">1340</span>          <span class="hljs-comment">// Discards the stopped session&#39;s tests, including from Primary if it owned it.</span>
<a id="L1341"></a><span class="ln">1341</span>          <span class="hljs-keyword">let</span> retired <span class="hljs-symbol">=</span> retireSessionLiveTesting sessionId newActive model
<a id="L1342"></a><span class="ln">1342</span>          { retired <span class="hljs-keyword">with</span>
<a id="L1343"></a><span class="ln">1343</span>              <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L1344"></a><span class="ln">1344</span>                retired.<span class="hljs-title">Sessions</span> <span class="hljs-keyword">with</span>
<a id="L1345"></a><span class="ln">1345</span>                  <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> remaining
<a id="L1346"></a><span class="ln">1346</span>                  <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> newActive }
<a id="L1347"></a><span class="ln">1347</span>              <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> model.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.remove sessionId }, watcherEffects
<a id="L1348"></a><span class="ln">1348</span>  
<a id="L1349"></a><span class="ln">1349</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">SessionStale</span> (sessionId, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1350"></a><span class="ln">1350</span>          { model <span class="hljs-keyword">with</span>
<a id="L1351"></a><span class="ln">1351</span>              <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> {
<a id="L1352"></a><span class="ln">1352</span>                model.<span class="hljs-title">Sessions</span> <span class="hljs-keyword">with</span>
<a id="L1353"></a><span class="ln">1353</span>                  <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span>
<a id="L1354"></a><span class="ln">1354</span>                    model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1355"></a><span class="ln">1355</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1356"></a><span class="ln">1356</span>                      <span class="hljs-keyword">match</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId <span class="hljs-keyword">with</span>
<a id="L1357"></a><span class="ln">1357</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> { s <span class="hljs-keyword">with</span> <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span> }
<a id="L1358"></a><span class="ln">1358</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> s) } }, []
<a id="L1359"></a><span class="ln">1359</span>  
<a id="L1360"></a><span class="ln">1360</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">FileChanged</span> _ <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1361"></a><span class="ln">1361</span>  
<a id="L1362"></a><span class="ln">1362</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">FileReloaded</span> (path, _, result) <span class="hljs-symbol">-&gt;</span>
<a id="L1363"></a><span class="ln">1363</span>          <span class="hljs-keyword">let</span> activeId <span class="hljs-symbol">=</span> <span class="hljs-title">ActiveSession</span>.sessionId model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">SessionId</span>.value <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L1364"></a><span class="ln">1364</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span>
<a id="L1365"></a><span class="ln">1365</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L1366"></a><span class="ln">1366</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L1367"></a><span class="ln">1367</span>              { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L1368"></a><span class="ln">1368</span>                <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Reloaded %s: %s&quot;</span> path msg
<a id="L1369"></a><span class="ln">1369</span>                <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1370"></a><span class="ln">1370</span>                <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> activeId }
<a id="L1371"></a><span class="ln">1371</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L1372"></a><span class="ln">1372</span>              { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L1373"></a><span class="ln">1373</span>                <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Reload failed %s: %s&quot;</span> path err
<a id="L1374"></a><span class="ln">1374</span>                <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1375"></a><span class="ln">1375</span>                <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> activeId }
<a id="L1376"></a><span class="ln">1376</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span> }, []
<a id="L1377"></a><span class="ln">1377</span>  
<a id="L1378"></a><span class="ln">1378</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupProgress</span>(sid, step, total, msg) <span class="hljs-symbol">-&gt;</span>
<a id="L1379"></a><span class="ln">1379</span>          <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>; <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;[%d/%d] %s&quot;</span> step total msg; <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>; <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionId</span>.value sid }
<a id="L1380"></a><span class="ln">1380</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span> }, []
<a id="L1381"></a><span class="ln">1381</span>  
<a id="L1382"></a><span class="ln">1382</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupCompleted</span> (_, failures) <span class="hljs-symbol">-&gt;</span>
<a id="L1383"></a><span class="ln">1383</span>          <span class="hljs-keyword">let</span> activeId <span class="hljs-symbol">=</span> <span class="hljs-title">ActiveSession</span>.sessionId model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">SessionId</span>.value <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L1384"></a><span class="ln">1384</span>          <span class="hljs-keyword">match</span> failures.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1385"></a><span class="ln">1385</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1386"></a><span class="ln">1386</span>            <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> {
<a id="L1387"></a><span class="ln">1387</span>              <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Info</span>
<a id="L1388"></a><span class="ln">1388</span>              <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Warmup complete&quot;</span>
<a id="L1389"></a><span class="ln">1389</span>              <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1390"></a><span class="ln">1390</span>              <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> activeId
<a id="L1391"></a><span class="ln">1391</span>            }
<a id="L1392"></a><span class="ln">1392</span>            { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine line model.<span class="hljs-title">RecentOutput</span> }, []
<a id="L1393"></a><span class="ln">1393</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1394"></a><span class="ln">1394</span>            <span class="hljs-keyword">let</span> lines <span class="hljs-symbol">=</span>
<a id="L1395"></a><span class="ln">1395</span>              failures <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span>
<a id="L1396"></a><span class="ln">1396</span>                { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">Failure</span>
<a id="L1397"></a><span class="ln">1397</span>                  <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Warmup failure: %s&quot;</span> f
<a id="L1398"></a><span class="ln">1398</span>                  <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1399"></a><span class="ln">1399</span>                  <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> activeId })
<a id="L1400"></a><span class="ln">1400</span>            { model <span class="hljs-keyword">with</span> <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutput lines model.<span class="hljs-title">RecentOutput</span> }, []
<a id="L1401"></a><span class="ln">1401</span>  
<a id="L1402"></a><span class="ln">1402</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">WarmupContextUpdated</span> ctx <span class="hljs-symbol">-&gt;</span>
<a id="L1403"></a><span class="ln">1403</span>          <span class="hljs-comment">// Short-circuit: if warmup context is identical for every Elm-observable</span>
<a id="L1404"></a><span class="ln">1404</span>          <span class="hljs-comment">// hot-path field, skip update and avoid rerender/remap churn.</span>
<a id="L1405"></a><span class="ln">1405</span>          <span class="hljs-keyword">match</span> model.<span class="hljs-title">SessionContext</span> <span class="hljs-keyword">with</span>
<a id="L1406"></a><span class="ln">1406</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> existing <span class="hljs-keyword">when</span> <span class="hljs-title">SessionContext</span>.equivalentForElmHotPath existing ctx <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1407"></a><span class="ln">1407</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1408"></a><span class="ln">1408</span>            <span class="hljs-comment">// Only show banner on first arrival; repeated dispatches (from periodic</span>
<a id="L1409"></a><span class="ln">1409</span>            <span class="hljs-comment">// RequestSessionList) just update context silently to avoid flooding output.</span>
<a id="L1410"></a><span class="ln">1410</span>            <span class="hljs-keyword">let</span> bannerLines <span class="hljs-symbol">=</span>
<a id="L1411"></a><span class="ln">1411</span>              <span class="hljs-keyword">match</span> model.<span class="hljs-title">SessionContext</span> <span class="hljs-keyword">with</span>
<a id="L1412"></a><span class="ln">1412</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmupBanner</span>.toOutputLines ctx
<a id="L1413"></a><span class="ln">1413</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L1414"></a><span class="ln">1414</span>            <span class="hljs-comment">// Re-map any ReflectionOnly tests now that we have source file paths</span>
<a id="L1415"></a><span class="ln">1415</span>            <span class="hljs-keyword">let</span> sourceFiles <span class="hljs-symbol">=</span> <span class="hljs-title">SessionTestAttribution</span>.warmupFilesFor model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span> ctx
<a id="L1416"></a><span class="ln">1416</span>            <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1417"></a><span class="ln">1417</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty sourceFiles <span class="hljs-keyword">with</span>
<a id="L1418"></a><span class="ln">1418</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L1419"></a><span class="ln">1419</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1420"></a><span class="ln">1420</span>                recomputeStatuses model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1421"></a><span class="ln">1421</span>                  <span class="hljs-keyword">let</span> remapped <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SourceMapping</span>.mapFromProjectFiles sourceFiles s.<span class="hljs-title">DiscoveredTests</span>
<a id="L1422"></a><span class="ln">1422</span>                  { s <span class="hljs-keyword">with</span> <span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> remapped })
<a id="L1423"></a><span class="ln">1423</span>            <span class="hljs-keyword">let</span> output <span class="hljs-symbol">=</span>
<a id="L1424"></a><span class="ln">1424</span>              <span class="hljs-keyword">match</span> bannerLines <span class="hljs-keyword">with</span>
<a id="L1425"></a><span class="ln">1425</span>              <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> model.<span class="hljs-title">RecentOutput</span>
<a id="L1426"></a><span class="ln">1426</span>              <span class="hljs-symbol">|</span> lines <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFsModel</span>.addOutput (<span class="hljs-title">List</span>.rev lines) model.<span class="hljs-title">RecentOutput</span>
<a id="L1427"></a><span class="ln">1427</span>            { model <span class="hljs-keyword">with</span>
<a id="L1428"></a><span class="ln">1428</span>                <span class="hljs-title">SessionContext</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> ctx
<a id="L1429"></a><span class="ln">1429</span>                <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt
<a id="L1430"></a><span class="ln">1430</span>                <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> output }, []
<a id="L1431"></a><span class="ln">1431</span>  
<a id="L1432"></a><span class="ln">1432</span>        <span class="hljs-comment">// ── Live testing events ──</span>
<a id="L1433"></a><span class="ln">1433</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestLocationsDetected</span> (sessionId, detected, cases) <span class="hljs-symbol">-&gt;</span>
<a id="L1434"></a><span class="ln">1434</span>          <span class="hljs-comment">// Routed to the session that found them, not always Primary.</span>
<a id="L1435"></a><span class="ln">1435</span>          <span class="hljs-keyword">let</span> locations <span class="hljs-symbol">=</span> <span class="hljs-title">SessionTestAttribution</span>.locationsFor model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> sessionId detected
<a id="L1436"></a><span class="ln">1436</span>          <span class="hljs-keyword">let</span> model&#39;, changed <span class="hljs-symbol">=</span>
<a id="L1437"></a><span class="ln">1437</span>            tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1438"></a><span class="ln">1438</span>              <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> cycle.<span class="hljs-title">TestState</span>
<a id="L1439"></a><span class="ln">1439</span>              <span class="hljs-keyword">let</span> (sourceLocations, discovered) <span class="hljs-symbol">=</span>
<a id="L1440"></a><span class="ln">1440</span>                <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestLocationsApplied</span>.apply locations cases state.<span class="hljs-title">DiscoveredTests</span>
<a id="L1441"></a><span class="ln">1441</span>              <span class="hljs-keyword">match</span> state.<span class="hljs-title">SourceLocations</span> <span class="hljs-symbol">=</span> sourceLocations <span class="hljs-symbol">&amp;&amp;</span> state.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> discovered <span class="hljs-keyword">with</span>
<a id="L1442"></a><span class="ln">1442</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> cycle, <span class="hljs-literal">false</span>
<a id="L1443"></a><span class="ln">1443</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1444"></a><span class="ln">1444</span>                recomputeStatuses cycle (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1445"></a><span class="ln">1445</span>                  { s <span class="hljs-keyword">with</span> <span class="hljs-title">SourceLocations</span> <span class="hljs-symbol">=</span> sourceLocations; <span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> discovered }), <span class="hljs-literal">true</span>) model
<a id="L1446"></a><span class="ln">1446</span>          <span class="hljs-keyword">match</span> changed <span class="hljs-keyword">with</span>
<a id="L1447"></a><span class="ln">1447</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> model&#39;, []
<a id="L1448"></a><span class="ln">1448</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1449"></a><span class="ln">1449</span>  
<a id="L1450"></a><span class="ln">1450</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestsDiscovered</span> (sessionId, tests) <span class="hljs-symbol">-&gt;</span>
<a id="L1451"></a><span class="ln">1451</span>          <span class="hljs-comment">// Discovery is routed to THIS session&#39;s own cycle (Primary when it&#39;s the</span>
<a id="L1452"></a><span class="ln">1452</span>          <span class="hljs-comment">// active session, its own Background cycle otherwise — see</span>
<a id="L1453"></a><span class="ln">1453</span>          <span class="hljs-comment">// `tryUpdateLiveTestingState`/`tryResolveLiveTestingTarget`). Two sessions</span>
<a id="L1454"></a><span class="ln">1454</span>          <span class="hljs-comment">// never share a `LiveTestState` any more, so two checkouts of the same repo</span>
<a id="L1455"></a><span class="ln">1455</span>          <span class="hljs-comment">// producing identical `TestId`s can no longer clobber each other&#39;s</span>
<a id="L1456"></a><span class="ln">1456</span>          <span class="hljs-comment">// attribution (the bug `TestSessionMap` used to paper over).</span>
<a id="L1457"></a><span class="ln">1457</span>          <span class="hljs-keyword">let</span> model&#39;, outcome <span class="hljs-symbol">=</span>
<a id="L1458"></a><span class="ln">1458</span>            tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1459"></a><span class="ln">1459</span>              <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> cycle.<span class="hljs-title">TestState</span>
<a id="L1460"></a><span class="ln">1460</span>              <span class="hljs-comment">// This cycle belongs wholly to `sessionId` (see above), so a fresh</span>
<a id="L1461"></a><span class="ln">1461</span>              <span class="hljs-comment">// discovery pass WHOLESALE REPLACES its prior discovered tests —</span>
<a id="L1462"></a><span class="ln">1462</span>              <span class="hljs-comment">// matching the old TestSessionMap-era code&#39;s net effect (which</span>
<a id="L1463"></a><span class="ln">1463</span>              <span class="hljs-comment">// dropped every entry attributed to `sessionId` before merging in</span>
<a id="L1464"></a><span class="ln">1464</span>              <span class="hljs-comment">// the new ones). `mergeDiscoveredTests` itself only unions by</span>
<a id="L1465"></a><span class="ln">1465</span>              <span class="hljs-comment">// TestId and never expires anything, so passing `[||]` as</span>
<a id="L1466"></a><span class="ln">1466</span>              <span class="hljs-comment">// &quot;existing&quot; is what makes a renamed/removed test actually</span>
<a id="L1467"></a><span class="ln">1467</span>              <span class="hljs-comment">// disappear instead of accumulating forever.</span>
<a id="L1468"></a><span class="ln">1468</span>              <span class="hljs-keyword">let</span> withSourceMap <span class="hljs-symbol">=</span>
<a id="L1469"></a><span class="ln">1469</span>                <span class="hljs-title">SessionTestAttribution</span>.mapDiscovered model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> sessionId model.<span class="hljs-title">SessionContext</span> state.<span class="hljs-title">SourceLocations</span>
<a id="L1470"></a><span class="ln">1470</span>                  (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.mergeDiscoveredTests [<span class="hljs-symbol">||</span>] tests)
<a id="L1471"></a><span class="ln">1471</span>              <span class="hljs-keyword">let</span> sessionDiscovery <span class="hljs-symbol">=</span>
<a id="L1472"></a><span class="ln">1472</span>                <span class="hljs-title">Map</span>.add sessionId <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">Completed</span> state.<span class="hljs-title">SessionDiscovery</span>
<a id="L1473"></a><span class="ln">1473</span>              <span class="hljs-keyword">let</span> locs <span class="hljs-symbol">=</span>
<a id="L1474"></a><span class="ln">1474</span>                <span class="hljs-keyword">let</span> emptyGraph <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CellDependencyGraph</span>.<span class="hljs-title">CellGraph</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Cells</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty; <span class="hljs-title">Edges</span> <span class="hljs-symbol">=</span> [] }
<a id="L1475"></a><span class="ln">1475</span>                <span class="hljs-title">Features</span>.<span class="hljs-title">TestSourceResolver</span>.resolveTestLocations emptyGraph (<span class="hljs-title">Array</span>.toList tests)
<a id="L1476"></a><span class="ln">1476</span>              <span class="hljs-comment">// Zero-test discovery defect: completing discovery with zero tests must</span>
<a id="L1477"></a><span class="ln">1477</span>              <span class="hljs-comment">// be observable. When discovery has NEVER completed (LastDiscoveryTime</span>
<a id="L1478"></a><span class="ln">1478</span>              <span class="hljs-comment">// still MinValue), stamping it now is a meaningful change even if the</span>
<a id="L1479"></a><span class="ln">1479</span>              <span class="hljs-comment">// test lists are both empty — it flips the derived discovery state from</span>
<a id="L1480"></a><span class="ln">1480</span>              <span class="hljs-comment">// Discovering to ReadyZeroTests. Without this, a zero-test discovery</span>
<a id="L1481"></a><span class="ln">1481</span>              <span class="hljs-comment">// against an empty state short-circuits and no client can ever learn</span>
<a id="L1482"></a><span class="ln">1482</span>              <span class="hljs-comment">// that discovery finished.</span>
<a id="L1483"></a><span class="ln">1483</span>              <span class="hljs-keyword">let</span> firstCompletion <span class="hljs-symbol">=</span> state.<span class="hljs-title">LastDiscoveryTime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">MinValue</span>
<a id="L1484"></a><span class="ln">1484</span>              <span class="hljs-keyword">let</span> meaningfulChange <span class="hljs-symbol">=</span>
<a id="L1485"></a><span class="ln">1485</span>                state.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">&lt;&gt;</span> withSourceMap
<a id="L1486"></a><span class="ln">1486</span>                <span class="hljs-symbol">||</span> state.<span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">&lt;&gt;</span> sessionDiscovery
<a id="L1487"></a><span class="ln">1487</span>                <span class="hljs-symbol">||</span> model.<span class="hljs-title">ResolvedSourceLocations</span> <span class="hljs-symbol">&lt;&gt;</span> locs
<a id="L1488"></a><span class="ln">1488</span>                <span class="hljs-symbol">||</span> (firstCompletion <span class="hljs-symbol">&amp;&amp;</span> state.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>)
<a id="L1489"></a><span class="ln">1489</span>              <span class="hljs-keyword">match</span> meaningfulChange <span class="hljs-keyword">with</span>
<a id="L1490"></a><span class="ln">1490</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> cycle, <span class="hljs-title">None</span>
<a id="L1491"></a><span class="ln">1491</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1492"></a><span class="ln">1492</span>                <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span> recomputeStatuses cycle (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1493"></a><span class="ln">1493</span>                  { s <span class="hljs-keyword">with</span>
<a id="L1494"></a><span class="ln">1494</span>                      <span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> withSourceMap
<a id="L1495"></a><span class="ln">1495</span>                      <span class="hljs-title">LastDiscoveryTime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L1496"></a><span class="ln">1496</span>                      <span class="hljs-title">DiscoveryGeneration</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">DiscoveryGeneration</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L1497"></a><span class="ln">1497</span>                      <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> sessionDiscovery })
<a id="L1498"></a><span class="ln">1498</span>                <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L1499"></a><span class="ln">1499</span>                  <span class="hljs-keyword">match</span> cycle&#39;.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L1500"></a><span class="ln">1500</span>                        <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Array</span>.isEmpty tests) <span class="hljs-keyword">with</span>
<a id="L1501"></a><span class="ln">1501</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1502"></a><span class="ln">1502</span>                    <span class="hljs-comment">// Only trigger execution for the INCOMING session&#39;s tests, not all discovered.</span>
<a id="L1503"></a><span class="ln">1503</span>                    <span class="hljs-comment">// Other sessions&#39; tests belong to different workers and would return NotRun.</span>
<a id="L1504"></a><span class="ln">1504</span>                    <span class="hljs-keyword">let</span> incomingIds <span class="hljs-symbol">=</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> tc <span class="hljs-symbol">-&gt;</span> tc.<span class="hljs-title">Id</span>)
<a id="L1505"></a><span class="ln">1505</span>                    <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.triggerExecutionForAffected
<a id="L1506"></a><span class="ln">1506</span>                      incomingIds <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">FileSave</span> (<span class="hljs-title">Some</span> sessionId) cycle&#39;
<a id="L1507"></a><span class="ln">1507</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L1508"></a><span class="ln">1508</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1509"></a><span class="ln">1509</span>                cycle&#39;, <span class="hljs-title">Some</span> (effects, locs)) model
<a id="L1510"></a><span class="ln">1510</span>          <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L1511"></a><span class="ln">1511</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Some</span> (effects, locs)) <span class="hljs-symbol">-&gt;</span> { model&#39; <span class="hljs-keyword">with</span> <span class="hljs-title">ResolvedSourceLocations</span> <span class="hljs-symbol">=</span> locs }, effects
<a id="L1512"></a><span class="ln">1512</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1513"></a><span class="ln">1513</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1514"></a><span class="ln">1514</span>  
<a id="L1515"></a><span class="ln">1515</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">LiveDiscoveryMerged</span> (sessionId, tests) <span class="hljs-symbol">-&gt;</span>
<a id="L1516"></a><span class="ln">1516</span>          <span class="hljs-comment">// Same merge as `TestsDiscovered` immediately above (source mapping,</span>
<a id="L1517"></a><span class="ln">1517</span>          <span class="hljs-comment">// DiscoveryGeneration bump, zero-test completion) — deliberately</span>
<a id="L1518"></a><span class="ln">1518</span>          <span class="hljs-comment">// WITHOUT its auto-run-every-discovered-test effect, which exists</span>
<a id="L1519"></a><span class="ln">1519</span>          <span class="hljs-comment">// for the one-time activation baseline, not the per-keystroke</span>
<a id="L1520"></a><span class="ln">1520</span>          <span class="hljs-comment">// eval-then-affected loop (Brief 4 — see the TuiEvent doc comment).</span>
<a id="L1521"></a><span class="ln">1521</span>          <span class="hljs-keyword">let</span> model&#39;, outcome <span class="hljs-symbol">=</span>
<a id="L1522"></a><span class="ln">1522</span>            tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1523"></a><span class="ln">1523</span>              <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> cycle.<span class="hljs-title">TestState</span>
<a id="L1524"></a><span class="ln">1524</span>              <span class="hljs-keyword">let</span> withSourceMap <span class="hljs-symbol">=</span>
<a id="L1525"></a><span class="ln">1525</span>                <span class="hljs-title">SessionTestAttribution</span>.mapDiscovered model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> sessionId model.<span class="hljs-title">SessionContext</span> state.<span class="hljs-title">SourceLocations</span>
<a id="L1526"></a><span class="ln">1526</span>                  (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.mergeDiscoveredTests [<span class="hljs-symbol">||</span>] tests)
<a id="L1527"></a><span class="ln">1527</span>              <span class="hljs-keyword">let</span> sessionDiscovery <span class="hljs-symbol">=</span>
<a id="L1528"></a><span class="ln">1528</span>                <span class="hljs-title">Map</span>.add sessionId <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">Completed</span> state.<span class="hljs-title">SessionDiscovery</span>
<a id="L1529"></a><span class="ln">1529</span>              <span class="hljs-keyword">let</span> locs <span class="hljs-symbol">=</span>
<a id="L1530"></a><span class="ln">1530</span>                <span class="hljs-keyword">let</span> emptyGraph <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CellDependencyGraph</span>.<span class="hljs-title">CellGraph</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Cells</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty; <span class="hljs-title">Edges</span> <span class="hljs-symbol">=</span> [] }
<a id="L1531"></a><span class="ln">1531</span>                <span class="hljs-title">Features</span>.<span class="hljs-title">TestSourceResolver</span>.resolveTestLocations emptyGraph (<span class="hljs-title">Array</span>.toList tests)
<a id="L1532"></a><span class="ln">1532</span>              <span class="hljs-keyword">let</span> firstCompletion <span class="hljs-symbol">=</span> state.<span class="hljs-title">LastDiscoveryTime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">MinValue</span>
<a id="L1533"></a><span class="ln">1533</span>              <span class="hljs-keyword">let</span> meaningfulChange <span class="hljs-symbol">=</span>
<a id="L1534"></a><span class="ln">1534</span>                state.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">&lt;&gt;</span> withSourceMap
<a id="L1535"></a><span class="ln">1535</span>                <span class="hljs-symbol">||</span> state.<span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">&lt;&gt;</span> sessionDiscovery
<a id="L1536"></a><span class="ln">1536</span>                <span class="hljs-symbol">||</span> model.<span class="hljs-title">ResolvedSourceLocations</span> <span class="hljs-symbol">&lt;&gt;</span> locs
<a id="L1537"></a><span class="ln">1537</span>                <span class="hljs-symbol">||</span> (firstCompletion <span class="hljs-symbol">&amp;&amp;</span> state.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>)
<a id="L1538"></a><span class="ln">1538</span>              <span class="hljs-keyword">match</span> meaningfulChange <span class="hljs-keyword">with</span>
<a id="L1539"></a><span class="ln">1539</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> cycle, <span class="hljs-title">None</span>
<a id="L1540"></a><span class="ln">1540</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1541"></a><span class="ln">1541</span>                <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span> recomputeStatuses cycle (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1542"></a><span class="ln">1542</span>                  { s <span class="hljs-keyword">with</span>
<a id="L1543"></a><span class="ln">1543</span>                      <span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> withSourceMap
<a id="L1544"></a><span class="ln">1544</span>                      <span class="hljs-title">LastDiscoveryTime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L1545"></a><span class="ln">1545</span>                      <span class="hljs-title">DiscoveryGeneration</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">DiscoveryGeneration</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L1546"></a><span class="ln">1546</span>                      <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> sessionDiscovery })
<a id="L1547"></a><span class="ln">1547</span>                cycle&#39;, <span class="hljs-title">Some</span> locs) model
<a id="L1548"></a><span class="ln">1548</span>          <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L1549"></a><span class="ln">1549</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Some</span> locs) <span class="hljs-symbol">-&gt;</span> { model&#39; <span class="hljs-keyword">with</span> <span class="hljs-title">ResolvedSourceLocations</span> <span class="hljs-symbol">=</span> locs }, []
<a id="L1550"></a><span class="ln">1550</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1551"></a><span class="ln">1551</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L1552"></a><span class="ln">1552</span>  
<a id="L1553"></a><span class="ln">1553</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestSourceLocations</span> locations <span class="hljs-symbol">-&gt;</span>
<a id="L1554"></a><span class="ln">1554</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">ResolvedSourceLocations</span> <span class="hljs-symbol">=</span> locations }, []
<a id="L1555"></a><span class="ln">1555</span>  
<a id="L1556"></a><span class="ln">1556</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestRunStarted</span> (testIds, sessionId) <span class="hljs-symbol">-&gt;</span>
<a id="L1557"></a><span class="ln">1557</span>          <span class="hljs-keyword">let</span> model&#39;, _ <span class="hljs-symbol">=</span>
<a id="L1558"></a><span class="ln">1558</span>            tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1559"></a><span class="ln">1559</span>              <span class="hljs-keyword">let</span> nextAffected <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofArray testIds
<a id="L1560"></a><span class="ln">1560</span>              <span class="hljs-keyword">let</span> changedIds <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.union cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">AffectedTests</span> nextAffected
<a id="L1561"></a><span class="ln">1561</span>              <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span>
<a id="L1562"></a><span class="ln">1562</span>                refreshStatusesForChangedIds cycle changedIds (<span class="hljs-keyword">fun</span> priorState <span class="hljs-symbol">-&gt;</span>
<a id="L1563"></a><span class="ln">1563</span>                  <span class="hljs-keyword">let</span> phase, gen <span class="hljs-symbol">=</span> <span class="hljs-title">TestRunPhase</span>.startRun priorState.<span class="hljs-title">LastGeneration</span>
<a id="L1564"></a><span class="ln">1564</span>                  <span class="hljs-keyword">let</span> phases, displaced <span class="hljs-symbol">=</span>
<a id="L1565"></a><span class="ln">1565</span>                    <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L1566"></a><span class="ln">1566</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L1567"></a><span class="ln">1567</span>                      priorState.<span class="hljs-title">RunPhases</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sid phase,
<a id="L1568"></a><span class="ln">1568</span>                      <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RequestedRuns</span>.supersede sid gen priorState
<a id="L1569"></a><span class="ln">1569</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> priorState.<span class="hljs-title">RunPhases</span>, priorState
<a id="L1570"></a><span class="ln">1570</span>                  { displaced <span class="hljs-keyword">with</span> <span class="hljs-title">LastGeneration</span> <span class="hljs-symbol">=</span> gen; <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> nextAffected; <span class="hljs-title">RunPhases</span> <span class="hljs-symbol">=</span> phases })
<a id="L1571"></a><span class="ln">1571</span>              cycle&#39;, ()) model
<a id="L1572"></a><span class="ln">1572</span>          model&#39;, []
<a id="L1573"></a><span class="ln">1573</span>  
<a id="L1574"></a><span class="ln">1574</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestRunStartedAt</span> (testIds, sessionId, generation) <span class="hljs-symbol">-&gt;</span>
<a id="L1575"></a><span class="ln">1575</span>          <span class="hljs-keyword">let</span> model&#39;, _ <span class="hljs-symbol">=</span>
<a id="L1576"></a><span class="ln">1576</span>            tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1577"></a><span class="ln">1577</span>              <span class="hljs-keyword">let</span> nextAffected <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofArray testIds
<a id="L1578"></a><span class="ln">1578</span>              <span class="hljs-keyword">let</span> changedIds <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.union cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">AffectedTests</span> nextAffected
<a id="L1579"></a><span class="ln">1579</span>              <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span>
<a id="L1580"></a><span class="ln">1580</span>                refreshStatusesForChangedIds cycle changedIds (<span class="hljs-keyword">fun</span> priorState <span class="hljs-symbol">-&gt;</span>
<a id="L1581"></a><span class="ln">1581</span>                  { <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RequestedRuns</span>.started sessionId generation priorState <span class="hljs-keyword">with</span>
<a id="L1582"></a><span class="ln">1582</span>                      <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> nextAffected })
<a id="L1583"></a><span class="ln">1583</span>              cycle&#39;, ()) model
<a id="L1584"></a><span class="ln">1584</span>          model&#39;, []
<a id="L1585"></a><span class="ln">1585</span>  
<a id="L1586"></a><span class="ln">1586</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestResultsBatch</span> (sessionId, results) <span class="hljs-symbol">-&gt;</span>
<a id="L1587"></a><span class="ln">1587</span>          applyBufferedTestResults sessionId [ results ] model
<a id="L1588"></a><span class="ln">1588</span>  
<a id="L1589"></a><span class="ln">1589</span>        <span class="hljs-comment">// A debug run&#39;s verdict lands on the row of the session that held the test. It is not a flake sample, a line of</span>
<a id="L1590"></a><span class="ln">1590</span>        <span class="hljs-comment">// the run summary or a discovery, and a ticket records once (DebugRunRecord).</span>
<a id="L1591"></a><span class="ln">1591</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">DebugRunFinished</span> record <span class="hljs-symbol">-&gt;</span>
<a id="L1592"></a><span class="ln">1592</span>          <span class="hljs-keyword">let</span> recorded, _ <span class="hljs-symbol">=</span>
<a id="L1593"></a><span class="ln">1593</span>            tryUpdateLiveTestingState (<span class="hljs-title">Some</span> record.<span class="hljs-title">OwnerSession</span>) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1594"></a><span class="ln">1594</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DebugRunRecord</span>.plan record cycle.<span class="hljs-title">DebugTickets</span> <span class="hljs-keyword">with</span>
<a id="L1595"></a><span class="ln">1595</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> cycle, ()
<a id="L1596"></a><span class="ln">1596</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (changedIds, update, tickets) <span class="hljs-symbol">-&gt;</span>
<a id="L1597"></a><span class="ln">1597</span>                { refreshStatusesForChangedIds cycle changedIds update <span class="hljs-keyword">with</span> <span class="hljs-title">DebugTickets</span> <span class="hljs-symbol">=</span> tickets }, ()) model
<a id="L1598"></a><span class="ln">1598</span>          recorded, []
<a id="L1599"></a><span class="ln">1599</span>  
<a id="L1600"></a><span class="ln">1600</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestRunCompleted</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L1601"></a><span class="ln">1601</span>          <span class="hljs-keyword">let</span> model&#39;, replayEffects <span class="hljs-symbol">=</span>
<a id="L1602"></a><span class="ln">1602</span>            tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1603"></a><span class="ln">1603</span>              <span class="hljs-keyword">let</span> priorState <span class="hljs-symbol">=</span>
<a id="L1604"></a><span class="ln">1604</span>                <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L1605"></a><span class="ln">1605</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RequestedRuns</span>.completed sid cycle.<span class="hljs-title">TestState</span>
<a id="L1606"></a><span class="ln">1606</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> cycle.<span class="hljs-title">TestState</span>
<a id="L1607"></a><span class="ln">1607</span>              <span class="hljs-keyword">let</span> changedIds <span class="hljs-symbol">=</span> priorState.<span class="hljs-title">AffectedTests</span>
<a id="L1608"></a><span class="ln">1608</span>              <span class="hljs-keyword">let</span> updatedState <span class="hljs-symbol">=</span>
<a id="L1609"></a><span class="ln">1609</span>                <span class="hljs-keyword">let</span> phases <span class="hljs-symbol">=</span>
<a id="L1610"></a><span class="ln">1610</span>                  <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L1611"></a><span class="ln">1611</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> priorState.<span class="hljs-title">RunPhases</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sid <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunPhase</span>.<span class="hljs-title">Idle</span>
<a id="L1612"></a><span class="ln">1612</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> priorState.<span class="hljs-title">RunPhases</span>
<a id="L1613"></a><span class="ln">1613</span>                { priorState <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.empty; <span class="hljs-title">RunPhases</span> <span class="hljs-symbol">=</span> phases }
<a id="L1614"></a><span class="ln">1614</span>              <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span>
<a id="L1615"></a><span class="ln">1615</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty priorState.<span class="hljs-title">StatusIndex</span>.<span class="hljs-title">Entries</span> <span class="hljs-keyword">with</span>
<a id="L1616"></a><span class="ln">1616</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1617"></a><span class="ln">1617</span>                  finalizeLiveTestingState
<a id="L1618"></a><span class="ln">1618</span>                    <span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">Recompute</span>
<a id="L1619"></a><span class="ln">1619</span>                    cycle
<a id="L1620"></a><span class="ln">1620</span>                    updatedState
<a id="L1621"></a><span class="ln">1621</span>                  <span class="hljs-symbol">|&gt;</span> fst
<a id="L1622"></a><span class="ln">1622</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1623"></a><span class="ln">1623</span>                  <span class="hljs-keyword">let</span> patchedState, changedEntries <span class="hljs-symbol">=</span>
<a id="L1624"></a><span class="ln">1624</span>                    <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTesting</span>.patchStatusEntriesForChangedIds
<a id="L1625"></a><span class="ln">1625</span>                      priorState
<a id="L1626"></a><span class="ln">1626</span>                      updatedState
<a id="L1627"></a><span class="ln">1627</span>                      changedIds
<a id="L1628"></a><span class="ln">1628</span>                  finalizeLiveTestingState
<a id="L1629"></a><span class="ln">1629</span>                    (<span class="hljs-title">LiveTestingStatusRefresh</span>.<span class="hljs-title">PatchChangedEntries</span> changedEntries)
<a id="L1630"></a><span class="ln">1630</span>                    cycle
<a id="L1631"></a><span class="ln">1631</span>                    patchedState
<a id="L1632"></a><span class="ln">1632</span>                  <span class="hljs-symbol">|&gt;</span> fst
<a id="L1633"></a><span class="ln">1633</span>              <span class="hljs-keyword">let</span> replayEffects, cycle&#39;&#39; <span class="hljs-symbol">=</span>
<a id="L1634"></a><span class="ln">1634</span>                <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.promoteQueuedRebuild sessionId cycle&#39;
<a id="L1635"></a><span class="ln">1635</span>              cycle&#39;&#39;, replayEffects) model
<a id="L1636"></a><span class="ln">1636</span>          <span class="hljs-keyword">let</span> summary <span class="hljs-symbol">=</span>
<a id="L1637"></a><span class="ln">1637</span>            model&#39;.<span class="hljs-title">PendingRunSummary</span>
<a id="L1638"></a><span class="ln">1638</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">PendingRunSummary</span>.toOutputLine
<a id="L1639"></a><span class="ln">1639</span>          <span class="hljs-keyword">let</span> completedModel <span class="hljs-symbol">=</span>
<a id="L1640"></a><span class="ln">1640</span>            { model&#39; <span class="hljs-keyword">with</span>
<a id="L1641"></a><span class="ln">1641</span>                <span class="hljs-title">PendingRunSummary</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PendingRunSummary</span>.empty
<a id="L1642"></a><span class="ln">1642</span>                <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine summary model&#39;.<span class="hljs-title">RecentOutput</span> }
<a id="L1643"></a><span class="ln">1643</span>          <span class="hljs-keyword">let</span> completedEffects <span class="hljs-symbol">=</span>
<a id="L1644"></a><span class="ln">1644</span>            replayEffects
<a id="L1645"></a><span class="ln">1645</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue []
<a id="L1646"></a><span class="ln">1646</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L1647"></a><span class="ln">1647</span>          <span class="hljs-comment">// The run&#39;s results have all landed: confirm what ran against evaluated code, or judge what ran</span>
<a id="L1648"></a><span class="ln">1648</span>          <span class="hljs-comment">// against a build.</span>
<a id="L1649"></a><span class="ln">1649</span>          <span class="hljs-keyword">let</span> confirmedModel, confirmationEffects <span class="hljs-symbol">=</span> completeRunBasis sessionId completedModel
<a id="L1650"></a><span class="ln">1650</span>          confirmedModel, completedEffects <span class="hljs-symbol">@</span> confirmationEffects
<a id="L1651"></a><span class="ln">1651</span>  
<a id="L1652"></a><span class="ln">1652</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">EvaluatedRunBegan</span> (sessionId, content, testIds) <span class="hljs-symbol">-&gt;</span>
<a id="L1653"></a><span class="ln">1653</span>          <span class="hljs-keyword">let</span> began, _ <span class="hljs-symbol">=</span>
<a id="L1654"></a><span class="ln">1654</span>            tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1655"></a><span class="ln">1655</span>              { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">RunBasis</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunBasis</span>.<span class="hljs-title">Evaluated</span> (content, <span class="hljs-title">List</span>.ofArray testIds) }, ()) model
<a id="L1656"></a><span class="ln">1656</span>          began, []
<a id="L1657"></a><span class="ln">1657</span>  
<a id="L1658"></a><span class="ln">1658</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">BuildConfirmation</span> (sessionId, event) <span class="hljs-symbol">-&gt;</span>
<a id="L1659"></a><span class="ln">1659</span>          stepConfirmation (<span class="hljs-title">Some</span> sessionId) event model
<a id="L1660"></a><span class="ln">1660</span>  
<a id="L1661"></a><span class="ln">1661</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">LivePauseChanged</span> (sessionId, pause) <span class="hljs-symbol">-&gt;</span>
<a id="L1662"></a><span class="ln">1662</span>          <span class="hljs-keyword">let</span> changed, planned <span class="hljs-symbol">=</span>
<a id="L1663"></a><span class="ln">1663</span>            tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1664"></a><span class="ln">1664</span>              <span class="hljs-keyword">let</span> wasPaused <span class="hljs-symbol">=</span> cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">Pause</span>
<a id="L1665"></a><span class="ln">1665</span>              <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span> { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> { cycle.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">Pause</span> <span class="hljs-symbol">=</span> pause } }
<a id="L1666"></a><span class="ln">1666</span>              <span class="hljs-keyword">match</span> wasPaused, pause <span class="hljs-keyword">with</span>
<a id="L1667"></a><span class="ln">1667</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LivePause</span>.<span class="hljs-title">Paused</span>, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LivePause</span>.<span class="hljs-title">Live</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1668"></a><span class="ln">1668</span>                <span class="hljs-comment">// Resuming judges what went stale while paused. The session&#39;s evaluated code followed every</span>
<a id="L1669"></a><span class="ln">1669</span>                <span class="hljs-comment">// edit meanwhile, so these run against it: the rows say so, and a real build confirms them.</span>
<a id="L1670"></a><span class="ln">1670</span>                <span class="hljs-keyword">let</span> toRun <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">PolicyFilter</span>.resumeSelection cycle&#39;.<span class="hljs-title">TestState</span>
<a id="L1671"></a><span class="ln">1671</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty toRun <span class="hljs-keyword">with</span>
<a id="L1672"></a><span class="ln">1672</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> cycle&#39;, []
<a id="L1673"></a><span class="ln">1673</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1674"></a><span class="ln">1674</span>                  <span class="hljs-keyword">let</span> owner <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId cycle&#39;.<span class="hljs-title">TestState</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse sessionId
<a id="L1675"></a><span class="ln">1675</span>                  <span class="hljs-keyword">let</span> sessionMaps <span class="hljs-symbol">=</span>
<a id="L1676"></a><span class="ln">1676</span>                    owner
<a id="L1677"></a><span class="ln">1677</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-keyword">fun</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.tryFind sid cycle&#39;.<span class="hljs-title">InstrumentationMaps</span>)
<a id="L1678"></a><span class="ln">1678</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue [<span class="hljs-symbol">||</span>]
<a id="L1679"></a><span class="ln">1679</span>                  <span class="hljs-keyword">let</span> run <span class="hljs-symbol">=</span>
<a id="L1680"></a><span class="ln">1680</span>                    <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunAffectedTests</span>
<a id="L1681"></a><span class="ln">1681</span>                      { <span class="hljs-title">Tests</span> <span class="hljs-symbol">=</span> toRun
<a id="L1682"></a><span class="ln">1682</span>                        <span class="hljs-title">Trigger</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">FileSave</span>
<a id="L1683"></a><span class="ln">1683</span>                        <span class="hljs-title">TreeSitterElapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L1684"></a><span class="ln">1684</span>                        <span class="hljs-title">FcsElapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L1685"></a><span class="ln">1685</span>                        <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> owner
<a id="L1686"></a><span class="ln">1686</span>                        <span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">=</span> sessionMaps }
<a id="L1687"></a><span class="ln">1687</span>                  <span class="hljs-comment">// The tests that run are the ones the eval just produced: the session&#39;s copies of them are</span>
<a id="L1688"></a><span class="ln">1688</span>                  <span class="hljs-comment">// the compiled ones, which do not know about the edits made while paused. So the run goes</span>
<a id="L1689"></a><span class="ln">1689</span>                  <span class="hljs-comment">// through the same eval-then-run the keystroke path uses, when there is a buffer to eval;</span>
<a id="L1690"></a><span class="ln">1690</span>                  <span class="hljs-comment">// that path also records that the verdicts are evaluated ones.</span>
<a id="L1691"></a><span class="ln">1691</span>                  cycle&#39;,
<a id="L1692"></a><span class="ln">1692</span>                  <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffects</span>.redirectToEvalBuffer
<a id="L1693"></a><span class="ln">1693</span>                    cycle&#39;.<span class="hljs-title">LatestContent</span>
<a id="L1694"></a><span class="ln">1694</span>                    (cycle&#39;.<span class="hljs-title">ActiveFile</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>)
<a id="L1695"></a><span class="ln">1695</span>                    [ run ]
<a id="L1696"></a><span class="ln">1696</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> cycle&#39;, []) model
<a id="L1697"></a><span class="ln">1697</span>          changed, (planned <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue [] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>)
<a id="L1698"></a><span class="ln">1698</span>  
<a id="L1699"></a><span class="ln">1699</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">LiveScopeChanged</span> (sessionId, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1700"></a><span class="ln">1700</span>          <span class="hljs-keyword">let</span> scoped, _ <span class="hljs-symbol">=</span>
<a id="L1701"></a><span class="ln">1701</span>            tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1702"></a><span class="ln">1702</span>              { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> { cycle.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> scope } }, ()) model
<a id="L1703"></a><span class="ln">1703</span>          scoped, []
<a id="L1704"></a><span class="ln">1704</span>  
<a id="L1705"></a><span class="ln">1705</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">LiveTestingEnabled</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1706"></a><span class="ln">1706</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1707"></a><span class="ln">1707</span>            refreshStatusesKeepingEntries model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1708"></a><span class="ln">1708</span>              { s <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> })
<a id="L1709"></a><span class="ln">1709</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, []
<a id="L1710"></a><span class="ln">1710</span>  
<a id="L1711"></a><span class="ln">1711</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">LiveTestingDisabled</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1712"></a><span class="ln">1712</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1713"></a><span class="ln">1713</span>            refreshStatusesKeepingEntries model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1714"></a><span class="ln">1714</span>              { s <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> })
<a id="L1715"></a><span class="ln">1715</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, []
<a id="L1716"></a><span class="ln">1716</span>  
<a id="L1717"></a><span class="ln">1717</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">AffectedTestsComputed</span> (testIds, changedSymbolNames) <span class="hljs-symbol">-&gt;</span>
<a id="L1718"></a><span class="ln">1718</span>          <span class="hljs-comment">// Augment the worker&#39;s NAME-matched set with the live FCS symbol-use</span>
<a id="L1719"></a><span class="ln">1719</span>          <span class="hljs-comment">// graph so a test in another module that USES a changed symbol is not</span>
<a id="L1720"></a><span class="ln">1720</span>          <span class="hljs-comment">// missed (roast-7 &#167;4 follow-up). Fail-safe: augmentAffectedWithGraph</span>
<a id="L1721"></a><span class="ln">1721</span>          <span class="hljs-comment">// returns a superset — it can only add correct tests, never drop one.</span>
<a id="L1722"></a><span class="ln">1722</span>          <span class="hljs-keyword">let</span> testIds <span class="hljs-symbol">=</span>
<a id="L1723"></a><span class="ln">1723</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingHook</span>.augmentAffectedWithGraph
<a id="L1724"></a><span class="ln">1724</span>              testIds changedSymbolNames model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DepGraph</span>
<a id="L1725"></a><span class="ln">1725</span>          <span class="hljs-keyword">let</span> changedIds <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofArray testIds
<a id="L1726"></a><span class="ln">1726</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1727"></a><span class="ln">1727</span>            refreshStatusesForChangedIds model.<span class="hljs-title">LiveTesting</span> changedIds (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1728"></a><span class="ln">1728</span>              { <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.noteReload s <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> changedIds })
<a id="L1729"></a><span class="ln">1729</span>          <span class="hljs-comment">// Primary belongs wholly to one session (see `LiveTestState.ownerSessionId`).</span>
<a id="L1730"></a><span class="ln">1730</span>          <span class="hljs-keyword">let</span> targetSession <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId lt.<span class="hljs-title">TestState</span>
<a id="L1731"></a><span class="ln">1731</span>          <span class="hljs-comment">// Quarantine gate: a test QuarantineLogic.evaluate quarantined (see</span>
<a id="L1732"></a><span class="ln">1732</span>          <span class="hljs-comment">// `evaluateQuarantineForBatch`) is excluded from the next selection —</span>
<a id="L1733"></a><span class="ln">1733</span>          <span class="hljs-comment">// closing the gap where QuarantineLogic had zero non-test callers.</span>
<a id="L1734"></a><span class="ln">1734</span>          <span class="hljs-comment">// Never silent: excluded ids are recorded on the cycle&#39;s LastDecision</span>
<a id="L1735"></a><span class="ln">1735</span>          <span class="hljs-comment">// (the existing suppressed/deferred reporting channel used for</span>
<a id="L1736"></a><span class="ln">1736</span>          <span class="hljs-comment">// policy-deferred tests) and echoed to the session output.</span>
<a id="L1737"></a><span class="ln">1737</span>          <span class="hljs-keyword">let</span> runIds, quarantinedIds <span class="hljs-symbol">=</span>
<a id="L1738"></a><span class="ln">1738</span>            testIds
<a id="L1739"></a><span class="ln">1739</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.partition (<span class="hljs-keyword">fun</span> id <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">QuarantineLogic</span>.isQuarantined id lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">Quarantined</span>))
<a id="L1740"></a><span class="ln">1740</span>          <span class="hljs-keyword">let</span> fullNameOf id <span class="hljs-symbol">=</span>
<a id="L1741"></a><span class="ln">1741</span>            lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span>
<a id="L1742"></a><span class="ln">1742</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFind (<span class="hljs-keyword">fun</span> tc <span class="hljs-symbol">-&gt;</span> tc.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id)
<a id="L1743"></a><span class="ln">1743</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> tc <span class="hljs-symbol">-&gt;</span> tc.<span class="hljs-title">FullName</span>)
<a id="L1744"></a><span class="ln">1744</span>          <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L1745"></a><span class="ln">1745</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.triggerExecutionForAffected
<a id="L1746"></a><span class="ln">1746</span>              runIds <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">FileSave</span> targetSession lt
<a id="L1747"></a><span class="ln">1747</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L1748"></a><span class="ln">1748</span>          <span class="hljs-comment">// A busy session owes this run: the save that asked for it will not ask again.</span>
<a id="L1749"></a><span class="ln">1749</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.queueAffectedWhenBusy runIds <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">FileSave</span> targetSession lt
<a id="L1750"></a><span class="ln">1750</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty quarantinedIds <span class="hljs-keyword">with</span>
<a id="L1751"></a><span class="ln">1751</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, effects
<a id="L1752"></a><span class="ln">1752</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1753"></a><span class="ln">1753</span>            <span class="hljs-keyword">let</span> quarantinedNames <span class="hljs-symbol">=</span> quarantinedIds <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose fullNameOf
<a id="L1754"></a><span class="ln">1754</span>            <span class="hljs-keyword">let</span> decision <span class="hljs-symbol">=</span>
<a id="L1755"></a><span class="ln">1755</span>              <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingDecision</span>.fromSelection
<a id="L1756"></a><span class="ln">1756</span>                (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RerunCause</span>.<span class="hljs-title">FileSaved</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L1757"></a><span class="ln">1757</span>                <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SelectionPrecision</span>.<span class="hljs-title">SuppressedByPolicy</span>
<a id="L1758"></a><span class="ln">1758</span>                changedSymbolNames
<a id="L1759"></a><span class="ln">1759</span>                (runIds <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose fullNameOf)
<a id="L1760"></a><span class="ln">1760</span>                quarantinedNames
<a id="L1761"></a><span class="ln">1761</span>                (sprintf <span class="hljs-string">&quot;%d test(s) quarantined for flakiness — excluded from this run.&quot;</span> quarantinedNames.<span class="hljs-title">Length</span>)
<a id="L1762"></a><span class="ln">1762</span>            <span class="hljs-keyword">let</span> lt&#39; <span class="hljs-symbol">=</span> { lt <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> { lt.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">LastDecision</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> decision } }
<a id="L1763"></a><span class="ln">1763</span>            <span class="hljs-keyword">let</span> quarantineLine <span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> <span class="hljs-symbol">=</span>
<a id="L1764"></a><span class="ln">1764</span>              { <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OutputKind</span>.<span class="hljs-title">System</span>
<a id="L1765"></a><span class="ln">1765</span>                <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s Quarantined (flaky), skipped: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>) (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span> quarantinedNames)
<a id="L1766"></a><span class="ln">1766</span>                <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L1767"></a><span class="ln">1767</span>                <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> targetSession <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span> }
<a id="L1768"></a><span class="ln">1768</span>            { model <span class="hljs-keyword">with</span>
<a id="L1769"></a><span class="ln">1769</span>                <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt&#39;
<a id="L1770"></a><span class="ln">1770</span>                <span class="hljs-title">RecentOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.addOutputLine quarantineLine model.<span class="hljs-title">RecentOutput</span> },
<a id="L1771"></a><span class="ln">1771</span>            effects
<a id="L1772"></a><span class="ln">1772</span>  
<a id="L1773"></a><span class="ln">1773</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">RunTestsRequested</span> (requestedSession, tests, requestId) <span class="hljs-symbol">-&gt;</span>
<a id="L1774"></a><span class="ln">1774</span>          <span class="hljs-comment">// Routed to its own cycle (Primary/Background — mirrors</span>
<a id="L1775"></a><span class="ln">1775</span>          <span class="hljs-comment">// CoverageBitmapCollected/TestRunStarted). `None` -&gt; Primary as before.</span>
<a id="L1776"></a><span class="ln">1776</span>          <span class="hljs-keyword">let</span> testIds <span class="hljs-symbol">=</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Id</span>)
<a id="L1777"></a><span class="ln">1777</span>          <span class="hljs-keyword">let</span> changedIds <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofArray testIds
<a id="L1778"></a><span class="ln">1778</span>          <span class="hljs-keyword">let</span> model&#39;, effects <span class="hljs-symbol">=</span>
<a id="L1779"></a><span class="ln">1779</span>            tryUpdateLiveTestingState requestedSession (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1780"></a><span class="ln">1780</span>              <span class="hljs-comment">// Explicit session id wins; else the cycle&#39;s own owner, as before.</span>
<a id="L1781"></a><span class="ln">1781</span>              <span class="hljs-keyword">let</span> targetSession <span class="hljs-symbol">=</span>
<a id="L1782"></a><span class="ln">1782</span>                <span class="hljs-keyword">match</span> requestedSession <span class="hljs-keyword">with</span>
<a id="L1783"></a><span class="ln">1783</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> requestedSession
<a id="L1784"></a><span class="ln">1784</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId cycle.<span class="hljs-title">TestState</span>
<a id="L1785"></a><span class="ln">1785</span>              <span class="hljs-keyword">let</span> request (sessionMaps<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">InstrumentationMap</span> array) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunRequest</span> <span class="hljs-symbol">=</span>
<a id="L1786"></a><span class="ln">1786</span>                { <span class="hljs-title">Tests</span> <span class="hljs-symbol">=</span> tests
<a id="L1787"></a><span class="ln">1787</span>                  <span class="hljs-title">Trigger</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">ExplicitRun</span>
<a id="L1788"></a><span class="ln">1788</span>                  <span class="hljs-title">TreeSitterElapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L1789"></a><span class="ln">1789</span>                  <span class="hljs-title">FcsElapsed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L1790"></a><span class="ln">1790</span>                  <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> targetSession
<a id="L1791"></a><span class="ln">1791</span>                  <span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">=</span> sessionMaps }
<a id="L1792"></a><span class="ln">1792</span>              <span class="hljs-keyword">let</span> mapsFor (lt<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>) <span class="hljs-symbol">=</span>
<a id="L1793"></a><span class="ln">1793</span>                <span class="hljs-keyword">match</span> targetSession <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.tryFind s lt.<span class="hljs-title">InstrumentationMaps</span>) <span class="hljs-keyword">with</span>
<a id="L1794"></a><span class="ln">1794</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> maps <span class="hljs-symbol">-&gt;</span> maps
<a id="L1795"></a><span class="ln">1795</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> lt.<span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.values <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.collect id <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.ofSeq
<a id="L1796"></a><span class="ln">1796</span>              <span class="hljs-keyword">match</span> targetSession, <span class="hljs-title">Array</span>.isEmpty tests <span class="hljs-keyword">with</span>
<a id="L1797"></a><span class="ln">1797</span>              <span class="hljs-symbol">|</span> _, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> cycle, []
<a id="L1798"></a><span class="ln">1798</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1799"></a><span class="ln">1799</span>                <span class="hljs-comment">// The run&#39;s generation is allocated ONCE, here, and carried by the</span>
<a id="L1800"></a><span class="ln">1800</span>                <span class="hljs-comment">// run (RunRequestedTests -&gt; TestRunStartedAt). The phase is not</span>
<a id="L1801"></a><span class="ln">1801</span>                <span class="hljs-comment">// set until the worker actually starts it: until then another</span>
<a id="L1802"></a><span class="ln">1802</span>                <span class="hljs-comment">// run&#39;s results may still be arriving and must not be stamped</span>
<a id="L1803"></a><span class="ln">1803</span>                <span class="hljs-comment">// with this run&#39;s generation.</span>
<a id="L1804"></a><span class="ln">1804</span>                <span class="hljs-keyword">let</span> requested, allocated <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RequestedRuns</span>.request requestId sid (<span class="hljs-title">List</span>.ofArray testIds) cycle.<span class="hljs-title">TestState</span>
<a id="L1805"></a><span class="ln">1805</span>                <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1806"></a><span class="ln">1806</span>                  refreshStatusesForChangedIds cycle changedIds (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> { requested <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> changedIds })
<a id="L1807"></a><span class="ln">1807</span>                lt,
<a id="L1808"></a><span class="ln">1808</span>                [ <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunRequestedTests</span> (request (mapsFor lt), allocated)
<a id="L1809"></a><span class="ln">1809</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> ]
<a id="L1810"></a><span class="ln">1810</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1811"></a><span class="ln">1811</span>                <span class="hljs-comment">// No session to own the run&#39;s identity: the legacy path, bumped</span>
<a id="L1812"></a><span class="ln">1812</span>                <span class="hljs-comment">// when the worker starts it.</span>
<a id="L1813"></a><span class="ln">1813</span>                <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1814"></a><span class="ln">1814</span>                  refreshStatusesForChangedIds cycle changedIds (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> { s <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> changedIds })
<a id="L1815"></a><span class="ln">1815</span>                lt,
<a id="L1816"></a><span class="ln">1816</span>                [ <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunAffectedTests</span> (request (mapsFor lt))
<a id="L1817"></a><span class="ln">1817</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> ]) model
<a id="L1818"></a><span class="ln">1818</span>          model&#39;, (effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue [])
<a id="L1819"></a><span class="ln">1819</span>  
<a id="L1820"></a><span class="ln">1820</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">CoverageUpdated</span> coverage <span class="hljs-symbol">-&gt;</span>
<a id="L1821"></a><span class="ln">1821</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L1822"></a><span class="ln">1822</span>          <span class="hljs-comment">// Aggregate per file+line: multiple sequence points on same line → single annotation</span>
<a id="L1823"></a><span class="ln">1823</span>          <span class="hljs-keyword">let</span> annotations <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageAnnotation</span> array <span class="hljs-symbol">=</span>
<a id="L1824"></a><span class="ln">1824</span>            coverage.<span class="hljs-title">Slots</span>
<a id="L1825"></a><span class="ln">1825</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.mapi (<span class="hljs-keyword">fun</span> i slot <span class="hljs-symbol">-&gt;</span> slot, coverage.<span class="hljs-title">Hits</span>.[i])
<a id="L1826"></a><span class="ln">1826</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.groupBy (<span class="hljs-keyword">fun</span> (slot, _) <span class="hljs-symbol">-&gt;</span> slot.<span class="hljs-title">File</span>, slot.<span class="hljs-title">Line</span>)
<a id="L1827"></a><span class="ln">1827</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> ((file, line), slots) <span class="hljs-symbol">-&gt;</span>
<a id="L1828"></a><span class="ln">1828</span>              <span class="hljs-keyword">let</span> total <span class="hljs-symbol">=</span> slots.<span class="hljs-title">Length</span>
<a id="L1829"></a><span class="ln">1829</span>              <span class="hljs-keyword">let</span> covered <span class="hljs-symbol">=</span> slots <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter snd <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.length
<a id="L1830"></a><span class="ln">1830</span>              <span class="hljs-keyword">let</span> status <span class="hljs-symbol">=</span>
<a id="L1831"></a><span class="ln">1831</span>                <span class="hljs-keyword">match</span> covered <span class="hljs-keyword">with</span>
<a id="L1832"></a><span class="ln">1832</span>                <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1833"></a><span class="ln">1833</span>                  <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">NotCovered</span>
<a id="L1834"></a><span class="ln">1834</span>                <span class="hljs-symbol">|</span> c <span class="hljs-keyword">when</span> c <span class="hljs-symbol">=</span> total <span class="hljs-symbol">-&gt;</span>
<a id="L1835"></a><span class="ln">1835</span>                  <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span> (total, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageHealth</span>.<span class="hljs-title">AllPassing</span>)
<a id="L1836"></a><span class="ln">1836</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1837"></a><span class="ln">1837</span>                  <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span> (covered, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageHealth</span>.<span class="hljs-title">SomeFailing</span>)
<a id="L1838"></a><span class="ln">1838</span>              { <span class="hljs-title">Symbol</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s:%d&quot;</span> file line
<a id="L1839"></a><span class="ln">1839</span>                <span class="hljs-title">FilePath</span> <span class="hljs-symbol">=</span> file
<a id="L1840"></a><span class="ln">1840</span>                <span class="hljs-title">DefinitionLine</span> <span class="hljs-symbol">=</span> line
<a id="L1841"></a><span class="ln">1841</span>                <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> status
<a id="L1842"></a><span class="ln">1842</span>                <span class="hljs-title">BranchCoverage</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">BranchCoverage</span>.<span class="hljs-title">Unknown</span> })
<a id="L1843"></a><span class="ln">1843</span>          { model <span class="hljs-keyword">with</span>
<a id="L1844"></a><span class="ln">1844</span>              <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { lt <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> { lt.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">CoverageAnnotations</span> <span class="hljs-symbol">=</span> annotations } } }, []
<a id="L1845"></a><span class="ln">1845</span>  
<a id="L1846"></a><span class="ln">1846</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">CoverageBitmapCollected</span> (sessionId, testIds, bitmap) <span class="hljs-symbol">-&gt;</span>
<a id="L1847"></a><span class="ln">1847</span>          <span class="hljs-title">Instrumentation</span>.coverageBitmapsCollected.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L1848"></a><span class="ln">1848</span>          <span class="hljs-keyword">let</span> model&#39;, _ <span class="hljs-symbol">=</span>
<a id="L1849"></a><span class="ln">1849</span>            tryUpdateLiveTestingState sessionId (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L1850"></a><span class="ln">1850</span>              <span class="hljs-keyword">let</span> bitmaps <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageReading</span>.store cycle.<span class="hljs-title">RunBasis</span> testIds bitmap cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">TestCoverageBitmaps</span>
<a id="L1851"></a><span class="ln">1851</span>              { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> { cycle.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">TestCoverageBitmaps</span> <span class="hljs-symbol">=</span> bitmaps } }, ()) model
<a id="L1852"></a><span class="ln">1852</span>          model&#39;, []
<a id="L1853"></a><span class="ln">1853</span>  
<a id="L1854"></a><span class="ln">1854</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">RunPolicyChanged</span> (category, policy) <span class="hljs-symbol">-&gt;</span>
<a id="L1855"></a><span class="ln">1855</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> recomputeStatuses model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> { s <span class="hljs-keyword">with</span> <span class="hljs-title">RunPolicies</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add category policy s.<span class="hljs-title">RunPolicies</span> })
<a id="L1856"></a><span class="ln">1856</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, []
<a id="L1857"></a><span class="ln">1857</span>  
<a id="L1858"></a><span class="ln">1858</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">InstrumentationMapsReady</span> (sessionId, maps) <span class="hljs-symbol">-&gt;</span>
<a id="L1859"></a><span class="ln">1859</span>          <span class="hljs-title">Instrumentation</span>.coverageMapsReceived.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L1860"></a><span class="ln">1860</span>          <span class="hljs-keyword">let</span> totalProbes <span class="hljs-symbol">=</span> maps <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sumBy (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">TotalProbes</span>) <span class="hljs-symbol">|&gt;</span> int64
<a id="L1861"></a><span class="ln">1861</span>          <span class="hljs-title">Instrumentation</span>.coverageProbesTotal.<span class="hljs-title">Add</span>(totalProbes)
<a id="L1862"></a><span class="ln">1862</span>          <span class="hljs-keyword">let</span> model&#39;, _ <span class="hljs-symbol">=</span> tryUpdateLiveTestingState (<span class="hljs-title">Some</span> sessionId) (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span> { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add sessionId maps cycle.<span class="hljs-title">InstrumentationMaps</span> }, ()) model
<a id="L1863"></a><span class="ln">1863</span>          model&#39;, []
<a id="L1864"></a><span class="ln">1864</span>  
<a id="L1865"></a><span class="ln">1865</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestDiscoveryFailed</span> (sessionId, reason) <span class="hljs-symbol">-&gt;</span>
<a id="L1866"></a><span class="ln">1866</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> recomputeStatuses model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1867"></a><span class="ln">1867</span>            { s <span class="hljs-keyword">with</span>
<a id="L1868"></a><span class="ln">1868</span>                <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span>
<a id="L1869"></a><span class="ln">1869</span>                  <span class="hljs-title">Map</span>.add sessionId (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">Failed</span> reason) s.<span class="hljs-title">SessionDiscovery</span> })
<a id="L1870"></a><span class="ln">1870</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, []
<a id="L1871"></a><span class="ln">1871</span>  
<a id="L1872"></a><span class="ln">1872</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">ProvidersDetected</span> providers <span class="hljs-symbol">-&gt;</span>
<a id="L1873"></a><span class="ln">1873</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L1874"></a><span class="ln">1874</span>          { model <span class="hljs-keyword">with</span>
<a id="L1875"></a><span class="ln">1875</span>              <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { lt <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> { lt.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">DetectedProviders</span> <span class="hljs-symbol">=</span> providers } } }, []
<a id="L1876"></a><span class="ln">1876</span>  
<a id="L1877"></a><span class="ln">1877</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestCycleTimingRecorded</span> timing <span class="hljs-symbol">-&gt;</span>
<a id="L1878"></a><span class="ln">1878</span>          { model <span class="hljs-keyword">with</span>
<a id="L1879"></a><span class="ln">1879</span>              <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { model.<span class="hljs-title">LiveTesting</span> <span class="hljs-keyword">with</span> <span class="hljs-title">LastTiming</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> timing } }, []
<a id="L1880"></a><span class="ln">1880</span>  
<a id="L1881"></a><span class="ln">1881</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TuiEvent</span>.<span class="hljs-title">AssemblyLoadFailed</span> errors <span class="hljs-symbol">-&gt;</span>
<a id="L1882"></a><span class="ln">1882</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> recomputeStatuses model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1883"></a><span class="ln">1883</span>            { s <span class="hljs-keyword">with</span> <span class="hljs-title">AssemblyLoadErrors</span> <span class="hljs-symbol">=</span> errors })
<a id="L1884"></a><span class="ln">1884</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, []
<a id="L1885"></a><span class="ln">1885</span>  
<a id="L1886"></a><span class="ln">1886</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">CycleTheme</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1887"></a><span class="ln">1887</span>        <span class="hljs-keyword">let</span> name, theme <span class="hljs-symbol">=</span> <span class="hljs-title">ThemePresets</span>.cycleNext model.<span class="hljs-title">Theme</span>
<a id="L1888"></a><span class="ln">1888</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">Theme</span> <span class="hljs-symbol">=</span> theme; <span class="hljs-title">ThemeName</span> <span class="hljs-symbol">=</span> name }, []
<a id="L1889"></a><span class="ln">1889</span>  
<a id="L1890"></a><span class="ln">1890</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">EnableLiveTesting</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1891"></a><span class="ln">1891</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> <span class="hljs-keyword">with</span>
<a id="L1892"></a><span class="ln">1892</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1893"></a><span class="ln">1893</span>          model, []
<a id="L1894"></a><span class="ln">1894</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1895"></a><span class="ln">1895</span>          <span class="hljs-keyword">let</span> pendingDiscoverySessions <span class="hljs-symbol">=</span>
<a id="L1896"></a><span class="ln">1896</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1897"></a><span class="ln">1897</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L1898"></a><span class="ln">1898</span>              <span class="hljs-keyword">match</span> session.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L1899"></a><span class="ln">1899</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span>
<a id="L1900"></a><span class="ln">1900</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">SessionId</span>.value session.<span class="hljs-title">Id</span>)
<a id="L1901"></a><span class="ln">1901</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1902"></a><span class="ln">1902</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L1903"></a><span class="ln">1903</span>          <span class="hljs-comment">// Discovery is requested only when no tests are known yet; otherwise they just re-run.</span>
<a id="L1904"></a><span class="ln">1904</span>          <span class="hljs-keyword">let</span> markDiscovering discovery <span class="hljs-symbol">=</span>
<a id="L1905"></a><span class="ln">1905</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-keyword">with</span>
<a id="L1906"></a><span class="ln">1906</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1907"></a><span class="ln">1907</span>              pendingDiscoverySessions
<a id="L1908"></a><span class="ln">1908</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.fold (<span class="hljs-keyword">fun</span> progress sessionId <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add sessionId <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">InProgress</span> progress) discovery
<a id="L1909"></a><span class="ln">1909</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> discovery
<a id="L1910"></a><span class="ln">1910</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1911"></a><span class="ln">1911</span>            refreshStatusesKeepingEntries model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1912"></a><span class="ln">1912</span>              { s <span class="hljs-keyword">with</span>
<a id="L1913"></a><span class="ln">1913</span>                  <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L1914"></a><span class="ln">1914</span>                  <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> markDiscovering s.<span class="hljs-title">SessionDiscovery</span> })
<a id="L1915"></a><span class="ln">1915</span>          <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L1916"></a><span class="ln">1916</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-keyword">with</span>
<a id="L1917"></a><span class="ln">1917</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RequestInitialDiscovery</span>]
<a id="L1918"></a><span class="ln">1918</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1919"></a><span class="ln">1919</span>              <span class="hljs-comment">// Primary belongs wholly to one session (see `LiveTestState.ownerSessionId`).</span>
<a id="L1920"></a><span class="ln">1920</span>              <span class="hljs-keyword">let</span> targetSession <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.ownerSessionId lt.<span class="hljs-title">TestState</span>
<a id="L1921"></a><span class="ln">1921</span>              <span class="hljs-keyword">let</span> allIds <span class="hljs-symbol">=</span> lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> tc <span class="hljs-symbol">-&gt;</span> tc.<span class="hljs-title">Id</span>)
<a id="L1922"></a><span class="ln">1922</span>              <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.triggerExecutionForAffected
<a id="L1923"></a><span class="ln">1923</span>                allIds <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">ExplicitRun</span> targetSession lt
<a id="L1924"></a><span class="ln">1924</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L1925"></a><span class="ln">1925</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L1926"></a><span class="ln">1926</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1927"></a><span class="ln">1927</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L1928"></a><span class="ln">1928</span>              <span class="hljs-keyword">match</span> session.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L1929"></a><span class="ln">1929</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span>
<a id="L1930"></a><span class="ln">1930</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1931"></a><span class="ln">1931</span>                <span class="hljs-title">Some</span> (<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RegisterFileWatcher</span>
<a id="L1932"></a><span class="ln">1932</span>                  (<span class="hljs-title">SessionId</span>.value session.<span class="hljs-title">Id</span>, session.<span class="hljs-title">WorkingDirectory</span>)))
<a id="L1933"></a><span class="ln">1933</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1934"></a><span class="ln">1934</span>          { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, effects <span class="hljs-symbol">@</span> watcherEffects
<a id="L1935"></a><span class="ln">1935</span>  
<a id="L1936"></a><span class="ln">1936</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">DisableLiveTesting</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1937"></a><span class="ln">1937</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-keyword">with</span>
<a id="L1938"></a><span class="ln">1938</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1939"></a><span class="ln">1939</span>          model, []
<a id="L1940"></a><span class="ln">1940</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1941"></a><span class="ln">1941</span>          <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span>
<a id="L1942"></a><span class="ln">1942</span>            refreshStatusesKeepingEntries model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1943"></a><span class="ln">1943</span>              { s <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> })
<a id="L1944"></a><span class="ln">1944</span>          <span class="hljs-comment">// Dispose the watcher claims that EnableLiveTesting registered for</span>
<a id="L1945"></a><span class="ln">1945</span>          <span class="hljs-comment">// every running/stale session. Without this, each enable/disable</span>
<a id="L1946"></a><span class="ln">1946</span>          <span class="hljs-comment">// cycle leaks a FileSystemWatcher per session (OS handles + stale</span>
<a id="L1947"></a><span class="ln">1947</span>          <span class="hljs-comment">// FileReloaded attribution after re-enable). A session that was switched on by itself</span>
<a id="L1948"></a><span class="ln">1948</span>          <span class="hljs-comment">// keeps its watcher: this message turns off the primary cycle, not that session.</span>
<a id="L1949"></a><span class="ln">1949</span>          <span class="hljs-keyword">let</span> disabled <span class="hljs-symbol">=</span> { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }
<a id="L1950"></a><span class="ln">1950</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L1951"></a><span class="ln">1951</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L1952"></a><span class="ln">1952</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L1953"></a><span class="ln">1953</span>              <span class="hljs-keyword">match</span> session.<span class="hljs-title">Status</span>, sessionActivation disabled session.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span>
<a id="L1954"></a><span class="ln">1954</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span>, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span>
<a id="L1955"></a><span class="ln">1955</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span>, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1956"></a><span class="ln">1956</span>                <span class="hljs-title">Some</span> (<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">DisposeFileWatcher</span>
<a id="L1957"></a><span class="ln">1957</span>                  (<span class="hljs-title">SessionId</span>.value session.<span class="hljs-title">Id</span>, session.<span class="hljs-title">WorkingDirectory</span>)))
<a id="L1958"></a><span class="ln">1958</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1959"></a><span class="ln">1959</span>          disabled, watcherEffects
<a id="L1960"></a><span class="ln">1960</span>  
<a id="L1961"></a><span class="ln">1961</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">SessionVerifiesLandings</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L1962"></a><span class="ln">1962</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">VerifyingSessions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.add sessionId model.<span class="hljs-title">VerifyingSessions</span> }, []
<a id="L1963"></a><span class="ln">1963</span>  
<a id="L1964"></a><span class="ln">1964</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">EnableLiveTestingForSession</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L1965"></a><span class="ln">1965</span>        <span class="hljs-comment">// Mirrors `EnableLiveTesting`, targeting this session&#39;s own cycle.</span>
<a id="L1966"></a><span class="ln">1966</span>        <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.resolveOrCreateLiveTestingTarget (<span class="hljs-title">Some</span> sessionId) model
<a id="L1967"></a><span class="ln">1967</span>        <span class="hljs-keyword">let</span> cycle <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.cycleFor target model
<a id="L1968"></a><span class="ln">1968</span>        <span class="hljs-keyword">match</span> cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> <span class="hljs-keyword">with</span>
<a id="L1969"></a><span class="ln">1969</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1970"></a><span class="ln">1970</span>          model, []
<a id="L1971"></a><span class="ln">1971</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1972"></a><span class="ln">1972</span>          <span class="hljs-keyword">let</span> sessionInfo <span class="hljs-symbol">=</span>
<a id="L1973"></a><span class="ln">1973</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L1974"></a><span class="ln">1974</span>          <span class="hljs-keyword">let</span> markDiscovering discovery <span class="hljs-symbol">=</span>
<a id="L1975"></a><span class="ln">1975</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-keyword">with</span>
<a id="L1976"></a><span class="ln">1976</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> discovery <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sessionId <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">InProgress</span>
<a id="L1977"></a><span class="ln">1977</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> discovery
<a id="L1978"></a><span class="ln">1978</span>          <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span>
<a id="L1979"></a><span class="ln">1979</span>            refreshStatusesKeepingEntries cycle (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L1980"></a><span class="ln">1980</span>              { s <span class="hljs-keyword">with</span>
<a id="L1981"></a><span class="ln">1981</span>                  <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L1982"></a><span class="ln">1982</span>                  <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> markDiscovering s.<span class="hljs-title">SessionDiscovery</span> })
<a id="L1983"></a><span class="ln">1983</span>          <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L1984"></a><span class="ln">1984</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Array</span>.isEmpty cycle&#39;.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-keyword">with</span>
<a id="L1985"></a><span class="ln">1985</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1986"></a><span class="ln">1986</span>              <span class="hljs-comment">// Rare: warmup discovery hasn&#39;t landed yet. Same broadcast</span>
<a id="L1987"></a><span class="ln">1987</span>              <span class="hljs-comment">// request `EnableLiveTesting` uses — harmless for other sessions.</span>
<a id="L1988"></a><span class="ln">1988</span>              [<span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RequestInitialDiscovery</span>]
<a id="L1989"></a><span class="ln">1989</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1990"></a><span class="ln">1990</span>              <span class="hljs-keyword">let</span> allIds <span class="hljs-symbol">=</span> cycle&#39;.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> tc <span class="hljs-symbol">-&gt;</span> tc.<span class="hljs-title">Id</span>)
<a id="L1991"></a><span class="ln">1991</span>              <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.triggerExecutionForAffected
<a id="L1992"></a><span class="ln">1992</span>                allIds <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunTrigger</span>.<span class="hljs-title">ExplicitRun</span> (<span class="hljs-title">Some</span> sessionId) cycle&#39;
<a id="L1993"></a><span class="ln">1993</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L1994"></a><span class="ln">1994</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L1995"></a><span class="ln">1995</span>            <span class="hljs-keyword">match</span> sessionInfo <span class="hljs-keyword">with</span>
<a id="L1996"></a><span class="ln">1996</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L1997"></a><span class="ln">1997</span>              [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RegisterFileWatcher</span>
<a id="L1998"></a><span class="ln">1998</span>                  (sessionId, session.<span class="hljs-title">WorkingDirectory</span>)) ]
<a id="L1999"></a><span class="ln">1999</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L2000"></a><span class="ln">2000</span>          setLiveTestingState target cycle&#39; model, effects <span class="hljs-symbol">@</span> watcherEffects
<a id="L2001"></a><span class="ln">2001</span>  
<a id="L2002"></a><span class="ln">2002</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">DisableLiveTestingForSession</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L2003"></a><span class="ln">2003</span>        <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.resolveOrCreateLiveTestingTarget (<span class="hljs-title">Some</span> sessionId) model
<a id="L2004"></a><span class="ln">2004</span>        <span class="hljs-keyword">let</span> cycle <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.cycleFor target model
<a id="L2005"></a><span class="ln">2005</span>        <span class="hljs-keyword">match</span> cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-keyword">with</span>
<a id="L2006"></a><span class="ln">2006</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2007"></a><span class="ln">2007</span>          model, []
<a id="L2008"></a><span class="ln">2008</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2009"></a><span class="ln">2009</span>          <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span>
<a id="L2010"></a><span class="ln">2010</span>            refreshStatusesKeepingEntries cycle (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L2011"></a><span class="ln">2011</span>              { s <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> })
<a id="L2012"></a><span class="ln">2012</span>          <span class="hljs-keyword">let</span> watcherEffects <span class="hljs-symbol">=</span>
<a id="L2013"></a><span class="ln">2013</span>            model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L2014"></a><span class="ln">2014</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sessionId)
<a id="L2015"></a><span class="ln">2015</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L2016"></a><span class="ln">2016</span>              <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">DisposeFileWatcher</span>
<a id="L2017"></a><span class="ln">2017</span>                (sessionId, session.<span class="hljs-title">WorkingDirectory</span>)))
<a id="L2018"></a><span class="ln">2018</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.toList
<a id="L2019"></a><span class="ln">2019</span>          setLiveTestingState target cycle&#39; model, watcherEffects
<a id="L2020"></a><span class="ln">2020</span>  
<a id="L2021"></a><span class="ln">2021</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">CycleRunPolicy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2022"></a><span class="ln">2022</span>        <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L2023"></a><span class="ln">2023</span>        <span class="hljs-keyword">let</span> nextPolicy (p<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>) <span class="hljs-symbol">=</span>
<a id="L2024"></a><span class="ln">2024</span>          <span class="hljs-keyword">match</span> p <span class="hljs-keyword">with</span>
<a id="L2025"></a><span class="ln">2025</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnEveryChange</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnSaveOnly</span>
<a id="L2026"></a><span class="ln">2026</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnSaveOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnDemand</span>
<a id="L2027"></a><span class="ln">2027</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnDemand</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">Disabled</span>
<a id="L2028"></a><span class="ln">2028</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">Disabled</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnEveryChange</span>
<a id="L2029"></a><span class="ln">2029</span>        <span class="hljs-keyword">let</span> unitPolicy <span class="hljs-symbol">=</span>
<a id="L2030"></a><span class="ln">2030</span>          lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">RunPolicies</span>
<a id="L2031"></a><span class="ln">2031</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span>
<a id="L2032"></a><span class="ln">2032</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">RunPolicy</span>.<span class="hljs-title">OnEveryChange</span>
<a id="L2033"></a><span class="ln">2033</span>        <span class="hljs-keyword">let</span> lt&#39; <span class="hljs-symbol">=</span> recomputeStatuses lt (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L2034"></a><span class="ln">2034</span>          { s <span class="hljs-keyword">with</span> <span class="hljs-title">RunPolicies</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">RunPolicies</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span> (nextPolicy unitPolicy) })
<a id="L2035"></a><span class="ln">2035</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt&#39; }, []
<a id="L2036"></a><span class="ln">2036</span>  
<a id="L2037"></a><span class="ln">2037</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">ToggleCoverage</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2038"></a><span class="ln">2038</span>        <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L2039"></a><span class="ln">2039</span>        <span class="hljs-keyword">let</span> newDisplay <span class="hljs-symbol">=</span>
<a id="L2040"></a><span class="ln">2040</span>          <span class="hljs-keyword">match</span> lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">CoverageDisplay</span> <span class="hljs-keyword">with</span>
<a id="L2041"></a><span class="ln">2041</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageVisibility</span>.<span class="hljs-title">Shown</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageVisibility</span>.<span class="hljs-title">Hidden</span>
<a id="L2042"></a><span class="ln">2042</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageVisibility</span>.<span class="hljs-title">Hidden</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CoverageVisibility</span>.<span class="hljs-title">Shown</span>
<a id="L2043"></a><span class="ln">2043</span>        <span class="hljs-keyword">let</span> ts <span class="hljs-symbol">=</span> { lt.<span class="hljs-title">TestState</span> <span class="hljs-keyword">with</span> <span class="hljs-title">CoverageDisplay</span> <span class="hljs-symbol">=</span> newDisplay }
<a id="L2044"></a><span class="ln">2044</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { lt <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> ts } }, []
<a id="L2045"></a><span class="ln">2045</span>  
<a id="L2046"></a><span class="ln">2046</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">TestCycleTick</span> now <span class="hljs-symbol">-&gt;</span>
<a id="L2047"></a><span class="ln">2047</span>        <span class="hljs-keyword">let</span> activeSessionId <span class="hljs-symbol">=</span> activeLiveTestingSessionId model
<a id="L2048"></a><span class="ln">2048</span>        <span class="hljs-keyword">let</span> primaryEffects, primaryCycle&#39; <span class="hljs-symbol">=</span>
<a id="L2049"></a><span class="ln">2049</span>          model.<span class="hljs-title">LiveTesting</span>
<a id="L2050"></a><span class="ln">2050</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.tick now
<a id="L2051"></a><span class="ln">2051</span>        <span class="hljs-keyword">let</span> primaryTagged <span class="hljs-symbol">=</span>
<a id="L2052"></a><span class="ln">2052</span>          primaryEffects
<a id="L2053"></a><span class="ln">2053</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (retagRequestFcsTypeCheck activeSessionId)
<a id="L2054"></a><span class="ln">2054</span>        <span class="hljs-keyword">let</span> perSessionResults <span class="hljs-symbol">=</span>
<a id="L2055"></a><span class="ln">2055</span>          model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L2056"></a><span class="ln">2056</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L2057"></a><span class="ln">2057</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (sid, cycle) <span class="hljs-symbol">-&gt;</span>
<a id="L2058"></a><span class="ln">2058</span>            <span class="hljs-keyword">let</span> effects, cycle&#39; <span class="hljs-symbol">=</span>
<a id="L2059"></a><span class="ln">2059</span>              cycle
<a id="L2060"></a><span class="ln">2060</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.tick now
<a id="L2061"></a><span class="ln">2061</span>            sid, cycle, cycle&#39;, effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (retagRequestFcsTypeCheck (<span class="hljs-title">Some</span> sid)))
<a id="L2062"></a><span class="ln">2062</span>        <span class="hljs-keyword">let</span> perSessionChanged <span class="hljs-symbol">=</span>
<a id="L2063"></a><span class="ln">2063</span>          perSessionResults
<a id="L2064"></a><span class="ln">2064</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> (_, original, updated, effects) <span class="hljs-symbol">-&gt;</span>
<a id="L2065"></a><span class="ln">2065</span>            cycleTickChanged original updated effects)
<a id="L2066"></a><span class="ln">2066</span>        <span class="hljs-keyword">let</span> perSessionState&#39; <span class="hljs-symbol">=</span>
<a id="L2067"></a><span class="ln">2067</span>          <span class="hljs-keyword">match</span> perSessionChanged <span class="hljs-keyword">with</span>
<a id="L2068"></a><span class="ln">2068</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2069"></a><span class="ln">2069</span>            perSessionResults
<a id="L2070"></a><span class="ln">2070</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> acc (sid, _, cycle&#39;, _) <span class="hljs-symbol">-&gt;</span>
<a id="L2071"></a><span class="ln">2071</span>              acc <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add sid cycle&#39;) <span class="hljs-title">Map</span>.empty
<a id="L2072"></a><span class="ln">2072</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2073"></a><span class="ln">2073</span>            model.<span class="hljs-title">PerSessionLiveTesting</span>
<a id="L2074"></a><span class="ln">2074</span>        <span class="hljs-keyword">let</span> perSessionEffects <span class="hljs-symbol">=</span>
<a id="L2075"></a><span class="ln">2075</span>          perSessionResults
<a id="L2076"></a><span class="ln">2076</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> (_, _, _, effects) <span class="hljs-symbol">-&gt;</span> effects)
<a id="L2077"></a><span class="ln">2077</span>        <span class="hljs-comment">// Return same model reference when every cycle tick is a no-op (enables ElmLoop skip)</span>
<a id="L2078"></a><span class="ln">2078</span>        <span class="hljs-keyword">match</span> cycleTickChanged model.<span class="hljs-title">LiveTesting</span> primaryCycle&#39; primaryTagged <span class="hljs-symbol">||</span> perSessionChanged <span class="hljs-keyword">with</span>
<a id="L2079"></a><span class="ln">2079</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L2080"></a><span class="ln">2080</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2081"></a><span class="ln">2081</span>          <span class="hljs-keyword">let</span> mappedEffects <span class="hljs-symbol">=</span>
<a id="L2082"></a><span class="ln">2082</span>            primaryTagged <span class="hljs-symbol">@</span> perSessionEffects
<a id="L2083"></a><span class="ln">2083</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L2084"></a><span class="ln">2084</span>          { model <span class="hljs-keyword">with</span>
<a id="L2085"></a><span class="ln">2085</span>              <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> primaryCycle&#39;
<a id="L2086"></a><span class="ln">2086</span>              <span class="hljs-title">PerSessionLiveTesting</span> <span class="hljs-symbol">=</span> perSessionState&#39; }, mappedEffects
<a id="L2087"></a><span class="ln">2087</span>  
<a id="L2088"></a><span class="ln">2088</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BufferContentChanged</span> (targetSession, filePath, content) <span class="hljs-symbol">-&gt;</span>
<a id="L2089"></a><span class="ln">2089</span>        <span class="hljs-comment">// The buffer reaches the session it names when that session has live testing on; primary does not matter.</span>
<a id="L2090"></a><span class="ln">2090</span>        <span class="hljs-keyword">let</span> afterKeystroke <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L2091"></a><span class="ln">2091</span>          <span class="hljs-keyword">let</span> keystroke <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.onKeystroke content filePath <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L2092"></a><span class="ln">2092</span>          <span class="hljs-keyword">match</span> targetSession <span class="hljs-keyword">with</span>
<a id="L2093"></a><span class="ln">2093</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2094"></a><span class="ln">2094</span>              <span class="hljs-comment">// No session named: the primary cycle, as before.</span>
<a id="L2095"></a><span class="ln">2095</span>              <span class="hljs-keyword">match</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-keyword">with</span>
<a id="L2096"></a><span class="ln">2096</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2097"></a><span class="ln">2097</span>                  editCycleAt <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span> keystroke model
<a id="L2098"></a><span class="ln">2098</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L2099"></a><span class="ln">2099</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L2100"></a><span class="ln">2100</span>              <span class="hljs-keyword">let</span> namedSession <span class="hljs-symbol">=</span>
<a id="L2101"></a><span class="ln">2101</span>                <span class="hljs-title">ActiveSession</span>.sessionId model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>
<a id="L2102"></a><span class="ln">2102</span>                <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> active <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value active <span class="hljs-symbol">=</span> sid)
<a id="L2103"></a><span class="ln">2103</span>                <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElse (
<a id="L2104"></a><span class="ln">2104</span>                  model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L2105"></a><span class="ln">2105</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value session.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> sid)
<a id="L2106"></a><span class="ln">2106</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span> session.<span class="hljs-title">Id</span>))
<a id="L2107"></a><span class="ln">2107</span>              <span class="hljs-keyword">match</span> namedSession <span class="hljs-keyword">with</span>
<a id="L2108"></a><span class="ln">2108</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L2109"></a><span class="ln">2109</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> known <span class="hljs-symbol">-&gt;</span>
<a id="L2110"></a><span class="ln">2110</span>                  <span class="hljs-comment">// A verifying session is driven by the landing gate, not by keystrokes (`drivenByEdits`).</span>
<a id="L2111"></a><span class="ln">2111</span>                  <span class="hljs-keyword">let</span> driven <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestFileRouting</span>.drivenByEdits (liveTestRoots model) [ known ]
<a id="L2112"></a><span class="ln">2112</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">LiveTestFileRouting</span>.withLiveTestingOn (sessionActivation model) driven <span class="hljs-keyword">with</span>
<a id="L2113"></a><span class="ln">2113</span>                  <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> model, []
<a id="L2114"></a><span class="ln">2114</span>                  <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2115"></a><span class="ln">2115</span>                      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.resolveOrCreateLiveTestingTarget (<span class="hljs-title">Some</span> sid) model
<a id="L2116"></a><span class="ln">2116</span>                      editCycleAt target keystroke model
<a id="L2117"></a><span class="ln">2117</span>        <span class="hljs-comment">// A buffer other than the one a real build is confirming: that confirmation is about text no longer being</span>
<a id="L2118"></a><span class="ln">2118</span>        <span class="hljs-comment">// edited, so it stops here instead of spending a build on it.</span>
<a id="L2119"></a><span class="ln">2119</span>        <span class="hljs-keyword">let</span> editedModel, editedEffects <span class="hljs-symbol">=</span> afterKeystroke
<a id="L2120"></a><span class="ln">2120</span>        <span class="hljs-keyword">let</span> confirmationEffects, editedModel&#39; <span class="hljs-symbol">=</span>
<a id="L2121"></a><span class="ln">2121</span>          confirmContentEdited targetSession (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">AnalysisIdentity</span>.ofContent content) editedModel
<a id="L2122"></a><span class="ln">2122</span>        editedModel&#39;, editedEffects <span class="hljs-symbol">@</span> confirmationEffects
<a id="L2123"></a><span class="ln">2123</span>  
<a id="L2124"></a><span class="ln">2124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">FileContentChanged</span> (filePath, content) <span class="hljs-symbol">-&gt;</span>
<a id="L2125"></a><span class="ln">2125</span>        <span class="hljs-comment">// Each session owning the file that has live testing on, read from its own cycle, gets the save.</span>
<a id="L2126"></a><span class="ln">2126</span>        <span class="hljs-keyword">let</span> save <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.onFileSaveWithContent content filePath <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L2127"></a><span class="ln">2127</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">LiveTestFileRouting</span>.route (sessionActivation model) (liveTestRoots model) filePath <span class="hljs-keyword">with</span>
<a id="L2128"></a><span class="ln">2128</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">FileRoute</span>.<span class="hljs-title">SessionLess</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2129"></a><span class="ln">2129</span>          <span class="hljs-comment">// No session owns the file (it came from the daemon&#39;s fallback watch directory), so the</span>
<a id="L2130"></a><span class="ln">2130</span>          <span class="hljs-comment">// primary cycle takes it, and only while the primary has live testing on.</span>
<a id="L2131"></a><span class="ln">2131</span>          <span class="hljs-keyword">match</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-keyword">with</span>
<a id="L2132"></a><span class="ln">2132</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2133"></a><span class="ln">2133</span>            editCycleAt <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span> save model
<a id="L2134"></a><span class="ln">2134</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L2135"></a><span class="ln">2135</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">FileRoute</span>.<span class="hljs-title">ToSessions</span> receivers <span class="hljs-symbol">-&gt;</span>
<a id="L2136"></a><span class="ln">2136</span>          receivers
<a id="L2137"></a><span class="ln">2137</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L2138"></a><span class="ln">2138</span>            (<span class="hljs-keyword">fun</span> (accModel, accEffects) receiver <span class="hljs-symbol">-&gt;</span>
<a id="L2139"></a><span class="ln">2139</span>              <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.resolveOrCreateLiveTestingTarget (<span class="hljs-title">Some</span> (<span class="hljs-title">SessionId</span>.value receiver)) accModel
<a id="L2140"></a><span class="ln">2140</span>              <span class="hljs-keyword">let</span> model&#39;, effects <span class="hljs-symbol">=</span> editCycleAt target save accModel
<a id="L2141"></a><span class="ln">2141</span>              model&#39;, accEffects <span class="hljs-symbol">@</span> effects)
<a id="L2142"></a><span class="ln">2142</span>            (model, [])
<a id="L2143"></a><span class="ln">2143</span>  
<a id="L2144"></a><span class="ln">2144</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">BuildInputChanged</span> (filePath, selection) <span class="hljs-symbol">-&gt;</span>
<a id="L2145"></a><span class="ln">2145</span>        <span class="hljs-comment">// The session is rebuilt and the selected tests run against what it built. The selected tests go stale at once,</span>
<a id="L2146"></a><span class="ln">2146</span>        <span class="hljs-comment">// so the status says what the rebuild is about to check.</span>
<a id="L2147"></a><span class="ln">2147</span>        <span class="hljs-keyword">let</span> rebuildAndRun (target<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>) (current<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">=</span>
<a id="L2148"></a><span class="ln">2148</span>          <span class="hljs-keyword">let</span> cycle <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.cycleFor target current
<a id="L2149"></a><span class="ln">2149</span>          <span class="hljs-keyword">let</span> covered <span class="hljs-symbol">=</span>
<a id="L2150"></a><span class="ln">2150</span>            <span class="hljs-title">LiveTestBuildInput</span>.coveredFilesOf [] (cycle.<span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.values <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.collect id <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.ofSeq) cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">TestCoverageBitmaps</span>
<a id="L2151"></a><span class="ln">2151</span>          <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestBuildInput</span>.testsFor selection covered cycle.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span>
<a id="L2152"></a><span class="ln">2152</span>          <span class="hljs-keyword">let</span> effects, cycle&#39; <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.onBuildInputChanged filePath tests cycle
<a id="L2153"></a><span class="ln">2153</span>          <span class="hljs-keyword">let</span> ids <span class="hljs-symbol">=</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> test <span class="hljs-symbol">-&gt;</span> test.<span class="hljs-title">Id</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L2154"></a><span class="ln">2154</span>          <span class="hljs-keyword">let</span> marked <span class="hljs-symbol">=</span> refreshStatusesForChangedIds cycle&#39; ids (<span class="hljs-keyword">fun</span> state <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.union state.<span class="hljs-title">AffectedTests</span> ids })
<a id="L2155"></a><span class="ln">2155</span>          <span class="hljs-keyword">let</span> cancelled <span class="hljs-symbol">=</span>
<a id="L2156"></a><span class="ln">2156</span>            <span class="hljs-keyword">match</span> effects <span class="hljs-keyword">with</span>
<a id="L2157"></a><span class="ln">2157</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L2158"></a><span class="ln">2158</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> pendingRebuildCancellationEffects cycle
<a id="L2159"></a><span class="ln">2159</span>          setLiveTestingState target marked current, cancelled <span class="hljs-symbol">@</span> (effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>)
<a id="L2160"></a><span class="ln">2160</span>        <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[watcher] %s changed: %s&quot;</span> filePath (<span class="hljs-title">Features</span>.<span class="hljs-title">ProjectFileChange</span>.describeSelection selection)
<a id="L2161"></a><span class="ln">2161</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">LiveTestFileRouting</span>.route (sessionActivation model) (liveTestRoots model) filePath <span class="hljs-keyword">with</span>
<a id="L2162"></a><span class="ln">2162</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">FileRoute</span>.<span class="hljs-title">SessionLess</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2163"></a><span class="ln">2163</span>          <span class="hljs-keyword">match</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Activation</span> <span class="hljs-keyword">with</span>
<a id="L2164"></a><span class="ln">2164</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> <span class="hljs-symbol">-&gt;</span> rebuildAndRun <span class="hljs-title">SageFsModel</span>.<span class="hljs-title">LiveTestingTarget</span>.<span class="hljs-title">Primary</span> model
<a id="L2165"></a><span class="ln">2165</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Inactive</span> <span class="hljs-symbol">-&gt;</span> model, []
<a id="L2166"></a><span class="ln">2166</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestFileRouting</span>.<span class="hljs-title">FileRoute</span>.<span class="hljs-title">ToSessions</span> receivers <span class="hljs-symbol">-&gt;</span>
<a id="L2167"></a><span class="ln">2167</span>          receivers
<a id="L2168"></a><span class="ln">2168</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L2169"></a><span class="ln">2169</span>            (<span class="hljs-keyword">fun</span> (accModel, accEffects) receiver <span class="hljs-symbol">-&gt;</span>
<a id="L2170"></a><span class="ln">2170</span>              <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.resolveOrCreateLiveTestingTarget (<span class="hljs-title">Some</span> (<span class="hljs-title">SessionId</span>.value receiver)) accModel
<a id="L2171"></a><span class="ln">2171</span>              <span class="hljs-keyword">let</span> model&#39;, effects <span class="hljs-symbol">=</span> rebuildAndRun target accModel
<a id="L2172"></a><span class="ln">2172</span>              model&#39;, accEffects <span class="hljs-symbol">@</span> effects)
<a id="L2173"></a><span class="ln">2173</span>            (model, [])
<a id="L2174"></a><span class="ln">2174</span>  
<a id="L2175"></a><span class="ln">2175</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">FcsTypeCheckCompleted</span> (targetSession, analysisIdentity, result) <span class="hljs-symbol">-&gt;</span>
<a id="L2176"></a><span class="ln">2176</span>        <span class="hljs-keyword">let</span> model&#39;, maybeEffects <span class="hljs-symbol">=</span>
<a id="L2177"></a><span class="ln">2177</span>          tryUpdateLiveTestingState targetSession (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L2178"></a><span class="ln">2178</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.acceptsFcsResult analysisIdentity cycle <span class="hljs-keyword">with</span>
<a id="L2179"></a><span class="ln">2179</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2180"></a><span class="ln">2180</span>                <span class="hljs-keyword">let</span> effects, cycle&#39; <span class="hljs-symbol">=</span>
<a id="L2181"></a><span class="ln">2181</span>                  cycle
<a id="L2182"></a><span class="ln">2182</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestCycleState</span>.handleFcsResult result
<a id="L2183"></a><span class="ln">2183</span>                <span class="hljs-comment">// While paused, the tests an edit reaches are held back: they go stale, so resuming knows what to run.</span>
<a id="L2184"></a><span class="ln">2184</span>                <span class="hljs-keyword">let</span> heldBack <span class="hljs-symbol">=</span>
<a id="L2185"></a><span class="ln">2185</span>                  <span class="hljs-keyword">match</span> cycle&#39;.<span class="hljs-title">TestState</span>.<span class="hljs-title">Pause</span>, cycle&#39;.<span class="hljs-title">TestState</span>.<span class="hljs-title">LastDecision</span> <span class="hljs-keyword">with</span>
<a id="L2186"></a><span class="ln">2186</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LivePause</span>.<span class="hljs-title">Paused</span>, <span class="hljs-title">Some</span> decision <span class="hljs-symbol">-&gt;</span>
<a id="L2187"></a><span class="ln">2187</span>                    <span class="hljs-keyword">let</span> names <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofArray decision.<span class="hljs-title">Explanation</span>.<span class="hljs-title">DeferredTests</span>
<a id="L2188"></a><span class="ln">2188</span>                    cycle&#39;.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span>
<a id="L2189"></a><span class="ln">2189</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> test <span class="hljs-symbol">-&gt;</span> names.<span class="hljs-title">Contains</span> test.<span class="hljs-title">FullName</span>)
<a id="L2190"></a><span class="ln">2190</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> test <span class="hljs-symbol">-&gt;</span> test.<span class="hljs-title">Id</span>)
<a id="L2191"></a><span class="ln">2191</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L2192"></a><span class="ln">2192</span>                  <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.empty
<a id="L2193"></a><span class="ln">2193</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Set</span>.isEmpty heldBack <span class="hljs-keyword">with</span>
<a id="L2194"></a><span class="ln">2194</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> cycle&#39;, effects
<a id="L2195"></a><span class="ln">2195</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2196"></a><span class="ln">2196</span>                  refreshStatusesForChangedIds cycle&#39; heldBack (<span class="hljs-keyword">fun</span> state <span class="hljs-symbol">-&gt;</span>
<a id="L2197"></a><span class="ln">2197</span>                    { state <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.union state.<span class="hljs-title">AffectedTests</span> heldBack }),
<a id="L2198"></a><span class="ln">2198</span>                  effects
<a id="L2199"></a><span class="ln">2199</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2200"></a><span class="ln">2200</span>                cycle, []) model
<a id="L2201"></a><span class="ln">2201</span>        <span class="hljs-keyword">match</span> maybeEffects <span class="hljs-keyword">with</span>
<a id="L2202"></a><span class="ln">2202</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> effects <span class="hljs-symbol">-&gt;</span>
<a id="L2203"></a><span class="ln">2203</span>          <span class="hljs-comment">// OTEL: track dep graph match vs fallback rate</span>
<a id="L2204"></a><span class="ln">2204</span>          <span class="hljs-keyword">match</span> effects <span class="hljs-keyword">with</span>
<a id="L2205"></a><span class="ln">2205</span>          <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L2206"></a><span class="ln">2206</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingInstrumentation</span>.depGraphFallbackTotal.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L2207"></a><span class="ln">2207</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2208"></a><span class="ln">2208</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingInstrumentation</span>.depGraphMatchTotal.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L2209"></a><span class="ln">2209</span>            <span class="hljs-keyword">let</span> affectedCount <span class="hljs-symbol">=</span>
<a id="L2210"></a><span class="ln">2210</span>              effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L2211"></a><span class="ln">2211</span>                <span class="hljs-keyword">match</span> e <span class="hljs-keyword">with</span>
<a id="L2212"></a><span class="ln">2212</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunAffectedTests</span> req
<a id="L2213"></a><span class="ln">2213</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunRequestedTests</span> (req, _) <span class="hljs-symbol">-&gt;</span> req.<span class="hljs-title">Tests</span>.<span class="hljs-title">Length</span>
<a id="L2214"></a><span class="ln">2214</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>)
<a id="L2215"></a><span class="ln">2215</span>            <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestingInstrumentation</span>.depGraphAffectedCount.<span class="hljs-title">Record</span>(affectedCount)
<a id="L2216"></a><span class="ln">2216</span>          <span class="hljs-keyword">let</span> mappedEffects <span class="hljs-symbol">=</span> effects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span>
<a id="L2217"></a><span class="ln">2217</span>          model&#39;, mappedEffects
<a id="L2218"></a><span class="ln">2218</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2219"></a><span class="ln">2219</span>          model, []
<a id="L2220"></a><span class="ln">2220</span>  
<a id="L2221"></a><span class="ln">2221</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">RestoreTestCache</span> cachedState <span class="hljs-symbol">-&gt;</span>
<a id="L2222"></a><span class="ln">2222</span>        <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> recomputeStatuses model.<span class="hljs-title">LiveTesting</span> (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L2223"></a><span class="ln">2223</span>          { s <span class="hljs-keyword">with</span>
<a id="L2224"></a><span class="ln">2224</span>              <span class="hljs-title">TestCoverageBitmaps</span> <span class="hljs-symbol">=</span> cachedState.<span class="hljs-title">TestCoverageBitmaps</span>
<a id="L2225"></a><span class="ln">2225</span>              <span class="hljs-title">LastResults</span> <span class="hljs-symbol">=</span> cachedState.<span class="hljs-title">LastResults</span>
<a id="L2226"></a><span class="ln">2226</span>              <span class="hljs-title">FlakyHistory</span> <span class="hljs-symbol">=</span> cachedState.<span class="hljs-title">FlakyHistory</span>
<a id="L2227"></a><span class="ln">2227</span>              <span class="hljs-title">Quarantined</span> <span class="hljs-symbol">=</span> cachedState.<span class="hljs-title">Quarantined</span>
<a id="L2228"></a><span class="ln">2228</span>              <span class="hljs-title">LastGeneration</span> <span class="hljs-symbol">=</span> cachedState.<span class="hljs-title">LastGeneration</span> })
<a id="L2229"></a><span class="ln">2229</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt }, []
<a id="L2230"></a><span class="ln">2230</span>  
<a id="L2231"></a><span class="ln">2231</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">WorkflowSuggestionReceived</span> suggestion <span class="hljs-symbol">-&gt;</span>
<a id="L2232"></a><span class="ln">2232</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">PendingSuggestion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> suggestion }, []
<a id="L2233"></a><span class="ln">2233</span>  
<a id="L2234"></a><span class="ln">2234</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">WorkflowSuggestionDismissed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2235"></a><span class="ln">2235</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">PendingSuggestion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span> }, []
<a id="L2236"></a><span class="ln">2236</span>  
<a id="L2237"></a><span class="ln">2237</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">WorkflowSuggestionAccepted</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2238"></a><span class="ln">2238</span>        <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L2239"></a><span class="ln">2239</span>          <span class="hljs-keyword">match</span> model.<span class="hljs-title">PendingSuggestion</span> <span class="hljs-keyword">with</span>
<a id="L2240"></a><span class="ln">2240</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">SwitchWorkflow</span> s.<span class="hljs-title">SuggestedWorkflow</span> ]
<a id="L2241"></a><span class="ln">2241</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L2242"></a><span class="ln">2242</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">PendingSuggestion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span> }, effects
<a id="L2243"></a><span class="ln">2243</span>  
<a id="L2244"></a><span class="ln">2244</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">RebuildCompleted</span> (targetSession, generation, result) <span class="hljs-symbol">-&gt;</span>
<a id="L2245"></a><span class="ln">2245</span>        <span class="hljs-keyword">let</span> model&#39;, maybeEffects <span class="hljs-symbol">=</span>
<a id="L2246"></a><span class="ln">2246</span>          tryUpdateLiveTestingState targetSession (<span class="hljs-keyword">fun</span> cycle <span class="hljs-symbol">-&gt;</span>
<a id="L2247"></a><span class="ln">2247</span>            <span class="hljs-keyword">match</span> cycle.<span class="hljs-title">PendingRebuild</span> <span class="hljs-keyword">with</span>
<a id="L2248"></a><span class="ln">2248</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> pending <span class="hljs-keyword">when</span> pending.<span class="hljs-title">Generation</span> <span class="hljs-symbol">=</span> generation <span class="hljs-symbol">-&gt;</span>
<a id="L2249"></a><span class="ln">2249</span>              <span class="hljs-keyword">let</span> compile <span class="hljs-symbol">=</span>
<a id="L2250"></a><span class="ln">2250</span>                <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2251"></a><span class="ln">2251</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CompileBlock</span>.<span class="hljs-title">NoCompileErrors</span>
<a id="L2252"></a><span class="ln">2252</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">CompileBlock</span>.<span class="hljs-title">RebuildFailed</span> msg
<a id="L2253"></a><span class="ln">2253</span>              <span class="hljs-keyword">let</span> cycle&#39; <span class="hljs-symbol">=</span> { cycle <span class="hljs-keyword">with</span> <span class="hljs-title">PendingRebuild</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Compile</span> <span class="hljs-symbol">=</span> compile }
<a id="L2254"></a><span class="ln">2254</span>              <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L2255"></a><span class="ln">2255</span>                <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L2256"></a><span class="ln">2256</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L2257"></a><span class="ln">2257</span>                  <span class="hljs-keyword">let</span> effect <span class="hljs-symbol">=</span>
<a id="L2258"></a><span class="ln">2258</span>                    <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCycleEffect</span>.<span class="hljs-title">RunAffectedTests</span> {
<a id="L2259"></a><span class="ln">2259</span>                      <span class="hljs-title">Tests</span> <span class="hljs-symbol">=</span> pending.<span class="hljs-title">Tests</span>
<a id="L2260"></a><span class="ln">2260</span>                      <span class="hljs-title">Trigger</span> <span class="hljs-symbol">=</span> pending.<span class="hljs-title">Trigger</span>
<a id="L2261"></a><span class="ln">2261</span>                      <span class="hljs-title">TreeSitterElapsed</span> <span class="hljs-symbol">=</span> pending.<span class="hljs-title">TreeSitterElapsed</span>
<a id="L2262"></a><span class="ln">2262</span>                      <span class="hljs-title">FcsElapsed</span> <span class="hljs-symbol">=</span> pending.<span class="hljs-title">FcsElapsed</span>
<a id="L2263"></a><span class="ln">2263</span>                      <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> pending.<span class="hljs-title">SessionId</span>
<a id="L2264"></a><span class="ln">2264</span>                      <span class="hljs-title">InstrumentationMaps</span> <span class="hljs-symbol">=</span> pending.<span class="hljs-title">InstrumentationMaps</span>
<a id="L2265"></a><span class="ln">2265</span>                    }
<a id="L2266"></a><span class="ln">2266</span>                  [ <span class="hljs-title">SageFsEffect</span>.<span class="hljs-title">TestCycle</span> effect ]
<a id="L2267"></a><span class="ln">2267</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L2268"></a><span class="ln">2268</span>                  <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[rebuild] Build failed, not running tests: %s&quot;</span> (msg.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, min <span class="hljs-number">200</span> msg.<span class="hljs-title">Length</span>))
<a id="L2269"></a><span class="ln">2269</span>                  []
<a id="L2270"></a><span class="ln">2270</span>              cycle&#39;, effects
<a id="L2271"></a><span class="ln">2271</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> pending <span class="hljs-symbol">-&gt;</span>
<a id="L2272"></a><span class="ln">2272</span>              <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn
<a id="L2273"></a><span class="ln">2273</span>                <span class="hljs-string">&quot;[rebuild] RebuildCompleted(gen=%d) ignored; pending rebuild is gen=%d for %A&quot;</span>
<a id="L2274"></a><span class="ln">2274</span>                generation
<a id="L2275"></a><span class="ln">2275</span>                pending.<span class="hljs-title">Generation</span>
<a id="L2276"></a><span class="ln">2276</span>                targetSession
<a id="L2277"></a><span class="ln">2277</span>              cycle, []
<a id="L2278"></a><span class="ln">2278</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2279"></a><span class="ln">2279</span>              <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[rebuild] RebuildCompleted(gen=%d) with no PendingRebuild for %A — stale dispatch?&quot;</span> generation targetSession
<a id="L2280"></a><span class="ln">2280</span>              cycle, []) model
<a id="L2281"></a><span class="ln">2281</span>        <span class="hljs-keyword">match</span> maybeEffects <span class="hljs-keyword">with</span>
<a id="L2282"></a><span class="ln">2282</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> effects <span class="hljs-symbol">-&gt;</span>
<a id="L2283"></a><span class="ln">2283</span>          model&#39;, effects
<a id="L2284"></a><span class="ln">2284</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2285"></a><span class="ln">2285</span>          <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[rebuild] RebuildCompleted(gen=%d) for unknown session %A — stale dispatch?&quot;</span> generation targetSession
<a id="L2286"></a><span class="ln">2286</span>          model, []
<a id="L2287"></a><span class="ln">2287</span>  
<a id="L2288"></a><span class="ln">2288</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">MarkAllTestsStale</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2289"></a><span class="ln">2289</span>        <span class="hljs-keyword">let</span> lt <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>
<a id="L2290"></a><span class="ln">2290</span>        <span class="hljs-keyword">let</span> allTestIds <span class="hljs-symbol">=</span> lt.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Id</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L2291"></a><span class="ln">2291</span>        <span class="hljs-keyword">let</span> lt&#39; <span class="hljs-symbol">=</span> recomputeStatuses lt (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> { s <span class="hljs-keyword">with</span> <span class="hljs-title">AffectedTests</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.union s.<span class="hljs-title">AffectedTests</span> allTestIds })
<a id="L2292"></a><span class="ln">2292</span>        { model <span class="hljs-keyword">with</span> <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> lt&#39; }, []
<a id="L2293"></a><span class="ln">2293</span>  
<a id="L2294"></a><span class="ln">2294</span>    <span class="hljs-keyword">let</span> updateWithInvariant (msg<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsMsg</span>) (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SageFsEffect</span> list <span class="hljs-symbol">=</span>
<a id="L2295"></a><span class="ln">2295</span>      <span class="hljs-keyword">let</span> model&#39;, effects <span class="hljs-symbol">=</span> update msg model
<a id="L2296"></a><span class="ln">2296</span>      #<span class="hljs-keyword">if</span> <span class="hljs-title">DEBUG</span>
<a id="L2297"></a><span class="ln">2297</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SessionInvariant</span>.validate model&#39;.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span> model&#39;.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">InstrumentationMaps</span> <span class="hljs-keyword">with</span>
<a id="L2298"></a><span class="ln">2298</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> violation <span class="hljs-symbol">-&gt;</span>
<a id="L2299"></a><span class="ln">2299</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Debug</span>.<span class="hljs-title">WriteLine</span>(
<a id="L2300"></a><span class="ln">2300</span>          sprintf <span class="hljs-string">&quot;SESSION INVARIANT VIOLATION after %A: %s&quot;</span> msg violation.<span class="hljs-title">Message</span>)
<a id="L2301"></a><span class="ln">2301</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2302"></a><span class="ln">2302</span>      #endif
<a id="L2303"></a><span class="ln">2303</span>      model&#39;, effects
<a id="L2304"></a><span class="ln">2304</span>  
<a id="L2305"></a><span class="ln">2305</span>  <span class="hljs-comment">/// Pure render function: produces RenderRegion list from model.</span>
<a id="L2306"></a><span class="ln">2306</span>  <span class="hljs-comment">/// Every frontend consumes these regions — terminal, web, Neovim, etc.</span>
<a id="L2307"></a><span class="ln">2307</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFsRender</span> <span class="hljs-symbol">=</span>
<a id="L2308"></a><span class="ln">2308</span>    <span class="hljs-keyword">let</span> render (model<span class="hljs-symbol">:</span> <span class="hljs-title">SageFsModel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">RenderRegion</span> list <span class="hljs-symbol">=</span>
<a id="L2309"></a><span class="ln">2309</span>      <span class="hljs-keyword">let</span> bufCursor <span class="hljs-symbol">=</span> <span class="hljs-title">ValidatedBuffer</span>.cursor model.<span class="hljs-title">Editor</span>.<span class="hljs-title">Buffer</span>
<a id="L2310"></a><span class="ln">2310</span>      <span class="hljs-keyword">let</span> editorCompletions <span class="hljs-symbol">=</span>
<a id="L2311"></a><span class="ln">2311</span>        model.<span class="hljs-title">Editor</span>.<span class="hljs-title">CompletionMenu</span>
<a id="L2312"></a><span class="ln">2312</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> menu <span class="hljs-symbol">-&gt;</span>
<a id="L2313"></a><span class="ln">2313</span>          { <span class="hljs-title">Items</span> <span class="hljs-symbol">=</span> menu.<span class="hljs-title">Items</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> i.<span class="hljs-title">Label</span>)
<a id="L2314"></a><span class="ln">2314</span>            <span class="hljs-title">SelectedIndex</span> <span class="hljs-symbol">=</span> menu.<span class="hljs-title">SelectedIndex</span> })
<a id="L2315"></a><span class="ln">2315</span>      <span class="hljs-keyword">let</span> editorContent <span class="hljs-symbol">=</span>
<a id="L2316"></a><span class="ln">2316</span>        <span class="hljs-keyword">let</span> bufText <span class="hljs-symbol">=</span> <span class="hljs-title">ValidatedBuffer</span>.text model.<span class="hljs-title">Editor</span>.<span class="hljs-title">Buffer</span>
<a id="L2317"></a><span class="ln">2317</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">Prompt</span> <span class="hljs-keyword">with</span>
<a id="L2318"></a><span class="ln">2318</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> prompt <span class="hljs-symbol">-&gt;</span>
<a id="L2319"></a><span class="ln">2319</span>          sprintf <span class="hljs-string">&quot;%s\n─── %s: %s█&quot;</span> bufText prompt.<span class="hljs-title">Label</span> prompt.<span class="hljs-title">Input</span>
<a id="L2320"></a><span class="ln">2320</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> bufText
<a id="L2321"></a><span class="ln">2321</span>      <span class="hljs-keyword">let</span> editorAnnotations <span class="hljs-symbol">=</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">Cached</span>.<span class="hljs-title">EditorAnnotations</span>
<a id="L2322"></a><span class="ln">2322</span>      <span class="hljs-keyword">let</span> editorRegion <span class="hljs-symbol">=</span> {
<a id="L2323"></a><span class="ln">2323</span>        <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;editor&quot;</span>
<a id="L2324"></a><span class="ln">2324</span>        <span class="hljs-title">Flags</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">Focusable</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">LiveUpdate</span>
<a id="L2325"></a><span class="ln">2325</span>        <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span> editorContent
<a id="L2326"></a><span class="ln">2326</span>        <span class="hljs-title">Affordances</span> <span class="hljs-symbol">=</span> []
<a id="L2327"></a><span class="ln">2327</span>        <span class="hljs-title">Cursor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Line</span> <span class="hljs-symbol">=</span> bufCursor.<span class="hljs-title">Line</span>; <span class="hljs-title">Col</span> <span class="hljs-symbol">=</span> bufCursor.<span class="hljs-title">Column</span> }
<a id="L2328"></a><span class="ln">2328</span>        <span class="hljs-title">Completions</span> <span class="hljs-symbol">=</span> editorCompletions
<a id="L2329"></a><span class="ln">2329</span>        <span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">=</span> editorAnnotations
<a id="L2330"></a><span class="ln">2330</span>      }
<a id="L2331"></a><span class="ln">2331</span>  
<a id="L2332"></a><span class="ln">2332</span>      <span class="hljs-keyword">let</span> activeSessionId <span class="hljs-symbol">=</span>
<a id="L2333"></a><span class="ln">2333</span>        <span class="hljs-keyword">match</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span> <span class="hljs-keyword">with</span>
<a id="L2334"></a><span class="ln">2334</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionId</span>.value sid
<a id="L2335"></a><span class="ln">2335</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">AwaitingSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2336"></a><span class="ln">2336</span>      <span class="hljs-keyword">let</span> outputRegion <span class="hljs-symbol">=</span>
<a id="L2337"></a><span class="ln">2337</span>        <span class="hljs-keyword">let</span> buf <span class="hljs-symbol">=</span> model.<span class="hljs-title">RecentOutput</span>.<span class="hljs-title">GetActiveBuffer</span>(model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>)
<a id="L2338"></a><span class="ln">2338</span>        { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;output&quot;</span>
<a id="L2339"></a><span class="ln">2339</span>          <span class="hljs-title">Flags</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">Scrollable</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">LiveUpdate</span>
<a id="L2340"></a><span class="ln">2340</span>          <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span> buf.<span class="hljs-title">RenderAllCached</span>()
<a id="L2341"></a><span class="ln">2341</span>          <span class="hljs-title">Affordances</span> <span class="hljs-symbol">=</span> []
<a id="L2342"></a><span class="ln">2342</span>          <span class="hljs-title">Cursor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2343"></a><span class="ln">2343</span>          <span class="hljs-title">Completions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2344"></a><span class="ln">2344</span>          <span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>] }
<a id="L2345"></a><span class="ln">2345</span>  
<a id="L2346"></a><span class="ln">2346</span>      <span class="hljs-keyword">let</span> diagnosticsRegion <span class="hljs-symbol">=</span> {
<a id="L2347"></a><span class="ln">2347</span>        <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;diagnostics&quot;</span>
<a id="L2348"></a><span class="ln">2348</span>        <span class="hljs-title">Flags</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">LiveUpdate</span>
<a id="L2349"></a><span class="ln">2349</span>        <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span>
<a id="L2350"></a><span class="ln">2350</span>          model.<span class="hljs-title">Diagnostics</span>
<a id="L2351"></a><span class="ln">2351</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind activeSessionId
<a id="L2352"></a><span class="ln">2352</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue []
<a id="L2353"></a><span class="ln">2353</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span>
<a id="L2354"></a><span class="ln">2354</span>            sprintf <span class="hljs-string">&quot;[%s] (%d,%d) %s&quot;</span>
<a id="L2355"></a><span class="ln">2355</span>              (<span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.label d.<span class="hljs-title">Severity</span>)
<a id="L2356"></a><span class="ln">2356</span>              d.<span class="hljs-title">Range</span>.<span class="hljs-title">StartLine</span> d.<span class="hljs-title">Range</span>.<span class="hljs-title">StartColumn</span> d.<span class="hljs-title">Message</span>)
<a id="L2357"></a><span class="ln">2357</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L2358"></a><span class="ln">2358</span>        <span class="hljs-title">Affordances</span> <span class="hljs-symbol">=</span> []
<a id="L2359"></a><span class="ln">2359</span>        <span class="hljs-title">Cursor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2360"></a><span class="ln">2360</span>        <span class="hljs-title">Completions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2361"></a><span class="ln">2361</span>        <span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L2362"></a><span class="ln">2362</span>      }
<a id="L2363"></a><span class="ln">2363</span>  
<a id="L2364"></a><span class="ln">2364</span>      <span class="hljs-keyword">let</span> sessionsRegion <span class="hljs-symbol">=</span> {
<a id="L2365"></a><span class="ln">2365</span>        <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sessions&quot;</span>
<a id="L2366"></a><span class="ln">2366</span>        <span class="hljs-title">Flags</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">Clickable</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">LiveUpdate</span>
<a id="L2367"></a><span class="ln">2367</span>        <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span>
<a id="L2368"></a><span class="ln">2368</span>          <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L2369"></a><span class="ln">2369</span>          <span class="hljs-keyword">let</span> activeId <span class="hljs-symbol">=</span> model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">ActiveSessionId</span>
<a id="L2370"></a><span class="ln">2370</span>          model.<span class="hljs-title">Sessions</span>.<span class="hljs-title">Sessions</span>
<a id="L2371"></a><span class="ln">2371</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> i s <span class="hljs-symbol">-&gt;</span>
<a id="L2372"></a><span class="ln">2372</span>            <span class="hljs-keyword">let</span> statusLabel <span class="hljs-symbol">=</span>
<a id="L2373"></a><span class="ln">2373</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L2374"></a><span class="ln">2374</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;running&quot;</span>
<a id="L2375"></a><span class="ln">2375</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;starting&quot;</span>
<a id="L2376"></a><span class="ln">2376</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Faulted</span> r <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;error: %s&quot;</span> r
<a id="L2377"></a><span class="ln">2377</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Lost</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;lost&quot;</span>
<a id="L2378"></a><span class="ln">2378</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;suspended&quot;</span>
<a id="L2379"></a><span class="ln">2379</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;idle&quot;</span>
<a id="L2380"></a><span class="ln">2380</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Restarting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;restarting&quot;</span>
<a id="L2381"></a><span class="ln">2381</span>            <span class="hljs-keyword">let</span> active <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> activeId <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveSession</span>.<span class="hljs-title">Viewing</span> id <span class="hljs-keyword">when</span> id <span class="hljs-symbol">=</span> s.<span class="hljs-title">Id</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot; *&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2382"></a><span class="ln">2382</span>            <span class="hljs-keyword">let</span> selected <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> model.<span class="hljs-title">Editor</span>.<span class="hljs-title">SelectedSessionIndex</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&gt;&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot; &quot;</span>
<a id="L2383"></a><span class="ln">2383</span>            <span class="hljs-keyword">let</span> projects <span class="hljs-symbol">=</span>
<a id="L2384"></a><span class="ln">2384</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">Projects</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L2385"></a><span class="ln">2385</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2386"></a><span class="ln">2386</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; (%s)&quot;</span> (s.<span class="hljs-title">Projects</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>)
<a id="L2387"></a><span class="ln">2387</span>            <span class="hljs-keyword">let</span> evals <span class="hljs-symbol">=</span>
<a id="L2388"></a><span class="ln">2388</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">EvalCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2389"></a><span class="ln">2389</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; evals:%d&quot;</span> s.<span class="hljs-title">EvalCount</span>
<a id="L2390"></a><span class="ln">2390</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2391"></a><span class="ln">2391</span>            <span class="hljs-keyword">let</span> uptime <span class="hljs-symbol">=</span>
<a id="L2392"></a><span class="ln">2392</span>              <span class="hljs-keyword">let</span> ts <span class="hljs-symbol">=</span> now <span class="hljs-symbol">-</span> s.<span class="hljs-title">UpSince</span>
<a id="L2393"></a><span class="ln">2393</span>              <span class="hljs-keyword">match</span> ts <span class="hljs-keyword">with</span>
<a id="L2394"></a><span class="ln">2394</span>              <span class="hljs-symbol">|</span> ts <span class="hljs-keyword">when</span> ts.<span class="hljs-title">TotalDays</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; up:%dd%dh&quot;</span> (int ts.<span class="hljs-title">TotalDays</span>) ts.<span class="hljs-title">Hours</span>
<a id="L2395"></a><span class="ln">2395</span>              <span class="hljs-symbol">|</span> ts <span class="hljs-keyword">when</span> ts.<span class="hljs-title">TotalHours</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; up:%dh%dm&quot;</span> (int ts.<span class="hljs-title">TotalHours</span>) ts.<span class="hljs-title">Minutes</span>
<a id="L2396"></a><span class="ln">2396</span>              <span class="hljs-symbol">|</span> ts <span class="hljs-keyword">when</span> ts.<span class="hljs-title">TotalMinutes</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; up:%dm&quot;</span> (int ts.<span class="hljs-title">TotalMinutes</span>)
<a id="L2397"></a><span class="ln">2397</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot; up:just now&quot;</span>
<a id="L2398"></a><span class="ln">2398</span>            <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span>
<a id="L2399"></a><span class="ln">2399</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2400"></a><span class="ln">2400</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; dir:%s&quot;</span> s.<span class="hljs-title">WorkingDirectory</span>
<a id="L2401"></a><span class="ln">2401</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2402"></a><span class="ln">2402</span>            <span class="hljs-keyword">let</span> lastAct <span class="hljs-symbol">=</span>
<a id="L2403"></a><span class="ln">2403</span>              <span class="hljs-keyword">let</span> diff <span class="hljs-symbol">=</span> now <span class="hljs-symbol">-</span> s.<span class="hljs-title">LastActivity</span>
<a id="L2404"></a><span class="ln">2404</span>              <span class="hljs-keyword">match</span> diff <span class="hljs-keyword">with</span>
<a id="L2405"></a><span class="ln">2405</span>              <span class="hljs-symbol">|</span> diff <span class="hljs-keyword">when</span> diff.<span class="hljs-title">TotalSeconds</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">60.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot; last:just now&quot;</span>
<a id="L2406"></a><span class="ln">2406</span>              <span class="hljs-symbol">|</span> diff <span class="hljs-keyword">when</span> diff.<span class="hljs-title">TotalMinutes</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">60.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; last:%dm ago&quot;</span> (int diff.<span class="hljs-title">TotalMinutes</span>)
<a id="L2407"></a><span class="ln">2407</span>              <span class="hljs-symbol">|</span> diff <span class="hljs-keyword">when</span> diff.<span class="hljs-title">TotalHours</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">24.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; last:%dh ago&quot;</span> (int diff.<span class="hljs-title">TotalHours</span>)
<a id="L2408"></a><span class="ln">2408</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; last:%dd ago&quot;</span> (int diff.<span class="hljs-title">TotalDays</span>)
<a id="L2409"></a><span class="ln">2409</span>            sprintf <span class="hljs-string">&quot;%s %s [%s]%s%s%s%s%s%s&quot;</span> selected (<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>) statusLabel active projects evals uptime dir lastAct)
<a id="L2410"></a><span class="ln">2410</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L2411"></a><span class="ln">2411</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L2412"></a><span class="ln">2412</span>            <span class="hljs-keyword">let</span> creatingLine <span class="hljs-symbol">=</span>
<a id="L2413"></a><span class="ln">2413</span>              <span class="hljs-keyword">match</span> model.<span class="hljs-title">CreatingSession</span> <span class="hljs-keyword">with</span>
<a id="L2414"></a><span class="ln">2414</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;\n&quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Creating session...&quot;</span>
<a id="L2415"></a><span class="ln">2415</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2416"></a><span class="ln">2416</span>            <span class="hljs-keyword">match</span> s.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2417"></a><span class="ln">2417</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s%s\n↑↓ nav  ↵ switch  Del stop  ^N new&quot;</span> s creatingLine
<a id="L2418"></a><span class="ln">2418</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2419"></a><span class="ln">2419</span>              <span class="hljs-keyword">match</span> model.<span class="hljs-title">CreatingSession</span> <span class="hljs-keyword">with</span>
<a id="L2420"></a><span class="ln">2420</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Creating session...&quot;</span>
<a id="L2421"></a><span class="ln">2421</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;No sessions yet.\nCtrl+N new &#183; Ctrl+Alt+A auto-open off&quot;</span>
<a id="L2422"></a><span class="ln">2422</span>        <span class="hljs-title">Affordances</span> <span class="hljs-symbol">=</span> []
<a id="L2423"></a><span class="ln">2423</span>        <span class="hljs-title">Cursor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2424"></a><span class="ln">2424</span>        <span class="hljs-title">Completions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2425"></a><span class="ln">2425</span>        <span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L2426"></a><span class="ln">2426</span>      }
<a id="L2427"></a><span class="ln">2427</span>  
<a id="L2428"></a><span class="ln">2428</span>      <span class="hljs-keyword">let</span> contextRegion <span class="hljs-symbol">=</span> {
<a id="L2429"></a><span class="ln">2429</span>        <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;context&quot;</span>
<a id="L2430"></a><span class="ln">2430</span>        <span class="hljs-title">Flags</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">LiveUpdate</span>
<a id="L2431"></a><span class="ln">2431</span>        <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span>
<a id="L2432"></a><span class="ln">2432</span>          <span class="hljs-keyword">match</span> model.<span class="hljs-title">SessionContext</span> <span class="hljs-keyword">with</span>
<a id="L2433"></a><span class="ln">2433</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ctx <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionContextTui</span>.renderContent ctx
<a id="L2434"></a><span class="ln">2434</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2435"></a><span class="ln">2435</span>        <span class="hljs-title">Affordances</span> <span class="hljs-symbol">=</span> []
<a id="L2436"></a><span class="ln">2436</span>        <span class="hljs-title">Cursor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2437"></a><span class="ln">2437</span>        <span class="hljs-title">Completions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2438"></a><span class="ln">2438</span>        <span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L2439"></a><span class="ln">2439</span>      }
<a id="L2440"></a><span class="ln">2440</span>  
<a id="L2441"></a><span class="ln">2441</span>      <span class="hljs-keyword">let</span> testsRegion <span class="hljs-symbol">=</span> {
<a id="L2442"></a><span class="ln">2442</span>        <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;tests&quot;</span>
<a id="L2443"></a><span class="ln">2443</span>        <span class="hljs-title">Flags</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">Scrollable</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">RegionFlags</span>.<span class="hljs-title">LiveUpdate</span>
<a id="L2444"></a><span class="ln">2444</span>        <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span>
<a id="L2445"></a><span class="ln">2445</span>          <span class="hljs-title">TestsPane</span>.buildContent
<a id="L2446"></a><span class="ln">2446</span>            <span class="hljs-number">80</span>
<a id="L2447"></a><span class="ln">2447</span>            (<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">LiveTestState</span>.statusEntriesForSession <span class="hljs-string">&quot;&quot;</span> model.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>)
<a id="L2448"></a><span class="ln">2448</span>        <span class="hljs-title">Affordances</span> <span class="hljs-symbol">=</span> []
<a id="L2449"></a><span class="ln">2449</span>        <span class="hljs-title">Cursor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2450"></a><span class="ln">2450</span>        <span class="hljs-title">Completions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L2451"></a><span class="ln">2451</span>        <span class="hljs-title">LineAnnotations</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L2452"></a><span class="ln">2452</span>      }
<a id="L2453"></a><span class="ln">2453</span>  
<a id="L2454"></a><span class="ln">2454</span>      [ editorRegion; outputRegion; diagnosticsRegion; sessionsRegion; contextRegion; testsRegion ]
<a id="L2455"></a><span class="ln">2455</span>  
<a id="L2456"></a><span class="ln">2456</span>  
</pre></body></html>