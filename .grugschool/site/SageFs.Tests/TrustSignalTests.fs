<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/TrustSignalTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/TrustSignalTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">TrustSignalTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FsCheck</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">TestInfrastructure</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">TrustSignal</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tally passed failed errored ignored <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    { <span class="hljs-title">Passed</span> <span class="hljs-symbol">=</span> passed; <span class="hljs-title">Failed</span> <span class="hljs-symbol">=</span> failed; <span class="hljs-title">Errored</span> <span class="hljs-symbol">=</span> errored; <span class="hljs-title">Ignored</span> <span class="hljs-symbol">=</span> ignored }
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">let</span> verdictTests <span class="hljs-symbol">=</span>
<a id="L15"></a><span class="ln">  15</span>    testList <span class="hljs-string">&quot;TrustSignal verdict&quot;</span> [
<a id="L16"></a><span class="ln">  16</span>      testProperty <span class="hljs-string">&quot;any failure or error outranks every other verdict&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L17"></a><span class="ln">  17</span>        <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> p) (<span class="hljs-title">NonNegativeInt</span> f) (<span class="hljs-title">NonNegativeInt</span> e) (<span class="hljs-title">NonNegativeInt</span> i) (<span class="hljs-title">NonNegativeInt</span> r) (narrowed<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">-&gt;</span>
<a id="L18"></a><span class="ln">  18</span>          <span class="hljs-keyword">let</span> f, e <span class="hljs-symbol">=</span> f <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>, e
<a id="L19"></a><span class="ln">  19</span>          <span class="hljs-keyword">let</span> scope <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> narrowed <span class="hljs-keyword">with</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Narrowed</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Acceptance</span>
<a id="L20"></a><span class="ln">  20</span>          judge scope r (tally p f e i) <span class="hljs-symbol">=</span> <span class="hljs-title">TestsFailed</span> (f, e)
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>      testProperty <span class="hljs-string">&quot;a run that executed nothing is never green, filtered or not&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L23"></a><span class="ln">  23</span>        <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> r) (narrowed<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">-&gt;</span>
<a id="L24"></a><span class="ln">  24</span>          <span class="hljs-keyword">let</span> scope <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> narrowed <span class="hljs-keyword">with</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Narrowed</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Acceptance</span>
<a id="L25"></a><span class="ln">  25</span>          <span class="hljs-keyword">let</span> v <span class="hljs-symbol">=</span> judge scope r (tally <span class="hljs-number">0</span> <span class="hljs-number">0</span> <span class="hljs-number">0</span> <span class="hljs-number">0</span>)
<a id="L26"></a><span class="ln">  26</span>          v <span class="hljs-symbol">=</span> <span class="hljs-title">NothingRan</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Verdict</span>.exitCode <span class="hljs-number">0</span> v <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>      testProperty <span class="hljs-string">&quot;an acceptance run is Trusted exactly when it ran what was registered&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L29"></a><span class="ln">  29</span>        <span class="hljs-keyword">fun</span> (<span class="hljs-title">PositiveInt</span> p) (<span class="hljs-title">NonNegativeInt</span> i) (<span class="hljs-title">NonNegativeInt</span> r) <span class="hljs-symbol">-&gt;</span>
<a id="L30"></a><span class="ln">  30</span>          <span class="hljs-keyword">let</span> t <span class="hljs-symbol">=</span> tally p <span class="hljs-number">0</span> <span class="hljs-number">0</span> i
<a id="L31"></a><span class="ln">  31</span>          <span class="hljs-keyword">match</span> judge <span class="hljs-title">Acceptance</span> r t <span class="hljs-keyword">with</span>
<a id="L32"></a><span class="ln">  32</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Trusted</span> <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Ran</span> <span class="hljs-symbol">=</span> r
<a id="L33"></a><span class="ln">  33</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">CountMismatch</span> (reg, ran) <span class="hljs-symbol">-&gt;</span> reg <span class="hljs-symbol">=</span> r <span class="hljs-symbol">&amp;&amp;</span> ran <span class="hljs-symbol">=</span> t.<span class="hljs-title">Ran</span> <span class="hljs-symbol">&amp;&amp;</span> t.<span class="hljs-title">Ran</span> <span class="hljs-symbol">&lt;&gt;</span> r
<a id="L34"></a><span class="ln">  34</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>      testProperty <span class="hljs-string">&quot;a filtered clean run is only ever NarrowedRun, never Trusted&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L37"></a><span class="ln">  37</span>        <span class="hljs-keyword">fun</span> (<span class="hljs-title">PositiveInt</span> p) (<span class="hljs-title">NonNegativeInt</span> r) <span class="hljs-symbol">-&gt;</span>
<a id="L38"></a><span class="ln">  38</span>          judge <span class="hljs-title">Narrowed</span> r (tally p <span class="hljs-number">0</span> <span class="hljs-number">0</span> <span class="hljs-number">0</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">NarrowedRun</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>      testCase <span class="hljs-string">&quot;every narrowing flag makes the run Narrowed&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L41"></a><span class="ln">  41</span>        [ <span class="hljs-string">&quot;--filter&quot;</span>; <span class="hljs-string">&quot;--filter-test-list&quot;</span>; <span class="hljs-string">&quot;--filter-test-case&quot;</span>; <span class="hljs-string">&quot;--run&quot;</span>; <span class="hljs-string">&quot;--stress&quot;</span> ]
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> flag <span class="hljs-symbol">-&gt;</span>
<a id="L43"></a><span class="ln">  43</span>          scopeOf [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--summary&quot;</span>; flag; <span class="hljs-string">&quot;x&quot;</span> <span class="hljs-symbol">|</span>] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;%s narrows the run&quot;</span> flag) <span class="hljs-title">Narrowed</span>)
<a id="L44"></a><span class="ln">  44</span>        scopeOf [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--summary&quot;</span>; <span class="hljs-string">&quot;--sequenced&quot;</span> <span class="hljs-symbol">|</span>] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;summary/sequenced are acceptance-shaped&quot;</span> <span class="hljs-title">Acceptance</span>
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>      testCase <span class="hljs-string">&quot;NothingRan and CountMismatch never exit 0, whatever Expecto said&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-title">Verdict</span>.exitCode <span class="hljs-number">0</span> <span class="hljs-title">NothingRan</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;empty run fails closed&quot;</span> <span class="hljs-number">3</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-title">Verdict</span>.exitCode <span class="hljs-number">0</span> (<span class="hljs-title">CountMismatch</span> (<span class="hljs-number">5</span>, <span class="hljs-number">4</span>)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;under-run fails closed&quot;</span> <span class="hljs-number">3</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-title">Verdict</span>.exitCode <span class="hljs-number">0</span> (<span class="hljs-title">TestsFailed</span> (<span class="hljs-number">1</span>, <span class="hljs-number">0</span>)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;failure is never 0&quot;</span> <span class="hljs-number">1</span>
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-title">Verdict</span>.exitCode <span class="hljs-number">0</span> (<span class="hljs-title">SurvivorsUnderBar</span> <span class="hljs-number">2</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;survivors under the bar keep the gate&#39;s own verdict&quot;</span> <span class="hljs-number">0</span>
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-comment">// The AGENTS.md trap, through the real runner: a case filter that matches</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-comment">// nothing made Expecto print &quot;0 failed&quot; and exit 0. Measured before this</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-comment">// change; it must now exit non-zero.</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-comment">// These two run a real Expecto run inside a test. --no-spinner, always: a</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-comment">// nested spinner shares the outer run&#39;s console locks, and that deadlocked</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-comment">// the whole tier once.</span>
<a id="L58"></a><span class="ln">  58</span>      testCase <span class="hljs-string">&quot;a real run whose filter matches nothing exits 3, not 0&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>        <span class="hljs-keyword">let</span> tree <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;trust-probe&quot;</span> [ testCase <span class="hljs-string">&quot;only&quot;</span> ignore ]
<a id="L60"></a><span class="ln">  60</span>        runReporting ignore <span class="hljs-string">&quot;probe&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--no-spinner&quot;</span>; <span class="hljs-string">&quot;--filter-test-case&quot;</span>; <span class="hljs-string">&quot;no-such-case&quot;</span> <span class="hljs-symbol">|</span>] tree
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a filter matching nothing must not read as green&quot;</span> <span class="hljs-number">3</span>
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>      testCase <span class="hljs-string">&quot;a real unfiltered run of everything registered is Trusted (exit 0)&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-comment">// The subject is how the trust signal counts an ignored case, so the probe tree holds one, built from Expecto&#39;s</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-comment">// own constructors. It runs only inside runReporting&#39;s private run and is never registered in this assembly.</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-keyword">let</span> ignoredCase <span class="hljs-symbol">=</span> <span class="hljs-title">Test</span>.<span class="hljs-title">TestLabel</span>(<span class="hljs-string">&quot;b&quot;</span>, <span class="hljs-title">Test</span>.<span class="hljs-title">TestCase</span>(<span class="hljs-title">Sync</span> ignore, <span class="hljs-title">FocusState</span>.<span class="hljs-title">Pending</span>), <span class="hljs-title">FocusState</span>.<span class="hljs-title">Normal</span>)
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-keyword">let</span> tree <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;trust-probe&quot;</span> [ testCase <span class="hljs-string">&quot;a&quot;</span> ignore; ignoredCase ]
<a id="L68"></a><span class="ln">  68</span>        runReporting ignore <span class="hljs-string">&quot;probe&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--no-spinner&quot;</span> <span class="hljs-symbol">|</span>] tree <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;pending cases count as ran-and-ignored&quot;</span> <span class="hljs-number">0</span>
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>      testCase <span class="hljs-string">&quot;a redirected run never starts Expecto&#39;s spinner&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L71"></a><span class="ln">  71</span>        spinnerArgs <span class="hljs-title">Redirected</span>
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">function</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">CLIArguments</span>.<span class="hljs-title">No_Spinner</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the spinner&#39;s timer lock deadlocks against console writers&quot;</span>
<a id="L74"></a><span class="ln">  74</span>        spinnerArgs <span class="hljs-title">Interactive</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;a terminal still gets its spinner&quot;</span>
<a id="L75"></a><span class="ln">  75</span>    ]
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// Every tier the test assembly can run must be invoked by CI, through the</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// ledgered `testTier` step — and CI must invoke nothing the assembly cannot</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// dispatch. Before this, &quot;registered&quot;, &quot;dispatched&quot; and &quot;invoked by CI&quot; were</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// three separate facts; a suite could satisfy the first two and still run</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// nowhere (the disconnect journeys did, for weeks).</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-keyword">let</span> ciWiringTests <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">=</span> <span class="hljs-title">RepoPaths</span>.repoPathFull [<span class="hljs-symbol">||</span>]
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> pipeline <span class="hljs-symbol">=</span> <span class="hljs-keyword">lazy</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;ci-pipeline.fsx&quot;</span>)))
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// Tier names CI invokes: the first token of each `testTier &quot;&lt;args&gt;&quot;`, with</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// the bare `--summary` default run named &quot;default&quot;.</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">let</span> invokedTiers () <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>      pipelineTierArgs pipeline.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map tierOfArgs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">let</span> alwaysPresent <span class="hljs-symbol">=</span> set [ <span class="hljs-string">&quot;default&quot;</span>; <span class="hljs-string">&quot;--integration-host&quot;</span>; <span class="hljs-string">&quot;--mutation-score&quot;</span>; <span class="hljs-title">Ratchet</span>.entryPoint ]
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>    testList <span class="hljs-string">&quot;TrustSignal CI wiring&quot;</span> [
<a id="L94"></a><span class="ln">  94</span>      testCase <span class="hljs-string">&quot;every tier the assembly registers is invoked by a CI stage&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">let</span> expected <span class="hljs-symbol">=</span>
<a id="L96"></a><span class="ln">  96</span>          <span class="hljs-title">Integration</span>.dedicatedEntryPoints ()
<a id="L97"></a><span class="ln">  97</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter <span class="hljs-title">Integration</span>.isBareFlagEntryPoint
<a id="L98"></a><span class="ln">  98</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.union alwaysPresent
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-title">Set</span>.difference expected (invokedTiers ())
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.toList
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;registered tiers no CI stage invokes (a dark gate: written, registered, never run)&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-comment">// The reverse dark gate: an entry point that dispatches, and that CI</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-comment">// invokes, but that no suite registers against runs NOTHING. That is what</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-comment">// `--integration-shapes` became once the shape matrix moved into the host</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-comment">// suite — and the first trust-ledger run reported it as NothingRan.</span>
<a id="L108"></a><span class="ln"> 108</span>      testCase <span class="hljs-string">&quot;every dispatched entry point has registered suites to run&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-keyword">let</span> registered <span class="hljs-symbol">=</span> <span class="hljs-title">Integration</span>.dedicatedEntryPoints () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-title">Set</span>.difference (<span class="hljs-title">Set</span>.ofList <span class="hljs-title">Integration</span>.dispatchedEntryPoints) registered
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.toList
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;dispatched entry points with no registered suite (they would run zero tests)&quot;</span>
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>      testCase <span class="hljs-string">&quot;CI invokes no tier the test assembly cannot dispatch&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-keyword">let</span> dispatchable <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.union alwaysPresent (<span class="hljs-title">Set</span>.ofList <span class="hljs-title">Integration</span>.dispatchedEntryPoints)
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-title">Set</span>.difference (invokedTiers ()) dispatchable
<a id="L117"></a><span class="ln"> 117</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.toList
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;CI invokes flags Program.fs has no branch for&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>      testCase <span class="hljs-string">&quot;every test-assembly invocation in CI goes through the ledgered testTier step&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(pipeline.<span class="hljs-title">Value</span>, <span class="hljs-string">&quot;run \\$\&quot;dotnet \\{testDll\\}&quot;</span>)
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.length
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a raw `run $\&quot;dotnet {testDll} ...\&quot;` bypasses the trust ledger and stops the pipeline on red&quot;</span> <span class="hljs-number">0</span>
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-comment">// Exclusive admission is a claim about the machine, and the claim&#39;s REASON travels with</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-comment">// the declaration (TierPlan.Demand): the hold line and the failure report both say it.</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-comment">// Two claims qualify: a tier that MEASURES the product, and a tier that asserts wall clock</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-comment">// against a real renderer. A tier that merely times out claims nothing and must stay declared</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-comment">// with plain `testTier`.</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-comment">//</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-comment">// `--integration-hr-restart` used to be the named example of a tier that only times out. It is not:</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-comment">// its case asserts a p95 bound on save-to-served (`reportAndGate`), which is a latency claim.</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-comment">// Concurrent with the other tiers it measured their load: the gate that shipped 0.6.932&#39;s</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-comment">// fixes read p95 66.7 s against the bound of 60 s, with the series&#39; own saves running 91 s in</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-comment">// the middle and settling at 15 s, over a bound that is four times the worst figure measured</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-comment">// on a quiet machine. It is declared exclusive like its siblings `--integration-hr-delta` and</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-comment">// `--integration-hr-growth`: admission, never a longer timeout.</span>
<a id="L138"></a><span class="ln"> 138</span>      testCase <span class="hljs-string">&quot;the tiers that take the machine alone declare their reason, and only they&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-comment">// `\$?` because a sharded tier declares itself interpolated: `testTierExclusive $&quot;--integration-lt</span>
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-comment">// --shard {k}/{ltShards} --summary&quot;`. Without it the regex silently skips every interpolated</span>
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-comment">// declaration, and a tier would vanish from this list instead of being checked.</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-keyword">let</span> exclusive <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>          <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(pipeline.<span class="hljs-title">Value</span>, <span class="hljs-string">&quot;testTierExclusive \$?\&quot;([^\&quot;]+)\&quot; \&quot;([^\&quot;]*)\&quot; \&quot;([^\&quot;]*)\&quot;&quot;</span>)
<a id="L144"></a><span class="ln"> 144</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>, m.<span class="hljs-title">Groups</span>[<span class="hljs-number">2</span>].<span class="hljs-title">Value</span>, m.<span class="hljs-title">Groups</span>[<span class="hljs-number">3</span>].<span class="hljs-title">Value</span>)
<a id="L145"></a><span class="ln"> 145</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L146"></a><span class="ln"> 146</span>        exclusive
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (args, _, _) <span class="hljs-symbol">-&gt;</span> args)
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sort
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L150"></a><span class="ln"> 150</span>             <span class="hljs-string">&quot;the measurement and the rendering assertions are the only claims about the machine&quot;</span>
<a id="L151"></a><span class="ln"> 151</span>             [ <span class="hljs-string">&quot;--integration-browser --summary&quot;</span>
<a id="L152"></a><span class="ln"> 152</span>               <span class="hljs-string">&quot;--integration-disconnect --summary&quot;</span>
<a id="L153"></a><span class="ln"> 153</span>               <span class="hljs-string">&quot;--integration-host --shard {k}/{hostShards} --summary&quot;</span>
<a id="L154"></a><span class="ln"> 154</span>               <span class="hljs-string">&quot;--integration-hr --summary&quot;</span>
<a id="L155"></a><span class="ln"> 155</span>               <span class="hljs-string">&quot;--integration-hr-delta --summary&quot;</span>
<a id="L156"></a><span class="ln"> 156</span>               <span class="hljs-string">&quot;--integration-hr-growth --summary&quot;</span>
<a id="L157"></a><span class="ln"> 157</span>               <span class="hljs-string">&quot;--integration-hr-restart --summary&quot;</span>
<a id="L158"></a><span class="ln"> 158</span>               <span class="hljs-string">&quot;--integration-lt --shard {k}/{ltShards} --summary&quot;</span> ]
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-comment">// Every browser-bearing tier carries the rendering reason, not the measuring one: the class</span>
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-comment">// is what failed (four different cases across four runs), so the class is what is declared.</span>
<a id="L161"></a><span class="ln"> 161</span>        exclusive
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (args, _, _) <span class="hljs-symbol">-&gt;</span> args.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;--integration-browser&quot;</span> <span class="hljs-symbol">||</span> args.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;--integration-hr &quot;</span> <span class="hljs-symbol">||</span> args.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;--integration-lt&quot;</span> <span class="hljs-symbol">||</span> args.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;--integration-disconnect&quot;</span>)
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (args, hold, _) <span class="hljs-symbol">-&gt;</span>
<a id="L164"></a><span class="ln"> 164</span>            hold <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;%s asserts rendering, and says so&quot;</span> args) <span class="hljs-string">&quot;asserting wall-clock rendering&quot;</span>)
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-keyword">for</span> (args, hold, loadLead) <span class="hljs-keyword">in</span> exclusive <span class="hljs-keyword">do</span>
<a id="L166"></a><span class="ln"> 166</span>          hold <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNotEmpty (sprintf <span class="hljs-string">&quot;%s declares what its hold line says&quot;</span> args)
<a id="L167"></a><span class="ln"> 167</span>          loadLead <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNotEmpty (sprintf <span class="hljs-string">&quot;%s declares what its failure report says&quot;</span> args)
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-keyword">let</span> plain <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>          <span class="hljs-title">Regex</span>.<span class="hljs-title">Matches</span>(pipeline.<span class="hljs-title">Value</span>, <span class="hljs-string">&quot;testTier \&quot;([^\&quot;]+)\&quot;&quot;</span>)
<a id="L170"></a><span class="ln"> 170</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>)
<a id="L171"></a><span class="ln"> 171</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L172"></a><span class="ln"> 172</span>        plain.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;--integration-hr-restart --summary&quot;</span>
<a id="L173"></a><span class="ln"> 173</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;the restart series asserts a p95 bound, so it is not declared as a tier that only times out&quot;</span>
<a id="L174"></a><span class="ln"> 174</span>        exclusive
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (args, _, _) <span class="hljs-symbol">-&gt;</span> args.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;--integration-hr-delta&quot;</span> <span class="hljs-symbol">||</span> args.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;--integration-hr-growth&quot;</span> <span class="hljs-symbol">||</span> args.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;--integration-hr-restart&quot;</span>)
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (args, hold, _) <span class="hljs-symbol">-&gt;</span>
<a id="L177"></a><span class="ln"> 177</span>            hold <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;%s asserts a measured bound, and says so&quot;</span> args) <span class="hljs-string">&quot;measuring the product&#39;s latency&quot;</span>)
<a id="L178"></a><span class="ln"> 178</span>    ]
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>  <span class="hljs-comment">/// The default suite has to run on every framework the tool ships for. It ran</span>
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-comment">/// on net11 only, and a net10-only failure (a raw F# union reaching</span>
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-comment">/// System.Text.Json, which .NET 11 writes and .NET 10 throws on) reached the</span>
<a id="L183"></a><span class="ln"> 183</span>  <span class="hljs-comment">/// net10 tool asset without any gate seeing it. Each framework&#39;s default run is</span>
<a id="L184"></a><span class="ln"> 184</span>  <span class="hljs-comment">/// its own tier, so a net10-only failure is its own red row in the trust report.</span>
<a id="L185"></a><span class="ln"> 185</span>  <span class="hljs-keyword">let</span> frameworkTierTests <span class="hljs-symbol">=</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">=</span> <span class="hljs-title">RepoPaths</span>.repoPathFull [<span class="hljs-symbol">||</span>]
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-keyword">let</span> pipeline <span class="hljs-symbol">=</span> <span class="hljs-keyword">lazy</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;ci-pipeline.fsx&quot;</span>)))
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>    testList <span class="hljs-string">&quot;TrustSignal framework tiers&quot;</span> [
<a id="L190"></a><span class="ln"> 190</span>      testCase <span class="hljs-string">&quot;the frameworks the gate can run are exactly the frameworks the repo ships&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-keyword">let</span> props <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;Directory.Build.props&quot;</span>))
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-keyword">let</span> shipped <span class="hljs-symbol">=</span>
<a id="L193"></a><span class="ln"> 193</span>          <span class="hljs-title">Regex</span>.<span class="hljs-title">Match</span>(props, <span class="hljs-string">&quot;&lt;SageFsTargetFrameworks&gt;([^&lt;]+)&lt;/SageFsTargetFrameworks&gt;&quot;</span>).<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>.<span class="hljs-title">Split</span>(&#39;;&#39;)
<a id="L194"></a><span class="ln"> 194</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Trim</span>())
<a id="L195"></a><span class="ln"> 195</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span>.all
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span>.tfm
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L199"></a><span class="ln"> 199</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a new shipped framework needs a Framework case, a build and a tier before the gate can pass&quot;</span> shipped
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>      testCase <span class="hljs-string">&quot;CI runs the default suite once per framework&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-keyword">let</span> declared <span class="hljs-symbol">=</span> pipelineFrameworkTiers pipeline.<span class="hljs-title">Value</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">Build</span>.<span class="hljs-title">TierPlan</span>.<span class="hljs-title">Framework</span>.all
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (declared <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.contains (f, <span class="hljs-string">&quot;--summary&quot;</span>)))
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;frameworks with no default-suite tier in ci-pipeline.fsx (a dark framework)&quot;</span>
<a id="L206"></a><span class="ln"> 206</span>  
<a id="L207"></a><span class="ln"> 207</span>      testCase <span class="hljs-string">&quot;the pipeline builds the test assembly for every framework it runs a tier on&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-title">Regex</span>.<span class="hljs-title">IsMatch</span>(pipeline.<span class="hljs-title">Value</span>, <span class="hljs-string">&quot;TierPlan\\.testBuildCommands&quot;</span>)
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;a tier on a framework nobody built runs a stale or missing dll&quot;</span>
<a id="L210"></a><span class="ln"> 210</span>  
<a id="L211"></a><span class="ln"> 211</span>      testCase <span class="hljs-string">&quot;a tier&#39;s ledger row carries the framework the process really ran on&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L212"></a><span class="ln"> 212</span>        qualifiedTier <span class="hljs-string">&quot;.NETCoreApp,Version=v11.0&quot;</span> <span class="hljs-string">&quot;default&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the primary framework keeps the plain name&quot;</span> <span class="hljs-string">&quot;default&quot;</span>
<a id="L213"></a><span class="ln"> 213</span>        qualifiedTier <span class="hljs-string">&quot;.NETCoreApp,Version=v10.0&quot;</span> <span class="hljs-string">&quot;default&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;net10 is its own row&quot;</span> <span class="hljs-string">&quot;default-net10&quot;</span>
<a id="L214"></a><span class="ln"> 214</span>        qualifiedTier <span class="hljs-string">&quot;.NETCoreApp,Version=v10.0&quot;</span> <span class="hljs-string">&quot;--integration-host[2/5]&quot;</span>
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the suffix goes on the whole name&quot;</span> <span class="hljs-string">&quot;--integration-host[2/5]-net10&quot;</span>
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>      testCase <span class="hljs-string">&quot;a process that cannot tell its framework cannot pass for the primary one&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L218"></a><span class="ln"> 218</span>        qualifiedTier <span class="hljs-keyword">null</span> <span class="hljs-string">&quot;default&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.notEqual <span class="hljs-string">&quot;an unidentified framework is never the plain default row&quot;</span> <span class="hljs-string">&quot;default&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>        qualifiedTier <span class="hljs-string">&quot;.NETFramework,Version=v4.8&quot;</span> <span class="hljs-string">&quot;default&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.notEqual <span class="hljs-string">&quot;nor is a framework with no tier&quot;</span> <span class="hljs-string">&quot;default&quot;</span>
<a id="L220"></a><span class="ln"> 220</span>    ]
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>  <span class="hljs-comment">/// `build.fsx` is the contributor&#39;s first-run script (CONTRIBUTING.md). Its `test` target used to let exit code 2</span>
<a id="L223"></a><span class="ln"> 223</span>  <span class="hljs-comment">/// through as &quot;no TTY, cosmetic&quot;. The tiers exit 1 or 2 when a test failed or errored and 3 when nothing ran or the</span>
<a id="L224"></a><span class="ln"> 224</span>  <span class="hljs-comment">/// count did not match, so a script that swallowed 2 reported a suite with an errored test as passed.</span>
<a id="L225"></a><span class="ln"> 225</span>  <span class="hljs-keyword">let</span> buildScriptTests <span class="hljs-symbol">=</span>
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">=</span> <span class="hljs-title">RepoPaths</span>.repoPathFull [<span class="hljs-symbol">||</span>]
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-keyword">let</span> script <span class="hljs-symbol">=</span> <span class="hljs-keyword">lazy</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;build.fsx&quot;</span>)))
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>    testList <span class="hljs-string">&quot;TrustSignal build.fsx&quot;</span> [
<a id="L230"></a><span class="ln"> 230</span>      testCase <span class="hljs-string">&quot;the suite is run by a step that fails on any non-zero exit, with no exit code let through&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L231"></a><span class="ln"> 231</span>        <span class="hljs-title">Regex</span>.<span class="hljs-title">IsMatch</span>(script.<span class="hljs-title">Value</span>, <span class="hljs-string">&quot;runAllowCodes|allowCodes|AllowCodes&quot;</span>)
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;an allow-list of exit codes is how an errored suite passed&quot;</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-keyword">let</span> suiteRuns <span class="hljs-symbol">=</span>
<a id="L234"></a><span class="ln"> 234</span>          script.<span class="hljs-title">Value</span>.<span class="hljs-title">Split</span>(&#39;\n&#39;)
<a id="L235"></a><span class="ln"> 235</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> line.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;SageFs.Tests&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> line.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;\&quot;dotnet\&quot;&quot;</span>)
<a id="L236"></a><span class="ln"> 236</span>        suiteRuns <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNonEmpty <span class="hljs-string">&quot;the test target runs the suite&quot;</span>
<a id="L237"></a><span class="ln"> 237</span>        suiteRuns
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (line.<span class="hljs-title">TrimStart</span>().<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;run \&quot;dotnet\&quot;&quot;</span>))
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;every run of the suite goes through `run`, which fails on any non-zero exit&quot;</span>
<a id="L240"></a><span class="ln"> 240</span>  
<a id="L241"></a><span class="ln"> 241</span>      testCase <span class="hljs-string">&quot;no verdict that is not a pass exits 0, so failing on any non-zero exit is the right policy&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-keyword">for</span> expectoExit <span class="hljs-keyword">in</span> [ <span class="hljs-number">0</span>; <span class="hljs-number">1</span>; <span class="hljs-number">2</span> ] <span class="hljs-keyword">do</span>
<a id="L243"></a><span class="ln"> 243</span>          [ <span class="hljs-title">TestsFailed</span> (<span class="hljs-number">1</span>, <span class="hljs-number">0</span>); <span class="hljs-title">TestsFailed</span> (<span class="hljs-number">0</span>, <span class="hljs-number">1</span>); <span class="hljs-title">NothingRan</span>; <span class="hljs-title">CountMismatch</span> (<span class="hljs-number">5</span>, <span class="hljs-number">4</span>) ]
<a id="L244"></a><span class="ln"> 244</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> verdict <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.exitCode expectoExit verdict <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>)
<a id="L245"></a><span class="ln"> 245</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty (sprintf <span class="hljs-string">&quot;verdicts that exit 0 for Expecto&#39;s %d&quot;</span> expectoExit)
<a id="L246"></a><span class="ln"> 246</span>    ]
<a id="L247"></a><span class="ln"> 247</span>  
<a id="L248"></a><span class="ln"> 248</span>  <span class="hljs-comment">/// The repo is PUBLIC and both the main build and the release publish run on</span>
<a id="L249"></a><span class="ln"> 249</span>  <span class="hljs-comment">/// this developer machine through a self-hosted runner. A `pull_request` job is</span>
<a id="L250"></a><span class="ln"> 250</span>  <span class="hljs-comment">/// executed from the PR&#39;s OWN copy of the workflow, so a fork PR reaching a</span>
<a id="L251"></a><span class="ln"> 251</span>  <span class="hljs-comment">/// self-hosted job would run arbitrary code in this machine&#39;s home directory</span>
<a id="L252"></a><span class="ln"> 252</span>  <span class="hljs-comment">/// (tokens, keys, the daemon). `workflow_call` is the same hole one step</span>
<a id="L253"></a><span class="ln"> 253</span>  <span class="hljs-comment">/// removed: a PR-triggered workflow can call a reusable one.</span>
<a id="L254"></a><span class="ln"> 254</span>  <span class="hljs-comment">///</span>
<a id="L255"></a><span class="ln"> 255</span>  <span class="hljs-comment">/// The invariant, over EVERY workflow file rather than just main.yml: a job on</span>
<a id="L256"></a><span class="ln"> 256</span>  <span class="hljs-comment">/// the self-hosted runner is either guarded by its own</span>
<a id="L257"></a><span class="ln"> 257</span>  <span class="hljs-comment">/// `github.event_name != &#39;pull_request&#39;`, or lives in a workflow a pull</span>
<a id="L258"></a><span class="ln"> 258</span>  <span class="hljs-comment">/// request cannot reach at all.</span>
<a id="L259"></a><span class="ln"> 259</span>  <span class="hljs-keyword">module</span> <span class="hljs-keyword">private</span> <span class="hljs-title">SelfHostedSafety</span> <span class="hljs-symbol">=</span>
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-comment">/// A job key&#39;s whole value: its own line plus any deeper-indented</span>
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-comment">/// continuation, so a block scalar (`if: |`) is read in full instead of</span>
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-comment">/// being mistaken for an empty guard.</span>
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-keyword">let</span> keyBlock (prefix<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-keyword">match</span> body <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFindIndex (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> line.<span class="hljs-title">StartsWith</span> prefix) <span class="hljs-keyword">with</span>
<a id="L265"></a><span class="ln"> 265</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L266"></a><span class="ln"> 266</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> start <span class="hljs-symbol">-&gt;</span>
<a id="L267"></a><span class="ln"> 267</span>        body
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.skip start
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.indexed
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.takeWhile (<span class="hljs-keyword">fun</span> (i, line) <span class="hljs-symbol">-&gt;</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> line.<span class="hljs-title">Trim</span>() <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">||</span> line.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;      &quot;</span>)
<a id="L271"></a><span class="ln"> 271</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map snd
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L273"></a><span class="ln"> 273</span>  
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-comment">/// (job name, runs-on, if) for one workflow&#39;s text. Only the job&#39;s own keys</span>
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-comment">/// at job-body indentation count: comment text that merely MENTIONS</span>
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-comment">/// &quot;self-hosted&quot; must never decide anything.</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-keyword">let</span> jobsIn (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L278"></a><span class="ln"> 278</span>      <span class="hljs-keyword">let</span> lines <span class="hljs-symbol">=</span> text.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>).<span class="hljs-title">Split</span>(&#39;\n&#39;)
<a id="L279"></a><span class="ln"> 279</span>      <span class="hljs-keyword">match</span> lines <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFindIndex (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;jobs:&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L280"></a><span class="ln"> 280</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L281"></a><span class="ln"> 281</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> jobsAt <span class="hljs-symbol">-&gt;</span>
<a id="L282"></a><span class="ln"> 282</span>        <span class="hljs-keyword">let</span> jobKey <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">&quot;^  ([A-Za-z0-9_-]+):\\s*$&quot;</span>)
<a id="L283"></a><span class="ln"> 283</span>        lines[jobsAt <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> ..]
<a id="L284"></a><span class="ln"> 284</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.fold (<span class="hljs-keyword">fun</span> (acc<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string list) list) line <span class="hljs-symbol">-&gt;</span>
<a id="L285"></a><span class="ln"> 285</span>          <span class="hljs-keyword">match</span> jobKey.<span class="hljs-title">Match</span> line <span class="hljs-keyword">with</span>
<a id="L286"></a><span class="ln"> 286</span>          <span class="hljs-symbol">|</span> m <span class="hljs-keyword">when</span> m.<span class="hljs-title">Success</span> <span class="hljs-symbol">-&gt;</span> (m.<span class="hljs-title">Groups</span>[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>, []) <span class="hljs-symbol">::</span> acc
<a id="L287"></a><span class="ln"> 287</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L288"></a><span class="ln"> 288</span>            <span class="hljs-keyword">match</span> acc <span class="hljs-keyword">with</span>
<a id="L289"></a><span class="ln"> 289</span>            <span class="hljs-symbol">|</span> (name, body) <span class="hljs-symbol">::</span> rest <span class="hljs-symbol">-&gt;</span> (name, line <span class="hljs-symbol">::</span> body) <span class="hljs-symbol">::</span> rest
<a id="L290"></a><span class="ln"> 290</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> acc) []
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (name, body) <span class="hljs-symbol">-&gt;</span>
<a id="L293"></a><span class="ln"> 293</span>          <span class="hljs-keyword">let</span> body <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.rev body
<a id="L294"></a><span class="ln"> 294</span>          name, keyBlock <span class="hljs-string">&quot;    runs-on:&quot;</span> body, keyBlock <span class="hljs-string">&quot;    if:&quot;</span> body)
<a id="L295"></a><span class="ln"> 295</span>  
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-comment">/// Whether a pull request can reach this workflow at all: a `pull_request`</span>
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-comment">/// trigger runs the fork&#39;s copy of it, and a `workflow_call` one lets a</span>
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-comment">/// PR-triggered workflow call it.</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-keyword">let</span> reachableFromPullRequest (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-keyword">let</span> lines <span class="hljs-symbol">=</span> text.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>).<span class="hljs-title">Split</span>(&#39;\n&#39;)
<a id="L301"></a><span class="ln"> 301</span>      <span class="hljs-keyword">let</span> on <span class="hljs-symbol">=</span>
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-keyword">match</span> lines <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryFindIndex (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;jobs:&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L303"></a><span class="ln"> 303</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> jobsAt <span class="hljs-symbol">-&gt;</span> lines[.. jobsAt <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L304"></a><span class="ln"> 304</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> text
<a id="L305"></a><span class="ln"> 305</span>      <span class="hljs-title">Regex</span>.<span class="hljs-title">IsMatch</span>(on, <span class="hljs-string">@&quot;^\s{2,4}(pull_request|workflow_call):&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Multiline</span>)
<a id="L306"></a><span class="ln"> 306</span>  
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-keyword">let</span> isSelfHosted (_, runsOn<span class="hljs-symbol">:</span> string, _) <span class="hljs-symbol">=</span> runsOn.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;self-hosted&quot;</span>
<a id="L308"></a><span class="ln"> 308</span>  
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-comment">/// The jobs that break the invariant, named file/job.</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-keyword">let</span> breaches (workflows<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">=</span>
<a id="L311"></a><span class="ln"> 311</span>      workflows
<a id="L312"></a><span class="ln"> 312</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> (file, text) <span class="hljs-symbol">-&gt;</span>
<a id="L313"></a><span class="ln"> 313</span>        <span class="hljs-keyword">match</span> reachableFromPullRequest text <span class="hljs-keyword">with</span>
<a id="L314"></a><span class="ln"> 314</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L315"></a><span class="ln"> 315</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L316"></a><span class="ln"> 316</span>          jobsIn text
<a id="L317"></a><span class="ln"> 317</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter isSelfHosted
<a id="L318"></a><span class="ln"> 318</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, _, guard) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (guard.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;github.event_name != &#39;pull_request&#39;&quot;</span>))
<a id="L319"></a><span class="ln"> 319</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (name, _, _) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s/%s&quot;</span> file name))
<a id="L320"></a><span class="ln"> 320</span>  
<a id="L321"></a><span class="ln"> 321</span>  <span class="hljs-keyword">let</span> selfHostedSafetyTests <span class="hljs-symbol">=</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">=</span> <span class="hljs-title">RepoPaths</span>.repoPathFull [<span class="hljs-symbol">||</span>]
<a id="L323"></a><span class="ln"> 323</span>  
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-keyword">let</span> workflows <span class="hljs-symbol">=</span>
<a id="L325"></a><span class="ln"> 325</span>      <span class="hljs-keyword">lazy</span>
<a id="L326"></a><span class="ln"> 326</span>        (<span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(repoRoot, <span class="hljs-string">&quot;.github&quot;</span>, <span class="hljs-string">&quot;workflows&quot;</span>), <span class="hljs-string">&quot;*.yml&quot;</span>)
<a id="L327"></a><span class="ln"> 327</span>         <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sort
<a id="L328"></a><span class="ln"> 328</span>         <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> path <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> path, <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path)
<a id="L329"></a><span class="ln"> 329</span>         <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList)
<a id="L330"></a><span class="ln"> 330</span>  
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">/// A workflow shaped like the real ones, so the twin below breaks the same</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-comment">/// parser the repo check uses.</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-keyword">let</span> workflowText (triggers<span class="hljs-symbol">:</span> string) (guard<span class="hljs-symbol">:</span> string) (runsOn<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span> [
<a id="L335"></a><span class="ln"> 335</span>        <span class="hljs-string">&quot;name: made up&quot;</span>
<a id="L336"></a><span class="ln"> 336</span>        <span class="hljs-string">&quot;&quot;</span>
<a id="L337"></a><span class="ln"> 337</span>        <span class="hljs-string">&quot;on:&quot;</span>
<a id="L338"></a><span class="ln"> 338</span>        triggers
<a id="L339"></a><span class="ln"> 339</span>        <span class="hljs-string">&quot;&quot;</span>
<a id="L340"></a><span class="ln"> 340</span>        <span class="hljs-string">&quot;jobs:&quot;</span>
<a id="L341"></a><span class="ln"> 341</span>        <span class="hljs-string">&quot;  build:&quot;</span>
<a id="L342"></a><span class="ln"> 342</span>        guard
<a id="L343"></a><span class="ln"> 343</span>        sprintf <span class="hljs-string">&quot;    runs-on: %s&quot;</span> runsOn
<a id="L344"></a><span class="ln"> 344</span>        <span class="hljs-string">&quot;    steps:&quot;</span>
<a id="L345"></a><span class="ln"> 345</span>        <span class="hljs-string">&quot;    - run: echo hi&quot;</span>
<a id="L346"></a><span class="ln"> 346</span>      ]
<a id="L347"></a><span class="ln"> 347</span>  
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-keyword">let</span> guardLine <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;    if: github.event_name != &#39;pull_request&#39;&quot;</span>
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-keyword">let</span> blockGuard <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;    if: |\n      github.event_name != &#39;pull_request&#39; &amp;&amp;\n      github.event.workflow_run.conclusion == &#39;success&#39;&quot;</span>
<a id="L350"></a><span class="ln"> 350</span>  
<a id="L351"></a><span class="ln"> 351</span>    testList <span class="hljs-string">&quot;Self-hosted runner safety&quot;</span> [
<a id="L352"></a><span class="ln"> 352</span>      testCase <span class="hljs-string">&quot;no self-hosted job in any workflow is reachable from a pull request&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L353"></a><span class="ln"> 353</span>        <span class="hljs-title">SelfHostedSafety</span>.breaches workflows.<span class="hljs-title">Value</span>
<a id="L354"></a><span class="ln"> 354</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;self-hosted jobs a pull_request can reach (a fork PR would run on this machine)&quot;</span>
<a id="L355"></a><span class="ln"> 355</span>  
<a id="L356"></a><span class="ln"> 356</span>      testCase <span class="hljs-string">&quot;some job targets the self-hosted runner, so the rule above is not vacuous&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L357"></a><span class="ln"> 357</span>        workflows.<span class="hljs-title">Value</span>
<a id="L358"></a><span class="ln"> 358</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (snd <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-title">SelfHostedSafety</span>.jobsIn)
<a id="L359"></a><span class="ln"> 359</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists <span class="hljs-title">SelfHostedSafety</span>.isSelfHosted
<a id="L360"></a><span class="ln"> 360</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the main build should run on this machine&#39;s self-hosted runner&quot;</span>
<a id="L361"></a><span class="ln"> 361</span>  
<a id="L362"></a><span class="ln"> 362</span>      testCase <span class="hljs-string">&quot;the self-hosted gate is one per branch and cancels the run it replaces&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L363"></a><span class="ln"> 363</span>        <span class="hljs-comment">// A per-SHA group gives every push its own group, so nothing is ever superseded and two</span>
<a id="L364"></a><span class="ln"> 364</span>        <span class="hljs-comment">// gates end up running on this machine at once. That load is indistinguishable from a</span>
<a id="L365"></a><span class="ln"> 365</span>        <span class="hljs-comment">// product failure in the tier that asserts on time.</span>
<a id="L366"></a><span class="ln"> 366</span>        <span class="hljs-keyword">let</span> gateGroups <span class="hljs-symbol">=</span>
<a id="L367"></a><span class="ln"> 367</span>          workflows.<span class="hljs-title">Value</span>
<a id="L368"></a><span class="ln"> 368</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> (file, text) <span class="hljs-symbol">-&gt;</span>
<a id="L369"></a><span class="ln"> 369</span>            text.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>).<span class="hljs-title">Split</span>(&#39;\n&#39;)
<a id="L370"></a><span class="ln"> 370</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L371"></a><span class="ln"> 371</span>              <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> line.<span class="hljs-title">Trim</span>()
<a id="L372"></a><span class="ln"> 372</span>              <span class="hljs-keyword">match</span> trimmed.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;group: sagefs-local-&quot;</span> <span class="hljs-keyword">with</span>
<a id="L373"></a><span class="ln"> 373</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (file, trimmed.<span class="hljs-title">Substring</span> <span class="hljs-string">&quot;group: &quot;</span>.<span class="hljs-title">Length</span>, text)
<a id="L374"></a><span class="ln"> 374</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L375"></a><span class="ln"> 375</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList)
<a id="L376"></a><span class="ln"> 376</span>        gateGroups
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNonEmpty <span class="hljs-string">&quot;a self-hosted gate declares its concurrency group, or this check is vacuous&quot;</span>
<a id="L378"></a><span class="ln"> 378</span>        <span class="hljs-keyword">for</span> (file, group, text) <span class="hljs-keyword">in</span> gateGroups <span class="hljs-keyword">do</span>
<a id="L379"></a><span class="ln"> 379</span>          group
<a id="L380"></a><span class="ln"> 380</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;%s: the group is one per branch, so a push supersedes the run before it&quot;</span> file) <span class="hljs-string">&quot;sagefs-local-${{ github.ref }}&quot;</span>
<a id="L381"></a><span class="ln"> 381</span>          text.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;cancel-in-progress: true&quot;</span>
<a id="L382"></a><span class="ln"> 382</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue (sprintf <span class="hljs-string">&quot;%s: a new push cancels the run it replaces instead of queueing behind it on this machine&quot;</span> file)
<a id="L383"></a><span class="ln"> 383</span>  
<a id="L384"></a><span class="ln"> 384</span>      testCase <span class="hljs-string">&quot;every workflow file is read, not just main.yml&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L385"></a><span class="ln"> 385</span>        workflows.<span class="hljs-title">Value</span>
<a id="L386"></a><span class="ln"> 386</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map fst
<a id="L387"></a><span class="ln"> 387</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.contains <span class="hljs-string">&quot;publish.yml runs on this machine too, so it has to be checked&quot;</span> <span class="hljs-string">&quot;publish.yml&quot;</span>
<a id="L388"></a><span class="ln"> 388</span>  
<a id="L389"></a><span class="ln"> 389</span>      <span class="hljs-comment">// The twins: each one is a workflow that MUST be reported, so a parser</span>
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-comment">// that quietly stops seeing breaches fails here instead of going green.</span>
<a id="L391"></a><span class="ln"> 391</span>      testCase <span class="hljs-string">&quot;an unguarded self-hosted job on a pull_request trigger is reported&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L392"></a><span class="ln"> 392</span>        [ <span class="hljs-string">&quot;bad.yml&quot;</span>, workflowText <span class="hljs-string">&quot;  pull_request:&quot;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-string">&quot;[self-hosted, sagefs-local]&quot;</span> ]
<a id="L393"></a><span class="ln"> 393</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SelfHostedSafety</span>.breaches
<a id="L394"></a><span class="ln"> 394</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a fork PR could run this job on this machine&quot;</span> [ <span class="hljs-string">&quot;bad.yml/build&quot;</span> ]
<a id="L395"></a><span class="ln"> 395</span>  
<a id="L396"></a><span class="ln"> 396</span>      testCase <span class="hljs-string">&quot;an unguarded self-hosted job on a workflow_call trigger is reported&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L397"></a><span class="ln"> 397</span>        [ <span class="hljs-string">&quot;bad.yml&quot;</span>, workflowText <span class="hljs-string">&quot;  workflow_call:&quot;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-string">&quot;[self-hosted, sagefs-local]&quot;</span> ]
<a id="L398"></a><span class="ln"> 398</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SelfHostedSafety</span>.breaches
<a id="L399"></a><span class="ln"> 399</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a PR-triggered workflow could call this one&quot;</span> [ <span class="hljs-string">&quot;bad.yml/build&quot;</span> ]
<a id="L400"></a><span class="ln"> 400</span>  
<a id="L401"></a><span class="ln"> 401</span>      testCase <span class="hljs-string">&quot;a guard written as a block scalar counts, so the parser reads past `if: |`&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L402"></a><span class="ln"> 402</span>        [ <span class="hljs-string">&quot;ok.yml&quot;</span>, workflowText <span class="hljs-string">&quot;  pull_request:&quot;</span> blockGuard <span class="hljs-string">&quot;[self-hosted, sagefs-local]&quot;</span> ]
<a id="L403"></a><span class="ln"> 403</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SelfHostedSafety</span>.breaches
<a id="L404"></a><span class="ln"> 404</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;the job excludes pull_request in its multi-line guard&quot;</span>
<a id="L405"></a><span class="ln"> 405</span>  
<a id="L406"></a><span class="ln"> 406</span>      testCase <span class="hljs-string">&quot;a hosted runner needs no guard&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L407"></a><span class="ln"> 407</span>        [ <span class="hljs-string">&quot;ok.yml&quot;</span>, workflowText <span class="hljs-string">&quot;  pull_request:&quot;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-string">&quot;ubuntu-latest&quot;</span> ]
<a id="L408"></a><span class="ln"> 408</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SelfHostedSafety</span>.breaches
<a id="L409"></a><span class="ln"> 409</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;nothing runs on this machine, so a fork PR is harmless&quot;</span>
<a id="L410"></a><span class="ln"> 410</span>  
<a id="L411"></a><span class="ln"> 411</span>      testCase <span class="hljs-string">&quot;a comment mentioning self-hosted is not a self-hosted job&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L412"></a><span class="ln"> 412</span>        [ <span class="hljs-string">&quot;ok.yml&quot;</span>, workflowText <span class="hljs-string">&quot;  pull_request:&quot;</span> <span class="hljs-string">&quot;    # self-hosted was considered here&quot;</span> <span class="hljs-string">&quot;ubuntu-latest&quot;</span> ]
<a id="L413"></a><span class="ln"> 413</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SelfHostedSafety</span>.breaches
<a id="L414"></a><span class="ln"> 414</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;only the job&#39;s own runs-on decides where it runs&quot;</span>
<a id="L415"></a><span class="ln"> 415</span>    ]
<a id="L416"></a><span class="ln"> 416</span>  
<a id="L417"></a><span class="ln"> 417</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L418"></a><span class="ln"> 418</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L419"></a><span class="ln"> 419</span>    <span class="hljs-keyword">let</span> ratchet (test<span class="hljs-symbol">:</span> <span class="hljs-title">Test</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">Ratchet</span>.register <span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">Ratchet</span>.<span class="hljs-title">Invariant</span> test
<a id="L420"></a><span class="ln"> 420</span>    testList <span class="hljs-string">&quot;TrustSignal&quot;</span> [ verdictTests; ratchet ciWiringTests; ratchet frameworkTierTests; ratchet buildScriptTests; ratchet selfHostedSafetyTests ]
<a id="L421"></a><span class="ln"> 421</span>  
</pre></body></html>