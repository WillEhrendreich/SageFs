<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/CohortOwnersTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/CohortOwnersTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// One daemon, one owner PER SCOPE — so a repository gets its own cohort.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// The requirement this pins: an agent in repository A and an agent in repository B</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// must each get a cohort, with a SEPARATE conductor seat. Before this, the daemon</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// started ONE owner bound to the scope it was launched from, so the second</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// repository&#39;s `join_cohort` computed a correct scope and was refused as a scope</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// collision — against a cohort the caller never wanted.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// The negative control that matters: a second member in the SAME repository must be</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// refused as a conflict, because that contention is real. A registry that gave</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// everyone their own cohort would pass the first half of this and break the second.</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">CohortOwnersTests</span>
<a id="L14"></a><span class="ln">  14</span>  
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">MemberTable</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">CohortLedger</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">CohortOwner</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> scopeOfPath (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Scope</span>.ofWorkingDirectory <span class="hljs-title">SageFs</span>.<span class="hljs-title">Scope</span>.defaultStrategy p
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// A silent logger. An owner logs through this on construction, so `null` is not an option</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// — every owner dereferences it, which is what all nine cases reported when they shared one</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// &quot;Object reference not set&quot; error.</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> silentLogger <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>    { <span class="hljs-keyword">new</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">ILogger</span> <span class="hljs-keyword">with</span>
<a id="L32"></a><span class="ln">  32</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogInfo</span> _ <span class="hljs-symbol">=</span> ()
<a id="L33"></a><span class="ln">  33</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogDebug</span> _ <span class="hljs-symbol">=</span> ()
<a id="L34"></a><span class="ln">  34</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogWarning</span> _ <span class="hljs-symbol">=</span> ()
<a id="L35"></a><span class="ln">  35</span>        <span class="hljs-keyword">member</span> _.<span class="hljs-title">LogError</span> _ <span class="hljs-symbol">=</span> () }
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// An in-memory ledger, and the deps every owner is started from.</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> harness () <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> ledger <span class="hljs-symbol">=</span> <span class="hljs-title">CohortLedger</span>.<span class="hljs-title">InMemory</span>.create ()
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">let</span> deps <span class="hljs-symbol">:</span> <span class="hljs-title">CohortOwners</span>.<span class="hljs-title">Deps</span> <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>      { <span class="hljs-title">Ledger</span> <span class="hljs-symbol">=</span> ledger
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-title">Clock</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTime</span>(<span class="hljs-number">2026</span>, <span class="hljs-number">10</span>, <span class="hljs-number">3</span>, <span class="hljs-number">0</span>, <span class="hljs-number">0</span>, <span class="hljs-number">0</span>, <span class="hljs-title">DateTimeKind</span>.<span class="hljs-title">Utc</span>)
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-title">Entropy</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CohortOwner</span>.productionEntropy
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-title">GetSessionTestOutcomes</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> ([], [], [], <span class="hljs-number">0L</span>)
<a id="L45"></a><span class="ln">  45</span>        <span class="hljs-title">Performer</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CohortOwner</span>.<span class="hljs-title">LandingPerformer</span>.stub
<a id="L46"></a><span class="ln">  46</span>        <span class="hljs-title">Logger</span> <span class="hljs-symbol">=</span> silentLogger }
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">let</span> owners <span class="hljs-symbol">=</span> <span class="hljs-title">CohortOwners</span>.create (<span class="hljs-title">CohortOwners</span>.factoryOf deps)
<a id="L48"></a><span class="ln">  48</span>    owners, ledger
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// `Conductor` is a BINDING the reducer makes, never a role a caller asserts — the first</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// member to join a cohort becomes its conductor, which is exactly what these cases check.</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> joinAgent (owners<span class="hljs-symbol">:</span> <span class="hljs-title">CohortOwners</span>.<span class="hljs-title">Owners</span>) (scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) (agent<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-keyword">let</span> who <span class="hljs-symbol">=</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Minted</span> agent
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">let</span> owner <span class="hljs-symbol">=</span> owners.<span class="hljs-title">OwnerFor</span> scope
<a id="L55"></a><span class="ln">  55</span>    owner.<span class="hljs-title">Commit</span>(<span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Join</span>(who, <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Implementer</span>, <span class="hljs-title">None</span>, scope)).<span class="hljs-title">Result</span>
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// Did this commit bind a conductor? The shape the seat exists to have.</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> boundConductor (result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span> list, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(events, _) <span class="hljs-symbol">-&gt;</span> events <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">function</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ConductorBound</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// The member name a ledger entry&#39;s command carries, so a test can ask whose it is</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// without knowing every command case.</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> commandAgents (e<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">match</span> e.<span class="hljs-title">Command</span> <span class="hljs-keyword">with</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Join</span>(<span class="hljs-title">MemberId</span>.<span class="hljs-title">Minted</span> n, _, _, _) <span class="hljs-symbol">-&gt;</span> [ n ]
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>    testList <span class="hljs-string">&quot;one cohort owner per scope&quot;</span> [
<a id="L73"></a><span class="ln">  73</span>      testCase <span class="hljs-string">&quot;two repositories get two owners, not one shared one&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-keyword">let</span> sageFs <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-keyword">let</span> nehemiah <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Nehemiah&quot;</span>
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">let</span> a <span class="hljs-symbol">=</span> owners.<span class="hljs-title">OwnerFor</span> sageFs
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-keyword">let</span> b <span class="hljs-symbol">=</span> owners.<span class="hljs-title">OwnerFor</span> nehemiah
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-title">Object</span>.<span class="hljs-title">ReferenceEquals</span>(a, b)
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;a repository&#39;s owner is not another repository&#39;s owner&quot;</span>
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>      testCase <span class="hljs-string">&quot;two repositories get TWO CONDUCTOR SEATS — the reason this exists&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-keyword">let</span> sageFs <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-keyword">let</span> nehemiah <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Nehemiah&quot;</span>
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>        joinAgent owners sageFs <span class="hljs-string">&quot;agent-a&quot;</span>
<a id="L89"></a><span class="ln">  89</span>        <span class="hljs-symbol">|&gt;</span> boundConductor
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the first repository binds a conductor&quot;</span>
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-comment">// THE CASE THAT WAS BROKEN: a different repository must get its own conductor, not</span>
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-comment">// a refusal as a scope collision against a cohort it never asked for.</span>
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-keyword">let</span> second <span class="hljs-symbol">=</span> joinAgent owners nehemiah <span class="hljs-string">&quot;agent-b&quot;</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">match</span> second <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failtestf <span class="hljs-string">&quot;a second repository must not be refused: %A&quot;</span> e
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>        second
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-symbol">|&gt;</span> boundConductor
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the SECOND repository also gets a conductor seat, which is the whole point&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>      testCase <span class="hljs-string">&quot;NEGATIVE CONTROL — two agents in ONE repository still contend for the conductor seat&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-comment">// The registry must not become a way to mint a cohort per caller: contention inside a</span>
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-comment">// repository is real, and a change that silenced it would pass the test above.</span>
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-keyword">let</span> sageFs <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>        joinAgent owners sageFs <span class="hljs-string">&quot;agent-a&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-symbol">|&gt;</span> boundConductor
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the first member is the conductor&quot;</span>
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-comment">// Exactly ONE conductor seat exists in this cohort, so the second member must be refused</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-comment">// rather than becoming a second conductor.</span>
<a id="L115"></a><span class="ln"> 115</span>        owners.<span class="hljs-title">OwnerFor</span> sageFs <span class="hljs-symbol">|&gt;</span> ignore
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-keyword">let</span> second <span class="hljs-symbol">=</span> joinAgent owners sageFs <span class="hljs-string">&quot;agent-b&quot;</span>
<a id="L117"></a><span class="ln"> 117</span>        second
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-symbol">|&gt;</span> boundConductor
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;a second member must NOT also become conductor in the same repository&quot;</span>
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>      testCase <span class="hljs-string">&quot;one owner per scope, reused — the ledger is scope-keyed so this is safe&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">let</span> scope <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-keyword">let</span> first <span class="hljs-symbol">=</span> owners.<span class="hljs-title">OwnerFor</span> scope
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-title">Object</span>.<span class="hljs-title">ReferenceEquals</span>(first, owners.<span class="hljs-title">OwnerFor</span> scope)
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the same scope gets the same owner, not a second one&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>      testCase <span class="hljs-string">&quot;Scopes and TryFind report what exists WITHOUT minting an owner for what does not&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-keyword">let</span> sageFs <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-keyword">let</span> nehemiah <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Nehemiah&quot;</span>
<a id="L132"></a><span class="ln"> 132</span>  
<a id="L133"></a><span class="ln"> 133</span>        owners.<span class="hljs-title">Scopes</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;nothing exists yet, and asking must not create anything&quot;</span>
<a id="L134"></a><span class="ln"> 134</span>        owners.<span class="hljs-title">TryFind</span> sageFs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNone <span class="hljs-string">&quot;TryFind does not create&quot;</span>
<a id="L135"></a><span class="ln"> 135</span>  
<a id="L136"></a><span class="ln"> 136</span>        owners.<span class="hljs-title">OwnerFor</span> sageFs <span class="hljs-symbol">|&gt;</span> ignore
<a id="L137"></a><span class="ln"> 137</span>        owners.<span class="hljs-title">Scopes</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;exactly the scope asked for&quot;</span> [ sageFs ]
<a id="L138"></a><span class="ln"> 138</span>        owners.<span class="hljs-title">TryFind</span> nehemiah <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNone <span class="hljs-string">&quot;a different scope still has no owner&quot;</span>
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>      testCase <span class="hljs-string">&quot;two owners over ONE ledger keep their cohorts apart&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-comment">// Each owner reads only its own scope&#39;s rows (`ledger.ReadAll scope`), so sharing a</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-comment">// scope-keyed store must not blend them. If it did, the second join would see the</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-comment">// first repository&#39;s members.</span>
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-keyword">let</span> owners, ledger <span class="hljs-symbol">=</span> harness ()
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-keyword">let</span> sageFs <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-keyword">let</span> nehemiah <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Nehemiah&quot;</span>
<a id="L147"></a><span class="ln"> 147</span>  
<a id="L148"></a><span class="ln"> 148</span>        joinAgent owners sageFs <span class="hljs-string">&quot;agent-a&quot;</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L149"></a><span class="ln"> 149</span>        joinAgent owners nehemiah <span class="hljs-string">&quot;agent-b&quot;</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-keyword">let</span> held scope who <span class="hljs-symbol">=</span> ledger.<span class="hljs-title">ReadAll</span> scope <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.contains who (commandAgents e))
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>        held sageFs <span class="hljs-string">&quot;agent-a&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the first repository&#39;s ledger holds ITS member&quot;</span>
<a id="L154"></a><span class="ln"> 154</span>        held nehemiah <span class="hljs-string">&quot;agent-b&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the second repository&#39;s ledger holds ITS OWN member&quot;</span>
<a id="L155"></a><span class="ln"> 155</span>        held nehemiah <span class="hljs-string">&quot;agent-a&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;and NOT the first&#39;s member — one store, two cohorts, kept apart&quot;</span>
<a id="L156"></a><span class="ln"> 156</span>    ]
<a id="L157"></a><span class="ln"> 157</span>  
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">/// The registry must be able to let a scope go, or a daemon that has seen many</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// repositories keeps a mailbox per repository forever.</span>
<a id="L160"></a><span class="ln"> 160</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-keyword">let</span> lifetimeTests <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>    testList <span class="hljs-string">&quot;one cohort owner per scope — lifetime&quot;</span> [
<a id="L163"></a><span class="ln"> 163</span>      testCase <span class="hljs-string">&quot;Evict forgets the scope, and reports it actually reclaimed one&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-keyword">let</span> scope <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Transient&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>        owners.<span class="hljs-title">OwnerFor</span> scope <span class="hljs-symbol">|&gt;</span> ignore
<a id="L167"></a><span class="ln"> 167</span>  
<a id="L168"></a><span class="ln"> 168</span>        owners.<span class="hljs-title">Evict</span> scope <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;there was an owner, so evicting it reclaimed something&quot;</span>
<a id="L169"></a><span class="ln"> 169</span>        owners.<span class="hljs-title">Evict</span> scope <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;a second evict has nothing to reclaim, and must not claim it did&quot;</span>
<a id="L170"></a><span class="ln"> 170</span>        owners.<span class="hljs-title">TryFind</span> scope <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isNone <span class="hljs-string">&quot;the scope is gone&quot;</span>
<a id="L171"></a><span class="ln"> 171</span>        owners.<span class="hljs-title">Scopes</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;and it is gone from the reported scopes too&quot;</span>
<a id="L172"></a><span class="ln"> 172</span>  
<a id="L173"></a><span class="ln"> 173</span>      testCase <span class="hljs-string">&quot;a scope is REBUILT after eviction, and rebuilds from the LEDGER not from nothing&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L174"></a><span class="ln"> 174</span>        <span class="hljs-comment">// Evicting must not lose history: the fresh owner replays the scope&#39;s rows, which is</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-comment">// why the ledger is shared rather than owned. A registry that started from an empty</span>
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-comment">// state here would silently reset a cohort&#39;s `seq`, and every fence a member still</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-comment">// holds would then be meaningless.</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-keyword">let</span> owners, ledger <span class="hljs-symbol">=</span> harness ()
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-keyword">let</span> scope <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Transient&quot;</span>
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>        joinAgent owners scope <span class="hljs-string">&quot;agent-a&quot;</span> <span class="hljs-symbol">|&gt;</span> boundConductor <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;a conductor joins before eviction&quot;</span>
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> ledger.<span class="hljs-title">ReadAll</span> scope <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>        owners.<span class="hljs-title">Evict</span> scope <span class="hljs-symbol">|&gt;</span> ignore
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-keyword">let</span> rebuilt <span class="hljs-symbol">=</span> owners.<span class="hljs-title">OwnerFor</span> scope
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> rebuilt.<span class="hljs-title">ReadCohortState</span>()
<a id="L187"></a><span class="ln"> 187</span>  
<a id="L188"></a><span class="ln"> 188</span>        state.<span class="hljs-title">Scope</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the rebuilt owner is still about this scope&quot;</span> scope
<a id="L189"></a><span class="ln"> 189</span>        <span class="hljs-comment">// `Conductor` is a DU, not an option: `NeverBound` means the seat has never been</span>
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-comment">// filled, and anything else means it holds a member. Matching it says which.</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span> <span class="hljs-symbol">-&gt;</span>
<a id="L193"></a><span class="ln"> 193</span>          failtest <span class="hljs-string">&quot;the rebuilt owner has no conductor — it did NOT recover the seat from the ledger&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L195"></a><span class="ln"> 195</span>        ledger.<span class="hljs-title">ReadAll</span> scope <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;with the ledger unchanged&quot;</span> before
<a id="L196"></a><span class="ln"> 196</span>  
<a id="L197"></a><span class="ln"> 197</span>      testCase <span class="hljs-string">&quot;DisposeAll releases EVERY scope, and leaves none behind&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-keyword">let</span> owners, _ <span class="hljs-symbol">=</span> harness ()
<a id="L199"></a><span class="ln"> 199</span>        <span class="hljs-keyword">let</span> sageFs <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/SageFs&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>        <span class="hljs-keyword">let</span> nehemiah <span class="hljs-symbol">=</span> scopeOfPath <span class="hljs-string">&quot;/tmp/probe/Nehemiah&quot;</span>
<a id="L201"></a><span class="ln"> 201</span>        owners.<span class="hljs-title">OwnerFor</span> sageFs <span class="hljs-symbol">|&gt;</span> ignore
<a id="L202"></a><span class="ln"> 202</span>        owners.<span class="hljs-title">OwnerFor</span> nehemiah <span class="hljs-symbol">|&gt;</span> ignore
<a id="L203"></a><span class="ln"> 203</span>        owners.<span class="hljs-title">Scopes</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;two scopes are live&quot;</span> [ nehemiah; sageFs ]
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>        owners.<span class="hljs-title">DisposeAll</span> ()
<a id="L206"></a><span class="ln"> 206</span>        owners.<span class="hljs-title">Scopes</span> () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;shutdown leaves no scope holding a mailbox&quot;</span>
<a id="L207"></a><span class="ln"> 207</span>    ]
</pre></body></html>