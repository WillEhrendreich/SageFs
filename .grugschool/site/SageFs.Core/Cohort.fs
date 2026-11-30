<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Cohort.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/Cohort.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// The pure cohort core (sagefs-multiagent-vision.md &#167;5.1, &#167;5.2, &#167;5.4, &#167;5.7, &#167;7.1, &#167;7.3;</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Phase 1 item 7, &#167;10). One `decide` turns a command into a new state plus recorded</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// events plus effects-as-data; `replay` folds a recorded ledger back into that same</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// state; `project` turns a ledger head plus session snapshots into the flat,</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// index-aligned `CohortFrame` read model. No IO, no `DateTime.UtcNow`, no</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// `Guid.NewGuid()` anywhere in this file — time and randomness are parameters, so</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// every race a caller can construct is a reproducible, shrinkable test input.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// Scope notes — read before extending this module:</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">///</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// - **Member identity is opaque.** Every type here is generic over `&#39;m` (with</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///   `comparison` where it is used as a Map key). The canonical `MemberId` DU</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">///   (browser tab / MCP transport / minted, &#167;4.1) is Phase 1 item 8&#39;s concern and</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///   plugs in at integration by instantiating `&#39;m = MemberId`; this module must</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">///   never assume anything about `&#39;m` beyond equality and ordering. Because the</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///   acting member is always the caller-supplied `&#39;m` value (never a self-declared</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///   display string), claim/landing mutations are bound to identity by</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///   construction — there is no channel through which one member&#39;s command can</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///   mutate another member&#39;s claim by merely naming itself the same thing.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// - **`Authority`/`JoinableRole` are included** because the vision asks for their</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///   shape here (&#167;4.2). Phase 1 item 8 added `Authority.present` (a total, pure</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///   lookup — `CohortState.Conductor` is the only door) and wired `decide` to</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///   check it on the two conductor-only commands (`ReassignClaim`,</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///   `DelegateConductor`). The total `cohortTools : SessionState * Authority *</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///   CohortPhase -&gt; Set&lt;ToolName&gt;` affordance function that *consumes* `Authority`</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">///   for MCP tool-listing filtering, and its solo-user-invariant property (&#167;7.3</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">///   #8), is still Phase 1 item 11 (&#167;8.1) — it would require depending on</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">///   `Affordances.fs`/`SessionState`, which sits outside this island. Likewise the</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">///   MCP-boundary `Authority.tryPresent : MemberId -&gt; CohortState -&gt; Result&lt;Authority,</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">///   SageFsError&gt;` the vision text names (token presentation at the transport</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">///   edge) is a later item&#39;s concern — this module&#39;s `present` is pure state, so</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">///   it is total and returns `Authority&lt;&#39;m&gt;` directly, never `SageFsError`.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// - **`Decision`/`record_decision`** (the ledger&#39;s human-facing decision log, the</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">///   second half of &#167;5.2) is Phase 1 item 10, not built here. The ledger</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">///   primitive this file *does* build (`LedgerEntry`/`replay`) is what item 10</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">///   will read and what a `Decision` will be appended alongside.</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// - **`CohortFrame` here is trimmed to what `decide`&#39;s own state and test</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">///   outcomes can produce**: members, claims, and the three test bitplanes. The</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">///   remaining &#167;5.7 fields (`LedgerTail`, `Queue`/`LandingSummary`, `Waits`,</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">///   `LaneEvents`, `Spans`, `Budget`, the territory map, the symbol coupling</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">///   masks) belong to later phase items (&#167;5.4&#39;s landing queue as its own read</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">///   projection, &#167;6.5&#39;s cockpit, &#167;3.4&#39;s budgets) whose types do not exist yet.</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">///   Speculative placeholder fields for them here would be dead weight the</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">///   roast doctrine explicitly bans; they are left for those items to add.</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// - **`Measures.seq` from the vision text is `Measures.ledgerSeq` here.** A</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">///   throwaway `dotnet fsi` compile check confirmed that a measure type literally</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">///   named `seq` shadows both `seq&lt;&#39;T&gt;` type annotations and the `seq { }`</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">///   computation-expression builder for every file that `open`s the module it is</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">///   defined in — and `SageFs.Core/Measures.fs` is already `open`ed by files that</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">///   use `seq { }` (e.g. `Features/LiveTestingTypes.fs`). That is a real,</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">///   repo-wide collision, not a hypothetical one, so the ledger/frame version</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">///   measure is named `ledgerSeq` instead; it is the same integer the vision</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">///   describes (dense, cohort-monotonic, also the `CohortFrame.Version`).</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// - **`fork` (&#167;5.2&#39;s `atSeq` forking) is not built here.** Item 7&#39;s brief is</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">///   `decide` + `replay` + `project` + the seventeen properties; `fork` is a thin</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">///   wrapper over `replay (prefix atSeq)` plus a `Forked` event this module does</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">///   not yet define, and is left for whichever item actually consumes it.</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Cohort</span> <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">// ── Time and randomness as parameters (&#167;7.1) ──────────────────────────────</span>
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// When a command arrived. Never read from `DateTime.UtcNow` inside `decide`.</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Clock</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// The bytes a token/id is minted from. Never read from `Guid.NewGuid()` inside</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// `decide`. Empty is valid (mints a fixed placeholder id) for callers that do</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// not need entropy — no command in this module *requires* non-empty entropy.</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Entropy</span> <span class="hljs-symbol">=</span> byte[]
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">// ── Test identity (local, minimal — &#167;5.3&#39;s TestRunKey/InputHash overhaul is a</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">//    separate item; the cohort core only needs an opaque, orderable test id to</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">//    shape the matrix bitplanes in `project`) ──────────────────────────────</span>
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span> <span class="hljs-keyword">of</span> string
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">// ── Claim/landing identifiers, minted from entropy (never Guid.NewGuid) ────</span>
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimId</span> <span class="hljs-keyword">of</span> string
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingId</span> <span class="hljs-keyword">of</span> string
<a id="L86"></a><span class="ln">  86</span>  
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">// ── Claim scope (&#167;5.1) ──────────────────────────────────────────────────</span>
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// v1 is deliberately small: `File`/`Project`, exclusive only. The `Module`/</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// `Symbol`/`Contract` cases the vision puts in this DU from day one (so</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// `overlaps` is total from day one) are Phase 3 (&#167;6.1) — they are not added</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// here because nothing in this module constructs them yet, and an unused case</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">/// with no producer is exactly the speculative surface &#167;1&#39;s roast complains</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-comment">/// about. Extending the DU when Phase 3 lands is a compile error everywhere the</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// match was not extended — that is the intended forcing function.</span>
<a id="L96"></a><span class="ln">  96</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">File</span> <span class="hljs-keyword">of</span> repoRelativePath<span class="hljs-symbol">:</span> string
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Project</span> <span class="hljs-keyword">of</span> fsprojRelativePath<span class="hljs-symbol">:</span> string
<a id="L100"></a><span class="ln"> 100</span>  
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">/// Why a claim path is not a repo-relative path.</span>
<a id="L102"></a><span class="ln"> 102</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">PathRefusal</span> <span class="hljs-symbol">=</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-comment">/// Rooted (`/etc/x`, `C:\x`, `\\host\share`): not relative to the repo.</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Absolute</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-comment">/// `..` climbs out of the repo before it comes back (`../x`, `a/../../x`).</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EscapesRoot</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-comment">/// The one canonical spelling of a repo-relative path. A claim path was only</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-comment">/// ever normalized by swapping `\` for `/`, so `src/Foo/../Bar/x.fs` did not</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// overlap `src/Bar/x.fs`: a claim could be held twice, and a prefix check</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-comment">/// written as `StartsWith &quot;src/Foo/&quot;` let `src/Foo/../Bar/x.fs` through.</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-comment">/// Both separators are the same, `.` and empty segments vanish, `..` removes</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">/// the segment before it, a path that climbs out of the repo is refused (never</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// clamped to the root), and a rooted path is not repo-relative at all. The</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// result has no leading or trailing slash; the repo root is the empty string.</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ClaimPath</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isDriveRooted (slashed<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>        slashed.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">2</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Char</span>.<span class="hljs-title">IsLetter</span> slashed.[<span class="hljs-number">0</span>] <span class="hljs-symbol">&amp;&amp;</span> slashed.[<span class="hljs-number">1</span>] <span class="hljs-symbol">=</span> &#39;<span class="hljs-symbol">:</span>&#39;
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-keyword">let</span> tryCanonical (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">PathRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-keyword">let</span> slashed <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">match</span> slashed.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;/&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">||</span> isDriveRooted slashed <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">PathRefusal</span>.<span class="hljs-title">Absolute</span> raw)
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L126"></a><span class="ln"> 126</span>          slashed.<span class="hljs-title">Split</span>(&#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L127"></a><span class="ln"> 127</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.fold
<a id="L128"></a><span class="ln"> 128</span>            (<span class="hljs-keyword">fun</span> acc segment <span class="hljs-symbol">-&gt;</span>
<a id="L129"></a><span class="ln"> 129</span>              <span class="hljs-keyword">match</span> acc, segment <span class="hljs-keyword">with</span>
<a id="L130"></a><span class="ln"> 130</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _, _ <span class="hljs-symbol">-&gt;</span> acc
<a id="L131"></a><span class="ln"> 131</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _, <span class="hljs-string">&quot;&quot;</span>
<a id="L132"></a><span class="ln"> 132</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _, <span class="hljs-string">&quot;.&quot;</span> <span class="hljs-symbol">-&gt;</span> acc
<a id="L133"></a><span class="ln"> 133</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> stack, <span class="hljs-string">&quot;..&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L134"></a><span class="ln"> 134</span>                <span class="hljs-keyword">match</span> stack <span class="hljs-keyword">with</span>
<a id="L135"></a><span class="ln"> 135</span>                <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">PathRefusal</span>.<span class="hljs-title">EscapesRoot</span> raw)
<a id="L136"></a><span class="ln"> 136</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> rest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> rest
<a id="L137"></a><span class="ln"> 137</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> stack, name <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(name <span class="hljs-symbol">::</span> stack))
<a id="L138"></a><span class="ln"> 138</span>            (<span class="hljs-title">Ok</span> [])
<a id="L139"></a><span class="ln"> 139</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> stack <span class="hljs-symbol">-&gt;</span> stack <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;/&quot;</span>)
<a id="L140"></a><span class="ln"> 140</span>  
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-comment">/// The canonical path where there is one, and the plain `/`-separated text</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-comment">/// where there is not (an escaping or rooted path overlaps nothing in the</span>
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-comment">/// repo anyway). Total, for the comparisons below, which must not throw.</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-keyword">let</span> canonicalOrRaw (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-keyword">match</span> tryCanonical raw <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> canonical <span class="hljs-symbol">-&gt;</span> canonical
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> raw.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> normalize (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimPath</span>.canonicalOrRaw path
<a id="L151"></a><span class="ln"> 151</span>  
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-comment">/// The scope with its path canonicalized, or why it cannot be. The MCP</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-comment">/// boundary stores the canonical scope, so what the cohort holds is what</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-comment">/// `overlaps` compares.</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-keyword">let</span> tryCanonical (scope<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimScope</span>, <span class="hljs-title">PathRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-keyword">match</span> scope <span class="hljs-keyword">with</span>
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> path <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimPath</span>.tryCanonical path <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> path <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimPath</span>.tryCanonical path <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span>
<a id="L159"></a><span class="ln"> 159</span>  
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-comment">/// `Project` claims a directory (the fsproj&#39;s own directory), not the fsproj</span>
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-comment">/// file itself — a `File` overlaps a `Project` iff it is under that directory.</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> projectDir (fsprojRelativePath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> normalize fsprojRelativePath
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-keyword">match</span> n.<span class="hljs-title">LastIndexOf</span> &#39;<span class="hljs-symbol">/</span>&#39; <span class="hljs-keyword">with</span>
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|</span> i <span class="hljs-symbol">-&gt;</span> n.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, i)
<a id="L167"></a><span class="ln"> 167</span>  
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> underDir (dir<span class="hljs-symbol">:</span> string) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-title">PathContainment</span>.isWithinCanonical (normalize dir) (normalize path)
<a id="L170"></a><span class="ln"> 170</span>  
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-comment">/// Path arithmetic, never a regex per claim (&#167;5.1). `File` overlaps `File`</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-comment">/// iff they name the same path; `Project` overlaps `Project` iff either</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-comment">/// directory contains the other; `File`/`Project` overlap iff the file is</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-comment">/// under the project&#39;s directory.</span>
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-keyword">let</span> overlaps (a<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-keyword">match</span> a, b <span class="hljs-keyword">with</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> fa, <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> fb <span class="hljs-symbol">-&gt;</span> normalize fa <span class="hljs-symbol">=</span> normalize fb
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> pa, <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> pb <span class="hljs-symbol">-&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>          <span class="hljs-keyword">let</span> da, db <span class="hljs-symbol">=</span> projectDir pa, projectDir pb
<a id="L180"></a><span class="ln"> 180</span>          da <span class="hljs-symbol">=</span> db <span class="hljs-symbol">||</span> underDir da db <span class="hljs-symbol">||</span> underDir db da
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> f, <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> p
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> p, <span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> f <span class="hljs-symbol">-&gt;</span> underDir (projectDir p) f
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">// ── Bounded free-text (&#167;4.3, &#167;5.2) ─────────────────────────────────────</span>
<a id="L185"></a><span class="ln"> 185</span>  
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// &quot;I am acquiring this claim because ...&quot;: one line, bounded. Constructed only</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// via `Purpose.tryCreate`.</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Purpose</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Purpose</span> <span class="hljs-keyword">of</span> string
<a id="L189"></a><span class="ln"> 189</span>  
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Purpose</span> <span class="hljs-symbol">=</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-keyword">let</span> maxLength <span class="hljs-symbol">=</span> <span class="hljs-number">200</span>
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-keyword">let</span> tryCreate (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Purpose</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-keyword">if</span> isNull raw <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;purpose is null&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-keyword">else</span>
<a id="L196"></a><span class="ln"> 196</span>          <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Trim</span>()
<a id="L197"></a><span class="ln"> 197</span>          <span class="hljs-keyword">if</span> trimmed.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;purpose is empty&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>          <span class="hljs-keyword">elif</span> trimmed.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> maxLength <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;purpose exceeds %d characters&quot;</span> maxLength)
<a id="L199"></a><span class="ln"> 199</span>          <span class="hljs-keyword">elif</span> trimmed.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;\n&quot;</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;purpose must be one line&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-keyword">else</span> <span class="hljs-title">Ok</span> (<span class="hljs-title">Purpose</span> trimmed)
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">Purpose</span> p) <span class="hljs-symbol">=</span> p
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-comment">/// A landing&#39;s &quot;why&quot;, becomes the squash/merge message body: bounded, may be a</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-comment">/// paragraph (unlike `Purpose`, newlines are allowed). Constructed only via</span>
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// `Statement.tryCreate`. (Also the primitive `Decision.Statement`, &#167;5.2, will</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-comment">/// reuse once decisions are built — Phase 1 item 10.)</span>
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Statement</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Statement</span> <span class="hljs-keyword">of</span> string
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Statement</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-keyword">let</span> maxLength <span class="hljs-symbol">=</span> <span class="hljs-number">1000</span>
<a id="L212"></a><span class="ln"> 212</span>  
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-keyword">let</span> tryCreate (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Statement</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-keyword">if</span> isNull raw <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;statement is null&quot;</span>
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-keyword">else</span>
<a id="L216"></a><span class="ln"> 216</span>          <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Trim</span>()
<a id="L217"></a><span class="ln"> 217</span>          <span class="hljs-keyword">if</span> trimmed.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;statement is empty&quot;</span>
<a id="L218"></a><span class="ln"> 218</span>          <span class="hljs-keyword">elif</span> trimmed.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> maxLength <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;statement exceeds %d characters&quot;</span> maxLength)
<a id="L219"></a><span class="ln"> 219</span>          <span class="hljs-keyword">else</span> <span class="hljs-title">Ok</span> (<span class="hljs-title">Statement</span> trimmed)
<a id="L220"></a><span class="ln"> 220</span>  
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">Statement</span> s) <span class="hljs-symbol">=</span> s
<a id="L222"></a><span class="ln"> 222</span>  
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-comment">// ── Authority (shape only — &#167;4.2; enforcement wiring is Phase 1 item 8) ────</span>
<a id="L224"></a><span class="ln"> 224</span>  
<a id="L225"></a><span class="ln"> 225</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">JoinableRole</span> <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Implementer</span>
<a id="L228"></a><span class="ln"> 228</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verifier</span>
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Observer</span>
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-comment">/// A capability, not a role name (&#167;4.2): `Conductor` is a binding this module</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-comment">/// will move via a future `delegate_conductor` command (item 8), never a value</span>
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">/// a caller can assert about itself. Not yet consulted by `decide` — see the</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-comment">/// module-level scope note.</span>
<a id="L235"></a><span class="ln"> 235</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L237"></a><span class="ln"> 237</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">JoinableRole</span>
<a id="L238"></a><span class="ln"> 238</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Conductor</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Anonymous</span>
<a id="L240"></a><span class="ln"> 240</span>  
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-comment">// ── Membership (&#167;4.1, &#167;4.3) ────────────────────────────────────────────</span>
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MemberPresence</span> <span class="hljs-symbol">=</span>
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Present</span>
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Departed</span> <span class="hljs-keyword">of</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L247"></a><span class="ln"> 247</span>  
<a id="L248"></a><span class="ln"> 248</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MemberRecord</span> <span class="hljs-symbol">=</span> {
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-title">Role</span><span class="hljs-symbol">:</span> <span class="hljs-title">JoinableRole</span>
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-title">Presence</span><span class="hljs-symbol">:</span> <span class="hljs-title">MemberPresence</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-title">LastRenewal</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-comment">/// Which SESSION (checkout) this member works in, if any (item 13c,</span>
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-comment">/// sagefs-multiagent-vision.md). `None` means the member joined without a</span>
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-comment">/// resolvable session — still a full member, just absent from the test</span>
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-comment">/// matrix (`CohortOwner.frameOf` only attributes a row to members with</span>
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-comment">/// `Some sid`). Set once at `Join` time; there is no v1 command to rebind</span>
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-comment">/// it after joining (a member who switches checkouts departs and rejoins).</span>
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-title">Session</span><span class="hljs-symbol">:</span> string option
<a id="L259"></a><span class="ln"> 259</span>    }
<a id="L260"></a><span class="ln"> 260</span>  
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-comment">/// WHY the conductor seat is empty (&#167;4.2&#39;s binding, made a real state).</span>
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-comment">/// A closed set, because the reason is exactly what tells the caller who to</span>
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-comment">/// go and do something about it: `ConductorLeft`/`Revoked` are a person</span>
<a id="L264"></a><span class="ln"> 264</span>    <span class="hljs-comment">/// walking away (their claims were orphaned, a human may want to hand them</span>
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-comment">/// on), `LeaseLapsed` is silence (their work is still on disk, they may be</span>
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-comment">/// coming back), and `NeverBound` is a cohort nobody has joined yet — no</span>
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-comment">/// former conductor, nothing to escalate.</span>
<a id="L268"></a><span class="ln"> 268</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L269"></a><span class="ln"> 269</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">VacancyReason</span> <span class="hljs-symbol">=</span>
<a id="L270"></a><span class="ln"> 270</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorLeft</span>
<a id="L271"></a><span class="ln"> 271</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LeaseLapsed</span>
<a id="L272"></a><span class="ln"> 272</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Revoked</span>
<a id="L273"></a><span class="ln"> 273</span>      <span class="hljs-comment">/// The seat was NEVER held — no conductor has ever been bound. Distinct</span>
<a id="L274"></a><span class="ln"> 274</span>      <span class="hljs-comment">/// from a vacancy: there is nobody who left, so there is no one to</span>
<a id="L275"></a><span class="ln"> 275</span>      <span class="hljs-comment">/// reinstate and nothing to reassign.</span>
<a id="L276"></a><span class="ln"> 276</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NeverBound</span>
<a id="L277"></a><span class="ln"> 277</span>      <span class="hljs-comment">/// A person replaced a holder whose connection was gone (`ReplaceConductor`). It is the reason carried by the</span>
<a id="L278"></a><span class="ln"> 278</span>      <span class="hljs-comment">/// seat that ended, in `ConductorReplaced`&#39;s `ended`; the seat itself is never empty, it moves to the</span>
<a id="L279"></a><span class="ln"> 279</span>      <span class="hljs-comment">/// replacement in the same step.</span>
<a id="L280"></a><span class="ln"> 280</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Replaced</span>
<a id="L281"></a><span class="ln"> 281</span>  
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// The conductor binding (&#167;4.2) as a CLOSED SET rather than an `&#39;m option`.</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">///</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-comment">/// The bare option could express &quot;departed but still conductor&quot; — and did.</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-comment">/// `Authority.present` checked the binding before presence, so a conductor</span>
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-comment">/// who left (or whose lease lapsed) while their transport connection stayed</span>
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-comment">/// alive kept the highest authority; `departMember` never cleared the</span>
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-comment">/// binding and `Retention.membersToPurge` explicitly exempted the conductor,</span>
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-comment">/// so that seat could never age out. One option case had to mean two</span>
<a id="L290"></a><span class="ln"> 290</span>    <span class="hljs-comment">/// different things depending on a field you had to go and look up.</span>
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-comment">///</span>
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-comment">/// These three cases cannot:</span>
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-comment">///</span>
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-comment">///   * `Bound m` INVARIANT: `m` is Present. The only site that writes it is</span>
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-comment">///     `decide`&#39;s `Join` (from `NeverBound`) and `DelegateConductor` (which</span>
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-comment">///     requires the target to be Present). The only site that could break</span>
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-comment">///     it — `departMember` — moves `Bound m` to `Vacant` in the SAME step it</span>
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-comment">///     marks `m` Departed, so the state &quot;Bound to someone who is gone&quot; is</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-comment">///     not writable at all.</span>
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-comment">///   * `Vacant` is a state to be RESOLVED, not a missing value: it names</span>
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-comment">///     who held the seat, since when, and why it emptied, and it is what a</span>
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-comment">///     conductor-only command refuses with so the caller learns the seat is</span>
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-comment">///     empty rather than merely that they are not in it.</span>
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-comment">///   * `NeverBound` is not the same thing as `Vacant` and must not be</span>
<a id="L305"></a><span class="ln"> 305</span>    <span class="hljs-comment">///     conflated with `None`-by-default: nobody has ever been conductor, so</span>
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-comment">///     there is no former holder and no one to reinstate.</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-comment">///</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-comment">/// There is deliberately NO auto-promotion on vacancy: a seat emptied by a</span>
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-comment">/// lease timeout must be filled by a human, not by a machine silently</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-comment">/// promoting the next worker on the strength of a timer.</span>
<a id="L311"></a><span class="ln"> 311</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ConductorBinding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L313"></a><span class="ln"> 313</span>      <span class="hljs-comment">/// Nobody has ever been conductor (an empty cohort, before the first join).</span>
<a id="L314"></a><span class="ln"> 314</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NeverBound</span>
<a id="L315"></a><span class="ln"> 315</span>      <span class="hljs-comment">/// INVARIANT: this member is `MemberPresence.Present`. See the type doc.</span>
<a id="L316"></a><span class="ln"> 316</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Bound</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L317"></a><span class="ln"> 317</span>      <span class="hljs-comment">/// The seat is EMPTY. Nobody holds conductor authority, not even the</span>
<a id="L318"></a><span class="ln"> 318</span>      <span class="hljs-comment">/// former holder — a departed conductor is an ordinary (or absent) member.</span>
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Vacant</span> <span class="hljs-keyword">of</span> former<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span> <span class="hljs-symbol">*</span> why<span class="hljs-symbol">:</span> <span class="hljs-title">VacancyReason</span>
<a id="L320"></a><span class="ln"> 320</span>  
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-comment">// ── Claims (&#167;5.1, &#167;4.3) ─────────────────────────────────────────────────</span>
<a id="L322"></a><span class="ln"> 322</span>  
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-comment">/// The holder lives IN the state, not beside it — a record with a top-level</span>
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-comment">/// `Holder` field plus a `Released` state could express &quot;released, still held&quot;;</span>
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-comment">/// folding the holder into the state makes that unwritable (&#167;4.3).</span>
<a id="L326"></a><span class="ln"> 326</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClaimState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L328"></a><span class="ln"> 328</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Held</span> <span class="hljs-keyword">of</span> holder<span class="hljs-symbol">:</span> &#39;m
<a id="L329"></a><span class="ln"> 329</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Orphaned</span> <span class="hljs-keyword">of</span> previousHolder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L330"></a><span class="ln"> 330</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Released</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L331"></a><span class="ln"> 331</span>  
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L333"></a><span class="ln"> 333</span>      <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span>
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-title">Fence</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L335"></a><span class="ln"> 335</span>      <span class="hljs-title">Scope</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-title">Purpose</span><span class="hljs-symbol">:</span> <span class="hljs-title">Purpose</span>
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-title">Since</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-title">State</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClaimState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L339"></a><span class="ln"> 339</span>    }
<a id="L340"></a><span class="ln"> 340</span>  
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-comment">/// WHY `Retention.sweep` removed a claim from `CohortState` — carried on</span>
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-comment">/// the `ClaimPruned` event so the ledger records the reason, never just the</span>
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-comment">/// fact. `SupersededBy` names the claim that now covers the same scope.</span>
<a id="L344"></a><span class="ln"> 344</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClaimPruneReason</span> <span class="hljs-symbol">=</span>
<a id="L346"></a><span class="ln"> 346</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OrphanedPastRetention</span> <span class="hljs-keyword">of</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L347"></a><span class="ln"> 347</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReleasedPastRetention</span> <span class="hljs-keyword">of</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L348"></a><span class="ln"> 348</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SupersededBy</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span>
<a id="L349"></a><span class="ln"> 349</span>  
<a id="L350"></a><span class="ln"> 350</span>    <span class="hljs-comment">/// Where a claim stands for a conductor who wants to clear it, read from the claim and the lease of whoever holds it.</span>
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-comment">/// One answer for `decide`&#39;s `ClearClaim`, the status text that tells the conductor a claim is clearable, and the</span>
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-comment">/// simulation&#39;s rules, so they cannot disagree about what &quot;silent&quot; means: a holder is silent once its lease has gone</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-comment">/// `Timeouts.cohortHolderSilentAfter` without a renewal, the same measure the seat&#39;s holder is called silent by.</span>
<a id="L354"></a><span class="ln"> 354</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L355"></a><span class="ln"> 355</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClaimStanding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-comment">/// Held by a member whose lease has not been renewed for the silence window: its connection is gone.</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SilentHolder</span> <span class="hljs-keyword">of</span> holder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> silentFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-comment">/// Held by a member that is here: its lease was renewed inside the window.</span>
<a id="L359"></a><span class="ln"> 359</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ActiveHolder</span> <span class="hljs-keyword">of</span> holder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> silentFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L360"></a><span class="ln"> 360</span>      <span class="hljs-comment">/// Orphaned: nobody holds it, and `former` is the member that did.</span>
<a id="L361"></a><span class="ln"> 361</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoHolder</span> <span class="hljs-keyword">of</span> former<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> silentFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-comment">/// Released already: nothing is held and there is nothing to clear.</span>
<a id="L363"></a><span class="ln"> 363</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Released</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L364"></a><span class="ln"> 364</span>  
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-comment">/// Why a conductor&#39;s `ClearClaim` was refused for a claim it was allowed to look at. The rule and what to do next are</span>
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-comment">/// both in the case: `HolderActive` carries how long the holder has been silent and how long it must be.</span>
<a id="L367"></a><span class="ln"> 367</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L368"></a><span class="ln"> 368</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClearRefusal</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L369"></a><span class="ln"> 369</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HolderActive</span> <span class="hljs-keyword">of</span> holder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> silentFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> clearableAfter<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AlreadyReleased</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L371"></a><span class="ln"> 371</span>  
<a id="L372"></a><span class="ln"> 372</span>    <span class="hljs-comment">// ── Landing (&#167;5.4) ──────────────────────────────────────────────────────</span>
<a id="L373"></a><span class="ln"> 373</span>  
<a id="L374"></a><span class="ln"> 374</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L375"></a><span class="ln"> 375</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">NextAction</span> <span class="hljs-symbol">=</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RebaseAndResubmit</span>
<a id="L377"></a><span class="ln"> 377</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AwaitConductor</span>
<a id="L378"></a><span class="ln"> 378</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FixTests</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TestId</span> list
<a id="L379"></a><span class="ln"> 379</span>      <span class="hljs-comment">/// The landing&#39;s commit does not compile: fix the source it carries and request the landing again.</span>
<a id="L380"></a><span class="ln"> 380</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FixTheBuild</span>
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Withdraw</span>
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-comment">/// Trimmed to the blockers `decide` (this item) can actually produce.</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-comment">/// `OutsideClaims`/`ClaimOverlap`/`ContractChangedWithoutDecision` need a git</span>
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-comment">/// diff&#39;s file list, which only exists once the shell&#39;s `ComputeAffected`</span>
<a id="L386"></a><span class="ln"> 386</span>    <span class="hljs-comment">/// effect reports it back with that detail (&#167;5.4&#39;s `LandingEffect.ComputeAffected`</span>
<a id="L387"></a><span class="ln"> 387</span>    <span class="hljs-comment">/// today only carries shas) — adding those blockers speculatively, before any</span>
<a id="L388"></a><span class="ln"> 388</span>    <span class="hljs-comment">/// command can construct them, is exactly the dead-weight the roast bans.</span>
<a id="L389"></a><span class="ln"> 389</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LandingBlocker</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RebaseConflict</span> <span class="hljs-keyword">of</span> files<span class="hljs-symbol">:</span> string list
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FailingTests</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TestId</span> list
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StaleClaimFence</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HeadMoved</span> <span class="hljs-keyword">of</span> from<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> to&#39;<span class="hljs-symbol">:</span> string
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VetoedBy</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-comment">/// The verifier could NOT reach a verdict — not &quot;tests failed&quot;, but &quot;we</span>
<a id="L397"></a><span class="ln"> 397</span>      <span class="hljs-comment">/// couldn&#39;t run them&quot; (e.g. the integration session was still warming up</span>
<a id="L398"></a><span class="ln"> 398</span>      <span class="hljs-comment">/// after the rebase-triggered rebuild, or was otherwise untrustworthy).</span>
<a id="L399"></a><span class="ln"> 399</span>      <span class="hljs-comment">/// Kept structurally distinct from `FailingTests` on purpose: an</span>
<a id="L400"></a><span class="ln"> 400</span>      <span class="hljs-comment">/// inconclusive verification is a transient, environmental condition, not a</span>
<a id="L401"></a><span class="ln"> 401</span>      <span class="hljs-comment">/// statement that the landing&#39;s code is broken — so its `NextAction` is</span>
<a id="L402"></a><span class="ln"> 402</span>      <span class="hljs-comment">/// `RebaseAndResubmit` (retry the same landing once the environment settles),</span>
<a id="L403"></a><span class="ln"> 403</span>      <span class="hljs-comment">/// where a real `FailingTests` is `FixTests` (the code IS broken; fix it and</span>
<a id="L404"></a><span class="ln"> 404</span>      <span class="hljs-comment">/// submit a fresh landing). Both now pop the queue, so neither ever</span>
<a id="L405"></a><span class="ln"> 405</span>      <span class="hljs-comment">/// dead-locks the cohort — the distinction is what the requester should DO,</span>
<a id="L406"></a><span class="ln"> 406</span>      <span class="hljs-comment">/// not whether the queue advances. Conflating the two — the old behaviour,</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-comment">/// which reported every &quot;couldn&#39;t verify&quot; as &quot;all tests failing&quot; — collapsed</span>
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-comment">/// a transient into a definitive failure and told the requester to fix code</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-comment">/// that was never broken.</span>
<a id="L410"></a><span class="ln"> 410</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Inconclusive</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L411"></a><span class="ln"> 411</span>      <span class="hljs-comment">/// The build of the rebased commit failed with a compiler error in the landing&#39;s own source. Unlike `Inconclusive`, this</span>
<a id="L412"></a><span class="ln"> 412</span>      <span class="hljs-comment">/// is a statement about the member&#39;s commit: the environment was fine and the code does not compile. `text` is the first</span>
<a id="L413"></a><span class="ln"> 413</span>      <span class="hljs-comment">/// compiler error with its file and code.</span>
<a id="L414"></a><span class="ln"> 414</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CompileErrorInLanding</span> <span class="hljs-keyword">of</span> text<span class="hljs-symbol">:</span> string
<a id="L415"></a><span class="ln"> 415</span>  
<a id="L416"></a><span class="ln"> 416</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L417"></a><span class="ln"> 417</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LandingState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L418"></a><span class="ln"> 418</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Queued</span>
<a id="L419"></a><span class="ln"> 419</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Rebasing</span> <span class="hljs-keyword">of</span> onto<span class="hljs-symbol">:</span> string
<a id="L420"></a><span class="ln"> 420</span>      <span class="hljs-comment">/// `base` is the IntegrationHead this landing was rebased ONTO — the value</span>
<a id="L421"></a><span class="ln"> 421</span>      <span class="hljs-comment">/// the land-time HeadMoved guard compares against the current IntegrationHead</span>
<a id="L422"></a><span class="ln"> 422</span>      <span class="hljs-comment">/// (Property 11). `rebasedHead` is the NEW commit the rebase produced — the</span>
<a id="L423"></a><span class="ln"> 423</span>      <span class="hljs-comment">/// FastForward target. These are two distinct shas for any real rebase;</span>
<a id="L424"></a><span class="ln"> 424</span>      <span class="hljs-comment">/// conflating them (an earlier bug) made every real landing misfire as</span>
<a id="L425"></a><span class="ln"> 425</span>      <span class="hljs-comment">/// HeadMoved because the new commit never equals the head it sits on top of.</span>
<a id="L426"></a><span class="ln"> 426</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verifying</span> <span class="hljs-keyword">of</span> baseHead<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> rebasedHead<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> affectedTests<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> running<span class="hljs-symbol">:</span> int
<a id="L427"></a><span class="ln"> 427</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Blocked</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingBlocker</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">NextAction</span>
<a id="L428"></a><span class="ln"> 428</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Landed</span> <span class="hljs-keyword">of</span> integrationCommit<span class="hljs-symbol">:</span> string
<a id="L429"></a><span class="ln"> 429</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Withdrawn</span>
<a id="L430"></a><span class="ln"> 430</span>  
<a id="L431"></a><span class="ln"> 431</span>    <span class="hljs-comment">/// When a landing stopped being live. `decide` keeps this in lock-step with</span>
<a id="L432"></a><span class="ln"> 432</span>    <span class="hljs-comment">/// `LandingState` in ONE place (`stampSettlement`, applied to every command&#39;s</span>
<a id="L433"></a><span class="ln"> 433</span>    <span class="hljs-comment">/// result): terminal states (Blocked/Landed/Withdrawn) are `SettledAt`, live</span>
<a id="L434"></a><span class="ln"> 434</span>    <span class="hljs-comment">/// ones (Queued/Rebasing/Verifying) are `Unsettled` — so the two can never</span>
<a id="L435"></a><span class="ln"> 435</span>    <span class="hljs-comment">/// disagree, and `Retention` can age a settled landing out without any</span>
<a id="L436"></a><span class="ln"> 436</span>    <span class="hljs-comment">/// terminal arm having to remember to stamp a time.</span>
<a id="L437"></a><span class="ln"> 437</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L438"></a><span class="ln"> 438</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LandingSettlement</span> <span class="hljs-symbol">=</span>
<a id="L439"></a><span class="ln"> 439</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unsettled</span>
<a id="L440"></a><span class="ln"> 440</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SettledAt</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DateTime</span>
<a id="L441"></a><span class="ln"> 441</span>  
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LandingRequest</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L443"></a><span class="ln"> 443</span>      <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">LandingId</span>
<a id="L444"></a><span class="ln"> 444</span>      <span class="hljs-title">Requester</span><span class="hljs-symbol">:</span> &#39;m
<a id="L445"></a><span class="ln"> 445</span>      <span class="hljs-comment">/// The claims the requester is presenting as backing this landing, each with</span>
<a id="L446"></a><span class="ln"> 446</span>      <span class="hljs-comment">/// the fence it was holding them at when the landing was requested.</span>
<a id="L447"></a><span class="ln"> 447</span>      <span class="hljs-title">Claims</span><span class="hljs-symbol">:</span> (<span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>) list
<a id="L448"></a><span class="ln"> 448</span>      <span class="hljs-title">Commits</span><span class="hljs-symbol">:</span> string list
<a id="L449"></a><span class="ln"> 449</span>      <span class="hljs-title">BaseAtQueue</span><span class="hljs-symbol">:</span> string
<a id="L450"></a><span class="ln"> 450</span>      <span class="hljs-title">Statement</span><span class="hljs-symbol">:</span> <span class="hljs-title">Statement</span>
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-title">State</span><span class="hljs-symbol">:</span> <span class="hljs-title">LandingState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L452"></a><span class="ln"> 452</span>      <span class="hljs-comment">/// How many times `FastForwardFailed`&#39;s transient-infra-failure branch has</span>
<a id="L453"></a><span class="ln"> 453</span>      <span class="hljs-comment">/// re-entered `Rebasing` for THIS landing (roast-2day-cmd &#167;RISK — bounded</span>
<a id="L454"></a><span class="ln"> 454</span>      <span class="hljs-comment">/// so a persistent infra failure cannot retry forever, `decide`&#39;s</span>
<a id="L455"></a><span class="ln"> 455</span>      <span class="hljs-comment">/// `FastForwardFailed` case, `maxFastForwardAttempts`). Additive: 0 for</span>
<a id="L456"></a><span class="ln"> 456</span>      <span class="hljs-comment">/// every landing until its first fast-forward failure. Deliberately on</span>
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-comment">/// the request record, not folded into `LandingState.Rebasing`&#39;s own</span>
<a id="L458"></a><span class="ln"> 458</span>      <span class="hljs-comment">/// shape — the count must survive the Rebasing -&gt; Verifying -&gt; (failure)</span>
<a id="L459"></a><span class="ln"> 459</span>      <span class="hljs-comment">/// -&gt; Rebasing round trip, and `LandingState.Rebasing`/`Verifying` are</span>
<a id="L460"></a><span class="ln"> 460</span>      <span class="hljs-comment">/// read by several formatters outside this file (SseWriter, CohortPlay,</span>
<a id="L461"></a><span class="ln"> 461</span>      <span class="hljs-comment">/// CohortInspector) that only pattern-match their EXISTING arity; adding</span>
<a id="L462"></a><span class="ln"> 462</span>      <span class="hljs-comment">/// it here keeps that arity untouched.</span>
<a id="L463"></a><span class="ln"> 463</span>      <span class="hljs-title">FastForwardAttempts</span><span class="hljs-symbol">:</span> int
<a id="L464"></a><span class="ln"> 464</span>      <span class="hljs-comment">/// Maintained solely by `stampSettlement` — see `LandingSettlement`.</span>
<a id="L465"></a><span class="ln"> 465</span>      <span class="hljs-title">Settlement</span><span class="hljs-symbol">:</span> <span class="hljs-title">LandingSettlement</span>
<a id="L466"></a><span class="ln"> 466</span>    }
<a id="L467"></a><span class="ln"> 467</span>  
<a id="L468"></a><span class="ln"> 468</span>    <span class="hljs-comment">// ── Cohort state (&#167;7.1) — never persisted; `replay` is the only way to get one ─</span>
<a id="L469"></a><span class="ln"> 469</span>  
<a id="L470"></a><span class="ln"> 470</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m <span class="hljs-keyword">when</span> &#39;m<span class="hljs-symbol">:</span> comparison<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L471"></a><span class="ln"> 471</span>      <span class="hljs-title">NextFence</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-title">IntegrationHead</span><span class="hljs-symbol">:</span> string
<a id="L473"></a><span class="ln"> 473</span>      <span class="hljs-title">Members</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>&#39;m, <span class="hljs-title">MemberRecord</span><span class="hljs-symbol">&gt;</span>
<a id="L474"></a><span class="ln"> 474</span>      <span class="hljs-title">Claims</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimId</span>, <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span>
<a id="L475"></a><span class="ln"> 475</span>      <span class="hljs-title">Landings</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LandingId</span>, <span class="hljs-title">LandingRequest</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span>
<a id="L476"></a><span class="ln"> 476</span>      <span class="hljs-comment">/// Strict FIFO. Only `Queue.Head` may be `Rebasing`/`Verifying` — this is</span>
<a id="L477"></a><span class="ln"> 477</span>      <span class="hljs-comment">/// what makes v1 landing &quot;strictly serial&quot; (&#167;5.4) structural rather than a</span>
<a id="L478"></a><span class="ln"> 478</span>      <span class="hljs-comment">/// convention `decide`&#39;s callers have to honor.</span>
<a id="L479"></a><span class="ln"> 479</span>      <span class="hljs-title">Queue</span><span class="hljs-symbol">:</span> <span class="hljs-title">LandingId</span> list
<a id="L480"></a><span class="ln"> 480</span>      <span class="hljs-comment">/// The conductor binding (&#167;4.2). `NeverBound` until the first member joins</span>
<a id="L481"></a><span class="ln"> 481</span>      <span class="hljs-comment">/// an empty-membership cohort — v1 has no separate `create_cohort` command,</span>
<a id="L482"></a><span class="ln"> 482</span>      <span class="hljs-comment">/// so the first `Join` IS create_cohort&#39;s conductor binding. A CLOSED SET,</span>
<a id="L483"></a><span class="ln"> 483</span>      <span class="hljs-comment">/// not an `&#39;m option`: `Bound` may only ever name a Present member, and a</span>
<a id="L484"></a><span class="ln"> 484</span>      <span class="hljs-comment">/// seat that empties becomes a typed `Vacant` naming who left, since when</span>
<a id="L485"></a><span class="ln"> 485</span>      <span class="hljs-comment">/// and why, rather than silently going back to &quot;unbound&quot; (see</span>
<a id="L486"></a><span class="ln"> 486</span>      <span class="hljs-comment">/// `ConductorBinding`). Moved only by `Join`/`DelegateConductor`; never a</span>
<a id="L487"></a><span class="ln"> 487</span>      <span class="hljs-comment">/// value a member can assert about itself.</span>
<a id="L488"></a><span class="ln"> 488</span>      <span class="hljs-title">Conductor</span><span class="hljs-symbol">:</span> <span class="hljs-title">ConductorBinding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L489"></a><span class="ln"> 489</span>      <span class="hljs-comment">/// WHAT this cohort is about — the repository (by default) whose members,</span>
<a id="L490"></a><span class="ln"> 490</span>      <span class="hljs-comment">/// claims and conductor seat these are. Established once, by the FIRST</span>
<a id="L491"></a><span class="ln"> 491</span>      <span class="hljs-comment">/// command (`OpenCohort`, carrying the caller&#39;s derived scope); every later</span>
<a id="L492"></a><span class="ln"> 492</span>      <span class="hljs-comment">/// command must carry the SAME scope or be refused `WrongCohortScope`.</span>
<a id="L493"></a><span class="ln"> 493</span>      <span class="hljs-comment">///</span>
<a id="L494"></a><span class="ln"> 494</span>      <span class="hljs-comment">/// WHY THE STATE CARRIES IT RATHER THAN THE CALLER LOOKING IT UP. Before</span>
<a id="L495"></a><span class="ln"> 495</span>      <span class="hljs-comment">/// this field the daemon held exactly ONE cohort for its whole lifetime, so</span>
<a id="L496"></a><span class="ln"> 496</span>      <span class="hljs-comment">/// an agent in `~/Work/nehemiah` and one in `~/Work/SageFs`</span>
<a id="L497"></a><span class="ln"> 497</span>      <span class="hljs-comment">/// were the SAME cohort, sharing one conductor seat — and the first joiner</span>
<a id="L498"></a><span class="ln"> 498</span>      <span class="hljs-comment">/// ever was the conductor of both. Putting the scope IN the state is what</span>
<a id="L499"></a><span class="ln"> 499</span>      <span class="hljs-comment">/// makes a cross-scope command detectable at all: the reducer is the only</span>
<a id="L500"></a><span class="ln"> 500</span>      <span class="hljs-comment">/// place that knows which cohort a command is being applied to, so it is the</span>
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-comment">/// only place that can refuse a command addressed to a different one. The</span>
<a id="L502"></a><span class="ln"> 502</span>      <span class="hljs-comment">/// comparison is `Scope.equal`, i.e. by canonical label, so two spellings of</span>
<a id="L503"></a><span class="ln"> 503</span>      <span class="hljs-comment">/// one path still match (see `CohortScope.fs`&#39;s canonicalization).</span>
<a id="L504"></a><span class="ln"> 504</span>      <span class="hljs-comment">///</span>
<a id="L505"></a><span class="ln"> 505</span>      <span class="hljs-comment">/// Set ONLY by `OpenCohort`, and `decide` refuses to overwrite it: two</span>
<a id="L506"></a><span class="ln"> 506</span>      <span class="hljs-comment">/// agents that derive DIFFERENT scopes are not one cohort with a disputed</span>
<a id="L507"></a><span class="ln"> 507</span>      <span class="hljs-comment">/// key, they are two cohorts and one of them is wrong about where it is.</span>
<a id="L508"></a><span class="ln"> 508</span>      <span class="hljs-title">Scope</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L509"></a><span class="ln"> 509</span>    }
<a id="L510"></a><span class="ln"> 510</span>  
<a id="L511"></a><span class="ln"> 511</span>    <span class="hljs-comment">/// The well-known git &quot;no parent&quot; sha — a real, meaningful sentinel (`git</span>
<a id="L512"></a><span class="ln"> 512</span>    <span class="hljs-comment">/// hash-object` never produces it), not a fabricated placeholder.</span>
<a id="L513"></a><span class="ln"> 513</span>    <span class="hljs-keyword">let</span> nullSha <span class="hljs-symbol">=</span> <span class="hljs-title">String</span>.replicate <span class="hljs-number">40</span> <span class="hljs-string">&quot;0&quot;</span>
<a id="L514"></a><span class="ln"> 514</span>  
<a id="L515"></a><span class="ln"> 515</span>    <span class="hljs-comment">/// Silence, not busyness, costs a seat (&#167;4.3): a member&#39;s lease is renewed by</span>
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-comment">/// any tool call and by `Evaluating`; the reaper is what makes silence cost</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-comment">/// something, so this is generous. `Clock` being a parameter means tests exert</span>
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-comment">/// this via generated `DateTime` deltas, never a shortened constant.</span>
<a id="L519"></a><span class="ln"> 519</span>    <span class="hljs-comment">///</span>
<a id="L520"></a><span class="ln"> 520</span>    <span class="hljs-comment">/// NOT RECORDED in the ledger (nor is `settledRetention`), yet `Tick` replays</span>
<a id="L521"></a><span class="ln"> 521</span>    <span class="hljs-comment">/// differently under a different value. A change here is made visible on the</span>
<a id="L522"></a><span class="ln"> 522</span>    <span class="hljs-comment">/// next start by `replayAuditIn`&#39;s `Diverged` list, not stored.</span>
<a id="L523"></a><span class="ln"> 523</span>    <span class="hljs-keyword">let</span> leaseWindow <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.cohortLeaseWindow
<a id="L524"></a><span class="ln"> 524</span>  
<a id="L525"></a><span class="ln"> 525</span>    <span class="hljs-comment">/// How long SETTLED history stays in `CohortState` before `Retention.sweep`</span>
<a id="L526"></a><span class="ln"> 526</span>    <span class="hljs-comment">/// (run by every `Tick`) removes it: an orphaned claim (the conductor&#39;s</span>
<a id="L527"></a><span class="ln"> 527</span>    <span class="hljs-comment">/// window to `ReassignClaim` it), a released claim, a departed member, a</span>
<a id="L528"></a><span class="ln"> 528</span>    <span class="hljs-comment">/// settled (Blocked/Landed/Withdrawn) landing. Before this existed none of</span>
<a id="L529"></a><span class="ln"> 529</span>    <span class="hljs-comment">/// them was ever removed — the dashboard and `get_cohort_status` listed</span>
<a id="L530"></a><span class="ln"> 530</span>    <span class="hljs-comment">/// 43 orphaned claims, 4 departed members and 9 blocked landings, hours</span>
<a id="L531"></a><span class="ln"> 531</span>    <span class="hljs-comment">/// old. One window for all of them so a member&#39;s seat and the claims that</span>
<a id="L532"></a><span class="ln"> 532</span>    <span class="hljs-comment">/// name it age out together. Like `leaseWindow`, `Clock` is a parameter, so</span>
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-comment">/// tests exert it via generated `DateTime` deltas, never a shortened value.</span>
<a id="L534"></a><span class="ln"> 534</span>    <span class="hljs-keyword">let</span> settledRetention <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.cohortSettledRetention
<a id="L535"></a><span class="ln"> 535</span>  
<a id="L536"></a><span class="ln"> 536</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">CohortState</span> <span class="hljs-symbol">=</span>
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-comment">/// A cohort that has never been opened yet. Its scope is `Machine`, which is</span>
<a id="L538"></a><span class="ln"> 538</span>      <span class="hljs-comment">/// v1&#39;s behaviour and the honest default: a ledger with no scope anywhere in</span>
<a id="L539"></a><span class="ln"> 539</span>      <span class="hljs-comment">/// it WAS machine-wide, so this is what replaying those rows has to produce</span>
<a id="L540"></a><span class="ln"> 540</span>      <span class="hljs-comment">/// for the migration to be behaviour-preserving.</span>
<a id="L541"></a><span class="ln"> 541</span>      <span class="hljs-comment">///</span>
<a id="L542"></a><span class="ln"> 542</span>      <span class="hljs-comment">/// It is also why `OpenCohort` exists at all. An empty state cannot record</span>
<a id="L543"></a><span class="ln"> 543</span>      <span class="hljs-comment">/// the scope a caller arrived with (nothing has been opened), so the first</span>
<a id="L544"></a><span class="ln"> 544</span>      <span class="hljs-comment">/// command carries it and the state adopts it. Every other command after</span>
<a id="L545"></a><span class="ln"> 545</span>      <span class="hljs-comment">/// that must agree — see `CohortError.WrongCohortScope`.</span>
<a id="L546"></a><span class="ln"> 546</span>      <span class="hljs-keyword">let</span> empty () <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L547"></a><span class="ln"> 547</span>        <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L548"></a><span class="ln"> 548</span>        <span class="hljs-title">IntegrationHead</span> <span class="hljs-symbol">=</span> nullSha
<a id="L549"></a><span class="ln"> 549</span>        <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L550"></a><span class="ln"> 550</span>        <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L551"></a><span class="ln"> 551</span>        <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L552"></a><span class="ln"> 552</span>        <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> []
<a id="L553"></a><span class="ln"> 553</span>        <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L554"></a><span class="ln"> 554</span>        <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span>
<a id="L555"></a><span class="ln"> 555</span>      }
<a id="L556"></a><span class="ln"> 556</span>  
<a id="L557"></a><span class="ln"> 557</span>      <span class="hljs-comment">/// The empty state AS a cohort about `scope` — the one construction a caller</span>
<a id="L558"></a><span class="ln"> 558</span>      <span class="hljs-comment">/// should use when it already knows which cohort it is opening (a ledger</span>
<a id="L559"></a><span class="ln"> 559</span>      <span class="hljs-comment">/// replay scoped to a repository, a test that wants two unrelated cohorts</span>
<a id="L560"></a><span class="ln"> 560</span>      <span class="hljs-comment">/// side by side). Byte-for-byte what `decide` produces for an</span>
<a id="L561"></a><span class="ln"> 561</span>      <span class="hljs-comment">/// `OpenCohort scope` on an `empty ()`, so the two paths cannot disagree.</span>
<a id="L562"></a><span class="ln"> 562</span>      <span class="hljs-keyword">let</span> forScope (scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> { empty () <span class="hljs-keyword">with</span> <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> scope }
<a id="L563"></a><span class="ln"> 563</span>  
<a id="L564"></a><span class="ln"> 564</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Authority</span> <span class="hljs-symbol">=</span>
<a id="L565"></a><span class="ln"> 565</span>      <span class="hljs-comment">/// The ONLY door (&#167;4.2): a member&#39;s id becomes an `Authority` by looking it up</span>
<a id="L566"></a><span class="ln"> 566</span>      <span class="hljs-comment">/// in `CohortState`. Total — a non-member is `Anonymous`, never an error.</span>
<a id="L567"></a><span class="ln"> 567</span>      <span class="hljs-comment">/// `Conductor` is read off the `ConductorBinding` in state; it is never a</span>
<a id="L568"></a><span class="ln"> 568</span>      <span class="hljs-comment">/// value a caller can assert about itself by naming a role in `Join`.</span>
<a id="L569"></a><span class="ln"> 569</span>      <span class="hljs-comment">///</span>
<a id="L570"></a><span class="ln"> 570</span>      <span class="hljs-comment">/// PRESENCE FIRST, conductor second. That order is the whole point of the</span>
<a id="L571"></a><span class="ln"> 571</span>      <span class="hljs-comment">/// typed binding: this used to match the raw binding before ever consulting</span>
<a id="L572"></a><span class="ln"> 572</span>      <span class="hljs-comment">/// `Members`, so a member who had departed — or whose lease the reaper had</span>
<a id="L573"></a><span class="ln"> 573</span>      <span class="hljs-comment">/// lapsed — while their transport connection stayed alive still resolved to</span>
<a id="L574"></a><span class="ln"> 574</span>      <span class="hljs-comment">/// `Conductor` and kept `set_integration_ref`/`reassign_claim`/every</span>
<a id="L575"></a><span class="ln"> 575</span>      <span class="hljs-comment">/// conductor-only command, with every other caller refused around them. Now</span>
<a id="L576"></a><span class="ln"> 576</span>      <span class="hljs-comment">/// only a seat that is `Bound` to a member who is still `Present` grants</span>
<a id="L577"></a><span class="ln"> 577</span>      <span class="hljs-comment">/// `Conductor`, and the `ConductorBinding` invariant is what makes the</span>
<a id="L578"></a><span class="ln"> 578</span>      <span class="hljs-comment">/// conjunction impossible to forget: `Bound m` already means &quot;m is Present&quot;,</span>
<a id="L579"></a><span class="ln"> 579</span>      <span class="hljs-comment">/// so this lookup is total and needs no second source of truth.</span>
<a id="L580"></a><span class="ln"> 580</span>      <span class="hljs-comment">///</span>
<a id="L581"></a><span class="ln"> 581</span>      <span class="hljs-comment">/// The vision&#39;s MCP-boundary `tryPresent : MemberId -&gt; CohortState -&gt;</span>
<a id="L582"></a><span class="ln"> 582</span>      <span class="hljs-comment">/// Result&lt;Authority, SageFsError&gt;` (token presentation at the transport edge)</span>
<a id="L583"></a><span class="ln"> 583</span>      <span class="hljs-comment">/// is a later item&#39;s concern — this lookup is pure state, so it stays total.</span>
<a id="L584"></a><span class="ln"> 584</span>      <span class="hljs-keyword">let</span> present (who<span class="hljs-symbol">:</span> &#39;m) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L585"></a><span class="ln"> 585</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind who state.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L586"></a><span class="ln"> 586</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span>; <span class="hljs-title">Role</span> <span class="hljs-symbol">=</span> role } <span class="hljs-symbol">-&gt;</span>
<a id="L587"></a><span class="ln"> 587</span>          <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L588"></a><span class="ln"> 588</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> c <span class="hljs-keyword">when</span> c <span class="hljs-symbol">=</span> who <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> who
<a id="L589"></a><span class="ln"> 589</span>          <span class="hljs-comment">// default policy: a Present member who is not (or no longer) the</span>
<a id="L590"></a><span class="ln"> 590</span>          <span class="hljs-comment">// conductor is an ordinary `Member`. This covers `NeverBound`, a</span>
<a id="L591"></a><span class="ln"> 591</span>          <span class="hljs-comment">// `Vacant` seat (including to the FORMER holder, who is Present and</span>
<a id="L592"></a><span class="ln"> 592</span>          <span class="hljs-comment">// rejoined, but holds no authority — a vacancy is filled by a person,</span>
<a id="L593"></a><span class="ln"> 593</span>          <span class="hljs-comment">// not by a timer) and a binding held by someone else. One arm, whatever</span>
<a id="L594"></a><span class="ln"> 594</span>          <span class="hljs-comment">// `ConductorBinding` ever grows to.</span>
<a id="L595"></a><span class="ln"> 595</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L596"></a><span class="ln"> 596</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _
<a id="L597"></a><span class="ln"> 597</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span>(who, role)
<a id="L598"></a><span class="ln"> 598</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ }
<a id="L599"></a><span class="ln"> 599</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span>
<a id="L600"></a><span class="ln"> 600</span>  
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ClaimStanding</span> <span class="hljs-symbol">=</span>
<a id="L602"></a><span class="ln"> 602</span>      <span class="hljs-comment">/// How long `who`&#39;s lease has gone without a renewal at `now`; `since` stands in for a member the cohort no longer</span>
<a id="L603"></a><span class="ln"> 603</span>      <span class="hljs-comment">/// has a record of. Never negative: a clock that reads earlier than the last renewal is no silence at all.</span>
<a id="L604"></a><span class="ln"> 604</span>      <span class="hljs-keyword">let</span> silentFor (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (who<span class="hljs-symbol">:</span> &#39;m) (since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L605"></a><span class="ln"> 605</span>        <span class="hljs-keyword">let</span> lastSeen <span class="hljs-symbol">=</span>
<a id="L606"></a><span class="ln"> 606</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind who state.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L607"></a><span class="ln"> 607</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> record <span class="hljs-symbol">-&gt;</span> record.<span class="hljs-title">LastRenewal</span>
<a id="L608"></a><span class="ln"> 608</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> since
<a id="L609"></a><span class="ln"> 609</span>        <span class="hljs-keyword">match</span> now <span class="hljs-symbol">-</span> lastSeen <span class="hljs-keyword">with</span>
<a id="L610"></a><span class="ln"> 610</span>        <span class="hljs-symbol">|</span> span <span class="hljs-keyword">when</span> span <span class="hljs-symbol">&lt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L611"></a><span class="ln"> 611</span>        <span class="hljs-symbol">|</span> span <span class="hljs-symbol">-&gt;</span> span
<a id="L612"></a><span class="ln"> 612</span>  
<a id="L613"></a><span class="ln"> 613</span>      <span class="hljs-comment">/// The standing of one claim at `now`.</span>
<a id="L614"></a><span class="ln"> 614</span>      <span class="hljs-keyword">let</span> ofClaim (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (claim<span class="hljs-symbol">:</span> <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ClaimStanding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L615"></a><span class="ln"> 615</span>        <span class="hljs-keyword">match</span> claim.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L616"></a><span class="ln"> 616</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-symbol">-&gt;</span>
<a id="L617"></a><span class="ln"> 617</span>          <span class="hljs-keyword">let</span> silent <span class="hljs-symbol">=</span> silentFor state now holder claim.<span class="hljs-title">Since</span>
<a id="L618"></a><span class="ln"> 618</span>          <span class="hljs-keyword">match</span> silent <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">Timeouts</span>.cohortHolderSilentAfter <span class="hljs-keyword">with</span>
<a id="L619"></a><span class="ln"> 619</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">SilentHolder</span>(holder, silent)
<a id="L620"></a><span class="ln"> 620</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">ActiveHolder</span>(holder, silent)
<a id="L621"></a><span class="ln"> 621</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span>(former, since) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">NoHolder</span>(former, silentFor state now former since)
<a id="L622"></a><span class="ln"> 622</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(by, at) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">Released</span>(by, at)
<a id="L623"></a><span class="ln"> 623</span>  
<a id="L624"></a><span class="ln"> 624</span>      <span class="hljs-comment">/// A conductor may clear a claim whose holder is silent or gone. A claim held by a member that is here, and one</span>
<a id="L625"></a><span class="ln"> 625</span>      <span class="hljs-comment">/// that is released already, are not clearable.</span>
<a id="L626"></a><span class="ln"> 626</span>      <span class="hljs-keyword">let</span> isClearable (standing<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimStanding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L627"></a><span class="ln"> 627</span>        <span class="hljs-keyword">match</span> standing <span class="hljs-keyword">with</span>
<a id="L628"></a><span class="ln"> 628</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">SilentHolder</span> _
<a id="L629"></a><span class="ln"> 629</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">NoHolder</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L630"></a><span class="ln"> 630</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">ActiveHolder</span> _
<a id="L631"></a><span class="ln"> 631</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L632"></a><span class="ln"> 632</span>  
<a id="L633"></a><span class="ln"> 633</span>      <span class="hljs-comment">/// Every claim a conductor could clear at `now`, with its standing: what the status text lists.</span>
<a id="L634"></a><span class="ln"> 634</span>      <span class="hljs-keyword">let</span> clearable (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimId</span>, <span class="hljs-title">ClaimStanding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L635"></a><span class="ln"> 635</span>        state.<span class="hljs-title">Claims</span>
<a id="L636"></a><span class="ln"> 636</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L637"></a><span class="ln"> 637</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (id, claim) <span class="hljs-symbol">-&gt;</span> id, ofClaim state now claim)
<a id="L638"></a><span class="ln"> 638</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, standing) <span class="hljs-symbol">-&gt;</span> isClearable standing)
<a id="L639"></a><span class="ln"> 639</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L640"></a><span class="ln"> 640</span>  
<a id="L641"></a><span class="ln"> 641</span>    <span class="hljs-comment">// ── Commands, events, effects (&#167;7.1: effects are data) ────────────────────</span>
<a id="L642"></a><span class="ln"> 642</span>  
<a id="L643"></a><span class="ln"> 643</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L644"></a><span class="ln"> 644</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L645"></a><span class="ln"> 645</span>      <span class="hljs-comment">/// Establish which cohort this is: the scope the caller derived from its own</span>
<a id="L646"></a><span class="ln"> 646</span>      <span class="hljs-comment">/// working directory via `Scope.ofWorkingDirectory` (per-repository by</span>
<a id="L647"></a><span class="ln"> 647</span>      <span class="hljs-comment">/// default — `join_cohort` sends the derived scope, the caller may override</span>
<a id="L648"></a><span class="ln"> 648</span>      <span class="hljs-comment">/// the strategy). Adopts `scope` into `CohortState.Scope` on a cohort that has</span>
<a id="L649"></a><span class="ln"> 649</span>      <span class="hljs-comment">/// never been opened.</span>
<a id="L650"></a><span class="ln"> 650</span>      <span class="hljs-comment">///</span>
<a id="L651"></a><span class="ln"> 651</span>      <span class="hljs-comment">/// WHY IT IS A COMMAND AND NOT A `decide` PARAMETER. A parameter would be</span>
<a id="L652"></a><span class="ln"> 652</span>      <span class="hljs-comment">/// re-derived on every call and then compared to the state on every call —</span>
<a id="L653"></a><span class="ln"> 653</span>      <span class="hljs-comment">/// the comparison would have to live at each of the ~20 `decide` arms, and one</span>
<a id="L654"></a><span class="ln"> 654</span>      <span class="hljs-comment">/// arm forgetting it is a silent cross-scope apply. Making it a command means</span>
<a id="L655"></a><span class="ln"> 655</span>      <span class="hljs-comment">/// the scope travels the same path as everything else that mutates the cohort</span>
<a id="L656"></a><span class="ln"> 656</span>      <span class="hljs-comment">/// (it is appended to the ledger, it replays, it is inspectable), and the</span>
<a id="L657"></a><span class="ln"> 657</span>      <span class="hljs-comment">/// check is ONE guard in ONE place.</span>
<a id="L658"></a><span class="ln"> 658</span>      <span class="hljs-comment">///</span>
<a id="L659"></a><span class="ln"> 659</span>      <span class="hljs-comment">/// Refused `WrongCohortScope` when the cohort already has a scope. Re-opening</span>
<a id="L660"></a><span class="ln"> 660</span>      <span class="hljs-comment">/// an open cohort at a different scope is never a merge: the honest reading is</span>
<a id="L661"></a><span class="ln"> 661</span>      <span class="hljs-comment">/// that the caller has addressed the wrong cohort, which is the collision this</span>
<a id="L662"></a><span class="ln"> 662</span>      <span class="hljs-comment">/// whole type exists to end. Re-opening at the SAME scope is an idempotent</span>
<a id="L663"></a><span class="ln"> 663</span>      <span class="hljs-comment">/// no-op (no events, no effects) so a caller that re-sends it on a reconnect</span>
<a id="L664"></a><span class="ln"> 664</span>      <span class="hljs-comment">/// is not punished for it.</span>
<a id="L665"></a><span class="ln"> 665</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OpenCohort</span> <span class="hljs-keyword">of</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L666"></a><span class="ln"> 666</span>      <span class="hljs-comment">/// `session` (item 13c) is the caller&#39;s resolved SESSION (checkout) id, if</span>
<a id="L667"></a><span class="ln"> 667</span>      <span class="hljs-comment">/// any — the shell resolves this (Mcp.fs&#39;s `join_cohort`), `decide` only</span>
<a id="L668"></a><span class="ln"> 668</span>      <span class="hljs-comment">/// stores it verbatim in the new `MemberRecord`. `scope` is the cohort the</span>
<a id="L669"></a><span class="ln"> 669</span>      <span class="hljs-comment">/// caller believes it is joining; it must equal `CohortState.Scope` or the</span>
<a id="L670"></a><span class="ln"> 670</span>      <span class="hljs-comment">/// command is refused (`WrongCohortScope`), which is what keeps a member from</span>
<a id="L671"></a><span class="ln"> 671</span>      <span class="hljs-comment">/// acting on a cohort it is not in.</span>
<a id="L672"></a><span class="ln"> 672</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Join</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> role<span class="hljs-symbol">:</span> <span class="hljs-title">JoinableRole</span> <span class="hljs-symbol">*</span> session<span class="hljs-symbol">:</span> string option <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L673"></a><span class="ln"> 673</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Depart</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L674"></a><span class="ln"> 674</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RenewLease</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L675"></a><span class="ln"> 675</span>      <span class="hljs-comment">/// The shell posts this periodically; `decide` derives who has gone silent</span>
<a id="L676"></a><span class="ln"> 676</span>      <span class="hljs-comment">/// from `Clock - LastRenewal &gt;= leaseWindow`. No timer lives in this module.</span>
<a id="L677"></a><span class="ln"> 677</span>      <span class="hljs-comment">/// `scope` because a reaper tick belongs to ONE cohort: a machine-wide</span>
<a id="L678"></a><span class="ln"> 678</span>      <span class="hljs-comment">/// reaper that swept every repository&#39;s cohort would depart members it is not</span>
<a id="L679"></a><span class="ln"> 679</span>      <span class="hljs-comment">/// responsible for.</span>
<a id="L680"></a><span class="ln"> 680</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Tick</span> <span class="hljs-keyword">of</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L681"></a><span class="ln"> 681</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AcquireClaim</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">*</span> purpose<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> cohort<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L682"></a><span class="ln"> 682</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReleaseClaim</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> claimId<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L683"></a><span class="ln"> 683</span>      <span class="hljs-comment">/// Conductor action: reassign an `Orphaned` claim. Gated by `Authority.present</span>
<a id="L684"></a><span class="ln"> 684</span>      <span class="hljs-comment">/// by state = Authority.Conductor _` (Phase 1 item 8) — refused with</span>
<a id="L685"></a><span class="ln"> 685</span>      <span class="hljs-comment">/// `CohortError.NotConductor` otherwise.</span>
<a id="L686"></a><span class="ln"> 686</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReassignClaim</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> claimId<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> toMember<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L687"></a><span class="ln"> 687</span>      <span class="hljs-comment">/// Conductor action: release a claim whose holder is gone, so its scope is free before the holder&#39;s lease lapses.</span>
<a id="L688"></a><span class="ln"> 688</span>      <span class="hljs-comment">/// Allowed for a claim that is `Orphaned` (no present member needed to hand it to) and for a `Held` claim whose</span>
<a id="L689"></a><span class="ln"> 689</span>      <span class="hljs-comment">/// holder has been silent for `Timeouts.cohortHolderSilentAfter` (`ClaimStanding`). Refused for a holder that is</span>
<a id="L690"></a><span class="ln"> 690</span>      <span class="hljs-comment">/// here (`ClearRefused`), for a released claim, for a stale `fence` (the same compare-and-swap `ReleaseClaim`</span>
<a id="L691"></a><span class="ln"> 691</span>      <span class="hljs-comment">/// has) and for anyone who is not the conductor. The release bumps the fence, so the old holder&#39;s late</span>
<a id="L692"></a><span class="ln"> 692</span>      <span class="hljs-comment">/// `ReleaseClaim` is `StaleClaimFence` and a landing it had queued is Blocked as `StaleClaimFence` when it comes to</span>
<a id="L693"></a><span class="ln"> 693</span>      <span class="hljs-comment">/// land. Gated like `ReassignClaim`.</span>
<a id="L694"></a><span class="ln"> 694</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClearClaim</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> claimId<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L695"></a><span class="ln"> 695</span>      <span class="hljs-comment">/// Conductor action: rebind `Conductor` to another Present member (&#167;4.2&#39;s</span>
<a id="L696"></a><span class="ln"> 696</span>      <span class="hljs-comment">/// &quot;delegate conductor to member X rebinds it&quot;). Gated the same way as</span>
<a id="L697"></a><span class="ln"> 697</span>      <span class="hljs-comment">/// `ReassignClaim`.</span>
<a id="L698"></a><span class="ln"> 698</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DelegateConductor</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> toMember<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L699"></a><span class="ln"> 699</span>      <span class="hljs-comment">/// A PERSON fills an empty conductor seat. There is no `by`: the pure machine cannot tell who is asking, so the</span>
<a id="L700"></a><span class="ln"> 700</span>      <span class="hljs-comment">/// authority is whoever builds this command: the daemon&#39;s operator route (`POST /api/cohort/seat`, which checks the</span>
<a id="L701"></a><span class="ln"> 701</span>      <span class="hljs-comment">/// operator credential first), the dashboard&#39;s Seat button (a one-use ticket), and `SeatingFlow.commandOf`, which needs</span>
<a id="L702"></a><span class="ln"> 702</span>      <span class="hljs-comment">/// a `SeatApproval` that only a client&#39;s accepted question makes. No member token reaches any of them. A process</span>
<a id="L703"></a><span class="ln"> 703</span>      <span class="hljs-comment">/// running as the daemon&#39;s operating-system user can read the operator credential and use the first. Valid only when</span>
<a id="L704"></a><span class="ln"> 704</span>      <span class="hljs-comment">/// the seat is `Vacant` or</span>
<a id="L705"></a><span class="ln"> 705</span>      <span class="hljs-comment">/// `NeverBound`, and only for a member who is `Present` (the `Bound` invariant). A seat that is bound is</span>
<a id="L706"></a><span class="ln"> 706</span>      <span class="hljs-comment">/// refused: moving it is `DelegateConductor`, by the conductor.</span>
<a id="L707"></a><span class="ln"> 707</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SeatConductor</span> <span class="hljs-keyword">of</span> toMember<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L708"></a><span class="ln"> 708</span>      <span class="hljs-comment">/// A PERSON replaces the conductor of a BOUND seat whose connection is gone. Built in the same single place as</span>
<a id="L709"></a><span class="ln"> 709</span>      <span class="hljs-comment">/// `SeatConductor` (the operator route; no MCP tool, no token). It names the holder it replaces, and is refused</span>
<a id="L710"></a><span class="ln"> 710</span>      <span class="hljs-comment">/// when that is no longer the holder, so a person who looked at the seat cannot move one that changed under</span>
<a id="L711"></a><span class="ln"> 711</span>      <span class="hljs-comment">/// them (the same compare-and-swap discipline as a fence). The target must be present. The replaced holder</span>
<a id="L712"></a><span class="ln"> 712</span>      <span class="hljs-comment">/// becomes an ordinary member: its presence is untouched, and the claims it holds stay its own and follow the</span>
<a id="L713"></a><span class="ln"> 713</span>      <span class="hljs-comment">/// normal orphan rules when it departs. It is a separate case, not a mode of `SeatConductor`, so the commands</span>
<a id="L714"></a><span class="ln"> 714</span>      <span class="hljs-comment">/// already written to a persisted ledger keep the shape they were recorded in.</span>
<a id="L715"></a><span class="ln"> 715</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReplaceConductor</span> <span class="hljs-keyword">of</span> holder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> toMember<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L716"></a><span class="ln"> 716</span>      <span class="hljs-comment">/// The member&#39;s own watcher observed a save; warn (never block — a claim</span>
<a id="L717"></a><span class="ln"> 717</span>      <span class="hljs-comment">/// cannot stop an edit, &#167;5.1) if it landed inside someone else&#39;s claim.</span>
<a id="L718"></a><span class="ln"> 718</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ObserveSave</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L719"></a><span class="ln"> 719</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RequestLanding</span> <span class="hljs-keyword">of</span> requester<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> claims<span class="hljs-symbol">:</span> (<span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>) list <span class="hljs-symbol">*</span> commits<span class="hljs-symbol">:</span> string list <span class="hljs-symbol">*</span> statement<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L720"></a><span class="ln"> 720</span>      <span class="hljs-comment">/// Effect completions are commands (&#167;5.2) — this is `RebuildCompleted`&#39;s</span>
<a id="L721"></a><span class="ln"> 721</span>      <span class="hljs-comment">/// pattern (`SessionManager.fs:79-82`) applied to landing.</span>
<a id="L722"></a><span class="ln"> 722</span>      <span class="hljs-comment">/// `Ok newHead` or `Error conflictFiles`. The completing member is the</span>
<a id="L723"></a><span class="ln"> 723</span>      <span class="hljs-comment">/// cohort&#39;s own, so the scope is the state&#39;s own; carried like every other</span>
<a id="L724"></a><span class="ln"> 724</span>      <span class="hljs-comment">/// command so `replay` and the shell resolve the cohort the same way.</span>
<a id="L725"></a><span class="ln"> 725</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RebaseCompleted</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string list<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L726"></a><span class="ln"> 726</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AffectedComputed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">TestId</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L727"></a><span class="ln"> 727</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestsCompleted</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> failing<span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L728"></a><span class="ln"> 728</span>      <span class="hljs-comment">/// The verifier could not produce a verdict at all — distinct from</span>
<a id="L729"></a><span class="ln"> 729</span>      <span class="hljs-comment">/// `TestsCompleted` with a non-empty failing list. The performer emits this</span>
<a id="L730"></a><span class="ln"> 730</span>      <span class="hljs-comment">/// (instead of reporting every requested test as &quot;failing&quot;) when it cannot</span>
<a id="L731"></a><span class="ln"> 731</span>      <span class="hljs-comment">/// trust the integration session enough to run — e.g. the rebase-triggered</span>
<a id="L732"></a><span class="ln"> 732</span>      <span class="hljs-comment">/// rebuild left the session warming up, or a bounded settle wait elapsed.</span>
<a id="L733"></a><span class="ln"> 733</span>      <span class="hljs-comment">/// Fail-closed is preserved (the landing still does NOT fast-forward), but</span>
<a id="L734"></a><span class="ln"> 734</span>      <span class="hljs-comment">/// `decide` records it as `Blocked(Inconclusive ...)` and un-jams the queue</span>
<a id="L735"></a><span class="ln"> 735</span>      <span class="hljs-comment">/// rather than treating a transient as a permanent test failure.</span>
<a id="L736"></a><span class="ln"> 736</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VerificationInconclusive</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L737"></a><span class="ln"> 737</span>      <span class="hljs-comment">/// The rebuild the verification needs failed with a compiler error in the landing&#39;s own source (`text`: the first error,</span>
<a id="L738"></a><span class="ln"> 738</span>      <span class="hljs-comment">/// with its file and code). `decide` records `Blocked(CompileErrorInLanding ...)` with `NextAction.FixTheBuild`: the</span>
<a id="L739"></a><span class="ln"> 739</span>      <span class="hljs-comment">/// member&#39;s commit is what to fix, where `VerificationInconclusive` says the environment was not ready.</span>
<a id="L740"></a><span class="ln"> 740</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingFailedToCompile</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L741"></a><span class="ln"> 741</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FastForwardCompleted</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> committedSha<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L742"></a><span class="ln"> 742</span>      <span class="hljs-comment">/// The FastForward EFFECT itself failed — an infra error (the branch</span>
<a id="L743"></a><span class="ln"> 743</span>      <span class="hljs-comment">/// moved concurrently under a raw git command, a transient I/O error,</span>
<a id="L744"></a><span class="ln"> 744</span>      <span class="hljs-comment">/// a bad ref), as opposed to `FastForwardCompleted`&#39;s `HeadMoved` guard,</span>
<a id="L745"></a><span class="ln"> 745</span>      <span class="hljs-comment">/// which is `decide`&#39;s OWN check of a fast-forward that nominally</span>
<a id="L746"></a><span class="ln"> 746</span>      <span class="hljs-comment">/// succeeded. Before this case existed the performer could only log the</span>
<a id="L747"></a><span class="ln"> 747</span>      <span class="hljs-comment">/// failure (`CohortOwner.dispatchLandingEffects`&#39;s `FastForward` arm) —</span>
<a id="L748"></a><span class="ln"> 748</span>      <span class="hljs-comment">/// nothing ever re-entered `decide`, so the landing was permanently</span>
<a id="L749"></a><span class="ln"> 749</span>      <span class="hljs-comment">/// stranded in `Verifying` (roast-6 #7b). See the `decide` case below for</span>
<a id="L750"></a><span class="ln"> 750</span>      <span class="hljs-comment">/// the transition this now drives.</span>
<a id="L751"></a><span class="ln"> 751</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FastForwardFailed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L752"></a><span class="ln"> 752</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WithdrawLanding</span> <span class="hljs-keyword">of</span> who<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L753"></a><span class="ln"> 753</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VetoLanding</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L754"></a><span class="ln"> 754</span>      <span class="hljs-comment">/// Conductor action (item 14c): bind `IntegrationHead` to a git sha the</span>
<a id="L755"></a><span class="ln"> 755</span>      <span class="hljs-comment">/// shell has already resolved and checked out into the daemon&#39;s</span>
<a id="L756"></a><span class="ln"> 756</span>      <span class="hljs-comment">/// integration worktree (`SageFs/Mcp.fs`&#39;s `set_integration_ref`, which</span>
<a id="L757"></a><span class="ln"> 757</span>      <span class="hljs-comment">/// resolves the ref to a sha with `CohortGit.revParse` BEFORE dispatching</span>
<a id="L758"></a><span class="ln"> 758</span>      <span class="hljs-comment">/// this command — `decide` never resolves a ref itself, it only records</span>
<a id="L759"></a><span class="ln"> 759</span>      <span class="hljs-comment">/// the sha it is given). Gated the same way as `ReassignClaim`/</span>
<a id="L760"></a><span class="ln"> 760</span>      <span class="hljs-comment">/// `DelegateConductor`. This is additive-only: no existing landing arm</span>
<a id="L761"></a><span class="ln"> 761</span>      <span class="hljs-comment">/// (`RequestLanding`&#39;s `advanceQueue` reads `IntegrationHead` as</span>
<a id="L762"></a><span class="ln"> 762</span>      <span class="hljs-comment">/// `onto`, `FastForwardCompleted`&#39;s `HeadMoved` check compares against</span>
<a id="L763"></a><span class="ln"> 763</span>      <span class="hljs-comment">/// it) changes — both already treat `IntegrationHead` as ordinary</span>
<a id="L764"></a><span class="ln"> 764</span>      <span class="hljs-comment">/// mutable state, whatever last set it.</span>
<a id="L765"></a><span class="ln"> 765</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SetIntegrationHead</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> head<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L766"></a><span class="ln"> 766</span>      <span class="hljs-comment">/// Conductor action (armfix, cmd-handoff.md item B2): clear a</span>
<a id="L767"></a><span class="ln"> 767</span>      <span class="hljs-comment">/// `Blocked(VetoedBy, AwaitConductor)` landing and re-Queue it (see the</span>
<a id="L768"></a><span class="ln"> 768</span>      <span class="hljs-comment">/// `decide` case&#39;s doc comment for the re-Queue-vs-Withdraw design</span>
<a id="L769"></a><span class="ln"> 769</span>      <span class="hljs-comment">/// rationale). Gated the same way as `SetIntegrationHead`/</span>
<a id="L770"></a><span class="ln"> 770</span>      <span class="hljs-comment">/// `ReassignClaim`/`DelegateConductor`.</span>
<a id="L771"></a><span class="ln"> 771</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ResolveVeto</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortScope</span>
<a id="L772"></a><span class="ln"> 772</span>  
<a id="L773"></a><span class="ln"> 773</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L774"></a><span class="ln"> 774</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L775"></a><span class="ln"> 775</span>      <span class="hljs-comment">/// The cohort adopted a scope — recorded so `replay` reconstructs the right</span>
<a id="L776"></a><span class="ln"> 776</span>      <span class="hljs-comment">/// `CohortState.Scope` from the ledger alone, exactly as `MemberJoined`</span>
<a id="L777"></a><span class="ln"> 777</span>      <span class="hljs-comment">/// reconstructs `MemberRecord.Session`.</span>
<a id="L778"></a><span class="ln"> 778</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortOpened</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CohortScope</span>
<a id="L779"></a><span class="ln"> 779</span>      <span class="hljs-comment">/// Carries the same `session` `Join` was given (item 13c) so `replay`</span>
<a id="L780"></a><span class="ln"> 780</span>      <span class="hljs-comment">/// reconstructs an identical `MemberRecord.Session` from the ledger alone.</span>
<a id="L781"></a><span class="ln"> 781</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemberJoined</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">JoinableRole</span> <span class="hljs-symbol">*</span> session<span class="hljs-symbol">:</span> string option
<a id="L782"></a><span class="ln"> 782</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemberDeparted</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L783"></a><span class="ln"> 783</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LeaseRenewed</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L784"></a><span class="ln"> 784</span>      <span class="hljs-comment">/// The `Conductor` binding was made for the first time — v1&#39;s `create_cohort`</span>
<a id="L785"></a><span class="ln"> 785</span>      <span class="hljs-comment">/// (&#167;4.2), fired alongside `MemberJoined` for the cohort&#39;s first joiner only.</span>
<a id="L786"></a><span class="ln"> 786</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBound</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L787"></a><span class="ln"> 787</span>      <span class="hljs-comment">/// The `Conductor` binding moved from one Present member to another.</span>
<a id="L788"></a><span class="ln"> 788</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorDelegated</span> <span class="hljs-keyword">of</span> from<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> to&#39;<span class="hljs-symbol">:</span> &#39;m
<a id="L789"></a><span class="ln"> 789</span>      <span class="hljs-comment">/// A person seated `seated` in an empty seat (`SeatConductor`). `ended` is the vacancy this ended, verbatim:</span>
<a id="L790"></a><span class="ln"> 790</span>      <span class="hljs-comment">/// `Vacant(former, since, why)` names who held the seat, since when and why it emptied, `NeverBound` says no</span>
<a id="L791"></a><span class="ln"> 791</span>      <span class="hljs-comment">/// conductor had ever sat. The ledger keeps what the cohort looked like when a person stepped in.</span>
<a id="L792"></a><span class="ln"> 792</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorSeated</span> <span class="hljs-keyword">of</span> seated<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> ended<span class="hljs-symbol">:</span> <span class="hljs-title">ConductorBinding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L793"></a><span class="ln"> 793</span>      <span class="hljs-comment">/// A person replaced the holder of a bound seat (`ReplaceConductor`). `ended` is the seat the former holder</span>
<a id="L794"></a><span class="ln"> 794</span>      <span class="hljs-comment">/// lost, as `Vacant(former, now, Replaced)`, so the ledger names who was replaced and when. `seated` holds the</span>
<a id="L795"></a><span class="ln"> 795</span>      <span class="hljs-comment">/// seat from this event on.</span>
<a id="L796"></a><span class="ln"> 796</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorReplaced</span> <span class="hljs-keyword">of</span> seated<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> ended<span class="hljs-symbol">:</span> <span class="hljs-title">ConductorBinding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L797"></a><span class="ln"> 797</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimAcquired</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">*</span> holder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L798"></a><span class="ln"> 798</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimReleased</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L799"></a><span class="ln"> 799</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimOrphaned</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> previousHolder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L800"></a><span class="ln"> 800</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimReassigned</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> toMember<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L801"></a><span class="ln"> 801</span>      <span class="hljs-comment">/// The conductor `by` cleared the claim of `former`, which had been silent for `silentFor` (or gone: orphaned).</span>
<a id="L802"></a><span class="ln"> 802</span>      <span class="hljs-comment">/// The claim is released from this event on, at `fence`.</span>
<a id="L803"></a><span class="ln"> 803</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimCleared</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> former<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> silentFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L804"></a><span class="ln"> 804</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimViolationObserved</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> observer<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> holder<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> path<span class="hljs-symbol">:</span> string
<a id="L805"></a><span class="ln"> 805</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingQueued</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> requester<span class="hljs-symbol">:</span> &#39;m
<a id="L806"></a><span class="ln"> 806</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingStateChanged</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">LandingState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L807"></a><span class="ln"> 807</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingLanded</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> integrationCommit<span class="hljs-symbol">:</span> string
<a id="L808"></a><span class="ln"> 808</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingWithdrawn</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span>
<a id="L809"></a><span class="ln"> 809</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingVetoed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string
<a id="L810"></a><span class="ln"> 810</span>      <span class="hljs-comment">/// The `IntegrationHead` binding was (re)configured (item 14c).</span>
<a id="L811"></a><span class="ln"> 811</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">IntegrationConfigured</span> <span class="hljs-keyword">of</span> head<span class="hljs-symbol">:</span> string
<a id="L812"></a><span class="ln"> 812</span>      <span class="hljs-comment">/// A conductor cleared a veto via `ResolveVeto` and re-Queued the landing.</span>
<a id="L813"></a><span class="ln"> 813</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingVetoResolved</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> by<span class="hljs-symbol">:</span> &#39;m
<a id="L814"></a><span class="ln"> 814</span>      <span class="hljs-comment">/// `Retention.sweep` removed settled history from `CohortState` (emitted by</span>
<a id="L815"></a><span class="ln"> 815</span>      <span class="hljs-comment">/// `Tick`). Audit only — replay re-derives the removal from the recorded</span>
<a id="L816"></a><span class="ln"> 816</span>      <span class="hljs-comment">/// `Tick` command and its `Clock`, never from these events.</span>
<a id="L817"></a><span class="ln"> 817</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimPruned</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ClaimPruneReason</span>
<a id="L818"></a><span class="ln"> 818</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingPruned</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> settledAt<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L819"></a><span class="ln"> 819</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPurged</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> departedSince<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L820"></a><span class="ln"> 820</span>  
<a id="L821"></a><span class="ln"> 821</span>    <span class="hljs-comment">/// What the pure machine asks the shell to DO. `decide` never rebases, never</span>
<a id="L822"></a><span class="ln"> 822</span>    <span class="hljs-comment">/// runs a test, never writes SQLite — it returns these, the shell performs</span>
<a id="L823"></a><span class="ln"> 823</span>    <span class="hljs-comment">/// them, and posts a typed completion back as a command (&#167;7.1).</span>
<a id="L824"></a><span class="ln"> 824</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L825"></a><span class="ln"> 825</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L826"></a><span class="ln"> 826</span>      <span class="hljs-comment">/// Replay the member&#39;s own `commits` (their landing request&#39;s `Commits`,</span>
<a id="L827"></a><span class="ln"> 827</span>      <span class="hljs-comment">/// reachable in the shared object store) onto `onto` in the integration</span>
<a id="L828"></a><span class="ln"> 828</span>      <span class="hljs-comment">/// worktree — the realistic cohort model: a member&#39;s commits live on their</span>
<a id="L829"></a><span class="ln"> 829</span>      <span class="hljs-comment">/// OWN branch/checkout, and landing brings them onto the integration head.</span>
<a id="L830"></a><span class="ln"> 830</span>      <span class="hljs-comment">/// (Earlier this carried only `onto` and rebased whatever the worktree HEAD</span>
<a id="L831"></a><span class="ln"> 831</span>      <span class="hljs-comment">/// already was, which silently required the caller to pre-position the</span>
<a id="L832"></a><span class="ln"> 832</span>      <span class="hljs-comment">/// worktree at the commits — the integration worktree never had them.)</span>
<a id="L833"></a><span class="ln"> 833</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Rebase</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> onto<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> commits<span class="hljs-symbol">:</span> string list
<a id="L834"></a><span class="ln"> 834</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ComputeAffected</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> baseSha<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> headSha<span class="hljs-symbol">:</span> string
<a id="L835"></a><span class="ln"> 835</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RunTests</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">TestId</span> list
<a id="L836"></a><span class="ln"> 836</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FastForward</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> toSha<span class="hljs-symbol">:</span> string
<a id="L837"></a><span class="ln"> 837</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Notify</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L838"></a><span class="ln"> 838</span>  
<a id="L839"></a><span class="ln"> 839</span>    <span class="hljs-comment">/// Why a member may not veto a landing: the rule, not a message. `NotAMember` is a caller with no seat (never</span>
<a id="L840"></a><span class="ln"> 840</span>    <span class="hljs-comment">/// joined, or departed); `ReadOnlyRole` is a seat whose role reads and does not decide.</span>
<a id="L841"></a><span class="ln"> 841</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L842"></a><span class="ln"> 842</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">VetoRefusal</span> <span class="hljs-symbol">=</span>
<a id="L843"></a><span class="ln"> 843</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotAMember</span>
<a id="L844"></a><span class="ln"> 844</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadOnlyRole</span>
<a id="L845"></a><span class="ln"> 845</span>  
<a id="L846"></a><span class="ln"> 846</span>    <span class="hljs-comment">/// Why a veto&#39;s reason is refused: a veto names a reason, and the reason is bounded like a landing statement.</span>
<a id="L847"></a><span class="ln"> 847</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L848"></a><span class="ln"> 848</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">VetoReasonRefusal</span> <span class="hljs-symbol">=</span>
<a id="L849"></a><span class="ln"> 849</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Blank</span>
<a id="L850"></a><span class="ln"> 850</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TooLong</span> <span class="hljs-keyword">of</span> max<span class="hljs-symbol">:</span> int
<a id="L851"></a><span class="ln"> 851</span>  
<a id="L852"></a><span class="ln"> 852</span>    <span class="hljs-comment">/// Why a caller is not a present member: the state has no record of it, or it departed at `since` (it left, or its</span>
<a id="L853"></a><span class="ln"> 853</span>    <span class="hljs-comment">/// lease lapsed). The owner turns `NeverJoined` into `DepartedAt` when its ledger shows the member purged.</span>
<a id="L854"></a><span class="ln"> 854</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L855"></a><span class="ln"> 855</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MemberAbsence</span> <span class="hljs-symbol">=</span>
<a id="L856"></a><span class="ln"> 856</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NeverJoined</span>
<a id="L857"></a><span class="ln"> 857</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DepartedAt</span> <span class="hljs-keyword">of</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L858"></a><span class="ln"> 858</span>  
<a id="L859"></a><span class="ln"> 859</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L860"></a><span class="ln"> 860</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L861"></a><span class="ln"> 861</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DuplicateJoin</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L862"></a><span class="ln"> 862</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemberNotPresent</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">MemberAbsence</span>
<a id="L863"></a><span class="ln"> 863</span>      <span class="hljs-comment">/// `Depart` by the conductor while it holds these claims: leaving would orphan them with nobody seated to hand them on.</span>
<a id="L864"></a><span class="ln"> 864</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorHoldsClaims</span> <span class="hljs-keyword">of</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">ClaimId</span> list
<a id="L865"></a><span class="ln"> 865</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimConflict</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">*</span> holder<span class="hljs-symbol">:</span> &#39;m
<a id="L866"></a><span class="ln"> 866</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotClaimHolder</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> requester<span class="hljs-symbol">:</span> &#39;m
<a id="L867"></a><span class="ln"> 867</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownClaim</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span>
<a id="L868"></a><span class="ln"> 868</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimNotOrphaned</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span>
<a id="L869"></a><span class="ln"> 869</span>      <span class="hljs-comment">/// `ClearClaim` named a claim that is not clearable: its holder is here, or it was released already.</span>
<a id="L870"></a><span class="ln"> 870</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ClearRefused</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ClearRefusal</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L871"></a><span class="ln"> 871</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DuplicateClaimId</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span>
<a id="L872"></a><span class="ln"> 872</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StaleClaimFence</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> presented<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> current<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L873"></a><span class="ln"> 873</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidPurpose</span> <span class="hljs-keyword">of</span> string
<a id="L874"></a><span class="ln"> 874</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidStatement</span> <span class="hljs-keyword">of</span> string
<a id="L875"></a><span class="ln"> 875</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownLanding</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span>
<a id="L876"></a><span class="ln"> 876</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DuplicateLandingId</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span>
<a id="L877"></a><span class="ln"> 877</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotLandingRequester</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> &#39;m
<a id="L878"></a><span class="ln"> 878</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingNotAtFrontOfQueue</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span>
<a id="L879"></a><span class="ln"> 879</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingNotInExpectedState</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> expected<span class="hljs-symbol">:</span> string
<a id="L880"></a><span class="ln"> 880</span>      <span class="hljs-comment">/// A conductor-only command (`ReassignClaim`, `DelegateConductor`, `SetIntegrationHead`, `ResolveVeto`) was issued</span>
<a id="L881"></a><span class="ln"> 881</span>      <span class="hljs-comment">/// by a member whose `Authority.present` is not `Conductor _` (&#167;4.2): the seat IS filled and the caller is not its holder.</span>
<a id="L882"></a><span class="ln"> 882</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotConductor</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L883"></a><span class="ln"> 883</span>      <span class="hljs-comment">/// ...and the other refusal: the seat is EMPTY. `former` names the last holder (`None` when nobody ever held it,</span>
<a id="L884"></a><span class="ln"> 884</span>      <span class="hljs-comment">/// `why = NeverBound`), `since` when it emptied (the refused command&#39;s arrival for a never-bound cohort), `why` why.</span>
<a id="L885"></a><span class="ln"> 885</span>      <span class="hljs-comment">/// `NotConductor` is &quot;the conductor can do it for you&quot;; `ConductorVacant` is &quot;NOBODY can, a person appoints a</span>
<a id="L886"></a><span class="ln"> 886</span>      <span class="hljs-comment">/// conductor first&quot;. `delegate_conductor` needs a SITTING conductor, and nothing is auto-promoted: a vacancy is a</span>
<a id="L887"></a><span class="ln"> 887</span>      <span class="hljs-comment">/// typed state a person fills.</span>
<a id="L888"></a><span class="ln"> 888</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorVacant</span> <span class="hljs-keyword">of</span> former<span class="hljs-symbol">:</span> &#39;m option <span class="hljs-symbol">*</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span> <span class="hljs-symbol">*</span> why<span class="hljs-symbol">:</span> <span class="hljs-title">VacancyReason</span>
<a id="L889"></a><span class="ln"> 889</span>      <span class="hljs-comment">/// `DelegateConductor` named a member who is not present, so the seat would have gone to nobody. Carries the</span>
<a id="L890"></a><span class="ln"> 890</span>      <span class="hljs-comment">/// roster of members who ARE present, so the refusal says who the conductor can pick instead.</span>
<a id="L891"></a><span class="ln"> 891</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DelegateTargetAbsent</span> <span class="hljs-keyword">of</span> target<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> present<span class="hljs-symbol">:</span> &#39;m list
<a id="L892"></a><span class="ln"> 892</span>      <span class="hljs-comment">/// `DelegateConductor` named the sitting conductor: the seat would not move, and a handoff that hands</span>
<a id="L893"></a><span class="ln"> 893</span>      <span class="hljs-comment">/// nothing is not recorded.</span>
<a id="L894"></a><span class="ln"> 894</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DelegateToSelf</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L895"></a><span class="ln"> 895</span>      <span class="hljs-comment">/// `SeatConductor` named a member who is not present, so the seat would have gone to nobody. Carries the roster</span>
<a id="L896"></a><span class="ln"> 896</span>      <span class="hljs-comment">/// of members who ARE present, so the person can pick one of them.</span>
<a id="L897"></a><span class="ln"> 897</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SeatTargetAbsent</span> <span class="hljs-keyword">of</span> target<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> present<span class="hljs-symbol">:</span> &#39;m list
<a id="L898"></a><span class="ln"> 898</span>      <span class="hljs-comment">/// `SeatConductor` found the seat already held by `sitting`. A person fills an EMPTY seat; moving a held one is</span>
<a id="L899"></a><span class="ln"> 899</span>      <span class="hljs-comment">/// the conductor&#39;s `DelegateConductor`.</span>
<a id="L900"></a><span class="ln"> 900</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorSeatTaken</span> <span class="hljs-keyword">of</span> sitting<span class="hljs-symbol">:</span> &#39;m
<a id="L901"></a><span class="ln"> 901</span>      <span class="hljs-comment">/// `ReplaceConductor` named `named` as the holder, and the seat is not held by them: it is held by someone</span>
<a id="L902"></a><span class="ln"> 902</span>      <span class="hljs-comment">/// else, or empty. Carries the binding as it stands, so the person sees who holds it now and can run the</span>
<a id="L903"></a><span class="ln"> 903</span>      <span class="hljs-comment">/// command again with the right name.</span>
<a id="L904"></a><span class="ln"> 904</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorHolderChanged</span> <span class="hljs-keyword">of</span> named<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> actual<span class="hljs-symbol">:</span> <span class="hljs-title">ConductorBinding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L905"></a><span class="ln"> 905</span>      <span class="hljs-comment">/// `ReplaceConductor` named the holder as its own replacement: the seat would not move.</span>
<a id="L906"></a><span class="ln"> 906</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReplaceByHolder</span> <span class="hljs-keyword">of</span> &#39;m
<a id="L907"></a><span class="ln"> 907</span>      <span class="hljs-comment">/// A veto from a caller who may not veto: a seat-less caller, or an observer. Carries the rule it broke.</span>
<a id="L908"></a><span class="ln"> 908</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">VetoRefused</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> &#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">VetoRefusal</span>
<a id="L909"></a><span class="ln"> 909</span>      <span class="hljs-comment">/// A veto names a reason, and the reason it was given is blank or longer than a statement may be.</span>
<a id="L910"></a><span class="ln"> 910</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidVetoReason</span> <span class="hljs-keyword">of</span> <span class="hljs-title">VetoReasonRefusal</span>
<a id="L911"></a><span class="ln"> 911</span>      <span class="hljs-comment">/// The landing is already vetoed, by `by`. The first veto and its reason stand; a second does not overwrite them.</span>
<a id="L912"></a><span class="ln"> 912</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LandingAlreadyVetoed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> by<span class="hljs-symbol">:</span> &#39;m
<a id="L913"></a><span class="ln"> 913</span>      <span class="hljs-comment">/// The command names a cohort this one is NOT: `requested` is the scope the caller arrived with, `cohort` the scope</span>
<a id="L914"></a><span class="ln"> 914</span>      <span class="hljs-comment">/// this state was opened at. Without it, a cross-scope command that did not happen to hit a `MemberNotPresent` would</span>
<a id="L915"></a><span class="ln"> 915</span>      <span class="hljs-comment">/// apply silently to the wrong cohort&#39;s claims. Typed, with both scopes, so the message names the scope reached.</span>
<a id="L916"></a><span class="ln"> 916</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WrongCohortScope</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span> <span class="hljs-symbol">*</span> cohort<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L917"></a><span class="ln"> 917</span>      <span class="hljs-comment">/// The owner shell&#39;s own step threw while applying the command (the ledger append, the frame projection), so the</span>
<a id="L918"></a><span class="ln"> 918</span>      <span class="hljs-comment">/// command was NOT applied. `decide` never returns this: it is the shell answering a caller that would otherwise</span>
<a id="L919"></a><span class="ln"> 919</span>      <span class="hljs-comment">/// wait forever on a reply the failed step took with it.</span>
<a id="L920"></a><span class="ln"> 920</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerStepFailed</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L921"></a><span class="ln"> 921</span>      <span class="hljs-comment">/// The owner did not answer within `waited`: it is stuck in a step that never returns. The command may or may not</span>
<a id="L922"></a><span class="ln"> 922</span>      <span class="hljs-comment">/// have been applied; the caller reads the cohort again before acting. Shell-only, like `OwnerStepFailed`.</span>
<a id="L923"></a><span class="ln"> 923</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerUnresponsive</span> <span class="hljs-keyword">of</span> waited<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L924"></a><span class="ln"> 924</span>      <span class="hljs-comment">/// Shell-only: `UnknownClaim`/`UnknownLanding` for an id the ledger shows was pruned by `Retention.sweep`.</span>
<a id="L925"></a><span class="ln"> 925</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PrunedClaim</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ClaimPruneReason</span>
<a id="L926"></a><span class="ln"> 926</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PrunedLanding</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> settledAt<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L927"></a><span class="ln"> 927</span>  
<a id="L928"></a><span class="ln"> 928</span>    <span class="hljs-comment">/// WHICH cohort a command addresses — the one exhaustive place the scope field</span>
<a id="L929"></a><span class="ln"> 929</span>    <span class="hljs-comment">/// is read off a command.</span>
<a id="L930"></a><span class="ln"> 930</span>    <span class="hljs-comment">///</span>
<a id="L931"></a><span class="ln"> 931</span>    <span class="hljs-comment">/// It exists because the scope travels in EVERY command but only the store and</span>
<a id="L932"></a><span class="ln"> 932</span>    <span class="hljs-comment">/// the shell ever need to know WHICH cohort a row belongs to before applying it</span>
<a id="L933"></a><span class="ln"> 933</span>    <span class="hljs-comment">/// (the SQLite port&#39;s `scope` column, the daemon&#39;s per-cohort owner map). The</span>
<a id="L934"></a><span class="ln"> 934</span>    <span class="hljs-comment">/// exhaustive match is the point: a new `CohortCommand` case with no scope, or</span>
<a id="L935"></a><span class="ln"> 935</span>    <span class="hljs-comment">/// with a differently-named one, is a compile error HERE rather than a row that</span>
<a id="L936"></a><span class="ln"> 936</span>    <span class="hljs-comment">/// silently lands in whichever bucket the old default happened to be. Every</span>
<a id="L937"></a><span class="ln"> 937</span>    <span class="hljs-comment">/// case is enumerated; there is no wildcard default that could absorb a future</span>
<a id="L938"></a><span class="ln"> 938</span>    <span class="hljs-comment">/// command.</span>
<a id="L939"></a><span class="ln"> 939</span>    <span class="hljs-keyword">let</span> scopeOf<span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> (command<span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span> <span class="hljs-symbol">=</span>
<a id="L940"></a><span class="ln"> 940</span>      <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L941"></a><span class="ln"> 941</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">OpenCohort</span> scope
<a id="L942"></a><span class="ln"> 942</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Join</span>(_, _, _, scope)
<a id="L943"></a><span class="ln"> 943</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Depart</span>(_, scope)
<a id="L944"></a><span class="ln"> 944</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RenewLease</span>(_, scope)
<a id="L945"></a><span class="ln"> 945</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Tick</span> scope
<a id="L946"></a><span class="ln"> 946</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AcquireClaim</span>(_, _, _, scope)
<a id="L947"></a><span class="ln"> 947</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReleaseClaim</span>(_, _, _, scope)
<a id="L948"></a><span class="ln"> 948</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReassignClaim</span>(_, _, _, scope)
<a id="L949"></a><span class="ln"> 949</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ClearClaim</span>(_, _, _, scope)
<a id="L950"></a><span class="ln"> 950</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">DelegateConductor</span>(_, _, scope)
<a id="L951"></a><span class="ln"> 951</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">SeatConductor</span>(_, scope)
<a id="L952"></a><span class="ln"> 952</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReplaceConductor</span>(_, _, scope)
<a id="L953"></a><span class="ln"> 953</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ObserveSave</span>(_, _, scope)
<a id="L954"></a><span class="ln"> 954</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RequestLanding</span>(_, _, _, _, scope)
<a id="L955"></a><span class="ln"> 955</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RebaseCompleted</span>(_, _, scope)
<a id="L956"></a><span class="ln"> 956</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AffectedComputed</span>(_, _, scope)
<a id="L957"></a><span class="ln"> 957</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">TestsCompleted</span>(_, _, scope)
<a id="L958"></a><span class="ln"> 958</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VerificationInconclusive</span>(_, _, scope)
<a id="L959"></a><span class="ln"> 959</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">LandingFailedToCompile</span>(_, _, scope)
<a id="L960"></a><span class="ln"> 960</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardCompleted</span>(_, _, scope)
<a id="L961"></a><span class="ln"> 961</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardFailed</span>(_, _, scope)
<a id="L962"></a><span class="ln"> 962</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">WithdrawLanding</span>(_, _, scope)
<a id="L963"></a><span class="ln"> 963</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VetoLanding</span>(_, _, _, scope)
<a id="L964"></a><span class="ln"> 964</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">SetIntegrationHead</span>(_, _, scope)
<a id="L965"></a><span class="ln"> 965</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ResolveVeto</span>(_, _, scope) <span class="hljs-symbol">-&gt;</span> scope
<a id="L966"></a><span class="ln"> 966</span>  
<a id="L967"></a><span class="ln"> 967</span>    <span class="hljs-comment">/// What a `release_claim` call is. A member releases its own claim. The conductor, naming a claim that is not its own,</span>
<a id="L968"></a><span class="ln"> 968</span>    <span class="hljs-comment">/// is clearing it: `ClearClaim`, which `decide` still judges (the holder must be silent or gone, the fence must be</span>
<a id="L969"></a><span class="ln"> 969</span>    <span class="hljs-comment">/// current). Everyone else gets `ReleaseClaim`, whose refusal says whose claim it is. The caller decides whether the</span>
<a id="L970"></a><span class="ln"> 970</span>    <span class="hljs-comment">/// call came under a member token (a token may never clear), and passes this only for one that did not.</span>
<a id="L971"></a><span class="ln"> 971</span>    <span class="hljs-keyword">let</span> releaseOrClear (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (who<span class="hljs-symbol">:</span> &#39;m) (claimId<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span>) (fence<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>) (scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L972"></a><span class="ln"> 972</span>      <span class="hljs-keyword">let</span> isConductor <span class="hljs-symbol">=</span> <span class="hljs-title">Authority</span>.present who state <span class="hljs-symbol">=</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> who
<a id="L973"></a><span class="ln"> 973</span>      <span class="hljs-keyword">let</span> holdsIt <span class="hljs-symbol">=</span>
<a id="L974"></a><span class="ln"> 974</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind claimId state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L975"></a><span class="ln"> 975</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder } <span class="hljs-symbol">-&gt;</span> holder <span class="hljs-symbol">=</span> who
<a id="L976"></a><span class="ln"> 976</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _ }
<a id="L977"></a><span class="ln"> 977</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ }
<a id="L978"></a><span class="ln"> 978</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L979"></a><span class="ln"> 979</span>      <span class="hljs-keyword">match</span> isConductor <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> holdsIt <span class="hljs-keyword">with</span>
<a id="L980"></a><span class="ln"> 980</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ClearClaim</span>(who, claimId, fence, scope)
<a id="L981"></a><span class="ln"> 981</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReleaseClaim</span>(who, claimId, fence, scope)
<a id="L982"></a><span class="ln"> 982</span>  
<a id="L983"></a><span class="ln"> 983</span>    <span class="hljs-comment">/// Rebuild a scope from its canonical `label`. Total, never throwing: an</span>
<a id="L984"></a><span class="ln"> 984</span>    <span class="hljs-comment">/// unrecognised label becomes `Named label` rather than an exception, so a</span>
<a id="L985"></a><span class="ln"> 985</span>    <span class="hljs-comment">/// corrupt row can be reported instead of crashing the daemon that read it.</span>
<a id="L986"></a><span class="ln"> 986</span>    <span class="hljs-keyword">let</span> scopeOfLabel (label<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span> <span class="hljs-symbol">=</span>
<a id="L987"></a><span class="ln"> 987</span>      <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> label <span class="hljs-keyword">then</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span>
<a id="L988"></a><span class="ln"> 988</span>      <span class="hljs-keyword">elif</span> label <span class="hljs-symbol">=</span> <span class="hljs-title">Scope</span>.label <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span> <span class="hljs-keyword">then</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span>
<a id="L989"></a><span class="ln"> 989</span>      <span class="hljs-keyword">elif</span> label.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;repo:&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">then</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Repository</span>(label.<span class="hljs-title">Substring</span> <span class="hljs-number">5</span>)
<a id="L990"></a><span class="ln"> 990</span>      <span class="hljs-keyword">elif</span> label.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;named:&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">then</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Named</span>(label.<span class="hljs-title">Substring</span> <span class="hljs-number">6</span>)
<a id="L991"></a><span class="ln"> 991</span>      <span class="hljs-keyword">else</span> <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Named</span> label
<a id="L992"></a><span class="ln"> 992</span>  
<a id="L993"></a><span class="ln"> 993</span>    <span class="hljs-comment">// ── Id minting from entropy (never Guid.NewGuid, &#167;7.1) ────────────────────</span>
<a id="L994"></a><span class="ln"> 994</span>    <span class="hljs-keyword">module</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Ids</span> <span class="hljs-symbol">=</span>
<a id="L995"></a><span class="ln"> 995</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hex (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">=</span>
<a id="L996"></a><span class="ln"> 996</span>        bytes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.truncate <span class="hljs-number">12</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span> b.<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;x2&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;&quot;</span>
<a id="L997"></a><span class="ln"> 997</span>  
<a id="L998"></a><span class="ln"> 998</span>      <span class="hljs-keyword">let</span> mintClaimId (entropy<span class="hljs-symbol">:</span> <span class="hljs-title">Entropy</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span> <span class="hljs-symbol">=</span>
<a id="L999"></a><span class="ln"> 999</span>        <span class="hljs-title">ClaimId</span> (<span class="hljs-string">&quot;c-&quot;</span> <span class="hljs-symbol">+</span> (<span class="hljs-keyword">if</span> <span class="hljs-title">Array</span>.isEmpty entropy <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;0&quot;</span> <span class="hljs-keyword">else</span> hex entropy))
<a id="L1000"></a><span class="ln">1000</span>  
<a id="L1001"></a><span class="ln">1001</span>      <span class="hljs-keyword">let</span> mintLandingId (entropy<span class="hljs-symbol">:</span> <span class="hljs-title">Entropy</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LandingId</span> <span class="hljs-symbol">=</span>
<a id="L1002"></a><span class="ln">1002</span>        <span class="hljs-title">LandingId</span> (<span class="hljs-string">&quot;l-&quot;</span> <span class="hljs-symbol">+</span> (<span class="hljs-keyword">if</span> <span class="hljs-title">Array</span>.isEmpty entropy <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;0&quot;</span> <span class="hljs-keyword">else</span> hex entropy))
<a id="L1003"></a><span class="ln">1003</span>  
<a id="L1004"></a><span class="ln">1004</span>    <span class="hljs-comment">// ── decide&#39;s helpers ────────────────────────────────────────────────────</span>
<a id="L1005"></a><span class="ln">1005</span>  
<a id="L1006"></a><span class="ln">1006</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isPresent (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (who<span class="hljs-symbol">:</span> &#39;m) <span class="hljs-symbol">=</span>
<a id="L1007"></a><span class="ln">1007</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind who state.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L1008"></a><span class="ln">1008</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> } <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L1009"></a><span class="ln">1009</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ } <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1010"></a><span class="ln">1010</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1011"></a><span class="ln">1011</span>  
<a id="L1012"></a><span class="ln">1012</span>    <span class="hljs-comment">/// The refusal for a caller that `isPresent` said is not here, with what the state knows about why.</span>
<a id="L1013"></a><span class="ln">1013</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> notPresent (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (who<span class="hljs-symbol">:</span> &#39;m) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1014"></a><span class="ln">1014</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind who state.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L1015"></a><span class="ln">1015</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> since } <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortError</span>.<span class="hljs-title">MemberNotPresent</span>(who, <span class="hljs-title">MemberAbsence</span>.<span class="hljs-title">DepartedAt</span> since)
<a id="L1016"></a><span class="ln">1016</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> }
<a id="L1017"></a><span class="ln">1017</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortError</span>.<span class="hljs-title">MemberNotPresent</span>(who, <span class="hljs-title">MemberAbsence</span>.<span class="hljs-title">NeverJoined</span>)
<a id="L1018"></a><span class="ln">1018</span>  
<a id="L1019"></a><span class="ln">1019</span>    <span class="hljs-comment">/// Every `Held` claim of `who` becomes `Orphaned`, each with its own fence bump</span>
<a id="L1020"></a><span class="ln">1020</span>    <span class="hljs-comment">/// (property 3: fence is strictly increasing per claim id, not shared).</span>
<a id="L1021"></a><span class="ln">1021</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> orphanClaimsOf (who<span class="hljs-symbol">:</span> &#39;m) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">=</span>
<a id="L1022"></a><span class="ln">1022</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> fence <span class="hljs-symbol">=</span> state.<span class="hljs-title">NextFence</span>
<a id="L1023"></a><span class="ln">1023</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> claims <span class="hljs-symbol">=</span> state.<span class="hljs-title">Claims</span>
<a id="L1024"></a><span class="ln">1024</span>      <span class="hljs-keyword">let</span> events <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span>()
<a id="L1025"></a><span class="ln">1025</span>      <span class="hljs-keyword">for</span> <span class="hljs-title">KeyValue</span>(cid, claim) <span class="hljs-keyword">in</span> state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">do</span>
<a id="L1026"></a><span class="ln">1026</span>        <span class="hljs-keyword">match</span> claim.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1027"></a><span class="ln">1027</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-keyword">when</span> holder <span class="hljs-symbol">=</span> who <span class="hljs-symbol">-&gt;</span>
<a id="L1028"></a><span class="ln">1028</span>          fence <span class="hljs-symbol">&lt;-</span> fence <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L1029"></a><span class="ln">1029</span>          <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span> { claim <span class="hljs-keyword">with</span> <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span>(holder, now) }
<a id="L1030"></a><span class="ln">1030</span>          claims <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Map</span>.add cid updated claims
<a id="L1031"></a><span class="ln">1031</span>          events.<span class="hljs-title">Add</span>(<span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimOrphaned</span>(cid, holder, fence))
<a id="L1032"></a><span class="ln">1032</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1033"></a><span class="ln">1033</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1034"></a><span class="ln">1034</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1035"></a><span class="ln">1035</span>      { state <span class="hljs-keyword">with</span> <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> claims; <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> fence }, <span class="hljs-title">List</span>.ofSeq events
<a id="L1036"></a><span class="ln">1036</span>  
<a id="L1037"></a><span class="ln">1037</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> departMember (why<span class="hljs-symbol">:</span> <span class="hljs-title">VacancyReason</span>) (who<span class="hljs-symbol">:</span> &#39;m) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">=</span>
<a id="L1038"></a><span class="ln">1038</span>      <span class="hljs-keyword">let</span> record <span class="hljs-symbol">=</span> state.<span class="hljs-title">Members</span>.[who]
<a id="L1039"></a><span class="ln">1039</span>      <span class="hljs-keyword">let</span> state1 <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add who { record <span class="hljs-keyword">with</span> <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> now } state.<span class="hljs-title">Members</span> }
<a id="L1040"></a><span class="ln">1040</span>      <span class="hljs-comment">// THE ONLY SITE that moves `Bound m` to `Vacant`, in the same step that marks `m` Departed: that is what makes</span>
<a id="L1041"></a><span class="ln">1041</span>      <span class="hljs-comment">// &quot;`Bound m` implies `m` is Present&quot; structural. `why` classifies the departure: `Depart` is a person walking</span>
<a id="L1042"></a><span class="ln">1042</span>      <span class="hljs-comment">// away, the reaper in `Tick` is `LeaseLapsed`, a revocation is `Revoked`. There is NO auto-promotion: promoting</span>
<a id="L1043"></a><span class="ln">1043</span>      <span class="hljs-comment">// the next member on a lease timeout is a machine granting itself the cohort&#39;s highest authority with nobody in</span>
<a id="L1044"></a><span class="ln">1044</span>      <span class="hljs-comment">// the loop, the fail-open this exists to close.</span>
<a id="L1045"></a><span class="ln">1045</span>      <span class="hljs-keyword">let</span> state2 <span class="hljs-symbol">=</span>
<a id="L1046"></a><span class="ln">1046</span>        <span class="hljs-keyword">match</span> state1.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L1047"></a><span class="ln">1047</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> c <span class="hljs-keyword">when</span> c <span class="hljs-symbol">=</span> who <span class="hljs-symbol">-&gt;</span> { state1 <span class="hljs-keyword">with</span> <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span>(who, now, why) }
<a id="L1048"></a><span class="ln">1048</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L1049"></a><span class="ln">1049</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _
<a id="L1050"></a><span class="ln">1050</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span> state1
<a id="L1051"></a><span class="ln">1051</span>      <span class="hljs-keyword">let</span> state3, orphanEvents <span class="hljs-symbol">=</span> orphanClaimsOf who now state2
<a id="L1052"></a><span class="ln">1052</span>      state3, <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">MemberDeparted</span>(who, now) <span class="hljs-symbol">::</span> orphanEvents
<a id="L1053"></a><span class="ln">1053</span>  
<a id="L1054"></a><span class="ln">1054</span>    <span class="hljs-comment">/// The conductor-only refusal, as a TYPED answer. A caller that is simply not</span>
<a id="L1055"></a><span class="ln">1055</span>    <span class="hljs-comment">/// the conductor gets `NotConductor` (&quot;someone else holds the seat&quot;); a caller</span>
<a id="L1056"></a><span class="ln">1056</span>    <span class="hljs-comment">/// facing a seat NOBODY holds gets `ConductorVacant` (&quot;nobody holds it&quot;) —</span>
<a id="L1057"></a><span class="ln">1057</span>    <span class="hljs-comment">/// because the two imply different user actions, and collapsing them is what</span>
<a id="L1058"></a><span class="ln">1058</span>    <span class="hljs-comment">/// let a vacancy read as &quot;ask the conductor&quot; when there was no conductor to</span>
<a id="L1059"></a><span class="ln">1059</span>    <span class="hljs-comment">/// ask. `clock` is the arrival time, used only as the `since` of a</span>
<a id="L1060"></a><span class="ln">1060</span>    <span class="hljs-comment">/// `NeverBound` refusal (there is no former conductor, so nothing else to</span>
<a id="L1061"></a><span class="ln">1061</span>    <span class="hljs-comment">/// stamp it with).</span>
<a id="L1062"></a><span class="ln">1062</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> refuseConductorOnly (clock<span class="hljs-symbol">:</span> <span class="hljs-title">Clock</span>) (who<span class="hljs-symbol">:</span> &#39;m) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1063"></a><span class="ln">1063</span>      <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L1064"></a><span class="ln">1064</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortError</span>.<span class="hljs-title">ConductorVacant</span>(<span class="hljs-title">None</span>, clock, <span class="hljs-title">VacancyReason</span>.<span class="hljs-title">NeverBound</span>)
<a id="L1065"></a><span class="ln">1065</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span>(former, since, why) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortError</span>.<span class="hljs-title">ConductorVacant</span>(<span class="hljs-title">Some</span> former, since, why)
<a id="L1066"></a><span class="ln">1066</span>      <span class="hljs-comment">// default policy: the seat IS held (by this caller, or by someone else) —</span>
<a id="L1067"></a><span class="ln">1067</span>      <span class="hljs-comment">// the caller simply is not that member, so this is the plain `NotConductor`.</span>
<a id="L1068"></a><span class="ln">1068</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortError</span>.<span class="hljs-title">NotConductor</span> who
<a id="L1069"></a><span class="ln">1069</span>  
<a id="L1070"></a><span class="ln">1070</span>    <span class="hljs-comment">/// Every claim the requester is presenting must currently be `Held` by them at</span>
<a id="L1071"></a><span class="ln">1071</span>    <span class="hljs-comment">/// the presented fence — checked at request time (early warning) and again at</span>
<a id="L1072"></a><span class="ln">1072</span>    <span class="hljs-comment">/// land time (the contract that matters, &#167;7.2).</span>
<a id="L1073"></a><span class="ln">1073</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> validateLandingClaims (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (requester<span class="hljs-symbol">:</span> &#39;m) (claims<span class="hljs-symbol">:</span> (<span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>) list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1074"></a><span class="ln">1074</span>      claims
<a id="L1075"></a><span class="ln">1075</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> acc (cid, presentedFence) <span class="hljs-symbol">-&gt;</span>
<a id="L1076"></a><span class="ln">1076</span>        <span class="hljs-keyword">match</span> acc <span class="hljs-keyword">with</span>
<a id="L1077"></a><span class="ln">1077</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> acc
<a id="L1078"></a><span class="ln">1078</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1079"></a><span class="ln">1079</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind cid state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L1080"></a><span class="ln">1080</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownClaim</span> cid)
<a id="L1081"></a><span class="ln">1081</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L1082"></a><span class="ln">1082</span>            <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1083"></a><span class="ln">1083</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-keyword">when</span> holder <span class="hljs-symbol">=</span> requester <span class="hljs-symbol">-&gt;</span>
<a id="L1084"></a><span class="ln">1084</span>              <span class="hljs-keyword">if</span> presentedFence <span class="hljs-symbol">&lt;&gt;</span> c.<span class="hljs-title">Fence</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">StaleClaimFence</span>(cid, presentedFence, c.<span class="hljs-title">Fence</span>)) <span class="hljs-keyword">else</span> <span class="hljs-title">Ok</span> ()
<a id="L1085"></a><span class="ln">1085</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1086"></a><span class="ln">1086</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1087"></a><span class="ln">1087</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">NotClaimHolder</span>(cid, requester)))
<a id="L1088"></a><span class="ln">1088</span>        (<span class="hljs-title">Ok</span> ())
<a id="L1089"></a><span class="ln">1089</span>  
<a id="L1090"></a><span class="ln">1090</span>    <span class="hljs-comment">/// If the new front of the queue is `Queued`, kick off its rebase. No-op</span>
<a id="L1091"></a><span class="ln">1091</span>    <span class="hljs-comment">/// otherwise (front already in flight, or queue empty).</span>
<a id="L1092"></a><span class="ln">1092</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> advanceQueue (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">=</span>
<a id="L1093"></a><span class="ln">1093</span>      <span class="hljs-keyword">match</span> state.<span class="hljs-title">Queue</span> <span class="hljs-keyword">with</span>
<a id="L1094"></a><span class="ln">1094</span>      <span class="hljs-symbol">|</span> next <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1095"></a><span class="ln">1095</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind next state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1096"></a><span class="ln">1096</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-keyword">when</span> req.<span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1097"></a><span class="ln">1097</span>          <span class="hljs-keyword">let</span> onto <span class="hljs-symbol">=</span> state.<span class="hljs-title">IntegrationHead</span>
<a id="L1098"></a><span class="ln">1098</span>          <span class="hljs-keyword">let</span> rebasing <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> onto }
<a id="L1099"></a><span class="ln">1099</span>          <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add next rebasing state.<span class="hljs-title">Landings</span> }
<a id="L1100"></a><span class="ln">1100</span>          newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(next, rebasing.<span class="hljs-title">State</span>) ], [ <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">Rebase</span>(next, onto, req.<span class="hljs-title">Commits</span>) ]
<a id="L1101"></a><span class="ln">1101</span>        <span class="hljs-comment">// default policy: a front-of-queue landing that is missing (should not</span>
<a id="L1102"></a><span class="ln">1102</span>        <span class="hljs-comment">// happen) or already past Queued (Rebasing/Verifying/Blocked/Landed/</span>
<a id="L1103"></a><span class="ln">1103</span>        <span class="hljs-comment">// Withdrawn) needs no fresh Rebase effect — a no-op for every</span>
<a id="L1104"></a><span class="ln">1104</span>        <span class="hljs-comment">// LandingState other than Queued, by construction, whatever the DU</span>
<a id="L1105"></a><span class="ln">1105</span>        <span class="hljs-comment">// ever grows to.</span>
<a id="L1106"></a><span class="ln">1106</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> state, [], []
<a id="L1107"></a><span class="ln">1107</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> state, [], []
<a id="L1108"></a><span class="ln">1108</span>  
<a id="L1109"></a><span class="ln">1109</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> requireAtFrontOfQueue (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (id<span class="hljs-symbol">:</span> <span class="hljs-title">LandingId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1110"></a><span class="ln">1110</span>      <span class="hljs-keyword">if</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> id <span class="hljs-keyword">then</span> <span class="hljs-title">Ok</span> () <span class="hljs-keyword">else</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotAtFrontOfQueue</span> id)
<a id="L1111"></a><span class="ln">1111</span>  
<a id="L1112"></a><span class="ln">1112</span>    <span class="hljs-comment">/// The ONE terminal-transition helper (roast-2day/roast-2day-cmd &#167;1): every</span>
<a id="L1113"></a><span class="ln">1113</span>    <span class="hljs-comment">/// arm that blocks a landing for good (this round of verification is over,</span>
<a id="L1114"></a><span class="ln">1114</span>    <span class="hljs-comment">/// the requester must act) routes through here, so the pop+advance</span>
<a id="L1115"></a><span class="ln">1115</span>    <span class="hljs-comment">/// discipline is a single copy-paste-proof site instead of four</span>
<a id="L1116"></a><span class="ln">1116</span>    <span class="hljs-comment">/// independently-maintained ones. Before this helper existed,</span>
<a id="L1117"></a><span class="ln">1117</span>    <span class="hljs-comment">/// `RebaseCompleted`&#39;s conflict arm / `TestsCompleted`&#39;s failing arm /</span>
<a id="L1118"></a><span class="ln">1118</span>    <span class="hljs-comment">/// `VerificationInconclusive` each hand-rolled &quot;filter the id out of</span>
<a id="L1119"></a><span class="ln">1119</span>    <span class="hljs-comment">/// `Queue`, then `advanceQueue`&quot; — and three OTHER arms</span>
<a id="L1120"></a><span class="ln">1120</span>    <span class="hljs-comment">/// (`VetoLanding`, `FastForwardCompleted`&#39;s `HeadMoved`/`StaleClaimFence`,</span>
<a id="L1121"></a><span class="ln">1121</span>    <span class="hljs-comment">/// `FastForwardFailed`&#39;s `HeadMoved`) quietly forgot the pop, jamming the</span>
<a id="L1122"></a><span class="ln">1122</span>    <span class="hljs-comment">/// whole serial queue behind a landing that was never coming back</span>
<a id="L1123"></a><span class="ln">1123</span>    <span class="hljs-comment">/// (`NO-TERMINAL-IN-QUEUE`, `CohortSpec.fs`). Routing every terminal arm</span>
<a id="L1124"></a><span class="ln">1124</span>    <span class="hljs-comment">/// through this one function makes a future non-popping arm a</span>
<a id="L1125"></a><span class="ln">1125</span>    <span class="hljs-comment">/// compile-visible anomaly (an arm that builds its own `Blocked` value</span>
<a id="L1126"></a><span class="ln">1126</span>    <span class="hljs-comment">/// inline, instead of calling this, stands out in review) rather than a</span>
<a id="L1127"></a><span class="ln">1127</span>    <span class="hljs-comment">/// silent, easy-to-repeat omission.</span>
<a id="L1128"></a><span class="ln">1128</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> blockAndPop
<a id="L1129"></a><span class="ln">1129</span>        (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>)
<a id="L1130"></a><span class="ln">1130</span>        (id<span class="hljs-symbol">:</span> <span class="hljs-title">LandingId</span>)
<a id="L1131"></a><span class="ln">1131</span>        (req<span class="hljs-symbol">:</span> <span class="hljs-title">LandingRequest</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>)
<a id="L1132"></a><span class="ln">1132</span>        (blocker<span class="hljs-symbol">:</span> <span class="hljs-title">LandingBlocker</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>)
<a id="L1133"></a><span class="ln">1133</span>        (nextAction<span class="hljs-symbol">:</span> <span class="hljs-title">NextAction</span>)
<a id="L1134"></a><span class="ln">1134</span>        <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">=</span>
<a id="L1135"></a><span class="ln">1135</span>      <span class="hljs-keyword">let</span> blocked <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(blocker, nextAction) }
<a id="L1136"></a><span class="ln">1136</span>      <span class="hljs-keyword">let</span> poppedQueue <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> x <span class="hljs-symbol">-&gt;</span> x <span class="hljs-symbol">&lt;&gt;</span> id)
<a id="L1137"></a><span class="ln">1137</span>      <span class="hljs-keyword">let</span> stateAfter <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id blocked state.<span class="hljs-title">Landings</span>; <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> poppedQueue }
<a id="L1138"></a><span class="ln">1138</span>      <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span> advanceQueue stateAfter
<a id="L1139"></a><span class="ln">1139</span>      advanced, <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, blocked.<span class="hljs-title">State</span>) <span class="hljs-symbol">::</span> advEvents, advEffects
<a id="L1140"></a><span class="ln">1140</span>  
<a id="L1141"></a><span class="ln">1141</span>    <span class="hljs-comment">/// Bounded so a persistent `FastForward` infra failure (the branch moved</span>
<a id="L1142"></a><span class="ln">1142</span>    <span class="hljs-comment">/// concurrently under a raw git command, a transient I/O error, a bad ref —</span>
<a id="L1143"></a><span class="ln">1143</span>    <span class="hljs-comment">/// never a real head-move, which is `FastForwardFailed`&#39;s own `HeadMoved`</span>
<a id="L1144"></a><span class="ln">1144</span>    <span class="hljs-comment">/// guard, not this loop) cannot spin the rebase → verify → fast-forward</span>
<a id="L1145"></a><span class="ln">1145</span>    <span class="hljs-comment">/// pipeline forever (roast-2day-cmd &#167;RISK: &quot;FastForwardFailed has no retry</span>
<a id="L1146"></a><span class="ln">1146</span>    <span class="hljs-comment">/// bound&quot;). A named module constant, never an inline literal at the call</span>
<a id="L1147"></a><span class="ln">1147</span>    <span class="hljs-comment">/// site (AGENTS.md / cmd-handoff.md &#167;1.4: no magic numbers anywhere).</span>
<a id="L1148"></a><span class="ln">1148</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> maxFastForwardAttempts <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>
<a id="L1149"></a><span class="ln">1149</span>  
<a id="L1150"></a><span class="ln">1150</span>    <span class="hljs-comment">// ── Retention: settled history does not live forever ────────────────────</span>
<a id="L1151"></a><span class="ln">1151</span>  
<a id="L1152"></a><span class="ln">1152</span>    <span class="hljs-comment">/// The pure decision of what settled history leaves `CohortState` at a given</span>
<a id="L1153"></a><span class="ln">1153</span>    <span class="hljs-comment">/// `now`. Run by every `Tick` (the reaper&#39;s existing periodic command — there</span>
<a id="L1154"></a><span class="ln">1154</span>    <span class="hljs-comment">/// is no per-artifact event to hang a time-based expiry on), and a pure</span>
<a id="L1155"></a><span class="ln">1155</span>    <span class="hljs-comment">/// function of `(state, now)`, so `replay` re-derives every prune from the</span>
<a id="L1156"></a><span class="ln">1156</span>    <span class="hljs-comment">/// recorded `Tick` clocks. It only ever removes SETTLED artifacts — never a</span>
<a id="L1157"></a><span class="ln">1157</span>    <span class="hljs-comment">/// `Held` claim, a `Present` member, the conductor&#39;s seat, or a live landing.</span>
<a id="L1158"></a><span class="ln">1158</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Retention</span> <span class="hljs-symbol">=</span>
<a id="L1159"></a><span class="ln">1159</span>  
<a id="L1160"></a><span class="ln">1160</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> aged (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) <span class="hljs-symbol">=</span> now <span class="hljs-symbol">-</span> since <span class="hljs-symbol">&gt;=</span> settledRetention
<a id="L1161"></a><span class="ln">1161</span>  
<a id="L1162"></a><span class="ln">1162</span>      <span class="hljs-comment">/// Which claim outranks the others on the same scope: a `Held` claim beats</span>
<a id="L1163"></a><span class="ln">1163</span>      <span class="hljs-comment">/// any orphan; among orphans the newest (highest fence) wins. The fence is</span>
<a id="L1164"></a><span class="ln">1164</span>      <span class="hljs-comment">/// bumped on every state change and `ClaimId` breaks any tie, so the choice</span>
<a id="L1165"></a><span class="ln">1165</span>      <span class="hljs-comment">/// is total and deterministic.</span>
<a id="L1166"></a><span class="ln">1166</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rankKey (c<span class="hljs-symbol">:</span> <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L1167"></a><span class="ln">1167</span>        <span class="hljs-keyword">let</span> liveness <span class="hljs-symbol">=</span>
<a id="L1168"></a><span class="ln">1168</span>          <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1169"></a><span class="ln">1169</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L1170"></a><span class="ln">1170</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1171"></a><span class="ln">1171</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L1172"></a><span class="ln">1172</span>        liveness, c.<span class="hljs-title">Fence</span>, c.<span class="hljs-title">Id</span>
<a id="L1173"></a><span class="ln">1173</span>  
<a id="L1174"></a><span class="ln">1174</span>      <span class="hljs-comment">/// Claims to remove, with why. An orphan is dead weight the moment ANOTHER</span>
<a id="L1175"></a><span class="ln">1175</span>      <span class="hljs-comment">/// claim covers the same scope (a live `Held` one, or a newer orphan) — the</span>
<a id="L1176"></a><span class="ln">1176</span>      <span class="hljs-comment">/// conductor has nothing left to reassign — otherwise it lives out the</span>
<a id="L1177"></a><span class="ln">1177</span>      <span class="hljs-comment">/// window. A released claim is history and lives out the window.</span>
<a id="L1178"></a><span class="ln">1178</span>      <span class="hljs-keyword">let</span> claimsToPrune (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (claims<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimId</span>, <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span>) <span class="hljs-symbol">:</span> (<span class="hljs-title">ClaimId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ClaimPruneReason</span>) list <span class="hljs-symbol">=</span>
<a id="L1179"></a><span class="ln">1179</span>        <span class="hljs-keyword">let</span> winners <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimScope</span>, <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1180"></a><span class="ln">1180</span>          claims
<a id="L1181"></a><span class="ln">1181</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.fold
<a id="L1182"></a><span class="ln">1182</span>            (<span class="hljs-keyword">fun</span> acc _ c <span class="hljs-symbol">-&gt;</span>
<a id="L1183"></a><span class="ln">1183</span>              <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1184"></a><span class="ln">1184</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> acc
<a id="L1185"></a><span class="ln">1185</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1186"></a><span class="ln">1186</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1187"></a><span class="ln">1187</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind c.<span class="hljs-title">Scope</span> acc <span class="hljs-keyword">with</span>
<a id="L1188"></a><span class="ln">1188</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> w <span class="hljs-keyword">when</span> rankKey w <span class="hljs-symbol">&gt;=</span> rankKey c <span class="hljs-symbol">-&gt;</span> acc
<a id="L1189"></a><span class="ln">1189</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _
<a id="L1190"></a><span class="ln">1190</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add c.<span class="hljs-title">Scope</span> c acc)
<a id="L1191"></a><span class="ln">1191</span>            <span class="hljs-title">Map</span>.empty
<a id="L1192"></a><span class="ln">1192</span>        [ <span class="hljs-keyword">for</span> <span class="hljs-title">KeyValue</span>(id, c) <span class="hljs-keyword">in</span> claims <span class="hljs-keyword">do</span>
<a id="L1193"></a><span class="ln">1193</span>            <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1194"></a><span class="ln">1194</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1195"></a><span class="ln">1195</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(_, at) <span class="hljs-symbol">-&gt;</span>
<a id="L1196"></a><span class="ln">1196</span>              <span class="hljs-keyword">if</span> aged now at <span class="hljs-keyword">then</span> <span class="hljs-keyword">yield</span> id, <span class="hljs-title">ClaimPruneReason</span>.<span class="hljs-title">ReleasedPastRetention</span> at
<a id="L1197"></a><span class="ln">1197</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span>(_, since) <span class="hljs-symbol">-&gt;</span>
<a id="L1198"></a><span class="ln">1198</span>              <span class="hljs-keyword">let</span> winner <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.find c.<span class="hljs-title">Scope</span> winners
<a id="L1199"></a><span class="ln">1199</span>              <span class="hljs-keyword">if</span> winner.<span class="hljs-title">Id</span> <span class="hljs-symbol">&lt;&gt;</span> id <span class="hljs-keyword">then</span> <span class="hljs-keyword">yield</span> id, <span class="hljs-title">ClaimPruneReason</span>.<span class="hljs-title">SupersededBy</span> winner.<span class="hljs-title">Id</span>
<a id="L1200"></a><span class="ln">1200</span>              <span class="hljs-keyword">elif</span> aged now since <span class="hljs-keyword">then</span> <span class="hljs-keyword">yield</span> id, <span class="hljs-title">ClaimPruneReason</span>.<span class="hljs-title">OrphanedPastRetention</span> since ]
<a id="L1201"></a><span class="ln">1201</span>  
<a id="L1202"></a><span class="ln">1202</span>      <span class="hljs-comment">/// Settled landings to remove. A landing vetoed and awaiting the conductor</span>
<a id="L1203"></a><span class="ln">1203</span>      <span class="hljs-comment">/// is an outstanding DECISION, not history, so it stays until resolved.</span>
<a id="L1204"></a><span class="ln">1204</span>      <span class="hljs-keyword">let</span> landingsToPrune (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (landings<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LandingId</span>, <span class="hljs-title">LandingRequest</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span>) <span class="hljs-symbol">:</span> (<span class="hljs-title">LandingId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">DateTime</span>) list <span class="hljs-symbol">=</span>
<a id="L1205"></a><span class="ln">1205</span>        [ <span class="hljs-keyword">for</span> <span class="hljs-title">KeyValue</span>(id, l) <span class="hljs-keyword">in</span> landings <span class="hljs-keyword">do</span>
<a id="L1206"></a><span class="ln">1206</span>            <span class="hljs-keyword">match</span> l.<span class="hljs-title">Settlement</span> <span class="hljs-keyword">with</span>
<a id="L1207"></a><span class="ln">1207</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">Unsettled</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1208"></a><span class="ln">1208</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">SettledAt</span> at <span class="hljs-symbol">-&gt;</span>
<a id="L1209"></a><span class="ln">1209</span>              <span class="hljs-keyword">match</span> l.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1210"></a><span class="ln">1210</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">VetoedBy</span> _, <span class="hljs-title">NextAction</span>.<span class="hljs-title">AwaitConductor</span>) <span class="hljs-symbol">-&gt;</span> ()
<a id="L1211"></a><span class="ln">1211</span>              <span class="hljs-comment">// default policy: every other settled landing is history.</span>
<a id="L1212"></a><span class="ln">1212</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> aged now at <span class="hljs-keyword">then</span> <span class="hljs-keyword">yield</span> id, at ]
<a id="L1213"></a><span class="ln">1213</span>  
<a id="L1214"></a><span class="ln">1214</span>      <span class="hljs-comment">/// Departed members to purge, judged against the claims/landings that</span>
<a id="L1215"></a><span class="ln">1215</span>      <span class="hljs-comment">/// SURVIVED this sweep: a seat that a remaining claim or landing still</span>
<a id="L1216"></a><span class="ln">1216</span>      <span class="hljs-comment">/// names, or the conductor&#39;s seat (authority resolves through it), stays.</span>
<a id="L1217"></a><span class="ln">1217</span>      <span class="hljs-comment">///</span>
<a id="L1218"></a><span class="ln">1218</span>      <span class="hljs-comment">/// The exemption is now `Bound` ONLY. A departed conductor is NOT exempt:</span>
<a id="L1219"></a><span class="ln">1219</span>      <span class="hljs-comment">/// it held no authority the moment it departed (see `Authority.present`),</span>
<a id="L1220"></a><span class="ln">1220</span>      <span class="hljs-comment">/// so the only thing the exemption used to protect — &quot;authority must still</span>
<a id="L1221"></a><span class="ln">1221</span>      <span class="hljs-comment">/// resolve through this seat&quot; — is already false, and pinning it meant the</span>
<a id="L1222"></a><span class="ln">1222</span>      <span class="hljs-comment">/// seat could never age out of the ledger at all. That is how a conductor</span>
<a id="L1223"></a><span class="ln">1223</span>      <span class="hljs-comment">/// that left on 2026-09-18 was still reported as conductor 13 days later:</span>
<a id="L1224"></a><span class="ln">1224</span>      <span class="hljs-comment">/// `Vacant` resolves no authority either, so a vacated seat is purged on</span>
<a id="L1225"></a><span class="ln">1225</span>      <span class="hljs-comment">/// exactly the same terms as any other departed member.</span>
<a id="L1226"></a><span class="ln">1226</span>      <span class="hljs-keyword">let</span> membersToPurge (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> (&#39;m <span class="hljs-symbol">*</span> <span class="hljs-title">DateTime</span>) list <span class="hljs-symbol">=</span>
<a id="L1227"></a><span class="ln">1227</span>        <span class="hljs-keyword">let</span> mentioned <span class="hljs-symbol">=</span>
<a id="L1228"></a><span class="ln">1228</span>          <span class="hljs-title">Set</span>.union
<a id="L1229"></a><span class="ln">1229</span>            (state.<span class="hljs-title">Claims</span>
<a id="L1230"></a><span class="ln">1230</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toSeq
<a id="L1231"></a><span class="ln">1231</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span>
<a id="L1232"></a><span class="ln">1232</span>               <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1233"></a><span class="ln">1233</span>               <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> h <span class="hljs-symbol">-&gt;</span> h
<a id="L1234"></a><span class="ln">1234</span>               <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span>(h, _) <span class="hljs-symbol">-&gt;</span> h
<a id="L1235"></a><span class="ln">1235</span>               <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(by, _) <span class="hljs-symbol">-&gt;</span> by)
<a id="L1236"></a><span class="ln">1236</span>             <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq)
<a id="L1237"></a><span class="ln">1237</span>            (state.<span class="hljs-title">Landings</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toSeq <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> (_, l) <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Requester</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq)
<a id="L1238"></a><span class="ln">1238</span>        [ <span class="hljs-keyword">for</span> <span class="hljs-title">KeyValue</span>(m, r) <span class="hljs-keyword">in</span> state.<span class="hljs-title">Members</span> <span class="hljs-keyword">do</span>
<a id="L1239"></a><span class="ln">1239</span>            <span class="hljs-keyword">match</span> r.<span class="hljs-title">Presence</span> <span class="hljs-keyword">with</span>
<a id="L1240"></a><span class="ln">1240</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1241"></a><span class="ln">1241</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> since <span class="hljs-symbol">-&gt;</span>
<a id="L1242"></a><span class="ln">1242</span>              <span class="hljs-keyword">let</span> pinnedByAuthority <span class="hljs-symbol">=</span>
<a id="L1243"></a><span class="ln">1243</span>                <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L1244"></a><span class="ln">1244</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> c <span class="hljs-keyword">when</span> c <span class="hljs-symbol">=</span> m <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L1245"></a><span class="ln">1245</span>                <span class="hljs-comment">// default policy: `NeverBound` pins nobody (no seat exists to</span>
<a id="L1246"></a><span class="ln">1246</span>                <span class="hljs-comment">// resolve through) and `Vacant` pins nobody — the former holder</span>
<a id="L1247"></a><span class="ln">1247</span>                <span class="hljs-comment">// is, by this DU&#39;s own invariant, already departed.</span>
<a id="L1248"></a><span class="ln">1248</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L1249"></a><span class="ln">1249</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _
<a id="L1250"></a><span class="ln">1250</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1251"></a><span class="ln">1251</span>              <span class="hljs-keyword">if</span> aged now since <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> pinnedByAuthority <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Set</span>.contains m mentioned) <span class="hljs-keyword">then</span>
<a id="L1252"></a><span class="ln">1252</span>                <span class="hljs-keyword">yield</span> m, since ]
<a id="L1253"></a><span class="ln">1253</span>  
<a id="L1254"></a><span class="ln">1254</span>      <span class="hljs-keyword">let</span> sweep (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">=</span>
<a id="L1255"></a><span class="ln">1255</span>        <span class="hljs-keyword">let</span> claimPrunes <span class="hljs-symbol">=</span> claimsToPrune now state.<span class="hljs-title">Claims</span>
<a id="L1256"></a><span class="ln">1256</span>        <span class="hljs-keyword">let</span> landingPrunes <span class="hljs-symbol">=</span> landingsToPrune now state.<span class="hljs-title">Landings</span>
<a id="L1257"></a><span class="ln">1257</span>        <span class="hljs-keyword">let</span> survivors <span class="hljs-symbol">=</span>
<a id="L1258"></a><span class="ln">1258</span>          { state <span class="hljs-keyword">with</span>
<a id="L1259"></a><span class="ln">1259</span>              <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> claimPrunes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> m (id, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.remove id m) state.<span class="hljs-title">Claims</span>
<a id="L1260"></a><span class="ln">1260</span>              <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> landingPrunes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> m (id, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.remove id m) state.<span class="hljs-title">Landings</span> }
<a id="L1261"></a><span class="ln">1261</span>        <span class="hljs-keyword">let</span> memberPurges <span class="hljs-symbol">=</span> membersToPurge now survivors
<a id="L1262"></a><span class="ln">1262</span>        <span class="hljs-keyword">let</span> swept <span class="hljs-symbol">=</span>
<a id="L1263"></a><span class="ln">1263</span>          { survivors <span class="hljs-keyword">with</span> <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> memberPurges <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> m (who, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.remove who m) survivors.<span class="hljs-title">Members</span> }
<a id="L1264"></a><span class="ln">1264</span>        swept,
<a id="L1265"></a><span class="ln">1265</span>        [ <span class="hljs-keyword">for</span> id, reason <span class="hljs-keyword">in</span> claimPrunes <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimPruned</span>(id, reason)
<a id="L1266"></a><span class="ln">1266</span>          <span class="hljs-keyword">for</span> id, at <span class="hljs-keyword">in</span> landingPrunes <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingPruned</span>(id, at)
<a id="L1267"></a><span class="ln">1267</span>          <span class="hljs-keyword">for</span> who, since <span class="hljs-keyword">in</span> memberPurges <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">MemberPurged</span>(who, since) ]
<a id="L1268"></a><span class="ln">1268</span>  
<a id="L1269"></a><span class="ln">1269</span>      <span class="hljs-comment">/// TWIN — the pre-fix behavior, frozen as a regression witness: `Tick`</span>
<a id="L1270"></a><span class="ln">1270</span>      <span class="hljs-comment">/// only departed silent members and never removed anything. NOT wired</span>
<a id="L1271"></a><span class="ln">1271</span>      <span class="hljs-comment">/// into any product path; `CohortRetentionTests` proves the bounded</span>
<a id="L1272"></a><span class="ln">1272</span>      <span class="hljs-comment">/// invariant FAILS under it on the live scene (43 orphans, departed</span>
<a id="L1273"></a><span class="ln">1273</span>      <span class="hljs-comment">/// members, blocked landings, hours old).</span>
<a id="L1274"></a><span class="ln">1274</span>      <span class="hljs-keyword">let</span> neverPrunesTwin (_now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">=</span>
<a id="L1275"></a><span class="ln">1275</span>        state, []
<a id="L1276"></a><span class="ln">1276</span>  
<a id="L1277"></a><span class="ln">1277</span>    <span class="hljs-comment">/// Keep `LandingRequest.Settlement` in lock-step with `LandingState` — the</span>
<a id="L1278"></a><span class="ln">1278</span>    <span class="hljs-comment">/// single place it is written, applied to every command&#39;s result.</span>
<a id="L1279"></a><span class="ln">1279</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stampSettlement (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1280"></a><span class="ln">1280</span>      <span class="hljs-keyword">let</span> restamp (l<span class="hljs-symbol">:</span> <span class="hljs-title">LandingRequest</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LandingRequest</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1281"></a><span class="ln">1281</span>        <span class="hljs-keyword">match</span> l.<span class="hljs-title">State</span>, l.<span class="hljs-title">Settlement</span> <span class="hljs-keyword">with</span>
<a id="L1282"></a><span class="ln">1282</span>        <span class="hljs-symbol">|</span> (<span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span>), <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">Unsettled</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1283"></a><span class="ln">1283</span>          { l <span class="hljs-keyword">with</span> <span class="hljs-title">Settlement</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">SettledAt</span> now }
<a id="L1284"></a><span class="ln">1284</span>        <span class="hljs-symbol">|</span> (<span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _), <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">SettledAt</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1285"></a><span class="ln">1285</span>          { l <span class="hljs-keyword">with</span> <span class="hljs-title">Settlement</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">Unsettled</span> }
<a id="L1286"></a><span class="ln">1286</span>        <span class="hljs-symbol">|</span> (<span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span>), <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">SettledAt</span> _
<a id="L1287"></a><span class="ln">1287</span>        <span class="hljs-symbol">|</span> (<span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span> <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _), <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">Unsettled</span> <span class="hljs-symbol">-&gt;</span> l
<a id="L1288"></a><span class="ln">1288</span>      { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Landings</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.map (<span class="hljs-keyword">fun</span> _ l <span class="hljs-symbol">-&gt;</span> restamp l) }
<a id="L1289"></a><span class="ln">1289</span>  
<a id="L1290"></a><span class="ln">1290</span>    <span class="hljs-comment">// ── decide (&#167;7.1) ───────────────────────────────────────────────────────</span>
<a id="L1291"></a><span class="ln">1291</span>  
<a id="L1292"></a><span class="ln">1292</span>    <span class="hljs-comment">/// The one pure decision function. No IO, no `DateTime.UtcNow`, no</span>
<a id="L1293"></a><span class="ln">1293</span>    <span class="hljs-comment">/// `Guid.NewGuid()`. `CohortOwner` (a future item&#39;s shell actor) is the only</span>
<a id="L1294"></a><span class="ln">1294</span>    <span class="hljs-comment">/// thing that calls this in production; every property in this file calls it</span>
<a id="L1295"></a><span class="ln">1295</span>    <span class="hljs-comment">/// directly.</span>
<a id="L1296"></a><span class="ln">1296</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> decideRaw (clock<span class="hljs-symbol">:</span> <span class="hljs-title">Clock</span>) (entropy<span class="hljs-symbol">:</span> <span class="hljs-title">Entropy</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (command<span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>)
<a id="L1297"></a><span class="ln">1297</span>        <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1298"></a><span class="ln">1298</span>      <span class="hljs-comment">// ── THE scope gate, ONCE, for every command ──────────────────────────</span>
<a id="L1299"></a><span class="ln">1299</span>      <span class="hljs-comment">//</span>
<a id="L1300"></a><span class="ln">1300</span>      <span class="hljs-comment">// Every arm below destructures its own scope field and every one of those</span>
<a id="L1301"></a><span class="ln">1301</span>      <span class="hljs-comment">// arms is reached only through here, so this is the single place a command</span>
<a id="L1302"></a><span class="ln">1302</span>      <span class="hljs-comment">// addressed to a different cohort can be refused. It is deliberately the</span>
<a id="L1303"></a><span class="ln">1303</span>      <span class="hljs-comment">// FIRST thing `decideRaw` does: a cross-scope command must not get as far</span>
<a id="L1304"></a><span class="ln">1304</span>      <span class="hljs-comment">// as binding a conductor seat or orphaning a claim before it is refused.</span>
<a id="L1305"></a><span class="ln">1305</span>      <span class="hljs-comment">//</span>
<a id="L1306"></a><span class="ln">1306</span>      <span class="hljs-comment">// `Scope.equal` compares canonical labels, not cases, so two spellings of</span>
<a id="L1307"></a><span class="ln">1307</span>      <span class="hljs-comment">// one repository (`/repo`, `/repo/`, `/repo/sub/..`) are the same cohort.</span>
<a id="L1308"></a><span class="ln">1308</span>      <span class="hljs-keyword">let</span> checkScope (requested<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1309"></a><span class="ln">1309</span>        <span class="hljs-keyword">if</span> <span class="hljs-title">Scope</span>.equal requested state.<span class="hljs-title">Scope</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Ok</span> ()
<a id="L1310"></a><span class="ln">1310</span>        <span class="hljs-keyword">else</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">WrongCohortScope</span>(requested, state.<span class="hljs-title">Scope</span>))
<a id="L1311"></a><span class="ln">1311</span>  
<a id="L1312"></a><span class="ln">1312</span>      <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L1313"></a><span class="ln">1313</span>  
<a id="L1314"></a><span class="ln">1314</span>      <span class="hljs-comment">// The one command that is EXEMPT from the gate above: it is what ADOPTS the</span>
<a id="L1315"></a><span class="ln">1315</span>      <span class="hljs-comment">// scope. Re-opening at the same scope is an idempotent no-op (no event, no</span>
<a id="L1316"></a><span class="ln">1316</span>      <span class="hljs-comment">// state change) so a reconnecting caller may re-send it; at a different one</span>
<a id="L1317"></a><span class="ln">1317</span>      <span class="hljs-comment">// it is refused, which is the whole point — the caller addressed a cohort</span>
<a id="L1318"></a><span class="ln">1318</span>      <span class="hljs-comment">// that is not this one.</span>
<a id="L1319"></a><span class="ln">1319</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">OpenCohort</span> requested <span class="hljs-symbol">-&gt;</span>
<a id="L1320"></a><span class="ln">1320</span>        <span class="hljs-keyword">if</span> <span class="hljs-title">Scope</span>.equal requested state.<span class="hljs-title">Scope</span> <span class="hljs-keyword">then</span>
<a id="L1321"></a><span class="ln">1321</span>          <span class="hljs-title">Ok</span>(state, [], [])
<a id="L1322"></a><span class="ln">1322</span>        <span class="hljs-keyword">else</span>
<a id="L1323"></a><span class="ln">1323</span>          <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">WrongCohortScope</span>(requested, state.<span class="hljs-title">Scope</span>))
<a id="L1324"></a><span class="ln">1324</span>  
<a id="L1325"></a><span class="ln">1325</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Join</span>(who, role, session, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1326"></a><span class="ln">1326</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1327"></a><span class="ln">1327</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1328"></a><span class="ln">1328</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1329"></a><span class="ln">1329</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind who state.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L1330"></a><span class="ln">1330</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> } <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">DuplicateJoin</span> who)
<a id="L1331"></a><span class="ln">1331</span>        <span class="hljs-comment">// a Departed member may rejoin exactly like a brand-new member — both</span>
<a id="L1332"></a><span class="ln">1332</span>        <span class="hljs-comment">// fall through to the same binding below.</span>
<a id="L1333"></a><span class="ln">1333</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ }
<a id="L1334"></a><span class="ln">1334</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1335"></a><span class="ln">1335</span>          <span class="hljs-keyword">let</span> record <span class="hljs-symbol">=</span> { <span class="hljs-title">Role</span> <span class="hljs-symbol">=</span> role; <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span>; <span class="hljs-title">LastRenewal</span> <span class="hljs-symbol">=</span> clock; <span class="hljs-title">Session</span> <span class="hljs-symbol">=</span> session }
<a id="L1336"></a><span class="ln">1336</span>          <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add who record state.<span class="hljs-title">Members</span> }
<a id="L1337"></a><span class="ln">1337</span>          <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L1338"></a><span class="ln">1338</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1339"></a><span class="ln">1339</span>            <span class="hljs-comment">// v1 create_cohort semantics (&#167;4.2): the first member to join a</span>
<a id="L1340"></a><span class="ln">1340</span>            <span class="hljs-comment">// cohort whose seat has NEVER been held becomes the conductor. There</span>
<a id="L1341"></a><span class="ln">1341</span>            <span class="hljs-comment">// is no separate CreateCohort command in v1 — this IS that binding,</span>
<a id="L1342"></a><span class="ln">1342</span>            <span class="hljs-comment">// and `who` is Present by the line above, which is the `Bound`</span>
<a id="L1343"></a><span class="ln">1343</span>            <span class="hljs-comment">// invariant.</span>
<a id="L1344"></a><span class="ln">1344</span>            <span class="hljs-comment">//</span>
<a id="L1345"></a><span class="ln">1345</span>            <span class="hljs-comment">// BEFORE SCOPE this was once per DAEMON, which is how one agent in</span>
<a id="L1346"></a><span class="ln">1346</span>            <span class="hljs-comment">// Nehemiah and one in SageFs shared a conductor seat. It is now once</span>
<a id="L1347"></a><span class="ln">1347</span>            <span class="hljs-comment">// per COHORT: each repository&#39;s cohort has its own `NeverBound`, so</span>
<a id="L1348"></a><span class="ln">1348</span>            <span class="hljs-comment">// each repository elects its own conductor on its own first join.</span>
<a id="L1349"></a><span class="ln">1349</span>            <span class="hljs-keyword">let</span> bound <span class="hljs-symbol">=</span> { newState <span class="hljs-keyword">with</span> <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> who }
<a id="L1350"></a><span class="ln">1350</span>            <span class="hljs-title">Ok</span>(bound, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">MemberJoined</span>(who, role, session); <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ConductorBound</span> who ], [])
<a id="L1351"></a><span class="ln">1351</span>          <span class="hljs-comment">// default policy: the seat is already filled, or it is VACANT. A vacant</span>
<a id="L1352"></a><span class="ln">1352</span>          <span class="hljs-comment">// seat is NOT refilled by the next joiner — a person appoints a</span>
<a id="L1353"></a><span class="ln">1353</span>          <span class="hljs-comment">// conductor, not a queue of arrivals. (So the former conductor may</span>
<a id="L1354"></a><span class="ln">1354</span>          <span class="hljs-comment">// rejoin freely; they come back as an ordinary Member.)</span>
<a id="L1355"></a><span class="ln">1355</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _
<a id="L1356"></a><span class="ln">1356</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1357"></a><span class="ln">1357</span>            <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">MemberJoined</span>(who, role, session) ], [])
<a id="L1358"></a><span class="ln">1358</span>  
<a id="L1359"></a><span class="ln">1359</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Depart</span>(who, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1360"></a><span class="ln">1360</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1361"></a><span class="ln">1361</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1362"></a><span class="ln">1362</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1363"></a><span class="ln">1363</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent state who) <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(notPresent state who)
<a id="L1364"></a><span class="ln">1364</span>        <span class="hljs-keyword">else</span>
<a id="L1365"></a><span class="ln">1365</span>          <span class="hljs-keyword">let</span> held <span class="hljs-symbol">=</span> state.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (cid, c) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> c.<span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> who <span class="hljs-keyword">then</span> <span class="hljs-title">Some</span> cid <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>)
<a id="L1366"></a><span class="ln">1366</span>          <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span>, held <span class="hljs-keyword">with</span>
<a id="L1367"></a><span class="ln">1367</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> c, _ <span class="hljs-symbol">::</span> _ <span class="hljs-keyword">when</span> c <span class="hljs-symbol">=</span> who <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ConductorHoldsClaims</span>(who, held))
<a id="L1368"></a><span class="ln">1368</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _, _
<a id="L1369"></a><span class="ln">1369</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>, _
<a id="L1370"></a><span class="ln">1370</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(departMember <span class="hljs-title">VacancyReason</span>.<span class="hljs-title">ConductorLeft</span> who clock state <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> (s, evs) <span class="hljs-symbol">-&gt;</span> s, evs, [])
<a id="L1371"></a><span class="ln">1371</span>  
<a id="L1372"></a><span class="ln">1372</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RenewLease</span>(who, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1373"></a><span class="ln">1373</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1374"></a><span class="ln">1374</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1375"></a><span class="ln">1375</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1376"></a><span class="ln">1376</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind who state.<span class="hljs-title">Members</span> <span class="hljs-keyword">with</span>
<a id="L1377"></a><span class="ln">1377</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ({ <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> } <span class="hljs-keyword">as</span> record) <span class="hljs-symbol">-&gt;</span>
<a id="L1378"></a><span class="ln">1378</span>          <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add who { record <span class="hljs-keyword">with</span> <span class="hljs-title">LastRenewal</span> <span class="hljs-symbol">=</span> clock } state.<span class="hljs-title">Members</span> }
<a id="L1379"></a><span class="ln">1379</span>          <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LeaseRenewed</span> who ], [])
<a id="L1380"></a><span class="ln">1380</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ }
<a id="L1381"></a><span class="ln">1381</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(notPresent state who)
<a id="L1382"></a><span class="ln">1382</span>  
<a id="L1383"></a><span class="ln">1383</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">Tick</span> scope <span class="hljs-symbol">-&gt;</span>
<a id="L1384"></a><span class="ln">1384</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1385"></a><span class="ln">1385</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1386"></a><span class="ln">1386</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1387"></a><span class="ln">1387</span>        <span class="hljs-keyword">let</span> expired <span class="hljs-symbol">=</span>
<a id="L1388"></a><span class="ln">1388</span>          state.<span class="hljs-title">Members</span>
<a id="L1389"></a><span class="ln">1389</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1390"></a><span class="ln">1390</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, r) <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Presence</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">&amp;&amp;</span> (clock <span class="hljs-symbol">-</span> r.<span class="hljs-title">LastRenewal</span>) <span class="hljs-symbol">&gt;=</span> leaseWindow)
<a id="L1391"></a><span class="ln">1391</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map fst
<a id="L1392"></a><span class="ln">1392</span>        <span class="hljs-comment">/// Silence, not a renewal: this reaper is the `LeaseLapsed` path, so when the</span>
<a id="L1393"></a><span class="ln">1393</span>        <span class="hljs-comment">/// silent member happens to be the conductor its seat goes `Vacant` rather</span>
<a id="L1394"></a><span class="ln">1394</span>        <span class="hljs-comment">/// than being carried by a connection that is, by definition, not talking</span>
<a id="L1395"></a><span class="ln">1395</span>        <span class="hljs-comment">/// to us any more.</span>
<a id="L1396"></a><span class="ln">1396</span>        <span class="hljs-keyword">let</span> departedState, departEvents <span class="hljs-symbol">=</span>
<a id="L1397"></a><span class="ln">1397</span>          expired
<a id="L1398"></a><span class="ln">1398</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L1399"></a><span class="ln">1399</span>            (<span class="hljs-keyword">fun</span> (st, evs) who <span class="hljs-symbol">-&gt;</span>
<a id="L1400"></a><span class="ln">1400</span>              <span class="hljs-keyword">let</span> st2, whoEvents <span class="hljs-symbol">=</span> departMember <span class="hljs-title">VacancyReason</span>.<span class="hljs-title">LeaseLapsed</span> who clock st
<a id="L1401"></a><span class="ln">1401</span>              st2, evs <span class="hljs-symbol">@</span> whoEvents)
<a id="L1402"></a><span class="ln">1402</span>            (state, [])
<a id="L1403"></a><span class="ln">1403</span>        <span class="hljs-comment">// Settled history is swept on the SAME tick (Retention): a departure</span>
<a id="L1404"></a><span class="ln">1404</span>        <span class="hljs-comment">// above stamps `since = clock`, so nothing departed here is pruned here.</span>
<a id="L1405"></a><span class="ln">1405</span>        <span class="hljs-keyword">let</span> sweptState, pruneEvents <span class="hljs-symbol">=</span> <span class="hljs-title">Retention</span>.sweep clock departedState
<a id="L1406"></a><span class="ln">1406</span>        <span class="hljs-title">Ok</span>(sweptState, departEvents <span class="hljs-symbol">@</span> pruneEvents, [])
<a id="L1407"></a><span class="ln">1407</span>  
<a id="L1408"></a><span class="ln">1408</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AcquireClaim</span>(who, scope, purposeRaw, cohort) <span class="hljs-symbol">-&gt;</span>
<a id="L1409"></a><span class="ln">1409</span>        <span class="hljs-keyword">match</span> checkScope cohort <span class="hljs-keyword">with</span>
<a id="L1410"></a><span class="ln">1410</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1411"></a><span class="ln">1411</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1412"></a><span class="ln">1412</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent state who) <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(notPresent state who)
<a id="L1413"></a><span class="ln">1413</span>        <span class="hljs-keyword">else</span>
<a id="L1414"></a><span class="ln">1414</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Purpose</span>.tryCreate purposeRaw <span class="hljs-keyword">with</span>
<a id="L1415"></a><span class="ln">1415</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">InvalidPurpose</span> e)
<a id="L1416"></a><span class="ln">1416</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> purpose <span class="hljs-symbol">-&gt;</span>
<a id="L1417"></a><span class="ln">1417</span>            <span class="hljs-keyword">let</span> overlapping <span class="hljs-symbol">=</span>
<a id="L1418"></a><span class="ln">1418</span>              state.<span class="hljs-title">Claims</span>
<a id="L1419"></a><span class="ln">1419</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1420"></a><span class="ln">1420</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span>
<a id="L1421"></a><span class="ln">1421</span>                <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1422"></a><span class="ln">1422</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-keyword">when</span> <span class="hljs-title">ClaimScope</span>.overlaps c.<span class="hljs-title">Scope</span> scope <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(c, holder)
<a id="L1423"></a><span class="ln">1423</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1424"></a><span class="ln">1424</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1425"></a><span class="ln">1425</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1426"></a><span class="ln">1426</span>            <span class="hljs-comment">// Another member&#39;s claim refuses first. The caller&#39;s own claim over the same scope is that claim asked for again</span>
<a id="L1427"></a><span class="ln">1427</span>            <span class="hljs-comment">// (a retry, or a sub-agent on its orchestrator&#39;s connection): the lease renews, the claim keeps id and fence.</span>
<a id="L1428"></a><span class="ln">1428</span>            <span class="hljs-keyword">match</span> overlapping <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (_, holder) <span class="hljs-symbol">-&gt;</span> holder <span class="hljs-symbol">&lt;&gt;</span> who), overlapping <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (c, _) <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> scope) <span class="hljs-keyword">with</span>
<a id="L1429"></a><span class="ln">1429</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(_, holder), _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ClaimConflict</span>(scope, holder))
<a id="L1430"></a><span class="ln">1430</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1431"></a><span class="ln">1431</span>              <span class="hljs-title">Ok</span>({ state <span class="hljs-keyword">with</span> <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add who { state.<span class="hljs-title">Members</span>.[who] <span class="hljs-keyword">with</span> <span class="hljs-title">LastRenewal</span> <span class="hljs-symbol">=</span> clock } state.<span class="hljs-title">Members</span> }, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LeaseRenewed</span> who ], [])
<a id="L1432"></a><span class="ln">1432</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1433"></a><span class="ln">1433</span>            <span class="hljs-keyword">match</span> overlapping <span class="hljs-keyword">with</span>
<a id="L1434"></a><span class="ln">1434</span>            <span class="hljs-symbol">|</span> (_, holder) <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ClaimConflict</span>(scope, holder))
<a id="L1435"></a><span class="ln">1435</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L1436"></a><span class="ln">1436</span>              <span class="hljs-keyword">let</span> claimId <span class="hljs-symbol">=</span> <span class="hljs-title">Ids</span>.mintClaimId entropy
<a id="L1437"></a><span class="ln">1437</span>              <span class="hljs-keyword">if</span> <span class="hljs-title">Map</span>.containsKey claimId state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">then</span>
<a id="L1438"></a><span class="ln">1438</span>                <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">DuplicateClaimId</span> claimId)
<a id="L1439"></a><span class="ln">1439</span>              <span class="hljs-keyword">else</span>
<a id="L1440"></a><span class="ln">1440</span>                <span class="hljs-keyword">let</span> fence <span class="hljs-symbol">=</span> state.<span class="hljs-title">NextFence</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L1441"></a><span class="ln">1441</span>                <span class="hljs-keyword">let</span> claim <span class="hljs-symbol">=</span> { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> claimId; <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> scope; <span class="hljs-title">Purpose</span> <span class="hljs-symbol">=</span> purpose; <span class="hljs-title">Since</span> <span class="hljs-symbol">=</span> clock; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> who }
<a id="L1442"></a><span class="ln">1442</span>                <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add claimId claim state.<span class="hljs-title">Claims</span> }
<a id="L1443"></a><span class="ln">1443</span>                <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimAcquired</span>(claimId, scope, who, fence) ], [])
<a id="L1444"></a><span class="ln">1444</span>  
<a id="L1445"></a><span class="ln">1445</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReleaseClaim</span>(who, claimId, presentedFence, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1446"></a><span class="ln">1446</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1447"></a><span class="ln">1447</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1448"></a><span class="ln">1448</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1449"></a><span class="ln">1449</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind claimId state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L1450"></a><span class="ln">1450</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownClaim</span> claimId)
<a id="L1451"></a><span class="ln">1451</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> claim <span class="hljs-keyword">when</span> presentedFence <span class="hljs-symbol">&lt;&gt;</span> claim.<span class="hljs-title">Fence</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1452"></a><span class="ln">1452</span>          <span class="hljs-comment">// Property 4: a stale fence is refused whatever else the command carries —</span>
<a id="L1453"></a><span class="ln">1453</span>          <span class="hljs-comment">// checked before the holder-identity check, not after.</span>
<a id="L1454"></a><span class="ln">1454</span>          <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">StaleClaimFence</span>(claimId, presentedFence, claim.<span class="hljs-title">Fence</span>))
<a id="L1455"></a><span class="ln">1455</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> claim <span class="hljs-symbol">-&gt;</span>
<a id="L1456"></a><span class="ln">1456</span>          <span class="hljs-keyword">match</span> claim.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1457"></a><span class="ln">1457</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-keyword">when</span> holder <span class="hljs-symbol">=</span> who <span class="hljs-symbol">-&gt;</span>
<a id="L1458"></a><span class="ln">1458</span>            <span class="hljs-keyword">let</span> fence <span class="hljs-symbol">=</span> state.<span class="hljs-title">NextFence</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L1459"></a><span class="ln">1459</span>            <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span> { claim <span class="hljs-keyword">with</span> <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(who, clock) }
<a id="L1460"></a><span class="ln">1460</span>            <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add claimId updated state.<span class="hljs-title">Claims</span> }
<a id="L1461"></a><span class="ln">1461</span>            <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimReleased</span>(claimId, who, fence) ], [])
<a id="L1462"></a><span class="ln">1462</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1463"></a><span class="ln">1463</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1464"></a><span class="ln">1464</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">NotClaimHolder</span>(claimId, who))
<a id="L1465"></a><span class="ln">1465</span>  
<a id="L1466"></a><span class="ln">1466</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReassignClaim</span>(by, claimId, toMember, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1467"></a><span class="ln">1467</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1468"></a><span class="ln">1468</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1469"></a><span class="ln">1469</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1470"></a><span class="ln">1470</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Authority</span>.present by state <span class="hljs-keyword">with</span>
<a id="L1471"></a><span class="ln">1471</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1472"></a><span class="ln">1472</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind claimId state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L1473"></a><span class="ln">1473</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownClaim</span> claimId)
<a id="L1474"></a><span class="ln">1474</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> claim <span class="hljs-symbol">-&gt;</span>
<a id="L1475"></a><span class="ln">1475</span>            <span class="hljs-keyword">match</span> claim.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1476"></a><span class="ln">1476</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1477"></a><span class="ln">1477</span>              <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent state toMember) <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(notPresent state toMember)
<a id="L1478"></a><span class="ln">1478</span>              <span class="hljs-keyword">else</span>
<a id="L1479"></a><span class="ln">1479</span>                <span class="hljs-comment">// Property 1: reactivating an Orphaned claim must not create a</span>
<a id="L1480"></a><span class="ln">1480</span>                <span class="hljs-comment">// second simultaneously-Held claim over an overlapping scope —</span>
<a id="L1481"></a><span class="ln">1481</span>                <span class="hljs-comment">// the same exclusivity AcquireClaim enforces on a fresh claim.</span>
<a id="L1482"></a><span class="ln">1482</span>                <span class="hljs-keyword">let</span> conflict <span class="hljs-symbol">=</span>
<a id="L1483"></a><span class="ln">1483</span>                  state.<span class="hljs-title">Claims</span>
<a id="L1484"></a><span class="ln">1484</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1485"></a><span class="ln">1485</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick (<span class="hljs-keyword">fun</span> (otherId, c) <span class="hljs-symbol">-&gt;</span>
<a id="L1486"></a><span class="ln">1486</span>                    <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1487"></a><span class="ln">1487</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-keyword">when</span> otherId <span class="hljs-symbol">&lt;&gt;</span> claimId <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">ClaimScope</span>.overlaps c.<span class="hljs-title">Scope</span> claim.<span class="hljs-title">Scope</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> holder
<a id="L1488"></a><span class="ln">1488</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1489"></a><span class="ln">1489</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1490"></a><span class="ln">1490</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1491"></a><span class="ln">1491</span>                <span class="hljs-keyword">match</span> conflict <span class="hljs-keyword">with</span>
<a id="L1492"></a><span class="ln">1492</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> holder <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ClaimConflict</span>(claim.<span class="hljs-title">Scope</span>, holder))
<a id="L1493"></a><span class="ln">1493</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1494"></a><span class="ln">1494</span>                  <span class="hljs-keyword">let</span> fence <span class="hljs-symbol">=</span> state.<span class="hljs-title">NextFence</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L1495"></a><span class="ln">1495</span>                  <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span> { claim <span class="hljs-keyword">with</span> <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> toMember }
<a id="L1496"></a><span class="ln">1496</span>                  <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add claimId updated state.<span class="hljs-title">Claims</span> }
<a id="L1497"></a><span class="ln">1497</span>                  <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimReassigned</span>(claimId, toMember, fence) ], [])
<a id="L1498"></a><span class="ln">1498</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1499"></a><span class="ln">1499</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ClaimNotOrphaned</span> claimId)
<a id="L1500"></a><span class="ln">1500</span>        <span class="hljs-comment">// default policy: only a bound Conductor may reassign a claim — every</span>
<a id="L1501"></a><span class="ln">1501</span>        <span class="hljs-comment">// other Authority (Member, Anonymous) is refused, and a call facing an</span>
<a id="L1502"></a><span class="ln">1502</span>        <span class="hljs-comment">// EMPTY seat is refused as `ConductorVacant` instead (`refuseConductorOnly`).</span>
<a id="L1503"></a><span class="ln">1503</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(refuseConductorOnly clock by state)
<a id="L1504"></a><span class="ln">1504</span>  
<a id="L1505"></a><span class="ln">1505</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ClearClaim</span>(by, claimId, presentedFence, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1506"></a><span class="ln">1506</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1507"></a><span class="ln">1507</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1508"></a><span class="ln">1508</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1509"></a><span class="ln">1509</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Authority</span>.present by state <span class="hljs-keyword">with</span>
<a id="L1510"></a><span class="ln">1510</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1511"></a><span class="ln">1511</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind claimId state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L1512"></a><span class="ln">1512</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownClaim</span> claimId)
<a id="L1513"></a><span class="ln">1513</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> claim <span class="hljs-keyword">when</span> presentedFence <span class="hljs-symbol">&lt;&gt;</span> claim.<span class="hljs-title">Fence</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1514"></a><span class="ln">1514</span>            <span class="hljs-comment">// The same compare-and-swap `ReleaseClaim` has: a conductor clears the claim it looked at, at the fence it saw.</span>
<a id="L1515"></a><span class="ln">1515</span>            <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">StaleClaimFence</span>(claimId, presentedFence, claim.<span class="hljs-title">Fence</span>))
<a id="L1516"></a><span class="ln">1516</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> claim <span class="hljs-symbol">-&gt;</span>
<a id="L1517"></a><span class="ln">1517</span>            <span class="hljs-keyword">let</span> release (former<span class="hljs-symbol">:</span> &#39;m) (silentFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">=</span>
<a id="L1518"></a><span class="ln">1518</span>              <span class="hljs-keyword">let</span> fence <span class="hljs-symbol">=</span> state.<span class="hljs-title">NextFence</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L1519"></a><span class="ln">1519</span>              <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span> { claim <span class="hljs-keyword">with</span> <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(by, clock) }
<a id="L1520"></a><span class="ln">1520</span>              <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> fence; <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add claimId updated state.<span class="hljs-title">Claims</span> }
<a id="L1521"></a><span class="ln">1521</span>              <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimCleared</span>(claimId, former, silentFor, by, fence) ], [])
<a id="L1522"></a><span class="ln">1522</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">ClaimStanding</span>.ofClaim state clock claim <span class="hljs-keyword">with</span>
<a id="L1523"></a><span class="ln">1523</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">SilentHolder</span>(holder, silentFor) <span class="hljs-symbol">-&gt;</span> release holder silentFor
<a id="L1524"></a><span class="ln">1524</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">NoHolder</span>(former, silentFor) <span class="hljs-symbol">-&gt;</span> release former silentFor
<a id="L1525"></a><span class="ln">1525</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">ActiveHolder</span>(holder, silentFor) <span class="hljs-symbol">-&gt;</span>
<a id="L1526"></a><span class="ln">1526</span>              <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ClearRefused</span>(claimId, <span class="hljs-title">ClearRefusal</span>.<span class="hljs-title">HolderActive</span>(holder, silentFor, <span class="hljs-title">Timeouts</span>.cohortHolderSilentAfter)))
<a id="L1527"></a><span class="ln">1527</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimStanding</span>.<span class="hljs-title">Released</span>(releasedBy, at) <span class="hljs-symbol">-&gt;</span>
<a id="L1528"></a><span class="ln">1528</span>              <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ClearRefused</span>(claimId, <span class="hljs-title">ClearRefusal</span>.<span class="hljs-title">AlreadyReleased</span>(releasedBy, at)))
<a id="L1529"></a><span class="ln">1529</span>        <span class="hljs-comment">// Only a bound Conductor may clear a claim: every other Authority is refused, and an empty seat is `ConductorVacant`.</span>
<a id="L1530"></a><span class="ln">1530</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span> _
<a id="L1531"></a><span class="ln">1531</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(refuseConductorOnly clock by state)
<a id="L1532"></a><span class="ln">1532</span>  
<a id="L1533"></a><span class="ln">1533</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">DelegateConductor</span>(by, toMember, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1534"></a><span class="ln">1534</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1535"></a><span class="ln">1535</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1536"></a><span class="ln">1536</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1537"></a><span class="ln">1537</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Authority</span>.present by state <span class="hljs-keyword">with</span>
<a id="L1538"></a><span class="ln">1538</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1539"></a><span class="ln">1539</span>          <span class="hljs-keyword">if</span> by <span class="hljs-symbol">=</span> toMember <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">DelegateToSelf</span> by)
<a id="L1540"></a><span class="ln">1540</span>          <span class="hljs-keyword">elif</span> <span class="hljs-keyword">not</span> (isPresent state toMember) <span class="hljs-keyword">then</span>
<a id="L1541"></a><span class="ln">1541</span>            <span class="hljs-comment">// The roster rides on the refusal: who IS here, so the conductor can pick one of them.</span>
<a id="L1542"></a><span class="ln">1542</span>            <span class="hljs-keyword">let</span> roster <span class="hljs-symbol">=</span>
<a id="L1543"></a><span class="ln">1543</span>              state.<span class="hljs-title">Members</span>
<a id="L1544"></a><span class="ln">1544</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1545"></a><span class="ln">1545</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (m, r) <span class="hljs-symbol">-&gt;</span>
<a id="L1546"></a><span class="ln">1546</span>                <span class="hljs-keyword">match</span> r.<span class="hljs-title">Presence</span> <span class="hljs-keyword">with</span>
<a id="L1547"></a><span class="ln">1547</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> m
<a id="L1548"></a><span class="ln">1548</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1549"></a><span class="ln">1549</span>            <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">DelegateTargetAbsent</span>(toMember, roster))
<a id="L1550"></a><span class="ln">1550</span>          <span class="hljs-keyword">else</span>
<a id="L1551"></a><span class="ln">1551</span>            <span class="hljs-comment">// `toMember` is Present by that guard, which is the `Bound` invariant.</span>
<a id="L1552"></a><span class="ln">1552</span>            <span class="hljs-comment">// `by` is the sitting conductor (the `Authority.Conductor` arm), so this</span>
<a id="L1553"></a><span class="ln">1553</span>            <span class="hljs-comment">// never fills a VACANT seat: only a live conductor can delegate, and the</span>
<a id="L1554"></a><span class="ln">1554</span>            <span class="hljs-comment">// holder of a vacancy is not one.</span>
<a id="L1555"></a><span class="ln">1555</span>            <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> toMember }
<a id="L1556"></a><span class="ln">1556</span>            <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ConductorDelegated</span>(by, toMember) ], [])
<a id="L1557"></a><span class="ln">1557</span>        <span class="hljs-comment">// default policy: only a bound Conductor may delegate — every other</span>
<a id="L1558"></a><span class="ln">1558</span>        <span class="hljs-comment">// Authority (Member, Anonymous) is refused; an empty seat is</span>
<a id="L1559"></a><span class="ln">1559</span>        <span class="hljs-comment">// `ConductorVacant`.</span>
<a id="L1560"></a><span class="ln">1560</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(refuseConductorOnly clock by state)
<a id="L1561"></a><span class="ln">1561</span>  
<a id="L1562"></a><span class="ln">1562</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">SeatConductor</span>(toMember, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1563"></a><span class="ln">1563</span>        <span class="hljs-comment">// A PERSON fills an EMPTY seat. The pure machine cannot tell who is asking, so it does not try: the operator</span>
<a id="L1564"></a><span class="ln">1564</span>        <span class="hljs-comment">// route is the only place that builds this command (no MCP tool does, and no token reaches the route).</span>
<a id="L1565"></a><span class="ln">1565</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1566"></a><span class="ln">1566</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1567"></a><span class="ln">1567</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1568"></a><span class="ln">1568</span>        <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L1569"></a><span class="ln">1569</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> sitting <span class="hljs-symbol">-&gt;</span>
<a id="L1570"></a><span class="ln">1570</span>          <span class="hljs-comment">// Moving a HELD seat is the conductor&#39;s `DelegateConductor`; a person fills an empty one.</span>
<a id="L1571"></a><span class="ln">1571</span>          <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ConductorSeatTaken</span> sitting)
<a id="L1572"></a><span class="ln">1572</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L1573"></a><span class="ln">1573</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1574"></a><span class="ln">1574</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent state toMember) <span class="hljs-keyword">then</span>
<a id="L1575"></a><span class="ln">1575</span>            <span class="hljs-comment">// The roster rides on the refusal: who IS here, so the person can pick one of them.</span>
<a id="L1576"></a><span class="ln">1576</span>            <span class="hljs-keyword">let</span> roster <span class="hljs-symbol">=</span>
<a id="L1577"></a><span class="ln">1577</span>              state.<span class="hljs-title">Members</span>
<a id="L1578"></a><span class="ln">1578</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1579"></a><span class="ln">1579</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (m, r) <span class="hljs-symbol">-&gt;</span>
<a id="L1580"></a><span class="ln">1580</span>                <span class="hljs-keyword">match</span> r.<span class="hljs-title">Presence</span> <span class="hljs-keyword">with</span>
<a id="L1581"></a><span class="ln">1581</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> m
<a id="L1582"></a><span class="ln">1582</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1583"></a><span class="ln">1583</span>            <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">SeatTargetAbsent</span>(toMember, roster))
<a id="L1584"></a><span class="ln">1584</span>          <span class="hljs-keyword">else</span>
<a id="L1585"></a><span class="ln">1585</span>            <span class="hljs-comment">// `toMember` is Present by that guard, which is the `Bound` invariant. The event keeps the vacancy it ended.</span>
<a id="L1586"></a><span class="ln">1586</span>            <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> toMember }
<a id="L1587"></a><span class="ln">1587</span>            <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ConductorSeated</span>(toMember, state.<span class="hljs-title">Conductor</span>) ], [])
<a id="L1588"></a><span class="ln">1588</span>  
<a id="L1589"></a><span class="ln">1589</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ReplaceConductor</span>(holder, toMember, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1590"></a><span class="ln">1590</span>        <span class="hljs-comment">// A PERSON replaces the holder of a BOUND seat. The command names the holder, and the seat must still be bound to</span>
<a id="L1591"></a><span class="ln">1591</span>        <span class="hljs-comment">// exactly that member: a person who looked at the seat cannot move one that changed under them, and an empty seat</span>
<a id="L1592"></a><span class="ln">1592</span>        <span class="hljs-comment">// is filled by `SeatConductor`, not replaced. The same operator route is the only place that builds it.</span>
<a id="L1593"></a><span class="ln">1593</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1594"></a><span class="ln">1594</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1595"></a><span class="ln">1595</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1596"></a><span class="ln">1596</span>        <span class="hljs-keyword">match</span> state.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L1597"></a><span class="ln">1597</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span>
<a id="L1598"></a><span class="ln">1598</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ConductorHolderChanged</span>(holder, state.<span class="hljs-title">Conductor</span>))
<a id="L1599"></a><span class="ln">1599</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> sitting <span class="hljs-keyword">when</span> sitting <span class="hljs-symbol">&lt;&gt;</span> holder <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ConductorHolderChanged</span>(holder, state.<span class="hljs-title">Conductor</span>))
<a id="L1600"></a><span class="ln">1600</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _ <span class="hljs-keyword">when</span> toMember <span class="hljs-symbol">=</span> holder <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">ReplaceByHolder</span> holder)
<a id="L1601"></a><span class="ln">1601</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1602"></a><span class="ln">1602</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent state toMember) <span class="hljs-keyword">then</span>
<a id="L1603"></a><span class="ln">1603</span>            <span class="hljs-keyword">let</span> roster <span class="hljs-symbol">=</span>
<a id="L1604"></a><span class="ln">1604</span>              state.<span class="hljs-title">Members</span>
<a id="L1605"></a><span class="ln">1605</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1606"></a><span class="ln">1606</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (m, r) <span class="hljs-symbol">-&gt;</span>
<a id="L1607"></a><span class="ln">1607</span>                <span class="hljs-keyword">match</span> r.<span class="hljs-title">Presence</span> <span class="hljs-keyword">with</span>
<a id="L1608"></a><span class="ln">1608</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> m
<a id="L1609"></a><span class="ln">1609</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1610"></a><span class="ln">1610</span>            <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">SeatTargetAbsent</span>(toMember, roster))
<a id="L1611"></a><span class="ln">1611</span>          <span class="hljs-keyword">else</span>
<a id="L1612"></a><span class="ln">1612</span>            <span class="hljs-comment">// `toMember` is Present by that guard, which keeps the `Bound` invariant. Nothing else moves: the former holder</span>
<a id="L1613"></a><span class="ln">1613</span>            <span class="hljs-comment">// stays Present (or Departed) as it was, and the claims it holds stay its own.</span>
<a id="L1614"></a><span class="ln">1614</span>            <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> toMember }
<a id="L1615"></a><span class="ln">1615</span>            <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ConductorReplaced</span>(toMember, <span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span>(holder, clock, <span class="hljs-title">VacancyReason</span>.<span class="hljs-title">Replaced</span>)) ], [])
<a id="L1616"></a><span class="ln">1616</span>  
<a id="L1617"></a><span class="ln">1617</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ObserveSave</span>(who, path, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1618"></a><span class="ln">1618</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1619"></a><span class="ln">1619</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1620"></a><span class="ln">1620</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1621"></a><span class="ln">1621</span>        <span class="hljs-keyword">let</span> violating <span class="hljs-symbol">=</span>
<a id="L1622"></a><span class="ln">1622</span>          state.<span class="hljs-title">Claims</span>
<a id="L1623"></a><span class="ln">1623</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L1624"></a><span class="ln">1624</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick (<span class="hljs-keyword">fun</span> (cid, c) <span class="hljs-symbol">-&gt;</span>
<a id="L1625"></a><span class="ln">1625</span>            <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1626"></a><span class="ln">1626</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-keyword">when</span> holder <span class="hljs-symbol">&lt;&gt;</span> who <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">ClaimScope</span>.overlaps c.<span class="hljs-title">Scope</span> (<span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> path) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(cid, holder)
<a id="L1627"></a><span class="ln">1627</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _
<a id="L1628"></a><span class="ln">1628</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1629"></a><span class="ln">1629</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L1630"></a><span class="ln">1630</span>        <span class="hljs-keyword">match</span> violating <span class="hljs-keyword">with</span>
<a id="L1631"></a><span class="ln">1631</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(cid, holder) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(state, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimViolationObserved</span>(cid, who, holder, path) ], [])
<a id="L1632"></a><span class="ln">1632</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(state, [], [])
<a id="L1633"></a><span class="ln">1633</span>  
<a id="L1634"></a><span class="ln">1634</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RequestLanding</span>(requester, claims, commits, statementRaw, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1635"></a><span class="ln">1635</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1636"></a><span class="ln">1636</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1637"></a><span class="ln">1637</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1638"></a><span class="ln">1638</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (isPresent state requester) <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(notPresent state requester)
<a id="L1639"></a><span class="ln">1639</span>        <span class="hljs-keyword">else</span>
<a id="L1640"></a><span class="ln">1640</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Statement</span>.tryCreate statementRaw <span class="hljs-keyword">with</span>
<a id="L1641"></a><span class="ln">1641</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">InvalidStatement</span> e)
<a id="L1642"></a><span class="ln">1642</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> statement <span class="hljs-symbol">-&gt;</span>
<a id="L1643"></a><span class="ln">1643</span>            <span class="hljs-keyword">match</span> validateLandingClaims state requester claims <span class="hljs-keyword">with</span>
<a id="L1644"></a><span class="ln">1644</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1645"></a><span class="ln">1645</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1646"></a><span class="ln">1646</span>              <span class="hljs-keyword">let</span> landingId <span class="hljs-symbol">=</span> <span class="hljs-title">Ids</span>.mintLandingId entropy
<a id="L1647"></a><span class="ln">1647</span>              <span class="hljs-keyword">if</span> <span class="hljs-title">Map</span>.containsKey landingId state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">then</span>
<a id="L1648"></a><span class="ln">1648</span>                <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">DuplicateLandingId</span> landingId)
<a id="L1649"></a><span class="ln">1649</span>              <span class="hljs-keyword">else</span>
<a id="L1650"></a><span class="ln">1650</span>                <span class="hljs-keyword">let</span> req <span class="hljs-symbol">=</span> {
<a id="L1651"></a><span class="ln">1651</span>                  <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> landingId
<a id="L1652"></a><span class="ln">1652</span>                  <span class="hljs-title">Requester</span> <span class="hljs-symbol">=</span> requester
<a id="L1653"></a><span class="ln">1653</span>                  <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> claims
<a id="L1654"></a><span class="ln">1654</span>                  <span class="hljs-title">Commits</span> <span class="hljs-symbol">=</span> commits
<a id="L1655"></a><span class="ln">1655</span>                  <span class="hljs-title">BaseAtQueue</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">IntegrationHead</span>
<a id="L1656"></a><span class="ln">1656</span>                  <span class="hljs-title">Statement</span> <span class="hljs-symbol">=</span> statement
<a id="L1657"></a><span class="ln">1657</span>                  <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span>
<a id="L1658"></a><span class="ln">1658</span>                  <span class="hljs-title">FastForwardAttempts</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L1659"></a><span class="ln">1659</span>                  <span class="hljs-title">Settlement</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingSettlement</span>.<span class="hljs-title">Unsettled</span>
<a id="L1660"></a><span class="ln">1660</span>                }
<a id="L1661"></a><span class="ln">1661</span>                <span class="hljs-keyword">let</span> queued <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add landingId req state.<span class="hljs-title">Landings</span>; <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">@</span> [ landingId ] }
<a id="L1662"></a><span class="ln">1662</span>                <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span> advanceQueue queued
<a id="L1663"></a><span class="ln">1663</span>                <span class="hljs-title">Ok</span>(advanced, <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingQueued</span>(landingId, requester) <span class="hljs-symbol">::</span> advEvents, advEffects)
<a id="L1664"></a><span class="ln">1664</span>  
<a id="L1665"></a><span class="ln">1665</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">RebaseCompleted</span>(id, result, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1666"></a><span class="ln">1666</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1667"></a><span class="ln">1667</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1668"></a><span class="ln">1668</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1669"></a><span class="ln">1669</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1670"></a><span class="ln">1670</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1671"></a><span class="ln">1671</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1672"></a><span class="ln">1672</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1673"></a><span class="ln">1673</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1674"></a><span class="ln">1674</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1675"></a><span class="ln">1675</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1676"></a><span class="ln">1676</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> onto <span class="hljs-symbol">-&gt;</span>
<a id="L1677"></a><span class="ln">1677</span>              <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L1678"></a><span class="ln">1678</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> newHead <span class="hljs-symbol">-&gt;</span>
<a id="L1679"></a><span class="ln">1679</span>                <span class="hljs-keyword">let</span> verifying <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(onto, newHead, <span class="hljs-number">0</span>, <span class="hljs-number">0</span>) }
<a id="L1680"></a><span class="ln">1680</span>                <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id verifying state.<span class="hljs-title">Landings</span> }
<a id="L1681"></a><span class="ln">1681</span>                <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, verifying.<span class="hljs-title">State</span>) ], [ <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">ComputeAffected</span>(id, onto, newHead) ])
<a id="L1682"></a><span class="ln">1682</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> conflictFiles <span class="hljs-symbol">-&gt;</span>
<a id="L1683"></a><span class="ln">1683</span>                <span class="hljs-comment">// A rebase conflict blocks THIS landing, but — exactly like a</span>
<a id="L1684"></a><span class="ln">1684</span>                <span class="hljs-comment">// failing TestsCompleted or a VerificationInconclusive — it must not</span>
<a id="L1685"></a><span class="ln">1685</span>                <span class="hljs-comment">// jam the whole cohort: pop it from the queue and advance the next</span>
<a id="L1686"></a><span class="ln">1686</span>                <span class="hljs-comment">// one (`blockAndPop`, above). The landing stays recorded as</span>
<a id="L1687"></a><span class="ln">1687</span>                <span class="hljs-comment">// Blocked(RebaseConflict) with NextAction.RebaseAndResubmit (the</span>
<a id="L1688"></a><span class="ln">1688</span>                <span class="hljs-comment">// requester rebases and submits a fresh landing) while OTHER</span>
<a id="L1689"></a><span class="ln">1689</span>                <span class="hljs-comment">// members&#39; unrelated landings are never dead-locked behind it.</span>
<a id="L1690"></a><span class="ln">1690</span>                <span class="hljs-comment">// (Earlier this left the conflicted landing at the queue head</span>
<a id="L1691"></a><span class="ln">1691</span>                <span class="hljs-comment">// forever with no pop and no advance — the same serial-queue</span>
<a id="L1692"></a><span class="ln">1692</span>                <span class="hljs-comment">// dead-lock the failing-tests arm had before 396ee1c3, overlooked</span>
<a id="L1693"></a><span class="ln">1693</span>                <span class="hljs-comment">// on this sibling arm; the DST landing-queue-jam harness caught it</span>
<a id="L1694"></a><span class="ln">1694</span>                <span class="hljs-comment">// as a violation of the no-terminal-in-queue invariant.)</span>
<a id="L1695"></a><span class="ln">1695</span>                <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1696"></a><span class="ln">1696</span>                  blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">RebaseConflict</span> conflictFiles) <span class="hljs-title">NextAction</span>.<span class="hljs-title">RebaseAndResubmit</span>
<a id="L1697"></a><span class="ln">1697</span>                <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1698"></a><span class="ln">1698</span>            <span class="hljs-comment">// default policy: RebaseCompleted only advances a landing that is</span>
<a id="L1699"></a><span class="ln">1699</span>            <span class="hljs-comment">// actually Rebasing — every other LandingState is refused as</span>
<a id="L1700"></a><span class="ln">1700</span>            <span class="hljs-comment">// out-of-order, by construction, for any case the DU ever grows to.</span>
<a id="L1701"></a><span class="ln">1701</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Rebasing&quot;</span>))
<a id="L1702"></a><span class="ln">1702</span>  
<a id="L1703"></a><span class="ln">1703</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">AffectedComputed</span>(id, tests, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1704"></a><span class="ln">1704</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1705"></a><span class="ln">1705</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1706"></a><span class="ln">1706</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1707"></a><span class="ln">1707</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1708"></a><span class="ln">1708</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1709"></a><span class="ln">1709</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1710"></a><span class="ln">1710</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1711"></a><span class="ln">1711</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1712"></a><span class="ln">1712</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1713"></a><span class="ln">1713</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1714"></a><span class="ln">1714</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(base&#39;, rebasedHead, _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1715"></a><span class="ln">1715</span>              <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length tests
<a id="L1716"></a><span class="ln">1716</span>              <span class="hljs-keyword">let</span> verifying <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(base&#39;, rebasedHead, n, n) }
<a id="L1717"></a><span class="ln">1717</span>              <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id verifying state.<span class="hljs-title">Landings</span> }
<a id="L1718"></a><span class="ln">1718</span>              <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, verifying.<span class="hljs-title">State</span>) ], [ <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">RunTests</span>(id, tests) ])
<a id="L1719"></a><span class="ln">1719</span>            <span class="hljs-comment">// default policy: AffectedComputed only advances a landing that is</span>
<a id="L1720"></a><span class="ln">1720</span>            <span class="hljs-comment">// actually Verifying — every other LandingState is refused as</span>
<a id="L1721"></a><span class="ln">1721</span>            <span class="hljs-comment">// out-of-order, by construction, for any case the DU ever grows to.</span>
<a id="L1722"></a><span class="ln">1722</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Verifying&quot;</span>))
<a id="L1723"></a><span class="ln">1723</span>  
<a id="L1724"></a><span class="ln">1724</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">TestsCompleted</span>(id, failing, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1725"></a><span class="ln">1725</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1726"></a><span class="ln">1726</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1727"></a><span class="ln">1727</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1728"></a><span class="ln">1728</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1729"></a><span class="ln">1729</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1730"></a><span class="ln">1730</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1731"></a><span class="ln">1731</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1732"></a><span class="ln">1732</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1733"></a><span class="ln">1733</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1734"></a><span class="ln">1734</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1735"></a><span class="ln">1735</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(base&#39;, rebasedHead, affected, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1736"></a><span class="ln">1736</span>              <span class="hljs-keyword">match</span> failing <span class="hljs-keyword">with</span>
<a id="L1737"></a><span class="ln">1737</span>              <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L1738"></a><span class="ln">1738</span>                <span class="hljs-keyword">let</span> verifying <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(base&#39;, rebasedHead, affected, <span class="hljs-number">0</span>) }
<a id="L1739"></a><span class="ln">1739</span>                <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id verifying state.<span class="hljs-title">Landings</span> }
<a id="L1740"></a><span class="ln">1740</span>                <span class="hljs-title">Ok</span>(newState, [], [ <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">FastForward</span>(id, rebasedHead) ])
<a id="L1741"></a><span class="ln">1741</span>              <span class="hljs-symbol">|</span> fails <span class="hljs-symbol">-&gt;</span>
<a id="L1742"></a><span class="ln">1742</span>                <span class="hljs-comment">// A genuine test failure blocks THIS landing, but it must not jam</span>
<a id="L1743"></a><span class="ln">1743</span>                <span class="hljs-comment">// the whole cohort: pop it from the queue and advance the next one</span>
<a id="L1744"></a><span class="ln">1744</span>                <span class="hljs-comment">// (`blockAndPop`, above), exactly like every other terminal</span>
<a id="L1745"></a><span class="ln">1745</span>                <span class="hljs-comment">// transition (Inconclusive, land, withdraw). The landing stays</span>
<a id="L1746"></a><span class="ln">1746</span>                <span class="hljs-comment">// recorded as Blocked(FailingTests) with NextAction.FixTests — the</span>
<a id="L1747"></a><span class="ln">1747</span>                <span class="hljs-comment">// requester fixes it and submits a fresh landing — while OTHER</span>
<a id="L1748"></a><span class="ln">1748</span>                <span class="hljs-comment">// members&#39; unrelated landings are never dead-locked behind it.</span>
<a id="L1749"></a><span class="ln">1749</span>                <span class="hljs-comment">// (Earlier this left the failed landing at the queue head forever,</span>
<a id="L1750"></a><span class="ln">1750</span>                <span class="hljs-comment">// so one member&#39;s failing test froze every landing in the cohort: a</span>
<a id="L1751"></a><span class="ln">1751</span>                <span class="hljs-comment">// definitive failure dead-locked while a transient Inconclusive</span>
<a id="L1752"></a><span class="ln">1752</span>                <span class="hljs-comment">// auto-recovered — exactly backwards.)</span>
<a id="L1753"></a><span class="ln">1753</span>                <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1754"></a><span class="ln">1754</span>                  blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">FailingTests</span> fails) (<span class="hljs-title">NextAction</span>.<span class="hljs-title">FixTests</span> fails)
<a id="L1755"></a><span class="ln">1755</span>                <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1756"></a><span class="ln">1756</span>            <span class="hljs-comment">// default policy: TestsCompleted only advances a landing that is</span>
<a id="L1757"></a><span class="ln">1757</span>            <span class="hljs-comment">// actually Verifying — every other LandingState is refused as</span>
<a id="L1758"></a><span class="ln">1758</span>            <span class="hljs-comment">// out-of-order, by construction, for any case the DU ever grows to.</span>
<a id="L1759"></a><span class="ln">1759</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Verifying&quot;</span>))
<a id="L1760"></a><span class="ln">1760</span>  
<a id="L1761"></a><span class="ln">1761</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VerificationInconclusive</span>(id, reason, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1762"></a><span class="ln">1762</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1763"></a><span class="ln">1763</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1764"></a><span class="ln">1764</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1765"></a><span class="ln">1765</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1766"></a><span class="ln">1766</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1767"></a><span class="ln">1767</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1768"></a><span class="ln">1768</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1769"></a><span class="ln">1769</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1770"></a><span class="ln">1770</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1771"></a><span class="ln">1771</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1772"></a><span class="ln">1772</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1773"></a><span class="ln">1773</span>              <span class="hljs-comment">// Distinct from `TestsCompleted`&#39;s `FailingTests`: an inconclusive</span>
<a id="L1774"></a><span class="ln">1774</span>              <span class="hljs-comment">// verification is transient/environmental, so it does NOT permanently</span>
<a id="L1775"></a><span class="ln">1775</span>              <span class="hljs-comment">// jam the serial queue. Pop it (`blockAndPop`, as `WithdrawLanding`</span>
<a id="L1776"></a><span class="ln">1776</span>              <span class="hljs-comment">// does) and advance the next queued landing; the requester resubmits</span>
<a id="L1777"></a><span class="ln">1777</span>              <span class="hljs-comment">// when the integration session is healthy again</span>
<a id="L1778"></a><span class="ln">1778</span>              <span class="hljs-comment">// (`RebaseAndResubmit`). The landing still does not fast-forward —</span>
<a id="L1779"></a><span class="ln">1779</span>              <span class="hljs-comment">// fail-closed is preserved.</span>
<a id="L1780"></a><span class="ln">1780</span>              <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1781"></a><span class="ln">1781</span>                blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">Inconclusive</span> reason) <span class="hljs-title">NextAction</span>.<span class="hljs-title">RebaseAndResubmit</span>
<a id="L1782"></a><span class="ln">1782</span>              <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1783"></a><span class="ln">1783</span>            <span class="hljs-comment">// default policy: VerificationInconclusive only advances a landing</span>
<a id="L1784"></a><span class="ln">1784</span>            <span class="hljs-comment">// that is actually Verifying — every other LandingState is refused</span>
<a id="L1785"></a><span class="ln">1785</span>            <span class="hljs-comment">// as out-of-order, by construction, for any case the DU ever grows to.</span>
<a id="L1786"></a><span class="ln">1786</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Verifying&quot;</span>))
<a id="L1787"></a><span class="ln">1787</span>  
<a id="L1788"></a><span class="ln">1788</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">LandingFailedToCompile</span>(id, text, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1789"></a><span class="ln">1789</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1790"></a><span class="ln">1790</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1791"></a><span class="ln">1791</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1792"></a><span class="ln">1792</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1793"></a><span class="ln">1793</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1794"></a><span class="ln">1794</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1795"></a><span class="ln">1795</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1796"></a><span class="ln">1796</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1797"></a><span class="ln">1797</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1798"></a><span class="ln">1798</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1799"></a><span class="ln">1799</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1800"></a><span class="ln">1800</span>              <span class="hljs-comment">// Pops the queue like every other verdict, so a landing that does not compile never jams it.</span>
<a id="L1801"></a><span class="ln">1801</span>              <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1802"></a><span class="ln">1802</span>                blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">CompileErrorInLanding</span> text) <span class="hljs-title">NextAction</span>.<span class="hljs-title">FixTheBuild</span>
<a id="L1803"></a><span class="ln">1803</span>              <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1804"></a><span class="ln">1804</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span>
<a id="L1805"></a><span class="ln">1805</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _
<a id="L1806"></a><span class="ln">1806</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span> _
<a id="L1807"></a><span class="ln">1807</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _
<a id="L1808"></a><span class="ln">1808</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Verifying&quot;</span>))
<a id="L1809"></a><span class="ln">1809</span>  
<a id="L1810"></a><span class="ln">1810</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardCompleted</span>(id, committedSha, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1811"></a><span class="ln">1811</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1812"></a><span class="ln">1812</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1813"></a><span class="ln">1813</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1814"></a><span class="ln">1814</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1815"></a><span class="ln">1815</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1816"></a><span class="ln">1816</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1817"></a><span class="ln">1817</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1818"></a><span class="ln">1818</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1819"></a><span class="ln">1819</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1820"></a><span class="ln">1820</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1821"></a><span class="ln">1821</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(base&#39;, _rebasedHead, _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1822"></a><span class="ln">1822</span>              <span class="hljs-comment">// Property 11: a landing verified against H1 never lands when the</span>
<a id="L1823"></a><span class="ln">1823</span>              <span class="hljs-comment">// head is H2 &lt;&gt; H1 — checked at land time, not queue time (&#167;5.4, &#167;7.2).</span>
<a id="L1824"></a><span class="ln">1824</span>              <span class="hljs-comment">// Compares the BASE it rebased onto against the current head — NOT</span>
<a id="L1825"></a><span class="ln">1825</span>              <span class="hljs-comment">// the rebased head (which is always a fresh commit and never equals</span>
<a id="L1826"></a><span class="ln">1826</span>              <span class="hljs-comment">// the base, which would misfire HeadMoved on every real landing).</span>
<a id="L1827"></a><span class="ln">1827</span>              <span class="hljs-keyword">if</span> base&#39; <span class="hljs-symbol">&lt;&gt;</span> state.<span class="hljs-title">IntegrationHead</span> <span class="hljs-keyword">then</span>
<a id="L1828"></a><span class="ln">1828</span>                <span class="hljs-comment">// This arm used to Block without popping, so a concurrent `SetIntegrationHead` (F4 in</span>
<a id="L1829"></a><span class="ln">1829</span>                <span class="hljs-comment">// cohort-dogfood-findings.md) parked the whole serial queue behind one landing. `blockAndPop` records</span>
<a id="L1830"></a><span class="ln">1830</span>                <span class="hljs-comment">// Blocked(HeadMoved) with RebaseAndResubmit and lets every other landing advance. Git has already moved</span>
<a id="L1831"></a><span class="ln">1831</span>                <span class="hljs-comment">// here: docs/plans/cohort-landing-checks-before-git-moves.md.</span>
<a id="L1832"></a><span class="ln">1832</span>                <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1833"></a><span class="ln">1833</span>                  blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">HeadMoved</span>(base&#39;, state.<span class="hljs-title">IntegrationHead</span>)) <span class="hljs-title">NextAction</span>.<span class="hljs-title">RebaseAndResubmit</span>
<a id="L1834"></a><span class="ln">1834</span>                <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1835"></a><span class="ln">1835</span>              <span class="hljs-keyword">else</span>
<a id="L1836"></a><span class="ln">1836</span>                <span class="hljs-comment">// Property 6: every claim in the request must still be Held by the</span>
<a id="L1837"></a><span class="ln">1837</span>                <span class="hljs-comment">// requester, at the presented fence, at land time.</span>
<a id="L1838"></a><span class="ln">1838</span>                <span class="hljs-keyword">let</span> claimHeldOk (cid, presentedFence) <span class="hljs-symbol">=</span>
<a id="L1839"></a><span class="ln">1839</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind cid state.<span class="hljs-title">Claims</span> <span class="hljs-keyword">with</span>
<a id="L1840"></a><span class="ln">1840</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L1841"></a><span class="ln">1841</span>                    (<span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1842"></a><span class="ln">1842</span>                     <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> h <span class="hljs-symbol">-&gt;</span> h <span class="hljs-symbol">=</span> req.<span class="hljs-title">Requester</span>
<a id="L1843"></a><span class="ln">1843</span>                     <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L1844"></a><span class="ln">1844</span>                     <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L1845"></a><span class="ln">1845</span>                    <span class="hljs-symbol">&amp;&amp;</span> c.<span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> presentedFence
<a id="L1846"></a><span class="ln">1846</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1847"></a><span class="ln">1847</span>                <span class="hljs-keyword">match</span> req.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (claimHeldOk <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-keyword">not</span>) <span class="hljs-keyword">with</span>
<a id="L1848"></a><span class="ln">1848</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(staleId, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1849"></a><span class="ln">1849</span>                  <span class="hljs-comment">// Same queue-jam class as the HeadMoved arm above (roast-2day/</span>
<a id="L1850"></a><span class="ln">1850</span>                  <span class="hljs-comment">// roast-2day-cmd &#167;1) — a claim backing this landing was</span>
<a id="L1851"></a><span class="ln">1851</span>                  <span class="hljs-comment">// released/reassigned/orphaned between RequestLanding and land</span>
<a id="L1852"></a><span class="ln">1852</span>                  <span class="hljs-comment">// time, and this arm used to Block WITHOUT popping the queue.</span>
<a id="L1853"></a><span class="ln">1853</span>                  <span class="hljs-comment">// `blockAndPop` frees every other member&#39;s landing to advance;</span>
<a id="L1854"></a><span class="ln">1854</span>                  <span class="hljs-comment">// this one stays Blocked(StaleClaimFence) with</span>
<a id="L1855"></a><span class="ln">1855</span>                  <span class="hljs-comment">// NextAction.AwaitConductor, and the requester can still</span>
<a id="L1856"></a><span class="ln">1856</span>                  <span class="hljs-comment">// `WithdrawLanding` it (any non-terminal state is withdrawable)</span>
<a id="L1857"></a><span class="ln">1857</span>                  <span class="hljs-comment">// to resubmit against fresh claims at any time — no new command</span>
<a id="L1858"></a><span class="ln">1858</span>                  <span class="hljs-comment">// is needed to make this arm&#39;s block actionable, unlike</span>
<a id="L1859"></a><span class="ln">1859</span>                  <span class="hljs-comment">// VetoLanding&#39;s AwaitConductor (see `ResolveVeto` below), which</span>
<a id="L1860"></a><span class="ln">1860</span>                  <span class="hljs-comment">// has no such requester-side escape because a veto is not the</span>
<a id="L1861"></a><span class="ln">1861</span>                  <span class="hljs-comment">// requester&#39;s decision to reverse.</span>
<a id="L1862"></a><span class="ln">1862</span>                  <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1863"></a><span class="ln">1863</span>                    blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">StaleClaimFence</span> staleId) <span class="hljs-title">NextAction</span>.<span class="hljs-title">AwaitConductor</span>
<a id="L1864"></a><span class="ln">1864</span>                  <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1865"></a><span class="ln">1865</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1866"></a><span class="ln">1866</span>                  <span class="hljs-keyword">let</span> releaseFence, releasedClaims, releaseEventsRev <span class="hljs-symbol">=</span>
<a id="L1867"></a><span class="ln">1867</span>                    req.<span class="hljs-title">Claims</span>
<a id="L1868"></a><span class="ln">1868</span>                    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L1869"></a><span class="ln">1869</span>                      (<span class="hljs-keyword">fun</span> (fence, claims<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimId</span>, <span class="hljs-title">Claim</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span>, evs) (cid, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1870"></a><span class="ln">1870</span>                        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind cid claims <span class="hljs-keyword">with</span>
<a id="L1871"></a><span class="ln">1871</span>                        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L1872"></a><span class="ln">1872</span>                          <span class="hljs-keyword">let</span> f2 <span class="hljs-symbol">=</span> fence <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span><span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>
<a id="L1873"></a><span class="ln">1873</span>                          <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span> { c <span class="hljs-keyword">with</span> <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span> f2; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(req.<span class="hljs-title">Requester</span>, clock) }
<a id="L1874"></a><span class="ln">1874</span>                          f2, <span class="hljs-title">Map</span>.add cid updated claims, <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">ClaimReleased</span>(cid, req.<span class="hljs-title">Requester</span>, f2) <span class="hljs-symbol">::</span> evs
<a id="L1875"></a><span class="ln">1875</span>                        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> fence, claims, evs)
<a id="L1876"></a><span class="ln">1876</span>                      (state.<span class="hljs-title">NextFence</span>, state.<span class="hljs-title">Claims</span>, [])
<a id="L1877"></a><span class="ln">1877</span>                  <span class="hljs-keyword">let</span> landed <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> committedSha }
<a id="L1878"></a><span class="ln">1878</span>                  <span class="hljs-keyword">let</span> poppedQueue <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> x <span class="hljs-symbol">-&gt;</span> x <span class="hljs-symbol">&lt;&gt;</span> id)
<a id="L1879"></a><span class="ln">1879</span>                  <span class="hljs-keyword">let</span> stateAfterLand <span class="hljs-symbol">=</span> {
<a id="L1880"></a><span class="ln">1880</span>                    state <span class="hljs-keyword">with</span>
<a id="L1881"></a><span class="ln">1881</span>                      <span class="hljs-title">NextFence</span> <span class="hljs-symbol">=</span> releaseFence
<a id="L1882"></a><span class="ln">1882</span>                      <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> releasedClaims
<a id="L1883"></a><span class="ln">1883</span>                      <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id landed state.<span class="hljs-title">Landings</span>
<a id="L1884"></a><span class="ln">1884</span>                      <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> poppedQueue
<a id="L1885"></a><span class="ln">1885</span>                      <span class="hljs-title">IntegrationHead</span> <span class="hljs-symbol">=</span> committedSha
<a id="L1886"></a><span class="ln">1886</span>                  }
<a id="L1887"></a><span class="ln">1887</span>                  <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span> advanceQueue stateAfterLand
<a id="L1888"></a><span class="ln">1888</span>                  <span class="hljs-title">Ok</span>(advanced,
<a id="L1889"></a><span class="ln">1889</span>                     (<span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, landed.<span class="hljs-title">State</span>) <span class="hljs-symbol">::</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingLanded</span>(id, committedSha) <span class="hljs-symbol">::</span> <span class="hljs-title">List</span>.rev releaseEventsRev)
<a id="L1890"></a><span class="ln">1890</span>                     <span class="hljs-symbol">@</span> advEvents,
<a id="L1891"></a><span class="ln">1891</span>                     advEffects)
<a id="L1892"></a><span class="ln">1892</span>            <span class="hljs-comment">// default policy: FastForwardCompleted only advances a landing</span>
<a id="L1893"></a><span class="ln">1893</span>            <span class="hljs-comment">// that is actually Verifying — every other LandingState is refused</span>
<a id="L1894"></a><span class="ln">1894</span>            <span class="hljs-comment">// as out-of-order, by construction, for any case the DU ever grows to.</span>
<a id="L1895"></a><span class="ln">1895</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Verifying&quot;</span>))
<a id="L1896"></a><span class="ln">1896</span>  
<a id="L1897"></a><span class="ln">1897</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">FastForwardFailed</span>(id, reason, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1898"></a><span class="ln">1898</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1899"></a><span class="ln">1899</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1900"></a><span class="ln">1900</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1901"></a><span class="ln">1901</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1902"></a><span class="ln">1902</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1903"></a><span class="ln">1903</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1904"></a><span class="ln">1904</span>          <span class="hljs-keyword">match</span> requireAtFrontOfQueue state id <span class="hljs-keyword">with</span>
<a id="L1905"></a><span class="ln">1905</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1906"></a><span class="ln">1906</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1907"></a><span class="ln">1907</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1908"></a><span class="ln">1908</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span>(base&#39;, _rebasedHead, _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1909"></a><span class="ln">1909</span>              <span class="hljs-comment">// A FastForward infra failure has no merge-conflict or</span>
<a id="L1910"></a><span class="ln">1910</span>              <span class="hljs-comment">// failing-test payload of its own — closing roast-6 #7b means</span>
<a id="L1911"></a><span class="ln">1911</span>              <span class="hljs-comment">// this must not be a dead end, but it also must not silently</span>
<a id="L1912"></a><span class="ln">1912</span>              <span class="hljs-comment">// relabel a real head-move as something else. So: apply</span>
<a id="L1913"></a><span class="ln">1913</span>              <span class="hljs-comment">// `FastForwardCompleted`&#39;s OWN Property-11 guard first (same</span>
<a id="L1914"></a><span class="ln">1914</span>              <span class="hljs-comment">// base&#39;-vs-IntegrationHead comparison, same Blocked(HeadMoved)</span>
<a id="L1915"></a><span class="ln">1915</span>              <span class="hljs-comment">// outcome) — a landing whose head genuinely moved concurrently</span>
<a id="L1916"></a><span class="ln">1916</span>              <span class="hljs-comment">// gets the real diagnosis and the requester&#39;s existing</span>
<a id="L1917"></a><span class="ln">1917</span>              <span class="hljs-comment">// RebaseAndResubmit recovery path. Only when the head has NOT</span>
<a id="L1918"></a><span class="ln">1918</span>              <span class="hljs-comment">// moved does this treat the failure as transient infra: the</span>
<a id="L1919"></a><span class="ln">1919</span>              <span class="hljs-comment">// landing re-enters `Rebasing` against the SAME base and</span>
<a id="L1920"></a><span class="ln">1920</span>              <span class="hljs-comment">// `decide` emits a fresh `Rebase` effect, so the</span>
<a id="L1921"></a><span class="ln">1921</span>              <span class="hljs-comment">// rebase -&gt; verify -&gt; fast-forward pipeline retries end-to-end</span>
<a id="L1922"></a><span class="ln">1922</span>              <span class="hljs-comment">// instead of leaving the landing stuck in `Verifying` forever —</span>
<a id="L1923"></a><span class="ln">1923</span>              <span class="hljs-comment">// but only up to `maxFastForwardAttempts` retries (roast-2day-cmd</span>
<a id="L1924"></a><span class="ln">1924</span>              <span class="hljs-comment">// &#167;RISK: &quot;FastForwardFailed has no retry bound&quot; — an infra</span>
<a id="L1925"></a><span class="ln">1925</span>              <span class="hljs-comment">// failure that never clears used to loop rebase -&gt; verify -&gt;</span>
<a id="L1926"></a><span class="ln">1926</span>              <span class="hljs-comment">// fast-forward forever at whatever pace the real git/test</span>
<a id="L1927"></a><span class="ln">1927</span>              <span class="hljs-comment">// machinery ran). Once exhausted this pops the queue (`blockAndPop`)</span>
<a id="L1928"></a><span class="ln">1928</span>              <span class="hljs-comment">// instead of retrying again, same as every other terminal arm.</span>
<a id="L1929"></a><span class="ln">1929</span>              <span class="hljs-keyword">match</span> base&#39; <span class="hljs-symbol">&lt;&gt;</span> state.<span class="hljs-title">IntegrationHead</span> <span class="hljs-keyword">with</span>
<a id="L1930"></a><span class="ln">1930</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1931"></a><span class="ln">1931</span>                <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1932"></a><span class="ln">1932</span>                  blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">HeadMoved</span>(base&#39;, state.<span class="hljs-title">IntegrationHead</span>)) <span class="hljs-title">NextAction</span>.<span class="hljs-title">RebaseAndResubmit</span>
<a id="L1933"></a><span class="ln">1933</span>                <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1934"></a><span class="ln">1934</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1935"></a><span class="ln">1935</span>                <span class="hljs-keyword">let</span> attempts <span class="hljs-symbol">=</span> req.<span class="hljs-title">FastForwardAttempts</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L1936"></a><span class="ln">1936</span>                <span class="hljs-keyword">if</span> attempts <span class="hljs-symbol">&gt;=</span> maxFastForwardAttempts <span class="hljs-keyword">then</span>
<a id="L1937"></a><span class="ln">1937</span>                  <span class="hljs-comment">// Retries exhausted: this is now a definitive, if</span>
<a id="L1938"></a><span class="ln">1938</span>                  <span class="hljs-comment">// environmental, failure to land — `Inconclusive` (the</span>
<a id="L1939"></a><span class="ln">1939</span>                  <span class="hljs-comment">// existing &quot;we could not reach a trustworthy verdict&quot; case)</span>
<a id="L1940"></a><span class="ln">1940</span>                  <span class="hljs-comment">// fits better than minting a speculative new blocker case for</span>
<a id="L1941"></a><span class="ln">1941</span>                  <span class="hljs-comment">// one exhausted-retries outcome; `NextAction.RebaseAndResubmit`</span>
<a id="L1942"></a><span class="ln">1942</span>                  <span class="hljs-comment">// tells the requester what to do (a fresh landing, once the</span>
<a id="L1943"></a><span class="ln">1943</span>                  <span class="hljs-comment">// infra issue clears), same as every other Inconclusive.</span>
<a id="L1944"></a><span class="ln">1944</span>                  <span class="hljs-keyword">let</span> blockerReason <span class="hljs-symbol">=</span>
<a id="L1945"></a><span class="ln">1945</span>                    sprintf <span class="hljs-string">&quot;fast-forward failed %d times (giving up): %s&quot;</span> attempts reason
<a id="L1946"></a><span class="ln">1946</span>                  <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L1947"></a><span class="ln">1947</span>                    blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">Inconclusive</span> blockerReason) <span class="hljs-title">NextAction</span>.<span class="hljs-title">RebaseAndResubmit</span>
<a id="L1948"></a><span class="ln">1948</span>                  <span class="hljs-title">Ok</span>(advanced, advEvents, advEffects)
<a id="L1949"></a><span class="ln">1949</span>                <span class="hljs-keyword">else</span>
<a id="L1950"></a><span class="ln">1950</span>                  <span class="hljs-keyword">let</span> rebasing <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> base&#39;; <span class="hljs-title">FastForwardAttempts</span> <span class="hljs-symbol">=</span> attempts }
<a id="L1951"></a><span class="ln">1951</span>                  <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id rebasing state.<span class="hljs-title">Landings</span> }
<a id="L1952"></a><span class="ln">1952</span>                  <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, rebasing.<span class="hljs-title">State</span>) ], [ <span class="hljs-title">CohortEffect</span>.<span class="hljs-title">Rebase</span>(id, base&#39;, req.<span class="hljs-title">Commits</span>) ])
<a id="L1953"></a><span class="ln">1953</span>            <span class="hljs-comment">// default policy: FastForwardFailed only re-enters the rebase loop</span>
<a id="L1954"></a><span class="ln">1954</span>            <span class="hljs-comment">// for a landing that is actually Verifying — every other</span>
<a id="L1955"></a><span class="ln">1955</span>            <span class="hljs-comment">// LandingState is refused as out-of-order, by construction, for</span>
<a id="L1956"></a><span class="ln">1956</span>            <span class="hljs-comment">// any case the DU ever grows to.</span>
<a id="L1957"></a><span class="ln">1957</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Verifying&quot;</span>))
<a id="L1958"></a><span class="ln">1958</span>  
<a id="L1959"></a><span class="ln">1959</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">WithdrawLanding</span>(who, id, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1960"></a><span class="ln">1960</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1961"></a><span class="ln">1961</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1962"></a><span class="ln">1962</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1963"></a><span class="ln">1963</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L1964"></a><span class="ln">1964</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L1965"></a><span class="ln">1965</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-keyword">when</span> req.<span class="hljs-title">Requester</span> <span class="hljs-symbol">&lt;&gt;</span> who <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">NotLandingRequester</span>(id, who))
<a id="L1966"></a><span class="ln">1966</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L1967"></a><span class="ln">1967</span>          <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L1968"></a><span class="ln">1968</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _
<a id="L1969"></a><span class="ln">1969</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;non-terminal&quot;</span>))
<a id="L1970"></a><span class="ln">1970</span>          <span class="hljs-comment">// default policy: any non-terminal LandingState (Queued/Rebasing/</span>
<a id="L1971"></a><span class="ln">1971</span>          <span class="hljs-comment">// Verifying/Blocked, and any future case) is withdrawable — the two</span>
<a id="L1972"></a><span class="ln">1972</span>          <span class="hljs-comment">// terminal states are enumerated above as the exclusions, so this is</span>
<a id="L1973"></a><span class="ln">1973</span>          <span class="hljs-comment">// the safe direction to default a new LandingState case into.</span>
<a id="L1974"></a><span class="ln">1974</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1975"></a><span class="ln">1975</span>            <span class="hljs-keyword">let</span> wasAtFront <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> id
<a id="L1976"></a><span class="ln">1976</span>            <span class="hljs-keyword">let</span> withdrawn <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> }
<a id="L1977"></a><span class="ln">1977</span>            <span class="hljs-keyword">let</span> poppedQueue <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> x <span class="hljs-symbol">-&gt;</span> x <span class="hljs-symbol">&lt;&gt;</span> id)
<a id="L1978"></a><span class="ln">1978</span>            <span class="hljs-keyword">let</span> stateAfter <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id withdrawn state.<span class="hljs-title">Landings</span>; <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> poppedQueue }
<a id="L1979"></a><span class="ln">1979</span>            <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> wasAtFront <span class="hljs-keyword">then</span> advanceQueue stateAfter <span class="hljs-keyword">else</span> stateAfter, [], []
<a id="L1980"></a><span class="ln">1980</span>            <span class="hljs-title">Ok</span>(advanced,
<a id="L1981"></a><span class="ln">1981</span>               <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, withdrawn.<span class="hljs-title">State</span>) <span class="hljs-symbol">::</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingWithdrawn</span> id <span class="hljs-symbol">::</span> advEvents,
<a id="L1982"></a><span class="ln">1982</span>               advEffects)
<a id="L1983"></a><span class="ln">1983</span>  
<a id="L1984"></a><span class="ln">1984</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">SetIntegrationHead</span>(by, head, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1985"></a><span class="ln">1985</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L1986"></a><span class="ln">1986</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L1987"></a><span class="ln">1987</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L1988"></a><span class="ln">1988</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Authority</span>.present by state <span class="hljs-keyword">with</span>
<a id="L1989"></a><span class="ln">1989</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1990"></a><span class="ln">1990</span>          <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">IntegrationHead</span> <span class="hljs-symbol">=</span> head }
<a id="L1991"></a><span class="ln">1991</span>          <span class="hljs-title">Ok</span>(newState, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">IntegrationConfigured</span> head ], [])
<a id="L1992"></a><span class="ln">1992</span>  <span class="hljs-comment">// default policy: only a bound Conductor may (re)configure the</span>
<a id="L1993"></a><span class="ln">1993</span>          <span class="hljs-comment">// integration head — every other Authority (Member, Anonymous) is</span>
<a id="L1994"></a><span class="ln">1994</span>          <span class="hljs-comment">// refused; an empty seat is `ConductorVacant`.</span>
<a id="L1995"></a><span class="ln">1995</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(refuseConductorOnly clock by state)
<a id="L1996"></a><span class="ln">1996</span>  
<a id="L1997"></a><span class="ln">1997</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">VetoLanding</span>(by, id, reason, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L1998"></a><span class="ln">1998</span>        <span class="hljs-comment">// WHO MAY VETO (decided when a tool first issued this command, with the</span>
<a id="L1999"></a><span class="ln">1999</span>        <span class="hljs-comment">// evidence in `docs/mcp-tools.md`): a SEATED member who is not an</span>
<a id="L2000"></a><span class="ln">2000</span>        <span class="hljs-comment">// observer. The earlier design said &quot;any present member may object&quot; and</span>
<a id="L2001"></a><span class="ln">2001</span>        <span class="hljs-comment">// gated nothing, which let a caller with no seat at all (never joined, or</span>
<a id="L2002"></a><span class="ln">2002</span>        <span class="hljs-comment">// departed) block a landing, and an observer — a role defined as reading,</span>
<a id="L2003"></a><span class="ln">2003</span>        <span class="hljs-comment">// not deciding — hold the queue. A veto is a verdict on someone else&#39;s</span>
<a id="L2004"></a><span class="ln">2004</span>        <span class="hljs-comment">// work, so it needs a seat; an observer&#39;s seat does not carry verdicts.</span>
<a id="L2005"></a><span class="ln">2005</span>        <span class="hljs-comment">// The conductor may veto (it is a member too), and the cure for a veto</span>
<a id="L2006"></a><span class="ln">2006</span>        <span class="hljs-comment">// stays the conductor&#39;s: `ResolveVeto` below.</span>
<a id="L2007"></a><span class="ln">2007</span>        <span class="hljs-comment">//</span>
<a id="L2008"></a><span class="ln">2008</span>        <span class="hljs-comment">// A veto lands on a LIVE landing (Queued/Rebasing/Verifying). A landing</span>
<a id="L2009"></a><span class="ln">2009</span>        <span class="hljs-comment">// that is over (Landed/Withdrawn) is refused, never accepted as a no-op;</span>
<a id="L2010"></a><span class="ln">2010</span>        <span class="hljs-comment">// a landing already vetoed keeps its first vetoer and reason; and a</span>
<a id="L2011"></a><span class="ln">2011</span>        <span class="hljs-comment">// landing blocked for another reason keeps THAT diagnosis (a veto must</span>
<a id="L2012"></a><span class="ln">2012</span>        <span class="hljs-comment">// not relabel a rebase conflict as &quot;awaiting the conductor&quot;, which</span>
<a id="L2013"></a><span class="ln">2013</span>        <span class="hljs-comment">// `ResolveVeto` would then re-queue as if the conflict never happened).</span>
<a id="L2014"></a><span class="ln">2014</span>        <span class="hljs-comment">//</span>
<a id="L2015"></a><span class="ln">2015</span>        <span class="hljs-comment">// The pop (`blockAndPop`) is the roast-2day-cmd fix: a vetoed front</span>
<a id="L2016"></a><span class="ln">2016</span>        <span class="hljs-comment">// landing used to jam the whole serial queue behind it.</span>
<a id="L2017"></a><span class="ln">2017</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L2018"></a><span class="ln">2018</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L2019"></a><span class="ln">2019</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L2020"></a><span class="ln">2020</span>        <span class="hljs-keyword">let</span> standing <span class="hljs-symbol">=</span>
<a id="L2021"></a><span class="ln">2021</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Authority</span>.present by state <span class="hljs-keyword">with</span>
<a id="L2022"></a><span class="ln">2022</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _
<a id="L2023"></a><span class="ln">2023</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span>(_, <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Implementer</span>)
<a id="L2024"></a><span class="ln">2024</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span>(_, <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Verifier</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> ()
<a id="L2025"></a><span class="ln">2025</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span>(_, <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Observer</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">VetoRefused</span>(by, <span class="hljs-title">VetoRefusal</span>.<span class="hljs-title">ReadOnlyRole</span>))
<a id="L2026"></a><span class="ln">2026</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">VetoRefused</span>(by, <span class="hljs-title">VetoRefusal</span>.<span class="hljs-title">NotAMember</span>))
<a id="L2027"></a><span class="ln">2027</span>        <span class="hljs-keyword">match</span> standing <span class="hljs-keyword">with</span>
<a id="L2028"></a><span class="ln">2028</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L2029"></a><span class="ln">2029</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L2030"></a><span class="ln">2030</span>        <span class="hljs-comment">// Stored trimmed, bounded like a landing statement: a reason is read by the conductor and the requester.</span>
<a id="L2031"></a><span class="ln">2031</span>        <span class="hljs-keyword">let</span> reasonText <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> isNull reason <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> reason.<span class="hljs-title">Trim</span>()
<a id="L2032"></a><span class="ln">2032</span>        <span class="hljs-keyword">let</span> reasonVerdict <span class="hljs-symbol">=</span>
<a id="L2033"></a><span class="ln">2033</span>          <span class="hljs-keyword">if</span> reasonText.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">InvalidVetoReason</span> <span class="hljs-title">VetoReasonRefusal</span>.<span class="hljs-title">Blank</span>)
<a id="L2034"></a><span class="ln">2034</span>          <span class="hljs-keyword">elif</span> reasonText.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-title">Statement</span>.maxLength <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">InvalidVetoReason</span>(<span class="hljs-title">VetoReasonRefusal</span>.<span class="hljs-title">TooLong</span> <span class="hljs-title">Statement</span>.maxLength))
<a id="L2035"></a><span class="ln">2035</span>          <span class="hljs-keyword">else</span> <span class="hljs-title">Ok</span> ()
<a id="L2036"></a><span class="ln">2036</span>        <span class="hljs-keyword">match</span> reasonVerdict <span class="hljs-keyword">with</span>
<a id="L2037"></a><span class="ln">2037</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L2038"></a><span class="ln">2038</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L2039"></a><span class="ln">2039</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L2040"></a><span class="ln">2040</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L2041"></a><span class="ln">2041</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L2042"></a><span class="ln">2042</span>          <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L2043"></a><span class="ln">2043</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span>
<a id="L2044"></a><span class="ln">2044</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _
<a id="L2045"></a><span class="ln">2045</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2046"></a><span class="ln">2046</span>            <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span>
<a id="L2047"></a><span class="ln">2047</span>              blockAndPop state id req (<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">VetoedBy</span>(by, reasonText)) <span class="hljs-title">NextAction</span>.<span class="hljs-title">AwaitConductor</span>
<a id="L2048"></a><span class="ln">2048</span>            <span class="hljs-comment">// `blockAndPop` always yields at least one event (this landing&#39;s own</span>
<a id="L2049"></a><span class="ln">2049</span>            <span class="hljs-comment">// `LandingStateChanged`) — insert the dedicated `LandingVetoed` audit</span>
<a id="L2050"></a><span class="ln">2050</span>            <span class="hljs-comment">// event right after it, same relative order the pre-blockAndPop code</span>
<a id="L2051"></a><span class="ln">2051</span>            <span class="hljs-comment">// had, ahead of anything `advanceQueue` produced for the NEXT landing.</span>
<a id="L2052"></a><span class="ln">2052</span>            <span class="hljs-keyword">match</span> advEvents <span class="hljs-keyword">with</span>
<a id="L2053"></a><span class="ln">2053</span>            <span class="hljs-symbol">|</span> stateChanged <span class="hljs-symbol">::</span> rest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(advanced, stateChanged <span class="hljs-symbol">::</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingVetoed</span>(id, by, reasonText) <span class="hljs-symbol">::</span> rest, advEffects)
<a id="L2054"></a><span class="ln">2054</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(advanced, [ <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingVetoed</span>(id, by, reasonText) ], advEffects)
<a id="L2055"></a><span class="ln">2055</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">VetoedBy</span>(first, _), _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingAlreadyVetoed</span>(id, first))
<a id="L2056"></a><span class="ln">2056</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span> _
<a id="L2057"></a><span class="ln">2057</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _
<a id="L2058"></a><span class="ln">2058</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;queued, rebasing or verifying&quot;</span>))
<a id="L2059"></a><span class="ln">2059</span>  
<a id="L2060"></a><span class="ln">2060</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortCommand</span>.<span class="hljs-title">ResolveVeto</span>(by, id, scope) <span class="hljs-symbol">-&gt;</span>
<a id="L2061"></a><span class="ln">2061</span>        <span class="hljs-comment">// roast-2day-cmd &#167;1/&#167;RISK&#39;s missing conductor verb. Design choice</span>
<a id="L2062"></a><span class="ln">2062</span>        <span class="hljs-comment">// (armfix, cmd-handoff.md item B2 — documented here because the code</span>
<a id="L2063"></a><span class="ln">2063</span>        <span class="hljs-comment">// is the only place this decision will be read years from now):</span>
<a id="L2064"></a><span class="ln">2064</span>        <span class="hljs-comment">// RE-QUEUE the landing rather than mark it Withdrawn.</span>
<a id="L2065"></a><span class="ln">2065</span>        <span class="hljs-comment">//</span>
<a id="L2066"></a><span class="ln">2066</span>        <span class="hljs-comment">//   * A veto is the CONDUCTOR&#39;s call, not the requester&#39;s — unlike</span>
<a id="L2067"></a><span class="ln">2067</span>        <span class="hljs-comment">//     RebaseConflict/FailingTests (NextAction.RebaseAndResubmit, where</span>
<a id="L2068"></a><span class="ln">2068</span>        <span class="hljs-comment">//     the CODE is what&#39;s wrong and the REQUESTER must act), a veto</span>
<a id="L2069"></a><span class="ln">2069</span>        <span class="hljs-comment">//     commonly means &quot;hold on&quot; for a reason external to the landing</span>
<a id="L2070"></a><span class="ln">2070</span>        <span class="hljs-comment">//     itself (a policy question, a pending discussion) that the</span>
<a id="L2071"></a><span class="ln">2071</span>        <span class="hljs-comment">//     conductor, not the requester, is positioned to resolve. Forcing</span>
<a id="L2072"></a><span class="ln">2072</span>        <span class="hljs-comment">//     a `Withdrawn` + fresh `RequestLanding` would make the requester</span>
<a id="L2073"></a><span class="ln">2073</span>        <span class="hljs-comment">//     reconstruct `Claims`/`Commits`/`Statement` for a landing whose</span>
<a id="L2074"></a><span class="ln">2074</span>        <span class="hljs-comment">//     content was never in question — busywork with no safety benefit.</span>
<a id="L2075"></a><span class="ln">2075</span>        <span class="hljs-comment">//   * It is SAFE to re-Queue the original request as-is: `Claims` are</span>
<a id="L2076"></a><span class="ln">2076</span>        <span class="hljs-comment">//     re-validated at land time regardless (the `StaleClaimFence`</span>
<a id="L2077"></a><span class="ln">2077</span>        <span class="hljs-comment">//     check in `FastForwardCompleted`, Property 6) — if a presented</span>
<a id="L2078"></a><span class="ln">2078</span>        <span class="hljs-comment">//     claim went stale while this landing sat vetoed, that surfaces</span>
<a id="L2079"></a><span class="ln">2079</span>        <span class="hljs-comment">//     correctly on its own the next time it reaches the front, exactly</span>
<a id="L2080"></a><span class="ln">2080</span>        <span class="hljs-comment">//     as it would for any other requeued landing. No re-validation</span>
<a id="L2081"></a><span class="ln">2081</span>        <span class="hljs-comment">//     logic needs duplicating here.</span>
<a id="L2082"></a><span class="ln">2082</span>        <span class="hljs-comment">//   * Gated identically to `SetIntegrationHead`/`ReassignClaim`/</span>
<a id="L2083"></a><span class="ln">2083</span>        <span class="hljs-comment">//     `DelegateConductor` (`Authority.present by state =</span>
<a id="L2084"></a><span class="ln">2084</span>        <span class="hljs-comment">//     Authority.Conductor _`, else `NotConductor`) — only the</span>
<a id="L2085"></a><span class="ln">2085</span>        <span class="hljs-comment">//     conductor may clear a veto, matching `NextAction.AwaitConductor`.</span>
<a id="L2086"></a><span class="ln">2086</span>        <span class="hljs-keyword">match</span> checkScope scope <span class="hljs-keyword">with</span>
<a id="L2087"></a><span class="ln">2087</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L2088"></a><span class="ln">2088</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L2089"></a><span class="ln">2089</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Authority</span>.present by state <span class="hljs-keyword">with</span>
<a id="L2090"></a><span class="ln">2090</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2091"></a><span class="ln">2091</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind id state.<span class="hljs-title">Landings</span> <span class="hljs-keyword">with</span>
<a id="L2092"></a><span class="ln">2092</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">UnknownLanding</span> id)
<a id="L2093"></a><span class="ln">2093</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> req <span class="hljs-symbol">-&gt;</span>
<a id="L2094"></a><span class="ln">2094</span>            <span class="hljs-keyword">match</span> req.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L2095"></a><span class="ln">2095</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">VetoedBy</span> _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L2096"></a><span class="ln">2096</span>              <span class="hljs-keyword">let</span> requeued <span class="hljs-symbol">=</span> { req <span class="hljs-keyword">with</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span> }
<a id="L2097"></a><span class="ln">2097</span>              <span class="hljs-keyword">let</span> stateAfter <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add id requeued state.<span class="hljs-title">Landings</span>; <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">@</span> [ id ] }
<a id="L2098"></a><span class="ln">2098</span>              <span class="hljs-keyword">let</span> advanced, advEvents, advEffects <span class="hljs-symbol">=</span> advanceQueue stateAfter
<a id="L2099"></a><span class="ln">2099</span>              <span class="hljs-title">Ok</span>(advanced,
<a id="L2100"></a><span class="ln">2100</span>                 <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingStateChanged</span>(id, requeued.<span class="hljs-title">State</span>) <span class="hljs-symbol">::</span> <span class="hljs-title">CohortEvent</span>.<span class="hljs-title">LandingVetoResolved</span>(id, by) <span class="hljs-symbol">::</span> advEvents,
<a id="L2101"></a><span class="ln">2101</span>                 advEffects)
<a id="L2102"></a><span class="ln">2102</span>            <span class="hljs-comment">// default policy: ResolveVeto only clears a landing that is</span>
<a id="L2103"></a><span class="ln">2103</span>            <span class="hljs-comment">// actually Blocked(VetoedBy) — every other LandingState (it was</span>
<a id="L2104"></a><span class="ln">2104</span>            <span class="hljs-comment">// never vetoed, or it was vetoed and has since moved on) is</span>
<a id="L2105"></a><span class="ln">2105</span>            <span class="hljs-comment">// refused as out-of-order, by construction, for any case the DU</span>
<a id="L2106"></a><span class="ln">2106</span>            <span class="hljs-comment">// ever grows to.</span>
<a id="L2107"></a><span class="ln">2107</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CohortError</span>.<span class="hljs-title">LandingNotInExpectedState</span>(id, <span class="hljs-string">&quot;Blocked(VetoedBy)&quot;</span>))
<a id="L2108"></a><span class="ln">2108</span>        <span class="hljs-comment">// default policy: only a bound Conductor may resolve a veto — every</span>
<a id="L2109"></a><span class="ln">2109</span>        <span class="hljs-comment">// other Authority (Member, Anonymous) is refused, same as</span>
<a id="L2110"></a><span class="ln">2110</span>        <span class="hljs-comment">// SetIntegrationHead/ReassignClaim/DelegateConductor above; an empty</span>
<a id="L2111"></a><span class="ln">2111</span>        <span class="hljs-comment">// seat is `ConductorVacant` (nobody can clear the veto, so `AwaitConductor`</span>
<a id="L2112"></a><span class="ln">2112</span>        <span class="hljs-comment">// needs a conductor appointed — that is the honest answer, not &quot;ask the</span>
<a id="L2113"></a><span class="ln">2113</span>        <span class="hljs-comment">// conductor&quot; when there is none).</span>
<a id="L2114"></a><span class="ln">2114</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(refuseConductorOnly clock by state)
<a id="L2115"></a><span class="ln">2115</span>  
<a id="L2116"></a><span class="ln">2116</span>    <span class="hljs-comment">/// Every command&#39;s result passes through `stampSettlement`, so a landing&#39;s</span>
<a id="L2117"></a><span class="ln">2117</span>    <span class="hljs-comment">/// `Settlement` is derived from its `LandingState` in exactly one place and</span>
<a id="L2118"></a><span class="ln">2118</span>    <span class="hljs-comment">/// no terminal arm above has to stamp (or remember to un-stamp on re-queue).</span>
<a id="L2119"></a><span class="ln">2119</span>    <span class="hljs-keyword">let</span> decide (clock<span class="hljs-symbol">:</span> <span class="hljs-title">Clock</span>) (entropy<span class="hljs-symbol">:</span> <span class="hljs-title">Entropy</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (command<span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>)
<a id="L2120"></a><span class="ln">2120</span>        <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list <span class="hljs-symbol">*</span> <span class="hljs-title">CohortEffect</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list, <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2121"></a><span class="ln">2121</span>      decideRaw clock entropy state command
<a id="L2122"></a><span class="ln">2122</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> (newState, events, effects) <span class="hljs-symbol">-&gt;</span> stampSettlement clock newState, events, effects)
<a id="L2123"></a><span class="ln">2123</span>  
<a id="L2124"></a><span class="ln">2124</span>    <span class="hljs-comment">// ── The ledger IS the event store (&#167;5.2) ───────────────────────────────</span>
<a id="L2125"></a><span class="ln">2125</span>  
<a id="L2126"></a><span class="ln">2126</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2127"></a><span class="ln">2127</span>      <span class="hljs-comment">/// Dense, cohort-monotonic; also the `CohortFrame.Version` (&#167;5.2, &#167;5.7 — the</span>
<a id="L2128"></a><span class="ln">2128</span>      <span class="hljs-comment">/// separate frame-version counter earlier revisions had is deleted, &#167;1.6 #10).</span>
<a id="L2129"></a><span class="ln">2129</span>      <span class="hljs-title">Seq</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span>
<a id="L2130"></a><span class="ln">2130</span>      <span class="hljs-title">Clock</span><span class="hljs-symbol">:</span> <span class="hljs-title">Clock</span>
<a id="L2131"></a><span class="ln">2131</span>      <span class="hljs-title">Entropy</span><span class="hljs-symbol">:</span> <span class="hljs-title">Entropy</span>
<a id="L2132"></a><span class="ln">2132</span>      <span class="hljs-title">Command</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2133"></a><span class="ln">2133</span>      <span class="hljs-title">Events</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list
<a id="L2134"></a><span class="ln">2134</span>    }
<a id="L2135"></a><span class="ln">2135</span>  
<a id="L2136"></a><span class="ln">2136</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LedgerHead</span><span class="hljs-symbol">&lt;</span>&#39;m <span class="hljs-keyword">when</span> &#39;m<span class="hljs-symbol">:</span> comparison<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2137"></a><span class="ln">2137</span>      <span class="hljs-title">Seq</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span>
<a id="L2138"></a><span class="ln">2138</span>      <span class="hljs-title">State</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2139"></a><span class="ln">2139</span>    }
<a id="L2140"></a><span class="ln">2140</span>  
<a id="L2141"></a><span class="ln">2141</span>    <span class="hljs-comment">/// A recorded entry `decide` now REFUSES, so replay skipped it. Carries which row and why, because a skipped row</span>
<a id="L2142"></a><span class="ln">2142</span>    <span class="hljs-comment">/// is state the live owner once held that this replay does not.</span>
<a id="L2143"></a><span class="ln">2143</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">DroppedEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2144"></a><span class="ln">2144</span>      <span class="hljs-title">DroppedSeq</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span>
<a id="L2145"></a><span class="ln">2145</span>      <span class="hljs-title">DroppedCommand</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2146"></a><span class="ln">2146</span>      <span class="hljs-title">Refusal</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortError</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2147"></a><span class="ln">2147</span>    }
<a id="L2148"></a><span class="ln">2148</span>  
<a id="L2149"></a><span class="ln">2149</span>    <span class="hljs-comment">/// A recorded entry `decide` still accepts but now answers with DIFFERENT events than the ledger recorded. This is</span>
<a id="L2150"></a><span class="ln">2150</span>    <span class="hljs-comment">/// how a change to a policy the ledger does not store shows up: `Tick` derives who has gone silent from</span>
<a id="L2151"></a><span class="ln">2151</span>    <span class="hljs-comment">/// `leaseWindow` and what has aged out from `settledRetention`, so an old ledger replayed under a new constant</span>
<a id="L2152"></a><span class="ln">2152</span>    <span class="hljs-comment">/// reaches a different state with no error anywhere. The recorded events are the witness.</span>
<a id="L2153"></a><span class="ln">2153</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">DivergedEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2154"></a><span class="ln">2154</span>      <span class="hljs-title">DivergedSeq</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span>
<a id="L2155"></a><span class="ln">2155</span>      <span class="hljs-title">DivergedCommand</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortCommand</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2156"></a><span class="ln">2156</span>      <span class="hljs-title">Recorded</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list
<a id="L2157"></a><span class="ln">2157</span>      <span class="hljs-title">Replayed</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortEvent</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list
<a id="L2158"></a><span class="ln">2158</span>    }
<a id="L2159"></a><span class="ln">2159</span>  
<a id="L2160"></a><span class="ln">2160</span>    <span class="hljs-comment">/// What a replay produced AND what it had to skip or could not reproduce. `Head` is exactly what `replayHeadIn`</span>
<a id="L2161"></a><span class="ln">2161</span>    <span class="hljs-comment">/// returns; `Dropped` and `Diverged` are both empty for a ledger this build wrote.</span>
<a id="L2162"></a><span class="ln">2162</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ReplayAudit</span><span class="hljs-symbol">&lt;</span>&#39;m <span class="hljs-keyword">when</span> &#39;m<span class="hljs-symbol">:</span> comparison<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2163"></a><span class="ln">2163</span>      <span class="hljs-title">Head</span><span class="hljs-symbol">:</span> <span class="hljs-title">LedgerHead</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2164"></a><span class="ln">2164</span>      <span class="hljs-title">Dropped</span><span class="hljs-symbol">:</span> <span class="hljs-title">DroppedEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list
<a id="L2165"></a><span class="ln">2165</span>      <span class="hljs-title">Diverged</span><span class="hljs-symbol">:</span> <span class="hljs-title">DivergedEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list
<a id="L2166"></a><span class="ln">2166</span>    }
<a id="L2167"></a><span class="ln">2167</span>  
<a id="L2168"></a><span class="ln">2168</span>    <span class="hljs-comment">/// `CohortState` is never stored (&#167;5.2) — this is the only way to get one.</span>
<a id="L2169"></a><span class="ln">2169</span>    <span class="hljs-comment">/// Folds `decide` over the recorded (Clock, Entropy, Command) triples; never</span>
<a id="L2170"></a><span class="ln">2170</span>    <span class="hljs-comment">/// runs git, never runs a test, never spawns a process. An entry whose command</span>
<a id="L2171"></a><span class="ln">2171</span>    <span class="hljs-comment">/// no longer applies cleanly (it should not happen against a ledger this</span>
<a id="L2172"></a><span class="ln">2172</span>    <span class="hljs-comment">/// module itself produced) leaves the fold&#39;s state unchanged rather than</span>
<a id="L2173"></a><span class="ln">2173</span>    <span class="hljs-comment">/// throwing, so a corrupt tail cannot make replay itself unusable — and is</span>
<a id="L2174"></a><span class="ln">2174</span>    <span class="hljs-comment">/// RETURNED in `Dropped`, with its `Seq` and the refusal, so the caller can say so.</span>
<a id="L2175"></a><span class="ln">2175</span>    <span class="hljs-comment">///</span>
<a id="L2176"></a><span class="ln">2176</span>    <span class="hljs-comment">/// `Diverged` is the policy witness. The ledger stores no policy constants</span>
<a id="L2177"></a><span class="ln">2177</span>    <span class="hljs-comment">/// (`leaseWindow`, `settledRetention`), and adding them would change the</span>
<a id="L2178"></a><span class="ln">2178</span>    <span class="hljs-comment">/// persisted schema; every entry already stores the events `decide` returned,</span>
<a id="L2179"></a><span class="ln">2179</span>    <span class="hljs-comment">/// so a replay that no longer reproduces them has found the drift without a</span>
<a id="L2180"></a><span class="ln">2180</span>    <span class="hljs-comment">/// schema change and without refusing the ledger.</span>
<a id="L2181"></a><span class="ln">2181</span>    <span class="hljs-comment">///</span>
<a id="L2182"></a><span class="ln">2182</span>    <span class="hljs-comment">/// `scope` is the cohort the caller is reconstructing. It seeds the fold, so a</span>
<a id="L2183"></a><span class="ln">2183</span>    <span class="hljs-comment">/// ledger whose first entry is `OpenCohort scope` is idempotent against it and</span>
<a id="L2184"></a><span class="ln">2184</span>    <span class="hljs-comment">/// a ledger with NO `OpenCohort` (every v1 row — see `CohortLedgerExport` and</span>
<a id="L2185"></a><span class="ln">2185</span>    <span class="hljs-comment">/// `CohortLedgerSqlite`&#39;s migration) replays to exactly that scope. `Machine` is</span>
<a id="L2186"></a><span class="ln">2186</span>    <span class="hljs-comment">/// the right seed for those rows and is why `CohortState.empty` is machine-wide.</span>
<a id="L2187"></a><span class="ln">2187</span>    <span class="hljs-keyword">let</span> replayAuditIn (scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) (entries<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">ReplayAudit</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2188"></a><span class="ln">2188</span>      <span class="hljs-keyword">let</span> state, dropped, diverged <span class="hljs-symbol">=</span>
<a id="L2189"></a><span class="ln">2189</span>        entries
<a id="L2190"></a><span class="ln">2190</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L2191"></a><span class="ln">2191</span>          (<span class="hljs-keyword">fun</span> (state, dropped, diverged) entry <span class="hljs-symbol">-&gt;</span>
<a id="L2192"></a><span class="ln">2192</span>            <span class="hljs-keyword">match</span> decide entry.<span class="hljs-title">Clock</span> entry.<span class="hljs-title">Entropy</span> state entry.<span class="hljs-title">Command</span> <span class="hljs-keyword">with</span>
<a id="L2193"></a><span class="ln">2193</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(newState, events, _) <span class="hljs-symbol">-&gt;</span>
<a id="L2194"></a><span class="ln">2194</span>              <span class="hljs-keyword">let</span> diverged <span class="hljs-symbol">=</span>
<a id="L2195"></a><span class="ln">2195</span>                <span class="hljs-keyword">if</span> events <span class="hljs-symbol">=</span> entry.<span class="hljs-title">Events</span> <span class="hljs-keyword">then</span>
<a id="L2196"></a><span class="ln">2196</span>                  diverged
<a id="L2197"></a><span class="ln">2197</span>                <span class="hljs-keyword">else</span>
<a id="L2198"></a><span class="ln">2198</span>                  { <span class="hljs-title">DivergedSeq</span> <span class="hljs-symbol">=</span> entry.<span class="hljs-title">Seq</span>; <span class="hljs-title">DivergedCommand</span> <span class="hljs-symbol">=</span> entry.<span class="hljs-title">Command</span>; <span class="hljs-title">Recorded</span> <span class="hljs-symbol">=</span> entry.<span class="hljs-title">Events</span>; <span class="hljs-title">Replayed</span> <span class="hljs-symbol">=</span> events } <span class="hljs-symbol">::</span> diverged
<a id="L2199"></a><span class="ln">2199</span>              newState, dropped, diverged
<a id="L2200"></a><span class="ln">2200</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span>
<a id="L2201"></a><span class="ln">2201</span>              state, { <span class="hljs-title">DroppedSeq</span> <span class="hljs-symbol">=</span> entry.<span class="hljs-title">Seq</span>; <span class="hljs-title">DroppedCommand</span> <span class="hljs-symbol">=</span> entry.<span class="hljs-title">Command</span>; <span class="hljs-title">Refusal</span> <span class="hljs-symbol">=</span> refusal } <span class="hljs-symbol">::</span> dropped, diverged)
<a id="L2202"></a><span class="ln">2202</span>          (<span class="hljs-title">CohortState</span>.forScope scope, [], [])
<a id="L2203"></a><span class="ln">2203</span>      <span class="hljs-keyword">let</span> seq <span class="hljs-symbol">=</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryLast <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Seq</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0L</span><span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span>
<a id="L2204"></a><span class="ln">2204</span>      { <span class="hljs-title">Head</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> seq; <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> state }; <span class="hljs-title">Dropped</span> <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.rev dropped; <span class="hljs-title">Diverged</span> <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.rev diverged }
<a id="L2205"></a><span class="ln">2205</span>  
<a id="L2206"></a><span class="ln">2206</span>    <span class="hljs-comment">/// The state alone, for the callers that have no use for the audit.</span>
<a id="L2207"></a><span class="ln">2207</span>    <span class="hljs-keyword">let</span> replayIn (scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) (entries<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2208"></a><span class="ln">2208</span>      (replayAuditIn scope entries).<span class="hljs-title">Head</span>.<span class="hljs-title">State</span>
<a id="L2209"></a><span class="ln">2209</span>  
<a id="L2210"></a><span class="ln">2210</span>    <span class="hljs-comment">/// The v1-shaped replay: reconstructs the machine-wide cohort. Exactly</span>
<a id="L2211"></a><span class="ln">2211</span>    <span class="hljs-comment">/// `replayIn CohortScope.Machine` — kept as its own name because every</span>
<a id="L2212"></a><span class="ln">2212</span>    <span class="hljs-comment">/// pre-scope caller (the simulation specs, the inspector, the scrubber) means</span>
<a id="L2213"></a><span class="ln">2213</span>    <span class="hljs-comment">/// &quot;the cohort this ledger describes&quot; and was written before there was a second</span>
<a id="L2214"></a><span class="ln">2214</span>    <span class="hljs-comment">/// one.</span>
<a id="L2215"></a><span class="ln">2215</span>    <span class="hljs-keyword">let</span> replay (entries<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> replayIn <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span> entries
<a id="L2216"></a><span class="ln">2216</span>  
<a id="L2217"></a><span class="ln">2217</span>    <span class="hljs-comment">/// `replay` plus the `Seq` it landed on — `project`&#39;s other input. The scope is</span>
<a id="L2218"></a><span class="ln">2218</span>    <span class="hljs-comment">/// passed through to `replayIn` for the same reason `replay` seeds it.</span>
<a id="L2219"></a><span class="ln">2219</span>    <span class="hljs-keyword">let</span> replayHeadIn (scope<span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>) (entries<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">LedgerHead</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2220"></a><span class="ln">2220</span>      (replayAuditIn scope entries).<span class="hljs-title">Head</span>
<a id="L2221"></a><span class="ln">2221</span>  
<a id="L2222"></a><span class="ln">2222</span>    <span class="hljs-keyword">let</span> replayHead (entries<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">LedgerHead</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> replayHeadIn <span class="hljs-title">CohortScope</span>.<span class="hljs-title">Machine</span> entries
<a id="L2223"></a><span class="ln">2223</span>  
<a id="L2224"></a><span class="ln">2224</span>    <span class="hljs-comment">// ── The read model (&#167;5.7) ──────────────────────────────────────────────</span>
<a id="L2225"></a><span class="ln">2225</span>  
<a id="L2226"></a><span class="ln">2226</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Flags</span><span class="hljs-symbol">&gt;</span>]
<a id="L2227"></a><span class="ln">2227</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">FrameRegions</span> <span class="hljs-symbol">=</span>
<a id="L2228"></a><span class="ln">2228</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoRegions</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L2229"></a><span class="ln">2229</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Members</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span>
<a id="L2230"></a><span class="ln">2230</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Claims</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L2231"></a><span class="ln">2231</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Matrix</span> <span class="hljs-symbol">=</span> <span class="hljs-number">4</span>
<a id="L2232"></a><span class="ln">2232</span>      <span class="hljs-comment">/// The landing queue/state region (item added alongside `Landings`/</span>
<a id="L2233"></a><span class="ln">2233</span>      <span class="hljs-comment">/// `IntegrationHead` on `CohortFrame` — closes the gap the live</span>
<a id="L2234"></a><span class="ln">2234</span>      <span class="hljs-comment">/// multi-agent dogfood surfaced: `get_cohort_status`/`cohort://status`</span>
<a id="L2235"></a><span class="ln">2235</span>      <span class="hljs-comment">/// had no way to show landing progress at all, see `CohortFrame.Landings`&#39;</span>
<a id="L2236"></a><span class="ln">2236</span>      <span class="hljs-comment">/// doc comment).</span>
<a id="L2237"></a><span class="ln">2237</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Landings</span> <span class="hljs-symbol">=</span> <span class="hljs-number">8</span>
<a id="L2238"></a><span class="ln">2238</span>  
<a id="L2239"></a><span class="ln">2239</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L2240"></a><span class="ln">2240</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SeatState</span> <span class="hljs-symbol">=</span>
<a id="L2241"></a><span class="ln">2241</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Present</span>
<a id="L2242"></a><span class="ln">2242</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Departed</span> <span class="hljs-keyword">of</span> since<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L2243"></a><span class="ln">2243</span>  
<a id="L2244"></a><span class="ln">2244</span>    <span class="hljs-comment">/// One test outcome observation, per session, that `project` folds into the</span>
<a id="L2245"></a><span class="ln">2245</span>    <span class="hljs-comment">/// matrix bitplanes. `Member = None` is the integration session (row 0, &#167;5.3).</span>
<a id="L2246"></a><span class="ln">2246</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionSnapshot</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2247"></a><span class="ln">2247</span>      <span class="hljs-title">Member</span><span class="hljs-symbol">:</span> &#39;m option
<a id="L2248"></a><span class="ln">2248</span>      <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> string
<a id="L2249"></a><span class="ln">2249</span>      <span class="hljs-title">Generation</span><span class="hljs-symbol">:</span> int64
<a id="L2250"></a><span class="ln">2250</span>      <span class="hljs-title">PassingTests</span><span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span> list
<a id="L2251"></a><span class="ln">2251</span>      <span class="hljs-title">FailingTests</span><span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span> list
<a id="L2252"></a><span class="ln">2252</span>      <span class="hljs-title">StaleTests</span><span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span> list
<a id="L2253"></a><span class="ln">2253</span>    }
<a id="L2254"></a><span class="ln">2254</span>  
<a id="L2255"></a><span class="ln">2255</span>    <span class="hljs-comment">/// Flat and index-aligned (&#167;5.7): every renderer is an O(frame) array walk,</span>
<a id="L2256"></a><span class="ln">2256</span>    <span class="hljs-comment">/// never a `Map` lookup in the render loop. `Version` is the ledger `Seq` the</span>
<a id="L2257"></a><span class="ln">2257</span>    <span class="hljs-comment">/// frame was projected from — a scrubbed frame, a forked cohort and an MCP</span>
<a id="L2258"></a><span class="ln">2258</span>    <span class="hljs-comment">/// &quot;re-read from v&quot; name the same integer (&#167;1.6 #10).</span>
<a id="L2259"></a><span class="ln">2259</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L2260"></a><span class="ln">2260</span>      <span class="hljs-title">Version</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span>
<a id="L2261"></a><span class="ln">2261</span>      <span class="hljs-title">SessionGens</span><span class="hljs-symbol">:</span> int64[]
<a id="L2262"></a><span class="ln">2262</span>      <span class="hljs-title">Dirty</span><span class="hljs-symbol">:</span> <span class="hljs-title">FrameRegions</span>
<a id="L2263"></a><span class="ln">2263</span>      <span class="hljs-comment">/// Which cohort this frame is about, carried verbatim from</span>
<a id="L2264"></a><span class="ln">2264</span>      <span class="hljs-comment">/// `CohortState.Scope`. A caller holding ONLY a frame — the dashboard, the</span>
<a id="L2265"></a><span class="ln">2265</span>      <span class="hljs-comment">/// status text, a renderer that never sees `CohortState` — still knows which</span>
<a id="L2266"></a><span class="ln">2266</span>      <span class="hljs-comment">/// repository&#39;s claims and members it is looking at, which is the whole point</span>
<a id="L2267"></a><span class="ln">2267</span>      <span class="hljs-comment">/// now that one daemon serves several unrelated cohorts.</span>
<a id="L2268"></a><span class="ln">2268</span>      <span class="hljs-title">Scope</span><span class="hljs-symbol">:</span> <span class="hljs-title">CohortScope</span>
<a id="L2269"></a><span class="ln">2269</span>      <span class="hljs-comment">/// The `Conductor` binding (&#167;4.2), carried verbatim from</span>
<a id="L2270"></a><span class="ln">2270</span>      <span class="hljs-comment">/// `CohortState.Conductor` so a shell that only holds `CohortFrame` (never</span>
<a id="L2271"></a><span class="ln">2271</span>      <span class="hljs-comment">/// `CohortState`) can still resolve an `Authority` (Slice 3,</span>
<a id="L2272"></a><span class="ln">2272</span>      <span class="hljs-comment">/// cohort-integration-plan.md item 11) — see `Affordances.authorityOfMember`.</span>
<a id="L2273"></a><span class="ln">2273</span>      <span class="hljs-comment">/// `NeverBound` until the first member joins. It is the SAME closed DU, not</span>
<a id="L2274"></a><span class="ln">2274</span>      <span class="hljs-comment">/// a flattened option: the frame is what `authorityOfMember` reads, so if</span>
<a id="L2275"></a><span class="ln">2275</span>      <span class="hljs-comment">/// it lost the `Vacant` case the MCP gate would be back to granting a</span>
<a id="L2276"></a><span class="ln">2276</span>      <span class="hljs-comment">/// departed conductor&#39;s authority — the defect this shape exists to make</span>
<a id="L2277"></a><span class="ln">2277</span>      <span class="hljs-comment">/// unwritable.</span>
<a id="L2278"></a><span class="ln">2278</span>      <span class="hljs-title">Conductor</span><span class="hljs-symbol">:</span> <span class="hljs-title">ConductorBinding</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>
<a id="L2279"></a><span class="ln">2279</span>      <span class="hljs-title">MemberIds</span><span class="hljs-symbol">:</span> &#39;m[]
<a id="L2280"></a><span class="ln">2280</span>      <span class="hljs-title">MemberRole</span><span class="hljs-symbol">:</span> <span class="hljs-title">JoinableRole</span>[]
<a id="L2281"></a><span class="ln">2281</span>      <span class="hljs-title">MemberSeat</span><span class="hljs-symbol">:</span> <span class="hljs-title">SeatState</span>[]
<a id="L2282"></a><span class="ln">2282</span>      <span class="hljs-title">ClaimIds</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClaimId</span>[]
<a id="L2283"></a><span class="ln">2283</span>      <span class="hljs-title">ClaimScope</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>[]
<a id="L2284"></a><span class="ln">2284</span>      <span class="hljs-comment">/// Index into `MemberIds`; -1 when the claim is not currently `Held`</span>
<a id="L2285"></a><span class="ln">2285</span>      <span class="hljs-comment">/// (Orphaned/Released) — never a nullable holder field.</span>
<a id="L2286"></a><span class="ln">2286</span>      <span class="hljs-title">ClaimHolderIndex</span><span class="hljs-symbol">:</span> int[]
<a id="L2287"></a><span class="ln">2287</span>      <span class="hljs-title">ClaimFence</span><span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>fence<span class="hljs-symbol">&gt;</span>[]
<a id="L2288"></a><span class="ln">2288</span>      <span class="hljs-title">ClaimState</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClaimState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>[]
<a id="L2289"></a><span class="ln">2289</span>      <span class="hljs-title">TestIds</span><span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span>[]
<a id="L2290"></a><span class="ln">2290</span>      <span class="hljs-title">Pass</span><span class="hljs-symbol">:</span> bool[][]
<a id="L2291"></a><span class="ln">2291</span>      <span class="hljs-title">Fail</span><span class="hljs-symbol">:</span> bool[][]
<a id="L2292"></a><span class="ln">2292</span>      <span class="hljs-title">Stale</span><span class="hljs-symbol">:</span> bool[][]
<a id="L2293"></a><span class="ln">2293</span>      <span class="hljs-comment">/// ADDITIVE (dogfood gap closure — see the module-level scope note&#39;s</span>
<a id="L2294"></a><span class="ln">2294</span>      <span class="hljs-comment">/// history: `CohortDogfoodIntegrationTests.fs` proved live that</span>
<a id="L2295"></a><span class="ln">2295</span>      <span class="hljs-comment">/// `get_cohort_status`/`cohort://status` had NO landing-state field at</span>
<a id="L2296"></a><span class="ln">2296</span>      <span class="hljs-comment">/// all, forcing agents to infer a land indirectly from a claim</span>
<a id="L2297"></a><span class="ln">2297</span>      <span class="hljs-comment">/// auto-releasing). The `CohortState.IntegrationHead` binding this</span>
<a id="L2298"></a><span class="ln">2298</span>      <span class="hljs-comment">/// cohort&#39;s landings rebase onto and fast-forward into — sourced</span>
<a id="L2299"></a><span class="ln">2299</span>      <span class="hljs-comment">/// verbatim from `CohortState.IntegrationHead` (`Cohort.fs`, the</span>
<a id="L2300"></a><span class="ln">2300</span>      <span class="hljs-comment">/// `CohortState` record above), never re-derived.</span>
<a id="L2301"></a><span class="ln">2301</span>      <span class="hljs-title">IntegrationHead</span><span class="hljs-symbol">:</span> string
<a id="L2302"></a><span class="ln">2302</span>      <span class="hljs-comment">/// One row per `CohortState.Landings` entry, sorted by `LandingId` —</span>
<a id="L2303"></a><span class="ln">2303</span>      <span class="hljs-comment">/// same deterministic-order discipline as `ClaimIds`/`ClaimScope` above</span>
<a id="L2304"></a><span class="ln">2304</span>      <span class="hljs-comment">/// (property 10: frame identity is `(Version, SessionGens)`, so column</span>
<a id="L2305"></a><span class="ln">2305</span>      <span class="hljs-comment">/// order must be a pure function of state, never map-enumeration order).</span>
<a id="L2306"></a><span class="ln">2306</span>      <span class="hljs-title">LandingIds</span><span class="hljs-symbol">:</span> <span class="hljs-title">LandingId</span>[]
<a id="L2307"></a><span class="ln">2307</span>      <span class="hljs-comment">/// Index into `MemberIds`; -1 when the requester is not a current member</span>
<a id="L2308"></a><span class="ln">2308</span>      <span class="hljs-comment">/// (departed-and-purged, or a replay edge case) — never a nullable</span>
<a id="L2309"></a><span class="ln">2309</span>      <span class="hljs-comment">/// requester field, same discipline as `ClaimHolderIndex`.</span>
<a id="L2310"></a><span class="ln">2310</span>      <span class="hljs-title">LandingRequesterIndex</span><span class="hljs-symbol">:</span> int[]
<a id="L2311"></a><span class="ln">2311</span>      <span class="hljs-title">LandingStatement</span><span class="hljs-symbol">:</span> <span class="hljs-title">Statement</span>[]
<a id="L2312"></a><span class="ln">2312</span>      <span class="hljs-comment">/// `LandingRequest.Commits` flattened from `string list` to `string[]`</span>
<a id="L2313"></a><span class="ln">2313</span>      <span class="hljs-comment">/// per row — flat and index-aligned, never a `Map` walk in a renderer.</span>
<a id="L2314"></a><span class="ln">2314</span>      <span class="hljs-title">LandingCommits</span><span class="hljs-symbol">:</span> string[][]
<a id="L2315"></a><span class="ln">2315</span>      <span class="hljs-comment">/// The landing&#39;s full `LandingState&lt;&#39;m&gt;` — carries Queued/Rebasing/</span>
<a id="L2316"></a><span class="ln">2316</span>      <span class="hljs-comment">/// Verifying(progress)/Blocked(blocker,nextAction)/Landed(sha)/Withdrawn</span>
<a id="L2317"></a><span class="ln">2317</span>      <span class="hljs-comment">/// verbatim, the same &quot;store the real sub-DU&quot; discipline `ClaimState`</span>
<a id="L2318"></a><span class="ln">2318</span>      <span class="hljs-comment">/// already uses on this frame, rather than flattening to a status string</span>
<a id="L2319"></a><span class="ln">2319</span>      <span class="hljs-comment">/// and losing the blocker/next-action detail a renderer needs.</span>
<a id="L2320"></a><span class="ln">2320</span>      <span class="hljs-title">LandingState</span><span class="hljs-symbol">:</span> <span class="hljs-title">LandingState</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>[]
<a id="L2321"></a><span class="ln">2321</span>      <span class="hljs-comment">/// This landing&#39;s 0-based position in `CohortState.Queue`, or -1 when it</span>
<a id="L2322"></a><span class="ln">2322</span>      <span class="hljs-comment">/// is not currently queued (Landed/Withdrawn, or a state a corrupt</span>
<a id="L2323"></a><span class="ln">2323</span>      <span class="hljs-comment">/// ledger could produce). Position 0 is the only landing that may be</span>
<a id="L2324"></a><span class="ln">2324</span>      <span class="hljs-comment">/// `Rebasing`/`Verifying` (`Cohort.fs`&#39;s own FIFO invariant) — carried</span>
<a id="L2325"></a><span class="ln">2325</span>      <span class="hljs-comment">/// here so a renderer can show &quot;next in line&quot; without re-deriving it</span>
<a id="L2326"></a><span class="ln">2326</span>      <span class="hljs-comment">/// from `CohortState.Queue` (which the frame does not otherwise expose).</span>
<a id="L2327"></a><span class="ln">2327</span>      <span class="hljs-title">LandingQueuePosition</span><span class="hljs-symbol">:</span> int[]
<a id="L2328"></a><span class="ln">2328</span>    }
<a id="L2329"></a><span class="ln">2329</span>  
<a id="L2330"></a><span class="ln">2330</span>    <span class="hljs-comment">/// Pure. Identity of a frame is `(Version, SessionGens)` (property 10): the</span>
<a id="L2331"></a><span class="ln">2331</span>    <span class="hljs-comment">/// same ledger head and the same session generations always project the same</span>
<a id="L2332"></a><span class="ln">2332</span>    <span class="hljs-comment">/// frame — `Map.toArray`/`Array.sortBy` give every array a deterministic order,</span>
<a id="L2333"></a><span class="ln">2333</span>    <span class="hljs-comment">/// so two calls with equal inputs are structurally equal, not merely</span>
<a id="L2334"></a><span class="ln">2334</span>    <span class="hljs-comment">/// equivalent.</span>
<a id="L2335"></a><span class="ln">2335</span>    <span class="hljs-comment">///</span>
<a id="L2336"></a><span class="ln">2336</span>    <span class="hljs-comment">/// Data-oriented rewrite (sagefs-multiagent-vision.md &#167;3.4/&#167;7.4 perf budget):</span>
<a id="L2337"></a><span class="ln">2337</span>    <span class="hljs-comment">/// the original implementation built a fresh immutable, balanced-tree</span>
<a id="L2338"></a><span class="ln">2338</span>    <span class="hljs-comment">/// `Set&lt;TestId&gt;` per session per bitplane (`Set.ofList` — O(n log n) with an</span>
<a id="L2339"></a><span class="ln">2339</span>    <span class="hljs-comment">/// allocation on every tree rebalance) and then queried it once per test</span>
<a id="L2340"></a><span class="ln">2340</span>    <span class="hljs-comment">/// column — 33 tree builds+queries per call at 11 sessions &#215; 3 bitplanes,</span>
<a id="L2341"></a><span class="ln">2341</span>    <span class="hljs-comment">/// measured at p50≈77ms/p99≈84ms against a &lt;1ms p99 budget</span>
<a id="L2342"></a><span class="ln">2342</span>    <span class="hljs-comment">/// (CohortPerfBudgetTests.fs).</span>
<a id="L2343"></a><span class="ln">2343</span>    <span class="hljs-comment">///</span>
<a id="L2344"></a><span class="ln">2344</span>    <span class="hljs-comment">/// This version hashes every reported test-id string AT MOST ONCE (a first</span>
<a id="L2345"></a><span class="ln">2345</span>    <span class="hljs-comment">/// profiling pass — before this rewrite the &quot;shared `Dictionary`&quot; version</span>
<a id="L2346"></a><span class="ln">2346</span>    <span class="hljs-comment">/// still hashed each of the ~77,000 reported outcomes TWICE: once to</span>
<a id="L2347"></a><span class="ln">2347</span>    <span class="hljs-comment">/// discover the distinct set, once more in `TryGetValue` while writing</span>
<a id="L2348"></a><span class="ln">2348</span>    <span class="hljs-comment">/// bits — split ~3.0ms/~3.6ms of a ~9ms call in `dotnet fsi` phase timing).</span>
<a id="L2349"></a><span class="ln">2349</span>    <span class="hljs-comment">/// A single pass assigns each newly-seen `TestId` a FIRST-SEEN integer</span>
<a id="L2350"></a><span class="ln">2350</span>    <span class="hljs-comment">/// column index (one dictionary probe per occurrence — unavoidable, this is</span>
<a id="L2351"></a><span class="ln">2351</span>    <span class="hljs-comment">/// the dedup) and records each hit as that plain `int` in a per-(session,</span>
<a id="L2352"></a><span class="ln">2352</span>    <span class="hljs-comment">/// bitplane) buffer — no second string hash. Only once the distinct set is</span>
<a id="L2353"></a><span class="ln">2353</span>    <span class="hljs-comment">/// complete do we sort it into the frame&#39;s canonical column order and</span>
<a id="L2354"></a><span class="ln">2354</span>    <span class="hljs-comment">/// derive an `int[] -&gt; int[]` PERMUTATION (first-seen index -&gt; final sorted</span>
<a id="L2355"></a><span class="ln">2355</span>    <span class="hljs-comment">/// column, one dictionary probe per DISTINCT id, not per occurrence). The</span>
<a id="L2356"></a><span class="ln">2356</span>    <span class="hljs-comment">/// second pass turns the recorded hits into the final `bool[]` rows via</span>
<a id="L2357"></a><span class="ln">2357</span>    <span class="hljs-comment">/// that permutation — plain integer array indexing, never a string hash.</span>
<a id="L2358"></a><span class="ln">2358</span>    <span class="hljs-comment">/// Same `CohortFrame` shape, same sorted-column order (`Array.sortInPlaceBy`</span>
<a id="L2359"></a><span class="ln">2359</span>    <span class="hljs-comment">/// on the identical key selector `Array.sortBy` used) — proven</span>
<a id="L2360"></a><span class="ln">2360</span>    <span class="hljs-comment">/// output-identical against the pre-optimization implementation by</span>
<a id="L2361"></a><span class="ln">2361</span>    <span class="hljs-comment">/// `CohortProjectEquivalenceTests.fs`&#39;s property test.</span>
<a id="L2362"></a><span class="ln">2362</span>    <span class="hljs-keyword">let</span> project (head<span class="hljs-symbol">:</span> <span class="hljs-title">LedgerHead</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) (snapshots<span class="hljs-symbol">:</span> <span class="hljs-title">SessionSnapshot</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>[]) <span class="hljs-symbol">:</span> <span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L2363"></a><span class="ln">2363</span>      <span class="hljs-keyword">let</span> members <span class="hljs-symbol">=</span> head.<span class="hljs-title">State</span>.<span class="hljs-title">Members</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toArray
<a id="L2364"></a><span class="ln">2364</span>      <span class="hljs-keyword">let</span> memberIds <span class="hljs-symbol">=</span> members <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map fst
<a id="L2365"></a><span class="ln">2365</span>      <span class="hljs-keyword">let</span> memberIndex <span class="hljs-symbol">=</span> <span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span>&#39;m, int<span class="hljs-symbol">&gt;</span>(memberIds.<span class="hljs-title">Length</span>)
<a id="L2366"></a><span class="ln">2366</span>      <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. memberIds.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L2367"></a><span class="ln">2367</span>        memberIndex.[memberIds.[i]] <span class="hljs-symbol">&lt;-</span> i
<a id="L2368"></a><span class="ln">2368</span>      <span class="hljs-keyword">let</span> memberIndexOf who <span class="hljs-symbol">=</span>
<a id="L2369"></a><span class="ln">2369</span>        <span class="hljs-keyword">match</span> memberIndex.<span class="hljs-title">TryGetValue</span> who <span class="hljs-keyword">with</span>
<a id="L2370"></a><span class="ln">2370</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, i <span class="hljs-symbol">-&gt;</span> i
<a id="L2371"></a><span class="ln">2371</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L2372"></a><span class="ln">2372</span>  
<a id="L2373"></a><span class="ln">2373</span>      <span class="hljs-keyword">let</span> claims <span class="hljs-symbol">=</span> head.<span class="hljs-title">State</span>.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toArray
<a id="L2374"></a><span class="ln">2374</span>  
<a id="L2375"></a><span class="ln">2375</span>      <span class="hljs-comment">// ── Landings (additive — dogfood gap closure) ──────────────────────────</span>
<a id="L2376"></a><span class="ln">2376</span>      <span class="hljs-comment">// Sorted by LandingId for the same deterministic-order reason ClaimIds</span>
<a id="L2377"></a><span class="ln">2377</span>      <span class="hljs-comment">// is sorted (Map.toArray on a comparison-keyed Map is already key-order,</span>
<a id="L2378"></a><span class="ln">2378</span>      <span class="hljs-comment">// so this is `Map.toArray`&#39;s natural order — spelled out via `Array.sortBy`</span>
<a id="L2379"></a><span class="ln">2379</span>      <span class="hljs-comment">// to make the ordering contract explicit rather than incidental).</span>
<a id="L2380"></a><span class="ln">2380</span>      <span class="hljs-keyword">let</span> landings <span class="hljs-symbol">=</span>
<a id="L2381"></a><span class="ln">2381</span>        head.<span class="hljs-title">State</span>.<span class="hljs-title">Landings</span>
<a id="L2382"></a><span class="ln">2382</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toArray
<a id="L2383"></a><span class="ln">2383</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sortBy (<span class="hljs-keyword">fun</span> (<span class="hljs-title">LandingId</span> lid, _) <span class="hljs-symbol">-&gt;</span> lid)
<a id="L2384"></a><span class="ln">2384</span>      <span class="hljs-keyword">let</span> queuePosition <span class="hljs-symbol">=</span>
<a id="L2385"></a><span class="ln">2385</span>        <span class="hljs-keyword">let</span> positions <span class="hljs-symbol">=</span> <span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LandingId</span>, int<span class="hljs-symbol">&gt;</span>(head.<span class="hljs-title">State</span>.<span class="hljs-title">Queue</span>.<span class="hljs-title">Length</span>)
<a id="L2386"></a><span class="ln">2386</span>        head.<span class="hljs-title">State</span>.<span class="hljs-title">Queue</span>
<a id="L2387"></a><span class="ln">2387</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iteri (<span class="hljs-keyword">fun</span> i lid <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (positions.<span class="hljs-title">ContainsKey</span> lid) <span class="hljs-keyword">then</span> positions.[lid] <span class="hljs-symbol">&lt;-</span> i)
<a id="L2388"></a><span class="ln">2388</span>        landings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (lid, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> positions.<span class="hljs-title">TryGetValue</span> lid <span class="hljs-keyword">with</span> <span class="hljs-literal">true</span>, i <span class="hljs-symbol">-&gt;</span> i <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>)
<a id="L2389"></a><span class="ln">2389</span>  
<a id="L2390"></a><span class="ln">2390</span>      <span class="hljs-comment">// ── One combined pass over every reported test outcome ─────────────────</span>
<a id="L2391"></a><span class="ln">2391</span>      <span class="hljs-comment">// Each occurrence costs exactly one dictionary probe (assign-or-look-up a</span>
<a id="L2392"></a><span class="ln">2392</span>      <span class="hljs-comment">// first-seen column index) — never a second one later. The FINAL (sorted)</span>
<a id="L2393"></a><span class="ln">2393</span>      <span class="hljs-comment">// column position is not yet known here, so each hit is recorded as a</span>
<a id="L2394"></a><span class="ln">2394</span>      <span class="hljs-comment">// first-seen index into a per-(session, bitplane) `ResizeArray&lt;int&gt;` —</span>
<a id="L2395"></a><span class="ln">2395</span>      <span class="hljs-comment">// a compact, contiguous int buffer, not a re-hashed string. (A variant</span>
<a id="L2396"></a><span class="ln">2396</span>      <span class="hljs-comment">// that pre-sized these via an up-front `List.length` pass measured no</span>
<a id="L2397"></a><span class="ln">2397</span>      <span class="hljs-comment">// better — sometimes worse — than this simpler grow-as-you-go version;</span>
<a id="L2398"></a><span class="ln">2398</span>      <span class="hljs-comment">// the extra list traversal cost as much as the reallocations it saved.)</span>
<a id="L2399"></a><span class="ln">2399</span>      <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> snapshots.<span class="hljs-title">Length</span>
<a id="L2400"></a><span class="ln">2400</span>      <span class="hljs-keyword">let</span> firstSeenIndex <span class="hljs-symbol">=</span> <span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestId</span>, int<span class="hljs-symbol">&gt;</span>()
<a id="L2401"></a><span class="ln">2401</span>      <span class="hljs-keyword">let</span> firstSeenIds <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestId</span><span class="hljs-symbol">&gt;</span>()
<a id="L2402"></a><span class="ln">2402</span>      <span class="hljs-keyword">let</span> indexOf (t<span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span>) <span class="hljs-symbol">=</span>
<a id="L2403"></a><span class="ln">2403</span>        <span class="hljs-keyword">match</span> firstSeenIndex.<span class="hljs-title">TryGetValue</span> t <span class="hljs-keyword">with</span>
<a id="L2404"></a><span class="ln">2404</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, i <span class="hljs-symbol">-&gt;</span> i
<a id="L2405"></a><span class="ln">2405</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L2406"></a><span class="ln">2406</span>          <span class="hljs-keyword">let</span> i <span class="hljs-symbol">=</span> firstSeenIds.<span class="hljs-title">Count</span>
<a id="L2407"></a><span class="ln">2407</span>          firstSeenIndex.[t] <span class="hljs-symbol">&lt;-</span> i
<a id="L2408"></a><span class="ln">2408</span>          firstSeenIds.<span class="hljs-title">Add</span> t
<a id="L2409"></a><span class="ln">2409</span>          i
<a id="L2410"></a><span class="ln">2410</span>      <span class="hljs-keyword">let</span> passHits <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.init n (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>())
<a id="L2411"></a><span class="ln">2411</span>      <span class="hljs-keyword">let</span> failHits <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.init n (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>())
<a id="L2412"></a><span class="ln">2412</span>      <span class="hljs-keyword">let</span> staleHits <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.init n (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>())
<a id="L2413"></a><span class="ln">2413</span>      <span class="hljs-keyword">for</span> si <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. n <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L2414"></a><span class="ln">2414</span>        <span class="hljs-keyword">let</span> s <span class="hljs-symbol">=</span> snapshots.[si]
<a id="L2415"></a><span class="ln">2415</span>        <span class="hljs-keyword">for</span> t <span class="hljs-keyword">in</span> s.<span class="hljs-title">PassingTests</span> <span class="hljs-keyword">do</span> passHits.[si].<span class="hljs-title">Add</span>(indexOf t)
<a id="L2416"></a><span class="ln">2416</span>        <span class="hljs-keyword">for</span> t <span class="hljs-keyword">in</span> s.<span class="hljs-title">FailingTests</span> <span class="hljs-keyword">do</span> failHits.[si].<span class="hljs-title">Add</span>(indexOf t)
<a id="L2417"></a><span class="ln">2417</span>        <span class="hljs-keyword">for</span> t <span class="hljs-keyword">in</span> s.<span class="hljs-title">StaleTests</span> <span class="hljs-keyword">do</span> staleHits.[si].<span class="hljs-title">Add</span>(indexOf t)
<a id="L2418"></a><span class="ln">2418</span>  
<a id="L2419"></a><span class="ln">2419</span>      <span class="hljs-comment">// Sort the discovered ids into the frame&#39;s canonical column order, then</span>
<a id="L2420"></a><span class="ln">2420</span>      <span class="hljs-comment">// derive the first-seen -&gt; final-column permutation — one dictionary</span>
<a id="L2421"></a><span class="ln">2421</span>      <span class="hljs-comment">// probe per DISTINCT id (into the same `firstSeenIndex` built above),</span>
<a id="L2422"></a><span class="ln">2422</span>      <span class="hljs-comment">// not per occurrence.</span>
<a id="L2423"></a><span class="ln">2423</span>      <span class="hljs-keyword">let</span> testIds <span class="hljs-symbol">=</span> firstSeenIds.<span class="hljs-title">ToArray</span>()
<a id="L2424"></a><span class="ln">2424</span>      <span class="hljs-title">Array</span>.sortInPlaceBy (<span class="hljs-keyword">fun</span> (<span class="hljs-title">TestId</span> t) <span class="hljs-symbol">-&gt;</span> t) testIds
<a id="L2425"></a><span class="ln">2425</span>      <span class="hljs-keyword">let</span> permute <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.zeroCreate<span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> testIds.<span class="hljs-title">Length</span>
<a id="L2426"></a><span class="ln">2426</span>      <span class="hljs-keyword">for</span> finalIdx <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. testIds.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L2427"></a><span class="ln">2427</span>        permute.[firstSeenIndex.[testIds.[finalIdx]]] <span class="hljs-symbol">&lt;-</span> finalIdx
<a id="L2428"></a><span class="ln">2428</span>  
<a id="L2429"></a><span class="ln">2429</span>      <span class="hljs-comment">// Materialize each bitplane&#39;s rows from the recorded hits — plain integer</span>
<a id="L2430"></a><span class="ln">2430</span>      <span class="hljs-comment">// indexing through `permute`, never a string hash.</span>
<a id="L2431"></a><span class="ln">2431</span>      <span class="hljs-keyword">let</span> rowsFrom (hits<span class="hljs-symbol">:</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>[]) <span class="hljs-symbol">=</span>
<a id="L2432"></a><span class="ln">2432</span>        hits
<a id="L2433"></a><span class="ln">2433</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> h <span class="hljs-symbol">-&gt;</span>
<a id="L2434"></a><span class="ln">2434</span>          <span class="hljs-keyword">let</span> row <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.zeroCreate<span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span> testIds.<span class="hljs-title">Length</span>
<a id="L2435"></a><span class="ln">2435</span>          <span class="hljs-keyword">for</span> fsIdx <span class="hljs-keyword">in</span> h <span class="hljs-keyword">do</span>
<a id="L2436"></a><span class="ln">2436</span>            row.[permute.[fsIdx]] <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L2437"></a><span class="ln">2437</span>          row)
<a id="L2438"></a><span class="ln">2438</span>  
<a id="L2439"></a><span class="ln">2439</span>      {
<a id="L2440"></a><span class="ln">2440</span>        <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> head.<span class="hljs-title">Seq</span>
<a id="L2441"></a><span class="ln">2441</span>        <span class="hljs-title">SessionGens</span> <span class="hljs-symbol">=</span> snapshots <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Generation</span>)
<a id="L2442"></a><span class="ln">2442</span>        <span class="hljs-title">Dirty</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FrameRegions</span>.<span class="hljs-title">Members</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">FrameRegions</span>.<span class="hljs-title">Claims</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">FrameRegions</span>.<span class="hljs-title">Matrix</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">FrameRegions</span>.<span class="hljs-title">Landings</span>
<a id="L2443"></a><span class="ln">2443</span>        <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> head.<span class="hljs-title">State</span>.<span class="hljs-title">Scope</span>
<a id="L2444"></a><span class="ln">2444</span>        <span class="hljs-title">Conductor</span> <span class="hljs-symbol">=</span> head.<span class="hljs-title">State</span>.<span class="hljs-title">Conductor</span>
<a id="L2445"></a><span class="ln">2445</span>        <span class="hljs-title">MemberIds</span> <span class="hljs-symbol">=</span> memberIds
<a id="L2446"></a><span class="ln">2446</span>        <span class="hljs-title">MemberRole</span> <span class="hljs-symbol">=</span> members <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, r) <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Role</span>)
<a id="L2447"></a><span class="ln">2447</span>        <span class="hljs-title">MemberSeat</span> <span class="hljs-symbol">=</span>
<a id="L2448"></a><span class="ln">2448</span>          members
<a id="L2449"></a><span class="ln">2449</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, r) <span class="hljs-symbol">-&gt;</span>
<a id="L2450"></a><span class="ln">2450</span>            <span class="hljs-keyword">match</span> r.<span class="hljs-title">Presence</span> <span class="hljs-keyword">with</span>
<a id="L2451"></a><span class="ln">2451</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span>
<a id="L2452"></a><span class="ln">2452</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">MemberPresence</span>.<span class="hljs-title">Departed</span> since <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> since)
<a id="L2453"></a><span class="ln">2453</span>        <span class="hljs-title">ClaimIds</span> <span class="hljs-symbol">=</span> claims <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map fst
<a id="L2454"></a><span class="ln">2454</span>        <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">=</span> claims <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Scope</span>)
<a id="L2455"></a><span class="ln">2455</span>        <span class="hljs-title">ClaimHolderIndex</span> <span class="hljs-symbol">=</span>
<a id="L2456"></a><span class="ln">2456</span>          claims
<a id="L2457"></a><span class="ln">2457</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span>
<a id="L2458"></a><span class="ln">2458</span>            <span class="hljs-keyword">match</span> c.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L2459"></a><span class="ln">2459</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-symbol">-&gt;</span> memberIndexOf holder
<a id="L2460"></a><span class="ln">2460</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _
<a id="L2461"></a><span class="ln">2461</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>)
<a id="L2462"></a><span class="ln">2462</span>        <span class="hljs-title">ClaimFence</span> <span class="hljs-symbol">=</span> claims <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Fence</span>)
<a id="L2463"></a><span class="ln">2463</span>        <span class="hljs-title">ClaimState</span> <span class="hljs-symbol">=</span> claims <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, c) <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">State</span>)
<a id="L2464"></a><span class="ln">2464</span>        <span class="hljs-title">TestIds</span> <span class="hljs-symbol">=</span> testIds
<a id="L2465"></a><span class="ln">2465</span>        <span class="hljs-title">Pass</span> <span class="hljs-symbol">=</span> rowsFrom passHits
<a id="L2466"></a><span class="ln">2466</span>        <span class="hljs-title">Fail</span> <span class="hljs-symbol">=</span> rowsFrom failHits
<a id="L2467"></a><span class="ln">2467</span>        <span class="hljs-title">Stale</span> <span class="hljs-symbol">=</span> rowsFrom staleHits
<a id="L2468"></a><span class="ln">2468</span>        <span class="hljs-title">IntegrationHead</span> <span class="hljs-symbol">=</span> head.<span class="hljs-title">State</span>.<span class="hljs-title">IntegrationHead</span>
<a id="L2469"></a><span class="ln">2469</span>        <span class="hljs-title">LandingIds</span> <span class="hljs-symbol">=</span> landings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map fst
<a id="L2470"></a><span class="ln">2470</span>        <span class="hljs-title">LandingRequesterIndex</span> <span class="hljs-symbol">=</span> landings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, l) <span class="hljs-symbol">-&gt;</span> memberIndexOf l.<span class="hljs-title">Requester</span>)
<a id="L2471"></a><span class="ln">2471</span>        <span class="hljs-title">LandingStatement</span> <span class="hljs-symbol">=</span> landings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, l) <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Statement</span>)
<a id="L2472"></a><span class="ln">2472</span>        <span class="hljs-title">LandingCommits</span> <span class="hljs-symbol">=</span> landings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, l) <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Commits</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.toArray)
<a id="L2473"></a><span class="ln">2473</span>        <span class="hljs-title">LandingState</span> <span class="hljs-symbol">=</span> landings <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (_, l) <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">State</span>)
<a id="L2474"></a><span class="ln">2474</span>        <span class="hljs-title">LandingQueuePosition</span> <span class="hljs-symbol">=</span> queuePosition
<a id="L2475"></a><span class="ln">2475</span>      }
<a id="L2476"></a><span class="ln">2476</span>  
</pre></body></html>