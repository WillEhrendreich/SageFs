<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Capability.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/Capability.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">MemberTable</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Per-run member capabilities: tokens the conductor mints so an orchestrator</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// (Nehemiah) can run N agents as N distinct cohort members, scoped, expiring</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// and revocable. Phase 2 of cohort-member-identity-as-capability.md, but not</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// built the way that doc sketched it.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// The doc minted the token inside `Cohort.decide` from its entropy. Every</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// ledger row stores the entropy that command used, so that design would write</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// the token in plaintext to the persisted ledger, its exports and the replay</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// files. Here the token is drawn at the edge, shown once, and only its SHA-256</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// reaches this module. The capability table is its own pure reducer, outside</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// the event ledger, and the cohort sees a token holder as an ordinary member</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// whose id is `MemberId.Capability &lt;fingerprint&gt;`.</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">///</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// What this module decides, all of it pure (time is a parameter, randomness</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// never enters):</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///   - a grant is a closed role preset, a canonical scope prefix, a route binding (the session or</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///     checkout it may act on, never &quot;anything&quot;) and an expiry;</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///   - a grant can never be wider than its minter&#39;s (`Grant.isNarrowerOrEqual`,</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///     a partial order the property tests check), and a request that is wider</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///     is refused with the widenings named, never clamped;</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///   - a revoked token stays revoked, whatever happens to it afterwards;</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///   - a token that is not used for a cohort lease window lapses, the way a</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///     silent member&#39;s seat does, and no token outlives its own expiry;</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///   - the tool allow-list is the preset&#39;s set of tool CLASSES, a closed DU.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///     There is no free-form allow-list, and a tool nobody classified is refused.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">///</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// A scope prefix is policy, not containment: it refuses a claim, an eval</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// routed by the daemon and a landing outside it, but a process that can write</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// the files can still write them. Nehemiah&#39;s sandbox is the containment. And</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// any grant that includes `Eval` can run arbitrary code as the daemon&#39;s OS</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// user, so the narrow presets are the ones that mean something against a</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// hostile agent.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Capability</span> <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">// ── Scope prefix ──────────────────────────────────────────────────────────</span>
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// A canonical repo-relative directory a grant is confined to. The empty</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-comment">/// prefix is the whole repo. Constructed only by `ScopePrefix.tryParse`, so</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-comment">/// a prefix is always canonical and `src/Foo/../Bar` cannot be one.</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ScopePrefix</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">ScopePrefix</span> <span class="hljs-keyword">of</span> string
<a id="L47"></a><span class="ln">  47</span>  
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-comment">/// Why a scope is not a prefix. The one decision every mint surface (the `mint_member` tool, `POST</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// /api/members/mint` and `sagefs member mint --scope`) shares, because none of them can build a</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// `ScopePrefix` any other way.</span>
<a id="L51"></a><span class="ln">  51</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ScopeParseRefusal</span> <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-comment">/// A list: the text holds a `,` or `;`. A prefix is ONE directory and neither character separates paths,</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-comment">/// so a list read as one prefix names a directory that exists nowhere and covers no claim.</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ListOfPrefixes</span> <span class="hljs-keyword">of</span> given<span class="hljs-symbol">:</span> string
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-comment">/// Not a repo-relative path at all (rooted, or it climbs out of the repo).</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Path</span> <span class="hljs-keyword">of</span> <span class="hljs-title">PathRefusal</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ScopePrefix</span> <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">:</span> <span class="hljs-title">ScopePrefix</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ScopePrefix</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-comment">/// The characters that make a scope a list. A directory whose name holds one cannot be a scope.</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-keyword">let</span> listSeparators <span class="hljs-symbol">:</span> char array <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> &#39;,&#39;; &#39;;&#39; <span class="hljs-symbol">|</span>]
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-comment">/// The one canonical directory `raw` names, or why it is not one. Every prefix this returns covers at</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-comment">/// least a file directly under its own directory.</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">let</span> tryParse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ScopePrefix</span>, <span class="hljs-title">ScopeParseRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-keyword">match</span> raw.<span class="hljs-title">IndexOfAny</span> listSeparators <span class="hljs-keyword">with</span>
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimPath</span>.tryCanonical raw <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map <span class="hljs-title">ScopePrefix</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError <span class="hljs-title">ScopeParseRefusal</span>.<span class="hljs-title">Path</span>
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ScopeParseRefusal</span>.<span class="hljs-title">ListOfPrefixes</span> raw)
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">ScopePrefix</span> canonical) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> canonical
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pathWithin (path<span class="hljs-symbol">:</span> string) (prefix<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-title">PathContainment</span>.isWithinCanonical prefix path
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-comment">/// `inner` is `outer` or a directory under it. A partial order.</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">let</span> isWithin (<span class="hljs-title">ScopePrefix</span> inner) (<span class="hljs-title">ScopePrefix</span> outer) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span> pathWithin inner outer
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> directoryOf (canonicalFsproj<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-keyword">match</span> canonicalFsproj.<span class="hljs-title">LastIndexOf</span> &#39;<span class="hljs-symbol">/</span>&#39; <span class="hljs-keyword">with</span>
<a id="L82"></a><span class="ln">  82</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-symbol">|</span> i <span class="hljs-symbol">-&gt;</span> canonicalFsproj.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, i)
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-comment">/// Whether a claim over `scope` stays inside the prefix. A file is covered</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-comment">/// when its path is under the prefix; a project claim covers its whole</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-comment">/// directory, so the project&#39;s directory must be. A path that cannot be</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-comment">/// canonicalized (it escapes the repo, or is rooted) is covered by nothing.</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-keyword">let</span> covers (<span class="hljs-title">ScopePrefix</span> prefix) (scope<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ClaimScope</span>.tryCanonical scope <span class="hljs-keyword">with</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> path) <span class="hljs-symbol">-&gt;</span> pathWithin path prefix
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> path) <span class="hljs-symbol">-&gt;</span> pathWithin (directoryOf path) prefix
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// A name that is not one of a closed set, with the names that are.</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">UnknownName</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Given</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Expected</span><span class="hljs-symbol">:</span> string list }
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">// ── Roles: closed presets over closed tool classes ────────────────────────</span>
<a id="L99"></a><span class="ln">  99</span>  
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-comment">/// What a tool does, coarsely. A role is a set of these, never a list of tool</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">/// names, so a new tool forces one decision (its class) and every role then</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">/// has an answer for it.</span>
<a id="L103"></a><span class="ln"> 103</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ToolClass</span> <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-comment">/// Read the cohort: members, claims, landings.</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortRead</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-comment">/// Join or leave the cohort.</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortMembership</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-comment">/// Claim a scope, release it, queue a landing, withdraw your own landing.</span>
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortWork</span>
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-comment">/// Object to a landing with a reason. A verdict on someone else&#39;s work, so</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-comment">/// the Verifier preset holds it and the Observer and Analysis presets do not.</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortReview</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-comment">/// Reassign claims, hand the conductor seat on, clear a veto, configure the</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-comment">/// integration, mint and revoke members. Conductor only: no preset holds it.</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CohortAdmin</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-comment">/// Read daemon, session and project status; point at a session.</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionRead</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-comment">/// Tell SageFs what was confusing. Writes only the local friction store.</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Feedback</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-comment">/// Read analysis of code and of the session&#39;s history. Runs nothing.</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CodeAnalysis</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-comment">/// Run the project&#39;s tests. That runs user code.</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestRun</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-comment">/// Ask for build, test and run-app leases.</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Leases</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-comment">/// Evaluate F# in the session: arbitrary code as the daemon&#39;s OS user.</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Eval</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-comment">/// Create, reset, switch and stop sessions, and toggle hot reload.</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycle</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-comment">/// Start and stop the session&#39;s application.</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AppControl</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-comment">/// SageFs&#39;s own local data and the machine&#39;s leftover worktrees. Conductor only.</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Maintenance</span>
<a id="L135"></a><span class="ln"> 135</span>  
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ToolClass</span> <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">ToolClass</span> list <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>        [ <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortRead</span>
<a id="L139"></a><span class="ln"> 139</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortMembership</span>
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortWork</span>
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortReview</span>
<a id="L142"></a><span class="ln"> 142</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortAdmin</span>
<a id="L143"></a><span class="ln"> 143</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionRead</span>
<a id="L144"></a><span class="ln"> 144</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Feedback</span>
<a id="L145"></a><span class="ln"> 145</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CodeAnalysis</span>
<a id="L146"></a><span class="ln"> 146</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">TestRun</span>
<a id="L147"></a><span class="ln"> 147</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Leases</span>
<a id="L148"></a><span class="ln"> 148</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Eval</span>
<a id="L149"></a><span class="ln"> 149</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionLifecycle</span>
<a id="L150"></a><span class="ln"> 150</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">AppControl</span>
<a id="L151"></a><span class="ln"> 151</span>          <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Maintenance</span> ]
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-keyword">let</span> toToken <span class="hljs-symbol">=</span>
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-keyword">function</span>
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortRead</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CohortRead&quot;</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortMembership</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CohortMembership&quot;</span>
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortWork</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CohortWork&quot;</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortReview</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CohortReview&quot;</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortAdmin</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CohortAdmin&quot;</span>
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionRead</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SessionRead&quot;</span>
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Feedback</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Feedback&quot;</span>
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CodeAnalysis</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CodeAnalysis&quot;</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">TestRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;TestRun&quot;</span>
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Leases</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Leases&quot;</span>
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Eval</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Eval&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionLifecycle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;SessionLifecycle&quot;</span>
<a id="L167"></a><span class="ln"> 167</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">AppControl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;AppControl&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Maintenance</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Maintenance&quot;</span>
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-comment">/// The registered tools of a class. Total over the DU, so a class cannot be</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-comment">/// added without saying which tools it holds. The tool names are the MCP</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-comment">/// registration names (`Affordances.gatingDomain` declares the same set, and</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-comment">/// a test holds the two together).</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-keyword">let</span> toolsOf <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-keyword">function</span>
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortRead</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;get_cohort_status&quot;</span> ]
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortMembership</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;join_cohort&quot;</span>; <span class="hljs-string">&quot;leave_cohort&quot;</span> ]
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortWork</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;acquire_claim&quot;</span>; <span class="hljs-string">&quot;release_claim&quot;</span>; <span class="hljs-string">&quot;request_landing&quot;</span>; <span class="hljs-string">&quot;withdraw_landing&quot;</span> ]
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortReview</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;veto_landing&quot;</span> ]
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortAdmin</span> <span class="hljs-symbol">-&gt;</span>
<a id="L181"></a><span class="ln"> 181</span>          [ <span class="hljs-string">&quot;reassign_claim&quot;</span>; <span class="hljs-string">&quot;delegate_conductor&quot;</span>; <span class="hljs-string">&quot;resolve_veto&quot;</span>; <span class="hljs-string">&quot;set_integration_ref&quot;</span>; <span class="hljs-string">&quot;mint_member&quot;</span>; <span class="hljs-string">&quot;revoke_member&quot;</span>
<a id="L182"></a><span class="ln"> 182</span>            <span class="hljs-string">&quot;seat_conductor&quot;</span> ]
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionRead</span> <span class="hljs-symbol">-&gt;</span>
<a id="L184"></a><span class="ln"> 184</span>          [ <span class="hljs-string">&quot;get_daemon_status&quot;</span>; <span class="hljs-string">&quot;get_session_status&quot;</span>; <span class="hljs-string">&quot;list_sessions&quot;</span>; <span class="hljs-string">&quot;get_available_projects&quot;</span>
<a id="L185"></a><span class="ln"> 185</span>            <span class="hljs-string">&quot;list_runnable_projects&quot;</span>; <span class="hljs-string">&quot;get_friction_report&quot;</span>; <span class="hljs-string">&quot;get_friction_summary&quot;</span>; <span class="hljs-string">&quot;discover_features&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>            <span class="hljs-string">&quot;get_recent_fsi_events&quot;</span>; <span class="hljs-string">&quot;switch_session&quot;</span>; <span class="hljs-string">&quot;list_members&quot;</span>; <span class="hljs-string">&quot;list_references&quot;</span> ]
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Feedback</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;report_friction&quot;</span> ]
<a id="L188"></a><span class="ln"> 188</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CodeAnalysis</span> <span class="hljs-symbol">-&gt;</span>
<a id="L189"></a><span class="ln"> 189</span>          [ <span class="hljs-string">&quot;check_fsharp_code&quot;</span>; <span class="hljs-string">&quot;signature_at_caret&quot;</span>; <span class="hljs-string">&quot;diagnose&quot;</span>; <span class="hljs-string">&quot;coverage_intel&quot;</span>; <span class="hljs-string">&quot;impact_forecast&quot;</span>; <span class="hljs-string">&quot;suggest_next_action&quot;</span>; <span class="hljs-string">&quot;plan_ripple&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>            <span class="hljs-string">&quot;preview_what_if&quot;</span>; <span class="hljs-string">&quot;suggest_next_cell&quot;</span>; <span class="hljs-string">&quot;get_cell_dependencies&quot;</span>; <span class="hljs-string">&quot;decompose_pipeline&quot;</span>; <span class="hljs-string">&quot;explain_test_failure&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>            <span class="hljs-string">&quot;list_tests&quot;</span>; <span class="hljs-string">&quot;suggest_repair&quot;</span>; <span class="hljs-string">&quot;get_session_filmstrip&quot;</span>; <span class="hljs-string">&quot;get_eval_timeline&quot;</span>; <span class="hljs-string">&quot;get_eval_diff&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>            <span class="hljs-string">&quot;get_message_journal&quot;</span>; <span class="hljs-string">&quot;export_notebook&quot;</span>; <span class="hljs-string">&quot;export_session_transcript&quot;</span> ]
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">TestRun</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;run_tests&quot;</span>; <span class="hljs-string">&quot;targeted_verify&quot;</span> ]
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Leases</span> <span class="hljs-symbol">-&gt;</span>
<a id="L195"></a><span class="ln"> 195</span>          [ <span class="hljs-string">&quot;acquire_full_build_lease&quot;</span>; <span class="hljs-string">&quot;acquire_test_suite_lease&quot;</span>; <span class="hljs-string">&quot;acquire_run_app_lease&quot;</span>; <span class="hljs-string">&quot;release_work_lease&quot;</span> ]
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Eval</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;send_fsharp_code&quot;</span>; <span class="hljs-string">&quot;write_back&quot;</span>; <span class="hljs-string">&quot;cancel_eval&quot;</span>; <span class="hljs-string">&quot;manage_scratch_pad&quot;</span>; <span class="hljs-string">&quot;profile&quot;</span> ]
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionLifecycle</span> <span class="hljs-symbol">-&gt;</span>
<a id="L198"></a><span class="ln"> 198</span>          [ <span class="hljs-string">&quot;create_project_session&quot;</span>; <span class="hljs-string">&quot;create_solution_session&quot;</span>; <span class="hljs-string">&quot;create_bare_session&quot;</span>; <span class="hljs-string">&quot;reset_fsi_session&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>            <span class="hljs-string">&quot;hard_reset_fsi_session&quot;</span>; <span class="hljs-string">&quot;switch_workflow&quot;</span>; <span class="hljs-string">&quot;stop_session&quot;</span>; <span class="hljs-string">&quot;enable_hot_reload&quot;</span>; <span class="hljs-string">&quot;disable_hot_reload&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>            <span class="hljs-string">&quot;reset_hot_reload_state&quot;</span>; <span class="hljs-string">&quot;set_reflection_read_mode&quot;</span>; <span class="hljs-string">&quot;nudge_value&quot;</span> ]
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">AppControl</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;run_app&quot;</span>; <span class="hljs-string">&quot;stop_app&quot;</span> ]
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Maintenance</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;manage_local_data&quot;</span>; <span class="hljs-string">&quot;get_workspace_hygiene&quot;</span>; <span class="hljs-string">&quot;tidy_workspace&quot;</span> ]
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> classByTool <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">ToolClass</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L205"></a><span class="ln"> 205</span>        all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> toolsOf c <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> tool <span class="hljs-symbol">-&gt;</span> tool, c)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L206"></a><span class="ln"> 206</span>  
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-comment">/// The class of a registered tool, or `None` for a name nobody classified.</span>
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-keyword">let</span> ofTool (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ToolClass</span> option <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.tryFind toolName classByTool
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// The roles the conductor can mint, narrowest first. A closed set: there is</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// no way to ask for an arbitrary list of tools.</span>
<a id="L212"></a><span class="ln"> 212</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RolePreset</span> <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-comment">/// Reads the cohort and the session&#39;s status. Calls nothing that analyses or runs.</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Observer</span>
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-comment">/// Observer plus read-only analysis of code and history. No eval, no tests.</span>
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Analysis</span>
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-comment">/// Analysis plus running tests and taking build and test leases. No eval.</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Verifier</span>
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-comment">/// Everything a working member does: eval, sessions, apps, claims, landings.</span>
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Implementer</span>
<a id="L222"></a><span class="ln"> 222</span>  
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">RolePreset</span> <span class="hljs-symbol">=</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Observer</span>; <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Analysis</span>; <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Verifier</span>; <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Implementer</span> ]
<a id="L225"></a><span class="ln"> 225</span>  
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">let</span> toToken <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-keyword">function</span>
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Observer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Observer&quot;</span>
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Analysis</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Analysis&quot;</span>
<a id="L230"></a><span class="ln"> 230</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Verifier</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Verifier&quot;</span>
<a id="L231"></a><span class="ln"> 231</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Implementer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Implementer&quot;</span>
<a id="L232"></a><span class="ln"> 232</span>  
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-keyword">let</span> tryParse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">RolePreset</span>, <span class="hljs-title">UnknownName</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> isNull raw <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> raw.<span class="hljs-title">Trim</span>()
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-keyword">match</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(toToken p, wanted, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)) <span class="hljs-keyword">with</span>
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> preset <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> preset
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> { <span class="hljs-title">Given</span> <span class="hljs-symbol">=</span> wanted; <span class="hljs-title">Expected</span> <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toToken }
<a id="L238"></a><span class="ln"> 238</span>  
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-comment">/// The cohort role the seat is created with.</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-keyword">let</span> joinableRole <span class="hljs-symbol">=</span>
<a id="L241"></a><span class="ln"> 241</span>        <span class="hljs-keyword">function</span>
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Observer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Observer</span>
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Analysis</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Observer</span>
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Verifier</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Verifier</span>
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Implementer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Implementer</span>
<a id="L246"></a><span class="ln"> 246</span>  
<a id="L247"></a><span class="ln"> 247</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> observerClasses <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>        set [ <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortRead</span>; <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortMembership</span>; <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionRead</span>; <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Feedback</span> ]
<a id="L249"></a><span class="ln"> 249</span>  
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> analysisClasses <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CodeAnalysis</span> observerClasses
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> verifierClasses <span class="hljs-symbol">=</span>
<a id="L253"></a><span class="ln"> 253</span>        analysisClasses <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">TestRun</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Leases</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortReview</span>
<a id="L254"></a><span class="ln"> 254</span>  
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> implementerClasses <span class="hljs-symbol">=</span>
<a id="L256"></a><span class="ln"> 256</span>        verifierClasses
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">Eval</span>
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">SessionLifecycle</span>
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">AppControl</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add <span class="hljs-title">ToolClass</span>.<span class="hljs-title">CohortWork</span>
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>      <span class="hljs-comment">/// Every class a preset may call. `CohortAdmin` and `Maintenance` are in none.</span>
<a id="L263"></a><span class="ln"> 263</span>      <span class="hljs-keyword">let</span> toolClasses <span class="hljs-symbol">=</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-keyword">function</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Observer</span> <span class="hljs-symbol">-&gt;</span> observerClasses
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Analysis</span> <span class="hljs-symbol">-&gt;</span> analysisClasses
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Verifier</span> <span class="hljs-symbol">-&gt;</span> verifierClasses
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Implementer</span> <span class="hljs-symbol">-&gt;</span> implementerClasses
<a id="L269"></a><span class="ln"> 269</span>  
<a id="L270"></a><span class="ln"> 270</span>      <span class="hljs-comment">/// The order on roles is inclusion of tool classes, so it can never disagree with what a role may call.</span>
<a id="L271"></a><span class="ln"> 271</span>      <span class="hljs-keyword">let</span> isNarrowerOrEqual (a<span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-title">Set</span>.isSubset (toolClasses a) (toolClasses b)
<a id="L273"></a><span class="ln"> 273</span>  
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-comment">// ── Route binding: where a token may route ────────────────────────────────</span>
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-comment">//</span>
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-comment">// The role says WHICH tools a token may call and the scope says which FILES it may claim.</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-comment">// Neither said which SESSION or CHECKOUT the call may act on, so any tool that takes a</span>
<a id="L278"></a><span class="ln"> 278</span>    <span class="hljs-comment">// `session_id` or a `working_directory` honored whichever the caller named: an Analysis token</span>
<a id="L279"></a><span class="ln"> 279</span>    <span class="hljs-comment">// minted for one session could read another&#39;s. A grant now names exactly one of three things,</span>
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-comment">// a closed DU and not a bool or an option, so &quot;bound to nothing&quot; is not a state a minted</span>
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-comment">// token can be in.</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">//</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">// WHAT THIS IS NOT. It decides what the MCP tool surface will do for a caller holding the</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-comment">// token. It does not stop a process the token&#39;s holder runs (an `Implementer` token can eval</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-comment">// arbitrary F# as the daemon&#39;s OS user, and that code can call the daemon&#39;s loopback with any</span>
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-comment">// session id). Like the scope prefix and the role, it is policy that makes the wrong call</span>
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-comment">// refused and named, and it is not containment. The long form is in `ToolAuthorityGate.fs`.</span>
<a id="L288"></a><span class="ln"> 288</span>  
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-comment">/// Why a directory is not a checkout root.</span>
<a id="L290"></a><span class="ln"> 290</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RootRefusal</span> <span class="hljs-symbol">=</span>
<a id="L292"></a><span class="ln"> 292</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Blank</span>
<a id="L293"></a><span class="ln"> 293</span>      <span class="hljs-comment">/// Not an absolute path, so it names no directory on this machine.</span>
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotAbsolute</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-comment">/// The root of the file system names everything, which is not a checkout.</span>
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FilesystemRoot</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L297"></a><span class="ln"> 297</span>  
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-comment">/// A canonical absolute directory a token is confined to. Constructed only by</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-comment">/// `CheckoutRoot.tryParse`, so `/work/x/../a` and `/work/a/` are the same root.</span>
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CheckoutRoot</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">CheckoutRoot</span> <span class="hljs-keyword">of</span> string
<a id="L301"></a><span class="ln"> 301</span>  
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">CheckoutRoot</span> <span class="hljs-symbol">=</span>
<a id="L303"></a><span class="ln"> 303</span>      <span class="hljs-comment">/// The canonical spelling of an absolute directory: separators normalized, `.` and `..`</span>
<a id="L304"></a><span class="ln"> 304</span>      <span class="hljs-comment">/// resolved, no trailing separator. `None` for text that is not an absolute path. Pure string</span>
<a id="L305"></a><span class="ln"> 305</span>      <span class="hljs-comment">/// work: it never touches the disk, so a directory that does not exist has a spelling too.</span>
<a id="L306"></a><span class="ln"> 306</span>      <span class="hljs-keyword">let</span> canonical (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L307"></a><span class="ln"> 307</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> raw <span class="hljs-keyword">with</span>
<a id="L308"></a><span class="ln"> 308</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L309"></a><span class="ln"> 309</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L310"></a><span class="ln"> 310</span>          <span class="hljs-keyword">let</span> text <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Trim</span>()
<a id="L311"></a><span class="ln"> 311</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">IsPathRooted</span> text <span class="hljs-keyword">with</span>
<a id="L312"></a><span class="ln"> 312</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L313"></a><span class="ln"> 313</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L314"></a><span class="ln"> 314</span>            <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> text
<a id="L315"></a><span class="ln"> 315</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetPathRoot</span> full <span class="hljs-symbol">=</span> full <span class="hljs-keyword">with</span>
<a id="L316"></a><span class="ln"> 316</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> full
<a id="L317"></a><span class="ln"> 317</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(full.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;))
<a id="L318"></a><span class="ln"> 318</span>  
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-keyword">let</span> tryParse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CheckoutRoot</span>, <span class="hljs-title">RootRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L320"></a><span class="ln"> 320</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> raw <span class="hljs-keyword">with</span>
<a id="L321"></a><span class="ln"> 321</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">RootRefusal</span>.<span class="hljs-title">Blank</span>
<a id="L322"></a><span class="ln"> 322</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L323"></a><span class="ln"> 323</span>          <span class="hljs-keyword">match</span> canonical raw <span class="hljs-keyword">with</span>
<a id="L324"></a><span class="ln"> 324</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RootRefusal</span>.<span class="hljs-title">NotAbsolute</span> raw)
<a id="L325"></a><span class="ln"> 325</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> path <span class="hljs-keyword">when</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetPathRoot</span> path <span class="hljs-symbol">=</span> path <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RootRefusal</span>.<span class="hljs-title">FilesystemRoot</span> raw)
<a id="L326"></a><span class="ln"> 326</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> path <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">CheckoutRoot</span> path)
<a id="L327"></a><span class="ln"> 327</span>  
<a id="L328"></a><span class="ln"> 328</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">CheckoutRoot</span> canonical) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> canonical
<a id="L329"></a><span class="ln"> 329</span>  
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-comment">/// Where a grant may route.</span>
<a id="L331"></a><span class="ln"> 331</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteBinding</span> <span class="hljs-symbol">=</span>
<a id="L333"></a><span class="ln"> 333</span>      <span class="hljs-comment">/// Every session the daemon serves. The conductor&#39;s authority and the identity of a connection</span>
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-comment">/// with no token. NO MINT CAN HAND THIS OUT (`MintRefusal.UnboundNotMintable`), so a token is</span>
<a id="L335"></a><span class="ln"> 335</span>      <span class="hljs-comment">/// always bound to something.</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unbound</span>
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-comment">/// One session, by id.</span>
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BoundToSession</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L339"></a><span class="ln"> 339</span>      <span class="hljs-comment">/// Every session whose working directory is this checkout, a git worktree nested under it excluded.</span>
<a id="L340"></a><span class="ln"> 340</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BoundToCheckout</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CheckoutRoot</span>
<a id="L341"></a><span class="ln"> 341</span>  
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-comment">/// Why a mint request names no usable binding.</span>
<a id="L343"></a><span class="ln"> 343</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">BindRefusal</span> <span class="hljs-symbol">=</span>
<a id="L345"></a><span class="ln"> 345</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NothingNamed</span>
<a id="L346"></a><span class="ln"> 346</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BothNamed</span>
<a id="L347"></a><span class="ln"> 347</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotAbsolute</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L348"></a><span class="ln"> 348</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FilesystemRoot</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L349"></a><span class="ln"> 349</span>  
<a id="L350"></a><span class="ln"> 350</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">RouteBinding</span> <span class="hljs-symbol">=</span>
<a id="L351"></a><span class="ln"> 351</span>      <span class="hljs-comment">/// `a` routes nowhere `b` does not. `Unbound` is the top; two bound grants are related only when</span>
<a id="L352"></a><span class="ln"> 352</span>      <span class="hljs-comment">/// they are the same binding, because whether a session is inside a checkout is a fact about the</span>
<a id="L353"></a><span class="ln"> 353</span>      <span class="hljs-comment">/// registry, not about the grants, and an order that guessed would be a widening waiting to happen.</span>
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-keyword">let</span> isNarrowerOrEqual (a<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L355"></a><span class="ln"> 355</span>        <span class="hljs-keyword">match</span> b <span class="hljs-keyword">with</span>
<a id="L356"></a><span class="ln"> 356</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L357"></a><span class="ln"> 357</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> _
<a id="L358"></a><span class="ln"> 358</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> _ <span class="hljs-symbol">-&gt;</span> a <span class="hljs-symbol">=</span> b
<a id="L359"></a><span class="ln"> 359</span>  
<a id="L360"></a><span class="ln"> 360</span>      <span class="hljs-comment">/// The binding a mint request asks for: a session OR a working directory, never both, never neither.</span>
<a id="L361"></a><span class="ln"> 361</span>      <span class="hljs-comment">/// The result is never `Unbound`.</span>
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-keyword">let</span> ofRequest (sessionId<span class="hljs-symbol">:</span> string option) (workingDirectory<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">RouteBinding</span>, <span class="hljs-title">BindRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L363"></a><span class="ln"> 363</span>        <span class="hljs-keyword">let</span> present (text<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">=</span> text <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Trim</span>()) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span>)
<a id="L364"></a><span class="ln"> 364</span>        <span class="hljs-keyword">match</span> present sessionId, present workingDirectory <span class="hljs-keyword">with</span>
<a id="L365"></a><span class="ln"> 365</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">BindRefusal</span>.<span class="hljs-title">NothingNamed</span>
<a id="L366"></a><span class="ln"> 366</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _, <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">BindRefusal</span>.<span class="hljs-title">BothNamed</span>
<a id="L367"></a><span class="ln"> 367</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> id, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> id)
<a id="L368"></a><span class="ln"> 368</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> directory <span class="hljs-symbol">-&gt;</span>
<a id="L369"></a><span class="ln"> 369</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">CheckoutRoot</span>.tryParse directory <span class="hljs-keyword">with</span>
<a id="L370"></a><span class="ln"> 370</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> root <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root)
<a id="L371"></a><span class="ln"> 371</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> <span class="hljs-title">RootRefusal</span>.<span class="hljs-title">Blank</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">BindRefusal</span>.<span class="hljs-title">NothingNamed</span>
<a id="L372"></a><span class="ln"> 372</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RootRefusal</span>.<span class="hljs-title">NotAbsolute</span> raw) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">BindRefusal</span>.<span class="hljs-title">NotAbsolute</span> raw)
<a id="L373"></a><span class="ln"> 373</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RootRefusal</span>.<span class="hljs-title">FilesystemRoot</span> raw) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">BindRefusal</span>.<span class="hljs-title">FilesystemRoot</span> raw)
<a id="L374"></a><span class="ln"> 374</span>  
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-comment">/// In words, for a refusal or the mint reply.</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-keyword">let</span> describe (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L378"></a><span class="ln"> 378</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;any session the daemon serves&quot;</span>
<a id="L379"></a><span class="ln"> 379</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> id <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;session %s&quot;</span> id
<a id="L380"></a><span class="ln"> 380</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the checkout %s&quot;</span> (<span class="hljs-title">CheckoutRoot</span>.value root)
<a id="L381"></a><span class="ln"> 381</span>  
<a id="L382"></a><span class="ln"> 382</span>    <span class="hljs-comment">/// How a tool uses the session or directory it is given, closed. A binding means something</span>
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-comment">/// different for each: a tool that acts on a session is held to the sessions the binding allows, a</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-comment">/// tool that picks a cohort by directory must be told which directory, and so on. A tool with no</span>
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-comment">/// kind is refused to a bound token, so a tool added tomorrow cannot be forgotten into the gate.</span>
<a id="L386"></a><span class="ln"> 386</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L387"></a><span class="ln"> 387</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteKind</span> <span class="hljs-symbol">=</span>
<a id="L388"></a><span class="ln"> 388</span>      <span class="hljs-comment">/// Acts on one session: `session_id`, else `working_directory`, else the caller&#39;s own active session.</span>
<a id="L389"></a><span class="ln"> 389</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OnSession</span>
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-comment">/// Lists the sessions the daemon serves. What it shows is cut to the binding underneath it.</span>
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ListsSessions</span>
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-comment">/// Starts a new session rooted at `working_directory`.</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CreatesSession</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-comment">/// `working_directory` picks the repository&#39;s cohort. Omitted, it means the DAEMON&#39;s own repository.</span>
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InCohort</span>
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-comment">/// Lists files under `working_directory` on disk.</span>
<a id="L397"></a><span class="ln"> 397</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadsDirectory</span>
<a id="L398"></a><span class="ln"> 398</span>      <span class="hljs-comment">/// Acts on the daemon or on the caller&#39;s own state, and names no session. Leases, friction and the</span>
<a id="L399"></a><span class="ln"> 399</span>      <span class="hljs-comment">/// daemon&#39;s own status. A directory or session id it is given anyway is still held to the binding.</span>
<a id="L400"></a><span class="ln"> 400</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonWide</span>
<a id="L401"></a><span class="ln"> 401</span>  
<a id="L402"></a><span class="ln"> 402</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">RouteKind</span> <span class="hljs-symbol">=</span>
<a id="L403"></a><span class="ln"> 403</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">RouteKind</span> list <span class="hljs-symbol">=</span>
<a id="L404"></a><span class="ln"> 404</span>        [ <span class="hljs-title">RouteKind</span>.<span class="hljs-title">OnSession</span>
<a id="L405"></a><span class="ln"> 405</span>          <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ListsSessions</span>
<a id="L406"></a><span class="ln"> 406</span>          <span class="hljs-title">RouteKind</span>.<span class="hljs-title">CreatesSession</span>
<a id="L407"></a><span class="ln"> 407</span>          <span class="hljs-title">RouteKind</span>.<span class="hljs-title">InCohort</span>
<a id="L408"></a><span class="ln"> 408</span>          <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ReadsDirectory</span>
<a id="L409"></a><span class="ln"> 409</span>          <span class="hljs-title">RouteKind</span>.<span class="hljs-title">DaemonWide</span> ]
<a id="L410"></a><span class="ln"> 410</span>  
<a id="L411"></a><span class="ln"> 411</span>      <span class="hljs-keyword">let</span> toToken <span class="hljs-symbol">=</span>
<a id="L412"></a><span class="ln"> 412</span>        <span class="hljs-keyword">function</span>
<a id="L413"></a><span class="ln"> 413</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">OnSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;OnSession&quot;</span>
<a id="L414"></a><span class="ln"> 414</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ListsSessions</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ListsSessions&quot;</span>
<a id="L415"></a><span class="ln"> 415</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">CreatesSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;CreatesSession&quot;</span>
<a id="L416"></a><span class="ln"> 416</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">InCohort</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;InCohort&quot;</span>
<a id="L417"></a><span class="ln"> 417</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ReadsDirectory</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ReadsDirectory&quot;</span>
<a id="L418"></a><span class="ln"> 418</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">DaemonWide</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;DaemonWide&quot;</span>
<a id="L419"></a><span class="ln"> 419</span>  
<a id="L420"></a><span class="ln"> 420</span>      <span class="hljs-comment">/// One entry per registered tool. The same names `ToolClass.toolsOf` lists, held to them by a test.</span>
<a id="L421"></a><span class="ln"> 421</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tagged (kind<span class="hljs-symbol">:</span> <span class="hljs-title">RouteKind</span>) (tools<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">RouteKind</span>) list <span class="hljs-symbol">=</span>
<a id="L422"></a><span class="ln"> 422</span>        tools <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> tool <span class="hljs-symbol">-&gt;</span> tool, kind)
<a id="L423"></a><span class="ln"> 423</span>  
<a id="L424"></a><span class="ln"> 424</span>      <span class="hljs-keyword">let</span> assignments <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">RouteKind</span>) list <span class="hljs-symbol">=</span>
<a id="L425"></a><span class="ln"> 425</span>        tagged
<a id="L426"></a><span class="ln"> 426</span>          <span class="hljs-title">RouteKind</span>.<span class="hljs-title">InCohort</span>
<a id="L427"></a><span class="ln"> 427</span>          [ <span class="hljs-string">&quot;get_cohort_status&quot;</span>; <span class="hljs-string">&quot;join_cohort&quot;</span>; <span class="hljs-string">&quot;leave_cohort&quot;</span>; <span class="hljs-string">&quot;acquire_claim&quot;</span>; <span class="hljs-string">&quot;release_claim&quot;</span>
<a id="L428"></a><span class="ln"> 428</span>            <span class="hljs-string">&quot;request_landing&quot;</span>; <span class="hljs-string">&quot;withdraw_landing&quot;</span>; <span class="hljs-string">&quot;veto_landing&quot;</span>; <span class="hljs-string">&quot;reassign_claim&quot;</span>; <span class="hljs-string">&quot;delegate_conductor&quot;</span>
<a id="L429"></a><span class="ln"> 429</span>            <span class="hljs-string">&quot;resolve_veto&quot;</span>; <span class="hljs-string">&quot;set_integration_ref&quot;</span>; <span class="hljs-string">&quot;mint_member&quot;</span>; <span class="hljs-string">&quot;revoke_member&quot;</span>; <span class="hljs-string">&quot;seat_conductor&quot;</span> ]
<a id="L430"></a><span class="ln"> 430</span>        <span class="hljs-symbol">@</span> tagged
<a id="L431"></a><span class="ln"> 431</span>            <span class="hljs-title">RouteKind</span>.<span class="hljs-title">OnSession</span>
<a id="L432"></a><span class="ln"> 432</span>            [ <span class="hljs-string">&quot;get_session_status&quot;</span>; <span class="hljs-string">&quot;list_runnable_projects&quot;</span>; <span class="hljs-string">&quot;discover_features&quot;</span>; <span class="hljs-string">&quot;get_recent_fsi_events&quot;</span>
<a id="L433"></a><span class="ln"> 433</span>              <span class="hljs-string">&quot;switch_session&quot;</span>; <span class="hljs-string">&quot;check_fsharp_code&quot;</span>; <span class="hljs-string">&quot;signature_at_caret&quot;</span>; <span class="hljs-string">&quot;diagnose&quot;</span>; <span class="hljs-string">&quot;coverage_intel&quot;</span>; <span class="hljs-string">&quot;impact_forecast&quot;</span>
<a id="L434"></a><span class="ln"> 434</span>              <span class="hljs-string">&quot;suggest_next_action&quot;</span>; <span class="hljs-string">&quot;plan_ripple&quot;</span>; <span class="hljs-string">&quot;preview_what_if&quot;</span>; <span class="hljs-string">&quot;suggest_next_cell&quot;</span>
<a id="L435"></a><span class="ln"> 435</span>              <span class="hljs-string">&quot;get_cell_dependencies&quot;</span>; <span class="hljs-string">&quot;explain_test_failure&quot;</span>; <span class="hljs-string">&quot;list_tests&quot;</span>; <span class="hljs-string">&quot;suggest_repair&quot;</span>
<a id="L436"></a><span class="ln"> 436</span>              <span class="hljs-string">&quot;get_session_filmstrip&quot;</span>; <span class="hljs-string">&quot;get_eval_timeline&quot;</span>; <span class="hljs-string">&quot;get_eval_diff&quot;</span>; <span class="hljs-string">&quot;get_message_journal&quot;</span>
<a id="L437"></a><span class="ln"> 437</span>              <span class="hljs-string">&quot;export_notebook&quot;</span>; <span class="hljs-string">&quot;export_session_transcript&quot;</span>; <span class="hljs-string">&quot;run_tests&quot;</span>; <span class="hljs-string">&quot;targeted_verify&quot;</span>
<a id="L438"></a><span class="ln"> 438</span>              <span class="hljs-string">&quot;send_fsharp_code&quot;</span>; <span class="hljs-string">&quot;write_back&quot;</span>; <span class="hljs-string">&quot;cancel_eval&quot;</span>; <span class="hljs-string">&quot;manage_scratch_pad&quot;</span>; <span class="hljs-string">&quot;reset_fsi_session&quot;</span>
<a id="L439"></a><span class="ln"> 439</span>              <span class="hljs-string">&quot;hard_reset_fsi_session&quot;</span>; <span class="hljs-string">&quot;switch_workflow&quot;</span>; <span class="hljs-string">&quot;stop_session&quot;</span>; <span class="hljs-string">&quot;enable_hot_reload&quot;</span>
<a id="L440"></a><span class="ln"> 440</span>              <span class="hljs-string">&quot;disable_hot_reload&quot;</span>; <span class="hljs-string">&quot;reset_hot_reload_state&quot;</span>; <span class="hljs-string">&quot;set_reflection_read_mode&quot;</span>; <span class="hljs-string">&quot;run_app&quot;</span>
<a id="L441"></a><span class="ln"> 441</span>              <span class="hljs-string">&quot;stop_app&quot;</span>; <span class="hljs-string">&quot;nudge_value&quot;</span>; <span class="hljs-string">&quot;list_members&quot;</span>; <span class="hljs-string">&quot;list_references&quot;</span>; <span class="hljs-string">&quot;profile&quot;</span> ]
<a id="L442"></a><span class="ln"> 442</span>        <span class="hljs-symbol">@</span> tagged <span class="hljs-title">RouteKind</span>.<span class="hljs-title">CreatesSession</span> [ <span class="hljs-string">&quot;create_project_session&quot;</span>; <span class="hljs-string">&quot;create_solution_session&quot;</span>; <span class="hljs-string">&quot;create_bare_session&quot;</span> ]
<a id="L443"></a><span class="ln"> 443</span>        <span class="hljs-symbol">@</span> tagged <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ListsSessions</span> [ <span class="hljs-string">&quot;list_sessions&quot;</span> ]
<a id="L444"></a><span class="ln"> 444</span>        <span class="hljs-symbol">@</span> tagged <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ReadsDirectory</span> [ <span class="hljs-string">&quot;get_available_projects&quot;</span> ]
<a id="L445"></a><span class="ln"> 445</span>        <span class="hljs-symbol">@</span> tagged
<a id="L446"></a><span class="ln"> 446</span>            <span class="hljs-title">RouteKind</span>.<span class="hljs-title">DaemonWide</span>
<a id="L447"></a><span class="ln"> 447</span>            [ <span class="hljs-string">&quot;get_daemon_status&quot;</span>; <span class="hljs-string">&quot;get_friction_report&quot;</span>; <span class="hljs-string">&quot;get_friction_summary&quot;</span>; <span class="hljs-string">&quot;report_friction&quot;</span>
<a id="L448"></a><span class="ln"> 448</span>              <span class="hljs-string">&quot;decompose_pipeline&quot;</span>; <span class="hljs-string">&quot;acquire_full_build_lease&quot;</span>; <span class="hljs-string">&quot;acquire_test_suite_lease&quot;</span>
<a id="L449"></a><span class="ln"> 449</span>              <span class="hljs-string">&quot;acquire_run_app_lease&quot;</span>; <span class="hljs-string">&quot;release_work_lease&quot;</span>; <span class="hljs-string">&quot;manage_local_data&quot;</span>
<a id="L450"></a><span class="ln"> 450</span>              <span class="hljs-string">&quot;get_workspace_hygiene&quot;</span>; <span class="hljs-string">&quot;tidy_workspace&quot;</span> ]
<a id="L451"></a><span class="ln"> 451</span>  
<a id="L452"></a><span class="ln"> 452</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> kindByTool <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">RouteKind</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.ofList assignments
<a id="L453"></a><span class="ln"> 453</span>  
<a id="L454"></a><span class="ln"> 454</span>      <span class="hljs-comment">/// The kind of a registered tool, or `None` for a name nobody classified.</span>
<a id="L455"></a><span class="ln"> 455</span>      <span class="hljs-keyword">let</span> ofTool (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">RouteKind</span> option <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.tryFind toolName kindByTool
<a id="L456"></a><span class="ln"> 456</span>  
<a id="L457"></a><span class="ln"> 457</span>    <span class="hljs-comment">/// What the gate knows of a call before its body runs: the tool, and the two parameters that route.</span>
<a id="L458"></a><span class="ln"> 458</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteCall</span> <span class="hljs-symbol">=</span> {
<a id="L459"></a><span class="ln"> 459</span>      <span class="hljs-title">Tool</span><span class="hljs-symbol">:</span> string
<a id="L460"></a><span class="ln"> 460</span>      <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> string option
<a id="L461"></a><span class="ln"> 461</span>      <span class="hljs-title">WorkingDirectory</span><span class="hljs-symbol">:</span> string option
<a id="L462"></a><span class="ln"> 462</span>    }
<a id="L463"></a><span class="ln"> 463</span>  
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-comment">/// What the registry says about the call, read by the edge and handed in, so the decision is pure.</span>
<a id="L465"></a><span class="ln"> 465</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteFacts</span> <span class="hljs-symbol">=</span> {
<a id="L466"></a><span class="ln"> 466</span>      <span class="hljs-comment">/// The working directory of the session `session_id` names, when the daemon serves it.</span>
<a id="L467"></a><span class="ln"> 467</span>      <span class="hljs-title">NamedSessionDirectory</span><span class="hljs-symbol">:</span> string option
<a id="L468"></a><span class="ln"> 468</span>      <span class="hljs-comment">/// The working directory of the bound session, when the binding is `BoundToSession` and it is served.</span>
<a id="L469"></a><span class="ln"> 469</span>      <span class="hljs-title">BoundSessionDirectory</span><span class="hljs-symbol">:</span> string option
<a id="L470"></a><span class="ln"> 470</span>      <span class="hljs-comment">/// Whether `directory` lies inside checkout `root`. A git worktree nested under `root` is its own</span>
<a id="L471"></a><span class="ln"> 471</span>      <span class="hljs-comment">/// checkout, so it is NOT inside. Both arguments are canonical.</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-title">Within</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> bool
<a id="L473"></a><span class="ln"> 473</span>    }
<a id="L474"></a><span class="ln"> 474</span>  
<a id="L475"></a><span class="ln"> 475</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L476"></a><span class="ln"> 476</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteRefusal</span> <span class="hljs-symbol">=</span>
<a id="L477"></a><span class="ln"> 477</span>      <span class="hljs-comment">/// The call names a session the binding does not allow (or one the daemon does not serve, which</span>
<a id="L478"></a><span class="ln"> 478</span>      <span class="hljs-comment">/// is not told apart from one outside the binding, so the refusal is no oracle for other sessions).</span>
<a id="L479"></a><span class="ln"> 479</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionOutsideBinding</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>
<a id="L480"></a><span class="ln"> 480</span>      <span class="hljs-comment">/// The call names a directory that is not inside the binding.</span>
<a id="L481"></a><span class="ln"> 481</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DirectoryOutsideBinding</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>
<a id="L482"></a><span class="ln"> 482</span>      <span class="hljs-comment">/// The binding names a session the daemon no longer serves, so no directory can be shown to be inside it.</span>
<a id="L483"></a><span class="ln"> 483</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BoundSessionNotServed</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L484"></a><span class="ln"> 484</span>      <span class="hljs-comment">/// The tool picks a cohort or reads a directory and the call named none. Defaulting it would act in</span>
<a id="L485"></a><span class="ln"> 485</span>      <span class="hljs-comment">/// the daemon&#39;s own repository, which is outside the binding.</span>
<a id="L486"></a><span class="ln"> 486</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DirectoryRequired</span> <span class="hljs-keyword">of</span> tool<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>
<a id="L487"></a><span class="ln"> 487</span>      <span class="hljs-comment">/// A token bound to one session creates none: a new session is one it is not bound to.</span>
<a id="L488"></a><span class="ln"> 488</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CannotCreateSessions</span> <span class="hljs-keyword">of</span> binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>
<a id="L489"></a><span class="ln"> 489</span>      <span class="hljs-comment">/// The tool has no routing kind, so the gate cannot say where it acts.</span>
<a id="L490"></a><span class="ln"> 490</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnclassifiedRouting</span> <span class="hljs-keyword">of</span> tool<span class="hljs-symbol">:</span> string
<a id="L491"></a><span class="ln"> 491</span>  
<a id="L492"></a><span class="ln"> 492</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">RouteRefusal</span> <span class="hljs-symbol">=</span>
<a id="L493"></a><span class="ln"> 493</span>      <span class="hljs-comment">/// One sentence: what was refused and by what rule.</span>
<a id="L494"></a><span class="ln"> 494</span>      <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">RouteRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L495"></a><span class="ln"> 495</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L496"></a><span class="ln"> 496</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">SessionOutsideBinding</span>(requested, binding) <span class="hljs-symbol">-&gt;</span>
<a id="L497"></a><span class="ln"> 497</span>          sprintf <span class="hljs-string">&quot;This member token is bound to %s, and session %s is not inside that.&quot;</span> (<span class="hljs-title">RouteBinding</span>.describe binding) requested
<a id="L498"></a><span class="ln"> 498</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">DirectoryOutsideBinding</span>(requested, binding) <span class="hljs-symbol">-&gt;</span>
<a id="L499"></a><span class="ln"> 499</span>          sprintf <span class="hljs-string">&quot;This member token is bound to %s, and the directory &#39;%s&#39; is not inside that.&quot;</span> (<span class="hljs-title">RouteBinding</span>.describe binding) requested
<a id="L500"></a><span class="ln"> 500</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">BoundSessionNotServed</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L501"></a><span class="ln"> 501</span>          sprintf <span class="hljs-string">&quot;This member token is bound to session %s, which the daemon no longer serves, so no directory can be shown to be inside it.&quot;</span> id
<a id="L502"></a><span class="ln"> 502</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">DirectoryRequired</span>(tool, binding) <span class="hljs-symbol">-&gt;</span>
<a id="L503"></a><span class="ln"> 503</span>          sprintf <span class="hljs-string">&quot;%s acts in the repository of the directory it is given, and this call named none, which would mean the daemon&#39;s own repository. This member token is bound to %s.&quot;</span> tool (<span class="hljs-title">RouteBinding</span>.describe binding)
<a id="L504"></a><span class="ln"> 504</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">CannotCreateSessions</span> binding <span class="hljs-symbol">-&gt;</span>
<a id="L505"></a><span class="ln"> 505</span>          sprintf <span class="hljs-string">&quot;This member token is bound to %s, and creating a session routes to one it is not bound to.&quot;</span> (<span class="hljs-title">RouteBinding</span>.describe binding)
<a id="L506"></a><span class="ln"> 506</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">UnclassifiedRouting</span> tool <span class="hljs-symbol">-&gt;</span>
<a id="L507"></a><span class="ln"> 507</span>          sprintf <span class="hljs-string">&quot;SageFs has no routing rule for the tool %s, so a bound member token may not call it.&quot;</span> tool
<a id="L508"></a><span class="ln"> 508</span>  
<a id="L509"></a><span class="ln"> 509</span>      <span class="hljs-comment">/// The next action, so a refusal says how to proceed and not only that it stopped.</span>
<a id="L510"></a><span class="ln"> 510</span>      <span class="hljs-keyword">let</span> nextAction (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">RouteRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L511"></a><span class="ln"> 511</span>        <span class="hljs-keyword">let</span> useInstead (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) <span class="hljs-symbol">=</span>
<a id="L512"></a><span class="ln"> 512</span>          <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L513"></a><span class="ln"> 513</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> id <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Pass session_id %s, or no session at all to act on it.&quot;</span> id
<a id="L514"></a><span class="ln"> 514</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Pass a working_directory inside %s, or none to act on a session there.&quot;</span> (<span class="hljs-title">CheckoutRoot</span>.value root)
<a id="L515"></a><span class="ln"> 515</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;This token is not bound, so nothing is outside it.&quot;</span>
<a id="L516"></a><span class="ln"> 516</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L517"></a><span class="ln"> 517</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">SessionOutsideBinding</span>(_, binding)
<a id="L518"></a><span class="ln"> 518</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">DirectoryOutsideBinding</span>(_, binding) <span class="hljs-symbol">-&gt;</span>
<a id="L519"></a><span class="ln"> 519</span>          sprintf <span class="hljs-string">&quot;%s To reach another session, ask the conductor to mint a token bound to it (mint_member).&quot;</span> (useInstead binding)
<a id="L520"></a><span class="ln"> 520</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">BoundSessionNotServed</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L521"></a><span class="ln"> 521</span>          sprintf <span class="hljs-string">&quot;Session %s is gone. Ask the conductor to mint a token for the session or checkout you are working in (mint_member).&quot;</span> id
<a id="L522"></a><span class="ln"> 522</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">DirectoryRequired</span>(_, binding) <span class="hljs-symbol">-&gt;</span>
<a id="L523"></a><span class="ln"> 523</span>          <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L524"></a><span class="ln"> 524</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> id <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Pass working_directory: the directory of session %s, which list_sessions shows.&quot;</span> id
<a id="L525"></a><span class="ln"> 525</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Pass working_directory %s (or a directory inside it).&quot;</span> (<span class="hljs-title">CheckoutRoot</span>.value root)
<a id="L526"></a><span class="ln"> 526</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;This token is not bound, so a directory is not required.&quot;</span>
<a id="L527"></a><span class="ln"> 527</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">CannotCreateSessions</span> binding <span class="hljs-symbol">-&gt;</span>
<a id="L528"></a><span class="ln"> 528</span>          sprintf <span class="hljs-string">&quot;Use the session you are bound to (%s). A token bound to a checkout can create sessions inside it: ask the conductor for one (mint_member with working_directory).&quot;</span> (<span class="hljs-title">RouteBinding</span>.describe binding)
<a id="L529"></a><span class="ln"> 529</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">UnclassifiedRouting</span> tool <span class="hljs-symbol">-&gt;</span>
<a id="L530"></a><span class="ln"> 530</span>          sprintf <span class="hljs-string">&quot;Use the conductor&#39;s own connection, or report this: every registered tool must have a routing kind (%s has none).&quot;</span> tool
<a id="L531"></a><span class="ln"> 531</span>  
<a id="L532"></a><span class="ln"> 532</span>    <span class="hljs-comment">/// A session as routing sees it: its id and the directory it is rooted at.</span>
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RoutedSession</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">RoutedId</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">RoutedDirectory</span><span class="hljs-symbol">:</span> string }
<a id="L534"></a><span class="ln"> 534</span>  
<a id="L535"></a><span class="ln"> 535</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Route</span> <span class="hljs-symbol">=</span>
<a id="L536"></a><span class="ln"> 536</span>      <span class="hljs-comment">/// May a caller bound by `binding` act on `session`?</span>
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-comment">/// The one rule the confinement of the registry and the gate share.</span>
<a id="L538"></a><span class="ln"> 538</span>      <span class="hljs-keyword">let</span> permitsSession (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (within<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> bool) (session<span class="hljs-symbol">:</span> <span class="hljs-title">RoutedSession</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L539"></a><span class="ln"> 539</span>        <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L541"></a><span class="ln"> 541</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> bound <span class="hljs-symbol">-&gt;</span> session.<span class="hljs-title">RoutedId</span> <span class="hljs-symbol">=</span> bound
<a id="L542"></a><span class="ln"> 542</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root <span class="hljs-symbol">-&gt;</span> within (<span class="hljs-title">CheckoutRoot</span>.value root) session.<span class="hljs-title">RoutedDirectory</span>
<a id="L543"></a><span class="ln"> 543</span>  
<a id="L544"></a><span class="ln"> 544</span>      <span class="hljs-comment">/// The directory a binding confines directories to. `Unbound` has none: every directory is inside it.</span>
<a id="L545"></a><span class="ln"> 545</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> regionOf (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (facts<span class="hljs-symbol">:</span> <span class="hljs-title">RouteFacts</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string option, <span class="hljs-title">RouteRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L546"></a><span class="ln"> 546</span>        <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L547"></a><span class="ln"> 547</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">None</span>
<a id="L548"></a><span class="ln"> 548</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">Some</span>(<span class="hljs-title">CheckoutRoot</span>.value root))
<a id="L549"></a><span class="ln"> 549</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L550"></a><span class="ln"> 550</span>          <span class="hljs-keyword">match</span> facts.<span class="hljs-title">BoundSessionDirectory</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind <span class="hljs-title">CheckoutRoot</span>.canonical <span class="hljs-keyword">with</span>
<a id="L551"></a><span class="ln"> 551</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> directory <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">Some</span> directory)
<a id="L552"></a><span class="ln"> 552</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">BoundSessionNotServed</span> id)
<a id="L553"></a><span class="ln"> 553</span>  
<a id="L554"></a><span class="ln"> 554</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> checkSession (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (call<span class="hljs-symbol">:</span> <span class="hljs-title">RouteCall</span>) (facts<span class="hljs-symbol">:</span> <span class="hljs-title">RouteFacts</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">RouteRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L555"></a><span class="ln"> 555</span>        <span class="hljs-keyword">match</span> call.<span class="hljs-title">SessionId</span> <span class="hljs-keyword">with</span>
<a id="L556"></a><span class="ln"> 556</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L557"></a><span class="ln"> 557</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L558"></a><span class="ln"> 558</span>          <span class="hljs-keyword">let</span> inside <span class="hljs-symbol">=</span>
<a id="L559"></a><span class="ln"> 559</span>            <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L560"></a><span class="ln"> 560</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L561"></a><span class="ln"> 561</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> bound <span class="hljs-symbol">-&gt;</span> id <span class="hljs-symbol">=</span> bound
<a id="L562"></a><span class="ln"> 562</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> root <span class="hljs-symbol">-&gt;</span> facts.<span class="hljs-title">NamedSessionDirectory</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.exists (facts.<span class="hljs-title">Within</span>(<span class="hljs-title">CheckoutRoot</span>.value root))
<a id="L563"></a><span class="ln"> 563</span>          <span class="hljs-keyword">match</span> inside <span class="hljs-keyword">with</span>
<a id="L564"></a><span class="ln"> 564</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L565"></a><span class="ln"> 565</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">SessionOutsideBinding</span>(id, binding))
<a id="L566"></a><span class="ln"> 566</span>  
<a id="L567"></a><span class="ln"> 567</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> checkDirectory (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (call<span class="hljs-symbol">:</span> <span class="hljs-title">RouteCall</span>) (facts<span class="hljs-symbol">:</span> <span class="hljs-title">RouteFacts</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">RouteRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L568"></a><span class="ln"> 568</span>        <span class="hljs-keyword">match</span> call.<span class="hljs-title">WorkingDirectory</span> <span class="hljs-keyword">with</span>
<a id="L569"></a><span class="ln"> 569</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L570"></a><span class="ln"> 570</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> raw <span class="hljs-symbol">-&gt;</span>
<a id="L571"></a><span class="ln"> 571</span>          <span class="hljs-keyword">match</span> regionOf binding facts <span class="hljs-keyword">with</span>
<a id="L572"></a><span class="ln"> 572</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> refusal
<a id="L573"></a><span class="ln"> 573</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L574"></a><span class="ln"> 574</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">Some</span> region) <span class="hljs-symbol">-&gt;</span>
<a id="L575"></a><span class="ln"> 575</span>            <span class="hljs-comment">// Resolved before it is compared, so `/work/a/../b` is `/work/b`. A directory that is not</span>
<a id="L576"></a><span class="ln"> 576</span>            <span class="hljs-comment">// absolute cannot be shown to be inside anything.</span>
<a id="L577"></a><span class="ln"> 577</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">CheckoutRoot</span>.canonical raw <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.exists (facts.<span class="hljs-title">Within</span> region) <span class="hljs-keyword">with</span>
<a id="L578"></a><span class="ln"> 578</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L579"></a><span class="ln"> 579</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">DirectoryOutsideBinding</span>(raw, binding))
<a id="L580"></a><span class="ln"> 580</span>  
<a id="L581"></a><span class="ln"> 581</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> checkKind (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (kind<span class="hljs-symbol">:</span> <span class="hljs-title">RouteKind</span>) (call<span class="hljs-symbol">:</span> <span class="hljs-title">RouteCall</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">RouteRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L582"></a><span class="ln"> 582</span>        <span class="hljs-keyword">let</span> directoryRequired () <span class="hljs-symbol">=</span>
<a id="L583"></a><span class="ln"> 583</span>          <span class="hljs-keyword">match</span> call.<span class="hljs-title">WorkingDirectory</span> <span class="hljs-keyword">with</span>
<a id="L584"></a><span class="ln"> 584</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L585"></a><span class="ln"> 585</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">DirectoryRequired</span>(call.<span class="hljs-title">Tool</span>, binding))
<a id="L586"></a><span class="ln"> 586</span>        <span class="hljs-keyword">match</span> kind <span class="hljs-keyword">with</span>
<a id="L587"></a><span class="ln"> 587</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">OnSession</span>
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ListsSessions</span>
<a id="L589"></a><span class="ln"> 589</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">DaemonWide</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L590"></a><span class="ln"> 590</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">InCohort</span>
<a id="L591"></a><span class="ln"> 591</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">ReadsDirectory</span> <span class="hljs-symbol">-&gt;</span> directoryRequired ()
<a id="L592"></a><span class="ln"> 592</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteKind</span>.<span class="hljs-title">CreatesSession</span> <span class="hljs-symbol">-&gt;</span>
<a id="L593"></a><span class="ln"> 593</span>          <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L594"></a><span class="ln"> 594</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">CannotCreateSessions</span> binding)
<a id="L595"></a><span class="ln"> 595</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> _
<a id="L596"></a><span class="ln"> 596</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> directoryRequired ()
<a id="L597"></a><span class="ln"> 597</span>  
<a id="L598"></a><span class="ln"> 598</span>      <span class="hljs-comment">/// THE decision every call from a bound token passes through. Pure. `Unbound` admits everything,</span>
<a id="L599"></a><span class="ln"> 599</span>      <span class="hljs-comment">/// because it is the conductor&#39;s authority and a connection with no token. For a bound token a</span>
<a id="L600"></a><span class="ln"> 600</span>      <span class="hljs-comment">/// session id or directory the call names is held to the binding on EVERY tool, a tool with no</span>
<a id="L601"></a><span class="ln"> 601</span>      <span class="hljs-comment">/// routing kind is refused, and the kind says what a call that names nothing may do.</span>
<a id="L602"></a><span class="ln"> 602</span>      <span class="hljs-keyword">let</span> admit (binding<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>) (call<span class="hljs-symbol">:</span> <span class="hljs-title">RouteCall</span>) (facts<span class="hljs-symbol">:</span> <span class="hljs-title">RouteFacts</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">RouteRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L603"></a><span class="ln"> 603</span>        <span class="hljs-keyword">match</span> binding <span class="hljs-keyword">with</span>
<a id="L604"></a><span class="ln"> 604</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L605"></a><span class="ln"> 605</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToSession</span> _
<a id="L606"></a><span class="ln"> 606</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">BoundToCheckout</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L607"></a><span class="ln"> 607</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">RouteKind</span>.ofTool call.<span class="hljs-title">Tool</span> <span class="hljs-keyword">with</span>
<a id="L608"></a><span class="ln"> 608</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RouteRefusal</span>.<span class="hljs-title">UnclassifiedRouting</span> call.<span class="hljs-title">Tool</span>)
<a id="L609"></a><span class="ln"> 609</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> kind <span class="hljs-symbol">-&gt;</span>
<a id="L610"></a><span class="ln"> 610</span>            <span class="hljs-keyword">match</span> checkSession binding call facts <span class="hljs-keyword">with</span>
<a id="L611"></a><span class="ln"> 611</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> refusal
<a id="L612"></a><span class="ln"> 612</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span>
<a id="L613"></a><span class="ln"> 613</span>              <span class="hljs-keyword">match</span> checkDirectory binding call facts <span class="hljs-keyword">with</span>
<a id="L614"></a><span class="ln"> 614</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> refusal
<a id="L615"></a><span class="ln"> 615</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> checkKind binding kind call
<a id="L616"></a><span class="ln"> 616</span>  
<a id="L617"></a><span class="ln"> 617</span>    <span class="hljs-comment">// ── Grant: what a token may do ────────────────────────────────────────────</span>
<a id="L618"></a><span class="ln"> 618</span>  
<a id="L619"></a><span class="ln"> 619</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Grant</span> <span class="hljs-symbol">=</span> {
<a id="L620"></a><span class="ln"> 620</span>      <span class="hljs-title">Preset</span><span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span>
<a id="L621"></a><span class="ln"> 621</span>      <span class="hljs-title">Scope</span><span class="hljs-symbol">:</span> <span class="hljs-title">ScopePrefix</span>
<a id="L622"></a><span class="ln"> 622</span>      <span class="hljs-comment">/// Where the token may route. A minted token is never `Unbound`.</span>
<a id="L623"></a><span class="ln"> 623</span>      <span class="hljs-title">Route</span><span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>
<a id="L624"></a><span class="ln"> 624</span>      <span class="hljs-comment">/// The token never works at or after this instant.</span>
<a id="L625"></a><span class="ln"> 625</span>      <span class="hljs-title">NotAfter</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L626"></a><span class="ln"> 626</span>    }
<a id="L627"></a><span class="ln"> 627</span>  
<a id="L628"></a><span class="ln"> 628</span>    <span class="hljs-comment">/// One way a requested grant is wider than its minter&#39;s.</span>
<a id="L629"></a><span class="ln"> 629</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L630"></a><span class="ln"> 630</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Widening</span> <span class="hljs-symbol">=</span>
<a id="L631"></a><span class="ln"> 631</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Role</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span> <span class="hljs-symbol">*</span> minter<span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span>
<a id="L632"></a><span class="ln"> 632</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Scope</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">ScopePrefix</span> <span class="hljs-symbol">*</span> minter<span class="hljs-symbol">:</span> <span class="hljs-title">ScopePrefix</span>
<a id="L633"></a><span class="ln"> 633</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Route</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span> <span class="hljs-symbol">*</span> minter<span class="hljs-symbol">:</span> <span class="hljs-title">RouteBinding</span>
<a id="L634"></a><span class="ln"> 634</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expiry</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span> <span class="hljs-symbol">*</span> minter<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L635"></a><span class="ln"> 635</span>  
<a id="L636"></a><span class="ln"> 636</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Grant</span> <span class="hljs-symbol">=</span>
<a id="L637"></a><span class="ln"> 637</span>      <span class="hljs-comment">/// What the conductor may hand out: everything, everywhere, for ever. A</span>
<a id="L638"></a><span class="ln"> 638</span>      <span class="hljs-comment">/// minted token is always narrower than this, because mint caps a lifetime</span>
<a id="L639"></a><span class="ln"> 639</span>      <span class="hljs-comment">/// and refuses to hand out `Unbound`.</span>
<a id="L640"></a><span class="ln"> 640</span>      <span class="hljs-keyword">let</span> conductorAuthority <span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span> <span class="hljs-symbol">=</span>
<a id="L641"></a><span class="ln"> 641</span>        { <span class="hljs-title">Preset</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RolePreset</span>.<span class="hljs-title">Implementer</span>
<a id="L642"></a><span class="ln"> 642</span>          <span class="hljs-title">Scope</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ScopePrefix</span>.repoRoot
<a id="L643"></a><span class="ln"> 643</span>          <span class="hljs-title">Route</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span>
<a id="L644"></a><span class="ln"> 644</span>          <span class="hljs-title">NotAfter</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">MaxValue</span> }
<a id="L645"></a><span class="ln"> 645</span>  
<a id="L646"></a><span class="ln"> 646</span>      <span class="hljs-comment">/// `a` grants nothing `b` does not: a role that calls no more tools, a scope</span>
<a id="L647"></a><span class="ln"> 647</span>      <span class="hljs-comment">/// that is the same directory or under it, a route that is no wider, an expiry no later. A partial</span>
<a id="L648"></a><span class="ln"> 648</span>      <span class="hljs-comment">/// order, so &quot;narrower than the minter&quot; means something the tests can check.</span>
<a id="L649"></a><span class="ln"> 649</span>      <span class="hljs-keyword">let</span> isNarrowerOrEqual (a<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L650"></a><span class="ln"> 650</span>        <span class="hljs-title">RolePreset</span>.isNarrowerOrEqual a.<span class="hljs-title">Preset</span> b.<span class="hljs-title">Preset</span>
<a id="L651"></a><span class="ln"> 651</span>        <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">ScopePrefix</span>.isWithin a.<span class="hljs-title">Scope</span> b.<span class="hljs-title">Scope</span>
<a id="L652"></a><span class="ln"> 652</span>        <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">RouteBinding</span>.isNarrowerOrEqual a.<span class="hljs-title">Route</span> b.<span class="hljs-title">Route</span>
<a id="L653"></a><span class="ln"> 653</span>        <span class="hljs-symbol">&amp;&amp;</span> a.<span class="hljs-title">NotAfter</span> <span class="hljs-symbol">&lt;=</span> b.<span class="hljs-title">NotAfter</span>
<a id="L654"></a><span class="ln"> 654</span>  
<a id="L655"></a><span class="ln"> 655</span>      <span class="hljs-comment">/// Each way `requested` is wider than `minter`. Empty exactly when it is narrower or equal.</span>
<a id="L656"></a><span class="ln"> 656</span>      <span class="hljs-keyword">let</span> wideningsOf (requested<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) (minter<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Widening</span> list <span class="hljs-symbol">=</span>
<a id="L657"></a><span class="ln"> 657</span>        [ <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">RolePreset</span>.isNarrowerOrEqual requested.<span class="hljs-title">Preset</span> minter.<span class="hljs-title">Preset</span>) <span class="hljs-keyword">then</span>
<a id="L658"></a><span class="ln"> 658</span>            <span class="hljs-title">Widening</span>.<span class="hljs-title">Role</span>(requested.<span class="hljs-title">Preset</span>, minter.<span class="hljs-title">Preset</span>)
<a id="L659"></a><span class="ln"> 659</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">ScopePrefix</span>.isWithin requested.<span class="hljs-title">Scope</span> minter.<span class="hljs-title">Scope</span>) <span class="hljs-keyword">then</span>
<a id="L660"></a><span class="ln"> 660</span>            <span class="hljs-title">Widening</span>.<span class="hljs-title">Scope</span>(requested.<span class="hljs-title">Scope</span>, minter.<span class="hljs-title">Scope</span>)
<a id="L661"></a><span class="ln"> 661</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">RouteBinding</span>.isNarrowerOrEqual requested.<span class="hljs-title">Route</span> minter.<span class="hljs-title">Route</span>) <span class="hljs-keyword">then</span>
<a id="L662"></a><span class="ln"> 662</span>            <span class="hljs-title">Widening</span>.<span class="hljs-title">Route</span>(requested.<span class="hljs-title">Route</span>, minter.<span class="hljs-title">Route</span>)
<a id="L663"></a><span class="ln"> 663</span>          <span class="hljs-keyword">if</span> requested.<span class="hljs-title">NotAfter</span> <span class="hljs-symbol">&gt;</span> minter.<span class="hljs-title">NotAfter</span> <span class="hljs-keyword">then</span>
<a id="L664"></a><span class="ln"> 664</span>            <span class="hljs-title">Widening</span>.<span class="hljs-title">Expiry</span>(requested.<span class="hljs-title">NotAfter</span>, minter.<span class="hljs-title">NotAfter</span>) ]
<a id="L665"></a><span class="ln"> 665</span>  
<a id="L666"></a><span class="ln"> 666</span>    <span class="hljs-comment">// ── Token: shown once, only its hash is kept ──────────────────────────────</span>
<a id="L667"></a><span class="ln"> 667</span>  
<a id="L668"></a><span class="ln"> 668</span>    <span class="hljs-comment">/// SHA-256 of a token, lowercase hex. The only form of a token the daemon</span>
<a id="L669"></a><span class="ln"> 669</span>    <span class="hljs-comment">/// keeps, and the only form a command carries. The token is 256 bits of</span>
<a id="L670"></a><span class="ln"> 670</span>    <span class="hljs-comment">/// entropy, so a plain hash is enough: there is nothing to brute-force.</span>
<a id="L671"></a><span class="ln"> 671</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">TokenHash</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">TokenHash</span> <span class="hljs-keyword">of</span> string
<a id="L672"></a><span class="ln"> 672</span>  
<a id="L673"></a><span class="ln"> 673</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">TokenHash</span> <span class="hljs-symbol">=</span>
<a id="L674"></a><span class="ln"> 674</span>      <span class="hljs-keyword">let</span> ofToken (rawToken<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span> <span class="hljs-symbol">=</span>
<a id="L675"></a><span class="ln"> 675</span>        <span class="hljs-keyword">let</span> digest <span class="hljs-symbol">=</span> <span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>(<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span> rawToken)
<a id="L676"></a><span class="ln"> 676</span>        <span class="hljs-title">TokenHash</span>(digest <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span> b.<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;x2&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;&quot;</span>)
<a id="L677"></a><span class="ln"> 677</span>  
<a id="L678"></a><span class="ln"> 678</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">TokenHash</span> hex) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> hex
<a id="L679"></a><span class="ln"> 679</span>  
<a id="L680"></a><span class="ln"> 680</span>      <span class="hljs-comment">/// A hash read back from its hex form (the HTTP edge hands it over as a claim). Only a</span>
<a id="L681"></a><span class="ln"> 681</span>      <span class="hljs-comment">/// well-formed SHA-256 hex string is a hash, so nothing else can reach the table.</span>
<a id="L682"></a><span class="ln"> 682</span>      <span class="hljs-keyword">let</span> tryOfHex (hex<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span> option <span class="hljs-symbol">=</span>
<a id="L683"></a><span class="ln"> 683</span>        <span class="hljs-keyword">match</span> isNull hex <span class="hljs-symbol">||</span> hex.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">64</span> <span class="hljs-keyword">with</span>
<a id="L684"></a><span class="ln"> 684</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L685"></a><span class="ln"> 685</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L686"></a><span class="ln"> 686</span>          <span class="hljs-keyword">match</span> hex <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.forall (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Uri</span>.<span class="hljs-title">IsHexDigit</span> c <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Char</span>.<span class="hljs-title">IsUpper</span> c)) <span class="hljs-keyword">with</span>
<a id="L687"></a><span class="ln"> 687</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">TokenHash</span> hex)
<a id="L688"></a><span class="ln"> 688</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L689"></a><span class="ln"> 689</span>  
<a id="L690"></a><span class="ln"> 690</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Token</span> <span class="hljs-symbol">=</span>
<a id="L691"></a><span class="ln"> 691</span>      <span class="hljs-comment">/// How many random bytes a token is made of.</span>
<a id="L692"></a><span class="ln"> 692</span>      <span class="hljs-keyword">let</span> entropyBytes <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-number">32</span>
<a id="L693"></a><span class="ln"> 693</span>  
<a id="L694"></a><span class="ln"> 694</span>      <span class="hljs-comment">/// Every token starts with this, so a leaked one is recognizable in a log or a scanner.</span>
<a id="L695"></a><span class="ln"> 695</span>      <span class="hljs-keyword">let</span> prefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sfm_&quot;</span>
<a id="L696"></a><span class="ln"> 696</span>  
<a id="L697"></a><span class="ln"> 697</span>      <span class="hljs-comment">/// The token text for `entropy`. Pure: the edge draws the bytes from a</span>
<a id="L698"></a><span class="ln"> 698</span>      <span class="hljs-comment">/// cryptographic source, shows the result once, and keeps only its hash.</span>
<a id="L699"></a><span class="ln"> 699</span>      <span class="hljs-keyword">let</span> ofEntropy (entropy<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L700"></a><span class="ln"> 700</span>        prefix <span class="hljs-symbol">+</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToBase64String</span>(entropy).<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">=</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">+</span>&#39;, &#39;<span class="hljs-symbol">-</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;_&#39;)
<a id="L701"></a><span class="ln"> 701</span>  
<a id="L702"></a><span class="ln"> 702</span>    <span class="hljs-comment">/// The public, non-secret name of a token: a prefix of its hash. It is what</span>
<a id="L703"></a><span class="ln"> 703</span>    <span class="hljs-comment">/// the cohort shows as the member (`cap:&lt;id&gt;`) and what revoke takes.</span>
<a id="L704"></a><span class="ln"> 704</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityId</span> <span class="hljs-keyword">of</span> string
<a id="L705"></a><span class="ln"> 705</span>  
<a id="L706"></a><span class="ln"> 706</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">CapabilityId</span> <span class="hljs-symbol">=</span>
<a id="L707"></a><span class="ln"> 707</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fingerprintLength <span class="hljs-symbol">=</span> <span class="hljs-number">16</span>
<a id="L708"></a><span class="ln"> 708</span>  
<a id="L709"></a><span class="ln"> 709</span>      <span class="hljs-keyword">let</span> ofHash (hash<span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityId</span>((<span class="hljs-title">TokenHash</span>.value hash).<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, fingerprintLength))
<a id="L710"></a><span class="ln"> 710</span>  
<a id="L711"></a><span class="ln"> 711</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">CapabilityId</span> id) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> id
<a id="L712"></a><span class="ln"> 712</span>  
<a id="L713"></a><span class="ln"> 713</span>      <span class="hljs-keyword">let</span> memberId (<span class="hljs-title">CapabilityId</span> id) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Capability</span> id
<a id="L714"></a><span class="ln"> 714</span>  
<a id="L715"></a><span class="ln"> 715</span>      <span class="hljs-keyword">let</span> tryOfMemberId (who<span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityId</span> option <span class="hljs-symbol">=</span>
<a id="L716"></a><span class="ln"> 716</span>        <span class="hljs-keyword">match</span> who <span class="hljs-keyword">with</span>
<a id="L717"></a><span class="ln"> 717</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Capability</span> fingerprint <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">CapabilityId</span> fingerprint)
<a id="L718"></a><span class="ln"> 718</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Browser</span> _
<a id="L719"></a><span class="ln"> 719</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Mcp</span> _
<a id="L720"></a><span class="ln"> 720</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Operator</span>
<a id="L721"></a><span class="ln"> 721</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Minted</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L722"></a><span class="ln"> 722</span>  
<a id="L723"></a><span class="ln"> 723</span>    <span class="hljs-comment">/// The member a capability is, and the text of its public id. Plain functions beside the module</span>
<a id="L724"></a><span class="ln"> 724</span>    <span class="hljs-comment">/// because `CapabilityId` is also a union case, and a caller outside this file that writes</span>
<a id="L725"></a><span class="ln"> 725</span>    <span class="hljs-comment">/// `Capability.CapabilityId.memberId` gets the case, not the module.</span>
<a id="L726"></a><span class="ln"> 726</span>    <span class="hljs-keyword">let</span> memberIdOf (id<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityId</span>.memberId id
<a id="L727"></a><span class="ln"> 727</span>  
<a id="L728"></a><span class="ln"> 728</span>    <span class="hljs-keyword">let</span> idText (id<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityId</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityId</span>.value id
<a id="L729"></a><span class="ln"> 729</span>  
<a id="L730"></a><span class="ln"> 730</span>    <span class="hljs-comment">// ── State, commands, the pure reducer ─────────────────────────────────────</span>
<a id="L731"></a><span class="ln"> 731</span>  
<a id="L732"></a><span class="ln"> 732</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L733"></a><span class="ln"> 733</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityStatus</span> <span class="hljs-symbol">=</span>
<a id="L734"></a><span class="ln"> 734</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Active</span>
<a id="L735"></a><span class="ln"> 735</span>      <span class="hljs-comment">/// Terminal. A revoked token is never active again, and its hash cannot be minted again.</span>
<a id="L736"></a><span class="ln"> 736</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Revoked</span> <span class="hljs-keyword">of</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L737"></a><span class="ln"> 737</span>  
<a id="L738"></a><span class="ln"> 738</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityRecord</span> <span class="hljs-symbol">=</span> {
<a id="L739"></a><span class="ln"> 739</span>      <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityId</span>
<a id="L740"></a><span class="ln"> 740</span>      <span class="hljs-title">MintedBy</span><span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span>
<a id="L741"></a><span class="ln"> 741</span>      <span class="hljs-title">MintedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L742"></a><span class="ln"> 742</span>      <span class="hljs-comment">/// The last time the token was presented and accepted. A token unused for a cohort lease window lapses.</span>
<a id="L743"></a><span class="ln"> 743</span>      <span class="hljs-title">LastSeen</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L744"></a><span class="ln"> 744</span>      <span class="hljs-title">Grant</span><span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>
<a id="L745"></a><span class="ln"> 745</span>      <span class="hljs-title">Status</span><span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityStatus</span>
<a id="L746"></a><span class="ln"> 746</span>    }
<a id="L747"></a><span class="ln"> 747</span>  
<a id="L748"></a><span class="ln"> 748</span>    <span class="hljs-comment">/// The capability table, keyed by token hash. In memory only: a daemon restart</span>
<a id="L749"></a><span class="ln"> 749</span>    <span class="hljs-comment">/// drops every token, and the orchestrator mints new ones. Not the cohort</span>
<a id="L750"></a><span class="ln"> 750</span>    <span class="hljs-comment">/// ledger, so a token&#39;s existence is never in a ledger row.</span>
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityState</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Records</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TokenHash</span>, <span class="hljs-title">CapabilityRecord</span><span class="hljs-symbol">&gt;</span> }
<a id="L752"></a><span class="ln"> 752</span>  
<a id="L753"></a><span class="ln"> 753</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">CapabilityState</span> <span class="hljs-symbol">=</span>
<a id="L754"></a><span class="ln"> 754</span>      <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityState</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Records</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty }
<a id="L755"></a><span class="ln"> 755</span>  
<a id="L756"></a><span class="ln"> 756</span>    <span class="hljs-comment">/// Who is minting and the grant they hold themselves. A conductor with no</span>
<a id="L757"></a><span class="ln"> 757</span>    <span class="hljs-comment">/// token holds `Grant.conductorAuthority`; one acting under a token holds that token&#39;s grant.</span>
<a id="L758"></a><span class="ln"> 758</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Minter</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Authority</span><span class="hljs-symbol">:</span> <span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>; <span class="hljs-title">Grant</span><span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span> }
<a id="L759"></a><span class="ln"> 759</span>  
<a id="L760"></a><span class="ln"> 760</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L761"></a><span class="ln"> 761</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityCommand</span> <span class="hljs-symbol">=</span>
<a id="L762"></a><span class="ln"> 762</span>      <span class="hljs-comment">/// The command carries the HASH. The raw token never enters this module.</span>
<a id="L763"></a><span class="ln"> 763</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Mint</span> <span class="hljs-keyword">of</span> minter<span class="hljs-symbol">:</span> <span class="hljs-title">Minter</span> <span class="hljs-symbol">*</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span> <span class="hljs-symbol">*</span> hash<span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span>
<a id="L764"></a><span class="ln"> 764</span>      <span class="hljs-comment">/// The token was presented and accepted: keep it alive.</span>
<a id="L765"></a><span class="ln"> 765</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Touch</span> <span class="hljs-keyword">of</span> hash<span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span>
<a id="L766"></a><span class="ln"> 766</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Revoke</span> <span class="hljs-keyword">of</span> by<span class="hljs-symbol">:</span> <span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> target<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityId</span>
<a id="L767"></a><span class="ln"> 767</span>  
<a id="L768"></a><span class="ln"> 768</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L769"></a><span class="ln"> 769</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityEvent</span> <span class="hljs-symbol">=</span>
<a id="L770"></a><span class="ln"> 770</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Minted</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CapabilityId</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Grant</span>
<a id="L771"></a><span class="ln"> 771</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Touched</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CapabilityId</span>
<a id="L772"></a><span class="ln"> 772</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Revoked</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CapabilityId</span>
<a id="L773"></a><span class="ln"> 773</span>  
<a id="L774"></a><span class="ln"> 774</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L775"></a><span class="ln"> 775</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MintRefusal</span> <span class="hljs-symbol">=</span>
<a id="L776"></a><span class="ln"> 776</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotConductor</span>
<a id="L777"></a><span class="ln"> 777</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DuplicateToken</span>
<a id="L778"></a><span class="ln"> 778</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotInTheFuture</span> <span class="hljs-keyword">of</span> notAfter<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L779"></a><span class="ln"> 779</span>      <span class="hljs-comment">/// The request asks for `RouteBinding.Unbound`. No token routes anywhere: even the conductor&#39;s</span>
<a id="L780"></a><span class="ln"> 780</span>      <span class="hljs-comment">/// own authority is not something a mint can hand out, so a token always names where it routes.</span>
<a id="L781"></a><span class="ln"> 781</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnboundNotMintable</span>
<a id="L782"></a><span class="ln"> 782</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WouldWiden</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Widening</span> list
<a id="L783"></a><span class="ln"> 783</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LifetimeTooLong</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> max<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L784"></a><span class="ln"> 784</span>  
<a id="L785"></a><span class="ln"> 785</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L786"></a><span class="ln"> 786</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RevokeRefusal</span> <span class="hljs-symbol">=</span>
<a id="L787"></a><span class="ln"> 787</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotConductor</span>
<a id="L788"></a><span class="ln"> 788</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownCapability</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CapabilityId</span>
<a id="L789"></a><span class="ln"> 789</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AlreadyRevoked</span> <span class="hljs-keyword">of</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L790"></a><span class="ln"> 790</span>  
<a id="L791"></a><span class="ln"> 791</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L792"></a><span class="ln"> 792</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CapabilityRefusal</span> <span class="hljs-symbol">=</span>
<a id="L793"></a><span class="ln"> 793</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Mint</span> <span class="hljs-keyword">of</span> <span class="hljs-title">MintRefusal</span>
<a id="L794"></a><span class="ln"> 794</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Revoke</span> <span class="hljs-keyword">of</span> <span class="hljs-title">RevokeRefusal</span>
<a id="L795"></a><span class="ln"> 795</span>  
<a id="L796"></a><span class="ln"> 796</span>    <span class="hljs-comment">/// Why a presented token does not resolve. There is no case that falls back</span>
<a id="L797"></a><span class="ln"> 797</span>    <span class="hljs-comment">/// to the connection&#39;s own identity: a bad token is a refusal.</span>
<a id="L798"></a><span class="ln"> 798</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L799"></a><span class="ln"> 799</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">PresentRefusal</span> <span class="hljs-symbol">=</span>
<a id="L800"></a><span class="ln"> 800</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unknown</span>
<a id="L801"></a><span class="ln"> 801</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expired</span> <span class="hljs-keyword">of</span> notAfter<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L802"></a><span class="ln"> 802</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LeaseLapsed</span> <span class="hljs-keyword">of</span> lastSeen<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L803"></a><span class="ln"> 803</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Revoked</span> <span class="hljs-keyword">of</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L804"></a><span class="ln"> 804</span>  
<a id="L805"></a><span class="ln"> 805</span>    <span class="hljs-comment">/// Whether the token behind `hash` is good at `now`. Revocation outranks</span>
<a id="L806"></a><span class="ln"> 806</span>    <span class="hljs-comment">/// expiry, which outranks idleness, so the reason named is the most final one.</span>
<a id="L807"></a><span class="ln"> 807</span>    <span class="hljs-keyword">let</span> resolve (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityState</span>) (hash<span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CapabilityRecord</span>, <span class="hljs-title">PresentRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L808"></a><span class="ln"> 808</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind hash state.<span class="hljs-title">Records</span> <span class="hljs-keyword">with</span>
<a id="L809"></a><span class="ln"> 809</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">PresentRefusal</span>.<span class="hljs-title">Unknown</span>
<a id="L810"></a><span class="ln"> 810</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> record <span class="hljs-symbol">-&gt;</span>
<a id="L811"></a><span class="ln"> 811</span>        <span class="hljs-keyword">match</span> record.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L812"></a><span class="ln"> 812</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityStatus</span>.<span class="hljs-title">Revoked</span> at <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">PresentRefusal</span>.<span class="hljs-title">Revoked</span> at)
<a id="L813"></a><span class="ln"> 813</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityStatus</span>.<span class="hljs-title">Active</span> <span class="hljs-symbol">-&gt;</span>
<a id="L814"></a><span class="ln"> 814</span>          <span class="hljs-keyword">if</span> now <span class="hljs-symbol">&gt;=</span> record.<span class="hljs-title">Grant</span>.<span class="hljs-title">NotAfter</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">PresentRefusal</span>.<span class="hljs-title">Expired</span> record.<span class="hljs-title">Grant</span>.<span class="hljs-title">NotAfter</span>)
<a id="L815"></a><span class="ln"> 815</span>          <span class="hljs-keyword">elif</span> now <span class="hljs-symbol">-</span> record.<span class="hljs-title">LastSeen</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">Cohort</span>.leaseWindow <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">PresentRefusal</span>.<span class="hljs-title">LeaseLapsed</span> record.<span class="hljs-title">LastSeen</span>)
<a id="L816"></a><span class="ln"> 816</span>          <span class="hljs-keyword">else</span> <span class="hljs-title">Ok</span> record
<a id="L817"></a><span class="ln"> 817</span>  
<a id="L818"></a><span class="ln"> 818</span>    <span class="hljs-comment">/// A mint is allowed only for the conductor, only for a new hash, only into</span>
<a id="L819"></a><span class="ln"> 819</span>    <span class="hljs-comment">/// the future and no further than the maximum lifetime, and only for a grant</span>
<a id="L820"></a><span class="ln"> 820</span>    <span class="hljs-comment">/// that widens nothing the minter holds. `Ok` names who is minting.</span>
<a id="L821"></a><span class="ln"> 821</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> checkMint (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityState</span>) (minter<span class="hljs-symbol">:</span> <span class="hljs-title">Minter</span>) (requested<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) (hash<span class="hljs-symbol">:</span> <span class="hljs-title">TokenHash</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span>, <span class="hljs-title">MintRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L822"></a><span class="ln"> 822</span>      <span class="hljs-keyword">match</span> minter.<span class="hljs-title">Authority</span> <span class="hljs-keyword">with</span>
<a id="L823"></a><span class="ln"> 823</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span> _
<a id="L824"></a><span class="ln"> 824</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">MintRefusal</span>.<span class="hljs-title">NotConductor</span>
<a id="L825"></a><span class="ln"> 825</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> by <span class="hljs-symbol">-&gt;</span>
<a id="L826"></a><span class="ln"> 826</span>        <span class="hljs-keyword">if</span> <span class="hljs-title">Map</span>.containsKey hash state.<span class="hljs-title">Records</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-title">MintRefusal</span>.<span class="hljs-title">DuplicateToken</span>
<a id="L827"></a><span class="ln"> 827</span>        <span class="hljs-keyword">elif</span> requested.<span class="hljs-title">NotAfter</span> <span class="hljs-symbol">&lt;=</span> now <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span>(<span class="hljs-title">MintRefusal</span>.<span class="hljs-title">NotInTheFuture</span> requested.<span class="hljs-title">NotAfter</span>)
<a id="L828"></a><span class="ln"> 828</span>        <span class="hljs-keyword">elif</span> requested.<span class="hljs-title">Route</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RouteBinding</span>.<span class="hljs-title">Unbound</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Error</span> <span class="hljs-title">MintRefusal</span>.<span class="hljs-title">UnboundNotMintable</span>
<a id="L829"></a><span class="ln"> 829</span>        <span class="hljs-keyword">else</span>
<a id="L830"></a><span class="ln"> 830</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Grant</span>.wideningsOf requested minter.<span class="hljs-title">Grant</span> <span class="hljs-keyword">with</span>
<a id="L831"></a><span class="ln"> 831</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> _ <span class="hljs-keyword">as</span> widenings <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">MintRefusal</span>.<span class="hljs-title">WouldWiden</span> widenings)
<a id="L832"></a><span class="ln"> 832</span>          <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L833"></a><span class="ln"> 833</span>            <span class="hljs-keyword">let</span> lifetime <span class="hljs-symbol">=</span> requested.<span class="hljs-title">NotAfter</span> <span class="hljs-symbol">-</span> now
<a id="L834"></a><span class="ln"> 834</span>            <span class="hljs-keyword">if</span> lifetime <span class="hljs-symbol">&gt;</span> <span class="hljs-title">Timeouts</span>.capabilityMaxLifetime <span class="hljs-keyword">then</span>
<a id="L835"></a><span class="ln"> 835</span>              <span class="hljs-title">Error</span>(<span class="hljs-title">MintRefusal</span>.<span class="hljs-title">LifetimeTooLong</span>(lifetime, <span class="hljs-title">Timeouts</span>.capabilityMaxLifetime))
<a id="L836"></a><span class="ln"> 836</span>            <span class="hljs-keyword">else</span> <span class="hljs-title">Ok</span> by
<a id="L837"></a><span class="ln"> 837</span>  
<a id="L838"></a><span class="ln"> 838</span>    <span class="hljs-keyword">let</span> decide (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityState</span>) (command<span class="hljs-symbol">:</span> <span class="hljs-title">CapabilityCommand</span>)
<a id="L839"></a><span class="ln"> 839</span>        <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CapabilityState</span> <span class="hljs-symbol">*</span> <span class="hljs-title">CapabilityEvent</span> list, <span class="hljs-title">CapabilityRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L840"></a><span class="ln"> 840</span>      <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L841"></a><span class="ln"> 841</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityCommand</span>.<span class="hljs-title">Mint</span>(minter, requested, hash) <span class="hljs-symbol">-&gt;</span>
<a id="L842"></a><span class="ln"> 842</span>        <span class="hljs-keyword">match</span> checkMint now state minter requested hash <span class="hljs-keyword">with</span>
<a id="L843"></a><span class="ln"> 843</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CapabilityRefusal</span>.<span class="hljs-title">Mint</span> refusal)
<a id="L844"></a><span class="ln"> 844</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> by <span class="hljs-symbol">-&gt;</span>
<a id="L845"></a><span class="ln"> 845</span>          <span class="hljs-keyword">let</span> id <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityId</span>.ofHash hash
<a id="L846"></a><span class="ln"> 846</span>          <span class="hljs-keyword">let</span> record <span class="hljs-symbol">=</span>
<a id="L847"></a><span class="ln"> 847</span>            { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id
<a id="L848"></a><span class="ln"> 848</span>              <span class="hljs-title">MintedBy</span> <span class="hljs-symbol">=</span> by
<a id="L849"></a><span class="ln"> 849</span>              <span class="hljs-title">MintedAt</span> <span class="hljs-symbol">=</span> now
<a id="L850"></a><span class="ln"> 850</span>              <span class="hljs-title">LastSeen</span> <span class="hljs-symbol">=</span> now
<a id="L851"></a><span class="ln"> 851</span>              <span class="hljs-title">Grant</span> <span class="hljs-symbol">=</span> requested
<a id="L852"></a><span class="ln"> 852</span>              <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityStatus</span>.<span class="hljs-title">Active</span> }
<a id="L853"></a><span class="ln"> 853</span>          <span class="hljs-title">Ok</span>({ state <span class="hljs-keyword">with</span> <span class="hljs-title">Records</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add hash record state.<span class="hljs-title">Records</span> }, [ <span class="hljs-title">CapabilityEvent</span>.<span class="hljs-title">Minted</span>(id, requested) ])
<a id="L854"></a><span class="ln"> 854</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityCommand</span>.<span class="hljs-title">Touch</span> hash <span class="hljs-symbol">-&gt;</span>
<a id="L855"></a><span class="ln"> 855</span>        <span class="hljs-keyword">match</span> resolve now state hash <span class="hljs-keyword">with</span>
<a id="L856"></a><span class="ln"> 856</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> record <span class="hljs-symbol">-&gt;</span>
<a id="L857"></a><span class="ln"> 857</span>          <span class="hljs-keyword">let</span> touched <span class="hljs-symbol">=</span> { record <span class="hljs-keyword">with</span> <span class="hljs-title">LastSeen</span> <span class="hljs-symbol">=</span> now }
<a id="L858"></a><span class="ln"> 858</span>          <span class="hljs-title">Ok</span>({ state <span class="hljs-keyword">with</span> <span class="hljs-title">Records</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add hash touched state.<span class="hljs-title">Records</span> }, [ <span class="hljs-title">CapabilityEvent</span>.<span class="hljs-title">Touched</span> record.<span class="hljs-title">Id</span> ])
<a id="L859"></a><span class="ln"> 859</span>        <span class="hljs-comment">// A token that does not resolve is not kept alive: Touch never revives a lapsed, expired or revoked one.</span>
<a id="L860"></a><span class="ln"> 860</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(state, [])
<a id="L861"></a><span class="ln"> 861</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityCommand</span>.<span class="hljs-title">Revoke</span>(by, target) <span class="hljs-symbol">-&gt;</span>
<a id="L862"></a><span class="ln"> 862</span>        <span class="hljs-keyword">match</span> by <span class="hljs-keyword">with</span>
<a id="L863"></a><span class="ln"> 863</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L864"></a><span class="ln"> 864</span>          <span class="hljs-keyword">match</span> state.<span class="hljs-title">Records</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFindKey (<span class="hljs-keyword">fun</span> _ r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> target) <span class="hljs-keyword">with</span>
<a id="L865"></a><span class="ln"> 865</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CapabilityRefusal</span>.<span class="hljs-title">Revoke</span>(<span class="hljs-title">RevokeRefusal</span>.<span class="hljs-title">UnknownCapability</span> target))
<a id="L866"></a><span class="ln"> 866</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hash <span class="hljs-symbol">-&gt;</span>
<a id="L867"></a><span class="ln"> 867</span>            <span class="hljs-keyword">let</span> record <span class="hljs-symbol">=</span> state.<span class="hljs-title">Records</span>.[hash]
<a id="L868"></a><span class="ln"> 868</span>            <span class="hljs-keyword">match</span> record.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L869"></a><span class="ln"> 869</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityStatus</span>.<span class="hljs-title">Revoked</span> at <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CapabilityRefusal</span>.<span class="hljs-title">Revoke</span>(<span class="hljs-title">RevokeRefusal</span>.<span class="hljs-title">AlreadyRevoked</span> at))
<a id="L870"></a><span class="ln"> 870</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CapabilityStatus</span>.<span class="hljs-title">Active</span> <span class="hljs-symbol">-&gt;</span>
<a id="L871"></a><span class="ln"> 871</span>              <span class="hljs-keyword">let</span> revoked <span class="hljs-symbol">=</span> { record <span class="hljs-keyword">with</span> <span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CapabilityStatus</span>.<span class="hljs-title">Revoked</span> now }
<a id="L872"></a><span class="ln"> 872</span>              <span class="hljs-title">Ok</span>({ state <span class="hljs-keyword">with</span> <span class="hljs-title">Records</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add hash revoked state.<span class="hljs-title">Records</span> }, [ <span class="hljs-title">CapabilityEvent</span>.<span class="hljs-title">Revoked</span> target ])
<a id="L873"></a><span class="ln"> 873</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span> _
<a id="L874"></a><span class="ln"> 874</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">CapabilityRefusal</span>.<span class="hljs-title">Revoke</span> <span class="hljs-title">RevokeRefusal</span>.<span class="hljs-title">NotConductor</span>)
<a id="L875"></a><span class="ln"> 875</span>  
<a id="L876"></a><span class="ln"> 876</span>    <span class="hljs-comment">// ── What a grant lets a call do ───────────────────────────────────────────</span>
<a id="L877"></a><span class="ln"> 877</span>  
<a id="L878"></a><span class="ln"> 878</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L879"></a><span class="ln"> 879</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ToolRefusal</span> <span class="hljs-symbol">=</span>
<a id="L880"></a><span class="ln"> 880</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotInRole</span> <span class="hljs-keyword">of</span> tool<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> toolClass<span class="hljs-symbol">:</span> <span class="hljs-title">ToolClass</span> <span class="hljs-symbol">*</span> preset<span class="hljs-symbol">:</span> <span class="hljs-title">RolePreset</span>
<a id="L881"></a><span class="ln"> 881</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unclassified</span> <span class="hljs-keyword">of</span> tool<span class="hljs-symbol">:</span> string
<a id="L882"></a><span class="ln"> 882</span>  
<a id="L883"></a><span class="ln"> 883</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L884"></a><span class="ln"> 884</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ScopeRefusal</span> <span class="hljs-symbol">=</span>
<a id="L885"></a><span class="ln"> 885</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OutsideScope</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span> <span class="hljs-symbol">*</span> granted<span class="hljs-symbol">:</span> <span class="hljs-title">ScopePrefix</span>
<a id="L886"></a><span class="ln"> 886</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MalformedPath</span> <span class="hljs-keyword">of</span> <span class="hljs-title">PathRefusal</span>
<a id="L887"></a><span class="ln"> 887</span>  
<a id="L888"></a><span class="ln"> 888</span>    <span class="hljs-comment">/// May a call to `toolName` run under this grant? Fails closed: a tool with no class is refused.</span>
<a id="L889"></a><span class="ln"> 889</span>    <span class="hljs-keyword">let</span> admitTool (grant<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">ToolRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L890"></a><span class="ln"> 890</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">ToolClass</span>.ofTool toolName <span class="hljs-keyword">with</span>
<a id="L891"></a><span class="ln"> 891</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ToolRefusal</span>.<span class="hljs-title">Unclassified</span> toolName)
<a id="L892"></a><span class="ln"> 892</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> toolClass <span class="hljs-symbol">-&gt;</span>
<a id="L893"></a><span class="ln"> 893</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Set</span>.contains toolClass (<span class="hljs-title">RolePreset</span>.toolClasses grant.<span class="hljs-title">Preset</span>) <span class="hljs-keyword">with</span>
<a id="L894"></a><span class="ln"> 894</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L895"></a><span class="ln"> 895</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ToolRefusal</span>.<span class="hljs-title">NotInRole</span>(toolName, toolClass, grant.<span class="hljs-title">Preset</span>))
<a id="L896"></a><span class="ln"> 896</span>  
<a id="L897"></a><span class="ln"> 897</span>    <span class="hljs-comment">/// May this grant claim `scope`? The scope is canonicalized first, so a `..` detour cannot step outside the prefix.</span>
<a id="L898"></a><span class="ln"> 898</span>    <span class="hljs-keyword">let</span> admitClaim (grant<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) (scope<span class="hljs-symbol">:</span> <span class="hljs-title">ClaimScope</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">ScopeRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L899"></a><span class="ln"> 899</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">ClaimScope</span>.tryCanonical scope <span class="hljs-keyword">with</span>
<a id="L900"></a><span class="ln"> 900</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ScopeRefusal</span>.<span class="hljs-title">MalformedPath</span> refusal)
<a id="L901"></a><span class="ln"> 901</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> canonical <span class="hljs-symbol">-&gt;</span>
<a id="L902"></a><span class="ln"> 902</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ScopePrefix</span>.covers grant.<span class="hljs-title">Scope</span> canonical <span class="hljs-keyword">with</span>
<a id="L903"></a><span class="ln"> 903</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L904"></a><span class="ln"> 904</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ScopeRefusal</span>.<span class="hljs-title">OutsideScope</span>(canonical, grant.<span class="hljs-title">Scope</span>))
<a id="L905"></a><span class="ln"> 905</span>  
<a id="L906"></a><span class="ln"> 906</span>    <span class="hljs-comment">/// `tools/list` for a token: the registered tools it could call.</span>
<a id="L907"></a><span class="ln"> 907</span>    <span class="hljs-keyword">let</span> visibleTools (grant<span class="hljs-symbol">:</span> <span class="hljs-title">Grant</span>) (registered<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L908"></a><span class="ln"> 908</span>      registered <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> tool <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.isOk (admitTool grant tool))
<a id="L909"></a><span class="ln"> 909</span>  
<a id="L910"></a><span class="ln"> 910</span>    <span class="hljs-comment">// ── Identity policy: what a connection with no token is ───────────────────</span>
<a id="L911"></a><span class="ln"> 911</span>  
<a id="L912"></a><span class="ln"> 912</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L913"></a><span class="ln"> 913</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">IdentityPolicy</span> <span class="hljs-symbol">=</span>
<a id="L914"></a><span class="ln"> 914</span>      <span class="hljs-comment">/// A connection without a token is a plain member, as before tokens existed. The default.</span>
<a id="L915"></a><span class="ln"> 915</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConnectionsAllowed</span>
<a id="L916"></a><span class="ln"> 916</span>      <span class="hljs-comment">/// A connection without a token may read status, and the conductor may act.</span>
<a id="L917"></a><span class="ln"> 917</span>      <span class="hljs-comment">/// Everyone else needs a token. Without this, the narrow tokens would sit</span>
<a id="L918"></a><span class="ln"> 918</span>      <span class="hljs-comment">/// beside an unrestricted door and the allow-list would be advice.</span>
<a id="L919"></a><span class="ln"> 919</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TokenRequired</span>
<a id="L920"></a><span class="ln"> 920</span>  
<a id="L921"></a><span class="ln"> 921</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">IdentityPolicy</span> <span class="hljs-symbol">=</span>
<a id="L922"></a><span class="ln"> 922</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">IdentityPolicy</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">ConnectionsAllowed</span>; <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">TokenRequired</span> ]
<a id="L923"></a><span class="ln"> 923</span>  
<a id="L924"></a><span class="ln"> 924</span>      <span class="hljs-keyword">let</span> toToken <span class="hljs-symbol">=</span>
<a id="L925"></a><span class="ln"> 925</span>        <span class="hljs-keyword">function</span>
<a id="L926"></a><span class="ln"> 926</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">ConnectionsAllowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ConnectionsAllowed&quot;</span>
<a id="L927"></a><span class="ln"> 927</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">TokenRequired</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;TokenRequired&quot;</span>
<a id="L928"></a><span class="ln"> 928</span>  
<a id="L929"></a><span class="ln"> 929</span>      <span class="hljs-keyword">let</span> tryParse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">IdentityPolicy</span>, <span class="hljs-title">UnknownName</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L930"></a><span class="ln"> 930</span>        <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> isNull raw <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> raw.<span class="hljs-title">Trim</span>()
<a id="L931"></a><span class="ln"> 931</span>        <span class="hljs-keyword">match</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(toToken p, wanted, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)) <span class="hljs-keyword">with</span>
<a id="L932"></a><span class="ln"> 932</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> policy <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> policy
<a id="L933"></a><span class="ln"> 933</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> { <span class="hljs-title">Given</span> <span class="hljs-symbol">=</span> wanted; <span class="hljs-title">Expected</span> <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toToken }
<a id="L934"></a><span class="ln"> 934</span>  
<a id="L935"></a><span class="ln"> 935</span>      <span class="hljs-comment">/// Nothing existing breaks: a token-less connection stays a plain member.</span>
<a id="L936"></a><span class="ln"> 936</span>      <span class="hljs-keyword">let</span> defaultPolicy <span class="hljs-symbol">:</span> <span class="hljs-title">IdentityPolicy</span> <span class="hljs-symbol">=</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">ConnectionsAllowed</span>
<a id="L937"></a><span class="ln"> 937</span>  
<a id="L938"></a><span class="ln"> 938</span>      <span class="hljs-comment">/// The only tools a token-less caller may use under `TokenRequired` unless it is the conductor.</span>
<a id="L939"></a><span class="ln"> 939</span>      <span class="hljs-keyword">let</span> tokenlessReadable <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;get_cohort_status&quot;</span>; <span class="hljs-string">&quot;get_daemon_status&quot;</span> ]
<a id="L940"></a><span class="ln"> 940</span>  
<a id="L941"></a><span class="ln"> 941</span>      <span class="hljs-comment">/// The one other tool a token-less caller may use, and only while the cohort has no conductor: the</span>
<a id="L942"></a><span class="ln"> 942</span>      <span class="hljs-comment">/// first member to join is the conductor, and the conductor is who mints.</span>
<a id="L943"></a><span class="ln"> 943</span>      <span class="hljs-keyword">let</span> bootstrapTool <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;join_cohort&quot;</span> 
<a id="L944"></a><span class="ln"> 944</span>  
<a id="L945"></a><span class="ln"> 945</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L946"></a><span class="ln"> 946</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">PolicyRefusal</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TokenRequired</span> <span class="hljs-keyword">of</span> tool<span class="hljs-symbol">:</span> string
<a id="L947"></a><span class="ln"> 947</span>  
<a id="L948"></a><span class="ln"> 948</span>    <span class="hljs-comment">/// Whether the cohort has a conductor yet. Under `TokenRequired` the first joiner still becomes the</span>
<a id="L949"></a><span class="ln"> 949</span>    <span class="hljs-comment">/// conductor, because without one nobody can mint a token, so joining is admitted until a seat is bound.</span>
<a id="L950"></a><span class="ln"> 950</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L951"></a><span class="ln"> 951</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ConductorSeat</span> <span class="hljs-symbol">=</span>
<a id="L952"></a><span class="ln"> 952</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotBoundYet</span>
<a id="L953"></a><span class="ln"> 953</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Bound</span>
<a id="L954"></a><span class="ln"> 954</span>  
<a id="L955"></a><span class="ln"> 955</span>    <span class="hljs-comment">/// May a call that presented no token run? `authority` is the connection&#39;s own.</span>
<a id="L956"></a><span class="ln"> 956</span>    <span class="hljs-keyword">let</span> admitTokenless (policy<span class="hljs-symbol">:</span> <span class="hljs-title">IdentityPolicy</span>) (seat<span class="hljs-symbol">:</span> <span class="hljs-title">ConductorSeat</span>) (authority<span class="hljs-symbol">:</span> <span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) (toolName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">PolicyRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L957"></a><span class="ln"> 957</span>      <span class="hljs-keyword">match</span> policy <span class="hljs-keyword">with</span>
<a id="L958"></a><span class="ln"> 958</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">ConnectionsAllowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L959"></a><span class="ln"> 959</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">TokenRequired</span> <span class="hljs-symbol">-&gt;</span>
<a id="L960"></a><span class="ln"> 960</span>        <span class="hljs-keyword">match</span> authority <span class="hljs-keyword">with</span>
<a id="L961"></a><span class="ln"> 961</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L962"></a><span class="ln"> 962</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span> _
<a id="L963"></a><span class="ln"> 963</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span>
<a id="L964"></a><span class="ln"> 964</span>          <span class="hljs-keyword">match</span> seat, <span class="hljs-title">List</span>.contains toolName <span class="hljs-title">IdentityPolicy</span>.tokenlessReadable <span class="hljs-keyword">with</span>
<a id="L965"></a><span class="ln"> 965</span>          <span class="hljs-symbol">|</span> _, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L966"></a><span class="ln"> 966</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorSeat</span>.<span class="hljs-title">NotBoundYet</span>, <span class="hljs-literal">false</span> <span class="hljs-keyword">when</span> toolName <span class="hljs-symbol">=</span> <span class="hljs-title">IdentityPolicy</span>.bootstrapTool <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L967"></a><span class="ln"> 967</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorSeat</span>.<span class="hljs-title">NotBoundYet</span>, <span class="hljs-literal">false</span>
<a id="L968"></a><span class="ln"> 968</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ConductorSeat</span>.<span class="hljs-title">Bound</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">PolicyRefusal</span>.<span class="hljs-title">TokenRequired</span> toolName)
<a id="L969"></a><span class="ln"> 969</span>  
<a id="L970"></a><span class="ln"> 970</span>    <span class="hljs-comment">/// What a `tools/list` request presented, and nothing about where it came from. The list is judged by this alone:</span>
<a id="L971"></a><span class="ln"> 971</span>    <span class="hljs-comment">/// the MCP 2026-07-28 Tools page says it &quot;MUST NOT vary per-connection or as a side effect of other requests on the</span>
<a id="L972"></a><span class="ln"> 972</span>    <span class="hljs-comment">/// connection&quot; and &quot;MAY vary by the authorization presented on the request&quot; (#181). The conductor seat and the</span>
<a id="L973"></a><span class="ln"> 973</span>    <span class="hljs-comment">/// caller&#39;s cohort authority are not here on purpose: they are judged when a tool is called.</span>
<a id="L974"></a><span class="ln"> 974</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L975"></a><span class="ln"> 975</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ListedFor</span> <span class="hljs-symbol">=</span>
<a id="L976"></a><span class="ln"> 976</span>      <span class="hljs-comment">/// The daemon&#39;s own operator credential: the person, or a launcher acting for them.</span>
<a id="L977"></a><span class="ln"> 977</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Operator</span>
<a id="L978"></a><span class="ln"> 978</span>      <span class="hljs-comment">/// A member token that resolved, held to its grant.</span>
<a id="L979"></a><span class="ln"> 979</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Grant</span>
<a id="L980"></a><span class="ln"> 980</span>      <span class="hljs-comment">/// Nothing was presented.</span>
<a id="L981"></a><span class="ln"> 981</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoCredential</span>
<a id="L982"></a><span class="ln"> 982</span>  
<a id="L983"></a><span class="ln"> 983</span>    <span class="hljs-comment">/// The tools a request is shown. Under `TokenRequired` a caller that presented nothing sees status and the join tool</span>
<a id="L984"></a><span class="ln"> 984</span>    <span class="hljs-comment">/// whether or not a conductor has joined since, so a join cannot change what the next list holds. Order is the</span>
<a id="L985"></a><span class="ln"> 985</span>    <span class="hljs-comment">/// registered order.</span>
<a id="L986"></a><span class="ln"> 986</span>    <span class="hljs-keyword">let</span> listedTools (policy<span class="hljs-symbol">:</span> <span class="hljs-title">IdentityPolicy</span>) (listedFor<span class="hljs-symbol">:</span> <span class="hljs-title">ListedFor</span>) (registered<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L987"></a><span class="ln"> 987</span>      <span class="hljs-keyword">match</span> listedFor <span class="hljs-keyword">with</span>
<a id="L988"></a><span class="ln"> 988</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ListedFor</span>.<span class="hljs-title">Operator</span> <span class="hljs-symbol">-&gt;</span> registered
<a id="L989"></a><span class="ln"> 989</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ListedFor</span>.<span class="hljs-title">Member</span> grant <span class="hljs-symbol">-&gt;</span> visibleTools grant registered
<a id="L990"></a><span class="ln"> 990</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ListedFor</span>.<span class="hljs-title">NoCredential</span> <span class="hljs-symbol">-&gt;</span>
<a id="L991"></a><span class="ln"> 991</span>        <span class="hljs-keyword">match</span> policy <span class="hljs-keyword">with</span>
<a id="L992"></a><span class="ln"> 992</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">ConnectionsAllowed</span> <span class="hljs-symbol">-&gt;</span> registered
<a id="L993"></a><span class="ln"> 993</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">TokenRequired</span> <span class="hljs-symbol">-&gt;</span>
<a id="L994"></a><span class="ln"> 994</span>          registered
<a id="L995"></a><span class="ln"> 995</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> tool <span class="hljs-symbol">-&gt;</span> tool <span class="hljs-symbol">=</span> <span class="hljs-title">IdentityPolicy</span>.bootstrapTool <span class="hljs-symbol">||</span> <span class="hljs-title">List</span>.contains tool <span class="hljs-title">IdentityPolicy</span>.tokenlessReadable)
<a id="L996"></a><span class="ln"> 996</span>  
<a id="L997"></a><span class="ln"> 997</span>    <span class="hljs-comment">// ── Transport: how a token reaches the daemon ─────────────────────────────</span>
<a id="L998"></a><span class="ln"> 998</span>  
<a id="L999"></a><span class="ln"> 999</span>    <span class="hljs-comment">/// A token travels in an HTTP header or in MCP `_meta`, set by whatever sits</span>
<a id="L1000"></a><span class="ln">1000</span>    <span class="hljs-comment">/// between the model and the daemon, and never in a tool argument: an agent</span>
<a id="L1001"></a><span class="ln">1001</span>    <span class="hljs-comment">/// transcript stores every argument, and so would the bridge&#39;s warning log.</span>
<a id="L1002"></a><span class="ln">1002</span>    <span class="hljs-comment">/// The daemon hashes it at the edge, so the raw value goes no further than</span>
<a id="L1003"></a><span class="ln">1003</span>    <span class="hljs-comment">/// the request that carried it.</span>
<a id="L1004"></a><span class="ln">1004</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">CapabilityTransport</span> <span class="hljs-symbol">=</span>
<a id="L1005"></a><span class="ln">1005</span>      <span class="hljs-comment">/// The HTTP request header. Per connection.</span>
<a id="L1006"></a><span class="ln">1006</span>      <span class="hljs-keyword">let</span> headerName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;X-SageFs-Member-Token&quot;</span>
<a id="L1007"></a><span class="ln">1007</span>      <span class="hljs-comment">/// The key in a request&#39;s `_meta`. Per call, so one connection can carry many members.</span>
<a id="L1008"></a><span class="ln">1008</span>      <span class="hljs-keyword">let</span> metaKey <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sagefs/memberToken&quot;</span>
<a id="L1009"></a><span class="ln">1009</span>      <span class="hljs-comment">/// The environment variable `sagefs mcp` (the stdio bridge) reads and sends as `headerName`.</span>
<a id="L1010"></a><span class="ln">1010</span>      <span class="hljs-keyword">let</span> bridgeEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_MEMBER_TOKEN&quot;</span>
<a id="L1011"></a><span class="ln">1011</span>      <span class="hljs-comment">/// The environment variable `sagefs mcp` reads for the daemon&#39;s operator credential (the contents of</span>
<a id="L1012"></a><span class="ln">1012</span>      <span class="hljs-comment">/// `operator.token`), sent as `Authorization: Bearer` so `tools/list` shows the full list (#181).</span>
<a id="L1013"></a><span class="ln">1013</span>      <span class="hljs-keyword">let</span> operatorEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_OPERATOR_TOKEN&quot;</span>
<a id="L1014"></a><span class="ln">1014</span>      <span class="hljs-comment">/// The standard header the operator credential travels in.</span>
<a id="L1015"></a><span class="ln">1015</span>      <span class="hljs-keyword">let</span> authorizationHeaderName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Authorization&quot;</span>
<a id="L1016"></a><span class="ln">1016</span>      <span class="hljs-comment">/// The environment variable that sets the daemon&#39;s `IdentityPolicy`.</span>
<a id="L1017"></a><span class="ln">1017</span>      <span class="hljs-keyword">let</span> policyEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_IDENTITY_POLICY&quot;</span>
<a id="L1018"></a><span class="ln">1018</span>      <span class="hljs-comment">/// The claim the daemon&#39;s HTTP edge puts the token&#39;s HASH in, for the MCP request filter to read.</span>
<a id="L1019"></a><span class="ln">1019</span>      <span class="hljs-keyword">let</span> hashClaimType <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;urn:sagefs:member-token-hash&quot;</span>
<a id="L1020"></a><span class="ln">1020</span>  
<a id="L1021"></a><span class="ln">1021</span>      <span class="hljs-comment">/// How a call presented a token. There is no case that carries a raw token.</span>
<a id="L1022"></a><span class="ln">1022</span>      [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1023"></a><span class="ln">1023</span>      <span class="hljs-keyword">type</span> <span class="hljs-title">Presentation</span> <span class="hljs-symbol">=</span>
<a id="L1024"></a><span class="ln">1024</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NoToken</span>
<a id="L1025"></a><span class="ln">1025</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TokenHash</span>
<a id="L1026"></a><span class="ln">1026</span>        <span class="hljs-comment">/// A token was presented but is not a token at all (blank, or absurdly long).</span>
<a id="L1027"></a><span class="ln">1027</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L1028"></a><span class="ln">1028</span>  
<a id="L1029"></a><span class="ln">1029</span>      <span class="hljs-comment">/// The longest a token may be. A real one is `Token.prefix` plus 43 characters; anything far past</span>
<a id="L1030"></a><span class="ln">1030</span>      <span class="hljs-comment">/// that is not a token, and is refused before it is hashed.</span>
<a id="L1031"></a><span class="ln">1031</span>      <span class="hljs-keyword">let</span> maxTokenLength <span class="hljs-symbol">=</span> <span class="hljs-number">512</span>
<a id="L1032"></a><span class="ln">1032</span>  
<a id="L1033"></a><span class="ln">1033</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hasText (value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> value)
<a id="L1034"></a><span class="ln">1034</span>  
<a id="L1035"></a><span class="ln">1035</span>      <span class="hljs-comment">/// The header the stdio bridge sends, when its environment names a token.</span>
<a id="L1036"></a><span class="ln">1036</span>      <span class="hljs-keyword">let</span> headerFromEnvironment (getEnv<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) option <span class="hljs-symbol">=</span>
<a id="L1037"></a><span class="ln">1037</span>        <span class="hljs-keyword">match</span> getEnv bridgeEnvVar <span class="hljs-keyword">with</span>
<a id="L1038"></a><span class="ln">1038</span>        <span class="hljs-symbol">|</span> value <span class="hljs-keyword">when</span> hasText value <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(headerName, value.<span class="hljs-title">Trim</span>())
<a id="L1039"></a><span class="ln">1039</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1040"></a><span class="ln">1040</span>  
<a id="L1041"></a><span class="ln">1041</span>      <span class="hljs-comment">/// The header the stdio bridge sends for the operator credential, when its environment names one. The value is</span>
<a id="L1042"></a><span class="ln">1042</span>      <span class="hljs-comment">/// sent as given apart from its edges: the daemon&#39;s edge judges its shape and refuses one that is cut short.</span>
<a id="L1043"></a><span class="ln">1043</span>      <span class="hljs-keyword">let</span> operatorHeaderFromEnvironment (getEnv<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) option <span class="hljs-symbol">=</span>
<a id="L1044"></a><span class="ln">1044</span>        <span class="hljs-keyword">match</span> getEnv operatorEnvVar <span class="hljs-keyword">with</span>
<a id="L1045"></a><span class="ln">1045</span>        <span class="hljs-symbol">|</span> value <span class="hljs-keyword">when</span> hasText value <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(authorizationHeaderName, sprintf <span class="hljs-string">&quot;Bearer %s&quot;</span> (value.<span class="hljs-title">Trim</span>()))
<a id="L1046"></a><span class="ln">1046</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1047"></a><span class="ln">1047</span>  
<a id="L1048"></a><span class="ln">1048</span>      <span class="hljs-comment">/// Which token a call presents. `_meta` is per call and wins over the per-connection header, so</span>
<a id="L1049"></a><span class="ln">1049</span>      <span class="hljs-comment">/// a gateway holding one connection can speak for many members. A blank or absurd value is a</span>
<a id="L1050"></a><span class="ln">1050</span>      <span class="hljs-comment">/// token that cannot be one, not the absence of a token: it must be refused, never ignored.</span>
<a id="L1051"></a><span class="ln">1051</span>      <span class="hljs-keyword">let</span> presentationOf (headerHash<span class="hljs-symbol">:</span> string option) (metaToken<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Presentation</span> <span class="hljs-symbol">=</span>
<a id="L1052"></a><span class="ln">1052</span>        <span class="hljs-keyword">match</span> metaToken, headerHash <span class="hljs-keyword">with</span>
<a id="L1053"></a><span class="ln">1053</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> meta, _ <span class="hljs-symbol">-&gt;</span>
<a id="L1054"></a><span class="ln">1054</span>          <span class="hljs-keyword">match</span> hasText meta, meta.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;=</span> maxTokenLength <span class="hljs-keyword">with</span>
<a id="L1055"></a><span class="ln">1055</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presentation</span>.<span class="hljs-title">Presented</span>(<span class="hljs-title">TokenHash</span>.ofToken (meta.<span class="hljs-title">Trim</span>()))
<a id="L1056"></a><span class="ln">1056</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presentation</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-string">&quot;the token in _meta is blank&quot;</span>
<a id="L1057"></a><span class="ln">1057</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presentation</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-string">&quot;the token in _meta is far longer than any token&quot;</span>
<a id="L1058"></a><span class="ln">1058</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> hex <span class="hljs-symbol">-&gt;</span>
<a id="L1059"></a><span class="ln">1059</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">TokenHash</span>.tryOfHex hex <span class="hljs-keyword">with</span>
<a id="L1060"></a><span class="ln">1060</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hash <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presentation</span>.<span class="hljs-title">Presented</span> hash
<a id="L1061"></a><span class="ln">1061</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presentation</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-string">&quot;the token header could not be read&quot;</span>
<a id="L1062"></a><span class="ln">1062</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presentation</span>.<span class="hljs-title">NoToken</span>
<a id="L1063"></a><span class="ln">1063</span>  
<a id="L1064"></a><span class="ln">1064</span>      <span class="hljs-comment">/// The daemon&#39;s identity policy for `getEnv`. Unset is the default, so nothing existing changes.</span>
<a id="L1065"></a><span class="ln">1065</span>      <span class="hljs-comment">/// Set but unreadable fails closed: a typo must not open the door the setting was meant to shut.</span>
<a id="L1066"></a><span class="ln">1066</span>      <span class="hljs-keyword">let</span> policyFromEnvironment (getEnv<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">IdentityPolicy</span> <span class="hljs-symbol">=</span>
<a id="L1067"></a><span class="ln">1067</span>        <span class="hljs-keyword">match</span> getEnv policyEnvVar <span class="hljs-keyword">with</span>
<a id="L1068"></a><span class="ln">1068</span>        <span class="hljs-symbol">|</span> value <span class="hljs-keyword">when</span> hasText value <span class="hljs-symbol">-&gt;</span>
<a id="L1069"></a><span class="ln">1069</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">IdentityPolicy</span>.tryParse value <span class="hljs-keyword">with</span>
<a id="L1070"></a><span class="ln">1070</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> policy <span class="hljs-symbol">-&gt;</span> policy
<a id="L1071"></a><span class="ln">1071</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">IdentityPolicy</span>.<span class="hljs-title">TokenRequired</span>
<a id="L1072"></a><span class="ln">1072</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">IdentityPolicy</span>.defaultPolicy
<a id="L1073"></a><span class="ln">1073</span>  
</pre></body></html>