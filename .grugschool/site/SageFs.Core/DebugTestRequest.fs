<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/DebugTestRequest.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/DebugTestRequest.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// &quot;Debug this test&quot;, from the editor&#39;s side of the daemon.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// The test runs in the process that loaded the user&#39;s code, so a debugger has to attach to that process. The daemon&#39;s</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// part is small: pick the test, ask the session&#39;s worker to hold it (the worker asks the host that runs it), and tell</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// the editor which process to attach to and what it will and will not be able to stop in. The editor attaches, then</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// asks to continue, which releases the test and waits for it to finish.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Everything here is pure except the two calls to the worker, and those go through the session&#39;s `SessionProxy`, so a</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// fake worker is a function.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">DebugTestRequest</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">HostAgent</span>.<span class="hljs-title">TestDebug</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">// ---- choosing the test ------------------------------------------------------------------------------</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// How the editor names the test it wants to debug.</span>
<a id="L21"></a><span class="ln">  21</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TestSelector</span> <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-comment">/// The test&#39;s id, as the daemon reports it. Exact.</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ById</span> <span class="hljs-keyword">of</span> string
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// A name the person sees: the full name or display name, whole or in part.</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ByName</span> <span class="hljs-keyword">of</span> string
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Resolution</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Resolved</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TestCase</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoMatch</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ambiguous</span> <span class="hljs-keyword">of</span> names<span class="hljs-symbol">:</span> string list
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// Pick one test out of what the session has discovered. An id matches at most one test. A name prefers a whole match</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// over a partial one, and refuses to guess when more than one test fits.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> resolve (discovered<span class="hljs-symbol">:</span> <span class="hljs-title">TestCase</span> array) (selector<span class="hljs-symbol">:</span> <span class="hljs-title">TestSelector</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Resolution</span> <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> one (tests<span class="hljs-symbol">:</span> <span class="hljs-title">TestCase</span> list) <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">match</span> tests <span class="hljs-keyword">with</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-symbol">|</span> [ test ] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Resolution</span>.<span class="hljs-title">Resolved</span> test)
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|</span> many <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Resolution</span>.<span class="hljs-title">Ambiguous</span>(many <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">FullName</span>)))
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-keyword">match</span> selector <span class="hljs-keyword">with</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestSelector</span>.<span class="hljs-title">ById</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L44"></a><span class="ln">  44</span>      discovered
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestId</span>.value t.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id)
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|&gt;</span> one
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Resolution</span>.<span class="hljs-title">NoMatch</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TestSelector</span>.<span class="hljs-title">ByName</span> name <span class="hljs-symbol">-&gt;</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-keyword">let</span> whole <span class="hljs-symbol">=</span> discovered <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">FullName</span> <span class="hljs-symbol">=</span> name <span class="hljs-symbol">||</span> t.<span class="hljs-title">DisplayName</span> <span class="hljs-symbol">=</span> name) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">match</span> one whole <span class="hljs-keyword">with</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> answer <span class="hljs-symbol">-&gt;</span> answer
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>        discovered
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">FullName</span>.<span class="hljs-title">Contains</span> name <span class="hljs-symbol">||</span> t.<span class="hljs-title">DisplayName</span>.<span class="hljs-title">Contains</span> name)
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-symbol">|&gt;</span> one
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Resolution</span>.<span class="hljs-title">NoMatch</span>
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">// ---- what the editor is told ------------------------------------------------------------------------</span>
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// Every status the endpoint can answer with. A closed set, with one function that spells it.</span>
<a id="L63"></a><span class="ln">  63</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DebugStatus</span> <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Held</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StillRunning</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// The host is alive and did not answer: something has stopped it. The ticket is still valid.</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostNotAnswering</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Attached</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoDebuggerWithin</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ReleasedWithoutDebugger</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSuchHold</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostLost</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HoldAlreadyOpen</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostUnavailable</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotDiscovered</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoTestMatched</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AmbiguousTest</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoWorker</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSession</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerFailed</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BadRequest</span>
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DebugStatus</span> <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-keyword">let</span> wire (status<span class="hljs-symbol">:</span> <span class="hljs-title">DebugStatus</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">Held</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;held&quot;</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">StillRunning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;still_running&quot;</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HostNotAnswering</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;host_not_answering&quot;</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">Attached</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;attached&quot;</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoDebuggerWithin</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_debugger_within&quot;</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">ReleasedWithoutDebugger</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;released_without_debugger&quot;</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoSuchHold</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_such_hold&quot;</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HostLost</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;host_lost&quot;</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HoldAlreadyOpen</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hold_already_open&quot;</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HostUnavailable</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;host_unavailable&quot;</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NotDiscovered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;not_discovered&quot;</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoTestMatched</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_test_matched&quot;</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">AmbiguousTest</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ambiguous_test&quot;</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoWorker</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_worker&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_session&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">BadRequest</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;bad_request&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">WorkerFailed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;worker_failed&quot;</span>
<a id="L104"></a><span class="ln"> 104</span>  
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-comment">/// What a finished test run came to, for the editor.</span>
<a id="L106"></a><span class="ln"> 106</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TestOutcome</span> <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Passed</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Failed</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Skipped</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotRun</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoResult</span>
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestOutcome</span> <span class="hljs-symbol">=</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-keyword">let</span> wire (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">TestOutcome</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Passed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;passed&quot;</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;failed&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Skipped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;skipped&quot;</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">NotRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;not_run&quot;</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">NoResult</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_result&quot;</span>
<a id="L122"></a><span class="ln"> 122</span>  
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-comment">/// The outcome, the person-readable detail (the failure message, the skip reason) and the duration in milliseconds.</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-keyword">let</span> describe (result<span class="hljs-symbol">:</span> <span class="hljs-title">TestResult</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TestOutcome</span> <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> float <span class="hljs-symbol">=</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Passed</span> duration <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Passed</span>, <span class="hljs-string">&quot;&quot;</span>, duration.<span class="hljs-title">TotalMilliseconds</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span>(failure, duration) <span class="hljs-symbol">-&gt;</span>
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-keyword">let</span> message <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>          <span class="hljs-keyword">match</span> failure <span class="hljs-keyword">with</span>
<a id="L130"></a><span class="ln"> 130</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">AssertionFailed</span> message <span class="hljs-symbol">-&gt;</span> message
<a id="L131"></a><span class="ln"> 131</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">ExceptionThrown</span>(message, _) <span class="hljs-symbol">-&gt;</span> message
<a id="L132"></a><span class="ln"> 132</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">TimedOut</span> after <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;timed out after %.0f seconds&quot;</span> after.<span class="hljs-title">TotalSeconds</span>
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Failed</span>, message, duration.<span class="hljs-title">TotalMilliseconds</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Skipped</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Skipped</span>, reason, <span class="hljs-number">0.0</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">NotRun</span>, <span class="hljs-string">&quot;&quot;</span>, <span class="hljs-number">0.0</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NoResult</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">NoResult</span>, <span class="hljs-title">NoResultReason</span>.describe reason, <span class="hljs-number">0.0</span>
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>  <span class="hljs-comment">/// What the daemon answers the editor with. Flat on purpose: an editor reads a field or leaves it, and a field that does</span>
<a id="L139"></a><span class="ln"> 139</span>  <span class="hljs-comment">/// not apply to this status is empty or zero. `Message` always says what happened and what to do about it.</span>
<a id="L140"></a><span class="ln"> 140</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DebugWire</span> <span class="hljs-symbol">=</span>
<a id="L141"></a><span class="ln"> 141</span>    { <span class="hljs-title">Status</span><span class="hljs-symbol">:</span> string
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-title">Message</span><span class="hljs-symbol">:</span> string
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-comment">/// The process to attach the debugger to. Zero unless the test is held.</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-title">Pid</span><span class="hljs-symbol">:</span> int
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-comment">/// Hand this back to continue. Empty unless the test is held.</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-title">Ticket</span><span class="hljs-symbol">:</span> string
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-title">TestId</span><span class="hljs-symbol">:</span> string
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-title">TestName</span><span class="hljs-symbol">:</span> string
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-comment">/// &quot;compiled&quot; when breakpoints can bind, &quot;eval&quot; when the test&#39;s code has no debug symbols. Empty unless held.</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-title">Symbols</span><span class="hljs-symbol">:</span> string
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-title">SymbolsNote</span><span class="hljs-symbol">:</span> string
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-comment">/// &quot;open&quot; or &quot;blocked&quot;: whether the operating system lets a debugger attach. Empty unless held.</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-title">Access</span><span class="hljs-symbol">:</span> string
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-title">AccessNote</span><span class="hljs-symbol">:</span> string
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-comment">/// How long the host keeps the test held, in milliseconds. Zero unless held.</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-title">HoldMs</span><span class="hljs-symbol">:</span> int
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-comment">/// How the test ended, once it ran under the debugger.</span>
<a id="L158"></a><span class="ln"> 158</span>      <span class="hljs-title">Outcome</span><span class="hljs-symbol">:</span> string
<a id="L159"></a><span class="ln"> 159</span>      <span class="hljs-title">Detail</span><span class="hljs-symbol">:</span> string
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-title">DurationMs</span><span class="hljs-symbol">:</span> float }
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-comment">/// What a wire field that does not apply to this status holds.</span>
<a id="L163"></a><span class="ln"> 163</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> notApplicable <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> notMeasured <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span>
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> emptyWire (status<span class="hljs-symbol">:</span> <span class="hljs-title">DebugStatus</span>) (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">DebugWire</span> <span class="hljs-symbol">=</span>
<a id="L167"></a><span class="ln"> 167</span>    { <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DebugStatus</span>.wire status
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> message
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> notApplicable
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-title">Ticket</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-title">TestName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-title">Symbols</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-title">SymbolsNote</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-title">Access</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-title">AccessNote</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-title">HoldMs</span> <span class="hljs-symbol">=</span> notApplicable
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-title">Detail</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span> notMeasured }
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-comment">/// How long, in words.</span>
<a id="L183"></a><span class="ln"> 183</span>  <span class="hljs-keyword">let</span> describeSpan (span<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-keyword">match</span> span.<span class="hljs-title">TotalSeconds</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">120.0</span> <span class="hljs-keyword">with</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.0f seconds&quot;</span> span.<span class="hljs-title">TotalSeconds</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.0f minutes&quot;</span> span.<span class="hljs-title">TotalMinutes</span>
<a id="L187"></a><span class="ln"> 187</span>  
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-comment">/// What an answer from the worker, or the reason there was none, comes to.</span>
<a id="L189"></a><span class="ln"> 189</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L190"></a><span class="ln"> 190</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DebugAnswer</span> <span class="hljs-symbol">=</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Begun</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DebugBegin</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Progress</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DebugProgress</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotDiscovered</span>
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoTestMatched</span> <span class="hljs-keyword">of</span> selector<span class="hljs-symbol">:</span> string
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AmbiguousTest</span> <span class="hljs-keyword">of</span> names<span class="hljs-symbol">:</span> string list
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoWorker</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-comment">/// No session could be chosen (none exist, or the choice is ambiguous); `message` says which and what to do.</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSession</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-comment">/// The request did not say what it needs to; `message` says what to add.</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BadRequest</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerFailed</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> symbolsText (support<span class="hljs-symbol">:</span> <span class="hljs-title">SymbolSupport</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">match</span> support <span class="hljs-keyword">with</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SymbolSupport</span>.<span class="hljs-title">CompiledWithSymbols</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;compiled&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SymbolSupport</span>.<span class="hljs-title">DefinedByEval</span> <span class="hljs-symbol">-&gt;</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-string">&quot;eval&quot;</span>,
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-string">&quot;You defined this test by evaluating code in the session. Evaluated code has no debug symbols, so a breakpoint inside it will not bind. Hard reset the session with a rebuild to debug the compiled copy.&quot;</span>
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> accessText (access<span class="hljs-symbol">:</span> <span class="hljs-title">AttachAccess</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-keyword">match</span> access <span class="hljs-keyword">with</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AttachAccess</span>.<span class="hljs-title">Open</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;open&quot;</span>, <span class="hljs-string">&quot;&quot;</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AttachAccess</span>.<span class="hljs-title">Blocked</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;blocked&quot;</span>, reason
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>  <span class="hljs-comment">/// `text` as one finished sentence: whatever full stops it already ends with become one, so a reason that carries its own</span>
<a id="L216"></a><span class="ln"> 216</span>  <span class="hljs-comment">/// does not read &quot;..&quot;.</span>
<a id="L217"></a><span class="ln"> 217</span>  <span class="hljs-keyword">let</span> endSentence (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> text.<span class="hljs-title">TrimEnd</span>().<span class="hljs-title">TrimEnd</span>(&#39;.&#39;) <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.&quot;</span>
<a id="L218"></a><span class="ln"> 218</span>  
<a id="L219"></a><span class="ln"> 219</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> endWire (ended<span class="hljs-symbol">:</span> <span class="hljs-title">DebugEnd</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DebugWire</span> <span class="hljs-symbol">=</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-keyword">match</span> ended <span class="hljs-keyword">with</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">Attached</span> result <span class="hljs-symbol">-&gt;</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-keyword">let</span> outcome, detail, durationMs <span class="hljs-symbol">=</span> <span class="hljs-title">TestOutcome</span>.describe result
<a id="L223"></a><span class="ln"> 223</span>      { emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">Attached</span> <span class="hljs-string">&quot;The test ran under the debugger and finished.&quot;</span> <span class="hljs-keyword">with</span>
<a id="L224"></a><span class="ln"> 224</span>          <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestOutcome</span>.wire outcome
<a id="L225"></a><span class="ln"> 225</span>          <span class="hljs-title">Detail</span> <span class="hljs-symbol">=</span> detail
<a id="L226"></a><span class="ln"> 226</span>          <span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span> durationMs }
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">NoDebuggerWithin</span> bound <span class="hljs-symbol">-&gt;</span>
<a id="L228"></a><span class="ln"> 228</span>      emptyWire
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoDebuggerWithin</span>
<a id="L230"></a><span class="ln"> 230</span>        (sprintf <span class="hljs-string">&quot;No debugger released the test within %s, so it did not run. Start debugging again.&quot;</span> (describeSpan bound))
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">ReleasedWithoutDebugger</span> <span class="hljs-symbol">-&gt;</span>
<a id="L232"></a><span class="ln"> 232</span>      emptyWire
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">ReleasedWithoutDebugger</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-string">&quot;The test was released but no debugger was attached to the test host, so it did not run. Check the debug console for why the attach failed, then start debugging again.&quot;</span>
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">NoSuchHold</span> <span class="hljs-symbol">-&gt;</span>
<a id="L236"></a><span class="ln"> 236</span>      emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoSuchHold</span> <span class="hljs-string">&quot;The test host holds no test under that ticket. It restarted, or the hold ran out. Start debugging again.&quot;</span>
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">HostLost</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>      emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HostLost</span> (sprintf <span class="hljs-string">&quot;The test host ended while it held the test: %s Start debugging again once the session is Ready.&quot;</span> (endSentence reason))
<a id="L239"></a><span class="ln"> 239</span>  
<a id="L240"></a><span class="ln"> 240</span>  <span class="hljs-comment">/// The wire form of an answer, and the HTTP status to send it with.</span>
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-keyword">let</span> toWire (answer<span class="hljs-symbol">:</span> <span class="hljs-title">DebugAnswer</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> <span class="hljs-title">DebugWire</span> <span class="hljs-symbol">=</span>
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-keyword">match</span> answer <span class="hljs-keyword">with</span>
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Held</span> target) <span class="hljs-symbol">-&gt;</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-keyword">let</span> symbols, symbolsNote <span class="hljs-symbol">=</span> symbolsText target.<span class="hljs-title">Symbols</span>
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-keyword">let</span> access, accessNote <span class="hljs-symbol">=</span> accessText target.<span class="hljs-title">Access</span>
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-number">200</span>,
<a id="L247"></a><span class="ln"> 247</span>      { emptyWire
<a id="L248"></a><span class="ln"> 248</span>          <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">Held</span>
<a id="L249"></a><span class="ln"> 249</span>          (sprintf <span class="hljs-string">&quot;Attach a .NET debugger to process %d, then continue to release the test.&quot;</span> target.<span class="hljs-title">Pid</span>) <span class="hljs-keyword">with</span>
<a id="L250"></a><span class="ln"> 250</span>          <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> target.<span class="hljs-title">Pid</span>
<a id="L251"></a><span class="ln"> 251</span>          <span class="hljs-title">Ticket</span> <span class="hljs-symbol">=</span> (<span class="hljs-keyword">let</span> (<span class="hljs-title">DebugTicket</span> ticket) <span class="hljs-symbol">=</span> target.<span class="hljs-title">Ticket</span> <span class="hljs-keyword">in</span> ticket)
<a id="L252"></a><span class="ln"> 252</span>          <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span>.value target.<span class="hljs-title">TestId</span>
<a id="L253"></a><span class="ln"> 253</span>          <span class="hljs-title">TestName</span> <span class="hljs-symbol">=</span> target.<span class="hljs-title">TestName</span>
<a id="L254"></a><span class="ln"> 254</span>          <span class="hljs-title">Symbols</span> <span class="hljs-symbol">=</span> symbols
<a id="L255"></a><span class="ln"> 255</span>          <span class="hljs-title">SymbolsNote</span> <span class="hljs-symbol">=</span> symbolsNote
<a id="L256"></a><span class="ln"> 256</span>          <span class="hljs-title">Access</span> <span class="hljs-symbol">=</span> access
<a id="L257"></a><span class="ln"> 257</span>          <span class="hljs-title">AccessNote</span> <span class="hljs-symbol">=</span> accessNote
<a id="L258"></a><span class="ln"> 258</span>          <span class="hljs-title">HoldMs</span> <span class="hljs-symbol">=</span> int target.<span class="hljs-title">HoldFor</span>.<span class="hljs-title">TotalMilliseconds</span> }
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Unsupported</span>(<span class="hljs-title">UnsupportedReason</span>.<span class="hljs-title">HoldAlreadyOpen</span>(<span class="hljs-title">DebugTicket</span> ticket))) <span class="hljs-symbol">-&gt;</span>
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-number">409</span>,
<a id="L261"></a><span class="ln"> 261</span>      emptyWire
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HoldAlreadyOpen</span>
<a id="L263"></a><span class="ln"> 263</span>        (sprintf <span class="hljs-string">&quot;Another test is already held for a debugger (ticket %s). The host holds one at a time, so finish that one or wait for it to time out.&quot;</span> ticket)
<a id="L264"></a><span class="ln"> 264</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Unsupported</span>(<span class="hljs-title">UnsupportedReason</span>.<span class="hljs-title">HostUnavailable</span> reason)) <span class="hljs-symbol">-&gt;</span>
<a id="L265"></a><span class="ln"> 265</span>      <span class="hljs-number">503</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HostUnavailable</span> (sprintf <span class="hljs-string">&quot;The session&#39;s test host is not available: %s&quot;</span> reason)
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Progress</span> <span class="hljs-title">DebugProgress</span>.<span class="hljs-title">StillRunning</span> <span class="hljs-symbol">-&gt;</span>
<a id="L267"></a><span class="ln"> 267</span>      <span class="hljs-number">200</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">StillRunning</span> <span class="hljs-string">&quot;The test is still running under the debugger.&quot;</span>
<a id="L268"></a><span class="ln"> 268</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Progress</span>(<span class="hljs-title">DebugProgress</span>.<span class="hljs-title">HostSilent</span> silence) <span class="hljs-symbol">-&gt;</span>
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-comment">// 504: the daemon asked the host and the host did not answer in time. The hold is intact, so this is not a dead end.</span>
<a id="L270"></a><span class="ln"> 270</span>      <span class="hljs-number">504</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">HostNotAnswering</span> (<span class="hljs-title">SilentHost</span>.describe silence)
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Progress</span>(<span class="hljs-title">DebugProgress</span>.<span class="hljs-title">Ended</span> ended) <span class="hljs-symbol">-&gt;</span>
<a id="L272"></a><span class="ln"> 272</span>      <span class="hljs-keyword">let</span> wire <span class="hljs-symbol">=</span> endWire ended
<a id="L273"></a><span class="ln"> 273</span>      <span class="hljs-keyword">let</span> code <span class="hljs-symbol">=</span>
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-keyword">match</span> ended <span class="hljs-keyword">with</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">Attached</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">200</span>
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">NoDebuggerWithin</span> _
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">ReleasedWithoutDebugger</span>
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">NoSuchHold</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">409</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">HostLost</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">503</span>
<a id="L280"></a><span class="ln"> 280</span>      code, wire
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NotDiscovered</span> <span class="hljs-symbol">-&gt;</span>
<a id="L282"></a><span class="ln"> 282</span>      <span class="hljs-number">409</span>,
<a id="L283"></a><span class="ln"> 283</span>      emptyWire
<a id="L284"></a><span class="ln"> 284</span>        <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NotDiscovered</span>
<a id="L285"></a><span class="ln"> 285</span>        <span class="hljs-string">&quot;No tests have been discovered in this session yet. Enable live testing and wait for discovery to finish.&quot;</span>
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoTestMatched</span> selector <span class="hljs-symbol">-&gt;</span>
<a id="L287"></a><span class="ln"> 287</span>      <span class="hljs-number">404</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoTestMatched</span> (sprintf <span class="hljs-string">&quot;No discovered test matches &#39;%s&#39;.&quot;</span> selector)
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">AmbiguousTest</span> names <span class="hljs-symbol">-&gt;</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-keyword">let</span> shown <span class="hljs-symbol">=</span> names <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">5</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L290"></a><span class="ln"> 290</span>      <span class="hljs-number">409</span>,
<a id="L291"></a><span class="ln"> 291</span>      emptyWire
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">AmbiguousTest</span>
<a id="L293"></a><span class="ln"> 293</span>        (sprintf <span class="hljs-string">&quot;%d tests match. Pass the test id to pick one. Matches: %s&quot;</span> names.<span class="hljs-title">Length</span> shown)
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoWorker</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-number">404</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoWorker</span> (sprintf <span class="hljs-string">&quot;Session %s has no running worker, so there is no test host to debug in.&quot;</span> sessionId)
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoSession</span> message <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">404</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">NoSession</span> message
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">BadRequest</span> message <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">400</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">BadRequest</span> message
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-number">502</span>, emptyWire <span class="hljs-title">DebugStatus</span>.<span class="hljs-title">WorkerFailed</span> (sprintf <span class="hljs-string">&quot;The worker could not be reached: %s&quot;</span> message)
<a id="L300"></a><span class="ln"> 300</span>  
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-comment">// ---- what the answer says about the host&#39;s voice ----------------------------------------------------</span>
<a id="L302"></a><span class="ln"> 302</span>  
<a id="L303"></a><span class="ln"> 303</span>  <span class="hljs-comment">/// What the daemon does with its note of a silent host once a request is answered.</span>
<a id="L304"></a><span class="ln"> 304</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostVoice</span> <span class="hljs-symbol">=</span>
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-comment">/// The host did not answer: note it against the session.</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoteSilent</span> <span class="hljs-keyword">of</span> <span class="hljs-title">HostSilence</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-comment">/// The host answered, so whatever was noted is out of date.</span>
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ClearNote</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-comment">/// The answer says nothing about the host (the worker or the session failed, the request was malformed).</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">KeepNote</span>
<a id="L312"></a><span class="ln"> 312</span>  
<a id="L313"></a><span class="ln"> 313</span>  <span class="hljs-keyword">let</span> hostVoiceOf (answer<span class="hljs-symbol">:</span> <span class="hljs-title">DebugAnswer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HostVoice</span> <span class="hljs-symbol">=</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-keyword">match</span> answer <span class="hljs-keyword">with</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Progress</span>(<span class="hljs-title">DebugProgress</span>.<span class="hljs-title">HostSilent</span> silence) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostVoice</span>.<span class="hljs-title">NoteSilent</span> silence
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Progress</span>(<span class="hljs-title">DebugProgress</span>.<span class="hljs-title">StillRunning</span> <span class="hljs-symbol">|</span> <span class="hljs-title">DebugProgress</span>.<span class="hljs-title">Ended</span> _)
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Held</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostVoice</span>.<span class="hljs-title">ClearNote</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-comment">// A begin the host refused answered, so it spoke; one it could not be asked (HostUnavailable) did not.</span>
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Unsupported</span>(<span class="hljs-title">UnsupportedReason</span>.<span class="hljs-title">HoldAlreadyOpen</span> _)) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostVoice</span>.<span class="hljs-title">ClearNote</span>
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Unsupported</span>(<span class="hljs-title">UnsupportedReason</span>.<span class="hljs-title">HostUnavailable</span> _))
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NotDiscovered</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoTestMatched</span> _
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">AmbiguousTest</span> _
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoWorker</span> _
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoSession</span> _
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">BadRequest</span> _
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostVoice</span>.<span class="hljs-title">KeepNote</span>
<a id="L328"></a><span class="ln"> 328</span>  
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-comment">// ---- recording the verdict --------------------------------------------------------------------------</span>
<a id="L330"></a><span class="ln"> 330</span>  
<a id="L331"></a><span class="ln"> 331</span>  <span class="hljs-comment">/// Where the test&#39;s code came from, as its row names it: a PDB means a build made it, an eval means no build has seen it.</span>
<a id="L332"></a><span class="ln"> 332</span>  <span class="hljs-keyword">let</span> basisOf (symbols<span class="hljs-symbol">:</span> <span class="hljs-title">SymbolSupport</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ResultProvenance</span> <span class="hljs-symbol">=</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-keyword">match</span> symbols <span class="hljs-keyword">with</span>
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SymbolSupport</span>.<span class="hljs-title">CompiledWithSymbols</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResultProvenance</span>.<span class="hljs-title">Compiled</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SymbolSupport</span>.<span class="hljs-title">DefinedByEval</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResultProvenance</span>.<span class="hljs-title">Evaluated</span>
<a id="L336"></a><span class="ln"> 336</span>  
<a id="L337"></a><span class="ln"> 337</span>  <span class="hljs-comment">/// What a finished hold puts on the test&#39;s row. Only a test that ran under the debugger has a verdict: a hold nobody</span>
<a id="L338"></a><span class="ln"> 338</span>  <span class="hljs-comment">/// released, one released without a debugger, one the host does not know and a host that ended each leave the row as it was.</span>
<a id="L339"></a><span class="ln"> 339</span>  <span class="hljs-keyword">let</span> recordOf (session<span class="hljs-symbol">:</span> string) (ticket<span class="hljs-symbol">:</span> string) (target<span class="hljs-symbol">:</span> <span class="hljs-title">DebugTarget</span>) (ended<span class="hljs-symbol">:</span> <span class="hljs-title">DebugEnd</span>) (at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DebugRunRecord</span> option <span class="hljs-symbol">=</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-keyword">match</span> ended <span class="hljs-keyword">with</span>
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">Attached</span> result <span class="hljs-symbol">-&gt;</span>
<a id="L342"></a><span class="ln"> 342</span>      <span class="hljs-title">DebugRunRecord</span>.create session ticket target.<span class="hljs-title">TestId</span> target.<span class="hljs-title">TestName</span> result (basisOf target.<span class="hljs-title">Symbols</span>) at
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">NoDebuggerWithin</span> _
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">ReleasedWithoutDebugger</span>
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">NoSuchHold</span>
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DebugEnd</span>.<span class="hljs-title">HostLost</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L347"></a><span class="ln"> 347</span>  
<a id="L348"></a><span class="ln"> 348</span>  <span class="hljs-comment">/// What the daemon keeps between &quot;hold this test&quot; and the end of the hold: which test each ticket holds, because the host&#39;s</span>
<a id="L349"></a><span class="ln"> 349</span>  <span class="hljs-comment">/// verdict names none. Keyed by session and ticket (two hosts can issue the same ticket text). Newest first, bounded like</span>
<a id="L350"></a><span class="ln"> 350</span>  <span class="hljs-comment">/// the ticket log that records the verdicts, so nothing accumulates.</span>
<a id="L351"></a><span class="ln"> 351</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HeldTable</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">HeldTable</span> <span class="hljs-keyword">of</span> ((string <span class="hljs-symbol">*</span> string) <span class="hljs-symbol">*</span> <span class="hljs-title">DebugTarget</span>) list
<a id="L352"></a><span class="ln"> 352</span>  
<a id="L353"></a><span class="ln"> 353</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">HeldTable</span> <span class="hljs-symbol">=</span>
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> <span class="hljs-title">HeldTable</span> []
<a id="L355"></a><span class="ln"> 355</span>  
<a id="L356"></a><span class="ln"> 356</span>    <span class="hljs-keyword">let</span> ticketText (target<span class="hljs-symbol">:</span> <span class="hljs-title">DebugTarget</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-keyword">let</span> (<span class="hljs-title">DebugTicket</span> ticket) <span class="hljs-symbol">=</span> target.<span class="hljs-title">Ticket</span>
<a id="L358"></a><span class="ln"> 358</span>      ticket
<a id="L359"></a><span class="ln"> 359</span>  
<a id="L360"></a><span class="ln"> 360</span>    <span class="hljs-comment">/// The hold the host just granted for `session`.</span>
<a id="L361"></a><span class="ln"> 361</span>    <span class="hljs-keyword">let</span> add (session<span class="hljs-symbol">:</span> string) (target<span class="hljs-symbol">:</span> <span class="hljs-title">DebugTarget</span>) (<span class="hljs-title">HeldTable</span> entries) <span class="hljs-symbol">:</span> <span class="hljs-title">HeldTable</span> <span class="hljs-symbol">=</span>
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-title">HeldTable</span> (((session, ticketText target), target) <span class="hljs-symbol">::</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-title">DebugTicketLog</span>.capacity)
<a id="L363"></a><span class="ln"> 363</span>  
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-comment">/// The target of this session&#39;s ticket, and the table without it: a ticket answers once.</span>
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-keyword">let</span> take (session<span class="hljs-symbol">:</span> string) (ticket<span class="hljs-symbol">:</span> string) (<span class="hljs-title">HeldTable</span> entries) <span class="hljs-symbol">:</span> <span class="hljs-title">DebugTarget</span> option <span class="hljs-symbol">*</span> <span class="hljs-title">HeldTable</span> <span class="hljs-symbol">=</span>
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-keyword">match</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (key, _) <span class="hljs-symbol">-&gt;</span> key <span class="hljs-symbol">=</span> (session, ticket)) <span class="hljs-keyword">with</span>
<a id="L367"></a><span class="ln"> 367</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (_, target) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> target, <span class="hljs-title">HeldTable</span> (entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (key, _) <span class="hljs-symbol">-&gt;</span> key <span class="hljs-symbol">&lt;&gt;</span> (session, ticket)))
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>, <span class="hljs-title">HeldTable</span> entries
<a id="L369"></a><span class="ln"> 369</span>  
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-keyword">let</span> count (<span class="hljs-title">HeldTable</span> entries) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> entries.<span class="hljs-title">Length</span>
<a id="L371"></a><span class="ln"> 371</span>  
<a id="L372"></a><span class="ln"> 372</span>  <span class="hljs-comment">/// What the daemon does with the host&#39;s answer to a continue: the verdict to record (if the hold ended with one, for a hold</span>
<a id="L373"></a><span class="ln"> 373</span>  <span class="hljs-comment">/// this daemon granted) and the table with that hold taken out.</span>
<a id="L374"></a><span class="ln"> 374</span>  <span class="hljs-keyword">let</span> verdictFor (table<span class="hljs-symbol">:</span> <span class="hljs-title">HeldTable</span>) (session<span class="hljs-symbol">:</span> string) (ticket<span class="hljs-symbol">:</span> string) (ended<span class="hljs-symbol">:</span> <span class="hljs-title">DebugEnd</span>) (at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HeldTable</span> <span class="hljs-symbol">*</span> <span class="hljs-title">DebugRunRecord</span> option <span class="hljs-symbol">=</span>
<a id="L375"></a><span class="ln"> 375</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">HeldTable</span>.take session ticket table <span class="hljs-keyword">with</span>
<a id="L376"></a><span class="ln"> 376</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> target, rest <span class="hljs-symbol">-&gt;</span> rest, recordOf session ticket target ended at
<a id="L377"></a><span class="ln"> 377</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, rest <span class="hljs-symbol">-&gt;</span> rest, <span class="hljs-title">None</span>
<a id="L378"></a><span class="ln"> 378</span>  
<a id="L379"></a><span class="ln"> 379</span>  <span class="hljs-comment">// ---- asking the worker ------------------------------------------------------------------------------</span>
<a id="L380"></a><span class="ln"> 380</span>  
<a id="L381"></a><span class="ln"> 381</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> newReplyId () <span class="hljs-symbol">=</span> <span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-number">8</span>)
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>  <span class="hljs-comment">/// Send one message to the session&#39;s worker and read the JSON payload of its `DebugTestAnswer`.</span>
<a id="L384"></a><span class="ln"> 384</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> askWorker
<a id="L385"></a><span class="ln"> 385</span>    (ops<span class="hljs-symbol">:</span> <span class="hljs-title">SessionManagementOps</span>)
<a id="L386"></a><span class="ln"> 386</span>    (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>)
<a id="L387"></a><span class="ln"> 387</span>    (message<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerMessage</span>)
<a id="L388"></a><span class="ln"> 388</span>    (within<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> option)
<a id="L389"></a><span class="ln"> 389</span>    (read<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DebugAnswer</span>)
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugAnswer</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L391"></a><span class="ln"> 391</span>    task {
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">SessionId</span>.value sessionId
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> ops.<span class="hljs-title">GetProxy</span> sessionId <span class="hljs-keyword">with</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">NoWorker</span> sid
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> proxy <span class="hljs-symbol">-&gt;</span>
<a id="L396"></a><span class="ln"> 396</span>        <span class="hljs-comment">// A worker that never answers is a defect, not a wait: with a ceiling, the call ends at it with a named answer.</span>
<a id="L397"></a><span class="ln"> 397</span>        <span class="hljs-keyword">let</span> call <span class="hljs-symbol">=</span>
<a id="L398"></a><span class="ln"> 398</span>          <span class="hljs-keyword">match</span> within <span class="hljs-keyword">with</span>
<a id="L399"></a><span class="ln"> 399</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> proxy message
<a id="L400"></a><span class="ln"> 400</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ceiling <span class="hljs-symbol">-&gt;</span>
<a id="L401"></a><span class="ln"> 401</span>            async {
<a id="L402"></a><span class="ln"> 402</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> started <span class="hljs-symbol">=</span> <span class="hljs-title">Async</span>.<span class="hljs-title">StartChild</span>(proxy message, int ceiling.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L403"></a><span class="ln"> 403</span>              <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> started
<a id="L404"></a><span class="ln"> 404</span>            }
<a id="L405"></a><span class="ln"> 405</span>        <span class="hljs-keyword">try</span>
<a id="L406"></a><span class="ln"> 406</span>          <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> call <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">StartAsTask</span> <span class="hljs-keyword">with</span>
<a id="L407"></a><span class="ln"> 407</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">DebugTestAnswer</span>(_, payload) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> read payload
<a id="L408"></a><span class="ln"> 408</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">WorkerError</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span>(<span class="hljs-title">SageFsError</span>.describe error)
<a id="L409"></a><span class="ln"> 409</span>          <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span>(sprintf <span class="hljs-string">&quot;unexpected reply %A&quot;</span> other)
<a id="L410"></a><span class="ln"> 410</span>        <span class="hljs-keyword">with</span>
<a id="L411"></a><span class="ln"> 411</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">TimeoutException</span> <span class="hljs-symbol">-&gt;</span>
<a id="L412"></a><span class="ln"> 412</span>          <span class="hljs-keyword">return</span>
<a id="L413"></a><span class="ln"> 413</span>            <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span>(
<a id="L414"></a><span class="ln"> 414</span>              sprintf <span class="hljs-string">&quot;the worker did not answer in %s. A silent test host is bounded inside the worker and answers on its own, so it is the worker that is stuck: check the session&#39;s status, and hard reset it if it stays silent&quot;</span> (describeSpan within.<span class="hljs-title">Value</span>)
<a id="L415"></a><span class="ln"> 415</span>            )
<a id="L416"></a><span class="ln"> 416</span>        <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L417"></a><span class="ln"> 417</span>          <span class="hljs-comment">// The whole chain, not `ex.Message`: a wrapped HTTP failure&#39;s own message is &quot;An error occurred while sending the request&quot;,</span>
<a id="L418"></a><span class="ln"> 418</span>          <span class="hljs-comment">// and the cause (reset by the peer, response ended early) is what says why.</span>
<a id="L419"></a><span class="ln"> 419</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span> (<span class="hljs-title">ExceptionChain</span>.describe ex)
<a id="L420"></a><span class="ln"> 420</span>    }
<a id="L421"></a><span class="ln"> 421</span>  
<a id="L422"></a><span class="ln"> 422</span>  <span class="hljs-comment">/// Ask the session&#39;s worker to hold `test` for a debugger.</span>
<a id="L423"></a><span class="ln"> 423</span>  <span class="hljs-keyword">let</span> beginDebug (ops<span class="hljs-symbol">:</span> <span class="hljs-title">SessionManagementOps</span>) (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>) (test<span class="hljs-symbol">:</span> <span class="hljs-title">TestCase</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugAnswer</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L424"></a><span class="ln"> 424</span>    askWorker ops sessionId (<span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DebugTestBegin</span>(test, newReplyId ())) <span class="hljs-title">None</span> (<span class="hljs-keyword">fun</span> payload <span class="hljs-symbol">-&gt;</span>
<a id="L425"></a><span class="ln"> 425</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Serialization</span>.tryDeserialize<span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugBegin</span><span class="hljs-symbol">&gt;</span> payload <span class="hljs-keyword">with</span>
<a id="L426"></a><span class="ln"> 426</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> answer <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Begun</span> answer
<a id="L427"></a><span class="ln"> 427</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span>(<span class="hljs-title">SageFsError</span>.describe error))
<a id="L428"></a><span class="ln"> 428</span>  
<a id="L429"></a><span class="ln"> 429</span>  <span class="hljs-comment">/// Release the held test (the editor&#39;s debugger is attached) and wait for it to finish, up to `park`. The worker bounds its own</span>
<a id="L430"></a><span class="ln"> 430</span>  <span class="hljs-comment">/// wait on the host (`park` and a grace), and the daemon&#39;s wait on the worker ends one grace after that.</span>
<a id="L431"></a><span class="ln"> 431</span>  <span class="hljs-keyword">let</span> continueDebug (ops<span class="hljs-symbol">:</span> <span class="hljs-title">SessionManagementOps</span>) (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>) (ticket<span class="hljs-symbol">:</span> string) (park<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugAnswer</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L432"></a><span class="ln"> 432</span>    <span class="hljs-keyword">let</span> ceiling <span class="hljs-symbol">=</span> <span class="hljs-title">SilentHost</span>.<span class="hljs-title">Wait</span>.relayCeilingFor park <span class="hljs-title">Timeouts</span>.debugHostAnswerGrace
<a id="L433"></a><span class="ln"> 433</span>    askWorker ops sessionId (<span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DebugTestContinue</span>(ticket, park, newReplyId ())) (<span class="hljs-title">Some</span> ceiling) (<span class="hljs-keyword">fun</span> payload <span class="hljs-symbol">-&gt;</span>
<a id="L434"></a><span class="ln"> 434</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Serialization</span>.tryDeserialize<span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugProgress</span><span class="hljs-symbol">&gt;</span> payload <span class="hljs-keyword">with</span>
<a id="L435"></a><span class="ln"> 435</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> progress <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">Progress</span> progress
<a id="L436"></a><span class="ln"> 436</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DebugAnswer</span>.<span class="hljs-title">WorkerFailed</span>(<span class="hljs-title">SageFsError</span>.describe error))
<a id="L437"></a><span class="ln"> 437</span>  
</pre></body></html>