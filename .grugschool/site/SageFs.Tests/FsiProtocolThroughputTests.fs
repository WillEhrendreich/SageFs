<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/FsiProtocolThroughputTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/FsiProtocolThroughputTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">FsiProtocolThroughputTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// How fast the FSI host protocol&#39;s codec reads and writes the reply that grows late in a live-testing session.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Measured in production: an `AgentAfterEvalResult` grows to about 276 KB (every discovered test, every redirected</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// method), and the worker spent 262 to 331 ms (up to 1.5 s) decoding one, about 1 ms per KB. The codec reasoned</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// about the type AGAIN for every value (reflection per record, per union case, per list), which is where that time</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// went. The floors below hold the codec to a plan worked out once per type.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">///</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// Each figure is the best of several runs after a warm-up, so one slow run on a loaded machine (the gate runs its</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// tiers in parallel at a load of 16 to 40) cannot fail it. The floors sit well under what an idle machine reaches</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// and far over what the per-value reflection reaches.</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">HostAgent</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">EntryProbes</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">HotReloadCore</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// Discovered tests in the reply: the bulk of its bytes.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> discoveredTests <span class="hljs-symbol">=</span> <span class="hljs-number">600</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// Redirected methods, and the probes, lists and names that go with them.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> redirectedMethods <span class="hljs-symbol">=</span> <span class="hljs-number">130</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> affectedTests <span class="hljs-symbol">=</span> <span class="hljs-number">50</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// Timed runs; the fastest counts (`PerfBudget.minMs` also warms the code up first, so the plans and the JIT are ready).</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> timedRuns <span class="hljs-symbol">=</span> <span class="hljs-number">7</span>
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// The size of the reply the production samples describe, in bytes: any measured reply must be in this band, so the</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// floors are about a reply of that size and not about a toy.</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> smallestRealisticReply <span class="hljs-symbol">=</span> <span class="hljs-number">200000</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> largestRealisticReply <span class="hljs-symbol">=</span> <span class="hljs-number">330000</span>
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// Floors, in megabytes of JSON per second. Each is about the geometric mean of what the per-value reflection reaches</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// (decode 0.8 to 1.1, encode 0.8 to 1.7) and what the plan codec reaches idle (decode about 64, encode about 270),</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// so a loaded machine still clears them with a wide margin and the old codec cannot.</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> decodeFloorMBps <span class="hljs-symbol">=</span> <span class="hljs-number">8.0</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> encodeFloorMBps <span class="hljs-symbol">=</span> <span class="hljs-number">18.0</span>
<a id="L43"></a><span class="ln">  43</span>  
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> bytesPerMegabyte <span class="hljs-symbol">=</span> <span class="hljs-number">1048576.0</span>
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> millisecondsPerSecond <span class="hljs-symbol">=</span> <span class="hljs-number">1000.0</span>
<a id="L47"></a><span class="ln">  47</span>  
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> mkTest (index<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">TestCase</span> <span class="hljs-symbol">=</span>
<a id="L49"></a><span class="ln">  49</span>    { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span>(sprintf <span class="hljs-string">&quot;%016x&quot;</span> (index <span class="hljs-symbol">*</span> <span class="hljs-number">7919</span>))
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-title">FullName</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;SageFs.Tests.Module%d.Group%d/nested list %d/case number %d does the thing&quot;</span> (index <span class="hljs-symbol">/</span> <span class="hljs-number">50</span>) (index <span class="hljs-symbol">/</span> <span class="hljs-number">10</span>) (index <span class="hljs-symbol">%</span> <span class="hljs-number">7</span>) index
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-title">DisplayName</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;case number %d does the thing&quot;</span> index
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">NamePath</span> <span class="hljs-symbol">=</span> []
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-title">Origin</span> <span class="hljs-symbol">=</span>
<a id="L54"></a><span class="ln">  54</span>        (<span class="hljs-keyword">match</span> index <span class="hljs-symbol">%</span> <span class="hljs-number">5</span> <span class="hljs-keyword">with</span>
<a id="L55"></a><span class="ln">  55</span>         <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOrigin</span>.<span class="hljs-title">ReflectionOnly</span>
<a id="L56"></a><span class="ln">  56</span>         <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOrigin</span>.<span class="hljs-title">SourceMapped</span>(sprintf <span class="hljs-string">&quot;~/Work/SageFs/SageFs.Tests/Module%d.fs&quot;</span> (index <span class="hljs-symbol">/</span> <span class="hljs-number">50</span>), <span class="hljs-number">10</span> <span class="hljs-symbol">+</span> index))
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-title">Labels</span> <span class="hljs-symbol">=</span>
<a id="L58"></a><span class="ln">  58</span>        (<span class="hljs-keyword">match</span> index <span class="hljs-symbol">%</span> <span class="hljs-number">3</span> <span class="hljs-keyword">with</span>
<a id="L59"></a><span class="ln">  59</span>         <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L60"></a><span class="ln">  60</span>         <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;unit&quot;</span> ]
<a id="L61"></a><span class="ln">  61</span>         <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;property&quot;</span>; <span class="hljs-string">&quot;slow&quot;</span> ])
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-title">Framework</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-title">Category</span> <span class="hljs-symbol">=</span>
<a id="L64"></a><span class="ln">  64</span>        (<span class="hljs-keyword">match</span> index <span class="hljs-symbol">%</span> <span class="hljs-number">4</span> <span class="hljs-keyword">with</span>
<a id="L65"></a><span class="ln">  65</span>         <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span>
<a id="L66"></a><span class="ln">  66</span>         <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Integration</span>
<a id="L67"></a><span class="ln">  67</span>         <span class="hljs-symbol">|</span> <span class="hljs-number">2</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Property</span>
<a id="L68"></a><span class="ln">  68</span>         <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Custom</span> <span class="hljs-string">&quot;wire&quot;</span>) }
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> methodName (index<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;SageFs.Core.Module%d.function%d&quot;</span> (index <span class="hljs-symbol">/</span> <span class="hljs-number">20</span>) index
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">/// What a long live-testing session sends after one save: every discovered test, and the whole detour report.</span>
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> lateSessionReply () <span class="hljs-symbol">:</span> <span class="hljs-title">Response</span> <span class="hljs-symbol">=</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">let</span> report<span class="hljs-symbol">:</span> <span class="hljs-title">AfterEvalReport</span> <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>      { <span class="hljs-title">UpdatedMethods</span> <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. redirectedMethods <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> methodName index ]
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-title">DetourReport</span> <span class="hljs-symbol">=</span>
<a id="L77"></a><span class="ln">  77</span>          { <span class="hljs-title">Redirected</span> <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. redirectedMethods <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> methodName index ]
<a id="L78"></a><span class="ln">  78</span>            <span class="hljs-title">ReachedRunningProcess</span> <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. redirectedMethods <span class="hljs-symbol">/</span> <span class="hljs-number">2</span> <span class="hljs-symbol">-&gt;</span> methodName index ]
<a id="L79"></a><span class="ln">  79</span>            <span class="hljs-title">Ineffective</span> <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;SageFs.X.ineffective&quot;</span> ]
<a id="L80"></a><span class="ln">  80</span>            <span class="hljs-title">RedirectedFromCompiled</span> <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. redirectedMethods <span class="hljs-symbol">/</span> <span class="hljs-number">3</span> <span class="hljs-symbol">-&gt;</span> methodName index ]
<a id="L81"></a><span class="ln">  81</span>            <span class="hljs-title">CompiledCandidates</span> <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. redirectedMethods <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> methodName index ]
<a id="L82"></a><span class="ln">  82</span>            <span class="hljs-title">Probes</span> <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. redirectedMethods <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> int64 (<span class="hljs-number">1000</span> <span class="hljs-symbol">+</span> index); <span class="hljs-title">Declaration</span> <span class="hljs-symbol">=</span> methodName index } ]
<a id="L83"></a><span class="ln">  83</span>            <span class="hljs-title">Bindings</span> <span class="hljs-symbol">=</span> [ <span class="hljs-title">BindingOutcome</span>.<span class="hljs-title">BothLegsRedirected</span> <span class="hljs-string">&quot;a.b&quot;</span>; <span class="hljs-title">BindingOutcome</span>.<span class="hljs-title">Torn</span>(<span class="hljs-string">&quot;c.d&quot;</span>, <span class="hljs-string">&quot;reason text&quot;</span>) ]
<a id="L84"></a><span class="ln">  84</span>            <span class="hljs-title">Declined</span> <span class="hljs-symbol">=</span> [ { <span class="hljs-title">Binding</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;x.y&quot;</span>; <span class="hljs-title">Orphan</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OrphanedLeg</span>.<span class="hljs-title">GetterWithoutSetter</span> } ]
<a id="L85"></a><span class="ln">  85</span>            <span class="hljs-title">Failures</span> <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;one failure&quot;</span> ]
<a id="L86"></a><span class="ln">  86</span>            <span class="hljs-title">Refusals</span> <span class="hljs-symbol">=</span> [ <span class="hljs-title">DetourRefusal</span>.<span class="hljs-title">ClosureShapeChanged</span>(<span class="hljs-string">&quot;decl&quot;</span>, <span class="hljs-string">&quot;detail&quot;</span>) ] }
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-title">LiveTest</span> <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>          { <span class="hljs-title">DetectedProviders</span> <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>              [ <span class="hljs-title">ProviderDescription</span>.<span class="hljs-title">AttributeBased</span>
<a id="L90"></a><span class="ln">  90</span>                  { <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span>
<a id="L91"></a><span class="ln">  91</span>                    <span class="hljs-title">TestAttributes</span> <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;Tests&quot;</span>; <span class="hljs-string">&quot;Test&quot;</span> ]
<a id="L92"></a><span class="ln">  92</span>                    <span class="hljs-title">AssemblyMarker</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Expecto&quot;</span> } ]
<a id="L93"></a><span class="ln">  93</span>            <span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. discoveredTests <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> mkTest index <span class="hljs-symbol">|</span>]
<a id="L94"></a><span class="ln">  94</span>            <span class="hljs-title">AffectedTestIds</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> <span class="hljs-keyword">for</span> index <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. affectedTests <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span>(sprintf <span class="hljs-string">&quot;%016x&quot;</span> (index <span class="hljs-symbol">*</span> <span class="hljs-number">7919</span>)) <span class="hljs-symbol">|</span>]
<a id="L95"></a><span class="ln">  95</span>            <span class="hljs-title">ChangedSymbolNames</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;a&quot;</span>; <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-symbol">|</span>] }
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-title">AssemblyLoadErrors</span> <span class="hljs-symbol">=</span> [ <span class="hljs-title">AssemblyLoadError</span>.<span class="hljs-title">FileNotFound</span>(<span class="hljs-string">&quot;/x/y.dll&quot;</span>, <span class="hljs-string">&quot;missing&quot;</span>) ] }
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-title">AgentAfterEvalResult</span>(<span class="hljs-number">1L</span>, report)
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// The fastest of `timedRuns` runs of `work`, in seconds. A loaded machine only ever adds time to a run, so the fastest</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// is the closest to what the codec itself costs (see `PerfBudget.minMs`).</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fastestSeconds (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> float <span class="hljs-symbol">=</span> <span class="hljs-title">PerfBudget</span>.minMs timedRuns work <span class="hljs-symbol">/</span> millisecondsPerSecond
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> megabytesPerSecond (bytes<span class="hljs-symbol">:</span> int) (seconds<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span> float bytes <span class="hljs-symbol">/</span> bytesPerMegabyte <span class="hljs-symbol">/</span> seconds
<a id="L104"></a><span class="ln"> 104</span>  
<a id="L105"></a><span class="ln"> 105</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-comment">// `testSequenced`: the cases are measured against a floor, and `PerfBudget.minMs` forces collections, which in the</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-comment">// parallel pool stop every other case; a sequenced case runs after the pool, alone.</span>
<a id="L109"></a><span class="ln"> 109</span>    testSequenced <span class="hljs-symbol">&lt;|</span> testList <span class="hljs-string">&quot;FsiProtocol throughput&quot;</span> [
<a id="L110"></a><span class="ln"> 110</span>      testCase <span class="hljs-string">&quot;the measured reply is the size of a late session&#39;s, and reads back as itself&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-keyword">let</span> reply <span class="hljs-symbol">=</span> lateSessionReply ()
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-keyword">let</span> wire <span class="hljs-symbol">=</span> encodeResponse reply
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-title">Expect</span>.isGreaterThanOrEqual <span class="hljs-string">&quot;not smaller than a real reply&quot;</span> (wire.<span class="hljs-title">Length</span>, smallestRealisticReply)
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-title">Expect</span>.isLessThanOrEqual <span class="hljs-string">&quot;not larger than a real reply&quot;</span> (wire.<span class="hljs-title">Length</span>, largestRealisticReply)
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the wire reads back as the reply&quot;</span> (<span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> reply) (decodeResponse wire)
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>      testCase <span class="hljs-string">&quot;decoding a late session&#39;s AgentAfterEvalResult reaches the floor in MB/s&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-keyword">let</span> wire <span class="hljs-symbol">=</span> encodeResponse (lateSessionReply ())
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-keyword">let</span> seconds <span class="hljs-symbol">=</span> fastestSeconds (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> decodeResponse wire <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-keyword">let</span> rate <span class="hljs-symbol">=</span> megabytesPerSecond wire.<span class="hljs-title">Length</span> seconds
<a id="L121"></a><span class="ln"> 121</span>        printfn <span class="hljs-string">&quot;decode: %d bytes in %.1f ms = %.2f MB/s (floor %.2f)&quot;</span> wire.<span class="hljs-title">Length</span> (seconds <span class="hljs-symbol">*</span> <span class="hljs-number">1000.0</span>) rate decodeFloorMBps
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-title">Expect</span>.isGreaterThanOrEqual (sprintf <span class="hljs-string">&quot;decode must reach %.2f MB/s, got %.2f&quot;</span> decodeFloorMBps rate) (rate, decodeFloorMBps)
<a id="L123"></a><span class="ln"> 123</span>  
<a id="L124"></a><span class="ln"> 124</span>      testCase <span class="hljs-string">&quot;encoding a late session&#39;s AgentAfterEvalResult reaches the floor in MB/s&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-keyword">let</span> reply <span class="hljs-symbol">=</span> lateSessionReply ()
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> (encodeResponse reply).<span class="hljs-title">Length</span>
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-keyword">let</span> seconds <span class="hljs-symbol">=</span> fastestSeconds (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> encodeResponse reply <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-keyword">let</span> rate <span class="hljs-symbol">=</span> megabytesPerSecond bytes seconds
<a id="L129"></a><span class="ln"> 129</span>        printfn <span class="hljs-string">&quot;encode: %d bytes in %.1f ms = %.2f MB/s (floor %.2f)&quot;</span> bytes (seconds <span class="hljs-symbol">*</span> <span class="hljs-number">1000.0</span>) rate encodeFloorMBps
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-title">Expect</span>.isGreaterThanOrEqual (sprintf <span class="hljs-string">&quot;encode must reach %.2f MB/s, got %.2f&quot;</span> encodeFloorMBps rate) (rate, encodeFloorMBps)
<a id="L131"></a><span class="ln"> 131</span>    ]
<a id="L132"></a><span class="ln"> 132</span>  
</pre></body></html>