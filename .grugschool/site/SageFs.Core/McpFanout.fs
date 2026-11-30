<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/McpFanout.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/McpFanout.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// The decorations on an MCP tool call, and the notification path, whose failure is counted instead of</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// raised. A closed set: a sink named by a string at each call site would let two spellings count apart.</span>
<a id="L10"></a><span class="ln">  10</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EchoSink</span> <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// Invocation, success and failure counters, and the audit line.</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ToolCounters</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-comment">/// The friction record appended after a call.</span>
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Friction</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// The trace span closed after a call.</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Span</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-comment">/// Delivering one notification to a connected client.</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotificationDelivery</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// Disposing a connection whose notification could not be delivered.</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ConnectionRelease</span>
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-comment">/// A subscriber of the daemon&#39;s model-change hook threw while a delivery ran on the thread pool.</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ModelChangeDelivery</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EchoSink</span> <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// The one place a sink becomes text (log lines, counters).</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-keyword">function</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EchoSink</span>.<span class="hljs-title">ToolCounters</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;tool-counters&quot;</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EchoSink</span>.<span class="hljs-title">Friction</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;friction&quot;</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EchoSink</span>.<span class="hljs-title">Span</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;span&quot;</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EchoSink</span>.<span class="hljs-title">NotificationDelivery</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;notification-delivery&quot;</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EchoSink</span>.<span class="hljs-title">ConnectionRelease</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;connection-release&quot;</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EchoSink</span>.<span class="hljs-title">ModelChangeDelivery</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;model-change-delivery&quot;</span>
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// The failures counted, by sink and exception type, and which kinds have been written to the log. The daemon has one,</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// `EchoLedger.Shared`, which `EchoGuard` reads. A case that asserts an exact count makes a ledger of its own, because the</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// shared one is moved by every other case in the process that fails an echo, the connection simulation among them.</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EchoLedger</span>() <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">let</span> counts <span class="hljs-symbol">=</span> <span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span><span class="hljs-keyword">struct</span> (<span class="hljs-title">EchoSink</span> <span class="hljs-symbol">*</span> string), int64<span class="hljs-symbol">&gt;</span>()
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// The daemon&#39;s ledger.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> <span class="hljs-keyword">val</span> <span class="hljs-title">Shared</span> <span class="hljs-symbol">:</span> <span class="hljs-title">EchoLedger</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EchoLedger</span>() <span class="hljs-keyword">with</span> get
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// Count a failure. True when it is the first of its (sink, exception type): the caller logs only then.</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Note</span>(sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>, ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>      counts.<span class="hljs-title">AddOrUpdate</span>(<span class="hljs-keyword">struct</span> (sink, ex.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span>), <span class="hljs-number">1L</span>, <span class="hljs-keyword">fun</span> _ seen <span class="hljs-symbol">-&gt;</span> seen <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>) <span class="hljs-symbol">=</span> <span class="hljs-number">1L</span>
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// How many times `sink` has failed, over every exception type.</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">FailureCount</span>(sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>      counts
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> kvp <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">struct</span> (counted, _) <span class="hljs-symbol">=</span> kvp.<span class="hljs-title">Key</span>
<a id="L55"></a><span class="ln">  55</span>        counted <span class="hljs-symbol">=</span> sink)
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.sumBy (<span class="hljs-keyword">fun</span> kvp <span class="hljs-symbol">-&gt;</span> kvp.<span class="hljs-title">Value</span>)
<a id="L57"></a><span class="ln">  57</span>  
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">/// Every sink with its failure count, for a status surface. Sinks that never failed are left out.</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Snapshot</span>() <span class="hljs-symbol">:</span> (<span class="hljs-title">EchoSink</span> <span class="hljs-symbol">*</span> int64) list <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>      counts
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> kvp <span class="hljs-symbol">-&gt;</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">struct</span> (sink, _) <span class="hljs-symbol">=</span> kvp.<span class="hljs-title">Key</span>
<a id="L63"></a><span class="ln">  63</span>        sink, kvp.<span class="hljs-title">Value</span>)
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.groupBy fst
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> (sink, rows) <span class="hljs-symbol">-&gt;</span> sink, rows <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.sumBy snd)
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// Clear the counters.</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Reset</span>() <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> counts.<span class="hljs-title">Clear</span>()
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// Count a failure and log it when it is the first of its kind. Never throws.</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">Record</span>(sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>, ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">match</span> this.<span class="hljs-title">Note</span>(sink, ex) <span class="hljs-keyword">with</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn
<a id="L76"></a><span class="ln">  76</span>          <span class="hljs-string">&quot;[echo] %s failed (%s: %s); later failures of this kind are counted, not logged&quot;</span>
<a id="L77"></a><span class="ln">  77</span>          (<span class="hljs-title">EchoSink</span>.name sink) (ex.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span>) ex.<span class="hljs-title">Message</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// A decoration on a tool call (the friction record, the audit line, the event banner) is best effort: when it</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// fails, the call it decorates still returns its own result. `attempt` runs the decoration and swallows</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// whatever it throws, `OutOfMemoryException` included, because a daemon that has run out of heap would</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// otherwise fail every tool call twice, once for the decoration and once for the call. The failure is counted per</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// (sink, exception type) and written to the log once per pair, never once per call.</span>
<a id="L85"></a><span class="ln">  85</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EchoGuard</span> <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// Count a failure in the shared ledger. True when it is the first of its (sink, exception type): the caller logs only then.</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-keyword">let</span> note (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) (ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span> <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">Note</span>(sink, ex)
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// How many times `sink` has failed in the daemon&#39;s shared ledger, over every exception type.</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">let</span> failureCount (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span> <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">FailureCount</span> sink
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-comment">/// Every sink with its failure count in the shared ledger, for a status surface. Sinks that never failed are left out.</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-keyword">let</span> snapshot () <span class="hljs-symbol">:</span> (<span class="hljs-title">EchoSink</span> <span class="hljs-symbol">*</span> int64) list <span class="hljs-symbol">=</span> <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">Snapshot</span>()
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-comment">/// Clear the shared ledger (tests that only look at what they themselves fail).</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-keyword">let</span> reset () <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">Reset</span>()
<a id="L99"></a><span class="ln">  99</span>  
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-comment">/// Count a failure in `ledger` and log it when it is the first of its kind. Never throws.</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-keyword">let</span> recordIn (ledger<span class="hljs-symbol">:</span> <span class="hljs-title">EchoLedger</span>) (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) (ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> ledger.<span class="hljs-title">Record</span>(sink, ex)
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// `recordIn` the shared ledger.</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> record (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) (ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> recordIn <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span> sink ex
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-comment">/// Run `work` and say how it ended: `None` when it completed, `Some` with what it threw (a synchronous throw, a faulted</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-comment">/// task, or a cancelled one). Never throws itself. The catch is `Guarded.call`&#39;s, so this module adds no handler of its own.</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-keyword">let</span> observe (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>exn option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Guarded</span>.attempt work <span class="hljs-keyword">with</span>
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Guarded</span>.<span class="hljs-title">Attempt</span>.<span class="hljs-title">Threw</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(<span class="hljs-title">Some</span> ex)
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Guarded</span>.<span class="hljs-title">Attempt</span>.<span class="hljs-title">Completed</span> started <span class="hljs-symbol">-&gt;</span>
<a id="L112"></a><span class="ln"> 112</span>        started.<span class="hljs-title">ContinueWith</span>(
<a id="L113"></a><span class="ln"> 113</span>          (<span class="hljs-keyword">fun</span> (finished<span class="hljs-symbol">:</span> <span class="hljs-title">Task</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L114"></a><span class="ln"> 114</span>            <span class="hljs-keyword">match</span> finished.<span class="hljs-title">IsFaulted</span>, finished.<span class="hljs-title">IsCanceled</span> <span class="hljs-keyword">with</span>
<a id="L115"></a><span class="ln"> 115</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(finished.<span class="hljs-title">Exception</span>.<span class="hljs-title">GetBaseException</span>())
<a id="L116"></a><span class="ln"> 116</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">OperationCanceledException</span>() <span class="hljs-symbol">:&gt;</span> exn)
<a id="L117"></a><span class="ln"> 117</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>),
<a id="L118"></a><span class="ln"> 118</span>          <span class="hljs-title">TaskContinuationOptions</span>.<span class="hljs-title">ExecuteSynchronously</span>)
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// Run `work`; whatever it throws is counted in `ledger` and logged once, and then dropped.</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-keyword">let</span> attemptIn (ledger<span class="hljs-symbol">:</span> <span class="hljs-title">EchoLedger</span>) (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span> <span class="hljs-symbol">=</span>
<a id="L122"></a><span class="ln"> 122</span>      observe work
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> outcome <span class="hljs-symbol">-&gt;</span> outcome.<span class="hljs-title">ContinueWith</span>((<span class="hljs-keyword">fun</span> (finished<span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>exn option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">-&gt;</span> finished.<span class="hljs-title">Result</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (recordIn ledger sink)), <span class="hljs-title">TaskContinuationOptions</span>.<span class="hljs-title">ExecuteSynchronously</span>)
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// `attemptIn` the shared ledger.</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-keyword">let</span> attempt (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span> <span class="hljs-symbol">=</span> attemptIn <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span> sink work
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// `attempt` for a synchronous decoration.</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">let</span> attemptSync (sink<span class="hljs-symbol">:</span> <span class="hljs-title">EchoSink</span>) (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-title">Guarded</span>.call (record sink) work
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// One connected MCP client as the notification fan-out sees it.</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FanoutTarget</span> <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> string
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-comment">/// The size of the notification about to be sent. The SDK appends it to the connection&#39;s write buffer and clears it only</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-comment">/// once the whole write has reached the socket, so this is what the connection holds while the client has not read it.</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-title">Bytes</span><span class="hljs-symbol">:</span> int64
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-comment">/// Deliver one notification. Faulting means the connection is not usable. Running long is not a fault: the token is</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-comment">/// cancelled only when the connection is dropped, so a write that is still going is never cut off from outside.</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-title">Send</span><span class="hljs-symbol">:</span> <span class="hljs-title">CancellationToken</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-comment">/// Free everything the connection holds. Called once, after a failed send.</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-title">Release</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span> }
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">/// What the fan-out judges a connection by. A write that is still going after `Look` is not a fault: a starved pool or a</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// busy client takes longer than any fixed deadline, and cutting the write off leaves its bytes in the SDK&#39;s buffer and drops</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-comment">/// a client that was reading. What costs the daemon memory is a connection that stopped reading, which shows as bytes sent</span>
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">/// and never finished, so a connection is dropped when more than `MaxBufferedBytes` of notifications sit unfinished on it.</span>
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FanoutPolicy</span> <span class="hljs-symbol">=</span>
<a id="L149"></a><span class="ln"> 149</span>    { <span class="hljs-comment">/// How long a broadcast waits for one send before it judges the connection by its backlog. Waiting longer changes</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-comment">/// nothing about who is dropped, only how soon `broadcast` returns for a connection that is still going.</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-title">Look</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-title">MaxBufferedBytes</span><span class="hljs-symbol">:</span> int64 }
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">FanoutPolicy</span> <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// The most a connection may hold unfinished before it is dropped: a few hundred thousand bytes, which is thousands of</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// notifications of the size the daemon sends and, over the 311 connections of the 2026-11-07 dump, tens of megabytes</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// where the dump held 25 GB.</span>
<a id="L158"></a><span class="ln"> 158</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">StandardMaxBufferedBytes</span> <span class="hljs-symbol">=</span> <span class="hljs-number">262_144L</span>
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> standard (look<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">FanoutPolicy</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Look</span> <span class="hljs-symbol">=</span> look; <span class="hljs-title">MaxBufferedBytes</span> <span class="hljs-symbol">=</span> <span class="hljs-title">StandardMaxBufferedBytes</span> }
<a id="L162"></a><span class="ln"> 162</span>  
<a id="L163"></a><span class="ln"> 163</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DropReason</span> <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-comment">/// The send threw.</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SendFaulted</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-comment">/// More bytes sit unfinished on the connection than the policy allows.</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BacklogTooLarge</span> <span class="hljs-keyword">of</span> unfinishedBytes<span class="hljs-symbol">:</span> int64
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">FanoutBacklog</span> <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-comment">/// Pure: whether `unfinishedBytes` on one connection are past what the policy allows.</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-keyword">let</span> decide (policy<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutPolicy</span>) (unfinishedBytes<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> <span class="hljs-title">DropReason</span> option <span class="hljs-symbol">=</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-keyword">match</span> unfinishedBytes <span class="hljs-symbol">&gt;</span> policy.<span class="hljs-title">MaxBufferedBytes</span> <span class="hljs-keyword">with</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">DropReason</span>.<span class="hljs-title">BacklogTooLarge</span> unfinishedBytes)
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L176"></a><span class="ln"> 176</span>  
<a id="L177"></a><span class="ln"> 177</span>  <span class="hljs-comment">/// One send that has not finished: its size, and the source that cancels it when its connection is dropped.</span>
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PendingSend</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Bytes</span><span class="hljs-symbol">:</span> int64; <span class="hljs-title">Source</span><span class="hljs-symbol">:</span> <span class="hljs-title">CancellationTokenSource</span> }
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>  <span class="hljs-comment">/// The sends each connection has not finished, and the connections whose send failed after the broadcast had stopped</span>
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-comment">/// waiting. A send is recorded when it starts and removed when it ends, whoever is still waiting for it.</span>
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FanoutLedger</span>() <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> obj ()
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-keyword">let</span> unfinished <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">PendingSend</span><span class="hljs-symbol">&gt;&gt;</span>()
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-keyword">let</span> faulted <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>()
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Begin</span>(id<span class="hljs-symbol">:</span> string, bytes<span class="hljs-symbol">:</span> int64, source<span class="hljs-symbol">:</span> <span class="hljs-title">CancellationTokenSource</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PendingSend</span> <span class="hljs-symbol">=</span>
<a id="L188"></a><span class="ln"> 188</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L189"></a><span class="ln"> 189</span>        <span class="hljs-keyword">let</span> send <span class="hljs-symbol">=</span> { <span class="hljs-title">Bytes</span> <span class="hljs-symbol">=</span> bytes; <span class="hljs-title">Source</span> <span class="hljs-symbol">=</span> source }
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-keyword">match</span> unfinished.<span class="hljs-title">TryGetValue</span> id <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, sends <span class="hljs-symbol">-&gt;</span> sends.<span class="hljs-title">Add</span> send
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> unfinished.[id] <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">ResizeArray</span> [ send ]
<a id="L193"></a><span class="ln"> 193</span>        send)
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Finish</span>(id<span class="hljs-symbol">:</span> string, send<span class="hljs-symbol">:</span> <span class="hljs-title">PendingSend</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-keyword">match</span> unfinished.<span class="hljs-title">TryGetValue</span> id <span class="hljs-keyword">with</span>
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, sends <span class="hljs-symbol">-&gt;</span>
<a id="L199"></a><span class="ln"> 199</span>          sends.<span class="hljs-title">Remove</span> send <span class="hljs-symbol">|&gt;</span> ignore
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-keyword">match</span> sends.<span class="hljs-title">Count</span> <span class="hljs-keyword">with</span>
<a id="L201"></a><span class="ln"> 201</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> unfinished.<span class="hljs-title">Remove</span> id <span class="hljs-symbol">|&gt;</span> ignore
<a id="L202"></a><span class="ln"> 202</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L204"></a><span class="ln"> 204</span>      send.<span class="hljs-title">Source</span>.<span class="hljs-title">Dispose</span>()
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// The bytes on `id` that its client has not finished reading.</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Unfinished</span>(id<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span>
<a id="L208"></a><span class="ln"> 208</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-keyword">match</span> unfinished.<span class="hljs-title">TryGetValue</span> id <span class="hljs-keyword">with</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, sends <span class="hljs-symbol">-&gt;</span> sends <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.sumBy (<span class="hljs-keyword">fun</span> send <span class="hljs-symbol">-&gt;</span> send.<span class="hljs-title">Bytes</span>)
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0L</span>)
<a id="L212"></a><span class="ln"> 212</span>  
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-comment">/// Cancel every send still going on `id`, so the lock a stuck write holds is released before the connection is disposed.</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">CancelAll</span>(id<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-keyword">let</span> sends <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> unfinished.<span class="hljs-title">TryGetValue</span> id <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, sends <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.ofSeq sends <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> [])
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-keyword">for</span> send <span class="hljs-keyword">in</span> sends <span class="hljs-keyword">do</span>
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-keyword">try</span>
<a id="L218"></a><span class="ln"> 218</span>          send.<span class="hljs-title">Source</span>.<span class="hljs-title">Cancel</span>()
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ObjectDisposedException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L220"></a><span class="ln"> 220</span>  
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// A send on `id` failed after the broadcast that started it had gone on: the next broadcast drops the connection.</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">MarkFaulted</span>(id<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> faulted.<span class="hljs-title">Add</span> id <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L223"></a><span class="ln"> 223</span>  
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">HasFaulted</span>(id<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> faulted.<span class="hljs-title">Contains</span> id)
<a id="L225"></a><span class="ln"> 225</span>  
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-comment">/// The connection is gone: forget what is held for it.</span>
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Forget</span>(id<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L228"></a><span class="ln"> 228</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L229"></a><span class="ln"> 229</span>        unfinished.<span class="hljs-title">Remove</span> id <span class="hljs-symbol">|&gt;</span> ignore
<a id="L230"></a><span class="ln"> 230</span>        faulted.<span class="hljs-title">Remove</span> id <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L231"></a><span class="ln"> 231</span>  
<a id="L232"></a><span class="ln"> 232</span>  <span class="hljs-comment">/// Sending a notification to every connected client without letting one that stopped reading cost the daemon</span>
<a id="L233"></a><span class="ln"> 233</span>  <span class="hljs-comment">/// memory. The MCP SDK writes each notification into a per-connection buffer and clears it only after the whole</span>
<a id="L234"></a><span class="ln"> 234</span>  <span class="hljs-comment">/// write has reached the socket; a write that throws or is cancelled leaves the bytes there and every later</span>
<a id="L235"></a><span class="ln"> 235</span>  <span class="hljs-comment">/// notification stacks on top. So a failed send ends the connection, and so does a backlog past the policy: it is</span>
<a id="L236"></a><span class="ln"> 236</span>  <span class="hljs-comment">/// released, which disposes the SDK&#39;s writer and its buffer, and the client reconnects when it next reads.</span>
<a id="L237"></a><span class="ln"> 237</span>  <span class="hljs-comment">///</span>
<a id="L238"></a><span class="ln"> 238</span>  <span class="hljs-comment">/// A send that is merely slow is left alone. The old rule cancelled every send at a fixed half second, which on a</span>
<a id="L239"></a><span class="ln"> 239</span>  <span class="hljs-comment">/// starved thread pool dropped clients that were reading, and the cancelled write left its bytes behind anyway.</span>
<a id="L240"></a><span class="ln"> 240</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">McpFanout</span> <span class="hljs-symbol">=</span>
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-comment">/// Send to every target in parallel. A target whose send throws, or whose unfinished bytes pass the policy, is released</span>
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-comment">/// (within `release`, whatever it takes) and its id is returned. A send still going after `policy.Look` and under the</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// ceiling is left to finish, and its failure, if it comes, drops the connection at the next broadcast. Nothing a target</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// does can throw out of here. What fails is counted in `echo`; `ledger` holds the unfinished sends.</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> broadcastTo (echo<span class="hljs-symbol">:</span> <span class="hljs-title">EchoLedger</span>) (policy<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutPolicy</span>) (ledger<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutLedger</span>) (release<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) (targets<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutTarget</span>[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string[]<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      task {
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> results <span class="hljs-symbol">=</span>
<a id="L250"></a><span class="ln"> 250</span>          targets
<a id="L251"></a><span class="ln"> 251</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> target <span class="hljs-symbol">-&gt;</span>
<a id="L252"></a><span class="ln"> 252</span>            task {
<a id="L253"></a><span class="ln"> 253</span>              <span class="hljs-keyword">match</span> ledger.<span class="hljs-title">HasFaulted</span> target.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span>
<a id="L254"></a><span class="ln"> 254</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Some</span> target
<a id="L255"></a><span class="ln"> 255</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L256"></a><span class="ln"> 256</span>                <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">CancellationTokenSource</span>()
<a id="L257"></a><span class="ln"> 257</span>                <span class="hljs-keyword">let</span> send <span class="hljs-symbol">=</span> ledger.<span class="hljs-title">Begin</span>(target.<span class="hljs-title">Id</span>, target.<span class="hljs-title">Bytes</span>, source)
<a id="L258"></a><span class="ln"> 258</span>                <span class="hljs-keyword">let</span> observed <span class="hljs-symbol">=</span> <span class="hljs-title">EchoGuard</span>.observe (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> target.<span class="hljs-title">Send</span> source.<span class="hljs-title">Token</span>)
<a id="L259"></a><span class="ln"> 259</span>                <span class="hljs-keyword">let</span> ending <span class="hljs-symbol">=</span>
<a id="L260"></a><span class="ln"> 260</span>                  observed.<span class="hljs-title">ContinueWith</span>(
<a id="L261"></a><span class="ln"> 261</span>                    (<span class="hljs-keyword">fun</span> (finished<span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>exn option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L262"></a><span class="ln"> 262</span>                      ledger.<span class="hljs-title">Finish</span>(target.<span class="hljs-title">Id</span>, send)
<a id="L263"></a><span class="ln"> 263</span>                      finished.<span class="hljs-title">Result</span>),
<a id="L264"></a><span class="ln"> 264</span>                    <span class="hljs-title">TaskContinuationOptions</span>.<span class="hljs-title">ExecuteSynchronously</span>
<a id="L265"></a><span class="ln"> 265</span>                  )
<a id="L266"></a><span class="ln"> 266</span>                <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> first <span class="hljs-symbol">=</span> <span class="hljs-title">Task</span>.<span class="hljs-title">WhenAny</span>(ending <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Task</span>, <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> policy.<span class="hljs-title">Look</span>)
<a id="L267"></a><span class="ln"> 267</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Object</span>.<span class="hljs-title">ReferenceEquals</span>(first, ending) <span class="hljs-keyword">with</span>
<a id="L268"></a><span class="ln"> 268</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L269"></a><span class="ln"> 269</span>                  <span class="hljs-keyword">match</span> ending.<span class="hljs-title">Result</span> <span class="hljs-keyword">with</span>
<a id="L270"></a><span class="ln"> 270</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L271"></a><span class="ln"> 271</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L272"></a><span class="ln"> 272</span>                    <span class="hljs-comment">// One sink for every connection: a counter per connection would grow with every connection ever seen.</span>
<a id="L273"></a><span class="ln"> 273</span>                    <span class="hljs-title">EchoGuard</span>.recordIn echo <span class="hljs-title">EchoSink</span>.<span class="hljs-title">NotificationDelivery</span> ex
<a id="L274"></a><span class="ln"> 274</span>                    <span class="hljs-keyword">return</span> <span class="hljs-title">Some</span> target
<a id="L275"></a><span class="ln"> 275</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L276"></a><span class="ln"> 276</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">FanoutBacklog</span>.decide policy (ledger.<span class="hljs-title">Unfinished</span> target.<span class="hljs-title">Id</span>) <span class="hljs-keyword">with</span>
<a id="L277"></a><span class="ln"> 277</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L278"></a><span class="ln"> 278</span>                    <span class="hljs-title">EchoGuard</span>.recordIn echo <span class="hljs-title">EchoSink</span>.<span class="hljs-title">NotificationDelivery</span> (<span class="hljs-title">OperationCanceledException</span> <span class="hljs-string">&quot;the connection&#39;s unfinished notifications passed the backlog ceiling&quot;</span>)
<a id="L279"></a><span class="ln"> 279</span>                    <span class="hljs-keyword">return</span> <span class="hljs-title">Some</span> target
<a id="L280"></a><span class="ln"> 280</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L281"></a><span class="ln"> 281</span>                    <span class="hljs-comment">// Still going and under the ceiling: leave it. If it fails later, the next broadcast drops the connection.</span>
<a id="L282"></a><span class="ln"> 282</span>                    ending.<span class="hljs-title">ContinueWith</span>(
<a id="L283"></a><span class="ln"> 283</span>                      (<span class="hljs-keyword">fun</span> (late<span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>exn option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L284"></a><span class="ln"> 284</span>                        <span class="hljs-keyword">match</span> late.<span class="hljs-title">Result</span> <span class="hljs-keyword">with</span>
<a id="L285"></a><span class="ln"> 285</span>                        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L286"></a><span class="ln"> 286</span>                          <span class="hljs-title">EchoGuard</span>.recordIn echo <span class="hljs-title">EchoSink</span>.<span class="hljs-title">NotificationDelivery</span> ex
<a id="L287"></a><span class="ln"> 287</span>                          ledger.<span class="hljs-title">MarkFaulted</span> target.<span class="hljs-title">Id</span>
<a id="L288"></a><span class="ln"> 288</span>                        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()),
<a id="L289"></a><span class="ln"> 289</span>                      <span class="hljs-title">TaskContinuationOptions</span>.<span class="hljs-title">ExecuteSynchronously</span>
<a id="L290"></a><span class="ln"> 290</span>                    )
<a id="L291"></a><span class="ln"> 291</span>                    <span class="hljs-symbol">|&gt;</span> ignore
<a id="L292"></a><span class="ln"> 292</span>                    <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L293"></a><span class="ln"> 293</span>            })
<a id="L294"></a><span class="ln"> 294</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Task</span>.<span class="hljs-title">WhenAll</span>
<a id="L295"></a><span class="ln"> 295</span>        <span class="hljs-keyword">let</span> dropped <span class="hljs-symbol">=</span> results <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose id
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span>
<a id="L297"></a><span class="ln"> 297</span>          dropped
<a id="L298"></a><span class="ln"> 298</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> target <span class="hljs-symbol">-&gt;</span>
<a id="L299"></a><span class="ln"> 299</span>            ledger.<span class="hljs-title">CancelAll</span> target.<span class="hljs-title">Id</span>
<a id="L300"></a><span class="ln"> 300</span>            ledger.<span class="hljs-title">Forget</span> target.<span class="hljs-title">Id</span>
<a id="L301"></a><span class="ln"> 301</span>            <span class="hljs-title">EchoGuard</span>.attemptIn echo <span class="hljs-title">EchoSink</span>.<span class="hljs-title">ConnectionRelease</span> (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> target.<span class="hljs-title">Release</span>().<span class="hljs-title">WaitAsync</span>(release)))
<a id="L302"></a><span class="ln"> 302</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Task</span>.<span class="hljs-title">WhenAll</span>
<a id="L303"></a><span class="ln"> 303</span>        <span class="hljs-keyword">return</span> dropped <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> target <span class="hljs-symbol">-&gt;</span> target.<span class="hljs-title">Id</span>)
<a id="L304"></a><span class="ln"> 304</span>      }
<a id="L305"></a><span class="ln"> 305</span>  
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-comment">/// `broadcastTo` the daemon&#39;s shared echo ledger.</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-keyword">let</span> broadcast (policy<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutPolicy</span>) (ledger<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutLedger</span>) (release<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) (targets<span class="hljs-symbol">:</span> <span class="hljs-title">FanoutTarget</span>[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string[]<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L308"></a><span class="ln"> 308</span>      broadcastTo <span class="hljs-title">EchoLedger</span>.<span class="hljs-title">Shared</span> policy ledger release targets
<a id="L309"></a><span class="ln"> 309</span>  
</pre></body></html>