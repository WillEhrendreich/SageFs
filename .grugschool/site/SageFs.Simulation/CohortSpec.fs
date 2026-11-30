<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Simulation/CohortSpec.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Simulation/CohortSpec.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Simulation</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Phase 1 DST — the EXHAUSTIVE specification proof for the cohort coordination</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// core (the CsCheck &quot;Exhaustive&quot; + &quot;Faults&quot; modes, realized over the REAL</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// `Cohort.decide`; see `sagefs-learn-from-cscheck.md`).</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// Where `CohortLandingSim` SAMPLES scripted scenarios, this module PROVES the</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// named rules: it enumerates the ENTIRE reachable `CohortState` space of a</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// bounded model breadth-first, and checks every rule at every reachable state.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// A completed BFS with no violation is a proof for that bound — not &quot;500 random</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// cases passed&quot; but &quot;no reachable state violates this rule.&quot;</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">///</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// Why the space is finite (the three forcing functions):</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///   * Chaos is DATA over a small fixed alphabet: 2 members, 2 file scopes, and</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">///     the whole landing lifecycle driven by exploring BOTH outcome branches of</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///     each pending effect (rebase ok/conflict, tests pass/fail/inconclusive/</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">///     fast-forward ok/fail), plus the out-of-band commands that can fire at</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///     ANY point regardless of pending effect: `ReleaseClaim` (fence</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///     movement), `VetoLanding`, `ResolveVeto`, `SetIntegrationHead`.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///   * Ids are minted DETERMINISTICALLY (a claim&#39;s id from its scope, a landing&#39;s</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///     from its requester), so the same logical situation always mints the same</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///     id and structurally-equal states dedup. (Modelling note: because a released</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///     claim keeps its id in the map, the bounded model does not RE-ACQUIRE a</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///     scope after it is released — a sound restriction of the explored subspace,</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///     not a claim about the unbounded system. `ReleaseClaim` itself — moving an</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///     already-minted claim&#39;s fence / off `Held` — IS modeled; only the</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///     subsequent re-acquire is excluded.)</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">///   * `Error` results (a conflicting acquire, a duplicate landing, an</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">///     out-of-order completion, a non-conductor&#39;s `SetIntegrationHead`/</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">///     `ResolveVeto`) leave the state unchanged, so they never expand the</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">///     frontier — the core&#39;s own guards bound the exploration.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">///</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// The subject is the REAL `Cohort.decide`. The `faultRebaseConflictJam` twin</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// reintroduces exactly the pre-fix queue-jam (a rebase conflict blocks the</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// landing but never pops the queue); the `NO-TERMINAL-IN-QUEUE` rule HOLDS</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// against the real core and is VIOLATED against the twin — which is what proves</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// the rule (and the exhaustive checker) has teeth rather than passing vacuously.</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">///</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// COVERAGE (armfix, cmd-handoff.md item B — read this before citing &quot;proven&quot;</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// anywhere, and re-count against `enabled`&#39;s actual body if this module has</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// changed since): `enabled` yields 13 of `CohortCommand`&#39;s 20 cases — `Join`,</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// `AcquireClaim`, `ReleaseClaim`, `RequestLanding`, `VetoLanding`,</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// `ResolveVeto`, `SetIntegrationHead`, `RebaseCompleted`, `AffectedComputed`,</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// `TestsCompleted`, `VerificationInconclusive`, `FastForwardCompleted`,</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// `FastForwardFailed`. Still unmodeled: `Depart`, `RenewLease`, `Tick`,</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// `ReassignClaim`, `DelegateConductor`, `ObserveSave`, `WithdrawLanding` —</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// none of these sit on the `NO-TERMINAL-IN-QUEUE` counterexample path the</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// roasts found (a member leaving, a lease timer, an orphaned-claim handoff,</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// conductor delegation, a save-time warning, and a voluntary withdrawal are</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// none of them a way to leave a TERMINAL landing stuck in `Queue`), so their</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// absence does not undermine this proof&#39;s headline claim — but say so</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// explicitly, every time, rather than &quot;the whole cohort core is proven.&quot;</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CohortSpec</span> <span class="hljs-symbol">=</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// Member identity in the bounded model is an opaque string.</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Member</span> <span class="hljs-symbol">=</span> string
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// The shape of the reducer under test (the real `Cohort.decide` and the</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// fault twins share it).</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Decide</span> <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-title">Clock</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Entropy</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> list, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;&gt;</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">// ── Named rules — state predicates (CsCheck `Rule`s) ──────────────────────</span>
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// No two `Held` claims ever cover overlapping scope.</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">let</span> claimExclusive (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-keyword">let</span> held <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>        s.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> c.<span class="hljs-title">Scope</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> pairsOk <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-keyword">function</span>
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-symbol">|</span> x <span class="hljs-symbol">::</span> rest <span class="hljs-symbol">-&gt;</span> (rest <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> y <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">ClaimScope</span>.overlaps x y))) <span class="hljs-symbol">&amp;&amp;</span> pairsOk rest
<a id="L82"></a><span class="ln">  82</span>      pairsOk held
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// Every claim&#39;s fence is bounded by the monotonic `NextFence`.</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-keyword">let</span> fenceMonotone (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L86"></a><span class="ln">  86</span>      s.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.forall (<span class="hljs-keyword">fun</span> _ c <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Fence</span> <span class="hljs-symbol">&lt;=</span> s.<span class="hljs-title">NextFence</span>)
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// THE INVARIANT, REWRITTEN. This used to read &quot;once any member exists, the</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// conductor binding is set&quot; (`Map.isEmpty s.Members || Option.isSome</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// s.Conductor`), which was a statement about an `&#39;m option` and is FALSE in</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// the direction that matters: a departed member is still in `Members`, while</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// the seat it emptied is `Vacant`, not bound — so a cohort whose conductor</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">/// left violated the rule the moment the ledger was honest about the</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-comment">/// departure. And the old rule could not see the defect at all, because it</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// never asked whether the named conductor was still PRESENT.</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-comment">///</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-comment">/// What is actually invariant is stronger and is what the typed</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// `ConductorBinding` was built to make writable-once:</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-comment">///   * `Bound m` IMPLIES `m` is Present — the fail-open&#39;s root; and</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-comment">///   * a seat that is `NeverBound` or `Vacant` grants conductor authority to</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">///     NOBODY, so `Authority.present` must never answer `Conductor _` there.</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">///</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// `Vacant` is NOT a violation of the first clause and never will be: it is</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// the typed state that says &quot;nobody holds this seat&quot;, which is the whole</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-comment">/// point. There is deliberately no rule here demanding the seat be filled —</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-comment">/// that would re-assert auto-promotion, which is exactly what must not happen.</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-keyword">let</span> conductorBound (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-keyword">let</span> boundIsPresent <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-keyword">match</span> s.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L111"></a><span class="ln"> 111</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind m s.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L112"></a><span class="ln"> 112</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> } <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L113"></a><span class="ln"> 113</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-comment">// Fail-closed, stated over the REAL door rather than over the binding: a</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-comment">// seat that is `NeverBound` or `Vacant` grants conductor authority to NOBODY,</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-comment">// so `Authority.present` must never answer `Conductor _` there. This is scoped</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-comment">// to an unfilled seat deliberately: when the seat IS `Bound` to a present</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-comment">// member, that member answering `Conductor` is the correct answer, and a rule</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-comment">// that forbade it would flag every healthy cohort.</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-keyword">let</span> nobodyConductsWhenUnfilled <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">match</span> s.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L127"></a><span class="ln"> 127</span>          s.<span class="hljs-title">Members</span>
<a id="L128"></a><span class="ln"> 128</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L129"></a><span class="ln"> 129</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> (m, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Authority</span>.present m s <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> m)
<a id="L130"></a><span class="ln"> 130</span>          <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Authority</span>.present <span class="hljs-string">&quot;\u0000not-a-member&quot;</span> s <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> <span class="hljs-string">&quot;\u0000not-a-member&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>      boundIsPresent <span class="hljs-symbol">&amp;&amp;</span> nobodyConductsWhenUnfilled
<a id="L132"></a><span class="ln"> 132</span>  
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-comment">/// The queue never retains a terminal landing (Blocked/Landed/Withdrawn) — the</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// no-deadlock property whose sampled form caught the RebaseConflict jam.</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">let</span> noTerminalInQueue (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L136"></a><span class="ln"> 136</span>      s.<span class="hljs-title">Queue</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id s.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span>
<a id="L142"></a><span class="ln"> 142</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _
<a id="L143"></a><span class="ln"> 143</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L144"></a><span class="ln"> 144</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// Strict FIFO: only the queue head may be in flight; every other queued</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// landing is still `Queued`.</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">let</span> queueSerial (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-keyword">match</span> s.<span class="hljs-title">Queue</span> <span class="hljs-keyword">with</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span>
<a id="L153"></a><span class="ln"> 153</span>        tail
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L155"></a><span class="ln"> 155</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id s.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L156"></a><span class="ln"> 156</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span>
<a id="L157"></a><span class="ln"> 157</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">let</span> rules <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> (<span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">-&gt;</span> bool)) list <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>      [ <span class="hljs-string">&quot;CLAIM-EXCLUSIVE&quot;</span>, claimExclusive
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-string">&quot;FENCE-MONOTONE&quot;</span>, fenceMonotone
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-string">&quot;CONDUCTOR-BOUND&quot;</span>, conductorBound
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-string">&quot;NO-TERMINAL-IN-QUEUE&quot;</span>, noTerminalInQueue
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-string">&quot;QUEUE-SERIAL&quot;</span>, queueSerial ]
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-comment">// ── The bounded alphabet ──────────────────────────────────────────────────</span>
<a id="L167"></a><span class="ln"> 167</span>  
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> members <span class="hljs-symbol">:</span> <span class="hljs-title">Member</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;a&quot;</span>; <span class="hljs-string">&quot;b&quot;</span> ]
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> scopes <span class="hljs-symbol">=</span> [ <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> <span class="hljs-string">&quot;f1&quot;</span>; <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> <span class="hljs-string">&quot;f2&quot;</span> ]
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> scopeEntropy <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-keyword">function</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> <span class="hljs-string">&quot;f1&quot;</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">1uy</span> <span class="hljs-symbol">|</span>]
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> <span class="hljs-string">&quot;f2&quot;</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">2uy</span> <span class="hljs-symbol">|</span>]
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">9uy</span> <span class="hljs-symbol">|</span>]
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> memberEntropy <span class="hljs-symbol">=</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-keyword">function</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;a&quot;</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">10uy</span> <span class="hljs-symbol">|</span>]
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">11uy</span> <span class="hljs-symbol">|</span>]
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">12uy</span> <span class="hljs-symbol">|</span>]
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> clock <span class="hljs-symbol">:</span> <span class="hljs-title">Clock</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTime</span>(<span class="hljs-number">2020</span>, <span class="hljs-number">1</span>, <span class="hljs-number">1</span>)
<a id="L182"></a><span class="ln"> 182</span>  
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isPresent (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>) (m<span class="hljs-symbol">:</span> <span class="hljs-title">Member</span>) <span class="hljs-symbol">=</span>
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind m s.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> } <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L187"></a><span class="ln"> 187</span>  
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> landingEffectOf <span class="hljs-symbol">=</span>
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-keyword">function</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">Rebase</span> _
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">ComputeAffected</span> _
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">RunTests</span> _
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">FastForward</span> _ <span class="hljs-keyword">as</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> e
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">Notify</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L195"></a><span class="ln"> 195</span>  
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isCompletionCmd <span class="hljs-symbol">=</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-keyword">function</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RebaseCompleted</span> _
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AffectedComputed</span> _
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">TestsCompleted</span> _
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VerificationInconclusive</span> _
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardCompleted</span> _
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardFailed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// A second, distinct integration-head value (armfix — cmd-handoff.md item</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-comment">/// B — reaches the `HeadMoved` arms). Distinct from `nullSha` and from any</span>
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-comment">/// sha `RebaseCompleted`/`FastForwardCompleted` mint in this model, so</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-comment">/// `SetIntegrationHead` genuinely moves `IntegrationHead` out from under an</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// in-flight landing&#39;s `Verifying.base&#39;`.</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> altHead <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;H2&quot;</span>
<a id="L212"></a><span class="ln"> 212</span>  
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-comment">/// The state-dependent enabled actions at a `(state, pending landing effect)`</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">/// node. Free commands (join / acquire / request / release / veto / resolve</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-comment">/// / re-seed-head) model concurrent members acting at any time; the</span>
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-comment">/// completions resolve the SINGLE pending landing effect, exploring EVERY</span>
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-comment">/// outcome branch (the serial queue means at most one landing effect is</span>
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// ever pending).</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">///</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// armfix (cmd-handoff.md item B): the roasts (roast-2day &#167;1, roast-2day-cmd</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// &#167;1) named the earlier alphabet&#39;s blind spot precisely — `VetoLanding`,</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-comment">/// `SetIntegrationHead`, and a claim&#39;s fence moving after `RequestLanding`</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-comment">/// were ALL absent, which made `HeadMoved`/`StaleClaimFence`/the vetoed</span>
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-comment">/// state structurally UNREACHABLE, so `NO-TERMINAL-IN-QUEUE` was &quot;proven&quot;</span>
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-comment">/// only over a subspace that excluded the very arms that violated it in</span>
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-comment">/// production. Five additions close that: `ReleaseClaim` (fence movement:</span>
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-comment">/// a member releasing a claim that backs an IN-FLIGHT landing bumps its</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// fence / flips it off `Held`, exactly the race `FastForwardCompleted`&#39;s</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">/// land-time re-check exists to catch), `VetoLanding` (any present member,</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-comment">/// on any non-terminal landing — matches `decide`&#39;s own no-gate design),</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-comment">/// `ResolveVeto` (any present member attempts it; `decide` itself enforces</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-comment">/// Conductor-only, so a non-conductor&#39;s attempt is just an `Error` the</span>
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">/// explorer discards for free), `SetIntegrationHead` (re-seeds the head to</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-comment">/// `altHead`, reachable by a non-conductor too for the same reason), and a</span>
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">/// `FastForwardFailed` branch alongside `FastForwardCompleted` at every</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-comment">/// pending `FastForward` node (this one was already in `isCompletionCmd`</span>
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-comment">/// but `enabled` never yielded it — roast-2day &#167;1&#39;s exact finding).</span>
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-comment">/// Every command in this alphabet names ONE scope, the same one the exploration</span>
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// starts from (`CohortState.empty`, which is `Machine`). The spec drives the</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-comment">/// reducer with no session and no working directory, so it explores the v1</span>
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-comment">/// machine-wide cohort: scope mismatches are not what these rules are about.</span>
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortScope <span class="hljs-symbol">=</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span>
<a id="L243"></a><span class="ln"> 243</span>  
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> enabled (s<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span>, pend<span class="hljs-symbol">:</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> option) <span class="hljs-symbol">:</span> (<span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Entropy</span>) list <span class="hljs-symbol">=</span>
<a id="L245"></a><span class="ln"> 245</span>      [ <span class="hljs-keyword">for</span> m <span class="hljs-keyword">in</span> members <span class="hljs-keyword">do</span>
<a id="L246"></a><span class="ln"> 246</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent s m) <span class="hljs-keyword">then</span>
<a id="L247"></a><span class="ln"> 247</span>            <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Join</span>(m, <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Implementer</span>, <span class="hljs-title">None</span>, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-keyword">for</span> m <span class="hljs-keyword">in</span> members <span class="hljs-keyword">do</span>
<a id="L249"></a><span class="ln"> 249</span>          <span class="hljs-keyword">if</span> isPresent s m <span class="hljs-keyword">then</span>
<a id="L250"></a><span class="ln"> 250</span>            <span class="hljs-keyword">for</span> sc <span class="hljs-keyword">in</span> scopes <span class="hljs-keyword">do</span>
<a id="L251"></a><span class="ln"> 251</span>              <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AcquireClaim</span>(m, sc, <span class="hljs-string">&quot;p&quot;</span>, cohortScope), scopeEntropy sc
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-keyword">for</span> m <span class="hljs-keyword">in</span> members <span class="hljs-keyword">do</span>
<a id="L253"></a><span class="ln"> 253</span>          <span class="hljs-keyword">if</span> isPresent s m <span class="hljs-keyword">then</span>
<a id="L254"></a><span class="ln"> 254</span>            <span class="hljs-keyword">let</span> mine <span class="hljs-symbol">=</span>
<a id="L255"></a><span class="ln"> 255</span>              s.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L256"></a><span class="ln"> 256</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span>
<a id="L257"></a><span class="ln"> 257</span>                <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L258"></a><span class="ln"> 258</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> h <span class="hljs-keyword">when</span> h <span class="hljs-symbol">=</span> m <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(c.<span class="hljs-title">Id</span>, c.<span class="hljs-title">Fence</span>)
<a id="L259"></a><span class="ln"> 259</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L260"></a><span class="ln"> 260</span>            <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RequestLanding</span>(m, mine, [ <span class="hljs-string">&quot;commit-&quot;</span> <span class="hljs-symbol">+</span> m ], <span class="hljs-string">&quot;land&quot;</span>, cohortScope), memberEntropy m
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-comment">// The five additions below are each individually cheap (measured</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-comment">// 6,427 -&gt; 18k-53k nodes alone against a REPL probe of the real</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-comment">// alphabet), but combined naively at FULL generality (every present</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-comment">// member, every reachable claim/landing, every FastForwardFailed</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-comment">// retry up to `maxFastForwardAttempts`) they interact</span>
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-comment">// MULTIPLICATIVELY — measured 3,000,000+ nodes and Capped=true, because</span>
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-comment">// `VetoLanding`+`ResolveVeto` and `FastForwardFailed`&#39;s own retry both</span>
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-comment">// let a landing re-enter the SAME downstream subtree (rebase -&gt; verify</span>
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-comment">// -&gt; fast-forward) repeatedly, and every other free command is then</span>
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-comment">// re-offered at every one of those revisited nodes too. Three targeted</span>
<a id="L271"></a><span class="ln"> 271</span>        <span class="hljs-comment">// restrictions bring the combined proof back to a fast, CLOSED</span>
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-comment">// exploration (measured 351,285 nodes, ~9s) without losing reachability</span>
<a id="L273"></a><span class="ln"> 273</span>        <span class="hljs-comment">// of any of the target states (HeadMoved/StaleClaimFence/Veto/</span>
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-comment">// ResolveVeto): the invariants under proof (&#167; rules above) do not</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-comment">// depend on WHICH present member acted, only on whether the queue</span>
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-comment">// stays correct — so a single fixed actor exercises the same state</span>
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-comment">// transitions a second actor would, and WHERE in the queue an action</span>
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-comment">// targets only matters at the front (only the front can be</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-comment">// Rebasing/Verifying, `Cohort.fs`&#39;s own FIFO invariant, so an action on</span>
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-comment">// a non-front landing never touches the in-flight pipeline this model</span>
<a id="L281"></a><span class="ln"> 281</span>        <span class="hljs-comment">// exists to stress).</span>
<a id="L282"></a><span class="ln"> 282</span>        <span class="hljs-comment">//   1. `ReleaseClaim`/`VetoLanding`: fixed to member &quot;b&quot; (never both),</span>
<a id="L283"></a><span class="ln"> 283</span>        <span class="hljs-comment">//      and only against the FRONT-of-queue landing&#39;s own claims/id.</span>
<a id="L284"></a><span class="ln"> 284</span>        <span class="hljs-comment">//   2. `ResolveVeto`/`SetIntegrationHead`: fixed to the conductor (the</span>
<a id="L285"></a><span class="ln"> 285</span>        <span class="hljs-comment">//      only actor `decide` would ever accept for either).</span>
<a id="L286"></a><span class="ln"> 286</span>        <span class="hljs-comment">//   3. `FastForwardFailed`&#39;s transient-retry branch: only offered while</span>
<a id="L287"></a><span class="ln"> 287</span>        <span class="hljs-comment">//      `FastForwardAttempts = 0` (one retry cycle, reaching</span>
<a id="L288"></a><span class="ln"> 288</span>        <span class="hljs-comment">//      `Rebasing`+attempts=1 — enough to prove the retry transition</span>
<a id="L289"></a><span class="ln"> 289</span>        <span class="hljs-comment">//      itself is reachable and safe). The EXHAUSTION transition</span>
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-comment">//      (3rd failure -&gt; `Blocked(Inconclusive)`, popped) is verified</span>
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-comment">//      separately by `CohortFastForwardFailedTests.fs`&#39;s example test</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-comment">//      (driven step-by-step against the same real `Cohort.decide`,</span>
<a id="L293"></a><span class="ln"> 293</span>        <span class="hljs-comment">//      REPL-proven during this fix), not by this BFS — modeling the</span>
<a id="L294"></a><span class="ln"> 294</span>        <span class="hljs-comment">//      full 3-round cascade combined with every other free command</span>
<a id="L295"></a><span class="ln"> 295</span>        <span class="hljs-comment">//      here was the single largest driver of the blow-up above.</span>
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-comment">// `VetoLanding`+`ResolveVeto` can still cycle a landing through the</span>
<a id="L297"></a><span class="ln"> 297</span>        <span class="hljs-comment">// pipeline more than once within this bound (nothing here caps a</span>
<a id="L298"></a><span class="ln"> 298</span>        <span class="hljs-comment">// repeat veto), but the fixed-actor/front-of-queue restrictions keep</span>
<a id="L299"></a><span class="ln"> 299</span>        <span class="hljs-comment">// that cheap enough for the BFS to close well within `defaultCap`.</span>
<a id="L300"></a><span class="ln"> 300</span>        <span class="hljs-keyword">let</span> frontLandingClaims <span class="hljs-symbol">=</span>
<a id="L301"></a><span class="ln"> 301</span>          <span class="hljs-keyword">match</span> s.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-keyword">fun</span> fid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.tryFind fid s.<span class="hljs-title">Landings</span>) <span class="hljs-keyword">with</span>
<a id="L302"></a><span class="ln"> 302</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span> req.<span class="hljs-title">Claims</span>
<a id="L303"></a><span class="ln"> 303</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L304"></a><span class="ln"> 304</span>        <span class="hljs-keyword">for</span> (cid, fence) <span class="hljs-keyword">in</span> frontLandingClaims <span class="hljs-keyword">do</span>
<a id="L305"></a><span class="ln"> 305</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind cid s.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L306"></a><span class="ln"> 306</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> c <span class="hljs-keyword">when</span> c.<span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> <span class="hljs-string">&quot;b&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReleaseClaim</span>(<span class="hljs-string">&quot;b&quot;</span>, cid, fence, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L307"></a><span class="ln"> 307</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L308"></a><span class="ln"> 308</span>        <span class="hljs-keyword">match</span> s.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead <span class="hljs-keyword">with</span>
<a id="L309"></a><span class="ln"> 309</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> lid <span class="hljs-symbol">-&gt;</span>
<a id="L310"></a><span class="ln"> 310</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind lid s.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L311"></a><span class="ln"> 311</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> } <span class="hljs-symbol">-&gt;</span> ()
<a id="L312"></a><span class="ln"> 312</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VetoLanding</span>(<span class="hljs-string">&quot;b&quot;</span>, lid, <span class="hljs-string">&quot;veto&quot;</span>, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L313"></a><span class="ln"> 313</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L314"></a><span class="ln"> 314</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L315"></a><span class="ln"> 315</span>        <span class="hljs-keyword">match</span> s.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L316"></a><span class="ln"> 316</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L317"></a><span class="ln"> 317</span>          <span class="hljs-keyword">let</span> vetoed <span class="hljs-symbol">=</span>
<a id="L318"></a><span class="ln"> 318</span>            s.<span class="hljs-title">Landings</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L319"></a><span class="ln"> 319</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (lid, req) <span class="hljs-symbol">-&gt;</span>
<a id="L320"></a><span class="ln"> 320</span>              <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L321"></a><span class="ln"> 321</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">VetoedBy</span> _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> lid
<a id="L322"></a><span class="ln"> 322</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L323"></a><span class="ln"> 323</span>          <span class="hljs-keyword">for</span> lid <span class="hljs-keyword">in</span> vetoed <span class="hljs-keyword">do</span>
<a id="L324"></a><span class="ln"> 324</span>            <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ResolveVeto</span>(c, lid, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L325"></a><span class="ln"> 325</span>          <span class="hljs-comment">// The concurrent-head-move race — only while a landing effect is</span>
<a id="L326"></a><span class="ln"> 326</span>          <span class="hljs-comment">// pending (Rebasing/Verifying is exactly when a head-move&#39;s</span>
<a id="L327"></a><span class="ln"> 327</span>          <span class="hljs-comment">// diagnosis at land time matters).</span>
<a id="L328"></a><span class="ln"> 328</span>          <span class="hljs-keyword">if</span> pend.<span class="hljs-title">IsSome</span> <span class="hljs-keyword">then</span>
<a id="L329"></a><span class="ln"> 329</span>            <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">SetIntegrationHead</span>(c, altHead, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L330"></a><span class="ln"> 330</span>        <span class="hljs-comment">// default policy: a `NeverBound` or `Vacant` seat has no actor — there is</span>
<a id="L331"></a><span class="ln"> 331</span>        <span class="hljs-comment">// no member to run a conductor-only command, which is exactly the refusal</span>
<a id="L332"></a><span class="ln"> 332</span>        <span class="hljs-comment">// the typed `ConductorVacant` names.</span>
<a id="L333"></a><span class="ln"> 333</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L334"></a><span class="ln"> 334</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L335"></a><span class="ln"> 335</span>        <span class="hljs-keyword">match</span> pend <span class="hljs-keyword">with</span>
<a id="L336"></a><span class="ln"> 336</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">CohortEffect</span>.<span class="hljs-title">Rebase</span>(id, _, _)) <span class="hljs-symbol">-&gt;</span>
<a id="L337"></a><span class="ln"> 337</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RebaseCompleted</span>(id, <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(<span class="hljs-string">&quot;R-&quot;</span> <span class="hljs-symbol">+</span> (<span class="hljs-keyword">let</span> (<span class="hljs-title">LandingId</span> x) <span class="hljs-symbol">=</span> id <span class="hljs-keyword">in</span> x)), cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L338"></a><span class="ln"> 338</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RebaseCompleted</span>(id, <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> [ <span class="hljs-string">&quot;cf&quot;</span> ], cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L339"></a><span class="ln"> 339</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">CohortEffect</span>.<span class="hljs-title">ComputeAffected</span>(id, _, _)) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AffectedComputed</span>(id, [ <span class="hljs-title">TestId</span> <span class="hljs-string">&quot;t&quot;</span> ], cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L340"></a><span class="ln"> 340</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">CohortEffect</span>.<span class="hljs-title">RunTests</span>(id, _)) <span class="hljs-symbol">-&gt;</span>
<a id="L341"></a><span class="ln"> 341</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">TestsCompleted</span>(id, [], cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L342"></a><span class="ln"> 342</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">TestsCompleted</span>(id, [ <span class="hljs-title">TestId</span> <span class="hljs-string">&quot;t&quot;</span> ], cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L343"></a><span class="ln"> 343</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VerificationInconclusive</span>(id, <span class="hljs-string">&quot;x&quot;</span>, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L344"></a><span class="ln"> 344</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">CohortEffect</span>.<span class="hljs-title">FastForward</span>(id, sha, _)) <span class="hljs-symbol">-&gt;</span>
<a id="L345"></a><span class="ln"> 345</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardCompleted</span>(id, sha, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L346"></a><span class="ln"> 346</span>          <span class="hljs-comment">// One retry cycle only — see the block comment above.</span>
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id s.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-keyword">when</span> req.<span class="hljs-title">FastForwardAttempts</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardFailed</span>(id, <span class="hljs-string">&quot;infra-fail&quot;</span>, cohortScope), [<span class="hljs-symbol">||</span>]
<a id="L349"></a><span class="ln"> 349</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L350"></a><span class="ln"> 350</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> () ]
<a id="L351"></a><span class="ln"> 351</span>  
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-comment">/// The result of an exhaustive exploration.</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ExploreResult</span> <span class="hljs-symbol">=</span>
<a id="L354"></a><span class="ln"> 354</span>      { <span class="hljs-comment">/// The number of distinct reachable `(state, pending-effect)` nodes.</span>
<a id="L355"></a><span class="ln"> 355</span>        <span class="hljs-title">Nodes</span><span class="hljs-symbol">:</span> int
<a id="L356"></a><span class="ln"> 356</span>        <span class="hljs-comment">/// True iff the frontier emptied within the cap — i.e. the bounded space</span>
<a id="L357"></a><span class="ln"> 357</span>        <span class="hljs-comment">/// was fully enumerated, so an empty `Violations` is a PROOF, not a sample.</span>
<a id="L358"></a><span class="ln"> 358</span>        <span class="hljs-title">Complete</span><span class="hljs-symbol">:</span> bool
<a id="L359"></a><span class="ln"> 359</span>        <span class="hljs-comment">/// True iff the cap was hit before the frontier emptied (an incomplete,</span>
<a id="L360"></a><span class="ln"> 360</span>        <span class="hljs-comment">/// therefore inconclusive, run — raise the cap).</span>
<a id="L361"></a><span class="ln"> 361</span>        <span class="hljs-title">Capped</span><span class="hljs-symbol">:</span> bool
<a id="L362"></a><span class="ln"> 362</span>        <span class="hljs-comment">/// The distinct named rules that were violated at some reachable state.</span>
<a id="L363"></a><span class="ln"> 363</span>        <span class="hljs-title">Violations</span><span class="hljs-symbol">:</span> string list }
<a id="L364"></a><span class="ln"> 364</span>  
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-comment">/// Enumerate the entire reachable state space of the bounded model through the</span>
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-comment">/// given reducer, checking every rule at every reachable node.</span>
<a id="L367"></a><span class="ln"> 367</span>    <span class="hljs-keyword">let</span> explore (decide<span class="hljs-symbol">:</span> <span class="hljs-title">Decide</span>) (cap<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">ExploreResult</span> <span class="hljs-symbol">=</span>
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-keyword">let</span> visited <span class="hljs-symbol">=</span> <span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> option<span class="hljs-symbol">&gt;</span>(<span class="hljs-title">HashIdentity</span>.<span class="hljs-title">Structural</span>)
<a id="L369"></a><span class="ln"> 369</span>      <span class="hljs-keyword">let</span> frontier <span class="hljs-symbol">=</span> <span class="hljs-title">Queue</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> option<span class="hljs-symbol">&gt;</span>()
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> (<span class="hljs-title">CohortState</span>.empty (), <span class="hljs-title">None</span>)
<a id="L371"></a><span class="ln"> 371</span>      visited.<span class="hljs-title">Add</span> start <span class="hljs-symbol">|&gt;</span> ignore
<a id="L372"></a><span class="ln"> 372</span>      frontier.<span class="hljs-title">Enqueue</span> start
<a id="L373"></a><span class="ln"> 373</span>      <span class="hljs-keyword">let</span> violations <span class="hljs-symbol">=</span> <span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>()
<a id="L374"></a><span class="ln"> 374</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> capped <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-keyword">while</span> frontier.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> capped <span class="hljs-keyword">do</span>
<a id="L376"></a><span class="ln"> 376</span>        <span class="hljs-keyword">let</span> (s, pend) <span class="hljs-symbol">=</span> frontier.<span class="hljs-title">Dequeue</span> ()
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-keyword">for</span> (name, rule) <span class="hljs-keyword">in</span> rules <span class="hljs-keyword">do</span>
<a id="L378"></a><span class="ln"> 378</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (rule s) <span class="hljs-keyword">then</span> violations.<span class="hljs-title">Add</span> name <span class="hljs-symbol">|&gt;</span> ignore
<a id="L379"></a><span class="ln"> 379</span>        <span class="hljs-keyword">for</span> (cmd, ent) <span class="hljs-keyword">in</span> enabled (s, pend) <span class="hljs-keyword">do</span>
<a id="L380"></a><span class="ln"> 380</span>          <span class="hljs-keyword">match</span> decide clock ent s cmd <span class="hljs-keyword">with</span>
<a id="L381"></a><span class="ln"> 381</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(s&#39;, _, effs) <span class="hljs-symbol">-&gt;</span>
<a id="L382"></a><span class="ln"> 382</span>            <span class="hljs-keyword">let</span> pend&#39; <span class="hljs-symbol">=</span>
<a id="L383"></a><span class="ln"> 383</span>              <span class="hljs-keyword">match</span> effs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick landingEffectOf <span class="hljs-keyword">with</span>
<a id="L384"></a><span class="ln"> 384</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> e
<a id="L385"></a><span class="ln"> 385</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> isCompletionCmd cmd <span class="hljs-keyword">then</span> <span class="hljs-title">None</span> <span class="hljs-keyword">else</span> pend
<a id="L386"></a><span class="ln"> 386</span>            <span class="hljs-keyword">let</span> node <span class="hljs-symbol">=</span> (s&#39;, pend&#39;)
<a id="L387"></a><span class="ln"> 387</span>            <span class="hljs-keyword">if</span> visited.<span class="hljs-title">Add</span> node <span class="hljs-keyword">then</span>
<a id="L388"></a><span class="ln"> 388</span>              <span class="hljs-keyword">if</span> visited.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> cap <span class="hljs-keyword">then</span> capped <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span> <span class="hljs-keyword">else</span> frontier.<span class="hljs-title">Enqueue</span> node
<a id="L389"></a><span class="ln"> 389</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L390"></a><span class="ln"> 390</span>      { <span class="hljs-title">Nodes</span> <span class="hljs-symbol">=</span> visited.<span class="hljs-title">Count</span>
<a id="L391"></a><span class="ln"> 391</span>        <span class="hljs-title">Complete</span> <span class="hljs-symbol">=</span> (frontier.<span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> capped)
<a id="L392"></a><span class="ln"> 392</span>        <span class="hljs-title">Capped</span> <span class="hljs-symbol">=</span> capped
<a id="L393"></a><span class="ln"> 393</span>        <span class="hljs-title">Violations</span> <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.ofSeq violations }
<a id="L394"></a><span class="ln"> 394</span>  
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-comment">/// The same enumeration, a level at a time with the level&#39;s nodes spread over every core. Breadth-first search</span>
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-comment">/// has no ordering dependence a proof could lean on: the set of reachable nodes, and the set of rules violated</span>
<a id="L397"></a><span class="ln"> 397</span>    <span class="hljs-comment">/// at some node, are the same whatever order the nodes are expanded in. `decide`, `enabled` and the rules are</span>
<a id="L398"></a><span class="ln"> 398</span>    <span class="hljs-comment">/// pure functions of the state, so expanding nodes concurrently shares nothing but the visited set, which is</span>
<a id="L399"></a><span class="ln"> 399</span>    <span class="hljs-comment">/// concurrent. The sequential `explore` above stays as the reference: a test compares the two node counts.</span>
<a id="L400"></a><span class="ln"> 400</span>    <span class="hljs-keyword">let</span> exploreParallel (decide<span class="hljs-symbol">:</span> <span class="hljs-title">Decide</span>) (cap<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">ExploreResult</span> <span class="hljs-symbol">=</span>
<a id="L401"></a><span class="ln"> 401</span>      <span class="hljs-keyword">let</span> visited <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> option, byte<span class="hljs-symbol">&gt;</span>(<span class="hljs-title">HashIdentity</span>.<span class="hljs-title">Structural</span>)
<a id="L402"></a><span class="ln"> 402</span>      <span class="hljs-keyword">let</span> violations <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, byte<span class="hljs-symbol">&gt;</span>()
<a id="L403"></a><span class="ln"> 403</span>      <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> (<span class="hljs-title">CohortState</span>.empty (), <span class="hljs-title">None</span>)
<a id="L404"></a><span class="ln"> 404</span>      visited.<span class="hljs-title">TryAdd</span>(start, <span class="hljs-number">0uy</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L405"></a><span class="ln"> 405</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> frontier <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> start <span class="hljs-symbol">|</span>]
<a id="L406"></a><span class="ln"> 406</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> capped <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-keyword">while</span> frontier.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> capped <span class="hljs-keyword">do</span>
<a id="L408"></a><span class="ln"> 408</span>        <span class="hljs-keyword">let</span> next <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentBag</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> option<span class="hljs-symbol">&gt;</span>()
<a id="L409"></a><span class="ln"> 409</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Parallel</span>.<span class="hljs-title">ForEach</span>(frontier, <span class="hljs-keyword">fun</span> (s, pend) <span class="hljs-symbol">-&gt;</span>
<a id="L410"></a><span class="ln"> 410</span>          <span class="hljs-keyword">for</span> (name, rule) <span class="hljs-keyword">in</span> rules <span class="hljs-keyword">do</span>
<a id="L411"></a><span class="ln"> 411</span>            <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (rule s) <span class="hljs-keyword">then</span> violations.<span class="hljs-title">TryAdd</span>(name, <span class="hljs-number">0uy</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L412"></a><span class="ln"> 412</span>          <span class="hljs-keyword">for</span> (cmd, ent) <span class="hljs-keyword">in</span> enabled (s, pend) <span class="hljs-keyword">do</span>
<a id="L413"></a><span class="ln"> 413</span>            <span class="hljs-keyword">match</span> decide clock ent s cmd <span class="hljs-keyword">with</span>
<a id="L414"></a><span class="ln"> 414</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(s&#39;, _, effs) <span class="hljs-symbol">-&gt;</span>
<a id="L415"></a><span class="ln"> 415</span>              <span class="hljs-keyword">let</span> pend&#39; <span class="hljs-symbol">=</span>
<a id="L416"></a><span class="ln"> 416</span>                <span class="hljs-keyword">match</span> effs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick landingEffectOf <span class="hljs-keyword">with</span>
<a id="L417"></a><span class="ln"> 417</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> e
<a id="L418"></a><span class="ln"> 418</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> isCompletionCmd cmd <span class="hljs-keyword">then</span> <span class="hljs-title">None</span> <span class="hljs-keyword">else</span> pend
<a id="L419"></a><span class="ln"> 419</span>              <span class="hljs-keyword">if</span> visited.<span class="hljs-title">TryAdd</span>((s&#39;, pend&#39;), <span class="hljs-number">0uy</span>) <span class="hljs-keyword">then</span> next.<span class="hljs-title">Add</span>((s&#39;, pend&#39;))
<a id="L420"></a><span class="ln"> 420</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L421"></a><span class="ln"> 421</span>        <span class="hljs-symbol">|&gt;</span> ignore
<a id="L422"></a><span class="ln"> 422</span>        capped <span class="hljs-symbol">&lt;-</span> visited.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> cap
<a id="L423"></a><span class="ln"> 423</span>        frontier <span class="hljs-symbol">&lt;-</span> next.<span class="hljs-title">ToArray</span>()
<a id="L424"></a><span class="ln"> 424</span>      { <span class="hljs-title">Nodes</span> <span class="hljs-symbol">=</span> visited.<span class="hljs-title">Count</span>
<a id="L425"></a><span class="ln"> 425</span>        <span class="hljs-title">Complete</span> <span class="hljs-symbol">=</span> (frontier.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> capped)
<a id="L426"></a><span class="ln"> 426</span>        <span class="hljs-title">Capped</span> <span class="hljs-symbol">=</span> capped
<a id="L427"></a><span class="ln"> 427</span>        <span class="hljs-title">Violations</span> <span class="hljs-symbol">=</span> violations.<span class="hljs-title">Keys</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.sort <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq }
<a id="L428"></a><span class="ln"> 428</span>  
<a id="L429"></a><span class="ln"> 429</span>    <span class="hljs-comment">/// A generous cap — the bounded model closes at a few thousand nodes, so this</span>
<a id="L430"></a><span class="ln"> 430</span>    <span class="hljs-comment">/// only guards against an accidental unbounded change to the alphabet.</span>
<a id="L431"></a><span class="ln"> 431</span>    <span class="hljs-keyword">let</span> defaultCap <span class="hljs-symbol">=</span> <span class="hljs-number">500_000</span>
<a id="L432"></a><span class="ln"> 432</span>  
<a id="L433"></a><span class="ln"> 433</span>    <span class="hljs-comment">/// PROVE the rules over the real `Cohort.decide` (Exhaustive mode).</span>
<a id="L434"></a><span class="ln"> 434</span>    <span class="hljs-keyword">let</span> proof () <span class="hljs-symbol">:</span> <span class="hljs-title">ExploreResult</span> <span class="hljs-symbol">=</span> exploreParallel (<span class="hljs-keyword">fun</span> c e s cmd <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>.decide c e s cmd) defaultCap
<a id="L435"></a><span class="ln"> 435</span>  
<a id="L436"></a><span class="ln"> 436</span>    <span class="hljs-comment">/// The same proof by the sequential reference explorer, for the test that checks the parallel one against it.</span>
<a id="L437"></a><span class="ln"> 437</span>    <span class="hljs-keyword">let</span> proofSequential () <span class="hljs-symbol">:</span> <span class="hljs-title">ExploreResult</span> <span class="hljs-symbol">=</span> explore (<span class="hljs-keyword">fun</span> c e s cmd <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>.decide c e s cmd) defaultCap
<a id="L438"></a><span class="ln"> 438</span>  
<a id="L439"></a><span class="ln"> 439</span>    <span class="hljs-comment">/// The FAULTS-mode twin: reintroduce the pre-fix RebaseConflict queue-jam — a</span>
<a id="L440"></a><span class="ln"> 440</span>    <span class="hljs-comment">/// rebase conflict blocks the front-of-queue landing but does NOT pop the queue</span>
<a id="L441"></a><span class="ln"> 441</span>    <span class="hljs-comment">/// or advance. Everything else delegates to the real core, so the ONLY</span>
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-comment">/// difference is the missing pop. `NO-TERMINAL-IN-QUEUE` must catch it.</span>
<a id="L443"></a><span class="ln"> 443</span>    <span class="hljs-keyword">let</span> faultRebaseConflictJam <span class="hljs-symbol">:</span> <span class="hljs-title">Decide</span> <span class="hljs-symbol">=</span>
<a id="L444"></a><span class="ln"> 444</span>      <span class="hljs-keyword">fun</span> clk ent state command <span class="hljs-symbol">-&gt;</span>
<a id="L445"></a><span class="ln"> 445</span>        <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L446"></a><span class="ln"> 446</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RebaseCompleted</span>(id, <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> conflictFiles, _) <span class="hljs-keyword">when</span> (state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> id) <span class="hljs-symbol">-&gt;</span>
<a id="L447"></a><span class="ln"> 447</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L448"></a><span class="ln"> 448</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L449"></a><span class="ln"> 449</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L450"></a><span class="ln"> 450</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L451"></a><span class="ln"> 451</span>              <span class="hljs-keyword">let</span> blocked <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">RebaseConflict</span> conflictFiles, <span class="hljs-title">NextAction</span>.<span class="hljs-title">RebaseAndResubmit</span>) }
<a id="L452"></a><span class="ln"> 452</span>              <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(
<a id="L453"></a><span class="ln"> 453</span>                { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id blocked state.<span class="hljs-title">Landings</span> },
<a id="L454"></a><span class="ln"> 454</span>                [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, blocked.<span class="hljs-title">State</span>) ],
<a id="L455"></a><span class="ln"> 455</span>                ([]<span class="hljs-symbol">:</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Member</span><span class="hljs-symbol">&gt;</span> list))
<a id="L456"></a><span class="ln"> 456</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>.decide clk ent state command
<a id="L457"></a><span class="ln"> 457</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>.decide clk ent state command
<a id="L458"></a><span class="ln"> 458</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>.decide clk ent state command
<a id="L459"></a><span class="ln"> 459</span>  
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-comment">/// Explore through the fault twin (Faults mode) — expected to VIOLATE</span>
<a id="L461"></a><span class="ln"> 461</span>    <span class="hljs-comment">/// `NO-TERMINAL-IN-QUEUE`.</span>
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-keyword">let</span> faults () <span class="hljs-symbol">:</span> <span class="hljs-title">ExploreResult</span> <span class="hljs-symbol">=</span> exploreParallel faultRebaseConflictJam defaultCap
<a id="L463"></a><span class="ln"> 463</span>  
</pre></body></html>