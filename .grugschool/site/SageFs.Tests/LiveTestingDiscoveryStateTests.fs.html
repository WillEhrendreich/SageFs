<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/LiveTestingDiscoveryStateTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/LiveTestingDiscoveryStateTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">LiveTestingDiscoveryStateTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">McpTools</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">LiveTestingTestHelpers</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> mkCtxWithState (state<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">McpContext</span> <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-keyword">let</span> diagEvent <span class="hljs-symbol">=</span> <span class="hljs-title">Event</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Features</span>.<span class="hljs-title">DiagnosticsStore</span>.<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span>()
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-keyword">let</span> model <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-keyword">let</span> initial <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsModel</span>.initial()
<a id="L17"></a><span class="ln">  17</span>      { initial <span class="hljs-keyword">with</span>
<a id="L18"></a><span class="ln">  18</span>          <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { initial.<span class="hljs-title">LiveTesting</span> <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> state } }
<a id="L19"></a><span class="ln">  19</span>    { <span class="hljs-title">FrictionStore</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-title">DiagnosticsChanged</span> <span class="hljs-symbol">=</span> diagEvent.<span class="hljs-title">Publish</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-title">StateChanged</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">SessionOps</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionManagementOps</span>.stub
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-title">SessionMap</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>()
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-title">McpPort</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-title">Dispatch</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> ignore
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-title">GetElmModel</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> model)
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-title">GetElmRegions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-title">GetWarmupContext</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-title">GetFeatureState</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">RecordEval</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-title">ActivityTracker</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">AgentActivityTracker</span>.create()
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-title">LiveBindings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-title">CohortSupport</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">CohortOwners</span>.<span class="hljs-title">Wiring</span>.<span class="hljs-title">Unwired</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">GetDaemonHealth</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-title">GetProcessTelemetry</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span> }
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> jsonBoolField (fieldName<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>    root.<span class="hljs-title">GetProperty</span>(fieldName).<span class="hljs-title">GetBoolean</span>()
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> jsonStringField (fieldName<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>    root.<span class="hljs-title">GetProperty</span>(fieldName).<span class="hljs-title">GetString</span>()
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> jsonStringArrayField (fieldName<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>    root.<span class="hljs-title">GetProperty</span>(fieldName).<span class="hljs-title">EnumerateArray</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> v <span class="hljs-symbol">-&gt;</span> v.<span class="hljs-title">GetString</span>()) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toArray
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>    testList <span class="hljs-string">&quot;Live testing discovery state&quot;</span> [
<a id="L48"></a><span class="ln">  48</span>      test <span class="hljs-string">&quot;inactive state is disabled&quot;</span> {
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-title">LiveTestState</span>.empty
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestState</span>.discoveryState
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;inactive state should be disabled&quot;</span> <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Disabled</span>
<a id="L52"></a><span class="ln">  52</span>      }
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>      test <span class="hljs-string">&quot;active state with no discovery timestamp is discovering&quot;</span> {
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> }
<a id="L56"></a><span class="ln">  56</span>        state
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestState</span>.discoveryState
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;active state should report discovery in progress before first discovery event&quot;</span> <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Discovering</span>
<a id="L59"></a><span class="ln">  59</span>      }
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>      test <span class="hljs-string">&quot;active state with zero tests after discovery is ready_zero_tests&quot;</span> {
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L64"></a><span class="ln">  64</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L65"></a><span class="ln">  65</span>              <span class="hljs-title">LastDiscoveryTime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span> }
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>        state
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestState</span>.discoveryState
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;active state should distinguish zero discovered tests after discovery ran&quot;</span> <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyZeroTests</span>
<a id="L70"></a><span class="ln">  70</span>      }
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>      test <span class="hljs-string">&quot;active state with discovered tests is ready_with_tests&quot;</span> {
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-keyword">let</span> testCase <span class="hljs-symbol">=</span> mkTestCase <span class="hljs-string">&quot;sample test&quot;</span> <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L76"></a><span class="ln">  76</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L77"></a><span class="ln">  77</span>              <span class="hljs-title">DiscoveredTests</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> testCase <span class="hljs-symbol">|</span>] }
<a id="L78"></a><span class="ln">  78</span>  
<a id="L79"></a><span class="ln">  79</span>        state
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestState</span>.discoveryState
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;discovered tests should surface a ready_with_tests state&quot;</span> (<span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyWithTests</span> <span class="hljs-number">1</span>)
<a id="L82"></a><span class="ln">  82</span>      }
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>      test <span class="hljs-string">&quot;wire values are stable&quot;</span> {
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-keyword">let</span> cases <span class="hljs-symbol">=</span>
<a id="L86"></a><span class="ln">  86</span>          [ <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Disabled</span>, <span class="hljs-string">&quot;disabled&quot;</span>
<a id="L87"></a><span class="ln">  87</span>            <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Discovering</span>, <span class="hljs-string">&quot;discovering&quot;</span>
<a id="L88"></a><span class="ln">  88</span>            <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyZeroTests</span>, <span class="hljs-string">&quot;ready_zero_tests&quot;</span>
<a id="L89"></a><span class="ln">  89</span>            <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyWithTests</span> <span class="hljs-number">2</span>, <span class="hljs-string">&quot;ready_with_tests&quot;</span> ]
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-keyword">for</span> discoveryState, expected <span class="hljs-keyword">in</span> cases <span class="hljs-keyword">do</span>
<a id="L92"></a><span class="ln">  92</span>          discoveryState
<a id="L93"></a><span class="ln">  93</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestDiscoveryState</span>.toWireValue
<a id="L94"></a><span class="ln">  94</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal (sprintf <span class="hljs-string">&quot;wire value should be pinned for %A&quot;</span> discoveryState) expected
<a id="L95"></a><span class="ln">  95</span>      }
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>      test <span class="hljs-string">&quot;discovering hint stays generic without state context&quot;</span> {
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Discovering</span>
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestDiscoveryState</span>.hint
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;generic discovery hint should not assume priming is required&quot;</span> <span class="hljs-string">&quot;Live testing is active and discovery is still in progress.&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>      }
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>      test <span class="hljs-string">&quot;zero-test discovery hint is actionable, not a dead-end (roast UX-2)&quot;</span> {
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-comment">// &#39;Live testing completed discovery but found zero tests.&#39; with no cause</span>
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-comment">// and no next step is a dead-end. The hint must name likely causes and a</span>
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-comment">// concrete recovery action so a stuck user can get unstuck.</span>
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-keyword">let</span> hint <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestDiscoveryState</span>.hint <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyZeroTests</span>
<a id="L108"></a><span class="ln"> 108</span>        hint
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;zero-test hint must name the rebuild/reload recovery action&quot;</span> <span class="hljs-string">&quot;hard_reset_fsi_session&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>        hint
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;zero-test hint must name the supported frameworks so the user can check their project&quot;</span> <span class="hljs-string">&quot;Expecto&quot;</span>
<a id="L112"></a><span class="ln"> 112</span>      }
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>      test <span class="hljs-string">&quot;WHY — the zero-test hint gives a person a route to the rebuild, because hard_reset_fsi_session is a tool only an agent can call&quot;</span> {
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-keyword">let</span> hint <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestDiscoveryState</span>.hint <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyZeroTests</span>
<a id="L116"></a><span class="ln"> 116</span>        [ <span class="hljs-string">&quot;the dashboard control&quot;</span>, <span class="hljs-string">&quot;Hard Reset button in the dashboard&quot;</span>
<a id="L117"></a><span class="ln"> 117</span>          <span class="hljs-string">&quot;the VS Code command&quot;</span>, <span class="hljs-string">&quot;SageFs: Hard Reset (Rebuild)&quot;</span>
<a id="L118"></a><span class="ln"> 118</span>          <span class="hljs-string">&quot;the Neovim command&quot;</span>, <span class="hljs-string">&quot;:SageFsHardReset&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>          <span class="hljs-string">&quot;the agent&#39;s tool&quot;</span>, <span class="hljs-string">&quot;hard_reset_fsi_session&quot;</span> ]
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> (route, name) <span class="hljs-symbol">-&gt;</span> hint <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains (sprintf <span class="hljs-string">&quot;names %s&quot;</span> route) name)
<a id="L121"></a><span class="ln"> 121</span>      }
<a id="L122"></a><span class="ln"> 122</span>  
<a id="L123"></a><span class="ln"> 123</span>      test <span class="hljs-string">&quot;WHY — no live-testing discovery hint carries an em dash&quot;</span> {
<a id="L124"></a><span class="ln"> 124</span>        [ <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Disabled</span>
<a id="L125"></a><span class="ln"> 125</span>          <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">Discovering</span>
<a id="L126"></a><span class="ln"> 126</span>          <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyZeroTests</span>
<a id="L127"></a><span class="ln"> 127</span>          <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyWithTests</span> <span class="hljs-number">3</span> ]
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> state <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">LiveTestDiscoveryState</span>.hint state).<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;—&quot;</span>)
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;a hint with an em dash reads as machine-made&quot;</span>
<a id="L130"></a><span class="ln"> 130</span>      }
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>      test <span class="hljs-string">&quot;active state with queued discovery does not require priming eval&quot;</span> {
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L135"></a><span class="ln"> 135</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L136"></a><span class="ln"> 136</span>              <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.ofList [ <span class="hljs-string">&quot;session-1&quot;</span>, <span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">InProgress</span> ] }
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>        state
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestState</span>.requiresPrimingEval
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;queued discovery should clear the priming requirement&quot;</span>
<a id="L141"></a><span class="ln"> 141</span>      }
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>      test <span class="hljs-string">&quot;zero-test discovery completion bumps the discovery generation&quot;</span> {
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-comment">// Phase 3 RED: a completed zero-test discovery must be observable —</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-comment">// the model must reach ReadyZeroTests AND carry a monotonic</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-comment">// DiscoveryGeneration so clients can reject stale snapshots.</span>
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-keyword">let</span> initial <span class="hljs-symbol">=</span> { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> }
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-keyword">let</span> model <span class="hljs-symbol">=</span>
<a id="L149"></a><span class="ln"> 149</span>          { (<span class="hljs-title">SageFsModel</span>.initial()) <span class="hljs-keyword">with</span>
<a id="L150"></a><span class="ln"> 150</span>              <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { (<span class="hljs-title">SageFsModel</span>.initial()).<span class="hljs-title">LiveTesting</span> <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> initial } }
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-keyword">let</span> model&#39;, _ <span class="hljs-symbol">=</span>
<a id="L152"></a><span class="ln"> 152</span>          <span class="hljs-title">SageFsUpdate</span>.update
<a id="L153"></a><span class="ln"> 153</span>            (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestsDiscovered</span> (<span class="hljs-string">&quot;session-zero&quot;</span>, [<span class="hljs-symbol">||</span>])))
<a id="L154"></a><span class="ln"> 154</span>            model
<a id="L155"></a><span class="ln"> 155</span>  
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> model&#39;.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>
<a id="L157"></a><span class="ln"> 157</span>        state
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">LiveTestState</span>.discoveryState
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;zero-test discovery should surface ready_zero_tests&quot;</span> <span class="hljs-title">LiveTestDiscoveryState</span>.<span class="hljs-title">ReadyZeroTests</span>
<a id="L160"></a><span class="ln"> 160</span>        state.<span class="hljs-title">DiscoveryGeneration</span>
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;zero-test discovery should bump the generation to 1&quot;</span> <span class="hljs-number">1L</span>
<a id="L162"></a><span class="ln"> 162</span>      }
<a id="L163"></a><span class="ln"> 163</span>  
<a id="L164"></a><span class="ln"> 164</span>      test <span class="hljs-string">&quot;re-discovery replaces the session&#39;s prior tests and bumps generation again&quot;</span> {
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-comment">// Phase 3 RED: discovery is REPLACEMENT state — a re-discovery that</span>
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-comment">// removed renamed/deleted tests must be observable via a new generation.</span>
<a id="L167"></a><span class="ln"> 167</span>        <span class="hljs-keyword">let</span> tc1 <span class="hljs-symbol">=</span> mkTestCase <span class="hljs-string">&quot;Old.Tests.one&quot;</span> <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span>
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-keyword">let</span> tc2 <span class="hljs-symbol">=</span> mkTestCase <span class="hljs-string">&quot;New.Tests.two&quot;</span> <span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span> <span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-keyword">let</span> initial <span class="hljs-symbol">=</span> { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> }
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-keyword">let</span> baseModel <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>          { (<span class="hljs-title">SageFsModel</span>.initial()) <span class="hljs-keyword">with</span>
<a id="L172"></a><span class="ln"> 172</span>              <span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">=</span> { (<span class="hljs-title">SageFsModel</span>.initial()).<span class="hljs-title">LiveTesting</span> <span class="hljs-keyword">with</span> <span class="hljs-title">TestState</span> <span class="hljs-symbol">=</span> initial } }
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>        <span class="hljs-keyword">let</span> afterFirst, _ <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>          <span class="hljs-title">SageFsUpdate</span>.update
<a id="L176"></a><span class="ln"> 176</span>            (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestsDiscovered</span> (<span class="hljs-string">&quot;session-r&quot;</span>, [<span class="hljs-symbol">|</span> tc1 <span class="hljs-symbol">|</span>])))
<a id="L177"></a><span class="ln"> 177</span>            baseModel
<a id="L178"></a><span class="ln"> 178</span>        afterFirst.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>.<span class="hljs-title">DiscoveryGeneration</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;first discovery should bump generation to 1&quot;</span> <span class="hljs-number">1L</span>
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-comment">// Re-discover with a renamed test — the old test must be swept.</span>
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-keyword">let</span> afterSecond, _ <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>          <span class="hljs-title">SageFsUpdate</span>.update
<a id="L184"></a><span class="ln"> 184</span>            (<span class="hljs-title">SageFsMsg</span>.<span class="hljs-title">Event</span> (<span class="hljs-title">TuiEvent</span>.<span class="hljs-title">TestsDiscovered</span> (<span class="hljs-string">&quot;session-r&quot;</span>, [<span class="hljs-symbol">|</span> tc2 <span class="hljs-symbol">|</span>])))
<a id="L185"></a><span class="ln"> 185</span>            afterFirst
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> afterSecond.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestState</span>
<a id="L187"></a><span class="ln"> 187</span>        state.<span class="hljs-title">DiscoveryGeneration</span>
<a id="L188"></a><span class="ln"> 188</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;re-discovery should bump generation to 2&quot;</span> <span class="hljs-number">2L</span>
<a id="L189"></a><span class="ln"> 189</span>        state.<span class="hljs-title">DiscoveredTests</span>
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">FullName</span>)
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;re-discovery must replace (sweep absent) rather than merge&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;New.Tests.two&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L192"></a><span class="ln"> 192</span>      }
<a id="L193"></a><span class="ln"> 193</span>    ]
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L196"></a><span class="ln"> 196</span>  <span class="hljs-keyword">let</span> mcpDiscoverySemanticsTests <span class="hljs-symbol">=</span>
<a id="L197"></a><span class="ln"> 197</span>    testList <span class="hljs-string">&quot;Live testing MCP discovery semantics&quot;</span> [
<a id="L198"></a><span class="ln"> 198</span>      testTask <span class="hljs-string">&quot;enable_live_testing explains automatic async cold-start discovery&quot;</span> {
<a id="L199"></a><span class="ln"> 199</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState <span class="hljs-title">LiveTestState</span>.empty
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> response <span class="hljs-symbol">=</span> setLiveTesting ctx <span class="hljs-literal">true</span>
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>        response <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;enable should point callers at the status route, which is the one that exists&quot;</span> <span class="hljs-string">&quot;/api/live-testing/status&quot;</span>
<a id="L204"></a><span class="ln"> 204</span>        response.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;get_live_test_status&quot;</span>)
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;enable must not name a tool the daemon does not register (there is no get_live_test_status)&quot;</span>
<a id="L206"></a><span class="ln"> 206</span>        response <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;enable should mention automatic initial discovery&quot;</span> <span class="hljs-string">&quot;Initial discovery&quot;</span>
<a id="L207"></a><span class="ln"> 207</span>        response.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;no-op eval&quot;</span>)
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;enable should no longer claim that callers must prime discovery with a no-op eval&quot;</span>
<a id="L209"></a><span class="ln"> 209</span>      }
<a id="L210"></a><span class="ln"> 210</span>  
<a id="L211"></a><span class="ln"> 211</span>      testTask <span class="hljs-string">&quot;get_live_test_status reports pending discovery without eval priming&quot;</span> {
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> }
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState state
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getLiveTestStatus ctx <span class="hljs-string">&quot;copilot&quot;</span> <span class="hljs-title">None</span>
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L219"></a><span class="ln"> 219</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryState&quot;</span>
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;cold active session should still be discovering&quot;</span> <span class="hljs-string">&quot;discovering&quot;</span>
<a id="L221"></a><span class="ln"> 221</span>        root <span class="hljs-symbol">|&gt;</span> jsonBoolField <span class="hljs-string">&quot;DiscoveryRequiresEval&quot;</span>
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;cold active session should no longer require eval priming&quot;</span>
<a id="L223"></a><span class="ln"> 223</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryHint&quot;</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status hint should stay generic while discovery is pending&quot;</span> <span class="hljs-string">&quot;Live testing is active and discovery is still in progress.&quot;</span>
<a id="L225"></a><span class="ln"> 225</span>      }
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>      testTask <span class="hljs-string">&quot;get_live_test_status clears the priming requirement once discovery is queued&quot;</span> {
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L229"></a><span class="ln"> 229</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L230"></a><span class="ln"> 230</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L231"></a><span class="ln"> 231</span>              <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.ofList [ <span class="hljs-string">&quot;session-1&quot;</span>, <span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">InProgress</span> ] }
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState state
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getLiveTestStatus ctx <span class="hljs-string">&quot;copilot&quot;</span> <span class="hljs-title">None</span>
<a id="L235"></a><span class="ln"> 235</span>  
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L238"></a><span class="ln"> 238</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryState&quot;</span>
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;queued discovery should still report discovering&quot;</span> <span class="hljs-string">&quot;discovering&quot;</span>
<a id="L240"></a><span class="ln"> 240</span>        root <span class="hljs-symbol">|&gt;</span> jsonBoolField <span class="hljs-string">&quot;DiscoveryRequiresEval&quot;</span>
<a id="L241"></a><span class="ln"> 241</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;queued discovery should not require a priming eval&quot;</span>
<a id="L242"></a><span class="ln"> 242</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryHint&quot;</span>
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> hint <span class="hljs-symbol">-&gt;</span> hint.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;no-op eval&quot;</span>)
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;queued discovery hint should no longer mention no-op eval priming&quot;</span>
<a id="L245"></a><span class="ln"> 245</span>      }
<a id="L246"></a><span class="ln"> 246</span>  
<a id="L247"></a><span class="ln"> 247</span>      testTask <span class="hljs-string">&quot;get_test_trace reports pending discovery without eval priming&quot;</span> {
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span> <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span> }
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState state
<a id="L250"></a><span class="ln"> 250</span>  
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getTestTrace ctx
<a id="L252"></a><span class="ln"> 252</span>  
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L255"></a><span class="ln"> 255</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryState&quot;</span>
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;trace should report discovery in progress&quot;</span> <span class="hljs-string">&quot;discovering&quot;</span>
<a id="L257"></a><span class="ln"> 257</span>        root <span class="hljs-symbol">|&gt;</span> jsonBoolField <span class="hljs-string">&quot;DiscoveryRequiresEval&quot;</span>
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;trace should no longer surface priming requirement&quot;</span>
<a id="L259"></a><span class="ln"> 259</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryHint&quot;</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;trace hint should stay generic while discovery is pending&quot;</span> <span class="hljs-string">&quot;Live testing is active and discovery is still in progress.&quot;</span>
<a id="L261"></a><span class="ln"> 261</span>      }
<a id="L262"></a><span class="ln"> 262</span>  
<a id="L263"></a><span class="ln"> 263</span>      testTask <span class="hljs-string">&quot;get_test_trace clears the priming requirement once discovery is queued&quot;</span> {
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L265"></a><span class="ln"> 265</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L266"></a><span class="ln"> 266</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L267"></a><span class="ln"> 267</span>              <span class="hljs-title">SessionDiscovery</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.ofList [ <span class="hljs-string">&quot;session-1&quot;</span>, <span class="hljs-title">DiscoveryProgress</span>.<span class="hljs-title">InProgress</span> ] }
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState state
<a id="L269"></a><span class="ln"> 269</span>  
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getTestTrace ctx
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L273"></a><span class="ln"> 273</span>        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L274"></a><span class="ln"> 274</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryState&quot;</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;trace should still report discovery in progress&quot;</span> <span class="hljs-string">&quot;discovering&quot;</span>
<a id="L276"></a><span class="ln"> 276</span>        root <span class="hljs-symbol">|&gt;</span> jsonBoolField <span class="hljs-string">&quot;DiscoveryRequiresEval&quot;</span>
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;trace should clear priming once discovery is queued&quot;</span>
<a id="L278"></a><span class="ln"> 278</span>        root <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;DiscoveryHint&quot;</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> hint <span class="hljs-symbol">-&gt;</span> hint.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;no-op eval&quot;</span>)
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;trace hint should no longer mention no-op eval when discovery is already queued&quot;</span>
<a id="L281"></a><span class="ln"> 281</span>      }
<a id="L282"></a><span class="ln"> 282</span>  
<a id="L283"></a><span class="ln"> 283</span>      testTask <span class="hljs-string">&quot;get_live_test_status surfaces the last decision so callers can see when a rerun was exact versus conservative&quot;</span> {
<a id="L284"></a><span class="ln"> 284</span>        <span class="hljs-keyword">let</span> decision <span class="hljs-symbol">=</span>
<a id="L285"></a><span class="ln"> 285</span>          <span class="hljs-title">LiveTestingDecision</span>.fromSelection
<a id="L286"></a><span class="ln"> 286</span>            (<span class="hljs-title">RerunCause</span>.<span class="hljs-title">FileSaved</span> <span class="hljs-string">&quot;src/Module.fs&quot;</span>)
<a id="L287"></a><span class="ln"> 287</span>            <span class="hljs-title">SelectionPrecision</span>.<span class="hljs-title">ConservativeFallback</span>
<a id="L288"></a><span class="ln"> 288</span>            [ <span class="hljs-string">&quot;Module.add&quot;</span> ]
<a id="L289"></a><span class="ln"> 289</span>            [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Module.Tests.should_add&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L290"></a><span class="ln"> 290</span>            [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Architecture.Tests.should_hold&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L291"></a><span class="ln"> 291</span>            <span class="hljs-string">&quot;The dependency graph could not narrow this compiled-file change, so SageFs conservatively queued all discovered tests behind a rebuild.&quot;</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L293"></a><span class="ln"> 293</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L294"></a><span class="ln"> 294</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L295"></a><span class="ln"> 295</span>              <span class="hljs-title">LastDecision</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> decision }
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState state
<a id="L297"></a><span class="ln"> 297</span>  
<a id="L298"></a><span class="ln"> 298</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getLiveTestStatus ctx <span class="hljs-string">&quot;copilot&quot;</span> <span class="hljs-title">None</span>
<a id="L299"></a><span class="ln"> 299</span>  
<a id="L300"></a><span class="ln"> 300</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L301"></a><span class="ln"> 301</span>        <span class="hljs-keyword">try</span>
<a id="L302"></a><span class="ln"> 302</span>          <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L303"></a><span class="ln"> 303</span>          <span class="hljs-keyword">let</span> lastDecision <span class="hljs-symbol">=</span> root.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;LastDecision&quot;</span>)
<a id="L304"></a><span class="ln"> 304</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Precision&quot;</span>
<a id="L305"></a><span class="ln"> 305</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should expose fallback precision explicitly&quot;</span> <span class="hljs-string">&quot;conservative_fallback&quot;</span>
<a id="L306"></a><span class="ln"> 306</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Trust&quot;</span>
<a id="L307"></a><span class="ln"> 307</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should expose approximate trust explicitly&quot;</span> <span class="hljs-string">&quot;fresh_approximate&quot;</span>
<a id="L308"></a><span class="ln"> 308</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Cause&quot;</span>
<a id="L309"></a><span class="ln"> 309</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should expose the rerun cause&quot;</span> <span class="hljs-string">&quot;file_saved&quot;</span>
<a id="L310"></a><span class="ln"> 310</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;FilePath&quot;</span>
<a id="L311"></a><span class="ln"> 311</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should preserve the changed file path&quot;</span> <span class="hljs-string">&quot;src/Module.fs&quot;</span>
<a id="L312"></a><span class="ln"> 312</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringArrayField <span class="hljs-string">&quot;ChangedSymbols&quot;</span>
<a id="L313"></a><span class="ln"> 313</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should preserve changed symbols&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Module.add&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L314"></a><span class="ln"> 314</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringArrayField <span class="hljs-string">&quot;SelectedTests&quot;</span>
<a id="L315"></a><span class="ln"> 315</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should preserve selected tests&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Module.Tests.should_add&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L316"></a><span class="ln"> 316</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringArrayField <span class="hljs-string">&quot;DeferredTests&quot;</span>
<a id="L317"></a><span class="ln"> 317</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;status should preserve deferred tests&quot;</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Architecture.Tests.should_hold&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L318"></a><span class="ln"> 318</span>        <span class="hljs-keyword">finally</span>
<a id="L319"></a><span class="ln"> 319</span>          doc.<span class="hljs-title">Dispose</span>()
<a id="L320"></a><span class="ln"> 320</span>      }
<a id="L321"></a><span class="ln"> 321</span>  
<a id="L322"></a><span class="ln"> 322</span>      testTask <span class="hljs-string">&quot;get_test_trace surfaces the last decision so ambient status can explain why live testing stayed quiet&quot;</span> {
<a id="L323"></a><span class="ln"> 323</span>        <span class="hljs-keyword">let</span> decision <span class="hljs-symbol">=</span>
<a id="L324"></a><span class="ln"> 324</span>          <span class="hljs-title">LiveTestingDecision</span>.fromSelection
<a id="L325"></a><span class="ln"> 325</span>            (<span class="hljs-title">RerunCause</span>.<span class="hljs-title">KeystrokeBuffered</span> <span class="hljs-string">&quot;src/Architecture.fs&quot;</span>)
<a id="L326"></a><span class="ln"> 326</span>            <span class="hljs-title">SelectionPrecision</span>.<span class="hljs-title">SuppressedByPolicy</span>
<a id="L327"></a><span class="ln"> 327</span>            [ <span class="hljs-string">&quot;Architecture.Rule&quot;</span> ]
<a id="L328"></a><span class="ln"> 328</span>            [<span class="hljs-symbol">||</span>]
<a id="L329"></a><span class="ln"> 329</span>            [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Architecture.Tests.should_hold&quot;</span> <span class="hljs-symbol">|</span>]
<a id="L330"></a><span class="ln"> 330</span>            <span class="hljs-string">&quot;Affected tests were intentionally deferred by the current run policy, so ambient live testing stayed quiet on purpose.&quot;</span>
<a id="L331"></a><span class="ln"> 331</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span>
<a id="L332"></a><span class="ln"> 332</span>          { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L333"></a><span class="ln"> 333</span>              <span class="hljs-title">Activation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LiveTestingActivation</span>.<span class="hljs-title">Active</span>
<a id="L334"></a><span class="ln"> 334</span>              <span class="hljs-title">LastDecision</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> decision }
<a id="L335"></a><span class="ln"> 335</span>        <span class="hljs-keyword">let</span> ctx <span class="hljs-symbol">=</span> mkCtxWithState state
<a id="L336"></a><span class="ln"> 336</span>  
<a id="L337"></a><span class="ln"> 337</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> getTestTrace ctx
<a id="L338"></a><span class="ln"> 338</span>  
<a id="L339"></a><span class="ln"> 339</span>        <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L340"></a><span class="ln"> 340</span>        <span class="hljs-keyword">try</span>
<a id="L341"></a><span class="ln"> 341</span>          <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L342"></a><span class="ln"> 342</span>          <span class="hljs-keyword">let</span> lastDecision <span class="hljs-symbol">=</span> root.<span class="hljs-title">GetProperty</span>(<span class="hljs-string">&quot;LastDecision&quot;</span>)
<a id="L343"></a><span class="ln"> 343</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Precision&quot;</span>
<a id="L344"></a><span class="ln"> 344</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;trace should expose suppression precision&quot;</span> <span class="hljs-string">&quot;suppressed_by_policy&quot;</span>
<a id="L345"></a><span class="ln"> 345</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Trust&quot;</span>
<a id="L346"></a><span class="ln"> 346</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;trace should expose suppressed trust&quot;</span> <span class="hljs-string">&quot;suppressed&quot;</span>
<a id="L347"></a><span class="ln"> 347</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Cause&quot;</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;trace should expose buffered keystroke cause&quot;</span> <span class="hljs-string">&quot;keystroke_buffered&quot;</span>
<a id="L349"></a><span class="ln"> 349</span>          lastDecision <span class="hljs-symbol">|&gt;</span> jsonStringField <span class="hljs-string">&quot;Reason&quot;</span>
<a id="L350"></a><span class="ln"> 350</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;trace should preserve the human explanation&quot;</span> <span class="hljs-string">&quot;stayed quiet on purpose&quot;</span>
<a id="L351"></a><span class="ln"> 351</span>        <span class="hljs-keyword">finally</span>
<a id="L352"></a><span class="ln"> 352</span>          doc.<span class="hljs-title">Dispose</span>()
<a id="L353"></a><span class="ln"> 353</span>      }
<a id="L354"></a><span class="ln"> 354</span>    ]
<a id="L355"></a><span class="ln"> 355</span>  
</pre></body></html>