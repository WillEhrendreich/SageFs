<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Simulation/DeltaRouteInvariants.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Simulation/DeltaRouteInvariants.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Simulation</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">MetadataDelta</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Simulation</span>.<span class="hljs-title">DeltaRouteSim</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Named invariants over a drained `DeltaRouteSim.Trace`. Same stable-id / `Holds`-vs-`Violated` shape as the other</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// simulations.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DeltaRouteInvariants</span> <span class="hljs-symbol">=</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L13"></a><span class="ln">  13</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Holds</span>
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Violated</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L17"></a><span class="ln">  17</span>      { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> string
<a id="L18"></a><span class="ln">  18</span>        <span class="hljs-title">Description</span><span class="hljs-symbol">:</span> string
<a id="L19"></a><span class="ln">  19</span>        <span class="hljs-title">Check</span><span class="hljs-symbol">:</span> <span class="hljs-title">Trace</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span> }
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> replay (t<span class="hljs-symbol">:</span> <span class="hljs-title">Trace</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;seed=%d, rude=%A, ops=%A&quot;</span> t.<span class="hljs-title">Scenario</span>.<span class="hljs-title">Seed</span> t.<span class="hljs-title">Scenario</span>.<span class="hljs-title">Rude</span> t.<span class="hljs-title">Scenario</span>.<span class="hljs-title">Ops</span>
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-comment">/// The first step where `bad` says the step is wrong, as a violation naming the step, the op and what was seen.</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> firstBadStep (t<span class="hljs-symbol">:</span> <span class="hljs-title">Trace</span>) (bad<span class="hljs-symbol">:</span> <span class="hljs-title">StepRecord</span> <span class="hljs-symbol">-&gt;</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>      t.<span class="hljs-title">Steps</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L27"></a><span class="ln">  27</span>        bad s <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> why <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;step %d (%A): %s (%s)&quot;</span> s.<span class="hljs-title">Index</span> s.<span class="hljs-title">Op</span> why (replay t)))
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">function</span>
<a id="L29"></a><span class="ln">  29</span>         <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> message <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Violated</span> message
<a id="L30"></a><span class="ln">  30</span>         <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Holds</span>
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// never-patched-with-a-stale-baseline: a delta is applied only to the module it was computed for, from the build</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// that module runs. Applied to anything else, the runtime reads it against metadata that is not the delta&#39;s own, and</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// the process runs a mix of two builds nobody wrote.</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">let</span> neverPatchedWithAStaleBaseline <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;never-patched-with-a-stale-baseline&quot;</span>
<a id="L37"></a><span class="ln">  37</span>        <span class="hljs-title">Description</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;A delta is applied only to the module it was prepared for, and only when it was computed against the build that module runs.&quot;</span>
<a id="L38"></a><span class="ln">  38</span>        <span class="hljs-title">Check</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L39"></a><span class="ln">  39</span>          <span class="hljs-keyword">match</span> t.<span class="hljs-title">Applications</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a.<span class="hljs-title">Basis</span> <span class="hljs-symbol">&lt;&gt;</span> a.<span class="hljs-title">ProcessRan</span> <span class="hljs-symbol">||</span> a.<span class="hljs-title">PreparedFor</span> <span class="hljs-symbol">&lt;&gt;</span> a.<span class="hljs-title">RanIn</span>) <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Holds</span>
<a id="L41"></a><span class="ln">  41</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> a <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>            <span class="hljs-title">Outcome</span>.<span class="hljs-title">Violated</span>(
<a id="L43"></a><span class="ln">  43</span>              sprintf <span class="hljs-string">&quot;save %d was computed against build %d for module %d and applied to a process running build %d in module %d (%s)&quot;</span>
<a id="L44"></a><span class="ln">  44</span>                a.<span class="hljs-title">Save</span> a.<span class="hljs-title">Basis</span> a.<span class="hljs-title">PreparedFor</span> a.<span class="hljs-title">ProcessRan</span> a.<span class="hljs-title">RanIn</span> (replay t)) }
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// a-failed-apply-restarts-not-lies: when the runtime refuses a delta the save says it restarts, and nothing is applied</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// to that process afterwards. The process may hold part of the delta, so a later one would be built on a state nobody knows.</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">let</span> aFailedApplyRestartsNotLies <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L49"></a><span class="ln">  49</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;a-failed-apply-restarts-not-lies&quot;</span>
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-title">Description</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;A delta the runtime refused is reported as a restart, and no delta is applied to that process after it.&quot;</span>
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-title">Check</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L52"></a><span class="ln">  52</span>          <span class="hljs-keyword">match</span> t.<span class="hljs-title">Applications</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> a.<span class="hljs-title">ProcessWasBroken</span>) <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> a <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>            <span class="hljs-title">Outcome</span>.<span class="hljs-title">Violated</span>(sprintf <span class="hljs-string">&quot;save %d was applied to a process a delta had already failed in (%s)&quot;</span> a.<span class="hljs-title">Save</span> (replay t))
<a id="L55"></a><span class="ln">  55</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L56"></a><span class="ln">  56</span>            firstBadStep t (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L57"></a><span class="ln">  57</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">RuntimeRefused</span>, s.<span class="hljs-title">Said</span> <span class="hljs-keyword">with</span>
<a id="L58"></a><span class="ln">  58</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Said</span>.<span class="hljs-title">Restarted</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L59"></a><span class="ln">  59</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, said <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;the runtime refused the delta and the save said %A&quot;</span> said)
<a id="L60"></a><span class="ln">  60</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) }
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// chain-never-forks: where the route still tracks the module that runs, its chain is at exactly the number of deltas</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// that process has taken. Behind, a delta is applied twice; ahead, one is skipped; either way the next delta is</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// computed against a build the process does not run.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-keyword">let</span> chainNeverForks <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;chain-never-forks&quot;</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-title">Description</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;A chain that tracks the module that runs is at exactly the number of deltas the process has taken.&quot;</span>
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-title">Check</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>          firstBadStep t (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L70"></a><span class="ln">  70</span>            <span class="hljs-keyword">match</span> s.<span class="hljs-title">Observed</span>.<span class="hljs-title">Tracks</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">Truth</span>.<span class="hljs-title">Module</span>, s.<span class="hljs-title">Observed</span>.<span class="hljs-title">ChainGeneration</span> <span class="hljs-symbol">=</span> s.<span class="hljs-title">Truth</span>.<span class="hljs-title">Applied</span> <span class="hljs-keyword">with</span>
<a id="L71"></a><span class="ln">  71</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L72"></a><span class="ln">  72</span>              <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;the chain is at generation %d and the process has taken %d deltas&quot;</span> s.<span class="hljs-title">Observed</span>.<span class="hljs-title">ChainGeneration</span> s.<span class="hljs-title">Truth</span>.<span class="hljs-title">Applied</span>)
<a id="L73"></a><span class="ln">  73</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">true</span>
<a id="L74"></a><span class="ln">  74</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) }
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">/// patched-means-the-process-runs-it: a save that says patched left the process running the build it was made from.</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-keyword">let</span> patchedMeansTheProcessRunsIt <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L78"></a><span class="ln">  78</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;patched-means-the-process-runs-it&quot;</span>
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-title">Description</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;A save that says it was patched left the process running the version it said.&quot;</span>
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-title">Check</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L81"></a><span class="ln">  81</span>          firstBadStep t (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L82"></a><span class="ln">  82</span>            <span class="hljs-keyword">match</span> s.<span class="hljs-title">Said</span> <span class="hljs-keyword">with</span>
<a id="L83"></a><span class="ln">  83</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Said</span>.<span class="hljs-title">Patched</span>(_, target) <span class="hljs-keyword">when</span> s.<span class="hljs-title">Truth</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">&lt;&gt;</span> target <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;said patched to %d and the process runs %d&quot;</span> target s.<span class="hljs-title">Truth</span>.<span class="hljs-title">Running</span>)
<a id="L84"></a><span class="ln">  84</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) }
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// confirmed-only-after-the-new-body-ran: a patch is called live only once a call has entered the NEW body. A call that</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// was already running the old one and finished after the delta landed proves nothing.</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">let</span> confirmedOnlyAfterTheNewBodyRan <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;confirmed-only-after-the-new-body-ran&quot;</span>
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-title">Description</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;A patch is confirmed only when a call entered its new body after it landed.&quot;</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-title">Check</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L92"></a><span class="ln">  92</span>          firstBadStep t (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L93"></a><span class="ln">  93</span>            <span class="hljs-keyword">match</span> s.<span class="hljs-title">Said</span> <span class="hljs-keyword">with</span>
<a id="L94"></a><span class="ln">  94</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Said</span>.<span class="hljs-title">Confirmed</span>(save, target) <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Set</span>.contains target s.<span class="hljs-title">Truth</span>.<span class="hljs-title">Ran</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>              <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;save %d was confirmed for version %d and no call has entered that body&quot;</span> save target)
<a id="L96"></a><span class="ln">  96</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) }
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// a-refused-edit-is-never-applied: a version the emitter cannot carry never reaches the runtime.</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">let</span> aRefusedEditIsNeverApplied <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> <span class="hljs-symbol">=</span>
<a id="L100"></a><span class="ln"> 100</span>      { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;a-refused-edit-is-never-applied&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-title">Description</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;A version the emitter refused is never handed to the runtime.&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-title">Check</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L103"></a><span class="ln"> 103</span>          <span class="hljs-keyword">match</span> t.<span class="hljs-title">Applications</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> a <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.contains a.<span class="hljs-title">Target</span> t.<span class="hljs-title">Scenario</span>.<span class="hljs-title">Rude</span>) <span class="hljs-keyword">with</span>
<a id="L104"></a><span class="ln"> 104</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Holds</span>
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> a <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Violated</span>(sprintf <span class="hljs-string">&quot;save %d applied version %d, which the emitter refuses (%s)&quot;</span> a.<span class="hljs-title">Save</span> a.<span class="hljs-title">Target</span> (replay t)) }
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">Invariant</span> list <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>      [ neverPatchedWithAStaleBaseline
<a id="L109"></a><span class="ln"> 109</span>        aFailedApplyRestartsNotLies
<a id="L110"></a><span class="ln"> 110</span>        chainNeverForks
<a id="L111"></a><span class="ln"> 111</span>        patchedMeansTheProcessRunsIt
<a id="L112"></a><span class="ln"> 112</span>        confirmedOnlyAfterTheNewBodyRan
<a id="L113"></a><span class="ln"> 113</span>        aRefusedEditIsNeverApplied ]
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// The invariants that failed for a trace, if any (id, message).</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> violations (t<span class="hljs-symbol">:</span> <span class="hljs-title">Trace</span>) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      all
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> inv <span class="hljs-symbol">-&gt;</span>
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-keyword">match</span> inv.<span class="hljs-title">Check</span> t <span class="hljs-keyword">with</span>
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Holds</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Violated</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(inv.<span class="hljs-title">Id</span>, msg))
<a id="L122"></a><span class="ln"> 122</span>  
</pre></body></html>