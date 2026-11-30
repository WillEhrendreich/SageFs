<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Demos/Scenarios.Cohort.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Demos/Scenarios.Cohort.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// `cohort-landing` (cohort-demo-scenario-plan.md, phase C): a real,</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// checked, 8-beat cohort-coordination demo — TWO real MCP-driven agents</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// (alice, bob) join the daemon&#39;s cohort, claim disjoint files, hit a</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// genuine claim CONFLICT, configure the integration ref, and race a</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// good landing against a breaking one — never a scripted/canned</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// narration: every beat&#39;s `Expect` is proven by a REAL MCP JSON-RPC</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// response from the daemon (`Actors/Agent.fs`&#39;s `parseCohortWire`/</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// `landAndWait` — see those doc comments for exactly how a non-input</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// `LiveActor.Observe` executes this).</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// THE DUAL-SESSION CORRECTION (finding #2 of the plan, verified live</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// against `SageFs/Mcp.fs`&#39;s `memberIdFor`): cohort member identity is</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// bound to the MCP TRANSPORT SESSION, not the `agentName` argument a</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// tool call carries — two `agentName`s driven over ONE shared connection</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// collapse to the SAME member (a live dogfood run proved this: the</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// second `join_cohort` failed with &quot;already a member&quot;). So alice and</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// bob MUST be, and here genuinely ARE, two distinct MCP sessions:</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// `Actors/Agent.fs`&#39;s `sessionFor` gives each `agentName` its own</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// `Rpc.Session` with its own `initialize` handshake the first time this</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// scenario&#39;s wire names that agent, and every following step for that</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// same agent reuses it. Beat 5 (bob&#39;s claim on alice&#39;s file is</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// REJECTED) and beat 6 (alice&#39;s conductor-only `set_integration_ref`</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// succeeds because SHE, not bob, is the conductor) are the two beats</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// that would be a LIE without this correction — collapsed identity</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// would make bob&#39;s own claim &quot;conflict&quot; with bob (never rejected) and</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// would make it ambiguous who &quot;the conductor&quot; even is.</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// HOW THE FIXTURE SHAS/CLAIM-FENCES FLOW AT RUN TIME (the plan&#39;s own</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// &quot;beats 3-8 need runtime values&quot; note): NONE of the runtime values</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// (claim ids/fences, `alice-good`/`bob-break` commit shas) are typed</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// into this file, because none of them exist until the daemon actually</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// answers a real MCP call at record time — this file stays 100% pure</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// data (`Scenario`/`Step` values, no IO), exactly `Domain.fs`&#39;s own</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// &quot;the impure edge is injected, never called from a pure planner&quot;</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// doctrine, applied here to this actor&#39;s own local state instead of the</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// shared `DemoRuntime`.</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">///   - Claim id/fence (beats 3/4, consumed by beats 7/8): captured by</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">///     `Actors/Agent.fs`&#39;s `recordClaim` straight off `acquire_claim`&#39;s</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">///     OWN real response text (`&quot;Acquired claim &lt;id&gt; over &lt;scope&gt;</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">///     (fence=&lt;n&gt;).&quot;`) the moment that step succeeds, keyed by</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">///     `agentName` in `CohortState.claimsFor` — never carried on any</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">///     wire this file writes.</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">///   - `alice-good`/`bob-break` commit shas (beats 7/8): these are git</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">///     BRANCH NAMES in the fixture repo `Runtime.Cohort.prepareFixture`</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">///     (phase A, host-side) creates — real refs, not values this</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">///     pure-data scenario file could ever know ahead of time. Beats 7/8</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">///     wire `shaTag=alice-good`/`shaTag=bob-break` (the REF NAME, not a</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">///     sha) through the `land_and_wait` pseudo-tool; `Actors/Agent.fs`&#39;s</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">///     `FixtureRoot.find`/`resolveGitRefSha` locate the fixture inside</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">///     the cell (a marker-file filesystem search, mirroring how</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">///     `RepoRoot.find` locates the repo checkout — see that module&#39;s own</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">///     doc comment) and run a real `git rev-parse &lt;ref&gt;` in it at CALL</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">///     TIME, turning the ref into the real commit sha `request_landing`</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">///     needs. This is the &quot;cleanest approach&quot; the plan asks this phase</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">///     to pick and document: no new wire field, no Runtime.fs/Wire.fs</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">///     edit, no value this file has to fabricate or guess.</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">///   - `join_cohort`&#39;s own optional `working_directory` argument is left</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">///     OFF the wire entirely for both alice and bob (beats 1/2), rather</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">///     than resolved to the fixture dir at call time the way beats 7/8</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">///     resolve their sha: `join_cohort`&#39;s own doc comment</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">///     (`SageFs/McpTools.fs`) says an omitted `working_directory` falls</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">///     back to &quot;the daemon&#39;s own working directory&quot; — which phase D&#39;s</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">///     `Runtime.Cohort.daemonCwd` makes the fixture dir already (the</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">///     daemon is launched WITH the fixture as its cwd, the plan&#39;s own</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">///     &quot;genuine work&quot; item 1). Omitting therefore reaches the exact same</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">///     resolved session the plan&#39;s more explicit `join_cohort(alice,</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">///     Implementer, fixtureDir)` sketch names, with no extra</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">///     fixture-discovery round trip on the two steps that don&#39;t</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">///     otherwise need one.</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Scenarios</span>.<span class="hljs-title">Cohort</span>
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Domain</span>
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// The record separator `Actors/Agent.fs`&#39;s `parseCohortWire` splits the</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// wire on — see that function&#39;s own doc comment for the full 4-field</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// contract (`agentName&lt;RS&gt;toolName&lt;RS&gt;argsEncoded&lt;RS&gt;expected`) this</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// helper packs. F#&#39;s `` string escape produces the exact same</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// single control character `Agent.fs`&#39;s own literal embeds directly.</span>
<a id="L79"></a><span class="ln">  79</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">RS</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// The two repo-relative files the fixture&#39;s `alice`/`bob` claim before</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// &quot;editing&quot; (beats 3/4/5) — plain string literals, not `SampleFile`/</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// `Sample` (the fixture is not a `Sample` case; it is the throwaway git</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// repo `Runtime.Cohort.fs`, a phase-A host-side module this file does</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// not link against, builds and tears down per recording). Match</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// `Runtime.Cohort.fs`&#39;s own `aliceClaimFile`/`bobClaimFile` constants</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">/// exactly.</span>
<a id="L89"></a><span class="ln">  89</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">AliceClaimFile</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;src/Alice.fs&quot;</span>
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">BobClaimFile</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;src/Bob.fs&quot;</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// Packs one cohort MCP call onto the wire (`Actors/Agent.fs`&#39;s widened</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// `parseCohortWire` — see that function&#39;s doc comment for the exact</span>
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-comment">/// contract this must match byte-for-byte): `agentName` is prepended onto</span>
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// `toolName`&#39;s arguments by the actor itself, so `args` here carries</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// only the REMAINING arguments, as `;;`-delimited `key=value` pairs</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// (`parseArgsEncoded`&#39;s own contract). Mirrors `Scenarios.Agent.fs`&#39;s</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-comment">/// own `mcpStep` helper: `Action.Await Signal.SessionReady` — there is no</span>
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-comment">/// click/type target for a step whose real substance is an MCP tool</span>
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-comment">/// call — and `Expect = PageTextContains(wireSelector, &quot;&quot;)`, the one</span>
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// opaque freeform string a non-input `LiveActor.Observe` receives.</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortStep
<a id="L106"></a><span class="ln"> 106</span>    (caption<span class="hljs-symbol">:</span> string)
<a id="L107"></a><span class="ln"> 107</span>    (agentName<span class="hljs-symbol">:</span> string)
<a id="L108"></a><span class="ln"> 108</span>    (toolName<span class="hljs-symbol">:</span> string)
<a id="L109"></a><span class="ln"> 109</span>    (args<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list)
<a id="L110"></a><span class="ln"> 110</span>    (expected<span class="hljs-symbol">:</span> string)
<a id="L111"></a><span class="ln"> 111</span>    (dwell<span class="hljs-symbol">:</span> <span class="hljs-title">Dwell</span>)
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Step</span> <span class="hljs-symbol">=</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">let</span> argsEncoded <span class="hljs-symbol">=</span>
<a id="L114"></a><span class="ln"> 114</span>      args
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (k, v) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s=%s&quot;</span> k v)
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;;;&quot;</span>
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-keyword">let</span> wireSelector <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s%s%s%s%s%s%s&quot;</span> agentName <span class="hljs-title">RS</span> toolName <span class="hljs-title">RS</span> argsEncoded <span class="hljs-title">RS</span> expected
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>    { <span class="hljs-title">Caption</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Caption</span>.mk caption
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-title">Action</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Await</span> <span class="hljs-title">Signal</span>.<span class="hljs-title">SessionReady</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-title">Expect</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Expectation</span>.<span class="hljs-title">PageTextContains</span>(wireSelector, <span class="hljs-string">&quot;&quot;</span>)
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-title">Dwell</span> <span class="hljs-symbol">=</span> dwell }
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// The 8 beats (cohort-demo-scenario-plan.md&#39;s own numbered list, each</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">/// `expected` substring VERIFIED against the real daemon text it checks,</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">/// not merely assumed from the plan&#39;s own draft wording — see below for</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">/// where this diverges from the plan&#39;s first guess and why):</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">///</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">///   1/8 join_cohort(alice)          — `mid`-rendered identity is</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">///       `&quot;mcp:&lt;transportSessionId&gt;&quot;` (`SageFs/MemberTable.fs`&#39;s own</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">///       `display`), never the literal agent name, so &quot;conductor&quot; (from</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-comment">///       `joinCohort`&#39;s own &quot;You are the conductor (first to join).&quot;</span>
<a id="L134"></a><span class="ln"> 134</span>  <span class="hljs-comment">///       text) is the substring that actually appears — matches the</span>
<a id="L135"></a><span class="ln"> 135</span>  <span class="hljs-comment">///       plan&#39;s own beat 1 exactly.</span>
<a id="L136"></a><span class="ln"> 136</span>  <span class="hljs-comment">///   2/8 join_cohort(bob)            — same identity rendering means</span>
<a id="L137"></a><span class="ln"> 137</span>  <span class="hljs-comment">///       &quot;bob&quot;/&quot;joined&quot; (the plan&#39;s own first guess) is NOT reliably</span>
<a id="L138"></a><span class="ln"> 138</span>  <span class="hljs-comment">///       present verbatim; `&quot;Joined cohort&quot;` (the literal, case-exact</span>
<a id="L139"></a><span class="ln"> 139</span>  <span class="hljs-comment">///       prefix of `joinCohort`&#39;s real success text) is what is checked</span>
<a id="L140"></a><span class="ln"> 140</span>  <span class="hljs-comment">///       instead — still proves a genuine second, successful join.</span>
<a id="L141"></a><span class="ln"> 141</span>  <span class="hljs-comment">///   3/8 acquire_claim(alice, Alice) — &quot;fence&quot; (present in the real</span>
<a id="L142"></a><span class="ln"> 142</span>  <span class="hljs-comment">///       `&quot;... (fence=&lt;n&gt;).&quot;` success text) — matches the plan exactly.</span>
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-comment">///   4/8 acquire_claim(bob, Bob)     — &quot;Acquired claim&quot; (the plan&#39;s own</span>
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">///       &quot;expect claim id&quot; cannot be a literal substring: the id is a</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">///       fresh runtime value with no fixed text to match against ahead</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-comment">///       of time — this is the closest literal, still tool-specific,</span>
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">///       proof of the same fact).</span>
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">///   5/8 acquire_claim(bob, Alice)   — &quot;already claimed by&quot; — THE</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">///       critical proof beat: `Cohort.CohortError.ClaimConflict`&#39;s real</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">///       text is `&quot;The scope %s is already claimed by %s.&quot;` where the</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">///       holder is again rendered as `&quot;mcp:&lt;sid&gt;&quot;`, never literally</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">///       &quot;alice&quot; — so &quot;naming alice&quot; (the plan&#39;s own first-guess wording)</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">///       is not literally true of the rendered text either; &quot;already</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">///       claimed by&quot; is the wording `Actors/Agent.fs`&#39;s own</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">///       `parseCohortWire` doc comment already settled on as the</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">///       MANDATORY specific check here (a generic non-failure sniff</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">///       would wrongly PASS — a rejection response contains no &quot;Error&quot;</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">///       text of its own).</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">///   6/8 set_integration_ref(alice)  — &quot;Integration configured&quot; —</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">///       matches the plan exactly (and is real proof alice, not bob, is</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">///       the conductor: bob would get &quot;not the cohort conductor&quot;).</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-comment">///   7/8 land_and_wait(alice, alice-good) — &quot;Landed&quot;.</span>
<a id="L163"></a><span class="ln"> 163</span>  <span class="hljs-comment">///   8/8 land_and_wait(bob, bob-break)     — &quot;FailingTests&quot; (the real,</span>
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-comment">///       specific `LandingBlocker` case name `Cohort.fs`&#39;s `decide`</span>
<a id="L165"></a><span class="ln"> 165</span>  <span class="hljs-comment">///       assigns a genuine test failure — `Blocked (FailingTests [...],</span>
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-comment">///       FixTests [...])` under `renderCohortFrame`&#39;s `%A` rendering —</span>
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-comment">///       strictly more specific than the plan&#39;s own alternative &quot;Blocked&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-comment">///       guess, which would also match a rebase conflict or a moved head</span>
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-comment">///       for the wrong reason).</span>
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-keyword">let</span> cohortLanding<span class="hljs-symbol">:</span> <span class="hljs-title">Scenario</span> <span class="hljs-symbol">=</span>
<a id="L171"></a><span class="ln"> 171</span>    { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ScenarioId</span>.ofRaw <span class="hljs-string">&quot;cohort-landing&quot;</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-title">Capability</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">Agent</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-title">Client</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Client</span>.<span class="hljs-title">Agent</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-comment">// `record` (Runtime.fs) unconditionally pre-builds `scenario.Sample`</span>
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-comment">// on the host for EVERY scenario, cohort or not</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-comment">// (`buildSampleFromSource repoRoot (Sample.relativePath</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-comment">// scenario.Sample)`) — the lightest real sample keeps that</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-comment">// unavoidable pre-build cheap, mirroring how `agent-mcp`</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-comment">// (`Scenarios.Agent.fs`) picks ITS sample the same way, just the</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-comment">// smallest one rather than `WebappDatastar`: this scenario&#39;s own</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-comment">// real work happens entirely against the separate cohort fixture</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-comment">// (`Runtime.Cohort.fs`), never against this sample project at all.</span>
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-title">App</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AppKind</span>.<span class="hljs-title">NoApp</span>
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-title">Sample</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Sample</span>.<span class="hljs-title">ConsoleTicker</span>
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-title">Layout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LayoutTemplate</span>.<span class="hljs-title">DashboardOnly</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-title">Steps</span> <span class="hljs-symbol">=</span>
<a id="L187"></a><span class="ln"> 187</span>        [ cohortStep
<a id="L188"></a><span class="ln"> 188</span>            <span class="hljs-string">&quot;1/8 &#183; alice joins the cohort — she becomes conductor&quot;</span>
<a id="L189"></a><span class="ln"> 189</span>            <span class="hljs-string">&quot;alice&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>            <span class="hljs-string">&quot;join_cohort&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>            [ <span class="hljs-string">&quot;role&quot;</span>, <span class="hljs-string">&quot;Implementer&quot;</span> ]
<a id="L192"></a><span class="ln"> 192</span>            <span class="hljs-string">&quot;conductor&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>            <span class="hljs-title">Dwell</span>.medium
<a id="L194"></a><span class="ln"> 194</span>          cohortStep
<a id="L195"></a><span class="ln"> 195</span>            <span class="hljs-string">&quot;2/8 &#183; bob joins as a second implementer&quot;</span>
<a id="L196"></a><span class="ln"> 196</span>            <span class="hljs-string">&quot;bob&quot;</span>
<a id="L197"></a><span class="ln"> 197</span>            <span class="hljs-string">&quot;join_cohort&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>            [ <span class="hljs-string">&quot;role&quot;</span>, <span class="hljs-string">&quot;Implementer&quot;</span> ]
<a id="L199"></a><span class="ln"> 199</span>            <span class="hljs-string">&quot;Joined cohort&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>            <span class="hljs-title">Dwell</span>.medium
<a id="L201"></a><span class="ln"> 201</span>          cohortStep
<a id="L202"></a><span class="ln"> 202</span>            (sprintf <span class="hljs-string">&quot;3/8 &#183; alice claims %s — hers to edit&quot;</span> <span class="hljs-title">AliceClaimFile</span>)
<a id="L203"></a><span class="ln"> 203</span>            <span class="hljs-string">&quot;alice&quot;</span>
<a id="L204"></a><span class="ln"> 204</span>            <span class="hljs-string">&quot;acquire_claim&quot;</span>
<a id="L205"></a><span class="ln"> 205</span>            [ <span class="hljs-string">&quot;scope&quot;</span>, sprintf <span class="hljs-string">&quot;file:%s&quot;</span> <span class="hljs-title">AliceClaimFile</span>
<a id="L206"></a><span class="ln"> 206</span>              <span class="hljs-string">&quot;purpose&quot;</span>, <span class="hljs-string">&quot;cohort-landing demo: alice&#39;s own change&quot;</span> ]
<a id="L207"></a><span class="ln"> 207</span>            <span class="hljs-string">&quot;fence&quot;</span>
<a id="L208"></a><span class="ln"> 208</span>            <span class="hljs-title">Dwell</span>.medium
<a id="L209"></a><span class="ln"> 209</span>          cohortStep
<a id="L210"></a><span class="ln"> 210</span>            (sprintf <span class="hljs-string">&quot;4/8 &#183; bob claims %s — disjoint, no conflict&quot;</span> <span class="hljs-title">BobClaimFile</span>)
<a id="L211"></a><span class="ln"> 211</span>            <span class="hljs-string">&quot;bob&quot;</span>
<a id="L212"></a><span class="ln"> 212</span>            <span class="hljs-string">&quot;acquire_claim&quot;</span>
<a id="L213"></a><span class="ln"> 213</span>            [ <span class="hljs-string">&quot;scope&quot;</span>, sprintf <span class="hljs-string">&quot;file:%s&quot;</span> <span class="hljs-title">BobClaimFile</span>
<a id="L214"></a><span class="ln"> 214</span>              <span class="hljs-string">&quot;purpose&quot;</span>, <span class="hljs-string">&quot;cohort-landing demo: bob&#39;s own change&quot;</span> ]
<a id="L215"></a><span class="ln"> 215</span>            <span class="hljs-string">&quot;Acquired claim&quot;</span>
<a id="L216"></a><span class="ln"> 216</span>            <span class="hljs-title">Dwell</span>.medium
<a id="L217"></a><span class="ln"> 217</span>          cohortStep
<a id="L218"></a><span class="ln"> 218</span>            (sprintf <span class="hljs-string">&quot;5/8 &#183; bob tries alice&#39;s %s — REJECTED (conflict)&quot;</span> <span class="hljs-title">AliceClaimFile</span>)
<a id="L219"></a><span class="ln"> 219</span>            <span class="hljs-string">&quot;bob&quot;</span>
<a id="L220"></a><span class="ln"> 220</span>            <span class="hljs-string">&quot;acquire_claim&quot;</span>
<a id="L221"></a><span class="ln"> 221</span>            [ <span class="hljs-string">&quot;scope&quot;</span>, sprintf <span class="hljs-string">&quot;file:%s&quot;</span> <span class="hljs-title">AliceClaimFile</span>
<a id="L222"></a><span class="ln"> 222</span>              <span class="hljs-string">&quot;purpose&quot;</span>, <span class="hljs-string">&quot;cohort-landing demo: bob tries to claim alice&#39;s file&quot;</span> ]
<a id="L223"></a><span class="ln"> 223</span>            <span class="hljs-string">&quot;already claimed by&quot;</span>
<a id="L224"></a><span class="ln"> 224</span>            <span class="hljs-title">Dwell</span>.medium
<a id="L225"></a><span class="ln"> 225</span>          cohortStep
<a id="L226"></a><span class="ln"> 226</span>            <span class="hljs-string">&quot;6/8 &#183; alice sets the integration ref (conductor only)&quot;</span>
<a id="L227"></a><span class="ln"> 227</span>            <span class="hljs-string">&quot;alice&quot;</span>
<a id="L228"></a><span class="ln"> 228</span>            <span class="hljs-string">&quot;set_integration_ref&quot;</span>
<a id="L229"></a><span class="ln"> 229</span>            [ <span class="hljs-string">&quot;integrationRef&quot;</span>, <span class="hljs-string">&quot;HEAD&quot;</span> ]
<a id="L230"></a><span class="ln"> 230</span>            <span class="hljs-string">&quot;Integration configured&quot;</span>
<a id="L231"></a><span class="ln"> 231</span>            <span class="hljs-title">Dwell</span>.medium
<a id="L232"></a><span class="ln"> 232</span>          cohortStep
<a id="L233"></a><span class="ln"> 233</span>            <span class="hljs-string">&quot;7/8 &#183; alice&#39;s good change lands — tests green&quot;</span>
<a id="L234"></a><span class="ln"> 234</span>            <span class="hljs-string">&quot;alice&quot;</span>
<a id="L235"></a><span class="ln"> 235</span>            <span class="hljs-string">&quot;land_and_wait&quot;</span>
<a id="L236"></a><span class="ln"> 236</span>            [ <span class="hljs-string">&quot;shaTag&quot;</span>, <span class="hljs-string">&quot;alice-good&quot;</span>
<a id="L237"></a><span class="ln"> 237</span>              <span class="hljs-string">&quot;statement&quot;</span>, <span class="hljs-string">&quot;cohort-landing demo: alice&#39;s good change (extends test coverage, stays green)&quot;</span> ]
<a id="L238"></a><span class="ln"> 238</span>            <span class="hljs-string">&quot;Landed&quot;</span>
<a id="L239"></a><span class="ln"> 239</span>            <span class="hljs-title">Dwell</span>.long
<a id="L240"></a><span class="ln"> 240</span>          cohortStep
<a id="L241"></a><span class="ln"> 241</span>            <span class="hljs-string">&quot;8/8 &#183; bob&#39;s breaking change is BLOCKED — tests fail&quot;</span>
<a id="L242"></a><span class="ln"> 242</span>            <span class="hljs-string">&quot;bob&quot;</span>
<a id="L243"></a><span class="ln"> 243</span>            <span class="hljs-string">&quot;land_and_wait&quot;</span>
<a id="L244"></a><span class="ln"> 244</span>            [ <span class="hljs-string">&quot;shaTag&quot;</span>, <span class="hljs-string">&quot;bob-break&quot;</span>
<a id="L245"></a><span class="ln"> 245</span>              <span class="hljs-string">&quot;statement&quot;</span>, <span class="hljs-string">&quot;cohort-landing demo: bob&#39;s breaking change (expected to fail verification)&quot;</span> ]
<a id="L246"></a><span class="ln"> 246</span>            <span class="hljs-string">&quot;FailingTests&quot;</span>
<a id="L247"></a><span class="ln"> 247</span>            <span class="hljs-title">Dwell</span>.long ]
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-title">Cost</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CostClass</span>.console
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-title">Masks</span> <span class="hljs-symbol">=</span> [] }
<a id="L250"></a><span class="ln"> 250</span>  
<a id="L251"></a><span class="ln"> 251</span>  <span class="hljs-keyword">let</span> scenarios<span class="hljs-symbol">:</span> <span class="hljs-title">Scenario</span> list <span class="hljs-symbol">=</span> [ cohortLanding ]
<a id="L252"></a><span class="ln"> 252</span>  
</pre></body></html>