<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/LemScore/Types.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/LemScore/Types.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The closed vocabularies of the lemming harness. Every set is a union with one</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// exhaustive to-string, so a new case that is not named in the summary will not compile.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Types</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// How a run ended. Closed: nothing outside this set is ever written to summary.json.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L7"></a><span class="ln">   7</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Pass</span>
<a id="L8"></a><span class="ln">   8</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PassWithRecovery</span>
<a id="L9"></a><span class="ln">   9</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fail</span>
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Blocked</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Incomplete</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ProviderQuota</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MaxTurns</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HarnessError</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-keyword">let</span> toString (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">Outcome</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Pass</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Pass&quot;</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PassWithRecovery</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;PassWithRecovery&quot;</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Fail</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Fail&quot;</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Blocked</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Blocked&quot;</span>
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Incomplete</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Incomplete&quot;</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ProviderQuota</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ProviderQuota&quot;</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MaxTurns</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;MaxTurns&quot;</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HarnessError</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;HarnessError&quot;</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">Outcome</span> list <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>      [ <span class="hljs-title">Pass</span>; <span class="hljs-title">PassWithRecovery</span>; <span class="hljs-title">Fail</span>; <span class="hljs-title">Blocked</span>; <span class="hljs-title">Incomplete</span>; <span class="hljs-title">ProviderQuota</span>; <span class="hljs-title">MaxTurns</span>; <span class="hljs-title">HarnessError</span> ]
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> tryParse (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Outcome</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-keyword">match</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> toString o <span class="hljs-symbol">=</span> text) <span class="hljs-keyword">with</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> o <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> o
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;&#39;%s&#39; is not one of the outcomes: %s&quot;</span> text (all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toString <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>))
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// Where in the lemming&#39;s journey a thing went wrong.</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Stage</span> <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Preflight</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Isolation</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Registration</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Adoption</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCreate</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionWarmup</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Eval</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reload</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Tests</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Lease</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cleanup</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Budget</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ToolSurface</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Oracle</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Editor</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OtherTool</span>
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Stage</span> <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-keyword">let</span> toString (stage<span class="hljs-symbol">:</span> <span class="hljs-title">Stage</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-keyword">match</span> stage <span class="hljs-keyword">with</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Preflight</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Preflight&quot;</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Isolation</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Isolation&quot;</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Registration</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Registration&quot;</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Adoption</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Adoption&quot;</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCreate</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SessionCreate&quot;</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionWarmup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SessionWarmup&quot;</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Eval</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Eval&quot;</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Reload</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Reload&quot;</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Tests</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Tests&quot;</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Lease</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Lease&quot;</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Cleanup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Cleanup&quot;</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Budget</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Budget&quot;</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ToolSurface</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ToolSurface&quot;</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Oracle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Oracle&quot;</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Editor</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Editor&quot;</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OtherTool</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;OtherTool&quot;</span>
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-keyword">let</span> tryParse (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Stage</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">=</span>
<a id="L77"></a><span class="ln">  77</span>        [ <span class="hljs-title">Preflight</span>; <span class="hljs-title">Isolation</span>; <span class="hljs-title">Registration</span>; <span class="hljs-title">Adoption</span>; <span class="hljs-title">SessionCreate</span>; <span class="hljs-title">SessionWarmup</span>; <span class="hljs-title">Eval</span>; <span class="hljs-title">Reload</span>; <span class="hljs-title">Tests</span>
<a id="L78"></a><span class="ln">  78</span>          <span class="hljs-title">Lease</span>; <span class="hljs-title">Cleanup</span>; <span class="hljs-title">Budget</span>; <span class="hljs-title">ToolSurface</span>; <span class="hljs-title">Oracle</span>; <span class="hljs-title">Editor</span>; <span class="hljs-title">OtherTool</span> ]
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-keyword">match</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> toString s <span class="hljs-symbol">=</span> text) <span class="hljs-keyword">with</span>
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> s
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;&#39;%s&#39; is not a stage&quot;</span> text)
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// One place the lemming fell over: where, what it looked like, and the proof.</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FellOver</span> <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>    { <span class="hljs-title">Stage</span><span class="hljs-symbol">:</span> <span class="hljs-title">Stage</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-title">Symptom</span><span class="hljs-symbol">:</span> string
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-title">Evidence</span><span class="hljs-symbol">:</span> string }
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// What the harness&#39;s shared-daemon cleanup found and did. Closed.</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Cleanup</span> <span class="hljs-symbol">=</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Clean</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ResidueStopped</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CleanupFailed</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CleanupNotRun</span>
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Cleanup</span> <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">let</span> toString (cleanup<span class="hljs-symbol">:</span> <span class="hljs-title">Cleanup</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">match</span> cleanup <span class="hljs-keyword">with</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Clean</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;clean&quot;</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ResidueStopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;residue-stopped&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CleanupFailed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;failed&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CleanupNotRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;not-run&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> tryParse (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Cleanup</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>      [ <span class="hljs-title">Clean</span>; <span class="hljs-title">ResidueStopped</span>; <span class="hljs-title">CleanupFailed</span>; <span class="hljs-title">CleanupNotRun</span> ]
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> toString c <span class="hljs-symbol">=</span> text)
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">Ok</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;&#39;%s&#39; is not a cleanup result&quot;</span> text))
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-comment">/// What the oracle said, as run by the harness outside the sandbox.</span>
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OracleVerdict</span> <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OracleNotRun</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OraclePassed</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OracleFailed</span> <span class="hljs-keyword">of</span> exitCode<span class="hljs-symbol">:</span> int
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// How the lemming&#39;s own process ended.</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CmdcTeardown</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ExitedOnItsOwn</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">KilledByTimeout</span>
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CmdcTeardown</span> <span class="hljs-symbol">=</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-keyword">let</span> toString (t<span class="hljs-symbol">:</span> <span class="hljs-title">CmdcTeardown</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-keyword">match</span> t <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ExitedOnItsOwn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;exited&quot;</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">KilledByTimeout</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;killed-by-timeout&quot;</span>
<a id="L126"></a><span class="ln"> 126</span>  
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">/// Which harness drove the lemming.</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Harness</span> <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cmdc</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CmdcNvim</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CmdcVscode</span>
<a id="L132"></a><span class="ln"> 132</span>  
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Harness</span> <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> toString (h<span class="hljs-symbol">:</span> <span class="hljs-title">Harness</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-keyword">match</span> h <span class="hljs-keyword">with</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Cmdc</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;cmdc&quot;</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CmdcNvim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;cmdc-nvim&quot;</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CmdcVscode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;cmdc-vscode&quot;</span>
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-keyword">let</span> tryParse (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Harness</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L141"></a><span class="ln"> 141</span>      [ <span class="hljs-title">Cmdc</span>; <span class="hljs-title">CmdcNvim</span>; <span class="hljs-title">CmdcVscode</span> ]
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> h <span class="hljs-symbol">-&gt;</span> toString h <span class="hljs-symbol">=</span> text)
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">Ok</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;&#39;%s&#39; is not a harness (cmdc, cmdc-nvim, cmdc-vscode)&quot;</span> text))
<a id="L145"></a><span class="ln"> 145</span>  
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-comment">/// Command Code&#39;s documented headless exit codes (cmdc --help, &quot;exit 8 on cap-hit&quot;; the</span>
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">/// table lives in its cli.mjs). Named here so no magic number reaches the classifier.</span>
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CmdcExit</span> <span class="hljs-symbol">=</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">let</span> success <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-keyword">let</span> authError <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-keyword">let</span> rateLimited <span class="hljs-symbol">=</span> <span class="hljs-number">5</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-keyword">let</span> connectionError <span class="hljs-symbol">=</span> <span class="hljs-number">6</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-keyword">let</span> serverError <span class="hljs-symbol">=</span> <span class="hljs-number">7</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-keyword">let</span> maxTurns <span class="hljs-symbol">=</span> <span class="hljs-number">8</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-keyword">let</span> insufficientCredits <span class="hljs-symbol">=</span> <span class="hljs-number">10</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// `timeout(1)` exits 124 on its time limit and 137 when it had to send SIGKILL.</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-keyword">let</span> timeoutExits <span class="hljs-symbol">=</span> [ <span class="hljs-number">124</span>; <span class="hljs-number">137</span> ]
<a id="L158"></a><span class="ln"> 158</span>  
</pre></body></html>