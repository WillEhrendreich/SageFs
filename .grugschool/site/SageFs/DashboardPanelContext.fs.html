<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DashboardPanelContext.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DashboardPanelContext.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Which dashboard panels follow the viewer&#39;s context, and what a panel that is not drawn says.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// Pure domain: no Falco, no HTML, no HTTP. `DashboardTypes.PanelVisibility.apply` draws the</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// outcome; this file only decides it.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Every panel is in exactly one of three states for any set of facts: `Shown`, `Hidden` (it</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// leaves a one-line reason where it would have been, and the next step when there is one) or</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// `Quiet` (it has nothing to report, which is also a decision a test can read).</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardPanelContext</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// The routes a panel&#39;s next step posts to. One literal each, so the endpoint list and the</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// button that posts to it cannot name different paths.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DashboardRoutes</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">LiveTestingEnable</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/dashboard/live-testing/enable&quot;</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">LiveTestingDisable</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/dashboard/live-testing/disable&quot;</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-comment">/// The cohort panel&#39;s Seat button: `?member=&lt;member id&gt;`.</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">CohortSeat</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/dashboard/cohort/seat&quot;</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// The Panels menu&#39;s buttons: `?e=&lt;workflow&gt;/&lt;edit&gt;` (`BookEdit.token`).</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>] <span class="hljs-title">PaneLayoutEdit</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/dashboard/layout&quot;</span>
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// Every panel that follows the viewer&#39;s context.</span>
<a id="L24"></a><span class="ln">  24</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ContextPanel</span> <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HotReload</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTesting</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// The cohort panel and its lanes, together.</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Friction</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Diagnostics</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FailureNarratives</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Alarms</span>
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ContextPanel</span> <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// One entry per case. `decisionsCoverEveryPanel` pins that this list has no gap.</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">ContextPanel</span> list <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>      [ <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">HotReload</span>
<a id="L39"></a><span class="ln">  39</span>        <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">LiveTesting</span>
<a id="L40"></a><span class="ln">  40</span>        <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Cohort</span>
<a id="L41"></a><span class="ln">  41</span>        <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Friction</span>
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Diagnostics</span>
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">FailureNarratives</span>
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Alarms</span> ]
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// The name a sentence uses for the panel.</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">let</span> sentenceName (panel<span class="hljs-symbol">:</span> <span class="hljs-title">ContextPanel</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">match</span> panel <span class="hljs-keyword">with</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">HotReload</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Hot reload&quot;</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Live testing&quot;</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Cohort</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Cohort&quot;</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Friction</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Friction reports&quot;</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">FailureNarratives</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Failing tests&quot;</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Alarms</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Alarms&quot;</span>
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// What the viewed session is doing, as far as panel visibility cares.</span>
<a id="L58"></a><span class="ln">  58</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ViewedSession</span> <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSession</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Viewing</span> <span class="hljs-keyword">of</span> workflow<span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span> <span class="hljs-symbol">*</span> liveTesting<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// Whether a cohort is running right now: members actually present, never just rows sitting in</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// the ledger. A cohort with nobody present can still hold history another agent can trip on:</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// a claim whose holder left waits for a conductor to reassign it, and a landing stays on record.</span>
<a id="L66"></a><span class="ln">  66</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CohortPresence</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoActiveMembers</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OnlyHistory</span> <span class="hljs-keyword">of</span> orphanedClaims<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> landings<span class="hljs-symbol">:</span> int
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveMembers</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CohortPresence</span> <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-keyword">let</span> plural(n<span class="hljs-symbol">:</span> int) (one<span class="hljs-symbol">:</span> string) (many<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-keyword">match</span> n <span class="hljs-keyword">with</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;1 %s&quot;</span> one
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d %s&quot;</span> n many
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// What the cohort panel&#39;s header says about a cohort with nobody present.</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-keyword">let</span> historyLine (orphanedClaims<span class="hljs-symbol">:</span> int) (landings<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-keyword">let</span> remains <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>        [ <span class="hljs-keyword">match</span> orphanedClaims <span class="hljs-keyword">with</span>
<a id="L82"></a><span class="ln">  82</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L83"></a><span class="ln">  83</span>          <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> sprintf <span class="hljs-string">&quot;%s %s&quot;</span> (plural n <span class="hljs-string">&quot;orphaned claim&quot;</span> <span class="hljs-string">&quot;orphaned claims&quot;</span>) (<span class="hljs-keyword">match</span> n <span class="hljs-keyword">with</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;remains&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;remain&quot;</span>)
<a id="L84"></a><span class="ln">  84</span>          <span class="hljs-keyword">match</span> landings <span class="hljs-keyword">with</span>
<a id="L85"></a><span class="ln">  85</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> sprintf <span class="hljs-string">&quot;%s on record&quot;</span> (plural n <span class="hljs-string">&quot;landing&quot;</span> <span class="hljs-string">&quot;landings&quot;</span>) ]
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-keyword">match</span> remains <span class="hljs-keyword">with</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no cohort is running&quot;</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-symbol">|</span> parts <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;no cohort is running; %s&quot;</span> (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot;, &quot;</span>, parts))
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// The friction panel is off by default until reporting has a real endpoint.</span>
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// A tab can still ask for it, deliberately, with `/dashboard?panels=friction`.</span>
<a id="L93"></a><span class="ln">  93</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FrictionPanelOptIn</span> <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotOptedIn</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OptedIn</span>
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// Whether the viewed session&#39;s code has been checked, and what the check found.</span>
<a id="L99"></a><span class="ln">  99</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DiagnosticsCheck</span> <span class="hljs-symbol">=</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotChecked</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Checked</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PanelFacts</span> <span class="hljs-symbol">=</span> {
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-title">Viewed</span><span class="hljs-symbol">:</span> <span class="hljs-title">ViewedSession</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-title">Cohort</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortPresence</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-title">Friction</span><span class="hljs-symbol">:</span> <span class="hljs-title">FrictionPanelOptIn</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-title">Diagnostics</span><span class="hljs-symbol">:</span> <span class="hljs-title">DiagnosticsCheck</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-comment">/// System alarms raised and not dismissed.</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-title">Alarms</span><span class="hljs-symbol">:</span> int
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// Tests failing in the viewed session.</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-title">FailingTests</span><span class="hljs-symbol">:</span> int
<a id="L113"></a><span class="ln"> 113</span>  }
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">/// One case per sentence the user can read.</span>
<a id="L116"></a><span class="ln"> 116</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HiddenBecause</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionSelected</span> <span class="hljs-keyword">of</span> panel<span class="hljs-symbol">:</span> <span class="hljs-title">ContextPanel</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInReplMode</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInLiveTestingMode</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveTestingOff</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoCohortRunning</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotCheckedYet</span> <span class="hljs-keyword">of</span> what<span class="hljs-symbol">:</span> string
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// What a person can do about a hidden panel.</span>
<a id="L126"></a><span class="ln"> 126</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">NextStep</span> <span class="hljs-symbol">=</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoNextStep</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// A button that turns the thing on: the label and the route it posts to.</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PostAction</span> <span class="hljs-keyword">of</span> label<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> route<span class="hljs-symbol">:</span> string
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// A control that already exists elsewhere on the page, named.</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UseControl</span> <span class="hljs-keyword">of</span> controlName<span class="hljs-symbol">:</span> string
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>  <span class="hljs-comment">/// Why a panel with nothing to report draws nothing.</span>
<a id="L135"></a><span class="ln"> 135</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L136"></a><span class="ln"> 136</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">QuietBecause</span> <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoAlarms</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoFailingTests</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoDiagnostics</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FrictionNotRequested</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoTestsDiscovered</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoCoverageYet</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// The panel belongs to the other workflow. Its absence is expected, so it</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// renders nothing rather than telling the user a mode they chose is off.</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OtherWorkflow</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PanelPresence</span> <span class="hljs-symbol">=</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Shown</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Hidden</span> <span class="hljs-keyword">of</span> because<span class="hljs-symbol">:</span> <span class="hljs-title">HiddenBecause</span> <span class="hljs-symbol">*</span> next<span class="hljs-symbol">:</span> <span class="hljs-title">NextStep</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// Nothing to report. Renders nothing, and is still a decision.</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Quiet</span> <span class="hljs-keyword">of</span> because<span class="hljs-symbol">:</span> <span class="hljs-title">QuietBecause</span>
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// Why a panel that is on the page has nothing in it yet. A panel that says &quot;no active session&quot; while a session is open and</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// its worker has not answered tells a lie, so each reason is a case with its own sentence.</span>
<a id="L156"></a><span class="ln"> 156</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EmptyBecause</span> <span class="hljs-symbol">=</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionInView</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HotReloadStateUnanswered</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WarmupNotReported</span>
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EmptyBecause</span> <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-keyword">let</span> text (because<span class="hljs-symbol">:</span> <span class="hljs-title">EmptyBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-keyword">match</span> because <span class="hljs-keyword">with</span>
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">NoSessionInView</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;No session is selected.&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">HotReloadStateUnanswered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The session&#39;s worker did not report its hot reload state, so no file list is shown yet.&quot;</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EmptyBecause</span>.<span class="hljs-title">WarmupNotReported</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;This session has not reported its warmup yet. Opened namespaces and files appear once it has.&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>  
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">HiddenBecause</span> <span class="hljs-symbol">=</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-comment">/// The sentence. Exhaustive, so a new reason cannot be added without writing it.</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-keyword">let</span> text (because<span class="hljs-symbol">:</span> <span class="hljs-title">HiddenBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-keyword">match</span> because <span class="hljs-keyword">with</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoSessionSelected</span> panel <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s: no session is selected&quot;</span> (<span class="hljs-title">ContextPanel</span>.sentenceName panel)
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">SessionInReplMode</span> <span class="hljs-symbol">-&gt;</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-string">&quot;Hot reload is off: this is a REPL session. Choose Mode: Hot Reload in the top bar to patch a running app on save.&quot;</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">SessionInLiveTestingMode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Hot reload: this session is in Live Testing mode&quot;</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">LiveTestingOff</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Live testing is off for this session, so no tests re-run as you edit. Choose Mode: Live Testing in the top bar to turn it on.&quot;</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoCohortRunning</span> <span class="hljs-symbol">-&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-string">&quot;No cohort is running (a cohort is several agents working on one project together).&quot;</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NotCheckedYet</span> what <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;No session is open, so %s have not been checked yet. They are checked once a session is in view.&quot;</span> what
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-comment">/// The one line that is always on the page for a panel that is not drawn: the panel&#39;s name and its state, decided by the</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-comment">/// same reason the sentence above says. It used to be chosen by the panel alone (&quot;Hot reload: off&quot;), so with no session it</span>
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// said a mode was off while the sentence one click away said there was no session to have a mode.</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-keyword">let</span> headline (because<span class="hljs-symbol">:</span> <span class="hljs-title">HiddenBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-keyword">match</span> because <span class="hljs-keyword">with</span>
<a id="L187"></a><span class="ln"> 187</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoSessionSelected</span> panel <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s: no session selected&quot;</span> (<span class="hljs-title">ContextPanel</span>.sentenceName panel)
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">SessionInReplMode</span>
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">SessionInLiveTestingMode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Hot reload: off&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">LiveTestingOff</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Live testing: off&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoCohortRunning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Agent team: none running&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NotCheckedYet</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Diagnostics: not checked yet&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>  
<a id="L194"></a><span class="ln"> 194</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">QuietBecause</span> <span class="hljs-symbol">=</span>
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-keyword">let</span> text (because<span class="hljs-symbol">:</span> <span class="hljs-title">QuietBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-keyword">match</span> because <span class="hljs-keyword">with</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoAlarms</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no alarms&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoFailingTests</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no failing tests&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoDiagnostics</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no diagnostics&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">FrictionNotRequested</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;friction reports are off until a tab asks for them&quot;</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoTestsDiscovered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no tests discovered&quot;</span>
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoCoverageYet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no coverage yet&quot;</span>
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">OtherWorkflow</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the other workflow&quot;</span>
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>  <span class="hljs-comment">/// Why a part of the cohort panel that is on the page has nothing in it. The cohort is running, so a missing lane view, trunk</span>
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// list or scrubber needs a word, or it reads as a broken panel.</span>
<a id="L207"></a><span class="ln"> 207</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L208"></a><span class="ln"> 208</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CohortEmptyBecause</span> <span class="hljs-symbol">=</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoLaneActivity</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoLandingFollowed</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EmptyLedger</span>
<a id="L212"></a><span class="ln"> 212</span>  
<a id="L213"></a><span class="ln"> 213</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CohortEmptyBecause</span> <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-keyword">let</span> text (because<span class="hljs-symbol">:</span> <span class="hljs-title">CohortEmptyBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-keyword">match</span> because <span class="hljs-keyword">with</span>
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEmptyBecause</span>.<span class="hljs-title">NoLaneActivity</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Lanes: no claim or landing has happened yet.&quot;</span>
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEmptyBecause</span>.<span class="hljs-title">NoLandingFollowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Trunk: no landing has been followed yet.&quot;</span>
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEmptyBecause</span>.<span class="hljs-title">EmptyLedger</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Scrubber: the ledger is empty, so there is nothing to scrub.&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>  
<a id="L220"></a><span class="ln"> 220</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PanelFacts</span> <span class="hljs-symbol">=</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// The query key and value that opt a tab into the friction panel.</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-keyword">let</span> panelsQueryKey <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;panels&quot;</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">let</span> frictionPanelValue <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;friction&quot;</span>
<a id="L224"></a><span class="ln"> 224</span>  
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-comment">/// `?panels=friction` (comma-separated, case-insensitive) opts in.</span>
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-keyword">let</span> frictionOptInOfQuery (panels<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">FrictionPanelOptIn</span> <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-keyword">let</span> requested <span class="hljs-symbol">=</span>
<a id="L228"></a><span class="ln"> 228</span>        (<span class="hljs-keyword">if</span> isNull panels <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> panels).<span class="hljs-title">Split</span>([<span class="hljs-symbol">|</span> &#39;,&#39;; &#39; &#39; <span class="hljs-symbol">|</span>], <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>)
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(p, frictionPanelValue, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">match</span> requested <span class="hljs-keyword">with</span>
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FrictionPanelOptIn</span>.<span class="hljs-title">OptedIn</span>
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FrictionPanelOptIn</span>.<span class="hljs-title">NotOptedIn</span>
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-keyword">let</span> cohortPresence (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortPresence</span> <span class="hljs-symbol">=</span>
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-keyword">let</span> present <span class="hljs-symbol">=</span>
<a id="L236"></a><span class="ln"> 236</span>        frame.<span class="hljs-title">MemberSeat</span>
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> seat <span class="hljs-symbol">-&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>          <span class="hljs-keyword">match</span> seat <span class="hljs-keyword">with</span>
<a id="L239"></a><span class="ln"> 239</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L240"></a><span class="ln"> 240</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L241"></a><span class="ln"> 241</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.length
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-keyword">let</span> orphaned <span class="hljs-symbol">=</span>
<a id="L243"></a><span class="ln"> 243</span>        frame.<span class="hljs-title">ClaimState</span>
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> state <span class="hljs-symbol">-&gt;</span>
<a id="L245"></a><span class="ln"> 245</span>          <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L246"></a><span class="ln"> 246</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L247"></a><span class="ln"> 247</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L248"></a><span class="ln"> 248</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.length
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-keyword">let</span> landings <span class="hljs-symbol">=</span> frame.<span class="hljs-title">LandingIds</span>.<span class="hljs-title">Length</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-keyword">match</span> present, orphaned, landings <span class="hljs-keyword">with</span>
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, <span class="hljs-number">0</span>, <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">NoActiveMembers</span>
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, o, l <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">OnlyHistory</span>(o, l)
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-symbol">|</span> n, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">ActiveMembers</span> n
<a id="L255"></a><span class="ln"> 255</span>  
<a id="L256"></a><span class="ln"> 256</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PanelContext</span> <span class="hljs-symbol">=</span>
<a id="L257"></a><span class="ln"> 257</span>    <span class="hljs-keyword">let</span> useWorkflowSwitcher<span class="hljs-symbol">=</span> <span class="hljs-title">NextStep</span>.<span class="hljs-title">UseControl</span> <span class="hljs-string">&quot;the workflow switcher in the header&quot;</span>
<a id="L258"></a><span class="ln"> 258</span>  
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-comment">/// The friction panel&#39;s decision depends on one fact. Taken on its own so the snapshot builder can decide</span>
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-comment">/// before it builds, and skip the panel&#39;s SQLite read for a tab that did not ask for it.</span>
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-keyword">let</span> frictionPresence (optIn<span class="hljs-symbol">:</span> <span class="hljs-title">FrictionPanelOptIn</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PanelPresence</span> <span class="hljs-symbol">=</span>
<a id="L262"></a><span class="ln"> 262</span>      <span class="hljs-keyword">match</span> optIn <span class="hljs-keyword">with</span>
<a id="L263"></a><span class="ln"> 263</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FrictionPanelOptIn</span>.<span class="hljs-title">OptedIn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FrictionPanelOptIn</span>.<span class="hljs-title">NotOptedIn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">FrictionNotRequested</span>
<a id="L265"></a><span class="ln"> 265</span>  
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-comment">/// A session card&#39;s test grid: there is a grid once a test has been discovered.</span>
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-keyword">let</span> testGrid (entries<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">PanelPresence</span> <span class="hljs-symbol">=</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-keyword">match</span> entries <span class="hljs-keyword">with</span>
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoTestsDiscovered</span>
<a id="L270"></a><span class="ln"> 270</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>    <span class="hljs-comment">/// A session card&#39;s coverage map: there is a map once the instrumented build reports a probe.</span>
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-keyword">let</span> coverageMap (probes<span class="hljs-symbol">:</span> int option) <span class="hljs-symbol">:</span> <span class="hljs-title">PanelPresence</span> <span class="hljs-symbol">=</span>
<a id="L274"></a><span class="ln"> 274</span>      <span class="hljs-keyword">match</span> probes <span class="hljs-keyword">with</span>
<a id="L275"></a><span class="ln"> 275</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>
<a id="L276"></a><span class="ln"> 276</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoCoverageYet</span>
<a id="L277"></a><span class="ln"> 277</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L278"></a><span class="ln"> 278</span>  
<a id="L279"></a><span class="ln"> 279</span>    <span class="hljs-keyword">let</span> decide (facts<span class="hljs-symbol">:</span> <span class="hljs-title">PanelFacts</span>) (panel<span class="hljs-symbol">:</span> <span class="hljs-title">ContextPanel</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PanelPresence</span> <span class="hljs-symbol">=</span>
<a id="L280"></a><span class="ln"> 280</span>      <span class="hljs-keyword">match</span> panel <span class="hljs-keyword">with</span>
<a id="L281"></a><span class="ln"> 281</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">HotReload</span> <span class="hljs-symbol">-&gt;</span>
<a id="L282"></a><span class="ln"> 282</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Viewed</span> <span class="hljs-keyword">with</span>
<a id="L283"></a><span class="ln"> 283</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">NoSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span>(<span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoSessionSelected</span> panel, <span class="hljs-title">NextStep</span>.<span class="hljs-title">NoNextStep</span>)
<a id="L284"></a><span class="ln"> 284</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">Viewing</span>(<span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">HotReload</span> _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L285"></a><span class="ln"> 285</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">Viewing</span>(<span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">Interactive</span>, _) <span class="hljs-symbol">-&gt;</span>
<a id="L286"></a><span class="ln"> 286</span>          <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span>(<span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">SessionInReplMode</span>, useWorkflowSwitcher)
<a id="L287"></a><span class="ln"> 287</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">Viewing</span>(<span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.<span class="hljs-title">LiveTesting</span>, _) <span class="hljs-symbol">-&gt;</span>
<a id="L288"></a><span class="ln"> 288</span>          <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">OtherWorkflow</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">-&gt;</span>
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Viewed</span> <span class="hljs-keyword">with</span>
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">NoSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span>(<span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoSessionSelected</span> panel, <span class="hljs-title">NextStep</span>.<span class="hljs-title">NoNextStep</span>)
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">Viewing</span>(_, <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">Off</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L293"></a><span class="ln"> 293</span>          <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span>(<span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">LiveTestingOff</span>, <span class="hljs-title">NextStep</span>.<span class="hljs-title">PostAction</span>(<span class="hljs-string">&quot;Turn on&quot;</span>, <span class="hljs-title">DashboardRoutes</span>.<span class="hljs-title">LiveTestingEnable</span>))
<a id="L294"></a><span class="ln"> 294</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ViewedSession</span>.<span class="hljs-title">Viewing</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Cohort</span> <span class="hljs-symbol">-&gt;</span>
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Cohort</span> <span class="hljs-keyword">with</span>
<a id="L297"></a><span class="ln"> 297</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">ActiveMembers</span> _
<a id="L298"></a><span class="ln"> 298</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">OnlyHistory</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L299"></a><span class="ln"> 299</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">NoActiveMembers</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span>(<span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NoCohortRunning</span>, <span class="hljs-title">NextStep</span>.<span class="hljs-title">NoNextStep</span>)
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Friction</span> <span class="hljs-symbol">-&gt;</span> frictionPresence facts.<span class="hljs-title">Friction</span>
<a id="L301"></a><span class="ln"> 301</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">-&gt;</span>
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Diagnostics</span> <span class="hljs-keyword">with</span>
<a id="L303"></a><span class="ln"> 303</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DiagnosticsCheck</span>.<span class="hljs-title">NotChecked</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span>(<span class="hljs-title">HiddenBecause</span>.<span class="hljs-title">NotCheckedYet</span> <span class="hljs-string">&quot;diagnostics&quot;</span>, <span class="hljs-title">NextStep</span>.<span class="hljs-title">UseControl</span> <span class="hljs-string">&quot;Quick Start in the session picker, or + New in the sidebar&quot;</span>)
<a id="L304"></a><span class="ln"> 304</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DiagnosticsCheck</span>.<span class="hljs-title">Checked</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoDiagnostics</span>
<a id="L305"></a><span class="ln"> 305</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">DiagnosticsCheck</span>.<span class="hljs-title">Checked</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L306"></a><span class="ln"> 306</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">FailureNarratives</span> <span class="hljs-symbol">-&gt;</span>
<a id="L307"></a><span class="ln"> 307</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">FailingTests</span> <span class="hljs-keyword">with</span>
<a id="L308"></a><span class="ln"> 308</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoFailingTests</span>
<a id="L309"></a><span class="ln"> 309</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ContextPanel</span>.<span class="hljs-title">Alarms</span> <span class="hljs-symbol">-&gt;</span>
<a id="L311"></a><span class="ln"> 311</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Alarms</span> <span class="hljs-keyword">with</span>
<a id="L312"></a><span class="ln"> 312</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> <span class="hljs-title">QuietBecause</span>.<span class="hljs-title">NoAlarms</span>
<a id="L313"></a><span class="ln"> 313</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span>
<a id="L314"></a><span class="ln"> 314</span>  
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// The one list every other piece reads: the renderer, the tests, and later the View menu and the command palette.</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-keyword">let</span> decisions (facts<span class="hljs-symbol">:</span> <span class="hljs-title">PanelFacts</span>) <span class="hljs-symbol">:</span> (<span class="hljs-title">ContextPanel</span> <span class="hljs-symbol">*</span> <span class="hljs-title">PanelPresence</span>) list <span class="hljs-symbol">=</span>
<a id="L317"></a><span class="ln"> 317</span>      <span class="hljs-title">ContextPanel</span>.all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> panel <span class="hljs-symbol">-&gt;</span> panel, decide facts panel)
<a id="L318"></a><span class="ln"> 318</span>  
</pre></body></html>