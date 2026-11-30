<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/ToolAuthorityGate.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/ToolAuthorityGate.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// The tool-admission gate over the WHOLE tool surface, and the reasoning behind it.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">///</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// WHY THIS IS ITS OWN FILE. It is the decision, and it was accreted into `Mcp.fs`, which is</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// already over its line budget: the prose explaining WHY a role is not a sandbox is worth keeping,</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// and it does not belong in the middle of an adapter file where a reader looking for a route</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// finds it instead. `Mcp.fs` calls in; the decision lives here.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// WHAT CHANGED. Authority gating used to speak only about the ten cohort verbs:</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// `checkCohortAuthorityGate` returned `None` for every other tool name, the caller fell through to</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// the session-state gate, and a caller whose role was `Observer` — a name that reads like a</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// boundary — could call `send_fsharp_code`, `hard_reset_fsi_session` and `run_app` in perfect</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// health. A role name that does not mean anything is worse than no role at all, because it is</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// read as a guarantee.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// The gate is now `Authority -&gt; ToolName -&gt; Result&lt;unit, AuthorityRefusal&gt;` over the closed</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// `Affordances.ToolName` DU, so it is TYPED end to end and an undeclared tool name cannot even be</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// expressed. It intersects the cohort verbs with the old `checkCohortToolAllowed` verdict, so it</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// is strictly STRICTER than the cohort gate was: it can never admit anything that gate refused.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// WHAT THIS IS NOT. A role here is a well-mannered-agent convention plus a refusal a careless</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// agent will hit. IT IS NOT A SANDBOX. `send_fsharp_code` runs arbitrary F# as the same OS user as</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// the daemon — it can read the daemon&#39;s data dir, call the daemon&#39;s loopback with any session id,</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// and read `/proc` — and `run_tests` runs the project&#39;s own test binary, which is user code by</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// another door. Any allow-list containing either of those is ADVISORY AGAINST A HOSTILE AGENT,</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// NOT A BOUNDARY. Containment is a process or credential boundary, never a row in a table. Read</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// `Affordances.fs`&#39;s section header for the long form.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// WHICH SESSION. This gate decides which TOOLS a caller may call. WHERE a member token may call them</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// (the session or checkout its grant is bound to) is `RouteGate.fs`, a separate step with the same</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// &quot;policy, not a sandbox&quot; limit: a role that can eval can run code that routes around both.</span>
<a id="L35"></a><span class="ln">  35</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ToolAuthorityGate</span> <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// What the gate decided, with everything a caller needs to act on it.</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-comment">/// The call goes ahead.</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Admitted</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-comment">/// The call is refused. `reason` says what happened and `nextAction` says what to do about it;</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-comment">/// an agent cannot proceed correctly with only one of those.</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> nextAction<span class="hljs-symbol">:</span> string
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// Fail closed on a tool name the daemon does not register. An undeclared name has no authority</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// policy, and this arm is a SECOND, earlier refusal of the same thing the session-state gate</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-comment">/// would give — it is here so the log says &quot;unknown tool&quot; rather than &quot;wrong role&quot;, which are</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// different faults with different fixes.</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> refuseUnknownTool (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">let</span> refusal <span class="hljs-symbol">=</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.<span class="hljs-title">CapabilityRequired</span> toolName
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">Refused</span>(
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-title">SageFsError</span>.describeForAgent (
<a id="L54"></a><span class="ln">  54</span>          <span class="hljs-title">SageFsError</span>.<span class="hljs-title">CohortActionFailed</span>(
<a id="L55"></a><span class="ln">  55</span>            <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.describe refusal,
<a id="L56"></a><span class="ln">  56</span>            <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.nextAction refusal)),
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.nextAction refusal)
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// Decide one tool call.</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">///</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">/// `authority` is the caller&#39;s, resolved by the CALLER from the owner&#39;s published frame using the</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// BOUND identity — never from a self-declared role argument, which a caller controls. Passing</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// `Anonymous` (no cohort owner wired, e.g. pre-Slice-2 unit tests, or a caller that has not</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// joined) maps to `Working`: it has no seat, so there is no ROLE to narrow it, and the role gate</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// governs what a caller may do to its OWN session. That is NOT &quot;no authority at all&quot; — that</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// would make `join_cohort` unreachable — and it is also not a way around the cohort gate, which</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// still refuses an `Anonymous` caller every verb that needs a seat.</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">///</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// `actedIn` is the label of the cohort the call acted in, so a refusal for a missing seat can say where the caller is not</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// seated.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">let</span> decideIn (actedIn<span class="hljs-symbol">:</span> string) (who<span class="hljs-symbol">:</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>) (authority<span class="hljs-symbol">:</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">ToolName</span>.tryParse toolName <span class="hljs-keyword">with</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> refuseUnknownTool toolName
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> tool <span class="hljs-symbol">-&gt;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-title">Affordances</span>.checkAuthorityAllowed authority tool
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Admitted</span>)
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.defaultWith (<span class="hljs-keyword">fun</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L78"></a><span class="ln">  78</span>          <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>            <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L80"></a><span class="ln">  80</span>            <span class="hljs-comment">// No seat: naming a role would blame the one thing that is not wrong.</span>
<a id="L81"></a><span class="ln">  81</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.<span class="hljs-title">NotSeated</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L82"></a><span class="ln">  82</span>              <span class="hljs-keyword">match</span> actedIn <span class="hljs-keyword">with</span>
<a id="L83"></a><span class="ln">  83</span>              <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s cannot call %s: %s&quot;</span> (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display who) toolName (<span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.describe refusal)
<a id="L84"></a><span class="ln">  84</span>              <span class="hljs-symbol">|</span> scope <span class="hljs-symbol">-&gt;</span>
<a id="L85"></a><span class="ln">  85</span>                sprintf
<a id="L86"></a><span class="ln">  86</span>                  <span class="hljs-string">&quot;%s cannot call %s: this call acted in the cohort %s, and you have no seat there (you have not joined it).&quot;</span>
<a id="L87"></a><span class="ln">  87</span>                  (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display who)
<a id="L88"></a><span class="ln">  88</span>                  toolName
<a id="L89"></a><span class="ln">  89</span>                  scope
<a id="L90"></a><span class="ln">  90</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.<span class="hljs-title">RoleForbids</span> _
<a id="L91"></a><span class="ln">  91</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.<span class="hljs-title">NotInGrant</span> _
<a id="L92"></a><span class="ln">  92</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.<span class="hljs-title">CapabilityRequired</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L93"></a><span class="ln">  93</span>              sprintf
<a id="L94"></a><span class="ln">  94</span>                <span class="hljs-string">&quot;%s cannot call %s (your role is %s): %s&quot;</span>
<a id="L95"></a><span class="ln">  95</span>                (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display who)
<a id="L96"></a><span class="ln">  96</span>                toolName
<a id="L97"></a><span class="ln">  97</span>                (<span class="hljs-title">Affordances</span>.<span class="hljs-title">ToolRole</span>.toToken (<span class="hljs-title">Affordances</span>.authorityRoleOf authority))
<a id="L98"></a><span class="ln">  98</span>                (<span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.describe refusal)
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-title">Refused</span>(
<a id="L100"></a><span class="ln"> 100</span>            <span class="hljs-title">SageFsError</span>.describeForAgent (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">CohortActionFailed</span>(reason, <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.nextAction refusal)),
<a id="L101"></a><span class="ln"> 101</span>            <span class="hljs-title">Affordances</span>.<span class="hljs-title">AuthorityRefusal</span>.nextAction refusal))
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// `decideIn` for a caller that has no cohort to name (a pure unit test, a tool that acts on no cohort).</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> decide (who<span class="hljs-symbol">:</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>) (authority<span class="hljs-symbol">:</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>      decideIn <span class="hljs-string">&quot;&quot;</span> who authority toolName
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-comment">/// The caller&#39;s authority, read from the owner&#39;s published frame — wait-free, never a mailbox</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-comment">/// round trip. `None` owner means `Anonymous`, which `ofAuthority` maps to `Working` for the same</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-comment">/// reason an unjoined caller with an owner is: no seat, no role to narrow it, own session only.</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">let</span> authorityOf
<a id="L111"></a><span class="ln"> 111</span>      (owner<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortOwner</span>.<span class="hljs-title">Handle</span> option)
<a id="L112"></a><span class="ln"> 112</span>      (who<span class="hljs-symbol">:</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>)
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-keyword">match</span> owner <span class="hljs-keyword">with</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> o <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Affordances</span>.authorityOfMember who (o.<span class="hljs-title">ReadFrame</span>())
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span>
</pre></body></html>